using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class PhysicalAuditSessionsDAL
{
	private string strNonExistentProducts;

	private string strCustomerOrginalCode;

	public PhysicalAuditSessionsDAL()
	{
		strNonExistentProducts = "Following products are not defined in system...\r\n\r\n";
	}

	public bool IsValidateForDelete(Product objProduct)
	{
		try
		{
			string commandText = "";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblProductionInventory)");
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

	public bool Add(PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		bool result = default(bool);
		return result;
	}

	public bool Update(Size objSize)
	{
		bool result = default(bool);
		return result;
	}

	public bool Deleted(PhysicalInventoryChecks objPhysicalInventoryChecks)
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
			string text = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		DataTable result = default(DataTable);
		return result;
	}

	public DataTable LoadProductsWithConFactore()
	{
		try
		{
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			strCustomerOrginalCode = "";
			string selectCommandText = "SELECT tblProductItem.product_item_id as ProductItemId, tblDefProducts.Pur_Con_factor as ConvFact, Isnull(RFIDProduct,0) as RFIDProduct FROM tblDefProducts  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID   ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			bool flag = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				selectCommandText = "Select isnull(RFIDShop,0) RFIDShop from tblDefShops where shop_id =" + Conversions.ToString(global::Utility.Utility.gintShopIDforDAL) + "";
				DataRow dataRow = new DALReports().ReturnDataRow(selectCommandText);
				if (dataRow != null)
				{
					flag = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow["RFIDShop"]));
				}
				if (flag)
				{
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "RFIDProduct = 0 ");
					dataTable = filterDataFromDataTable.ToTable();
				}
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

	public bool SaveSession(DataTable dtRecords, string sessionName, int shopID, string sessionType, string STRType = "", int strId = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string empty = string.Empty;
		try
		{
			empty = " insert into tblsessionmaster ( sessionname, shopid, sessiondate, sessionstatus, sessiontype,strtype,TransactionID) values ('" + sessionName.Replace("'", "''") + "', " + Conversions.ToString(shopID) + ", '" + Strings.Format(DateTime.Now, "yyyy-MM-dd hh:mm:ss tt") + "', 'Open', '" + sessionType.Replace("'", "''") + "','" + STRType + "', " + Conversions.ToString(strId) + ") Select Ident_Current('tblsessionmaster')";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
			foreach (DataRow row in dtRecords.Rows)
			{
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" insert into tblsessiondetail (sessionid, shopid, productitemid, quantity, productcode, productname, CostPrice) values  (" + Conversions.ToString(num), ", "), Conversions.ToString(shopID)), ","), row["Product_item_id"]), ", "), row["Quantity"]), ", '"), NewLateBinding.LateGet(row["ProductCode"], null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), " '"), NewLateBinding.LateGet(row["ProductName"], null, "Replace", new object[2] { "'", "''" }, null, null, null)), "', "), Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row["Cost"], ""))), ") "));
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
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
	}

	public bool UpdateSession(DataTable dtRecords, int sessionID, int shopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string empty = string.Empty;
		try
		{
			empty = "delete from tblsessiondetail where shopid = " + Conversions.ToString(shopID) + " and sessionid = " + Conversions.ToString(sessionID) + " ";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
			foreach (DataRow row in dtRecords.Rows)
			{
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" insert into tblsessiondetail (sessionid, shopid, productitemid, quantity, productcode, productname) values (" + Conversions.ToString(sessionID), ", "), Conversions.ToString(shopID)), ","), row["Product_item_id"]), ", "), row["Quantity"]), ", '"), row["ProductCode"].ToString().Replace("'", "''")), "', '"), row["ProductName"].ToString().Replace("'", "''")), "') "));
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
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
	}

	public bool DeleteSession(string SessionIds)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string empty = string.Empty;
		try
		{
			empty = "delete from tblsessiondetail where sessionid in( " + SessionIds + " )";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
			empty = "delete from tblsessionmaster where sessionid in( " + SessionIds + " )";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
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
	}

	public DataTable GetSessions(string sessionType, int shopID, string STRType = "")
	{
		try
		{
			string selectCommandText = "select shopid as [Shop ID], sessionid as [Session ID], sessionname as [Session Name], sessiondate as [Session Date], sessionstatus as [Session Status], sessiontype as [Session Type], convert(bit,0) as [Check] from tblsessionmaster where sessiontype = '" + sessionType + "' and shopid = " + Conversions.ToString(shopID) + " and isnull(STRType,'') = '" + STRType + "' order by sessionid desc";
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public DataTable GetDetailDataSession(int sessionId, int shopId)
	{
		try
		{
			string selectCommandText = "select tblsessiondetail.productitemid as product_item_id, ProductCode, ProductName, Quantity,CostPrice as Cost,0.0 As PackQuantity,0.0 As UnitQuantity,0.0 As ConvFact,Rack_name As  Location,'' As HiddenChanges, '' As ModifyLocation from tblsessiondetail left outer join ( SELECT productitemid ,STUFF((SELECT ', ' + CAST(Rack_name AS VARCHAR(10)) [text()] FROM tblRackAllocation INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = tblRackAllocation.Rack_id and tblDefRacks.Shop_ID =tblRackAllocation.ShopID where ShopID = " + Conversions.ToString(shopId) + " and productitemid = t.productitemid FOR XML PATH(''), TYPE).value('.','NVARCHAR(MAX)'),1,2,' ') Rack_name FROM tblRackAllocation t INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = t.Rack_id where ShopID = " + Conversions.ToString(shopId) + " GROUP BY productitemid)  Rack ON Rack.ProductItemID = tblsessiondetail.ProductItemID  where shopid = " + Conversions.ToString(shopId) + " And sessionid = " + Conversions.ToString(sessionId) + "";
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public DataTable LoadSessions(int sessionID, int shopID)
	{
		try
		{
			string selectCommandText = "select   productcode, productname, sum(quantity), productitemid as product_item_id, costprice as Cost  from tblsessiondetail where shopid = " + Conversions.ToString(shopID) + " and sessionid = " + Conversions.ToString(sessionID) + " group by productcode, productname, productitemid,costprice";
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public int GetSessionCount(string shopId, string status, string UseFor, string STRType = "")
	{
		try
		{
			string empty = string.Empty;
			return Conversions.ToInteger(SQLHelper.ExecuteScaler(commandText: ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(status, "All", TextCompare: true) == 0) ? ("select isnull(count(*), 0) from tblsessionmaster where sessiontype = '" + UseFor + "' and shopid = " + shopId + " and isnull(STRType,'') = '" + STRType + "'") : ("select isnull(count(*), 0) from tblsessionmaster where sessiontype = '" + UseFor + "' and sessionstatus = '" + status + "' and shopid = " + shopId + " and isnull(STRType,'') = '" + STRType + "'")).ToString(), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
	}

	public DataTable ViewSessions(string sessionType, string sessionStatus, int shopId, string STRType = "", int FKId = 0)
	{
		try
		{
			string empty = string.Empty;
			empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sessionStatus, "All", TextCompare: true) != 0) ? ("select sessionid as [Session ID], shopid as [Shop ID], case when (CHARINDEX('~',REVERSE(sessionname )))=0 then sessionname else Left(sessionname ,CHARINDEX('~',sessionname )-1) end as [Session],  sessiondate as [CreationDate], convert(bit,0) as [Check] from tblsessionmaster where sessiontype = '" + sessionType + "' and  sessionstatus = '" + sessionStatus + "'  and shopid = " + Conversions.ToString(shopId) + " and isnull(STRType,'') = '" + STRType + "' and case when (CHARINDEX('~',REVERSE(sessionname )))=0 then 0 else RIGHT(sessionname ,CHARINDEX('~',REVERSE(sessionname ))-1) end = '" + Conversions.ToString(FKId) + "'  order by sessionid desc") : ("select sessionid as [Session ID], shopid as [Shop ID], case when (CHARINDEX('~',REVERSE(sessionname )))=0 then sessionname else Left(sessionname ,CHARINDEX('~',sessionname )-1) end as [Session],  sessiondate as [CreationDate], sessionstatus as [Status] from tblsessionmaster where sessiontype = '" + sessionType + "' and shopid = " + Conversions.ToString(shopId) + "  and isnull(STRType,'') = '" + STRType + "' and case when (CHARINDEX('~',REVERSE(sessionname )))=0 then 0 else RIGHT(sessionname ,CHARINDEX('~',REVERSE(sessionname ))-1) end = '" + Conversions.ToString(FKId) + "' order by sessionid desc"));
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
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

	public bool MergeOpenSessions(string sessionIds, int shopId)
	{
		try
		{
			string empty = string.Empty;
			empty = "update tblsessionmaster set sessionstatus = 'Merge' where sessionid in ( " + sessionIds + " ) and shopid = " + Conversions.ToString(shopId) + "";
			SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool OpenMergedSessions(string sessionIds, int shopId)
	{
		try
		{
			string empty = string.Empty;
			empty = "update tblsessionmaster set sessionstatus = 'Open' where sessionid in ( " + sessionIds + " ) and shopid = " + Conversions.ToString(shopId) + "";
			SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable LoadItemsFromFile_Fast(string strPath)
	{
		int num = 0;
		checked
		{
			try
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				bool flag = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					string strSql = "Select isnull(RFIDShop,0) RFIDShop from tblDefShops where shop_id =" + Conversions.ToString(global::Utility.Utility.gintShopIDforDAL) + "";
					DataRow dataRow = new DALReports().ReturnDataRow(strSql);
					if (dataRow != null)
					{
						flag = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow["RFIDShop"]));
					}
					if (flag)
					{
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "Isnull(RFIDProduct,0) = 0 ");
						dataTable = filterDataFromDataTable.ToTable();
					}
				}
				UniqueConstraint constraint = new UniqueConstraint("Product Code", dataTable.Columns["Product Code"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				string[] array = new string[4];
				DataTable dataTable2 = new DataTable();
				DataColumn column = new DataColumn("Product_Item_Id");
				DataColumn column2 = new DataColumn("ProductCode");
				DataColumn column3 = new DataColumn("ProductName");
				DataColumn column4 = new DataColumn("Quantity", typeof(double));
				DataColumn column5 = new DataColumn("Cost", typeof(double));
				dataTable2.Columns.Add(column);
				dataTable2.Columns.Add(column2);
				dataTable2.Columns.Add(column3);
				dataTable2.Columns.Add(column4);
				dataTable2.Columns.Add(column5);
				string[] array2 = File.ReadAllLines(strPath);
				Application.DoEvents();
				Application.DoEvents();
				int num2 = array2.Length - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					Application.DoEvents();
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[num3], "", TextCompare: true) != 0)
					{
						string[] array3 = array2[num3].Split(',');
						if (array3.Length >= 2 && Versioned.IsNumeric(array3[1]))
						{
							if (array3[0].Contains("-"))
							{
								array = array3[0].Split('-');
							}
							else
							{
								try
								{
									Array.Resize(ref array, 3);
									array[0] = array3[0];
									array[1] = "999";
									array[2] = "999";
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									strNonExistentProducts = strNonExistentProducts + Environment.NewLine + array3[0] + Environment.NewLine;
									ProjectData.ClearProjectError();
									goto IL_0549;
								}
							}
							DataRow dataRow2 = dataTable2.NewRow();
							if (array3[0].Contains("="))
							{
								array3[0] = array3[0].Remove(array3[0].IndexOf("="));
							}
							DataRow dataRow3 = dataTable.Rows.Find(array3[0]);
							if (dataRow3 == null)
							{
								DataRow[] array4;
								try
								{
									array4 = dataTable.Select("[Customer SKU Code]='" + array3[0] + "'");
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									strNonExistentProducts = strNonExistentProducts + Environment.NewLine + array3[0] + Environment.NewLine;
									ProjectData.ClearProjectError();
									goto IL_0549;
								}
								if (array4.Length == 0)
								{
									array4 = dataTable.Select("[Customer SKU Code 2]='" + array3[0] + "'");
									if (array4.Length == 0)
									{
										array4 = dataTable.Select("[Customer SKU Code 3]='" + array3[0] + "'");
									}
									if (array4.Length == 0)
									{
										array4 = dataTable.Select("[Customer SKU Code 4]='" + array3[0] + "'");
									}
									if (array4.Length == 0)
									{
										array4 = dataTable.Select("[Customer SKU Code 5]='" + array3[0] + "'");
									}
								}
								if (array4.Length != 0)
								{
									dataRow3 = array4[0];
								}
							}
							if (dataRow3 != null)
							{
								dataRow2["Product_Item_Id"] = RuntimeHelpers.GetObjectValue(dataRow3["Product Item ID"]);
								dataRow2["ProductCode"] = RuntimeHelpers.GetObjectValue(dataRow3["Product Code"]);
								dataRow2["ProductName"] = RuntimeHelpers.GetObjectValue(dataRow3["Product Name"]);
								dataRow2["Quantity"] = Conversion.Val(array3[1]);
								try
								{
									if (array3.Length == 3 && Versioned.IsNumeric(array3[2]))
									{
										dataRow2["Cost"] = Conversion.Val(array3[2]);
									}
								}
								catch (Exception ex5)
								{
									ProjectData.SetProjectError(ex5);
									Exception ex6 = ex5;
									ProjectData.ClearProjectError();
								}
								dataTable2.Rows.Add(dataRow2);
								num = num3;
							}
							else
							{
								strNonExistentProducts = strNonExistentProducts + Environment.NewLine + array3[0] + Environment.NewLine;
							}
						}
					}
					goto IL_0549;
					IL_0549:
					num3++;
				}
				Application.DoEvents();
				Application.DoEvents();
				return dataTable2;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				throw ex8;
			}
			finally
			{
			}
		}
	}

	public DataTable LoadItemsFromFile_Fast_ForDiscount(string strPath)
	{
		int num = 0;
		checked
		{
			try
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				bool flag = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					string strSql = "Select isnull(RFIDShop,0) RFIDShop from tblDefShops where shop_id =" + Conversions.ToString(global::Utility.Utility.gintShopIDforDAL) + "";
					DataRow dataRow = new DALReports().ReturnDataRow(strSql);
					if (dataRow != null)
					{
						flag = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow["RFIDShop"]));
					}
					if (flag)
					{
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "Isnull(RFIDProduct,0) = 0 ");
						dataTable = filterDataFromDataTable.ToTable();
					}
				}
				string[] array = new string[4];
				DataTable dataTable2 = new DataTable();
				DataColumn column = new DataColumn("Product_Item_Id");
				DataColumn column2 = new DataColumn("ProductCode");
				DataColumn column3 = new DataColumn("ProductName");
				DataColumn column4 = new DataColumn("Quantity", typeof(double));
				DataColumn column5 = new DataColumn("Cost", typeof(double));
				dataTable2.Columns.Add(column);
				dataTable2.Columns.Add(column2);
				dataTable2.Columns.Add(column3);
				dataTable2.Columns.Add(column4);
				dataTable2.Columns.Add(column5);
				string[] array2 = File.ReadAllLines(strPath);
				Application.DoEvents();
				Application.DoEvents();
				int num2 = array2.Length - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					Application.DoEvents();
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[num3], "", TextCompare: true) != 0)
					{
						string[] array3 = array2[num3].Split(',');
						if (Versioned.IsNumeric(array3[1]))
						{
							if (array3[0].Contains("-"))
							{
								array = array3[0].Split('-');
							}
							else
							{
								try
								{
									Array.Resize(ref array, 3);
									array[0] = array3[0];
									array[1] = "999";
									array[2] = "999";
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									strNonExistentProducts = strNonExistentProducts + Environment.NewLine + array3[0] + Environment.NewLine;
									ProjectData.ClearProjectError();
									goto IL_0568;
								}
							}
							if (array3[0].Contains("="))
							{
								array3[0] = array3[0].Remove(array3[0].IndexOf("="));
							}
							DataRow[] array4 = dataTable.Select("[Product Code] like '" + array3[0] + "-%'");
							if (array4.Length < 1)
							{
								array4 = dataTable.Select("[Product Code] = '" + array3[0] + "'");
							}
							DataRow[] array5 = array4;
							for (int i = 0; i < array5.Length; i++)
							{
								DataRow dataRow2 = array5[i];
								if (dataRow2 == null)
								{
									DataRow[] array6;
									try
									{
										array6 = dataTable.Select("[Customer SKU Code] like '" + array3[0] + "%'");
									}
									catch (Exception ex3)
									{
										ProjectData.SetProjectError(ex3);
										Exception ex4 = ex3;
										strNonExistentProducts = strNonExistentProducts + Environment.NewLine + array3[0] + Environment.NewLine;
										ProjectData.ClearProjectError();
										continue;
									}
									if (array6.Length == 0)
									{
										array6 = dataTable.Select("[Customer SKU Code 2] like '" + array3[0] + "%'");
										if (array6.Length == 0)
										{
											array6 = dataTable.Select("[Customer SKU Code 3] like '" + array3[0] + "%'");
										}
										if (array6.Length == 0)
										{
											array6 = dataTable.Select("[Customer SKU Code 4] like '" + array3[0] + "%'");
										}
										if (array6.Length == 0)
										{
											array6 = dataTable.Select("[Customer SKU Code 5] like '" + array3[0] + "%'");
										}
									}
									if (array6.Length != 0)
									{
										dataRow2 = array6[0];
									}
								}
								if (dataRow2 != null)
								{
									DataRow dataRow3 = dataTable2.NewRow();
									dataRow3["Product_Item_Id"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Item ID"]);
									dataRow3["ProductCode"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Code"]);
									dataRow3["ProductName"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Name"]);
									dataRow3["Quantity"] = Conversion.Val(array3[1]);
									try
									{
										if (array3.Length == 3 && Versioned.IsNumeric(array3[2]))
										{
											dataRow3["Cost"] = Conversion.Val(array3[2]);
										}
									}
									catch (Exception ex5)
									{
										ProjectData.SetProjectError(ex5);
										Exception ex6 = ex5;
										ProjectData.ClearProjectError();
									}
									dataTable2.Rows.Add(dataRow3);
								}
								else
								{
									strNonExistentProducts = strNonExistentProducts + Environment.NewLine + array3[0] + Environment.NewLine;
								}
							}
							num = num3;
						}
					}
					goto IL_0568;
					IL_0568:
					num3++;
				}
				Application.DoEvents();
				Application.DoEvents();
				return dataTable2;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				throw ex8;
			}
			finally
			{
			}
		}
	}

	public DataTable LoadItemsFromFile(string strPath)
	{
		int num = 0;
		checked
		{
			try
			{
				string[] array = new string[4];
				DataTable dataTable = new DataTable();
				DataColumn column = new DataColumn("ProductItemId");
				DataColumn column2 = new DataColumn("ProductCode");
				DataColumn column3 = new DataColumn("ProductName");
				DataColumn column4 = new DataColumn("Quantity", typeof(double));
				DataColumn column5 = new DataColumn("Cost", typeof(double));
				dataTable.Columns.Add(column);
				dataTable.Columns.Add(column2);
				dataTable.Columns.Add(column3);
				dataTable.Columns.Add(column4);
				dataTable.Columns.Add(column5);
				string[] array2 = File.ReadAllLines(strPath);
				Application.DoEvents();
				Application.DoEvents();
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmPhysicalAuditSession", array2.Length, "Loading");
				frmProgressBar_Dynamic2.Show();
				int num2 = array2.Length - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					string[] array3 = array2[num3].Split(',');
					if (array3[0].Contains("-"))
					{
						array = array3[0].Split('-');
					}
					else
					{
						array[0] = array3[0];
						array[1] = "999";
						array[2] = "999";
					}
					DataRow dataRow = dataTable.NewRow();
					DataRow productInfo = GetProductInfo(array[0], array[1], array[2]);
					if (productInfo != null)
					{
						dataRow["ProductItemId"] = RuntimeHelpers.GetObjectValue(productInfo[0]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCustomerOrginalCode, "", TextCompare: true) != 0)
						{
							dataRow["ProductCode"] = strCustomerOrginalCode;
						}
						else
						{
							dataRow["ProductCode"] = array3[0];
						}
						dataRow["ProductName"] = RuntimeHelpers.GetObjectValue(productInfo[1]);
						dataRow["Quantity"] = Conversion.Val(array3[1]);
						try
						{
							if (array3.Length == 3 && Versioned.IsNumeric(array3[2]))
							{
								dataRow["Cost"] = Conversion.Val(array3[2]);
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						dataTable.Rows.Add(dataRow);
						num = num3;
					}
					num3++;
				}
				frmProgressBar_Dynamic2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
				return dataTable;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
			finally
			{
			}
		}
	}

	public DataTable LoadSavedSessionData(DataTable dtRecords)
	{
		try
		{
			string[] array = new string[4];
			DataTable dataTable = new DataTable();
			DataColumn column = new DataColumn("ProductItemId");
			DataColumn column2 = new DataColumn("ProductCode");
			DataColumn column3 = new DataColumn("ProductName");
			DataColumn column4 = new DataColumn("Quantity", typeof(double));
			DataColumn column5 = new DataColumn("Cost", typeof(double));
			dataTable.Columns.Add(column);
			dataTable.Columns.Add(column2);
			dataTable.Columns.Add(column3);
			dataTable.Columns.Add(column4);
			dataTable.Columns.Add(column5);
			foreach (DataRow row in dtRecords.Rows)
			{
				if (row[0].ToString().Contains("-"))
				{
					array = row[0].ToString().Split('-');
				}
				else
				{
					array[0] = row[0].ToString();
					array[1] = "999";
					array[2] = "999";
				}
				DataRow dataRow2 = dataTable.NewRow();
				DataRow productInfo = GetProductInfo(array[0], array[1], array[2]);
				if (productInfo != null)
				{
					dataRow2["ProductItemId"] = RuntimeHelpers.GetObjectValue(productInfo[0]);
					dataRow2["ProductCode"] = RuntimeHelpers.GetObjectValue(row[0]);
					dataRow2["ProductName"] = RuntimeHelpers.GetObjectValue(productInfo[1]);
					dataRow2["Quantity"] = RuntimeHelpers.GetObjectValue(row[1]);
					try
					{
						dataRow2["Cost"] = RuntimeHelpers.GetObjectValue(row[2]);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					dataTable.Rows.Add(dataRow2);
				}
			}
			return dataTable;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private DataRow GetProductInfo(string strProductCode, string strSizeCode, string strCombinationCode)
	{
		try
		{
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			strCustomerOrginalCode = "";
			string selectCommandText = "SELECT product_item_id, item_name FROM tblProductItem  INNER JOIN tblDefSizes ON tblProductItem.Size_Id = tblDefSizes.Size_Id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_Id = tblDefCombinitions.Combinition_Id INNER JOIN tblDefProducts ON tblProductItem.Product_Id = tblDefProducts.Product_Id  WHERE tblDefSizes.field_Code = '" + strSizeCode + "' AND tblDefCombinitions.field_Code = '" + strCombinationCode + "' AND tblDefProducts.Product_Code = '" + strProductCode + "'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count == 0)
			{
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsCutomerOldBarcodeEnabled")))
				{
					selectCommandText = " SELECT     tblProductItem.Product_Item_ID, tblDefProducts.item_name, tblDefProducts.Product_code + '-' + tblDefSizes.field_code +  '-' + tblDefCombinitions.field_code Product_Code FROM tblProductItem  INNER JOIN tblDefSizes ON tblProductItem.Size_Id = tblDefSizes.Size_Id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_Id = tblDefCombinitions.Combinition_Id INNER JOIN tblDefProducts ON tblProductItem.Product_Id = tblDefProducts.Product_Id  WHERE  tblProductItem.CustomerSKUCode = '" + strProductCode + "'";
					sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
					sqlDataAdapter.Fill(dataTable2);
					if (dataTable2.Rows.Count == 0)
					{
						strNonExistentProducts = strNonExistentProducts + Environment.NewLine + strProductCode + Environment.NewLine;
						return null;
					}
					strCustomerOrginalCode = dataTable2.Rows[0]["Product_Code"].ToString();
					return dataTable2.Rows[0];
				}
				strNonExistentProducts = strNonExistentProducts + Environment.NewLine + strProductCode + Environment.NewLine;
				return null;
			}
			return dataTable.Rows[0];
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

	public DataTable GetProductsNotIncludedInPhyAudit(int intShopID, string strPath)
	{
		DataTable dataTable = new DataTable();
		try
		{
			string text = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? "SELECT tblProductItem.Product_Item_ID, tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, " : "SELECT tblProductItem.Product_Item_ID, tblDefProducts.Product_number AS ProductCode, ");
			text = text + " tblDefProducts.item_name AS ProductName, 0 As Quantity,0.0 as Cost,0.0 As PackQuantity,0.0 As UnitQuantity,0.0 As ConvFact,Rack_name As  Location,'' As HiddenChanges, '' As ModifyLocation FROM   tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN  tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID  INNER JOIN tblDefSizes On tblDefSizes.size_id = tblProductItem.Size_ID  left outer join ( SELECT productitemid ,STUFF((SELECT ', ' + CAST(Rack_name AS VARCHAR(10)) [text()] FROM tblRackAllocation  INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = tblRackAllocation.Rack_id and tblDefRacks.Shop_ID =tblRackAllocation.ShopID  where ShopID = " + Conversions.ToString(intShopID) + " and productitemid = t.productitemid FOR XML PATH(''), TYPE).value('.','NVARCHAR(MAX)'),1,2,' ') Rack_name FROM  tblRackAllocation t INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = t.Rack_id where ShopID = " + Conversions.ToString(intShopID) + " GROUP BY productitemid)  Rack ON Rack.ProductItemID = tblProductItem.Product_Item_ID   WHERE  tblShopProductInventory.quantity <> 0   AND  tblShopProductInventory.Product_Item_ID not In (  Select tblPhysicalInventoryItems.Product_Item_ID   From tblPhysicalInventoryItems INNER JOIN tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id  Where (tblPhysicalInventoryChecks.status = 'Open') AND  (tblPhysicalInventoryChecks.shop_id =  " + Conversions.ToString(intShopID) + " ))  ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	public void WriteLog(string strPath)
	{
		try
		{
			StreamWriter streamWriter = new StreamWriter(strPath);
			streamWriter.WriteLine(strNonExistentProducts);
			streamWriter.Close();
			if (strNonExistentProducts.Length > 52)
			{
				throw new Exception("Some products are not loaded.Unloaded products can be seen in the following file " + strPath);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string GetPhysicalAuditStatus(int intPCheckId, int intShopId)
	{
		try
		{
			string commandText = "SELECT status FROM tblPhysicalInventoryChecks  WHERE pcheck_id = " + Conversions.ToString(intPCheckId) + " and Shop_ID = " + Conversions.ToString(intShopId);
			string text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, null, TextCompare: true) == 0)
			{
				text = "";
			}
			return text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable LoadItemsFromFile_WithRack(string strPath)
	{
		int num = 0;
		checked
		{
			try
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				bool flag = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					string strSql = "Select isnull(RFIDShop,0) RFIDShop from tblDefShops where shop_id =" + Conversions.ToString(global::Utility.Utility.gintShopIDforDAL) + "";
					DataRow dataRow = new DALReports().ReturnDataRow(strSql);
					if (dataRow != null)
					{
						flag = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow["RFIDShop"]));
					}
					if (flag)
					{
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "Isnull(RFIDProduct,0) = 0 ");
						dataTable = filterDataFromDataTable.ToTable();
					}
				}
				UniqueConstraint constraint = new UniqueConstraint("Product Code", dataTable.Columns["Product Code"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				string[] array = new string[4];
				DataTable dataTable2 = new DataTable();
				DataColumn column = new DataColumn("Product_Item_Id");
				DataColumn column2 = new DataColumn("ProductCode");
				DataColumn column3 = new DataColumn("ProductName");
				DataColumn column4 = new DataColumn("Quantity", typeof(double));
				DataColumn column5 = new DataColumn("FileLocation", typeof(string));
				dataTable2.Columns.Add(column);
				dataTable2.Columns.Add(column2);
				dataTable2.Columns.Add(column3);
				dataTable2.Columns.Add(column4);
				dataTable2.Columns.Add(column5);
				string[] array2 = File.ReadAllLines(strPath);
				Application.DoEvents();
				Application.DoEvents();
				int num2 = array2.Length - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					Application.DoEvents();
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[num3], "", TextCompare: true) != 0)
					{
						string[] array3 = array2[num3].Split(',');
						if (array3.Length >= 2 && Versioned.IsNumeric(array3[1]))
						{
							if (array3[0].Contains("-"))
							{
								array = array3[0].Split('-');
							}
							else
							{
								try
								{
									Array.Resize(ref array, 3);
									array[0] = array3[0];
									array[1] = "999";
									array[2] = "999";
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									strNonExistentProducts = strNonExistentProducts + Environment.NewLine + array3[0] + Environment.NewLine;
									ProjectData.ClearProjectError();
									goto IL_052f;
								}
							}
							DataRow dataRow2 = dataTable2.NewRow();
							if (array3[0].Contains("="))
							{
								array3[0] = array3[0].Remove(array3[0].IndexOf("="));
							}
							DataRow dataRow3 = dataTable.Rows.Find(array3[0]);
							if (dataRow3 == null)
							{
								DataRow[] array4;
								try
								{
									array4 = dataTable.Select("[Customer SKU Code]='" + array3[0] + "'");
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									strNonExistentProducts = strNonExistentProducts + Environment.NewLine + array3[0] + Environment.NewLine;
									ProjectData.ClearProjectError();
									goto IL_052f;
								}
								if (array4.Length == 0)
								{
									array4 = dataTable.Select("[Customer SKU Code 2]='" + array3[0] + "'");
									if (array4.Length == 0)
									{
										array4 = dataTable.Select("[Customer SKU Code 3]='" + array3[0] + "'");
									}
									if (array4.Length == 0)
									{
										array4 = dataTable.Select("[Customer SKU Code 4]='" + array3[0] + "'");
									}
									if (array4.Length == 0)
									{
										array4 = dataTable.Select("[Customer SKU Code 5]='" + array3[0] + "'");
									}
								}
								if (array4.Length != 0)
								{
									dataRow3 = array4[0];
								}
							}
							if (dataRow3 != null)
							{
								dataRow2["Product_Item_Id"] = RuntimeHelpers.GetObjectValue(dataRow3["Product Item ID"]);
								dataRow2["ProductCode"] = RuntimeHelpers.GetObjectValue(dataRow3["Product Code"]);
								dataRow2["ProductName"] = RuntimeHelpers.GetObjectValue(dataRow3["Product Name"]);
								dataRow2["Quantity"] = Conversion.Val(array3[1]);
								try
								{
									if (array3.Length == 3)
									{
										dataRow2["FileLocation"] = array3[2];
									}
								}
								catch (Exception ex5)
								{
									ProjectData.SetProjectError(ex5);
									Exception ex6 = ex5;
									ProjectData.ClearProjectError();
								}
								dataTable2.Rows.Add(dataRow2);
								num = num3;
							}
							else
							{
								strNonExistentProducts = strNonExistentProducts + Environment.NewLine + array3[0] + Environment.NewLine;
							}
						}
					}
					goto IL_052f;
					IL_052f:
					num3++;
				}
				Application.DoEvents();
				Application.DoEvents();
				return dataTable2;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				throw ex8;
			}
			finally
			{
			}
		}
	}
}
