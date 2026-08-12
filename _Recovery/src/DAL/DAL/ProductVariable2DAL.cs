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
public class ProductVariable2DAL
{
	[DebuggerNonUserCode]
	public ProductVariable2DAL()
	{
	}

	public bool IsValidateForSave(ProductVariable2 objProductVariable2)
	{
		try
		{
			string commandText = "SELECT  Packaging_Code_Id, line_item_id, field_name, field_code, sort_order, comments, readonly AS [Read Only] FROM tblDefPackagingCodes  WHERE field_name = N'" + objProductVariable2.ProductVariable2Name.Replace("'", "''") + "' AND line_item_id = " + Conversions.ToString(objProductVariable2.LineItemID) + " AND Packaging_Code_Id <> '" + Conversions.ToString(objProductVariable2.ProductVariable2ID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT  Packaging_Code_Id, line_item_id, field_name, field_code, sort_order, comments, readonly AS [Read Only] FROM tblDefPackagingCodes  WHERE field_code = N'" + objProductVariable2.ProductVariable2Code.Replace("'", "''") + "' AND line_item_id = " + Conversions.ToString(objProductVariable2.LineItemID) + " AND Packaging_Code_Id <> '" + Conversions.ToString(objProductVariable2.ProductVariable2ID) + "'";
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

	public bool IsValidateForDelete(ProductVariable2 objProductVariable2)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblDefProducts WHERE packaging_code_id = '" + Conversions.ToString(objProductVariable2.ProductVariable2ID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("packaging_code_id", objProductVariable2.ProductVariable2ID))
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

	/// <summary>
	/// </summary>
	/// <param name="objProductVariable2"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Add(ProductVariable2 objProductVariable2)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefPackagingCodes (line_item_id, field_name, field_code, sort_order, comments, readonly)  VALUES ( " + Conversions.ToString(objProductVariable2.LineItemID), ", N'"), objProductVariable2.ProductVariable2Name.Trim().Replace("'", "''")), "', N'"), objProductVariable2.ProductVariable2Code.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objProductVariable2.SortOrder)), "', N'"), objProductVariable2.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objProductVariable2.IsReadOnly, "ReadOnly", "")), "') "), " Select Ident_Current('tblDefPackagingCodes')"));
			objProductVariable2.ProductVariable2ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefPackagingCodes (Packaging_Code_Id,line_item_id, field_name, field_code, sort_order, comments, readonly)  VALUES (" + Conversions.ToString(objProductVariable2.ProductVariable2ID), " ,"), Conversions.ToString(objProductVariable2.LineItemID)), ", N'"), objProductVariable2.ProductVariable2Name.Trim().Replace("'", "''")), "', N'"), objProductVariable2.ProductVariable2Code.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objProductVariable2.SortOrder)), "', N'"), objProductVariable2.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objProductVariable2.IsReadOnly, "ReadOnly", "")), "') "));
			objProductVariable2.ActivityLog.SQLType = "INSERT";
			objProductVariable2.ActivityLog.TableName = "tblDefPackagingCodes";
			objProductVariable2.ActivityLog.SQL = commandText;
			objProductVariable2.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVariable2.ActivityLog, sqlTransaction);
			objProductVariable2.ActivityLog.FormAction = "Save";
			objProductVariable2.ActivityLog.LogRef = Conversions.ToString(objProductVariable2.ProductVariable2ID);
			objProductVariable2.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " ID";
			UtilityDAL.BuildActivityLog(objProductVariable2.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefpackagingcodes (packaging_code_id,line_item_id, field_name, field_code, sort_order, comments, readonly,candela_client_id)  values (" + Conversions.ToString(objProductVariable2.ProductVariable2ID), " ,"), Conversions.ToString(objProductVariable2.LineItemID)), ", '"), objProductVariable2.ProductVariable2Name.Trim().Replace("'", "\\'")), "', '"), objProductVariable2.ProductVariable2Code.Trim().Replace("'", "\\'")), "', '"), Conversions.ToString(objProductVariable2.SortOrder)), "', '"), objProductVariable2.Comments.Trim().Replace("'", "\\'")), "', '"), Interaction.IIf(objProductVariable2.IsReadOnly, "ReadOnly", "")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
			objProductVariable2.ActivityLog.SQLType = "INSERT";
			objProductVariable2.ActivityLog.TableName = "tblDefPackagingCodes";
			objProductVariable2.ActivityLog.SQL = commandText;
			objProductVariable2.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVariable2.ActivityLog, sqlTransaction);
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

	public bool Update(ProductVariable2 objProductVariable2)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefPackagingCodes SET  line_item_id = " + Conversions.ToString(objProductVariable2.LineItemID), ", "), " field_name = N'"), objProductVariable2.ProductVariable2Name.Trim().Replace("'", "''")), "', "), " field_code = N'"), objProductVariable2.ProductVariable2Code.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objProductVariable2.SortOrder)), "',  "), " comments = N'"), objProductVariable2.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objProductVariable2.IsReadOnly, "ReadOnly", "")), "' "), " WHERE Packaging_Code_Id = "), objProductVariable2.ProductVariable2ID));
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductVariable2.ActivityLog.SQLType = "UPDATE";
			objProductVariable2.ActivityLog.TableName = "tblDefPackagingCodes";
			objProductVariable2.ActivityLog.SQL = text;
			objProductVariable2.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVariable2.ActivityLog, sqlTransaction);
			objProductVariable2.ActivityLog.FormAction = "Update";
			objProductVariable2.ActivityLog.LogRef = Conversions.ToString(objProductVariable2.ProductVariable2ID);
			objProductVariable2.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " ID";
			UtilityDAL.BuildActivityLog(objProductVariable2.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefpackagingcodes set  line_item_id = " + Conversions.ToString(objProductVariable2.LineItemID), ", "), " field_name = '"), objProductVariable2.ProductVariable2Name.Trim().Replace("'", "\\'")), "', "), " field_code = '"), objProductVariable2.ProductVariable2Code.Trim().Replace("'", "\\'")), "', "), " sort_order = '"), Conversions.ToString(objProductVariable2.SortOrder)), "',  "), " comments = '"), objProductVariable2.Comments.Trim().Replace("'", "\\'")), "',  "), " readonly = '"), Interaction.IIf(objProductVariable2.IsReadOnly, "ReadOnly", "")), "' "), " where packaging_code_id = "), objProductVariable2.ProductVariable2ID), " and  candela_client_id="), global::Utility.Utility.gintWebStoreID), " "));
			objProductVariable2.ActivityLog.SQLType = "UPDATE";
			objProductVariable2.ActivityLog.TableName = "tblDefPackagingCodes";
			objProductVariable2.ActivityLog.SQL = text;
			objProductVariable2.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVariable2.ActivityLog, sqlTransaction);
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
	/// <param name="objProductVariable2"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Deleted(ProductVariable2 objProductVariable2)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefPackagingCodes  WHERE Packaging_Code_Id = " + Conversions.ToString(objProductVariable2.ProductVariable2ID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductVariable2.ActivityLog.SQLType = "DELETE";
			objProductVariable2.ActivityLog.TableName = "tblDefPackagingCodes";
			objProductVariable2.ActivityLog.SQL = text;
			objProductVariable2.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVariable2.ActivityLog, sqlTransaction);
			objProductVariable2.ActivityLog.FormAction = "Delete";
			objProductVariable2.ActivityLog.LogRef = Conversions.ToString(objProductVariable2.ProductVariable2ID);
			objProductVariable2.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " ID";
			UtilityDAL.BuildActivityLog(objProductVariable2.ActivityLog, sqlTransaction);
			text = "delete from tbldefpackagingcodes  where packaging_code_id = " + Conversions.ToString(objProductVariable2.ProductVariable2ID) + " and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objProductVariable2.ActivityLog.SQLType = "DELETE";
			objProductVariable2.ActivityLog.TableName = "tblDefPackagingCodes";
			objProductVariable2.ActivityLog.SQL = text;
			objProductVariable2.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVariable2.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     packaging_code_id AS [ProductVariable2 ID], line_item_id AS [Line Item ID], field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " Name], field_code AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         tblDefPackagingCodes  ORDER BY [Sort Order], [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable2List.ToString());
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
