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
public class UnitDAL
{
	[DebuggerNonUserCode]
	public UnitDAL()
	{
	}

	/// <summary>
	/// </summary>
	/// <param name="objUnit"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForSave(Unit objUnit)
	{
		try
		{
			string commandText = "SELECT     Discount_Type_id, field_name, field_code,  sort_order, comments, readonly  FROM         cboDiscountTypes  WHERE field_name = N'" + objUnit.UnitName.Replace("'", "''") + "' AND Discount_Type_id <> '" + Conversions.ToString(objUnit.UnitID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     Discount_Type_id, field_name, field_code,  sort_order, comments, readonly  FROM         cboDiscountTypes  WHERE field_code = N'" + objUnit.UnitCode.Replace("'", "''") + "'  AND Discount_Type_id <> '" + Conversions.ToString(objUnit.UnitID) + "'";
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

	public bool IsValidateForDelete(Unit objUnit)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblDefProducts  WHERE Pur_Con_Unit = '" + Conversions.ToString(objUnit.UnitID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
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

	/// <summary>
	/// </summary>
	/// <param name="objUnit"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Add(Unit objUnit)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO cboDiscountTypes ( field_name, field_code,  sort_order, comments, readonly)  VALUES ( N'" + objUnit.UnitName.Trim().Replace("'", "''"), "', N'"), objUnit.UnitCode.Trim().Replace("'", "''")), "',  '"), Conversions.ToString(objUnit.SortOrder)), "', N'"), objUnit.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objUnit.IsReadOnly, "ReadOnly", "")), "') "), " Select Ident_Current('cboDiscountTypes')"));
			objUnit.UnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO cboDiscountTypes ( Discount_Type_id,field_name, field_code,  sort_order, comments, readonly)  VALUES (" + Conversions.ToString(objUnit.UnitID), ", N'"), objUnit.UnitName.Trim().Replace("'", "''")), "', N'"), objUnit.UnitCode.Trim().Replace("'", "''")), "',  '"), Conversions.ToString(objUnit.SortOrder)), "', N'"), objUnit.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objUnit.IsReadOnly, "ReadOnly", "")), "') "));
			objUnit.ActivityLog.SQLType = "INSERT";
			objUnit.ActivityLog.TableName = "cboDiscountTypes";
			objUnit.ActivityLog.SQL = commandText;
			objUnit.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objUnit.ActivityLog, sqlTransaction);
			objUnit.ActivityLog.FormAction = "Save";
			objUnit.ActivityLog.LogRef = Conversions.ToString(objUnit.UnitID);
			objUnit.ActivityLog.RefType = "Unit ID";
			UtilityDAL.BuildActivityLog(objUnit.ActivityLog, sqlTransaction);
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

	public bool Update(Unit objUnit)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE cboDiscountTypes SET  field_name = N'" + objUnit.UnitName.Trim().Replace("'", "''"), "', "), " field_code = N'"), objUnit.UnitCode.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objUnit.SortOrder)), "',  "), " comments = N'"), objUnit.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objUnit.IsReadOnly, "ReadOnly", "")), "' "), " WHERE Discount_Type_id = "), objUnit.UnitID));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objUnit.ActivityLog.SQLType = "UPDATE";
			objUnit.ActivityLog.TableName = "cboDiscountTypes";
			objUnit.ActivityLog.SQL = text;
			objUnit.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objUnit.ActivityLog, sqlTransaction);
			objUnit.ActivityLog.FormAction = "Update";
			objUnit.ActivityLog.LogRef = Conversions.ToString(objUnit.UnitID);
			objUnit.ActivityLog.RefType = "Unit ID";
			UtilityDAL.BuildActivityLog(objUnit.ActivityLog, sqlTransaction);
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
	/// <param name="objUnit"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Deleted(Unit objUnit)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM cboDiscountTypes  WHERE Discount_Type_id = " + Conversions.ToString(objUnit.UnitID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objUnit.ActivityLog.SQLType = "DELETE";
			objUnit.ActivityLog.TableName = "cboDiscountTypes";
			objUnit.ActivityLog.SQL = text;
			objUnit.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objUnit.ActivityLog, sqlTransaction);
			objUnit.ActivityLog.FormAction = "Delete";
			objUnit.ActivityLog.LogRef = Conversions.ToString(objUnit.UnitID);
			objUnit.ActivityLog.RefType = "Unit ID";
			UtilityDAL.BuildActivityLog(objUnit.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     discount_type_id AS [Unit ID], field_name AS [Unit Name], field_code AS [Unit Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboDiscountTypes ORDER BY [Unit Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetUnitList.ToString());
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
