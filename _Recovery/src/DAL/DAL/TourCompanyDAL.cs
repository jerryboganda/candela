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
public class TourCompanyDAL
{
	[DebuggerNonUserCode]
	public TourCompanyDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     tblDefTourCompanies.ParentCompanyID , ParentCompany.name as [Parent Company], tblDefTourCompanies.ID, tblDefTourCompanies.Name , tblDefTourCompanies.Code , tblDefTourCompanies.BranchCode [Branch Code], tblDefTourCompanies.ContactPerson [Contact Person],  tblDefTourCompanies.Email, tblDefTourCompanies.BusinessRegistrationNumber [Reg #] , tblDefTourCompanies.Commissionid, tblDefTourCommissions.Name as Commission , tblDefTourCompanies.ContactNumber [Contact #],  tblDefTourCompanies.IsHotel,   EnteredUser.user_name AS [Entered By],tblDefTourCompanies.EnteredDate,EditedUser.user_name AS [Edited By],tblDefTourCompanies.EditedDate, tblDefTourCompanies.Address  FROM         tblDefTourCompanies  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefTourCompanies.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefTourCompanies.editedby left outer join tblDefTourCompanies as ParentCompany on ParentCompany.Id = tblDefTourCompanies.ParentCompanyID   Left Outer join tblDefTourCommissions on tblDefTourCompanies.Commissionid = tblDefTourCommissions.id   " + strCondition + "  ORDER BY  Name ";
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

	public bool IsValidateForDelete(TourCompany objTourCompany)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select * from tbldeftourcompanies where parentcompanyID = " + Conversions.ToString(objTourCompany.ID));
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("This tour company can't be deleted as it is being used as a Parent Company");
				}
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("select * from tbldefTourLeaders where CompanyID = " + Conversions.ToString(objTourCompany.ID));
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception("This tour company can't be deleted because some 'Tour Leaders' are mapped with it.");
				}
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("select * from tblDefTourGuides where CompanyID = " + Conversions.ToString(objTourCompany.ID));
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader3.HasRows)
				{
					throw new Exception("This tour company can't be deleted because some 'Tour Guides' are mapped with it.");
				}
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("select * from tblDefTourBusDrivers where CompanyID = " + Conversions.ToString(objTourCompany.ID));
			using (SqlDataReader sqlDataReader4 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader4.HasRows)
				{
					throw new Exception("This tour company can't be deleted because some 'Bus Drivers' are mapped with it.");
				}
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("select * from tbltourmaster where companyid = " + Conversions.ToString(objTourCompany.ID));
			using (SqlDataReader sqlDataReader5 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader5.HasRows)
				{
					throw new Exception("This tour company can't be deleted because some 'Tour Arrivals' are registered with it.");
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

	public bool IsValidateForSave(TourCompany objTourCompany)
	{
		try
		{
			string commandText;
			if (objTourCompany.ParentCompany == 0)
			{
				commandText = "SELECT      name, code FROM         tblDefTourCompanies  WHERE name = N'" + objTourCompany.Name.Replace("'", "''") + "' AND id <> '" + Conversions.ToString(objTourCompany.ID) + "'";
				using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (!sqlDataReader.HasRows)
				{
					commandText = "SELECT     name, code FROM         tblDefTourCompanies  WHERE code = N'" + objTourCompany.Code.Replace("'", "''") + "'  AND id <> '" + Conversions.ToString(objTourCompany.ID) + "'";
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
			}
			commandText = "SELECT     name, code FROM         tblDefTourCompanies  WHERE BusinessRegistrationNumber = N'" + objTourCompany.License.Replace("'", "''") + "'  AND id <> '" + Conversions.ToString(objTourCompany.ID) + "'";
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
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

	public bool Add(TourCompany objTourCompany)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int iD = objTourCompany.ID;
			string commandText;
			if (objTourCompany.ID <= 0)
			{
				commandText = "INSERT INTO tblDefTourCompanies ( ParentCompanyID,  name, code, BranchCode, ContactPerson, ContactNumber,  Email,Commissionid, Address, BusinessRegistrationNumber, IsHotel,  EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objTourCompany.ParentCompany) + ",  N'" + objTourCompany.Name.Trim().Replace("'", "''") + "',  N'" + objTourCompany.Code.Trim().Replace("'", "''") + "', N'" + objTourCompany.BranchCode.Trim().Replace("'", "''") + "', '" + objTourCompany.ContactPerson + "', '" + objTourCompany.Phone + "', '" + objTourCompany.Email + "', " + Conversions.ToString(objTourCompany.Commission) + ", N'" + objTourCompany.Address.Trim().Replace("'", "''") + "', N'" + objTourCompany.License.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourCompany.IsHotel)) + ", " + Conversions.ToString(objTourCompany.EnteredBy) + ", GetDate())  Select Ident_Current('tblDefTourCompanies')";
				objTourCompany.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblDefTourCompanies ( id, ParentCompanyID,  name, code, BranchCode, ContactPerson, ContactNumber,  Email,Commissionid, Address, BusinessRegistrationNumber, IsHotel,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTourCompany.ID) + "," + Conversions.ToString(objTourCompany.ParentCompany) + ",  N'" + objTourCompany.Name.Trim().Replace("'", "''") + "',  N'" + objTourCompany.Code.Trim().Replace("'", "''") + "', N'" + objTourCompany.BranchCode.Trim().Replace("'", "''") + "', '" + objTourCompany.ContactPerson + "', '" + objTourCompany.Phone + "', '" + objTourCompany.Email + "', " + Conversions.ToString(objTourCompany.Commission) + ", N'" + objTourCompany.Address.Trim().Replace("'", "''") + "', N'" + objTourCompany.License.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourCompany.IsHotel)) + ", " + Conversions.ToString(objTourCompany.EnteredBy) + ", GetDate()) ";
			}
			else
			{
				commandText = "set identity_insert tblDefTourCompanies on;INSERT INTO tblDefTourCompanies ( id, ParentCompanyID,  name, code, BranchCode, ContactPerson, ContactNumber,  Email,Commissionid, Address, BusinessRegistrationNumber, IsHotel,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTourCompany.ID) + "," + Conversions.ToString(objTourCompany.ParentCompany) + ",  N'" + objTourCompany.Name.Trim().Replace("'", "''") + "',  N'" + objTourCompany.Code.Trim().Replace("'", "''") + "', N'" + objTourCompany.BranchCode.Trim().Replace("'", "''") + "', '" + objTourCompany.ContactPerson + "', '" + objTourCompany.Phone + "', '" + objTourCompany.Email + "', " + Conversions.ToString(objTourCompany.Commission) + ", N'" + objTourCompany.Address.Trim().Replace("'", "''") + "', N'" + objTourCompany.License.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourCompany.IsHotel)) + ", " + Conversions.ToString(objTourCompany.EnteredBy) + ", GetDate());set identity_insert tblDefTourCompanies off; ";
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				commandText = "INSERT INTO tblDefTourCompanies ( id, ParentCompanyID,  name, code, BranchCode, ContactPerson, ContactNumber,  Email,Commissionid, Address, BusinessRegistrationNumber, IsHotel,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTourCompany.ID) + "," + Conversions.ToString(objTourCompany.ParentCompany) + ",  N'" + objTourCompany.Name.Trim().Replace("'", "''") + "',  N'" + objTourCompany.Code.Trim().Replace("'", "''") + "', N'" + objTourCompany.BranchCode.Trim().Replace("'", "''") + "', '" + objTourCompany.ContactPerson + "', '" + objTourCompany.Phone + "', '" + objTourCompany.Email + "', " + Conversions.ToString(objTourCompany.Commission) + ", N'" + objTourCompany.Address.Trim().Replace("'", "''") + "', N'" + objTourCompany.License.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourCompany.IsHotel)) + ", " + Conversions.ToString(objTourCompany.EnteredBy) + ", GetDate())";
			}
			if (iD <= 0)
			{
				objTourCompany.ActivityLog.SQLType = "INSERT";
				objTourCompany.ActivityLog.TableName = "tblDefTourCompanies";
				objTourCompany.ActivityLog.SQL = commandText;
				objTourCompany.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objTourCompany.ActivityLog, sqlTransaction);
			}
			objTourCompany.ActivityLog.FormAction = "Save";
			objTourCompany.ActivityLog.LogRef = Conversions.ToString(objTourCompany.ID);
			objTourCompany.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourCompany.ActivityLog, sqlTransaction);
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

	public bool Update(TourCompany objTourCompany)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefTourCompanies SET  ParentCompanyID = " + Conversions.ToString(objTourCompany.ParentCompany) + ",  name = N'" + objTourCompany.Name.Trim().Replace("'", "''") + "',  code = N'" + objTourCompany.Code.Trim().Replace("'", "''") + "',  BranchCode = '" + objTourCompany.BranchCode.Trim().Replace("'", "''") + "',   ContactPerson = '" + objTourCompany.ContactPerson.Trim().Replace("'", "''") + "',   BusinessRegistrationNumber = N'" + objTourCompany.License.Trim().Replace("'", "''") + "',   ContactNumber = N'" + objTourCompany.Phone.Trim().Replace("'", "''") + "',   Email = '" + objTourCompany.Email.Replace("'", "''") + "',   Commissionid = " + Conversions.ToString(objTourCompany.Commission) + ",   Address = N'" + objTourCompany.Address.Trim().Replace("'", "''") + "',   IsHotel = '" + Conversions.ToString(objTourCompany.IsHotel) + "' , EditedBy= " + Conversions.ToString(objTourCompany.EditedBy) + ",  EditedDate= GetDate() WHERE id = " + Conversions.ToString(objTourCompany.ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTourCompany.ActivityLog.SQLType = "UPDATE";
			objTourCompany.ActivityLog.TableName = "tblDefTourCompanies";
			objTourCompany.ActivityLog.SQL = text;
			objTourCompany.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourCompany.ActivityLog, sqlTransaction);
			objTourCompany.ActivityLog.FormAction = "Update";
			objTourCompany.ActivityLog.LogRef = Conversions.ToString(objTourCompany.ID);
			objTourCompany.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourCompany.ActivityLog, sqlTransaction);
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

	public bool Deleted(TourCompany objTourCompany)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefTourCompanies  WHERE id = " + Conversions.ToString(objTourCompany.ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTourCompany.ActivityLog.SQLType = "DELETE";
			objTourCompany.ActivityLog.TableName = "tblDefTourCompanies";
			objTourCompany.ActivityLog.SQL = text;
			objTourCompany.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourCompany.ActivityLog, sqlTransaction);
			objTourCompany.ActivityLog.FormAction = "Delete";
			objTourCompany.ActivityLog.LogRef = Conversions.ToString(objTourCompany.ID);
			objTourCompany.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourCompany.ActivityLog, sqlTransaction);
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

	public DataTable GetParentCompanies()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select ID , Name, Code from tbldefTourcompanies where isnull(ParentCompanyID,0)   = 0 ");
			return new DALReports().GetDataTable(stringBuilder.ToString());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
