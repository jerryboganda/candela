using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class ShopPriorityDAL
{
	[DebuggerNonUserCode]
	public ShopPriorityDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "  SELECT     cboID AS [Priority ID]," + global::Utility.Utility.gstrInputLanguage + " AS [Priority Name], sortorder AS [Sort Order], comments AS Comments,     readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboShopPriority' ORDER BY [Sort Order] , [Priority Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopPriorityList.ToString());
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
