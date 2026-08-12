using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class DBBackupDAL
{
	private SqlConnection _con;

	private string sqlConnectionString;

	public static string CON_STR = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;

	[DebuggerNonUserCode]
	public DBBackupDAL()
	{
	}

	public bool ConnectToServer(string strServerName, string strUsername, string strPassword)
	{
		try
		{
			CON_STR = GetConString(CON_STR);
			if (CON_STR.Contains("Password"))
			{
				sqlConnectionString = "Password=" + strPassword + ";Persist Security Info=True;User ID=" + strUsername + ";Initial Catalog=master;Data Source=" + strServerName + "";
			}
			else
			{
				sqlConnectionString = "Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=master;Data Source=" + strServerName + "";
			}
			SqlConnection sqlConnection = new SqlConnection(sqlConnectionString);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetDBList()
	{
		try
		{
			string strSql = "select * from sys.databases WHERE name NOT IN ('master', 'tempdb', 'model', 'msdb')";
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(strSql);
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

	public string GetDefaultBackupLocation()
	{
		return "";
	}

	public bool BackupDatabase(string strUsername, string strPassword, string strDatabaseName, string strDBServerName, string strPath, bool IsReplicatedShop, short GroupTypeID)
	{
		try
		{
			CON_STR = GetConString(CON_STR);
			if (CON_STR.Contains("Password"))
			{
				_con = new SqlConnection("Password=" + strPassword + ";Persist Security Info=True;User ID=" + strUsername + ";Initial Catalog=" + strDatabaseName + ";Data Source=" + strDBServerName);
			}
			else
			{
				_con = new SqlConnection("Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=" + strDatabaseName + ";Data Source=" + strDBServerName);
			}
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "backup database [" + strDatabaseName + "] to disk='" + strPath + "'";
			_con.Open();
			sqlCommand.Connection = _con;
			sqlCommand.CommandTimeout = 3000;
			sqlCommand.ExecuteNonQuery();
			_con.Close();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool RestoreDatabase(string strUsername, string strPassword, string strDatabaseName, string strDBServerName, string strPath)
	{
		try
		{
			_con = new SqlConnection("Provider=SQLOLEDB.1;Password=sa;Persist Security Info=True;User ID=" + strUsername + ";Initial Catalog=" + strDatabaseName + ";Data Source=" + strDBServerName);
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "restore database " + strDatabaseName + " from disk='" + strPath + "'";
			_con.Open();
			sqlCommand.Connection = _con;
			sqlCommand.ExecuteNonQuery();
			_con.Close();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool BackupDataLogFiles(string Src, string Dest, bool bQuiet = false)
	{
		if (!Directory.Exists(Src))
		{
			throw new DirectoryNotFoundException("The directory " + Src + " does not exists");
		}
		if (Operators.CompareString(Dest.Substring(checked(Dest.Length - 1), 1), Conversions.ToString(Path.DirectorySeparatorChar), TextCompare: true) != 0)
		{
			Dest += Conversions.ToString(Path.DirectorySeparatorChar);
		}
		if (!Directory.Exists(Dest))
		{
			Directory.CreateDirectory(Dest);
		}
		string[] fileSystemEntries = Directory.GetFileSystemEntries(Src);
		string[] array = fileSystemEntries;
		foreach (string text in array)
		{
			if (Directory.Exists(text))
			{
				BackupDataLogFiles(text, Dest + Path.GetFileName(text), bQuiet: true);
			}
			else
			{
				File.Copy(text, Dest + Path.GetFileName(text), overwrite: true);
			}
		}
		return true;
	}

	public string GetConString(string Con_str)
	{
		try
		{
			if (Con_str.ToUpper().Contains("PASSWORD"))
			{
				return Con_str;
			}
			return global::Utility.Utility.SymmetricEncryption.Decrypt(Con_str, "f");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
