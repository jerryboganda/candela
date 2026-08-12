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
public class TourGuideDAL
{
	[DebuggerNonUserCode]
	public TourGuideDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT  tblDefTourGuides.CompanyID , ParentCompany.name as [Company], tblDefTourGuides.ID,  tblDefTourGuides.Code ,tblDefTourGuides.Name ,  tblDefTourGuides.IdNumber [ID Number],   tblDefTourGuides.License ,  tblDefTourGuides.ContactNumber [Contact #], tblDefTourGuides.Commissionid, tblDefTourCommissions.Name as Commission ,  tblDefTourGuides.IsFreelance, tblDefTourGuides.FreelanceCommissionid ,  FLC.Name as FreelanceCommission ,   EnteredUser.user_name AS [Entered By],tblDefTourGuides.EnteredDate,EditedUser.user_name AS [Edited By], tblDefTourGuides.EditedDate, tblDefTourGuides.Address  FROM         tblDefTourGuides  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefTourGuides.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefTourGuides.editedby left outer join tblDefTourcompanies as ParentCompany on  tblDefTourGuides.CompanyID =    ParentCompany.Id Left Outer join tblDefTourCommissions on tblDefTourGuides.Commissionid = tblDefTourCommissions.id  Left Outer join tblDefTourCommissions FLC on tblDefTourGuides.FreelanceCommissionid = FLC.id  ORDER BY  Name ";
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

	public bool IsValidateForDelete(TourGuide objTourGuide)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select * from tbltourmaster where guideid = " + Conversions.ToString(objTourGuide.ID));
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("This tour guide can't be deleted because some 'Tour Arrivals' are registered with it.");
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

	public bool IsValidateForSave(TourGuide objTourGuide)
	{
		try
		{
			string commandText = "SELECT     name, code FROM         tblDefTourGuides  WHERE code = N'" + objTourGuide.Code.Replace("'", "''") + "'  AND id <> '" + Conversions.ToString(objTourGuide.ID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
				}
			}
			commandText = "SELECT      name, code FROM         tblDefTourGuides  WHERE IdNumber = N'" + objTourGuide.IDNumber.Replace("'", "''") + "' AND id <> '" + Conversions.ToString(objTourGuide.ID) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception("IDNumber");
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objTourGuide.License.Trim(), string.Empty, TextCompare: true) != 0)
			{
				commandText = "SELECT      name, code FROM         tblDefTourGuides  WHERE License = N'" + objTourGuide.License.Replace("'", "''") + "' AND id <> '" + Conversions.ToString(objTourGuide.ID) + "'";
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

	public bool Add(TourGuide objTourGuide)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int iD = objTourGuide.ID;
			string commandText;
			if (objTourGuide.ID <= 0)
			{
				commandText = "INSERT INTO tblDefTourGuides ( CompanyID,  name, code, ContactNumber, Commissionid, FreelanceCommissionid, Address, License, IdNumber , IsFreelance,  EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objTourGuide.ParentCompany) + ",  N'" + objTourGuide.Name.Trim().Replace("'", "''") + "',  N'" + objTourGuide.Code.Trim().Replace("'", "''") + "', '" + objTourGuide.Phone + "', " + Conversions.ToString(objTourGuide.Commission) + ", " + Conversions.ToString(objTourGuide.FreelanceCommission) + ", N'" + objTourGuide.Address.Trim().Replace("'", "''") + "', N'" + objTourGuide.License.Trim().Replace("'", "''") + "', N'" + objTourGuide.IDNumber.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourGuide.IsFreelance)) + ", " + Conversions.ToString(objTourGuide.EnteredBy) + ", GetDate())  Select Ident_Current('tblDefTourGuides')";
				objTourGuide.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblDefTourGuides ( id , CompanyID,  name, code, ContactNumber, Commissionid, FreelanceCommissionid, Address, License, IdNumber , IsFreelance,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTourGuide.ID) + ", " + Conversions.ToString(objTourGuide.ParentCompany) + ",  N'" + objTourGuide.Name.Trim().Replace("'", "''") + "',  N'" + objTourGuide.Code.Trim().Replace("'", "''") + "', '" + objTourGuide.Phone + "', " + Conversions.ToString(objTourGuide.Commission) + ", " + Conversions.ToString(objTourGuide.FreelanceCommission) + ", N'" + objTourGuide.Address.Trim().Replace("'", "''") + "', N'" + objTourGuide.License.Trim().Replace("'", "''") + "', N'" + objTourGuide.IDNumber.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourGuide.IsFreelance)) + ", " + Conversions.ToString(objTourGuide.EnteredBy) + ", GetDate()) ";
			}
			else
			{
				commandText = "set identity_insert tblDefTourGuides on;INSERT INTO tblDefTourGuides ( id , CompanyID,  name, code, ContactNumber, Commissionid, FreelanceCommissionid, Address, License, IdNumber , IsFreelance,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTourGuide.ID) + ", " + Conversions.ToString(objTourGuide.ParentCompany) + ",  N'" + objTourGuide.Name.Trim().Replace("'", "''") + "',  N'" + objTourGuide.Code.Trim().Replace("'", "''") + "', '" + objTourGuide.Phone + "', " + Conversions.ToString(objTourGuide.Commission) + ", " + Conversions.ToString(objTourGuide.FreelanceCommission) + ", N'" + objTourGuide.Address.Trim().Replace("'", "''") + "', N'" + objTourGuide.License.Trim().Replace("'", "''") + "', N'" + objTourGuide.IDNumber.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourGuide.IsFreelance)) + ", " + Conversions.ToString(objTourGuide.EnteredBy) + ", GetDate());set identity_insert tblDefTourGuides off; ";
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				commandText = "INSERT INTO tblDefTourGuides ( id , CompanyID,  name, code, ContactNumber, Commissionid, FreelanceCommissionid, Address, License, IdNumber , IsFreelance,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTourGuide.ID) + ", " + Conversions.ToString(objTourGuide.ParentCompany) + ",  N'" + objTourGuide.Name.Trim().Replace("'", "''") + "',  N'" + objTourGuide.Code.Trim().Replace("'", "''") + "', '" + objTourGuide.Phone + "', " + Conversions.ToString(objTourGuide.Commission) + ", " + Conversions.ToString(objTourGuide.FreelanceCommission) + ", N'" + objTourGuide.Address.Trim().Replace("'", "''") + "', N'" + objTourGuide.License.Trim().Replace("'", "''") + "', N'" + objTourGuide.IDNumber.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objTourGuide.IsFreelance)) + ", " + Conversions.ToString(objTourGuide.EnteredBy) + ", GetDate()) ";
			}
			if (iD <= 0)
			{
				objTourGuide.ActivityLog.SQLType = "INSERT";
				objTourGuide.ActivityLog.TableName = "tblDefTourGuides";
				objTourGuide.ActivityLog.SQL = commandText;
				objTourGuide.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objTourGuide.ActivityLog, sqlTransaction);
			}
			objTourGuide.ActivityLog.FormAction = "Save";
			objTourGuide.ActivityLog.LogRef = Conversions.ToString(objTourGuide.ID);
			objTourGuide.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourGuide.ActivityLog, sqlTransaction);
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

	public bool Update(TourGuide objTourGuide)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefTourGuides SET  CompanyID = " + Conversions.ToString(objTourGuide.ParentCompany) + ",  name = N'" + objTourGuide.Name.Trim().Replace("'", "''") + "',  code = N'" + objTourGuide.Code.Trim().Replace("'", "''") + "',  License = N'" + objTourGuide.License.Trim().Replace("'", "''") + "',   IDNumber = N'" + objTourGuide.IDNumber.Trim().Replace("'", "''") + "',   ContactNumber = N'" + objTourGuide.Phone.Trim().Replace("'", "''") + "',   Commissionid = " + Conversions.ToString(objTourGuide.Commission) + ",   FreelanceCommissionid = " + Conversions.ToString(objTourGuide.FreelanceCommission) + ",   Address = N'" + objTourGuide.Address.Trim().Replace("'", "''") + "',   IsFreelance = '" + Conversions.ToString(objTourGuide.IsFreelance) + "' , EditedBy= " + Conversions.ToString(objTourGuide.EditedBy) + ",  EditedDate= GetDate() WHERE id = " + Conversions.ToString(objTourGuide.ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTourGuide.ActivityLog.SQLType = "UPDATE";
			objTourGuide.ActivityLog.TableName = "tblDefTourGuides";
			objTourGuide.ActivityLog.SQL = text;
			objTourGuide.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourGuide.ActivityLog, sqlTransaction);
			objTourGuide.ActivityLog.FormAction = "Update";
			objTourGuide.ActivityLog.LogRef = Conversions.ToString(objTourGuide.ID);
			objTourGuide.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourGuide.ActivityLog, sqlTransaction);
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

	public bool Deleted(TourGuide objTourGuide)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefTourGuides  WHERE id = " + Conversions.ToString(objTourGuide.ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTourGuide.ActivityLog.SQLType = "DELETE";
			objTourGuide.ActivityLog.TableName = "tblDefTourGuides";
			objTourGuide.ActivityLog.SQL = text;
			objTourGuide.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourGuide.ActivityLog, sqlTransaction);
			objTourGuide.ActivityLog.FormAction = "Delete";
			objTourGuide.ActivityLog.LogRef = Conversions.ToString(objTourGuide.ID);
			objTourGuide.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourGuide.ActivityLog, sqlTransaction);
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
