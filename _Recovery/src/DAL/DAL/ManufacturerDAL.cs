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
public class ManufacturerDAL
{
	[DebuggerNonUserCode]
	public ManufacturerDAL()
	{
	}

	public bool IsValidateForSave(ManufacturedBy objManufacturedBy)
	{
		try
		{
			string commandText = "SELECT     CboTableName, CboID, ENGL_US, Urdu_PK,SortOrder,Comments,ReadOnly FROM         cboTableCollection  WHERE ENGL_US = N'" + objManufacturedBy.ManufacturedByName.Replace("'", "''") + "' AND CboTableName = N'" + "cboProductManufacturedBy".Replace("'", "''") + "' AND ID <> '" + Conversions.ToString(objManufacturedBy.ManufacturedByID) + "'";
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
	/// <param name="objManufacturedBy">Object containing Record</param>
	/// <returns>True: if validation passed and vice versa</returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(ManufacturedBy objManufacturedBy)
	{
		try
		{
			string commandText = "SELECT     *   FROM      tblDefProducts  WHERE Manufacture_type = '" + objManufacturedBy.ManufacturedByCode + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("Manufacture_type", Conversions.ToInteger(objManufacturedBy.ManufacturedByCode)))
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

	public bool Add(ManufacturedBy objManufacturedBy)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO cboTableCollection ( cboTableName, cboID,ENGL_US, SortOrder, Comments, ReadOnly, EnteredBy, EnteredDate)  VALUES ( N'" + "cboProductManufacturedBy".Replace("'", "''"), "', N'"), objManufacturedBy.ManufacturedByCode.Trim().Replace("'", "''")), "', N'"), objManufacturedBy.ManufacturedByName.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objManufacturedBy.SortOrder)), "', N'"), objManufacturedBy.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objManufacturedBy.IsReadOnly, "ReadOnly", "")), "', "), objManufacturedBy.EnteredBy), ", GetDate()) "));
			objManufacturedBy.ManufacturedByID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objManufacturedBy.ActivityLog.SQLType = "INSERT";
			objManufacturedBy.ActivityLog.TableName = "cboTableCollection";
			objManufacturedBy.ActivityLog.SQL = text;
			objManufacturedBy.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objManufacturedBy.ActivityLog, sqlTransaction);
			objManufacturedBy.ActivityLog.FormAction = "Save";
			objManufacturedBy.ActivityLog.LogRef = Conversions.ToString(objManufacturedBy.ManufacturedByID);
			objManufacturedBy.ActivityLog.RefType = "Manufactured By ID";
			UtilityDAL.BuildActivityLog(objManufacturedBy.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     ID AS [Manufacturer ID], ENGL_US AS [Manufacturer Name], cboID AS [Code], SortOrder AS [Sort Order],   Comments AS Comments, ReadOnly AS [Read Only],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate FROM         cboTableCollection   LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = cboTableCollection.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = cboTableCollection.editedby  WHERE cboTableName = N'" + "cboProductManufacturedBy".Replace("'", "''") + "'  ORDER BY SortOrder,[Manufacturer Name]";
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

	public bool Update(ManufacturedBy objManufacturedBy)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE cboTableCollection SET  ENGL_US = N'" + objManufacturedBy.ManufacturedByName.Trim().Replace("'", "''"), "', "), " SortOrder = '"), Conversions.ToString(objManufacturedBy.SortOrder)), "',  "), " Comments = N'"), objManufacturedBy.Comments.Trim().Replace("'", "''")), "',  "), " ReadOnly = '"), Interaction.IIf(objManufacturedBy.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objManufacturedBy.EditedBy), ", "), " EditedDate= GetDate() "), " WHERE CboID = "), objManufacturedBy.ManufacturedByCode), " AND "), " CboTableName = '"), "cboProductManufacturedBy".Replace("'", "''")), "'"));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objManufacturedBy.ActivityLog.SQLType = "UPDATE";
			objManufacturedBy.ActivityLog.TableName = "cboTableCollection";
			objManufacturedBy.ActivityLog.SQL = text;
			objManufacturedBy.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objManufacturedBy.ActivityLog, sqlTransaction);
			objManufacturedBy.ActivityLog.FormAction = "Update";
			objManufacturedBy.ActivityLog.LogRef = Conversions.ToString(objManufacturedBy.ManufacturedByID);
			objManufacturedBy.ActivityLog.RefType = "Manufactured By ID";
			UtilityDAL.BuildActivityLog(objManufacturedBy.ActivityLog, sqlTransaction);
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
	/// <param name="objManufacturedBy">Object containing Record to Delete</param>
	/// <returns>True: if Deletion is successfully processed and vice versa</returns>
	/// <remarks></remarks>
	public bool Deleted(ManufacturedBy objManufacturedBy)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM cboTableCollection  WHERE CboID = " + objManufacturedBy.ManufacturedByCode + " AND  CboTableName = '" + "cboProductManufacturedBy".Replace("'", "''") + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objManufacturedBy.ActivityLog.SQLType = "DELETE";
			objManufacturedBy.ActivityLog.TableName = "cboTableCollection";
			objManufacturedBy.ActivityLog.SQL = text;
			objManufacturedBy.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objManufacturedBy.ActivityLog, sqlTransaction);
			objManufacturedBy.ActivityLog.FormAction = "Delete";
			objManufacturedBy.ActivityLog.LogRef = Conversions.ToString(objManufacturedBy.ManufacturedByID);
			objManufacturedBy.ActivityLog.RefType = "Manufactured By ID";
			UtilityDAL.BuildActivityLog(objManufacturedBy.ActivityLog, sqlTransaction);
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
			string commandText = "SELECT isnull(MAX(CboID),0)+1 FROM cboTableCollection  WHERE CboTableName = 'cboProductManufacturedBy'";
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
