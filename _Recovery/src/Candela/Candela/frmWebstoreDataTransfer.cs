#define DEBUG
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmWebstoreDataTransfer : Form, IGeneral
{
	public enum EnumGridMain
	{
		chk,
		TableName
	}

	public enum EnumGridDetail
	{
		chkColumn,
		TableName,
		TableColumn
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabConfigUtility")]
	private TabControl _TabConfigUtility;

	[AccessedThroughProperty("TabPgWebStoreDataTransfer")]
	private TabPage _TabPgWebStoreDataTransfer;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnTransfer")]
	private Button _btnTransfer;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("chkDownloadSales")]
	private CheckBox _chkDownloadSales;

	[AccessedThroughProperty("chkUploadConfiguration")]
	private CheckBox _chkUploadConfiguration;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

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

	[AccessedThroughProperty("grpUpload")]
	private GroupBox _grpUpload;

	[AccessedThroughProperty("lblUploadStatus")]
	private Label _lblUploadStatus;

	[AccessedThroughProperty("pbUpload")]
	private ProgressBar _pbUpload;

	[AccessedThroughProperty("grpDownload")]
	private GroupBox _grpDownload;

	[AccessedThroughProperty("lblDownloadStatus")]
	private Label _lblDownloadStatus;

	[AccessedThroughProperty("pbDownload")]
	private ProgressBar _pbDownload;

	[AccessedThroughProperty("bgwUpload")]
	private BackgroundWorker _bgwUpload;

	[AccessedThroughProperty("bgwDownload")]
	private BackgroundWorker _bgwDownload;

	[AccessedThroughProperty("tmrStatus")]
	private System.Windows.Forms.Timer _tmrStatus;

	[AccessedThroughProperty("TabPgWebStoreInitialDataTransfer")]
	private TabPage _TabPgWebStoreInitialDataTransfer;

	[AccessedThroughProperty("grdTableList")]
	private GridEX _grdTableList;

	[AccessedThroughProperty("btnProcess")]
	private Button _btnProcess;

	[AccessedThroughProperty("pbTable")]
	private ProgressBar _pbTable;

	[AccessedThroughProperty("pbOverAll")]
	private ProgressBar _pbOverAll;

	[AccessedThroughProperty("lblProgress")]
	private Label _lblProgress;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("cmbShops")]
	private ComboBox _cmbShops;

	[AccessedThroughProperty("btnInventoryUpdate")]
	private Button _btnInventoryUpdate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("dlgTextFile")]
	private OpenFileDialog _dlgTextFile;

	[AccessedThroughProperty("lblServiceStatus")]
	private Label _lblServiceStatus;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("grdProducts")]
	private GridEX _grdProducts;

	[AccessedThroughProperty("btnClearGrid")]
	private Button _btnClearGrid;

	private DataLogForWebstoreDAL objDal;

	private DataLogForWebstore objModel;

	private NameValueCollection mobjControlList;

	private int pbDownloadValue;

	private string lblDownloadValue;

	private int pbUploadValue;

	private string lblUploadValue;

	internal virtual TabControl TabConfigUtility
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabConfigUtility;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabConfigUtility = value;
		}
	}

	internal virtual TabPage TabPgWebStoreDataTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgWebStoreDataTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgWebStoreDataTransfer = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual Button btnTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTransfer_Click;
			if (_btnTransfer != null)
			{
				_btnTransfer.Click -= value2;
			}
			_btnTransfer = value;
			if (_btnTransfer != null)
			{
				_btnTransfer.Click += value2;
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

	internal virtual CheckBox chkDownloadSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDownloadSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDownloadSales = value;
		}
	}

	internal virtual CheckBox chkUploadConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkUploadConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkUploadConfiguration = value;
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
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
			_btnCancel = value;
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
			_btnDelete = value;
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
			_btnUpdate = value;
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
			_btnSave = value;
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
			_btnNew = value;
		}
	}

	internal virtual GroupBox grpUpload
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpUpload;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpUpload = value;
		}
	}

	internal virtual Label lblUploadStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUploadStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUploadStatus = value;
		}
	}

	internal virtual ProgressBar pbUpload
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbUpload;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbUpload = value;
		}
	}

	internal virtual GroupBox grpDownload
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDownload;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDownload = value;
		}
	}

	internal virtual Label lblDownloadStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDownloadStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDownloadStatus = value;
		}
	}

	internal virtual ProgressBar pbDownload
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbDownload;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbDownload = value;
		}
	}

	internal virtual BackgroundWorker bgwUpload
	{
		[DebuggerNonUserCode]
		get
		{
			return _bgwUpload;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DoWorkEventHandler value2 = bgwUpload_DoWork;
			if (_bgwUpload != null)
			{
				_bgwUpload.DoWork -= value2;
			}
			_bgwUpload = value;
			if (_bgwUpload != null)
			{
				_bgwUpload.DoWork += value2;
			}
		}
	}

	internal virtual BackgroundWorker bgwDownload
	{
		[DebuggerNonUserCode]
		get
		{
			return _bgwDownload;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DoWorkEventHandler value2 = bgwDownload_DoWork;
			if (_bgwDownload != null)
			{
				_bgwDownload.DoWork -= value2;
			}
			_bgwDownload = value;
			if (_bgwDownload != null)
			{
				_bgwDownload.DoWork += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer tmrStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _tmrStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tmrStatus_Tick;
			if (_tmrStatus != null)
			{
				_tmrStatus.Tick -= value2;
			}
			_tmrStatus = value;
			if (_tmrStatus != null)
			{
				_tmrStatus.Tick += value2;
			}
		}
	}

	internal virtual TabPage TabPgWebStoreInitialDataTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgWebStoreInitialDataTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgWebStoreInitialDataTransfer = value;
		}
	}

	internal virtual GridEX grdTableList
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdTableList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowCheckStateChangeEventHandler value2 = grdTableList_RowCheckStateChanged;
			if (_grdTableList != null)
			{
				_grdTableList.RowCheckStateChanged -= value2;
			}
			_grdTableList = value;
			if (_grdTableList != null)
			{
				_grdTableList.RowCheckStateChanged += value2;
			}
		}
	}

	internal virtual Button btnProcess
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProcess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProcess_Click;
			if (_btnProcess != null)
			{
				_btnProcess.Click -= value2;
			}
			_btnProcess = value;
			if (_btnProcess != null)
			{
				_btnProcess.Click += value2;
			}
		}
	}

	internal virtual ProgressBar pbTable
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbTable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbTable = value;
		}
	}

	internal virtual ProgressBar pbOverAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbOverAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbOverAll = value;
		}
	}

	internal virtual Label lblProgress
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProgress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProgress = value;
		}
	}

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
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

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual ComboBox cmbShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbShops = value;
		}
	}

	internal virtual Button btnInventoryUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInventoryUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInventoryUpdate_Click;
			if (_btnInventoryUpdate != null)
			{
				_btnInventoryUpdate.Click -= value2;
			}
			_btnInventoryUpdate = value;
			if (_btnInventoryUpdate != null)
			{
				_btnInventoryUpdate.Click += value2;
			}
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	internal virtual OpenFileDialog dlgTextFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _dlgTextFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = dlgTextFile_FileOk;
			if (_dlgTextFile != null)
			{
				_dlgTextFile.FileOk -= value2;
			}
			_dlgTextFile = value;
			if (_dlgTextFile != null)
			{
				_dlgTextFile.FileOk += value2;
			}
		}
	}

	internal virtual Label lblServiceStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblServiceStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblServiceStatus = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual GridEX grdProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdProducts = value;
		}
	}

	internal virtual Button btnClearGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClearGrid_Click;
			if (_btnClearGrid != null)
			{
				_btnClearGrid.Click -= value2;
			}
			_btnClearGrid = value;
			if (_btnClearGrid != null)
			{
				_btnClearGrid.Click += value2;
			}
		}
	}

	public frmWebstoreDataTransfer()
	{
		base.Load += frmWebstoreDataTransfer_Load;
		base.KeyDown += frmWebstoreDataTransfer_KeyDown;
		__ENCAddToList(this);
		pbDownloadValue = 0;
		lblDownloadValue = string.Empty;
		pbUploadValue = 0;
		lblUploadValue = string.Empty;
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
		this.TabConfigUtility = new System.Windows.Forms.TabControl();
		this.TabPgWebStoreDataTransfer = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.cmbShops = new System.Windows.Forms.ComboBox();
		this.btnInventoryUpdate = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lblServiceStatus = new System.Windows.Forms.Label();
		this.grpUpload = new System.Windows.Forms.GroupBox();
		this.lblUploadStatus = new System.Windows.Forms.Label();
		this.pbUpload = new System.Windows.Forms.ProgressBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkDownloadSales = new System.Windows.Forms.CheckBox();
		this.chkUploadConfiguration = new System.Windows.Forms.CheckBox();
		this.btnTransfer = new System.Windows.Forms.Button();
		this.grpDownload = new System.Windows.Forms.GroupBox();
		this.lblDownloadStatus = new System.Windows.Forms.Label();
		this.pbDownload = new System.Windows.Forms.ProgressBar();
		this.TabPgWebStoreInitialDataTransfer = new System.Windows.Forms.TabPage();
		this.btnClearGrid = new System.Windows.Forms.Button();
		this.grdProducts = new Janus.Windows.GridEX.GridEX();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.lblProgress = new System.Windows.Forms.Label();
		this.pbOverAll = new System.Windows.Forms.ProgressBar();
		this.pbTable = new System.Windows.Forms.ProgressBar();
		this.btnProcess = new System.Windows.Forms.Button();
		this.grdTableList = new Janus.Windows.GridEX.GridEX();
		this.Panel3 = new System.Windows.Forms.Panel();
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
		this.bgwUpload = new System.ComponentModel.BackgroundWorker();
		this.bgwDownload = new System.ComponentModel.BackgroundWorker();
		this.tmrStatus = new System.Windows.Forms.Timer(this.components);
		this.dlgTextFile = new System.Windows.Forms.OpenFileDialog();
		this.TabConfigUtility.SuspendLayout();
		this.TabPgWebStoreDataTransfer.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpUpload.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpDownload.SuspendLayout();
		this.TabPgWebStoreInitialDataTransfer.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProducts).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdTableList).BeginInit();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.TabConfigUtility.Controls.Add(this.TabPgWebStoreDataTransfer);
		this.TabConfigUtility.Controls.Add(this.TabPgWebStoreInitialDataTransfer);
		System.Windows.Forms.TabControl tabConfigUtility = this.TabConfigUtility;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabConfigUtility.Location = location;
		System.Windows.Forms.TabControl tabConfigUtility2 = this.TabConfigUtility;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabConfigUtility2.Margin = margin;
		this.TabConfigUtility.Name = "TabConfigUtility";
		System.Windows.Forms.TabControl tabConfigUtility3 = this.TabConfigUtility;
		location = new System.Drawing.Point(0, 0);
		tabConfigUtility3.Padding = location;
		this.TabConfigUtility.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabConfigUtility4 = this.TabConfigUtility;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabConfigUtility4.Size = size;
		this.TabConfigUtility.TabIndex = 11;
		this.TabPgWebStoreDataTransfer.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgWebStoreDataTransfer = this.TabPgWebStoreDataTransfer;
		location = new System.Drawing.Point(4, 22);
		tabPgWebStoreDataTransfer.Location = location;
		System.Windows.Forms.TabPage tabPgWebStoreDataTransfer2 = this.TabPgWebStoreDataTransfer;
		margin = new System.Windows.Forms.Padding(0);
		tabPgWebStoreDataTransfer2.Margin = margin;
		this.TabPgWebStoreDataTransfer.Name = "TabPgWebStoreDataTransfer";
		System.Windows.Forms.TabPage tabPgWebStoreDataTransfer3 = this.TabPgWebStoreDataTransfer;
		size = new System.Drawing.Size(1020, 530);
		tabPgWebStoreDataTransfer3.Size = size;
		this.TabPgWebStoreDataTransfer.TabIndex = 0;
		this.TabPgWebStoreDataTransfer.Text = "Webstore Data Transfer";
		this.TabPgWebStoreDataTransfer.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.GroupBox2);
		this.GroupBox3.Controls.Add(this.grpUpload);
		this.GroupBox3.Controls.Add(this.GroupBox1);
		this.GroupBox3.Controls.Add(this.btnTransfer);
		this.GroupBox3.Controls.Add(this.grpDownload);
		this.GroupBox3.Cursor = System.Windows.Forms.Cursors.AppStarting;
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(-4, 3);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1017, 524);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		this.GroupBox5.Controls.Add(this.cmbShops);
		this.GroupBox5.Controls.Add(this.btnInventoryUpdate);
		this.GroupBox5.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(717, 19);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(286, 100);
		groupBox4.Size = size;
		this.GroupBox5.TabIndex = 14;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Webstore Inventory Update";
		this.cmbShops.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbShops.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbShops;
		location = new System.Drawing.Point(63, 29);
		comboBox.Location = location;
		this.cmbShops.Name = "cmbShops";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbShops;
		size = new System.Drawing.Size(191, 21);
		comboBox2.Size = size;
		this.cmbShops.TabIndex = 9;
		System.Windows.Forms.Button button = this.btnInventoryUpdate;
		location = new System.Drawing.Point(23, 56);
		button.Location = location;
		this.btnInventoryUpdate.Name = "btnInventoryUpdate";
		System.Windows.Forms.Button button2 = this.btnInventoryUpdate;
		size = new System.Drawing.Size(233, 38);
		button2.Size = size;
		this.btnInventoryUpdate.TabIndex = 4;
		this.btnInventoryUpdate.Text = "Start Inventory Update";
		this.btnInventoryUpdate.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(22, 32);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(32, 13);
		label2.Size = size;
		this.Label1.TabIndex = 10;
		this.Label1.Text = "Shop";
		this.GroupBox2.Controls.Add(this.lblServiceStatus);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(511, 19);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(200, 100);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 10;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Service Status: ";
		this.lblServiceStatus.AutoSize = true;
		this.lblServiceStatus.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.lblServiceStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 45f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, 0);
		System.Windows.Forms.Label label3 = this.lblServiceStatus;
		location = new System.Drawing.Point(17, 31);
		label3.Location = location;
		this.lblServiceStatus.Name = "lblServiceStatus";
		System.Windows.Forms.Label label4 = this.lblServiceStatus;
		size = new System.Drawing.Size(158, 52);
		label4.Size = size;
		this.lblServiceStatus.TabIndex = 9;
		this.lblServiceStatus.Text = "Label1";
		this.grpUpload.Controls.Add(this.lblUploadStatus);
		this.grpUpload.Controls.Add(this.pbUpload);
		this.grpUpload.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.GroupBox groupBox7 = this.grpUpload;
		location = new System.Drawing.Point(3, 359);
		groupBox7.Location = location;
		this.grpUpload.Name = "grpUpload";
		System.Windows.Forms.GroupBox groupBox8 = this.grpUpload;
		size = new System.Drawing.Size(1011, 81);
		groupBox8.Size = size;
		this.grpUpload.TabIndex = 7;
		this.grpUpload.TabStop = false;
		this.grpUpload.Text = "Upload Configurations";
		this.grpUpload.Visible = false;
		this.lblUploadStatus.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblUploadStatus;
		location = new System.Drawing.Point(6, 55);
		label5.Location = location;
		this.lblUploadStatus.Name = "lblUploadStatus";
		System.Windows.Forms.Label label6 = this.lblUploadStatus;
		size = new System.Drawing.Size(99, 13);
		label6.Size = size;
		this.lblUploadStatus.TabIndex = 1;
		this.lblUploadStatus.Text = "Preparing to upload";
		this.pbUpload.Dock = System.Windows.Forms.DockStyle.Top;
		System.Windows.Forms.ProgressBar progressBar = this.pbUpload;
		location = new System.Drawing.Point(3, 16);
		progressBar.Location = location;
		this.pbUpload.Name = "pbUpload";
		System.Windows.Forms.ProgressBar progressBar2 = this.pbUpload;
		size = new System.Drawing.Size(1005, 36);
		progressBar2.Size = size;
		this.pbUpload.TabIndex = 0;
		this.GroupBox1.Controls.Add(this.chkDownloadSales);
		this.GroupBox1.Controls.Add(this.chkUploadConfiguration);
		this.GroupBox1.Cursor = System.Windows.Forms.Cursors.Default;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(12, 19);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(233, 73);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Transfer Options";
		this.chkDownloadSales.AutoSize = true;
		this.chkDownloadSales.Checked = true;
		this.chkDownloadSales.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkDownloadSales;
		location = new System.Drawing.Point(6, 42);
		checkBox.Location = location;
		this.chkDownloadSales.Name = "chkDownloadSales";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDownloadSales;
		size = new System.Drawing.Size(103, 17);
		checkBox2.Size = size;
		this.chkDownloadSales.TabIndex = 0;
		this.chkDownloadSales.Text = "Download Sales";
		this.chkDownloadSales.UseVisualStyleBackColor = true;
		this.chkUploadConfiguration.AutoSize = true;
		this.chkUploadConfiguration.Checked = true;
		this.chkUploadConfiguration.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox3 = this.chkUploadConfiguration;
		location = new System.Drawing.Point(6, 19);
		checkBox3.Location = location;
		this.chkUploadConfiguration.Name = "chkUploadConfiguration";
		System.Windows.Forms.CheckBox checkBox4 = this.chkUploadConfiguration;
		size = new System.Drawing.Size(130, 17);
		checkBox4.Size = size;
		this.chkUploadConfiguration.TabIndex = 0;
		this.chkUploadConfiguration.Text = "Upload Configurations";
		this.chkUploadConfiguration.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnTransfer;
		location = new System.Drawing.Point(12, 98);
		button3.Location = location;
		this.btnTransfer.Name = "btnTransfer";
		System.Windows.Forms.Button button4 = this.btnTransfer;
		size = new System.Drawing.Size(233, 38);
		button4.Size = size;
		this.btnTransfer.TabIndex = 4;
		this.btnTransfer.Text = "Start Data Transfer";
		this.btnTransfer.UseVisualStyleBackColor = true;
		this.grpDownload.Controls.Add(this.lblDownloadStatus);
		this.grpDownload.Controls.Add(this.pbDownload);
		this.grpDownload.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.GroupBox groupBox11 = this.grpDownload;
		location = new System.Drawing.Point(3, 440);
		groupBox11.Location = location;
		this.grpDownload.Name = "grpDownload";
		System.Windows.Forms.GroupBox groupBox12 = this.grpDownload;
		size = new System.Drawing.Size(1011, 81);
		groupBox12.Size = size;
		this.grpDownload.TabIndex = 8;
		this.grpDownload.TabStop = false;
		this.grpDownload.Text = "Download Sales";
		this.grpDownload.Visible = false;
		this.lblDownloadStatus.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblDownloadStatus;
		location = new System.Drawing.Point(6, 55);
		label7.Location = location;
		this.lblDownloadStatus.Name = "lblDownloadStatus";
		System.Windows.Forms.Label label8 = this.lblDownloadStatus;
		size = new System.Drawing.Size(113, 13);
		label8.Size = size;
		this.lblDownloadStatus.TabIndex = 1;
		this.lblDownloadStatus.Text = "Preparing to download";
		this.pbDownload.Dock = System.Windows.Forms.DockStyle.Top;
		System.Windows.Forms.ProgressBar progressBar3 = this.pbDownload;
		location = new System.Drawing.Point(3, 16);
		progressBar3.Location = location;
		this.pbDownload.Name = "pbDownload";
		System.Windows.Forms.ProgressBar progressBar4 = this.pbDownload;
		size = new System.Drawing.Size(1005, 36);
		progressBar4.Size = size;
		this.pbDownload.TabIndex = 0;
		this.TabPgWebStoreInitialDataTransfer.BackColor = System.Drawing.SystemColors.Control;
		this.TabPgWebStoreInitialDataTransfer.Controls.Add(this.btnClearGrid);
		this.TabPgWebStoreInitialDataTransfer.Controls.Add(this.grdProducts);
		this.TabPgWebStoreInitialDataTransfer.Controls.Add(this.btnLoadFile);
		this.TabPgWebStoreInitialDataTransfer.Controls.Add(this.lblProgress);
		this.TabPgWebStoreInitialDataTransfer.Controls.Add(this.pbOverAll);
		this.TabPgWebStoreInitialDataTransfer.Controls.Add(this.pbTable);
		this.TabPgWebStoreInitialDataTransfer.Controls.Add(this.btnProcess);
		this.TabPgWebStoreInitialDataTransfer.Controls.Add(this.grdTableList);
		System.Windows.Forms.TabPage tabPgWebStoreInitialDataTransfer = this.TabPgWebStoreInitialDataTransfer;
		location = new System.Drawing.Point(4, 22);
		tabPgWebStoreInitialDataTransfer.Location = location;
		this.TabPgWebStoreInitialDataTransfer.Name = "TabPgWebStoreInitialDataTransfer";
		System.Windows.Forms.TabPage tabPgWebStoreInitialDataTransfer2 = this.TabPgWebStoreInitialDataTransfer;
		margin = new System.Windows.Forms.Padding(3);
		tabPgWebStoreInitialDataTransfer2.Padding = margin;
		System.Windows.Forms.TabPage tabPgWebStoreInitialDataTransfer3 = this.TabPgWebStoreInitialDataTransfer;
		size = new System.Drawing.Size(1020, 530);
		tabPgWebStoreInitialDataTransfer3.Size = size;
		this.TabPgWebStoreInitialDataTransfer.TabIndex = 1;
		this.TabPgWebStoreInitialDataTransfer.Text = "Webstore Initial Data Transfer";
		System.Windows.Forms.Button button5 = this.btnClearGrid;
		location = new System.Drawing.Point(941, 6);
		button5.Location = location;
		this.btnClearGrid.Name = "btnClearGrid";
		System.Windows.Forms.Button button6 = this.btnClearGrid;
		size = new System.Drawing.Size(68, 23);
		button6.Size = size;
		this.btnClearGrid.TabIndex = 10;
		this.btnClearGrid.Text = "Clear Grid";
		this.btnClearGrid.UseVisualStyleBackColor = true;
		this.grdProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdProducts.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProducts.EmptyRows = true;
		this.grdProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdProducts.GroupByBoxVisible = false;
		this.grdProducts.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdProducts;
		location = new System.Drawing.Point(754, 35);
		gridEX.Location = location;
		this.grdProducts.Name = "grdProducts";
		this.grdProducts.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdProducts;
		size = new System.Drawing.Size(255, 431);
		gridEX2.Size = size;
		this.grdProducts.TabIndex = 9;
		this.grdProducts.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProducts.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button7 = this.btnLoadFile;
		location = new System.Drawing.Point(754, 6);
		button7.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button8 = this.btnLoadFile;
		size = new System.Drawing.Size(184, 23);
		button8.Size = size;
		this.btnLoadFile.TabIndex = 8;
		this.btnLoadFile.Text = "Load File";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.lblProgress.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.lblProgress.BackColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.Label label9 = this.lblProgress;
		location = new System.Drawing.Point(148, 259);
		label9.Location = location;
		this.lblProgress.Name = "lblProgress";
		System.Windows.Forms.Label label10 = this.lblProgress;
		size = new System.Drawing.Size(245, 23);
		label10.Size = size;
		this.lblProgress.TabIndex = 6;
		this.lblProgress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblProgress.Visible = false;
		this.pbOverAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.ProgressBar progressBar5 = this.pbOverAll;
		location = new System.Drawing.Point(89, 501);
		progressBar5.Location = location;
		this.pbOverAll.Name = "pbOverAll";
		System.Windows.Forms.ProgressBar progressBar6 = this.pbOverAll;
		size = new System.Drawing.Size(925, 23);
		progressBar6.Size = size;
		this.pbOverAll.TabIndex = 5;
		this.pbTable.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.ProgressBar progressBar7 = this.pbTable;
		location = new System.Drawing.Point(89, 472);
		progressBar7.Location = location;
		this.pbTable.Name = "pbTable";
		System.Windows.Forms.ProgressBar progressBar8 = this.pbTable;
		size = new System.Drawing.Size(925, 23);
		progressBar8.Size = size;
		this.pbTable.TabIndex = 4;
		this.btnProcess.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.Button button9 = this.btnProcess;
		location = new System.Drawing.Point(8, 472);
		button9.Location = location;
		this.btnProcess.Name = "btnProcess";
		System.Windows.Forms.Button button10 = this.btnProcess;
		size = new System.Drawing.Size(75, 52);
		button10.Size = size;
		this.btnProcess.TabIndex = 3;
		this.btnProcess.Text = "Process";
		this.btnProcess.UseVisualStyleBackColor = true;
		this.grdTableList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdTableList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdTableList.GroupByBoxVisible = false;
		this.grdTableList.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdTableList;
		location = new System.Drawing.Point(3, 6);
		gridEX3.Location = location;
		this.grdTableList.Name = "grdTableList";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdTableList;
		size = new System.Drawing.Size(745, 460);
		gridEX4.Size = size;
		this.grdTableList.TabIndex = 1;
		this.grdTableList.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnFirst);
		this.Panel3.Controls.Add(this.btnCancel);
		this.Panel3.Controls.Add(this.btnPrevious);
		this.Panel3.Controls.Add(this.btnDelete);
		this.Panel3.Controls.Add(this.btnNext);
		this.Panel3.Controls.Add(this.btnUpdate);
		this.Panel3.Controls.Add(this.btnLast);
		this.Panel3.Controls.Add(this.btnSave);
		this.Panel3.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel3;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel3 = this.Panel3;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel3.TabIndex = 12;
		System.Windows.Forms.Button button11 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button11.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button12 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button13.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button14 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button15.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button16 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button17.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button18 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button19.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button20 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button21.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button22 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button23 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button23.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button24 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button25 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button25.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button26 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button27 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button27.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button28 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button29 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button29.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button30 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.dlgTextFile.Filter = "Text Files|*.txt";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 741);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.TabConfigUtility);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmWebstoreDataTransfer";
		this.Text = "Webstore Data Transfer";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabConfigUtility.ResumeLayout(false);
		this.TabPgWebStoreDataTransfer.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpUpload.ResumeLayout(false);
		this.grpUpload.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpDownload.ResumeLayout(false);
		this.grpDownload.PerformLayout();
		this.TabPgWebStoreInitialDataTransfer.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdProducts).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdTableList).EndInit();
		this.Panel3.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmWebstoreDataTransfer_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			btnTransfer.Enabled = true;
			DataTable dataTable = new DALReports().GetDataTable("select '' as chk, TableName from tblListOfConfigurationTables");
			dataTable.TableName = "Tables";
			string strSql = "select distinct '' as chkColumn, tblListOfConfigurationTables.TableName as [TableName],INFORMATION_SCHEMA.COLUMNS.column_name as [TableColumn]  from tblListOfConfigurationTables  inner join INFORMATION_SCHEMA.COLUMNS on tblListOfConfigurationTables.TableName=INFORMATION_SCHEMA.COLUMNS.table_name  where INFORMATION_SCHEMA.COLUMNS.table_name in (select TableName from tblListOfConfigurationTables) ";
			DataTable dataTable2 = new DALReports().GetDataTable(strSql);
			dataTable2.TableName = "Table Columns";
			DataSet dataSet = new DataSet();
			dataSet.Tables.Add(dataTable);
			dataSet.Tables.Add(dataTable2);
			DataColumn[] parentColumns = new DataColumn[1] { dataTable.Columns["TableName"] };
			DataColumn[] childColumns = new DataColumn[1] { dataTable2.Columns["TableName"] };
			dataSet.Relations.Add("Table Columns", parentColumns, childColumns, createConstraints: false);
			grdTableList.DataSource = dataTable;
			grdTableList.RetrieveStructure(retrieveChildTables: true);
			ApplyGridSettings();
			chkDownloadSales.Visible = false;
			ServiceController serviceController = new ServiceController("WebStoreWinService");
			if ((serviceController.Status == ServiceControllerStatus.Running) | (serviceController.Status == ServiceControllerStatus.ContinuePending))
			{
				lblServiceStatus.Text = "Running";
			}
			else if (serviceController.Status == ServiceControllerStatus.Stopped)
			{
				lblServiceStatus.Text = "Stopped";
			}
			else if (serviceController.Status == ServiceControllerStatus.Paused)
			{
				lblServiceStatus.Text = "Paused";
			}
			else
			{
				lblServiceStatus.Text = "Please check status of service";
			}
			FillCombos();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmWebstoreDataTransfer_KeyDown(object sender, KeyEventArgs e)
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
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

	private void btnTransfer_Click(object sender, EventArgs e)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			if (IsValidate())
			{
				btnTransfer.Enabled = false;
				tmrStatus.Interval = 10;
				tmrStatus.Enabled = true;
				tmrStatus.Start();
				pbUpload.Maximum = Conversions.ToInteger(Interaction.IIf(GetMaximumLogs() == 0, 1, GetMaximumLogs()));
				pbUpload.Value = 0;
				pbUploadValue = 0;
				if (chkUploadConfiguration.Checked)
				{
					grpUpload.Visible = true;
					bgwUpload.RunWorkerAsync();
				}
				pbDownload.Maximum = 4;
				while (bgwUpload.IsBusy)
				{
					Application.DoEvents();
				}
				while (bgwDownload.IsBusy)
				{
					Application.DoEvents();
				}
				grpDownload.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			lblDownloadStatus.Text = "Error ...";
			pbDownload.Value = pbDownload.Maximum;
			Application.DoEvents();
			lblUploadStatus.Text = "Error ...";
			pbUpload.Value = pbUpload.Maximum;
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
			tmrStatus.Enabled = false;
			btnTransfer.Enabled = true;
		}
	}

	private void bgwUpload_DoWork(object sender, DoWorkEventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			SendLog sendLog;
			int num = default(int);
			do
			{
				sqlTransaction = sqlConnection.BeginTransaction();
				string empty = string.Empty;
				sendLog = new SendLog();
				sendLog.logs = new DataLogForWebstoreDAL().GetPendingDataLogList(sqlTransaction);
				num = checked(num + sendLog.logs.Count);
				if (sendLog.logs.Count > 0)
				{
					empty = DataLogForWebstoreDAL.JsonSerialize(sendLog);
					if (empty.ToString().Trim().Length > 0)
					{
						if (!UploadData(empty))
						{
							sqlTransaction.Rollback();
							return;
						}
						sqlTransaction.Commit();
					}
				}
				else if (num == 0)
				{
					sqlTransaction.Commit();
					lblUploadValue = "Successfull...";
					pbUploadValue = pbUpload.Maximum;
					Application.DoEvents();
					Thread.Sleep(100);
					Application.DoEvents();
					ModUtlGlobalFunctions.ShowInformationMessage("No Log found to upload");
					return;
				}
			}
			while (sendLog.logs.Count != 0);
			if (num > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgWebStoreConfigUploadSuccessfullly"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			lblUploadValue = "Error...";
			pbUploadValue = pbUpload.Maximum;
			Application.DoEvents();
			Thread.Sleep(100);
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}

	private void bgwDownload_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			DownloadData();
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgWebStoresDataDownLoadSuccess"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			lblDownloadValue = "Error ...";
			pbDownloadValue = pbDownload.Maximum;
			Application.DoEvents();
			Thread.Sleep(100);
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool DownloadData()
	{
		try
		{
			lblDownloadValue = "Downloading data ...";
			pbDownloadValue = 0;
			Application.DoEvents();
			Thread.Sleep(1000);
			Application.DoEvents();
			WebRequest webRequest = WebRequest.Create("http://demo.dukan.pk/apis/getUpdates.php");
			webRequest.Method = "POST";
			char[] chars = Conversions.ToCharArrayRankOne("app_id=candelaStore&app_pass=!!c@nd3l@!!&candela_client_id=1");
			byte[] bytes = Encoding.UTF8.GetBytes(chars);
			webRequest.ContentType = "application/x-www-form-urlencoded";
			webRequest.ContentLength = bytes.Length;
			ServicePointManager.Expect100Continue = false;
			Stream requestStream = webRequest.GetRequestStream();
			requestStream.Write(bytes, 0, bytes.Length);
			requestStream.Close();
			WebResponse response = webRequest.GetResponse();
			Debug.Print(((HttpWebResponse)response).StatusDescription);
			requestStream = response.GetResponseStream();
			StreamReader streamReader = new StreamReader(requestStream);
			string str = streamReader.ReadToEnd();
			streamReader.Close();
			requestStream.Close();
			response.Close();
			Application.DoEvents();
			lblDownloadValue = "Downloading data completed ...";
			pbDownloadValue = 1;
			Application.DoEvents();
			Thread.Sleep(1000);
			DataLogForWebstoreDAL dataLogForWebstoreDAL = new DataLogForWebstoreDAL();
			Application.DoEvents();
			lblDownloadValue = "Decrypting data ...";
			Application.DoEvents();
			Thread.Sleep(1000);
			ReceivedLog log = DataLogForWebstoreDAL.JsonDeSerialize(str);
			Application.DoEvents();
			lblDownloadValue = "Dycripting data completed ...";
			pbDownloadValue = 2;
			Application.DoEvents();
			Thread.Sleep(1000);
			Application.DoEvents();
			lblDownloadValue = "Saving data in the local database ...";
			Application.DoEvents();
			Thread.Sleep(1000);
			dataLogForWebstoreDAL.SaveReceivedLog(log);
			Application.DoEvents();
			lblDownloadValue = "Data save process completed ...";
			pbDownloadValue = 3;
			Application.DoEvents();
			Thread.Sleep(1000);
			Application.DoEvents();
			lblDownloadValue = "Processing data received ...";
			Application.DoEvents();
			Thread.Sleep(1000);
			dataLogForWebstoreDAL.ProcessReceivedLog();
			Application.DoEvents();
			lblDownloadValue = "Data processed successfully ...";
			pbDownloadValue = 4;
			Application.DoEvents();
			Thread.Sleep(1000);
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

	public bool UploadData(string PostLog)
	{
		checked
		{
			try
			{
				lblUploadValue = "Connecting...";
				Application.DoEvents();
				Thread.Sleep(1000);
				Application.DoEvents();
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("http://demo.dukan.pk/apis/postUpdates.php");
				httpWebRequest.KeepAlive = true;
				httpWebRequest.Method = "POST";
				string s = "app_id=candelaStore&app_pass=!!c@nd3l@!!&candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "&logs=" + HttpUtility.UrlEncode(PostLog);
				byte[] bytes = Encoding.UTF8.GetBytes(s);
				httpWebRequest.ContentType = "application/x-www-form-urlencoded";
				httpWebRequest.ContentLength = bytes.Length;
				ServicePointManager.Expect100Continue = false;
				httpWebRequest.Timeout = 300000;
				lblUploadValue = "Getting Request Stream...";
				Application.DoEvents();
				Thread.Sleep(1000);
				Application.DoEvents();
				Stream requestStream;
				try
				{
					requestStream = httpWebRequest.GetRequestStream();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw new Exception("Unable to Connect Server, Resolve your connection problem");
				}
				lblUploadValue = "Writing Data...";
				Application.DoEvents();
				Thread.Sleep(1000);
				Application.DoEvents();
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Close();
				lblUploadValue = "Getting Response...";
				Application.DoEvents();
				Thread.Sleep(1000);
				Application.DoEvents();
				HttpWebResponse httpWebResponse;
				try
				{
					httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					throw new Exception("Connot connect to Server due to poor network, Try Again");
				}
				Debug.Print(httpWebResponse.StatusDescription);
				requestStream = httpWebResponse.GetResponseStream();
				StreamReader streamReader = new StreamReader(requestStream);
				string text = streamReader.ReadToEnd();
				string[] array = text.Split(',');
				if (!array[0].Contains("11"))
				{
					streamReader.Close();
					requestStream.Close();
					httpWebResponse.Close();
					httpWebResponse.Dispose();
					streamReader.Dispose();
					requestStream.Dispose();
					objDal = new DataLogForWebstoreDAL();
					objDal.Add("UploadConfiguration", array, global::Utility.Utility.gintWebStoreID);
					lblUploadValue = "Error in Uploading...";
					pbUploadValue = pbUpload.Maximum;
					Application.DoEvents();
					Thread.Sleep(1000);
					Application.DoEvents();
					ModUtlGlobalFunctions.ShowInformationMessage("Error in Uploading Configuration\r\n" + array[1].Substring(12).Replace("\"}", "") + array[array.Length - 1]);
					return false;
				}
				streamReader.Close();
				requestStream.Close();
				httpWebResponse.Close();
				streamReader.Dispose();
				requestStream.Dispose();
				httpWebResponse.Dispose();
				requestStream.Flush();
				pbUploadValue++;
				lblUploadValue = "Uploaded Successfully...";
				Application.DoEvents();
				Thread.Sleep(1000);
				Application.DoEvents();
				return true;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
		}
	}

	public void UpdateUploadProgress(string StatusMessage = "Processing please wait ... ")
	{
		checked
		{
			try
			{
				Application.DoEvents();
				if (pbUpload.Value < pbUpload.Maximum)
				{
					pbUpload.Value++;
				}
				Application.DoEvents();
				lblUploadStatus.Text = StatusMessage;
				Application.DoEvents();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void UpdateDownloadProgress(string StatusMessage = "Processing please wait ... ")
	{
		checked
		{
			try
			{
				Application.DoEvents();
				if (pbDownload.Value < pbDownload.Maximum)
				{
					pbDownload.Value++;
				}
				Application.DoEvents();
				lblDownloadStatus.Text = StatusMessage;
				Application.DoEvents();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdTableList.RootTable.AllowEdit = InheritableBoolean.False;
			grdTableList.TotalRow = InheritableBoolean.False;
			grdTableList.RootTable.Columns[0].ColumnType = ColumnType.CheckBox;
			grdTableList.RootTable.Columns[0].ActAsSelector = true;
			grdTableList.RootTable.Columns[0].Width = 20;
			grdTableList.RootTable.Columns[1].FormatString = "";
			grdTableList.RootTable.Columns[1].Width = 300;
			if (grdTableList.RootTable.ChildTables.Count > 0)
			{
				grdTableList.RootTable.ChildTables[0].Columns[0].ColumnType = ColumnType.CheckBox;
				grdTableList.RootTable.ChildTables[0].Columns[0].ActAsSelector = true;
				grdTableList.RootTable.ChildTables[0].Columns[0].Width = 15;
				grdTableList.RootTable.ChildTables[0].Columns[1].Visible = false;
				grdTableList.RootTable.ChildTables[0].Columns[2].Visible = true;
				grdTableList.RootTable.ChildTables[0].Columns[2].FormatString = "";
				grdTableList.RootTable.ChildTables[0].Columns[2].Width = 250;
				grdTableList.RootTable.ChildTables[0].Columns[2].EditType = EditType.NoEdit;
				grdTableList.RootTable.ChildTables[0].TableHeader = InheritableBoolean.False;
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
			btnExit.Enabled = true;
			if (mobjControlList["chkDownloadSales"] == null)
			{
				chkDownloadSales.Checked = false;
				chkDownloadSales.Enabled = false;
			}
			else
			{
				chkDownloadSales.Enabled = true;
				chkDownloadSales.Checked = true;
			}
			if (mobjControlList["chkUpload"] == null)
			{
				chkUploadConfiguration.Checked = false;
				chkUploadConfiguration.Enabled = false;
			}
			else
			{
				chkUploadConfiguration.Enabled = true;
				chkUploadConfiguration.Checked = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		try
		{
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

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				dataTable.Rows[0]["Shop Name"] = "---Select---";
				cmbShops.DisplayMember = "Shop Name";
				cmbShops.ValueMember = "Shop ID";
				cmbShops.DataSource = dataTable;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				dataTable.Rows[0]["Shop Name"] = "---Select---";
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				cmbShops.DisplayMember = "Shop Name";
				cmbShops.ValueMember = "Shop ID";
				cmbShops.DataSource = filterDataFromDataTable;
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

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
		try
		{
			if (!chkUploadConfiguration.Checked)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select data transfer options");
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			btnFirst.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			btnLast.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void tmrStatus_Tick(object sender, EventArgs e)
	{
		try
		{
			tmrStatus.Enabled = false;
			Application.DoEvents();
			lblDownloadStatus.Text = lblDownloadValue;
			if (pbDownload.Maximum >= pbDownloadValue)
			{
				pbDownload.Value = pbDownloadValue;
			}
			Application.DoEvents();
			Application.DoEvents();
			lblUploadStatus.Text = "[" + pbUploadValue + "/" + pbUpload.Maximum + "] " + lblUploadValue;
			if (pbUpload.Maximum >= pbUploadValue)
			{
				pbUpload.Value = pbUploadValue;
			}
			Application.DoEvents();
			tmrStatus.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private int GetMaximumLogs()
	{
		string empty = string.Empty;
		decimal num = 0m;
		try
		{
			empty = "SELECT COUNT(*) FROM tbldatalogforwebstore LEFT OUTER JOIN  tbldatalogforwebstorestatus ON tbldatalogforwebstore.pk_id = tbldatalogforwebstorestatus.datalogid  WHERE tbldatalogforwebstore.pk_id > (select max(datalogid) from tblDataLogforwebstorestatus) ";
			num = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)));
			return Convert.ToInt32(Math.Ceiling(decimal.Divide(num, 500m)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnProcess_Click(object sender, EventArgs e)
	{
		if (grdTableList.GetCheckedRows().Length <= 0)
		{
			Interaction.MsgBox("Please select atleast one table.", MsgBoxStyle.Information);
			return;
		}
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		btnProcess.Enabled = false;
		grdTableList.Enabled = false;
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			lblProgress.Text = "Preparing please wait ...";
			lblProgress.Visible = true;
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			SqlCommand sqlCommand = new SqlCommand("Delete tbldatalogforwebstore", sqlConnection, sqlTransaction);
			sqlCommand.ExecuteNonQuery();
			SqlCommand sqlCommand2 = new SqlCommand("Delete tbldatalogforwebstorestatus", sqlConnection, sqlTransaction);
			sqlCommand2.ExecuteNonQuery();
			pbOverAll.Maximum = grdTableList.GetCheckedRows().Length;
			pbOverAll.Value = 0;
			pbTable.Value = 0;
			GridEXRow[] checkedRows = grdTableList.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				lblProgress.Text = "Processing " + gridEXRow.Cells["TableName"].Value.ToString() + " ...";
				if (gridEXRow.Children > 0)
				{
					List<string> lstProductItemIds = new List<string>();
					List<string> lstProdcutsIds = new List<string>();
					if ((grdProducts.RecordCount > 0 && grdProducts.DataSource != null) ? true : false)
					{
						lstProductItemIds = preProcessWork(ref lstProdcutsIds);
					}
					if (!processLog(gridEXRow.Cells["TableName"].Value.ToString(), sqlTransaction, lstProdcutsIds, lstProductItemIds))
					{
						break;
					}
				}
				pbOverAll.Value = checked(1 + pbOverAll.Value);
			}
			lblProgress.Visible = false;
			sqlTransaction.Commit();
			ModUtlGlobalFunctions.ShowInformationMessage("Operation Completed successfully!");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction?.Rollback();
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			btnProcess.Enabled = true;
			grdTableList.Enabled = true;
		}
	}

	public bool processLog(string TableName, SqlTransaction trans, List<string> lstProdcutsIds, List<string> lstProductItemIds)
	{
		checked
		{
			try
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				string text = string.Empty;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
				DataTable dataTable = new DataTable();
				DataColumn dataColumn = new DataColumn();
				int num = 0;
				int num2 = 0;
				DataTable dataTable2 = new DataTable();
				DataSet dataSet = new DataSet();
				string empty3 = string.Empty;
				string selectCommandText = " Select config_value from tblrcmsconfiguration where config_name = 'candela_web_id' ";
				sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable2);
				if (dataTable2 != null)
				{
					empty = dataTable2.Rows[0][0].ToString();
					StringBuilder stringBuilder = new StringBuilder();
					GridEXRow[] rows = grdTableList.GetRows();
					int num3 = default(int);
					foreach (GridEXRow gridEXRow in rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow.Cells[1].Value.ToString(), TableName, TextCompare: false) != 0)
						{
							continue;
						}
						GridEXRow[] childRows = gridEXRow.GetChildRows();
						foreach (GridEXRow gridEXRow2 in childRows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow2.Cells[0].Value, true, TextCompare: false))
							{
								stringBuilder.Append(gridEXRow2.Cells[2].Value.ToString() + ",");
							}
							else
							{
								num3++;
							}
							if (gridEXRow.Children == num3)
							{
								return true;
							}
						}
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tblShopProductInventory", TextCompare: false) == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SelectedShopIdsForEconnect"), "", TextCompare: false) != 0)
						{
							string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("SelectedShopIdsForEconnect");
							selectCommandText = "select " + stringBuilder.ToString().Remove(stringBuilder.Length - 1) + " FROM " + TableName + " where  shop_id IN (" + systemConfigurationValue + ")";
						}
						else
						{
							selectCommandText = "select " + stringBuilder.ToString().Remove(stringBuilder.Length - 1) + " FROM " + TableName;
						}
					}
					else
					{
						selectCommandText = "select " + stringBuilder.ToString().Remove(stringBuilder.Length - 1) + " FROM " + TableName;
					}
					if (grdProducts.RowCount > 0)
					{
						string text2 = selectCommandText;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName.ToLower(), "tbldefproducts", TextCompare: false) == 0)
						{
							foreach (string lstProdcutsId in lstProdcutsIds)
							{
								selectCommandText = text2 + " where product_id in (" + lstProdcutsId + ") ";
								sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
								DataTable dataTable3 = new DataTable();
								if ((dataTable == null) | (dataTable.Rows.Count == 0))
								{
									sqlDataAdapter.Fill(dataTable);
									continue;
								}
								sqlDataAdapter.Fill(dataTable3);
								dataTable.Merge(dataTable3);
							}
						}
						else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName.ToLower(), "tbldefproductprice", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName.ToLower(), "tbldefdiscountproducts", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName.ToLower(), "tblproductitem", TextCompare: false) == 0))
						{
							foreach (string lstProductItemId in lstProductItemIds)
							{
								selectCommandText = text2 + " where product_item_id in (" + lstProductItemId + ") ";
								sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
								DataTable dataTable4 = new DataTable();
								if ((dataTable == null) | (dataTable.Rows.Count == 0))
								{
									sqlDataAdapter.Fill(dataTable);
									continue;
								}
								sqlDataAdapter.Fill(dataTable4);
								dataTable.Merge(dataTable4);
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tblShopProductInventory", TextCompare: false) == 0)
						{
							foreach (string lstProductItemId2 in lstProductItemIds)
							{
								selectCommandText = ((!selectCommandText.Contains("where")) ? (text2 + " where product_item_id in (" + lstProductItemId2 + ")") : (text2 + " and product_item_id in (" + lstProductItemId2 + ")"));
								sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
								DataTable dataTable5 = new DataTable();
								if ((dataTable == null) | (dataTable.Rows.Count == 0))
								{
									sqlDataAdapter.Fill(dataTable);
									continue;
								}
								sqlDataAdapter.Fill(dataTable5);
								dataTable.Merge(dataTable5);
							}
						}
						else
						{
							sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
							sqlDataAdapter.Fill(dataTable);
						}
					}
					else
					{
						sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
						sqlDataAdapter.Fill(dataTable);
					}
					foreach (DataColumn column in dataTable.Columns)
					{
						text += column.ColumnName.ToLower();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.ColumnName, dataTable.Columns[dataTable.Columns.Count - 1].ColumnName, TextCompare: false) != 0)
						{
							text += ",";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.ColumnName, dataTable.Columns[dataTable.Columns.Count - 1].ColumnName, TextCompare: false) == 0)
						{
							text += ",candela_client_id ";
						}
					}
					if (dataTable.Rows.Count > 0)
					{
						pbTable.Maximum = dataTable.Rows.Count;
						pbTable.Value = 0;
					}
					string empty4 = string.Empty;
					try
					{
						foreach (DataRow row in dataTable.Rows)
						{
							string text3 = string.Empty;
							num2 = 0;
							pbTable.Value += 1;
							lblProgress.Text = "Processing " + TableName.ToString() + " [" + Conversions.ToString(pbTable.Value) + "/" + Conversions.ToString(pbTable.Maximum) + "]";
							Application.DoEvents();
							foreach (DataColumn column2 in dataTable.Columns)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.DataType.Name, "DateTime", TextCompare: false) == 0)
								{
									text3 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[column2.ColumnName.ToString()]))) ? (text3 + "'" + Strings.Format(RuntimeHelpers.GetObjectValue(row[column2.ColumnName.ToString()]), "yyyy-MM-dd HH:mm:ss") + "'") : (text3 + "null"));
								}
								else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tblDefProducts", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.ColumnName.ToString(), "iswebitem", TextCompare: false) == 0))
								{
									if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[column2.ColumnName.ToString()])))
									{
										text3 += Conversions.ToString(0);
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[column2.ColumnName.ToString()], true, TextCompare: false))
									{
										text3 += Conversions.ToString(1);
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[column2.ColumnName.ToString()], false, TextCompare: false))
									{
										text3 += Conversions.ToString(0);
									}
								}
								else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tblDefLineItems", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.ColumnName.ToString(), "IsAssortmentEnabled", TextCompare: false) == 0))
								{
									text3 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[column2.ColumnName.ToString()]))) ? (text3 + "'" + row[column2.ColumnName.ToString()].ToString().Replace("'", "\\'") + "'") : (text3 + "'False'"));
								}
								else
								{
									string empty5 = string.Empty;
									SqlDataAdapter sqlDataAdapter2 = new SqlDataAdapter();
									DataTable dataTable6 = new DataTable();
									if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tblProductItem", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.ColumnName.ToString(), "Product_Item_ID", TextCompare: false) == 0))
									{
										empty5 = "Select IswebItem from tblDefProducts inner join tblProductItem on tblDefProducts.product_id=tblProductItem.Product_Id where tblProductItem.Product_Item_ID=" + row[column2.ColumnName.ToString()].ToString().Replace("'", "\\'");
										sqlDataAdapter2 = new SqlDataAdapter(empty5, SQLHelper.CON_STR);
										sqlDataAdapter2.Fill(dataTable6);
										if ((dataTable6 != null) & (dataTable6.Rows.Count > 0))
										{
											empty2 = dataTable6.Rows[0][0].ToString();
											if (Information.IsDBNull(empty2) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "False", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "", TextCompare: false) == 0))
											{
												text3 = "";
												num2 = 1;
											}
											else
											{
												text3 = text3 + "'" + row[column2.ColumnName.ToString()].ToString().Replace("'", "\\'") + "'";
											}
										}
										else
										{
											text3 = "";
											num2 = 1;
										}
									}
									else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tblDefProductPrice", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.ColumnName.ToString(), "product_item_id", TextCompare: false) == 0))
									{
										empty5 = "Select IswebItem from tblDefProducts inner join tblProductItem on tblDefProducts.product_id=tblProductItem.Product_Id where tblProductItem.Product_Item_ID=" + row[column2.ColumnName.ToString()].ToString().Replace("'", "\\'");
										sqlDataAdapter2 = new SqlDataAdapter(empty5, SQLHelper.CON_STR);
										sqlDataAdapter2.Fill(dataTable6);
										if ((dataTable6 != null) & (dataTable6.Rows.Count > 0))
										{
											empty2 = dataTable6.Rows[0][0].ToString();
											if (Information.IsDBNull(empty2) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "False", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "", TextCompare: false) == 0))
											{
												text3 = "";
												num2 = 1;
											}
											else
											{
												text3 = text3 + "'" + row[column2.ColumnName.ToString()].ToString().Replace("'", "\\'") + "'";
											}
										}
										else
										{
											text3 = "";
											num2 = 1;
										}
									}
									else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tblDefProducts", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.ColumnName.ToString(), "product_id", TextCompare: false) == 0))
									{
										empty5 = "Select IswebItem from tblDefProducts  where product_id=" + row[column2.ColumnName.ToString()].ToString().Replace("'", "\\'");
										sqlDataAdapter2 = new SqlDataAdapter(empty5, SQLHelper.CON_STR);
										sqlDataAdapter2.Fill(dataTable6);
										if ((dataTable6 != null) & (dataTable6.Rows.Count > 0))
										{
											empty2 = dataTable6.Rows[0][0].ToString();
											if (Information.IsDBNull(empty2) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "False", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "", TextCompare: false) == 0))
											{
												text3 = "";
												num2 = 1;
											}
											else
											{
												text3 = text3 + "'" + row[column2.ColumnName.ToString()].ToString().Replace("'", "\\'") + "'";
											}
										}
										else
										{
											text3 = "";
											num2 = 1;
										}
									}
									else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tblDefDiscountProducts", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.ColumnName.ToString(), "Product_Item_ID", TextCompare: false) == 0))
									{
										empty5 = "Select IswebItem from tblDefProducts inner join tblProductItem on tblDefProducts.product_id=tblProductItem.Product_Id where tblProductItem.Product_Item_ID=" + row[column2.ColumnName.ToString()].ToString().Replace("'", "\\'");
										sqlDataAdapter2 = new SqlDataAdapter(empty5, SQLHelper.CON_STR);
										sqlDataAdapter2.Fill(dataTable6);
										if ((dataTable6 != null) & (dataTable6.Rows.Count > 0))
										{
											empty2 = dataTable6.Rows[0][0].ToString();
											if (Information.IsDBNull(empty2) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "False", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "", TextCompare: false) == 0))
											{
												text3 = "";
												num2 = 1;
											}
											else
											{
												text3 = text3 + "'" + row[column2.ColumnName.ToString()].ToString().Replace("'", "\\'") + "'";
											}
										}
										else
										{
											text3 = "";
											num2 = 1;
										}
									}
									else if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tblShopProductInventory", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.ColumnName.ToString(), "Product_Item_ID", TextCompare: false) == 0)))
									{
										text3 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[column2.ColumnName.ToString()]))) ? (text3 + "'" + row[column2.ColumnName.ToString()].ToString().Replace("'", "\\'") + "'") : (text3 + "null"));
									}
									else
									{
										empty5 = "Select IswebItem from tblDefProducts inner join tblProductItem on tblDefProducts.product_id=tblProductItem.Product_Id where tblProductItem.Product_Item_ID=" + row[column2.ColumnName.ToString()].ToString().Replace("'", "\\'");
										sqlDataAdapter2 = new SqlDataAdapter(empty5, SQLHelper.CON_STR);
										sqlDataAdapter2.Fill(dataTable6);
										if ((dataTable6 != null) & (dataTable6.Rows.Count > 0))
										{
											empty2 = dataTable6.Rows[0][0].ToString();
											if (Information.IsDBNull(empty2) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "False", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "", TextCompare: false) == 0))
											{
												text3 = "";
												num2 = 1;
											}
											else
											{
												text3 = text3 + "'" + row[column2.ColumnName.ToString()].ToString().Replace("'", "\\'") + "'";
											}
										}
										else
										{
											text3 = "";
											num2 = 1;
										}
									}
								}
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.ColumnName, dataTable.Columns[dataTable.Columns.Count - 1].ColumnName, TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "", TextCompare: false) != 0))
								{
									text3 += ",";
								}
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.ColumnName.ToLower(), "shop_id", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.ColumnName.ToLower(), "shopid", TextCompare: false) == 0))
								{
									num = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[column2.ColumnName]))) ? Conversions.ToInteger(row[column2.ColumnName]) : 0);
								}
							}
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "", TextCompare: false) != 0) & (num2 == 0))
							{
								empty3 = "insert into " + TableName.ToLower() + " (" + text + ") values(" + text3 + "," + empty + ")";
								string text4 = empty3.ToString().Replace("'", "''");
								empty4 = string.Empty;
								empty4 = " insert into tbldatalogforwebstore ( time_stamp , sql_type , table_name , sql_statement , shop_ids ,user_id ,shop_id ) values ( '' , 'insert' , '" + TableName.ToLower() + "' , '" + text4.ToString() + "' , '' ,  " + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + " , " + Conversions.ToString(num) + " ) ";
								object instance = new SqlCommand(empty4, trans.Connection, trans);
								NewLateBinding.LateCall(instance, null, "ExecuteNonQuery", new object[0], null, null, null, IgnoreReturn: true);
								num = 0;
							}
						}
						Application.DoEvents();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						throw ex2;
					}
					return true;
				}
				MessageBox.Show("Candela Client Id is not available ", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return false;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	private void grdTableList_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
	{
		try
		{
			int num = 0;
			if (grdTableList.CurrentRow.Children == 0)
			{
				return;
			}
			GridEXRow[] rows = grdTableList.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				GridEXRow[] childRows = gridEXRow.GetChildRows();
				foreach (GridEXRow gridEXRow2 in childRows)
				{
					if (gridEXRow.CheckState == RowCheckState.Checked)
					{
						gridEXRow2.IsChecked = true;
					}
					else
					{
						gridEXRow2.IsChecked = false;
					}
				}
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

	private void btnInventoryUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			if (cmbShops.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
				return;
			}
			uiCtrlLogin uiCtrlLogin2 = new uiCtrlLogin();
			uiCtrlLogin2.ShowDialog();
			if (uiCtrlLogin2.DialogResult != DialogResult.OK)
			{
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(uiCtrlLogin2.txtPwd.Text, "candelaeconnect", TextCompare: false) == 0)
			{
				if (uiCtrlLogin2.DialogResult != DialogResult.Cancel)
				{
					ProcessInventoryUpdatelog();
				}
				return;
			}
			while (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(uiCtrlLogin2.txtPwd.Text, "candelaeconnect", TextCompare: false) != 0)
			{
				if (uiCtrlLogin2.DialogResult == DialogResult.Cancel)
				{
					return;
				}
				ModUtlGlobalFunctions.ShowErrorMessage("Please enter a correct password.");
				uiCtrlLogin2.txtPwd.Text = "";
				uiCtrlLogin2.txtPwd.Focus();
				uiCtrlLogin2.ShowDialog();
			}
			if (uiCtrlLogin2.DialogResult != DialogResult.Cancel)
			{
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

	public void ProcessInventoryUpdatelog()
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("exec SPCreateLogForMismatchWebstoreInventory ", cmbShops.SelectedValue), " "));
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgWebStoreConfigUploadSuccessfullly"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		try
		{
			dlgTextFile.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void dlgTextFile_FileOk(object sender, CancelEventArgs e)
	{
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar("Validating file...", this);
				string text = "Following products are not defined in system. Please delete these products from file.\r\n";
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				UniqueConstraint constraint = new UniqueConstraint("Product Code", dataTable.Columns["Product Code"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				string[] array = new string[4];
				DataTable dataTable2 = new DataTable();
				DataColumn column = new DataColumn("Product_Id");
				DataColumn column2 = new DataColumn("Product_Item_Id");
				DataColumn column3 = new DataColumn("ProductCode");
				DataColumn column4 = new DataColumn("ProductName");
				dataTable2.Columns.Add(column);
				dataTable2.Columns.Add(column2);
				dataTable2.Columns.Add(column3);
				dataTable2.Columns.Add(column4);
				string[] array2 = File.ReadAllLines(dlgTextFile.FileName).Distinct().ToArray();
				Application.DoEvents();
				Application.DoEvents();
				int num = array2.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Application.DoEvents();
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[num2], "", TextCompare: false) != 0)
					{
						if (array2[num2].Contains("-"))
						{
							array = array2[num2].Split('-');
						}
						else
						{
							try
							{
								Array.Resize(ref array, 3);
								array[0] = array2[num2];
								array[1] = "999";
								array[2] = "999";
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								text = text + Environment.NewLine + array2[num2];
								ProjectData.ClearProjectError();
								goto IL_02ca;
							}
						}
						DataRow dataRow = dataTable2.NewRow();
						if (array2[num2].Contains("="))
						{
							array2[num2] = array2[num2].Remove(array2[num2].IndexOf("="));
						}
						DataRow dataRow2 = dataTable.Rows.Find(array2[num2]);
						if (dataRow2 != null)
						{
							dataRow["Product_Id"] = RuntimeHelpers.GetObjectValue(dataRow2["Product ID"]);
							dataRow["Product_Item_Id"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Item ID"]);
							dataRow["ProductCode"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Code"]);
							dataRow["ProductName"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Name"]);
							dataTable2.Rows.Add(dataRow);
						}
						else
						{
							text = text + Environment.NewLine + array2[num2];
						}
					}
					goto IL_02ca;
					IL_02ca:
					num2++;
				}
				if (text.Length > 88)
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowErrorMessage(text);
					return;
				}
				if (dataTable2.Rows.Count > 0)
				{
					grdProducts.DataSource = dataTable2;
					grdProducts.RetrieveStructure();
					grdProducts.RootTable.Columns[0].Visible = false;
					grdProducts.RootTable.Columns[1].Visible = false;
					grdProducts.RootTable.Columns[3].Width = 120;
					grdProducts.SearchColumn = grdProducts.RootTable.Columns[3];
					grdProducts.SearchColumn = grdProducts.RootTable.Columns[2];
					grdProducts.ScrollBars = Janus.Windows.GridEX.ScrollBars.Automatic;
					grdProducts.AllowEdit = InheritableBoolean.False;
				}
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnClearGrid_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdProducts.RowCount > 0)
			{
				DataTable dataTable = (DataTable)grdProducts.DataSource;
				dataTable.Rows.Clear();
				grdProducts.DataSource = dataTable;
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

	private List<string> preProcessWork(ref List<string> lstProdcutsIds)
	{
		checked
		{
			try
			{
				DataTable dataTable = (DataTable)grdProducts.DataSource;
				string text = "";
				DataView dataView = new DataView(dataTable.Copy());
				DataTable dataTable2 = dataView.ToTable(true, "Product_Id");
				foreach (DataRow row in dataTable2.Rows)
				{
					text = ((text.Length != 0) ? (text + "," + row["Product_ID"].ToString()) : row["Product_ID"].ToString());
				}
				string[] array = text.Split(',');
				int num = (int)Math.Round((double)array.Length / 100.0) * 100;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					string text2 = string.Join(",", array.Skip(num2).Take(100));
					if ((object)text2 != string.Empty)
					{
						lstProdcutsIds.Add(text2);
					}
					num2 += 100;
				}
				string text3 = "";
				List<string> list = new List<string>();
				int num5 = dataTable.Rows.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					text3 = ((text3.Length != 0) ? (text3 + "," + dataTable.Rows[num6]["Product_Item_ID"].ToString()) : dataTable.Rows[num6]["Product_Item_ID"].ToString());
					num6++;
				}
				string[] array2 = text3.Split(',');
				int num8 = (int)Math.Round((double)array2.Length / 100.0) * 100;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					int num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					string text4 = string.Join(",", array2.Skip(num9).Take(100));
					if ((object)text4 != string.Empty)
					{
						list.Add(text4);
					}
					num9 += 100;
				}
				return list;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}
}
