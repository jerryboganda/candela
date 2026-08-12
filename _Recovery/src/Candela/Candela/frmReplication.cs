using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SQLMERGXLib;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmReplication : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("FrameReplication")]
	private GroupBox _FrameReplication;

	[AccessedThroughProperty("lblServer")]
	private Label _lblServer;

	[AccessedThroughProperty("cmdConnect")]
	private Button _cmdConnect;

	[AccessedThroughProperty("txtServerName")]
	private TextBox _txtServerName;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("lblMsg")]
	private Label _lblMsg;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("ProgressBar")]
	private ProgressBar _ProgressBar;

	[AccessedThroughProperty("txtPublicationName")]
	private TextBox _txtPublicationName;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtPublisher")]
	private TextBox _txtPublisher;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtDatabaseName")]
	private TextBox _txtDatabaseName;

	[AccessedThroughProperty("cmdStartReplication")]
	private Button _cmdStartReplication;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("lblStopWatch")]
	private Label _lblStopWatch;

	[AccessedThroughProperty("lblConnect")]
	private Label _lblConnect;

	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	private Server oSQLClient;

	[AccessedThroughProperty("SQLMerge")]
	private SQLMerge _SQLMerge;

	private bool bConnected;

	private bool Reset;

	private bool IsReplactionStarted;

	private const string SQLUSERID = "sa";

	private string SQLPASSWORD;

	private DateTime startTime;

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual GroupBox FrameReplication
	{
		[DebuggerNonUserCode]
		get
		{
			return _FrameReplication;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FrameReplication = value;
		}
	}

	internal virtual Label lblServer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblServer = value;
		}
	}

	internal virtual Button cmdConnect
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmdConnect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmdConnect_Click;
			if (_cmdConnect != null)
			{
				_cmdConnect.Click -= value2;
			}
			_cmdConnect = value;
			if (_cmdConnect != null)
			{
				_cmdConnect.Click += value2;
			}
		}
	}

	internal virtual TextBox txtServerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtServerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtServerName = value;
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual Label lblMsg
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMsg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMsg = value;
		}
	}

	internal virtual Label lblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatus = value;
		}
	}

	internal virtual ProgressBar ProgressBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProgressBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProgressBar = value;
		}
	}

	internal virtual TextBox txtPublicationName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPublicationName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPublicationName = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual TextBox txtPublisher
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPublisher;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPublisher = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual TextBox txtDatabaseName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDatabaseName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDatabaseName = value;
		}
	}

	internal virtual Button cmdStartReplication
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmdStartReplication;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmdStartReplication_Click;
			if (_cmdStartReplication != null)
			{
				_cmdStartReplication.Click -= value2;
			}
			_cmdStartReplication = value;
			if (_cmdStartReplication != null)
			{
				_cmdStartReplication.Click += value2;
			}
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual Label lblStopWatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStopWatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStopWatch = value;
		}
	}

	internal virtual Label lblConnect
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblConnect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblConnect = value;
		}
	}

	internal virtual Timer Timer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Timer1_Tick;
			if (_Timer1 != null)
			{
				_Timer1.Tick -= value2;
			}
			_Timer1 = value;
			if (_Timer1 != null)
			{
				_Timer1.Tick += value2;
			}
		}
	}

	internal virtual Button btnExit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExit_Click;
			if (_btnExit != null)
			{
				_btnExit.Click -= value2;
			}
			_btnExit = value;
			if (_btnExit != null)
			{
				_btnExit.Click += value2;
			}
		}
	}

	private SQLMerge SQLMerge
	{
		[DebuggerNonUserCode]
		get
		{
			return _SQLMerge;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SQLMerge = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReplication()
	{
		base.Load += frmReplication_Load;
		__ENCAddToList(this);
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtPublicationName = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtPublisher = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtDatabaseName = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmdConnect = new System.Windows.Forms.Button();
		this.txtServerName = new System.Windows.Forms.TextBox();
		this.lblServer = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.lblMsg = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.ProgressBar = new System.Windows.Forms.ProgressBar();
		this.FrameReplication = new System.Windows.Forms.GroupBox();
		this.lblStopWatch = new System.Windows.Forms.Label();
		this.lblConnect = new System.Windows.Forms.Label();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.cmdStartReplication = new System.Windows.Forms.Button();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.FrameReplication.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.Controls.Add(this.txtPublicationName);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.txtPublisher);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.txtDatabaseName);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.cmdConnect);
		this.GroupBox1.Controls.Add(this.txtServerName);
		this.GroupBox1.Controls.Add(this.lblServer);
		this.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(1030, 100);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtPublicationName;
		location = new System.Drawing.Point(480, 58);
		textBox.Location = location;
		this.txtPublicationName.Name = "txtPublicationName";
		this.txtPublicationName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtPublicationName;
		size = new System.Drawing.Size(117, 20);
		textBox2.Size = size;
		this.txtPublicationName.TabIndex = 8;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(383, 61);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(90, 13);
		label2.Size = size;
		this.Label5.TabIndex = 7;
		this.Label5.Text = "Publication Name";
		System.Windows.Forms.TextBox textBox3 = this.txtPublisher;
		location = new System.Drawing.Point(480, 22);
		textBox3.Location = location;
		this.txtPublisher.Name = "txtPublisher";
		this.txtPublisher.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtPublisher;
		size = new System.Drawing.Size(117, 20);
		textBox4.Size = size;
		this.txtPublisher.TabIndex = 6;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(383, 25);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(81, 13);
		label4.Size = size;
		this.Label4.TabIndex = 5;
		this.Label4.Text = "Publisher Name";
		System.Windows.Forms.TextBox textBox5 = this.txtDatabaseName;
		location = new System.Drawing.Point(80, 58);
		textBox5.Location = location;
		this.txtDatabaseName.Name = "txtDatabaseName";
		this.txtDatabaseName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtDatabaseName;
		size = new System.Drawing.Size(117, 20);
		textBox6.Size = size;
		this.txtDatabaseName.TabIndex = 4;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(21, 61);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(53, 13);
		label6.Size = size;
		this.Label3.TabIndex = 3;
		this.Label3.Text = "Database";
		System.Windows.Forms.Button button = this.cmdConnect;
		location = new System.Drawing.Point(264, 25);
		button.Location = location;
		this.cmdConnect.Name = "cmdConnect";
		System.Windows.Forms.Button button2 = this.cmdConnect;
		size = new System.Drawing.Size(75, 20);
		button2.Size = size;
		this.cmdConnect.TabIndex = 2;
		this.cmdConnect.Text = "Connect";
		this.cmdConnect.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox7 = this.txtServerName;
		location = new System.Drawing.Point(80, 25);
		textBox7.Location = location;
		this.txtServerName.Name = "txtServerName";
		this.txtServerName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtServerName;
		size = new System.Drawing.Size(184, 20);
		textBox8.Size = size;
		this.txtServerName.TabIndex = 1;
		this.lblServer.AutoSize = true;
		this.lblServer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblServer;
		location = new System.Drawing.Point(19, 29);
		label7.Location = location;
		this.lblServer.Name = "lblServer";
		System.Windows.Forms.Label label8 = this.lblServer;
		size = new System.Drawing.Size(44, 13);
		label8.Size = size;
		this.lblServer.TabIndex = 0;
		this.lblServer.Text = "Server";
		this.GroupBox2.Controls.Add(this.btnExit);
		this.GroupBox2.Controls.Add(this.lblMsg);
		this.GroupBox2.Controls.Add(this.lblStatus);
		this.GroupBox2.Controls.Add(this.ProgressBar);
		this.GroupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(0, 603);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1030, 130);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(966, 67);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.lblMsg.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblMsg;
		location = new System.Drawing.Point(69, 55);
		label9.Location = location;
		this.lblMsg.Name = "lblMsg";
		System.Windows.Forms.Label label10 = this.lblMsg;
		size = new System.Drawing.Size(0, 13);
		label10.Size = size;
		this.lblMsg.TabIndex = 2;
		this.lblStatus.AutoSize = true;
		this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.lblStatus;
		location = new System.Drawing.Point(12, 46);
		label11.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label12 = this.lblStatus;
		size = new System.Drawing.Size(51, 13);
		label12.Size = size;
		this.lblStatus.TabIndex = 1;
		this.lblStatus.Text = "Status :";
		System.Windows.Forms.ProgressBar progressBar = this.ProgressBar;
		location = new System.Drawing.Point(12, 9);
		progressBar.Location = location;
		this.ProgressBar.Name = "ProgressBar";
		System.Windows.Forms.ProgressBar progressBar2 = this.ProgressBar;
		size = new System.Drawing.Size(601, 23);
		progressBar2.Size = size;
		this.ProgressBar.TabIndex = 0;
		this.FrameReplication.Controls.Add(this.lblStopWatch);
		this.FrameReplication.Controls.Add(this.lblConnect);
		this.FrameReplication.Controls.Add(this.PictureBox1);
		this.FrameReplication.Controls.Add(this.cmdStartReplication);
		this.FrameReplication.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.GroupBox frameReplication = this.FrameReplication;
		location = new System.Drawing.Point(0, 100);
		frameReplication.Location = location;
		this.FrameReplication.Name = "FrameReplication";
		System.Windows.Forms.GroupBox frameReplication2 = this.FrameReplication;
		size = new System.Drawing.Size(1030, 503);
		frameReplication2.Size = size;
		this.FrameReplication.TabIndex = 2;
		this.FrameReplication.TabStop = false;
		this.lblStopWatch.AutoSize = true;
		this.lblStopWatch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblStopWatch.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblStopWatch.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label13 = this.lblStopWatch;
		location = new System.Drawing.Point(393, 138);
		label13.Location = location;
		this.lblStopWatch.Name = "lblStopWatch";
		System.Windows.Forms.Label label14 = this.lblStopWatch;
		size = new System.Drawing.Size(113, 31);
		label14.Size = size;
		this.lblStopWatch.TabIndex = 3;
		this.lblStopWatch.Text = "00:00:00";
		this.lblStopWatch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblConnect.AutoSize = true;
		this.lblConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblConnect.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label15 = this.lblConnect;
		location = new System.Drawing.Point(391, 30);
		label15.Location = location;
		this.lblConnect.Name = "lblConnect";
		System.Windows.Forms.Label label16 = this.lblConnect;
		size = new System.Drawing.Size(187, 29);
		label16.Size = size;
		this.lblConnect.TabIndex = 2;
		this.lblConnect.Text = "Not Connected";
		this.PictureBox1.Image = Candela.My.Resources.Resources.synchronize;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(80, 51);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(160, 160);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.PictureBox1.TabIndex = 1;
		this.PictureBox1.TabStop = false;
		this.cmdStartReplication.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.cmdStartReplication;
		location = new System.Drawing.Point(22, 258);
		button5.Location = location;
		this.cmdStartReplication.Name = "cmdStartReplication";
		System.Windows.Forms.Button button6 = this.cmdStartReplication;
		size = new System.Drawing.Size(575, 35);
		button6.Size = size;
		this.cmdStartReplication.TabIndex = 0;
		this.cmdStartReplication.Text = "Start Data Transfer...";
		this.cmdStartReplication.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 733);
		this.ClientSize = size;
		this.Controls.Add(this.FrameReplication);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.MaximizeBox = false;
		this.Name = "frmReplication";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Data Transfer";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.FrameReplication.ResumeLayout(false);
		this.FrameReplication.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.ResumeLayout(false);
	}

	private void cmdConnect_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(cmdConnect.Text, "Connect", TextCompare: false) == 0)
			{
				cmdConnect.Enabled = false;
				SetMsg(ModUtlGlobalFunctions.GetMessageString("gMsgConnectToServer") + " '" + txtServerName.Text + "'");
				string strServerName = txtServerName.Text;
				Cursor = Cursors.WaitCursor;
				bConnected = ConnectToServer(strServerName, "sa", SQLPASSWORD);
				if (bConnected)
				{
					lblConnect.ForeColor = Color.Green;
					lblStopWatch.ForeColor = Color.Green;
					lblConnect.Text = "Connected";
					Timer1.Enabled = true;
					if (Reset)
					{
						Reset = false;
						Timer1.Stop();
					}
					else
					{
						startTime = DateTime.Now;
						Timer1.Start();
					}
					FrameReplication.Enabled = true;
					SetMsg("Done");
				}
				cmdConnect.Text = "Disconnect";
				cmdConnect.Enabled = true;
				Cursor = Cursors.Default;
			}
			else if (Operators.CompareString(cmdConnect.Text, "Disconnect", TextCompare: false) == 0 && bConnected)
			{
				Reset = false;
				Timer1.Stop();
				Timer1.Enabled = false;
				lblConnect.ForeColor = Color.Red;
				lblStopWatch.ForeColor = Color.Red;
				lblConnect.Text = "Not Connected";
				cmdConnect.Enabled = true;
				cmdConnect.Text = "Connect";
				FrameReplication.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, "Error");
			SetMsg(ModUtlGlobalFunctions.GetMessageString("gMsgTransFailed"));
			ProjectData.ClearProjectError();
		}
	}

	private bool ConnectToServer(string strServerName, string strUserName, string strpassword, bool blnWindowsAuth = false)
	{
		try
		{
			string clientConnectionString = GetClientConnectionString();
			SqlConnection sqlConnection = new SqlConnection(clientConnectionString);
			oSQLClient = new Server(new ServerConnection(sqlConnection));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			bool flag = false;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, "Error");
			ProjectData.ClearProjectError();
		}
		return true;
	}

	private string GetClientConnectionString()
	{
		string text = ConfigurationManager.AppSettings["StrUserName"].ToString();
		string text2 = ConfigurationManager.AppSettings["StrPassword"].ToString();
		string text3 = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
		string text4 = ConfigurationManager.AppSettings["strDBName"].ToString();
		if (!text.Contains("sa"))
		{
			text = global::Utility.Utility.SymmetricEncryption.Decrypt(text, "f");
		}
		if (!text2.Contains("lumensoft"))
		{
			text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(text2, "f");
		}
		return "Data Source=" + text3 + ";Initial Catalog=" + text4 + ";Persist Security Info=True;User ID=" + text + ";Password=" + text2 + "";
	}

	private void frmReplication_Load(object sender, EventArgs e)
	{
		txtServerName.Text = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
		txtDatabaseName.Text = ConfigurationManager.AppSettings["StrDBName"].ToString();
		txtPublisher.Text = GetPublisherName();
		txtPublicationName.Text = ModUtlVariables.gObjUserInfo.ShopInfo.ShopName;
		SQLPASSWORD = ConfigurationManager.AppSettings["StrPassword"].ToString();
		if (!SQLPASSWORD.Contains("lumensoft"))
		{
			SQLPASSWORD = global::Utility.Utility.SymmetricEncryption.Decrypt(SQLPASSWORD, "f");
		}
		lblServer.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point);
		lblConnect.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Bold, GraphicsUnit.Point);
		lblStopWatch.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Bold, GraphicsUnit.Point);
		cmdStartReplication.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point);
		lblStatus.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point);
	}

	private string GetPublisherName()
	{
		string result = default(string);
		try
		{
			string commandText = "SELECT config_value From tblRCMSConfiguration WHERE (config_name = 'PublisherName')";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				result = sqlDataReader["config_value"].ToString().Trim();
			}
			sqlDataReader = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void SetMsg(string Msg)
	{
		lblStatus.Refresh();
		lblStatus.Text = "Status : " + Msg;
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		TimeSpan timeSpan = DateTime.Now.Subtract(startTime);
		lblStopWatch.Text = Strings.Format(timeSpan.Hours, "00") + ":" + Strings.Format(timeSpan.Minutes, "00") + ":" + Strings.Format(timeSpan.Seconds, "00") + "." + Strings.Format(timeSpan.Milliseconds, "000");
	}

	private void cmdStartReplication_Click(object sender, EventArgs e)
	{
		try
		{
			if ((Operators.CompareString(Strings.Trim(txtPublisher.Text), "", TextCompare: false) != 0) & (Operators.CompareString(txtPublicationName.Text, "", TextCompare: false) != 0))
			{
				Guid clsid = new Guid("1E6ADC03-1A05-4DF0-B627-3DAE0F6DA188");
				SQLMerge = (SQLMerge)Activator.CreateInstance(Marshal.GetTypeFromCLSID(clsid));
				new ComAwareEventInfo(typeof(_SQLMergeEvents_Event), "Status").AddEventHandler(SQLMerge, new _SQLMergeEvents_StatusEventHandler(SQLMerge_Status));
				ProgressBar.Value = 0;
				ProgressBar.Visible = true;
				SetMsg(ModUtlGlobalFunctions.GetMessageString("gMsgStartMergReplInfo"));
				cmdStartReplication.Enabled = false;
				cmdConnect.Enabled = false;
				SQLMerge.Publisher = Strings.Trim(txtPublisher.Text);
				SQLMerge.PublisherSecurityMode = SECURITY_TYPE.DB_AUTHENTICATION;
				SQLMerge.PublisherDatabase = Strings.Trim(txtDatabaseName.Text);
				SQLMerge.Publication = Strings.Trim(txtPublicationName.Text);
				SQLMerge.PublisherLogin = "sa";
				SQLMerge.PublisherPassword = SQLPASSWORD;
				SQLMerge.LoginTimeout = 0;
				SQLMerge.QueryTimeout = 3600;
				SQLMerge.Subscriber = Strings.Trim(txtServerName.Text);
				SQLMerge.SubscriberSecurityMode = SECURITY_TYPE.DB_AUTHENTICATION;
				SQLMerge.SubscriberDatabase = Strings.Trim(txtDatabaseName.Text);
				SQLMerge.SubscriptionType = SUBSCRIPTION_TYPE.PULL;
				SQLMerge.SubscriberLogin = "sa";
				SQLMerge.SubscriberPassword = SQLPASSWORD;
				Application.DoEvents();
				SQLMerge.Initialize();
				Application.DoEvents();
				SQLMerge.Run();
				Application.DoEvents();
				SQLMerge.Terminate();
				cmdStartReplication.Enabled = true;
				cmdConnect.Enabled = true;
				ProgressBar.Value = 0;
				ProgressBar.Visible = false;
				Interaction.MsgBox(ModUtlGlobalFunctions.GetMessageString("gMsgReplicationCompConfirm"), MsgBoxStyle.Information);
			}
			else if ((Operators.CompareString(txtPublisher.Text, "", TextCompare: false) == 0) & (Operators.CompareString(txtPublicationName.Text, "", TextCompare: false) == 0))
			{
				SetMsg(ModUtlGlobalFunctions.GetMessageString("gMsgPublisherAndPublicationValidation"));
			}
			else if (Operators.CompareString(txtPublisher.Text, "", TextCompare: false) == 0)
			{
				SetMsg(ModUtlGlobalFunctions.GetMessageString("gMsgPublisherNameValidation"));
			}
			else if (Operators.CompareString(txtPublicationName.Text, "", TextCompare: false) == 0)
			{
				SetMsg(ModUtlGlobalFunctions.GetMessageString("gMsgPublicationNameNotFound"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			SetMsg(ex2.Message + " - " + ModUtlGlobalFunctions.GetMessageString("gMsgSQLRepFailureConfirm"));
			ProgressBar.Value = 0;
			ProgressBar.Visible = false;
			cmdStartReplication.Enabled = true;
			ProjectData.ClearProjectError();
		}
	}

	private STATUS_RETURN_CODE SQLMerge_Status(string message, int percent)
	{
		ProgressBar.Value = percent;
		SetMsg(message);
		Application.DoEvents();
		return STATUS_RETURN_CODE.SUCCESS;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
