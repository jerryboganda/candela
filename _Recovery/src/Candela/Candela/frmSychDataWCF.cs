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
using System.Threading;
using System.Web.Services.Protocols;
using System.Windows.Forms;
using System.Xml;
using Candela.HOWebService;
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSychDataWCF : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("cmdStartReplication")]
	private Button _cmdStartReplication;

	[AccessedThroughProperty("pbShop")]
	private ProgressBar _pbShop;

	[AccessedThroughProperty("lblShopStatus")]
	private Label _lblShopStatus;

	[AccessedThroughProperty("bgwUpload")]
	private BackgroundWorker _bgwUpload;

	[AccessedThroughProperty("bgwDownload")]
	private BackgroundWorker _bgwDownload;

	[AccessedThroughProperty("lblHOStatus")]
	private Label _lblHOStatus;

	[AccessedThroughProperty("pbHO")]
	private ProgressBar _pbHO;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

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

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("Timer1")]
	private System.Windows.Forms.Timer _Timer1;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtBatchSize")]
	private TextBox _txtBatchSize;

	[AccessedThroughProperty("btnUpdate1")]
	private Button _btnUpdate1;

	[AccessedThroughProperty("lblServicepath")]
	private Label _lblServicepath;

	[AccessedThroughProperty("txtServicePath")]
	private TextBox _txtServicePath;

	[AccessedThroughProperty("btnBrowse")]
	private Button _btnBrowse;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtDownloadBatchSize")]
	private TextBox _txtDownloadBatchSize;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("lnkUpdateService")]
	private LinkLabel _lnkUpdateService;

	[AccessedThroughProperty("lnkCancel")]
	private LinkLabel _lnkCancel;

	[AccessedThroughProperty("LnkUpdateExpiryDate")]
	private LinkLabel _LnkUpdateExpiryDate;

	private int intDataLength;

	private bool blnDownloadCompleted;

	private bool blnUploadCompleted;

	private string strDownloadErrorString;

	private string strUploadErrorString;

	private long lngPrevReceived;

	private long lngPrevSent;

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

	internal virtual ProgressBar pbShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbShop = value;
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
			RunWorkerCompletedEventHandler value2 = bgwUpload_RunWorkerCompleted;
			ProgressChangedEventHandler value3 = bgwUpload_ProgressChanged;
			DoWorkEventHandler value4 = bgwUpload_DoWork;
			if (_bgwUpload != null)
			{
				_bgwUpload.RunWorkerCompleted -= value2;
				_bgwUpload.ProgressChanged -= value3;
				_bgwUpload.DoWork -= value4;
			}
			_bgwUpload = value;
			if (_bgwUpload != null)
			{
				_bgwUpload.RunWorkerCompleted += value2;
				_bgwUpload.ProgressChanged += value3;
				_bgwUpload.DoWork += value4;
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
			RunWorkerCompletedEventHandler value2 = bgwDownload_RunWorkerCompleted;
			ProgressChangedEventHandler value3 = bgwDownLoad_Progress;
			DoWorkEventHandler value4 = bgwDownload_DoWork;
			if (_bgwDownload != null)
			{
				_bgwDownload.RunWorkerCompleted -= value2;
				_bgwDownload.ProgressChanged -= value3;
				_bgwDownload.DoWork -= value4;
			}
			_bgwDownload = value;
			if (_bgwDownload != null)
			{
				_bgwDownload.RunWorkerCompleted += value2;
				_bgwDownload.ProgressChanged += value3;
				_bgwDownload.DoWork += value4;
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

	internal virtual ProgressBar pbHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbHO = value;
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
			_txtPublicationName = value;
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
			_lblPublicationName = value;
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
			_lblPublisherName = value;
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
			_LblDatabase = value;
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

	internal virtual TextBox txtBatchSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBatchSize = value;
		}
	}

	internal virtual Button btnUpdate1
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdate1_Click;
			if (_btnUpdate1 != null)
			{
				_btnUpdate1.Click -= value2;
			}
			_btnUpdate1 = value;
			if (_btnUpdate1 != null)
			{
				_btnUpdate1.Click += value2;
			}
		}
	}

	internal virtual Label lblServicepath
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblServicepath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblServicepath = value;
		}
	}

	internal virtual TextBox txtServicePath
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtServicePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtServicePath = value;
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

	internal virtual TextBox txtDownloadBatchSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDownloadBatchSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDownloadBatchSize = value;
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

	internal virtual LinkLabel lnkUpdateService
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkUpdateService;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkUpdateService_LinkClicked;
			if (_lnkUpdateService != null)
			{
				_lnkUpdateService.LinkClicked -= value2;
			}
			_lnkUpdateService = value;
			if (_lnkUpdateService != null)
			{
				_lnkUpdateService.LinkClicked += value2;
			}
		}
	}

	internal virtual LinkLabel lnkCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkCancel_LinkClicked;
			if (_lnkCancel != null)
			{
				_lnkCancel.LinkClicked -= value2;
			}
			_lnkCancel = value;
			if (_lnkCancel != null)
			{
				_lnkCancel.LinkClicked += value2;
			}
		}
	}

	internal virtual LinkLabel LnkUpdateExpiryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _LnkUpdateExpiryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel1_LinkClicked;
			if (_LnkUpdateExpiryDate != null)
			{
				_LnkUpdateExpiryDate.LinkClicked -= value2;
			}
			_LnkUpdateExpiryDate = value;
			if (_LnkUpdateExpiryDate != null)
			{
				_LnkUpdateExpiryDate.LinkClicked += value2;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSychDataWCF));
		this.btnExit = new System.Windows.Forms.Button();
		this.cmdStartReplication = new System.Windows.Forms.Button();
		this.pbShop = new System.Windows.Forms.ProgressBar();
		this.lblShopStatus = new System.Windows.Forms.Label();
		this.bgwUpload = new System.ComponentModel.BackgroundWorker();
		this.bgwDownload = new System.ComponentModel.BackgroundWorker();
		this.lblHOStatus = new System.Windows.Forms.Label();
		this.pbHO = new System.Windows.Forms.ProgressBar();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.lblTitle = new System.Windows.Forms.Label();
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
		this.Panel1 = new System.Windows.Forms.Panel();
		this.LnkUpdateExpiryDate = new System.Windows.Forms.LinkLabel();
		this.lnkCancel = new System.Windows.Forms.LinkLabel();
		this.lnkUpdateService = new System.Windows.Forms.LinkLabel();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtDownloadBatchSize = new System.Windows.Forms.TextBox();
		this.btnBrowse = new System.Windows.Forms.Button();
		this.lblServicepath = new System.Windows.Forms.Label();
		this.txtServicePath = new System.Windows.Forms.TextBox();
		this.btnUpdate1 = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtBatchSize = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(562, 363);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 14;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.cmdStartReplication.Enabled = false;
		this.cmdStartReplication.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.cmdStartReplication;
		location = new System.Drawing.Point(9, 238);
		button3.Location = location;
		this.cmdStartReplication.Name = "cmdStartReplication";
		System.Windows.Forms.Button button4 = this.cmdStartReplication;
		size = new System.Drawing.Size(601, 35);
		button4.Size = size;
		this.cmdStartReplication.TabIndex = 12;
		this.cmdStartReplication.Text = "Start Data Transfer...";
		this.cmdStartReplication.UseVisualStyleBackColor = true;
		System.Windows.Forms.ProgressBar progressBar = this.pbShop;
		location = new System.Drawing.Point(9, 284);
		progressBar.Location = location;
		this.pbShop.Name = "pbShop";
		System.Windows.Forms.ProgressBar progressBar2 = this.pbShop;
		size = new System.Drawing.Size(601, 23);
		progressBar2.Size = size;
		this.pbShop.TabIndex = 11;
		this.lblShopStatus.AutoSize = true;
		this.lblShopStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblShopStatus;
		location = new System.Drawing.Point(6, 312);
		label.Location = location;
		this.lblShopStatus.Name = "lblShopStatus";
		System.Windows.Forms.Label label2 = this.lblShopStatus;
		size = new System.Drawing.Size(51, 13);
		label2.Size = size;
		this.lblShopStatus.TabIndex = 15;
		this.lblShopStatus.Text = "Status :";
		this.bgwUpload.WorkerReportsProgress = true;
		this.bgwUpload.WorkerSupportsCancellation = true;
		this.bgwDownload.WorkerReportsProgress = true;
		this.bgwDownload.WorkerSupportsCancellation = true;
		this.lblHOStatus.AutoSize = true;
		this.lblHOStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblHOStatus;
		location = new System.Drawing.Point(6, 354);
		label3.Location = location;
		this.lblHOStatus.Name = "lblHOStatus";
		System.Windows.Forms.Label label4 = this.lblHOStatus;
		size = new System.Drawing.Size(51, 13);
		label4.Size = size;
		this.lblHOStatus.TabIndex = 17;
		this.lblHOStatus.Text = "Status :";
		System.Windows.Forms.ProgressBar progressBar3 = this.pbHO;
		location = new System.Drawing.Point(9, 328);
		progressBar3.Location = location;
		this.pbHO.Name = "pbHO";
		System.Windows.Forms.ProgressBar progressBar4 = this.pbHO;
		size = new System.Drawing.Size(601, 23);
		progressBar4.Size = size;
		this.pbHO.TabIndex = 16;
		this.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PictureBox1.Image = (System.Drawing.Image)resources.GetObject("PictureBox1.Image");
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(2, 4);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(158, 423);
		pictureBox2.Size = size;
		this.PictureBox1.TabIndex = 19;
		this.PictureBox1.TabStop = false;
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.lblTitle;
		location = new System.Drawing.Point(23, 5);
		label5.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label6 = this.lblTitle;
		size = new System.Drawing.Size(479, 24);
		label6.Size = size;
		this.lblTitle.TabIndex = 51;
		this.lblTitle.Text = "Data Synchronization";
		System.Windows.Forms.Button button5 = this.btnDiagnose;
		location = new System.Drawing.Point(305, 71);
		button5.Location = location;
		this.btnDiagnose.Name = "btnDiagnose";
		System.Windows.Forms.Button button6 = this.btnDiagnose;
		size = new System.Drawing.Size(142, 20);
		button6.Size = size;
		this.btnDiagnose.TabIndex = 3;
		this.btnDiagnose.Text = "Diagnose Environment";
		this.btnDiagnose.UseVisualStyleBackColor = true;
		this.txtPublicationName.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtPublicationName;
		location = new System.Drawing.Point(115, 130);
		textBox.Location = location;
		this.txtPublicationName.Name = "txtPublicationName";
		this.txtPublicationName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtPublicationName;
		size = new System.Drawing.Size(184, 20);
		textBox2.Size = size;
		this.txtPublicationName.TabIndex = 8;
		this.txtPublicationName.TabStop = false;
		this.lblPublicationName.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblPublicationName;
		location = new System.Drawing.Point(15, 130);
		label7.Location = location;
		this.lblPublicationName.Name = "lblPublicationName";
		System.Windows.Forms.Label label8 = this.lblPublicationName;
		size = new System.Drawing.Size(90, 13);
		label8.Size = size;
		this.lblPublicationName.TabIndex = 7;
		this.lblPublicationName.Text = "Publication Name";
		this.txtPublisher.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtPublisher;
		location = new System.Drawing.Point(115, 100);
		textBox3.Location = location;
		this.txtPublisher.Name = "txtPublisher";
		this.txtPublisher.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtPublisher;
		size = new System.Drawing.Size(184, 20);
		textBox4.Size = size;
		this.txtPublisher.TabIndex = 6;
		this.txtPublisher.TabStop = false;
		this.lblPublisherName.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblPublisherName;
		location = new System.Drawing.Point(15, 100);
		label9.Location = location;
		this.lblPublisherName.Name = "lblPublisherName";
		System.Windows.Forms.Label label10 = this.lblPublisherName;
		size = new System.Drawing.Size(81, 13);
		label10.Size = size;
		this.lblPublisherName.TabIndex = 5;
		this.lblPublisherName.Text = "Publisher Name";
		this.txtDatabaseName.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtDatabaseName;
		location = new System.Drawing.Point(115, 71);
		textBox5.Location = location;
		this.txtDatabaseName.Name = "txtDatabaseName";
		this.txtDatabaseName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtDatabaseName;
		size = new System.Drawing.Size(184, 20);
		textBox6.Size = size;
		this.txtDatabaseName.TabIndex = 4;
		this.txtDatabaseName.TabStop = false;
		this.LblDatabase.AutoSize = true;
		System.Windows.Forms.Label lblDatabase = this.LblDatabase;
		location = new System.Drawing.Point(15, 71);
		lblDatabase.Location = location;
		this.LblDatabase.Name = "LblDatabase";
		System.Windows.Forms.Label lblDatabase2 = this.LblDatabase;
		size = new System.Drawing.Size(53, 13);
		lblDatabase2.Size = size;
		this.LblDatabase.TabIndex = 3;
		this.LblDatabase.Text = "Database";
		System.Windows.Forms.Button button7 = this.cmdConnect;
		location = new System.Drawing.Point(305, 43);
		button7.Location = location;
		this.cmdConnect.Name = "cmdConnect";
		System.Windows.Forms.Button button8 = this.cmdConnect;
		size = new System.Drawing.Size(75, 20);
		button8.Size = size;
		this.cmdConnect.TabIndex = 2;
		this.cmdConnect.Text = "Connect";
		this.cmdConnect.UseVisualStyleBackColor = true;
		this.txtServerName.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtServerName;
		location = new System.Drawing.Point(115, 43);
		textBox7.Location = location;
		this.txtServerName.Name = "txtServerName";
		this.txtServerName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtServerName;
		size = new System.Drawing.Size(184, 20);
		textBox8.Size = size;
		this.txtServerName.TabIndex = 1;
		this.txtServerName.TabStop = false;
		this.lblServer.AutoSize = true;
		this.lblServer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.lblServer;
		location = new System.Drawing.Point(15, 43);
		label11.Location = location;
		this.lblServer.Name = "lblServer";
		System.Windows.Forms.Label label12 = this.lblServer;
		size = new System.Drawing.Size(44, 13);
		label12.Size = size;
		this.lblServer.TabIndex = 0;
		this.lblServer.Text = "Server";
		this.Timer1.Enabled = true;
		this.Timer1.Interval = 1000;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.LnkUpdateExpiryDate);
		this.Panel1.Controls.Add(this.lnkCancel);
		this.Panel1.Controls.Add(this.lnkUpdateService);
		this.Panel1.Controls.Add(this.Label3);
		this.Panel1.Controls.Add(this.Label2);
		this.Panel1.Controls.Add(this.txtDownloadBatchSize);
		this.Panel1.Controls.Add(this.btnBrowse);
		this.Panel1.Controls.Add(this.lblServicepath);
		this.Panel1.Controls.Add(this.txtServicePath);
		this.Panel1.Controls.Add(this.btnUpdate1);
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this.txtBatchSize);
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.lblTitle);
		this.Panel1.Controls.Add(this.btnDiagnose);
		this.Panel1.Controls.Add(this.lblServer);
		this.Panel1.Controls.Add(this.cmdConnect);
		this.Panel1.Controls.Add(this.lblHOStatus);
		this.Panel1.Controls.Add(this.txtServerName);
		this.Panel1.Controls.Add(this.LblDatabase);
		this.Panel1.Controls.Add(this.pbHO);
		this.Panel1.Controls.Add(this.txtDatabaseName);
		this.Panel1.Controls.Add(this.txtPublicationName);
		this.Panel1.Controls.Add(this.lblPublisherName);
		this.Panel1.Controls.Add(this.lblShopStatus);
		this.Panel1.Controls.Add(this.cmdStartReplication);
		this.Panel1.Controls.Add(this.lblPublicationName);
		this.Panel1.Controls.Add(this.pbShop);
		this.Panel1.Controls.Add(this.txtPublisher);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(166, 4);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(623, 423);
		panel2.Size = size;
		this.Panel1.TabIndex = 20;
		this.LnkUpdateExpiryDate.AutoSize = true;
		System.Windows.Forms.LinkLabel lnkUpdateExpiryDate = this.LnkUpdateExpiryDate;
		location = new System.Drawing.Point(456, 43);
		lnkUpdateExpiryDate.Location = location;
		this.LnkUpdateExpiryDate.Name = "LnkUpdateExpiryDate";
		System.Windows.Forms.LinkLabel lnkUpdateExpiryDate2 = this.LnkUpdateExpiryDate;
		size = new System.Drawing.Size(135, 13);
		lnkUpdateExpiryDate2.Size = size;
		this.LnkUpdateExpiryDate.TabIndex = 63;
		this.LnkUpdateExpiryDate.TabStop = true;
		this.LnkUpdateExpiryDate.Text = "Refresh Maintenance Date";
		this.lnkCancel.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.lnkCancel;
		location = new System.Drawing.Point(489, 214);
		linkLabel.Location = location;
		this.lnkCancel.Name = "lnkCancel";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lnkCancel;
		size = new System.Drawing.Size(40, 13);
		linkLabel2.Size = size;
		this.lnkCancel.TabIndex = 62;
		this.lnkCancel.TabStop = true;
		this.lnkCancel.Text = "Cancel";
		this.lnkCancel.Visible = false;
		this.lnkUpdateService.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel3 = this.lnkUpdateService;
		location = new System.Drawing.Point(386, 214);
		linkLabel3.Location = location;
		this.lnkUpdateService.Name = "lnkUpdateService";
		System.Windows.Forms.LinkLabel linkLabel4 = this.lnkUpdateService;
		size = new System.Drawing.Size(89, 13);
		linkLabel4.Size = size;
		this.lnkUpdateService.TabIndex = 61;
		this.lnkUpdateService.TabStop = true;
		this.lnkUpdateService.Text = "Edit Service Path";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(558, 163);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(52, 13);
		label14.Size = size;
		this.Label3.TabIndex = 60;
		this.Label3.Text = "e.g. 2500";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label2;
		location = new System.Drawing.Point(386, 164);
		label15.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label16 = this.Label2;
		size = new System.Drawing.Size(109, 13);
		label16.Size = size;
		this.Label2.TabIndex = 58;
		this.Label2.Text = "Download Batch Size";
		System.Windows.Forms.TextBox textBox9 = this.txtDownloadBatchSize;
		location = new System.Drawing.Point(501, 161);
		textBox9.Location = location;
		this.txtDownloadBatchSize.Name = "txtDownloadBatchSize";
		System.Windows.Forms.TextBox textBox10 = this.txtDownloadBatchSize;
		size = new System.Drawing.Size(55, 20);
		textBox10.Size = size;
		this.txtDownloadBatchSize.TabIndex = 59;
		this.txtDownloadBatchSize.TabStop = false;
		this.txtDownloadBatchSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button button9 = this.btnBrowse;
		location = new System.Drawing.Point(535, 188);
		button9.Location = location;
		this.btnBrowse.Name = "btnBrowse";
		System.Windows.Forms.Button button10 = this.btnBrowse;
		size = new System.Drawing.Size(75, 21);
		button10.Size = size;
		this.btnBrowse.TabIndex = 57;
		this.btnBrowse.Text = "Browse";
		this.btnBrowse.UseVisualStyleBackColor = true;
		this.lblServicepath.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblServicepath;
		location = new System.Drawing.Point(16, 188);
		label17.Location = location;
		this.lblServicepath.Name = "lblServicepath";
		System.Windows.Forms.Label label18 = this.lblServicepath;
		size = new System.Drawing.Size(68, 13);
		label18.Size = size;
		this.lblServicepath.TabIndex = 55;
		this.lblServicepath.Text = "Service Path";
		this.txtServicePath.Enabled = false;
		System.Windows.Forms.TextBox textBox11 = this.txtServicePath;
		location = new System.Drawing.Point(116, 188);
		textBox11.Location = location;
		this.txtServicePath.Name = "txtServicePath";
		System.Windows.Forms.TextBox textBox12 = this.txtServicePath;
		size = new System.Drawing.Size(413, 20);
		textBox12.Size = size;
		this.txtServicePath.TabIndex = 56;
		this.txtServicePath.TabStop = false;
		System.Windows.Forms.Button button11 = this.btnUpdate1;
		location = new System.Drawing.Point(305, 160);
		button11.Location = location;
		this.btnUpdate1.Name = "btnUpdate1";
		System.Windows.Forms.Button button12 = this.btnUpdate1;
		size = new System.Drawing.Size(75, 20);
		button12.Size = size;
		this.btnUpdate1.TabIndex = 54;
		this.btnUpdate1.Text = "Update";
		this.btnUpdate1.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label1;
		location = new System.Drawing.Point(15, 160);
		label19.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label20 = this.Label1;
		size = new System.Drawing.Size(95, 13);
		label20.Size = size;
		this.Label1.TabIndex = 52;
		this.Label1.Text = "Upload Batch Size";
		System.Windows.Forms.TextBox textBox13 = this.txtBatchSize;
		location = new System.Drawing.Point(115, 160);
		textBox13.Location = location;
		this.txtBatchSize.Name = "txtBatchSize";
		System.Windows.Forms.TextBox textBox14 = this.txtBatchSize;
		size = new System.Drawing.Size(184, 20);
		textBox14.Size = size;
		this.txtBatchSize.TabIndex = 53;
		this.txtBatchSize.TabStop = false;
		this.txtBatchSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(803, 439);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.PictureBox1);
		this.KeyPreview = true;
		this.Name = "frmSychDataWCF";
		this.Text = "Data Synchronization via Web Service";
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
	}

	private void cmdStartReplication_Click(object sender, EventArgs e)
	{
		try
		{
			Application.DoEvents();
			Application.DoEvents();
			pbShop.Value = 0;
			pbHO.Value = 0;
			pbShop.Maximum = 100;
			pbHO.Maximum = 100;
			lblShopStatus.Text = string.Empty;
			lblHOStatus.Text = string.Empty;
			blnUploadCompleted = false;
			blnDownloadCompleted = false;
			strDownloadErrorString = string.Empty;
			strUploadErrorString = string.Empty;
			Timer1.Enabled = true;
			Application.DoEvents();
			Application.DoEvents();
			cmdStartReplication.Enabled = false;
			btnExit.Enabled = false;
			txtPublicationName.Focus();
			string text = "";
			text = MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: true, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
			if (Operators.CompareString(text, "Ready", TextCompare: false) != 0)
			{
				cmdStartReplication.Enabled = true;
				MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
				throw new Exception("Data transfer already in process. Please try again later. Status: " + text);
			}
			object obj = "select count(*) from sys.dm_tran_locks tr inner join sys.objects ob on tr.resource_associated_entity_id = ob.object_id   where resource_database_id = db_id() and  resource_type='OBJECT' and ob.name = 'tblDatalogShopwisetemp'";
			short num = Conversions.ToShort(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null));
			if (num > 1)
			{
				cmdStartReplication.Enabled = true;
				MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
				throw new Exception("Table is already busy with some other process");
			}
			if (num == 1)
			{
				Thread.Sleep(10000);
			}
			num = Conversions.ToShort(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null));
			if (num >= 1)
			{
				cmdStartReplication.Enabled = true;
				MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
				throw new Exception("Table is already busy or transaction may be stuck with some other process ");
			}
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
			{
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gObjUserInfoShopInfoShopIDZero"));
			}
			bgwDownload.RunWorkerAsync();
			bgwUpload.RunWorkerAsync();
		}
		catch (SoapHeaderException ex5)
		{

			ProjectData.SetProjectError(ex5);
			SoapHeaderException ex6 = ex5;
			throw ex6;
		}
		catch (SoapException ex)
		{

			ProjectData.SetProjectError(ex);
			SoapException ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowInformationMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			btnExit.Enabled = true;
		}
	}

	public bool ExecuteData(bool executeProcessReceivedSP = true)
	{
		try
		{
			if (executeProcessReceivedSP)
			{
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.StoredProcedure, "sp_DSync_ProcessReceivedLog", null);
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				string strSql = "Select sale_id,shop_id from tblSalestemp where status = 'Processing'";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if ((dataTable != null && dataTable.Rows.Count > 0) ? true : false)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						SQLHelper.ExecuteNonQuery(commandParameters: new SqlParameter[2]
						{
							SQLHelper.CreateParameter("@shopId", SqlDbType.Int, RuntimeHelpers.GetObjectValue(row["shop_id"])),
							SQLHelper.CreateParameter("@saleId", SqlDbType.Int, RuntimeHelpers.GetObjectValue(row["sale_id"]))
						}, connectionString: SQLHelper.CON_STR, commandType: CommandType.StoredProcedure, commandText: "LogGeneratorForSales");
					}
				}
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

	public void PrepareData()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, "select Max(pk_id) from tbldatalogtemp", null));
			int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, "select Max(pk_id) from tbldatalogshopwisetemp", null));
			string text = " insert into tbldatalog (time_stamp,sql_type,table_name,sql_statement,shop_ids,user_id,satus,shop_id,temp_id, Source) select time_stamp,sql_type,table_name,sql_statement,shop_ids,user_id,satus,shop_id,pk_id, Source from tbldatalogtemp where pk_id <= " + Conversions.ToString(num) + " Order by pk_Id";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			text = "insert into tbldatalogshopwise (dataid,shopid,sentstatus,file_no) select dl.pk_id,td.shopid,td.sentstatus,td.file_no from tbldatalogshopwisetemp td inner join tbldatalog dl on td.dataid = dl.temp_id where td.pk_id <=" + Conversions.ToString(num2);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			text = "delete from tbldatalogtemp where pk_id <=" + Conversions.ToString(num);
			string commandText3 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
			text = "delete from tbldatalogshopwisetemp where pk_id <=" + Conversions.ToString(num2);
			string commandText4 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void bgwDownload_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			string strSql = "select isnull(max(Exec_Seq_No),0) from tblDataLogReceivedForExecution where Shop_ID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			long maxTransferedID = 0L;
			int num = 0;
			Service service = new Service();
			short num2 = 1;
			short result = 0;
			try
			{
				short.TryParse(txtDownloadBatchSize.Text.Trim(), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			bgwDownload.ReportProgress(10, "Fetcing total number of datalog...");
			string empty = string.Empty;
			DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				maxTransferedID = Conversions.ToLong(dataRow[0]);
			}
			empty = service.GetDataLogCount(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, maxTransferedID, result);
			string[] array = empty.Split('/');
			short num3 = 0;
			if (array.Length > 1)
			{
				num3 = Conversions.ToShort(array[0]);
				empty = Conversions.ToString((int)num3) + " ) " + array[1] + " / " + array[2];
			}
			else
			{
				num3 = Conversions.ToShort(empty);
			}
			if (num3 > 0)
			{
				do
				{
					bgwDownload.ReportProgress(10, "Fetching Max Received ID...");
					dataRow = new DAL.DALReports().ReturnDataRow(strSql);
					if (dataRow != null)
					{
						maxTransferedID = Conversions.ToLong(dataRow[0]);
					}
					bgwDownload.ReportProgress(10, "Downloading Datalog at Shop ( " + Conversions.ToString((int)num2) + " of " + empty + " ...");
					DataLog[] array2 = service.FetchDataLog(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, maxTransferedID, result);
					num = array2.Length;
					num2 = checked((short)(num2 + 1));
					bgwDownload.ReportProgress(10, "Saving Datalog at Shop...");
					if (array2.Length > 0)
					{
						InsertDataLog(array2);
					}
				}
				while (num2 <= num3);
			}
			bgwDownload.ReportProgress(10, "Executing at Shop...");
			ExecuteData();
			bgwDownload.ReportProgress(10, "C");
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public void InsertDataLog(DataLog[] dataloglist)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.CommandText = "insert into tblDataLogReceivedForExecution (Exec_Seq_No , time_stamp , sql_type  , table_name , sql_statement , shop_ids , user_id , Satus, shop_id ) Values (@Exec_Seq_No , @time_stamp , @sql_type  , @table_name , @sql_statement , @shop_ids , @user_id , @Satus, @shop_id)";
			sqlCommand.Parameters.Add("@Exec_Seq_No", SqlDbType.BigInt);
			sqlCommand.Parameters.Add("@time_stamp", SqlDbType.DateTime);
			sqlCommand.Parameters.Add("@sql_type", SqlDbType.NVarChar);
			sqlCommand.Parameters.Add("@table_name", SqlDbType.NVarChar);
			sqlCommand.Parameters.Add("@sql_statement", SqlDbType.NVarChar);
			sqlCommand.Parameters.Add("@shop_ids", SqlDbType.NVarChar);
			sqlCommand.Parameters.Add("@user_id", SqlDbType.Int);
			sqlCommand.Parameters.Add("@Satus", SqlDbType.Bit);
			sqlCommand.Parameters.Add("@shop_id", SqlDbType.Int);
			sqlCommand.Parameters["@shop_ids"].IsNullable = true;
			sqlCommand.Parameters["@user_id"].IsNullable = true;
			sqlCommand.Parameters["@Satus"].IsNullable = true;
			sqlCommand.Parameters["@shop_id"].IsNullable = true;
			foreach (DataLog dataLog in dataloglist)
			{
				sqlCommand.Parameters["@Exec_Seq_No"].Value = dataLog.ExecutionSequence;
				sqlCommand.Parameters["@time_stamp"].Value = dataLog.TimeStamp;
				sqlCommand.Parameters["@sql_type"].Value = dataLog.SqlType;
				sqlCommand.Parameters["@table_name"].Value = dataLog.TableName;
				sqlCommand.Parameters["@sql_statement"].Value = dataLog.SqlStatement;
				sqlCommand.Parameters["@shop_ids"].Value = dataLog.ShopIDs;
				sqlCommand.Parameters["@user_id"].Value = dataLog.UserID;
				sqlCommand.Parameters["@Satus"].Value = Convert.ToByte(dataLog.Status);
				sqlCommand.Parameters["@shop_id"].Value = dataLog.ShopID;
				sqlCommand.ExecuteNonQuery();
			}
			sqlTransaction.Commit();
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void bgwUpload_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			bgwUpload.ReportProgress(10, "Preparing Data for HO...");
			PrepareData();
			Service service = new Service();
			long num = 0L;
			bgwUpload.ReportProgress(10, "Fetcing Max trasferred id from HO...");
			num = service.GetMaxTransferedID(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			int num2 = 5000;
			List<DataLog> list;
			int num3;
			short num4;
			List<DataLog> list2 = default(List<DataLog>);
			checked
			{
				try
				{
					num2 = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Total Send Record Per Queue")));
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				bgwUpload.ReportProgress(10, "Making datalog objects for HO...");
				list = PrepareDataLog(num);
				object obj = 0;
				num3 = 1;
				num4 = 0;
				num4 = (short)Math.Round(Math.Ceiling((double)list.Count / (double)num2));
				int num5 = default(int);
				foreach (DataLog item in list)
				{
					if (list2 == null)
					{
						list2 = new List<DataLog>();
					}
					list2.Add(item);
					num5++;
					if (num5 >= num2)
					{
						list2.TrimExcess();
						bgwUpload.ReportProgress(10, "Uploading Data to HO ( " + Conversions.ToString(num3) + " of " + Conversions.ToString(unchecked((int)num4)) + " ) " + Conversions.ToString(num2) + " / " + Conversions.ToString(list.Count) + "...");
						service.TransferDataLog(list2.ToArray());
						num5 = 0;
						list2.Clear();
						num3++;
					}
				}
			}
			if ((list2 != null && list2.Count > 0) ? true : false)
			{
				list2.TrimExcess();
				bgwUpload.ReportProgress(10, "Uploading Data to HO ( " + Conversions.ToString(num3) + " of " + Conversions.ToString((int)num4) + " ) " + Conversions.ToString(num2) + " / " + Conversions.ToString(list.Count) + "...");
				service.TransferDataLog(list2.ToArray());
				list2.Clear();
			}
			bgwUpload.ReportProgress(10, "C");
		}
		catch (SoapException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SoapException ex4 = ex3;
			throw ex4;
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			throw ex8;
		}
	}

	private void bgwDownLoad_Progress(object sender, ProgressChangedEventArgs e)
	{
		checked
		{
			try
			{
				if (Operators.CompareString(e.UserState.ToString().ToUpper(), "C", TextCompare: false) == 0)
				{
					lblShopStatus.Text = "Data Synch has been completed successfully  at shop!";
					pbShop.Value = pbShop.Maximum;
					return;
				}
				if (pbShop.Value + e.ProgressPercentage >= pbShop.Maximum)
				{
					pbShop.Value = 100;
					pbShop.Value = 0;
				}
				lblShopStatus.Text = e.UserState.ToString();
				pbShop.Value += e.ProgressPercentage;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public List<DataLog> PrepareDataLog(long intMaxReceiveID)
	{
		try
		{
			string strSql = " select  pk_id, time_stamp, sql_type, table_name, dbo.RemoveInvalidXMLCharacters(sql_statement) as sql_statement, shop_ids, user_id, Satus from tbldatalog m  where m.pk_id > " + Conversions.ToString(intMaxReceiveID) + " order by m.pk_ID  ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			List<DataLog> list = new List<DataLog>();
			foreach (DataRow row in dataTable.Rows)
			{
				DataLog dataLog = new DataLog();
				dataLog.ExecutionSequence = Conversions.ToLong(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["pk_id"])), 0, RuntimeHelpers.GetObjectValue(row["pk_id"])));
				dataLog.TimeStamp = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["time_stamp"])), DateTime.Now, RuntimeHelpers.GetObjectValue(row["time_stamp"])));
				dataLog.SqlType = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["sql_type"])), string.Empty, RuntimeHelpers.GetObjectValue(row["sql_type"])));
				dataLog.TableName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["table_name"])), string.Empty, RuntimeHelpers.GetObjectValue(row["table_name"])));
				dataLog.SqlStatement = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["sql_statement"])), 0, RuntimeHelpers.GetObjectValue(row["sql_statement"])));
				dataLog.ShopIDs = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["shop_ids"])), "0", RuntimeHelpers.GetObjectValue(row["shop_ids"])));
				dataLog.UserID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["user_id"])), 0, RuntimeHelpers.GetObjectValue(row["user_id"])));
				dataLog.Status = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Satus"])), 0, RuntimeHelpers.GetObjectValue(row["Satus"])));
				dataLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				dataLog.TotalToReceive = Conversions.ToLong(dataTable.Rows[checked(dataTable.Rows.Count - 1)]["pk_id"]);
				list.Add(dataLog);
			}
			list.TrimExcess();
			return list;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmSychDataWCF_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (bgwDownload.IsBusy | bgwUpload.IsBusy)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("This screen can't be closed while data synch is in process. Please try again later");
				e.Cancel = true;
			}
			MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmSychDataWCF_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				btnExit.PerformClick();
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

	private void frmSychDataWCF_Load(object sender, EventArgs e)
	{
		try
		{
			if (ModUtlVariables.gblnIsTrainingMode)
			{
				cmdConnect.Enabled = false;
			}
			try
			{
				intDataLength = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Total Send Record Per Queue"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			txtServerName.Text = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
			txtDatabaseName.Text = ConfigurationManager.AppSettings["StrDBName"].ToString();
			txtPublisher.Text = GetPublisherName();
			txtPublicationName.Text = ModUtlVariables.gObjUserInfo.ShopInfo.ShopName;
			txtBatchSize.Text = Conversions.ToString(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Total Send Record Per Queue")));
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
				XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("applicationSettings");
				XmlNode xmlNode = elementsByTagName.Item(0);
				txtServicePath.Text = xmlNode.FirstChild.FirstChild.InnerText;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
		if (Operators.CompareString(txtServicePath.Text.Trim(), string.Empty, TextCompare: false) == 0)
		{
			lnkUpdateService.Visible = false;
		}
		else
		{
			lnkUpdateService.Visible = true;
		}
	}

	private void bgwUpload_ProgressChanged(object sender, ProgressChangedEventArgs e)
	{
		checked
		{
			try
			{
				if (Operators.CompareString(e.UserState.ToString().ToUpper(), "C", TextCompare: false) == 0)
				{
					lblHOStatus.Text = "Data has been successfully transferred to HO!";
					pbHO.Value = pbHO.Maximum;
					return;
				}
				if (pbHO.Value + e.ProgressPercentage >= pbHO.Maximum)
				{
					pbHO.Value = 100;
					pbHO.Value = 0;
				}
				lblHOStatus.Text = e.UserState.ToString();
				pbHO.Value += e.ProgressPercentage;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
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

	private void cmdConnect_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(cmdConnect.Text, "Connect", TextCompare: false) == 0)
			{
				cmdConnect.Enabled = false;
				try
				{
					Cursor = Cursors.WaitCursor;
					Service service = new Service();
					service.HelloWorld();
					string text = "";
					string text2 = "";
					try
					{
						text = service.getDBName();
						SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
						text2 = sqlConnectionStringBuilder.InitialCatalog;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						text2 = "ErrorOccouredAtShop";
						ProjectData.ClearProjectError();
					}
					if (Operators.CompareString(text.Trim().ToUpper(), text2.Trim().ToUpper(), TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMissMatchLicenseKey"));
						return;
					}
					try
					{
						string licenseKey = service.GetLicenseKey();
						string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey");
						if (Operators.CompareString(licenseKey.ToUpper(), systemConfigurationValue.ToUpper(), TextCompare: false) != 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMissMatchLicenseKey"));
							return;
						}
						if (Operators.CompareString(txtServicePath.Text, string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgServicePathRequired"));
							return;
						}
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						throw ex4;
					}
					cmdConnect.Text = "Disconnect";
					cmdStartReplication.Enabled = true;
					return;
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
					ProjectData.ClearProjectError();
					return;
				}
				finally
				{
					Cursor = Cursors.Default;
					cmdConnect.Enabled = true;
				}
			}
			if (Operators.CompareString(cmdConnect.Text, "Disconnect", TextCompare: false) == 0)
			{
				cmdConnect.Text = "Connect";
				cmdStartReplication.Enabled = false;
			}
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			Cursor = Cursors.Default;
			Interaction.MsgBox(ex8.Message, MsgBoxStyle.Critical, "Error");
			ProjectData.ClearProjectError();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void bgwDownload_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			blnDownloadCompleted = true;
			if (e.Error != null)
			{
				strDownloadErrorString = "Exception Type: " + e.Error.GetType().ToString() + " " + e.Error.Message;
			}
			else
			{
				strDownloadErrorString = string.Empty;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void bgwUpload_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			blnUploadCompleted = true;
			if (e.Error != null)
			{
				strUploadErrorString = "Exception Type: " + e.Error.GetType().ToString() + " " + e.Error.Message;
			}
			else
			{
				strUploadErrorString = string.Empty;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		try
		{
			if ((blnDownloadCompleted && blnUploadCompleted) ? true : false)
			{
				Timer1.Enabled = false;
				cmdStartReplication.Enabled = true;
				string empty = string.Empty;
				empty = ((Operators.CompareString(strDownloadErrorString, string.Empty, TextCompare: false) != 0) ? ("Execute at Shop: " + strDownloadErrorString) : "Execute at Shop: Successful!");
				empty += "\r\n";
				empty += "\r\n";
				empty = ((Operators.CompareString(strUploadErrorString, string.Empty, TextCompare: false) != 0) ? (empty + "Transferred to HO: " + strUploadErrorString) : (empty + "Transferred to HO: Successful!"));
				if ((strDownloadErrorString.Length > 0) | (strUploadErrorString.Length > 0))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(empty);
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(empty);
				}
				blnUploadCompleted = false;
				blnDownloadCompleted = false;
				strDownloadErrorString = string.Empty;
				strUploadErrorString = string.Empty;
				Timer1.Enabled = true;
				MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: false, "ShopManual", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnUpdate1_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(txtBatchSize.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
				txtBatchSize.Focus();
				return;
			}
			if (!Versioned.IsNumeric(txtBatchSize.Text.Trim()))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
				txtBatchSize.Focus();
				return;
			}
			string commandText = "UPDATE tblRCMSConfiguration SET config_value = N'" + txtBatchSize.Text + "' WHERE config_name = 'Total Send Record Per Queue'";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
			ModUtlGlobalFunctions.AddSystemConfigurationListToHashTable();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public frmSychDataWCF()
	{
		base.FormClosing += frmSychDataWCF_FormClosing;
		base.KeyDown += frmSychDataWCF_KeyDown;
		base.Load += frmSychDataWCF_Load;
		__ENCAddToList(this);
		intDataLength = 5000;
		blnDownloadCompleted = false;
		blnUploadCompleted = false;
		strDownloadErrorString = string.Empty;
		strUploadErrorString = string.Empty;
		lngPrevReceived = 0L;
		lngPrevSent = 0L;
		InitializeComponent();
	}

	private void btnBrowse_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start(txtServicePath.Text.Trim());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	/// <summary>
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks>added by Hafiz Ahsan against 6400</remarks>
	private void lnkUpdateService_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			if (Operators.CompareString(lnkUpdateService.Text, "Edit Service Path", TextCompare: false) == 0)
			{
				txtServicePath.Enabled = true;
				lnkUpdateService.Text = "Update";
				lnkCancel.Visible = true;
			}
			else if (Operators.CompareString(txtServicePath.Text.Trim(), "", TextCompare: false) != 0)
			{
				UpdateServicPath();
				txtServicePath.Enabled = false;
				lnkCancel.Visible = false;
				lnkUpdateService.Text = "Edit Service Path";
				MySettingsProperty.Settings.Reset();
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				txtServicePath.Focus();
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

	private void lnkCancel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			txtServicePath.Enabled = false;
			lnkCancel.Visible = false;
			lnkUpdateService.Text = "Edit Service Path";
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("applicationSettings");
			XmlNode xmlNode = elementsByTagName.Item(0);
			if (xmlNode != null)
			{
				txtServicePath.Text = xmlNode.FirstChild.FirstChild.InnerText;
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

	/// <summary>
	///  To Update Service path of data sync
	///  </summary>
	/// <returns></returns>
	/// <remarks>added by Hafiz Ahsan against 6400</remarks>
	private bool UpdateServicPath()
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + "Candela.exe.config"))
			{
				xmlDocument.Load(AppDomain.CurrentDomain.BaseDirectory + "Candela.exe.config");
				XmlNode documentElement = xmlDocument.DocumentElement;
				if (documentElement.SelectSingleNode("applicationSettings/Candela.My.MySettings/setting/value") != null)
				{
					documentElement.SelectSingleNode("applicationSettings/Candela.My.MySettings/setting/value").InnerText = txtServicePath.Text;
				}
				if (documentElement.SelectSingleNode("applicationSettings/DAL.My.MySettings/setting/value") != null)
				{
					documentElement.SelectSingleNode("applicationSettings/DAL.My.MySettings/setting/value").InnerText = txtServicePath.Text;
				}
				xmlDocument.Save(AppDomain.CurrentDomain.BaseDirectory + "Candela.exe.config");
				return true;
			}
			throw new Exception("Configuration file does not exists.");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Service service = new Service();
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar();
			string maintenanceDate = service.GetMaintenanceDate();
			string commandText = " Update tblrcmsconfiguration set config_value= '" + maintenanceDate + "' where config_name='CandelaLED' ";
			SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			string text = global::Utility.Utility.SymmetricEncryption.Decrypt(maintenanceDate, "f");
			string subscriptionDate = service.GetSubscriptionDate();
			commandText = " Update tblrcmsconfiguration set config_value= '" + subscriptionDate + "' where config_name='Subscription_Expire_Date' ";
			SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			string text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(subscriptionDate, "f");
			ModUtlGlobalFunctions.EndProgressBar();
			if (Operators.CompareString(text2.Trim(), string.Empty, TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Candela license expiry date has been updated to '" + text2.Split('|')[0] + "'");
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Candela license expiry date has been updated to '" + text + "'");
			}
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
}
