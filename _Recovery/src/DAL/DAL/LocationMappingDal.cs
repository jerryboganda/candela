using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class LocationMappingDal
{
	public DataTable ReturnDataRow(string strSql, SqlTransaction trans = null)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		SqlConnection sqlConnection = ((trans != null) ? trans.Connection : new SqlConnection(SQLHelper.CON_STR));
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = strSql;
			sqlDataAdapter.SelectCommand = sqlCommand;
			sqlDataAdapter.Fill(dataSet);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0];
			}
			return null;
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
			sqlDataAdapter = null;
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			sqlConnection.Dispose();
		}
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "Select isnull(Rack_id,'') As LocationID,Rack_name from tblDefRacks where Shop_ID = " + strCondition + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetProductLocations(string ShopID, string ProductID, string RackIDs)
	{
		try
		{
			string selectCommandText;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(RackIDs.ToString().Trim(), "", TextCompare: true) == 0)
			{
				selectCommandText = "Select isnull(tblRackAllocation.Rack_id,'') As LocationID,tblDefRacks.Rack_name from tblRackAllocation inner join tblDefRacks on  tblDefRacks.Rack_id=tblRackAllocation.Rack_id where tblRackAllocation.ShopID = " + ShopID + " and tblRackAllocation.ProductItemID = " + ProductID + " ";
			}
			else
			{
				selectCommandText = "SELECT        ISNULL(Rack_id, '') AS LocationID, Rack_name FROM  tblDefRacks ";
				selectCommandText = selectCommandText + "WHERE Shop_ID = " + ShopID + " and rack_id in (" + RackIDs + ")";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public bool Save(DataRow[] datarow, LocationMapping LocationMappingModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		LocationMappingModel.ActivityLog = new ActivityLog();
		checked
		{
			try
			{
				int num = datarow.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					string[] array = datarow[num2]["HiddenChanges"].ToString().Split(',');
					if (datarow[num2]["HiddenChanges"].ToString().Split('D').Length - 1 == 0)
					{
						string text = "Delete from tblRackAllocation where ShopID = " + LocationMappingModel.ShopID + " and ProductItemID = " + datarow[num2]["ProductItemID"].ToString() + "";
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null));
						LocationMappingModel.ActivityLog.SQLType = "Delete";
						LocationMappingModel.ActivityLog.TableName = "tblRackAllocation";
						LocationMappingModel.ActivityLog.SQL = text;
						LocationMappingModel.ActivityLog.ShopID = Conversions.ToInteger(LocationMappingModel.ShopID);
						UtilityDAL.BuildSQLLog(LocationMappingModel.ActivityLog, sqlTransaction);
						LocationMappingModel.ActivityLog.FormAction = "Save";
						LocationMappingModel.ActivityLog.LogRef = datarow[num2]["ProductItemID"].ToString();
						LocationMappingModel.ActivityLog.RefType = "Product Item ID";
						UtilityDAL.BuildActivityLog(LocationMappingModel.ActivityLog, sqlTransaction);
						int num5 = array.Length - 1;
						int num6 = 0;
						while (true)
						{
							int num7 = num6;
							num4 = num5;
							if (num7 <= num4)
							{
								string text2 = "INSERT  INTO  tblRackAllocation(Rack_id,ShopID,ProductItemID,EnteredDate,EnteredBy)Values(" + array[num6] + "," + LocationMappingModel.ShopID + "," + datarow[num2]["ProductItemID"].ToString() + ",getDate()," + LocationMappingModel.EnteredBy + ")";
								LocationMappingModel.ActivityLog.SQLType = "INSERT";
								LocationMappingModel.ActivityLog.TableName = "tblRackAllocation";
								LocationMappingModel.ActivityLog.SQL = text2;
								LocationMappingModel.ActivityLog.ShopID = Conversions.ToInteger(LocationMappingModel.ShopID);
								UtilityDAL.BuildSQLLog(LocationMappingModel.ActivityLog, sqlTransaction);
								LocationMappingModel.ActivityLog.FormAction = "Save";
								LocationMappingModel.ActivityLog.LogRef = datarow[num2]["ProductItemID"].ToString();
								LocationMappingModel.ActivityLog.RefType = "Product Item ID";
								UtilityDAL.BuildActivityLog(LocationMappingModel.ActivityLog, sqlTransaction);
								Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text2, null));
								num6++;
								continue;
							}
							break;
						}
					}
					else
					{
						string text2 = "Delete from tblRackAllocation where ShopID = " + LocationMappingModel.ShopID + " and ProductItemID = " + datarow[num2]["ProductItemID"].ToString() + "";
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text2, null));
						LocationMappingModel.ActivityLog.SQLType = "Delete";
						LocationMappingModel.ActivityLog.TableName = "tblRackAllocation";
						LocationMappingModel.ActivityLog.SQL = text2;
						LocationMappingModel.ActivityLog.ShopID = Conversions.ToInteger(LocationMappingModel.ShopID);
						UtilityDAL.BuildSQLLog(LocationMappingModel.ActivityLog, sqlTransaction);
						LocationMappingModel.ActivityLog.FormAction = "Save";
						LocationMappingModel.ActivityLog.LogRef = datarow[num2]["ProductItemID"].ToString();
						LocationMappingModel.ActivityLog.RefType = "Product Item ID";
						UtilityDAL.BuildActivityLog(LocationMappingModel.ActivityLog, sqlTransaction);
					}
					num2++;
				}
				sqlTransaction.Commit();
				return true;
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
				sqlConnection.Close();
			}
		}
	}

	public bool SaveNewLocation(DataTable dtnew, LocationMapping LocationMappingModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		LocationMappingModel.ActivityLog = new ActivityLog();
		checked
		{
			try
			{
				int num = dtnew.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					string text = "";
					string text2 = "";
					string text3 = "";
					object objectValue = RuntimeHelpers.GetObjectValue(dtnew.Rows[num2][0]);
					string[] array = Strings.Split(Conversions.ToString(objectValue), "-", -1, CompareMethod.Text);
					text = array[0];
					if (array.Length == 1)
					{
						text2 = "999";
						text3 = "999";
					}
					else
					{
						text2 = array[1];
						text3 = array[2];
					}
					string text4 = " select Product_Item_ID from tblProductItem";
					text4 += " inner join tblDefProducts on tblproductitem.Product_ID = tblDefProducts.product_id";
					text4 += " Inner Join tblDefSizes on tblProductItem.Size_ID = tblDefSizes.size_id";
					text4 += " Inner Join tblDefCombinitions on tblProductItem.Combinition_id = tblDefCombinitions.combinition_id";
					text4 = text4 + " where tblDefProducts.Product_code ='" + text + "'";
					text4 = text4 + " And tblDefSizes.field_code ='" + text2 + "'";
					text4 = text4 + " AND tblDefCombinitions.field_code ='" + text3 + "'";
					object obj = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text4, null)));
					if (!Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(dtnew.Rows[num2][1] == DBNull.Value, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dtnew.Rows[num2][1], "", TextCompare: true))))
					{
						object obj2 = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("select rack_id from tbldefracks where shop_id = " + LocationMappingModel.ShopID, " and rack_name ='"), dtnew.Rows[num2][1]), "' ");
						object obj3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj2), null)));
						string sQL;
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(obj3, 0, TextCompare: true), Information.IsDBNull(RuntimeHelpers.GetObjectValue(obj3)))))
						{
							string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tbldefracks (shop_id , rack_name , entereddate, enteredby) values (" + LocationMappingModel.ShopID, " , '"), dtnew.Rows[num2][1]), "', getdate(), "), LocationMappingModel.EnteredBy), ")  Declare @newrackid int  select @newrackid=rack_id from tbldefracks where shop_id = "), LocationMappingModel.ShopID), " and rack_name ='"), dtnew.Rows[num2][1]), "' delete from tblRackAllocation where ShopID = "), LocationMappingModel.ShopID), " and productitemid = "), obj), " insert into tblRackAllocation (shopid , Rack_id , productitemid, entereddate, enteredby) values ("), LocationMappingModel.ShopID), "  , @newrackid, "), obj), " ,getdate(), "), LocationMappingModel.EnteredBy), ") Select Ident_Current('tblDefRacks')"));
							obj3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
							sQL = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Insert into tbldefracks (rack_id,shop_id , rack_name , entereddate, enteredby) values (", obj3), ","), LocationMappingModel.ShopID), " , '"), dtnew.Rows[num2][1]), "', getdate(), "), LocationMappingModel.EnteredBy), ")  delete from tblRackAllocation where ShopID = "), LocationMappingModel.ShopID), " and productitemid = "), obj), " insert into tblRackAllocation (shopid , Rack_id , productitemid, entereddate, enteredby) values ("), LocationMappingModel.ShopID), "  , "), obj3), ", "), obj), " ,getutcdate(), "), LocationMappingModel.EnteredBy), ")"));
						}
						else
						{
							string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" delete from tblRackAllocation where ShopID = " + LocationMappingModel.ShopID, " and productitemid = "), obj), " insert into tblRackAllocation (shopid , Rack_id , productitemid, entereddate, enteredby) values ("), LocationMappingModel.ShopID), "  , "), obj3), ", "), obj), " ,getdate(), "), LocationMappingModel.EnteredBy), ") Select Ident_Current('tblDefRacks')"));
							Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
							sQL = commandText;
						}
						LocationMappingModel.ActivityLog.SQLType = "INSERT";
						LocationMappingModel.ActivityLog.TableName = "tblRackAllocation";
						LocationMappingModel.ActivityLog.SQL = sQL;
						LocationMappingModel.ActivityLog.ShopID = Conversions.ToInteger(LocationMappingModel.ShopID);
						UtilityDAL.BuildSQLLog(LocationMappingModel.ActivityLog, sqlTransaction);
						LocationMappingModel.ActivityLog.FormAction = "Save";
						LocationMappingModel.ActivityLog.LogRef = Conversions.ToString(obj);
						LocationMappingModel.ActivityLog.RefType = "Product Item ID";
						UtilityDAL.BuildActivityLog(LocationMappingModel.ActivityLog, sqlTransaction);
					}
					num2++;
				}
				sqlTransaction.Commit();
				return true;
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
				sqlConnection.Close();
			}
		}
	}

	public DataTable CriteriaBasedData(string ShopID, string WhereClause)
	{
		try
		{
			string selectCommandText = "Select tblproductitem.product_item_id As [ProductItemID], Case When tbldeflineitems.isassortmentenabled = 1 Then tbldefproducts.product_code + '-' + tbldefsizes.field_code + '-' + tbldefcombinitions.field_code ELSE tbldefproducts.product_code END AS ProductCode, item_name As ProductName,rack.rack_name As MappedLocations,'' as [UpdatedLocations], '' as [Modify], '' as [HiddenChanges] from tblDefProducts inner join tbldeflineitems on tbldeflineitems.line_item_id = tblDefProducts.line_item_id inner join tblproductitem on tblDefProducts.product_id = tblproductitem.product_id inner join tblDefproductprice on tblproductitem.product_item_id=tblDefproductprice.product_item_id inner join tbldefsizes on tbldefsizes.size_id = tblproductitem.size_id and tbldefsizes.line_item_id = tblDefProducts.line_item_id inner join tbldefcombinitions on tbldefcombinitions.combinition_id = tblproductitem.combinition_id and tbldefcombinitions.line_item_id =      tblDefProducts.line_item_id left outer join ( SELECT productitemid ,STUFF((SELECT ', ' + CAST(Rack_name AS VARCHAR(50)) [text()] FROM tblRackAllocation INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = tblRackAllocation.Rack_id and tblDefRacks.Shop_ID =tblRackAllocation.ShopID where ShopID = " + ShopID + " and productitemid = t.productitemid FOR XML PATH(''), TYPE).value('.','NVARCHAR(MAX)'),1,2,' ') Rack_name FROM tblRackAllocation t INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = t.Rack_id where ShopID = " + ShopID + " GROUP BY productitemid) Rack on Rack.productitemid = tblproductitem.product_item_id where 1=1 and tblDefproductprice.end_date is null and " + WhereClause;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetClosingStock(string ShopID, DateTime ToDate)
	{
		string strSql = "Exec SP_Get_ItemClosingBalance_MultipleShops '" + Strings.Format(Conversions.ToString(ToDate.Date) + " 23:59:59") + "', '" + ShopID + "', 1, 'ALL' ";
		DALReports dALReports = new DALReports();
		DataTable dataTable = new DataTable();
		return dALReports.GetDataTable(strSql);
	}

	public DataTable GetMappedLocations(string ShopID, string WhereClause)
	{
		try
		{
			string selectCommandText = "Select tblproductitem.product_item_id As [ProductItemID], case WHEN tbldeflineitems.isassortmentenabled = 1 then tbldefproducts.product_code + '-' + tbldefsizes.field_code + '-' + tbldefcombinitions.field_code ELSE tbldefproducts.product_code END AS ProductCode,item_name As ProductName,tbldefsizes.field_name As [Size],tbldefcombinitions.field_name As [Colour],rack.rack_name As MappedLocations from tblDefProducts inner join tbldeflineitems on tbldeflineitems.line_item_id = tblDefProducts.line_item_id inner join tblproductitem on tblDefProducts.product_id = tblproductitem.product_id inner join tbldefsizes on tbldefsizes.size_id = tblproductitem.size_id and tbldefsizes.line_item_id = tblDefProducts.line_item_id inner join tbldefcombinitions on tbldefcombinitions.combinition_id = tblproductitem.combinition_id and tbldefcombinitions.line_item_id = tblDefProducts.line_item_id Inner join tblDefproductprice on tblproductitem.product_item_id=tblDefproductprice.product_item_id left outer join ( SELECT productitemid ,STUFF((SELECT ', ' + CAST(Rack_name AS VARCHAR(100)) [text()] FROM tblRackAllocation INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = tblRackAllocation.Rack_id and tblDefRacks.Shop_ID =tblRackAllocation.ShopID where ShopID = " + ShopID + " and productitemid = t.productitemid FOR XML PATH(''), TYPE).value('.','NVARCHAR(MAX)'),1,2,' ') Rack_name FROM tblRackAllocation t INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = t.Rack_id where ShopID = " + ShopID + " GROUP BY productitemid) Rack on Rack.productitemid = tblproductitem.product_item_id where 1=1 and " + WhereClause;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetAllProducts(string ShopID)
	{
		try
		{
			string selectCommandText = "Select tblproductitem.product_item_id As [ProductItemID], case WHEN tbldeflineitems.isassortmentenabled = 1 then tbldefproducts.product_code + '-' + tbldefsizes.field_code + '-' + tbldefcombinitions.field_code ELSE tbldefproducts.product_code END AS ProductCode, item_name As ProductName,rack.rack_name As MappedLocations,'' as [UpdatedLocations], '' as [Modify], '' as [HiddenChanges] from tblDefProducts inner join tbldeflineitems on tbldeflineitems.line_item_id = tblDefProducts.line_item_id inner join tblproductitem on tblDefProducts.product_id = tblproductitem.product_id inner join tbldefsizes on tbldefsizes.size_id = tblproductitem.size_id and tbldefsizes.line_item_id = tblDefProducts.line_item_id inner join tbldefcombinitions on tbldefcombinitions.combinition_id = tblproductitem.combinition_id and tbldefcombinitions.line_item_id = tblDefProducts.line_item_id inner join tblDefproductprice on tblproductitem.product_item_id=tblDefproductprice.product_item_id left outer join ( SELECT productitemid ,STUFF((SELECT ', ' + CAST(Rack_name AS VARCHAR(10)) [text()] FROM tblRackAllocation INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = tblRackAllocation.Rack_id and tblDefRacks.Shop_ID =tblRackAllocation.ShopID where ShopID = " + ShopID + " and productitemid = t.productitemid FOR XML PATH(''), TYPE).value('.','NVARCHAR(MAX)'),1,2,' ') Rack_name FROM tblRackAllocation t INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = t.Rack_id where ShopID = " + ShopID + " GROUP BY productitemid) Rack on Rack.productitemid = tblproductitem.product_item_id where 1=1 ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetRackID(string ShopID, string RackName)
	{
		try
		{
			string selectCommandText = "select distinct tbldefracks.rack_id from tbldefracks inner join tblrackallocation on tbldefracks.rack_id=tblrackallocation.rack_id where rack_name in (" + RackName + ") and ShopID = " + ShopID + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetRacks(string ShopID)
	{
		try
		{
			string selectCommandText = "select rack_name from tbldefracks where Shop_ID = " + ShopID + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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
