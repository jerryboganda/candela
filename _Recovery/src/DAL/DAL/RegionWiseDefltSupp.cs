using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class RegionWiseDefltSupp
{
	[DebuggerNonUserCode]
	public RegionWiseDefltSupp()
	{
	}

	public bool Add(int RegionID, int suppID, DataTable dt, int userID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				DataTable changes = dt.GetChanges(DataRowState.Added);
				DataTable changes2 = dt.GetChanges(DataRowState.Deleted);
				ActivityLog activityLog;
				if (changes2 != null)
				{
					int num = changes2.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						int num5 = Conversions.ToInteger(changes2.Rows[num2][0, DataRowVersion.Original]);
						string text = "delete from tblRegionWiseDefltSupp where RegionID=" + Conversions.ToString(RegionID) + " and  SupplierID=" + Conversions.ToString(suppID) + " and prdItemID=" + Conversions.ToString(num5) + "";
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
						activityLog = new ActivityLog();
						activityLog.SQLType = "Delete";
						activityLog.TableName = "tblRegionWiseDefltSupp";
						activityLog.SQL = text;
						activityLog.ShopID = 0;
						UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
						UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
						num2++;
					}
				}
				if (changes != null)
				{
					int num6 = changes.Rows.Count - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						int num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Delete from tblRegionWiseDefltSupp where RegionID = " + Conversions.ToString(RegionID), " and PrdItemID = "), changes.Rows[num7][0]), " and SupplierID <> "), suppID));
						string commandText = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
						activityLog = new ActivityLog();
						activityLog.SQLType = "Delete";
						activityLog.TableName = "tblRegionWiseDefltSupp";
						activityLog.SQL = text;
						activityLog.ShopID = 0;
						UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("INSERT INTO tblRegionWiseDefltSupp ( RegionID, SupplierID, PrdItemID,EnteredDateTime,EnteredUserID)  VALUES ( " + Conversions.ToString(RegionID), ", "), Conversions.ToString(suppID)), ", "), changes.Rows[num7][0]), ",getdate(),"), userID), ") "), " Select Ident_Current('tblRegionWiseDefltSupp')"));
						int num9 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblRegionWiseDefltSupp ( ID,RegionID, SupplierID, PrdItemID,EnteredDateTime,EnteredUserID)  VALUES ( " + Conversions.ToString(num9), ","), Conversions.ToString(RegionID)), ", "), Conversions.ToString(suppID)), ", "), changes.Rows[num7][0]), ",getdate(),"), userID), ") "));
						activityLog = new ActivityLog();
						activityLog.SQLType = "INSERT";
						activityLog.TableName = "tblRegionWiseDefltSupp";
						activityLog.SQL = text;
						activityLog.ShopID = 0;
						UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
						UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
						num7++;
					}
				}
				activityLog = new ActivityLog();
				activityLog.FormAction = "Save";
				activityLog.LogRef = Conversions.ToString(RegionID);
				activityLog.RefType = "Region ID";
				UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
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

	public object SelectProductsAgainstSupp(int RegionID, int SuppID)
	{
		try
		{
			string selectCommandText = "SELECT     tblRegionWiseDefltSupp.PrdItemID,case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end as PrdCode, tblDefProducts.item_name as PrdName,'' as [Delete]    FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblRegionWiseDefltSupp ON tblProductItem.Product_Item_ID = tblRegionWiseDefltSupp.PrdItemID  INNER JOIN    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN    dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  where tblRegionWiseDefltSupp.RegionID = " + Conversions.ToString(RegionID) + " And tblRegionWiseDefltSupp.supplierID = " + Conversions.ToString(SuppID) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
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

	public bool isValidProduct(int RegionID, int PrdItemID, int SuppID)
	{
		try
		{
			string empty = string.Empty;
			empty = "select count(id) from tblRegionWiseDefltSupp where prdItemID=" + Conversions.ToString(PrdItemID) + " and RegionID=" + Conversions.ToString(RegionID) + " and supplierID <> " + Conversions.ToString(SuppID) + " ";
			DataRow dataRow = new DALReports().ReturnDataRow(empty);
			if (dataRow != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow[0], 0, TextCompare: true))
				{
					return false;
				}
				return true;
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
