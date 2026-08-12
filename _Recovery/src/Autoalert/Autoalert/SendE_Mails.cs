using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using DAL;
using EncryptionClassLibrary.Encryption;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Autoalert;

[DesignerGenerated]
public class SendE_Mails : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("EventLog1")]
	private EventLog _EventLog1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("NotifyIcon1")]
	private NotifyIcon _NotifyIcon1;

	[AccessedThroughProperty("ContextMenuStrip1")]
	private ContextMenuStrip _ContextMenuStrip1;

	[AccessedThroughProperty("ShowReportEngineToolStripMenuItem")]
	private ToolStripMenuItem _ShowReportEngineToolStripMenuItem;

	[AccessedThroughProperty("ExitToolStripMenuItem")]
	private ToolStripMenuItem _ExitToolStripMenuItem;

	[AccessedThroughProperty("timerSendMessages")]
	private System.Windows.Forms.Timer _timerSendMessages;

	[AccessedThroughProperty("TimerGenerateReports")]
	private System.Windows.Forms.Timer _TimerGenerateReports;

	[AccessedThroughProperty("ShowActivityLogToolStripMenuItem")]
	private ToolStripMenuItem _ShowActivityLogToolStripMenuItem;

	private ReportAlertsDal Alrtdal;

	private GenerateReportAlertsDal GenReport;

	private StringBuilder ActivityLog;

	private string StrDBServerName;

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual EventLog EventLog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _EventLog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_EventLog1 = value;
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_Button2 != null)
			{
				_Button2.Click -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += value2;
			}
		}
	}

	internal virtual NotifyIcon NotifyIcon1
	{
		[DebuggerNonUserCode]
		get
		{
			return _NotifyIcon1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = NotifyIcon1_MouseDoubleClick;
			if (_NotifyIcon1 != null)
			{
				_NotifyIcon1.MouseDoubleClick -= value2;
			}
			_NotifyIcon1 = value;
			if (_NotifyIcon1 != null)
			{
				_NotifyIcon1.MouseDoubleClick += value2;
			}
		}
	}

	internal virtual ContextMenuStrip ContextMenuStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ContextMenuStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ContextMenuStrip1 = value;
		}
	}

	internal virtual ToolStripMenuItem ShowReportEngineToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShowReportEngineToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ShowReportEngineToolStripMenuItem_Click;
			if (_ShowReportEngineToolStripMenuItem != null)
			{
				_ShowReportEngineToolStripMenuItem.Click -= value2;
			}
			_ShowReportEngineToolStripMenuItem = value;
			if (_ShowReportEngineToolStripMenuItem != null)
			{
				_ShowReportEngineToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ExitToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ExitToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ExitToolStripMenuItem_Click;
			if (_ExitToolStripMenuItem != null)
			{
				_ExitToolStripMenuItem.Click -= value2;
			}
			_ExitToolStripMenuItem = value;
			if (_ExitToolStripMenuItem != null)
			{
				_ExitToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer timerSendMessages
	{
		[DebuggerNonUserCode]
		get
		{
			return _timerSendMessages;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Timer1_Tick;
			if (_timerSendMessages != null)
			{
				_timerSendMessages.Tick -= value2;
			}
			_timerSendMessages = value;
			if (_timerSendMessages != null)
			{
				_timerSendMessages.Tick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer TimerGenerateReports
	{
		[DebuggerNonUserCode]
		get
		{
			return _TimerGenerateReports;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TimerGenerateReports_Tick;
			if (_TimerGenerateReports != null)
			{
				_TimerGenerateReports.Tick -= value2;
			}
			_TimerGenerateReports = value;
			if (_TimerGenerateReports != null)
			{
				_TimerGenerateReports.Tick += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ShowActivityLogToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShowActivityLogToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ShowActivityLogToolStripMenuItem_Click;
			if (_ShowActivityLogToolStripMenuItem != null)
			{
				_ShowActivityLogToolStripMenuItem.Click -= value2;
			}
			_ShowActivityLogToolStripMenuItem = value;
			if (_ShowActivityLogToolStripMenuItem != null)
			{
				_ShowActivityLogToolStripMenuItem.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Autoalert.SendE_Mails));
		this.Button1 = new System.Windows.Forms.Button();
		this.EventLog1 = new System.Diagnostics.EventLog();
		this.Button2 = new System.Windows.Forms.Button();
		this.NotifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
		this.ContextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.ShowReportEngineToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ShowActivityLogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.timerSendMessages = new System.Windows.Forms.Timer(this.components);
		this.TimerGenerateReports = new System.Windows.Forms.Timer(this.components);
		((System.ComponentModel.ISupportInitialize)this.EventLog1).BeginInit();
		this.ContextMenuStrip1.SuspendLayout();
		this.SuspendLayout();
		this.Button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.Button1;
		System.Drawing.Point location = new System.Drawing.Point(12, 12);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		System.Drawing.Size size = new System.Drawing.Size(240, 36);
		button2.Size = size;
		this.Button1.TabIndex = 0;
		this.Button1.Text = "Send Messages Now";
		this.Button1.UseVisualStyleBackColor = true;
		this.EventLog1.SynchronizingObject = this;
		this.Button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(12, 54);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(240, 36);
		button4.Size = size;
		this.Button2.TabIndex = 1;
		this.Button2.Text = "Generate Messages Now";
		this.Button2.UseVisualStyleBackColor = true;
		this.NotifyIcon1.ContextMenuStrip = this.ContextMenuStrip1;
		this.NotifyIcon1.Icon = (System.Drawing.Icon)resources.GetObject("NotifyIcon1.Icon");
		this.NotifyIcon1.Text = "Candela Report Engine";
		this.NotifyIcon1.Visible = true;
		this.ContextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.ShowReportEngineToolStripMenuItem, this.ShowActivityLogToolStripMenuItem, this.ExitToolStripMenuItem });
		this.ContextMenuStrip1.Name = "ContextMenuStrip1";
		System.Windows.Forms.ContextMenuStrip contextMenuStrip = this.ContextMenuStrip1;
		size = new System.Drawing.Size(181, 70);
		contextMenuStrip.Size = size;
		this.ShowReportEngineToolStripMenuItem.Name = "ShowReportEngineToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem showReportEngineToolStripMenuItem = this.ShowReportEngineToolStripMenuItem;
		size = new System.Drawing.Size(180, 22);
		showReportEngineToolStripMenuItem.Size = size;
		this.ShowReportEngineToolStripMenuItem.Text = "&Show Report Engine";
		this.ShowActivityLogToolStripMenuItem.Name = "ShowActivityLogToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem showActivityLogToolStripMenuItem = this.ShowActivityLogToolStripMenuItem;
		size = new System.Drawing.Size(180, 22);
		showActivityLogToolStripMenuItem.Size = size;
		this.ShowActivityLogToolStripMenuItem.Text = "Show Activity &Log";
		this.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem = this.ExitToolStripMenuItem;
		size = new System.Drawing.Size(180, 22);
		exitToolStripMenuItem.Size = size;
		this.ExitToolStripMenuItem.Text = "E&xit";
		this.timerSendMessages.Enabled = true;
		this.timerSendMessages.Interval = 300000;
		this.TimerGenerateReports.Interval = 180000;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(260, 98);
		this.ClientSize = size;
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.Button2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "SendE_Mails";
		this.Text = "Send EMails";
		((System.ComponentModel.ISupportInitialize)this.EventLog1).EndInit();
		this.ContextMenuStrip1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void SendE_Mails_FormClosing(object sender, FormClosingEventArgs e)
	{
		WindowState = FormWindowState.Minimized;
		Visible = false;
		e.Cancel = true;
	}

	public SendE_Mails()
	{
		base.FormClosing += SendE_Mails_FormClosing;
		base.Load += SendE_Mails_Load;
		__ENCAddToList(this);
		Alrtdal = new ReportAlertsDal();
		GenReport = new GenerateReportAlertsDal();
		ActivityLog = new StringBuilder();
		StrDBServerName = string.Empty;
		InitializeComponent();
		WindowState = FormWindowState.Minimized;
		string cON_STR = SQLHelper.CON_STR;
		if (!cON_STR.Contains("Data Source"))
		{
			cON_STR = global::Utility.Utility.SymmetricEncryption.Decrypt(cON_STR, "f");
			SQLHelper.CON_STR = cON_STR;
		}
	}

	private void SendE_Mails_Load(object sender, EventArgs e)
	{
		Visible = false;
		checked
		{
			try
			{
				WindowState = FormWindowState.Minimized;
				Visible = false;
				if (IsPublisher())
				{
					if (!string.Equals(StrDBServerName.Split('\\')[0], Environment.MachineName, StringComparison.InvariantCultureIgnoreCase))
					{
						Environment.Exit(0);
					}
				}
				else
				{
					Environment.Exit(0);
				}
				if (!EventLog.SourceExists("CandelSendMessagesLog"))
				{
					EventLog.CreateEventSource("CandelSendMessagesLog", "CandelaLog");
				}
				EventLog1.Source = "CandelSendMessagesLog";
				EventLog1.Log = "CandelaLog";
				if (!Alrtdal.IsReportsGenerated())
				{
					TimerGenerateReports.Enabled = true;
				}
				try
				{
					if (!Directory.Exists(Application.StartupPath + "\\temp"))
					{
						Directory.CreateDirectory(Application.StartupPath + "\\temp");
					}
					string[] files = Directory.GetFiles(Application.StartupPath + "\\temp");
					if (files.Length <= 0)
					{
						return;
					}
					DataTable dataTable = new DALReports().GetDataTable("select * from tblAlertMessages");
					if (dataTable.Rows.Count == 0)
					{
						try
						{
							Directory.Delete(Application.StartupPath + "\\temp", recursive: true);
							return;
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
							return;
						}
					}
					dataTable.Constraints.Add(new UniqueConstraint("id", dataTable.Columns[0], isPrimaryKey: true));
					string[] array = files;
					foreach (string text in array)
					{
						try
						{
							string[] array2 = text.Split('\\');
							if (dataTable.Rows.Find(array2[array2.Length - 1].Split('.')[0]) == null)
							{
								File.Delete(Application.StartupPath + "\\temp\\" + array2[array2.Length - 1]);
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							ProjectData.ClearProjectError();
						}
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				ShowBalloonMessage(ex8.Message, ToolTipIcon.Error);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		timerSendMessages.Enabled = false;
		timerSendMessages.Stop();
		Button1.Enabled = false;
		List<string> list = new List<string>();
		try
		{
			if (!Alrtdal.SendLogMessages(list, ""))
			{
				return;
			}
			EventLog1.WriteEntry("Messages sent successfully");
			try
			{
				if (list[0].Length > 0)
				{
					ShowBalloonMessage(list[0], ToolTipIcon.Info);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			GenReport.setStatusOfReports();
			if (list.Count == 2)
			{
				Thread.Sleep(500);
				if (list[1].Length > 0)
				{
					throw new Exception(list[1]);
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			EventLog1.WriteEntry("Server response while sending message: " + ex4.Message);
			ShowBalloonMessage(ex4.Message, ToolTipIcon.Error);
			ProjectData.ClearProjectError();
		}
		finally
		{
			timerSendMessages.Enabled = true;
			timerSendMessages.Start();
			Button1.Enabled = true;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		try
		{
			string message = GenReport.AutoGnerateAlerts(Application.StartupPath + "\\Temp");
			EventLog1.WriteEntry(message);
			ShowBalloonMessage(message, ToolTipIcon.Info);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			EventLog1.WriteEntry("Server response while sending message: " + ex2.Message);
			ShowBalloonMessage(ex2.Message, ToolTipIcon.Error);
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	private void NotifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		Visible = true;
		WindowState = FormWindowState.Normal;
	}

	private void ShowReportEngineToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Visible = true;
		WindowState = FormWindowState.Normal;
		StartPosition = FormStartPosition.Manual;
		Location = new Point
		{
			X = checked(Screen.PrimaryScreen.Bounds.Width - Width),
			Y = 0
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
	{
		ProjectData.EndApp();
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		if (Alrtdal.IsReportAlreadyGenerated())
		{
		}
		timerSendMessages.Enabled = false;
		timerSendMessages.Stop();
		Button1.Enabled = false;
		List<string> list = new List<string>();
		try
		{
			if (!Alrtdal.SendLogMessages(list, ""))
			{
				return;
			}
			EventLog1.WriteEntry("Messages sent successfully");
			try
			{
				if (list[0].Length > 0)
				{
					ShowBalloonMessage(list[0], ToolTipIcon.Info);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if (list.Count == 2 && list[1].Length > 0)
			{
				throw new Exception(list[1]);
			}
			timerSendMessages.Enabled = true;
			timerSendMessages.Start();
			Button1.Enabled = true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			EventLog1.WriteEntry("An error occured while sending message: " + ex4.Message);
			ShowBalloonMessage(ex4.Message, ToolTipIcon.Error);
			ProjectData.ClearProjectError();
		}
	}

	public void ShowBalloonMessage(string message, ToolTipIcon Type)
	{
		NotifyIcon1.BalloonTipIcon = Type;
		NotifyIcon1.BalloonTipText = message;
		NotifyIcon1.BalloonTipTitle = "Lumensoft Technologies";
		NotifyIcon1.ShowBalloonTip(500);
		ActivityLog.Insert(0, "\r\n......\r\n");
		ActivityLog.Insert(0, Conversions.ToString(DateTime.Now) + ": " + message);
	}

	private void TimerGenerateReports_Tick(object sender, EventArgs e)
	{
		try
		{
			if (!Alrtdal.IsReportAlreadyGenerated())
			{
				Text = "Send EMails" + Conversions.ToString(DateTime.Now.Hour) + ":" + Conversions.ToString(DateTime.Now.Minute) + ":" + Conversions.ToString(DateTime.Now.Second);
				if (Alrtdal.IsTimeToGenerateReports())
				{
					TimerGenerateReports.Enabled = false;
					TimerGenerateReports.Stop();
					timerSendMessages.Enabled = false;
					timerSendMessages.Stop();
					Button1.Enabled = false;
					Button2.Enabled = false;
					Button2_Click(this, null);
					Button1_Click(this, null);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ShowBalloonMessage(ex2.Message, ToolTipIcon.Error);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Button2.Enabled = true;
			timerSendMessages.Enabled = true;
			timerSendMessages.Start();
			Button1.Enabled = true;
		}
	}

	private void ShowActivityLogToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			foreach (Form openForm in Application.OpenForms)
			{
				if (Operators.CompareString(openForm.Name, "frmActivity", TextCompare: false) == 0)
				{
					openForm.Close();
					break;
				}
			}
			Form form2 = new Form();
			form2.Name = "frmActivity";
			form2.ShowInTaskbar = false;
			form2.FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Size size = default(Size);
			size.Width = Width;
			size.Height = 600;
			form2.Size = size;
			form2.StartPosition = FormStartPosition.Manual;
			form2.Location = new Point
			{
				X = checked(Screen.PrimaryScreen.Bounds.Width - form2.Size.Width),
				Y = Height
			};
			RichTextBox richTextBox = new RichTextBox();
			richTextBox.Multiline = true;
			richTextBox.Dock = DockStyle.Fill;
			richTextBox.Text = ActivityLog.ToString();
			form2.Controls.Add(richTextBox);
			form2.Text = "Report Engine Activity Log";
			form2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public bool IsPublisher(string ServerName = ".")
	{
		bool result = default(bool);
		try
		{
			ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
			exeConfigurationFileMap.ExeConfigFilename = "Candela.exe.config";
			Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
			AppSettingsSection appSettingsSection = (AppSettingsSection)configuration.GetSection("appSettings");
			StrDBServerName = appSettingsSection.Settings["StrDBServerName"].Value.ToString();
			string cON_STR = SQLHelper.CON_STR;
			cON_STR = configuration.ConnectionStrings.ConnectionStrings["CON_STR"].ConnectionString.ToString();
			if (!cON_STR.Contains("Data Source"))
			{
				cON_STR = Decrypt(cON_STR, "f");
			}
			if (StrDBServerName.Split('\\')[0].Equals(global::Utility.Utility.GetSystemConfigurationValue("PublisherName", cON_STR), StringComparison.CurrentCultureIgnoreCase))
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
}
