using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class SalespersonCommissionSlabDal
{
	[DebuggerNonUserCode]
	public SalespersonCommissionSlabDal()
	{
	}

	public bool IsValidateForSave(string SlabCode)
	{
		try
		{
			string commandText = "select slab_code from tblSalespersonCommissionSlab where Slab_code = '" + SlabCode + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				throw new Exception("Slab Code Already exists");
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

	public string IsValidateForSaveSalespersom(string SalespersonIds, int SlabId = 0)
	{
		try
		{
			string text = "SELECT distinct salespersonName = STUFF((select ',' + se.field_name from tblsalespersoncommissionslabdetail sd  inner join tblDefShopEmployees se on sd.Salesperson_id = se.shop_employee_id where Salesperson_id in (" + SalespersonIds + ")";
			if (SlabId != 0)
			{
				text = text + " and Slab_id <> " + Conversions.ToString(SlabId) + "";
			}
			text = text + " FOR XML PATH('')  ), 1, 1, '')   FROM tblsalespersoncommissionslabdetail where Salesperson_id in (" + SalespersonIds + ") ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetOrderTypeList.ToString());
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["salespersonName"])))
				{
					return Conversions.ToString(dataTable.Rows[0]["salespersonName"]);
				}
				return "";
			}
			return "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(List<SalespersonCommissionSlabModel> SalespersonSlab)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int maxID = new SalespersonCommissionSlabDal().GetMaxID("tblSalespersonCommissionSlab", "Slab_id", sqlTransaction);
			foreach (SalespersonCommissionSlabModel item in SalespersonSlab)
			{
				string commandText = "Insert into tblSalespersonCommissionSlab(Slab_id,Slab_code,Start_Range,End_Range,Commission_Percentage,EnteredBy,EnteredDate)  VALUES ( " + Conversions.ToString(maxID) + " , '" + item.SlabCode + "', " + Conversions.ToString(item.StartRange) + ", " + Conversions.ToString(item.EndRange) + ", " + Conversions.ToString(item.Percentage) + "," + Conversions.ToString(item.EnteredBy) + ", GetDate())  Select Ident_Current('tblSalespersonCommissionSlab')";
				item.IdenId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "Insert into tblSalespersonCommissionSlab(Iden_id,Slab_id,Slab_code,Start_Range,End_Range,Commission_Percentage,EnteredBy,EnteredDate)  VALUES ( " + Conversions.ToString(item.IdenId) + ", " + Conversions.ToString(maxID) + " , '" + item.SlabCode + "', " + Conversions.ToString(item.StartRange) + ", " + Conversions.ToString(item.EndRange) + ", " + Conversions.ToString(item.Percentage) + "," + Conversions.ToString(item.EnteredBy) + ", GetDate()) ";
				item.ActivityLog.SQLType = "INSERT";
				item.ActivityLog.TableName = "tblSalespersonCommissionSlab";
				item.ActivityLog.SQL = commandText;
				item.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
				item.ActivityLog.FormAction = "Save";
				item.ActivityLog.LogRef = Conversions.ToString(item.SlabId);
				item.ActivityLog.RefType = "Salesperson Commission ID";
				UtilityDAL.BuildActivityLog(item.ActivityLog, sqlTransaction);
			}
			foreach (SalespersonCommissionSlabDetailModel item2 in SalespersonSlab[0].lstSlabDetail)
			{
				int maxID2 = new SalespersonCommissionSlabDal().GetMaxID("tblSalespersonCommissionSlabDetail", "pk_id", sqlTransaction);
				string commandText = "";
				commandText = " insert into tblSalespersonCommissionSlabDetail (pk_id,Slab_id,Salesperson_id,EnteredBy,EnteredDate)  values(" + Conversions.ToString(maxID2) + "," + Conversions.ToString(maxID) + "," + Conversions.ToString(item2.SalespersonId) + "," + Conversions.ToString(item2.EnteredBy) + ",getdate())  Select Ident_Current('tblSalespersonCommissionSlabDetail')";
				item2.IdenId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = " insert into tblSalespersonCommissionSlabDetail (Iden_id,pk_id,Slab_id,Salesperson_id,EnteredBy,EnteredDate)  values(" + Conversions.ToString(item2.IdenId) + ", " + Conversions.ToString(maxID2) + "," + Conversions.ToString(maxID) + "," + Conversions.ToString(item2.SalespersonId) + "," + Conversions.ToString(item2.EnteredBy) + ",getdate()) ";
				item2.ActivityLog.SQLType = "INSERT";
				item2.ActivityLog.TableName = "tblSalespersonCommissionSlabDetail";
				item2.ActivityLog.SQL = commandText;
				item2.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(item2.ActivityLog, sqlTransaction);
				item2.ActivityLog.FormAction = "Save";
				item2.ActivityLog.LogRef = Conversions.ToString(maxID2);
				item2.ActivityLog.RefType = "Salesperson Commission Detail ID";
				UtilityDAL.BuildActivityLog(item2.ActivityLog, sqlTransaction);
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

	public bool Deleted(int slabId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SalespersonCommissionSlabModel salespersonCommissionSlabModel = new SalespersonCommissionSlabModel();
			string text = "DELETE FROM tblSalespersonCommissionSlab  WHERE slab_id = " + Conversions.ToString(slabId);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			salespersonCommissionSlabModel.ActivityLog.SQLType = "DELETE";
			salespersonCommissionSlabModel.ActivityLog.TableName = "tblSalespersonCommissionSlab";
			salespersonCommissionSlabModel.ActivityLog.SQL = text;
			salespersonCommissionSlabModel.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(salespersonCommissionSlabModel.ActivityLog, sqlTransaction);
			salespersonCommissionSlabModel.ActivityLog.FormAction = "Delete";
			salespersonCommissionSlabModel.ActivityLog.LogRef = Conversions.ToString(slabId);
			salespersonCommissionSlabModel.ActivityLog.RefType = "Salesperson Commission Id";
			UtilityDAL.BuildActivityLog(salespersonCommissionSlabModel.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblsalespersoncommissionslabdetail  WHERE slab_id = " + Conversions.ToString(slabId);
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			salespersonCommissionSlabModel.ActivityLog.SQLType = "DELETE";
			salespersonCommissionSlabModel.ActivityLog.TableName = "tblsalespersoncommissionslabdetail";
			salespersonCommissionSlabModel.ActivityLog.SQL = text;
			salespersonCommissionSlabModel.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(salespersonCommissionSlabModel.ActivityLog, sqlTransaction);
			salespersonCommissionSlabModel.ActivityLog.FormAction = "Delete";
			salespersonCommissionSlabModel.ActivityLog.LogRef = Conversions.ToString(slabId);
			salespersonCommissionSlabModel.ActivityLog.RefType = "Slab Id";
			UtilityDAL.BuildActivityLog(salespersonCommissionSlabModel.ActivityLog, sqlTransaction);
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

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "select distinct slab_id,Slab_code,convert(varchar,enteredDate,5) CreatedDate from tblSalespersonCommissionSlab order by slab_id desc";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetOrderTypeList.ToString());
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

	public DataTable GetAllSalespersons(int SlabId)
	{
		try
		{
			string selectCommandText = "SELECT  slab_id ,salespersonID = STUFF((SELECT ',' + convert(varchar(10),salesperson_id ) FROM tblsalespersoncommissionslabdetail  where Slab_id = " + Conversions.ToString(SlabId) + " FOR XML PATH('') ), 1, 1, '') FROM tblsalespersoncommissionslabdetail where slab_id = " + Conversions.ToString(SlabId) + " group by slab_id ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetOrderTypeList.ToString());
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

	public DataTable GetAllRanges(int SlabId)
	{
		try
		{
			string selectCommandText = "select slab_id,Start_Range,End_Range,Commission_Percentage Percentage from tblSalespersonCommissionSlab where slab_id = " + Conversions.ToString(SlabId) + " ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetOrderTypeList.ToString());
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

	public int GetMaxID(string TableName, string ColumnName, SqlTransaction trans)
	{
		try
		{
			string text = "";
			text = "Select isnull(Max(" + ColumnName + "),0) + 1 as MaxID from " + TableName + "";
			DataRow dataRow = ReturnDataRow(text, trans);
			if (dataRow != null)
			{
				return checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow[0])));
			}
			throw new Exception("Error occured while retrieving new " + TableName);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataRow ReturnDataRow(string strSql, SqlTransaction trans = null)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		SqlConnection sqlConnection = ((trans != null) ? trans.Connection : new SqlConnection(SQLHelper.CON_STR));
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandTimeout = 9000;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = strSql;
			sqlCommand.Transaction = trans;
			sqlDataAdapter.SelectCommand = sqlCommand;
			sqlDataAdapter.Fill(dataSet);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0].Rows[0];
			}
			return null;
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
			sqlDataAdapter = null;
			if (trans == null)
			{
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
				sqlConnection.Dispose();
			}
		}
	}
}
