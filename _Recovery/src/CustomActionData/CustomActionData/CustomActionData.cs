using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace CustomActionData;

[RunInstaller(true)]
public class CustomActionData : Installer
{
	private IContainer components;

	[AccessedThroughProperty("EventLog1")]
	private EventLog _EventLog1;

	private SqlConnection sqlConnection1;

	internal virtual EventLog EventLog1
	{
		get
		{
			return _EventLog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EntryWrittenEventHandler value2 = EventLog1_EntryWritten;
			if (_EventLog1 != null)
			{
				_EventLog1.EntryWritten -= value2;
			}
			_EventLog1 = value;
			if (_EventLog1 != null)
			{
				_EventLog1.EntryWritten += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[DebuggerStepThrough]
	private void InitializeComponent()
	{
		EventLog1 = new EventLog();
		((ISupportInitialize)EventLog1).BeginInit();
		((ISupportInitialize)EventLog1).EndInit();
	}

	public CustomActionData()
	{
		sqlConnection1 = new SqlConnection("Initial Catalog=master;Data Source=.\\SQLEXPRESS;Persist Security Info=True;User ID=sa;Password=lumensoft2003");
		InitializeComponent();
	}

	public override void Install(IDictionary stateSaver)
	{
		try
		{
			base.Install(stateSaver);
			string filePath = string.Empty;
			string text = Context.Parameters["targetdir"];
			if (Conversions.ToDouble(Context.Parameters["companyvalue"]) == 1.0)
			{
				filePath = text + "\\DataBases\\candelageneral.bak";
			}
			else if (Conversions.ToDouble(Context.Parameters["companyvalue"]) == 2.0)
			{
				filePath = text + "\\DataBases\\candelagarments.bak";
			}
			else if (Conversions.ToDouble(Context.Parameters["companyvalue"]) == 3.0)
			{
				filePath = text + "\\DataBases\\candelashoes.bak";
			}
			else if (Conversions.ToDouble(Context.Parameters["companyvalue"]) == 4.0)
			{
				filePath = text + "\\DataBases\\CandelaMedicine.bak";
			}
			else if (Conversions.ToDouble(Context.Parameters["companyvalue"]) == 5.0)
			{
				filePath = text + "\\DataBases\\CandelaBlank";
			}
			else if (Conversions.ToDouble(Context.Parameters["companyvalue"]) == 6.0)
			{
				filePath = text + "\\DataBases\\CandelaBlank";
			}
			if (Conversions.ToDouble(Context.Parameters["companyvalue"]) > 6.0)
			{
				Interaction.Shell(Context.Parameters["targetdir"] + "\\Utilities\\Connection Writer\\Candela Connection Information Writer 1004.exe");
				return;
			}
			WriteConnectionString("SQLEXPRESS");
			RestoreDB(sqlConnection1.DataSource, sqlConnection1.ConnectionString, filePath, text + "\\DataBases", Context.Parameters["dbname"]);
			AddDBTable(Context.Parameters["dbname"]);
		}
		catch (InstallException ex)
		{
			ProjectData.SetProjectError(ex);
			InstallException ex2 = ex;
			throw new InstallException("Main install function: " + ex2.Message);
		}
	}

	private string WriteConnectionString(string InstanceName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\" ?>");
			stringBuilder.AppendLine("<configuration>");
			stringBuilder.AppendLine("\t<connectionStrings>");
			stringBuilder.AppendLine("    <add connectionString=\"Integrated Security=True;Initial Catalog=" + Context.Parameters["dbname"] + ";Data Source=" + Environment.MachineName.ToString() + "\\" + InstanceName + "\" name=\"CON_STR\"/>");
			stringBuilder.AppendLine("  </connectionStrings>");
			stringBuilder.AppendLine("  <appSettings>");
			stringBuilder.AppendLine("    <add key=\"StrDBServerName\" value=\"" + Environment.MachineName + "\\" + InstanceName + "\"/>");
			stringBuilder.AppendLine("    <add key=\"StrDBName\" value=\"" + Context.Parameters["dbname"] + "\"/>");
			stringBuilder.AppendLine("    <add key=\"ReportPath\" value=\"\\Candela New\\Candela New\\Candela\\Reports\"/>");
			stringBuilder.AppendLine("");
			stringBuilder.AppendLine("  </appSettings>\t");
			stringBuilder.AppendLine("    <system.diagnostics>");
			stringBuilder.AppendLine("        <sources>");
			stringBuilder.AppendLine("            <!-- This section defines the logging configuration for My.Application.Log -->");
			stringBuilder.AppendLine("            <source name=\"DefaultSource\" switchName=\"DefaultSwitch\">");
			stringBuilder.AppendLine("                <listeners>");
			stringBuilder.AppendLine("                    <add name=\"FileLog\"/>");
			stringBuilder.AppendLine("                    <!-- Uncomment the below section to write to the Application Event Log -->");
			stringBuilder.AppendLine("                    <add name=\"EventLog\"/>");
			stringBuilder.AppendLine("                </listeners>");
			stringBuilder.AppendLine("            </source>");
			stringBuilder.AppendLine("        </sources>");
			stringBuilder.AppendLine("        <switches>");
			stringBuilder.AppendLine("            <add name=\"DefaultSwitch\" value=\"Information\" />");
			stringBuilder.AppendLine("        </switches>");
			stringBuilder.AppendLine("        <sharedListeners>");
			stringBuilder.AppendLine("            <add name=\"FileLog\"");
			stringBuilder.AppendLine("        type = \"Microsoft.VisualBasic.Logging.FileLogTraceListener, Microsoft.VisualBasic, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a, processorArchitecture=MSIL\"");
			stringBuilder.AppendLine("                 initializeData=\"FileLogWriter\"/>");
			stringBuilder.AppendLine("            <!-- Uncomment the below section and replace APPLICATION_NAME with the name of your application to write to the Application Event Log -->");
			stringBuilder.AppendLine("            <add name=\"EventLog\" type=\"System.Diagnostics.EventLogTraceListener\" initializeData=\"CandelaSetupInstallationLog\"/>");
			stringBuilder.AppendLine("        </sharedListeners>");
			stringBuilder.AppendLine("    </system.diagnostics>");
			stringBuilder.AppendLine("</configuration>");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
			StreamWriter streamWriter = new StreamWriter(Context.Parameters["targetdir"] + "Candela.exe.config");
			streamWriter.Write(stringBuilder.ToString());
			streamWriter.AutoFlush = true;
			streamWriter.Close();
			string result = default(string);
			return result;
		}
		catch (InstallException ex3)
		{
			ProjectData.SetProjectError(ex3);
			InstallException ex4 = ex3;
			throw new InstallException("In Writing connection string: " + ex4.Message);
		}
	}

	private void ExecuteSql(string DatabaseName, string Sql)
	{
		SqlCommand sqlCommand = new SqlCommand(Sql, sqlConnection1);
		sqlCommand.Connection.Open();
		sqlCommand.Connection.ChangeDatabase(DatabaseName);
		try
		{
			sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			sqlCommand.Connection.Close();
		}
	}

	protected void AddDBTable(string strDBName)
	{
		try
		{
			if (Conversions.ToDouble(Context.Parameters["companyvalue"]) != 6.0)
			{
				string sql = "INSERT INTO tblComputerList (computer_name, POS_code, ISHeadOfficeComputer, computer_Type)  VALUES     ('" + Environment.MachineName.ToString() + "', '001', 1,'POS')";
				ExecuteSql(strDBName, sql);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	protected string SetConnectionString()
	{
		try
		{
			return Conversions.ToString(Value: true);
		}
		catch (ManagementException ex)
		{
			ProjectData.SetProjectError(ex);
			ManagementException ex2 = ex;
			throw new InstallException("Error one occured while getting server info: " + ex2.ErrorCode.ToString() + ", " + ex2.Message);
		}
	}

	public bool isConnected(string ConnectionString)
	{
		bool result;
		try
		{
			SqlConnection sqlConnection = new SqlConnection();
			sqlConnection.ConnectionString = ConnectionString;
			sqlConnection.Open();
			sqlConnection.Close();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool RestoreDB(string ServerName, string ConnectionString, string FilePath, string RestorePath, string DBName)
	{
		SqlConnection sqlConnection = new SqlConnection(ConnectionString);
		try
		{
			sqlConnection.Open();
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.Connection = sqlConnection;
			try
			{
				ShareFolder(RestorePath);
				string commandText = " RESTORE FILELISTONLY FROM DISK = '" + FilePath + "'";
				sqlCommand.CommandText = commandText;
				string text = "";
				string text2 = "";
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					text = Conversions.ToString(sqlDataReader[0]);
					sqlDataReader.Read();
					text2 = Conversions.ToString(sqlDataReader[0]);
				}
				sqlDataReader.Close();
				sqlDataReader = null;
				commandText = "IF Not Exists (SELECT * FROM sysdatabases WHERE [name]='" + DBName.Trim() + "')\r\n";
				commandText += " Begin \r\n";
				commandText = commandText + "         RESTORE DATABASE " + DBName.Trim() + "\r\n";
				commandText = commandText + "         FROM DISK = '" + FilePath + "'\r\n";
				commandText = commandText + "         WITH MOVE '" + text + "' TO '" + RestorePath + "\\" + DBName.Trim() + ".mdf',\r\n";
				commandText = commandText + "         MOVE '" + text2 + "' TO '" + RestorePath + "\\" + DBName.Trim() + "_log.ldf'\r\n";
				commandText += " End \r\n";
				sqlCommand.CommandText = commandText;
				sqlCommand.ExecuteNonQuery();
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
				sqlConnection = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
				sqlConnection = null;
				throw new Exception("Fail to Restore DB Backup: " + ex2.Message);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw new Exception("Resoring db main catch: " + ex4.Message);
		}
		return true;
	}

	public void ShareFolder(string FolderName)
	{
		try
		{
			ManagementClass managementClass = new ManagementClass("Win32_Share");
			ManagementBaseObject methodParameters = managementClass.GetMethodParameters("Create");
			methodParameters["Description"] = "My Description";
			methodParameters["Name"] = "Share Name";
			if (!Directory.Exists(FolderName))
			{
				Directory.CreateDirectory(FolderName);
			}
			methodParameters["Path"] = FolderName;
			methodParameters["Type"] = 0;
			ManagementBaseObject managementBaseObject = managementClass.InvokeMethod("Create", methodParameters, null);
			if ((ulong)Convert.ToUInt32(RuntimeHelpers.GetObjectValue(managementBaseObject.Properties["ReturnValue"].Value)) == 0)
			{
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("Sharing Folder: " + ex2.Message);
		}
	}

	protected void SetLoginModeInRegistery(string InstanceName)
	{
	}

	protected void SetLoginModeInRegistery()
	{
	}

	private void EventLog1_EntryWritten(object sender, EntryWrittenEventArgs e)
	{
	}
}
