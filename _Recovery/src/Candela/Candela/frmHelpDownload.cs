using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmHelpDownload : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnMinimize")]
	private Button _btnMinimize;

	[AccessedThroughProperty("btnCancelDownload")]
	private Button _btnCancelDownload;

	[AccessedThroughProperty("ProgressBar1")]
	private ProgressBar _ProgressBar1;

	[AccessedThroughProperty("ContextMenuStrip1")]
	private ContextMenuStrip _ContextMenuStrip1;

	[AccessedThroughProperty("ExitToolStripMenuItem")]
	private ToolStripMenuItem _ExitToolStripMenuItem;

	[AccessedThroughProperty("NotifyIcon1")]
	private NotifyIcon _NotifyIcon1;

	private WebClient client;

	private WebClient client1;

	private string ReleasePath;

	internal virtual Button btnMinimize
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMinimize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMinimize_Click;
			if (_btnMinimize != null)
			{
				_btnMinimize.Click -= value2;
			}
			_btnMinimize = value;
			if (_btnMinimize != null)
			{
				_btnMinimize.Click += value2;
			}
		}
	}

	internal virtual Button btnCancelDownload
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelDownload;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelDownload_Click;
			if (_btnCancelDownload != null)
			{
				_btnCancelDownload.Click -= value2;
			}
			_btnCancelDownload = value;
			if (_btnCancelDownload != null)
			{
				_btnCancelDownload.Click += value2;
			}
		}
	}

	internal virtual ProgressBar ProgressBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProgressBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProgressBar1 = value;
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
			_ExitToolStripMenuItem = value;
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
			_NotifyIcon1 = value;
		}
	}

	public frmHelpDownload()
	{
		base.FormClosed += frmHelpDownload_FormClosed;
		base.Load += frmHelpDownload_Load;
		__ENCAddToList(this);
		client = new WebClient();
		client1 = new WebClient();
		ReleasePath = string.Empty;
		InitializeComponent();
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
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmHelpDownload));
		this.btnMinimize = new System.Windows.Forms.Button();
		this.btnCancelDownload = new System.Windows.Forms.Button();
		this.ProgressBar1 = new System.Windows.Forms.ProgressBar();
		this.ContextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.ExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.NotifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
		this.ContextMenuStrip1.SuspendLayout();
		this.SuspendLayout();
		this.btnMinimize.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnMinimize;
		System.Drawing.Point location = new System.Drawing.Point(12, 42);
		button.Location = location;
		this.btnMinimize.Name = "btnMinimize";
		System.Windows.Forms.Button button2 = this.btnMinimize;
		System.Drawing.Size size = new System.Drawing.Size(91, 32);
		button2.Size = size;
		this.btnMinimize.TabIndex = 5;
		this.btnMinimize.Text = "Minimize";
		this.btnMinimize.UseVisualStyleBackColor = true;
		this.btnCancelDownload.Font = new System.Drawing.Font("Arial", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnCancelDownload;
		location = new System.Drawing.Point(208, 42);
		button3.Location = location;
		this.btnCancelDownload.Name = "btnCancelDownload";
		System.Windows.Forms.Button button4 = this.btnCancelDownload;
		size = new System.Drawing.Size(124, 32);
		button4.Size = size;
		this.btnCancelDownload.TabIndex = 4;
		this.btnCancelDownload.Text = "Cancel Download";
		this.btnCancelDownload.UseVisualStyleBackColor = true;
		this.ProgressBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.ProgressBar progressBar = this.ProgressBar1;
		location = new System.Drawing.Point(12, 9);
		progressBar.Location = location;
		this.ProgressBar1.Name = "ProgressBar1";
		System.Windows.Forms.ProgressBar progressBar2 = this.ProgressBar1;
		size = new System.Drawing.Size(320, 25);
		progressBar2.Size = size;
		this.ProgressBar1.TabIndex = 3;
		this.ContextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ExitToolStripMenuItem });
		this.ContextMenuStrip1.Name = "ContextMenuStrip1";
		System.Windows.Forms.ContextMenuStrip contextMenuStrip = this.ContextMenuStrip1;
		size = new System.Drawing.Size(93, 26);
		contextMenuStrip.Size = size;
		this.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem = this.ExitToolStripMenuItem;
		size = new System.Drawing.Size(92, 22);
		exitToolStripMenuItem.Size = size;
		this.ExitToolStripMenuItem.Text = "Exit";
		this.NotifyIcon1.ContextMenuStrip = this.ContextMenuStrip1;
		this.NotifyIcon1.Icon = (System.Drawing.Icon)resources.GetObject("NotifyIcon1.Icon");
		this.NotifyIcon1.Text = "Candela Help Downloader";
		this.NotifyIcon1.Visible = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(344, 82);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.btnMinimize);
		this.Controls.Add(this.btnCancelDownload);
		this.Controls.Add(this.ProgressBar1);
		this.MaximizeBox = false;
		size = new System.Drawing.Size(360, 121);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(360, 121);
		this.MinimumSize = size;
		this.Name = "frmHelpDownload";
		this.ShowIcon = false;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Downloading Help";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.ContextMenuStrip1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmHelpDownload_FormClosed(object sender, FormClosedEventArgs e)
	{
		try
		{
			client.CancelAsync();
			client.Dispose();
			Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmHelpDownload_Load(object sender, EventArgs e)
	{
		try
		{
			string uriString = "http://lumensoft.pk/images/stories/release/CandelaHelp.chm";
			string path = Application.StartupPath + "\\Help";
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			client.DownloadProgressChanged += _DownloadProgressChanged;
			client.DownloadFileCompleted += _DownloadFileCompleted;
			Uri address = new Uri(uriString);
			client.DownloadFileAsync(address, Application.StartupPath + "\\Help\\CandelaHelp.chm");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	protected virtual void _DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
	{
		try
		{
			if (IsDisposed)
			{
				frmHelpDownload_FormClosed(null, null);
				return;
			}
			Text = "Downloading Help";
			Graphics graphics = ProgressBar1.CreateGraphics();
			string s = e.ProgressPercentage + "%";
			Font font = new Font("verdana", 8f, FontStyle.Regular);
			Brush black = Brushes.Black;
			PointF point = new PointF((float)((double)ProgressBar1.Width / 2.0 - 10.0), (float)((double)ProgressBar1.Height / 2.0 - 7.0));
			graphics.DrawString(s, font, black, point);
			ProgressBar1.Value = e.ProgressPercentage;
			NotifyIcon1.Text = "Downloading Help " + e.ProgressPercentage + "% completed";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		try
		{
			WindowState = FormWindowState.Minimized;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCancelDownload_Click(object sender, EventArgs e)
	{
		try
		{
			client.CancelAsync();
			Dispose();
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	protected virtual void _DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if ((e.Error != null && !e.Cancelled) ? true : false)
			{
				if (e.Error.InnerException != null)
				{
					if (e.Error.InnerException.ToString().Contains("it is being used by another process"))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpOpen").ToString());
						btnCancelDownload.PerformClick();
					}
					else
					{
						btnCancelDownload.PerformClick();
						ModUtlGlobalFunctions.ShowErrorMessage(e.Error.InnerException.ToString());
					}
				}
				else
				{
					btnCancelDownload.PerformClick();
					ModUtlGlobalFunctions.ShowErrorMessage(e.Error.ToString());
				}
				return;
			}
			Application.DoEvents();
			if (!e.Cancelled)
			{
				string commandText = "UPDATE tblRCMSConfiguration SET config_value ='" + CBOCollectionDAL.GetServerDateTime().Date.ToString("yyyy-MM-dd") + "' WHERE config_name = 'HelpFileDownloadDate'";
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				sqlTransaction.Commit();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSuccessfulHelpDownload"));
			}
			Dispose();
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}
}
