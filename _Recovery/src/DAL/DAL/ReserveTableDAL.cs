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
public class ReserveTableDAL
{
	[DebuggerNonUserCode]
	public ReserveTableDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     ReserveId, CONVERT(VARCHAR(24),TransactionDate,120) AS [Booked On], PersonName AS [Person Name], CONVERT(VARCHAR(24),ReserveStartTime,120)  AS [Start Time],CONVERT(VARCHAR(24),ReserveEndTime,120)   AS [End Time],NoOfPersons AS [No. of Persons],AdvancePayment AS [Adv Payment], CONVERT(VARCHAR(24),ReserveStartTime,120)    AS [Reserve Date],   PhoneMobile AS [Mobile No.], PhoneOther AS [Phone No.], PersonEmail AS Email, PersonAddress AS Address, Status, Remarks, ReservedBy, ServedBy FROM         tblTableReserved " + strCondition + " ORDER BY [Reserve Date] desc";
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

	public object GetDetail(int ReserveId)
	{
		try
		{
			string selectCommandText = "SELECT     tblTableReservedDetail.ReserveId, tblTableGroups.GroupId, tblTableGroups.GroupName, tblTableReservedDetail.TableId, tblTables.TableName FROM         tblTableReservedDetail INNER JOIN tblTables ON tblTableReservedDetail.TableId = tblTables.TableId INNER JOIN tblTableGroups ON tblTables.TableGroupId = tblTableGroups.GroupId WHERE     (tblTableReservedDetail.ReserveId = " + Conversions.ToString(ReserveId) + ")";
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

	public object GetAvailableFloorTables(int GroupId, DateTime StartTime, DateTime EndTime)
	{
		try
		{
			string selectCommandText = "select t.TableId, t.TableName + '-' + tg.GroupName AS TableName from tbltables t inner join tbltablegroups tg on  t.tablegroupid = tg.groupid where t.tableid not in(  select trd.tableid from tblTableReserved tr inner join tblTableReservedDetail trd on tr.reserveid = trd.reserveid  where tr.status = 'Reserved' and not ((tr.ReserveStartTime > '" + EndTime.ToString("yyyy-MM-dd HH:mm:ss tt") + "') OR (tr.ReserveEndTime < '" + StartTime.ToString("yyyy-MM-dd HH:mm:ss tt") + "')) ) and tg.groupid=" + Conversions.ToString(GroupId);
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

	public object GetAllFloorTables(int GroupId, string strCondition = "")
	{
		try
		{
			string text = "select t.TableId, t.TableName + '-' + tg.GroupName AS TableName from tbltables t inner join tbltablegroups tg on  t.tablegroupid = tg.groupid where tg.groupid=" + Conversions.ToString(GroupId);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "", TextCompare: true) != 0)
			{
				text = text + " and t.TableId NOT IN(" + strCondition + ")";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	public bool Delete(ReserveTable objReserveTable)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblTableReservedDetail WHERE ReserveId = " + Conversions.ToString(objReserveTable.ReserveId);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			text = "DELETE FROM tblTableReserved WHERE ReserveId = " + Conversions.ToString(objReserveTable.ReserveId);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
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

	public bool Update(ReserveTable objReserveTable)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "UPDATE tblTableReserved SET   TransactionDate = '" + Strings.Format(objReserveTable.TransactionDate, "yyyy/MM/dd hh:mm:ss tt") + "' ,PersonName = '" + objReserveTable.PersonName + "' ,PersonAddress = '" + objReserveTable.PersonAddress + "' ,PersonEmail = '" + objReserveTable.PersonEmail + "' ,PhoneMobile = '" + objReserveTable.PhoneMobile + "' ,PhoneOther = '" + objReserveTable.PhoneOther + "' ,ReserveStartTime = '" + Strings.Format(objReserveTable.ReserveStartTime, "yyyy/MM/dd hh:mm:ss tt") + "' ,ReserveEndTime = '" + Strings.Format(objReserveTable.ReserveEndTime, "yyyy/MM/dd hh:mm:ss tt") + "' ,NoOfPersons = " + Conversions.ToString(objReserveTable.NoOfPersons) + " ,AdvancePayment = " + Conversions.ToString(objReserveTable.AdvancePayment) + " ,Status = '" + objReserveTable.Status + "' ,Remarks = '" + objReserveTable.Remarks + "' ,ReservedBy = '" + Conversions.ToString(objReserveTable.ReservedBy) + "'  WHERE ReserveId = " + Conversions.ToString(objReserveTable.ReserveId);
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			UpdateDetail(objReserveTable, sqlTransaction);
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

	public bool UpdateDetail(ReserveTable objReserveTable, SqlTransaction trans)
	{
		int num = 0;
		try
		{
			string text = "DELETE FROM tblTableReservedDetail WHERE ReserveId = " + Conversions.ToString(objReserveTable.ReserveId);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			foreach (ReserveTableDetail listOfReservedTable in objReserveTable.ListOfReservedTables)
			{
				text = "INSERT INTO tblTableReservedDetail (ReserveId, TableId) VALUES (" + Conversions.ToString(objReserveTable.ReserveId) + ", " + Conversions.ToString(listOfReservedTable.TableId) + ")";
				string commandText2 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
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

	public bool Add(ReserveTable objReserveTable)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblTableReserved (TransactionDate, PersonName, PersonAddress, PersonEmail, PhoneMobile, PhoneOther, ReserveStartTime, ReserveEndTime, NoOfPersons,AdvancePayment, Status, Remarks, ReservedBy) VALUES ('" + Strings.Format(objReserveTable.TransactionDate, "yyyy/MM/dd hh:mm:ss tt") + "', '" + objReserveTable.PersonName + "', '" + objReserveTable.PersonAddress + "', '" + objReserveTable.PersonEmail + "', '" + objReserveTable.PhoneMobile + "', '" + objReserveTable.PhoneOther + "', '" + Strings.Format(objReserveTable.ReserveStartTime, "yyyy/MM/dd hh:mm:ss tt") + "', '" + Strings.Format(objReserveTable.ReserveEndTime, "yyyy/MM/dd hh:mm:ss tt") + "', " + Conversions.ToString(objReserveTable.NoOfPersons) + ", " + Conversions.ToString(objReserveTable.AdvancePayment) + ", '" + objReserveTable.Status + "', '" + objReserveTable.Remarks + "', '" + Conversions.ToString(objReserveTable.ReservedBy) + "') SELECT     Ident_Current('tblTableReserved')";
			objReserveTable.ReserveId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			AddDetail(objReserveTable, sqlTransaction);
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

	public bool AddDetail(ReserveTable objReserveTable, SqlTransaction trans)
	{
		try
		{
			foreach (ReserveTableDetail listOfReservedTable in objReserveTable.ListOfReservedTables)
			{
				string commandText = "INSERT INTO tblTableReservedDetail (ReserveId, TableId) VALUES (" + Conversions.ToString(objReserveTable.ReserveId) + ", " + Conversions.ToString(listOfReservedTable.TableId) + ")";
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidateForSave(ReserveTable objReserveTable)
	{
		try
		{
			string commandText = default(string);
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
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

	public bool IsValidateForDelete(ReserveTable objReserveTable)
	{
		try
		{
			string commandText = default(string);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblTables)");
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

	public DataTable GetReservedTables(int floorID)
	{
		try
		{
			string empty = string.Empty;
			empty = "select tbltables.tableid,tablename from tbltables  inner join tbltableReserveddetail   on tbltables.tableid=tbltablereserveddetail.tableid where tbltables.tableGroupID=" + Conversions.ToString(floorID) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetReservedTablesByTime(int floorID, DateTime StartTime, DateTime EndTime)
	{
		try
		{
			string empty = string.Empty;
			empty = " select tablename + ' ('+ tblTableGroups.GroupName + ')' As [Table], FORMAT(CAST(tblTableReserved.ReserveStartTime AS DATETIME),'hh:mm tt') As [Start], FORMAT(CAST(tblTableReserved.ReserveEndTime AS DATETIME),'hh:mm tt') As [End] from tbltables  inner join tbltableReserveddetail on tbltables.tableid = tbltablereserveddetail.tableid  inner join tblTableReserved on  tblTableReserved.ReserveId = tbltablereserveddetail.ReserveId  inner join tblTableGroups on tblTableGroups.GroupId = tbltables.TableGroupId  where tblTableReserved.Status='Reserved' ";
			if (floorID != 0)
			{
				empty = empty + " and tbltables.tableGroupID = " + Conversions.ToString(floorID) + "";
			}
			empty = empty + " and tblTableReserved.ReserveStartTime >= '" + Conversions.ToString(StartTime) + "'  and tblTableReserved.ReserveEndTime <= '" + Conversions.ToString(EndTime) + "' ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable AutoCloseReservationByTime()
	{
		try
		{
			string empty = string.Empty;
			empty = " update tbltableReserved set Status='Auto Closed' where ReserveStartTime < '" + CBOCollectionDAL.GetServerDateTime().ToShortDateString() + "'  and status='Reserved' ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}
}
