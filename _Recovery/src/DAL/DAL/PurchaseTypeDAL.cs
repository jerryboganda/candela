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
public class PurchaseTypeDAL
{
	[DebuggerNonUserCode]
	public PurchaseTypeDAL()
	{
	}

	public bool IsValidateForSave(PurchaseType objPurchaseType)
	{
		try
		{
			string commandText = "SELECT     CboTableName, CboID, ENGL_US, Urdu_PK,SortOrder,Comments,ReadOnly FROM         cboTableCollection  WHERE ENGL_US = N'" + objPurchaseType.PurchaseTypeName.Replace("'", "''") + "' AND CboTableName = N'" + "cboProductPurchaseType".Replace("'", "''") + "' AND ID <> '" + Conversions.ToString(objPurchaseType.PurchaseTypeID) + "'";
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
	/// <param name="objPurchaseType">Object containing Record</param>
	/// <returns>True: if validation passed and vice versa</returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(PurchaseType objPurchaseType)
	{
		try
		{
			string commandText = "SELECT     *   FROM      tblDefProducts  WHERE Purchase_type = '" + objPurchaseType.PurchaseTypeCode + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("Purchase_type", Conversions.ToInteger(objPurchaseType.PurchaseTypeCode)))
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

	public bool Add(PurchaseType objPurchaseType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO cboTableCollection ( cboTableName, cboID,ENGL_US, SortOrder, Comments, ReadOnly, EnteredBy, EnteredDate)  VALUES ( N'" + "cboProductPurchaseType".Replace("'", "''"), "', N'"), objPurchaseType.PurchaseTypeCode.Trim().Replace("'", "''")), "', N'"), objPurchaseType.PurchaseTypeName.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objPurchaseType.SortOrder)), "', N'"), objPurchaseType.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objPurchaseType.IsReadOnly, "ReadOnly", "")), "', "), objPurchaseType.EnteredBy), ", GetDate()) "));
			objPurchaseType.PurchaseTypeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objPurchaseType.ActivityLog.SQLType = "INSERT";
			objPurchaseType.ActivityLog.TableName = "cboTableCollection";
			objPurchaseType.ActivityLog.SQL = text;
			objPurchaseType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objPurchaseType.ActivityLog, sqlTransaction);
			objPurchaseType.ActivityLog.FormAction = "Save";
			objPurchaseType.ActivityLog.LogRef = Conversions.ToString(objPurchaseType.PurchaseTypeID);
			objPurchaseType.ActivityLog.RefType = "Purchase Type ID";
			UtilityDAL.BuildActivityLog(objPurchaseType.ActivityLog, sqlTransaction);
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
	///  Get all Records from Database
	///  </summary>
	/// <param name="strCondition">Condition in order to Filter Records</param>
	/// <returns>Data Table containing all Records</returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     ID AS [Purchase Type ID], ENGL_US AS [Purchase Type Name], cboID AS [Code], SortOrder AS [Sort Order],   Comments AS Comments, ReadOnly AS [Read Only],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate FROM         cboTableCollection  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = cboTableCollection.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = cboTableCollection.editedby  WHERE cboTableName = N'" + "cboProductPurchaseType".Replace("'", "''") + "'  ORDER BY SortOrder,[Purchase Type Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductAcquireTypeList.ToString());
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

	public bool Update(PurchaseType objPurchaseType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE cboTableCollection SET  ENGL_US = N'" + objPurchaseType.PurchaseTypeName.Trim().Replace("'", "''"), "', "), " SortOrder = '"), Conversions.ToString(objPurchaseType.SortOrder)), "',  "), " Comments = N'"), objPurchaseType.Comments.Trim().Replace("'", "''")), "',  "), " ReadOnly = '"), Interaction.IIf(objPurchaseType.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objPurchaseType.EditedBy), ", "), " EditedDate= GetDate() "), " WHERE CboID = "), objPurchaseType.PurchaseTypeCode), " AND "), " CboTableName = '"), "cboProductPurchaseType".Replace("'", "''")), "'"));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objPurchaseType.ActivityLog.SQLType = "UPDATE";
			objPurchaseType.ActivityLog.TableName = "cboTableCollection";
			objPurchaseType.ActivityLog.SQL = text;
			objPurchaseType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objPurchaseType.ActivityLog, sqlTransaction);
			objPurchaseType.ActivityLog.FormAction = "Update";
			objPurchaseType.ActivityLog.LogRef = Conversions.ToString(objPurchaseType.PurchaseTypeID);
			objPurchaseType.ActivityLog.RefType = "Purchase Type ID";
			UtilityDAL.BuildActivityLog(objPurchaseType.ActivityLog, sqlTransaction);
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
	/// <param name="objPurchaseType">Object containing Record to Delete</param>
	/// <returns>True: if Deletion is successfully processed and vice versa</returns>
	/// <remarks></remarks>
	public bool Deleted(PurchaseType objPurchaseType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM cboTableCollection  WHERE CboID = " + objPurchaseType.PurchaseTypeCode + " AND  CboTableName = '" + "cboProductPurchaseType".Replace("'", "''") + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objPurchaseType.ActivityLog.SQLType = "DELETE";
			objPurchaseType.ActivityLog.TableName = "cboTableCollection";
			objPurchaseType.ActivityLog.SQL = text;
			objPurchaseType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objPurchaseType.ActivityLog, sqlTransaction);
			objPurchaseType.ActivityLog.FormAction = "Delete";
			objPurchaseType.ActivityLog.LogRef = Conversions.ToString(objPurchaseType.PurchaseTypeID);
			objPurchaseType.ActivityLog.RefType = "Purchase Type ID";
			UtilityDAL.BuildActivityLog(objPurchaseType.ActivityLog, sqlTransaction);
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
			string commandText = "SELECT isnull(MAX(CboID),0)+1 FROM cboTableCollection  WHERE CboTableName = 'cboProductPurchaseType'";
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
