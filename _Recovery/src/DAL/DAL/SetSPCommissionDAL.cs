using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class SetSPCommissionDAL
{
	[DebuggerNonUserCode]
	public SetSPCommissionDAL()
	{
	}

	public bool Update(List<SetSPCommission> objSPCommission)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			foreach (SetSPCommission item in objSPCommission)
			{
				empty = "UPDATE tblproductitem SET  SPCommission  = " + Conversions.ToString(item.SPCommissionAmount) + " ,SPCommissionType  = '" + item.SPCommissionType + "' WHERE product_item_id = " + Conversions.ToString(item.ProductItemID);
				string commandText = empty;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				item.ActivityLog.SQLType = "UPDATE";
				item.ActivityLog.TableName = "tblproductitem";
				item.ActivityLog.SQL = empty;
				item.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
				item.ActivityLog.FormAction = "UPDATE";
				item.ActivityLog.LogRef = Conversions.ToString(item.ProductItemID);
				item.ActivityLog.RefType = "product item id";
				UtilityDAL.BuildActivityLog(item.ActivityLog, sqlTransaction);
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
}
