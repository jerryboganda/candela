using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class PatientDAL
{
	[DebuggerNonUserCode]
	public PatientDAL()
	{
	}

	public int Add(Patient objPatient)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tbldefCustomerPatients ( firstname, lastname, customerid, mobile1, mobile2, description, CustomerShopID , EnteredBy ,EnteredDate  )  VALUES ( N'" + objPatient.PatientFirstName.Trim().Replace("'", "''") + "', N'" + objPatient.PatientLastName.Trim().Replace("'", "''") + "', " + Conversions.ToString(objPatient.CustomerID) + ", '" + objPatient.Mobile1.Trim().Replace("'", "''") + "', '" + objPatient.Mobile2.Trim().Replace("'", "''") + "', N'" + objPatient.Description.Trim().Replace("'", "''") + "', " + Conversions.ToString(objPatient.CustomerShopID) + " ," + Conversions.ToString(objPatient.EnteredBy) + " ,'" + objPatient.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss") + "')  Select Ident_Current('tbldefCustomerPatients')";
			objPatient.PatientID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tbldefCustomerPatients (patientid, firstname, lastname, customerid, mobile1, mobile2, description, CustomerShopID, EnteredBy, EnteredDate )  VALUES (" + Conversions.ToString(objPatient.PatientID) + " ,N'" + objPatient.PatientFirstName.Trim().Replace("'", "''") + "', N'" + objPatient.PatientLastName.Trim().Replace("'", "''") + "', " + Conversions.ToString(objPatient.CustomerID) + ", '" + objPatient.Mobile1.Trim().Replace("'", "''") + "', '" + objPatient.Mobile2.Trim().Replace("'", "''") + "', N'" + objPatient.Description.Trim().Replace("'", "''") + "', " + Conversions.ToString(objPatient.CustomerShopID) + ", " + Conversions.ToString(objPatient.EnteredBy) + " ,'" + objPatient.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss") + "' )";
			objPatient.ActivityLog.SQLType = "INSERT";
			objPatient.ActivityLog.TableName = "tbldefCustomerPatients";
			objPatient.ActivityLog.SQL = commandText;
			objPatient.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objPatient.ActivityLog, sqlTransaction);
			objPatient.ActivityLog.FormAction = "Save";
			objPatient.ActivityLog.LogRef = Conversions.ToString(objPatient.PatientID);
			objPatient.ActivityLog.RefType = "Patient ID";
			UtilityDAL.BuildActivityLog(objPatient.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return objPatient.PatientID;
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

	public bool Update(Patient objPatient)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tbldefCustomerPatients SET  firstname = N'" + objPatient.PatientFirstName.Trim().Replace("'", "''") + "',  lastname = N'" + objPatient.PatientLastName.Trim().Replace("'", "''") + "',  mobile1 = N'" + objPatient.Mobile1.Trim().Replace("'", "''") + "',   mobile2 = N'" + objPatient.Mobile2.Trim().Replace("'", "''") + "',   description = N'" + objPatient.Description.Trim().Replace("'", "''") + "',  EditedBy = " + Conversions.ToString(objPatient.EditedBy) + ",  EditedDate = '" + objPatient.EditedDate.ToString("yyyy-MM-dd hh:mm:ss") + "'  WHERE patientid = " + Conversions.ToString(objPatient.PatientID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objPatient.ActivityLog.SQLType = "UPDATE";
			objPatient.ActivityLog.TableName = "tbldefCustomerPatients";
			objPatient.ActivityLog.SQL = text;
			objPatient.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objPatient.ActivityLog, sqlTransaction);
			objPatient.ActivityLog.FormAction = "Update";
			objPatient.ActivityLog.LogRef = Conversions.ToString(objPatient.PatientID);
			objPatient.ActivityLog.RefType = "Patient ID";
			UtilityDAL.BuildActivityLog(objPatient.ActivityLog, sqlTransaction);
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

	public bool Deleted(Patient objPatient)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tbldefCustomerPatients  WHERE patientid = " + Conversions.ToString(objPatient.PatientID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objPatient.ActivityLog.SQLType = "DELETE";
			objPatient.ActivityLog.TableName = "tbldefCustomerPatients";
			objPatient.ActivityLog.SQL = text;
			objPatient.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objPatient.ActivityLog, sqlTransaction);
			objPatient.ActivityLog.FormAction = "Delete";
			objPatient.ActivityLog.LogRef = Conversions.ToString(objPatient.PatientID);
			objPatient.ActivityLog.RefType = "Patient ID";
			UtilityDAL.BuildActivityLog(objPatient.ActivityLog, sqlTransaction);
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
			string selectCommandText = " select PatientID as [Patient ID], firstname as [Patient First Name], lastname as [Patient last Name],  member_name as [Customer Name], RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6)     + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer Code], member_id as [Customer ID], mobile1 as [Mobile 1],   mobile2 as [Mobile 2], Description, tbldefCustomerPatients.CustomerShopID as [Shop ID],   user1.user_name as [Entered By], tbldefCustomerPatients.entereddate as [Entered Date],    user2.user_name as [Edited By], tbldefCustomerPatients.editeddate as [Edited Date]   from tbldefCustomerPatients  inner join tblmemberinfo  on tbldefCustomerPatients.customerid = tblmemberinfo.member_id and tbldefCustomerPatients.CustomerShopID = tblmemberinfo.shop_id   inner join tblDefShops on tblDefShops.shop_id =  tbldefCustomerPatients.CustomerShopID  left join tblsecurityuser User1 on User1.user_id =  tbldefCustomerPatients.enteredby  left join tblsecurityuser User2 on User2.user_id =  tbldefCustomerPatients.editedby ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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
