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
public class TourLeaderDAL
{
	[DebuggerNonUserCode]
	public TourLeaderDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT  tblDefTourLeaders.CompanyID , ParentCompany.name as [Company], tblDefTourLeaders.ID,  tblDefTourLeaders.Code ,tblDefTourLeaders.Name ,  tblDefTourLeaders.IdNumber [ID Number],   tblDefTourLeaders.License ,  tblDefTourLeaders.ContactNumber [Contact #], tblDefTourLeaders.Commissionid , tblDefTourCommissions.Name as Commission  ,  tblDefTourLeaders.IsFreelance, tblDefTourLeaders.FreelanceCommissionid , FLC.Name as FreelanceCommission ,   EnteredUser.user_name AS [Entered By],tblDefTourLeaders.EnteredDate,EditedUser.user_name AS [Edited By], tblDefTourLeaders.EditedDate, tblDefTourLeaders.Address  FROM         tblDefTourLeaders  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefTourLeaders.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefTourLeaders.editedby left outer join tblDefTourcompanies as ParentCompany on  tblDefTourLeaders.CompanyID =    ParentCompany.Id Left Outer join tblDefTourCommissions on tblDefTourLeaders.Commissionid = tblDefTourCommissions.id  Left Outer join tblDefTourCommissions FLC on tblDefTourLeaders.FreelanceCommissionid = FLC.id  ORDER BY  Name ";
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

	public bool IsValidateForDelete(TourLeader objTourLeader)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select * from tbltourmaster where leaderid = " + Conversions.ToString(objTourLeader.ID));
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("This tour leader can't be deleted because some 'Tour Arrivals' are registered with it.");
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

	public bool IsValidateForSave(TourLeader objTourLeader)
	{
		try
		{
			string commandText = "SELECT     name, code FROM         tblDefTourLeaders  WHERE code = N'" + objTourLeader.Code.Replace("'", "''") + "'  AND id <> '" + Conversions.ToString(objTourLeader.ID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
				}
			}
			commandText = "SELECT      name, code FROM         tblDefTourLeaders  WHERE IdNumber = N'" + objTourLeader.IDNumber.Replace("'", "''") + "' AND id <> '" + Conversions.ToString(objTourLeader.ID) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception("IDNumber");
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objTourLeader.License.Trim(), string.Empty, TextCompare: true) != 0)
			{
				commandText = "SELECT      name, code FROM         tblDefTourLeaders  WHERE License = N'" + objTourLeader.License.Replace("'", "''") + "' AND id <> '" + Conversions.ToString(objTourLeader.ID) + "'";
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

	public bool Add(TourLeader objTourLeader)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		int iD = objTourLeader.ID;
		try
		{
			string commandText;
			if (objTourLeader.ID <= 0)
			{
				commandText = "INSERT INTO tblDefTourLeaders ( CompanyID,  name, code, ContactNumber, Commissionid, FreelanceCommissionid, Address, License, IdNumber , IsFreelance,  EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objTourLeader.ParentCompany) + ",  N'" + objTourLeader.Name.Trim().Replace("'", "''") + "',  N'" + objTourLeader.Code.Trim().Replace("'", "''") + "', '" + objTourLeader.Phone + "', " + Conversions.ToString(objTourLeader.Commission) + ", " + Conversions.ToString(objTourLeader.FreelanceCommission) + ", N'" + objTourLeader.Address.Trim().Replace("'", "''") + "', N'" + objTourLeader.License.Trim().Replace("'", "''") + "', N'" + objTourLeader.IDNumber.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourLeader.IsFreelance)) + ", " + Conversions.ToString(objTourLeader.EnteredBy) + ", GetDate())  Select Ident_Current('tblDefTourLeaders')";
				objTourLeader.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblDefTourLeaders ( id , CompanyID,  name, code, ContactNumber, Commissionid, FreelanceCommissionid, Address, License, IdNumber , IsFreelance,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTourLeader.ID) + ", " + Conversions.ToString(objTourLeader.ParentCompany) + ",  N'" + objTourLeader.Name.Trim().Replace("'", "''") + "',  N'" + objTourLeader.Code.Trim().Replace("'", "''") + "', '" + objTourLeader.Phone + "', " + Conversions.ToString(objTourLeader.Commission) + ", " + Conversions.ToString(objTourLeader.FreelanceCommission) + ", N'" + objTourLeader.Address.Trim().Replace("'", "''") + "', N'" + objTourLeader.License.Trim().Replace("'", "''") + "', N'" + objTourLeader.IDNumber.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourLeader.IsFreelance)) + ", " + Conversions.ToString(objTourLeader.EnteredBy) + ", GetDate()) ";
			}
			else
			{
				commandText = "set identity_insert tblDefTourLeaders on;INSERT INTO tblDefTourLeaders ( id , CompanyID,  name, code, ContactNumber, Commissionid, FreelanceCommissionid, Address, License, IdNumber , IsFreelance,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTourLeader.ID) + ", " + Conversions.ToString(objTourLeader.ParentCompany) + ",  N'" + objTourLeader.Name.Trim().Replace("'", "''") + "',  N'" + objTourLeader.Code.Trim().Replace("'", "''") + "', '" + objTourLeader.Phone + "', " + Conversions.ToString(objTourLeader.Commission) + ", " + Conversions.ToString(objTourLeader.FreelanceCommission) + ", N'" + objTourLeader.Address.Trim().Replace("'", "''") + "', N'" + objTourLeader.License.Trim().Replace("'", "''") + "', N'" + objTourLeader.IDNumber.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourLeader.IsFreelance)) + ", " + Conversions.ToString(objTourLeader.EnteredBy) + ", GetDate());set identity_insert tblDefTourLeaders off; ";
				commandText = "INSERT INTO tblDefTourLeaders ( id , CompanyID,  name, code, ContactNumber, Commissionid, FreelanceCommissionid, Address, License, IdNumber , IsFreelance,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTourLeader.ID) + ", " + Conversions.ToString(objTourLeader.ParentCompany) + ",  N'" + objTourLeader.Name.Trim().Replace("'", "''") + "',  N'" + objTourLeader.Code.Trim().Replace("'", "''") + "', '" + objTourLeader.Phone + "', " + Conversions.ToString(objTourLeader.Commission) + ", " + Conversions.ToString(objTourLeader.FreelanceCommission) + ", N'" + objTourLeader.Address.Trim().Replace("'", "''") + "', N'" + objTourLeader.License.Trim().Replace("'", "''") + "', N'" + objTourLeader.IDNumber.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourLeader.IsFreelance)) + ", " + Conversions.ToString(objTourLeader.EnteredBy) + ", GetDate()) ";
			}
			if (iD <= 0)
			{
				objTourLeader.ActivityLog.SQLType = "INSERT";
				objTourLeader.ActivityLog.TableName = "tblDefTourLeaders";
				objTourLeader.ActivityLog.SQL = commandText;
				objTourLeader.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objTourLeader.ActivityLog, sqlTransaction);
			}
			objTourLeader.ActivityLog.FormAction = "Save";
			objTourLeader.ActivityLog.LogRef = Conversions.ToString(objTourLeader.ID);
			objTourLeader.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourLeader.ActivityLog, sqlTransaction);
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

	public bool Update(TourLeader objTourLeader)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefTourLeaders SET  CompanyID = " + Conversions.ToString(objTourLeader.ParentCompany) + ",  name = N'" + objTourLeader.Name.Trim().Replace("'", "''") + "',  code = N'" + objTourLeader.Code.Trim().Replace("'", "''") + "',  License = N'" + objTourLeader.License.Trim().Replace("'", "''") + "',   IDNumber = N'" + objTourLeader.IDNumber.Trim().Replace("'", "''") + "',   ContactNumber = N'" + objTourLeader.Phone.Trim().Replace("'", "''") + "',   Commissionid = " + Conversions.ToString(objTourLeader.Commission) + ",   FreelanceCommissionid = " + Conversions.ToString(objTourLeader.FreelanceCommission) + ",   Address = N'" + objTourLeader.Address.Trim().Replace("'", "''") + "',   IsFreelance = '" + Conversions.ToString(objTourLeader.IsFreelance) + "' , EditedBy= " + Conversions.ToString(objTourLeader.EditedBy) + ",  EditedDate= GetDate() WHERE id = " + Conversions.ToString(objTourLeader.ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTourLeader.ActivityLog.SQLType = "UPDATE";
			objTourLeader.ActivityLog.TableName = "tblDefTourLeaders";
			objTourLeader.ActivityLog.SQL = text;
			objTourLeader.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourLeader.ActivityLog, sqlTransaction);
			objTourLeader.ActivityLog.FormAction = "Update";
			objTourLeader.ActivityLog.LogRef = Conversions.ToString(objTourLeader.ID);
			objTourLeader.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourLeader.ActivityLog, sqlTransaction);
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

	public bool Deleted(TourLeader objTourLeader)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefTourLeaders  WHERE id = " + Conversions.ToString(objTourLeader.ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTourLeader.ActivityLog.SQLType = "DELETE";
			objTourLeader.ActivityLog.TableName = "tblDefTourLeaders";
			objTourLeader.ActivityLog.SQL = text;
			objTourLeader.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourLeader.ActivityLog, sqlTransaction);
			objTourLeader.ActivityLog.FormAction = "Delete";
			objTourLeader.ActivityLog.LogRef = Conversions.ToString(objTourLeader.ID);
			objTourLeader.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourLeader.ActivityLog, sqlTransaction);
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
