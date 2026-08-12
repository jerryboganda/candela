using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class DashboardConfigurationDAL
{
	[DebuggerNonUserCode]
	public DashboardConfigurationDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "  SELECT     Dash_Board_Key AS [Key], Dash_Board_Value AS Value, Sort_Order AS SortOrder FROM         tblDashBoardConfiguration";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString());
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

	public bool Update(SystemConfiguration SysConfig)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = string.Empty;
			foreach (SystemConfiguration item in SysConfig.SELECTEDRECORD_ARRAYLIST)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Saved_In, "Value", TextCompare: true) == 0)
				{
					text = "UPDATE tblDashBoardConfiguration SET  Dash_Board_Value = N'" + item.Config_Value + "'  WHERE Dash_Board_Key = '" + item.Config_Name + "'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Saved_In, "SortOrder", TextCompare: true) == 0)
				{
					text = "UPDATE tblDashBoardConfiguration SET  Sort_Order = " + item.Config_Value + "  WHERE Dash_Board_Key = '" + item.Config_Name + "'";
				}
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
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
