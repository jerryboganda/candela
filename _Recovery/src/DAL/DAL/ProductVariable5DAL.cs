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
public class ProductVariable5DAL
{
	[DebuggerNonUserCode]
	public ProductVariable5DAL()
	{
	}

	public bool IsValidateForSave(ProductVariable5 objProductVariable5)
	{
		try
		{
			string commandText = "SELECT      field_name, field_code FROM         tblDefProductValueAdditionBy  WHERE field_name = N'" + objProductVariable5.Name.Replace("'", "''") + "' AND Value_Addition_By_ID <> " + Conversions.ToString(objProductVariable5.Value_Addition_By_ID) + "";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     field_name, field_code FROM         tblDefProductValueAdditionBy  WHERE field_code = N'" + objProductVariable5.Code.Replace("'", "''") + "'  AND Value_Addition_By_ID <> " + Conversions.ToString(objProductVariable5.Value_Addition_By_ID) + "";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
				}
			}
			else if (sqlDataReader.HasRows)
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

	public bool IsValidateForDelete(ProductVariable5 objProductVariable5)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblDefProducts WHERE Value_Addition_by_id = '" + Conversions.ToString(objProductVariable5.Value_Addition_By_ID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("Value_Addition_by_id", objProductVariable5.Value_Addition_By_ID))
			{
				throw new Exception(global::Utility.Utility.gstrMsgDefaultValueForLineItem);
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

	public bool Add(ProductVariable5 objProductVariable5)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefProductValueAdditionBy ( field_name, field_code, sort_order, comments, readonly)  VALUES ( N'" + objProductVariable5.Name.Trim().Replace("'", "''"), "', N'"), objProductVariable5.Code.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objProductVariable5.SortOrder)), "', N'"), objProductVariable5.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objProductVariable5.IsReadOnly, "ReadOnly", "")), "') "), " Select Ident_Current('tblDefProductValueAdditionBy')"));
			objProductVariable5.Value_Addition_By_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefProductValueAdditionBy ( Value_Addition_by_id,field_name, field_code, sort_order, comments, readonly)  VALUES (" + Conversions.ToString(objProductVariable5.Value_Addition_By_ID), ", N'"), objProductVariable5.Name.Trim().Replace("'", "''")), "', N'"), objProductVariable5.Code.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objProductVariable5.SortOrder)), "', N'"), objProductVariable5.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objProductVariable5.IsReadOnly, "ReadOnly", "")), "') "));
			objProductVariable5.ActivityLog.SQLType = "INSERT";
			objProductVariable5.ActivityLog.TableName = "tblDefProductValueAdditionBy";
			objProductVariable5.ActivityLog.SQL = commandText;
			objProductVariable5.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVariable5.ActivityLog, sqlTransaction);
			objProductVariable5.ActivityLog.FormAction = "Save";
			objProductVariable5.ActivityLog.LogRef = Conversions.ToString(objProductVariable5.Value_Addition_By_ID);
			objProductVariable5.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " ID";
			UtilityDAL.BuildActivityLog(objProductVariable5.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefproductvalueadditionby ( value_addition_by_id,field_name, field_code, sort_order, comments, readonly,candela_client_id)  values (" + Conversions.ToString(objProductVariable5.Value_Addition_By_ID), ", '"), objProductVariable5.Name.Trim().Replace("'", "\\'")), "', '"), objProductVariable5.Code.Trim().Replace("'", "\\'")), "', '"), Conversions.ToString(objProductVariable5.SortOrder)), "', '"), objProductVariable5.Comments.Trim().Replace("'", "\\'")), "', '"), Interaction.IIf(objProductVariable5.IsReadOnly, "ReadOnly", "")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
			objProductVariable5.ActivityLog.SQLType = "INSERT";
			objProductVariable5.ActivityLog.TableName = "tblDefProductValueAdditionBy";
			objProductVariable5.ActivityLog.SQL = commandText;
			objProductVariable5.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVariable5.ActivityLog, sqlTransaction);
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

	public bool Update(ProductVariable5 objProductVariable5)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefProductValueAdditionBy SET  field_name = N'" + objProductVariable5.Name.Trim().Replace("'", "''"), "', "), " field_code = N'"), objProductVariable5.Code.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objProductVariable5.SortOrder)), "',  "), " comments = N'"), objProductVariable5.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objProductVariable5.IsReadOnly, "ReadOnly", "")), "' "), " WHERE Value_Addition_by_id = "), objProductVariable5.Value_Addition_By_ID));
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductVariable5.ActivityLog.SQLType = "UPDATE";
			objProductVariable5.ActivityLog.TableName = "tblDefProductValueAdditionBy";
			objProductVariable5.ActivityLog.SQL = text;
			objProductVariable5.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVariable5.ActivityLog, sqlTransaction);
			objProductVariable5.ActivityLog.FormAction = "Update";
			objProductVariable5.ActivityLog.LogRef = Conversions.ToString(objProductVariable5.Value_Addition_By_ID);
			objProductVariable5.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " ID";
			UtilityDAL.BuildActivityLog(objProductVariable5.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefproductvalueadditionby set  field_name = '" + objProductVariable5.Name.Trim().Replace("'", "\\'"), "', "), " field_code = '"), objProductVariable5.Code.Trim().Replace("'", "\\'")), "', "), " sort_order = '"), Conversions.ToString(objProductVariable5.SortOrder)), "',  "), " comments = '"), objProductVariable5.Comments.Trim().Replace("'", "\\'")), "',  "), " readonly = '"), Interaction.IIf(objProductVariable5.IsReadOnly, "ReadOnly", "")), "' "), " where value_addition_by_id = "), objProductVariable5.Value_Addition_By_ID), " and  candela_client_id="), global::Utility.Utility.gintWebStoreID), " "));
			objProductVariable5.ActivityLog.SQLType = "UPDATE";
			objProductVariable5.ActivityLog.TableName = "tblDefProductValueAdditionBy";
			objProductVariable5.ActivityLog.SQL = text;
			objProductVariable5.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVariable5.ActivityLog, sqlTransaction);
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

	public bool Deleted(ProductVariable5 objProductVariable5)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefProductValueAdditionBy  WHERE Value_Addition_by_id = " + Conversions.ToString(objProductVariable5.Value_Addition_By_ID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductVariable5.ActivityLog.SQLType = "DELETE";
			objProductVariable5.ActivityLog.TableName = "tblDefProductValueAdditionBy";
			objProductVariable5.ActivityLog.SQL = text;
			objProductVariable5.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVariable5.ActivityLog, sqlTransaction);
			objProductVariable5.ActivityLog.FormAction = "Delete";
			objProductVariable5.ActivityLog.LogRef = Conversions.ToString(objProductVariable5.Value_Addition_By_ID);
			objProductVariable5.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " ID";
			UtilityDAL.BuildActivityLog(objProductVariable5.ActivityLog, sqlTransaction);
			text = "delete from tbldefproductvalueadditionby  where value_addition_by_id = " + Conversions.ToString(objProductVariable5.Value_Addition_By_ID) + " and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objProductVariable5.ActivityLog.SQLType = "DELETE";
			objProductVariable5.ActivityLog.TableName = "tblDefProductValueAdditionBy";
			objProductVariable5.ActivityLog.SQL = text;
			objProductVariable5.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVariable5.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     Value_Addition_By_ID AS [ProductVariable5 ID], Field_Name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " Name], field_code AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " Code],  sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         tblDefProductValueAdditionBy ORDER BY Sort_Order, [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable5List.ToString());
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
