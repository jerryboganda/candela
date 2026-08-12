using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class GLAccountDAL
{
	[DebuggerNonUserCode]
	public GLAccountDAL()
	{
	}

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT     coa_detail_id AS [GL Account ID], main_sub_sub_id AS [Main Sub Sub ID], detail_code AS [Account Code], detail_title AS [Detail Title],    end_date AS [End Date] FROM         tblGlCOAMainSubSubDetail  ORDER BY [Account Code] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetGLAccountList.ToString());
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

	public DataTable GetThirdLevelAccounts(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT     main_sub_sub_id AS [GL Account ID], main_sub_id AS [Main Sub Sub ID], sub_sub_code AS [Account Code], sub_sub_title AS [Detail Title],    NULL AS [End Date] FROM         tblGlCOAMainSubSub  ORDER BY [Account Code] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetGLThirdLevelAccountList.ToString());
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
