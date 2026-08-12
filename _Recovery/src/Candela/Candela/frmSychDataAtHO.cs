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
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[ComVisible(false)]
[DesignerGenerated]
public class frmSychDataAtHO : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("FrameReplication")]
	private GroupBox _FrameReplication;

	[AccessedThroughProperty("chkCmdShell")]
	private CheckBox _chkCmdShell;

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

	[AccessedThroughProperty("lblStopWatch")]
	private Label _lblStopWatch;

	[AccessedThroughProperty("lblConnect")]
	private Label _lblConnect;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("cmdStartReplication")]
	private Button _cmdStartReplication;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("BtnHelpText")]
	private Button _BtnHelpText;

	[AccessedThroughProperty("btnDiagnose")]
	private Button _btnDiagnose;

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

	[AccessedThroughProperty("grpBox_RemoteLoginInfo")]
	private GroupBox _grpBox_RemoteLoginInfo;

	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	[AccessedThroughProperty("txt_R_Password")]
	private Label _txt_R_Password;

	[AccessedThroughProperty("txtUserName")]
	private TextBox _txtUserName;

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

	[AccessedThroughProperty("Timer1")]
	private System.Windows.Forms.Timer _Timer1;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("ListItem")]
	private ListBox _ListItem;

	[AccessedThroughProperty("tmrCompletion")]
	private System.Windows.Forms.Timer _tmrCompletion;

	[AccessedThroughProperty("bgwShopUpload")]
	private BackgroundWorker _bgwShopUpload;

	[AccessedThroughProperty("bgwShopExec")]
	private BackgroundWorker _bgwShopExec;

	[AccessedThroughProperty("bgwShopDownload")]
	private BackgroundWorker _bgwShopDownload;

	[AccessedThroughProperty("lblShopStatus")]
	private Label _lblShopStatus;

	[AccessedThroughProperty("PrgBarShop")]
	private ProgressBar _PrgBarShop;

	[AccessedThroughProperty("btnSelectAll")]
	private Button _btnSelectAll;

	[AccessedThroughProperty("btnInverse")]
	private Button _btnInverse;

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

	private int PacketSizes;

	private string strFTPServer;

	private string strFTPUser;

	private string strFTPPassword;

	private string strCompanyName;

	private string strPrepForHO;

	private string strPrepForShop;

	private string strHoUpload;

	private string strShopUpload;

	private string strHoDownload;

	private string strShopDownload;

	private string strExecAtShop;

	private string strExecAtHO;

	private string strLinkServer;

	private string strFTPRcvPath;

	private string strFTPSendPath;

	private string strShopCandelaPath;

	private string strShopCode;

	private string strShopName;

	private int intShopID;

	private string strShopIP;

	private string strFrontProgress;

	private string strBackProgress;

	private string strShopSession;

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

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual ListBox ListItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ListItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ListItem = value;
		}
	}

	internal virtual System.Windows.Forms.Timer tmrCompletion
	{
		[DebuggerNonUserCode]
		get
		{
			return _tmrCompletion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tmrCompletion_Tick;
			if (_tmrCompletion != null)
			{
				_tmrCompletion.Tick -= value2;
			}
			_tmrCompletion = value;
			if (_tmrCompletion != null)
			{
				_tmrCompletion.Tick += value2;
			}
		}
	}

	internal virtual BackgroundWorker bgwShopUpload
	{
		[DebuggerNonUserCode]
		get
		{
			return _bgwShopUpload;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DoWorkEventHandler value2 = bgwShopUpload_DoWork;
			if (_bgwShopUpload != null)
			{
				_bgwShopUpload.DoWork -= value2;
			}
			_bgwShopUpload = value;
			if (_bgwShopUpload != null)
			{
				_bgwShopUpload.DoWork += value2;
			}
		}
	}

	internal virtual BackgroundWorker bgwShopExec
	{
		[DebuggerNonUserCode]
		get
		{
			return _bgwShopExec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_bgwShopExec = value;
		}
	}

	internal virtual BackgroundWorker bgwShopDownload
	{
		[DebuggerNonUserCode]
		get
		{
			return _bgwShopDownload;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DoWorkEventHandler value2 = bgwShopDownload_DoWork;
			if (_bgwShopDownload != null)
			{
				_bgwShopDownload.DoWork -= value2;
			}
			_bgwShopDownload = value;
			if (_bgwShopDownload != null)
			{
				_bgwShopDownload.DoWork += value2;
			}
		}
	}

	internal virtual Label lblShopStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopStatus = value;
		}
	}

	internal virtual ProgressBar PrgBarShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrgBarShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrgBarShop = value;
		}
	}

	internal virtual Button btnSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelectAll_Click;
			if (_btnSelectAll != null)
			{
				_btnSelectAll.Click -= value2;
			}
			_btnSelectAll = value;
			if (_btnSelectAll != null)
			{
				_btnSelectAll.Click += value2;
			}
		}
	}

	internal virtual Button btnInverse
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInverse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInverse_Click;
			if (_btnInverse != null)
			{
				_btnInverse.Click -= value2;
			}
			_btnInverse = value;
			if (_btnInverse != null)
			{
				_btnInverse.Click += value2;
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

	public frmSychDataAtHO()
	{
		base.KeyDown += frmSychData_KeyDown;
		base.Load += frmSychData_Load;
		__ENCAddToList(this);
		TotalSentRecords = "";
		TotalReceivedRecords = "";
		datatransferCD = 0;
		SrcMapDrivePath = "";
		PacketSizes = 5000;
		strShopCandelaPath = "";
		strShopIP = "";
		strFrontProgress = "";
		strBackProgress = "";
		strShopSession = "";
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
		this.FrameReplication = new System.Windows.Forms.GroupBox();
		this.btnInverse = new System.Windows.Forms.Button();
		this.btnSelectAll = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.ListItem = new System.Windows.Forms.ListBox();
		this.GrpBoxIP = new System.Windows.Forms.GroupBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.MtxtIP3 = new System.Windows.Forms.MaskedTextBox();
		this.MtxtIP1 = new System.Windows.Forms.MaskedTextBox();
		this.MtxtIP2 = new System.Windows.Forms.MaskedTextBox();
		this.chkCmdShell = new System.Windows.Forms.CheckBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lblShopStatus = new System.Windows.Forms.Label();
		this.PrgBarShop = new System.Windows.Forms.ProgressBar();
		this.btnExit = new System.Windows.Forms.Button();
		this.lblMsg = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.ProgressBar = new System.Windows.Forms.ProgressBar();
		this.lblStopWatch = new System.Windows.Forms.Label();
		this.lblConnect = new System.Windows.Forms.Label();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.cmdStartReplication = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpBox_RemoteLoginInfo = new System.Windows.Forms.GroupBox();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.txt_R_Password = new System.Windows.Forms.Label();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.lbl1 = new System.Windows.Forms.Label();
		this.lblTitle = new System.Windows.Forms.Label();
		this.BtnHelpText = new System.Windows.Forms.Button();
		this.btnDiagnose = new System.Windows.Forms.Button();
		this.txtPublicationName = new System.Windows.Forms.TextBox();
		this.lblPublicationName = new System.Windows.Forms.Label();
		this.txtPublisher = new System.Windows.Forms.TextBox();
		this.lblPublisherName = new System.Windows.Forms.Label();
		this.txtDatabaseName = new System.Windows.Forms.TextBox();
		this.LblDatabase = new System.Windows.Forms.Label();
		this.cmdConnect = new System.Windows.Forms.Button();
		this.txtServerName = new System.Windows.Forms.TextBox();
		this.lblServer = new System.Windows.Forms.Label();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.tmrCompletion = new System.Windows.Forms.Timer(this.components);
		this.bgwShopUpload = new System.ComponentModel.BackgroundWorker();
		this.bgwShopDownload = new System.ComponentModel.BackgroundWorker();
		this.bgwShopExec = new System.ComponentModel.BackgroundWorker();
		this.grpMethod = new System.Windows.Forms.GroupBox();
		this.rdoComplete = new System.Windows.Forms.RadioButton();
		this.rdoPartial = new System.Windows.Forms.RadioButton();
		this.FrameReplication.SuspendLayout();
		this.GrpBoxIP.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpBox_RemoteLoginInfo.SuspendLayout();
		this.grpMethod.SuspendLayout();
		this.SuspendLayout();
		this.FrameReplication.Controls.Add(this.grpMethod);
		this.FrameReplication.Controls.Add(this.btnInverse);
		this.FrameReplication.Controls.Add(this.btnSelectAll);
		this.FrameReplication.Controls.Add(this.Label2);
		this.FrameReplication.Controls.Add(this.ListItem);
		this.FrameReplication.Controls.Add(this.GrpBoxIP);
		this.FrameReplication.Controls.Add(this.chkCmdShell);
		this.FrameReplication.Controls.Add(this.GroupBox2);
		this.FrameReplication.Controls.Add(this.lblStopWatch);
		this.FrameReplication.Controls.Add(this.lblConnect);
		this.FrameReplication.Controls.Add(this.PictureBox1);
		this.FrameReplication.Controls.Add(this.cmdStartReplication);
		this.FrameReplication.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.GroupBox frameReplication = this.FrameReplication;
		System.Drawing.Point location = new System.Drawing.Point(0, 133);
		frameReplication.Location = location;
		this.FrameReplication.Name = "FrameReplication";
		System.Windows.Forms.GroupBox frameReplication2 = this.FrameReplication;
		System.Drawing.Size size = new System.Drawing.Size(1028, 613);
		frameReplication2.Size = size;
		this.FrameReplication.TabIndex = 5;
		this.FrameReplication.TabStop = false;
		this.btnInverse.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnInverse;
		location = new System.Drawing.Point(973, 68);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnInverse;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		button2.Margin = margin;
		this.btnInverse.Name = "btnInverse";
		System.Windows.Forms.Button button3 = this.btnInverse;
		size = new System.Drawing.Size(20, 22);
		button3.Size = size;
		this.btnInverse.TabIndex = 73;
		this.btnInverse.Tag = "";
		this.btnInverse.Text = "I";
		this.btnInverse.UseVisualStyleBackColor = true;
		this.btnSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button4 = this.btnSelectAll;
		location = new System.Drawing.Point(973, 43);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btnSelectAll;
		margin = new System.Windows.Forms.Padding(0);
		button5.Margin = margin;
		this.btnSelectAll.Name = "btnSelectAll";
		System.Windows.Forms.Button button6 = this.btnSelectAll;
		size = new System.Drawing.Size(20, 22);
		button6.Size = size;
		this.btnSelectAll.TabIndex = 71;
		this.btnSelectAll.Tag = "";
		this.btnSelectAll.Text = "A";
		this.btnSelectAll.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(789, 30);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(62, 13);
		label2.Size = size;
		this.Label2.TabIndex = 14;
		this.Label2.Text = "Shop Info";
		this.ListItem.FormattingEnabled = true;
		System.Windows.Forms.ListBox listItem = this.ListItem;
		location = new System.Drawing.Point(792, 46);
		listItem.Location = location;
		this.ListItem.Name = "ListItem";
		this.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
		System.Windows.Forms.ListBox listItem2 = this.ListItem;
		size = new System.Drawing.Size(178, 199);
		listItem2.Size = size;
		this.ListItem.TabIndex = 13;
		this.GrpBoxIP.Controls.Add(this.Label19);
		this.GrpBoxIP.Controls.Add(this.MtxtIP3);
		this.GrpBoxIP.Controls.Add(this.MtxtIP1);
		this.GrpBoxIP.Controls.Add(this.MtxtIP2);
		System.Windows.Forms.GroupBox grpBoxIP = this.GrpBoxIP;
		location = new System.Drawing.Point(631, 30);
		grpBoxIP.Location = location;
		this.GrpBoxIP.Name = "GrpBoxIP";
		System.Windows.Forms.GroupBox grpBoxIP2 = this.GrpBoxIP;
		size = new System.Drawing.Size(120, 85);
		grpBoxIP2.Size = size;
		this.GrpBoxIP.TabIndex = 12;
		this.GrpBoxIP.TabStop = false;
		this.GrpBoxIP.Text = "Server IP Address";
		this.GrpBoxIP.Visible = false;
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label19.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label3 = this.Label19;
		location = new System.Drawing.Point(2, 19);
		label3.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label4 = this.Label19;
		size = new System.Drawing.Size(13, 16);
		label4.Size = size;
		this.Label19.TabIndex = 10;
		this.Label19.Text = "*";
		System.Windows.Forms.MaskedTextBox mtxtIP = this.MtxtIP3;
		location = new System.Drawing.Point(16, 60);
		mtxtIP.Location = location;
		System.Windows.Forms.MaskedTextBox mtxtIP2 = this.MtxtIP3;
		margin = new System.Windows.Forms.Padding(0);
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
		this.chkCmdShell.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkCmdShell;
		location = new System.Drawing.Point(792, 258);
		checkBox.Location = location;
		this.chkCmdShell.Name = "chkCmdShell";
		System.Windows.Forms.CheckBox checkBox2 = this.chkCmdShell;
		size = new System.Drawing.Size(106, 17);
		checkBox2.Size = size;
		this.chkCmdShell.TabIndex = 10;
		this.chkCmdShell.Text = "Using CMD Shell";
		this.chkCmdShell.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.lblShopStatus);
		this.GroupBox2.Controls.Add(this.PrgBarShop);
		this.GroupBox2.Controls.Add(this.btnExit);
		this.GroupBox2.Controls.Add(this.lblMsg);
		this.GroupBox2.Controls.Add(this.lblStatus);
		this.GroupBox2.Controls.Add(this.ProgressBar);
		this.GroupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 480);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1022, 130);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 4;
		this.GroupBox2.TabStop = false;
		this.lblShopStatus.AutoSize = true;
		this.lblShopStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblShopStatus;
		location = new System.Drawing.Point(519, 46);
		label5.Location = location;
		this.lblShopStatus.Name = "lblShopStatus";
		System.Windows.Forms.Label label6 = this.lblShopStatus;
		size = new System.Drawing.Size(51, 13);
		label6.Size = size;
		this.lblShopStatus.TabIndex = 14;
		this.lblShopStatus.Text = "Status :";
		System.Windows.Forms.ProgressBar prgBarShop = this.PrgBarShop;
		location = new System.Drawing.Point(522, 9);
		prgBarShop.Location = location;
		this.PrgBarShop.Name = "PrgBarShop";
		System.Windows.Forms.ProgressBar prgBarShop2 = this.PrgBarShop;
		size = new System.Drawing.Size(484, 23);
		prgBarShop2.Size = size;
		this.PrgBarShop.TabIndex = 13;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(958, 75);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.lblMsg.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblMsg;
		location = new System.Drawing.Point(69, 55);
		label7.Location = location;
		this.lblMsg.Name = "lblMsg";
		System.Windows.Forms.Label label8 = this.lblMsg;
		size = new System.Drawing.Size(0, 13);
		label8.Size = size;
		this.lblMsg.TabIndex = 2;
		this.lblStatus.AutoSize = true;
		this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.lblStatus;
		location = new System.Drawing.Point(12, 46);
		label9.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label10 = this.lblStatus;
		size = new System.Drawing.Size(51, 13);
		label10.Size = size;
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
		System.Windows.Forms.Label label11 = this.lblStopWatch;
		location = new System.Drawing.Point(393, 138);
		label11.Location = location;
		this.lblStopWatch.Name = "lblStopWatch";
		System.Windows.Forms.Label label12 = this.lblStopWatch;
		size = new System.Drawing.Size(113, 31);
		label12.Size = size;
		this.lblStopWatch.TabIndex = 3;
		this.lblStopWatch.Text = "00:00:00";
		this.lblStopWatch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblConnect.AutoSize = true;
		this.lblConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblConnect.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label13 = this.lblConnect;
		location = new System.Drawing.Point(391, 30);
		label13.Location = location;
		this.lblConnect.Name = "lblConnect";
		System.Windows.Forms.Label label14 = this.lblConnect;
		size = new System.Drawing.Size(187, 29);
		label14.Size = size;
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
		System.Windows.Forms.Button button9 = this.cmdStartReplication;
		location = new System.Drawing.Point(22, 258);
		button9.Location = location;
		this.cmdStartReplication.Name = "cmdStartReplication";
		System.Windows.Forms.Button button10 = this.cmdStartReplication;
		size = new System.Drawing.Size(575, 35);
		button10.Size = size;
		this.cmdStartReplication.TabIndex = 1;
		this.cmdStartReplication.Text = "Start Data Transfer...";
		this.cmdStartReplication.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.grpBox_RemoteLoginInfo);
		this.GroupBox1.Controls.Add(this.lblTitle);
		this.GroupBox1.Controls.Add(this.BtnHelpText);
		this.GroupBox1.Controls.Add(this.btnDiagnose);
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
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(0, 0);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1028, 133);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 4;
		this.GroupBox1.TabStop = false;
		this.grpBox_RemoteLoginInfo.Controls.Add(this.txtPassword);
		this.grpBox_RemoteLoginInfo.Controls.Add(this.txt_R_Password);
		this.grpBox_RemoteLoginInfo.Controls.Add(this.txtUserName);
		this.grpBox_RemoteLoginInfo.Controls.Add(this.lbl1);
		System.Windows.Forms.GroupBox groupBox5 = this.grpBox_RemoteLoginInfo;
		location = new System.Drawing.Point(642, 58);
		groupBox5.Location = location;
		this.grpBox_RemoteLoginInfo.Name = "grpBox_RemoteLoginInfo";
		System.Windows.Forms.GroupBox groupBox6 = this.grpBox_RemoteLoginInfo;
		size = new System.Drawing.Size(374, 56);
		groupBox6.Size = size;
		this.grpBox_RemoteLoginInfo.TabIndex = 52;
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
		System.Windows.Forms.Label label15 = this.txt_R_Password;
		location = new System.Drawing.Point(197, 22);
		label15.Location = location;
		this.txt_R_Password.Name = "txt_R_Password";
		System.Windows.Forms.Label label16 = this.txt_R_Password;
		size = new System.Drawing.Size(59, 13);
		label16.Size = size;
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
		System.Windows.Forms.Label label17 = this.lbl1;
		location = new System.Drawing.Point(6, 22);
		label17.Location = location;
		this.lbl1.Name = "lbl1";
		System.Windows.Forms.Label label18 = this.lbl1;
		size = new System.Drawing.Size(66, 13);
		label18.Size = size;
		this.lbl1.TabIndex = 0;
		this.lbl1.Text = "User Name :";
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label19 = this.lblTitle;
		location = new System.Drawing.Point(20, 16);
		label19.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label20 = this.lblTitle;
		size = new System.Drawing.Size(479, 24);
		label20.Size = size;
		this.lblTitle.TabIndex = 51;
		this.lblTitle.Text = "Data Synchronization by Head Office";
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
		this.BtnHelpText.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnDiagnose;
		location = new System.Drawing.Point(203, 94);
		button11.Location = location;
		this.btnDiagnose.Name = "btnDiagnose";
		System.Windows.Forms.Button button12 = this.btnDiagnose;
		size = new System.Drawing.Size(142, 20);
		button12.Size = size;
		this.btnDiagnose.TabIndex = 3;
		this.btnDiagnose.Text = "Diagnose Environment";
		this.btnDiagnose.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Label label21 = this.lblPublicationName;
		location = new System.Drawing.Point(383, 97);
		label21.Location = location;
		this.lblPublicationName.Name = "lblPublicationName";
		System.Windows.Forms.Label label22 = this.lblPublicationName;
		size = new System.Drawing.Size(90, 13);
		label22.Size = size;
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
		System.Windows.Forms.Label label23 = this.lblPublisherName;
		location = new System.Drawing.Point(383, 61);
		label23.Location = location;
		this.lblPublisherName.Name = "lblPublisherName";
		System.Windows.Forms.Label label24 = this.lblPublisherName;
		size = new System.Drawing.Size(81, 13);
		label24.Size = size;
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
		System.Windows.Forms.Button button13 = this.cmdConnect;
		location = new System.Drawing.Point(264, 61);
		button13.Location = location;
		this.cmdConnect.Name = "cmdConnect";
		System.Windows.Forms.Button button14 = this.cmdConnect;
		size = new System.Drawing.Size(75, 20);
		button14.Size = size;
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
		System.Windows.Forms.Label label25 = this.lblServer;
		location = new System.Drawing.Point(19, 65);
		label25.Location = location;
		this.lblServer.Name = "lblServer";
		System.Windows.Forms.Label label26 = this.lblServer;
		size = new System.Drawing.Size(44, 13);
		label26.Size = size;
		this.lblServer.TabIndex = 0;
		this.lblServer.Text = "Server";
		this.grpMethod.Controls.Add(this.rdoComplete);
		this.grpMethod.Controls.Add(this.rdoPartial);
		System.Windows.Forms.GroupBox groupBox7 = this.grpMethod;
		location = new System.Drawing.Point(631, 126);
		groupBox7.Location = location;
		this.grpMethod.Name = "grpMethod";
		System.Windows.Forms.GroupBox groupBox8 = this.grpMethod;
		size = new System.Drawing.Size(120, 85);
		groupBox8.Size = size;
		this.grpMethod.TabIndex = 11;
		this.grpMethod.TabStop = false;
		this.grpMethod.Text = "Transfer Method";
		this.rdoComplete.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoComplete;
		location = new System.Drawing.Point(19, 53);
		radioButton.Location = location;
		this.rdoComplete.Name = "rdoComplete";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoComplete;
		size = new System.Drawing.Size(69, 17);
		radioButton2.Size = size;
		this.rdoComplete.TabIndex = 1;
		this.rdoComplete.TabStop = true;
		this.rdoComplete.Text = "Complete";
		this.rdoComplete.UseVisualStyleBackColor = true;
		this.rdoPartial.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoPartial;
		location = new System.Drawing.Point(19, 25);
		radioButton3.Location = location;
		this.rdoPartial.Name = "rdoPartial";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoPartial;
		size = new System.Drawing.Size(54, 17);
		radioButton4.Size = size;
		this.rdoPartial.TabIndex = 0;
		this.rdoPartial.TabStop = true;
		this.rdoPartial.Text = "Partial";
		this.rdoPartial.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 746);
		this.ClientSize = size;
		this.Controls.Add(this.FrameReplication);
		this.Controls.Add(this.GroupBox1);
		this.KeyPreview = true;
		this.Name = "frmSychDataAtHO";
		this.Text = "Data Synchronization by Head Office";
		this.FrameReplication.ResumeLayout(false);
		this.FrameReplication.PerformLayout();
		this.GrpBoxIP.ResumeLayout(false);
		this.GrpBoxIP.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpBox_RemoteLoginInfo.ResumeLayout(false);
		this.grpBox_RemoteLoginInfo.PerformLayout();
		this.grpMethod.ResumeLayout(false);
		this.grpMethod.PerformLayout();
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
		string strSql = "select shop_id,shop_code,shop_name from tbldefshops where IsReplecatedShop=1 order by shop_name asc";
		DataTable dataTable = new DataTable();
		dataTable = new DALReports().GetDataTable(strSql);
		ListItem.DataSource = dataTable;
		ListItem.DisplayMember = "shop_name";
		ListItem.ValueMember = "shop_code";
		txtServerName.Text = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
		txtDatabaseName.Text = ConfigurationManager.AppSettings["StrDBName"].ToString();
		txtPublisher.Visible = false;
		txtPublicationName.Visible = false;
		lblPublicationName.Visible = false;
		lblPublisherName.Visible = false;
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
		lblShopStatus.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point);
		lblStatus.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point);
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
				requestStream.Flush();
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
			strHoUpload = "Successful";
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			strHoUpload = "Unsuccessful. Upload cannot be completed due to following reason(s):\n1. FTP folder doesn't exist.\n2. File not found or in use.\n3. FTP server is not reachable.\nError Details: " + ex6.Message;
			ProjectData.ClearProjectError();
		}
		finally
		{
			strFrontProgress = "Downloading from HO to shop: " + strShopName + "/75";
		}
	}

	public void ftpDownload(string ftpPath, string localPath, string ftpHost, string ftpUserName, string ftpPassword)
	{
		try
		{
			strBackProgress = "Downloading for HO from shop: " + strShopName + "/70";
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
					responseStream.Flush();
					responseStream.Close();
					responseStream.Dispose();
					fileStream.Flush();
					fileStream.Close();
					fileStream.Dispose();
					ftpWebResponse.Close();
					text = text + "\r\n" + text2 + " " + ftpWebResponse.StatusDescription.ToString();
					ftpWebRequest2 = (FtpWebRequest)WebRequest.Create(new Uri("ftp://" + ftpHost + ftpPath + text2));
					ftpWebRequest2.Method = "RENAME";
					ftpWebRequest2.Timeout = 500000;
					ftpWebRequest2.UseBinary = true;
					ftpWebRequest2.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
					ftpWebRequest2.RenameTo = ftpPath + "Sent/" + text2;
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
					responseStream.Flush();
					responseStream.Close();
					responseStream.Dispose();
					ftpWebResponse.Close();
				}
				streamReader.Close();
				strHoDownload = "Successful";
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				strHoDownload = "Unsuccessful. Download cannot be completed due to following reason(s):\n1. FTP folder doesn't exist.\n2. File not found or in use.\n3. FTP server is not reachable.\nError Details: " + ex6.Message;
				ProjectData.ClearProjectError();
			}
			if (!rdoComplete.Checked)
			{
				return;
			}
			Application.DoEvents();
			strBackProgress = "Checking File Sequence for " + strShopName + "/85";
			Application.DoEvents();
			ModUtlGlobalFunctions.CheckFileSequence(Conversions.ToInteger(ModUtlGlobalFunctions.GetLastExecutedFile(intShopID)), "HO", strShopCode);
			Application.DoEvents();
			strBackProgress = "Decrypting to validate files for " + strShopName + "/85";
			Application.DoEvents();
			ModUtlGlobalFunctions.DecryptFile(localPath, checkAddList: true);
			Application.DoEvents();
			strBackProgress = "Decompressing to validate files for " + strShopName + "/85";
			Application.DoEvents();
			ModUtlGlobalFunctions.DeCompressByte(localPath, checkAddList: true);
			Application.DoEvents();
			ftpDownloadMissedFiles(ftpPath, localPath, ftpHost, ftpUserName, ftpPassword);
			Application.DoEvents();
			Application.DoEvents();
			strBackProgress = "Executing data at HO from shop: " + strShopName + "/85";
			Application.DoEvents();
			Application.DoEvents();
			Thread.Sleep(200);
			string strsql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" exec usp_DSync_ExecuteDataAtHO " + Conversions.ToString(intShopID), " ,'"), strShopCode), "','"), strLinkServer), "','"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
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
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				ProjectData.ClearProjectError();
			}
			strBackProgress = "Executing at HO complete/95";
		}
		catch (Exception ex9)
		{
			ProjectData.SetProjectError(ex9);
			Exception ex10 = ex9;
			if (ex10.Message.ToString().Contains("Non-negative number required.") | ex10.Message.ToString().Contains("GZip"))
			{
				strShopDownload = "Unsuccessful. File cannot be decompressed due to following reason(s): \n1. File is not properly downloaded.\n2. Or file generated at Shop is corrupt.\n" + ex10.Message;
			}
			else
			{
				strShopDownload = "Unsuccessful. " + ex10.Message;
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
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
		try
		{
			cmdStartReplication.Enabled = false;
			btnDiagnose.Enabled = false;
			cmdConnect.Enabled = false;
			grpMethod.Enabled = false;
			ProgressBar.Minimum = 0;
			ProgressBar.Maximum = 100;
			ProgressBar.Value = 0;
			PrgBarShop.Minimum = 0;
			PrgBarShop.Maximum = 100;
			PrgBarShop.Value = 0;
			SetMsg("");
			lblShopStatus.Text = "Status: ";
			try
			{
				string text = "";
				text = MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: true, "HoManual", "HO");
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
			string left = "";
			if (ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("At least one shop should be selected from the list.");
				ListItem.Focus();
				return;
			}
			string commandText;
			try
			{
				Application.DoEvents();
				Application.DoEvents();
				SetMsg("Setting database configurations");
				Thread.Sleep(50);
				ProgressBar.Value = 10;
				Application.DoEvents();
				Application.DoEvents();
				commandText = "sp_configure 'show advanced options', 1  reconfigure";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				Application.DoEvents();
				Application.DoEvents();
				Thread.Sleep(50);
				ProgressBar.Value = 20;
				Application.DoEvents();
				Application.DoEvents();
				commandText = "sp_configure 'xp_cmdshell', 1  reconfigure";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				Application.DoEvents();
				Application.DoEvents();
				Thread.Sleep(50);
				ProgressBar.Value = 30;
				Application.DoEvents();
				Application.DoEvents();
				commandText = "sp_configure 'show advanced options', 1 RECONFIGURE";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				Application.DoEvents();
				Application.DoEvents();
				Thread.Sleep(50);
				ProgressBar.Value = 40;
				Application.DoEvents();
				Application.DoEvents();
				commandText = "sp_configure 'Ole Automation Procedures', 1 RECONFIGURE";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			Application.DoEvents();
			Application.DoEvents();
			Thread.Sleep(50);
			ProgressBar.Value = 50;
			Application.DoEvents();
			Application.DoEvents();
			commandText = "EXEC sp_configure 'clr enabled', 1 RECONFIGURE WITH OVERRIDE";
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
			Application.DoEvents();
			Application.DoEvents();
			Thread.Sleep(50);
			ProgressBar.Value = 60;
			Application.DoEvents();
			Application.DoEvents();
			commandText = "EXEC sp_dbcmptlevel " + txtDatabaseName.Text + ", 90";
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
			Thread.Sleep(50);
			ProgressBar.Value = 70;
			Application.DoEvents();
			Application.DoEvents();
			commandText = "alter database " + txtDatabaseName.Text + " set trustworthy on";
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
			if (!GetFTPValues())
			{
				ProgressBar.Value = 0;
				SetMsg("Error filling FTP values");
				return;
			}
			Thread.Sleep(50);
			ProgressBar.Value = 85;
			Application.DoEvents();
			Application.DoEvents();
			GetFTPValues();
			Application.DoEvents();
			Application.DoEvents();
			SetMsg("Checking folder rights");
			Thread.Sleep(50);
			ProgressBar.Value = 100;
			Application.DoEvents();
			Application.DoEvents();
			try
			{
				if (Directory.Exists(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles")) && !Conversions.ToBoolean(GetDirectorySecurity(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles"), "Everyone")))
				{
					AddDirectorySecurity(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles"), "Everyone", FileSystemRights.FullControl, AccessControlType.Allow);
				}
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				ProjectData.ClearProjectError();
			}
			string text2 = "";
			Application.DoEvents();
			Application.DoEvents();
			SetMsg("Starting Data Transfer...");
			ProgressBar.Value = 0;
			Thread.Sleep(500);
			Application.DoEvents();
			Application.DoEvents();
			foreach (DataRowView selectedItem in ListItem.SelectedItems)
			{
				strLinkServer = "False";
				string text3 = "";
				strShopCode = selectedItem["shop_code"].ToString();
				strShopName = selectedItem["shop_name"].ToString();
				intShopID = Conversions.ToInteger(selectedItem["shop_id"]);
				PrgBarShop.Value = 0;
				lblShopStatus.Text = "...";
				ProgressBar.Value = 0;
				SetMsg("...");
				text3 = ShopDAL.GetShopConfigurationValue(intShopID, "Shop_SQLInst_Name");
				strShopCandelaPath = ShopDAL.GetShopConfigurationValue(intShopID, "Shop_Candela_Path");
				if (Operators.CompareString(text3, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Shop SQL instance is not found on \"Shop Definition -> Misc Tab\". Process for '" + strShopName + "' will be discontinued.");
					continue;
				}
				if (Operators.CompareString(strShopCandelaPath, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Shop Candela path is not found on \"Shop Definition -> Misc Tab\". Process for '" + strShopName + "' will be discontinued.");
					continue;
				}
				if (rdoComplete.Checked)
				{
					SetMsg("Connecting to shop server " + strShopName);
					Thread.Sleep(100);
					try
					{
						strShopIP = Dns.GetHostByName(text3.Split('\\')[0]).AddressList[0].ToString();
						if (string.IsNullOrEmpty(strShopIP))
						{
							ModUtlGlobalFunctions.ShowInformationMessage("Shop '" + strShopName + "' is not connected with your location, only local processing will be done.");
							strLinkServer = "False";
						}
						else
						{
							strLinkServer = "True";
						}
						if (Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0)
						{
							Ping ping = new Ping();
							PingReply pingReply = ping.Send(strShopIP);
							if (pingReply.Status == IPStatus.Success)
							{
								strLinkServer = "True";
							}
							else
							{
								ModUtlGlobalFunctions.ShowInformationMessage("Shop '" + strShopName + "' is not connected with your location, only local processing will be done.");
								strLinkServer = "False";
							}
						}
					}
					catch (Exception ex13)
					{
						ProjectData.SetProjectError(ex13);
						Exception ex14 = ex13;
						ModUtlGlobalFunctions.ShowInformationMessage("Shop '" + strShopName + "' is not connected with your location, only local processing will be done. " + ex14.Message);
						strLinkServer = "False";
						ProjectData.ClearProjectError();
					}
					SetMsg("Checking shop link server " + strShopName);
					Thread.Sleep(100);
					if (Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0)
					{
						string text4 = "";
						text4 = "if exists (select * from sys.servers where name='" + strShopIP + "') begin select 'yes' End  Else begin select 'no' End";
						Application.DoEvents();
						DataRow dataRow = new DAL.DALReports().ReturnDataRow(text4);
						Application.DoEvents();
						if (Operators.CompareString(dataRow[0].ToString(), "yes", TextCompare: false) != 0)
						{
							try
							{
								if (Operators.CompareString(text3, string.Empty, TextCompare: false) != 0)
								{
									CreateLinkedServer(strShopIP, text3);
								}
								else
								{
									ModUtlGlobalFunctions.ShowInformationMessage(strShopName + " SQL Instance not found in ho database. Only local processing will be done.");
									strLinkServer = "False";
								}
							}
							catch (Exception ex15)
							{
								ProjectData.SetProjectError(ex15);
								Exception ex16 = ex15;
								ModUtlGlobalFunctions.ShowInformationMessage(strShopName + " Link Server cannot be created at Shop. Only local processing will be done." + ex16.Message);
								strLinkServer = "False";
								ProjectData.ClearProjectError();
							}
						}
					}
					SetMsg("Checking already running data transfer process at " + strShopName);
					Thread.Sleep(100);
					if (Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0)
					{
						try
						{
							strShopSession = MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: true, "HoManual", "HO", strShopIP, txtDatabaseName.Text, atRemote: true);
							if (Operators.CompareString(strShopSession, "Ready", TextCompare: false) != 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage("Data transfer already in process for " + strShopName + ". Only local processing will be done. Status: " + strShopSession);
							}
						}
						catch (Exception ex17)
						{
							ProjectData.SetProjectError(ex17);
							Exception ex18 = ex17;
							ModUtlGlobalFunctions.ShowErrorMessage("Error while checking already in process data transfer for " + strShopName + ". Only local processing will be done. " + ex18.Message);
							strShopSession = "Busy";
							ProjectData.ClearProjectError();
						}
					}
				}
				Application.DoEvents();
				Application.DoEvents();
				SetMsg("Checking folder structure for shop: " + strShopName);
				Application.DoEvents();
				Application.DoEvents();
				ProgressBar.Value = 15;
				Thread.Sleep(100);
				Application.DoEvents();
				Application.DoEvents();
				if (!Directory.Exists(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + strShopCode)))
				{
					Directory.CreateDirectory(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + strShopCode + "\\Sent\\Transferred"));
					Directory.CreateDirectory(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + strShopCode + "\\Received\\Executed"));
				}
				strFTPRcvPath = "/" + strCompanyName + "/" + strShopCode + "/ToReceive/";
				strFTPSendPath = "/" + strCompanyName + "/" + strShopCode + "/ToSend/";
				if (rdoComplete.Checked)
				{
					Application.DoEvents();
					Application.DoEvents();
					SetMsg("Preparing data for shop: " + strShopName);
					ProgressBar.Value = 40;
					Thread.Sleep(500);
					Application.DoEvents();
					Application.DoEvents();
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" exec usp_Dsync_PrepareDataForShop " + Conversions.ToString(intShopID), " ,'"), strShopCode), "',"), Conversions.ToString(PacketSizes)), ","), Conversions.ToString(datatransferCD)), ",'"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
					DataTable dataTable = ExecuteDataReader(text2);
					try
					{
						if (dataTable == null)
						{
							strPrepForShop = "Unsuccessful";
						}
						else if (dataTable.Rows.Count > 0)
						{
							if (Operators.CompareString(Strings.Left(dataTable.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
							{
								strPrepForShop = dataTable.Rows[0][0].ToString();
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
					catch (Exception ex19)
					{
						ProjectData.SetProjectError(ex19);
						Exception ex20 = ex19;
						ProjectData.ClearProjectError();
					}
					SetMsg("Validating Files: " + strShopName);
					ModUtlGlobalFunctions.ValidateFiles(intShopID, strShopCode, "HO");
					Application.DoEvents();
					Application.DoEvents();
					lblShopStatus.Text = "Preparing data for HO: " + strShopName;
					PrgBarShop.Value = 25;
					Thread.Sleep(500);
					Application.DoEvents();
					Application.DoEvents();
					if ((Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0) & (Operators.CompareString(strShopSession, "Ready", TextCompare: false) == 0))
					{
						text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" exec [" + strShopIP, "]."), txtDatabaseName.Text), ".dbo.usp_Dsync_PrepareDataForHO "), Conversions.ToString(intShopID)), " ,'"), strShopCode), "','"), strShopCandelaPath), "', "), Conversions.ToString(PacketSizes)), ","), Conversions.ToString(datatransferCD)), ",'"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
						DataTable dataTable2 = ExecuteDataReader(text2);
						try
						{
							if (dataTable2 == null)
							{
								strPrepForHO = "Unsuccessful";
							}
							else if (dataTable2.Rows.Count > 0)
							{
								if (Operators.CompareString(Strings.Left(dataTable2.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
								{
									strPrepForHO = dataTable2.Rows[0][0].ToString();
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
						catch (Exception ex21)
						{
							ProjectData.SetProjectError(ex21);
							Exception ex22 = ex21;
							ProjectData.ClearProjectError();
						}
					}
					else
					{
						strPrepForHO = "Successful";
					}
					Application.DoEvents();
					Application.DoEvents();
					lblShopStatus.Text = "Uploading data for HO from: " + strShopName;
					PrgBarShop.Value = 50;
					Thread.Sleep(500);
					Application.DoEvents();
					Application.DoEvents();
					tmrCompletion.Enabled = true;
					tmrCompletion.Start();
					bgwShopUpload.RunWorkerAsync("Upload");
					Application.DoEvents();
					Application.DoEvents();
					SetMsg("Uploading data for shop: " + strShopName);
					ProgressBar.Value = 60;
					Thread.Sleep(500);
					Application.DoEvents();
					Application.DoEvents();
					bgwShopDownload.RunWorkerAsync("Download");
					while (bgwShopUpload.IsBusy)
					{
						Application.DoEvents();
					}
					while (bgwShopDownload.IsBusy)
					{
						Application.DoEvents();
					}
					Application.DoEvents();
					Application.DoEvents();
					lblStatus.Text = "Hand Shaking";
					lblShopStatus.Text = "Hand Shaking";
					Thread.Sleep(500);
					Application.DoEvents();
					Application.DoEvents();
					if ((Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0) & (Operators.CompareString(strShopSession, "Ready", TextCompare: false) == 0))
					{
						try
						{
							text2 = "select * from tblFileHSOnShop where shop_id =" + Conversions.ToString(intShopID);
							DataTable dataTable3 = new DAL.DALReports().GetDataTable(text2);
							if (dataTable3.Rows.Count > 0)
							{
								foreach (DataRow row in dataTable3.Rows)
								{
									text2 = "exec SP_SSB_UpdateStatusAtHO '" + row["File_No"].ToString() + "' ," + Conversions.ToString(intShopID) + " ,'" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt") + "' , 'Ok'";
									SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text2, null);
									text2 = "exec [" + strShopIP + "]." + txtDatabaseName.Text + ".dbo.SP_SSB_UpdateStatusAtShop '" + row["File_No"].ToString() + "' ," + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ,'" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt") + "' , 'Ok'";
									SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text2, null);
									text2 = Conversions.ToString(Operators.ConcatenateObject("delete from tblFileHSOnShop where FileHSOnShop_ID =  ", row["FileHSOnShop_ID"]));
									SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text2, null);
								}
							}
						}
						catch (Exception ex23)
						{
							ProjectData.SetProjectError(ex23);
							Exception ex24 = ex23;
							ProjectData.ClearProjectError();
						}
						try
						{
							MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "HoManual", "HO", strShopIP, txtDatabaseName.Text, atRemote: true);
						}
						catch (Exception ex25)
						{
							ProjectData.SetProjectError(ex25);
							Exception ex26 = ex25;
							ProjectData.ClearProjectError();
						}
					}
					Application.DoEvents();
					Application.DoEvents();
				}
				else
				{
					strPrepForHO = "Successful";
					strPrepForShop = "Successful";
					strShopUpload = "Successful";
					strShopDownload = "Successful";
					strExecAtHO = "Successful";
					strExecAtShop = "Successful";
					ProgressBar.Value = 40;
					Application.DoEvents();
					Application.DoEvents();
					Thread.Sleep(100);
					Application.DoEvents();
					Application.DoEvents();
					ftpUpload(strFTPRcvPath, Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + strShopCode + "\\Sent\\")), strFTPServer, strFTPUser, strFTPPassword);
					Application.DoEvents();
					Application.DoEvents();
					ProgressBar.Value = 80;
					Thread.Sleep(100);
					Application.DoEvents();
					Application.DoEvents();
					ftpDownload(strFTPSendPath, Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + strShopCode + "\\Received\\")), strFTPServer, strFTPUser, strFTPPassword);
					Application.DoEvents();
					Application.DoEvents();
				}
				lblStatus.Text = "Done";
				lblShopStatus.Text = "Done";
				ProgressBar.Value = 100;
				PrgBarShop.Value = 100;
				Thread.Sleep(100);
				Application.DoEvents();
				Application.DoEvents();
				if (!((Operators.CompareString(strPrepForShop, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strPrepForHO, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strExecAtHO, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strExecAtShop, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strShopDownload, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strShopUpload, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strHoUpload, "Successful", TextCompare: false) == 0) & (Operators.CompareString(strHoDownload, "Successful", TextCompare: false) == 0)))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("At shop " + strShopName, " data transfer done with following error(s):"), Interaction.IIf((Operators.CompareString(strPrepForShop, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strPrepForShop, 3), "Err", TextCompare: false) == 0), " Prepare for shop: " + strPrepForShop, "")), "\r\n"), Interaction.IIf((Operators.CompareString(strExecAtShop, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strExecAtShop, 3), "Err", TextCompare: false) == 0), " Execute at shop: " + strExecAtShop, "")), "\r\n"), Interaction.IIf((Operators.CompareString(strPrepForHO, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strPrepForHO, 3), "Err", TextCompare: false) == 0), " Prepare for HO: " + strPrepForHO, "")), "\r\n"), Interaction.IIf((Operators.CompareString(strExecAtHO, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strExecAtHO, 3), "Err", TextCompare: false) == 0), " Execute at HO: " + strExecAtHO, "")), "\r\n"), Interaction.IIf((Operators.CompareString(strShopUpload, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strShopUpload, 13), "Unsuccessful.", TextCompare: false) == 0), " Upload from shop: " + strShopUpload, "")), "\r\n"), Interaction.IIf((Operators.CompareString(strShopDownload, "Unsuccessful", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strShopDownload, 13), "Unsuccessful.", TextCompare: false) == 0), " Download at shop: " + strShopDownload, "")), "\r\n"), Interaction.IIf((Operators.CompareString(Strings.Left(strHoUpload, 13), "Unsuccessful.", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strHoUpload, 3), "Err", TextCompare: false) == 0), " Upload from HO: " + strHoUpload, "")), "\r\n"), Interaction.IIf((Operators.CompareString(Strings.Left(strHoDownload, 13), "Unsuccessful.", TextCompare: false) == 0) | (Operators.CompareString(Strings.Left(strHoDownload, 3), "Err", TextCompare: false) == 0), " Download at HO: " + strHoDownload, ""))));
					left = "Errors";
				}
				tmrCompletion.Stop();
				tmrCompletion.Enabled = false;
			}
			if (Operators.CompareString(left, "Errors", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Data transfer done with some issues. Please refer to K-03 Replication Error Log Report for details or contact Lumensoft.");
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReplicationCompConfirm"));
			}
		}
		catch (Exception ex27)
		{
			ProjectData.SetProjectError(ex27);
			Exception ex28 = ex27;
			ModUtlGlobalFunctions.ShowErrorMessage("Error at data transfer. " + ex28.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "HoManual", "HO");
			cmdStartReplication.Enabled = true;
			btnDiagnose.Enabled = true;
			cmdConnect.Enabled = true;
			grpMethod.Enabled = true;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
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
			frmCheckList frmCheckList2 = new frmCheckList(Name);
			frmCheckList2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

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

	public bool GetFTPValues()
	{
		bool result;
		try
		{
			strFTPServer = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FTPServer"), "f");
			strFTPUser = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FTPUser"), "f");
			strFTPPassword = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FTPPassword"), "f");
			PacketSizes = checked((int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Total Send Record Per Queue"))));
			strCompanyName = global::Utility.Utility.GetSystemConfigurationValue("FTPCompany");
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

	private void bgwShopUpload_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			if (Operators.ConditionalCompareObjectEqual(e.Argument, "Upload", TextCompare: false))
			{
				if ((Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0) & (Operators.CompareString(strShopSession, "Ready", TextCompare: false) == 0))
				{
					string text = "";
					text = "exec [" + strShopIP + "]." + txtDatabaseName.Text + ".dbo.ftpUploadAll '" + strFTPSendPath + "','" + strShopCandelaPath + "\\DatalogFiles\\HO\\Sent\\','" + strFTPServer + "','" + strFTPUser + "','" + strFTPPassword + "'";
					DataTable dataTable = ExecuteDataReader(text);
					Thread.Sleep(200);
					if (dataTable.Rows.Count > 0)
					{
						if (Operators.CompareString(Strings.Left(dataTable.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
						{
							strShopUpload = dataTable.Rows[0][0].ToString();
						}
						else
						{
							strShopUpload = "Successful";
						}
					}
					else
					{
						strShopUpload = "Successful";
					}
				}
				else
				{
					strShopUpload = "Successful";
				}
			}
			Thread.Sleep(500);
			ftpDownload(strFTPSendPath, Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + strShopCode + "\\Received\\")), strFTPServer, strFTPUser, strFTPPassword);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			strShopUpload = "Unsuccessful. " + ex2.Message;
			ProjectData.ClearProjectError();
		}
	}

	private void bgwShopDownload_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			if (Operators.ConditionalCompareObjectEqual(e.Argument, "Download", TextCompare: false))
			{
				ftpUpload(strFTPRcvPath, Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + strShopCode + "\\Sent\\")), strFTPServer, strFTPUser, strFTPPassword);
				Thread.Sleep(500);
				if ((Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0) & (Operators.CompareString(strShopSession, "Ready", TextCompare: false) == 0))
				{
					string text = "";
					text = "exec [" + strShopIP + "]." + txtDatabaseName.Text + ".dbo.ftpDownloadAll '" + strFTPRcvPath + "','" + strShopCandelaPath + "\\DatalogFiles\\HO\\Received\\','" + strFTPRcvPath + "Received/','" + strFTPServer + "','" + strFTPUser + "','" + strFTPPassword + "'";
					DataTable dataTable = ExecuteDataReader(text);
					Thread.Sleep(200);
					if (dataTable.Rows.Count > 0)
					{
						if (Operators.CompareString(Strings.Left(dataTable.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
						{
							strShopDownload = dataTable.Rows[0][0].ToString();
						}
						else
						{
							strShopDownload = "Successful";
						}
					}
					else
					{
						strShopDownload = "Successful";
					}
				}
				else
				{
					strShopDownload = "Successful";
				}
				strFrontProgress = "Executing at shop: " + strShopName + "/85";
				if ((Operators.CompareString(strLinkServer, "True", TextCompare: false) == 0) & (Operators.CompareString(strShopSession, "Ready", TextCompare: false) == 0))
				{
					Thread.Sleep(100);
					string strsql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" exec [" + strShopIP, "]."), txtDatabaseName.Text), ".dbo.DecryptFile '"), Interaction.IIf(strShopCandelaPath.EndsWith("\\"), strShopCandelaPath, strShopCandelaPath + "\\")), "DatalogFiles\\HO\\Received\\'"));
					try
					{
						DataTable dataTable2 = ExecuteDataReader(strsql);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					Thread.Sleep(100);
					strsql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" exec [" + strShopIP, "]."), txtDatabaseName.Text), ".dbo.DeCompressFile '"), Interaction.IIf(strShopCandelaPath.EndsWith("\\"), strShopCandelaPath, strShopCandelaPath + "\\")), "DatalogFiles\\HO\\Received\\'"));
					try
					{
						DataTable dataTable3 = ExecuteDataReader(strsql);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ProjectData.ClearProjectError();
					}
					Thread.Sleep(500);
					strsql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" exec [" + strShopIP, "]."), txtDatabaseName.Text), ".dbo.usp_DSync_ExecuteDataAtShop '["), Dns.GetHostByName(txtPublisher.Text).AddressList[0].ToString()), "]' ,'"), strShopCandelaPath), "','"), strLinkServer), "','"), Interaction.IIf(chkCmdShell.Checked, "Y", "N")), "'"));
					DataTable dataTable4 = ExecuteDataReader(strsql);
					try
					{
						if (dataTable4 == null)
						{
							strExecAtShop = "Unsuccessful";
						}
						else if (dataTable4.Rows.Count > 0)
						{
							if (Operators.CompareString(Strings.Left(dataTable4.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
							{
								strExecAtShop = dataTable4.Rows[0][0].ToString();
							}
							else
							{
								strExecAtShop = "Successful";
							}
						}
						else if (dataTable4.Rows.Count.Equals(0))
						{
							strExecAtShop = "Successful";
						}
						else
						{
							strExecAtShop = "Unsuccessful";
						}
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ProjectData.ClearProjectError();
					}
				}
				else
				{
					strExecAtShop = "Successful";
				}
			}
			strFrontProgress = "Executing at shop complete/95";
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			strShopDownload = "Unsuccessful. " + ex8.Message;
			ProjectData.ClearProjectError();
		}
	}

	private void tmrCompletion_Tick(object sender, EventArgs e)
	{
		tmrCompletion.Stop();
		tmrCompletion.Enabled = false;
		if (Operators.CompareString(strBackProgress, "", TextCompare: false) != 0 && PrgBarShop.Value < Conversions.ToInteger(strBackProgress.Split('/')[1]))
		{
			lblShopStatus.Text = strBackProgress.Split('/')[0];
			PrgBarShop.Value = Conversions.ToInteger(strBackProgress.Split('/')[1]);
			Thread.Sleep(350);
		}
		if (Operators.CompareString(strFrontProgress, "", TextCompare: false) != 0 && ProgressBar.Value < Conversions.ToInteger(strFrontProgress.Split('/')[1]))
		{
			SetMsg(strFrontProgress.Split('/')[0]);
			ProgressBar.Value = Conversions.ToInteger(strFrontProgress.Split('/')[1]);
			Thread.Sleep(350);
		}
		tmrCompletion.Start();
		tmrCompletion.Enabled = true;
	}

	private void btnSelectAll_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = ListItem.Items.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						ListItem.SetSelected(num2, value: true);
						num2++;
						continue;
					}
					break;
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

	private void btnInverse_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = ListItem.Items.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						ListItem.SetSelected(num2, value: false);
						num2++;
						continue;
					}
					break;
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

	public void AddDirectorySecurity(string FileName, string Account, FileSystemRights Rights, AccessControlType ControlType)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(FileName);
		DirectorySecurity accessControl = directoryInfo.GetAccessControl();
		accessControl.AddAccessRule(new FileSystemAccessRule(Account, Rights, InheritanceFlags.ContainerInherit, PropagationFlags.None, ControlType));
		accessControl.SetAccessRuleProtection(isProtected: true, preserveInheritance: true);
		directoryInfo.SetAccessControl(accessControl);
	}

	public void ftpDownloadMissedFiles(string ftpPath, string localPath, string ftpHost, string ftpUserName, string ftpPassword)
	{
		try
		{
			if (ModUtlGlobalFunctions.listofMissingFilesNumbers.Count == 0)
			{
				return;
			}
			Application.DoEvents();
			strBackProgress = "Downloading missing files/85";
			Application.DoEvents();
			string text = "";
			bool value = true;
			if (Operators.CompareString(ftpPath.ToString().Substring(1, 1), "/", TextCompare: false) != 0)
			{
				ftpPath = "/" + ftpPath.ToString();
			}
			ftpPath = ftpPath.ToString().Replace("\\", "/");
			string text2 = ftpPath + "Sent/";
			try
			{
				FtpWebRequest ftpWebRequest = (FtpWebRequest)WebRequest.Create("ftp://" + ftpHost + ftpPath);
				ftpWebRequest.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
				ftpWebRequest.KeepAlive = true;
				foreach (int listofMissingFilesNumber in ModUtlGlobalFunctions.listofMissingFilesNumbers)
				{
					string text3 = "";
					string text4 = listofMissingFilesNumber + "_xml_zip.encrypt";
					if (ModUtlGlobalFunctions.CheckIfFtpFileExists("ftp://" + ftpHost + ftpPath + text4, ftpUserName, ftpPassword))
					{
						text3 = "ToSend";
					}
					else
					{
						if (!ModUtlGlobalFunctions.CheckIfFtpFileExists("ftp://" + ftpHost + text2 + text4, ftpUserName, ftpPassword))
						{
							continue;
						}
						text3 = "Sent";
					}
					text4 = text4.Trim();
					switch (text4)
					{
					default:
						if (text4.Contains(".encrypt"))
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
					FileStream fileStream = new FileStream(localPath.ToString() + text4, FileMode.Create);
					FtpWebRequest ftpWebRequest2 = (FtpWebRequest)WebRequest.Create(new Uri(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("ftp://" + ftpHost, Interaction.IIf(Operators.CompareString(text3, "ToSend", TextCompare: false) == 0, ftpPath, text2)), text4))));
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
					responseStream.Flush();
					responseStream.Close();
					responseStream.Dispose();
					fileStream.Flush();
					fileStream.Close();
					fileStream.Dispose();
					ftpWebResponse.Close();
					text = text + "\r\n" + text4 + " " + ftpWebResponse.StatusDescription.ToString();
					if (Operators.CompareString(text3, "ToSend", TextCompare: false) == 0)
					{
						ftpWebRequest2 = (FtpWebRequest)WebRequest.Create(new Uri("ftp://" + ftpHost + ftpPath + text4));
						ftpWebRequest2.Method = "RENAME";
						ftpWebRequest2.Timeout = 500000;
						ftpWebRequest2.UseBinary = true;
						ftpWebRequest2.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
						ftpWebRequest2.RenameTo = ftpPath + "Sent/" + text4;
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
								ftpWebRequest2 = (FtpWebRequest)WebRequest.Create(new Uri("ftp://" + ftpHost + ftpPath + text4));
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
					}
					responseStream = ftpWebResponse.GetResponseStream();
					responseStream.Flush();
					responseStream.Close();
					responseStream.Dispose();
					ftpWebResponse.Close();
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			Application.DoEvents();
			Application.DoEvents();
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			ProjectData.ClearProjectError();
		}
	}
}
