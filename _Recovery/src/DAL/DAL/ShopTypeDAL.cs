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
public class ShopTypeDAL
{
	[DebuggerNonUserCode]
	public ShopTypeDAL()
	{
	}

	public bool IsValidateForSave(ShopType objShopType)
	{
		try
		{
			string commandText = "SELECT     CboTableName, CboID, ENGL_US, Urdu_PK,SortOrder,Comments,ReadOnly FROM         cboTableCollection  WHERE ENGL_US = N'" + objShopType.ShopTypeName.Replace("'", "''") + "' AND CboTableName = N'" + "CboShopType".Replace("'", "''") + "' AND CboID <> '" + objShopType.ShopTypeCode + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateName);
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
	///  Validate Record before Deleting
	///  </summary>
	/// <param name="objShopType">Object containing Record</param>
	/// <returns>True: if validation passed and vice versa</returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(ShopType objShopType)
	{
		try
		{
			string commandText = "SELECT     *   FROM      tblDefShops  WHERE Shop_type = '" + objShopType.ShopTypeCode + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefShops)");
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

	public bool Add(ShopType objShopType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO cboTableCollection ( cboTableName, cboID,ENGL_US, SortOrder, Comments, ReadOnly)  VALUES ( N'" + "CboShopType".Replace("'", "''"), "', N'"), objShopType.ShopTypeCode.Trim().Replace("'", "''")), "', N'"), objShopType.ShopTypeName.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objShopType.SortOrder)), "', N'"), objShopType.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objShopType.IsReadOnly, "ReadOnly", "")), "') "));
			objShopType.ShopTypeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objShopType.ActivityLog.SQLType = "INSERT";
			objShopType.ActivityLog.TableName = "cboTableCollection";
			objShopType.ActivityLog.SQL = text;
			objShopType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objShopType.ActivityLog, sqlTransaction);
			objShopType.ActivityLog.FormAction = "Save";
			objShopType.ActivityLog.LogRef = Conversions.ToString(objShopType.ShopTypeID);
			objShopType.ActivityLog.RefType = "Shop Type ID";
			UtilityDAL.BuildActivityLog(objShopType.ActivityLog, sqlTransaction);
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
			string selectCommandText = " SELECT     cboID AS [Shop Type ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Type Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboShopType' ORDER BY [Sort Order] , [Type Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopTypeList.ToString());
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

	public bool Update(ShopType objShopType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE cboTableCollection SET  ENGL_US = N'" + objShopType.ShopTypeName.Trim().Replace("'", "''"), "', "), " SortOrder = '"), Conversions.ToString(objShopType.SortOrder)), "',  "), " Comments = N'"), objShopType.Comments.Trim().Replace("'", "''")), "',  "), " ReadOnly = '"), Interaction.IIf(objShopType.IsReadOnly, "ReadOnly", "")), "' "), " WHERE CboID = "), objShopType.ShopTypeCode), " AND "), " CboTableName = '"), "CboShopType".Replace("'", "''")), "'"));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objShopType.ActivityLog.SQLType = "UPDATE";
			objShopType.ActivityLog.TableName = "cboTableCollection";
			objShopType.ActivityLog.SQL = text;
			objShopType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objShopType.ActivityLog, sqlTransaction);
			objShopType.ActivityLog.FormAction = "Update";
			objShopType.ActivityLog.LogRef = Conversions.ToString(objShopType.ShopTypeID);
			objShopType.ActivityLog.RefType = "Shop Type ID";
			UtilityDAL.BuildActivityLog(objShopType.ActivityLog, sqlTransaction);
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
	///  Delete Record from Database
	///  </summary>
	/// <param name="objShopType">Object containing Record to Delete</param>
	/// <returns>True: if Deletion is successfully processed and vice versa</returns>
	/// <remarks></remarks>
	public bool Deleted(ShopType objShopType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM cboTableCollection  WHERE CboID = " + objShopType.ShopTypeCode + " AND  CboTableName = '" + "cboShopType".Replace("'", "''") + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objShopType.ActivityLog.SQLType = "DELETE";
			objShopType.ActivityLog.TableName = "cboTableCollection";
			objShopType.ActivityLog.SQL = text;
			objShopType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objShopType.ActivityLog, sqlTransaction);
			objShopType.ActivityLog.FormAction = "Delete";
			objShopType.ActivityLog.LogRef = Conversions.ToString(objShopType.ShopTypeID);
			objShopType.ActivityLog.RefType = "Shop Type ID";
			UtilityDAL.BuildActivityLog(objShopType.ActivityLog, sqlTransaction);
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

	public int GetMaxCboID()
	{
		try
		{
			string commandText = "SELECT isnull(MAX(CboID),0)+1 FROM cboTableCollection  WHERE CboTableName = 'CboShopType'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			sqlDataReader.Read();
			return sqlDataReader.GetInt32(0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
