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
public class CustomerGroupTypeDAL
{
	[DebuggerNonUserCode]
	public CustomerGroupTypeDAL()
	{
	}

	public int GetMaxCboID()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string cmdText = "SELECT isnull(MAX(CboID),0)+1 FROM cboTableCollection  WHERE CboTableName = 'tblDefMamberShipGroups'";
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			return Conversions.ToInteger(sqlCommand.ExecuteScalar());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool IsValidateForSave(ManufacturedBy objManufacturedBy)
	{
		try
		{
			string commandText = "SELECT     CboTableName, CboID, ENGL_US, Urdu_PK,SortOrder,Comments,ReadOnly FROM         cboTableCollection  WHERE ENGL_US = N'" + objManufacturedBy.ManufacturedByName.Replace("'", "''") + "' AND CboTableName = N'" + "tblDefMamberShipGroups".Replace("'", "''") + "' AND CboID <> " + Conversions.ToString(objManufacturedBy.ManufacturedByID) + "";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gmsgGroupNameExists);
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

	public bool IsValidateForDelete(int code)
	{
		try
		{
			string commandText = "SELECT     *   FROM      tblMemberInfo  WHERE group_id = " + Conversions.ToString(code) + " ";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblMemberInfo)");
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

	public bool Add(ManufacturedBy objManufacturedBy)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO cboTableCollection ( cboTableName, cboID,ENGL_US, SortOrder, Comments, ReadOnly, EnteredBy, EnteredDate)  VALUES ( N'" + "tblDefMamberShipGroups".Replace("'", "''"), "', "), Conversions.ToString(objManufacturedBy.ManufacturedByID)), ", N'"), objManufacturedBy.ManufacturedByName.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objManufacturedBy.SortOrder)), "', N'"), objManufacturedBy.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objManufacturedBy.IsReadOnly, "ReadOnly", "")), "', "), objManufacturedBy.EnteredBy), ", GetDate()) "));
			objManufacturedBy.ManufacturedByID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objManufacturedBy.ActivityLog.SQLType = "INSERT";
			objManufacturedBy.ActivityLog.TableName = "cboTableCollection";
			objManufacturedBy.ActivityLog.SQL = text;
			objManufacturedBy.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objManufacturedBy.ActivityLog, sqlTransaction);
			objManufacturedBy.ActivityLog.FormAction = "Save";
			objManufacturedBy.ActivityLog.LogRef = Conversions.ToString(objManufacturedBy.ManufacturedByID);
			objManufacturedBy.ActivityLog.RefType = "Membership Group ID";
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

	public bool Update(ManufacturedBy objManufacturedBy)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE cboTableCollection SET  ENGL_US = N'" + objManufacturedBy.ManufacturedByName.Trim().Replace("'", "''"), "', "), " SortOrder = '"), Conversions.ToString(objManufacturedBy.SortOrder)), "',  "), " Comments = N'"), objManufacturedBy.Comments.Trim().Replace("'", "''")), "',  "), " ReadOnly = '"), Interaction.IIf(objManufacturedBy.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objManufacturedBy.EditedBy), ", "), " EditedDate= GetDate() "), " WHERE CboID = "), objManufacturedBy.ManufacturedByID), " AND "), " CboTableName = '"), "tblDefMamberShipGroups".Replace("'", "''")), "'"));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objManufacturedBy.ActivityLog.SQLType = "UPDATE";
			objManufacturedBy.ActivityLog.TableName = "cboTableCollection";
			objManufacturedBy.ActivityLog.SQL = text;
			objManufacturedBy.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objManufacturedBy.ActivityLog, sqlTransaction);
			objManufacturedBy.ActivityLog.FormAction = "Update";
			objManufacturedBy.ActivityLog.LogRef = Conversions.ToString(objManufacturedBy.ManufacturedByID);
			objManufacturedBy.ActivityLog.RefType = "Membership Group ID";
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

	public bool Deleted(ManufacturedBy objManufacturedBy)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM cboTableCollection  WHERE CboID = " + Conversions.ToString(objManufacturedBy.ManufacturedByID) + " AND  CboTableName = '" + "tblDefMamberShipGroups".Replace("'", "''") + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objManufacturedBy.ActivityLog.SQLType = "DELETE";
			objManufacturedBy.ActivityLog.TableName = "cboTableCollection";
			objManufacturedBy.ActivityLog.SQL = text;
			objManufacturedBy.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objManufacturedBy.ActivityLog, sqlTransaction);
			objManufacturedBy.ActivityLog.FormAction = "Delete";
			objManufacturedBy.ActivityLog.LogRef = Conversions.ToString(objManufacturedBy.ManufacturedByID);
			objManufacturedBy.ActivityLog.RefType = "Membership Group ID";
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
}
