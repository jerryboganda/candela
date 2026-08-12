using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ConfigureLineitemDAL
{
	[DebuggerNonUserCode]
	public ConfigureLineitemDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "select line_item_id as Id,field_name as [Line Item Name],field_code as [Line Item Code],IsLoyalityClubItem as [Loyalty Club Item] from tblDefLineItems";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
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

	public bool Update(DataTable objlineItem, ConfigureLineitem mobjModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (DataRow row in objlineItem.Rows)
			{
				string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Update tblDefLineItems set IsLoyalityClubItem='", Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[3])), false, RuntimeHelpers.GetObjectValue(row[3]))), "'  where line_item_id="), row[0]), ""));
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
				mobjModel.ActivityLog.SQLType = "UPDATE";
				mobjModel.ActivityLog.TableName = "tblDefLineItems";
				mobjModel.ActivityLog.SQL = text;
				mobjModel.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(mobjModel.ActivityLog, sqlTransaction);
				mobjModel.ActivityLog.FormAction = "Update";
				mobjModel.ActivityLog.LogRef = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[3])), false, RuntimeHelpers.GetObjectValue(row[3])));
				mobjModel.ActivityLog.RefType = "line item ID";
				UtilityDAL.BuildActivityLog(mobjModel.ActivityLog, sqlTransaction);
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
