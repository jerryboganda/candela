using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ProductionLineDAL
{
	private DataTable MyCollection;

	private string strSQL;

	private SqlDataAdapter objDA;

	public ProductionLineDAL()
	{
		strSQL = string.Empty;
	}

	public bool IsValidateForSave(ProductionLine objPLine)
	{
		try
		{
			strSQL = "SELECT      ProductionLineName, ProductionLineCode FROM         tblmmDefProductionLine  WHERE ProductionLineName = N'" + objPLine.ProductionLineName.Replace("'", "''") + "' AND ProductionLineId <> '" + Conversions.ToString(objPLine.ProductionLineID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, strSQL, null);
			if (!sqlDataReader.HasRows)
			{
				strSQL = "SELECT     ProductionLineName, ProductionLineCode FROM         tblmmDefProductionLine  WHERE ProductionLineCode = N'" + objPLine.ProductionLineCode.Replace("'", "''") + "' AND ProductionLineId <> '" + Conversions.ToString(objPLine.ProductionLineID) + "'";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, strSQL, null);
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

	public bool Add(ProductionLine objPLine)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			strSQL = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblmmDefProductionLine ( ProductionLineName, ProductionLineCode, sortOrder, comments, readonly, EnteredUserId, EnteredDate)  VALUES ( N'" + objPLine.ProductionLineName.Trim().Replace("'", "''"), "', N'"), objPLine.ProductionLineCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objPLine.SortOrder)), "', N'"), objPLine.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objPLine.IsReadOnly, "ReadOnly", "")), "', '"), objPLine.EnteredUserID), "', '"), objPLine.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "') "), " Select Ident_Current('tblmmDefProductionLine')"));
			objPLine.ProductionLineID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSQL, null)));
			strSQL = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblmmDefProductionLine ( ProductionLineId, ProductionLineName, ProductionLineCode, sortOrder, comments, readonly, EnteredUserId, EnteredDate)  VALUES (" + Conversions.ToString(objPLine.ProductionLineID), ", N'"), objPLine.ProductionLineName.Trim().Replace("'", "''")), "', N'"), objPLine.ProductionLineCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objPLine.SortOrder)), "', N'"), objPLine.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objPLine.IsReadOnly, "ReadOnly", "")), "', '"), objPLine.EnteredUserID), "', '"), objPLine.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "') "));
			objPLine.ActivityLog.SQLType = "INSERT";
			objPLine.ActivityLog.TableName = "tblmmDefProductionLine";
			objPLine.ActivityLog.SQL = strSQL;
			objPLine.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objPLine.ActivityLog, sqlTransaction);
			objPLine.ActivityLog.FormAction = "Save";
			objPLine.ActivityLog.LogRef = Conversions.ToString(objPLine.ProductionLineID);
			objPLine.ActivityLog.RefType = "Production Line ID";
			UtilityDAL.BuildActivityLog(objPLine.ActivityLog, sqlTransaction);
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

	public bool Update(ProductionLine objPLine)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			strSQL = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblmmDefProductionLine SET  ProductionLineName = N'" + objPLine.ProductionLineName.Trim().Replace("'", "''"), "', "), " ProductionLineCode = N'"), objPLine.ProductionLineCode.Trim().Replace("'", "''")), "', "), " sortOrder = '"), Conversions.ToString(objPLine.SortOrder)), "',  "), " comments = N'"), objPLine.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objPLine.IsReadOnly, "ReadOnly", "")), "', "), " EditedUserId = '"), objPLine.EditedUserID), "', "), " EditedDate = '"), objPLine.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' "), " WHERE ProductionLineId = "), objPLine.ProductionLineID));
			string commandText = strSQL;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objPLine.ActivityLog.SQLType = "UPDATE";
			objPLine.ActivityLog.TableName = "tblmmDefProductionLine";
			objPLine.ActivityLog.SQL = strSQL;
			objPLine.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objPLine.ActivityLog, sqlTransaction);
			objPLine.ActivityLog.FormAction = "Update";
			objPLine.ActivityLog.LogRef = Conversions.ToString(objPLine.ProductionLineID);
			objPLine.ActivityLog.RefType = "Production Line ID";
			UtilityDAL.BuildActivityLog(objPLine.ActivityLog, sqlTransaction);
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

	public bool Deleted(ProductionLine objPLine)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			strSQL = "DELETE FROM tblmmDefProductionLine  WHERE ProductionLineId = " + Conversions.ToString(objPLine.ProductionLineID);
			string commandText = strSQL;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objPLine.ActivityLog.SQLType = "DELETE";
			objPLine.ActivityLog.TableName = "tblmmDefProductionLine";
			objPLine.ActivityLog.SQL = strSQL;
			objPLine.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objPLine.ActivityLog, sqlTransaction);
			objPLine.ActivityLog.FormAction = "Delete";
			objPLine.ActivityLog.LogRef = Conversions.ToString(objPLine.ProductionLineID);
			objPLine.ActivityLog.RefType = "Production Line ID";
			UtilityDAL.BuildActivityLog(objPLine.ActivityLog, sqlTransaction);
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
			strSQL = " SELECT A.ProductionLineId AS [Production Line ID], A.ProductionLineName AS [Production Line Name],  A.ProductionLineCode AS [ProductionLine Code], A.SortOrder AS [Sort Order], A.Comments,  A.readonly AS [Read Only], B.user_name AS [Entered User], A.EnteredDate AS [Entered Date],  C.user_name AS [Edited User], A.EditedDate AS [Edited Date]  FROM tblmmDefProductionLine A  INNER JOIN TblSecurityUser B ON A.entereduserid = B.User_id  left outer JOIN TblSecurityUser C on A.Editeduserid = C.User_id  ORDER BY [Sort Order], [Production Line Name]";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			objDA.Fill(dataTable);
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
			objDA = null;
		}
	}
}
