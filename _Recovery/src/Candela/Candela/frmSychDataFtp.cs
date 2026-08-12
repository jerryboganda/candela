using System;
using System.Collections;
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
using SQLMERGXLib;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSychDataFtp : Form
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

	[AccessedThroughProperty("BGWPrepareForShop")]
	private BackgroundWorker _BGWPrepareForShop;

	[AccessedThroughProperty("BGWUploadForShop")]
	private BackgroundWorker _BGWUploadForShop;

	[AccessedThroughProperty("BGWDownloadByHO")]
	private BackgroundWorker _BGWDownloadByHO;

	[AccessedThroughProperty("BGWExecuteAtHO")]
	private BackgroundWorker _BGWExecuteAtHO;

	[AccessedThroughProperty("lblHOStatus")]
	private Label _lblHOStatus;

	[AccessedThroughProperty("PrgBarHO")]
	private ProgressBar _PrgBarHO;

	[AccessedThroughProperty("tmrCheckCompletion")]
	private System.Windows.Forms.Timer _tmrCheckCompletion;

	[AccessedThroughProperty("grpMethod")]
	private GroupBox _grpMethod;

	[AccessedThroughProperty("rdoComplete")]
	private RadioButton _rdoComplete;

	[AccessedThroughProperty("rdoPartial")]
	private RadioButton _rdoPartial;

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

	private DataRow shopInfom;

	private int PacketSizes;

	private string HoIPAddress;

	private string strLinkServer;

	private string HOCandelaPath;

	private string strFTPServer;

	private string strFTPUser;

	private string strFTPPassword;

	private string strCompanyName;

	private string strFTPRcvPath;

	private string strFTPSendPath;

	private string strPrepForHO;

	private string strPrepForShop;

	private string strHoUpload;

	private string strShopUpload;

	private string strHoDownload;

	private string strShopDownload;

	private string strExecAtShop;

	private string strExecAtHO;

	private string strFrontWorkDone;

	private string strBackWorkDone;

	private string strHoSession;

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

	internal virtual BackgroundWorker BGWPrepareForShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _BGWPrepareForShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BGWPrepareForShop = value;
		}
	}

	internal virtual BackgroundWorker BGWUploadForShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _BGWUploadForShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RunWorkerCompletedEventHandler value2 = BGWUploadForShop_RunWorkerCompleted;
			DoWorkEventHandler value3 = BGWUploadForShop_DoWork;
			if (_BGWUploadForShop != null)
			{
				_BGWUploadForShop.RunWorkerCompleted -= value2;
				_BGWUploadForShop.DoWork -= value3;
			}
			_BGWUploadForShop = value;
			if (_BGWUploadForShop != null)
			{
				_BGWUploadForShop.RunWorkerCompleted += value2;
				_BGWUploadForShop.DoWork += value3;
			}
		}
	}

	internal virtual BackgroundWorker BGWDownloadByHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BGWDownloadByHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RunWorkerCompletedEventHandler value2 = BGWDownloadByShop_RunWorkerCompleted;
			DoWorkEventHandler value3 = BGWDownloadByShop_DoWork;
			if (_BGWDownloadByHO != null)
			{
				_BGWDownloadByHO.RunWorkerCompleted -= value2;
				_BGWDownloadByHO.DoWork -= value3;
			}
			_BGWDownloadByHO = value;
			if (_BGWDownloadByHO != null)
			{
				_BGWDownloadByHO.RunWorkerCompleted += value2;
				_BGWDownloadByHO.DoWork += value3;
			}
		}
	}

	internal virtual BackgroundWorker BGWExecuteAtHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BGWExecuteAtHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DoWorkEventHandler value2 = BGWExecuteAtHO_DoWork;
			RunWorkerCompletedEventHandler value3 = BGWExecuteAtHO_RunWorkerCompleted;
			if (_BGWExecuteAtHO != null)
			{
				_BGWExecuteAtHO.DoWork -= value2;
				_BGWExecuteAtHO.RunWorkerCompleted -= value3;
			}
			_BGWExecuteAtHO = value;
			if (_BGWExecuteAtHO != null)
			{
				_BGWExecuteAtHO.DoWork += value2;
				_BGWExecuteAtHO.RunWorkerCompleted += value3;
			}
		}
	}

	internal virtual Label lblHOStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblHOStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblHOStatus = value;
		}
	}

	internal virtual ProgressBar PrgBarHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrgBarHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrgBarHO = value;
		}
	}

	internal virtual System.Windows.Forms.Timer tmrCheckCompletion
	{
		[DebuggerNonUserCode]
		get
		{
			return _tmrCheckCompletion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tmrCheckCompletion_Tick;
			if (_tmrCheckCompletion != null)
			{
				_tmrCheckCompletion.Tick -= value2;
			}
			_tmrCheckCompletion = value;
			if (_tmrCheckCompletion != null)
			{
				_tmrCheckCompletion.Tick += value2;
			}
		}
	}

	internal virtual GroupBox grpMethod
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMethod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMethod = value;
		}
	}

	internal virtual RadioButton rdoComplete
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoComplete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoComplete = value;
		}
	}

	internal virtual RadioButton rdoPartial
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoPartial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoPartial = value;
		}
	}

	public frmSychDataFtp()
	{
		base.KeyDown += frmSychData_KeyDown;
		base.Load += frmSychData_Load;
		base.FormClosing += frmSychDataFtp_FormClosing;
		__ENCAddToList(this);
		TotalSentRecords = "";
		TotalReceivedRecords = "";
		datatransferCD = 0;
		SrcMapDrivePath = "";
		PacketSizes = 5000;
		strFrontWorkDone = "";
		strBackWorkDone = "";
		strHoSession = "";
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
		this.chkCmdShell = new System.Windows.Forms.CheckBox();
		this.GrpBoxIP = new System.Windows.Forms.GroupBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.MtxtIP3 = new System.Windows.Forms.MaskedTextBox();
		this.MtxtIP1 = new System.Windows.Forms.MaskedTextBox();
		this.MtxtIP2 = new System.Windows.Forms.MaskedTextBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lblHOStatus = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.PrgBarHO = new System.Windows.Forms.ProgressBar();
		this.lblMsg = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.ProgressBar = new System.Windows.Forms.ProgressBar();
		this.lblStopWatch = new System.Windows.Forms.Label();
		this.lblConnect = new System.Windows.Forms.Label();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.cmdStartReplication = new System.Windows.Forms.Button();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.BGWPrepareForShop = new System.ComponentModel.BackgroundWorker();
		this.BGWUploadForShop = new System.ComponentModel.BackgroundWorker();
		this.BGWDownloadByHO = new System.ComponentModel.BackgroundWorker();
		this.BGWExecuteAtHO = new System.ComponentModel.BackgroundWorker();
		this.tmrCheckCompletion = new System.Windows.Forms.Timer(this.components);
		this.grpMethod = new System.Windows.Forms.GroupBox();
		this.rdoPartial = new System.Windows.Forms.RadioButton();
		this.rdoComplete = new System.Windows.Forms.RadioButton();
		this.GroupBox1.SuspendLayout();
		this.grpBox_RemoteLoginInfo.SuspendLayout();
		this.FrameReplication.SuspendLayout();
		this.GrpBoxIP.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.grpMethod.SuspendLayout();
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
		this.lblTitle.Text = "Data Synchronization via FTP Server";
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
		this.grpBox_RemoteLoginInfo.Visible = false;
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
		this.FrameReplication.Controls.Add(this.grpMethod);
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
		this.GroupBox2.Controls.Add(this.lblHOStatus);
		this.GroupBox2.Controls.Add(this.btnExit);
		this.GroupBox2.Controls.Add(this.PrgBarHO);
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
		this.lblHOStatus.AutoSize = true;
		this.lblHOStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.lblHOStatus;
		location = new System.Drawing.Point(507, 46);
		label15.Location = location;
		this.lblHOStatus.Name = "lblHOStatus";
		System.Windows.Forms.Label label16 = this.lblHOStatus;
		size = new System.Drawing.Size(51, 13);
		label16.Size = size;
		this.lblHOStatus.TabIndex = 12;
		this.lblHOStatus.Text = "Status :";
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
		System.Windows.Forms.ProgressBar prgBarHO = this.PrgBarHO;
		location = new System.Drawing.Point(510, 9);
		prgBarHO.Location = location;
		this.PrgBarHO.Name = "PrgBarHO";
		System.Windows.Forms.ProgressBar prgBarHO2 = this.PrgBarHO;
		size = new System.Drawing.Size(484, 23);
		prgBarHO2.Size = size;
		this.PrgBarHO.TabIndex = 11;
		this.lblMsg.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblMsg;
		location = new System.Drawing.Point(69, 55);
		label17.Location = location;
		this.lblMsg.Name = "lblMsg";
		System.Windows.Forms.Label label18 = this.lblMsg;
		size = new System.Drawing.Size(0, 13);
		label18.Size = size;
		this.lblMsg.TabIndex = 2;
		this.lblStatus.AutoSize = true;
		this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.lblStatus;
		location = new System.Drawing.Point(12, 46);
		label19.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label20 = this.lblStatus;
		size = new System.Drawing.Size(51, 13);
		label20.Size = size;
		this.lblStatus.TabIndex = 1;
		this.lblStatus.Text = "Status :";
		System.Windows.Forms.ProgressBar progressBar = this.ProgressBar;
		location = new System.Drawing.Point(12, 9);
		progressBar.Location = location;
		this.ProgressBar.Name = "ProgressBar";
		System.Windows.Forms.ProgressBar progressBar2 = this.ProgressBar;
		size = new System.Drawing.Size(484, 23);
		progressBar2.Size = size;
		this.ProgressBar.TabIndex = 0;
		this.lblStopWatch.AutoSize = true;
		this.lblStopWatch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblStopWatch.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblStopWatch.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label21 = this.lblStopWatch;
		location = new System.Drawing.Point(393, 138);
		label21.Location = location;
		this.lblStopWatch.Name = "lblStopWatch";
		System.Windows.Forms.Label label22 = this.lblStopWatch;
		size = new System.Drawing.Size(113, 31);
		label22.Size = size;
		this.lblStopWatch.TabIndex = 3;
		this.lblStopWatch.Text = "00:00:00";
		this.lblStopWatch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblConnect.AutoSize = true;
		this.lblConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblConnect.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label23 = this.lblConnect;
		location = new System.Drawing.Point(391, 30);
		label23.Location = location;
		this.lblConnect.Name = "lblConnect";
		System.Windows.Forms.Label label24 = this.lblConnect;
		size = new System.Drawing.Size(187, 29);
		label24.Size = size;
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
		this.grpMethod.Controls.Add(this.rdoComplete);
		this.grpMethod.Controls.Add(this.rdoPartial);
		System.Windows.Forms.GroupBox groupBox7 = this.grpMethod;
		location = new System.Drawing.Point(727, 19);
		groupBox7.Location = location;
		this.grpMethod.Name = "grpMethod";
		System.Windows.Forms.GroupBox groupBox8 = this.grpMethod;
		size = new System.Drawing.Size(149, 85);
		groupBox8.Size = size;
		this.grpMethod.TabIndex = 11;
		this.grpMethod.TabStop = false;
		this.grpMethod.Text = "Transfer Method";
		this.rdoPartial.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoPartial;
		location = new System.Drawing.Point(19, 25);
		radioButton.Location = location;
		this.rdoPartial.Name = "rdoPartial";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoPartial;
		size = new System.Drawing.Size(54, 17);
		radioButton2.Size = size;
		this.rdoPartial.TabIndex = 0;
		this.rdoPartial.TabStop = true;
		this.rdoPartial.Text = "Partial";
		this.rdoPartial.UseVisualStyleBackColor = true;
		this.rdoComplete.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoComplete;
		location = new System.Drawing.Point(19, 53);
		radioButton3.Location = location;
		this.rdoComplete.Name = "rdoComplete";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoComplete;
		size = new System.Drawing.Size(69, 17);
		radioButton4.Size = size;
		this.rdoComplete.TabIndex = 1;
		this.rdoComplete.TabStop = true;
		this.rdoComplete.Text = "Complete";
		this.rdoComplete.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 746);
		this.ClientSize = size;
		this.Controls.Add(this.FrameReplication);
		this.Controls.Add(this.GroupBox1);
		this.KeyPreview = true;
		this.Name = "frmSychDataFtp";
		this.Text = "Data Synchronization via FTP Server";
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
		this.grpMethod.ResumeLayout(false);
		this.grpMethod.PerformLayout();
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

	public bool ConnectToServer(string strServerName, string strUserName, string strpassword, bool blnWindowsAuth = false)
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

	private void frmSychDataFtp_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
			if ((Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0) & (Operators.CompareString(strHoSession, "Ready", TextCompare: false) == 0))
			{
				MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "Shop", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode, HoIPAddress, txtDatabaseName.Text, atRemote: true);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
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
		lblHOStatus.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point);
		short num = 0;
		num = Conversions.ToShort(Interaction.IIf(global::Utility.Utility.GetSystemConfigurationValue("IsNewWayTransfer").Trim().Length > 0, global::Utility.Utility.GetSystemConfigurationValue("IsNewWayTransfer"), 0));
		if (num > 0)
		{
			rdoPartial.Checked = true;
		}
		else
		{
			rdoComplete.Checked = true;
		}
	}

	public string GetPublisherName()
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

	public void ftpUpload(string ftpPath, string localPath, string ftpHost, string ftpUserName, string ftpPassword)
	{
		string text = "";
		bool flag = true;
		if (Operators.CompareString(ftpPath.ToString().Substring(1, 1), "/", TextCompare: false) != 0)
		{
			ftpPath = "/" + ftpPath.ToString();
		}
		ftpPath = ftpPath.ToString().Replace("\\", "/");
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(localPath);
			FileInfo[] files = directoryInfo.GetFiles("*.encrypt");
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				FtpWebRequest ftpWebRequest = (FtpWebRequest)WebRequest.Create(new Uri("ftp://" + ftpHost.ToString() + ftpPath.ToString() + fileInfo.Name));
				ftpWebRequest.Method = "STOR";
				ftpWebRequest.Timeout = 500000;
				ftpWebRequest.Credentials = new NetworkCredential(ftpUserName.ToString(), ftpPassword.ToString());
				byte[] array2 = File.ReadAllBytes(localPath.ToString() + fileInfo.Name);
				ftpWebRequest.ContentLength = array2.Length;
				Stream requestStream = ftpWebRequest.GetRequestStream();
				requestStream.Write(array2, 0, array2.Length);
				requestStream.Close();
				requestStream.Dispose();
				FtpWebResponse ftpWebResponse = (FtpWebResponse)ftpWebRequest.GetResponse();
				text = text + "\r\n" + fileInfo.Name + " " + ftpWebResponse.StatusDescription.ToString();
				try
				{
					if (File.Exists(localPath + "Transferred\\" + fileInfo.Name))
					{
						fileInfo.Delete();
					}
					else
					{
						fileInfo.MoveTo(localPath + "Transferred\\" + fileInfo.Name);
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				try
				{
					string text2 = Strings.Mid(fileInfo.Name, 1, checked(Strings.InStr(fileInfo.Name, "_") - 1)) + ".xml";
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				ftpWebResponse.Close();
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			strShopUpload = "Successful";
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			strShopUpload = "Unsuccessful. Upload cannot be completed due to following reason(s):\n1. FTP folder doesn't exist.\n2. File not found or in use.\n3. FTP server is not reachable.\nError Details: " + ex6.Message;
			ProjectData.ClearProjectError();
		}
		finally
		{
			if (rdoComplete.Checked)
			{
				Application.DoEvents();
				Application.DoEvents();
				lblHOStatus.Text = "Status: Downloading at HO";
				PrgBarHO.Value = 75;
				Application.DoEvents();
				Application.DoEvents();
				BGWDownloadByHO.RunWorkerAsync("Download");
			}
			else
			{
				strHoDownload = "Successful";
				strExecAtHO = "Successful";
				strBackWorkDone = "Completed";
			}
		}
	}

	public void ftpDownload(string ftpPath, string localPath, string ftpHost, string ftpUserName, string ftpPassword)
	{
		try
		{
			Application.DoEvents();
			Application.DoEvents();
			SetMsg("Downloading at shop");
			ProgressBar.Value = 55;
			Application.DoEvents();
			Application.DoEvents();
			string text = "";
			bool value = true;
			if (Operators.CompareString(ftpPath.ToString().Substring(1, 1), "/", TextCompare: false) != 0)
			{
				ftpPath = "/" + ftpPath.ToString();
			}
			ftpPath = ftpPath.ToString().Replace("\\", "/");
			try
			{
				FtpWebRequest ftpWebRequest = (FtpWebRequest)WebRequest.Create("ftp://" + ftpHost + ftpPath);
				ftpWebRequest.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
				ftpWebRequest.KeepAlive = true;
				ftpWebRequest.Method = "NLST";
				ftpWebRequest.Proxy = null;
				StreamReader streamReader = new StreamReader(ftpWebRequest.GetResponse().GetResponseStream());
				object obj = streamReader.ReadToEnd().Split('\r');
				foreach (object item in (IEnumerable)obj)
				{
					string text2 = Conversions.ToString(item);
					text2 = text2.Trim();
					switch (text2)
					{
					default:
						if (text2.Contains(".encrypt"))
						{
							break;
						}
						goto case "..";
					case "..":
					case ".":
					case null:
					case "":
						if (true)
						{
							continue;
						}
						break;
					}
					FileStream fileStream = new FileStream(localPath.ToString() + text2, FileMode.Create);
					FtpWebRequest ftpWebRequest2 = (FtpWebRequest)WebRequest.Create(new Uri("ftp://" + ftpHost + ftpPath + text2));
					ftpWebRequest2.Method = "RETR";
					ftpWebRequest2.Timeout = 500000;
					ftpWebRequest2.UseBinary = Convert.ToBoolean(value);
					ftpWebRequest2.Credentials = new NetworkCredential(ftpUserName.ToString(), ftpPassword.ToString());
					FtpWebResponse ftpWebResponse = (FtpWebResponse)ftpWebRequest2.GetResponse();
					Stream responseStream = ftpWebResponse.GetResponseStream();
					int num = 2048;
					byte[] array = new byte[checked(num - 1 + 1)];
					for (int num2 = responseStream.Read(array, 0, num); num2 > 0; num2 = responseStream.Read(array, 0, num))
					{
						fileStream.Write(array, 0, num2);
					}
					responseStream.Close();
					responseStream.Dispose();
					fileStream.Close();
					fileStream.Dispose();
					ftpWebResponse.Close();
					text = text + "\r\n" + text2 + " " + ftpWebResponse.StatusDescription.ToString();
					ftpWebRequest2 = (FtpWebRequest)WebRequest.Create(new Uri("ftp://" + ftpHost + ftpPath + text2));
					ftpWebRequest2.Method = "RENAME";
					ftpWebRequest2.Timeout = 500000;
					ftpWebRequest2.UseBinary = true;
					ftpWebRequest2.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
					ftpWebRequest2.RenameTo = ftpPath + "Received/" + text2;
					try
					{
						ftpWebResponse = (FtpWebResponse)ftpWebRequest2.GetResponse();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						if ((ftpWebResponse.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailableOrBusy) | (ftpWebResponse.StatusCode == FtpStatusCode.ClosingData))
						{
							ftpWebRequest2 = (FtpWebRequest)WebRequest.Create(new Uri("ftp://" + ftpHost + ftpPath + text2));
							ftpWebRequest2.Method = "DELE";
							ftpWebRequest2.Timeout = 500000;
							ftpWebRequest2.UseBinary = true;
							ftpWebRequest2.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
							try
							{
								ftpWebResponse = (FtpWebResponse)ftpWebRequest2.GetResponse();
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								ProjectData.ClearProjectError();
							}
						}
						ProjectData.ClearProjectError();
					}
					responseStream = ftpWebResponse.GetResponseStream();
					responseStream.Close();
					responseStream.Dispose();
					ftpWebResponse.Close();
				}
				streamReader.Close();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				strShopDownload = "Successful";
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				strShopDownload = "Unsuccessful. Download cannot be completed due to following reason(s):\n1. FTP folder doesn't exist.\n2. File not found or in use.\n3. FTP server is not reachable.\nError Details: " + ex6.Message;
				ProjectData.ClearProjectError();
			}
			Application.DoEvents();
			Application.DoEvents();
			if (rdoComplete.Checked)
			{
				SetMsg("Executing at shop");
			}
			ProgressBar.Value = 80;
			Application.DoEvents();
			Application.DoEvents();
			DecryptFile(localPath);
			DeCompressByte(localPath);
			if (rdoComplete.Checked)
			{
				string strsql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" exec usp_DSync_ExecuteDataAtShop '[" + HoIPAddress, "]','"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."))), "','"), strLinkServer), "','"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
				DataTable dataTable = ExecuteDataReader(strsql);
				try
				{
					if (dataTable == null)
					{
						strExecAtShop = "Unsuccessful";
					}
					else if (dataTable.Rows.Count > 0)
					{
						if (Operators.CompareString(Strings.Left(dataTable.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
						{
							strExecAtShop = dataTable.Rows[0][0].ToString();
						}
						else
						{
							strExecAtShop = "Successful";
						}
					}
					else if (dataTable.Rows.Count.Equals(0))
					{
						strExecAtShop = "Successful";
					}
					else
					{
						strExecAtShop = "Unsuccessful";
					}
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					ProjectData.ClearProjectError();
				}
				Application.DoEvents();
				Application.DoEvents();
				SetMsg("Executing at shop complete");
			}
			else
			{
				strExecAtShop = "Successful";
			}
			ProgressBar.Value = 100;
			Application.DoEvents();
			Application.DoEvents();
		}
		catch (Exception ex9)
		{
			ProjectData.SetProjectError(ex9);
			Exception ex10 = ex9;
			if (ex10.Message.ToString().Contains("Non-negative number required.") | ex10.Message.ToString().Contains("GZip"))
			{
				strShopDownload = "Unsuccessful. File cannot be decompressed due to following reason(s): \n1. File is not properly downloaded.\n2. Or file generated at HO is corrupt.\n" + ex10.Message;
			}
			else
			{
				strShopDownload = "Unsuccessful. " + ex10.Message;
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			strFrontWorkDone = "Completed";
		}
	}

	private void cmdStartReplication_Click(object sender, EventArgs e)
	{
		try
		{
			cmdStartReplication.Enabled = false;
			btnDiagnose.Enabled = false;
			cmdConnect.Enabled = false;
			grpMethod.Enabled = false;
			try
			{
				string text = "";
				text = MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: true, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
				if (Operators.CompareString(text, "Ready", TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Data transfer already in process. Please try again later. Status: " + text);
					cmdStartReplication.Enabled = true;
					btnDiagnose.Enabled = true;
					cmdConnect.Enabled = true;
					grpMethod.Enabled = true;
					return;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage("Error while checking already in process data transfer. " + ex2.Message);
				cmdStartReplication.Enabled = true;
				btnDiagnose.Enabled = true;
				cmdConnect.Enabled = true;
				grpMethod.Enabled = true;
				ProjectData.ClearProjectError();
				return;
			}
			tmrCheckCompletion.Enabled = true;
			tmrCheckCompletion.Start();
			ProgressBar.Minimum = 0;
			ProgressBar.Maximum = 100;
			ProgressBar.Value = 0;
			PrgBarHO.Minimum = 0;
			PrgBarHO.Maximum = 100;
			PrgBarHO.Value = 0;
			SetMsg("");
			lblHOStatus.Text = "Status: ";
			Application.DoEvents();
			Application.DoEvents();
			SetMsg("Checking folders and files");
			Thread.Sleep(500);
			ProgressBar.Value = 1;
			Application.DoEvents();
			Application.DoEvents();
			string fullPath = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\"));
			if (!Directory.Exists(Path.Combine(fullPath, "DatalogFiles\\HO")))
			{
				Directory.CreateDirectory(Path.Combine(fullPath, "DatalogFiles\\HO\\Sent\\Transferred"));
				Directory.CreateDirectory(Path.Combine(fullPath, "DatalogFiles\\HO\\Received\\Executed"));
			}
			SetMsg("Checking folder rights");
			Thread.Sleep(500);
			try
			{
				if (!Conversions.ToBoolean(GetDirectorySecurity(fullPath + "DatalogFiles", "Everyone")))
				{
					AddDirectorySecurity(fullPath + "DatalogFiles", "Everyone", FileSystemRights.FullControl, AccessControlType.Allow);
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			checkFile(Path.Combine(fullPath, "DatalogFiles\\HO\\Received\\Executed\\"), "Shop");
			string commandText;
			try
			{
				Application.DoEvents();
				Application.DoEvents();
				SetMsg("Setting database configurations");
				Thread.Sleep(50);
				ProgressBar.Value = 2;
				Application.DoEvents();
				Application.DoEvents();
				commandText = "sp_configure 'show advanced options', 1  reconfigure";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				Application.DoEvents();
				Application.DoEvents();
				ProgressBar.Value = 3;
				Application.DoEvents();
				Application.DoEvents();
				commandText = "sp_configure 'xp_cmdshell', 1  reconfigure";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				Application.DoEvents();
				Application.DoEvents();
				ProgressBar.Value = 4;
				Application.DoEvents();
				Application.DoEvents();
				commandText = "sp_configure 'show advanced options', 1 RECONFIGURE";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				Application.DoEvents();
				Application.DoEvents();
				ProgressBar.Value = 5;
				Application.DoEvents();
				Application.DoEvents();
				commandText = "sp_configure 'Ole Automation Procedures', 1 RECONFIGURE";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			Application.DoEvents();
			Application.DoEvents();
			ProgressBar.Value = 6;
			Application.DoEvents();
			Application.DoEvents();
			commandText = "EXEC sp_configure 'clr enabled', 1 RECONFIGURE WITH OVERRIDE";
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
			Application.DoEvents();
			Application.DoEvents();
			ProgressBar.Value = 7;
			Application.DoEvents();
			Application.DoEvents();
			commandText = "EXEC sp_dbcmptlevel " + txtDatabaseName.Text + ", 90";
			try
			{
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				ProjectData.ClearProjectError();
			}
			Application.DoEvents();
			Application.DoEvents();
			ProgressBar.Value = 8;
			Application.DoEvents();
			Application.DoEvents();
			commandText = "alter database " + txtDatabaseName.Text + " set trustworthy on";
			try
			{
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				ProjectData.ClearProjectError();
			}
			try
			{
				Application.DoEvents();
				Application.DoEvents();
				if (rdoComplete.Checked)
				{
					SetMsg("Checking HO Connectivity");
				}
				Thread.Sleep(50);
				ProgressBar.Value = 10;
				Application.DoEvents();
				Application.DoEvents();
				if (rdoComplete.Checked)
				{
					short num = 1;
					short num2;
					short num3;
					do
					{
						if (num < 4)
						{
							MaskedTextBox maskedTextBox = (MaskedTextBox)GrpBoxIP.Controls["MtxtIP" + Conversions.ToString((int)num)];
							if (Operators.CompareString(maskedTextBox.Text.Trim(), string.Empty, TextCompare: false) != 0)
							{
								if (!Regex.IsMatch(maskedTextBox.Text.Trim(), "\\b(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\b"))
								{
									ModUtlGlobalFunctions.ShowInformationMessage("Please enter valid ip address");
									maskedTextBox.SelectAll();
									maskedTextBox.Focus();
									MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
									tmrCheckCompletion.Stop();
									tmrCheckCompletion.Enabled = false;
									cmdStartReplication.Enabled = true;
									cmdConnect.Enabled = true;
									btnDiagnose.Enabled = true;
									grpMethod.Enabled = true;
									ProgressBar.Value = 0;
									return;
								}
								HoIPAddress = maskedTextBox.Text.Trim();
								if (chkCmdShell.Checked)
								{
									string strSql = "set nocount on CREATE TABLE  #t_ip (ip varchar(255))  DECLARE  @PingSql varchar(1000) SELECT @PingSql = 'ping ' + '" + HoIPAddress + "'  INSERT INTO  #t_ip EXEC master.dbo.xp_cmdshell @PingSql  SELECT * FROM #t_ip  IF  EXISTS (SELECT TOP 2 * FROM #t_ip WHERE IP =  'Request timed out' )  BEGIN  DROP TABLE #t_ip RETURN END  DROP TABLE #t_ip ";
									DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
									Application.DoEvents();
									Application.DoEvents();
									if (dataTable.Rows[3][0].ToString().Contains("Reply from " + HoIPAddress + ":"))
									{
										strLinkServer = "True";
										break;
									}
									strLinkServer = "False";
								}
								else
								{
									try
									{
										Ping ping = new Ping();
										PingReply pingReply = ping.Send(HoIPAddress);
										if (pingReply.Status == IPStatus.Success)
										{
											strLinkServer = "True";
											break;
										}
										strLinkServer = "False";
									}
									catch (Exception ex13)
									{
										ProjectData.SetProjectError(ex13);
										Exception ex14 = ex13;
										MessageBox.Show("Head office is not connected with your location,only local processing will be done. " + ex14.InnerException.Message);
										strLinkServer = "False";
										ProjectData.ClearProjectError();
									}
								}
							}
						}
						else
						{
							HoIPAddress = Dns.GetHostByName(txtPublisher.Text).AddressList[0].ToString();
							if (string.IsNullOrEmpty(HoIPAddress))
							{
								ModUtlGlobalFunctions.ShowInformationMessage("Head office is not connected with your location, only local processing will be done.");
								strLinkServer = "False";
							}
							else if (chkCmdShell.Checked)
							{
								string strSql2 = "set nocount on CREATE TABLE  #t_ip (ip varchar(255))  DECLARE  @PingSql varchar(1000) SELECT @PingSql = 'ping ' + '" + HoIPAddress + "'  INSERT INTO  #t_ip EXEC master.dbo.xp_cmdshell @PingSql  SELECT * FROM #t_ip  IF  EXISTS (SELECT TOP 2 * FROM #t_ip WHERE IP =  'Request timed out' )  BEGIN  DROP TABLE #t_ip RETURN END  DROP TABLE #t_ip ";
								DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
								Application.DoEvents();
								Application.DoEvents();
								if (!dataTable2.Rows[3][0].ToString().Contains("Reply from " + HoIPAddress + ":"))
								{
									strLinkServer = "False";
								}
								else
								{
									strLinkServer = "True";
								}
							}
							else
							{
								strLinkServer = "True";
							}
						}
						checked
						{
							num = (short)unchecked(num + 1);
							num2 = num;
							num3 = 4;
						}
					}
					while (num2 <= num3);
					if (Operators.CompareString(strLinkServer, "False", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Head office is not connected with your location, only local processing will be done.");
					}
				}
				else
				{
					strLinkServer = "False";
				}
			}
			catch (Exception ex15)
			{
				ProjectData.SetProjectError(ex15);
				Exception ex16 = ex15;
				ModUtlGlobalFunctions.ShowInformationMessage("Head office is not connected with your location, only local processing will be done. " + ex16.Message);
				strLinkServer = "False";
				ProjectData.ClearProjectError();
			}
			Application.DoEvents();
			Application.DoEvents();
			if (rdoComplete.Checked)
			{
				SetMsg("Checking HO link server");
			}
			Thread.Sleep(50);
			ProgressBar.Value = 12;
			Application.DoEvents();
			Application.DoEvents();
			string empty = string.Empty;
			string text2 = "";
			if (rdoComplete.Checked & (Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0))
			{
				empty = "if exists (select * from sys.servers where name='" + HoIPAddress + "') begin select 'yes' End  Else begin select 'no' End";
				Application.DoEvents();
				DataRow dataRow = new DAL.DALReports().ReturnDataRow(empty);
				Application.DoEvents();
				try
				{
					text2 = global::Utility.Utility.GetSystemConfigurationValue("HoSqlInstanceName").ToUpper();
				}
				catch (Exception ex17)
				{
					ProjectData.SetProjectError(ex17);
					Exception ex18 = ex17;
					ModUtlGlobalFunctions.ShowInformationMessage("Head office SQL Instance not found.");
					MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
					tmrCheckCompletion.Stop();
					tmrCheckCompletion.Enabled = false;
					cmdStartReplication.Enabled = true;
					cmdConnect.Enabled = true;
					btnDiagnose.Enabled = true;
					grpMethod.Enabled = true;
					ProgressBar.Value = 0;
					ProjectData.ClearProjectError();
					return;
				}
				if (Operators.CompareString(dataRow[0].ToString(), "yes", TextCompare: false) != 0)
				{
					try
					{
						if (Operators.CompareString(text2, "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowInformationMessage("Head office SQL Instance not found in shop database.");
							MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
							tmrCheckCompletion.Stop();
							tmrCheckCompletion.Enabled = false;
							cmdStartReplication.Enabled = true;
							cmdConnect.Enabled = true;
							btnDiagnose.Enabled = true;
							grpMethod.Enabled = true;
							ProgressBar.Value = 0;
							return;
						}
						CreateLinkedServer(HoIPAddress, text2);
					}
					catch (Exception ex19)
					{
						ProjectData.SetProjectError(ex19);
						Exception ex20 = ex19;
						ModUtlGlobalFunctions.ShowInformationMessage("Head Office Link Server cannot be created at Shop. Only local processing will be done." + ex20.Message);
						strLinkServer = "False";
						ProjectData.ClearProjectError();
					}
				}
			}
			Application.DoEvents();
			Application.DoEvents();
			SetMsg("Filling FTP values");
			Thread.Sleep(50);
			ProgressBar.Value = 14;
			Application.DoEvents();
			Application.DoEvents();
			if (!GetFTPValues())
			{
				MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
				tmrCheckCompletion.Stop();
				tmrCheckCompletion.Enabled = false;
				cmdStartReplication.Enabled = true;
				cmdConnect.Enabled = true;
				btnDiagnose.Enabled = true;
				grpMethod.Enabled = true;
				ProgressBar.Value = 0;
				SetMsg("Error filling FTP values");
				return;
			}
			Application.DoEvents();
			Application.DoEvents();
			if (rdoComplete.Checked)
			{
				SetMsg("Checking for existing session at HO");
			}
			Thread.Sleep(100);
			ProgressBar.Value = 15;
			Application.DoEvents();
			Application.DoEvents();
			if (rdoComplete.Checked & (Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0))
			{
				try
				{
					strHoSession = MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: true, "Shop", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode, HoIPAddress, txtDatabaseName.Text, atRemote: true);
					if (Operators.CompareString(strHoSession, "Ready", TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Data transfer already in process at HO. Only local processing will be done. Status: " + strHoSession);
					}
				}
				catch (Exception ex21)
				{
					ProjectData.SetProjectError(ex21);
					Exception ex22 = ex21;
					ModUtlGlobalFunctions.ShowInformationMessage("Error while creating session at HO. Only local processing will be done." + ex22.Message);
					strHoSession = "Busy";
					ProjectData.ClearProjectError();
				}
			}
			string text3 = "";
			Application.DoEvents();
			Application.DoEvents();
			if (rdoComplete.Checked)
			{
				SetMsg("Prepare data for HO");
				Thread.Sleep(100);
				ProgressBar.Value = 20;
				Application.DoEvents();
				Application.DoEvents();
				text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec usp_Dsync_PrepareDataForHO ", shopInfom[0]), ",'"), shopInfom[1]), "','"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."))), "',"), PacketSizes), ","), datatransferCD), ",'"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
				DataTable dataTable3 = ExecuteDataReader(text3);
				try
				{
					if (dataTable3 == null)
					{
						strPrepForHO = "Unsuccessful";
					}
					else if (dataTable3.Rows.Count > 0)
					{
						if (Operators.CompareString(Strings.Left(dataTable3.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
						{
							strPrepForHO = dataTable3.Rows[0][0].ToString();
						}
						else
						{
							strPrepForHO = "Successful";
						}
					}
					else
					{
						strPrepForHO = "Successful";
					}
				}
				catch (Exception ex23)
				{
					ProjectData.SetProjectError(ex23);
					Exception ex24 = ex23;
					ProjectData.ClearProjectError();
				}
				Application.DoEvents();
				Application.DoEvents();
				Thread.Sleep(100);
				ProgressBar.Value = 25;
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				lblHOStatus.Text = "Status: Prepare data for shop";
				Thread.Sleep(100);
				PrgBarHO.Value = 5;
				Application.DoEvents();
				Application.DoEvents();
				if ((Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0) & (Operators.CompareString(strHoSession, "Ready", TextCompare: false) == 0))
				{
					text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" exec [" + HoIPAddress, "]."), txtDatabaseName.Text), ".dbo.usp_Dsync_PrepareDataForShop "), shopInfom[0]), " ,'"), shopInfom[1]), "', "), PacketSizes), ","), datatransferCD), ",'"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
					DataTable dataTable4 = ExecuteDataReader(text3);
					try
					{
						if (dataTable4 == null)
						{
							strPrepForShop = "Unsuccessful";
						}
						else if (dataTable4.Rows.Count > 0)
						{
							if (Operators.CompareString(Strings.Left(dataTable4.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
							{
								strPrepForShop = dataTable4.Rows[0][0].ToString();
							}
							else
							{
								strPrepForShop = "Successful";
							}
						}
						else
						{
							strPrepForShop = "Successful";
						}
					}
					catch (Exception ex25)
					{
						ProjectData.SetProjectError(ex25);
						Exception ex26 = ex25;
						ProjectData.ClearProjectError();
					}
				}
				else
				{
					strPrepForShop = "Successful";
				}
			}
			else
			{
				strPrepForHO = "Successful";
				strPrepForShop = "Successful";
				ProgressBar.Value = 25;
			}
			Application.DoEvents();
			Application.DoEvents();
			PrgBarHO.Value = 25;
			Thread.Sleep(100);
			Application.DoEvents();
			Application.DoEvents();
			if (rdoComplete.Checked)
			{
				lblHOStatus.Text = "Status: Uploading from HO";
			}
			PrgBarHO.Value = 50;
			Thread.Sleep(100);
			if (rdoComplete.Checked)
			{
				BGWUploadForShop.RunWorkerAsync("Upload");
			}
			else
			{
				strHoUpload = "Successful";
				PrgBarHO.Value = 100;
			}
			Application.DoEvents();
			Application.DoEvents();
			if (ProgressBar.Value == 25)
			{
				Application.DoEvents();
				Application.DoEvents();
				SetMsg("Uploading from shop");
				ProgressBar.Value = 30;
				Thread.Sleep(100);
				Application.DoEvents();
				Application.DoEvents();
			}
			Application.DoEvents();
			Application.DoEvents();
			ftpUpload(strFTPSendPath, Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\HO\\Sent\\")), strFTPServer, strFTPUser, strFTPPassword);
			if (rdoPartial.Checked)
			{
				ftpDownload(strFTPRcvPath, Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\HO\\Received\\")), strFTPServer, strFTPUser, strFTPPassword);
			}
		}
		catch (Exception ex27)
		{
			ProjectData.SetProjectError(ex27);
			Exception ex28 = ex27;
			ModUtlGlobalFunctions.ShowErrorMessage("Error at start data transfer. " + ex28.Message);
			MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
			if ((Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0) & (Operators.CompareString(strHoSession, "Ready", TextCompare: false) == 0))
			{
				MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "Shop", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode, HoIPAddress, txtDatabaseName.Text, atRemote: true);
			}
			tmrCheckCompletion.Stop();
			tmrCheckCompletion.Enabled = false;
			cmdStartReplication.Enabled = true;
			cmdConnect.Enabled = true;
			btnDiagnose.Enabled = true;
			grpMethod.Enabled = true;
			ProgressBar.Value = 0;
			ProjectData.ClearProjectError();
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

	private void BGWUploadForShop_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(e.Argument, "Upload", TextCompare: false))
			{
				return;
			}
			if ((Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0) & (Operators.CompareString(strHoSession, "Ready", TextCompare: false) == 0))
			{
				string text = "";
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("exec [" + HoIPAddress, "]."), txtDatabaseName.Text), ".dbo.ftpUploadAll '"), strFTPRcvPath), "','"), HOCandelaPath), "\\DatalogFiles\\"), shopInfom[1]), "\\Sent\\','"), strFTPServer), "','"), strFTPUser), "','"), strFTPPassword), "'"));
				DataTable dataTable = ExecuteDataReader(text);
				if (dataTable.Rows.Count > 0)
				{
					if (Operators.CompareString(Strings.Left(dataTable.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
					{
						strHoUpload = dataTable.Rows[0][0].ToString();
					}
					else
					{
						strHoUpload = "Successful";
					}
				}
				else
				{
					strHoUpload = "Successful";
				}
			}
			else
			{
				strHoUpload = "Successful";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			strHoUpload = "Unsuccessful. " + ex2.Message;
			ProjectData.ClearProjectError();
		}
	}

	private void BGWUploadForShop_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			ftpDownload(strFTPRcvPath, Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\HO\\Received\\")), strFTPServer, strFTPUser, strFTPPassword);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Upload from HO completed. " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BGWDownloadByShop_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(e.Argument, "Download", TextCompare: false))
			{
				return;
			}
			if ((Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0) & (Operators.CompareString(strHoSession, "Ready", TextCompare: false) == 0))
			{
				string text = "";
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("exec [" + HoIPAddress, "]."), txtDatabaseName.Text), ".dbo.ftpDownloadAll '"), strFTPSendPath), "','"), HOCandelaPath), "\\DatalogFiles\\"), shopInfom[1]), "\\Received\\','"), strFTPSendPath), "Sent/','"), strFTPServer), "','"), strFTPUser), "','"), strFTPPassword), "'"));
				DataTable dataTable = ExecuteDataReader(text);
				if (dataTable.Rows.Count > 0)
				{
					if (Operators.CompareString(Strings.Left(dataTable.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
					{
						strHoDownload = dataTable.Rows[0][0].ToString();
					}
					else
					{
						strHoDownload = "Successful";
					}
				}
				else
				{
					strHoDownload = "Successful";
				}
			}
			else
			{
				strHoDownload = "Successful";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			strHoDownload = "Unsuccessful. " + ex2.Message;
			ProjectData.ClearProjectError();
		}
	}

	private void BGWDownloadByShop_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			Application.DoEvents();
			Application.DoEvents();
			lblHOStatus.Text = "Status: Executing at HO";
			PrgBarHO.Value = 80;
			Application.DoEvents();
			Application.DoEvents();
			BGWExecuteAtHO.RunWorkerAsync("Execute");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Download by HO Completed. " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BGWExecuteAtHO_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(e.Argument, "Execute", TextCompare: false))
			{
				return;
			}
			if ((Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0) & (Operators.CompareString(strHoSession, "Ready", TextCompare: false) == 0))
			{
				string strsql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" exec [" + HoIPAddress, "]."), txtDatabaseName.Text), ".dbo.usp_DSync_ExecuteDataAtHO "), shopInfom[0]), " ,'"), shopInfom[1]), "','"), strLinkServer), "','"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
				DataTable dataTable = ExecuteDataReader(strsql);
				try
				{
					if (dataTable == null)
					{
						strExecAtHO = "Unsuccessful";
					}
					else if (dataTable.Rows.Count > 0)
					{
						if (Operators.CompareString(Strings.Left(dataTable.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
						{
							strExecAtHO = dataTable.Rows[0][0].ToString();
						}
						else
						{
							strExecAtHO = "Successful";
						}
					}
					else if (dataTable.Rows.Count.Equals(0))
					{
						strExecAtHO = "Successful";
					}
					else
					{
						strExecAtHO = "Unsuccessful";
					}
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
			strExecAtHO = "Successful";
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage("Execute at HO. " + ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BGWExecuteAtHO_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			Application.DoEvents();
			Application.DoEvents();
			lblHOStatus.Text = "Status: Executing at HO complete";
			PrgBarHO.Value = 100;
			Application.DoEvents();
			Application.DoEvents();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Execute at HO completed. " + ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			strBackWorkDone = "Completed";
		}
	}

	public void DataTransferComplete()
	{
		try
		{
			if (rdoComplete.Checked & (Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0))
			{
				Application.DoEvents();
				Application.DoEvents();
				lblStatus.Text = "Hand Shaking";
				lblHOStatus.Text = "Hand Shaking";
				Thread.Sleep(100);
				try
				{
					string strSql = Conversions.ToString(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("select * from [" + HoIPAddress, "]."), txtDatabaseName.Text), ".dbo.tblFileHSOnShop where shop_id ="), shopInfom[0]));
					DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
					if (dataTable.Rows.Count > 0)
					{
						foreach (DataRow row in dataTable.Rows)
						{
							strSql = "exec [" + HoIPAddress + "]." + txtDatabaseName.Text + ".dbo.SP_SSB_UpdateStatusAtHO '" + row["File_No"].ToString() + "' ," + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ,'" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt") + "' , 'Ok'";
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null);
							strSql = "exec SP_SSB_UpdateStatusAtShop '" + row["File_No"].ToString() + "' ," + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ,'" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt") + "' , 'Ok'";
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null);
							strSql = Conversions.ToString(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("delete from [" + HoIPAddress, "]."), txtDatabaseName.Text), ".dbo.tblFileHSOnShop where FileHSOnShop_ID =  "), row["FileHSOnShop_ID"]));
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null);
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
			if ((Operators.CompareString(strPrepForShop, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strPrepForHO, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strExecAtHO, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strExecAtShop, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strShopDownload, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strShopUpload, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strHoUpload, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strHoDownload, "Successful", TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReplicationCompConfirm"));
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Replication done with following error(s):", Interaction.IIf((Operators.CompareString(strPrepForShop, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strPrepForShop, 3), "Err", TextCompare: false) == 0), " Prepare for shop: " + strPrepForShop, "")), "\r\n"), Interaction.IIf((Operators.CompareString(strExecAtShop, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strExecAtShop, 3), "Err", TextCompare: false) == 0), " Execute at shop: " + strExecAtShop, "")), "\r\n"), Interaction.IIf((Operators.CompareString(strPrepForHO, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strPrepForHO, 3), "Err", TextCompare: false) == 0), " Prepare for HO: " + strPrepForHO, "")), "\r\n"), Interaction.IIf((Operators.CompareString(strExecAtHO, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strExecAtHO, 3), "Err", TextCompare: false) == 0), " Execute at HO: " + strExecAtHO, "")), "\r\n"), Interaction.IIf((Operators.CompareString(strShopUpload, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strShopUpload, 13), "Unsuccessful.", TextCompare: false) == 0), " Upload from shop: " + strShopUpload, "")), "\r\n"), Interaction.IIf((Operators.CompareString(strShopDownload, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strShopDownload, 13), "Unsuccessful.", TextCompare: false) == 0), " Download at shop: " + strShopDownload, "")), "\r\n"), Interaction.IIf((Operators.CompareString(Strings.Left(strHoUpload, 13), "Unsuccessful.", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strHoUpload, 3), "Err", TextCompare: false) == 0), " Upload from HO: " + strHoUpload, "")), "\r\n"), Interaction.IIf((Operators.CompareString(Strings.Left(strHoDownload, 13), "Unsuccessful.", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strHoDownload, 3), "Err", TextCompare: false) == 0), " Download at HO: " + strHoDownload, ""))));
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			try
			{
				MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
				if ((Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0) & (Operators.CompareString(strHoSession, "Ready", TextCompare: false) == 0))
				{
					MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "Shop", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode, HoIPAddress, txtDatabaseName.Text, atRemote: true);
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			cmdStartReplication.Enabled = true;
			btnDiagnose.Enabled = true;
			cmdConnect.Enabled = true;
			grpMethod.Enabled = true;
		}
	}

	public bool GetFTPValues()
	{
		bool result;
		try
		{
			strFTPServer = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FTPServer"), "f");
			strFTPUser = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FTPUser"), "f");
			strFTPPassword = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FTPPassword"), "f");
			HOCandelaPath = global::Utility.Utility.GetSystemConfigurationValue("HoCandelaPath");
			shopInfom = new DAL.DALReports().ReturnDataRow("SELECT shop_id, shop_code FROM tblDefShops WHERE  Shop_id=(select Shop_ID from tblsecurityuser where isnull(shop_id,0)<>0 and user_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + ")");
			PacketSizes = checked((int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Total Send Record Per Queue"))));
			strCompanyName = global::Utility.Utility.GetSystemConfigurationValue("FTPCompany");
			strFTPRcvPath = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("/" + strCompanyName, "/"), shopInfom[1]), "/ToReceive/"));
			strFTPSendPath = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("/" + strCompanyName, "/"), shopInfom[1]), "/ToSend/"));
			if (Operators.CompareString(strFTPServer, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFTPServerNotFound"));
				result = false;
			}
			else if (Operators.CompareString(strFTPUser, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFTPUserNotFound"));
				result = false;
			}
			else if (Operators.CompareString(strFTPPassword, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFTPPasswrdNotFound"));
				result = false;
			}
			else if (Operators.CompareString(HOCandelaPath, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHoPathNotFound"));
				result = false;
			}
			else if (Operators.CompareString(strCompanyName, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFTPCmpnyNotFound"));
				result = false;
			}
			else
			{
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Error while getting ftp values. " + ex2.Message);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void tmrCheckCompletion_Tick(object sender, EventArgs e)
	{
		if ((Operators.CompareString(strFrontWorkDone, "Completed", TextCompare: false) == 0) & (Operators.CompareString(strBackWorkDone, "Completed", TextCompare: false) == 0))
		{
			tmrCheckCompletion.Stop();
			DataTransferComplete();
			strFrontWorkDone = "";
			strBackWorkDone = "";
			tmrCheckCompletion.Enabled = false;
		}
	}

	public void CheckDirectoryExistance()
	{
		try
		{
			string fullPath = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\"));
			if (!Directory.Exists(Path.Combine(fullPath, "DatalogFiles\\HO")))
			{
				Directory.CreateDirectory(Path.Combine(fullPath, "DatalogFiles\\HO\\Sent\\Transferred"));
				Directory.CreateDirectory(Path.Combine(fullPath, "DatalogFiles\\HO\\Received\\Executed"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool ConnectToServer()
	{
		bool result;
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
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

	public object SetSQLConfigurations(string DataBaseName)
	{
		try
		{
			string commandText = "sp_configure 'show advanced options', 1  reconfigure";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			commandText = "sp_configure 'xp_cmdshell', 1  reconfigure";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			commandText = "sp_configure 'show advanced options', 1 RECONFIGURE";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			commandText = "sp_configure 'Ole Automation Procedures', 1 RECONFIGURE";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			commandText = "EXEC sp_configure 'clr enabled', 1 RECONFIGURE WITH OVERRIDE";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			commandText = "EXEC sp_dbcmptlevel " + DataBaseName + ", 90";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			commandText = "alter database " + DataBaseName + " set trustworthy on";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			object result = default(object);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string CreatingLinkedServer(string HoIPAddress, string HoInstance)
	{
		string result;
		try
		{
			string empty = string.Empty;
			string strSql = "set nocount on CREATE TABLE  #t_ip (ip varchar(255))  DECLARE  @PingSql varchar(1000) SELECT @PingSql = 'ping ' + '" + HoIPAddress + "'  INSERT INTO  #t_ip EXEC master.dbo.xp_cmdshell @PingSql  SELECT * FROM #t_ip  IF  EXISTS (SELECT TOP 2 * FROM #t_ip WHERE IP =  'Request timed out' )  BEGIN  DROP TABLE #t_ip RETURN END  DROP TABLE #t_ip ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (!dataTable.Rows[3][0].ToString().Contains("Reply from " + HoIPAddress + ":"))
			{
				throw new Exception();
			}
			empty = "if exists (select * from sys.servers where name='" + HoIPAddress + "') begin select 'yes' End  Else begin select 'no' End";
			DataRow dataRow = new DAL.DALReports().ReturnDataRow(empty);
			if (Operators.CompareString(dataRow[0].ToString(), "yes", TextCompare: false) != 0)
			{
				if (Operators.CompareString(HoInstance, "", TextCompare: false) == 0)
				{
					throw new Exception();
				}
				CreateLinkedServer(HoIPAddress, HoInstance);
			}
			result = "True";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = ex2.Message.ToString();
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool PrepareDataForShopAndHO()
	{
		string strsql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("exec usp_Dsync_PrepareDataForHO ", shopInfom[0]), ",'"), shopInfom[1]), "','"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."))), "',"), PacketSizes), ","), datatransferCD), ",'"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
		DataTable dataTable = ExecuteDataReader(strsql);
		bool result = default(bool);
		try
		{
			if (dataTable == null)
			{
				result = false;
				return result;
			}
			if (dataTable.Rows.Count > 0)
			{
				if (Operators.CompareString(Strings.Left(dataTable.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
				{
					result = false;
					return result;
				}
				strPrepForHO = "Successful";
			}
			else
			{
				strPrepForHO = "Successful";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		if (Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0)
		{
			strsql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" exec [" + HoIPAddress, "]."), txtDatabaseName.Text), ".dbo.usp_Dsync_PrepareDataForShop "), shopInfom[0]), " ,'"), shopInfom[1]), "', "), PacketSizes), ","), datatransferCD), ",'"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
			DataTable dataTable2 = ExecuteDataReader(strsql);
			try
			{
				if (dataTable2 == null)
				{
					strPrepForShop = "Unsuccessful";
				}
				else if (dataTable2.Rows.Count > 0)
				{
					if (Operators.CompareString(Strings.Left(dataTable2.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
					{
						strPrepForShop = dataTable2.Rows[0][0].ToString();
					}
					else
					{
						strPrepForShop = "Successful";
					}
				}
				else
				{
					strPrepForShop = "Successful";
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
		else
		{
			strPrepForShop = "Successful";
		}
		return result;
	}

	public object GetDirectorySecurity(string FileName, string Account)
	{
		object result = default(object);
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(FileName);
			DirectorySecurity accessControl = directoryInfo.GetAccessControl();
			AuthorizationRuleCollection accessRules = accessControl.GetAccessRules(includeExplicit: true, includeInherited: true, Type.GetType("System.Security.Principal.NTAccount"));
			bool flag = default(bool);
			foreach (FileSystemAccessRule item in accessRules)
			{
				if ((item.FileSystemRights == FileSystemRights.FullControl) & (Operators.CompareString(item.IdentityReference.Value, Account, TextCompare: false) == 0) & (item.AccessControlType == AccessControlType.Allow))
				{
					flag = true;
				}
				else if ((item.FileSystemRights == FileSystemRights.FullControl) & (Operators.CompareString(item.IdentityReference.Value, Account, TextCompare: false) == 0) & (item.AccessControlType == AccessControlType.Deny))
				{
					flag = false;
				}
			}
			result = flag;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("An error occured while checking permissions. " + ex2.Message, "Folders Permissions", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			ProjectData.ClearProjectError();
		}
		return result;
	}
}
