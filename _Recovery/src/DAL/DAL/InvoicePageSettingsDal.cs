using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class InvoicePageSettingsDal
{
	[DebuggerNonUserCode]
	public InvoicePageSettingsDal()
	{
	}

	public bool IsValidateForSave(Area objArea)
	{
		bool result = default(bool);
		return result;
	}

	public bool IsValidateForDelete(Area objArea)
	{
		bool result = default(bool);
		return result;
	}

	public bool Add(List<SetProductRetailPrice> objPrice)
	{
		bool result = default(bool);
		return result;
	}

	public bool Save(string strSql)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, strSql, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQL = strSql;
			activityLog.ShopID = 0;
			activityLog.SQLType = "Update";
			activityLog.TableName = "tblComputerList";
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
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

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = " SELECT     computer_id, computer_name, POS_code, ISHeadOfficeComputer, computer_Type, InvoicePrinterName, InvoiceType, TopMargin, BottomMargin,  LeftMargin, RightMargin, InvoiceHeight, InvoiceWidth , Sec_InvoicePrinterName, Sec_InvoiceType, Sec_TopMargin, Sec_BottomMargin, Sec_LeftMargin, Sec_RightMargin, Sec_InvoiceHeight, Sec_InvoiceWidth   FROM         tblComputerList where InvoiceType is not null ";
			text = ((strCondition.ToString().Length <= 0) ? (text + " and computer_name!='" + Environment.MachineName + "'") : (text + " and computer_name='" + strCondition + "'"));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	public string GetInvoiceType(string ComputerName = "")
	{
		string text = "";
		string result = default(string);
		try
		{
			text = "SELECT InvoiceType FROM tblComputerList WHERE";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(commandText: (ComputerName.Length <= 0) ? (text + " Computer_Name = '" + Environment.MachineName + "'") : (text + " Computer_Name = '" + ComputerName + "'"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				result = sqlDataReader["InvoiceType"].ToString();
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		return result;
	}
}
