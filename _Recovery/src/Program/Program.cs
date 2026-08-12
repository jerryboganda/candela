using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using System.Threading;

internal class Program
{
	private static string instance = "SQLEXPRESS";

	private static string server = "localhost\\" + instance;

	private static string saPassword = "Lumensoft2003";

	private static string logFile = "C:\\Temp\\SQLConfigLog.txt";

	private static void Main()
	{
		try
		{
			Log("=== SQL Server SA Configuration Started ===");
			if (!IsRunAsAdmin())
			{
				Log("\ud83d\udd34 Not running as Administrator. Restarting with elevated privileges...");
				RestartAsAdmin();
				return;
			}
			Log("✅ Running as Administrator.");
			Log("\ud83d\udd04 Restarting SQL Server...");
			RestartSQLServer();
			Thread.Sleep(5000);
			Log("✅ SQL Server restarted!");
			using (SqlConnection sqlConnection = new SqlConnection("Server=" + server + ";Integrated Security=true"))
			{
				sqlConnection.Open();
				Log("✅ Connected to SQL Server.");
				RunSQLCommand(sqlConnection, "EXEC xp_instance_regwrite N'HKEY_LOCAL_MACHINE', N'Software\\Microsoft\\MSSQLServer\\MSSQLServer', N'LoginMode', REG_DWORD, 2;", "Enabling Mixed Authentication Mode");
				RunSQLCommand(sqlConnection, "ALTER LOGIN sa ENABLE;", "Enabling SA login");
				RunSQLCommand(sqlConnection, "ALTER LOGIN sa WITH PASSWORD = N'" + saPassword + "', CHECK_POLICY = OFF;", "Setting SA password");
				RunSQLCommand(sqlConnection, "ALTER SERVER ROLE sysadmin ADD MEMBER sa;", "Granting SA SysAdmin privileges");
			}
			Log("\ud83d\udd04 Restarting SQL Server (Final Restart)...");
			RestartSQLServer();
			Log("✅ SQL Server Configuration Complete!");
		}
		catch (Exception ex)
		{
			Log("❌ ERROR: " + ex.Message);
			Log("\ud83d\udd34 StackTrace: " + ex.StackTrace);
		}
	}

	private static bool IsRunAsAdmin()
	{
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		WindowsPrincipal windowsPrincipal = new WindowsPrincipal(current);
		return windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator);
	}

	private static void RestartAsAdmin()
	{
		try
		{
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = Process.GetCurrentProcess().MainModule.FileName,
				UseShellExecute = true,
				Verb = "runas"
			};
			Process.Start(startInfo);
			Environment.Exit(0);
		}
		catch (Exception ex)
		{
			Log("❌ Failed to restart as Administrator: " + ex.Message);
		}
	}

	private static void RestartSQLServer()
	{
		RunCommand("net", "stop MSSQL$SQLEXPRESS", "Stopping SQL Server");
		Thread.Sleep(2000);
		RunCommand("net", "start MSSQL$SQLEXPRESS", "Starting SQL Server");
	}

	private static void RunSQLCommand(SqlConnection conn, string query, string action)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(query, conn);
			sqlCommand.ExecuteNonQuery();
			Log($"✅ {action} - Success.");
		}
		catch (Exception ex)
		{
			Log($"❌ {action} - Failed: {ex.Message}");
		}
	}

	private static void RunCommand(string fileName, string arguments, string action)
	{
		try
		{
			Log($"\ud83d\udd04 {action}...");
			Process process = new Process
			{
				StartInfo = new ProcessStartInfo
				{
					FileName = fileName,
					Arguments = arguments,
					UseShellExecute = true,
					Verb = "runas",
					RedirectStandardOutput = false,
					CreateNoWindow = true
				}
			};
			process.Start();
			process.WaitForExit();
			Log($"✅ {action} - Completed.");
		}
		catch (Exception ex)
		{
			Log($"❌ {action} - Failed: {ex.Message}");
		}
	}

	private static void Log(string message)
	{
		string text = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";
		Console.WriteLine(text);
		File.AppendAllText(logFile, text + Environment.NewLine);
	}
}
