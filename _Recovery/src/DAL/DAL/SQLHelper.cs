using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class SQLHelper
{
	public static string CON_STR = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;

	[DebuggerNonUserCode]
	public SQLHelper()
	{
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
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
			throw ex2;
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
			cmd.CommandTimeout = 1800;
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
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
			throw ex2;
		}
	}

	public static bool ExecuteNonQuery(SqlTransaction trans, CommandType commandType, string commandText, SqlParameter[] commandParameters, [Optional][DefaultParameterValue(0L)] ref long RecrodAffected)
	{
		try
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandTimeout = 1800;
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
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
			throw ex2;
		}
	}

	public static bool ExecuteNonQuery(SqlTransaction trans, string commandText, string ProcessName)
	{
		try
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandTimeout = 1800;
			PrepareCommand(sqlCommand, trans.Connection, trans, CommandType.Text, commandText, null);
			int num = sqlCommand.ExecuteNonQuery();
			sqlCommand.Parameters.Clear();
			return num != 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			UtilityDAL.BuildMaxisExceptionLog(ex2.Message, ProcessName);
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
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
			throw ex2;
		}
	}

	public static object ExecuteScaler(string connectionString, CommandType commandType, string commandText, SqlParameter[] commandParameters)
	{
		SqlCommand sqlCommand = new SqlCommand();
		object result = default(object);
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(connectionString);
			PrepareCommand(sqlCommand, sqlConnection, null, commandType, commandText, commandParameters);
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			sqlCommand.Parameters.Clear();
			sqlConnection.Dispose();
			result = objectValue;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
			ProjectData.ClearProjectError();
		}
		return result;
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
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
			throw ex2;
		}
	}

	public static SqlDataReader ExecuteReader(SqlTransaction Trans, CommandType commandType, string commandText, SqlParameter[] commandParameters)
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = Trans.Connection;
		sqlCommand.Transaction = Trans;
		try
		{
			PrepareCommand(sqlCommand, sqlCommand.Connection, Trans, commandType, commandText, commandParameters);
			SqlDataReader result = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
			sqlCommand.Parameters.Clear();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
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
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
			throw ex2;
		}
	}
}
