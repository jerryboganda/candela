using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using DAL;
using EncryptionClassLibrary.Encryption;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace CandelaAuto;

[DesignerGenerated]
public class FrmAutoDBBackup : Form
{
	private delegate void TimerStart();

	private IContainer components;

	[AccessedThroughProperty("TimerDBBackup")]
	private System.Windows.Forms.Timer _TimerDBBackup;

	[AccessedThroughProperty("EventLog1")]
	private EventLog _EventLog1;

	[AccessedThroughProperty("BGWExecuteAtHO")]
	private BackgroundWorker _BGWExecuteAtHO;

	[AccessedThroughProperty("HOLocalProcessingTimer")]
	private System.Windows.Forms.Timer _HOLocalProcessingTimer;

	[AccessedThroughProperty("BGWforDbBackup")]
	private BackgroundWorker _BGWforDbBackup;

	[AccessedThroughProperty("NotifyIcon1")]
	private NotifyIcon _NotifyIcon1;

	[AccessedThroughProperty("ContextMenuStrip1")]
	private ContextMenuStrip _ContextMenuStrip1;

	[AccessedThroughProperty("CloseToolStripMenuItem")]
	private ToolStripMenuItem _CloseToolStripMenuItem;

	[AccessedThroughProperty("tmrRedCardDataSync")]
	private System.Windows.Forms.Timer _tmrRedCardDataSync;

	[AccessedThroughProperty("EventLogRedCard")]
	private EventLog _EventLogRedCard;

	[AccessedThroughProperty("BackGrWorkerRedCard")]
	private BackgroundWorker _BackGrWorkerRedCard;

	[AccessedThroughProperty("lblRedCardDataUpload")]
	private Label _lblRedCardDataUpload;

	[AccessedThroughProperty("HOExeResetTimer")]
	private System.Windows.Forms.Timer _HOExeResetTimer;

	private string Backup1;

	private string Backup2;

	private string Backup3;

	private int CurrentBackup;

	private string BackupPath;

	private string PublisherName;

	private bool BackupAllowed;

	private bool StartRedCardDataSync;

	private string RedCardSyncTime;

	private int ReplicationInterval;

	private DataTable dtReplication;

	private string strExecAtHO;

	private bool blnCloseForm;

	private string StrDBServerName;

	private int Counter;

	private Icon IconFile;

	private string FileName;

	internal virtual System.Windows.Forms.Timer TimerDBBackup
	{
		get
		{
			return _TimerDBBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = TimerDBBackup_Tick;
			if (_TimerDBBackup != null)
			{
				_TimerDBBackup.Tick -= value2;
			}
			_TimerDBBackup = value;
			if (_TimerDBBackup != null)
			{
				_TimerDBBackup.Tick += value2;
			}
		}
	}

	internal virtual EventLog EventLog1
	{
		get
		{
			return _EventLog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_EventLog1 = value;
		}
	}

