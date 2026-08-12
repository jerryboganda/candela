using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class TourBusDriverDAL
{
	[DebuggerNonUserCode]
	public TourBusDriverDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT  tblDefTourBusDrivers.CompanyID , ParentCompany.name as [Company], tblDefTourBusDrivers.ID,  tblDefTourBusDrivers.Code ,tblDefTourBusDrivers.Name ,  tblDefTourBusDrivers.IdNumber [ID Number],   tblDefTourBusDrivers.License ,  tblDefTourBusDrivers.ContactNumber [Contact #], tblDefTourBusDrivers.Commissionid , tblDefTourCommissions.Name as Commission ,  tblDefTourBusDrivers.IsFreelance, tblDefTourBusDrivers.FreelanceCommissionid,  FLC.Name as FreelanceCommission ,   EnteredUser.user_name AS [Entered By],tblDefTourBusDrivers.EnteredDate,EditedUser.user_name AS [Edited By], tblDefTourBusDrivers.EditedDate, tblDefTourBusDrivers.Address  FROM         tblDefTourBusDrivers  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefTourBusDrivers.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefTourBusDrivers.editedby left outer join tblDefTourcompanies as ParentCompany on  tblDefTourBusDrivers.CompanyID =    ParentCompany.Id Left Outer join tblDefTourCommissions on tblDefTourBusDrivers.Commissionid = tblDefTourCommissions.id  Left Outer join tblDefTourCommissions FLC on tblDefTourBusDrivers.FreelanceCommissionid = FLC.id  ORDER BY  Name ";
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

	public bool IsValidateForDelete(TourBusDriver objTourBusDriver)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select * from tbltourmaster where driverid = " + Conversions.ToString(objTourBusDriver.ID));
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("This tour driver can't be deleted because some 'Tour Arrivals' are registered with it.");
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

	public bool IsValidateForSave(TourBusDriver objTourBusDriver)
	{
		try
		{
			string commandText = "SELECT     name, code FROM         tblDefTourBusDrivers  WHERE code = N'" + objTourBusDriver.Code.Replace("'", "''") + "'  AND id <> '" + Conversions.ToString(objTourBusDriver.ID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
				}
			}
			commandText = "SELECT      name, code FROM         tblDefTourBusDrivers  WHERE IdNumber = N'" + objTourBusDriver.IDNumber.Replace("'", "''") + "' AND id <> '" + Conversions.ToString(objTourBusDriver.ID) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception("IDNumber");
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objTourBusDriver.License.Trim(), string.Empty, TextCompare: true) != 0)
			{
				commandText = "SELECT      name, code FROM         tblDefTourBusDrivers  WHERE License = N'" + objTourBusDriver.License.Replace("'", "''") + "' AND id <> '" + Conversions.ToString(objTourBusDriver.ID) + "'";
				using SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader3.HasRows)
				{
					throw new Exception("License");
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

	public bool Add(TourBusDriver objTourBusDriver)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int iD = objTourBusDriver.ID;
			string commandText;
			if (objTourBusDriver.ID <= 0)
			{
				commandText = "INSERT INTO tblDefTourBusDrivers ( CompanyID,  name, code, ContactNumber, Commissionid, FreelanceCommissionid, Address, License, IdNumber , IsFreelance,  EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objTourBusDriver.ParentCompany) + ",  N'" + objTourBusDriver.Name.Trim().Replace("'", "''") + "',  N'" + objTourBusDriver.Code.Trim().Replace("'", "''") + "', '" + objTourBusDriver.Phone + "', " + Conversions.ToString(objTourBusDriver.Commission) + ", " + Conversions.ToString(objTourBusDriver.FreelanceCommission) + ", N'" + objTourBusDriver.Address.Trim().Replace("'", "''") + "', N'" + objTourBusDriver.License.Trim().Replace("'", "''") + "', N'" + objTourBusDriver.IDNumber.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourBusDriver.IsFreelance)) + ", " + Conversions.ToString(objTourBusDriver.EnteredBy) + ", GetDate())  Select Ident_Current('tblDefTourBusDrivers')";
				objTourBusDriver.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblDefTourBusDrivers ( id , CompanyID,  name, code, ContactNumber, Commissionid, FreelanceCommissionid, Address, License, IdNumber , IsFreelance,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTourBusDriver.ID) + ", " + Conversions.ToString(objTourBusDriver.ParentCompany) + ",  N'" + objTourBusDriver.Name.Trim().Replace("'", "''") + "',  N'" + objTourBusDriver.Code.Trim().Replace("'", "''") + "', '" + objTourBusDriver.Phone + "', " + Conversions.ToString(objTourBusDriver.Commission) + ", " + Conversions.ToString(objTourBusDriver.FreelanceCommission) + ", N'" + objTourBusDriver.Address.Trim().Replace("'", "''") + "', N'" + objTourBusDriver.License.Trim().Replace("'", "''") + "', N'" + objTourBusDriver.IDNumber.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourBusDriver.IsFreelance)) + ", " + Conversions.ToString(objTourBusDriver.EnteredBy) + ", GetDate()) ";
			}
			else
			{
				commandText = "set identity_insert tblDefTourBusDrivers on;INSERT INTO tblDefTourBusDrivers ( id , CompanyID,  name, code, ContactNumber, Commissionid, FreelanceCommissionid, Address, License, IdNumber , IsFreelance,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTourBusDriver.ID) + ", " + Conversions.ToString(objTourBusDriver.ParentCompany) + ",  N'" + objTourBusDriver.Name.Trim().Replace("'", "''") + "',  N'" + objTourBusDriver.Code.Trim().Replace("'", "''") + "', '" + objTourBusDriver.Phone + "', " + Conversions.ToString(objTourBusDriver.Commission) + ", " + Conversions.ToString(objTourBusDriver.FreelanceCommission) + ", N'" + objTourBusDriver.Address.Trim().Replace("'", "''") + "', N'" + objTourBusDriver.License.Trim().Replace("'", "''") + "', N'" + objTourBusDriver.IDNumber.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourBusDriver.IsFreelance)) + ", " + Conversions.ToString(objTourBusDriver.EnteredBy) + ", GetDate());set identity_insert tblDefTourBusDrivers off;";
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				commandText = "INSERT INTO tblDefTourBusDrivers ( id , CompanyID,  name, code, ContactNumber, Commissionid, FreelanceCommissionid, Address, License, IdNumber , IsFreelance,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTourBusDriver.ID) + ", " + Conversions.ToString(objTourBusDriver.ParentCompany) + ",  N'" + objTourBusDriver.Name.Trim().Replace("'", "''") + "',  N'" + objTourBusDriver.Code.Trim().Replace("'", "''") + "', '" + objTourBusDriver.Phone + "', " + Conversions.ToString(objTourBusDriver.Commission) + ", " + Conversions.ToString(objTourBusDriver.FreelanceCommission) + ", N'" + objTourBusDriver.Address.Trim().Replace("'", "''") + "', N'" + objTourBusDriver.License.Trim().Replace("'", "''") + "', N'" + objTourBusDriver.IDNumber.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourBusDriver.IsFreelance)) + ", " + Conversions.ToString(objTourBusDriver.EnteredBy) + ", GetDate()) ";
			}
			if (iD <= 0)
			{
				objTourBusDriver.ActivityLog.SQLType = "INSERT";
				objTourBusDriver.ActivityLog.TableName = "tblDefTourBusDrivers";
				objTourBusDriver.ActivityLog.SQL = commandText;
				objTourBusDriver.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objTourBusDriver.ActivityLog, sqlTransaction);
			}
			objTourBusDriver.ActivityLog.FormAction = "Save";
			objTourBusDriver.ActivityLog.LogRef = Conversions.ToString(objTourBusDriver.ID);
			objTourBusDriver.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourBusDriver.ActivityLog, sqlTransaction);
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

	public bool Update(TourBusDriver objTourBusDriver)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefTourBusDrivers SET  CompanyID = " + Conversions.ToString(objTourBusDriver.ParentCompany) + ",  name = N'" + objTourBusDriver.Name.Trim().Replace("'", "''") + "',  code = N'" + objTourBusDriver.Code.Trim().Replace("'", "''") + "',  License = N'" + objTourBusDriver.License.Trim().Replace("'", "''") + "',   IDNumber = N'" + objTourBusDriver.IDNumber.Trim().Replace("'", "''") + "',   ContactNumber = N'" + objTourBusDriver.Phone.Trim().Replace("'", "''") + "',   Commissionid = " + Conversions.ToString(objTourBusDriver.Commission) + ",   FreelanceCommissionid = " + Conversions.ToString(objTourBusDriver.FreelanceCommission) + ",   Address = N'" + objTourBusDriver.Address.Trim().Replace("'", "''") + "',   IsFreelance = '" + Conversions.ToString(objTourBusDriver.IsFreelance) + "' , EditedBy= " + Conversions.ToString(objTourBusDriver.EditedBy) + ",  EditedDate= GetDate() WHERE id = " + Conversions.ToString(objTourBusDriver.ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTourBusDriver.ActivityLog.SQLType = "UPDATE";
			objTourBusDriver.ActivityLog.TableName = "tblDefTourBusDrivers";
			objTourBusDriver.ActivityLog.SQL = text;
			objTourBusDriver.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourBusDriver.ActivityLog, sqlTransaction);
			objTourBusDriver.ActivityLog.FormAction = "Update";
			objTourBusDriver.ActivityLog.LogRef = Conversions.ToString(objTourBusDriver.ID);
			objTourBusDriver.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourBusDriver.ActivityLog, sqlTransaction);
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

	public bool Deleted(TourBusDriver objTourBusDriver)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefTourBusDrivers  WHERE id = " + Conversions.ToString(objTourBusDriver.ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTourBusDriver.ActivityLog.SQLType = "DELETE";
			objTourBusDriver.ActivityLog.TableName = "tblDefTourBusDrivers";
			objTourBusDriver.ActivityLog.SQL = text;
			objTourBusDriver.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourBusDriver.ActivityLog, sqlTransaction);
			objTourBusDriver.ActivityLog.FormAction = "Delete";
			objTourBusDriver.ActivityLog.LogRef = Conversions.ToString(objTourBusDriver.ID);
			objTourBusDriver.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourBusDriver.ActivityLog, sqlTransaction);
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
