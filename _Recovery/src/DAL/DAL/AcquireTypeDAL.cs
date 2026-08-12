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
public class AcquireTypeDAL
{
	[DebuggerNonUserCode]
	public AcquireTypeDAL()
	{
	}

	/// <summary>
	///  Validate Record before Saving
	///  </summary>
	/// <param name="objAquireType">Object containing Record</param>
	/// <returns>True: if validation passed and vice versa.</returns>
	/// <remarks></remarks>
	public bool IsValidateForSave(AquireType objAquireType)
	{
		try
		{
			string commandText = "SELECT     CboTableName, CboID, ENGL_US, Urdu_PK,SortOrder,Comments,ReadOnly FROM         cboTableCollection  WHERE ENGL_US = N'" + objAquireType.AquireTypeName.Replace("'", "''") + "' AND CboTableName = N'" + "cboProductAcquireType".Replace("'", "''") + "' AND ID <> '" + Conversions.ToString(objAquireType.AquireTypeID) + "'";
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

	public bool IsValidateForDelete(AquireType objAquireType)
	{
		try
		{
			string commandText = "SELECT     *   FROM      tblDefProducts  WHERE Acquire_type = '" + objAquireType.AquireTypeCode + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("Acquire_type", Conversions.ToInteger(objAquireType.AquireTypeCode)))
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
	///  Add Record in Database
	///  </summary>
	/// <param name="objAquireType">Object containing Record</param>
	/// <returns>True: if Record is successfully added and vice versa</returns>
	/// <remarks></remarks>
	public bool Add(AquireType objAquireType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO cboTableCollection ( cboTableName, cboID,ENGL_US, SortOrder, Comments, ReadOnly, EnteredBy, EnteredDate)  VALUES ( N'" + "cboProductAcquireType".Replace("'", "''"), "', N'"), objAquireType.AquireTypeCode.Trim().Replace("'", "''")), "', N'"), objAquireType.AquireTypeName.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objAquireType.SortOrder)), "', N'"), objAquireType.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objAquireType.IsReadOnly, "ReadOnly", "")), "'  ,"), objAquireType.EnteredBy), ", GetDate()) "));
			objAquireType.AquireTypeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objAquireType.ActivityLog.SQLType = "INSERT";
			objAquireType.ActivityLog.TableName = "cboTableCollection";
			objAquireType.ActivityLog.SQL = text;
			objAquireType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objAquireType.ActivityLog, sqlTransaction);
			objAquireType.ActivityLog.FormAction = "Save";
			objAquireType.ActivityLog.LogRef = Conversions.ToString(objAquireType.AquireTypeID);
			objAquireType.ActivityLog.RefType = "Aquire Type ID";
			UtilityDAL.BuildActivityLog(objAquireType.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     ID AS [Acquire Type ID], ENGL_US AS [Acquire Type Name], cboID AS [Code], SortOrder AS [Sort Order],   Comments AS Comments, ReadOnly AS [Read Only],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM         cboTableCollection  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = cboTableCollection.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = cboTableCollection.editedby  WHERE cboTableName = N'" + "cboProductAcquireType".Replace("'", "''") + "'  ORDER BY SortOrder,[Acquire Type Name]";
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

	/// <summary>
	///  Update Record in Database
	///  </summary>
	/// <param name="objAquireType">Object containing New Record</param>
	/// <returns>True: if Updation is successfully processed and vice versa</returns>
	/// <remarks></remarks>
	public bool Update(AquireType objAquireType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE cboTableCollection SET  ENGL_US = N'" + objAquireType.AquireTypeName.Trim().Replace("'", "''"), "', "), " SortOrder = '"), Conversions.ToString(objAquireType.SortOrder)), "',  "), " Comments = N'"), objAquireType.Comments.Trim().Replace("'", "''")), "',  "), " ReadOnly = '"), Interaction.IIf(objAquireType.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objAquireType.EditedBy), ", "), " EditedDate= GetDate() "), " WHERE CboID = "), objAquireType.AquireTypeCode), " AND "), " CboTableName = '"), "cboProductAcquireType".Replace("'", "''")), "'"));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objAquireType.ActivityLog.SQLType = "UPDATE";
			objAquireType.ActivityLog.TableName = "cboTableCollection";
			objAquireType.ActivityLog.SQL = text;
			objAquireType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objAquireType.ActivityLog, sqlTransaction);
			objAquireType.ActivityLog.FormAction = "Update";
			objAquireType.ActivityLog.LogRef = Conversions.ToString(objAquireType.AquireTypeID);
			objAquireType.ActivityLog.RefType = "Aquire Type ID";
			UtilityDAL.BuildActivityLog(objAquireType.ActivityLog, sqlTransaction);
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

	public bool Deleted(AquireType objAquireType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM cboTableCollection  WHERE CboID = " + objAquireType.AquireTypeCode + " AND  CboTableName = '" + "cboProductAcquireType".Replace("'", "''") + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objAquireType.ActivityLog.SQLType = "DELETE";
			objAquireType.ActivityLog.TableName = "cboTableCollection";
			objAquireType.ActivityLog.SQL = text;
			objAquireType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objAquireType.ActivityLog, sqlTransaction);
			objAquireType.ActivityLog.FormAction = "Delete";
			objAquireType.ActivityLog.LogRef = Conversions.ToString(objAquireType.AquireTypeID);
			objAquireType.ActivityLog.RefType = "Aquire Type ID";
			UtilityDAL.BuildActivityLog(objAquireType.ActivityLog, sqlTransaction);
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
			string commandText = "SELECT isnull(MAX(CboID),0)+1 FROM cboTableCollection  WHERE CboTableName = 'cboProductAcquireType'";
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
