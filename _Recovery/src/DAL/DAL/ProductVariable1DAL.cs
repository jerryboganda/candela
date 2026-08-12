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
public class ProductVariable1DAL
{
	[DebuggerNonUserCode]
	public ProductVariable1DAL()
	{
	}

	/// <summary>
	/// </summary>
	/// <param name="objProductVariable1"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForSave(ProductVariable1 objProductVariable1)
	{
		try
		{
			string commandText = "SELECT  age_group_id, line_item_id, field_name, field_code, sort_order, comments, readonly AS [Read Only] FROM TblDefAgeGroups  WHERE field_name = N'" + objProductVariable1.ProductVariable1Name.Replace("'", "''") + "' AND age_group_id <> '" + Conversions.ToString(objProductVariable1.ProductVariable1ID) + "' AND line_item_id = " + Conversions.ToString(objProductVariable1.LineItemID);
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT  age_group_id, line_item_id, field_name, field_code, sort_order, comments, readonly AS [Read Only] FROM TblDefAgeGroups  WHERE field_code = N'" + objProductVariable1.ProductVariable1Code.Replace("'", "''") + "'  AND age_group_id <> '" + Conversions.ToString(objProductVariable1.ProductVariable1ID) + "' AND line_item_id = " + Conversions.ToString(objProductVariable1.LineItemID);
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

	public bool IsValidateForDelete(ProductVariable1 objProductVariable1)
	{
		try
		{
			string commandText = "SELECT product_id   FROM tblDefProducts  WHERE age_groups_id = '" + Conversions.ToString(objProductVariable1.ProductVariable1ID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("age_groups_id", objProductVariable1.ProductVariable1ID))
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

	public bool Add(ProductVariable1 objProductVariable1)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefAgeGroups (line_item_id, field_name, field_code, sort_order, comments, readonly)  VALUES ( " + Conversions.ToString(objProductVariable1.LineItemID), ", N'"), objProductVariable1.ProductVariable1Name.Trim().Replace("'", "''")), "', N'"), objProductVariable1.ProductVariable1Code.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objProductVariable1.SortOrder)), "', N'"), objProductVariable1.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objProductVariable1.IsReadOnly, "ReadOnly", "")), "') "), " Select Ident_Current('TblDefAgeGroups')"));
			objProductVariable1.ProductVariable1ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefAgeGroups (Age_Group_Id,line_item_id, field_name, field_code, sort_order, comments, readonly)  VALUES (" + Conversions.ToString(objProductVariable1.ProductVariable1ID), ", "), Conversions.ToString(objProductVariable1.LineItemID)), ", N'"), objProductVariable1.ProductVariable1Name.Trim().Replace("'", "''")), "', N'"), objProductVariable1.ProductVariable1Code.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objProductVariable1.SortOrder)), "', N'"), objProductVariable1.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objProductVariable1.IsReadOnly, "ReadOnly", "")), "') "));
			objProductVariable1.ActivityLog.SQLType = "INSERT";
			objProductVariable1.ActivityLog.TableName = "TblDefAgeGroups";
			objProductVariable1.ActivityLog.SQL = commandText;
			objProductVariable1.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVariable1.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefagegroups (age_group_id,line_item_id, field_name, field_code, sort_order, comments, readonly,candela_client_id)  values (" + Conversions.ToString(objProductVariable1.ProductVariable1ID), ", "), Conversions.ToString(objProductVariable1.LineItemID)), ", '"), objProductVariable1.ProductVariable1Name.Trim().Replace("'", "\\'")), "', '"), objProductVariable1.ProductVariable1Code.Trim().Replace("'", "\\'")), "', '"), Conversions.ToString(objProductVariable1.SortOrder)), "', '"), objProductVariable1.Comments.Trim().Replace("'", "\\'")), "', '"), Interaction.IIf(objProductVariable1.IsReadOnly, "ReadOnly", "")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
			objProductVariable1.ActivityLog.SQLType = "INSERT";
			objProductVariable1.ActivityLog.TableName = "TblDefAgeGroups";
			objProductVariable1.ActivityLog.SQL = commandText;
			objProductVariable1.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVariable1.ActivityLog, sqlTransaction);
			objProductVariable1.ActivityLog.FormAction = "Save";
			objProductVariable1.ActivityLog.LogRef = Conversions.ToString(objProductVariable1.ProductVariable1ID);
			objProductVariable1.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " ID";
			UtilityDAL.BuildActivityLog(objProductVariable1.ActivityLog, sqlTransaction);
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
	/// <param name="objProductVariable1"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(ProductVariable1 objProductVariable1)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE TblDefAgeGroups SET  line_item_id = " + Conversions.ToString(objProductVariable1.LineItemID), ", "), " field_name = N'"), objProductVariable1.ProductVariable1Name.Trim().Replace("'", "''")), "', "), " field_code = N'"), objProductVariable1.ProductVariable1Code.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objProductVariable1.SortOrder)), "',  "), " comments = N'"), objProductVariable1.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objProductVariable1.IsReadOnly, "ReadOnly", "")), "' "), " WHERE Age_Group_Id = "), objProductVariable1.ProductVariable1ID));
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductVariable1.ActivityLog.SQLType = "UPDATE";
			objProductVariable1.ActivityLog.TableName = "TblDefAgeGroups";
			objProductVariable1.ActivityLog.SQL = text;
			objProductVariable1.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVariable1.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefagegroups set  line_item_id = " + Conversions.ToString(objProductVariable1.LineItemID), ", "), " field_name = '"), objProductVariable1.ProductVariable1Name.Trim().Replace("'", "\\'")), "', "), " field_code = '"), objProductVariable1.ProductVariable1Code.Trim().Replace("'", "\\'")), "', "), " sort_order = '"), Conversions.ToString(objProductVariable1.SortOrder)), "',  "), " comments = '"), objProductVariable1.Comments.Trim().Replace("'", "\\'")), "',  "), " readonly = '"), Interaction.IIf(objProductVariable1.IsReadOnly, "ReadOnly", "")), "' "), " where candela_client_id = "), global::Utility.Utility.gintWebStoreID), " and age_group_id = "), objProductVariable1.ProductVariable1ID));
			objProductVariable1.ActivityLog.SQLType = "UPDATE";
			objProductVariable1.ActivityLog.TableName = "TblDefAgeGroups";
			objProductVariable1.ActivityLog.SQL = text;
			objProductVariable1.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVariable1.ActivityLog, sqlTransaction);
			objProductVariable1.ActivityLog.FormAction = "Update";
			objProductVariable1.ActivityLog.LogRef = Conversions.ToString(objProductVariable1.ProductVariable1ID);
			objProductVariable1.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " ID";
			UtilityDAL.BuildActivityLog(objProductVariable1.ActivityLog, sqlTransaction);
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

	public bool Deleted(ProductVariable1 objProductVariable1)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM TblDefAgeGroups  WHERE Age_Group_Id = " + Conversions.ToString(objProductVariable1.ProductVariable1ID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductVariable1.ActivityLog.SQLType = "DELETE";
			objProductVariable1.ActivityLog.TableName = "TblDefAgeGroups";
			objProductVariable1.ActivityLog.SQL = text;
			objProductVariable1.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVariable1.ActivityLog, sqlTransaction);
			text = "delete from tbldefagegroups  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and age_group_id = " + Conversions.ToString(objProductVariable1.ProductVariable1ID);
			objProductVariable1.ActivityLog.SQLType = "DELETE";
			objProductVariable1.ActivityLog.TableName = "TblDefAgeGroups";
			objProductVariable1.ActivityLog.SQL = text;
			objProductVariable1.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVariable1.ActivityLog, sqlTransaction);
			objProductVariable1.ActivityLog.FormAction = "Delete";
			objProductVariable1.ActivityLog.LogRef = Conversions.ToString(objProductVariable1.ProductVariable1ID);
			objProductVariable1.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " ID";
			UtilityDAL.BuildActivityLog(objProductVariable1.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     age_group_id AS [ProductVariable1 ID], line_item_id AS [Line Item ID], field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name], field_code AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         tblDefAgeGroups   ORDER BY [Sort Order], [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable1List.ToString());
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
