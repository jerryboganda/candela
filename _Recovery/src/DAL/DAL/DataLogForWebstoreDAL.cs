using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading;
using JsonFx.Json;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class DataLogForWebstoreDAL
{
	[DebuggerNonUserCode]
	public DataLogForWebstoreDAL()
	{
	}

	public string GetDataLog()
	{
		try
		{
			string empty = string.Empty;
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction trans = sqlConnection.BeginTransaction();
			SendLog sendLog = new SendLog();
			sendLog.logs = GetPendingDataLogList(trans);
			empty = JsonSerialize(sendLog);
			Thread.Sleep(1);
			return empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static string JsonSerialize<T>(T cls)
	{
		try
		{
			return JsonWriter.Serialize(cls);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static ReceivedLog JsonDeSerialize(string str)
	{
		ReceivedLog result = default(ReceivedLog);
		try
		{
			JsonReaderSettings jsonReaderSettings = new JsonReaderSettings();
			ReceivedLog receivedLog = new ReceivedLog();
			receivedLog = (ReceivedLog)JsonReader.Deserialize(str, receivedLog.GetType());
			result = receivedLog;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public List<DataLogForWebstore> GetPendingDataLogList(SqlTransaction trans)
	{
		try
		{
			List<DataLogForWebstore> list = new List<DataLogForWebstore>();
			DataTable dataTable = new DataTable();
			dataTable = new DALReports().GetDataTable("exec Sp_GetPendingDataLogListForWebStore", trans);
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					DataLogForWebstore dataLogForWebstore = new DataLogForWebstore();
					dataLogForWebstore.log_id = row["log_id"].ToString();
					dataLogForWebstore.sql_type = row["sql_Type"].ToString();
					dataLogForWebstore.table_name = row["table_name"].ToString();
					dataLogForWebstore.sql_statement = row["sql_statement"].ToString();
					list.Add(dataLogForWebstore);
				}
			}
			return list;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	public bool UpdateLogStatusToTransfered(SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			empty = "update tblDataLogForWebStoreStatus  set SentStatus='Transferred' where SentStatus='In Progress'";
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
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

	public bool SaveReceivedLog(ReceivedLog Log)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			string empty = string.Empty;
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			foreach (DataLogForWebstore log in Log.logs)
			{
				empty = "insert into tblDataLogReceivedForWebstore ( Exec_Seq_No, sql_type, table_name, sql_statement) values('" + log.log_id + "','" + log.sql_type + "','" + log.table_name + "', '" + log.sql_statement.ToString().Replace("'", "''") + "')";
				SqlTransaction trans = sqlTransaction;
				string commandText = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction?.Rollback();
			throw ex2;
		}
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}

	public bool ProcessReceivedLog()
	{
		try
		{
			return SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.StoredProcedure, "wsp_DSync_ProcessReceivedLog", null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(string operationtype, string[] array, int candela_client_id)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblWebstoreErrorMessages(operation_type,response_code,response_text,candela_client_id,date_time)VALUES('" + operationtype + "','" + array[0].Replace("{", "") + "','" + array[1].Substring(12).Replace("\"}", "") + "'," + Conversions.ToString(candela_client_id) + ",getdate())";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}
}
