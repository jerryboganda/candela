using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class CustomerOrderConfigurationDal
{
	[DebuggerNonUserCode]
	public CustomerOrderConfigurationDal()
	{
	}

	public bool IsValidateForSave(CustomerOrderConfiguration objCustomerOrderConfiguration)
	{
		try
		{
			string commandText = "SELECT      LabelName FROM         tbldefCustomerOrderCustomFields  WHERE LabelName = N'" + objCustomerOrderConfiguration.LabelName.Replace("'", "''") + "' AND customfieldid <> '" + Conversions.ToString(objCustomerOrderConfiguration.LabelID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				throw new Exception(global::Utility.Utility.gstrMsgDuplicateName);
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

	/// <summary>
	/// </summary>
	/// <param name="objCustomerOrderConfiguration"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(CustomerOrderConfiguration objCustomerOrderConfiguration)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblCustomFieldsDetail  WHERE CustomFieldID = '" + Conversions.ToString(objCustomerOrderConfiguration.LabelID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					return false;
				}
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

	public bool Add(CustomerOrderConfiguration objCustomerOrderConfiguration)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tbldefCustomerOrderCustomFields ( Labelname, sortorder, LabelGroup)  VALUES ( N'" + objCustomerOrderConfiguration.LabelName.Trim().Replace("'", "''") + "', " + Conversions.ToString(objCustomerOrderConfiguration.SortOrder) + ", N'" + objCustomerOrderConfiguration.LabelGroup.Trim().Replace("'", "''") + "')  Select Ident_Current('tbldefCustomerOrderCustomFields')";
			objCustomerOrderConfiguration.LabelID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tbldefCustomerOrderCustomFields (customfieldid, Labelname, sortorder, LabelGroup)  VALUES (" + Conversions.ToString(objCustomerOrderConfiguration.LabelID) + ", '" + objCustomerOrderConfiguration.LabelName.Trim().Replace("'", "''") + "', " + Conversions.ToString(objCustomerOrderConfiguration.SortOrder) + ", '" + objCustomerOrderConfiguration.LabelGroup.Trim().Replace("'", "''") + "')";
			objCustomerOrderConfiguration.ActivityLog.SQLType = "INSERT";
			objCustomerOrderConfiguration.ActivityLog.TableName = "tbldefCustomerOrderCustomFields";
			objCustomerOrderConfiguration.ActivityLog.SQL = commandText;
			objCustomerOrderConfiguration.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCustomerOrderConfiguration.ActivityLog, sqlTransaction);
			objCustomerOrderConfiguration.ActivityLog.FormAction = "Save";
			objCustomerOrderConfiguration.ActivityLog.LogRef = Conversions.ToString(objCustomerOrderConfiguration.LabelID);
			objCustomerOrderConfiguration.ActivityLog.RefType = "Custom Order ID";
			UtilityDAL.BuildActivityLog(objCustomerOrderConfiguration.ActivityLog, sqlTransaction);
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
	/// <param name="objCustomerOrderConfiguration"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(CustomerOrderConfiguration objCustomerOrderConfiguration)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tbldefCustomerOrderCustomFields SET  labelName = N'" + objCustomerOrderConfiguration.LabelName.Trim().Replace("'", "''") + "',  sortorder = " + Conversions.ToString(objCustomerOrderConfiguration.SortOrder) + ", LabelGroup= N'" + objCustomerOrderConfiguration.LabelGroup.Trim().Replace("'", "''") + "' WHERE customfieldid = " + Conversions.ToString(objCustomerOrderConfiguration.LabelID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objCustomerOrderConfiguration.ActivityLog.SQLType = "UPDATE";
			objCustomerOrderConfiguration.ActivityLog.TableName = "tbldefCustomerOrderCustomFields";
			objCustomerOrderConfiguration.ActivityLog.SQL = text;
			objCustomerOrderConfiguration.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCustomerOrderConfiguration.ActivityLog, sqlTransaction);
			objCustomerOrderConfiguration.ActivityLog.FormAction = "Update";
			objCustomerOrderConfiguration.ActivityLog.LogRef = Conversions.ToString(objCustomerOrderConfiguration.LabelID);
			objCustomerOrderConfiguration.ActivityLog.RefType = "Custom Order ID";
			UtilityDAL.BuildActivityLog(objCustomerOrderConfiguration.ActivityLog, sqlTransaction);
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

	public bool Deleted(CustomerOrderConfiguration objCustomerOrderConfiguration)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tbldefCustomerOrderCustomFields  WHERE customfieldid = " + Conversions.ToString(objCustomerOrderConfiguration.LabelID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objCustomerOrderConfiguration.ActivityLog.SQLType = "DELETE";
			objCustomerOrderConfiguration.ActivityLog.TableName = "tbldefCustomerOrderCustomFields";
			objCustomerOrderConfiguration.ActivityLog.SQL = text;
			objCustomerOrderConfiguration.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCustomerOrderConfiguration.ActivityLog, sqlTransaction);
			objCustomerOrderConfiguration.ActivityLog.FormAction = "Delete";
			objCustomerOrderConfiguration.ActivityLog.LogRef = Conversions.ToString(objCustomerOrderConfiguration.LabelID);
			objCustomerOrderConfiguration.ActivityLog.RefType = "Custom Order ID";
			UtilityDAL.BuildActivityLog(objCustomerOrderConfiguration.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     customfieldid [Lable ID], labelname [Lable Name], sortorder [Sort Order], labelgroup [Lable Group] FROM         tbldefCustomerOrderCustomFields  ORDER BY sortorder, labelname ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable FillTextBoxLabelGroups()
	{
		try
		{
			string selectCommandText = "select distinct LabelGroup from tbldefCustomerOrderCustomFields order by LabelGroup asc";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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
