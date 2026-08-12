using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;
using SQLMERGXLib;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSychData : Form
{
	public struct NETRESOURCE
	{
		public int dwScope;

		public int dwType;

		public int dwDisplayType;

		public int dwUsage;

		public string lpLocalName;

		public string lpRemoteName;

		public string lpComment;

		public string lpProvider;
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Timer1")]
	private System.Windows.Forms.Timer _Timer1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtPublicationName")]
	private TextBox _txtPublicationName;

	[AccessedThroughProperty("lblPublicationName")]
	private Label _lblPublicationName;

	[AccessedThroughProperty("txtPublisher")]
	private TextBox _txtPublisher;

	[AccessedThroughProperty("lblPublisherName")]
	private Label _lblPublisherName;

	[AccessedThroughProperty("txtDatabaseName")]
	private TextBox _txtDatabaseName;

	[AccessedThroughProperty("LblDatabase")]
	private Label _LblDatabase;

	[AccessedThroughProperty("cmdConnect")]
	private Button _cmdConnect;

	[AccessedThroughProperty("txtServerName")]
	private TextBox _txtServerName;

	[AccessedThroughProperty("lblServer")]
	private Label _lblServer;

	[AccessedThroughProperty("FrameReplication")]
	private GroupBox _FrameReplication;

	[AccessedThroughProperty("lblStopWatch")]
	private Label _lblStopWatch;

	[AccessedThroughProperty("lblConnect")]
	private Label _lblConnect;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("cmdStartReplication")]
	private Button _cmdStartReplication;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("lblMsg")]
	private Label _lblMsg;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("ProgressBar")]
	private ProgressBar _ProgressBar;

	[AccessedThroughProperty("grpBox_RemoteLoginInfo")]
	private GroupBox _grpBox_RemoteLoginInfo;

	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	[AccessedThroughProperty("txt_R_Password")]
	private Label _txt_R_Password;

	[AccessedThroughProperty("txtUserName")]
	private TextBox _txtUserName;

	[AccessedThroughProperty("btnDiagnose")]
	private Button _btnDiagnose;

	[AccessedThroughProperty("lbl1")]
	private Label _lbl1;

	[AccessedThroughProperty("GrpBoxIP")]
	private GroupBox _GrpBoxIP;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("MtxtIP3")]
	private MaskedTextBox _MtxtIP3;

	[AccessedThroughProperty("MtxtIP1")]
	private MaskedTextBox _MtxtIP1;

	[AccessedThroughProperty("MtxtIP2")]
	private MaskedTextBox _MtxtIP2;

	[AccessedThroughProperty("BtnHelpText")]
	private Button _BtnHelpText;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("chkCmdShell")]
	private CheckBox _chkCmdShell;

	private bool bConnected;

	private bool Reset;

	private bool IsReplactionStarted;

	private const string SQLUSERID = "sa";

	private string SQLPASSWORD;

	private DateTime startTime;

	private string TotalSentRecords;

	private string TotalReceivedRecords;

	private int datatransferCD;

	private string SrcMapDrivePath;

	public const int ForceDisconnect = 1;

	public const long RESOURCETYPE_DISK = 1L;

	internal virtual System.Windows.Forms.Timer Timer1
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
			EventHandler value2 = lblServer_Click;
			if (_txtPublicationName != null)
			{
				_txtPublicationName.Click -= value2;
			}
			_txtPublicationName = value;
			if (_txtPublicationName != null)
			{
				_txtPublicationName.Click += value2;
			}
		}
	}

	internal virtual Label lblPublicationName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPublicationName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblServer_Click;
			if (_lblPublicationName != null)
			{
				_lblPublicationName.Click -= value2;
			}
			_lblPublicationName = value;
			if (_lblPublicationName != null)
			{
				_lblPublicationName.Click += value2;
			}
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
			EventHandler value2 = lblServer_Click;
			if (_txtPublisher != null)
			{
				_txtPublisher.Click -= value2;
			}
			_txtPublisher = value;
			if (_txtPublisher != null)
			{
				_txtPublisher.Click += value2;
			}
		}
	}

	internal virtual Label lblPublisherName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPublisherName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblServer_Click;
			if (_lblPublisherName != null)
			{
				_lblPublisherName.Click -= value2;
			}
			_lblPublisherName = value;
			if (_lblPublisherName != null)
			{
				_lblPublisherName.Click += value2;
			}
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
			EventHandler value2 = lblServer_Click;
			if (_txtDatabaseName != null)
			{
				_txtDatabaseName.Click -= value2;
			}
			_txtDatabaseName = value;
			if (_txtDatabaseName != null)
			{
				_txtDatabaseName.Click += value2;
			}
		}
	}

	internal virtual Label LblDatabase
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblDatabase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblServer_Click;
			if (_LblDatabase != null)
			{
				_LblDatabase.Click -= value2;
			}
			_LblDatabase = value;
			if (_LblDatabase != null)
			{
				_LblDatabase.Click += value2;
			}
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
			EventHandler value2 = lblServer_Click;
			if (_txtServerName != null)
			{
				_txtServerName.Click -= value2;
			}
			_txtServerName = value;
			if (_txtServerName != null)
			{
				_txtServerName.Click += value2;
			}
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
			EventHandler value2 = lblServer_Click;
			if (_lblServer != null)
			{
				_lblServer.Click -= value2;
			}
			_lblServer = value;
			if (_lblServer != null)
			{
				_lblServer.Click += value2;
			}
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
			EventHandler value2 = lblServer_Click;
			if (_lblStatus != null)
			{
				_lblStatus.Click -= value2;
			}
			_lblStatus = value;
			if (_lblStatus != null)
			{
				_lblStatus.Click += value2;
			}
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

	internal virtual GroupBox grpBox_RemoteLoginInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBox_RemoteLoginInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblServer_Click;
			if (_grpBox_RemoteLoginInfo != null)
			{
				_grpBox_RemoteLoginInfo.Click -= value2;
			}
			_grpBox_RemoteLoginInfo = value;
			if (_grpBox_RemoteLoginInfo != null)
			{
				_grpBox_RemoteLoginInfo.Click += value2;
			}
		}
	}

	internal virtual TextBox txtPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblServer_Click;
			if (_txtPassword != null)
			{
				_txtPassword.Click -= value2;
			}
			_txtPassword = value;
			if (_txtPassword != null)
			{
				_txtPassword.Click += value2;
			}
		}
	}

	internal virtual Label txt_R_Password
	{
		[DebuggerNonUserCode]
		get
		{
			return _txt_R_Password;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblServer_Click;
			if (_txt_R_Password != null)
			{
				_txt_R_Password.Click -= value2;
			}
			_txt_R_Password = value;
			if (_txt_R_Password != null)
			{
				_txt_R_Password.Click += value2;
			}
		}
	}

	internal virtual TextBox txtUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblServer_Click;
			if (_txtUserName != null)
			{
				_txtUserName.Click -= value2;
			}
			_txtUserName = value;
			if (_txtUserName != null)
			{
				_txtUserName.Click += value2;
			}
		}
	}

	internal virtual Button btnDiagnose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDiagnose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDiagnose_Click;
			if (_btnDiagnose != null)
			{
				_btnDiagnose.Click -= value2;
			}
			_btnDiagnose = value;
			if (_btnDiagnose != null)
			{
				_btnDiagnose.Click += value2;
			}
		}
	}

	internal virtual Label lbl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblServer_Click;
			if (_lbl1 != null)
			{
				_lbl1.Click -= value2;
			}
			_lbl1 = value;
			if (_lbl1 != null)
			{
				_lbl1.Click += value2;
			}
		}
	}

	internal virtual GroupBox GrpBoxIP
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpBoxIP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblServer_Click;
			if (_GrpBoxIP != null)
			{
				_GrpBoxIP.Click -= value2;
			}
			_GrpBoxIP = value;
			if (_GrpBoxIP != null)
			{
				_GrpBoxIP.Click += value2;
			}
		}
	}

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual MaskedTextBox MtxtIP3
	{
		[DebuggerNonUserCode]
		get
		{
			return _MtxtIP3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblServer_Click;
			if (_MtxtIP3 != null)
			{
				_MtxtIP3.Click -= value2;
			}
			_MtxtIP3 = value;
			if (_MtxtIP3 != null)
			{
				_MtxtIP3.Click += value2;
			}
		}
	}

	internal virtual MaskedTextBox MtxtIP1
	{
		[DebuggerNonUserCode]
		get
		{
			return _MtxtIP1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblServer_Click;
			if (_MtxtIP1 != null)
			{
				_MtxtIP1.Click -= value2;
			}
			_MtxtIP1 = value;
			if (_MtxtIP1 != null)
			{
				_MtxtIP1.Click += value2;
			}
		}
	}

	internal virtual MaskedTextBox MtxtIP2
	{
		[DebuggerNonUserCode]
		get
		{
			return _MtxtIP2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblServer_Click;
			if (_MtxtIP2 != null)
			{
				_MtxtIP2.Click -= value2;
			}
			_MtxtIP2 = value;
			if (_MtxtIP2 != null)
			{
				_MtxtIP2.Click += value2;
			}
		}
	}

	internal virtual Button BtnHelpText
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnHelpText;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnHelpText_Click;
			if (_BtnHelpText != null)
			{
				_BtnHelpText.Click -= value2;
			}
			_BtnHelpText = value;
			if (_BtnHelpText != null)
			{
				_BtnHelpText.Click += value2;
			}
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
		}
	}

	internal virtual CheckBox chkCmdShell
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCmdShell;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCmdShell = value;
		}
	}

	public frmSychData()
	{
		base.Load += frmSychData_Load;
		base.KeyDown += frmSychData_KeyDown;
		__ENCAddToList(this);
		TotalSentRecords = "";
		TotalReceivedRecords = "";
		datatransferCD = 0;
		SrcMapDrivePath = "";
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
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblTitle = new System.Windows.Forms.Label();
		this.BtnHelpText = new System.Windows.Forms.Button();
		this.btnDiagnose = new System.Windows.Forms.Button();
		this.grpBox_RemoteLoginInfo = new System.Windows.Forms.GroupBox();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.txt_R_Password = new System.Windows.Forms.Label();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.lbl1 = new System.Windows.Forms.Label();
		this.txtPublicationName = new System.Windows.Forms.TextBox();
		this.lblPublicationName = new System.Windows.Forms.Label();
		this.txtPublisher = new System.Windows.Forms.TextBox();
		this.lblPublisherName = new System.Windows.Forms.Label();
		this.txtDatabaseName = new System.Windows.Forms.TextBox();
		this.LblDatabase = new System.Windows.Forms.Label();
		this.cmdConnect = new System.Windows.Forms.Button();
		this.txtServerName = new System.Windows.Forms.TextBox();
		this.lblServer = new System.Windows.Forms.Label();
		this.FrameReplication = new System.Windows.Forms.GroupBox();
		this.GrpBoxIP = new System.Windows.Forms.GroupBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.MtxtIP3 = new System.Windows.Forms.MaskedTextBox();
		this.MtxtIP1 = new System.Windows.Forms.MaskedTextBox();
		this.MtxtIP2 = new System.Windows.Forms.MaskedTextBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.lblMsg = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.ProgressBar = new System.Windows.Forms.ProgressBar();
		this.lblStopWatch = new System.Windows.Forms.Label();
		this.lblConnect = new System.Windows.Forms.Label();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.cmdStartReplication = new System.Windows.Forms.Button();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.chkCmdShell = new System.Windows.Forms.CheckBox();
		this.GroupBox1.SuspendLayout();
		this.grpBox_RemoteLoginInfo.SuspendLayout();
		this.FrameReplication.SuspendLayout();
		this.GrpBoxIP.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.Controls.Add(this.lblTitle);
		this.GroupBox1.Controls.Add(this.BtnHelpText);
		this.GroupBox1.Controls.Add(this.btnDiagnose);
		this.GroupBox1.Controls.Add(this.grpBox_RemoteLoginInfo);
		this.GroupBox1.Controls.Add(this.txtPublicationName);
		this.GroupBox1.Controls.Add(this.lblPublicationName);
		this.GroupBox1.Controls.Add(this.txtPublisher);
		this.GroupBox1.Controls.Add(this.lblPublisherName);
		this.GroupBox1.Controls.Add(this.txtDatabaseName);
		this.GroupBox1.Controls.Add(this.LblDatabase);
		this.GroupBox1.Controls.Add(this.cmdConnect);
		this.GroupBox1.Controls.Add(this.txtServerName);
		this.GroupBox1.Controls.Add(this.lblServer);
		this.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(1028, 133);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblTitle;
		location = new System.Drawing.Point(20, 16);
		label.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label2 = this.lblTitle;
		size = new System.Drawing.Size(479, 24);
		label2.Size = size;
		this.lblTitle.TabIndex = 51;
		this.lblTitle.Text = "Data Synchronization";
		this.BtnHelpText.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.BtnHelpText.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this.BtnHelpText.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BtnHelpText.Image = Candela.My.Resources.Resources.Help;
		System.Windows.Forms.Button btnHelpText = this.BtnHelpText;
		location = new System.Drawing.Point(997, 8);
		btnHelpText.Location = location;
		this.BtnHelpText.Name = "BtnHelpText";
		System.Windows.Forms.Button btnHelpText2 = this.BtnHelpText;
		size = new System.Drawing.Size(20, 20);
		btnHelpText2.Size = size;
		this.BtnHelpText.TabIndex = 50;
		this.BtnHelpText.TabStop = false;
		this.BtnHelpText.Tag = "HideText";
		this.ToolTip1.SetToolTip(this.BtnHelpText, "Click and drag the cursor to the required\r\nfield to get the information");
		this.BtnHelpText.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnDiagnose;
		location = new System.Drawing.Point(203, 94);
		button.Location = location;
		this.btnDiagnose.Name = "btnDiagnose";
		System.Windows.Forms.Button button2 = this.btnDiagnose;
		size = new System.Drawing.Size(142, 20);
		button2.Size = size;
		this.btnDiagnose.TabIndex = 3;
		this.btnDiagnose.Text = "Diagnose Environment";
		this.btnDiagnose.UseVisualStyleBackColor = true;
		this.grpBox_RemoteLoginInfo.Controls.Add(this.txtPassword);
		this.grpBox_RemoteLoginInfo.Controls.Add(this.txt_R_Password);
		this.grpBox_RemoteLoginInfo.Controls.Add(this.txtUserName);
		this.grpBox_RemoteLoginInfo.Controls.Add(this.lbl1);
		System.Windows.Forms.GroupBox groupBox3 = this.grpBox_RemoteLoginInfo;
		location = new System.Drawing.Point(642, 58);
		groupBox3.Location = location;
		this.grpBox_RemoteLoginInfo.Name = "grpBox_RemoteLoginInfo";
		System.Windows.Forms.GroupBox groupBox4 = this.grpBox_RemoteLoginInfo;
		size = new System.Drawing.Size(374, 56);
		groupBox4.Size = size;
		this.grpBox_RemoteLoginInfo.TabIndex = 9;
		this.grpBox_RemoteLoginInfo.TabStop = false;
		this.grpBox_RemoteLoginInfo.Text = "Remote Login Information";
		System.Windows.Forms.TextBox textBox = this.txtPassword;
		location = new System.Drawing.Point(255, 19);
		textBox.Location = location;
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox2 = this.txtPassword;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.txtPassword.TabIndex = 3;
		this.txt_R_Password.AutoSize = true;
		System.Windows.Forms.Label label3 = this.txt_R_Password;
		location = new System.Drawing.Point(197, 22);
		label3.Location = location;
		this.txt_R_Password.Name = "txt_R_Password";
		System.Windows.Forms.Label label4 = this.txt_R_Password;
		size = new System.Drawing.Size(59, 13);
		label4.Size = size;
		this.txt_R_Password.TabIndex = 2;
		this.txt_R_Password.Text = "Password :";
		System.Windows.Forms.TextBox textBox3 = this.txtUserName;
		location = new System.Drawing.Point(73, 19);
		textBox3.Location = location;
		this.txtUserName.Name = "txtUserName";
		System.Windows.Forms.TextBox textBox4 = this.txtUserName;
		size = new System.Drawing.Size(118, 20);
		textBox4.Size = size;
		this.txtUserName.TabIndex = 1;
		this.lbl1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lbl1;
		location = new System.Drawing.Point(6, 22);
		label5.Location = location;
		this.lbl1.Name = "lbl1";
		System.Windows.Forms.Label label6 = this.lbl1;
		size = new System.Drawing.Size(66, 13);
		label6.Size = size;
		this.lbl1.TabIndex = 0;
		this.lbl1.Text = "User Name :";
		System.Windows.Forms.TextBox textBox5 = this.txtPublicationName;
		location = new System.Drawing.Point(480, 94);
		textBox5.Location = location;
		this.txtPublicationName.Name = "txtPublicationName";
		this.txtPublicationName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtPublicationName;
		size = new System.Drawing.Size(117, 20);
		textBox6.Size = size;
		this.txtPublicationName.TabIndex = 8;
		this.txtPublicationName.TabStop = false;
		this.lblPublicationName.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblPublicationName;
		location = new System.Drawing.Point(383, 97);
		label7.Location = location;
		this.lblPublicationName.Name = "lblPublicationName";
		System.Windows.Forms.Label label8 = this.lblPublicationName;
		size = new System.Drawing.Size(90, 13);
		label8.Size = size;
		this.lblPublicationName.TabIndex = 7;
		this.lblPublicationName.Text = "Publication Name";
		System.Windows.Forms.TextBox textBox7 = this.txtPublisher;
		location = new System.Drawing.Point(480, 58);
		textBox7.Location = location;
		this.txtPublisher.Name = "txtPublisher";
		this.txtPublisher.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtPublisher;
		size = new System.Drawing.Size(117, 20);
		textBox8.Size = size;
		this.txtPublisher.TabIndex = 6;
		this.txtPublisher.TabStop = false;
		this.lblPublisherName.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblPublisherName;
		location = new System.Drawing.Point(383, 61);
		label9.Location = location;
		this.lblPublisherName.Name = "lblPublisherName";
		System.Windows.Forms.Label label10 = this.lblPublisherName;
		size = new System.Drawing.Size(81, 13);
		label10.Size = size;
		this.lblPublisherName.TabIndex = 5;
		this.lblPublisherName.Text = "Publisher Name";
		System.Windows.Forms.TextBox textBox9 = this.txtDatabaseName;
		location = new System.Drawing.Point(80, 94);
		textBox9.Location = location;
		this.txtDatabaseName.Name = "txtDatabaseName";
		this.txtDatabaseName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtDatabaseName;
		size = new System.Drawing.Size(117, 20);
		textBox10.Size = size;
		this.txtDatabaseName.TabIndex = 4;
		this.txtDatabaseName.TabStop = false;
		this.LblDatabase.AutoSize = true;
		System.Windows.Forms.Label lblDatabase = this.LblDatabase;
		location = new System.Drawing.Point(21, 97);
		lblDatabase.Location = location;
		this.LblDatabase.Name = "LblDatabase";
		System.Windows.Forms.Label lblDatabase2 = this.LblDatabase;
		size = new System.Drawing.Size(53, 13);
		lblDatabase2.Size = size;
		this.LblDatabase.TabIndex = 3;
		this.LblDatabase.Text = "Database";
		System.Windows.Forms.Button button3 = this.cmdConnect;
		location = new System.Drawing.Point(264, 61);
		button3.Location = location;
		this.cmdConnect.Name = "cmdConnect";
		System.Windows.Forms.Button button4 = this.cmdConnect;
		size = new System.Drawing.Size(75, 20);
		button4.Size = size;
		this.cmdConnect.TabIndex = 2;
		this.cmdConnect.Text = "Connect";
		this.cmdConnect.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox11 = this.txtServerName;
		location = new System.Drawing.Point(80, 61);
		textBox11.Location = location;
		this.txtServerName.Name = "txtServerName";
		this.txtServerName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtServerName;
		size = new System.Drawing.Size(184, 20);
		textBox12.Size = size;
		this.txtServerName.TabIndex = 1;
		this.txtServerName.TabStop = false;
		this.lblServer.AutoSize = true;
		this.lblServer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.lblServer;
		location = new System.Drawing.Point(19, 65);
		label11.Location = location;
		this.lblServer.Name = "lblServer";
		System.Windows.Forms.Label label12 = this.lblServer;
		size = new System.Drawing.Size(44, 13);
		label12.Size = size;
		this.lblServer.TabIndex = 0;
		this.lblServer.Text = "Server";
		this.FrameReplication.Controls.Add(this.chkCmdShell);
		this.FrameReplication.Controls.Add(this.GrpBoxIP);
		this.FrameReplication.Controls.Add(this.GroupBox2);
		this.FrameReplication.Controls.Add(this.lblStopWatch);
		this.FrameReplication.Controls.Add(this.lblConnect);
		this.FrameReplication.Controls.Add(this.PictureBox1);
		this.FrameReplication.Controls.Add(this.cmdStartReplication);
		this.FrameReplication.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.GroupBox frameReplication = this.FrameReplication;
		location = new System.Drawing.Point(0, 133);
		frameReplication.Location = location;
		this.FrameReplication.Name = "FrameReplication";
		System.Windows.Forms.GroupBox frameReplication2 = this.FrameReplication;
		size = new System.Drawing.Size(1028, 613);
		frameReplication2.Size = size;
		this.FrameReplication.TabIndex = 3;
		this.FrameReplication.TabStop = false;
		this.GrpBoxIP.Controls.Add(this.Label19);
		this.GrpBoxIP.Controls.Add(this.MtxtIP3);
		this.GrpBoxIP.Controls.Add(this.MtxtIP1);
		this.GrpBoxIP.Controls.Add(this.MtxtIP2);
		System.Windows.Forms.GroupBox grpBoxIP = this.GrpBoxIP;
		location = new System.Drawing.Point(896, 19);
		grpBoxIP.Location = location;
		this.GrpBoxIP.Name = "GrpBoxIP";
		System.Windows.Forms.GroupBox grpBoxIP2 = this.GrpBoxIP;
		size = new System.Drawing.Size(120, 85);
		grpBoxIP2.Size = size;
		this.GrpBoxIP.TabIndex = 9;
		this.GrpBoxIP.TabStop = false;
		this.GrpBoxIP.Text = "Server IP Address";
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label19.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label13 = this.Label19;
		location = new System.Drawing.Point(2, 19);
		label13.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label14 = this.Label19;
		size = new System.Drawing.Size(13, 16);
		label14.Size = size;
		this.Label19.TabIndex = 10;
		this.Label19.Text = "*";
		System.Windows.Forms.MaskedTextBox mtxtIP = this.MtxtIP3;
		location = new System.Drawing.Point(16, 60);
		mtxtIP.Location = location;
		System.Windows.Forms.MaskedTextBox mtxtIP2 = this.MtxtIP3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		mtxtIP2.Margin = margin;
		this.MtxtIP3.Name = "MtxtIP3";
		System.Windows.Forms.MaskedTextBox mtxtIP3 = this.MtxtIP3;
		size = new System.Drawing.Size(100, 20);
		mtxtIP3.Size = size;
		this.MtxtIP3.TabIndex = 9;
		this.MtxtIP3.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
		System.Windows.Forms.MaskedTextBox mtxtIP4 = this.MtxtIP1;
		location = new System.Drawing.Point(16, 16);
		mtxtIP4.Location = location;
		System.Windows.Forms.MaskedTextBox mtxtIP5 = this.MtxtIP1;
		margin = new System.Windows.Forms.Padding(0);
		mtxtIP5.Margin = margin;
		this.MtxtIP1.Name = "MtxtIP1";
		System.Windows.Forms.MaskedTextBox mtxtIP6 = this.MtxtIP1;
		size = new System.Drawing.Size(100, 20);
		mtxtIP6.Size = size;
		this.MtxtIP1.TabIndex = 9;
		this.MtxtIP1.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
		System.Windows.Forms.MaskedTextBox mtxtIP7 = this.MtxtIP2;
		location = new System.Drawing.Point(16, 38);
		mtxtIP7.Location = location;
		System.Windows.Forms.MaskedTextBox mtxtIP8 = this.MtxtIP2;
		margin = new System.Windows.Forms.Padding(0);
		mtxtIP8.Margin = margin;
		this.MtxtIP2.Name = "MtxtIP2";
		System.Windows.Forms.MaskedTextBox mtxtIP9 = this.MtxtIP2;
		size = new System.Drawing.Size(100, 20);
		mtxtIP9.Size = size;
		this.MtxtIP2.TabIndex = 9;
		this.MtxtIP2.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
		this.GroupBox2.Controls.Add(this.btnExit);
		this.GroupBox2.Controls.Add(this.lblMsg);
		this.GroupBox2.Controls.Add(this.lblStatus);
		this.GroupBox2.Controls.Add(this.ProgressBar);
		this.GroupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(3, 480);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(1022, 130);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 4;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(958, 75);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.lblMsg.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblMsg;
		location = new System.Drawing.Point(69, 55);
		label15.Location = location;
		this.lblMsg.Name = "lblMsg";
		System.Windows.Forms.Label label16 = this.lblMsg;
		size = new System.Drawing.Size(0, 13);
		label16.Size = size;
		this.lblMsg.TabIndex = 2;
		this.lblStatus.AutoSize = true;
		this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.lblStatus;
		location = new System.Drawing.Point(12, 46);
		label17.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label18 = this.lblStatus;
		size = new System.Drawing.Size(51, 13);
		label18.Size = size;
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
		this.lblStopWatch.AutoSize = true;
		this.lblStopWatch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblStopWatch.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblStopWatch.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label19 = this.lblStopWatch;
		location = new System.Drawing.Point(393, 138);
		label19.Location = location;
		this.lblStopWatch.Name = "lblStopWatch";
		System.Windows.Forms.Label label20 = this.lblStopWatch;
		size = new System.Drawing.Size(113, 31);
		label20.Size = size;
		this.lblStopWatch.TabIndex = 3;
		this.lblStopWatch.Text = "00:00:00";
		this.lblStopWatch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblConnect.AutoSize = true;
		this.lblConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblConnect.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label21 = this.lblConnect;
		location = new System.Drawing.Point(391, 30);
		label21.Location = location;
		this.lblConnect.Name = "lblConnect";
		System.Windows.Forms.Label label22 = this.lblConnect;
		size = new System.Drawing.Size(187, 29);
		label22.Size = size;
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
		System.Windows.Forms.Button button7 = this.cmdStartReplication;
		location = new System.Drawing.Point(22, 258);
		button7.Location = location;
		this.cmdStartReplication.Name = "cmdStartReplication";
		System.Windows.Forms.Button button8 = this.cmdStartReplication;
		size = new System.Drawing.Size(575, 35);
		button8.Size = size;
		this.cmdStartReplication.TabIndex = 1;
		this.cmdStartReplication.Text = "Start Data Transfer...";
		this.cmdStartReplication.UseVisualStyleBackColor = true;
		this.chkCmdShell.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkCmdShell;
		location = new System.Drawing.Point(896, 123);
		checkBox.Location = location;
		this.chkCmdShell.Name = "chkCmdShell";
		System.Windows.Forms.CheckBox checkBox2 = this.chkCmdShell;
		size = new System.Drawing.Size(106, 17);
		checkBox2.Size = size;
		this.chkCmdShell.TabIndex = 10;
		this.chkCmdShell.Text = "Using CMD Shell";
		this.chkCmdShell.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 746);
		this.ClientSize = size;
		this.Controls.Add(this.FrameReplication);
		this.Controls.Add(this.GroupBox1);
		this.KeyPreview = true;
		this.Name = "frmSychData";
		this.Text = "Data Synchronization";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpBox_RemoteLoginInfo.ResumeLayout(false);
		this.grpBox_RemoteLoginInfo.PerformLayout();
		this.FrameReplication.ResumeLayout(false);
		this.FrameReplication.PerformLayout();
		this.GrpBoxIP.ResumeLayout(false);
		this.GrpBoxIP.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.ResumeLayout(false);
	}

	[DllImport("mpr.dll", CharSet = CharSet.Ansi, EntryPoint = "WNetAddConnection2A", ExactSpelling = true, SetLastError = true)]
	public static extern int WNetAddConnection2(ref NETRESOURCE lpNetResource, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpPassword, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpUserName, int dwFlags);

	[DllImport("mpr", CharSet = CharSet.Ansi, EntryPoint = "WNetCancelConnection2A", ExactSpelling = true, SetLastError = true)]
	public static extern int WNetCancelConnection2([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpName, int dwFlags, int fForce);

	public bool MapDrive(string DriveLetter, string UNCPath, string username, string password)
	{
		NETRESOURCE lpNetResource = new NETRESOURCE
		{
			lpRemoteName = UNCPath,
			lpLocalName = DriveLetter + ":"
		};
		string lpUserName = username;
		string lpPassword = password;
		lpNetResource.dwType = 1;
		int num = WNetAddConnection2(ref lpNetResource, ref lpPassword, ref lpUserName, 0);
		if (num != 0)
		{
			if (txtPublisher.Text.Contains("\\"))
			{
				string[] array = txtPublisher.Text.Split('\\');
				lpNetResource.lpRemoteName = ("\\\\" + array[0] + "\\DatalogFiles\\" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode + "\\Sent").ToString();
			}
			else
			{
				lpNetResource.lpRemoteName = "\\\\" + txtPublisher.Text + "\\DatalogFiles\\" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode + "\\Sent";
			}
			num = WNetAddConnection2(ref lpNetResource, ref lpPassword, ref lpUserName, 0);
		}
		Ping ping = new Ping();
		PingOptions pingOptions = new PingOptions();
		pingOptions.DontFragment = true;
		string s = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
		byte[] bytes = Encoding.ASCII.GetBytes(s);
		int timeout = 120;
		PingReply pingReply = ping.Send("192.168.1.951", timeout, bytes, pingOptions);
		if (pingReply.Status == IPStatus.Success)
		{
			MessageBox.Show("Ping Successed.");
		}
		else
		{
			MessageBox.Show("Ping Faild.");
		}
		SrcMapDrivePath = lpNetResource.lpRemoteName;
		if (num == 0)
		{
			return true;
		}
		return false;
	}

	public bool UnMapDrive(string DriveLetter)
	{
		string lpName = DriveLetter + ":";
		if (WNetCancelConnection2(ref lpName, 0, 1) == 0)
		{
			return true;
		}
		return false;
	}

	private string GetUserNamePass()
	{
		try
		{
			string text = "";
			string commandText = "SELECT config_name , config_value From tblRCMSConfiguration WHERE (config_name in('Rsinfo', 'HoIPAddress'))";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					if (string.Equals(sqlDataReader["Config_Name"].ToString(), "Rsinfo", StringComparison.InvariantCultureIgnoreCase))
					{
						text = sqlDataReader["config_value"].ToString().Trim();
						string[] array = text.Split('|');
						txtUserName.Text = array[0];
						txtPassword.Text = global::Utility.Utility.SymmetricEncryption.Decrypt(array[1], "f");
					}
					else
					{
						if (!string.Equals(sqlDataReader["Config_Name"].ToString(), "HoIPAddress", StringComparison.InvariantCultureIgnoreCase))
						{
							continue;
						}
						string text2 = sqlDataReader["Config_Value"].ToString().Trim();
						if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
						{
							string[] array2 = text2.Split('|');
							MtxtIP1.Text = array2[0].Trim();
							if (array2.Length > 1)
							{
								MtxtIP2.Text = array2[1].Trim();
							}
							if (array2.Length > 2)
							{
								MtxtIP3.Text = array2[2].Trim();
							}
						}
					}
				}
			}
			sqlDataReader.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		string result = default(string);
		return result;
	}

	private void cmdConnect_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(cmdConnect.Text, "Connect", TextCompare: false) == 0)
			{
				GetUserNamePass();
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
				cmdStartReplication.Enabled = true;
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
				FrameReplication.Enabled = true;
				cmdStartReplication.Enabled = false;
				txtUserName.Text = "";
				txtPassword.Text = "";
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
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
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

	private void frmSychData_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ProgressStatus(object sender, SqlInfoMessageEventArgs e)
	{
		if (e.Errors.Count > 0)
		{
			string message = e.Errors[0].Message;
			int num = e.Errors[0].State;
			Application.DoEvents();
			lblStatus.Text = message;
			Application.DoEvents();
			Application.DoEvents();
			if (message.ToString().Contains("TS"))
			{
				TotalSentRecords = message;
			}
			if (message.ToString().Contains("TR"))
			{
				TotalReceivedRecords = message;
			}
		}
	}

	private void frmSychData_Load(object sender, EventArgs e)
	{
		cmdStartReplication.Enabled = false;
		txtServerName.Text = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
		txtDatabaseName.Text = ConfigurationManager.AppSettings["StrDBName"].ToString();
		txtPublisher.Text = GetPublisherName();
		txtPublicationName.Text = ModUtlVariables.gObjUserInfo.ShopInfo.ShopName;
		SQLPASSWORD = ConfigurationManager.AppSettings["StrPassword"].ToString();
		chkCmdShell.Checked = true;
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

	public void AddDirectorySecurity(string FileName, string Account, FileSystemRights Rights, AccessControlType ControlType)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(FileName);
		DirectorySecurity accessControl = directoryInfo.GetAccessControl();
		accessControl.AddAccessRule(new FileSystemAccessRule(Account, Rights, InheritanceFlags.ContainerInherit, PropagationFlags.None, ControlType));
		accessControl.SetAccessRuleProtection(isProtected: true, preserveInheritance: true);
		directoryInfo.SetAccessControl(accessControl);
	}

	public void checkFolder()
	{
		try
		{
			string fullPath = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\"));
			if (Directory.Exists(Path.Combine(fullPath, "DatalogFiles\\HO")))
			{
				return;
			}
			Directory.CreateDirectory(Path.Combine(fullPath, "DatalogFiles\\HO\\Sent\\Transferred"));
			Directory.CreateDirectory(Path.Combine(fullPath, "DatalogFiles\\HO\\Received\\Executed"));
			try
			{
				string fileName = Path.Combine(fullPath, "DatalogFiles");
				AddDirectorySecurity(fileName, "Everyone", FileSystemRights.FullControl, AccessControlType.Allow);
				List<SharePermissionEntry> list = new List<SharePermissionEntry>();
				SharePermissionEntry item = new SharePermissionEntry(string.Empty, "Everyone", SharedFolder.SharePermissions.FullControl, AlloworDenyPermission: true);
				SharePermissionEntry item2 = new SharePermissionEntry(Environment.UserDomainName, Environment.UserName, SharedFolder.SharePermissions.FullControl, AlloworDenyPermission: true);
				list.Add(item2);
				list.Add(item);
				SharedFolder.NET_API_STATUS nET_API_STATUS = SharedFolder.ShareExistingFolder("DatalogFiles", "This folder contains the files related to Candela RMS.", Path.Combine(fullPath, "DatalogFiles"), list);
				if (nET_API_STATUS != SharedFolder.NET_API_STATUS.NERR_DuplicateShare && nET_API_STATUS != SharedFolder.NET_API_STATUS.NERR_Success)
				{
					MessageBox.Show("Share was not created. It must be shared manually.", "Sharing Folder", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show("Error in sharing folder.", "Sharing Folder", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowInformationMessage("Unable to create and share folder." + ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void CreateLinkedServer(string strServerIP, string strServerName)
	{
		string commandText = "EXEC sp_addlinkedserver @server=N'" + strServerIP + "',@srvproduct=N'" + strServerIP + "',@provider=N'SQLNCLI',@datasrc=N'" + strServerName + "';";
		SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
		commandText = "EXEC sp_serveroption @server='" + strServerIP + "', @optname='rpc', @optvalue='true'";
		SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
		commandText = "EXEC sp_serveroption @server='" + strServerIP + "', @optname='rpc out', @optvalue='true'";
		SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
	}

	private void cmdStartReplication_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string commandText;
				try
				{
					commandText = "sp_configure 'show advanced options', 1  reconfigure";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					commandText = "sp_configure 'xp_cmdshell', 1  reconfigure";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					commandText = "sp_configure 'show advanced options', 1 RECONFIGURE";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					commandText = "sp_configure 'Ole Automation Procedures', 1 RECONFIGURE";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				commandText = "EXEC sp_configure 'clr enabled', 1 RECONFIGURE WITH OVERRIDE";
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				commandText = "EXEC sp_dbcmptlevel " + txtDatabaseName.Text + ", 90";
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				commandText = "alter database " + txtDatabaseName.Text + " set trustworthy on";
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					ProjectData.ClearProjectError();
				}
				if (Operators.CompareString(txtUserName.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please enter the user name of head office.");
					txtUserName.Focus();
					return;
				}
				if (Operators.CompareString(txtPassword.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please enter the password.");
					txtPassword.Focus();
					return;
				}
				ProgressBar.Visible = true;
				string text = "";
				string text2 = "";
				string text3 = "";
				string text4 = "";
				if ((Operators.CompareString(Strings.Trim(txtPublisher.Text), "", TextCompare: false) != 0) & (Operators.CompareString(txtPublicationName.Text, "", TextCompare: false) != 0))
				{
					string text5 = "True";
					string text6 = "";
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					lblStatus.Text = "Checking link server existence between head office and shop";
					Application.DoEvents();
					ProgressBar.Value = 1;
					Application.DoEvents();
					ProgressBar.Value = 2;
					Application.DoEvents();
					ProgressBar.Value = 3;
					string text7 = "";
					try
					{
						short num = 1;
						short num2;
						short num3;
						do
						{
							if (num < 4)
							{
								MaskedTextBox maskedTextBox = (MaskedTextBox)GrpBoxIP.Controls["MtxtIP" + Conversions.ToString(unchecked((int)num))];
								if (Operators.CompareString(maskedTextBox.Text.Trim(), string.Empty, TextCompare: false) != 0)
								{
									if (!Regex.IsMatch(maskedTextBox.Text.Trim(), "\\b(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\b"))
									{
										ModUtlGlobalFunctions.ShowInformationMessage("Please enter valid ip address");
										maskedTextBox.SelectAll();
										maskedTextBox.Focus();
										return;
									}
									text7 = maskedTextBox.Text.Trim();
									if (chkCmdShell.Checked)
									{
										string strSql = "set nocount on CREATE TABLE  #t_ip (ip varchar(255))  DECLARE  @PingSql varchar(1000) SELECT @PingSql = 'ping ' + '" + text7 + "'  INSERT INTO  #t_ip EXEC master.dbo.xp_cmdshell @PingSql  SELECT * FROM #t_ip  IF  EXISTS (SELECT TOP 2 * FROM #t_ip WHERE IP =  'Request timed out' )  BEGIN  DROP TABLE #t_ip RETURN END  DROP TABLE #t_ip ";
										DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
										Application.DoEvents();
										Application.DoEvents();
										if (dataTable.Rows[3][0].ToString().Contains("Reply from " + text7 + ":"))
										{
											text5 = "True";
											break;
										}
										text5 = "False";
									}
									else
									{
										try
										{
											Ping ping = new Ping();
											PingReply pingReply = ping.Send(text7);
											if (pingReply.Status == IPStatus.Success)
											{
												text5 = "True";
												break;
											}
											text5 = "False";
										}
										catch (Exception ex9)
										{
											ProjectData.SetProjectError(ex9);
											Exception ex10 = ex9;
											MessageBox.Show("Head office is not connected with your location,only local processing will be done. " + ex10.InnerException.Message);
											text5 = "False";
											ProjectData.ClearProjectError();
										}
									}
								}
							}
							else
							{
								text7 = Dns.GetHostByName(txtPublisher.Text).AddressList[0].ToString();
								if (string.IsNullOrEmpty(text7))
								{
									MessageBox.Show("Head office is not connected with your location,only local processing will be done");
									text5 = "False";
								}
								else if (chkCmdShell.Checked)
								{
									string strSql2 = "set nocount on CREATE TABLE  #t_ip (ip varchar(255))  DECLARE  @PingSql varchar(1000) SELECT @PingSql = 'ping ' + '" + text7 + "'  INSERT INTO  #t_ip EXEC master.dbo.xp_cmdshell @PingSql  SELECT * FROM #t_ip  IF  EXISTS (SELECT TOP 2 * FROM #t_ip WHERE IP =  'Request timed out' )  BEGIN  DROP TABLE #t_ip RETURN END  DROP TABLE #t_ip ";
									DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
									Application.DoEvents();
									Application.DoEvents();
									text5 = (dataTable2.Rows[3][0].ToString().Contains("Reply from " + text7 + ":") ? "True" : "False");
								}
								else
								{
									text5 = "True";
								}
							}
							num = (short)unchecked(num + 1);
							num2 = num;
							num3 = 4;
						}
						while (num2 <= num3);
						if (Operators.CompareString(text5, "False", TextCompare: false) == 0)
						{
							MessageBox.Show("Head office is not connected with your location,only local processing will be done");
						}
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						MessageBox.Show("Head office is not connected with your location,only local processing will be done");
						text5 = "False";
						ProjectData.ClearProjectError();
					}
					string strSql3 = string.Empty;
					string text8 = "";
					if (Operators.CompareString(text5, "True", TextCompare: false) == 0)
					{
						strSql3 = "if exists (select * from sys.servers where name='" + text7 + "') begin select 'yes' End  Else begin select 'no' End";
						Application.DoEvents();
						ProgressBar.Value = 4;
						DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql3);
						Application.DoEvents();
						ProgressBar.Value = 5;
						try
						{
							text8 = global::Utility.Utility.GetSystemConfigurationValue("HoSqlInstanceName").ToUpper();
						}
						catch (Exception ex13)
						{
							ProjectData.SetProjectError(ex13);
							Exception ex14 = ex13;
							ModUtlGlobalFunctions.ShowInformationMessage("Head office SQL Instance not found.");
							ProjectData.ClearProjectError();
							return;
						}
						if (Operators.CompareString(dataRow[0].ToString(), "yes", TextCompare: false) != 0)
						{
							try
							{
								if (Operators.CompareString(text8, "", TextCompare: false) == 0)
								{
									ModUtlGlobalFunctions.ShowInformationMessage("Head office SQL Instance not found in shop database.");
									return;
								}
								CreateLinkedServer(text7, text8);
							}
							catch (Exception ex15)
							{
								ProjectData.SetProjectError(ex15);
								Exception ex16 = ex15;
								ModUtlGlobalFunctions.ShowInformationMessage("Head Office Link Server cannot be created at Shop. Only local processing will be done." + ex16.Message);
								text5 = "False";
								ProjectData.ClearProjectError();
							}
						}
					}
					Application.DoEvents();
					ProgressBar.Value = 6;
					checkFolder();
					SetMsg(ModUtlGlobalFunctions.GetMessageString("gMsgStartMergReplInfo"));
					cmdStartReplication.Enabled = false;
					cmdConnect.Enabled = false;
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					lblStatus.Text = "Getting shop information";
					Application.DoEvents();
					ProgressBar.Value = 7;
					Application.DoEvents();
					ProgressBar.Value = 8;
					Application.DoEvents();
					ProgressBar.Value = 9;
					Application.DoEvents();
					DataRow dataRow2 = new DAL.DALReports().ReturnDataRow("SELECT shop_id, shop_code FROM tblDefShops WHERE  Shop_id=(select Shop_ID from tblsecurityuser where isnull(shop_id,0)<>0 and user_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + ")");
					Application.DoEvents();
					Application.DoEvents();
					ProgressBar.Value = 10;
					Application.DoEvents();
					lblStatus.Text = "Getting packet size";
					ProgressBar.Value = 11;
					Application.DoEvents();
					ProgressBar.Value = 12;
					int num4 = 5000;
					try
					{
						num4 = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Total Send Record Per Queue")));
						Application.DoEvents();
						ProgressBar.Value = 13;
						Application.DoEvents();
						if (num4 <= 0)
						{
							num4 = 5000;
						}
					}
					catch (Exception ex17)
					{
						ProjectData.SetProjectError(ex17);
						Exception ex18 = ex17;
						num4 = 5000;
						ProjectData.ClearProjectError();
					}
					Application.DoEvents();
					ProgressBar.Value = 14;
					Application.DoEvents();
					if (Operators.CompareString(text5, "True", TextCompare: false) == 0)
					{
						Application.DoEvents();
						Application.DoEvents();
						lblStatus.Text = "Sending data from HO";
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 15;
						Application.DoEvents();
						ProgressBar.Value = 16;
						Application.DoEvents();
						ProgressBar.Value = 17;
						Application.DoEvents();
						string fullPath = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\"));
						text6 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" exec [" + text7, "]."), txtDatabaseName.Text), ".dbo.usp_Dsync_PrepareDataForShop "), dataRow2[0]), " ,'"), dataRow2[1]), "', "), num4), ","), datatransferCD), ",'"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
						DataTable dataTable3 = ExecuteDataReader(text6);
						Application.DoEvents();
						ProgressBar.Value = 18;
						Application.DoEvents();
						try
						{
							text2 = ((dataTable3 == null) ? "Unsuccessful" : ((dataTable3.Rows.Count <= 0) ? "Successful" : ((Operators.CompareString(Strings.Left(dataTable3.Rows[0][0].ToString(), 3), "Err", TextCompare: false) != 0) ? "Successful" : dataTable3.Rows[0][0].ToString())));
						}
						catch (Exception ex19)
						{
							ProjectData.SetProjectError(ex19);
							Exception ex20 = ex19;
							ProjectData.ClearProjectError();
						}
						ProgressBar.Value = 19;
						Application.DoEvents();
						ProgressBar.Value = 20;
						Application.DoEvents();
						if (((Operators.CompareString(txtUserName.Text, "", TextCompare: false) != 0 && Operators.CompareString(txtPassword.Text, "", TextCompare: false) != 0) ? true : false) && !GetFiles(("\\\\" + text7 + "\\DatalogFiles\\" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode + "\\Sent").ToString()))
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Unable to get changes from server");
						}
						Thread.Sleep(1000);
						Application.DoEvents();
						ProgressBar.Value = 27;
						Application.DoEvents();
						ProgressBar.Value = 34;
						Application.DoEvents();
						ProgressBar.Value = 40;
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						lblStatus.Text = "Receiving data at Shop";
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 43;
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 46;
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 50;
						Application.DoEvents();
						checkFile(Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\HO\\Received\\Executed")), "Shop");
						text6 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" exec usp_DSync_ExecuteDataAtShop '[" + text7, "]','"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."))), "','"), text5), "','"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
						dataTable3 = ExecuteDataReader(text6);
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 53;
						Application.DoEvents();
						try
						{
							text3 = ((dataTable3 == null) ? "Unsuccessful" : ((dataTable3.Rows.Count > 0) ? ((Operators.CompareString(Strings.Left(dataTable3.Rows[0][0].ToString(), 3), "Err", TextCompare: false) != 0) ? "Successful" : dataTable3.Rows[0][0].ToString()) : ((!dataTable3.Rows.Count.Equals(0)) ? "Unsuccessful" : "Successful")));
						}
						catch (Exception ex21)
						{
							ProjectData.SetProjectError(ex21);
							Exception ex22 = ex21;
							ProjectData.ClearProjectError();
						}
						Application.DoEvents();
						ProgressBar.Value = 56;
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 60;
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						lblStatus.Text = "Sending data to HO";
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 63;
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 66;
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 70;
						Application.DoEvents();
						text6 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" exec usp_Dsync_PrepareDataForHO ", dataRow2[0]), " ,'"), dataRow2[1]), "', '"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."))), "', "), num4), ","), datatransferCD), ",'"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
						dataTable3 = ExecuteDataReader(text6);
						Application.DoEvents();
						ProgressBar.Value = 73;
						Application.DoEvents();
						try
						{
							text4 = ((dataTable3 == null) ? "Unsuccessful" : ((dataTable3.Rows.Count <= 0) ? "Successful" : ((Operators.CompareString(Strings.Left(dataTable3.Rows[0][0].ToString(), 3), "Err", TextCompare: false) != 0) ? "Successful" : dataTable3.Rows[0][0].ToString())));
						}
						catch (Exception ex23)
						{
							ProjectData.SetProjectError(ex23);
							Exception ex24 = ex23;
							ProjectData.ClearProjectError();
						}
						Application.DoEvents();
						ProgressBar.Value = 76;
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 80;
						Application.DoEvents();
						if ((Operators.CompareString(txtUserName.Text, "", TextCompare: false) != 0 && Operators.CompareString(txtPassword.Text, "", TextCompare: false) != 0) ? true : false)
						{
							UploadFiles(Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\HO\\Sent")), text7);
						}
						DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql3);
						if (Operators.ConditionalCompareObjectEqual(dataRow[0], "yes", TextCompare: false))
						{
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							lblStatus.Text = "Receiving data at HO";
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							ProgressBar.Value = 83;
							Application.DoEvents();
							Application.DoEvents();
							ProgressBar.Value = 86;
							Application.DoEvents();
							Application.DoEvents();
							ProgressBar.Value = 90;
							Application.DoEvents();
							Thread.Sleep(1000);
							Application.DoEvents();
							ProgressBar.Value = 93;
							Application.DoEvents();
							if (!checkFile(SrcMapDrivePath.Replace("Sent", "Received") + "\\Executed".ToString(), "HO"))
							{
								ModUtlGlobalFunctions.ShowErrorMessage("Unable to upload changes server");
							}
							text6 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" exec [" + text7, "]."), txtDatabaseName.Text), ".dbo.usp_DSync_ExecuteDataAtHO "), dataRow2[0]), " ,'"), dataRow2[1]), "','"), text5), "','"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
							dataTable3 = ExecuteDataReader(text6);
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							try
							{
								text = ((dataTable3 == null) ? "Unsuccessful" : ((dataTable3.Rows.Count > 0) ? ((Operators.CompareString(Strings.Left(dataTable3.Rows[0][0].ToString(), 3), "Err", TextCompare: false) != 0) ? "Successful" : dataTable3.Rows[0][0].ToString()) : ((!dataTable3.Rows.Count.Equals(0)) ? "Unsuccessful" : "Successful")));
							}
							catch (Exception ex25)
							{
								ProjectData.SetProjectError(ex25);
								Exception ex26 = ex25;
								ProjectData.ClearProjectError();
							}
							lblStatus.Text = "Hand Shaking";
							try
							{
								text6 = Conversions.ToString(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("select * from [" + text7, "]."), txtDatabaseName.Text), ".dbo.tblFileHSOnShop where shop_id ="), dataRow2[0]));
								DataTable dataTable4 = new DAL.DALReports().GetDataTable(text6);
								if (dataTable4.Rows.Count > 0)
								{
									foreach (DataRow row in dataTable4.Rows)
									{
										text6 = "exec [" + text7 + "]." + txtDatabaseName.Text + ".dbo.SP_SSB_UpdateStatusAtHO '" + row["File_No"].ToString() + "' ," + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ,'" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt") + "' , 'Ok'";
										SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text6, null);
										text6 = "exec SP_SSB_UpdateStatusAtShop '" + row["File_No"].ToString() + "' ," + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ,'" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt") + "' , 'Ok'";
										SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text6, null);
										text6 = Conversions.ToString(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("delete from [" + text7, "]."), txtDatabaseName.Text), ".dbo.tblFileHSOnShop where FileHSOnShop_ID =  "), row["FileHSOnShop_ID"]));
										SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text6, null);
									}
								}
							}
							catch (Exception ex27)
							{
								ProjectData.SetProjectError(ex27);
								Exception ex28 = ex27;
								ProjectData.ClearProjectError();
							}
							Application.DoEvents();
							ProgressBar.Value = 100;
							Application.DoEvents();
						}
					}
					else
					{
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						lblStatus.Text = "Receiving data at shop";
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 25;
						Application.DoEvents();
						ProgressBar.Value = 36;
						Application.DoEvents();
						ProgressBar.Value = 47;
						Application.DoEvents();
						text6 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" exec usp_DSync_ExecuteDataAtShop '[" + text7, "]','"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."))), "','"), text5), "','"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
						DataTable dataTable3 = ExecuteDataReader(text6);
						Application.DoEvents();
						ProgressBar.Value = 49;
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 50;
						Application.DoEvents();
						try
						{
							text3 = ((dataTable3 == null) ? "Unsuccessful" : ((dataTable3.Rows.Count > 0) ? ((Operators.CompareString(Strings.Left(dataTable3.Rows[0][0].ToString(), 3), "Err", TextCompare: false) != 0) ? "Successful" : dataTable3.Rows[0][0].ToString()) : ((!dataTable3.Rows.Count.Equals(0)) ? "Unsuccessful" : "Successful")));
						}
						catch (Exception ex29)
						{
							ProjectData.SetProjectError(ex29);
							Exception ex30 = ex29;
							ProjectData.ClearProjectError();
						}
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						lblStatus.Text = "Sending data to HO";
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 63;
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 66;
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 70;
						Application.DoEvents();
						text6 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" exec usp_Dsync_PrepareDataForHO ", dataRow2[0]), " ,'"), dataRow2[1]), "', '"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."))), "', "), num4), ","), datatransferCD), ",'"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
						dataTable3 = ExecuteDataReader(text6);
						Application.DoEvents();
						ProgressBar.Value = 80;
						Application.DoEvents();
						try
						{
							text4 = ((dataTable3 == null) ? "Unsuccessful" : ((dataTable3.Rows.Count <= 0) ? "Successful" : ((Operators.CompareString(Strings.Left(dataTable3.Rows[0][0].ToString(), 3), "Err", TextCompare: false) != 0) ? "Successful" : dataTable3.Rows[0][0].ToString())));
						}
						catch (Exception ex31)
						{
							ProjectData.SetProjectError(ex31);
							Exception ex32 = ex31;
							ProjectData.ClearProjectError();
						}
						Application.DoEvents();
						ProgressBar.Value = 90;
						Application.DoEvents();
						Application.DoEvents();
						ProgressBar.Value = 100;
						Application.DoEvents();
					}
					cmdStartReplication.Enabled = true;
					cmdConnect.Enabled = true;
					if ((Operators.CompareString(text2, "Successful", TextCompare: false) == 0) & (Operators.CompareString(text4, "Successful", TextCompare: false) == 0) & (Operators.CompareString(text, "Successful", TextCompare: false) == 0) & (Operators.CompareString(text3, "Successful", TextCompare: false) == 0))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReplicationCompConfirm"));
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Replication done with following error(s):", Interaction.IIf((Operators.CompareString(text2, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text2, 3), "Err", TextCompare: false) == 0), " Prepare for shop: " + text2, "")), "\r\n"), Interaction.IIf((Operators.CompareString(text3, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text3, 3), "Err", TextCompare: false) == 0), " Execute at shop: " + text3, "")), "\r\n"), Interaction.IIf((Operators.CompareString(text4, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text4, 3), "Err", TextCompare: false) == 0), " Prepare for HO: " + text4, "")), "\r\n"), Interaction.IIf((Operators.CompareString(text, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(text, 3), "Err", TextCompare: false) == 0), " Execute at HO: " + text, ""))));
					}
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
			catch (Exception ex33)
			{
				ProjectData.SetProjectError(ex33);
				Exception ex34 = ex33;
				MessageBox.Show(ex34.Message);
				cmdStartReplication.Enabled = true;
				ProjectData.ClearProjectError();
			}
			finally
			{
				cmdStartReplication.Enabled = true;
				cmdConnect.Enabled = true;
				disconnectFromNetwork(SrcMapDrivePath);
				disconnectFromNetwork("X:");
				ProgressBar.Value = 0;
				ProgressBar.Visible = false;
				SetMsg("");
				lblStatus.Text = "Total Sent Records: " + Strings.Mid(TotalSentRecords, 3, Strings.Len(TotalSentRecords)) + " - Total Received Records: " + Strings.Mid(TotalReceivedRecords, 3, Strings.Len(TotalReceivedRecords));
			}
		}
	}

	public static void DeCompressByte(string SrcPath)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(SrcPath);
		FileInfo[] files = directoryInfo.GetFiles("*.zip");
		List<long> list = new List<long>();
		FileInfo[] array = files;
		checked
		{
			foreach (FileInfo fileInfo in array)
			{
				byte[] buffer = File.ReadAllBytes(Path.Combine(SrcPath, fileInfo.Name));
				MemoryStream memoryStream = new MemoryStream(buffer);
				GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
				byte[] array2 = new byte[4];
				memoryStream.Position = memoryStream.Length - 5;
				memoryStream.Read(array2, 0, 4);
				int num = BitConverter.ToInt32(array2, 0);
				memoryStream.Position = 0L;
				byte[] array3 = new byte[num - 1 + 1];
				gZipStream.Read(array3, 0, num);
				string text = fileInfo.Name.ToString().Substring(fileInfo.Name.ToString().LastIndexOf("\\") + 1);
				text = text.Remove(text.LastIndexOf("."));
				File.WriteAllBytes(Path.Combine(SrcPath, text), array3);
				gZipStream.Dispose();
				memoryStream.Dispose();
			}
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

	private bool connectToNetwork(string ComputerName, string driveLetter, string username, string password)
	{
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo("cmd.exe", $"/C net use {driveLetter} {ComputerName} {password} /USER:{username} /PERSISTENT:NO");
			processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			Process.Start(processStartInfo).WaitForExit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	private bool disconnectFromNetwork(string driveLetter)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo("cmd.exe", $"/C net use {driveLetter} /DELETE /Yes");
		processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
		Process.Start(processStartInfo).WaitForExit();
		bool result = default(bool);
		return result;
	}

	public bool GetFiles(string SrcPath)
	{
		bool result;
		try
		{
			string username = "\"" + txtUserName.Text + "\"";
			connectToNetwork(SrcPath, "X:", username, txtPassword.Text);
			DirectoryInfo directoryInfo = new DirectoryInfo(SrcPath);
			FileInfo[] files;
			try
			{
				files = directoryInfo.GetFiles("*.encrypt");
				SrcMapDrivePath = SrcPath;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (txtPublisher.Text.Contains("\\"))
				{
					string[] array = txtPublisher.Text.Split('\\');
					SrcMapDrivePath = ("\\\\" + array[0] + "\\DatalogFiles\\" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode + "\\Sent").ToString();
				}
				else
				{
					SrcMapDrivePath = "\\\\" + txtPublisher.Text + "\\DatalogFiles\\" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode + "\\Sent";
				}
				connectToNetwork(SrcMapDrivePath, "X:", username, txtPassword.Text);
				directoryInfo = new DirectoryInfo(SrcMapDrivePath);
				try
				{
					files = directoryInfo.GetFiles("*.encrypt");
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					MessageBox.Show("Connection to HO failed. Process terminated.", "Download Files", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					SrcMapDrivePath = SrcPath;
					result = false;
					ProjectData.ClearProjectError();
					goto end_IL_0002;
				}
				ProjectData.ClearProjectError();
			}
			FileInfo[] array2 = files;
			string fullPath;
			foreach (FileInfo fileInfo in array2)
			{
				string srcMapDrivePath = SrcMapDrivePath;
				srcMapDrivePath = srcMapDrivePath + "\\" + fileInfo.Name;
				fullPath = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\HO\\Received"));
				fullPath = Path.Combine(fullPath, fileInfo.Name);
				Uri uri = new Uri(srcMapDrivePath);
				MyProject.Computer.Network.DownloadFile(uri.OriginalString, fullPath, txtUserName.Text, txtPassword.Text, showUI: false, 500000, overwrite: true);
				try
				{
					if (File.Exists(SrcMapDrivePath + "\\Transferred\\" + fileInfo.Name))
					{
						fileInfo.Delete();
					}
					else
					{
						fileInfo.MoveTo(SrcMapDrivePath + "\\Transferred\\" + fileInfo.Name);
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				string text = Strings.Mid(fileInfo.Name, 1, checked(Strings.InStr(fileInfo.Name, "_") - 1)) + ".xml";
			}
			fullPath = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\HO\\Received\\"));
			string text2 = fullPath;
			if (Strings.Len(text2) > 1)
			{
				DecryptFile(text2);
				DeCompressByte(text2);
			}
			result = true;
			end_IL_0002:;
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			if (ex8.Message.ToString().Contains("Non-negative number required.") | ex8.Message.ToString().Contains("GZip"))
			{
				Interaction.MsgBox("Process terminated. File cannot be decompressed due to following reason(s): \n1. File is not properly downloaded.\n2. Or file generated at HO is corrupt.\n" + ex8.Message);
			}
			else
			{
				Interaction.MsgBox("Process terminated. " + ex8.Message + ex8.GetType().ToString());
			}
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public object UploadFiles(string SrcPath, string strIPAddress)
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(SrcPath);
			FileInfo[] files = directoryInfo.GetFiles("*.encrypt");
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				string path = SrcPath;
				path = Path.Combine(path, fileInfo.Name);
				string text = SrcMapDrivePath.Replace("Sent", "Received");
				string text2 = text;
				text = text + "\\" + fileInfo.Name;
				Uri uri = new Uri(path);
				Uri uri2 = new Uri(text);
				MyProject.Computer.Network.UploadFile(uri.OriginalString, uri2.OriginalString, txtUserName.Text, txtPassword.Text, showUI: false, 500000, (UICancelOption)(-1));
				try
				{
					if (File.Exists(SrcPath + "\\Transferred\\" + fileInfo.Name))
					{
						fileInfo.Delete();
					}
					else
					{
						fileInfo.MoveTo(Path.Combine(SrcPath, "Transferred\\" + fileInfo.Name));
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				string text3 = Strings.Mid(fileInfo.Name, 1, checked(Strings.InStr(fileInfo.Name, "_") - 1)) + ".xml";
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Interaction.MsgBox(ex4.Message);
			ProjectData.ClearProjectError();
		}
		object result = default(object);
		return result;
	}

	public bool checkFile(string SrcPath, string CheckFilesAt)
	{
		string path = Path.Combine(SrcPath, "0.xml");
		bool result = default(bool);
		try
		{
			if (Operators.CompareString(CheckFilesAt, "Shop", TextCompare: false) == 0)
			{
				if (!File.Exists(path))
				{
					FileStream fileStream = File.Create(path);
				}
			}
			else if (Operators.CompareString(CheckFilesAt, "HO", TextCompare: false) == 0)
			{
				if (!File.Exists(path))
				{
					FileStream fileStream2 = File.Create(path);
				}
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Connection to HO failed. Process terminated.", "Check HO Files", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static byte[] CreateKey(string strPassword)
	{
		char[] array = strPassword.ToCharArray();
		int upperBound = array.GetUpperBound(0);
		checked
		{
			byte[] array2 = new byte[upperBound + 1];
			int upperBound2 = array.GetUpperBound(0);
			int num = 0;
			int num3;
			while (true)
			{
				int num2 = num;
				num3 = upperBound2;
				if (num2 > num3)
				{
					break;
				}
				array2[num] = (byte)Strings.Asc(array[num]);
				num++;
			}
			SHA512Managed sHA512Managed = new SHA512Managed();
			byte[] array3 = sHA512Managed.ComputeHash(array2);
			byte[] array4 = new byte[32];
			int num4 = 0;
			int num5;
			do
			{
				array4[num4] = array3[num4];
				num4++;
				num5 = num4;
				num3 = 31;
			}
			while (num5 <= num3);
			return array4;
		}
	}

	public static byte[] CreateIV(string strPassword)
	{
		char[] array = strPassword.ToCharArray();
		int upperBound = array.GetUpperBound(0);
		checked
		{
			byte[] array2 = new byte[upperBound + 1];
			int upperBound2 = array.GetUpperBound(0);
			int num = 0;
			int num3;
			while (true)
			{
				int num2 = num;
				num3 = upperBound2;
				if (num2 > num3)
				{
					break;
				}
				array2[num] = (byte)Strings.Asc(array[num]);
				num++;
			}
			SHA512Managed sHA512Managed = new SHA512Managed();
			byte[] array3 = sHA512Managed.ComputeHash(array2);
			byte[] array4 = new byte[16];
			int num4 = 32;
			int num5;
			do
			{
				array4[num4 - 32] = array3[num4];
				num4++;
				num5 = num4;
				num3 = 47;
			}
			while (num5 <= num3);
			return array4;
		}
	}

	public static void EncryptOrDecryptFile(string strInputFile, string strOutputFile, byte[] bytKey, byte[] bytIV, string Direction)
	{
		checked
		{
			FileStream fileStream = default(FileStream);
			FileStream fileStream2 = default(FileStream);
			try
			{
				fileStream = new FileStream(strInputFile, FileMode.Open, FileAccess.Read);
				fileStream2 = new FileStream(strOutputFile, FileMode.OpenOrCreate, FileAccess.Write);
				fileStream2.SetLength(0L);
				byte[] array = new byte[4097];
				long num = 0L;
				long length = fileStream.Length;
				RijndaelManaged rijndaelManaged = new RijndaelManaged();
				CryptoStream cryptoStream = default(CryptoStream);
				if (Operators.CompareString(Direction, "Encrypt", TextCompare: false) == 0)
				{
					cryptoStream = new CryptoStream(fileStream2, rijndaelManaged.CreateEncryptor(bytKey, bytIV), CryptoStreamMode.Write);
				}
				else if (Operators.CompareString(Direction, "Decrypt", TextCompare: false) == 0)
				{
					cryptoStream = new CryptoStream(fileStream2, rijndaelManaged.CreateDecryptor(bytKey, bytIV), CryptoStreamMode.Write);
				}
				int num2;
				for (; num < length; num += num2)
				{
					num2 = fileStream.Read(array, 0, 4096);
					cryptoStream.Write(array, 0, num2);
				}
				cryptoStream.Close();
				fileStream.Close();
				fileStream2.Close();
				if (Operators.CompareString(Direction, "Encrypt", TextCompare: false) == 0)
				{
					FileInfo fileInfo = new FileInfo(strInputFile);
					fileInfo.Delete();
				}
				if (Operators.CompareString(Direction, "Decrypt", TextCompare: false) == 0)
				{
					FileInfo fileInfo2 = new FileInfo(strInputFile);
					fileInfo2.Delete();
				}
			}
			catch (Exception projectError) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				ProjectData.SetProjectError(projectError);
				return Information.Err().Number == 53;
			}).Invoke())
			{
				MessageBox.Show("Please check to make sure the path and filename are correct and if the file exists. \n" + strInputFile);
				ProjectData.ClearProjectError();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				fileStream.Close();
				fileStream2.Close();
				if (Operators.CompareString(Direction, "Decrypt", TextCompare: false) == 0)
				{
					MessageBox.Show("File '" + strInputFile.Remove(0, strInputFile.LastIndexOf("\\") + 1) + "' cannot be decrypted due to following reason(s): \n1. File is not properly downloaded.\n2. Or file generated at HO is corrupt.\n" + ex2.Message);
				}
				else
				{
					MessageBox.Show("File '" + strInputFile.Remove(0, strInputFile.LastIndexOf("\\") + 1) + "' cannot be encrypted.\n" + ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
		}
	}

	public static void DecryptFile(string strFiletoDecrypt)
	{
		string strPassword = "lumensoft";
		int num = 0;
		int startIndex = 0;
		DirectoryInfo directoryInfo = new DirectoryInfo(strFiletoDecrypt);
		FileInfo[] files = directoryInfo.GetFiles("*.encrypt");
		List<long> list = new List<long>();
		FileInfo[] array = files;
		checked
		{
			foreach (FileInfo fileInfo in array)
			{
				string text = strFiletoDecrypt + fileInfo.ToString();
				while (text.ToString().IndexOf('\\', startIndex) != -1)
				{
					num = text.ToString().IndexOf('\\', startIndex);
					startIndex = num + 1;
				}
				string text2 = text.ToString().Substring(0, text.Length - 8);
				string text3 = text.ToString().Substring(0, num + 1);
				text2 = text2.Substring(num + 1);
				text2 = text3 + text2.Replace('_', '.');
				byte[] bytKey = CreateKey(strPassword);
				byte[] bytIV = CreateIV(strPassword);
				EncryptOrDecryptFile(strFiletoDecrypt + fileInfo.ToString(), text2, bytKey, bytIV, "Decrypt");
			}
		}
	}

	public DataTable ExecuteDataReader(string strsql)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		SqlDataReader sqlDataReader = default(SqlDataReader);
		DataTable result;
		try
		{
			sqlCommand.Connection = sqlConnection;
			sqlConnection.InfoMessage += ProgressStatus;
			sqlCommand = sqlConnection.CreateCommand();
			sqlCommand.CommandText = strsql;
			sqlCommand.CommandTimeout = 0;
			sqlDataReader = sqlCommand.ExecuteReader();
			dataTable.Load(sqlDataReader);
			sqlDataReader.Close();
			sqlConnection.Close();
			result = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlDataReader?.Close();
			if (dataTable.Rows.Count <= 0)
			{
				if (dataTable.Columns.Count == 0)
				{
					DataColumn column = new DataColumn("Column1", typeof(string));
					dataTable.Columns.Add(column);
				}
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = "Err " + ex2.Message;
				dataTable.Rows.Add(dataRow);
			}
			sqlConnection?.Close();
			result = dataTable;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void btnDiagnose_Click(object sender, EventArgs e)
	{
		try
		{
			frmCheckList frmCheckList2 = new frmCheckList(Name, txtPublisher.Text, Dns.GetHostByName(txtPublisher.Text).AddressList[0].ToString());
			frmCheckList2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	/// <summary>
	///  chage by farooq  and help for the user  ' change by farooq 3273
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void BtnHelpText_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.Help;
	}

	private void lblServer_Click(object sender, EventArgs e)
	{
		if (Cursor == Cursors.Help)
		{
			Control control = (Control)sender;
			Cursor = Cursors.Default;
			procShowHelp(control);
		}
	}

	private void procShowHelp(Control Control)
	{
		checked
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				string name = Control.Name;
				if (Operators.CompareString(name, "lblServer", TextCompare: false) == 0 || Operators.CompareString(name, "txtServerName", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine("Server Name");
					string caption = stringBuilder.ToString();
					Point location = new Point(Control.Location.X + 100, Control.Location.Y + 168);
					Help.ShowPopup(Control, caption, location);
					return;
				}
				Point location2;
				if (Operators.CompareString(name, "LblDatabase", TextCompare: false) == 0 || Operators.CompareString(name, "txtDatabaseName", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine("Connected database name");
					string caption2 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 100, Control.Location.Y + 168);
					Help.ShowPopup(Control, caption2, location2);
					return;
				}
				if (Operators.CompareString(name, "lblPublisherName", TextCompare: false) == 0 || Operators.CompareString(name, "txtPublisher", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine("Publisher Name");
					string caption3 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 150, Control.Location.Y + 168);
					Help.ShowPopup(Control, caption3, location2);
					return;
				}
				if (Operators.CompareString(name, "lblPublicationName", TextCompare: false) == 0 || Operators.CompareString(name, "txtPublicationName", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine("Publication name of server");
					string caption4 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 150, Control.Location.Y + 168);
					Help.ShowPopup(Control, caption4, location2);
					return;
				}
				switch (name)
				{
				case "grpBox_RemoteLoginInfo":
				case "lbl1":
				case "txtUserName":
				case "txt_R_Password":
				case "txtPassword":
					if (true)
					{
						stringBuilder.AppendLine("To transfer the data from head office to shop and vice versa, system");
						stringBuilder.AppendLine("requires user name and password of head office.");
						stringBuilder.AppendLine(" ");
						stringBuilder.AppendLine("Note: No data will be transferred without entering user name and password");
						string caption5 = stringBuilder.ToString();
						Point location3 = new Point(grpBox_RemoteLoginInfo.Location.X + Control.Location.X, Control.Location.Y + 168);
						Help.ShowPopup(Control, caption5, location3);
						return;
					}
					break;
				}
				switch (name)
				{
				case "MtxtIP1":
				{
					stringBuilder.AppendLine("You can enter IP address of head office in this field and system will always transfer");
					stringBuilder.AppendLine("the data via this IP address. If system does not find this IP address or fails to data ");
					stringBuilder.AppendLine("transfer via this IP address then system will check other IP addresses which you can");
					stringBuilder.AppendLine("mention in the lower fields and system will transfer the data via those IP addresses.");
					string caption9 = stringBuilder.ToString();
					Point location5 = new Point(GrpBoxIP.Location.X + Control.Location.X, FrameReplication.Location.Y + GrpBoxIP.Location.Y + Control.Location.Y + 168);
					Help.ShowPopup(Control, caption9, location5);
					break;
				}
				case "MtxtIP2":
				{
					stringBuilder.AppendLine("You can also enter second IP address in this field and if system does");
					stringBuilder.AppendLine("not find the IP address mentioned in the upper field or fails to data");
					stringBuilder.AppendLine("transfer via that IP address then system will transfer the data via this");
					stringBuilder.AppendLine("IP address if you have mentioned in this field.");
					string caption8 = stringBuilder.ToString();
					location2 = new Point(GrpBoxIP.Location.X + Control.Location.X, FrameReplication.Location.Y + GrpBoxIP.Location.Y + Control.Location.Y + 168);
					Help.ShowPopup(Control, caption8, location2);
					break;
				}
				case "MtxtIP3":
				{
					stringBuilder.AppendLine("You can also enter third IP address in this field and if system does");
					stringBuilder.AppendLine("not find the IP addresses mentioned in the upper fields or fails to");
					stringBuilder.AppendLine("transfer the data via the above mentioned IP addresses then system");
					stringBuilder.AppendLine("will transfer the data via this IP address if you have mentioned in this");
					stringBuilder.AppendLine("field.");
					stringBuilder.AppendLine(" ");
					stringBuilder.AppendLine("Note: If system does not find any IP addresses in these three fields ");
					stringBuilder.AppendLine("or fails to data transfer via these IP addresses, then system wil get");
					stringBuilder.AppendLine("the IP address of 'Publisher' and transfer the data via that IP address.");
					string caption7 = stringBuilder.ToString();
					location2 = new Point(GrpBoxIP.Location.X + Control.Location.X, FrameReplication.Location.Y + GrpBoxIP.Location.Y + Control.Location.Y + 168);
					Help.ShowPopup(Control, caption7, location2);
					break;
				}
				case "lblStatus":
				{
					stringBuilder.AppendLine("Replication status . ");
					string caption6 = stringBuilder.ToString();
					Point location4 = new Point(GroupBox2.Location.X + Control.Location.X + 150, GroupBox2.Location.Y + Control.Location.Y + 168);
					Help.ShowPopup(Control, caption6, location4);
					break;
				}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}
}
