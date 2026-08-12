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
public class AttrValuesDAL
{
	[DebuggerNonUserCode]
	public AttrValuesDAL()
	{
	}

	public bool Add(AttrValues objAttrValues)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblProductAttributeValue ( AttributeID, AttributeValue, SortOrder)  VALUES ( N'" + Conversions.ToString(objAttrValues.AttributeID) + "', N'" + objAttrValues.AttributeValue.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objAttrValues.SortOrder) + "') ";
			objAttrValues.AttributeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblProductAttributeValue ( AttributeID, AttributeValue, SortOrder)  VALUES ( N'" + Conversions.ToString(objAttrValues.AttributeID) + "', N'" + objAttrValues.AttributeValue.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objAttrValues.SortOrder) + "') ";
			objAttrValues.ActivityLog.SQLType = "INSERT";
			objAttrValues.ActivityLog.TableName = "tblProductAttributeValue";
			objAttrValues.ActivityLog.SQL = commandText;
			objAttrValues.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objAttrValues.ActivityLog, sqlTransaction);
			objAttrValues.ActivityLog.FormAction = "Save";
			objAttrValues.ActivityLog.LogRef = Conversions.ToString(objAttrValues.AttributeID);
			objAttrValues.ActivityLog.RefType = "Attribute ID";
			UtilityDAL.BuildActivityLog(objAttrValues.ActivityLog, sqlTransaction);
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

	public bool Update(AttrValues objAttrValues)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblProductAttributeValue SET  AttributeID = " + Conversions.ToString(objAttrValues.AttributeID) + ",  AttributeValue = N'" + objAttrValues.AttributeValue.Trim().Replace("'", "''") + "',  SortOrder = N'" + Conversions.ToString(objAttrValues.SortOrder) + "'  WHERE AttributeValueID = " + Conversions.ToString(objAttrValues.AttributeValueID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objAttrValues.ActivityLog.SQLType = "UPDATE";
			objAttrValues.ActivityLog.TableName = "tblProductAttributeValue";
			objAttrValues.ActivityLog.SQL = text;
			objAttrValues.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objAttrValues.ActivityLog, sqlTransaction);
			objAttrValues.ActivityLog.FormAction = "Update";
			objAttrValues.ActivityLog.LogRef = Conversions.ToString(objAttrValues.AttributeValueID);
			objAttrValues.ActivityLog.RefType = "Attribute Value ID";
			UtilityDAL.BuildActivityLog(objAttrValues.ActivityLog, sqlTransaction);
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

	public bool Deleted(AttrValues objAttrValues)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblProductAttributeValue WHERE AttributeID = " + Conversions.ToString(objAttrValues.AttributeID) + " AND AttributeValueID = " + Conversions.ToString(objAttrValues.AttributeValueID) + "";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objAttrValues.ActivityLog.SQLType = "DELETE";
			objAttrValues.ActivityLog.TableName = "tblProductAttributeValue";
			objAttrValues.ActivityLog.SQL = text;
			objAttrValues.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objAttrValues.ActivityLog, sqlTransaction);
			objAttrValues.ActivityLog.FormAction = "Delete";
			objAttrValues.ActivityLog.LogRef = Conversions.ToString(objAttrValues.AttributeID);
			objAttrValues.ActivityLog.RefType = "Attribute ID";
			UtilityDAL.BuildActivityLog(objAttrValues.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT AV.AttributeID AS [Attribute ID], AV.AttributeValueID AS [Attribute Value ID], AV.AttributeValue AS [Attribute Value], AV.SortOrder AS [Sort Order], 'Null' AS [Is Read Only] FROM tblDefAttributes DA INNER JOIN tblProductAttributeValue AV ON AV.AttributeID = DA.AttributeID ORDER BY AV.SortOrder, AV.AttributeValue";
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

	public DataTable GetForCombo(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT AttributeID [Attribute ID], AttributeCaption [Attribute Name]  FROM   tblDefAttributes ORDER BY AttributeID";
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

	public static bool GetAttrVaueCount(int AttrID, string AttrValue, string Mode, string AttrValueID)
	{
		try
		{
			string text = "select count(AttributeValueID) from tblProductAttributeValue where AttributeID = " + Conversions.ToString(AttrID) + " and AttributeValue = '" + AttrValue + "'";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "1", TextCompare: true) == 0)
			{
				text = text + " and AttributeValueID <> " + AttrValueID;
			}
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
			if (num > 0)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static bool GetAttrVaueCountForDelete(int AttrID, string AttrValueID)
	{
		try
		{
			string commandText = "select count(ProductID) from tblProductAttribute  where Attribute" + Conversions.ToString(AttrID) + "ID = " + AttrValueID + "";
			if (Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))) > 0.0)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
