using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace ConfigMessagingUtility;

public class SQLHelper
{
	public static string CON_STR = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;

	public static string CON_STR_Test = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;

	public static DataTable GetDataTable(string strSql, SqlTransaction trans = null)
	{
		SqlConnection sqlConnection = ((trans != null) ? trans.Connection : new SqlConnection(CON_STR));
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.CommandTimeout = 300;
			sqlCommand.Connection = sqlConnection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = sqlCommand;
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
			if (trans == null)
			{
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
				sqlConnection.Dispose();
			}
		}
	}

	public static DataRow GetDataRow(string strSql, SqlTransaction trans = null)
	{
		SqlConnection sqlConnection = ((trans != null) ? trans.Connection : new SqlConnection(CON_STR));
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.CommandTimeout = 300;
			sqlCommand.Connection = sqlConnection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = sqlCommand;
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0];
			}
			return null;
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
			if (trans == null)
			{
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
				sqlConnection.Dispose();
			}
		}
	}

	private static void PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, CommandType cmdType, string cmdText, SqlParameter[] cmdParms)
	{
		try
		{
			if (conn.State != ConnectionState.Open)
			{
				conn.Open();
			}
			cmd.Connection = conn;
			cmd.CommandText = cmdText;
			cmd.CommandTimeout = 18000;
			if (trans != null)
			{
				cmd.Transaction = trans;
			}
			cmd.CommandType = cmdType;
			if (cmdParms != null)
			{
				foreach (SqlParameter value in cmdParms)
				{
					cmd.Parameters.Add(value);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static bool ExecuteNonQuery(SqlTransaction trans, CommandType commandType, string commandText, SqlParameter[] commandParameters, [Optional][DefaultParameterValue(0L)] ref long RecrodAffected)
	{
		try
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandTimeout = 999999999;
			PrepareCommand(sqlCommand, trans.Connection, trans, commandType, commandText, commandParameters);
			int num = sqlCommand.ExecuteNonQuery();
			RecrodAffected = num;
			sqlCommand.Parameters.Clear();
			return num != 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static bool ExecuteNonQuery(string connectionString, CommandType commandType, string commandText, SqlParameter[] commandParameters)
	{
		SqlCommand sqlCommand = new SqlCommand();
		using SqlConnection sqlConnection = new SqlConnection(connectionString);
		try
		{
			PrepareCommand(sqlCommand, sqlConnection, null, commandType, commandText, commandParameters);
			int num = sqlCommand.ExecuteNonQuery();
			sqlCommand.Parameters.Clear();
			sqlConnection.Dispose();
			return num != 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static object ExecuteScaler(SqlTransaction trans, CommandType commandType, string commandText, SqlParameter[] commandParameters)
	{
		try
		{
			SqlCommand sqlCommand = new SqlCommand();
			PrepareCommand(sqlCommand, trans.Connection, trans, commandType, commandText, commandParameters);
			object obj = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			sqlCommand.Parameters.Clear();
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(obj)))
			{
				obj = null;
			}
			return obj;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static object ExecuteScaler(string connectionString, CommandType commandType, string commandText, SqlParameter[] commandParameters)
	{
		SqlCommand sqlCommand = new SqlCommand();
		using SqlConnection sqlConnection = new SqlConnection(connectionString);
		PrepareCommand(sqlCommand, sqlConnection, null, commandType, commandText, commandParameters);
		object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
		sqlCommand.Parameters.Clear();
		sqlConnection.Dispose();
		return objectValue;
	}

	public static SqlDataReader ExecuteReader(string connectionString, CommandType commandType, string commandText, SqlParameter[] commandParameters)
	{
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(connectionString);
		try
		{
			PrepareCommand(sqlCommand, sqlConnection, null, commandType, commandText, commandParameters);
			SqlDataReader result = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
			sqlCommand.Parameters.Clear();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlConnection.Close();
			throw ex2;
		}
	}

	public static SqlParameter CreateParameter(string name, SqlDbType dbType, object value)
	{
		try
		{
			SqlParameter sqlParameter = new SqlParameter(name, dbType);
			sqlParameter.Value = RuntimeHelpers.GetObjectValue(Interaction.IIf(value == null, DBNull.Value, RuntimeHelpers.GetObjectValue(value)));
			return sqlParameter;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
