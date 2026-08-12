using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class TaxCodesDAL
{
	[DebuggerNonUserCode]
	public TaxCodesDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string strSql = " Select IsSelected as [Is Selected], ID as [Tax ID], Name as [Tax Name], Code as [Tax Code], DefaultValue as [Default Value], Description as [Description], ApplicableFor as [Applicable For]From tbldefTaxCodes";
			return new DALReports().GetDataTable(strSql);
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

	public bool Update(List<TaxCodes> objTaxCodes)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (TaxCodes objTaxCode in objTaxCodes)
			{
				string text = "UPDATE tbldefTaxCodes SET  IsSelected = " + Conversions.ToString(Convert.ToByte(objTaxCode.IsSelected)) + ",  Name = N'" + objTaxCode.TaxName.Trim().Replace("'", "''") + "',  Code = '" + objTaxCode.TaxCode.Trim().Replace("'", "''") + "',   DefaultValue = " + Conversions.ToString(objTaxCode.DefaultValue) + ",   Description = N'" + objTaxCode.Description.Trim().Replace("'", "''") + "'   WHERE ID = " + Conversions.ToString(objTaxCode.TaxID);
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				objTaxCode.ActivityLog.SQLType = "UPDATE";
				objTaxCode.ActivityLog.TableName = "tbldefTaxCodes";
				objTaxCode.ActivityLog.SQL = text;
				objTaxCode.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objTaxCode.ActivityLog, sqlTransaction);
				objTaxCode.ActivityLog.FormAction = "Update";
				objTaxCode.ActivityLog.LogRef = Conversions.ToString(objTaxCode.TaxID);
				objTaxCode.ActivityLog.RefType = "Tax ID";
				UtilityDAL.BuildActivityLog(objTaxCode.ActivityLog, sqlTransaction);
				text = "update tbldefTaxCodes set  IsSelected = '" + Conversions.ToString(Convert.ToByte(objTaxCode.IsSelected)) + "',  Name = '" + objTaxCode.TaxName.Trim().Replace("'", "\\'") + "',  Code = '" + objTaxCode.TaxCode + "',   DefaultValue = '" + Conversions.ToString(objTaxCode.DefaultValue) + "',   Description = '" + objTaxCode.Description.Trim().Replace("'", "\\'") + "'   where ID = " + Conversions.ToString(objTaxCode.TaxID) + " and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				objTaxCode.ActivityLog.SQLType = "UPDATE";
				objTaxCode.ActivityLog.TableName = "tbldefTaxCodes";
				objTaxCode.ActivityLog.SQL = text;
				objTaxCode.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objTaxCode.ActivityLog, sqlTransaction);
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

	public DataTable GetAllSaleTaxCode(string strCondition)
	{
		try
		{
			string selectCommandText = "Select ID, Code , isnull(DefaultValue,0) as DefaultValue  from tbldefTaxCodes where IsSelected = 1 AND ApplicableFor IN (" + strCondition + ")";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public string GetDefaultValue(int strcondition)
	{
		try
		{
			string text = "Select isnull(DefaultValue,0) as DefaultValue from tbldefTaxCodes where ID = " + Conversions.ToString(strcondition);
			return Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR.ToString(), CommandType.Text, text.ToString(), null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
