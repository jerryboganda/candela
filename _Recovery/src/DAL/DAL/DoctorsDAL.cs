using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class DoctorsDAL
{
	[DebuggerNonUserCode]
	public DoctorsDAL()
	{
	}

	public int Add(Doctors objDoctors)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tbldefDoctors ( Salutation, FirstName, LastName, Specialization, Education, Mobile1, Mobile2, Landline, Description, EnteredDate, EnteredBy)  VALUES ( N'" + objDoctors.Salutation.Trim().Replace("'", "''") + "', N'" + objDoctors.FirstName.Trim().Replace("'", "''") + "', N'" + objDoctors.LastName.Trim().Replace("'", "''") + "', N'" + objDoctors.Specialization.Trim().Replace("'", "''") + "',  N'" + objDoctors.Education.Trim().Replace("'", "''") + "', N'" + objDoctors.Mobile1.Trim().Replace("'", "''") + "', N'" + objDoctors.Mobile2.Trim().Replace("'", "''") + "', N'" + objDoctors.Landline.Trim().Replace("'", "''") + "', N'" + objDoctors.Description.Trim().Replace("'", "''") + "', GetDate(), " + Conversions.ToString(objDoctors.EnteredBy) + ")  Select Ident_Current('tbldefDoctors')";
			objDoctors.DoctorID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tbldefDoctors (DoctorID, Salutation, FirstName, LastName, Specialization, Education, Mobile1, Mobile2, Landline, Description, EnteredDate, EnteredBy)  VALUES ( " + Conversions.ToString(objDoctors.DoctorID) + ",N'" + objDoctors.Salutation.Trim().Replace("'", "''") + "', N'" + objDoctors.FirstName.Trim().Replace("'", "''") + "', N'" + objDoctors.LastName.Trim().Replace("'", "''") + "', N'" + objDoctors.Specialization.Trim().Replace("'", "''") + "',  N'" + objDoctors.Education.Trim().Replace("'", "''") + "', N'" + objDoctors.Mobile1.Trim().Replace("'", "''") + "', N'" + objDoctors.Mobile2.Trim().Replace("'", "''") + "', N'" + objDoctors.Landline.Trim().Replace("'", "''") + "', N'" + objDoctors.Description.Trim().Replace("'", "''") + "', GetDate(), " + Conversions.ToString(objDoctors.EnteredBy) + ") ";
			objDoctors.ActivityLog.SQLType = "INSERT";
			objDoctors.ActivityLog.TableName = "tbldefDoctors";
			objDoctors.ActivityLog.SQL = commandText;
			objDoctors.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objDoctors.ActivityLog, sqlTransaction);
			objDoctors.ActivityLog.FormAction = "Save";
			objDoctors.ActivityLog.LogRef = Conversions.ToString(objDoctors.DoctorID);
			objDoctors.ActivityLog.RefType = "Doctor ID";
			UtilityDAL.BuildActivityLog(objDoctors.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return objDoctors.DoctorID;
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

	public bool Update(Doctors objDoctors)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tbldefDoctors SET  Salutation = N'" + objDoctors.Salutation.Trim().Replace("'", "''") + "',  FirstName = N'" + objDoctors.FirstName.Trim().Replace("'", "''") + "',  LastName = N'" + objDoctors.LastName.Trim().Replace("'", "''") + "',  Specialization = N'" + objDoctors.Specialization.Trim().Replace("'", "''") + "',  Education = N'" + objDoctors.Education.Trim().Replace("'", "''") + "',  Mobile1 = N'" + objDoctors.Mobile1.Trim().Replace("'", "''") + "',  Mobile2= N'" + objDoctors.Mobile2.Trim().Replace("'", "''") + "',  Landline= N'" + objDoctors.Landline.Trim().Replace("'", "''") + "',  Description= N'" + objDoctors.Description.Trim().Replace("'", "''") + "',  EditedBy= " + Conversions.ToString(objDoctors.EditedBy) + ",  EditedDate = GetDate() WHERE DoctorID = " + Conversions.ToString(objDoctors.DoctorID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objDoctors.ActivityLog.SQLType = "UPDATE";
			objDoctors.ActivityLog.TableName = "tbldefDoctors";
			objDoctors.ActivityLog.SQL = text;
			objDoctors.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objDoctors.ActivityLog, sqlTransaction);
			objDoctors.ActivityLog.FormAction = "Update";
			objDoctors.ActivityLog.LogRef = Conversions.ToString(objDoctors.DoctorID);
			objDoctors.ActivityLog.RefType = "Doctor ID";
			UtilityDAL.BuildActivityLog(objDoctors.ActivityLog, sqlTransaction);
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

	public bool Deleted(Doctors objDoctors)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tbldefDoctors  WHERE DoctorID = " + Conversions.ToString(objDoctors.DoctorID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objDoctors.ActivityLog.SQLType = "DELETE";
			objDoctors.ActivityLog.TableName = "tbldefDoctors";
			objDoctors.ActivityLog.SQL = text;
			objDoctors.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objDoctors.ActivityLog, sqlTransaction);
			objDoctors.ActivityLog.FormAction = "Delete";
			objDoctors.ActivityLog.LogRef = Conversions.ToString(objDoctors.DoctorID);
			objDoctors.ActivityLog.RefType = "Doctor ID";
			UtilityDAL.BuildActivityLog(objDoctors.ActivityLog, sqlTransaction);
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
			string selectCommandText = " select DoctorID,Salutation,FirstName as [FirstName],LastName as [LastName],Specialization,Education,Mobile1 as [Mobile1],Mobile2 as [Mobile2],Landline,Description, EnteredDate,EnteredBy, S.User_Name [Entered By], EditedDate, EditedBy, SE.User_Name [Edited By] from tblDefDoctors D inner join tblSecurityUser S on D.EnteredBy = S.User_Id  left outer join tblSecurityUser SE on D.EditedBy = SE.User_Id order by DoctorId desc ";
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
