using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class RFIDMappingDAL
{
	[DebuggerNonUserCode]
	public RFIDMappingDAL()
	{
	}

	public bool Add(RFIDMapping objRFID, int GroupType = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = string.Empty;
			DataTable dataTable = new DALReports().GetDataTable(" select shop_id from tbldefshops where RFIDShop=1");
			foreach (DataRow row in dataTable.Rows)
			{
				text = text + "," + row["shop_id"].ToString();
			}
			text = text.Substring(1);
			Add(objRFID, sqlTransaction, text, GroupType);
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

	private bool Add(RFIDMapping objRFID, SqlTransaction trans, string shopids, int GroupType = 0)
	{
		try
		{
			foreach (RFIDMappingDetail item in objRFID.RFIDMappingDetail)
			{
				string text = "if not exists (Select RFID from tblProductRFID where RFID ='" + item.RFID.ToString() + "') Begin Insert into tblproductrfid    (ProductItemID, RFID, BatchNo, ShopID, DocumentID, DocumentRef, ProductCode, EnteredDateTime ) Values(" + Conversions.ToString(objRFID.ItemID) + ", '" + item.RFID + "', '" + item.BatchNo + "', " + Conversions.ToString(objRFID.ShopID) + ",  " + Conversions.ToString(objRFID.DocumentID) + ", N'" + objRFID.DocumentRef + "', '" + objRFID.ProductCode.ToString() + "', Getdate()) End ";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				objRFID.ActivityLog.SQLType = "INSERT";
				objRFID.ActivityLog.TableName = "tblproductrfid";
				objRFID.ActivityLog.SQL = text;
				objRFID.ActivityLog.FormAction = "Save";
				objRFID.ActivityLog.ShopIDList = shopids;
				UtilityDAL.BuildSQLLog(objRFID.ActivityLog, trans);
				text = "Delete from tbltempRFIDs where RFID = '" + item.RFID + "'";
				string commandText2 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			objRFID.ActivityLog.RefType = "RFID Mapping";
			objRFID.ActivityLog.LogRef = Conversions.ToString(objRFID.ItemID);
			UtilityDAL.BuildActivityLog(objRFID.ActivityLog, trans);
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
	}
}
