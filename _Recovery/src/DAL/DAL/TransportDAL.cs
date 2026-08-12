using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class TransportDAL
{
	[DebuggerNonUserCode]
	public TransportDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT  tbldefRegisterTransports.Mode , cboTableCollection." + global::Utility.Utility.gstrSystemLanguage + " as [TransportMode], tbldefRegisterTransports.ID, tbldefRegisterTransports.VehicleNumber,  tbldefRegisterTransports.Name ,  tbldefRegisterTransports.IdNumber [ID Number],  tbldefRegisterTransports.Commissionid  , tblDefTourCommissions.Name as Commission ,   EnteredUser.user_name AS [Entered By],tbldefRegisterTransports.EnteredDate,EditedUser.user_name AS [Edited By], tbldefRegisterTransports.EditedDate  FROM         tbldefRegisterTransports  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tbldefRegisterTransports.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tbldefRegisterTransports.editedby inner join cboTableCollection  on  tbldefRegisterTransports.Mode =    cboTableCollection.cboId Left Outer join tblDefTourCommissions on tbldefRegisterTransports.Commissionid = tblDefTourCommissions.id  where cboTableCollection.cbotablename = 'TransportMode'  ORDER BY  Name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("TourchCompanies");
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

	public bool IsValidateForDelete(Transport objTourTransport)
	{
		try
		{
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidateForSave(Transport objTourTransport)
	{
		try
		{
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(Transport objTourTransport)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		int iD = objTourTransport.ID;
		try
		{
			string commandText;
			if (objTourTransport.ID <= 0)
			{
				commandText = "INSERT INTO tbldefRegisterTransports ( Mode, VehicleNumber,  name,Commissionid, IdNumber,  EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objTourTransport.Mode) + ",  N'" + objTourTransport.VehiceNumber.Trim().Replace("'", "''") + "',  N'" + objTourTransport.Name.Trim().Replace("'", "''") + "', " + Conversions.ToString(objTourTransport.Commission) + ",N'" + objTourTransport.IDNumber.Trim().Replace("'", "''") + "'," + Conversions.ToString(objTourTransport.EnteredBy) + ", GetDate())  Select Ident_Current('tbldefRegisterTransports')";
				objTourTransport.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tbldefRegisterTransports (Id,  Mode, VehicleNumber,  name,Commissionid, IdNumber,  EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objTourTransport.ID) + "," + Conversions.ToString(objTourTransport.Mode) + ",  N'" + objTourTransport.VehiceNumber.Trim().Replace("'", "''") + "',  N'" + objTourTransport.Name.Trim().Replace("'", "''") + "', " + Conversions.ToString(objTourTransport.Commission) + ",N'" + objTourTransport.IDNumber.Trim().Replace("'", "''") + "'," + Conversions.ToString(objTourTransport.EnteredBy) + ", GetDate()) ";
			}
			else
			{
				commandText = "set identity_insert tbldefRegisterTransports on;INSERT INTO tbldefRegisterTransports (Id,  Mode, VehicleNumber,  name,Commissionid, IdNumber,  EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objTourTransport.ID) + "," + Conversions.ToString(objTourTransport.Mode) + ",  N'" + objTourTransport.VehiceNumber.Trim().Replace("'", "''") + "',  N'" + objTourTransport.Name.Trim().Replace("'", "''") + "', " + Conversions.ToString(objTourTransport.Commission) + ",N'" + objTourTransport.IDNumber.Trim().Replace("'", "''") + "'," + Conversions.ToString(objTourTransport.EnteredBy) + ", GetDate()) set identity_insert tbldefRegisterTransports off;";
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				commandText = "INSERT INTO tbldefRegisterTransports (Id,  Mode, VehicleNumber,  name,Commissionid, IdNumber,  EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objTourTransport.ID) + "," + Conversions.ToString(objTourTransport.Mode) + ",  N'" + objTourTransport.VehiceNumber.Trim().Replace("'", "''") + "',  N'" + objTourTransport.Name.Trim().Replace("'", "''") + "', " + Conversions.ToString(objTourTransport.Commission) + ",N'" + objTourTransport.IDNumber.Trim().Replace("'", "''") + "'," + Conversions.ToString(objTourTransport.EnteredBy) + ", GetDate()) ";
			}
			if (iD <= 0)
			{
				objTourTransport.ActivityLog.SQLType = "INSERT";
				objTourTransport.ActivityLog.TableName = "tbldefRegisterTransports";
				objTourTransport.ActivityLog.SQL = commandText;
				objTourTransport.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objTourTransport.ActivityLog, sqlTransaction);
			}
			objTourTransport.ActivityLog.FormAction = "Save";
			objTourTransport.ActivityLog.LogRef = Conversions.ToString(objTourTransport.ID);
			objTourTransport.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourTransport.ActivityLog, sqlTransaction);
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

	public bool Update(Transport objTourTransport)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tbldefRegisterTransports SET  Mode = " + Conversions.ToString(objTourTransport.Mode) + ",  name = N'" + objTourTransport.Name.Trim().Replace("'", "''") + "',  VehicleNumber = N'" + objTourTransport.VehiceNumber.Trim().Replace("'", "''") + "',  IDNumber = N'" + objTourTransport.IDNumber.Trim().Replace("'", "''") + "',   Commissionid = " + Conversions.ToString(objTourTransport.Commission) + ",   EditedBy= " + Conversions.ToString(objTourTransport.EditedBy) + ",  EditedDate= GetDate() WHERE id = " + Conversions.ToString(objTourTransport.ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTourTransport.ActivityLog.SQLType = "UPDATE";
			objTourTransport.ActivityLog.TableName = "tbldefRegisterTransports";
			objTourTransport.ActivityLog.SQL = text;
			objTourTransport.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourTransport.ActivityLog, sqlTransaction);
			objTourTransport.ActivityLog.FormAction = "Update";
			objTourTransport.ActivityLog.LogRef = Conversions.ToString(objTourTransport.ID);
			objTourTransport.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourTransport.ActivityLog, sqlTransaction);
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

	public bool Deleted(Transport objTourTransport)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tbldefRegisterTransports  WHERE id = " + Conversions.ToString(objTourTransport.ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTourTransport.ActivityLog.SQLType = "DELETE";
			objTourTransport.ActivityLog.TableName = "tbldefRegisterTransports";
			objTourTransport.ActivityLog.SQL = text;
			objTourTransport.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourTransport.ActivityLog, sqlTransaction);
			objTourTransport.ActivityLog.FormAction = "Delete";
			objTourTransport.ActivityLog.LogRef = Conversions.ToString(objTourTransport.ID);
			objTourTransport.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourTransport.ActivityLog, sqlTransaction);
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

	public DataTable GetTransportModes()
	{
		try
		{
			string strSql = "Select CBOID , " + global::Utility.Utility.gstrSystemLanguage + " as Name from cbotablecollection where cbotableName = 'TransportMode' ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
