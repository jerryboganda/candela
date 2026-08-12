using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class LodisticPartnerDAL
{
	[DebuggerNonUserCode]
	public LodisticPartnerDAL()
	{
	}

	public bool IsValidateForSave(LogisticPartner objLogisticPartner)
	{
		try
		{
			string commandText = "SELECT     LogisticPartnerID  , CompanyName FROM         tblLogisticPartner  WHERE CompanyName = N'" + objLogisticPartner.CompanyName.Replace("'", "''") + "' AND LogisticPartnerID <> '" + Conversions.ToString(objLogisticPartner.LogisticPartnerID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     CompanyName, Code FROM         tblLogisticPartner  WHERE Code = N'" + objLogisticPartner.Code.Replace("'", "''") + "'  AND LogisticPartnerID <> '" + Conversions.ToString(objLogisticPartner.LogisticPartnerID) + "'";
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

	public bool IsValidateForDelete(LogisticPartner objLogisticPartner)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblSTRS  WHERE LogisticPartnerID = '" + Conversions.ToString(objLogisticPartner.LogisticPartnerID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSTRs)");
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

	public bool Add(LogisticPartner objLogisticPartner, DataTable Dt = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Insert Into [tblLogisticPartner]([CompanyName],[Code],[phone],[mobile] ,[EMail] ,[address],[ContactPerson], [enddate], EnteredBy, EnteredDateTime) VALUES ( N'" + objLogisticPartner.CompanyName.Trim().Replace("'", "''") + "', N'" + objLogisticPartner.Code.Trim().Replace("'", "''") + "', '" + objLogisticPartner.Phone.Trim().Replace("'", "''") + "', '" + objLogisticPartner.Mobile.Trim().Replace("'", "''") + "',N'" + objLogisticPartner.EMail.Trim().Replace("'", "''") + "',  N'" + objLogisticPartner.Address.Trim().Replace("'", "''") + "',  N'" + objLogisticPartner.ContactPerson.Trim().Replace("'", "''") + "',  ";
			text = (objLogisticPartner.EndDate.HasValue ? (text + "'" + objLogisticPartner.EndDate.Value.ToString("yyyy-MM-dd") + "'") : (text + "NULL"));
			text = text + "," + Conversions.ToString(objLogisticPartner.EnteredBy) + ", GetDate() ";
			text += " ) Select Ident_Current('tblLogisticPartner')";
			objLogisticPartner.LogisticPartnerID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			text = " Insert Into [tblLogisticPartner]([LogisticPartnerID],[CompanyName],[Code],[phone],[mobile] ,[EMail] ,[address],[ContactPerson], [enddate], EnteredBy, EnteredDateTime) VALUES ( " + Conversions.ToString(objLogisticPartner.LogisticPartnerID) + ", N'" + objLogisticPartner.CompanyName.Trim().Replace("'", "''") + "', N'" + objLogisticPartner.Code.Trim().Replace("'", "''") + "', '" + objLogisticPartner.Phone.Trim().Replace("'", "''") + "', '" + objLogisticPartner.Mobile.Trim().Replace("'", "''") + "',N'" + objLogisticPartner.EMail.Trim().Replace("'", "''") + "',  N'" + objLogisticPartner.Address.Trim().Replace("'", "''") + "',  N'" + objLogisticPartner.ContactPerson.Trim().Replace("'", "''") + "',  ";
			text = (objLogisticPartner.EndDate.HasValue ? (text + "'" + objLogisticPartner.EndDate.Value.ToString("yyyy-MM-dd") + "'") : (text + "NULL"));
			text = text + "," + Conversions.ToString(objLogisticPartner.EnteredBy) + ", GetDate() ) ";
			objLogisticPartner.ActivityLog.SQLType = "INSERT";
			objLogisticPartner.ActivityLog.TableName = "tblLogisticPartner";
			objLogisticPartner.ActivityLog.SQL = text;
			objLogisticPartner.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objLogisticPartner.ActivityLog, sqlTransaction);
			objLogisticPartner.ActivityLog.FormAction = "Save";
			objLogisticPartner.ActivityLog.LogRef = Conversions.ToString(objLogisticPartner.LogisticPartnerID);
			objLogisticPartner.ActivityLog.RefType = "Logistic Partner ID";
			UtilityDAL.BuildActivityLog(objLogisticPartner.ActivityLog, sqlTransaction);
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

	public bool Update(LogisticPartner objLogisticPartner, DataTable dt = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblLogisticPartner SET  CompanyName = N'" + objLogisticPartner.CompanyName.Trim().Replace("'", "''") + "',  Code = N'" + objLogisticPartner.Code.Trim().Replace("'", "''") + "',  Mobile = '" + objLogisticPartner.Mobile.Trim().Replace("'", "''") + "' ,  EMail = N'" + objLogisticPartner.EMail.Trim().Replace("'", "''") + "' ,  Address = N'" + objLogisticPartner.Address.Trim().Replace("'", "''") + "' ,  ContactPerson = N'" + objLogisticPartner.ContactPerson.Trim().Replace("'", "''") + "',   Phone = '" + objLogisticPartner.Phone.Trim().Replace("'", "''") + "',  ";
			text = (objLogisticPartner.EndDate.HasValue ? (text + "enddate = '" + objLogisticPartner.EndDate.Value.ToString("yyyy-MM-dd") + "'") : (text + "enddate =NULL "));
			text = text + ", EditedBy= " + Conversions.ToString(objLogisticPartner.EditedBy) + " , EditedDateTime= GetDate()";
			text = text + " WHERE LogisticPartnerID = " + Conversions.ToString(objLogisticPartner.LogisticPartnerID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objLogisticPartner.ActivityLog.SQLType = "UPDATE";
			objLogisticPartner.ActivityLog.TableName = "tblLogisticPartner";
			objLogisticPartner.ActivityLog.SQL = text;
			objLogisticPartner.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objLogisticPartner.ActivityLog, sqlTransaction);
			objLogisticPartner.ActivityLog.FormAction = "Update";
			objLogisticPartner.ActivityLog.LogRef = Conversions.ToString(objLogisticPartner.LogisticPartnerID);
			objLogisticPartner.ActivityLog.RefType = "LogisticPartner ID";
			UtilityDAL.BuildActivityLog(objLogisticPartner.ActivityLog, sqlTransaction);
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

	public bool Deleted(LogisticPartner objLogisticPartner)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblLogisticPartner  WHERE LogisticPartnerID = " + Conversions.ToString(objLogisticPartner.LogisticPartnerID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objLogisticPartner.ActivityLog.SQLType = "DELETE";
			objLogisticPartner.ActivityLog.TableName = "tblLogisticPartner";
			objLogisticPartner.ActivityLog.SQL = text;
			objLogisticPartner.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objLogisticPartner.ActivityLog, sqlTransaction);
			objLogisticPartner.ActivityLog.FormAction = "Delete";
			objLogisticPartner.ActivityLog.LogRef = Conversions.ToString(objLogisticPartner.LogisticPartnerID);
			objLogisticPartner.ActivityLog.RefType = "LogisticPartner ID";
			UtilityDAL.BuildActivityLog(objLogisticPartner.ActivityLog, sqlTransaction);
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
			string text = " SELECT     a.LogisticPartnerID AS [LogisticPartner ID], a.CompanyName AS [Company Name], a.Code AS [Code], a.ContactPerson AS [Contact Person], a.Phone ,  a.mobile AS Mobile, a.Email , a.address AS Address,   case when (a.Enddate is not null) then convert(bit,1) else convert(bit,0) end as [InActive],   EnteredUser.user_name AS [Entered By], EnteredDateTime, EditedUser.user_name AS [Edited By],EditedDateTime  FROM         tblLogisticPartner a   LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = a.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = a.editedby ";
			text += " ORDER BY [CompanyName] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString());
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

	protected virtual void Finalize()
	{
	}
}
