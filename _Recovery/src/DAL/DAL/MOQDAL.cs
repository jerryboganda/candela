using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class MOQDAL
{
	[DebuggerNonUserCode]
	public MOQDAL()
	{
	}

	public DataTable GetDataAgainstSupplier(int SupplierID)
	{
		try
		{
			string text = "Select tblMOQ.ProductItemId As ProductItemID,tblDefProducts.Product_code As ProductCode,tblDefProducts.item_name As ProductName,tblMOQ.MOQ,isnull(Technical_details,'') As TechnicalDetail,case when (isnull(tbldefproducts.Pur_Con_factor,0) = 0) then 1 else tbldefproducts.Pur_Con_factor end As ConvrsionFactor,'' as [Delete]  From tblMOQ inner join tblProductItem ON  tblProductItem.Product_Item_ID = tblMOQ.ProductItemId inner join tblDefProducts  ON tblProductItem.Product_ID = tblDefProducts.product_id where tblMOQ.SupplierId = " + Conversions.ToString(SupplierID) + " ";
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
	}

	public bool Save(int SupprID, DataTable dt, int uId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		ActivityLog activityLog = new ActivityLog();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			DataTable dataTable3 = new DataTable();
			dataTable = dt.GetChanges(DataRowState.Added);
			dataTable2 = dt.GetChanges(DataRowState.Modified);
			dataTable3 = dt.GetChanges(DataRowState.Deleted);
			if (dataTable3 != null)
			{
				foreach (DataRow row in dataTable3.Rows)
				{
					if (row.RowState == DataRowState.Deleted)
					{
						int num = Conversions.ToInteger(row[0, DataRowVersion.Original]);
						string text = "Delete from tblMOQ where  SupplierId = " + Conversions.ToString(SupprID) + " and ProductItemId = " + Conversions.ToString(num) + "";
						string commandText = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
						activityLog.SQLType = "Delete";
						activityLog.TableName = "tblMOQ";
						activityLog.SQL = text;
						activityLog.ShopID = 0;
						UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					}
				}
			}
			if (dataTable != null)
			{
				foreach (DataRow row2 in dataTable.Rows)
				{
					if (row2.RowState == DataRowState.Added)
					{
						if (row2.IsNull("MOQ"))
						{
							row2["MOQ"] = 0;
						}
						string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblMOQ(SupplierId,ProductItemId,MOQ,EnteredDate,EnteredBy) values(" + Conversions.ToString(SupprID), ","), row2["ProductItemID"]), ","), row2["MOQ"]), ", GetDate(),"), uId), ") "));
						string commandText2 = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						activityLog.SQLType = "Save";
						activityLog.TableName = "tblMOQ";
						activityLog.SQL = text;
						activityLog.ShopID = 0;
						UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					}
				}
			}
			if (dataTable2 != null)
			{
				foreach (DataRow row3 in dataTable2.Rows)
				{
					if (row3.IsNull("MOQ"))
					{
						row3["MOQ"] = 0;
					}
					if (row3.RowState == DataRowState.Modified)
					{
						string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblMOQ set MOQ = ", row3["MOQ"]), ", ModifiedDate = GetDate(), ModifiedBy = "), uId), " where ProductItemId = "), row3["ProductItemID"]), " and SupplierId = "), SupprID), "  "));
						string commandText3 = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
						activityLog.SQLType = "update";
						activityLog.TableName = "tblMOQ";
						activityLog.SQL = text;
						activityLog.ShopID = 0;
						UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					}
				}
			}
			activityLog.FormAction = "Save";
			activityLog.LogRef = Conversions.ToString(SupprID);
			activityLog.RefType = "SupplierId";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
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
