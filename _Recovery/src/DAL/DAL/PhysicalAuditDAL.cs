using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class PhysicalAuditDAL
{
	private frmProgressBar_Dynamic frmPrgBar;

	private long CurrentPhysicalAuditID;

	private DataTable dtPrices;

	private DataRow drPrice;

	public PhysicalAuditDAL()
	{
		CurrentPhysicalAuditID = 0L;
	}

	public bool IsValidateForSave(PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		try
		{
			string commandText = "Select check_date from tblPhysicalInventoryChecks  WHERE Status = 'Close' and Shop_id = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " AND  convert(datetime, check_date, 107) >= convert(datetime,'" + Strings.Format(objPhysicalInventoryChecks.CheckDate, "dd-MMM-yyyy") + "',107)";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(objectValue)))
			{
				throw new Exception("Physical Audit  Date must be greater than last physical date (" + Conversions.ToString(Conversions.ToDate(objectValue).Date) + ")");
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

	public bool PhysicalAuditCount(int ShopID)
	{
		try
		{
			string text = " select count (*) from tblphysicalinventorychecks where shop_id = " + Conversions.ToString(ShopID);
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null));
			if (num == 1)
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

	public bool isSameDayPhysicalAudit(DateTime PADate, int ShopID)
	{
		try
		{
			string commandText = "Select check_date from tblPhysicalInventoryChecks  WHERE Status = 'Close' and Shop_id = " + Conversions.ToString(ShopID) + " AND  convert(varchar, check_date, 105) = convert(varchar, '" + Strings.Format(PADate, "dd-MM-yyyy") + "',105)";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(objectValue)))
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

	public bool IsAllItemsAddedInPhysicalAudit(PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		try
		{
			string commandText = "select Count(*) from tblProductItem ";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (num == objPhysicalInventoryChecks.DetailTable.Rows.Count)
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

	/// <summary>
	///  This Function Check open strs for Receiving Shop,
	///  This Function Added against CR # CR # 3731
	///  </summary>
	/// <param name="objPhysicalInventoryChecks"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable IsValidateForOpenStrsAtReceiveShop(ref PhysicalInventoryChecks objPhysicalInventoryChecks, [Optional][DefaultParameterValue(false)] ref bool fromAudit)
	{
		try
		{
			string commandText = "SELECT MAX(Check_Date) AS Check_Date FROM tblPhysicalInventoryChecks  WHERE Shop_ID = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " AND Status = 'Close'";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			DateTime dateTime = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue))) ? Conversions.ToDate(objectValue) : Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE")));
			commandText = ((!fromAudit) ? ("SELECT str_number, dispatch_status, receive_status, str_status FROM tblStrs  WHERE Receive_shop_id = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " AND dispatch_status IN ('Dispatched') AND Receive_status IN ('Awaited')  AND dispatch_date BETWEEN CONVERT(DATETIME, '" + Strings.Format(dateTime, "dd-MMM-yyyy hh:m tt") + "', 108)  AND CONVERT(DATETIME, '" + Strings.Format(objPhysicalInventoryChecks.CheckDate, "dd-MMM-yyyy hh:m tt") + "', 108)") : ("SELECT str_number,shop.shop_name, dispatch_status, receive_status, str_status FROM tblStrs  inner join tblDefShops shop On shop.shop_id = tblStrs.receive_shop_id  WHERE Receive_shop_id = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " AND dispatch_status IN ('Dispatched') AND Receive_status IN ('Awaited')  AND dispatch_date BETWEEN CONVERT(DATETIME, '" + Strings.Format(dateTime, "dd-MMM-yyyy hh:m tt") + "', 108)  AND CONVERT(DATETIME, '" + Strings.Format(objPhysicalInventoryChecks.CheckDate, "dd-MMM-yyyy hh:m tt") + "', 108)"));
			return new DALReports().GetDataTable(commandText);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidForImplementation(ref PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string commandText;
			if (objPhysicalInventoryChecks.ImplementPhysicalAudit)
			{
				commandText = "SELECT COUNT(*) FROM tblPhysicalInventoryChecks  WHERE Shop_id = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " AND Status = 'Close' AND check_date = CONVERT(DATETIME, '" + Strings.Format(objPhysicalInventoryChecks.CheckDate, "dd-MMM-yyyy hh:m tt") + "',108)";
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				if (num > 0)
				{
					throw new Exception("Physical Audit can be implemented only once for a single date");
				}
			}
			commandText = "SELECT MAX(Check_Date) AS Check_Date FROM tblPhysicalInventoryChecks  WHERE Shop_ID = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " AND Status = 'Close'";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			DateTime dateTime = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue))) ? Conversions.ToDate(objectValue) : Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE")));
			if ((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 2.0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Block_Adjustment"), "True", TextCompare: true) == 0))
			{
				return true;
			}
			commandText = "SELECT str_number, shop.shop_name, dispatch_status, receive_status, str_status FROM tblStrs  inner join tblDefShops shop On shop.shop_id = tblStrs.receive_shop_id  WHERE dispatch_shop_id = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " AND dispatch_status IN ('Dispatched', 'In Process', 'Inventory Update')  AND str_status IN ('Open', 'Adjustment', 'Inventory Update')  AND dispatch_date BETWEEN CONVERT(DATETIME, '" + Strings.Format(dateTime, "dd-MMM-yyyy hh:m tt") + "', 108)  AND CONVERT(DATETIME, '" + Strings.Format(objPhysicalInventoryChecks.CheckDate, "dd-MMM-yyyy hh:m tt") + "', 108)";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count == 0)
			{
				return true;
			}
			objPhysicalInventoryChecks.STRsCollection = dataTable;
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public bool Add(PhysicalInventoryChecks objPhysicalInventoryChecks, SqlTransaction trans, bool isReplicatedShop = false, bool isDataLogEntry = false)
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
		checked
		{
			try
			{
				if (isReplicatedShop)
				{
					DataRow dataRow = new DALReports().ReturnDataRow("select distinct shop_id from tblsecurityuser where shop_id <> 0");
					if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow[0], objPhysicalInventoryChecks.ShopID, TextCompare: true))
					{
						throw new Exception("invalid shop information.");
					}
				}
				string strSql = "select pcheck_id, status from tblPhysicalInventoryChecks   where pcheck_id =(select max(pcheck_id) as pCheckID  From tblPhysicalInventoryChecks  where shop_id = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " and status = 'Open' )";
				DataTable dataTable = new DALReports().GetDataTable(strSql, trans);
				bool flag2;
				if (dataTable.Rows.Count > 0)
				{
					flag2 = false;
					objPhysicalInventoryChecks.PCheckID = Conversions.ToInteger(dataTable.Rows[0]["pcheck_id"]);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objPhysicalInventoryChecks.PhyCheckIdsList.ToString(), "", TextCompare: true) != 0)
					{
						strSql = "DELETE FROM tblPhysicalInventoryItems  WHERE shop_id = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " AND pcheck_id = " + Conversions.ToString(objPhysicalInventoryChecks.PCheckID) + " AND pcheck_items_id IN (" + objPhysicalInventoryChecks.PhyCheckIdsList + ")";
						SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
						objPhysicalInventoryChecks.ActivityLog.SQLType = "DELETE";
						objPhysicalInventoryChecks.ActivityLog.TableName = "tblPhysicalInventoryItems";
						objPhysicalInventoryChecks.ActivityLog.SQL = strSql;
						UtilityDAL.BuildSQLLog(objPhysicalInventoryChecks.ActivityLog, trans);
					}
				}
				else
				{
					flag2 = true;
					objPhysicalInventoryChecks.PCheckID = 0;
				}
				strSql = " SELECT Isnull(tblDefProductPrice.product_price,0) as Product_Price, Isnull(tblProductItem.[Avg_Cost_Price],0) As cost_price , tblProductItem.Product_Item_ID  FROM tblProductItem INNER JOIN tblDefProductPrice ON tblProductItem.product_item_id = tblDefProductPrice.product_item_id  WHERE(tblDefProductPrice.end_date Is NULL) ";
				dtPrices = new DALReports().GetDataTable(strSql, trans);
				UniqueConstraint constraint = new UniqueConstraint("Item_ID", dtPrices.Columns["Product_Item_ID"], isPrimaryKey: true);
				try
				{
					dtPrices.Constraints.Add(constraint);
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				if (objPhysicalInventoryChecks.PCheckID == 0)
				{
					frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmPhysicalAudit", 5, "Saving data in table");
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					if (!flag)
					{
						strSql = "INSERT INTO tblPhysicalInventoryChecks(shop_id, check_date, status, user_id)  VALUES(" + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + ", '" + Strings.Format(objPhysicalInventoryChecks.CheckDate, "yyyy-MM-dd hh:mm:ss tt") + "', 'Open', " + Conversions.ToString(objPhysicalInventoryChecks.UserID) + ") SELECT Ident_Current ('tblPhysicalInventoryChecks')";
						CurrentPhysicalAuditID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
					}
					else
					{
						CurrentPhysicalAuditID = new DALReports().GetMaxID("tblPhysicalInventoryChecks", "pcheck_id", objPhysicalInventoryChecks.ShopID, trans);
						strSql = "INSERT INTO tblPhysicalInventoryChecks(pcheck_id , shop_id, check_date, status, user_id, Exchange_Rate)  VALUES(" + Conversions.ToString(CurrentPhysicalAuditID) + "  , " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + ", '" + Strings.Format(objPhysicalInventoryChecks.CheckDate, "yyyy-MM-dd hh:mm:ss tt") + "', 'Open', " + Conversions.ToString(objPhysicalInventoryChecks.UserID) + ", " + Conversions.ToString(objPhysicalInventoryChecks.ExchanageRate) + ") ";
						string commandText = strSql;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					}
					if (!isDataLogEntry)
					{
						objPhysicalInventoryChecks.ActivityLog.SQLType = "INSERT";
						objPhysicalInventoryChecks.ActivityLog.TableName = "tblPhysicalInventoryChecks";
						objPhysicalInventoryChecks.ActivityLog.SQL = strSql;
						UtilityDAL.BuildSQLLog(objPhysicalInventoryChecks.ActivityLog, trans);
					}
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					if (!objPhysicalInventoryChecks.DetailTable.Columns.Contains("Shop_ID"))
					{
						objPhysicalInventoryChecks.DetailTable.Columns.Add("Shop_ID", typeof(int), Conversions.ToString(objPhysicalInventoryChecks.ShopID));
					}
					if (!objPhysicalInventoryChecks.DetailTable.Columns.Contains("Display_Item"))
					{
						objPhysicalInventoryChecks.DetailTable.Columns.Add("Display_Item", typeof(int), "1");
					}
					objPhysicalInventoryChecks.DetailTable.Columns["pcheck_id"].Expression = Conversions.ToString(CurrentPhysicalAuditID);
					if (flag)
					{
						DataTable dataTable2 = objPhysicalInventoryChecks.DetailTable.Clone();
						int maxID = new DALReports().GetMaxID("tblPhysicalInventoryItems", "pcheck_items_id", objPhysicalInventoryChecks.ShopID, trans);
						DataColumn dataColumn = new DataColumn();
						dataColumn.ColumnName = "AutoID";
						dataColumn.DataType = typeof(int);
						dataColumn.AutoIncrement = true;
						dataColumn.AutoIncrementSeed = maxID;
						dataColumn.AutoIncrementStep = 1L;
						dataTable2.Columns.Add(dataColumn);
						dataTable2.Merge(objPhysicalInventoryChecks.DetailTable, preserveChanges: true, MissingSchemaAction.AddWithKey);
						objPhysicalInventoryChecks.DetailTable = dataTable2;
					}
					SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(trans.Connection, SqlBulkCopyOptions.FireTriggers, trans);
					if (flag)
					{
						sqlBulkCopy.ColumnMappings.Add("AutoID", "pcheck_items_id");
					}
					if (!objPhysicalInventoryChecks.DetailTable.Columns.Contains("Product_Price"))
					{
						objPhysicalInventoryChecks.DetailTable.Columns.Add("Product_Price", typeof(double));
					}
					if (!objPhysicalInventoryChecks.DetailTable.Columns.Contains("Cost_Price"))
					{
						objPhysicalInventoryChecks.DetailTable.Columns.Add("Cost_Price", typeof(double));
					}
					foreach (DataRow row in objPhysicalInventoryChecks.DetailTable.Rows)
					{
						DataRow dataRow3 = dtPrices.Rows.Find(RuntimeHelpers.GetObjectValue(row["Product_Item_ID"]));
						if (dataRow3 != null)
						{
							row["Cost_Price"] = RuntimeHelpers.GetObjectValue(dataRow3["Cost_Price"]);
							row["Product_Price"] = RuntimeHelpers.GetObjectValue(dataRow3["Product_Price"]);
						}
						else
						{
							row["Cost_Price"] = 0;
							row["Product_Price"] = 0;
						}
					}
					sqlBulkCopy.ColumnMappings.Add("pcheck_id", "pcheck_id");
					sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
					sqlBulkCopy.ColumnMappings.Add("Product_Item_ID", "Product_Item_ID");
					sqlBulkCopy.ColumnMappings.Add("[System Qty]", "System_Quantity");
					sqlBulkCopy.ColumnMappings.Add("[Physical Qty]", "Physical_Quantity");
					sqlBulkCopy.ColumnMappings.Add("[Charge To]", "charged_to");
					sqlBulkCopy.ColumnMappings.Add("Remarks", "comments");
					sqlBulkCopy.ColumnMappings.Add("Display_Item", "Display_Item");
					sqlBulkCopy.ColumnMappings.Add("Product_Price", "Product_price");
					sqlBulkCopy.ColumnMappings.Add("Cost_Price", "cost_price");
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					sqlBulkCopy.DestinationTableName = "tblPhysicalInventoryItems";
					try
					{
						sqlBulkCopy.BulkCopyTimeout = 90000;
						sqlBulkCopy.BatchSize = 1;
						sqlBulkCopy.WriteToServer(objPhysicalInventoryChecks.DetailTable);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						throw ex6;
					}
					finally
					{
						sqlBulkCopy.Close();
					}
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.Close();
				}
				else if (objPhysicalInventoryChecks.PCheckID > 0)
				{
					strSql = "UPDATE tblPhysicalInventoryChecks SET  check_date = '" + Strings.Format(objPhysicalInventoryChecks.CheckDate, "yyyy-MM-dd hh:mm:ss tt") + "',  user_id = " + Conversions.ToString(objPhysicalInventoryChecks.UserID) + " WHERE pcheck_id = " + Conversions.ToString(objPhysicalInventoryChecks.PCheckID) + " AND shop_id = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID);
					string commandText2 = strSql;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					if (!isDataLogEntry)
					{
						objPhysicalInventoryChecks.ActivityLog.SQLType = "UPDATE";
						objPhysicalInventoryChecks.ActivityLog.TableName = "tblPhysicalInventoryChecks";
						objPhysicalInventoryChecks.ActivityLog.SQL = strSql;
						UtilityDAL.BuildSQLLog(objPhysicalInventoryChecks.ActivityLog, trans);
					}
				}
				if (objPhysicalInventoryChecks.PCheckID > 0)
				{
					frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmPhysicalAudit", objPhysicalInventoryChecks.PhysicalInvItemsList.Count, "Saving data into table");
					strSql = "SELECT product_item_id FROM tblPhysicalInventoryItems  WHERE shop_id = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " AND pcheck_id = " + Conversions.ToString(objPhysicalInventoryChecks.PCheckID);
					DataTable dataTable3 = new DALReports().GetDataTable(strSql, trans);
					UniqueConstraint constraint2 = new UniqueConstraint("Product_Item_ID", dataTable3.Columns[0], isPrimaryKey: true);
					dataTable3.Constraints.Add(constraint2);
					DataTable dataTable4 = objPhysicalInventoryChecks.DetailTable.Clone();
					dataTable4.Columns.Add("Product_Price", typeof(double));
					dataTable4.Columns.Add("Cost_Price", typeof(double));
					DataTable dataTable5 = new DataTable();
					dataTable5.Columns.Add("sql_statement", typeof(string));
					foreach (PhysicalInventoryItems physicalInvItems in objPhysicalInventoryChecks.PhysicalInvItemsList)
					{
						Application.DoEvents();
						Application.DoEvents();
						frmProgressBar_Dynamic2.PB.Value++;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(physicalInvItems.Flag, "Update", TextCompare: true) == 0)
						{
							strSql = "UPDATE tblphysicalinventoryitems set   System_Quantity =  " + Conversions.ToString(physicalInvItems.SystemQuantity) + ",   Physical_Quantity = " + Conversions.ToString(physicalInvItems.PhysicalQuantity) + ",  comments = '" + physicalInvItems.Comments.Replace("'", "''") + "',  display_Item = 1   WHERE shop_id = " + Conversions.ToString(physicalInvItems.ShopID) + " AND pcheck_id = " + Conversions.ToString(physicalInvItems.PCheckID) + " AND pcheck_items_id = " + Conversions.ToString(physicalInvItems.PCheckItemsID);
							string commandText3 = strSql;
							long RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
							objPhysicalInventoryChecks.ActivityLog.SQLType = "UPDATE";
							objPhysicalInventoryChecks.ActivityLog.TableName = "tblphysicalinventoryitems";
							objPhysicalInventoryChecks.ActivityLog.SQL = strSql;
							UtilityDAL.BuildSQLLog(objPhysicalInventoryChecks.ActivityLog, trans);
						}
						else
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(physicalInvItems.Flag, "Add", TextCompare: true) != 0)
							{
								continue;
							}
							if (!flag2)
							{
								DataRow dataRow4 = dataTable3.Rows.Find(physicalInvItems.ProductItemID);
								if (dataRow4 == null)
								{
									drPrice = dtPrices.Rows.Find(physicalInvItems.ProductItemID);
									DataRow dataRow5 = dataTable4.NewRow();
									dataRow5["System Qty"] = physicalInvItems.SystemQuantity;
									dataRow5["Physical Qty"] = physicalInvItems.PhysicalQuantity;
									dataRow5["Remarks"] = physicalInvItems.Comments;
									dataRow5["Product_Item_ID"] = physicalInvItems.ProductItemID;
									dataRow5["Charge To"] = physicalInvItems.ChargedTo;
									drPrice = dtPrices.Rows.Find(physicalInvItems.ProductItemID);
									if (drPrice != null)
									{
										dataRow5["Product_Price"] = RuntimeHelpers.GetObjectValue(drPrice["Product_Price"]);
										dataRow5["cost_price"] = RuntimeHelpers.GetObjectValue(drPrice["cost_price"]);
									}
									else
									{
										dataRow5["Product_Price"] = 0;
										dataRow5["cost_price"] = 0;
									}
									dataTable4.Rows.Add(dataRow5);
									string text = "";
									if (!flag)
									{
										text = "insert into tblPhysicalInventoryItems ( [pcheck_id],[shop_id],[System_Quantity],[Physical_Quantity],[charged_to] ,[comments],[Product_price] ,[Other_Discount_id],[Other_Discount_amount] ,[mem_Discount_amount],[Product_Item_ID],[Display_Item],[cost_price]) valus (" + Conversions.ToString(objPhysicalInventoryChecks.PCheckID) + " ," + Conversions.ToString(physicalInvItems.ShopID) + "," + Conversions.ToString(physicalInvItems.SystemQuantity) + " , " + Conversions.ToString(physicalInvItems.PhysicalQuantity) + " ,'" + physicalInvItems.ChargedTo + "','" + physicalInvItems.Comments + "'," + Conversions.ToString(physicalInvItems.ProductPrice) + " , " + Conversions.ToString(physicalInvItems.OtherDiscountID) + " ," + Conversions.ToString(physicalInvItems.OtherDiscountAmount) + "," + Conversions.ToString(physicalInvItems.MemDiscountAmount) + "," + Conversions.ToString(physicalInvItems.ProductItemID) + ",1," + Conversions.ToString(physicalInvItems.CostPrice) + " )";
										DataRow dataRow6 = dataTable5.NewRow();
										dataRow6[0] = text;
										dataTable5.Rows.Add(dataRow6);
									}
									else
									{
										int maxID = new DALReports().GetMaxID("tblPhysicalInventoryItems", "pcheck_items_id", physicalInvItems.ShopID, trans);
										text = "insert into tblPhysicalInventoryItems ( [pcheck_items_id],[pcheck_id],[shop_id],[System_Quantity],[Physical_Quantity],[charged_to] ,[comments],[Product_price] ,[Other_Discount_id],[Other_Discount_amount] ,[mem_Discount_amount],[Product_Item_ID],[Display_Item],[cost_price],[Exchange_Rate]) valus (" + Conversions.ToString(objPhysicalInventoryChecks.PCheckID) + " ," + Conversions.ToString(physicalInvItems.ShopID) + "," + Conversions.ToString(physicalInvItems.SystemQuantity) + " , " + Conversions.ToString(physicalInvItems.PhysicalQuantity) + " ,'" + physicalInvItems.ChargedTo + "','" + physicalInvItems.Comments + "'," + Conversions.ToString(physicalInvItems.ProductPrice) + " , " + Conversions.ToString(physicalInvItems.OtherDiscountID) + " ," + Conversions.ToString(physicalInvItems.OtherDiscountAmount) + "," + Conversions.ToString(physicalInvItems.MemDiscountAmount) + "," + Conversions.ToString(physicalInvItems.ProductItemID) + ",1," + Conversions.ToString(physicalInvItems.CostPrice) + ", " + Conversions.ToString(physicalInvItems.ExchangeRate) + " )";
										DataRow dataRow6 = dataTable5.NewRow();
										dataRow6[0] = text;
										dataTable5.Rows.Add(dataRow6);
									}
								}
								else
								{
									strSql = "UPDATE tblphysicalinventoryitems set   System_Quantity =  " + Conversions.ToString(physicalInvItems.SystemQuantity) + ",   Physical_Quantity = " + Conversions.ToString(physicalInvItems.PhysicalQuantity) + ",  comments = '" + physicalInvItems.Comments.Replace("'", "''") + "',  display_Item = 1   WHERE shop_id = " + Conversions.ToString(physicalInvItems.ShopID) + " AND pcheck_id = " + Conversions.ToString(objPhysicalInventoryChecks.PCheckID) + " AND product_item_id = " + Conversions.ToString(physicalInvItems.ProductItemID);
									string commandText4 = strSql;
									long RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected);
									objPhysicalInventoryChecks.ActivityLog.SQLType = "UPDATE";
									objPhysicalInventoryChecks.ActivityLog.TableName = "tblphysicalinventoryitems";
									objPhysicalInventoryChecks.ActivityLog.SQL = strSql;
									UtilityDAL.BuildSQLLog(objPhysicalInventoryChecks.ActivityLog, trans);
								}
							}
							else
							{
								drPrice = dtPrices.Rows.Find(physicalInvItems.ProductItemID);
								if (drPrice != null)
								{
									physicalInvItems.ProductPrice = Conversions.ToInteger(drPrice["Product_Price"]);
									physicalInvItems.CostPrice = Conversions.ToInteger(drPrice["cost_price"]);
								}
								else
								{
									physicalInvItems.ProductPrice = 0;
									physicalInvItems.CostPrice = 0;
								}
								if (!flag)
								{
									strSql = "INSERT INTO tblPhysicalInventoryItems (pcheck_id, shop_id, product_item_id, System_Quantity, Physical_Quantity,  charged_to, comments ,display_Item, Product_price, cost_price)  VALUES (" + Conversions.ToString(objPhysicalInventoryChecks.PCheckID) + ", " + Conversions.ToString(physicalInvItems.ShopID) + ", " + Conversions.ToString(physicalInvItems.ProductItemID) + ", " + Conversions.ToString(physicalInvItems.SystemQuantity) + ", " + Conversions.ToString(physicalInvItems.PhysicalQuantity) + ", '" + physicalInvItems.ChargedTo + "', '" + physicalInvItems.Comments.Replace("'", "''") + "', 1, " + Conversions.ToString(physicalInvItems.ProductPrice) + ", " + Conversions.ToString(physicalInvItems.CostPrice) + ")  Select Ident_Current('tblPhysicalInventoryItems')";
									long num = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
								}
								else
								{
									int maxID = new DALReports().GetMaxID("", "", physicalInvItems.ShopID, trans);
									strSql = "INSERT INTO tblPhysicalInventoryItems (pcheck_items_id , pcheck_id, shop_id, product_item_id, System_Quantity, Physical_Quantity,  charged_to, comments ,display_Item, Product_price, cost_price, Exchange_Rate)  VALUES (" + Conversions.ToString(maxID) + " ,  " + Conversions.ToString(objPhysicalInventoryChecks.PCheckID) + ", " + Conversions.ToString(physicalInvItems.ShopID) + ", " + Conversions.ToString(physicalInvItems.ProductItemID) + ", " + Conversions.ToString(physicalInvItems.SystemQuantity) + ", " + Conversions.ToString(physicalInvItems.PhysicalQuantity) + ", '" + physicalInvItems.ChargedTo + "', '" + physicalInvItems.Comments.Replace("'", "''") + "', 1, " + Conversions.ToString(physicalInvItems.ProductPrice) + ", " + Conversions.ToString(physicalInvItems.CostPrice) + ", " + Conversions.ToString(physicalInvItems.ExchangeRate) + ")";
									string commandText5 = strSql;
									long RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText5, null, ref RecrodAffected);
								}
								objPhysicalInventoryChecks.ActivityLog.SQLType = "INSERT";
								objPhysicalInventoryChecks.ActivityLog.TableName = "tblPhysicalInventoryItems";
								objPhysicalInventoryChecks.ActivityLog.SQL = strSql;
								UtilityDAL.BuildSQLLog(objPhysicalInventoryChecks.ActivityLog, trans);
							}
						}
					}
					if (((!((objPhysicalInventoryChecks.PCheckID > 0) & flag2) && dataTable4 != null) ? true : false) && dataTable4.Rows.Count > 0)
					{
						if (!dataTable4.Columns.Contains("Shop_ID"))
						{
							dataTable4.Columns.Add("Shop_ID", typeof(int), Conversions.ToString(objPhysicalInventoryChecks.ShopID));
						}
						if (!dataTable4.Columns.Contains("Display_Item"))
						{
							dataTable4.Columns.Add("Display_Item", typeof(int), "1");
						}
						dataTable4.Columns["pcheck_id"].Expression = Conversions.ToString(objPhysicalInventoryChecks.PCheckID);
						if (flag)
						{
							DataTable dataTable6 = dataTable4.Clone();
							int maxID = new DALReports().GetMaxID("tblPhysicalInventoryItems", "pcheck_items_id", objPhysicalInventoryChecks.ShopID, trans);
							DataColumn dataColumn2 = new DataColumn();
							dataColumn2.ColumnName = "AutoID";
							dataColumn2.DataType = typeof(int);
							dataColumn2.AutoIncrement = true;
							dataColumn2.AutoIncrementSeed = maxID;
							dataColumn2.AutoIncrementStep = 1L;
							dataTable6.Columns.Add(dataColumn2);
							dataTable6.Merge(dataTable4, preserveChanges: true, MissingSchemaAction.AddWithKey);
							dataTable4 = dataTable6;
						}
						SqlBulkCopy sqlBulkCopy2 = new SqlBulkCopy(trans.Connection, SqlBulkCopyOptions.FireTriggers, trans);
						if (flag)
						{
							sqlBulkCopy2.ColumnMappings.Add("AutoID", "pcheck_items_id");
						}
						sqlBulkCopy2.ColumnMappings.Add("pcheck_id", "pcheck_id");
						sqlBulkCopy2.ColumnMappings.Add("shop_id", "shop_id");
						sqlBulkCopy2.ColumnMappings.Add("Product_Item_ID", "Product_Item_ID");
						sqlBulkCopy2.ColumnMappings.Add("[System Qty]", "System_Quantity");
						sqlBulkCopy2.ColumnMappings.Add("[Physical Qty]", "Physical_Quantity");
						sqlBulkCopy2.ColumnMappings.Add("[Charge To]", "charged_to");
						sqlBulkCopy2.ColumnMappings.Add("Remarks", "comments");
						sqlBulkCopy2.ColumnMappings.Add("Display_Item", "Display_Item");
						sqlBulkCopy2.ColumnMappings.Add("Product_Price", "Product_price");
						sqlBulkCopy2.ColumnMappings.Add("Cost_Price", "cost_price");
						sqlBulkCopy2.DestinationTableName = "tblPhysicalInventoryItems";
						try
						{
							sqlBulkCopy2.BulkCopyTimeout = 90000;
							sqlBulkCopy2.BatchSize = 1;
							sqlBulkCopy2.WriteToServer(dataTable4);
						}
						catch (Exception ex7)
						{
							ProjectData.SetProjectError(ex7);
							Exception ex8 = ex7;
							throw ex8;
						}
						finally
						{
							sqlBulkCopy2.Close();
						}
					}
					frmProgressBar_Dynamic2.Dispose();
					Application.DoEvents();
					Application.DoEvents();
				}
				if (objPhysicalInventoryChecks.ImplementPhysicalAudit)
				{
					if (objPhysicalInventoryChecks.PCheckID == 0)
					{
						objPhysicalInventoryChecks.PCheckID = (int)CurrentPhysicalAuditID;
					}
					if (!isDataLogEntry)
					{
						ImplementPhysicalAudit(objPhysicalInventoryChecks, trans, objPhysicalInventoryChecks.CheckDate);
					}
					else
					{
						ImplementPhysicalAudit(objPhysicalInventoryChecks, trans, objPhysicalInventoryChecks.CheckDate, 0, isDataLogEntry: true);
					}
				}
				if (flag2)
				{
					objPhysicalInventoryChecks.ActivityLog.FormAction = "Save";
					objPhysicalInventoryChecks.PCheckID = (int)CurrentPhysicalAuditID;
				}
				else
				{
					objPhysicalInventoryChecks.ActivityLog.FormAction = "Update";
				}
				objPhysicalInventoryChecks.ActivityLog.LogRef = Conversions.ToString(objPhysicalInventoryChecks.PCheckID);
				objPhysicalInventoryChecks.ActivityLog.RefType = "PCheck ID";
				UtilityDAL.BuildActivityLog(objPhysicalInventoryChecks.ActivityLog, trans);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").ToString().ToUpper(), "TRUE", TextCompare: true) == 0 && objPhysicalInventoryChecks.dtScannedRFIDs != null && objPhysicalInventoryChecks.dtScannedRFIDs.Rows.Count > 0)
				{
					InsertRFIDS(trans, objPhysicalInventoryChecks);
				}
				return true;
			}
			catch (SqlException ex9)
			{
				ProjectData.SetProjectError(ex9);
				SqlException ex10 = ex9;
				throw ex10;
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				throw ex12;
			}
		}
	}

	public bool Add(PhysicalInventoryChecks objPhysicalInventoryChecks, bool isreplicatedShop = false)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Add(objPhysicalInventoryChecks, sqlTransaction, isreplicatedShop);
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

	public bool Update(Size objSize)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "" + Conversions.ToString(objSize.SizeID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objSize.ActivityLog.SQLType = "UPDATE";
			objSize.ActivityLog.TableName = "";
			objSize.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objSize.ActivityLog, sqlTransaction);
			objSize.ActivityLog.FormAction = "Update";
			UtilityDAL.BuildActivityLog(objSize.ActivityLog, sqlTransaction);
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

	public bool Deleted(PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DataTable dataTable = new DataTable();
		try
		{
			string selectCommandText = "SELECT pcheck_id, status FROM tblPhysicalInventoryChecks   WHERE pcheck_id =(SELECT max(pcheck_id) as pCheckID  FROM tblPhysicalInventoryChecks  WHERE shop_id='" + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + "' AND status ='Open') AND shop_id = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count == 1)
			{
				int num = Conversions.ToInteger(dataTable.Rows[0]["pcheck_id"]);
				selectCommandText = "DELETE FROM tblPhysicalInventoryItems  WHERE shop_id = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " AND pcheck_id = " + Conversions.ToString(num);
				string commandText = selectCommandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				objPhysicalInventoryChecks.ActivityLog.SQLType = "DELETE";
				objPhysicalInventoryChecks.ActivityLog.TableName = "tblPhysicalInventoryItems";
				objPhysicalInventoryChecks.ActivityLog.SQL = selectCommandText;
				UtilityDAL.BuildSQLLog(objPhysicalInventoryChecks.ActivityLog, sqlTransaction);
				selectCommandText = "DELETE FROM tblPhysicalInventoryChecks  WHERE shop_id = " + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " AND pcheck_id = " + Conversions.ToString(num);
				string commandText2 = selectCommandText;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				objPhysicalInventoryChecks.ActivityLog.SQLType = "DELETE";
				objPhysicalInventoryChecks.ActivityLog.TableName = "tblPhysicalInventoryChecks";
				objPhysicalInventoryChecks.ActivityLog.SQL = selectCommandText;
				UtilityDAL.BuildSQLLog(objPhysicalInventoryChecks.ActivityLog, sqlTransaction);
				objPhysicalInventoryChecks.PCheckID = num;
				DeleteFiles(objPhysicalInventoryChecks);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					DeleteRFIDS(sqlTransaction, objPhysicalInventoryChecks);
				}
			}
			objPhysicalInventoryChecks.ActivityLog.FormAction = "Delete";
			objPhysicalInventoryChecks.ActivityLog.LogRef = Conversions.ToString(objPhysicalInventoryChecks.PCheckID);
			objPhysicalInventoryChecks.ActivityLog.RefType = "PCheck ID";
			UtilityDAL.BuildActivityLog(objPhysicalInventoryChecks.ActivityLog, sqlTransaction);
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
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString());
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

	public DataTable GetExistingPhysicalInventory(int intShopId, [Optional][DateTimeConstant(0L)] DateTime dt)
	{
		try
		{
			string text = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? "SELECT 0 AS ID, case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], " : "SELECT 0 AS ID, tblDefProducts.Product_number AS [Product Code], ");
			text = text + " tblDefProducts.item_name AS [Product Name],   tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Combination,  case when tbldefproducts.pur_con_factor <>0 then cast(floor(tblPhysicalInventoryItems.System_Quantity/tbldefproducts.pur_con_factor) as decimal(18,0))  else 0 end as [System Qty in Packs]  ,case when tbldefproducts.pur_con_factor <>0 then tblPhysicalInventoryItems.System_Quantity%tbldefproducts.pur_con_factor else tblPhysicalInventoryItems.System_Quantity end as [System Qty in Units],  tblPhysicalInventoryItems.System_Quantity As [System Qty],  case when tbldefproducts.pur_con_factor <>0 then cast(floor(tblPhysicalInventoryItems.Physical_Quantity/tbldefproducts.pur_con_factor) as decimal(18,0))  else 0 end as [Physical Qty in Packs]  ,case when tbldefproducts.pur_con_factor <>0 then tblPhysicalInventoryItems.Physical_Quantity%tbldefproducts.pur_con_factor else tblPhysicalInventoryItems.Physical_Quantity end as [Physical Qty in Units],  tblPhysicalInventoryItems.Physical_Quantity AS [Physical Qty],  tblPhysicalInventoryItems.Physical_Quantity - tblPhysicalInventoryItems.System_Quantity AS [Qty Difference],  tblShopProductInventory.quantity AS Curr_System_inv,  tblPhysicalInventoryItems.charged_to AS [Charge To],  Isnull(PriceInfo.product_price,0) AS Rate,   (Isnull(tblPhysicalInventoryItems.Physical_Quantity,0) - Isnull(tblPhysicalInventoryItems.System_Quantity,0)) * Isnull(PriceInfo.product_price,0) AS Amount,  tblPhysicalInventoryItems.comments AS Remarks, tblPhysicalInventoryItems.Product_Item_ID,  tblDefProducts.Product_number, tblPhysicalInventoryChecks.pcheck_id,   tblPhysicalInventoryItems.pcheck_items_id, '' AS actionType, 0 AS Action  , isnull(RFIDProduct,0) As RFIDProduct  FROM tblDefSizes  INNER JOIN tblDefProducts  INNER JOIN tblPhysicalInventoryItems   INNER JOIN tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id   AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id   INNER JOIN tblProductItem ON tblPhysicalInventoryItems.Product_Item_ID = tblProductItem.Product_Item_ID   ON tblDefProducts.product_id = tblProductItem.Product_ID   INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id   ON tblDefSizes.size_id = tblProductItem.Size_ID   INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id   LEFT OUTER JOIN tblShopProductInventory ON tblPhysicalInventoryItems.Product_Item_ID = tblShopProductInventory.Product_Item_ID AND tblPhysicalInventoryItems.shop_id = tblShopProductInventory.shop_id  LEFT OUTER JOIN (SELECT     product_price, start_date, end_date, product_item_id  FROM tblDefProductPrice WHERE (start_date <= '" + Strings.Format(dt, "yyyy-MM-dd") + "' ) AND   (end_date >= '" + Strings.Format(dt, "yyyy-MM-dd") + "' OR end_date IS NULL)) PriceInfo   ON tblPhysicalInventoryItems.Product_Item_ID = PriceInfo.product_item_id  WHERE tblPhysicalInventoryChecks.status = 'Open'   AND tblDefProducts.status = 1   AND tblPhysicalInventoryChecks.shop_id = " + Conversions.ToString(intShopId) + " AND tblDefProductPrice.end_date IS NULL   ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code,   tblDefCombinitions.sort_order, tblDefCombinitions.field_code";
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

	public DataTable GetAllProducts(string strLineItemsList, int ShopID)
	{
		try
		{
			string text = "SELECT tblProductItem.Product_Item_ID, ";
			text = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? (text + " case when tbldeflineitems.isassortmentenabled='1' then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], ") : (text + "tblDefProducts.Product_number AS [Product Code], "));
			text = text + " tblDefProducts.item_name AS [Product Name],  tblDefSizes.field_name As [Size],  tblDefCombinitions.field_name AS Colour,case when isnull(tbldefproducts.pur_con_factor,0) >0 then cast(floor(ISNULL(tblShopProductInventory.quantity, 0)/isnull(tbldefproducts.pur_con_factor,0)) as decimal(18,0)) else 0 end as [System Qty In Packs],case when isnull(tbldefproducts.pur_con_factor,0) >0 then ISNULL(tblShopProductInventory.quantity, 0)%isnull(tbldefproducts.pur_con_factor,0) else ISNULL(tblShopProductInventory.quantity, 0) end as [System Qty In Units],  ISNULL(tblShopProductInventory.quantity, 0) As [System Qty],  Convert(numeric(12,4), 0) as [Phys Qty in packs],Convert(numeric(12,4), 0) as [Phys Qty In Units],Convert(numeric(12,4), 0) AS [Physical Qty], tblShopProductInventory.quantity * - 1 AS [Qty Difference], tblShopProductInventory.quantity as [Curr_System_inv],  'PhyInv Wastage' AS [Charge To], tblDefProductPrice.product_price As [Rate],  ROUND(((tblShopProductInventory.quantity * - 1) * tblDefProductPrice.product_price), 2) AS Amount,  ' ' AS Remarks, tblProductItem.Product_Item_ID AS Expr1, tblDefProducts.Product_number [Product No],  0 as pcheck_id, Cast('0' AS numeric(10, 0)) as pcheck_items_id,'Add' as actionType  , 0 As Action, isnull(RFIDProduct,0) RFIDProduct FROM tblShopProductInventory INNER JOIN tblDefCombinitions  INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON  tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON  tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProductPrice ON  tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN tblDefProducts ON  tblProductItem.Product_ID = tblDefProducts.product_id  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE tblDefProducts.line_item_id IN (" + strLineItemsList + ")  AND tblDefProducts.status = 1  AND tblShopProductInventory.shop_id =  " + Conversions.ToString(ShopID) + " AND tblDefProductPrice.end_date IS NULL  ORDER BY tblDefProducts.Product_number,tblDefCombinitions.field_name,tblDefSizes.field_name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetAllProductsByProductItemID(int ProductItemID, int ShopID)
	{
		try
		{
			string text = "SELECT tblProductItem.Product_Item_ID, ";
			text = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? (text + "tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code], ") : (text + "tblDefProducts.Product_number AS [Product Code], "));
			text = text + " tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Colour,    isnull(tblShopProductInventory.quantity,0) AS [System Qty], convert(numeric(12,4), '1') AS [Physical Qty], 1 - isnull(tblShopProductInventory.quantity,0) AS [Qty Difference],  'PhyInv Wastage' AS [Charge To], tblDefProductPrice.product_price AS Rate,   ROUND((isnull(tblShopProductInventory.quantity, 0) * - 1) * tblDefProductPrice.product_price, 2) AS Amount, ' ' AS Remarks,   tblProductItem.Product_Item_ID AS Expr1, tblDefProducts.Product_number AS [Product No], 0 AS pcheck_id, CAST('0' AS numeric(10, 0))   AS pcheck_items_id, 'Add' AS actionType, 0 AS Action  FROM         tblDefProductPrice INNER JOIN     tblDefCombinitions INNER JOIN   tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id ON   tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID LEFT OUTER JOIN  (Select * from tblShopProductInventory where shop_id = " + Conversions.ToString(ShopID) + ")tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID RIGHT OUTER JOIN   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE tblDefProducts.status = 1  AND tblProductItem.Product_Item_ID = " + Conversions.ToString(ProductItemID) + " AND tblDefProductPrice.end_date IS NULL  ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public void DeleteFiles(PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		checked
		{
			try
			{
				string text = Conversions.ToString(objPhysicalInventoryChecks.PCheckID) + "_" + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + "_001";
				string[] files = Directory.GetFiles(objPhysicalInventoryChecks.SessionPath);
				int num = files.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(files[num2].Substring(files[num2].LastIndexOf("\\") + 1, Strings.Len(text)), text, TextCompare: true) == 0)
					{
						if (!Directory.Exists(objPhysicalInventoryChecks.SessionPath.Substring(0, objPhysicalInventoryChecks.SessionPath.LastIndexOf("\\")) + "\\PhysicalSessionBackup"))
						{
							Directory.CreateDirectory(objPhysicalInventoryChecks.SessionPath.Substring(0, objPhysicalInventoryChecks.SessionPath.LastIndexOf("\\")) + "\\PhysicalSessionBackup");
						}
						File.Move(files[num2], objPhysicalInventoryChecks.SessionPath.Substring(0, objPhysicalInventoryChecks.SessionPath.LastIndexOf("\\")) + "\\PhysicalSessionBackup\\" + files[num2].Substring(files[num2].LastIndexOf("\\") + 1));
					}
					num2++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	public DataTable GetClosingStockByDate(int intShopId, DateTime dtStockDate, bool blnDoNotUpdateSelectedProducts = false)
	{
		DataTable result = default(DataTable);
		try
		{
			DataTable dataTable = new DataTable();
			bool flag = true;
			bool flag2 = false;
			string selectCommandText = "SELECT max(Check_Date) as Check_Date FROM tblPhysicalInventoryChecks  WHERE Shop_ID = " + Conversions.ToString(intShopId) + " AND Status = 'Close'";
			DataTable dataTable2 = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable2);
			DateTime dateTime = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["Check_Date"]))) ? Conversions.ToDate(dataTable2.Rows[0]["Check_Date"]) : DateTime.MinValue);
			DateTime dateTime2 = default(DateTime);
			if (DateTime.Compare(dateTime, DateTime.MinValue) != 0)
			{
				flag2 = true;
				dateTime2 = dateTime;
				selectCommandText = "SELECT pcheck_id FROM tblPhysicalInventoryChecks  WHERE (shop_id = " + Conversions.ToString(intShopId) + ") AND (check_date = Convert(DateTime, '" + Strings.Format(dateTime2, "dd-MMM-yyyy HH:mm:ss") + "', 108))";
				long num = Conversions.ToLong(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, selectCommandText, null));
				if (DateTime.Compare(dateTime2.Date, dtStockDate) == 0)
				{
					bool flag3 = true;
					selectCommandText = "SELECT tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryItems.Physical_Quantity AS ClosingStock, tblDefProductPrice.product_price FROM tblDefProducts INNER JOIN  tblDefProductCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON  tblDefProductCombinitions.product_combinition_id = tblProductItem.Product_Combinition_ID ON  tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN tblPhysicalInventoryItems ON tblProductItem.Product_Item_ID = tblPhysicalInventoryItems.Product_Item_ID WHERE (tblPhysicalInventoryItems.pcheck_id = " + Conversions.ToString(num) + ") AND (tblDefProducts.status = 1) AND  AND (tblPhysicalInventoryItems.shop_id =  " + Conversions.ToString(intShopId) + " ) AND ((start_date <= CONVERT(DATETIME, '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + "', 108)) AND (end_date >= CONVERT(DATETIME, '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + "', 108) OR end_date IS NULL))  ORDER BY tblPhysicalInventoryItems.Product_Item_ID ";
				}
				else if (DateTime.Compare(dateTime2, dtStockDate) > 0)
				{
					flag2 = false;
					selectCommandText = "SELECT config_value From tblRCMSConfiguration WHERE (config_name = 'BUSINESS_START_DATE')";
					DateTime dateTime3 = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, selectCommandText, null));
					if (DateTime.Compare(dateTime3, DateTime.MinValue) != 0)
					{
						dateTime2 = dateTime3;
					}
					else
					{
						flag = false;
					}
				}
			}
			else
			{
				flag2 = false;
				selectCommandText = "SELECT config_value From tblRCMSConfiguration WHERE (config_name = 'BUSINESS_START_DATE')";
				DateTime dateTime3 = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, selectCommandText, null));
				if (DateTime.Compare(dateTime3, DateTime.MinValue) != 0)
				{
					dateTime2 = dateTime3;
				}
				else
				{
					flag = false;
				}
			}
			if (!flag)
			{
				result = null;
				return result;
			}
			if (flag2 & (DateTime.Compare(dtStockDate, dateTime2) >= 0))
			{
				selectCommandText = "SELECT tblShopProductInventory.shop_id, tblShopProductInventory.Product_Item_ID, ISNULL(tblShopProductInventory.Closing_Inv, 0) + ISNULL(Production.Production, 0) + ISNULL(SI.STockIn, 0) - ISNULL(SO.STockOut, 0) + ISNULL(S_Adjustment.Adjustment, 0) - ISNULL(S.Sales, 0) + ISNULL(R.SaleReturns, 0) AS ClosingStock FROM tblShopProductInventory LEFT OUTER JOIN (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_date BETWEEN CONVERT (DATETIME , '" + Strings.Format(dateTime2, "dd-MMMM-yyyy") + " 23:59:59' , 108) AND CONVERT (DATETIME , '" + Strings.Format(dtStockDate, "dd-MMMM-yyyy") + " 23:59:59' , 108)) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id = " + Conversions.ToString(intShopId) + ")) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItems.dispatch_quantity), 0) - ISNULL(SUM(ChildStrs.ChildStrQty), 0) AS STockOut FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id LEFT OUTER JOIN (SELECT tblStrChain.str_id AS ParentStrID, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, SUM(tblStrItems.dispatch_quantity) AS ChildStrQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblStrChain ON tblStrs.str_id = tblStrChain.next_str_id WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') GROUP BY tblStrChain.str_id, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID) ChildStrs ON tblStrItems.str_id = ChildStrs.ParentStrID AND tblStrItems.Product_Item_ID = ChildStrs.Product_Item_ID WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT (DATETIME , '" + Strings.Format(dateTime2, "dd-MMM-yyyy") + " 23:59:59' , 108) AND CONVERT (DATETIME , '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + " 23:59:59' , 108)) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + Conversions.ToString(intShopId) + ")) SO ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID LEFT OUTER JOIN (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj), 0) AS Adjustment FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID ";
				if (global::Utility.Utility.gblnDataLogEntry)
				{
					selectCommandText += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
				}
				selectCommandText = selectCommandText + " WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT(DATETIME, '" + Strings.Format(dateTime2, "dd-MMM-yyyy") + "', 108) AND CONVERT(DATETIME, '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + "', 108)) GROUP BY tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + Conversions.ToString(intShopId) + ")) S_Adjustment ON tblShopProductInventory.Product_Item_ID = S_Adjustment.Product_Item_ID AND tblShopProductInventory.shop_id = S_Adjustment.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE CONVERT(DATETIME, tblSales.sale_date, 108) BETWEEN Convert(DateTime, '" + Strings.Format(dateTime2, "dd-MMM-yyyy") + " 23:59:59', 108)  AND Convert(DateTime, '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + " 23:59:59', 108) AND (tblSalesLineItems.is_return_item = 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + Conversions.ToString(intShopId) + ")) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE CONVERT(DateTime, tblSales.sale_date, 108) BETWEEN Convert(DateTime, '" + Strings.Format(dateTime2, "dd-MMM-yyyy") + " 23:59:59', 108)  AND Convert(DateTime, '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + " 23:59:59', 108) AND (tblSalesLineItems.is_return_item <> 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + Conversions.ToString(intShopId) + ")) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production FROM tblProductionInventory WHERE (transaction_date BETWEEN CONVERT (DATETIME , '" + Strings.Format(dateTime2, "dd-MMM-yyyy") + " 23:59:59' , 108) AND CONVERT (DATETIME , '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + " 23:59:59' , 108)) GROUP BY shop_id , Product_Item_ID HAVING (shop_id = " + Conversions.ToString(intShopId) + ")) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID WHERE tblShopProductInventory.shop_id = " + Conversions.ToString(intShopId);
				selectCommandText = "SELECT   RTRIM(ClosingStockInfo.Product_Item_ID) as Product_Item_ID, ClosingStockInfo.ClosingStock, PriceInfo.product_price, PriceInfo.start_date, PriceInfo.end_date  FROM (" + selectCommandText + ") as ClosingStockInfo  LEFT OUTER JOIN  (SELECT product_price, start_date, end_date, product_item_id FROM tblDefProductPrice  WHERE (end_date IS NULL)) PriceInfo  ON  ClosingStockInfo.Product_Item_ID = PriceInfo.product_item_id";
			}
			else
			{
				selectCommandText = "SELECT tblShopProductInventory.shop_id, tblShopProductInventory.Product_Item_ID, ISNULL(Production.Production, 0) + ISNULL(SI.STockIn, 0) - ISNULL(SO.STockOut, 0)  + ISNULL(S_Adjustment.Adjustment, 0) - ISNULL(S.Sales, 0) + ISNULL(R.SaleReturns, 0) AS ClosingStock FROM tblShopProductInventory LEFT OUTER JOIN (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_date BETWEEN CONVERT (DATETIME , '" + Strings.Format(dateTime2, "dd-MMM-yyyy") + " 23:59:59' , 108) AND CONVERT (DATETIME , '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + " 23:59:59' , 108)) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id = " + Conversions.ToString(intShopId) + ")) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItems.dispatch_quantity), 0) - ISNULL(SUM(ChildStrs.ChildStrQty), 0) AS STockOut FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id LEFT OUTER JOIN (SELECT tblStrChain.str_id AS ParentStrID, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, SUM(tblStrItems.dispatch_quantity) AS ChildStrQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblStrChain ON tblStrs.str_id = tblStrChain.next_str_id WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') GROUP BY tblStrChain.str_id, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID) ChildStrs ON tblStrItems.str_id = ChildStrs.ParentStrID AND tblStrItems.Product_Item_ID = ChildStrs.Product_Item_ID WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT (DATETIME , '" + Strings.Format(dateTime2, "dd-MMM-yyyy") + " 23:59:59' , 108) AND CONVERT (DATETIME , '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + " 23:59:59' , 108)) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + Conversions.ToString(intShopId) + ")) SO ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID LEFT OUTER JOIN (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj), 0) AS Adjustment FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID ";
				if (global::Utility.Utility.gblnDataLogEntry)
				{
					selectCommandText += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
				}
				selectCommandText = selectCommandText + " WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT(DATETIME, '" + Strings.Format(dateTime2, "dd-MMM-yyyy") + " 23:59:59', 108) AND CONVERT(DATETIME, '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + "', 108)) GROUP BY tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + Conversions.ToString(intShopId) + ")) S_Adjustment ON tblShopProductInventory.Product_Item_ID = S_Adjustment.Product_Item_ID AND tblShopProductInventory.shop_id = S_Adjustment.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE CONVERT(DateTime, tblSales.sale_date, 108) BETWEEN Convert(DateTime, '" + Strings.Format(dateTime2, "dd-MMM-yyyy") + " 23:59:59', 108) AND Convert(DateTime, '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + " 23:59:59', 108) AND (tblSalesLineItems.is_return_item = 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + Conversions.ToString(intShopId) + ")) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE CONVERT(DateTime, tblSales.sale_date, 108) BETWEEN Convert(DateTime, '" + Strings.Format(dateTime2, "dd-MMM-yyyy") + " 23:59:59', 108)  AND Convert(DateTime, '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + " 23:59:59', 108) AND (tblSalesLineItems.is_return_item <> 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + Conversions.ToString(intShopId) + ")) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production FROM tblProductionInventory WHERE (transaction_date BETWEEN CONVERT (DATETIME , '" + Strings.Format(dateTime2, "dd-MMM-yyyy") + " 23:59:59' , 108) AND CONVERT (DATETIME , '" + Strings.Format(dtStockDate, "dd-MMM-yyyy") + " 23:59:59' , 108)) GROUP BY shop_id , Product_Item_ID HAVING (shop_id = " + Conversions.ToString(intShopId) + ")) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID WHERE tblShopProductInventory.shop_id = " + Conversions.ToString(intShopId);
				selectCommandText = "SELECT  RTRIM(ClosingStockInfo.Product_Item_ID) as Product_Item_ID, ClosingStockInfo.ClosingStock, PriceInfo.product_price, PriceInfo.start_date, PriceInfo.end_date  FROM (" + selectCommandText + ") as ClosingStockInfo  LEFT OUTER JOIN  (SELECT product_price, start_date, end_date, product_item_id FROM tblDefProductPrice  WHERE (end_date IS NULL)) PriceInfo  ON  ClosingStockInfo.Product_Item_ID = PriceInfo.product_item_id";
			}
			dataTable = new DALReports().GetDataTable(selectCommandText);
			result = dataTable;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			SqlDataAdapter sqlDataAdapter = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public void GetRetailAndCostPrice(PhysicalInventoryItems objPhyInvItems)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = "SELECT Isnull(tblDefProductPrice.product_price,0) as Product_Price, Isnull(tblProductItem.[Avg_Cost_Price],0) As cost_price  FROM tblProductItem INNER JOIN tblDefProductPrice ON tblProductItem.product_item_id = tblDefProductPrice.product_item_id WHERE (tblDefProductPrice.end_date IS NULL) AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(objPhyInvItems.ProductItemID) + ")";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			objPhyInvItems.CostPrice = Conversions.ToInteger(dataTable.Rows[0]["cost_price"]);
			objPhyInvItems.ProductPrice = Conversions.ToInteger(dataTable.Rows[0]["product_price"]);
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

	public void ImplementPhysicalAudit(PhysicalInventoryChecks objPhyInvChecks, SqlTransaction trans, DateTime dtCurrentPhysicalAuditDate, int CurrentPhysicalID = 0, bool isDataLogEntry = false)
	{
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				DataTable dataTable = new DataTable();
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
				string strSql = "SELECT     vpi.Product_Item_ID AS product_item_id , isnull(vpi.physical_quantity,0) as physical_quantity   FROM         tblPhysicalInventoryItems AS vpi  WHERE not exists  (SELECT product_item_id FROM tblshopproductinventory WHERE shop_id = " + Conversions.ToString(objPhyInvChecks.ShopID) + " and product_Item_iD = vpi.product_Item_iD) AND vpi.pcheck_id = " + Conversions.ToString(objPhyInvChecks.PCheckID) + " AND vpi.shop_id = " + Conversions.ToString(objPhyInvChecks.ShopID);
				DataTable dataTable2 = new DALReports().GetDataTable(strSql, trans);
				Application.DoEvents();
				Application.DoEvents();
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmPhysicalAudit", dataTable2.Rows.Count, "Inserting Values in Shop Product Inventory");
				frmProgressBar_Dynamic2.Show();
				long RecrodAffected;
				foreach (DataRow row in dataTable2.Rows)
				{
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					if (!global::Utility.Utility.gblnDataLogEntry)
					{
						strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert Into tblShopProductInventory  (Shop_ID, Product_Item_ID, Quantity, Closing_Inv) VALUES (" + Conversions.ToString(objPhyInvChecks.ShopID), ", "), row["product_item_id"]), ", 0, "), row["physical_quantity"]), ")"));
					}
					else
					{
						long num = new DALReports().GetMaxID("tblShopProductInventory", "shop_inventory_id", objPhyInvChecks.ShopID, trans);
						strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Insert Into tblShopProductInventory  (shop_inventory_id , Shop_ID, Product_Item_ID, Quantity, Closing_Inv) VALUES (" + Conversions.ToString(num), " , "), Conversions.ToString(objPhyInvChecks.ShopID)), ", "), row["product_item_id"]), ", 0, "), row["physical_quantity"]), ")"));
					}
					string commandText = strSql;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("IF NOT EXISTS(SELECT * FROM tblShopProductInventory WHERE Product_Item_Id = ", row["product_item_id"]), " AND Shop_Id = "), objPhyInvChecks.ShopID), ") BEGIN "), strSql), " END"));
					if (!isDataLogEntry)
					{
						objPhyInvChecks.ActivityLog.SQLType = "INSERT";
						objPhyInvChecks.ActivityLog.TableName = "tblShopProductInventory";
						objPhyInvChecks.ActivityLog.SQL = strSql;
						UtilityDAL.BuildSQLLog(objPhyInvChecks.ActivityLog, trans);
					}
				}
				frmProgressBar_Dynamic2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
				strSql = "SELECT MAX(Check_Date) AS Check_Date  FROM tblPhysicalInventoryChecks  WHERE Shop_ID = " + Conversions.ToString(objPhyInvChecks.ShopID) + " AND Status = 'Close'";
				object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
				DateTime dateTime = ((objectValue != null) ? Conversions.ToDate(objectValue) : DateTime.MinValue);
				if (DateTime.Compare(dateTime, DateTime.MinValue) != 0)
				{
					bool flag2 = true;
					DateTime t = dateTime;
					if (DateTime.Compare(t, dtCurrentPhysicalAuditDate) == 0)
					{
						return;
					}
					t = t.AddDays(1.0);
				}
				else
				{
					bool flag2 = false;
					strSql = "SELECT config_value FROM tblRCMSConfiguration  WHERE (config_name = 'BUSINESS_START_DATE')";
					DateTime dateTime2 = Conversions.ToDate(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
					if (DateTime.Compare(dateTime2, DateTime.MinValue) == 0)
					{
						return;
					}
					DateTime t = dateTime2;
				}
				strSql = "exec SP_Get_Item_MultipleShops '" + Strings.Format(objPhyInvChecks.CheckDate, "dd-MMM-yyyy hh:mm:ss tt") + "' , '" + Conversions.ToString(objPhyInvChecks.ShopID) + "' , '1','All' ";
				DataTable dataTable3 = new DALReports().GetDataTable(strSql, trans);
				strSql = "SELECT     tblPhysicalInventoryItems.Product_Item_ID  FROM         tblPhysicalInventoryChecks INNER JOIN tblPhysicalInventoryItems ON tblPhysicalInventoryChecks.pcheck_id = tblPhysicalInventoryItems.pcheck_id and  tblPhysicalInventoryChecks.shop_id = tblPhysicalInventoryItems.shop_id  WHERE     (tblPhysicalInventoryChecks.shop_id = " + Conversions.ToString(objPhyInvChecks.ShopID) + ") AND (tblPhysicalInventoryChecks.status = N'Open') ";
				DataTable dataTable4 = new DALReports().GetDataTable(strSql, trans);
				if (dataTable4.Constraints.Contains("PK_SKUID"))
				{
					dataTable4.Constraints.Remove("PK_SKUID");
					dataTable4.Constraints.Clear();
				}
				dataTable4.Constraints.Add("PK_SKUID", dataTable4.Columns["Product_Item_ID"], primaryKey: true);
				Application.DoEvents();
				Application.DoEvents();
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmPhysicalAudit", dataTable3.Rows.Count, "Executing SP");
				frmProgressBar_Dynamic2.Show();
				if (dataTable3.Rows.Count - dataTable4.Rows.Count > 0)
				{
					DataTable dataTable5 = objPhyInvChecks.DetailTable.Clone();
					if (!dataTable5.Columns.Contains("Product_Price"))
					{
						dataTable5.Columns.Add("Product_Price", typeof(double));
					}
					if (!dataTable5.Columns.Contains("Cost_Price"))
					{
						dataTable5.Columns.Add("Cost_Price", typeof(double));
					}
					foreach (DataRow row2 in dataTable3.Rows)
					{
						bool flag3 = false;
						Application.DoEvents();
						Application.DoEvents();
						frmProgressBar_Dynamic2.PB.Value++;
						if (dataTable4.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Product_Item_ID = ", row2["Product_Item_ID"]))).Length > 0)
						{
							flag3 = true;
						}
						else if (!flag3)
						{
							DataRow dataRow3 = dataTable5.NewRow();
							dataRow3["System Qty"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["ClosingQty"])), 0, RuntimeHelpers.GetObjectValue(row2["ClosingQty"])));
							dataRow3["Physical Qty"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["ClosingQty"])), 0, RuntimeHelpers.GetObjectValue(row2["ClosingQty"])));
							dataRow3["Remarks"] = "";
							dataRow3["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(row2["Product_Item_ID"]);
							drPrice = dtPrices.Rows.Find(RuntimeHelpers.GetObjectValue(row2["Product_Item_ID"]));
							if (drPrice != null)
							{
								dataRow3["Product_Price"] = RuntimeHelpers.GetObjectValue(drPrice["Product_Price"]);
								dataRow3["cost_price"] = RuntimeHelpers.GetObjectValue(drPrice["cost_price"]);
							}
							else
							{
								dataRow3["Product_Price"] = 0;
								dataRow3["cost_price"] = 0;
							}
							dataTable5.Rows.Add(dataRow3);
							flag3 = false;
						}
					}
					if (!dataTable5.Columns.Contains("Shop_ID"))
					{
						dataTable5.Columns.Add("Shop_ID", typeof(int), Conversions.ToString(objPhyInvChecks.ShopID));
					}
					if (!dataTable5.Columns.Contains("Display_Item"))
					{
						dataTable5.Columns.Add("Display_Item", typeof(int), "0");
					}
					else
					{
						dataTable5.Columns["Display_Item"].Expression = "0";
					}
					dataTable5.Columns["pcheck_id"].Expression = Conversions.ToString(Interaction.IIf(CurrentPhysicalAuditID == 0, objPhyInvChecks.PCheckID, CurrentPhysicalAuditID));
					if (flag)
					{
						DataTable dataTable6 = dataTable5.Clone();
						int maxID = new DALReports().GetMaxID("tblphysicalinventoryitems", "pcheck_items_id", objPhyInvChecks.ShopID, trans);
						DataColumn dataColumn = new DataColumn();
						dataColumn.ColumnName = "AutoID";
						dataColumn.DataType = typeof(int);
						dataColumn.AutoIncrement = true;
						dataColumn.AutoIncrementSeed = maxID;
						dataColumn.AutoIncrementStep = 1L;
						if (!dataTable6.Columns.Contains("AutoID"))
						{
							dataTable6.Columns.Add(dataColumn);
						}
						dataTable6.Merge(dataTable5, preserveChanges: true, MissingSchemaAction.AddWithKey);
						dataTable5 = dataTable6;
					}
					SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(trans.Connection, SqlBulkCopyOptions.FireTriggers, trans);
					sqlBulkCopy.DestinationTableName = "tblphysicalinventoryitems";
					if (flag)
					{
						sqlBulkCopy.ColumnMappings.Add("AutoID", "pcheck_items_id");
					}
					sqlBulkCopy.ColumnMappings.Add("pcheck_id", "pcheck_id");
					sqlBulkCopy.ColumnMappings.Add("Shop_ID", "shop_id");
					sqlBulkCopy.ColumnMappings.Add("Product_Item_ID", "Product_Item_ID");
					sqlBulkCopy.ColumnMappings.Add("[System Qty]", "System_Quantity");
					sqlBulkCopy.ColumnMappings.Add("[Physical Qty]", "Physical_Quantity");
					sqlBulkCopy.ColumnMappings.Add("Remarks", "comments");
					sqlBulkCopy.ColumnMappings.Add("Display_Item", "Display_Item");
					sqlBulkCopy.ColumnMappings.Add("Product_Price", "Product_price");
					sqlBulkCopy.ColumnMappings.Add("Cost_Price", "cost_price");
					try
					{
						sqlBulkCopy.BulkCopyTimeout = 90000;
						sqlBulkCopy.BatchSize = 1;
						sqlBulkCopy.WriteToServer(dataTable5);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						throw ex4;
					}
					finally
					{
						sqlBulkCopy.Close();
					}
				}
				frmProgressBar_Dynamic2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
				if ((objPhyInvChecks.PCheckID == 0) & (CurrentPhysicalAuditID > 0))
				{
					objPhyInvChecks.PCheckID = (int)CurrentPhysicalAuditID;
				}
				strSql = " UPDATE tblshopproductinventory SET closing_inv = physical_quantity, quantity = quantity + (physical_quantity - system_quantity) FROM tblshopproductinventory INNER JOIN  tblphysicalinventoryitems ON tblshopproductinventory.product_item_id = tblphysicalinventoryitems.product_item_id AND tblshopproductinventory.shop_id = tblphysicalinventoryitems.shop_id AND  tblshopproductinventory.shop_id = " + Conversions.ToString(objPhyInvChecks.ShopID) + " And pCheck_id = " + Conversions.ToString(objPhyInvChecks.PCheckID);
				string commandText2 = strSql;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				if (!isDataLogEntry)
				{
					objPhyInvChecks.ActivityLog.SQLType = "UPDATE";
					objPhyInvChecks.ActivityLog.TableName = "tblshopproductinventory";
					objPhyInvChecks.ActivityLog.SQL = strSql;
					UtilityDAL.BuildSQLLog(objPhyInvChecks.ActivityLog, trans);
					UpdateShopWastage(objPhyInvChecks, objPhyInvChecks.CheckDate, trans);
				}
				else
				{
					UpdateShopWastage(objPhyInvChecks, objPhyInvChecks.CheckDate, trans, isDataLogEntry);
				}
				strSql = "UPDATE tblPhysicalInventoryChecks  SET status = 'Close', SyncDate = getdate()  WHERE shop_id = " + Conversions.ToString(objPhyInvChecks.ShopID) + " And pCheck_id = " + Conversions.ToString(objPhyInvChecks.PCheckID);
				string commandText3 = strSql;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
				if (!isDataLogEntry)
				{
					objPhyInvChecks.ActivityLog.SQLType = "UPDATE";
					objPhyInvChecks.ActivityLog.TableName = "tblPhysicalInventoryChecks";
					objPhyInvChecks.ActivityLog.SQL = strSql;
					UtilityDAL.BuildSQLLog(objPhyInvChecks.ActivityLog, trans);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").ToString().ToUpper(), "TRUE", TextCompare: true) == 0 && objPhyInvChecks.dtScannedRFIDs != null && objPhyInvChecks.dtScannedRFIDs.Rows.Count > 0)
				{
					ImplementRFIDS(trans, objPhyInvChecks);
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
			finally
			{
				SqlDataAdapter sqlDataAdapter = null;
				frmProgressBar_Dynamic2.Dispose();
			}
		}
	}

	public bool UpdateShopWastage(PhysicalInventoryChecks objPhyInvChecks, DateTime dtCheckDate, SqlTransaction trans, bool isDataLogEntry = false)
	{
		try
		{
			string strSql = "SELECT wastage_id FROM tblDefWastages  WHERE field_name ='PhyInv Wastage'";
			DataTable dataTable = new DALReports().GetDataTable(strSql, trans);
			int num;
			if (dataTable.Rows.Count > 0)
			{
				num = Conversions.ToInteger(dataTable.Rows[0][0]);
			}
			else
			{
				strSql = "INSERT INTO tblDefWastages (Field_Code, Field_Name) values ('123', 'PhyInv Wastage') Select Ident_Current('tblDefWastages') select ident_current('tblDefWastages')";
				num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
				strSql = "INSERT INTO tblDefWastages (wastage_id , Field_Code, Field_Name) values (" + Conversions.ToString(num) + " ,'123', 'PhyInv Wastage') Select Ident_Current('tblDefWastages')";
				if (!isDataLogEntry)
				{
					objPhyInvChecks.ActivityLog.SQLType = "INSERT";
					objPhyInvChecks.ActivityLog.TableName = "tblDefWastages";
					objPhyInvChecks.ActivityLog.SQL = strSql;
					UtilityDAL.BuildSQLLog(objPhyInvChecks.ActivityLog, trans);
				}
			}
			strSql = "INSERT INTO tblShopWastageDetails (Shop_ID, wastage_id, Product_Item_ID, Dated, Qty, Comments) select " + Conversions.ToString(objPhyInvChecks.ShopID) + "," + Conversions.ToString(num) + ", Product_item_ID ,'" + Strings.Format(dtCheckDate, "yyyy-MM-dd hh:mm:ss tt") + "' , System_Quantity - Physical_Quantity ,  'Physical Audit Wastage Dated " + Conversions.ToString(dtCheckDate) + "' from  tblphysicalInventoryItems where pcheck_ID = " + Conversions.ToString(objPhyInvChecks.PCheckID) + " and Shop_id = " + Conversions.ToString(objPhyInvChecks.ShopID) + " and System_Quantity - Physical_Quantity  <> 0";
			string commandText = strSql;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			strSql = "INSERT INTO tblShopWastageDetails (Shop_ID, wastage_id, Product_Item_ID, Dated, Qty, Comments) select " + Conversions.ToString(objPhyInvChecks.ShopID) + "," + Conversions.ToString(num) + ", Product_item_ID ,'" + Strings.Format(dtCheckDate, "yyyy-MM-dd  hh:mm:ss tt") + "' , System_Quantity - Physical_Quantity ,  'Physical Audit Wastage Dated " + Conversions.ToString(dtCheckDate) + "' from  tblphysicalInventoryItems where pcheck_ID = " + Conversions.ToString(objPhyInvChecks.PCheckID) + " and Shop_id = " + Conversions.ToString(objPhyInvChecks.ShopID) + " and System_Quantity - Physical_Quantity  <> 0";
			if (!isDataLogEntry)
			{
				objPhyInvChecks.ActivityLog.SQLType = "INSERT";
				objPhyInvChecks.ActivityLog.TableName = "tblShopWastageDetails";
				objPhyInvChecks.ActivityLog.SQL = strSql;
				UtilityDAL.BuildSQLLog(objPhyInvChecks.ActivityLog, trans);
			}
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
		bool result = default(bool);
		return result;
	}

	public DataSet DisplayPhysicalInvDifference(int intShopId, string strSelectLineItemIds, DataTable dtRecords)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable("Inv_Difference");
		DataSet dataSet = new DataSet();
		DataTable dataTable3 = new DataTable("Not_In_Shop");
		DataTable dataTable4 = new DataTable("Not_In_PhyAudit");
		DataColumn column = new DataColumn("Product_Item_Id");
		DataColumn column2 = new DataColumn("Product Code");
		DataColumn column3 = new DataColumn("System Qty", typeof(double));
		DataColumn column4 = new DataColumn("Shop Qty", typeof(double));
		DataColumn column5 = new DataColumn("Difference", typeof(double));
		DataColumn column6 = new DataColumn("Product_Item_Id");
		DataColumn column7 = new DataColumn("Product Code");
		DataColumn column8 = new DataColumn("Product_Item_Id");
		DataColumn column9 = new DataColumn("Product Code");
		dataTable2.Columns.Add(column);
		dataTable2.Columns.Add(column2);
		dataTable2.Columns.Add(column3);
		dataTable2.Columns.Add(column4);
		dataTable2.Columns.Add(column5);
		dataTable3.Columns.Add(column6);
		dataTable3.Columns.Add(column7);
		dataTable4.Columns.Add(column8);
		dataTable4.Columns.Add(column9);
		try
		{
			string text = "SELECT tblProductItem.Product_Item_ID, ";
			text = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? (text + "tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code], ") : (text + "tblDefProducts.Product_number AS [Product Code], "));
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("tblDefProducts.item_name AS prodname, tblDefSizes.field_code , tblDefCombinitions.field_name AS combname,  tblShopProductInventory.quantity FROM tblShopProductInventory INNER JOIN tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID   RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id   WHERE ", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSelectLineItemIds.Trim(), "", TextCompare: true) != 0, " tblDefProducts.line_item_id IN (" + strSelectLineItemIds + ") ", " tblShopProductInventory.shop_id = " + Conversions.ToString(intShopId))), " AND tblDefProducts.status = 1   "), " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code")));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			foreach (DataRow row in dtRecords.Rows)
			{
				DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product_item_id = ", row["Product_Item_Id"])));
				if (array.Length > 0)
				{
					DataRow dataRow2 = dataTable2.NewRow();
					dataRow2["Product_Item_Id"] = RuntimeHelpers.GetObjectValue(row["Product_Item_Id"]);
					dataRow2["Product Code"] = RuntimeHelpers.GetObjectValue(row["Product Code"]);
					dataRow2["System Qty"] = RuntimeHelpers.GetObjectValue(row["System Qty"]);
					dataRow2["Shop Qty"] = RuntimeHelpers.GetObjectValue(array[0]["quantity"]);
					dataRow2["Difference"] = checked(Conversions.ToInteger(row["System Qty"]) - Conversions.ToInteger(array[0]["quantity"]));
					dataTable2.Rows.Add(dataRow2);
				}
				else
				{
					DataRow dataRow3 = dataTable3.NewRow();
					dataRow3["Product_Item_Id"] = RuntimeHelpers.GetObjectValue(row["Product_Item_Id"]);
					dataRow3["Product Code"] = RuntimeHelpers.GetObjectValue(row["Product Code"]);
					dataTable3.Rows.Add(dataRow3);
				}
			}
			foreach (DataRow row2 in dataTable.Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["Product_Item_Id"])))
				{
					DataRow[] array2 = dtRecords.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product_item_id = ", row2["Product_Item_Id"])));
					if (array2.Length <= 0)
					{
						DataRow dataRow5 = dataTable4.NewRow();
						dataRow5["Product_Item_Id"] = RuntimeHelpers.GetObjectValue(row2["Product_Item_Id"]);
						dataRow5["Product Code"] = RuntimeHelpers.GetObjectValue(row2["Product Code"]);
						dataTable4.Rows.Add(dataRow5);
					}
				}
			}
			dataSet.Tables.Add(dataTable2);
			dataSet.Tables.Add(dataTable3);
			dataSet.Tables.Add(dataTable4);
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
		return dataSet;
	}

	public bool ReIndexShop(DataTable dtPhyInvItems, int intShopId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = string.Empty;
			foreach (DataRow row in dtPhyInvItems.Rows)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("select quantity from tblShopProductInventory  Where shop_id = " + Conversions.ToString(intShopId), " and product_item_id = "), row["product_item_id"]));
				DataRow dataRow2 = new DALReports().ReturnDataRow(text, sqlTransaction);
				double num = ((dataRow2 == null) ? 0.0 : Conversions.ToDouble(dataRow2[0]));
				if (num != Math.Round(Conversions.ToDouble(row["System Qty"]), 2))
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Update tblShopProductInventory set  quantity = ", row["System Qty"]), " Where shop_id = "), intShopId), " and product_item_id = "), row["product_item_id"]));
					string commandText = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				}
			}
			PhysicalInventoryChecks physicalInventoryChecks = new PhysicalInventoryChecks();
			physicalInventoryChecks.ActivityLog.SQLType = "UPDATE";
			physicalInventoryChecks.ActivityLog.TableName = "tblShopProductInventory";
			physicalInventoryChecks.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(physicalInventoryChecks.ActivityLog, sqlTransaction);
			physicalInventoryChecks.ActivityLog.FormAction = "Shop Re-Index";
			UtilityDAL.BuildActivityLog(physicalInventoryChecks.ActivityLog, sqlTransaction);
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static DateTime GetPhysicalAuditDate(int intShopId)
	{
		try
		{
			string commandText = "SELECT check_date FROM tblPhysicalInventoryChecks  WHERE status = 'Open'  AND shop_id = " + Conversions.ToString(intShopId);
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (objectValue == null)
			{
				return DateTime.Today.Date;
			}
			return Conversions.ToDate(objectValue);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool CanImplementPhysicalAudit(int intShopID)
	{
		try
		{
			string commandText = "SELECT config_value FROM tblShopConfiguration  WHERE config_name = 'physical_audit_implement' AND shop_id = " + Conversions.ToString(intShopID);
			return Conversions.ToBoolean(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetClosingStockByDate_SP_Stock(int intShopId, DateTime dtStockDate)
	{
		DataTable result = default(DataTable);
		try
		{
			DataTable records = new AtsInventorySnapshotDal().GetRecords(Conversions.ToDate(Conversions.ToString(dtStockDate.Date) + " 11:59:59 PM"), intShopId, " tblDefProductPrice.end_date Is Null", "PhyAudit");
			result = records;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public DataTable GetAllProductsFromSearchLoader(string WhereString, int ShopID)
	{
		try
		{
			string text = "SELECT tblProductItem.Product_Item_ID, ";
			text = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? (text + "tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code], ") : (text + "tblDefProducts.Product_number AS [Product Code], "));
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" tblDefProducts.item_name AS [Product Name],  tblDefSizes.field_name As [Size],  tblDefCombinitions.field_name AS Colour,case when tbldefproducts.pur_con_factor >0 then round(ISNULL(tblShopProductInventory.quantity, 0)/tbldefproducts.pur_con_factor,0,1)  else 0 end as [System Qty in Packs]  ,case when tbldefproducts.pur_con_factor >0 then ISNULL(tblShopProductInventory.quantity, 0)%tbldefproducts.pur_con_factor else ISNULL(tblShopProductInventory.quantity, 0) end as [System Qty in Units], ISNULL(tblShopProductInventory.quantity, 0) As [System Qty],  Convert(numeric(12,4), 0) AS [Phy Qty in Pack],Convert(numeric(12,4), 0) AS [Phy Qty in units],Convert(numeric(12,4), 0) AS [Physical Qty], tblShopProductInventory.quantity * - 1 AS [Qty Difference],tblShopProductInventory.quantity as [Curr_System_inv],  'PhyInv Wastage' AS [Charge To], tblDefProductPrice.product_price As [Rate],  ROUND(((tblShopProductInventory.quantity * - 1) * tblDefProductPrice.product_price), 2) AS Amount,  ' ' AS Remarks, tblProductItem.Product_Item_ID AS Expr1, tblDefProducts.Product_number [Product No],  0 as pcheck_id, Cast('0' AS numeric(10, 0)) as pcheck_items_id,'Add' as actionType  , 0 As Action, isnull(RFIDProduct,0) RFIDProduct FROM tblShopProductInventory INNER JOIN tblDefCombinitions  INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON  tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON  tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProductPrice ON  tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN tblDefProducts ON  tblProductItem.Product_ID = tblDefProducts.product_id  WHERE tblDefProducts.status = 1  AND tblShopProductInventory.shop_id =  " + Conversions.ToString(ShopID), " AND tblDefProductPrice.end_date IS NULL "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(WhereString.Trim(), "AND tblDefProductPrice.end_date Is Null", TextCompare: true) == 0, "", " AND " + WhereString)), " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code ")));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public static bool GetLineItemAttribute(string ProductCode)
	{
		try
		{
			string strSql = "SELECT line_item_id FROM tblDefProducts  WHERE Product_Code = '" + ProductCode + "' ";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			DataRow dataRow2 = default(DataRow);
			if (dataRow != null)
			{
				strSql = "SELECT IsAssortmentEnabled FROM tbldeflineitems  WHERE line_item_id = " + dataRow[0].ToString() + " ";
				dataRow2 = new DALReports().ReturnDataRow(strSql);
			}
			if (dataRow2 != null)
			{
				return Conversions.ToBoolean(dataRow2[0]);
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

	public bool PhysicalAudit(DateTime physicalAuditDate, int shopID, SqlTransaction trans, SecurityUser gObjUserInfo, double ExchangeRate, bool isDataLogEntry = false)
	{
		bool result = default(bool);
		try
		{
			string strSql = "select Pcheck_ID as  [PhyAud ID] from tblphysicalInventoryChecks where shop_id = " + Conversions.ToString(shopID) + " and status <> 'Close'";
			DataTable dataTable = new DALReports().GetDataTable(strSql, trans);
			if (dataTable.Rows.Count > 0)
			{
				result = false;
				return result;
			}
			if (isSameDayPhysicalAudit(physicalAuditDate, shopID))
			{
				result = true;
				return result;
			}
			bool implementPhysicalAudit = true;
			string text = "";
			PhysicalInventoryChecks objPhysicalInventoryChecks = new PhysicalInventoryChecks();
			PhysicalInventoryChecks physicalInventoryChecks = objPhysicalInventoryChecks;
			physicalInventoryChecks.ShopID = shopID;
			if (!(physicalAuditDate.ToString().Contains("11:59:59 PM") | physicalAuditDate.ToString().Contains("23:59:59")))
			{
				physicalInventoryChecks.CheckDate = Conversions.ToDate(Conversions.ToString(physicalAuditDate) + " 11:59:59 PM");
			}
			else
			{
				physicalInventoryChecks.CheckDate = physicalAuditDate;
			}
			physicalInventoryChecks.ActivityLog.ShopID = gObjUserInfo.ShopInfo.ShopID;
			physicalInventoryChecks = null;
			if (!IsValidateForSave(objPhysicalInventoryChecks))
			{
				throw new Exception("Physical Audit  Date must be greater than last physical date");
			}
			if (!IsValidForImplementation(ref objPhysicalInventoryChecks))
			{
				throw new Exception("There is already a Physical Audit for the Specified date or any dispatched STR of this shop is pending on Receiving Shop.");
			}
			bool fromAudit = false;
			DataTable dataTable2 = IsValidateForOpenStrsAtReceiveShop(ref objPhysicalInventoryChecks, ref fromAudit);
			if (dataTable2.Rows.Count > 0)
			{
				bool result2 = false;
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("Res_Audit_ReceiveShop").ToString(), out result2);
				if (result2)
				{
					throw new Exception("STRs pending to receive.. Physical Audit can not be Implemented");
				}
				string strSql2 = "exec SP_Get_Item_MultipleShops '" + Strings.Format(physicalAuditDate, "dd-MMM-yyyy hh:mm:ss tt") + "' , '" + Conversions.ToString(gObjUserInfo.ShopInfo.ShopID) + "' , '1','All' ";
				DataTable dataTable3 = new DALReports().GetDataTable(strSql2);
				DataColumn column = new DataColumn("pcheck_id", Type.GetType("System.Int64"));
				DataColumn column2 = new DataColumn("pcheck_items_id", Type.GetType("System.Int64"));
				DataColumn column3 = new DataColumn("Remarks", Type.GetType("System.String"));
				DataColumn column4 = new DataColumn("Charge To", Type.GetType("System.String"));
				DataColumn column5 = new DataColumn("Physical Qty", Type.GetType("System.Double"));
				dataTable3.Columns.Add(column);
				dataTable3.Columns.Add(column2);
				dataTable3.Columns.Add(column3);
				dataTable3.Columns.Add(column4);
				dataTable3.Columns.Add(column5);
				dataTable3.Columns[3].ColumnName = "System Qty";
				dataTable3.Columns["Physical Qty"].Expression = "[System Qty]";
				DataTable dataTable4 = dataTable3;
				List<PhysicalInventoryItems> list = new List<PhysicalInventoryItems>();
				List<PhysicalInventoryItems> list2 = new List<PhysicalInventoryItems>();
				PhysicalInventoryChecks physicalInventoryChecks2 = new PhysicalInventoryChecks();
				PhysicalInventoryChecks physicalInventoryChecks3 = physicalInventoryChecks2;
				physicalInventoryChecks3.ShopID = shopID;
				physicalInventoryChecks3.UserID = gObjUserInfo.UserID;
				if (!(physicalAuditDate.ToString().Contains("11:59:59 PM") | physicalAuditDate.ToString().Contains("23:59:59")))
				{
					physicalInventoryChecks3.CheckDate = Conversions.ToDate(Conversions.ToString(physicalAuditDate) + " 11:59:59 PM");
				}
				else
				{
					physicalInventoryChecks3.CheckDate = physicalAuditDate;
				}
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					physicalInventoryChecks3.ExchanageRate = ExchangeRate;
				}
				physicalInventoryChecks3.DetailTable = dataTable3;
				physicalInventoryChecks3.PhysicalInvItemsList = list;
				physicalInventoryChecks3.ImplementPhysicalAudit = implementPhysicalAudit;
				physicalInventoryChecks3.SessionPath = string.Empty;
				physicalInventoryChecks3.ActivityLog.ShopID = gObjUserInfo.ShopInfo.ShopID;
				physicalInventoryChecks3.ActivityLog.ScreenTitle = "Physical Audit";
				physicalInventoryChecks3.ActivityLog.LogGroup = "Shop Activities";
				physicalInventoryChecks3.ActivityLog.UserID = gObjUserInfo.UserID;
				physicalInventoryChecks3 = null;
				foreach (DataRow row in dataTable3.Rows)
				{
					PhysicalInventoryItems physicalInventoryItems = new PhysicalInventoryItems();
					physicalInventoryItems.ShopID = gObjUserInfo.ShopInfo.ShopID;
					physicalInventoryItems.ProductItemID = Conversions.ToInteger(row[0]);
					physicalInventoryItems.SystemQuantity = Conversions.ToDouble(row[3]);
					physicalInventoryItems.PhysicalQuantity = Conversions.ToDouble(row[3]);
					physicalInventoryItems.Amount = Conversions.ToDouble(row[4]);
					physicalInventoryItems.ChargedTo = string.Empty;
					physicalInventoryItems.Comments = string.Empty;
					physicalInventoryItems.PCheckID = 0;
					physicalInventoryItems.PCheckItemsID = 0L;
					list.Add(physicalInventoryItems);
					physicalInventoryItems.Flag = "Add";
				}
				if (text == null)
				{
					physicalInventoryChecks2.PhyCheckIdsList = "";
				}
				else
				{
					physicalInventoryChecks2.PhyCheckIdsList = text;
				}
				strSql2 = "  if exists (select * from sys.triggers where name = 'PhysicalAudit_insert')  begin  alter table tblphysicalinventoryitems disable trigger PhysicalAudit_insert  end";
				string commandText = strSql2;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				if (Add(physicalInventoryChecks2, trans, isReplicatedShop: false, isDataLogEntry))
				{
					result = true;
					return result;
				}
			}
			else
			{
				string strSql3 = "exec SP_Get_Item_MultipleShops '" + Strings.Format(physicalAuditDate, "dd-MMM-yyyy hh:mm:ss tt") + "' , '" + Conversions.ToString(gObjUserInfo.ShopInfo.ShopID) + "' , '1','All' ";
				DataTable dataTable5 = new DALReports().GetDataTable(strSql3);
				DataColumn column6 = new DataColumn("pcheck_id", Type.GetType("System.Int64"));
				DataColumn column7 = new DataColumn("pcheck_items_id", Type.GetType("System.Int64"));
				DataColumn column8 = new DataColumn("Remarks", Type.GetType("System.String"));
				DataColumn column9 = new DataColumn("Charge To", Type.GetType("System.String"));
				DataColumn column10 = new DataColumn("Physical Qty", Type.GetType("System.Double"));
				dataTable5.Columns.Add(column6);
				dataTable5.Columns.Add(column7);
				dataTable5.Columns.Add(column8);
				dataTable5.Columns.Add(column9);
				dataTable5.Columns.Add(column10);
				dataTable5.Columns[3].ColumnName = "System Qty";
				dataTable5.Columns["Physical Qty"].Expression = "[System Qty]";
				DataTable dataTable6 = dataTable5;
				List<PhysicalInventoryItems> list3 = new List<PhysicalInventoryItems>();
				List<PhysicalInventoryItems> list4 = new List<PhysicalInventoryItems>();
				PhysicalInventoryChecks physicalInventoryChecks4 = new PhysicalInventoryChecks();
				PhysicalInventoryChecks physicalInventoryChecks5 = physicalInventoryChecks4;
				physicalInventoryChecks5.ShopID = shopID;
				physicalInventoryChecks5.UserID = gObjUserInfo.UserID;
				if (!(physicalAuditDate.ToString().Contains("11:59:59 PM") | physicalAuditDate.ToString().Contains("23:59:59")))
				{
					physicalInventoryChecks5.CheckDate = Conversions.ToDate(Conversions.ToString(physicalAuditDate) + " 11:59:59 PM");
				}
				else
				{
					physicalInventoryChecks5.CheckDate = physicalAuditDate;
				}
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					physicalInventoryChecks5.ExchanageRate = ExchangeRate;
				}
				physicalInventoryChecks5.DetailTable = dataTable5;
				physicalInventoryChecks5.PhysicalInvItemsList = list3;
				physicalInventoryChecks5.ImplementPhysicalAudit = implementPhysicalAudit;
				physicalInventoryChecks5.SessionPath = string.Empty;
				physicalInventoryChecks5.ActivityLog.ShopID = gObjUserInfo.ShopInfo.ShopID;
				physicalInventoryChecks5.ActivityLog.ScreenTitle = "Physical Audit";
				physicalInventoryChecks5.ActivityLog.LogGroup = "Shop Activities";
				physicalInventoryChecks5.ActivityLog.UserID = gObjUserInfo.UserID;
				physicalInventoryChecks5 = null;
				foreach (DataRow row2 in dataTable5.Rows)
				{
					PhysicalInventoryItems physicalInventoryItems2 = new PhysicalInventoryItems();
					physicalInventoryItems2.ShopID = gObjUserInfo.ShopInfo.ShopID;
					physicalInventoryItems2.ProductItemID = Conversions.ToInteger(row2[0]);
					physicalInventoryItems2.SystemQuantity = Conversions.ToDouble(row2[3]);
					physicalInventoryItems2.PhysicalQuantity = Conversions.ToDouble(row2[3]);
					physicalInventoryItems2.Amount = Conversions.ToDouble(row2[4]);
					physicalInventoryItems2.ChargedTo = string.Empty;
					physicalInventoryItems2.Comments = string.Empty;
					physicalInventoryItems2.PCheckID = 0;
					physicalInventoryItems2.PCheckItemsID = 0L;
					list3.Add(physicalInventoryItems2);
					physicalInventoryItems2.Flag = "Add";
				}
				if (text == null)
				{
					physicalInventoryChecks4.PhyCheckIdsList = "";
				}
				else
				{
					physicalInventoryChecks4.PhyCheckIdsList = text;
				}
				strSql3 = "  if exists (select * from sys.triggers where name = 'PhysicalAudit_insert')  begin  alter table tblphysicalinventoryitems disable trigger PhysicalAudit_insert  end";
				string commandText2 = strSql3;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				if (Add(physicalInventoryChecks4, trans, isReplicatedShop: false, isDataLogEntry))
				{
					result = true;
					return result;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			string commandText3 = "  if exists (select * from sys.triggers where name = 'PhysicalAudit_insert')  begin  alter table tblphysicalinventoryitems enable trigger PhysicalAudit_insert  end";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
		}
		return result;
	}

	public bool InsertRFIDS(SqlTransaction trans, PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		string text = "";
		checked
		{
			try
			{
				if (objPhysicalInventoryChecks.dtScannedRFIDs != null)
				{
					int num = objPhysicalInventoryChecks.dtScannedRFIDs.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objPhysicalInventoryChecks.dtScannedRFIDs.Rows[num2]["Status"].ToString(), "New", TextCompare: true) == 0)
						{
							text = "Insert into tblAuditRFID (RFID,ProductItemId,TransactionDate,AuditID,ShopID,Flag,PreviousLocationID)  Values ('" + objPhysicalInventoryChecks.dtScannedRFIDs.Rows[num2]["RFID"].ToString() + "'," + objPhysicalInventoryChecks.dtScannedRFIDs.Rows[num2]["ProductItemId"].ToString() + ",'" + Strings.Format(objPhysicalInventoryChecks.CheckDate, "yyyy/MM/dd hh:m:ss tt") + "'," + Conversions.ToString(objPhysicalInventoryChecks.PCheckID) + "," + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + "," + objPhysicalInventoryChecks.dtScannedRFIDs.Rows[num2]["Flag"].ToString() + "," + objPhysicalInventoryChecks.dtScannedRFIDs.Rows[num2]["PreviousLocationID"].ToString() + ")";
							string commandText = text;
							long RecrodAffected = 0L;
							Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
							objPhysicalInventoryChecks.ActivityLog.SQLType = "Insert";
							objPhysicalInventoryChecks.ActivityLog.TableName = "tblAuditRFID";
							objPhysicalInventoryChecks.ActivityLog.SQL = text;
							UtilityDAL.BuildSQLLog(objPhysicalInventoryChecks.ActivityLog, trans);
						}
						num2++;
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
	}

	public bool ImplementRFIDS(SqlTransaction trans, PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		string text = "";
		checked
		{
			try
			{
				string text2 = " Select RFID,ProductItemId,isnull(ShopId,0) as PreviousLocationID from tblProductRFID where ShopId=" + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + "";
				DataTable dataTable = new DataTable("MissingRFIDs");
				dataTable = new DALReports().GetDataTable(text2.ToString());
				foreach (DataRow row in dataTable.Rows)
				{
					DataRow[] array = objPhysicalInventoryChecks.dtScannedRFIDs.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("RFID='", row["RFID"]), "'")));
					if (array.Length > 0)
					{
						row.Delete();
						continue;
					}
					text = "Insert into tblAuditRFID (RFID,ProductItemId,TransactionDate,AuditID,ShopID,Flag,PreviousLocationID)  Values ('" + row["RFID"].ToString() + "'," + row["ProductItemId"].ToString() + ",'" + Strings.Format(objPhysicalInventoryChecks.CheckDate, "yyyy/MM/dd hh:m:ss tt") + "'," + Conversions.ToString(objPhysicalInventoryChecks.PCheckID) + "," + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + ",-1," + row["PreviousLocationID"].ToString() + ")";
					string commandText = text;
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
					objPhysicalInventoryChecks.ActivityLog.SQLType = "Insert";
					objPhysicalInventoryChecks.ActivityLog.TableName = "tblAuditRFID";
					objPhysicalInventoryChecks.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objPhysicalInventoryChecks.ActivityLog, trans);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Update tblProductRFID set ShopId=-3,DocumentID= " + Conversions.ToString(objPhysicalInventoryChecks.PCheckID), ", DocumentRef='Audit', DocumentShopId="), Conversions.ToString(objPhysicalInventoryChecks.ShopID)), " where RFID='"), row["RFID"]), "'"));
					string commandText2 = text;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected));
					objPhysicalInventoryChecks.ActivityLog.SQLType = "Update";
					objPhysicalInventoryChecks.ActivityLog.TableName = "tblProductRFID";
					objPhysicalInventoryChecks.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objPhysicalInventoryChecks.ActivityLog, trans);
				}
				dataTable.AcceptChanges();
				if (objPhysicalInventoryChecks.dtScannedRFIDs != null)
				{
					string text3 = string.Empty;
					int num = objPhysicalInventoryChecks.dtScannedRFIDs.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(objPhysicalInventoryChecks.dtScannedRFIDs.Rows[num2]["Flag"], 1, TextCompare: true))
						{
							text3 = text3 + ",'" + objPhysicalInventoryChecks.dtScannedRFIDs.Rows[num2]["RFID"].ToString() + "'";
						}
						num2++;
					}
					if (text3.Length > 0)
					{
						text3 = text3.Substring(1, text3.Length - 1);
						text = " Update tblProductRFID set ShopId=" + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + ",DocumentID= " + Conversions.ToString(objPhysicalInventoryChecks.PCheckID) + ", DocumentRef='Audit', DocumentShopId=" + Conversions.ToString(objPhysicalInventoryChecks.ShopID) + " where RFID in (" + text3 + ")";
						string commandText3 = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected));
						objPhysicalInventoryChecks.ActivityLog.SQLType = "Update";
						objPhysicalInventoryChecks.ActivityLog.TableName = "tblProductRFID";
						objPhysicalInventoryChecks.ActivityLog.SQL = text;
						UtilityDAL.BuildSQLLog(objPhysicalInventoryChecks.ActivityLog, trans);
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
	}

	public bool DeleteRFIDS(SqlTransaction trans, PhysicalInventoryChecks objPhysicalInventory)
	{
		string text = "";
		try
		{
			foreach (DataRow row in objPhysicalInventory.dtScannedRFIDs.Rows)
			{
				text = "Delete from tblAuditRFID where AuditID =" + Conversions.ToString(objPhysicalInventory.PCheckID) + " And ShopID= " + Conversions.ToString(objPhysicalInventory.ShopID) + " And RFID='" + row["RFID"].ToString() + "'";
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
				objPhysicalInventory.ActivityLog.SQLType = "Delete";
				objPhysicalInventory.ActivityLog.TableName = "tblAuditRFID";
				objPhysicalInventory.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objPhysicalInventory.ActivityLog, trans);
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Flag"], 0, TextCompare: true))
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Update tblProductRFID set ShopId=", row["PreviousLocationID"]), " "), " where RFID='"), row["RFID"].ToString()), "'"));
					string commandText2 = text;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected));
					objPhysicalInventory.ActivityLog.SQLType = "Update";
					objPhysicalInventory.ActivityLog.TableName = "tblProductRFID";
					objPhysicalInventory.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objPhysicalInventory.ActivityLog, trans);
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

	public static DataTable GetRFIDs(int ShopID, int AuditID)
	{
		try
		{
			string text = " Select RFID,ProductItemId,'Update' as Status,Flag,PreviousLocationID from tblAuditRFID where AuditID=" + Conversions.ToString(AuditID) + " And ShopID=" + Conversions.ToString(ShopID) + "";
			DataTable dataTable = new DataTable("RFIDs");
			return new DALReports().GetDataTable(text.ToString());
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
