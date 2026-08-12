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
public class ProductVariable3DAL
{
	[DebuggerNonUserCode]
	public ProductVariable3DAL()
	{
	}

	public bool IsValidateForSave(ProductVariable3 objProductVar3)
	{
		try
		{
			string commandText = "SELECT     Product_Life_Type_ID  FROM         cboProductLifeType  WHERE field_name = N'" + objProductVar3.Field_Name.Replace("'", "''") + "' AND product_life_type_ID <> '" + Conversions.ToString(objProductVar3.Product_Life_Type_ID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     Product_Life_Type_ID  FROM         cboProductLifeType  WHERE field_code = N'" + objProductVar3.Field_Code.Replace("'", "''") + "'  AND product_life_type_ID <> '" + Conversions.ToString(objProductVar3.Product_Life_Type_ID) + "'";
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

	public bool IsValidateForUpdate(ProductVariable3 objProductVar3)
	{
		try
		{
			string commandText = "SELECT     Product_Life_Type_ID  FROM         cboProductLifeType  WHERE field_name = N'" + objProductVar3.Field_Name.Replace("'", "''") + "' AND product_life_type_ID <> '" + Conversions.ToString(objProductVar3.Product_Life_Type_ID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     Product_Life_Type_ID  FROM         cboProductLifeType  WHERE field_code = N'" + objProductVar3.Field_Code.Replace("'", "''") + "'  AND product_life_type_ID <> '" + Conversions.ToString(objProductVar3.Product_Life_Type_ID) + "'";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
				}
				commandText = "SELECT     product_life_type  FROM dbo.tblDefProducts WHERE (product_life_type =  (SELECT     field_name   FROM cboProductLifeType  WHERE      field_name = N'" + objProductVar3.Old_Field_Name.Replace("'", "''") + "' )) ";
				using SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader3.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateValue);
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

	/// <summary>
	/// </summary>
	/// <param name="objProductVar3"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(ProductVariable3 objProductVar3)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblDefProducts  WHERE Product_Life_Type = " + Conversions.ToString(objProductVar3.Product_Life_Type_ID) + "";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("Product_Life_Type", objProductVar3.Product_Life_Type_ID))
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

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     Product_Life_Type_ID AS [ProductVariable3 ID], field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name], field_code AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Code],  sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboProductLifeType   ORDER BY [Sort Order], [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable3List.ToString());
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

	/// <summary>
	/// </summary>
	/// <param name="objProductVar3"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Add(ProductVariable3 objProductVar3)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO cboProductLifeType ( field_name, field_code, sort_order, comments, readonly)  VALUES ( N'" + objProductVar3.Field_Name.Trim().Replace("'", "''"), "', N'"), objProductVar3.Field_Code.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objProductVar3.Sort_Order)), "', N'"), objProductVar3.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objProductVar3.IsReadOnly, "ReadOnly", "")), "') "), " Select Ident_Current('cboProductLifeType')"));
			objProductVar3.Product_Life_Type_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO cboProductLifeType (Product_Life_Type_ID, field_name, field_code, sort_order, comments, readonly)  VALUES (" + Conversions.ToString(objProductVar3.Product_Life_Type_ID), ", N'"), objProductVar3.Field_Name.Trim().Replace("'", "''")), "', N'"), objProductVar3.Field_Code.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objProductVar3.Sort_Order)), "', N'"), objProductVar3.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objProductVar3.IsReadOnly, "ReadOnly", "")), "') "));
			objProductVar3.ActivityLog.SQLType = "INSERT";
			objProductVar3.ActivityLog.TableName = "cboProductLifeType";
			objProductVar3.ActivityLog.SQL = commandText;
			objProductVar3.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVar3.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into cboproductlifetype (product_life_type_id, field_name, field_code, sort_order, comments, readonly,candela_client_id)  values (" + Conversions.ToString(objProductVar3.Product_Life_Type_ID), ", '"), objProductVar3.Field_Name.Trim().Replace("'", "\\'")), "', '"), objProductVar3.Field_Code.Trim().Replace("'", "\\'")), "', '"), Conversions.ToString(objProductVar3.Sort_Order)), "', '"), objProductVar3.Comments.Trim().Replace("'", "\\'")), "', '"), Interaction.IIf(objProductVar3.IsReadOnly, "ReadOnly", "")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
			objProductVar3.ActivityLog.SQLType = "INSERT";
			objProductVar3.ActivityLog.TableName = "cboProductLifeType";
			objProductVar3.ActivityLog.SQL = commandText;
			objProductVar3.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVar3.ActivityLog, sqlTransaction);
			objProductVar3.ActivityLog.FormAction = "Save";
			objProductVar3.ActivityLog.LogRef = Conversions.ToString(objProductVar3.Product_Life_Type_ID);
			objProductVar3.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " ID";
			UtilityDAL.BuildActivityLog(objProductVar3.ActivityLog, sqlTransaction);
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

	public bool Update(ProductVariable3 objProductVar3)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE cboProductLifeType SET  field_name = N'" + objProductVar3.Field_Name.Trim().Replace("'", "''"), "', "), " field_code = N'"), objProductVar3.Field_Code.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objProductVar3.Sort_Order)), "',  "), " comments = N'"), objProductVar3.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objProductVar3.IsReadOnly, "ReadOnly", "")), "' "), " WHERE Product_Life_Type_ID = "), objProductVar3.Product_Life_Type_ID));
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductVar3.ActivityLog.SQLType = "UPDATE";
			objProductVar3.ActivityLog.TableName = "cboProductLifeType";
			objProductVar3.ActivityLog.SQL = text;
			objProductVar3.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVar3.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update cboproductlifetype set  field_name = '" + objProductVar3.Field_Name.Trim().Replace("'", "\\'"), "', "), " field_code = '"), objProductVar3.Field_Code.Trim().Replace("'", "\\'")), "', "), " sort_order = '"), Conversions.ToString(objProductVar3.Sort_Order)), "',  "), " comments = '"), objProductVar3.Comments.Trim().Replace("'", "\\'")), "',  "), " readonly = '"), Interaction.IIf(objProductVar3.IsReadOnly, "ReadOnly", "")), "' "), " where candela_client_id = "), global::Utility.Utility.gintWebStoreID), " and product_life_type_id = "), objProductVar3.Product_Life_Type_ID));
			objProductVar3.ActivityLog.SQLType = "UPDATE";
			objProductVar3.ActivityLog.TableName = "cboProductLifeType";
			objProductVar3.ActivityLog.SQL = text;
			objProductVar3.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVar3.ActivityLog, sqlTransaction);
			objProductVar3.ActivityLog.FormAction = "Update";
			objProductVar3.ActivityLog.LogRef = Conversions.ToString(objProductVar3.Product_Life_Type_ID);
			objProductVar3.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " ID";
			UtilityDAL.BuildActivityLog(objProductVar3.ActivityLog, sqlTransaction);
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
	/// <param name="objProductVar3"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Deleted(ProductVariable3 objProductVar3)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM cboProductLifeType  WHERE Product_Life_Type_ID = " + Conversions.ToString(objProductVar3.Product_Life_Type_ID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductVar3.ActivityLog.SQLType = "DELETE";
			objProductVar3.ActivityLog.TableName = "cboProductLifeType";
			objProductVar3.ActivityLog.SQL = text;
			objProductVar3.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductVar3.ActivityLog, sqlTransaction);
			text = "delete from cboproductlifetype  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and product_life_type_id = " + Conversions.ToString(objProductVar3.Product_Life_Type_ID);
			objProductVar3.ActivityLog.SQLType = "DELETE";
			objProductVar3.ActivityLog.TableName = "cboProductLifeType";
			objProductVar3.ActivityLog.SQL = text;
			objProductVar3.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductVar3.ActivityLog, sqlTransaction);
			objProductVar3.ActivityLog.FormAction = "Delete";
			objProductVar3.ActivityLog.LogRef = Conversions.ToString(objProductVar3.Product_Life_Type_ID);
			objProductVar3.ActivityLog.RefType = global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " ID";
			UtilityDAL.BuildActivityLog(objProductVar3.ActivityLog, sqlTransaction);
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
}
