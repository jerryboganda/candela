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
public class ProductGroupDAL
{
	[DebuggerNonUserCode]
	public ProductGroupDAL()
	{
	}

	public bool IsValidateForSave(ProductGroup objProductGroup)
	{
		try
		{
			string commandText = "SELECT     product_group_id AS [Product Group ID], line_item_id AS [Line Item ID], field_name AS [Product Group Name], field_code AS [Product Group Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         tblDefProductGroups   WHERE field_name = N'" + objProductGroup.ProductGroupName.Replace("'", "''") + "' AND product_group_id <> '" + Conversions.ToString(objProductGroup.ProductGroupID) + "' AND line_item_id = " + Conversions.ToString(objProductGroup.LineItemID);
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     product_group_id AS [Product Group ID], line_item_id AS [Line Item ID], field_name AS [Product Group Name], field_code AS [Product Group Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         tblDefProductGroups   WHERE field_Code = N'" + objProductGroup.ProductGroupCode.Replace("'", "''") + "' AND product_group_id <> '" + Conversions.ToString(objProductGroup.ProductGroupID) + "' AND line_item_id = " + Conversions.ToString(objProductGroup.LineItemID);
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

	/// <summary>
	/// </summary>
	/// <param name="objProductGroup"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(ProductGroup objProductGroup)
	{
		try
		{
			string commandText = "SELECT     Product_group_id  FROM         tblDefProducts   WHERE  product_group_id = '" + Conversions.ToString(objProductGroup.ProductGroupID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("Product_group_id", objProductGroup.ProductGroupID))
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

	public bool Add(ProductGroup objProductGroup)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefProductGroups (line_item_id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate) VALUES (  " + Conversions.ToString(objProductGroup.LineItemID), ",N'"), objProductGroup.ProductGroupName.Trim().Replace("'", "''")), "', N'"), objProductGroup.ProductGroupCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objProductGroup.SortOrder)), "', N'"), objProductGroup.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objProductGroup.IsReadOnly, "ReadOnly", "")), "', "), objProductGroup.EnteredBy), ", GetDate()) "), " Select Ident_current('tblDefProductGroups')"));
			objProductGroup.ProductGroupID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefProductGroups (product_group_id,line_item_id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate) VALUES ( " + Conversions.ToString(objProductGroup.ProductGroupID), ", "), Conversions.ToString(objProductGroup.LineItemID)), ",N'"), objProductGroup.ProductGroupName.Trim().Replace("'", "''")), "', N'"), objProductGroup.ProductGroupCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objProductGroup.SortOrder)), "', N'"), objProductGroup.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objProductGroup.IsReadOnly, "ReadOnly", "")), "', "), objProductGroup.EnteredBy), ", GetDate()) "));
			objProductGroup.ActivityLog.SQLType = "INSERT";
			objProductGroup.ActivityLog.TableName = "tblDefProductGroups";
			objProductGroup.ActivityLog.SQL = commandText;
			objProductGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductGroup.ActivityLog, sqlTransaction);
			objProductGroup.ActivityLog.FormAction = "Save";
			objProductGroup.ActivityLog.LogRef = Conversions.ToString(objProductGroup.ProductGroupID);
			objProductGroup.ActivityLog.RefType = "Product Group ID";
			UtilityDAL.BuildActivityLog(objProductGroup.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefproductgroups (product_group_id,line_item_id, field_name, field_code, sort_order, comments, readonly,enteredby, entereddate,candela_client_id) values ( " + Conversions.ToString(objProductGroup.ProductGroupID), ", "), Conversions.ToString(objProductGroup.LineItemID)), ",'"), objProductGroup.ProductGroupName.Trim().Replace("'", "\\'")), "', '"), objProductGroup.ProductGroupCode.Trim().Replace("'", "\\'")), "', '"), Conversions.ToString(objProductGroup.SortOrder)), "', '"), objProductGroup.Comments.Trim().Replace("'", "\\'")), "', '"), Interaction.IIf(objProductGroup.IsReadOnly, "ReadOnly", "")), "', "), objProductGroup.EnteredBy), ", now(),"), global::Utility.Utility.gintWebStoreID), ") "));
			objProductGroup.ActivityLog.SQLType = "INSERT";
			objProductGroup.ActivityLog.TableName = "tblDefProductGroups";
			objProductGroup.ActivityLog.SQL = commandText;
			objProductGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductGroup.ActivityLog, sqlTransaction);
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
	/// <param name="objProductGroup"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(ProductGroup objProductGroup)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefProductGroups SET  field_name = N'" + objProductGroup.ProductGroupName.Trim().Replace("'", "''"), "', "), " field_code = N'"), objProductGroup.ProductGroupCode.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objProductGroup.SortOrder)), "',  "), " comments = N'"), objProductGroup.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objProductGroup.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objProductGroup.EditedBy), ", "), " EditedDate= GetDate() "), " WHERE product_group_id = "), objProductGroup.ProductGroupID));
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductGroup.ActivityLog.SQLType = "UPDATE";
			objProductGroup.ActivityLog.TableName = "tblDefProductGroups";
			objProductGroup.ActivityLog.SQL = text;
			objProductGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductGroup.ActivityLog, sqlTransaction);
			objProductGroup.ActivityLog.FormAction = "Update";
			objProductGroup.ActivityLog.LogRef = Conversions.ToString(objProductGroup.ProductGroupID);
			objProductGroup.ActivityLog.RefType = "Product Group ID";
			UtilityDAL.BuildActivityLog(objProductGroup.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefproductgroups set  field_name = '" + objProductGroup.ProductGroupName.Trim().Replace("'", "\\'"), "', "), " field_code = '"), objProductGroup.ProductGroupCode.Trim().Replace("'", "\\'")), "', "), " sort_order = '"), Conversions.ToString(objProductGroup.SortOrder)), "',  "), " comments = '"), objProductGroup.Comments.Trim().Replace("'", "\\'")), "',  "), " readonly = '"), Interaction.IIf(objProductGroup.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objProductGroup.EditedBy), ", "), " EditedDate= now() "), " where product_group_id = "), objProductGroup.ProductGroupID), " and  candela_client_id="), global::Utility.Utility.gintWebStoreID), " "));
			objProductGroup.ActivityLog.SQLType = "UPDATE";
			objProductGroup.ActivityLog.TableName = "tblDefProductGroups";
			objProductGroup.ActivityLog.SQL = text;
			objProductGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductGroup.ActivityLog, sqlTransaction);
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

	public bool Deleted(ProductGroup objProductGroup)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefProductGroups  WHERE product_group_id = " + Conversions.ToString(objProductGroup.ProductGroupID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductGroup.ActivityLog.SQLType = "DELETE";
			objProductGroup.ActivityLog.TableName = "tblDefProductGroups";
			objProductGroup.ActivityLog.SQL = text;
			objProductGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductGroup.ActivityLog, sqlTransaction);
			objProductGroup.ActivityLog.FormAction = "Delete";
			objProductGroup.ActivityLog.LogRef = Conversions.ToString(objProductGroup.ProductGroupID);
			objProductGroup.ActivityLog.RefType = "Product Group ID";
			UtilityDAL.BuildActivityLog(objProductGroup.ActivityLog, sqlTransaction);
			text = "delete from tbldefproductgroups  where product_group_id = " + Conversions.ToString(objProductGroup.ProductGroupID) + " and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objProductGroup.ActivityLog.SQLType = "DELETE";
			objProductGroup.ActivityLog.TableName = "tblDefProductGroups";
			objProductGroup.ActivityLog.SQL = text;
			objProductGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductGroup.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     product_group_id AS [Product Group ID], line_item_id AS [Line Item ID], field_name AS [Product Group Name], field_code AS [Product Group Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM         tblDefProductGroups   LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefProductGroups.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefProductGroups.editedby  ORDER BY [Sort Order], [Product Group Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductGroupList.ToString());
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
