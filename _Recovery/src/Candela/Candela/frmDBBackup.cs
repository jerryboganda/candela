using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDBBackup : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("pnlHeader")]
	private Panel _pnlHeader;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("pbDBBackup")]
	private PictureBox _pbDBBackup;

	[AccessedThroughProperty("lblDescription")]
	private Label _lblDescription;

	[AccessedThroughProperty("TabDBBackup")]
	private TabControl _TabDBBackup;

	[AccessedThroughProperty("TabPgDBBackup")]
	private TabPage _TabPgDBBackup;

	[AccessedThroughProperty("grpBoxBackup")]
	private GroupBox _grpBoxBackup;

	[AccessedThroughProperty("txtBackupName")]
	private TextBox _txtBackupName;

	[AccessedThroughProperty("txtBackupLocation")]
	private TextBox _txtBackupLocation;

	[AccessedThroughProperty("txtBackupFileName")]
	private TextBox _txtBackupFileName;

	[AccessedThroughProperty("lblBackupFileName")]
	private Label _lblBackupFileName;

	[AccessedThroughProperty("lblBackupName")]
	private Label _lblBackupName;

	[AccessedThroughProperty("lblLocation")]
	private Label _lblLocation;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpBoxOperations")]
	private GroupBox _grpBoxOperations;

	[AccessedThroughProperty("optRestore")]
	private RadioButton _optRestore;

	[AccessedThroughProperty("optBackup")]
	private RadioButton _optBackup;

	[AccessedThroughProperty("cboDatabase")]
	private ComboBox _cboDatabase;

	[AccessedThroughProperty("lblServerName")]
	private Label _lblServerName;

	[AccessedThroughProperty("lblDBName")]
	private Label _lblDBName;

	[AccessedThroughProperty("btnBrowse")]
	private Button _btnBrowse;

	[AccessedThroughProperty("lblMessage")]
	private Label _lblMessage;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnVerify")]
	private Button _btnVerify;

	[AccessedThroughProperty("btnSchedule")]
	private Button _btnSchedule;

	[AccessedThroughProperty("btnBackup")]
	private Button _btnBackup;

	[AccessedThroughProperty("btnConnect")]
	private Button _btnConnect;

	[AccessedThroughProperty("txtServerName")]
	private TextBox _txtServerName;

	[AccessedThroughProperty("dlgBrowse")]
	private FolderBrowserDialog _dlgBrowse;

	[AccessedThroughProperty("gDatalogBackup")]
	private GroupBox _gDatalogBackup;

	[AccessedThroughProperty("txtDestFiles")]
	private TextBox _txtDestFiles;

	[AccessedThroughProperty("lblDestLogFiles")]
	private Label _lblDestLogFiles;

	[AccessedThroughProperty("txtsrcDatalogFiles")]
	private TextBox _txtsrcDatalogFiles;

	[AccessedThroughProperty("lblDataLogFiles")]
	private Label _lblDataLogFiles;

	[AccessedThroughProperty("btnBackupFiles")]
	private Button _btnBackupFiles;

	[AccessedThroughProperty("btnBrowsPath")]
	private Button _btnBrowsPath;

	[AccessedThroughProperty("BtnHelpText")]
	private Button _BtnHelpText;

	private NameValueCollection mobjControlList;

	private string strUsername;

	private string strPassword;

	internal virtual Panel pnlHeader
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlHeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlHeader = value;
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

	internal virtual PictureBox pbDBBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbDBBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbDBBackup = value;
		}
	}

	internal virtual Label lblDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDescription = value;
		}
	}

	internal virtual TabControl TabDBBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabDBBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabDBBackup = value;
		}
	}

	internal virtual TabPage TabPgDBBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgDBBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgDBBackup = value;
		}
	}

	internal virtual GroupBox grpBoxBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxBackup = value;
		}
	}

	internal virtual TextBox txtBackupName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBackupName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblBackupFileName_Click;
			if (_txtBackupName != null)
			{
				_txtBackupName.Click -= value2;
			}
			_txtBackupName = value;
			if (_txtBackupName != null)
			{
				_txtBackupName.Click += value2;
			}
		}
	}

	internal virtual TextBox txtBackupLocation
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBackupLocation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblBackupFileName_Click;
			if (_txtBackupLocation != null)
			{
				_txtBackupLocation.Click -= value2;
			}
			_txtBackupLocation = value;
			if (_txtBackupLocation != null)
			{
				_txtBackupLocation.Click += value2;
			}
		}
	}

	internal virtual TextBox txtBackupFileName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBackupFileName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblBackupFileName_Click;
			if (_txtBackupFileName != null)
			{
				_txtBackupFileName.Click -= value2;
			}
			_txtBackupFileName = value;
			if (_txtBackupFileName != null)
			{
				_txtBackupFileName.Click += value2;
			}
		}
	}

	internal virtual Label lblBackupFileName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBackupFileName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblBackupFileName_Click;
			if (_lblBackupFileName != null)
			{
				_lblBackupFileName.Click -= value2;
			}
			_lblBackupFileName = value;
			if (_lblBackupFileName != null)
			{
				_lblBackupFileName.Click += value2;
			}
		}
	}

	internal virtual Label lblBackupName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBackupName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblBackupFileName_Click;
			if (_lblBackupName != null)
			{
				_lblBackupName.Click -= value2;
			}
			_lblBackupName = value;
			if (_lblBackupName != null)
			{
				_lblBackupName.Click += value2;
			}
		}
	}

	internal virtual Label lblLocation
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLocation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblBackupFileName_Click;
			if (_lblLocation != null)
			{
				_lblLocation.Click -= value2;
			}
			_lblLocation = value;
			if (_lblLocation != null)
			{
				_lblLocation.Click += value2;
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

	internal virtual GroupBox grpBoxOperations
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxOperations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxOperations = value;
		}
	}

	internal virtual RadioButton optRestore
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRestore;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optBackup_CheckedChanged;
			if (_optRestore != null)
			{
				_optRestore.CheckedChanged -= value2;
			}
			_optRestore = value;
			if (_optRestore != null)
			{
				_optRestore.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optBackup_CheckedChanged;
			if (_optBackup != null)
			{
				_optBackup.CheckedChanged -= value2;
			}
			_optBackup = value;
			if (_optBackup != null)
			{
				_optBackup.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cboDatabase
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboDatabase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboDatabase_SelectedIndexChanged;
			if (_cboDatabase != null)
			{
				_cboDatabase.SelectedIndexChanged -= value2;
			}
			_cboDatabase = value;
			if (_cboDatabase != null)
			{
				_cboDatabase.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblServerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblServerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblServerName = value;
		}
	}

	internal virtual Label lblDBName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDBName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDBName = value;
		}
	}

	internal virtual Button btnBrowse
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBrowse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBrowse_Click;
			if (_btnBrowse != null)
			{
				_btnBrowse.Click -= value2;
			}
			_btnBrowse = value;
			if (_btnBrowse != null)
			{
				_btnBrowse.Click += value2;
			}
		}
	}

	internal virtual Label lblMessage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMessage = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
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
			EventHandler value2 = btnSave_Click;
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

	internal virtual Button btnFirst
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnFirst = value;
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual Button btnPrevious
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnPrevious = value;
		}
	}

	internal virtual Button btnDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
			}
		}
	}

	internal virtual Button btnNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnNext = value;
		}
	}

	internal virtual Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
			}
		}
	}

	internal virtual Button btnLast
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLast;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnLast = value;
		}
	}

	internal virtual Button btnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
			}
		}
	}

	internal virtual Button btnNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnNew != null)
			{
				_btnNew.Click -= value2;
			}
			_btnNew = value;
			if (_btnNew != null)
			{
				_btnNew.Click += value2;
			}
		}
	}

	internal virtual Button btnVerify
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnVerify;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnVerify = value;
		}
	}

	internal virtual Button btnSchedule
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnSchedule = value;
		}
	}

	internal virtual Button btnBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBackup_Click;
			if (_btnBackup != null)
			{
				_btnBackup.Click -= value2;
			}
			_btnBackup = value;
			if (_btnBackup != null)
			{
				_btnBackup.Click += value2;
			}
		}
	}

	internal virtual Button btnConnect
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnConnect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnConnect_Click;
			if (_btnConnect != null)
			{
				_btnConnect.Click -= value2;
			}
			_btnConnect = value;
			if (_btnConnect != null)
			{
				_btnConnect.Click += value2;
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

	internal virtual FolderBrowserDialog dlgBrowse
	{
		[DebuggerNonUserCode]
		get
		{
			return _dlgBrowse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dlgBrowse = value;
		}
	}

	internal virtual GroupBox gDatalogBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _gDatalogBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gDatalogBackup = value;
		}
	}

	internal virtual TextBox txtDestFiles
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDestFiles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblBackupFileName_Click;
			if (_txtDestFiles != null)
			{
				_txtDestFiles.Click -= value2;
			}
			_txtDestFiles = value;
			if (_txtDestFiles != null)
			{
				_txtDestFiles.Click += value2;
			}
		}
	}

	internal virtual Label lblDestLogFiles
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDestLogFiles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblBackupFileName_Click;
			if (_lblDestLogFiles != null)
			{
				_lblDestLogFiles.Click -= value2;
			}
			_lblDestLogFiles = value;
			if (_lblDestLogFiles != null)
			{
				_lblDestLogFiles.Click += value2;
			}
		}
	}

	internal virtual TextBox txtsrcDatalogFiles
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtsrcDatalogFiles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtsrcDatalogFiles = value;
		}
	}

	internal virtual Label lblDataLogFiles
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDataLogFiles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDataLogFiles = value;
		}
	}

	internal virtual Button btnBackupFiles
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBackupFiles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBackupFiles_Click;
			if (_btnBackupFiles != null)
			{
				_btnBackupFiles.Click -= value2;
			}
			_btnBackupFiles = value;
			if (_btnBackupFiles != null)
			{
				_btnBackupFiles.Click += value2;
			}
		}
	}

	internal virtual Button btnBrowsPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBrowsPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBrowsPath_Click;
			if (_btnBrowsPath != null)
			{
				_btnBrowsPath.Click -= value2;
			}
			_btnBrowsPath = value;
			if (_btnBrowsPath != null)
			{
				_btnBrowsPath.Click += value2;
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

	[DebuggerNonUserCode]
	public frmDBBackup()
	{
		base.FormClosing += frmDBBackup_FormClosing;
		base.Activated += frmDBBackup_Activated;
		base.Load += frmDBBackup_Load;
		base.KeyDown += frmDBBackup_KeyDown;
		base.Resize += frmDBBackup_Resize;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDBBackup));
		this.pnlHeader = new System.Windows.Forms.Panel();
		this.lblDescription = new System.Windows.Forms.Label();
		this.lblTitle = new System.Windows.Forms.Label();
		this.pbDBBackup = new System.Windows.Forms.PictureBox();
		this.TabDBBackup = new System.Windows.Forms.TabControl();
		this.TabPgDBBackup = new System.Windows.Forms.TabPage();
		this.grpBoxBackup = new System.Windows.Forms.GroupBox();
		this.btnVerify = new System.Windows.Forms.Button();
		this.btnSchedule = new System.Windows.Forms.Button();
		this.btnBackup = new System.Windows.Forms.Button();
		this.lblMessage = new System.Windows.Forms.Label();
		this.btnBrowse = new System.Windows.Forms.Button();
		this.txtBackupName = new System.Windows.Forms.TextBox();
		this.txtBackupLocation = new System.Windows.Forms.TextBox();
		this.txtBackupFileName = new System.Windows.Forms.TextBox();
		this.lblBackupFileName = new System.Windows.Forms.Label();
		this.lblBackupName = new System.Windows.Forms.Label();
		this.lblLocation = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.gDatalogBackup = new System.Windows.Forms.GroupBox();
		this.btnBackupFiles = new System.Windows.Forms.Button();
		this.btnBrowsPath = new System.Windows.Forms.Button();
		this.txtDestFiles = new System.Windows.Forms.TextBox();
		this.lblDestLogFiles = new System.Windows.Forms.Label();
		this.txtsrcDatalogFiles = new System.Windows.Forms.TextBox();
		this.lblDataLogFiles = new System.Windows.Forms.Label();
		this.btnConnect = new System.Windows.Forms.Button();
		this.txtServerName = new System.Windows.Forms.TextBox();
		this.grpBoxOperations = new System.Windows.Forms.GroupBox();
		this.optRestore = new System.Windows.Forms.RadioButton();
		this.optBackup = new System.Windows.Forms.RadioButton();
		this.cboDatabase = new System.Windows.Forms.ComboBox();
		this.lblServerName = new System.Windows.Forms.Label();
		this.lblDBName = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.dlgBrowse = new System.Windows.Forms.FolderBrowserDialog();
		this.BtnHelpText = new System.Windows.Forms.Button();
		this.pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pbDBBackup).BeginInit();
		this.TabDBBackup.SuspendLayout();
		this.TabPgDBBackup.SuspendLayout();
		this.grpBoxBackup.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.gDatalogBackup.SuspendLayout();
		this.grpBoxOperations.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.pnlHeader.BackColor = System.Drawing.Color.White;
		this.pnlHeader.Controls.Add(this.lblDescription);
		this.pnlHeader.Controls.Add(this.lblTitle);
		this.pnlHeader.Controls.Add(this.pbDBBackup);
		System.Windows.Forms.Panel panel = this.pnlHeader;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		panel.Location = location;
		this.pnlHeader.Name = "pnlHeader";
		System.Windows.Forms.Panel panel2 = this.pnlHeader;
		System.Drawing.Size size = new System.Drawing.Size(1028, 70);
		panel2.Size = size;
		this.pnlHeader.TabIndex = 0;
		this.lblDescription.AutoSize = true;
		System.Windows.Forms.Label label = this.lblDescription;
		location = new System.Drawing.Point(64, 26);
		label.Location = location;
		this.lblDescription.Name = "lblDescription";
		System.Windows.Forms.Label label2 = this.lblDescription;
		size = new System.Drawing.Size(707, 13);
		label2.Size = size;
		this.lblDescription.TabIndex = 2;
		this.lblDescription.Text = "Use this utility to manually perform backup or restore of your database. Select your database type and fill in the required fields to perform your backup.";
		this.lblTitle.AutoSize = true;
		this.lblTitle.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.lblTitle;
		location = new System.Drawing.Point(64, 10);
		label3.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label4 = this.lblTitle;
		size = new System.Drawing.Size(134, 16);
		label4.Size = size;
		this.lblTitle.TabIndex = 1;
		this.lblTitle.Text = "Backup Database";
		this.pbDBBackup.Image = (System.Drawing.Image)resources.GetObject("pbDBBackup.Image");
		System.Windows.Forms.PictureBox pictureBox = this.pbDBBackup;
		location = new System.Drawing.Point(12, 12);
		pictureBox.Location = location;
		this.pbDBBackup.Name = "pbDBBackup";
		System.Windows.Forms.PictureBox pictureBox2 = this.pbDBBackup;
		size = new System.Drawing.Size(49, 50);
		pictureBox2.Size = size;
		this.pbDBBackup.TabIndex = 0;
		this.pbDBBackup.TabStop = false;
		this.TabDBBackup.Controls.Add(this.TabPgDBBackup);
		System.Windows.Forms.TabControl tabDBBackup = this.TabDBBackup;
		location = new System.Drawing.Point(0, 73);
		tabDBBackup.Location = location;
		System.Windows.Forms.TabControl tabDBBackup2 = this.TabDBBackup;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabDBBackup2.Margin = margin;
		this.TabDBBackup.Name = "TabDBBackup";
		System.Windows.Forms.TabControl tabDBBackup3 = this.TabDBBackup;
		location = new System.Drawing.Point(0, 0);
		tabDBBackup3.Padding = location;
		this.TabDBBackup.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabDBBackup4 = this.TabDBBackup;
		size = new System.Drawing.Size(1028, 480);
		tabDBBackup4.Size = size;
		this.TabDBBackup.TabIndex = 6;
		this.TabPgDBBackup.Controls.Add(this.grpBoxBackup);
		this.TabPgDBBackup.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgDBBackup = this.TabPgDBBackup;
		location = new System.Drawing.Point(4, 22);
		tabPgDBBackup.Location = location;
		System.Windows.Forms.TabPage tabPgDBBackup2 = this.TabPgDBBackup;
		margin = new System.Windows.Forms.Padding(0);
		tabPgDBBackup2.Margin = margin;
		this.TabPgDBBackup.Name = "TabPgDBBackup";
		System.Windows.Forms.TabPage tabPgDBBackup3 = this.TabPgDBBackup;
		size = new System.Drawing.Size(1020, 454);
		tabPgDBBackup3.Size = size;
		this.TabPgDBBackup.TabIndex = 0;
		this.TabPgDBBackup.Text = "Microsoft® SQL Server™";
		this.TabPgDBBackup.UseVisualStyleBackColor = true;
		this.grpBoxBackup.Controls.Add(this.btnVerify);
		this.grpBoxBackup.Controls.Add(this.btnSchedule);
		this.grpBoxBackup.Controls.Add(this.btnBackup);
		this.grpBoxBackup.Controls.Add(this.lblMessage);
		this.grpBoxBackup.Controls.Add(this.btnBrowse);
		this.grpBoxBackup.Controls.Add(this.txtBackupName);
		this.grpBoxBackup.Controls.Add(this.txtBackupLocation);
		this.grpBoxBackup.Controls.Add(this.txtBackupFileName);
		this.grpBoxBackup.Controls.Add(this.lblBackupFileName);
		this.grpBoxBackup.Controls.Add(this.lblBackupName);
		this.grpBoxBackup.Controls.Add(this.lblLocation);
		this.grpBoxBackup.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.grpBoxBackup;
		location = new System.Drawing.Point(9, 140);
		groupBox.Location = location;
		this.grpBoxBackup.Name = "grpBoxBackup";
		System.Windows.Forms.GroupBox groupBox2 = this.grpBoxBackup;
		size = new System.Drawing.Size(996, 311);
		groupBox2.Size = size;
		this.grpBoxBackup.TabIndex = 9;
		this.grpBoxBackup.TabStop = false;
		this.grpBoxBackup.Text = "Complete Backup of Database";
		this.btnVerify.Image = (System.Drawing.Image)resources.GetObject("btnVerify.Image");
		this.btnVerify.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button = this.btnVerify;
		location = new System.Drawing.Point(587, 177);
		button.Location = location;
		this.btnVerify.Name = "btnVerify";
		System.Windows.Forms.Button button2 = this.btnVerify;
		size = new System.Drawing.Size(116, 31);
		button2.Size = size;
		this.btnVerify.TabIndex = 14;
		this.btnVerify.Text = "Verify";
		this.btnVerify.UseVisualStyleBackColor = true;
		this.btnVerify.Visible = false;
		this.btnSchedule.Image = (System.Drawing.Image)resources.GetObject("btnSchedule.Image");
		this.btnSchedule.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button3 = this.btnSchedule;
		location = new System.Drawing.Point(465, 177);
		button3.Location = location;
		this.btnSchedule.Name = "btnSchedule";
		System.Windows.Forms.Button button4 = this.btnSchedule;
		size = new System.Drawing.Size(116, 31);
		button4.Size = size;
		this.btnSchedule.TabIndex = 13;
		this.btnSchedule.Text = "Schedule";
		this.btnSchedule.UseVisualStyleBackColor = true;
		this.btnSchedule.Visible = false;
		this.btnBackup.Image = (System.Drawing.Image)resources.GetObject("btnBackup.Image");
		this.btnBackup.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button5 = this.btnBackup;
		location = new System.Drawing.Point(339, 177);
		button5.Location = location;
		this.btnBackup.Name = "btnBackup";
		System.Windows.Forms.Button button6 = this.btnBackup;
		size = new System.Drawing.Size(116, 31);
		button6.Size = size;
		this.btnBackup.TabIndex = 12;
		this.btnBackup.Text = "Backup Now!";
		this.btnBackup.UseVisualStyleBackColor = true;
		this.lblMessage.AutoSize = true;
		this.lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblMessage;
		location = new System.Drawing.Point(10, 127);
		label5.Location = location;
		this.lblMessage.Name = "lblMessage";
		System.Windows.Forms.Label label6 = this.lblMessage;
		size = new System.Drawing.Size(765, 32);
		label6.Size = size;
		this.lblMessage.TabIndex = 11;
		this.lblMessage.Text = resources.GetString("lblMessage.Text");
		System.Windows.Forms.Button button7 = this.btnBrowse;
		location = new System.Drawing.Point(588, 60);
		button7.Location = location;
		this.btnBrowse.Name = "btnBrowse";
		System.Windows.Forms.Button button8 = this.btnBrowse;
		size = new System.Drawing.Size(34, 20);
		button8.Size = size;
		this.btnBrowse.TabIndex = 10;
		this.btnBrowse.Text = "...";
		this.btnBrowse.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtBackupName;
		location = new System.Drawing.Point(114, 26);
		textBox.Location = location;
		this.txtBackupName.MaxLength = 50;
		this.txtBackupName.Name = "txtBackupName";
		System.Windows.Forms.TextBox textBox2 = this.txtBackupName;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtBackupName.TabIndex = 3;
		this.txtBackupName.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox3 = this.txtBackupLocation;
		location = new System.Drawing.Point(114, 60);
		textBox3.Location = location;
		this.txtBackupLocation.MaxLength = 1000;
		this.txtBackupLocation.Name = "txtBackupLocation";
		System.Windows.Forms.TextBox textBox4 = this.txtBackupLocation;
		size = new System.Drawing.Size(467, 20);
		textBox4.Size = size;
		this.txtBackupLocation.TabIndex = 4;
		System.Windows.Forms.TextBox textBox5 = this.txtBackupFileName;
		location = new System.Drawing.Point(114, 93);
		textBox5.Location = location;
		this.txtBackupFileName.MaxLength = 250;
		this.txtBackupFileName.Name = "txtBackupFileName";
		System.Windows.Forms.TextBox textBox6 = this.txtBackupFileName;
		size = new System.Drawing.Size(467, 20);
		textBox6.Size = size;
		this.txtBackupFileName.TabIndex = 5;
		System.Windows.Forms.Label label7 = this.lblBackupFileName;
		location = new System.Drawing.Point(8, 96);
		label7.Location = location;
		this.lblBackupFileName.Name = "lblBackupFileName";
		System.Windows.Forms.Label label8 = this.lblBackupFileName;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblBackupFileName.TabIndex = 8;
		this.lblBackupFileName.Text = "Backup File Name";
		System.Windows.Forms.Label label9 = this.lblBackupName;
		location = new System.Drawing.Point(8, 29);
		label9.Location = location;
		this.lblBackupName.Name = "lblBackupName";
		System.Windows.Forms.Label label10 = this.lblBackupName;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.lblBackupName.TabIndex = 6;
		this.lblBackupName.Text = "Backup Name";
		System.Windows.Forms.Label label11 = this.lblLocation;
		location = new System.Drawing.Point(8, 63);
		label11.Location = location;
		this.lblLocation.Name = "lblLocation";
		System.Windows.Forms.Label label12 = this.lblLocation;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.lblLocation.TabIndex = 7;
		this.lblLocation.Text = "Location";
		this.GroupBox1.Controls.Add(this.gDatalogBackup);
		this.GroupBox1.Controls.Add(this.btnConnect);
		this.GroupBox1.Controls.Add(this.txtServerName);
		this.GroupBox1.Controls.Add(this.grpBoxOperations);
		this.GroupBox1.Controls.Add(this.cboDatabase);
		this.GroupBox1.Controls.Add(this.lblServerName);
		this.GroupBox1.Controls.Add(this.lblDBName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 128);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.gDatalogBackup.Controls.Add(this.btnBackupFiles);
		this.gDatalogBackup.Controls.Add(this.btnBrowsPath);
		this.gDatalogBackup.Controls.Add(this.txtDestFiles);
		this.gDatalogBackup.Controls.Add(this.lblDestLogFiles);
		this.gDatalogBackup.Controls.Add(this.txtsrcDatalogFiles);
		this.gDatalogBackup.Controls.Add(this.lblDataLogFiles);
		System.Windows.Forms.GroupBox groupBox5 = this.gDatalogBackup;
		location = new System.Drawing.Point(449, 17);
		groupBox5.Location = location;
		this.gDatalogBackup.Name = "gDatalogBackup";
		System.Windows.Forms.GroupBox groupBox6 = this.gDatalogBackup;
		size = new System.Drawing.Size(510, 104);
		groupBox6.Size = size;
		this.gDatalogBackup.TabIndex = 14;
		this.gDatalogBackup.TabStop = false;
		this.gDatalogBackup.Text = "Data Log Files Backup";
		this.gDatalogBackup.Visible = false;
		this.btnBackupFiles.Image = (System.Drawing.Image)resources.GetObject("btnBackupFiles.Image");
		this.btnBackupFiles.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button9 = this.btnBackupFiles;
		location = new System.Drawing.Point(382, 66);
		button9.Location = location;
		this.btnBackupFiles.Name = "btnBackupFiles";
		System.Windows.Forms.Button button10 = this.btnBackupFiles;
		size = new System.Drawing.Size(116, 31);
		button10.Size = size;
		this.btnBackupFiles.TabIndex = 13;
		this.btnBackupFiles.Text = "Backup Files!";
		this.btnBackupFiles.UseVisualStyleBackColor = true;
		this.btnBackupFiles.Visible = false;
		System.Windows.Forms.Button button11 = this.btnBrowsPath;
		location = new System.Drawing.Point(464, 45);
		button11.Location = location;
		this.btnBrowsPath.Name = "btnBrowsPath";
		System.Windows.Forms.Button button12 = this.btnBrowsPath;
		size = new System.Drawing.Size(34, 20);
		button12.Size = size;
		this.btnBrowsPath.TabIndex = 11;
		this.btnBrowsPath.Text = "...";
		this.btnBrowsPath.UseVisualStyleBackColor = true;
		this.btnBrowsPath.Visible = false;
		System.Windows.Forms.TextBox textBox7 = this.txtDestFiles;
		location = new System.Drawing.Point(94, 45);
		textBox7.Location = location;
		this.txtDestFiles.MaxLength = 50;
		this.txtDestFiles.Name = "txtDestFiles";
		System.Windows.Forms.TextBox textBox8 = this.txtDestFiles;
		size = new System.Drawing.Size(365, 20);
		textBox8.Size = size;
		this.txtDestFiles.TabIndex = 9;
		this.txtDestFiles.Tag = "IsRequired";
		this.txtDestFiles.Visible = false;
		System.Windows.Forms.Label label13 = this.lblDestLogFiles;
		location = new System.Drawing.Point(11, 48);
		label13.Location = location;
		this.lblDestLogFiles.Name = "lblDestLogFiles";
		System.Windows.Forms.Label label14 = this.lblDestLogFiles;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblDestLogFiles.TabIndex = 10;
		this.lblDestLogFiles.Text = "Location";
		this.lblDestLogFiles.Visible = false;
		this.txtsrcDatalogFiles.Enabled = false;
		System.Windows.Forms.TextBox textBox9 = this.txtsrcDatalogFiles;
		location = new System.Drawing.Point(94, 19);
		textBox9.Location = location;
		this.txtsrcDatalogFiles.MaxLength = 50;
		this.txtsrcDatalogFiles.Name = "txtsrcDatalogFiles";
		System.Windows.Forms.TextBox textBox10 = this.txtsrcDatalogFiles;
		size = new System.Drawing.Size(365, 20);
		textBox10.Size = size;
		this.txtsrcDatalogFiles.TabIndex = 7;
		this.txtsrcDatalogFiles.Tag = "IsRequired";
		this.txtsrcDatalogFiles.Visible = false;
		System.Windows.Forms.Label label15 = this.lblDataLogFiles;
		location = new System.Drawing.Point(11, 22);
		label15.Location = location;
		this.lblDataLogFiles.Name = "lblDataLogFiles";
		System.Windows.Forms.Label label16 = this.lblDataLogFiles;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.lblDataLogFiles.TabIndex = 8;
		this.lblDataLogFiles.Text = "Data Log Files";
		this.lblDataLogFiles.Visible = false;
		this.btnConnect.AutoSize = true;
		System.Windows.Forms.Button button13 = this.btnConnect;
		location = new System.Drawing.Point(253, 17);
		button13.Location = location;
		this.btnConnect.Name = "btnConnect";
		System.Windows.Forms.Button button14 = this.btnConnect;
		size = new System.Drawing.Size(75, 23);
		button14.Size = size;
		this.btnConnect.TabIndex = 13;
		this.btnConnect.Text = "Connect";
		this.btnConnect.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox11 = this.txtServerName;
		location = new System.Drawing.Point(114, 18);
		textBox11.Location = location;
		this.txtServerName.MaxLength = 50;
		this.txtServerName.Name = "txtServerName";
		System.Windows.Forms.TextBox textBox12 = this.txtServerName;
		size = new System.Drawing.Size(132, 20);
		textBox12.Size = size;
		this.txtServerName.TabIndex = 12;
		this.txtServerName.Tag = "ReadOnly";
		this.grpBoxOperations.Controls.Add(this.optRestore);
		this.grpBoxOperations.Controls.Add(this.optBackup);
		System.Windows.Forms.GroupBox groupBox7 = this.grpBoxOperations;
		location = new System.Drawing.Point(11, 74);
		groupBox7.Location = location;
		this.grpBoxOperations.Name = "grpBoxOperations";
		System.Windows.Forms.GroupBox groupBox8 = this.grpBoxOperations;
		size = new System.Drawing.Size(315, 42);
		groupBox8.Size = size;
		this.grpBoxOperations.TabIndex = 11;
		this.grpBoxOperations.TabStop = false;
		this.grpBoxOperations.Text = "Operations";
		this.grpBoxOperations.Visible = false;
		this.optRestore.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optRestore;
		location = new System.Drawing.Point(152, 17);
		radioButton.Location = location;
		this.optRestore.Name = "optRestore";
		System.Windows.Forms.RadioButton radioButton2 = this.optRestore;
		size = new System.Drawing.Size(62, 17);
		radioButton2.Size = size;
		this.optRestore.TabIndex = 1;
		this.optRestore.Text = "Restore";
		this.optRestore.UseVisualStyleBackColor = true;
		this.optBackup.AutoSize = true;
		this.optBackup.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optBackup;
		location = new System.Drawing.Point(41, 17);
		radioButton3.Location = location;
		this.optBackup.Name = "optBackup";
		System.Windows.Forms.RadioButton radioButton4 = this.optBackup;
		size = new System.Drawing.Size(62, 17);
		radioButton4.Size = size;
		this.optBackup.TabIndex = 0;
		this.optBackup.TabStop = true;
		this.optBackup.Text = "Backup";
		this.optBackup.UseVisualStyleBackColor = true;
		this.cboDatabase.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboDatabase;
		location = new System.Drawing.Point(114, 47);
		comboBox.Location = location;
		this.cboDatabase.Name = "cboDatabase";
		System.Windows.Forms.ComboBox comboBox2 = this.cboDatabase;
		size = new System.Drawing.Size(212, 21);
		comboBox2.Size = size;
		this.cboDatabase.TabIndex = 10;
		System.Windows.Forms.Label label17 = this.lblServerName;
		location = new System.Drawing.Point(8, 21);
		label17.Location = location;
		this.lblServerName.Name = "lblServerName";
		System.Windows.Forms.Label label18 = this.lblServerName;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.lblServerName.TabIndex = 9;
		this.lblServerName.Text = "Server";
		System.Windows.Forms.Label label19 = this.lblDBName;
		location = new System.Drawing.Point(8, 50);
		label19.Location = location;
		this.lblDBName.Name = "lblDBName";
		System.Windows.Forms.Label label20 = this.lblDBName;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.lblDBName.TabIndex = 0;
		this.lblDBName.Text = "Database";
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnFirst);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnPrevious);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnNext);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnLast);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(0, 556);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 7;
		System.Windows.Forms.Button button15 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button15.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button16 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button17.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button18 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button19.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button20 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button21.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button22 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button23.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button24 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button25.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button26 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button27.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button28 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button29.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button30 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button31.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button32 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button33.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button34 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.BtnHelpText.Image = (System.Drawing.Image)resources.GetObject("BtnHelpText.Image");
		System.Windows.Forms.Button btnHelpText = this.BtnHelpText;
		location = new System.Drawing.Point(992, 71);
		btnHelpText.Location = location;
		this.BtnHelpText.Name = "BtnHelpText";
		System.Windows.Forms.Button btnHelpText2 = this.BtnHelpText;
		size = new System.Drawing.Size(21, 22);
		btnHelpText2.Size = size;
		this.BtnHelpText.TabIndex = 53;
		this.BtnHelpText.Tag = "HideText";
		this.BtnHelpText.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 608);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.BtnHelpText);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabDBBackup);
		this.Controls.Add(this.pnlHeader);
		this.KeyPreview = true;
		this.Name = "frmDBBackup";
		this.Text = "Backup Database";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.pnlHeader.ResumeLayout(false);
		this.pnlHeader.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pbDBBackup).EndInit();
		this.TabDBBackup.ResumeLayout(false);
		this.TabPgDBBackup.ResumeLayout(false);
		this.grpBoxBackup.ResumeLayout(false);
		this.grpBoxBackup.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.gDatalogBackup.ResumeLayout(false);
		this.gDatalogBackup.PerformLayout();
		this.grpBoxOperations.ResumeLayout(false);
		this.grpBoxOperations.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
			txtBackupLocation.Text = global::Utility.Utility.GetSystemConfigurationValue("default_backup_location");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
				break;
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void ProcShowHelp(Control Control)
	{
		checked
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				string name = Control.Name;
				Point location2;
				if (Operators.CompareString(name, "lblDestLogFiles", TextCompare: false) == 0 || Operators.CompareString(name, "txtDestFiles", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsglblDestLogFilesHelp"));
					string caption = stringBuilder.ToString();
					Point location = new Point(Control.Location.X + 623, Control.Location.Y + 256);
					Help.ShowPopup(Control, caption, location);
				}
				else if (Operators.CompareString(name, "lblBackupName", TextCompare: false) == 0 || Operators.CompareString(name, "txtBackupName", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsglblBackupNameHelp"));
					string caption2 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 175, Control.Location.Y + 370);
					Help.ShowPopup(Control, caption2, location2);
				}
				else if (Operators.CompareString(name, "lblLocation", TextCompare: false) == 0 || Operators.CompareString(name, "txtBackupLocation", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsglblLocationHelp"));
					string caption3 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 174, Control.Location.Y + 371);
					Help.ShowPopup(Control, caption3, location2);
				}
				else if (Operators.CompareString(name, "lblBackupFileName", TextCompare: false) == 0 || Operators.CompareString(name, "txtBackupFileName", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsglblBackupFileNameHelp"));
					string caption4 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 175, Control.Location.Y + 370);
					Help.ShowPopup(Control, caption4, location2);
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

	private void frmDBBackup_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDBBackup_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			txtServerName.Text = ConfigurationManager.AppSettings.Get("StrDBServerName");
			txtsrcDatalogFiles.Text = Application.StartupPath + "\\DatalogFiles";
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDBBackup_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else
			{
				if (e.Control & (e.KeyCode == Keys.E))
				{
					return;
				}
				if (e.Control & (e.KeyCode == Keys.X))
				{
					if (btnExit.Enabled)
					{
						Close();
					}
				}
				else
				{
					if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
					{
						return;
					}
					try
					{
						ModUtlVariables.gblnShowHelp = false;
						if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
						{
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "DB Backup");
							ModUtlVariables.gblnShowHelp = true;
						}
						else
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
						}
						return;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
						return;
					}
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDBBackup_Resize(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnConnect_Click(object sender, EventArgs e)
	{
		DBBackupDAL dBBackupDAL = new DBBackupDAL();
		string cON_STR = SQLHelper.CON_STR;
		try
		{
			if (cON_STR.Contains("Password"))
			{
				strUsername = ConfigurationManager.AppSettings.Get("StrUserName");
				strPassword = ConfigurationManager.AppSettings.Get("StrPassword");
				if (!strUsername.Contains("sa"))
				{
					strUsername = global::Utility.Utility.SymmetricEncryption.Decrypt(strUsername, "f");
				}
				if (!strPassword.Contains("lumensoft2003"))
				{
					strPassword = global::Utility.Utility.SymmetricEncryption.Decrypt(strPassword, "f");
				}
			}
			else
			{
				strUsername = "";
				strPassword = "";
			}
			ModUtlGlobalFunctions.ShowProgressBar("Loading databases ...");
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			if (dBBackupDAL.ConnectToServer(txtServerName.Text, strUsername, strPassword))
			{
				DataTable dataTable = new DataTable();
				dataTable = dBBackupDAL.GetDBList();
				cboDatabase.DisplayMember = "name";
				cboDatabase.ValueMember = "name";
				cboDatabase.DataSource = dataTable;
				if (dataTable.Rows.Count > 1)
				{
					string selectedValue = ConfigurationManager.AppSettings["StrDBName"];
					cboDatabase.SelectedValue = selectedValue;
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgServerNotFoundValidation"));
			}
			btnConnect.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void BtnHelpText_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.Help;
	}

	private void lblBackupFileName_Click(object sender, EventArgs e)
	{
		if (Cursor == Cursors.Help)
		{
			Control control = (Control)sender;
			Cursor = Cursors.Default;
			ProcShowHelp(control);
		}
	}

	private void cboDatabase_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cboDatabase.Items.Count > 0)
		{
			txtBackupName.Text = Conversions.ToString(Operators.ConcatenateObject(cboDatabase.SelectedValue, " Backup"));
			txtBackupFileName.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(cboDatabase.SelectedValue, "_Backup"), DateTime.Now.Year), "_"), DateTime.Now.Month), "_"), DateTime.Now.Day), "_"), DateTime.Now.Hour), "_"), DateTime.Now.Minute), "_"), DateTime.Now.Second), " .bak"));
			grpBoxBackup.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgCompleteBackup") + "(", cboDatabase.SelectedValue), ")"));
		}
	}

	private void btnBrowse_Click(object sender, EventArgs e)
	{
		dlgBrowse.ShowDialog();
		txtBackupLocation.Text = dlgBrowse.SelectedPath;
	}

	private void btnBackup_Click(object sender, EventArgs e)
	{
		try
		{
			if (cboDatabase.SelectedItem == null)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectDBValidation"));
				return;
			}
			if (Operators.CompareString(txtBackupName.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBackupName"));
				return;
			}
			if (Operators.CompareString(txtBackupLocation.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBackupFileLocation"));
				return;
			}
			if (Operators.CompareString(txtBackupFileName.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBackupFileName"));
				return;
			}
			DBBackupDAL dBBackupDAL = new DBBackupDAL();
			ModUtlGlobalFunctions.ShowProgressBar("DB Backup", this);
			if (optBackup.Checked)
			{
				Cursor = Cursors.WaitCursor;
				if (dBBackupDAL.BackupDatabase(strUsername, strPassword, Conversions.ToString(cboDatabase.SelectedValue), txtServerName.Text, txtBackupLocation.Text + "\\" + txtBackupFileName.Text, ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop, checked((short)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType)))
				{
					Cursor = Cursors.Arrow;
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDBBackupSucc"));
				}
			}
			else if (optRestore.Checked)
			{
				Cursor = Cursors.WaitCursor;
				if (dBBackupDAL.RestoreDatabase(strUsername, strPassword, Conversions.ToString(cboDatabase.SelectedValue), txtServerName.Text, txtBackupLocation.Text + "\\" + txtBackupFileName.Text))
				{
					Cursor = Cursors.Arrow;
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDBRestoredSucc"));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Arrow;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void optBackup_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			RadioButton radioButton = (RadioButton)sender;
			if (Operators.CompareString(radioButton.Name, "optBackup", TextCompare: false) == 0)
			{
				btnBackup.Text = "Backup Now!";
			}
			else if (Operators.CompareString(radioButton.Name, "optRestore", TextCompare: false) == 0)
			{
				btnBackup.Text = "Restore Now!";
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

	private void btnBackupFiles_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(txtDestFiles.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Please specify a destination location for DatalogFiles backup");
				txtDestFiles.Focus();
			}
			else if (new DBBackupDAL().BackupDataLogFiles(txtsrcDatalogFiles.Text, txtDestFiles.Text))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Backup completed");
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

	private void btnBrowsPath_Click(object sender, EventArgs e)
	{
		DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
		dlgBrowse.ShowDialog();
		txtDestFiles.Text = dlgBrowse.SelectedPath + "\\DatalogFiles" + serverDateTime.ToString("dd-MM-yyyy hh.mm.ss");
	}

	private void frmDBBackup_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}
}
