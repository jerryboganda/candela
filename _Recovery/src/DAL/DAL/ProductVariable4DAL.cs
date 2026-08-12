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
public class ProductVariable4DAL
{
	[DebuggerNonUserCode]
	public ProductVariable4DAL()
	{
	}

	public bool IsValidateForSave(ProductVariable4 objProductVariable4)
	{
		try
		{
			string commandText = "SELECT      field_name, field_code FROM         cboProductGender  WHERE field_name = N'" + objProductVariable4.Name.Replace("'", "''") + "' AND product_gender_id <> " + Conversions.ToString(objProductVariable4.Product_Gender_ID) + "";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     field_name, field_code FROM         cboProductGender  WHERE field_code = N'" + objProductVariable4.Code.Replace("'", "''") + "'  AND Product_Gender_id <> " + Conversions.ToString(objProductVariable4.Product_Gender_ID) + "";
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

	public bool IsValidateForDelete(ProductVariable4 objProductVariable4)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblDefProducts WHERE Gender = '" + Conversions.ToString(objProductVariable4.Product_Gender_ID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("Gender", objProductVariable4.Product_Gender_ID))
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

	public bool Add(ProductVariable4 objProductVariable4)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO cboProductGender ( field_name, field_code, sort_order, comments, readonly)  VALUES ( N'" + objProductVariable4.Name.Trim().Replace("'", "''"), "', N'"), objProductVariable4.Code.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objProductVariable4.SortOrder)), "', N'"), objProductVariable4.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objProductVariable4.IsReadOnly, "ReadOnly", "")), "') "), " Select Ident_Current('cboProductGender')"));
			objProductVariable4.Product_Gender_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO cboProductGender ( Product_Gender_Id,field_name, field_code, sort_order, comments, readonly)  VALUES (" + Conversions.ToString(objProductVariable4.Product_Gender_ID), " , N'"), objProductVariable4.Name.Trim().Replace("'", "''")), "', N'"), objProductVariable4.Code.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objProductVariable4.SortOrder)), "', N'"), objProductVariable4.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objProductVariable4.IsReadOnly, "ReadOnly", "")), "') "));
			objProductVariable4.ActivityLog.SQLType = "INSERT";
			objProductVariable4.ActivityLog.TableName = "cboProductGender";
			objProductVariable4.ActivityLog.SQL = commandText;
			objProductVariable4.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVariable4.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into cboproductgender ( product_gender_id,field_name, field_code, sort_order, comments, readonly,candela_client_id)  values (" + Conversions.ToString(objProductVariable4.Product_Gender_ID), " , '"), objProductVariable4.Name.Trim().Replace("'", "\\'")), "', '"), objProductVariable4.Code.Trim().Replace("'", "\\'")), "', '"), Conversions.ToString(objProductVariable4.SortOrder)), "', '"), objProductVariable4.Comments.Trim().Replace("'", "\\'")), "', '"), Interaction.IIf(objProductVariable4.IsReadOnly, "ReadOnly", "")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
			objProductVariable4.ActivityLog.SQLType = "INSERT";
			objProductVariable4.ActivityLog.TableName = "cboProductGender";
			objProductVariable4.ActivityLog.SQL = commandText;
			objProductVariable4.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVariable4.ActivityLog, sqlTransaction);
			objProductVariable4.ActivityLog.FormAction = "Save";
			objProductVariable4.ActivityLog.LogRef = Conversions.ToString(objProductVariable4.Product_Gender_ID);
			objProductVariable4.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " ID";
			UtilityDAL.BuildActivityLog(objProductVariable4.ActivityLog, sqlTransaction);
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

	public bool Update(ProductVariable4 objProductVariable4)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE cboProductGender SET  field_name = N'" + objProductVariable4.Name.Trim().Replace("'", "''"), "', "), " field_code = N'"), objProductVariable4.Code.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objProductVariable4.SortOrder)), "',  "), " comments = N'"), objProductVariable4.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objProductVariable4.IsReadOnly, "ReadOnly", "")), "' "), " WHERE Product_Gender_Id = "), objProductVariable4.Product_Gender_ID));
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductVariable4.ActivityLog.SQLType = "UPDATE";
			objProductVariable4.ActivityLog.TableName = "cboProductGender";
			objProductVariable4.ActivityLog.SQL = text;
			objProductVariable4.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVariable4.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update cboproductgender set  field_name = '" + objProductVariable4.Name.Trim().Replace("'", "\\'"), "', "), " field_code = '"), objProductVariable4.Code.Trim().Replace("'", "\\'")), "', "), " sort_order = '"), Conversions.ToString(objProductVariable4.SortOrder)), "',  "), " comments = '"), objProductVariable4.Comments.Trim().Replace("'", "\\'")), "',  "), " readonly = '"), Interaction.IIf(objProductVariable4.IsReadOnly, "ReadOnly", "")), "' "), " where candela_client_id = "), global::Utility.Utility.gintWebStoreID), " and product_gender_id = "), objProductVariable4.Product_Gender_ID));
			objProductVariable4.ActivityLog.SQLType = "UPDATE";
			objProductVariable4.ActivityLog.TableName = "cboProductGender";
			objProductVariable4.ActivityLog.SQL = text;
			objProductVariable4.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVariable4.ActivityLog, sqlTransaction);
			objProductVariable4.ActivityLog.FormAction = "Update";
			objProductVariable4.ActivityLog.LogRef = Conversions.ToString(objProductVariable4.Product_Gender_ID);
			objProductVariable4.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " ID";
			UtilityDAL.BuildActivityLog(objProductVariable4.ActivityLog, sqlTransaction);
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

	public bool Deleted(ProductVariable4 objProductVariable4)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM cboProductGender  WHERE Product_Gender_id = " + Conversions.ToString(objProductVariable4.Product_Gender_ID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductVariable4.ActivityLog.SQLType = "DELETE";
			objProductVariable4.ActivityLog.TableName = "cboProductGender";
			objProductVariable4.ActivityLog.SQL = text;
			objProductVariable4.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVariable4.ActivityLog, sqlTransaction);
			text = "delete from cboproductgender  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and product_gender_id = " + Conversions.ToString(objProductVariable4.Product_Gender_ID);
			objProductVariable4.ActivityLog.SQLType = "DELETE";
			objProductVariable4.ActivityLog.TableName = "cboProductGender";
			objProductVariable4.ActivityLog.SQL = text;
			objProductVariable4.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVariable4.ActivityLog, sqlTransaction);
			objProductVariable4.ActivityLog.FormAction = "Delete";
			objProductVariable4.ActivityLog.LogRef = Conversions.ToString(objProductVariable4.Product_Gender_ID);
			objProductVariable4.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " ID";
			UtilityDAL.BuildActivityLog(objProductVariable4.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     Product_Gender_ID AS [ProductVariable4 ID], field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name], field_code AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboProductGender ORDER BY [Sort Order], [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable4List.ToString());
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
