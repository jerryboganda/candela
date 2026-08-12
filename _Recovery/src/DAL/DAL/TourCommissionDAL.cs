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
public class TourCommissionDAL
{
	[DebuggerNonUserCode]
	public TourCommissionDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT  tblDefTourCommissions.ID, tblDefTourCommissions.Name,   tblDefTourCommissions.Code  ,   tblDefTourCommissions.Commission ,   EnteredUser.user_name AS [Entered By],tblDefTourCommissions.EnteredDate,EditedUser.user_name AS [Edited By], tblDefTourCommissions.EditedDate  FROM         tblDefTourCommissions  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefTourCommissions.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefTourCommissions.editedby  ORDER BY  Name ";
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

	public bool IsValidateForDelete(TourCommission objTourCommission)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select * from tbldeftourcompanies where commissionID = " + Conversions.ToString(objTourCommission.ID));
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("This commission can't be deleted as some of Tour Companies are using it.");
				}
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("select * from tbldefTourLeaders where Commissionid = " + Conversions.ToString(objTourCommission.ID) + " OR FreelanceCommissionid = " + Conversions.ToString(objTourCommission.ID));
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception("This commission can't be deleted as some of Tour Leaders are using it.");
				}
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("select * from tbldefTourguides where Commissionid = " + Conversions.ToString(objTourCommission.ID) + " OR FreelanceCommissionid = " + Conversions.ToString(objTourCommission.ID));
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader3.HasRows)
				{
					throw new Exception("This commission can't be deleted as some of Tour Guides are using it.");
				}
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("select * from tbldefTourbusdrivers where Commissionid = " + Conversions.ToString(objTourCommission.ID) + " OR FreelanceCommissionid = " + Conversions.ToString(objTourCommission.ID));
			using (SqlDataReader sqlDataReader4 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader4.HasRows)
				{
					throw new Exception("This commission can't be deleted as some of Tour Bus Drivers are using it.");
				}
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("select * from tbldefRegisterTransports where Commissionid = " + Conversions.ToString(objTourCommission.ID));
			using (SqlDataReader sqlDataReader5 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null))
			{
				if (sqlDataReader5.HasRows)
				{
					throw new Exception("This commission can't be deleted as some of Transports are using it.");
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

	public bool IsValidateForSave(TourCommission objTourCommission)
	{
		try
		{
			string commandText = "SELECT     name, code FROM         tblDefTourCommissions  WHERE code = N'" + objTourCommission.Code.Replace("'", "''") + "'  AND id <> '" + Conversions.ToString(objTourCommission.ID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
				}
			}
			commandText = "SELECT      name, code FROM         tblDefTourCommissions  WHERE Name = N'" + objTourCommission.Name.Replace("'", "''") + "' AND id <> '" + Conversions.ToString(objTourCommission.ID) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateName);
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

	public bool Add(TourCommission objTourCommission)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblDefTourCommissions (  name, code, Commission,  EnteredBy, EnteredDate)  VALUES ( N'" + objTourCommission.Name.Trim().Replace("'", "''") + "',  N'" + objTourCommission.Code.Trim().Replace("'", "''") + "', " + Conversions.ToString(objTourCommission.Commission) + ", " + Conversions.ToString(objTourCommission.EnteredBy) + ", GetDate())  Select Ident_Current('tblDefTourCommissions')";
			objTourCommission.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblDefTourCommissions (id,   name, code, Commission,  EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objTourCommission.ID) + ",  N'" + objTourCommission.Name.Trim().Replace("'", "''") + "',  N'" + objTourCommission.Code.Trim().Replace("'", "''") + "', " + Conversions.ToString(objTourCommission.Commission) + ", " + Conversions.ToString(objTourCommission.EnteredBy) + ", GetDate())  Select Ident_Current('tblDefTourCommissions')";
			objTourCommission.ActivityLog.SQLType = "INSERT";
			objTourCommission.ActivityLog.TableName = "tblDefTourCommissions";
			objTourCommission.ActivityLog.SQL = commandText;
			objTourCommission.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourCommission.ActivityLog, sqlTransaction);
			objTourCommission.ActivityLog.FormAction = "Save";
			objTourCommission.ActivityLog.LogRef = Conversions.ToString(objTourCommission.ID);
			objTourCommission.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourCommission.ActivityLog, sqlTransaction);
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

	public bool Update(TourCommission objTourCommission)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefTourCommissions SET  name = N'" + objTourCommission.Name.Trim().Replace("'", "''") + "',  code = N'" + objTourCommission.Code.Trim().Replace("'", "''") + "',  Commission = " + Conversions.ToString(objTourCommission.Commission) + ",   EditedBy= " + Conversions.ToString(objTourCommission.EditedBy) + ",  EditedDate= GetDate() WHERE id = " + Conversions.ToString(objTourCommission.ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTourCommission.ActivityLog.SQLType = "UPDATE";
			objTourCommission.ActivityLog.TableName = "tblDefTourCommissions";
			objTourCommission.ActivityLog.SQL = text;
			objTourCommission.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourCommission.ActivityLog, sqlTransaction);
			objTourCommission.ActivityLog.FormAction = "Update";
			objTourCommission.ActivityLog.LogRef = Conversions.ToString(objTourCommission.ID);
			objTourCommission.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourCommission.ActivityLog, sqlTransaction);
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

	public bool Deleted(TourCommission objTourCommission)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefTourCommissions  WHERE id = " + Conversions.ToString(objTourCommission.ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTourCommission.ActivityLog.SQLType = "DELETE";
			objTourCommission.ActivityLog.TableName = "tblDefTourCommissions";
			objTourCommission.ActivityLog.SQL = text;
			objTourCommission.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTourCommission.ActivityLog, sqlTransaction);
			objTourCommission.ActivityLog.FormAction = "Delete";
			objTourCommission.ActivityLog.LogRef = Conversions.ToString(objTourCommission.ID);
			objTourCommission.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objTourCommission.ActivityLog, sqlTransaction);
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

	public DataTable PopulateCommissions()
	{
		try
		{
			string strSql = "select Id, Name + '   -   ' + convert(varchar , Commission ) + '%' as Struture, isnull(Commission, 0 )  as  Comm from tblDefTourCommissions order by Commission";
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