	internal virtual BackgroundWorker BGWExecuteAtHO
	{
		get
		{
			return _BGWExecuteAtHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			RunWorkerCompletedEventHandler value2 = BGWExecuteAtHO_RunWorkerCompleted;
			DoWorkEventHandler value3 = BGWExecuteAtHO_DoWork;
			if (_BGWExecuteAtHO != null)
			{
				_BGWExecuteAtHO.RunWorkerCompleted -= value2;
				_BGWExecuteAtHO.DoWork -= value3;
			}
			_BGWExecuteAtHO = value;
			if (_BGWExecuteAtHO != null)
			{
				_BGWExecuteAtHO.RunWorkerCompleted += value2;
				_BGWExecuteAtHO.DoWork += value3;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer HOLocalProcessingTimer
	{
		get
		{
			return _HOLocalProcessingTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = HOLocalProcessingTimer_Tick;
			if (_HOLocalProcessingTimer != null)
			{
				_HOLocalProcessingTimer.Tick -= value2;
			}
			_HOLocalProcessingTimer = value;
			if (_HOLocalProcessingTimer != null)
			{
				_HOLocalProcessingTimer.Tick += value2;
			}
		}
	}

	internal virtual BackgroundWorker BGWforDbBackup
	{
		get
		{
			return _BGWforDbBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			RunWorkerCompletedEventHandler value2 = BGWforDbBackup_RunWorkerCompleted;
			DoWorkEventHandler value3 = BGWforDbBackup_DoWork;
			if (_BGWforDbBackup != null)
			{
				_BGWforDbBackup.RunWorkerCompleted -= value2;
				_BGWforDbBackup.DoWork -= value3;
			}
			_BGWforDbBackup = value;
			if (_BGWforDbBackup != null)
			{
				_BGWforDbBackup.RunWorkerCompleted += value2;
				_BGWforDbBackup.DoWork += value3;
			}
		}
	}

	internal virtual NotifyIcon NotifyIcon1
	{
		get
		{
			return _NotifyIcon1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = NotifyIcon1_BalloonTipClicked;
			if (_NotifyIcon1 != null)
			{
				_NotifyIcon1.BalloonTipClicked -= value2;
			}
			_NotifyIcon1 = value;
			if (_NotifyIcon1 != null)
			{
				_NotifyIcon1.BalloonTipClicked += value2;
			}
		}
	}

	internal virtual ContextMenuStrip ContextMenuStrip1
	{
		get
		{
			return _ContextMenuStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_ContextMenuStrip1 = value;
		}
	}

	internal virtual ToolStripMenuItem CloseToolStripMenuItem
	{
		get
		{
			return _CloseToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = CloseToolStripMenuItem_Click;
			if (_CloseToolStripMenuItem != null)
			{
				_CloseToolStripMenuItem.Click -= value2;
			}
			_CloseToolStripMenuItem = value;
			if (_CloseToolStripMenuItem != null)
			{
				_CloseToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer tmrRedCardDataSync
	{
		get
		{
			return _tmrRedCardDataSync;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = tmrRedCardDataSync_Tick;
			if (_tmrRedCardDataSync != null)
			{
				_tmrRedCardDataSync.Tick -= value2;
			}
			_tmrRedCardDataSync = value;
			if (_tmrRedCardDataSync != null)
			{
				_tmrRedCardDataSync.Tick += value2;
			}
		}
	}

	internal virtual EventLog EventLogRedCard
	{
		get
		{
			return _EventLogRedCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_EventLogRedCard = value;
		}
	}

	internal virtual BackgroundWorker BackGrWorkerRedCard
	{
		get
		{
			return _BackGrWorkerRedCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			DoWorkEventHandler value2 = BackGrWorkerRedCard_DoWork;
			if (_BackGrWorkerRedCard != null)
			{
				_BackGrWorkerRedCard.DoWork -= value2;
			}
			_BackGrWorkerRedCard = value;
			if (_BackGrWorkerRedCard != null)
			{
				_BackGrWorkerRedCard.DoWork += value2;
			}
		}
	}

	internal virtual Label lblRedCardDataUpload
	{
		get
		{
			return _lblRedCardDataUpload;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_lblRedCardDataUpload = value;
		}
	}

	internal virtual System.Windows.Forms.Timer HOExeResetTimer
	{
		get
		{
			return _HOExeResetTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			EventHandler value2 = HOExeResetTimer_Tick;
			if (_HOExeResetTimer != null)
			{
				_HOExeResetTimer.Tick -= value2;
			}
			_HOExeResetTimer = value;
			if (_HOExeResetTimer != null)
			{
				_HOExeResetTimer.Tick += value2;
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

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CandelaAuto.FrmAutoDBBackup));
		this.TimerDBBackup = new System.Windows.Forms.Timer(this.components);
		this.EventLog1 = new System.Diagnostics.EventLog();
		this.BGWExecuteAtHO = new System.ComponentModel.BackgroundWorker();
		this.HOLocalProcessingTimer = new System.Windows.Forms.Timer(this.components);
		this.BGWforDbBackup = new System.ComponentModel.BackgroundWorker();
		this.NotifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
		this.ContextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.CloseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.tmrRedCardDataSync = new System.Windows.Forms.Timer(this.components);
		this.EventLogRedCard = new System.Diagnostics.EventLog();
		this.BackGrWorkerRedCard = new System.ComponentModel.BackgroundWorker();
		this.lblRedCardDataUpload = new System.Windows.Forms.Label();
		this.HOExeResetTimer = new System.Windows.Forms.Timer(this.components);
		((System.ComponentModel.ISupportInitialize)this.EventLog1).BeginInit();
		this.ContextMenuStrip1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.EventLogRedCard).BeginInit();
		this.SuspendLayout();
		this.TimerDBBackup.Interval = 5000;
		this.EventLog1.SynchronizingObject = this;
		this.NotifyIcon1.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Warning;
		this.NotifyIcon1.ContextMenuStrip = this.ContextMenuStrip1;
		this.NotifyIcon1.Icon = (System.Drawing.Icon)resources.GetObject("NotifyIcon1.Icon");
		this.NotifyIcon1.Text = "Candela Auto Exe";
		this.NotifyIcon1.Visible = true;
		this.ContextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.CloseToolStripMenuItem });
		this.ContextMenuStrip1.Name = "ContextMenuStrip1";
		System.Windows.Forms.ContextMenuStrip contextMenuStrip = this.ContextMenuStrip1;
		System.Drawing.Size size = new System.Drawing.Size(104, 26);
		contextMenuStrip.Size = size;
		this.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem = this.CloseToolStripMenuItem;
		size = new System.Drawing.Size(103, 22);
		closeToolStripMenuItem.Size = size;
		this.CloseToolStripMenuItem.Text = "Close";
		this.tmrRedCardDataSync.Interval = 5000;
		this.EventLogRedCard.SynchronizingObject = this;
		this.lblRedCardDataUpload.AutoSize = true;
		System.Windows.Forms.Label label = this.lblRedCardDataUpload;
		System.Drawing.Point location = new System.Drawing.Point(-1, 197);
		label.Location = location;
		this.lblRedCardDataUpload.Name = "lblRedCardDataUpload";
		System.Windows.Forms.Label label2 = this.lblRedCardDataUpload;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.lblRedCardDataUpload.TabIndex = 1;
		this.lblRedCardDataUpload.Text = "Label1";
		this.lblRedCardDataUpload.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(324, 219);
		this.ClientSize = size;
		this.Controls.Add(this.lblRedCardDataUpload);
		this.Name = "FrmAutoDBBackup";
		this.ShowIcon = false;
		this.ShowInTaskbar = false;
		this.Text = "Auto DataBase Backup";
		this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
		((System.ComponentModel.ISupportInitialize)this.EventLog1).EndInit();
		this.ContextMenuStrip1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.EventLogRedCard).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void FrmAutoDBBackup_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (!blnCloseForm)
			{
				e.Cancel = true;
				WindowState = FormWindowState.Minimized;
				Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void FrmAutoDBBackup_Load(object sender, EventArgs e)
	{
		try
		{
			Process[] processesByName = Process.GetProcessesByName("CandelaAuto");
			if (processesByName.Length > 1)
			{
				ProjectData.EndApp();
			}
			WindowState = FormWindowState.Minimized;
			try
			{
				Thread.Sleep(180000);
				FillConnInfo();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show("Please Restart the Auto exe", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				throw ex2;
			}
			dtReplication = new CBOCollectionDAL().GetMushroomCommonList();
			string left = Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version", SQLHelper.CON_STR), "f");
			BGWforDbBackup.Dispose();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) != 0)
			{
				if (IsPublisher() & IsReplicationDone())
				{
					if (string.Equals(StrDBServerName.Split('\\')[0], Environment.MachineName, StringComparison.InvariantCultureIgnoreCase))
					{
						ReplicationInterval = Conversions.ToInteger(Interaction.IIf(global::Utility.Utility.GetSystemConfigurationValue("IsNewWayTransfer", SQLHelper.CON_STR).Trim().ToString()
							.Length > 0, global::Utility.Utility.GetSystemConfigurationValue("IsNewWayTransfer", SQLHelper.CON_STR), 0));
						if (ReplicationInterval > 0)
						{
							SaveLog("Setting Timer Interval of '" + Conversions.ToString(ReplicationInterval) + "' Minutes for processing (Data Preparation and Execution) on Head Office");
							HOExeResetTimer.Interval = 600000;
							HOExeResetTimer.Enabled = true;
							HOExeResetTimer.Start();
							HOLocalProcessingTimer.Interval = checked(60000 * ReplicationInterval);
							HOLocalProcessingTimer.Enabled = true;
							HOLocalProcessingTimer.Start();
						}
					}
				}
				else
				{
					SaveLog("Data sync has stopped working because publisher name or replication status has not been set");
					Environment.Exit(0);
				}
				if (string.Equals(StrDBServerName.Split('\\')[0], Environment.MachineName, StringComparison.InvariantCultureIgnoreCase))
				{
					DBBackup();
				}
			}
			if (IsPublisher() && string.Equals(StrDBServerName.Split('\\')[0], Environment.MachineName, StringComparison.InvariantCultureIgnoreCase) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("config_red_card", SQLHelper.CON_STR), "True", TextCompare: false) == 0, true, false), true, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RedCardSwipeInfoSyncTime", SQLHelper.CON_STR), "", TextCompare: false) != 0)
			{
				FetchRedCardSyncTime();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			global::Utility.Utility.BuildEventLog("CandelaProcessingByHO", "Error occured while form loading: " + ex4.Message, SQLHelper.CON_STR);
			ProjectData.ClearProjectError();
		}
	}

	public FrmAutoDBBackup()
	{
		base.FormClosing += FrmAutoDBBackup_FormClosing;
		base.Load += FrmAutoDBBackup_Load;
		Backup1 = string.Empty;
		Backup2 = string.Empty;
		Backup3 = string.Empty;
		CurrentBackup = 0;
		BackupPath = string.Empty;
		PublisherName = string.Empty;
		BackupAllowed = false;
		StartRedCardDataSync = false;
		RedCardSyncTime = string.Empty;
		ReplicationInterval = 0;
		blnCloseForm = false;
		StrDBServerName = string.Empty;
		Counter = 0;
		IconFile = new Icon(Application.StartupPath + "\\Images\\CandelaStopped.ico");
		FileName = Application.StartupPath + "\\CandelaAuto.Exe";
		InitializeComponent();
	}

	public static string Decrypt(string strEncryptedData, string strKey)
	{
		try
		{
			if (strEncryptedData.Length <= 0)
			{
				return string.Empty;
			}
			Symmetric symmetric = new Symmetric(Symmetric.Provider.Rijndael);
			Data key = new Data(strKey);
			Data data = new Data();
			data.Hex = strEncryptedData;
			Data data2 = symmetric.Decrypt(data, key);
			return data2.ToString();
		}
		catch (IndexOutOfRangeException ex)
		{
			ProjectData.SetProjectError(ex);
			IndexOutOfRangeException ex2 = ex;
			throw new Exception("License information is incorrect. Please contact LumenSoft Technologies (Pvt) Ltd. +92 42 111 290 290");
		}
		catch (FormatException ex3)
		{
			ProjectData.SetProjectError(ex3);
			FormatException ex4 = ex3;
			throw new Exception("License information is incorrect. Please contact LumenSoft Technologies (Pvt) Ltd. +92 42 111 290 290");
		}
		catch (SystemException ex5)
		{
			ProjectData.SetProjectError(ex5);
			SystemException ex6 = ex5;
			throw new Exception("License information is incorrect. Please contact LumenSoft Technologies (Pvt) Ltd. +92 42 111 290 290");
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			throw new Exception("License information is incorrect. Please contact LumenSoft Technologies (Pvt) Ltd. +92 42 111 290 290");
		}
	}

	public void checkNextBackup()
	{
		TimerDBBackup.Interval = 5000;
		if (Backup1.ToString().Length > 0 && DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + Backup1.ToString()), DateTime.Now) >= 0)
		{
			CurrentBackup = 1;
			TimerDBBackup.Enabled = true;
			TimerDBBackup.Start();
			global::Utility.Utility.BuildEventLog("CandelaAutoDBBackup", "Ready for Backup for case 1", SQLHelper.CON_STR);
		}
		else if (Backup2.ToString().Length > 0 && DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + Backup2.ToString()), DateTime.Now) >= 0)
		{
			CurrentBackup = 2;
			TimerDBBackup.Enabled = true;
			TimerDBBackup.Start();
			global::Utility.Utility.BuildEventLog("CandelaAutoDBBackup", "Ready for Backup for case 2", SQLHelper.CON_STR);
		}
		else if (Backup3.ToString().Length > 0 && DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + Backup3.ToString()), DateTime.Now) >= 0)
		{
			CurrentBackup = 3;
			TimerDBBackup.Enabled = true;
			TimerDBBackup.Start();
			global::Utility.Utility.BuildEventLog("CandelaAutoDBBackup", "Ready for Backup for case 3", SQLHelper.CON_STR);
		}
		else
		{
			CurrentBackup = 4;
			TimerDBBackup.Enabled = true;
			TimerDBBackup.Start();
			global::Utility.Utility.BuildEventLog("CandelaAutoDBBackup", "Ready for Backup for case 4", SQLHelper.CON_STR);
		}
	}

	public bool BackupDatabase()
	{
		string text = BackupPath + "\\CandelaAutoBackup" + Conversions.ToString(DateTime.Now.Year) + "-" + Conversions.ToString(DateTime.Now.Month) + "-" + Conversions.ToString(DateTime.Now.Day) + "-" + Conversions.ToString(DateTime.Now.Hour) + "-" + Conversions.ToString(DateTime.Now.Minute) + "-" + DateTime.Now.Second;
		string empty = string.Empty;
		bool result = default(bool);
		try
		{
			if (!Directory.Exists(BackupPath))
			{
				Directory.CreateDirectory(BackupPath);
			}
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "backup database " + sqlConnection.Database.ToString() + " to disk='" + text.ToString() + "'";
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandTimeout = 3000;
			sqlCommand.ExecuteNonQuery();
			sqlConnection.Close();
			global::Utility.Utility.BuildEventLog("CandelaAutoDBBackup", "Backup done successfully at " + DateTime.Now.ToString(), SQLHelper.CON_STR);
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			global::Utility.Utility.BuildEventLog("CandelaAutoDBBackup", "Error occured while taking backup: " + ex2.Message, SQLHelper.CON_STR);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool DBBackup()
	{
		bool result;
		try
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			DataTable dataTable = new DataTable("Config");
			string empty = string.Empty;
			sqlDataAdapter = new SqlDataAdapter("select * from tblRCMSConfiguration", SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				BackupAllowed = true;
			}
			Backup1 = GetFilterDataFromDataTable(dataTable, "config_name='BackupTime1'").ToTable().Rows[0]["config_value"].ToString();
			Backup2 = GetFilterDataFromDataTable(dataTable, "config_name='BackupTime2'").ToTable().Rows[0]["config_value"].ToString();
			Backup3 = GetFilterDataFromDataTable(dataTable, "config_name='BackupTime3'").ToTable().Rows[0]["config_value"].ToString();
			BackupPath = GetFilterDataFromDataTable(dataTable, "config_name='default_backup_location'").ToTable().Rows[0]["config_value"].ToString();
			if (BackupPath.Trim().ToString().Length <= 0)
			{
				BackupPath = "d:\\";
			}
			if (BackupAllowed)
			{
				TimerDBBackup.Enabled = true;
				TimerDBBackup.Interval = 5000;
				TimerDBBackup.Start();
			}
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			global::Utility.Utility.BuildEventLog("CandelaAutoDBBackup", "Error occured in configuration base settings: " + ex2.Message, SQLHelper.CON_STR);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool FetchRedCardSyncTime()
	{
		bool result = default(bool);
		try
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			DataTable dataTable = new DataTable("Config");
			global::Utility.Utility.BuildEventLog("EventLogRedCard", "Red Card information reading started: ", SQLHelper.CON_STR);
			string empty = string.Empty;
			sqlDataAdapter = new SqlDataAdapter("select * from tblRCMSConfiguration", SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			RedCardSyncTime = GetFilterDataFromDataTable(dataTable, "config_name='RedCardSwipeInfoSyncTime'").ToTable().Rows[0]["config_value"].ToString();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(RedCardSyncTime, "", TextCompare: false) != 0)
			{
				StartRedCardDataSync = true;
				if (StartRedCardDataSync)
				{
					EventLogRedCard.Source = "RedCardSync";
					EventLogRedCard.Log = "RedCardSync";
					tmrRedCardDataSync.Enabled = true;
					tmrRedCardDataSync.Interval = 5000;
					tmrRedCardDataSync.Start();
				}
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			global::Utility.Utility.BuildEventLog("EventLogRedCard", "Error occured while FetchRedCardSyncTime", SQLHelper.CON_STR);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void TriggerRedCardDataSync()
	{
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			DataTable dataTable = new DataTable("Shops");
			DataTable dataTable2 = new DataTable("Sales");
			string empty = string.Empty;
			string text = string.Empty;
			string empty2 = string.Empty;
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			empty2 = ReadCompanyName(sqlTransaction);
			string empty3 = string.Empty;
			empty = "SELECT SHOP_ID,SHOP_NAME FROM TBLDEFSHOPS WHERE CLOSING_DATE IS NULL ";
			sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			foreach (DataRow row in dataTable.Rows)
			{
				long num = ReadMaxSaleId(sqlTransaction, Conversions.ToInteger(row["SHOP_ID"]));
				if (num > 0)
				{
					text = " and  dbo.tblSales.sale_Id > " + Conversions.ToString(num) + "";
				}
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO [tblRedCardSwipeInfo] ([CompanyName],[ShopId],[SaleId],[ShopName],[CardNumber],[SwipeTimeStamp],[CreationDate])  SELECT  '" + empty2, "' AS CompanyName, tblSales.shop_id, "), " tblSales.sale_id, tblDefShops.shop_name, tblMemberInfo.alternate_card_no, tblSales.sale_date, GETDATE() AS CreationDate "), " FROM  tblSales INNER JOIN "), " tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id INNER JOIN "), " tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN "), " tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id "), " WHERE(tblSales.member_id Is Not NULL) And tblDefMemberTypes.IsRedCardType = 1  "), " and dbo.tblSales.Shop_id="), row["SHOP_ID"]), ""), " and sale_id not in (select SaleId from TblRedCardSwipeInfo where shopid="), row["SHOP_ID"]), ")"));
				empty += text;
				SqlTransaction trans = sqlTransaction;
				string commandText = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			global::Utility.Utility.BuildEventLog("EventLogRedCard", "Error occured in Red Card Data Sync: " + ex2.Message, SQLHelper.CON_STR);
			ProjectData.ClearProjectError();
		}
	}

	public string TableToFormattedString(DataTable tbl)
	{
		checked
		{
			try
			{
				string empty = string.Empty;
				empty = "SwipeInformation=";
				foreach (DataRow row in tbl.Rows)
				{
					foreach (DataColumn column in tbl.Columns)
					{
						switch (column.ColumnName.ToString())
						{
						case "CardNumber":
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(empty, row["CardNumber"]), "***"));
							break;
						case "SwipeTimeStamp":
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(empty, row["SwipeTimeStamp"]), "***"));
							break;
						case "ShopName":
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(empty, row["ShopName"]), "***"));
							break;
						case "CompanyName":
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(empty, row["CompanyName"]), "***"));
							break;
						}
					}
					empty = Strings.Left(empty, empty.Length - 3);
					empty += "###";
				}
				return Strings.Left(empty, empty.Length - 3);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				global::Utility.Utility.BuildEventLog("EventLogRedCard", "Error occured while formating table data" + ex2.Message, SQLHelper.CON_STR);
				throw ex2;
			}
		}
	}

	private int ReadMaxSaleId(SqlTransaction trans, int shopId)
	{
		int result = default(int);
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			DALReports dALReports = new DALReports();
			stringBuilder.AppendLine("SELECT isnull(MAX(SaleId),0) as SaleMax FROM tblRedCardSwipeInfo WHERE SHOP_ID=" + Conversions.ToString(shopId) + "");
			DataRow dataRow = dALReports.ReturnDataRow(stringBuilder.ToString(), trans);
			result = Conversions.ToInteger(dataRow["SaleMax"]);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			EventLogRedCard.WriteEntry("Error occured in Red Card Data Sync: " + ex2.Message, EventLogEntryType.Error);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private string ReadCompanyName(SqlTransaction trans)
	{
		string result = default(string);
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			DALReports dALReports = new DALReports();
			stringBuilder.AppendLine("SELECT ISNULL(config_value, '') AS CompanyName  FROM  tblRCMSConfiguration WHERE (config_name = 'Invoice_Company_Name')");
			DataRow dataRow = dALReports.ReturnDataRow(stringBuilder.ToString(), trans);
			result = Conversions.ToString(dataRow["CompanyName"]);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			EventLogRedCard.WriteEntry("Error occured in Red Card Data Sync: " + ex2.Message, EventLogEntryType.Error);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public DataView GetFilterDataFromDataTable(DataTable objDataTable, string RecordFilterCriteria, string Sort = "")
	{
		try
		{
			return new DataView(objDataTable, RecordFilterCriteria, Sort, DataViewRowState.CurrentRows);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsPublisher(string ServerName = ".")
	{
		bool result = default(bool);
		try
		{
			if (StrDBServerName.Split('\\')[0].Equals(global::Utility.Utility.GetSystemConfigurationValue("PublisherName", SQLHelper.CON_STR), StringComparison.CurrentCultureIgnoreCase))
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, "Error");
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool IsReplicationDone()
	{
		bool result = default(bool);
		try
		{
			if (dtReplication.Rows.Count > 0)
			{
				result = Conversions.ToBoolean(dtReplication.Rows[0]["replication status"]);
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, "Error");
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
		return result;
	}

	private void SaveLog(string LogText, EventLogEntryType Type = EventLogEntryType.Information)
	{
		try
		{
			global::Utility.Utility.BuildEventLog("CandelaProcessingByHO", LogText, SQLHelper.CON_STR);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private bool PrepareData()
	{
		bool result;
		try
		{
			result = false;
			Application.DoEvents();
			SaveLog("Checking Session");
			Application.DoEvents();
			Application.DoEvents();
			SaveLog("Checking table availability");
			Application.DoEvents();
			object obj = "select count(*) from sys.dm_tran_locks tr inner join sys.objects ob on tr.resource_associated_entity_id = ob.object_id   where resource_database_id = db_id() and  resource_type='OBJECT' and ob.name = 'tblDatalogShopwisetemp'";
			short num = Conversions.ToShort(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null));
			if (num > 1)
			{
				SaveLog("Table is already busy");
			}
			else
			{
				if (num == 1)
				{
					Thread.Sleep(10000);
				}
				num = Conversions.ToShort(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null));
				if (num >= 1)
				{
					SaveLog("Table is already busy");
				}
				else
				{
					Application.DoEvents();
					Application.DoEvents();
					SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
					sqlConnection.Open();
					SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
					try
					{
						Application.DoEvents();
						SaveLog("Preparing for Data Log");
						Application.DoEvents();
						int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, "select Max(pk_id) from tbldatalogtemp", null));
						int num3 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, "select Max(pk_id) from tbldatalogshopwisetemp", null));
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						SaveLog("Inserting Master Data");
						Application.DoEvents();
						obj = " insert into tbldatalog (time_stamp,sql_type,table_name,sql_statement,shop_ids,user_id,satus,shop_id,temp_id, Source) select time_stamp,sql_type,table_name,sql_statement,shop_ids,user_id,satus,shop_id,pk_id, Source from tbldatalogtemp where(pk_id <= " + Conversions.ToString(num2) + ") Order by tbldatalogtemp.pk_Id";
						string commandText = Conversions.ToString(obj);
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						SaveLog("Inserting Detail Data");
						Application.DoEvents();
						obj = "insert into tbldatalogshopwise (dataid,shopid,sentstatus,file_no) select dl.pk_id,td.shopid,td.sentstatus,td.file_no from tbldatalogshopwisetemp td inner join tbldatalog dl on td.dataid = dl.temp_id where td.pk_id <=" + Conversions.ToString(num3);
						string commandText2 = Conversions.ToString(obj);
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						string left = "0";
						try
						{
							left = global::Utility.Utility.GetSystemConfigurationValue("SyncDataToFranchise", SQLHelper.CON_STR);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							SaveLog("Getting config value for franchise server is failed");
							ProjectData.ClearProjectError();
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
						{
							string text = " insert into tblDatalogForOtherServer (time_stamp,sql_type,table_name,sql_statement,shop_ids,user_id,satus,shop_id, Source) select time_stamp,sql_type,table_name,sql_statement,shop_ids,user_id,satus,shop_id, 'From Main Server' from tbldatalogtemp where(pk_id <= " + Conversions.ToString(num2) + ") AND Table_name in (select TableName from tblSyncTables)  and pk_id not in (select pk_id from tbldatalogtemp where table_name = 'tblproductitem' and sql_type = 'update' and sql_statement like '% avg_cost_price %') Order by tbldatalogtemp.pk_Id";
							try
							{
								Application.DoEvents();
								Application.DoEvents();
								RecrodAffected = 0L;
								SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								SaveLog("Inserting datalog for franchise server is failed " + text);
								ProjectData.ClearProjectError();
							}
						}
						SaveLog("Deleting temp data");
						Application.DoEvents();
						obj = "delete from tbldatalogtemp where pk_id <=" + Conversions.ToString(num2);
						string commandText3 = Conversions.ToString(obj);
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
						obj = "delete from tbldatalogshopwisetemp where pk_id <=" + Conversions.ToString(num3);
						string commandText4 = Conversions.ToString(obj);
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
						Application.DoEvents();
						Application.DoEvents();
						sqlTransaction.Commit();
						result = true;
						SaveLog("Data prepared Successfully");
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						sqlTransaction.Rollback();
						throw ex6;
					}
					finally
					{
						sqlConnection.Close();
					}
				}
			}
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			throw ex8;
		}
		finally
		{
		}
		return result;
	}

	private bool ExecuteData()
	{
		bool result = false;
		int intShopId = default(int);
		try
		{
			string strSql = "select shop_id,shop_code,shop_name from tbldefshops where IsReplecatedShop=1 order by shop_name asc";
			DataTable dataTable = new DataTable();
			dataTable = new DALReports().GetDataTable(strSql);
			SaveLog("Executing Data at HO");
			foreach (DataRow row in dataTable.Rows)
			{
				intShopId = Conversions.ToInteger(row["shop_id"].ToString());
				try
				{
					strSql = "exec spCheckObjectIsInUse 'sp_DSync_ProcessReceivedLogHO' ";
					DataTable dataTable2 = new DALReports().GetDataTable(strSql);
					if (dataTable2 == null || dataTable2.Rows.Count <= 0)
					{
						goto end_IL_0061;
					}
					SaveLog("Auto Exe is running on some other instance");
					result = false;
					goto end_IL_0002;
					end_IL_0061:;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					SaveLog("Exception on busy spCheckObjectIsInUse");
					ProjectData.ClearProjectError();
				}
				strSql = "";
				strSql = "exec [sp_DSync_ProcessReceivedLogHO] '" + row["shop_id"].ToString() + "' ";
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null);
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					UpdateShopSyncSatatus("Blocked", intShopId);
					SaveLog("Data Execution at HO Failed due to following reason: " + ex4.Message);
					ProjectData.ClearProjectError();
					continue;
				}
				finally
				{
				}
				SaveLog("Data For Shop:" + row["shop_code"].ToString() + "' executed successfully");
			}
			string text = "0";
			strSql = "";
			text = global::Utility.Utility.GetSystemConfigurationValue("IsFranchiseServer", SQLHelper.CON_STR);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "1", TextCompare: false) == 0)
			{
				try
				{
					strSql = "exec [sp_DSync_ProcessReceivedLogFranchise]  ";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null);
					SaveLog("Data Execution at Franchise Server succeeded");
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					SaveLog("Data Execution at Franchise Server is Failed due to following reason: " + ex6.Message);
					ProjectData.ClearProjectError();
				}
			}
			result = true;
			SaveLog("Data Execution at HO succeeded");
			end_IL_0002:;
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			UpdateShopSyncSatatus("Blocked", intShopId);
			SaveLog("Data Execution at HO Failed due to following reason: " + ex8.Message);
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
		return result;
	}

	private void UpdateShopSyncSatatus(string Status, int intShopId)
	{
		string empty = string.Empty;
		try
		{
			empty = "update tblShopConfiguration set config_value = '" + Status + "' Where Shop_ID =  " + Conversions.ToString(intShopId) + " and Config_Name = 'SSB_Status'";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
			empty = "update tblShopConfiguration set config_value = '" + Conversions.ToString(DateAndTime.Now.Date) + "'  Where Shop_ID = " + Conversions.ToString(intShopId) + " and Config_Name = 'LastSyncDateTime'";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FranchiseProcessing()
	{
		checked
		{
			try
			{
				string text = "";
				string text2 = "0";
				text = global::Utility.Utility.GetSystemConfigurationValue("FranchiseLinkedServer", SQLHelper.CON_STR);
				if (text.Trim().Length <= 0)
				{
					return;
				}
				string text3 = "";
				text3 = "Select isnull(max(pk_id),0) as pk_id from tblDatalogForOtherServer";
				DataRow dataRow = new DALReports().ReturnDataRow(text3);
				double num = 0.0;
				if (dataRow != null)
				{
					num = Conversions.ToDouble(dataRow[0].ToString());
				}
				text3 = "";
				text3 = "Insert into " + text + ".dbo.tblDataLogReceivedForFranchise (table_name,time_stamp,sql_type,sql_statement,shop_ids,user_id,shop_id) ";
				text3 = text3 + "Select table_name, time_stamp,sql_type,sql_statement,shop_ids,user_id,shop_id from tblDatalogForOtherServer where pk_id <= " + Conversions.ToString(num) + " and table_name <> 'tblmemberinfo' order by pk_id";
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text3, null);
				text3 = "";
				text3 = "Insert into " + text + ".dbo.tblDatalogTemp (table_name,time_stamp,sql_type,sql_statement,shop_ids,user_id,shop_id,source) ";
				text3 = text3 + "Select table_name, time_stamp,sql_type,sql_statement,shop_ids,user_id,shop_id,source from tblDatalogForOtherServer where pk_id <= " + Conversions.ToString(num) + " and table_name <> 'tblmemberinfo' order by pk_id";
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text3, null);
				text3 = "";
				text3 = "Select * from tblDatalogForOtherServer where table_name = 'tblMemberInfo' ";
				DataTable dataTable = new DALReports().GetDataTable(text3);
				string text4 = "";
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					int num2 = dataTable.Rows.Count - 1;
					for (int i = 0; i <= num2; i++)
					{
						try
						{
							text4 = dataTable.Rows[i]["Sql_Statement"].ToString();
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text4, null);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "0", TextCompare: false) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + ",", dataTable.Rows[i]["pk_id"])) : Conversions.ToString(dataTable.Rows[i]["pk_id"]));
							SaveLog("Error while inserting customer data for franchise server, Error detail: " + ex2.Message, EventLogEntryType.Error);
							ProjectData.ClearProjectError();
						}
					}
				}
				text3 = "";
				text3 = "Delete from tblDatalogForOtherServer where pk_id <= " + Conversions.ToString(num) + " and pk_id not in (" + text2 + ")";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text3, null);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				SaveLog("Error while inserting data for franchise server, Error detail: " + ex4.Message, EventLogEntryType.Error);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void HOLocalProcessingTimer_Tick(object sender, EventArgs e)
	{
		try
		{
			HOLocalProcessingTimer.Enabled = false;
			if (!BGWExecuteAtHO.IsBusy)
			{
				BGWExecuteAtHO.RunWorkerAsync("HOLocalProcessing");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BGWExecuteAtHO_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			try
			{
				if (PrepareData())
				{
					strExecAtHO = "Succeeded";
					SaveLog("Prepare data at Head Office completed, status: " + strExecAtHO);
				}
				else
				{
					strExecAtHO = "Fail";
					SaveLog("Prepare data at Head Office completed, status: " + strExecAtHO);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				SaveLog("Prepare data at Head Office completed, status: Fail. " + ex2.Message);
				ProjectData.ClearProjectError();
			}
			if (ExecuteData())
			{
				strExecAtHO = "Succeeded";
				SaveLog("Execute data at Head Office completed, status: " + strExecAtHO);
			}
			else
			{
				strExecAtHO = "Fail";
				SaveLog("Execute data at Head Office completed, status: " + strExecAtHO);
			}
			string commandText = "exec usp_Dsync_DeleteLogs '" + Strings.Format(DateTime.Today.AddMonths(-1), "yyyy-MM-dd") + " 23:59:59.999', 0, 0, 'HO'";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			SaveLog("Error while executing data at HO, Error detail: " + ex4.Message, EventLogEntryType.Error);
			MessageBox.Show(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BGWforDbBackup_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			string empty = string.Empty;
			switch (CurrentBackup)
			{
			case 1:
				if (DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + Backup1.ToString()), DateTime.Now) <= 0)
				{
					TimerDBBackup.Enabled = false;
					BackupDatabase();
				}
				break;
			case 2:
				if (DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + Backup2.ToString()), DateTime.Now) <= 0)
				{
					TimerDBBackup.Enabled = false;
					BackupDatabase();
				}
				break;
			case 3:
				if (DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + Backup3.ToString()), DateTime.Now) <= 0)
				{
					TimerDBBackup.Enabled = false;
					BackupDatabase();
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			global::Utility.Utility.BuildEventLog("CandelaAutoDBBackup", "Error occured while taking backup: " + ex2.Message, SQLHelper.CON_STR);
			ProjectData.ClearProjectError();
		}
	}

	private void TimerDBBackup_Tick(object sender, EventArgs e)
	{
		try
		{
			TimerDBBackup.Enabled = false;
			if (!BGWforDbBackup.IsBusy)
			{
				BGWforDbBackup.RunWorkerAsync("BackDataBase");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			global::Utility.Utility.BuildEventLog("CandelaAutoDBBackup", "Error occured on TimerDBBackup_Tick due to following reason: " + ex2.Message, SQLHelper.CON_STR);
			ProjectData.ClearProjectError();
		}
	}

	private void BGWforDbBackup_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			if (Backup1.ToString().Length > 0 && DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + Backup1.ToString()), DateTime.Now) >= 0)
			{
				CurrentBackup = 1;
				TimerDBBackup.Enabled = true;
				TimerDBBackup.Start();
			}
			else if (Backup2.ToString().Length > 0 && DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + Backup2.ToString()), DateTime.Now) >= 0)
			{
				CurrentBackup = 2;
				TimerDBBackup.Enabled = true;
				TimerDBBackup.Start();
			}
			else if (Backup3.ToString().Length > 0 && DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + Backup3.ToString()), DateTime.Now) >= 0)
			{
				CurrentBackup = 3;
				TimerDBBackup.Enabled = true;
				TimerDBBackup.Start();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FillConnInfo()
	{
		try
		{
			ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
			exeConfigurationFileMap.ExeConfigFilename = "Candela.exe.config";
			Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
			SQLHelper.CON_STR = configuration.ConnectionStrings.ConnectionStrings["CON_STR"].ConnectionString.ToString();
			string cON_STR = SQLHelper.CON_STR;
			if (!cON_STR.Contains("Data Source"))
			{
				cON_STR = Decrypt(cON_STR, "f");
				SQLHelper.CON_STR = cON_STR;
			}
			AppSettingsSection appSettingsSection = (AppSettingsSection)configuration.GetSection("appSettings");
			StrDBServerName = appSettingsSection.Settings["StrDBServerName"].Value.ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void BGWExecuteAtHO_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			try
			{
				string text = "0";
				text = global::Utility.Utility.GetSystemConfigurationValue("SyncDataToFranchise", SQLHelper.CON_STR);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "1", TextCompare: false) == 0)
				{
					FranchiseProcessing();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			HOLocalProcessingTimer.Enabled = true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			SaveLog("Execute at HO completed.", EventLogEntryType.Error);
			ProjectData.ClearProjectError();
		}
		finally
		{
			SaveLog("Backgroud worker done");
		}
	}

	private void CloseToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = MessageBox.Show("Do you want to close Candela Auto Exe?", "Close", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
			if (dialogResult == DialogResult.OK)
			{
				NotifyIcon1.Visible = false;
				blnCloseForm = true;
				Application.ExitThread();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void tmrRedCardDataSync_Tick(object sender, EventArgs e)
	{
		try
		{
			if (!BackGrWorkerRedCard.IsBusy)
			{
				BackGrWorkerRedCard.RunWorkerAsync("RedCard");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			global::Utility.Utility.BuildEventLog("EventLogRedCard", "Error occured on tmrRedCardDataSync_Tick due to following reason: " + ex2.Message, SQLHelper.CON_STR);
			ProjectData.ClearProjectError();
		}
	}

	private void BackGrWorkerRedCard_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			if (DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateTime.Now.Date) + " " + RedCardSyncTime.ToString()), DateTime.Now) <= 0)
			{
				tmrRedCardDataSync.Enabled = false;
				global::Utility.Utility.BuildEventLog("EventLogRedCard", "Starting reading card swiping information", SQLHelper.CON_STR);
				TriggerRedCardDataSync();
				global::Utility.Utility.BuildEventLog("EventLogRedCard", "Card swipe information read succeeded", SQLHelper.CON_STR);
				if (CheckInternetConnectivity())
				{
					global::Utility.Utility.BuildEventLog("EventLogRedCard", "Starting writing card swiping information", SQLHelper.CON_STR);
					WriteRedCardInfoOnLine();
					global::Utility.Utility.BuildEventLog("EventLogRedCard", "Card swipe information write succeeded", SQLHelper.CON_STR);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			global::Utility.Utility.BuildEventLog("EventLogRedCard", "Error occured while Updating Red card swipe info in online databse" + ex2.Message, SQLHelper.CON_STR);
			ProjectData.ClearProjectError();
		}
	}

	private void WriteRedCardInfoOnLine()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			sqlTransaction = sqlConnection.BeginTransaction();
			string empty = string.Empty;
			RedCardSwipeLst redCardSwipeLst = new RedCardSwipeLst();
			global::Utility.Utility.BuildEventLog("EventLogRedCard", "writing Red Card data", SQLHelper.CON_STR);
			DataTable dataTable = ReadRedCardSwipInfoTable(sqlTransaction);
			if (!((dataTable == null) | (dataTable.Rows.Count == 0)))
			{
				empty = TableToFormattedString(dataTable);
				if (UploadData(empty))
				{
					if (UpdateRedCardSwipInfoTable(sqlTransaction))
					{
						sqlTransaction.Commit();
					}
					else
					{
						sqlTransaction.Rollback();
					}
				}
				global::Utility.Utility.BuildEventLog("EventLogRedCard", "Red Card information write process completed successfully", SQLHelper.CON_STR);
			}
			else
			{
				sqlTransaction.Rollback();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		finally
		{
			tmrRedCardDataSync.Enabled = true;
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}

	private void HOExeResetTimer_Tick(object sender, EventArgs e)
	{
		if (!(!BGWExecuteAtHO.IsBusy & !HOLocalProcessingTimer.Enabled))
		{
			return;
		}
		checked
		{
			Counter++;
			Icon = IconFile;
			NotifyIcon1.Icon = Icon;
			NotifyIcon1.Visible = true;
			NotifyIcon1.ShowBalloonTip(10000, "Candela Auto Exe!", "Candela Auto exe has stopped working for some unknown reason, Please Restart it.", ToolTipIcon.Error);
			if (Counter != 3)
			{
				return;
			}
			Counter = 0;
			if (!string.Equals(StrDBServerName.Split('\\')[0], Environment.MachineName, StringComparison.InvariantCultureIgnoreCase))
			{
				return;
			}
			Process[] processesByName = Process.GetProcessesByName("CandelaAuto");
			if (processesByName.Length == 0)
			{
				if (File.Exists(FileName))
				{
					Process.Start(FileName);
				}
			}
			else if (processesByName.Length == 1)
			{
				Process.GetProcessesByName("CandelaAuto")[0].Kill();
				Thread.Sleep(2000);
				if (File.Exists(FileName))
				{
					Process.Start(FileName);
				}
			}
		}
	}

	private void NotifyIcon1_BalloonTipClicked(object sender, EventArgs e)
	{
		DialogResult dialogResult = DialogResult.Yes;
		dialogResult = MessageBox.Show("Candela Auto exe has stopped working for some unknown reason. Click YES to restart it.", "Candela", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
		if (dialogResult != DialogResult.Yes)
		{
			return;
		}
		Process[] processesByName = Process.GetProcessesByName("CandelaAuto");
		if (processesByName.Length == 1)
		{
			Process.GetProcessesByName("CandelaAuto")[0].Kill();
			Thread.Sleep(2000);
			if (File.Exists(FileName))
			{
				Process.Start(FileName);
			}
		}
		if (processesByName.Length == 0 && File.Exists(FileName))
		{
			Process.Start(FileName);
		}
		Counter = 0;
	}

	private bool UploadData(string PostLog)
	{
		string text = "LumenSoft";
		string text2 = "RedCard";
		bool result;
		try
		{
			WebRequest webRequest = WebRequest.Create("http://www.chalo.pk/api/redCard.php");
			string s = PostLog + "&UserName=" + text + "&Password=" + text2 + "&Type=writeSwipeInformation";
			webRequest.Method = "POST";
			ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
			byte[] bytes = aSCIIEncoding.GetBytes(s);
			webRequest.ContentType = "application/x-www-form-urlencoded";
			webRequest.ContentLength = bytes.Length;
			ServicePointManager.Expect100Continue = false;
			Stream requestStream = webRequest.GetRequestStream();
			requestStream.Write(bytes, 0, bytes.Length);
			requestStream.Close();
			WebResponse response = webRequest.GetResponse();
			Console.WriteLine(((HttpWebResponse)response).StatusDescription);
			requestStream = response.GetResponseStream();
			StreamReader streamReader = new StreamReader(requestStream);
			string text3 = streamReader.ReadToEnd();
			result = (text3.Contains("Success") ? true : false);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			global::Utility.Utility.BuildEventLog("EventLogRedCard", "Error occured while uploading data on server, error is:" + ex2.Message, SQLHelper.CON_STR);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private List<RedCardSwipInfo> ReadRedCardSwipeInfoJson(SqlTransaction trans)
	{
		try
		{
			List<RedCardSwipInfo> list = new List<RedCardSwipInfo>();
			DataTable dataTable = new DataTable();
			string empty = string.Empty;
			empty = "SELECT [CompanyName],[ShopName],[CardNumber],[SwipeTimeStamp]  FROM [tblRedCardSwipeInfo] WHERE [Status]='' OR [Status] is Null Or [Status]=0";
			dataTable = new DALReports().GetDataTable(empty, trans);
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					RedCardSwipInfo redCardSwipInfo = new RedCardSwipInfo();
					redCardSwipInfo.CardNo = row["CardNumber"].ToString();
					redCardSwipInfo.CompanyName = row["CompanyName"].ToString();
					redCardSwipInfo.BranchName = row["ShopName"].ToString();
					redCardSwipInfo.SwipeTime = Conversions.ToDate(row["SwipeTimeStamp"].ToString());
					list.Add(redCardSwipInfo);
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

	private DataTable ReadRedCardSwipInfoTable(SqlTransaction trans)
	{
		try
		{
			EventLogRedCard.WriteEntry("read red card data from temp. table");
			DataTable dataTable = new DataTable();
			string empty = string.Empty;
			empty = "SELECT [CardNumber],[SwipeTimeStamp],[CompanyName],[ShopName] FROM [tblRedCardSwipeInfo] WHERE [Status]='' OR [Status] is Null Or [Status]=0";
			return new DALReports().GetDataTable(empty, trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			EventLogRedCard.WriteEntry("Error occured while reading Red Card data," + ex2.Message);
			throw ex2;
		}
	}

	private bool UpdateRedCardSwipInfoTable(SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			empty = "Update [tblRedCardSwipeInfo] Set [Status]=1 WHERE [Status]='' OR [Status] is Null Or [Status]=0";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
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

	public static string JsonSerialize<T>(T cls)
	{
		try
		{
			string result = default(string);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool CheckInternetConnectivity()
	{
		bool result = default(bool);
		try
		{
			Application.DoEvents();
			object obj = new WebClient();
			try
			{
				object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "OpenRead", new object[1] { "http://www.google.com" }, null, null, null));
				try
				{
					Application.DoEvents();
					result = true;
					return result;
				}
				finally
				{
					if (objectValue != null)
					{
						((IDisposable)objectValue).Dispose();
					}
				}
			}
			finally
			{
				if (obj != null)
				{
					((IDisposable)obj).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			global::Utility.Utility.BuildEventLog("EventLogRedCard", "Internet connectivity problem: " + ex2.Message, SQLHelper.CON_STR);
			ProjectData.ClearProjectError();
		}
		return result;
	}
}
