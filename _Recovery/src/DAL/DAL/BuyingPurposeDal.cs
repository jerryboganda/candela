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
public class BuyingPurposeDal
{
	[DebuggerNonUserCode]
	public BuyingPurposeDal()
	{
	}

	public bool IsValidateForSave(BuyingPurpose objBuyingPurpose)
	{
		try
		{
			string commandText = "SELECT     Buying_purpose_code  FROM         tblDefBuyingpurpose  WHERE Buying_purpose_code = N'" + objBuyingPurpose.BuyingPurposeCode.Replace("'", "''") + "' AND Buying_purpose_id <> '" + Conversions.ToString(objBuyingPurpose.BuyingPurposeId) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				throw new Exception("Buying Purpose Name Already Exists");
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

	public bool IsValidateForDelete(BuyingPurpose objBuyingPurpose)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblsales  WHERE buyingpurposeid = '" + Conversions.ToString(objBuyingPurpose.BuyingPurposeId) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblsales)");
				}
			}
			commandText = "SELECT     *   FROM         tblSalesHolding  WHERE buyingpurposeid = '" + Conversions.ToString(objBuyingPurpose.BuyingPurposeId) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSalesHolding)");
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

	public bool Add(BuyingPurpose BuyingPurpose)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefBuyingpurpose ( Buying_purpose_code, sort_order, Description, readonly, EnteredBy, EnteredDate)  VALUES (  N'" + BuyingPurpose.BuyingPurposeCode.Trim().Replace("'", "''"), "', "), Conversions.ToString(BuyingPurpose.SortOrder)), ", N'"), BuyingPurpose.Description.Trim().Replace("'", "''")), "', '"), Interaction.IIf(BuyingPurpose.IsReadOnly, "ReadOnly", "")), "', "), BuyingPurpose.EnteredBy), ", GetDate()) "), " Select Ident_Current('tblDefBuyingpurpose')"));
			BuyingPurpose.BuyingPurposeId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefBuyingpurpose ( Buying_purpose_id, Buying_purpose_code, sort_order, Description, readonly, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(BuyingPurpose.BuyingPurposeId), ", N'"), BuyingPurpose.BuyingPurposeCode.Trim().Replace("'", "''")), "', "), Conversions.ToString(BuyingPurpose.SortOrder)), ", N'"), BuyingPurpose.Description.Trim().Replace("'", "''")), "', '"), Interaction.IIf(BuyingPurpose.IsReadOnly, "ReadOnly", "")), "', "), BuyingPurpose.EnteredBy), ", GetDate()) "));
			BuyingPurpose.ActivityLog.SQLType = "INSERT";
			BuyingPurpose.ActivityLog.TableName = "tblDefBuyingpurpose";
			BuyingPurpose.ActivityLog.SQL = commandText;
			BuyingPurpose.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(BuyingPurpose.ActivityLog, sqlTransaction);
			BuyingPurpose.ActivityLog.FormAction = "Save";
			BuyingPurpose.ActivityLog.LogRef = Conversions.ToString(BuyingPurpose.BuyingPurposeId);
			BuyingPurpose.ActivityLog.RefType = "Buying Purpose ID";
			UtilityDAL.BuildActivityLog(BuyingPurpose.ActivityLog, sqlTransaction);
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

	public bool Update(BuyingPurpose objBuyingPurpose)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefBuyingpurpose SET  Buying_purpose_code = N'" + objBuyingPurpose.BuyingPurposeCode.Trim().Replace("'", "''"), "', "), " sort_order = "), Conversions.ToString(objBuyingPurpose.SortOrder)), ",  "), " Description = N'"), objBuyingPurpose.Description.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objBuyingPurpose.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objBuyingPurpose.EditedBy), ", "), " EditedDate= GetDate()"), " WHERE Buying_purpose_id = "), objBuyingPurpose.BuyingPurposeId));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objBuyingPurpose.ActivityLog.SQLType = "UPDATE";
			objBuyingPurpose.ActivityLog.TableName = "tblDefBuyingpurpose";
			objBuyingPurpose.ActivityLog.SQL = text;
			objBuyingPurpose.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objBuyingPurpose.ActivityLog, sqlTransaction);
			objBuyingPurpose.ActivityLog.FormAction = "Update";
			objBuyingPurpose.ActivityLog.LogRef = Conversions.ToString(objBuyingPurpose.BuyingPurposeId);
			objBuyingPurpose.ActivityLog.RefType = "Buying Purpose ID";
			UtilityDAL.BuildActivityLog(objBuyingPurpose.ActivityLog, sqlTransaction);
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

	public bool Deleted(BuyingPurpose objBuyingPurpose)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefBuyingpurpose  WHERE Buying_purpose_id = " + Conversions.ToString(objBuyingPurpose.BuyingPurposeId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objBuyingPurpose.ActivityLog.SQLType = "DELETE";
			objBuyingPurpose.ActivityLog.TableName = "tblDefBuyingpurpose";
			objBuyingPurpose.ActivityLog.SQL = text;
			objBuyingPurpose.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objBuyingPurpose.ActivityLog, sqlTransaction);
			objBuyingPurpose.ActivityLog.FormAction = "Delete";
			objBuyingPurpose.ActivityLog.LogRef = Conversions.ToString(objBuyingPurpose.BuyingPurposeId);
			objBuyingPurpose.ActivityLog.RefType = "Buying Purpose id";
			UtilityDAL.BuildActivityLog(objBuyingPurpose.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     Buying_purpose_id [Buying Purpose ID],  Buying_purpose_code [Buying Purpose Code],  cast( sort_order as varchar) [Sort Order], Description [Description], readonly [Read Only],  EnteredBy AS [Entered By],EnteredDate,EditedBy AS [Edited By],EditedDate  FROM         tblDefBuyingpurpose  ORDER BY sort_order, Buying_purpose_code ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetBuyingPurposeList.ToString());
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
