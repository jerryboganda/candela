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
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Services.Protocols;
using System.Windows.Forms;
using Candela.HOWebService;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmLogin : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("StatusStrip1")]
	private StatusStrip _StatusStrip1;

	[AccessedThroughProperty("prgBar1")]
	private ToolStripProgressBar _prgBar1;

	[AccessedThroughProperty("lblStatusBarComment")]
	private ToolStripStatusLabel _lblStatusBarComment;

	[AccessedThroughProperty("txtLoginPassword")]
	private TextBox _txtLoginPassword;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("txtLoginID")]
	private TextBox _txtLoginID;

	[AccessedThroughProperty("lblLoginID")]
	private Label _lblLoginID;

	[AccessedThroughProperty("btnLogin")]
	private Label _btnLogin;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnEnd")]
	private Label _btnEnd;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("lblVersion")]
	private Label _lblVersion;

	[AccessedThroughProperty("lblSwapCard")]
	private Label _lblSwapCard;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtResturantPass")]
	private TextBox _txtResturantPass;

	[AccessedThroughProperty("UictrlNumPad1")]
	private UictrlNumPad _UictrlNumPad1;

	[AccessedThroughProperty("lstwaiter")]
	private ListBox _lstwaiter;

	[AccessedThroughProperty("btnQuickLogin")]
	private Label _btnQuickLogin;

	[AccessedThroughProperty("tmrAutoDataSynchAtShopWS")]
	private System.Windows.Forms.Timer _tmrAutoDataSynchAtShopWS;

	[AccessedThroughProperty("bgAutoDownloadAtShopWS")]
	private BackgroundWorker _bgAutoDownloadAtShopWS;

	[AccessedThroughProperty("bgAutoUploadFromShopWS")]
	private BackgroundWorker _bgAutoUploadFromShopWS;

	[AccessedThroughProperty("bgAutoDataDeleteAtShopWS")]
	private BackgroundWorker _bgAutoDataDeleteAtShopWS;

	public static string poslogInId = string.Empty;

	public static string posLogPwd = string.Empty;

	public static bool isLoginSuccess = false;

	public bool isPosEnabled;

	public bool isConnectionSwapped;

	public int PendingSalesCount;

	internal virtual StatusStrip StatusStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _StatusStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_StatusStrip1 = value;
		}
	}

	internal virtual ToolStripProgressBar prgBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _prgBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_prgBar1 = value;
		}
	}

	internal virtual ToolStripStatusLabel lblStatusBarComment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatusBarComment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatusBarComment = value;
		}
	}

	internal virtual TextBox txtLoginPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLoginPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLoginPassword = value;
		}
	}

	internal virtual Label lblPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPassword = value;
		}
	}

	internal virtual TextBox txtLoginID
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLoginID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLoginID = value;
		}
	}

	internal virtual Label lblLoginID
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLoginID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = lblLoginID_PreviewKeyDown;
			if (_lblLoginID != null)
			{
				_lblLoginID.PreviewKeyDown -= value2;
			}
			_lblLoginID = value;
			if (_lblLoginID != null)
			{
				_lblLoginID.PreviewKeyDown += value2;
			}
		}
	}

	internal virtual Label btnLogin
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLogin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Label1_Click;
			if (_btnLogin != null)
			{
				_btnLogin.Click -= value2;
			}
			_btnLogin = value;
			if (_btnLogin != null)
			{
				_btnLogin.Click += value2;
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

	internal virtual Label btnEnd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Label1_Click;
			if (_btnEnd != null)
			{
				_btnEnd.Click -= value2;
			}
			_btnEnd = value;
			if (_btnEnd != null)
			{
				_btnEnd.Click += value2;
			}
		}
	}

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
		}
	}

	internal virtual Label lblVersion
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblVersion = value;
		}
	}

	internal virtual Label lblSwapCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSwapCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSwapCard = value;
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

	internal virtual TextBox txtResturantPass
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtResturantPass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtResturantPass_GotFocus;
			if (_txtResturantPass != null)
			{
				_txtResturantPass.GotFocus -= value2;
			}
			_txtResturantPass = value;
			if (_txtResturantPass != null)
			{
				_txtResturantPass.GotFocus += value2;
			}
		}
	}

	internal virtual UictrlNumPad UictrlNumPad1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UictrlNumPad1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UictrlNumPad.OnLoginClick obj = UictrlNumPad1_OnLoginButtonClick;
			if (_UictrlNumPad1 != null)
			{
				_UictrlNumPad1.OnLoginButtonClick -= obj;
			}
			_UictrlNumPad1 = value;
			if (_UictrlNumPad1 != null)
			{
				_UictrlNumPad1.OnLoginButtonClick += obj;
			}
		}
	}

	internal virtual ListBox lstwaiter
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstwaiter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstwaiter = value;
		}
	}

	internal virtual Label btnQuickLogin
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnQuickLogin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnQuickLogin_Click;
			if (_btnQuickLogin != null)
			{
				_btnQuickLogin.Click -= value2;
			}
			_btnQuickLogin = value;
			if (_btnQuickLogin != null)
			{
				_btnQuickLogin.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer tmrAutoDataSynchAtShopWS
	{
		[DebuggerNonUserCode]
		get
		{
			return _tmrAutoDataSynchAtShopWS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tmrAutoDataSynchAtShopWS_Tick;
			if (_tmrAutoDataSynchAtShopWS != null)
			{
				_tmrAutoDataSynchAtShopWS.Tick -= value2;
			}
			_tmrAutoDataSynchAtShopWS = value;
			if (_tmrAutoDataSynchAtShopWS != null)
			{
				_tmrAutoDataSynchAtShopWS.Tick += value2;
			}
		}
	}

	internal virtual BackgroundWorker bgAutoDownloadAtShopWS
	{
		[DebuggerNonUserCode]
		get
		{
			return _bgAutoDownloadAtShopWS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DoWorkEventHandler value2 = bgAutoDownloadAtShopWS_DoWork;
			RunWorkerCompletedEventHandler value3 = bgAutoDownloadAtShopWS_RunWorkerCompleted;
			ProgressChangedEventHandler value4 = bgAutoDownloadAtShopWS_ProgressChanged;
			if (_bgAutoDownloadAtShopWS != null)
			{
				_bgAutoDownloadAtShopWS.DoWork -= value2;
				_bgAutoDownloadAtShopWS.RunWorkerCompleted -= value3;
				_bgAutoDownloadAtShopWS.ProgressChanged -= value4;
			}
			_bgAutoDownloadAtShopWS = value;
			if (_bgAutoDownloadAtShopWS != null)
			{
				_bgAutoDownloadAtShopWS.DoWork += value2;
				_bgAutoDownloadAtShopWS.RunWorkerCompleted += value3;
				_bgAutoDownloadAtShopWS.ProgressChanged += value4;
			}
		}
	}

	internal virtual BackgroundWorker bgAutoUploadFromShopWS
	{
		[DebuggerNonUserCode]
		get
		{
			return _bgAutoUploadFromShopWS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RunWorkerCompletedEventHandler value2 = bgAutoUploadFromShopWS_RunWorkerCompleted;
			ProgressChangedEventHandler value3 = bgAutoUploadFromShopWS_ProgressChanged;
			DoWorkEventHandler value4 = bgAutoUploadFromShopWS_DoWork;
			if (_bgAutoUploadFromShopWS != null)
			{
				_bgAutoUploadFromShopWS.RunWorkerCompleted -= value2;
				_bgAutoUploadFromShopWS.ProgressChanged -= value3;
				_bgAutoUploadFromShopWS.DoWork -= value4;
			}
			_bgAutoUploadFromShopWS = value;
			if (_bgAutoUploadFromShopWS != null)
			{
				_bgAutoUploadFromShopWS.RunWorkerCompleted += value2;
				_bgAutoUploadFromShopWS.ProgressChanged += value3;
				_bgAutoUploadFromShopWS.DoWork += value4;
			}
		}
	}

	internal virtual BackgroundWorker bgAutoDataDeleteAtShopWS
	{
		[DebuggerNonUserCode]
		get
		{
			return _bgAutoDataDeleteAtShopWS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RunWorkerCompletedEventHandler value2 = bgAutoDataDeleteAtShopWS_RunWorkerCompleted;
			ProgressChangedEventHandler value3 = bgAutoDataDeleteAtShopWS_ProgressChanged;
			DoWorkEventHandler value4 = BGWAutoDataDeleteAtShopWS_DoWork;
			if (_bgAutoDataDeleteAtShopWS != null)
			{
				_bgAutoDataDeleteAtShopWS.RunWorkerCompleted -= value2;
				_bgAutoDataDeleteAtShopWS.ProgressChanged -= value3;
				_bgAutoDataDeleteAtShopWS.DoWork -= value4;
			}
			_bgAutoDataDeleteAtShopWS = value;
			if (_bgAutoDataDeleteAtShopWS != null)
			{
				_bgAutoDataDeleteAtShopWS.RunWorkerCompleted += value2;
				_bgAutoDataDeleteAtShopWS.ProgressChanged += value3;
				_bgAutoDataDeleteAtShopWS.DoWork += value4;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmLogin));
		this.StatusStrip1 = new System.Windows.Forms.StatusStrip();
		this.prgBar1 = new System.Windows.Forms.ToolStripProgressBar();
		this.lblStatusBarComment = new System.Windows.Forms.ToolStripStatusLabel();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnQuickLogin = new System.Windows.Forms.Label();
		this.lstwaiter = new System.Windows.Forms.ListBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtResturantPass = new System.Windows.Forms.TextBox();
		this.UictrlNumPad1 = new Candela.UictrlNumPad();
		this.lblSwapCard = new System.Windows.Forms.Label();
		this.lblVersion = new System.Windows.Forms.Label();
		this.btnEnd = new System.Windows.Forms.Label();
		this.btnLogin = new System.Windows.Forms.Label();
		this.txtLoginID = new System.Windows.Forms.TextBox();
		this.lblLoginID = new System.Windows.Forms.Label();
		this.lblPassword = new System.Windows.Forms.Label();
		this.txtLoginPassword = new System.Windows.Forms.TextBox();
		this.tmrAutoDataSynchAtShopWS = new System.Windows.Forms.Timer(this.components);
		this.bgAutoDownloadAtShopWS = new System.ComponentModel.BackgroundWorker();
		this.bgAutoUploadFromShopWS = new System.ComponentModel.BackgroundWorker();
		this.bgAutoDataDeleteAtShopWS = new System.ComponentModel.BackgroundWorker();
		this.StatusStrip1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.StatusStrip1.BackColor = System.Drawing.Color.Transparent;
		this.StatusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.prgBar1, this.lblStatusBarComment });
		System.Windows.Forms.StatusStrip statusStrip = this.StatusStrip1;
		System.Drawing.Point location = new System.Drawing.Point(0, 267);
		statusStrip.Location = location;
		this.StatusStrip1.Name = "StatusStrip1";
		System.Windows.Forms.StatusStrip statusStrip2 = this.StatusStrip1;
		System.Drawing.Size size = new System.Drawing.Size(387, 22);
		statusStrip2.Size = size;
		this.StatusStrip1.TabIndex = 0;
		this.StatusStrip1.Text = "StatusStrip1";
		this.StatusStrip1.Visible = false;
		this.prgBar1.Name = "prgBar1";
		System.Windows.Forms.ToolStripProgressBar toolStripProgressBar = this.prgBar1;
		size = new System.Drawing.Size(100, 16);
		toolStripProgressBar.Size = size;
		this.lblStatusBarComment.Name = "lblStatusBarComment";
		System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel = this.lblStatusBarComment;
		size = new System.Drawing.Size(0, 17);
		toolStripStatusLabel.Size = size;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "OK.ico");
		this.ImageList1.Images.SetKeyName(1, "Cancel.ico");
		this.ImageList1.Images.SetKeyName(2, "Button_Cancel.png");
		this.ImageList1.Images.SetKeyName(3, "Button_OK.png");
		this.ImageList1.Images.SetKeyName(4, "login-bg-trainingmode.png");
		this.Panel1.BackgroundImage = Candela.My.Resources.Resources.login_bg_New;
		this.Panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this.Panel1.Controls.Add(this.btnQuickLogin);
		this.Panel1.Controls.Add(this.lstwaiter);
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this.txtResturantPass);
		this.Panel1.Controls.Add(this.UictrlNumPad1);
		this.Panel1.Controls.Add(this.lblSwapCard);
		this.Panel1.Controls.Add(this.lblVersion);
		this.Panel1.Controls.Add(this.btnEnd);
		this.Panel1.Controls.Add(this.btnLogin);
		this.Panel1.Controls.Add(this.txtLoginID);
		this.Panel1.Controls.Add(this.lblLoginID);
		this.Panel1.Controls.Add(this.lblPassword);
		this.Panel1.Controls.Add(this.txtLoginPassword);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 0);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(387, 289);
		panel2.Size = size;
		this.Panel1.TabIndex = 11;
		this.btnQuickLogin.BackColor = System.Drawing.Color.Transparent;
		this.btnQuickLogin.ImageIndex = 0;
		this.btnQuickLogin.ImageList = this.ImageList1;
		System.Windows.Forms.Label label = this.btnQuickLogin;
		location = new System.Drawing.Point(21, 207);
		label.Location = location;
		this.btnQuickLogin.Name = "btnQuickLogin";
		System.Windows.Forms.Label label2 = this.btnQuickLogin;
		size = new System.Drawing.Size(44, 53);
		label2.Size = size;
		this.btnQuickLogin.TabIndex = 13;
		this.lstwaiter.BackColor = System.Drawing.SystemColors.Window;
		this.lstwaiter.Font = new System.Drawing.Font("Arial", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lstwaiter.FormattingEnabled = true;
		this.lstwaiter.ItemHeight = 22;
		System.Windows.Forms.ListBox listBox = this.lstwaiter;
		location = new System.Drawing.Point(272, 0);
		listBox.Location = location;
		this.lstwaiter.Name = "lstwaiter";
		System.Windows.Forms.ListBox listBox2 = this.lstwaiter;
		size = new System.Drawing.Size(190, 202);
		listBox2.Size = size;
		this.lstwaiter.TabIndex = 12;
		this.lstwaiter.Visible = false;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(20, 431);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(83, 18);
		label4.Size = size;
		this.Label1.TabIndex = 11;
		this.Label1.Text = "Password";
		this.Label1.Visible = false;
		System.Windows.Forms.TextBox textBox = this.txtResturantPass;
		location = new System.Drawing.Point(100, 433);
		textBox.Location = location;
		this.txtResturantPass.Name = "txtResturantPass";
		this.txtResturantPass.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox2 = this.txtResturantPass;
		size = new System.Drawing.Size(89, 20);
		textBox2.Size = size;
		this.txtResturantPass.TabIndex = 0;
		this.txtResturantPass.Visible = false;
		this.UictrlNumPad1.BackColor = System.Drawing.Color.Transparent;
		this.UictrlNumPad1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.UictrlNumPad1.EnteredValue = "";
		Candela.UictrlNumPad uictrlNumPad = this.UictrlNumPad1;
		location = new System.Drawing.Point(183, 273);
		uictrlNumPad.Location = location;
		this.UictrlNumPad1.Name = "UictrlNumPad1";
		Candela.UictrlNumPad uictrlNumPad2 = this.UictrlNumPad1;
		size = new System.Drawing.Size(244, 214);
		uictrlNumPad2.Size = size;
		this.UictrlNumPad1.TabIndex = 9;
		this.UictrlNumPad1.TextValue = this.txtResturantPass;
		this.UictrlNumPad1.Visible = false;
		this.lblSwapCard.BackColor = System.Drawing.Color.Transparent;
		this.lblSwapCard.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSwapCard.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label5 = this.lblSwapCard;
		location = new System.Drawing.Point(112, 182);
		label5.Location = location;
		this.lblSwapCard.Name = "lblSwapCard";
		System.Windows.Forms.Label label6 = this.lblSwapCard;
		size = new System.Drawing.Size(196, 20);
		label6.Size = size;
		this.lblSwapCard.TabIndex = 8;
		this.lblSwapCard.Text = "Scan/Swipe your Secuirty Card";
		this.lblSwapCard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblVersion.BackColor = System.Drawing.Color.Transparent;
		this.lblVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVersion.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label7 = this.lblVersion;
		location = new System.Drawing.Point(21, 19);
		label7.Location = location;
		this.lblVersion.Name = "lblVersion";
		System.Windows.Forms.Label label8 = this.lblVersion;
		size = new System.Drawing.Size(354, 24);
		label8.Size = size;
		this.lblVersion.TabIndex = 6;
		this.lblVersion.Text = "User ID";
		this.btnEnd.BackColor = System.Drawing.Color.Transparent;
		this.btnEnd.ImageIndex = 1;
		this.btnEnd.ImageList = this.ImageList1;
		System.Windows.Forms.Label label9 = this.btnEnd;
		location = new System.Drawing.Point(331, 43);
		label9.Location = location;
		this.btnEnd.Name = "btnEnd";
		System.Windows.Forms.Label label10 = this.btnEnd;
		size = new System.Drawing.Size(44, 49);
		label10.Size = size;
		this.btnEnd.TabIndex = 4;
		this.btnLogin.BackColor = System.Drawing.Color.Transparent;
		this.btnLogin.ImageIndex = 0;
		this.btnLogin.ImageList = this.ImageList1;
		System.Windows.Forms.Label label11 = this.btnLogin;
		location = new System.Drawing.Point(331, 212);
		label11.Location = location;
		this.btnLogin.Name = "btnLogin";
		System.Windows.Forms.Label label12 = this.btnLogin;
		size = new System.Drawing.Size(44, 48);
		label12.Size = size;
		this.btnLogin.TabIndex = 3;
		this.txtLoginID.BackColor = System.Drawing.Color.FromArgb(191, 207, 215);
		this.txtLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtLoginID;
		location = new System.Drawing.Point(160, 152);
		textBox3.Location = location;
		this.txtLoginID.Name = "txtLoginID";
		System.Windows.Forms.TextBox textBox4 = this.txtLoginID;
		size = new System.Drawing.Size(106, 22);
		textBox4.Size = size;
		this.txtLoginID.TabIndex = 1;
		this.lblLoginID.BackColor = System.Drawing.Color.Transparent;
		this.lblLoginID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLoginID.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label13 = this.lblLoginID;
		location = new System.Drawing.Point(91, 157);
		label13.Location = location;
		this.lblLoginID.Name = "lblLoginID";
		System.Windows.Forms.Label label14 = this.lblLoginID;
		size = new System.Drawing.Size(63, 15);
		label14.Size = size;
		this.lblLoginID.TabIndex = 0;
		this.lblLoginID.Text = "User ID";
		this.lblPassword.BackColor = System.Drawing.Color.Transparent;
		this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPassword.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label15 = this.lblPassword;
		location = new System.Drawing.Point(91, 185);
		label15.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label16 = this.lblPassword;
		size = new System.Drawing.Size(66, 15);
		label16.Size = size;
		this.lblPassword.TabIndex = 2;
		this.lblPassword.Text = "Password";
		this.txtLoginPassword.BackColor = System.Drawing.Color.FromArgb(191, 207, 215);
		this.txtLoginPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtLoginPassword;
		location = new System.Drawing.Point(160, 180);
		textBox5.Location = location;
		this.txtLoginPassword.Name = "txtLoginPassword";
		this.txtLoginPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox6 = this.txtLoginPassword;
		size = new System.Drawing.Size(106, 22);
		textBox6.Size = size;
		this.txtLoginPassword.TabIndex = 2;
		this.bgAutoDownloadAtShopWS.WorkerReportsProgress = true;
		this.bgAutoDownloadAtShopWS.WorkerSupportsCancellation = true;
		this.bgAutoUploadFromShopWS.WorkerReportsProgress = true;
		this.bgAutoUploadFromShopWS.WorkerSupportsCancellation = true;
		this.bgAutoDataDeleteAtShopWS.WorkerReportsProgress = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		size = new System.Drawing.Size(387, 289);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.StatusStrip1);
		this.DoubleBuffered = true;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.Name = "frmLogin";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Login Form";
		this.StatusStrip1.ResumeLayout(false);
		this.StatusStrip1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	public frmLogin()
	{
		base.Activated += frmLogin_Activated;
		base.KeyDown += frmLogin_KeyDown;
		base.Paint += frmLogin_Paint;
		base.MouseDown += frmLogin_MouseDown;
		base.Load += frmLogin_Load;
		__ENCAddToList(this);
		isPosEnabled = false;
		isConnectionSwapped = false;
		PendingSalesCount = 0;
		try
		{
			InitializeComponent();
			isPosEnabled = isPOSEnabledLogin();
			string cON_STR = SQLHelper.CON_STR;
			if (!cON_STR.Contains("Data Source"))
			{
				cON_STR = global::Utility.Utility.SymmetricEncryption.Decrypt(cON_STR, "f");
				SQLHelper.CON_STR = cON_STR;
			}
			ModUtlGlobalFunctions.AddSystemConfigurationListToHashTable();
			ModUtlGlobalFunctions.AddMushroomCommonListToHashTable();
			double num = Conversions.ToDouble(Strings.Trim(Application.ProductVersion).Replace(".", ""));
			double num2 = Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Schema_Version"));
			double[] versionsDelta = default(double[]);
			try
			{
				versionsDelta = ModVersionScripts.GetVersionsDelta(num2, num);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.InnerException.ToString(), "System.Exception: Version Not Compatible", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					Close();
					ProjectData.EndApp();
				}
				ProjectData.ClearProjectError();
			}
			try
			{
				if (Information.UBound(versionsDelta) > 0)
				{
					Application.DoEvents();
					string text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
					try
					{
						if (num2 < 6123.0)
						{
							throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgSchemaVerMsg"), new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgSchemaVerTitle")));
						}
						if (num2 < num)
						{
							ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmReleaseUpdate, MyProject.Forms.frmReleaseUpdate.ToString());
							MyProject.Forms.frmReleaseUpdate.ShowDialog();
						}
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.ToString(), "No Maintanance Agreement", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Release Can't be updated,Contact Lumensoft for Services Agreement");
						}
						else
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
						}
						ProjectData.ClearProjectError();
					}
					ModUtlGlobalFunctions.EndProgressBar();
					Application.DoEvents();
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
				Application.DoEvents();
			}
			if (new OfflinePOSConfigDAL().DefaultConnectionMode(Environment.MachineName.ToString().ToUpper()))
			{
				PendingSalesCount = Conversions.ToInteger(MyProject.Forms.frmConfigurationTransferUtility.PendingSales());
				if (PendingSalesCount > 0)
				{
					ModUtlVariables.gblnPendingSalesExist = true;
				}
				ModUtlVariables.strOfflineTillServerName = ConfigurationSettings.AppSettings["StrDBServerName"];
				ModUtlVariables.strOfflineTillDatabase = ConfigurationSettings.AppSettings["StrDBName"];
				string shopServerInfo = new OfflinePOSConfigDAL().GetShopServerInfo();
				string[] array = default(string[]);
				if (shopServerInfo != null)
				{
					array = shopServerInfo.Split(';');
				}
				if ((array != null && array.Length == 2) ? true : false)
				{
					SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR)
					{
						DataSource = array[0],
						InitialCatalog = array[1]
					};
					SQLHelper.CON_STR = sqlConnectionStringBuilder.ConnectionString;
					ConfigurationSettings.AppSettings["StrDBServerName"] = sqlConnectionStringBuilder.DataSource.ToString();
					ConfigurationSettings.AppSettings["StrDBName"] = sqlConnectionStringBuilder.InitialCatalog.ToString();
					isConnectionSwapped = true;
					ModUtlVariables.IsFirstTimeTransfer = true;
				}
			}
			SqlConnectionStringBuilder sqlConnectionStringBuilder2 = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
			string text2;
			checked
			{
				try
				{
					sqlConnectionStringBuilder2.ConnectTimeout = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("offlineConnectionTimeOut", SQLHelper.CON_STR).ToString()));
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					sqlConnectionStringBuilder2.ConnectTimeout = 10;
					ProjectData.ClearProjectError();
				}
				SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder2.ConnectionString);
				try
				{
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ModUtlGlobalFunctions.ShowProgressBar("Establishing Connection....");
					Cursor = Cursors.WaitCursor;
					sqlConnection.Open();
					ModUtlGlobalFunctions.EndProgressBar();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Cursor = Cursors.Default;
				}
				catch (SqlException ex9)
				{
					ProjectData.SetProjectError(ex9);
					SqlException ex10 = ex9;
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ModUtlGlobalFunctions.EndProgressBar();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Cursor = Cursors.Default;
					if (ex10.ErrorCode == Convert.ToInt32(-2146232060))
					{
						if (!isConnectionSwapped)
						{
							MessageBox.Show("An error has occurred while establishing connection \r\n with the server", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
							ProjectData.EndApp();
						}
						else if (Interaction.MsgBox("Shop server is down do you want to work in emergency mode on offline till?", MsgBoxStyle.YesNo | MsgBoxStyle.Question, "Candela") == MsgBoxResult.Yes)
						{
							isConnectionSwapped = false;
							cON_STR = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
							if (!cON_STR.Contains("Data Source"))
							{
								cON_STR = global::Utility.Utility.SymmetricEncryption.Decrypt(cON_STR, "f");
								SQLHelper.CON_STR = cON_STR;
							}
							else
							{
								SQLHelper.CON_STR = cON_STR;
							}
							SqlConnectionStringBuilder sqlConnectionStringBuilder3 = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
							ConfigurationSettings.AppSettings["StrDBServerName"] = sqlConnectionStringBuilder3.DataSource.ToString();
							ConfigurationSettings.AppSettings["StrDBName"] = sqlConnectionStringBuilder3.InitialCatalog.ToString();
							try
							{
								sqlConnection.ConnectionString = SQLHelper.CON_STR;
								sqlConnection.Open();
							}
							catch (SqlException ex11)
							{
								ProjectData.SetProjectError(ex11);
								SqlException ex12 = ex11;
								if (ex12.ErrorCode == Convert.ToInt32(-2146232060))
								{
									MessageBox.Show("An error has occurred while establishing connection \r\n with the server", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
								}
								ProjectData.EndApp();
								ProjectData.ClearProjectError();
							}
						}
						else
						{
							ProjectData.EndApp();
						}
					}
					else
					{
						ProjectData.EndApp();
					}
					ProjectData.ClearProjectError();
				}
				finally
				{
					sqlConnection = null;
				}
				ModUtlGlobalFunctions.AddSystemConfigurationListToHashTable();
				text2 = "General";
				try
				{
					text2 = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToString().ToUpper(), "", TextCompare: false) == 0, "GENERAL", global::Utility.Utility.GetSystemConfigurationValue("BussinessType")));
				}
				catch (Exception ex13)
				{
					ProjectData.SetProjectError(ex13);
					Exception ex14 = ex13;
					text2 = "General";
					ProjectData.ClearProjectError();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.ToUpper(), "GARMENTS", TextCompare: false) == 0)
				{
					Panel1.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\login-candela-Apparel.jpg");
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.ToUpper(), "FOOTWEAR", TextCompare: false) == 0)
				{
					Panel1.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\login-candela-footwear.jpg");
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.ToUpper(), "GROCERY", TextCompare: false) == 0)
				{
					Panel1.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\login-candela-grocery.jpg");
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.ToUpper(), "GENERAL", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.ToUpper(), "RESTAURANT", TextCompare: false) != 0 && !isPosEnabled) ? true : false)
				{
					Panel1.BorderStyle = BorderStyle.FixedSingle;
					Label label = lblLoginID;
					Point location = new Point(15, 165);
					label.Location = location;
					lblLoginID.ForeColor = Color.Black;
					TextBox textBox = txtLoginID;
					location = new Point(85, 162);
					textBox.Location = location;
					txtLoginID.Width = 100;
					txtLoginID.Height = 27;
					Label label2 = lblPassword;
					location = new Point(15, 197);
					label2.Location = location;
					lblPassword.ForeColor = Color.Black;
					lblPassword.Width = 60;
					TextBox textBox2 = txtLoginPassword;
					location = new Point(85, 192);
					textBox2.Location = location;
					txtLoginPassword.Width = 100;
					txtLoginPassword.Height = 27;
					Label label3 = btnLogin;
					location = new Point(90, 225);
					label3.Location = location;
					Label label4 = btnEnd;
					location = new Point(133, 225);
					label4.Location = location;
					lblVersion.ForeColor = Color.Brown;
					lblSwapCard.ForeColor = Color.Black;
					Label label5 = lblSwapCard;
					location = new Point(60, 200);
					label5.Location = location;
					btnQuickLogin.Image = Image.FromFile(Application.StartupPath + "\\Images\\Quick_Login.PNG");
					Label label6 = btnQuickLogin;
					location = new Point(15, 225);
					label6.Location = location;
					btnLogin.ImageKey = "Button_OK.PNG";
					btnEnd.ImageKey = "Button_Cancel.PNG";
					Label label7 = lblSwapCard;
					location = new Point(35, 185);
					label7.Location = location;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "RESTAURANT", TextCompare: false) == 0 && !isPosEnabled) ? true : false)
				{
					Panel1.Width = 492;
					Panel1.Height = 495;
					Width = 492;
					Height = 495;
					Label label8 = btnLogin;
					Point location = new Point(310, 415);
					label8.Location = location;
					Label label9 = btnEnd;
					location = new Point(360, 415);
					label9.Location = location;
					Panel1.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\candela-rest-login-bg1.jpg");
					btnLogin.Image = Image.FromFile(Application.StartupPath + "\\Images\\OK.PNG");
					btnEnd.Image = Image.FromFile(Application.StartupPath + "\\Images\\Cancel.PNG");
					ListBox listBox = lstwaiter;
					location = new Point(10, 185);
					listBox.Location = location;
					UictrlNumPad uictrlNumPad = UictrlNumPad1;
					location = new Point(235, 185);
					uictrlNumPad.Location = location;
					Label label10 = Label1;
					location = new Point(12, 427);
					label10.Location = location;
					TextBox textBox3 = txtResturantPass;
					location = new Point(97, 426);
					textBox3.Location = location;
					lstwaiter.Width = 215;
					lstwaiter.Height = 240;
					txtResturantPass.Width += 40;
					lblLoginID.Visible = false;
					lblPassword.Visible = false;
					txtLoginID.Visible = false;
					txtLoginPassword.Visible = false;
					lblSwapCard.Visible = false;
					btnQuickLogin.Visible = false;
					txtResturantPass.Visible = true;
					Label1.Visible = true;
					lstwaiter.Visible = true;
					Panel1.BorderStyle = BorderStyle.FixedSingle;
					lblLoginID.Focus();
					StatusStrip statusStrip = StatusStrip1;
					Point location2 = new Point(StatusStrip1.Location.X, 567);
					statusStrip.Location = location2;
					btnLogin.Width = 44;
					btnLogin.Height = 42;
					btnEnd.Width = 44;
					btnEnd.Height = 42;
					lstwaiter.Font = new Font(lstwaiter.Font.FontFamily, lstwaiter.Font.Size + 10f, FontStyle.Bold);
					Label label11 = lblVersion;
					location2 = new Point(280, 137);
					label11.Location = location2;
					lblVersion.Font = new Font(lblVersion.Font.FontFamily, 10f, FontStyle.Bold, GraphicsUnit.Point);
					UictrlNumPad1.Height = 226;
				}
				try
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0 && !isPosEnabled) ? true : false)
					{
						Panel1.BackgroundImage = Resources.login_bg_ph;
						Label label12 = lblLoginID;
						Point location2 = new Point(15, 178);
						label12.Location = location2;
						lblLoginID.ForeColor = Color.Black;
						TextBox textBox4 = txtLoginID;
						location2 = new Point(75, 175);
						textBox4.Location = location2;
						txtLoginID.Width = 100;
						txtLoginID.Height = 27;
						Label label13 = lblPassword;
						location2 = new Point(15, 210);
						label13.Location = location2;
						lblPassword.ForeColor = Color.Black;
						lblPassword.Width = 60;
						TextBox textBox5 = txtLoginPassword;
						location2 = new Point(75, 205);
						textBox5.Location = location2;
						txtLoginPassword.Width = 100;
						txtLoginPassword.Height = 27;
						Label label14 = btnLogin;
						location2 = new Point(90, 230);
						label14.Location = location2;
						btnLogin.ImageKey = "Button_OK.PNG";
						Label label15 = btnEnd;
						location2 = new Point(133, 230);
						label15.Location = location2;
						btnEnd.ImageKey = "Button_Cancel.PNG";
						lblVersion.ForeColor = Color.Brown;
						lblSwapCard.ForeColor = Color.Black;
						Label label16 = lblSwapCard;
						location2 = new Point(30, 205);
						label16.Location = location2;
						lblVersion.Font = new Font(lblVersion.Font.FontFamily, 15f, FontStyle.Bold, GraphicsUnit.Point);
						btnQuickLogin.Image = Image.FromFile(Application.StartupPath + "\\Images\\Quick_Login.PNG");
						Label label17 = btnQuickLogin;
						location2 = new Point(15, 230);
						label17.Location = location2;
					}
				}
				catch (Exception ex15)
				{
					ProjectData.SetProjectError(ex15);
					Exception ex16 = ex15;
					ProjectData.ClearProjectError();
				}
				string strMessageLog = "";
				string text3 = "UpdateLog";
				try
				{
					ModVersionScripts.ChangeEncryption(ref strMessageLog);
				}
				catch (Exception ex17)
				{
					ProjectData.SetProjectError(ex17);
					Exception ex18 = ex17;
					ProjectData.ClearProjectError();
				}
				finally
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strMessageLog.Trim(), "", TextCompare: false) != 0)
					{
						UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text3, "Encryption Log: ", Conversions.ToDouble("6019"));
						UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text3, strMessageLog, Conversions.ToDouble("6019"));
						UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text3, "===============================================================", Conversions.ToDouble("6019"));
						UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text3, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", Conversions.ToDouble("6019"));
					}
				}
				try
				{
					ModVersionScripts.ChangeGLEncryption(ref strMessageLog);
				}
				catch (Exception ex19)
				{
					ProjectData.SetProjectError(ex19);
					Exception ex20 = ex19;
					ProjectData.ClearProjectError();
				}
				finally
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strMessageLog.Trim(), "", TextCompare: false) != 0)
					{
						UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text3, "Encryption Log: ", Conversions.ToDouble("6019"));
						UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text3, strMessageLog, Conversions.ToDouble("6019"));
						UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text3, "===============================================================", Conversions.ToDouble("6019"));
						UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text3, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", Conversions.ToDouble("6019"));
					}
				}
				ModUtlGlobalFunctions.AddMushroomCommonListToHashTable();
				string strServerName = ConfigurationManager.AppSettings["StrDBServerName"];
				global::Utility.Utility.SmtpServer = ConfigurationManager.AppSettings["SmtpServer"];
				global::Utility.Utility.MailSender = ConfigurationManager.AppSettings["MailSender"];
				global::Utility.Utility.gblnIsOfflineTill = new RegisterNewClientDAL().IsOfflineTill();
				if (IsReplicationDone())
				{
					if (IsPublisher(ConfigurationManager.AppSettings["StrDBServerName"].ToString()))
					{
						if (global::Utility.Utility.gblnIsOfflineTill)
						{
							global::Utility.Utility.IsTrialVersion = false;
						}
						else if (!new RegisterProductDAL().ValidateCandelaLicense(strServerName))
						{
							global::Utility.Utility.IsTrialVersion = true;
							frmRegisterProduct frmRegisterProduct2 = new frmRegisterProduct
							{
								StartPosition = FormStartPosition.CenterScreen
							};
							ModUtlGlobalFunctions.ApplyStyleSheet(frmRegisterProduct2, frmRegisterProduct2.Name);
							frmRegisterProduct2.ShowDialog();
						}
						else if (new RegisterProductDAL().ValidateCandelaLicense(strServerName))
						{
							SubscriptionExpiry();
						}
					}
					else
					{
						global::Utility.Utility.IsTrialVersion = false;
					}
				}
				else if (global::Utility.Utility.gblnIsOfflineTill)
				{
					global::Utility.Utility.IsTrialVersion = false;
				}
				else if (!new RegisterProductDAL().ValidateCandelaLicense(strServerName))
				{
					global::Utility.Utility.IsTrialVersion = true;
					frmRegisterProduct frmRegisterProduct3 = new frmRegisterProduct
					{
						StartPosition = FormStartPosition.CenterScreen
					};
					ModUtlGlobalFunctions.ApplyStyleSheet(frmRegisterProduct3, frmRegisterProduct3.Name);
					frmRegisterProduct3.ShowDialog();
				}
				else if (new RegisterProductDAL().ValidateCandelaLicense(strServerName))
				{
					SubscriptionExpiry();
				}
				else
				{
					global::Utility.Utility.IsTrialVersion = false;
				}
				string text4 = Application.StartupPath + "\\Reports\\";
				string text5 = "FilesVersion.txt";
				string path = text4 + text5;
				int num4 = default(int);
				if (File.Exists(path))
				{
					StreamReader streamReader = new StreamReader(path);
					string text6 = streamReader.ReadToEnd();
					streamReader.Close();
					int num3 = (int.TryParse(text6, out num3) ? 1 : (-1));
					num4 = ((num3 == 1) ? Convert.ToInt32(text6) : 0);
				}
				else
				{
					File.AppendAllText(path, "10035");
				}
				if ((double)num4 < num)
				{
					ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmReleaseUpdate, MyProject.Forms.frmReleaseUpdate.ToString());
					MyProject.Forms.frmReleaseUpdate.isFilesVersion = true;
					MyProject.Forms.frmReleaseUpdate.ShowDialog();
				}
				ModUtlGlobalFunctions.SetVariablesBeforeLogin();
			}
			ModUtlGlobalFunctions.SetActiveLanguage((global::Utility.Utility.EnumLanguagConstants)Conversions.ToInteger(Enum.Parse(typeof(global::Utility.Utility.EnumLanguagConstants), global::Utility.Utility.gstrInputLanguage, ignoreCase: true)));
			ModUtlGlobalFunctions.AddSystemConfigurationListToHashTable();
			num2 = Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Schema_Version"));
			DataTable dataTable = new DALReports().GetDataTable("Sp_CheckDBCompatibility '" + Conversions.ToString(num) + "'");
			if ((dataTable.Rows.Count > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0][0].ToString(), "False", TextCompare: false) == 0) ? true : false)
			{
				Interaction.MsgBox("Database is not compatible with current version of Candela.\n" + dataTable.Rows[0][2].ToString(), MsgBoxStyle.Critical);
				Close();
				ProjectData.EndApp();
			}
			if (num > num2 && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSchemaVerError"), MessageBoxDefaultButton.Button2) == DialogResult.No)
			{
				ProjectData.EndApp();
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.ToUpper(), "Restaurant".ToUpper(), TextCompare: false) != 0 && !isPosEnabled) ? true : false)
			{
				ModUtlGlobalFunctions.ApplyStyleSheet(this, Name);
			}
			if (!isPosEnabled)
			{
				Visible = true;
			}
		}
		catch (Exception ex21)
		{
			ProjectData.SetProjectError(ex21);
			Exception ex22 = ex21;
			ModUtlGlobalFunctions.ShowErrorMessage(ex22.Message);
			ProjectData.ClearProjectError();
		}
	}

	private bool IsOldDatabase()
	{
		string text = "";
		string text2 = "";
		string text3 = ConfigurationSettings.AppSettings["StrDBName"];
		SqlConnection sqlConnection = default(SqlConnection);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		bool result;
		try
		{
			sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			long RecrodAffected;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3)
			{
				result = true;
			}
			else
			{
				text2 = "select IsReplecatedShop from tblDefShops where shop_id =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ";
				if (!Conversions.ToBoolean(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null)))
				{
					result = true;
				}
				else
				{
					text2 = "Select Count(name) from master.sys.tables where Name = 'tblChangeTracking'";
					if (Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2.ToString(), null)) == 0)
					{
						text2 = "IF Not exists (Select * from master.sys.tables where Name = 'tblChangeTracking')  Begin  CREATE TABLE master.dbo.[tblChangeTracking]( \t[ID] [int] IDENTITY(1,1) NOT NULL,  [DatabaseName] [nvarchar](100) NULL,  [EventType] [nvarchar](100) NULL,  [LoginName] [nvarchar](100) NULL,  [ObjectName] [nvarchar](100) NULL,  [ObjectType] [nvarchar](100) NULL,  [EventTime] [datetime] NULL,  [SQLCommand] [nvarchar](max) NULL,  [Status] [nvarchar](10) NULL,  CONSTRAINT [PK_tblChangeTracking] PRIMARY KEY CLUSTERED  (  [ID] Asc  )WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]  ) ON [PRIMARY]  End ";
						SqlTransaction trans = sqlTransaction;
						string commandText = text2.ToString();
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					}
					text2 = "Select COUNT(name) from sys.server_triggers where Name = 'trg_ChangeTracking'";
					if (Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2.ToUpper(), null)) == 0)
					{
						text2 = "Create Trigger [trg_ChangeTracking] on ALL SERVER For ALTER_DATABASE, CREATE_DATABASE  AS  Begin  declare @data xml  set @data = EVENTDATA()  INSERT INTO master.dbo.[tblChangeTracking]  ([DatabaseName]  ,[EventType]  ,[LoginName]  ,[ObjectName]  ,[ObjectType]  ,[EventTime]  ,[SqlCommand],  [Status])  Values  (@data.value('(/EVENT_INSTANCE/DatabaseName)[1]','varchar(100)'),  @data.value('(/EVENT_INSTANCE/EventType)[1]','varchar(100)'),  @data.value('(/EVENT_INSTANCE/LoginName)[1]','varchar(50)'),  @data.value('(/EVENT_INSTANCE/ObjectName)[1]','varchar(100)'),  @data.value('(/EVENT_INSTANCE/ObjectType)[1]','varchar(100)'),  @data.value('(/EVENT_INSTANCE/PostTime)[1]','varchar(50)'), @data.value('(/EVENT_INSTANCE/TSQLCommand)[1]','varchar(100)'),  'Error'  )  End ";
						SqlTransaction trans2 = sqlTransaction;
						string commandText2 = text2.ToString();
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
					}
					text2 = "Select top(1) Status from master.dbo.tblchangetracking where DatabaseName = '" + text3 + "' And Status = 'Error' ";
					text = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2.ToString(), null));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
					{
						goto IL_01f2;
					}
					text2 = "select top(1) SQLCommand from  master.dbo.tblchangetracking where DatabaseName = '" + text3 + "' And SQLCommand Like '%Set Recovery%' And Status = 'Error'";
					string left = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2.ToString(), null));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, string.Empty, TextCompare: false) == 0)
					{
						goto IL_01f2;
					}
					text2 = "Update master.dbo.tblChangeTracking  set Status = 'OK'   Where DatabaseName = '" + text3 + "' And SQLCommand Like '%Set Recovery%' And Status = 'Error'";
					SqlTransaction trans3 = sqlTransaction;
					string commandText3 = text2.ToString();
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText3, null, ref RecrodAffected);
					text = "";
					result = true;
				}
			}
			goto end_IL_0020;
			IL_0478:
			sqlTransaction.Commit();
			result = true;
			goto end_IL_0020;
			IL_01f2:
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
			{
				text = "";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("chkOldDB").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				text2 = "Select count(ID) from master.dbo.tblChangeTracking where DatabaseName = '" + text3 + "' and SQLCommand = 'Shop Re-Configured'";
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2.ToString(), null));
				text2 = "Select config_value from tblshopconfiguration where shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and config_name = 'ShopReConfiguredDate'";
				DateTime dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2.ToString(), null));
				if (num == 0)
				{
					text2 = "insert into master.dbo.tblChangeTracking (DatabaseName, SQLCommand, EventTime, Status) values('" + text3 + "' , 'Shop Re-Configured','" + Conversions.ToString(dateTime) + "', 'OK' )";
					SqlTransaction trans4 = sqlTransaction;
					string commandText4 = text2.ToString();
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans4, CommandType.Text, commandText4, null, ref RecrodAffected);
					goto IL_03c9;
				}
				if (num <= 0)
				{
					goto IL_03c9;
				}
				text2 = "Select EventTime from master.dbo.tblchangetracking where DatabaseName = '" + text3 + "' and SQLCommand = 'Shop Re-Configured'";
				DateTime t = Conversions.ToDate(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2.ToString(), null));
				if (DateTime.Compare(dateTime, t) > 0)
				{
					if (DateTime.Compare(dateTime, t) > 0)
					{
						text2 = " Update master.dbo.tblchangetracking  set EventTime = '" + Conversions.ToString(dateTime) + "' Where DatabaseName = '" + text3 + "' and sqlcommand = 'Shop Re-Configured'";
						SqlTransaction trans5 = sqlTransaction;
						string commandText5 = text2.ToString();
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans5, CommandType.Text, commandText5, null, ref RecrodAffected);
					}
					goto IL_03c9;
				}
				result = false;
			}
			else
			{
				if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text.ToUpper(), "ERROR", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("chkOldDB").ToString().ToUpper(), "FALSE", TextCompare: false) == 0) & !global::Utility.Utility.gblnIsOfflineTill & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.ToUpper(), "CANDELATRAININGMODE", TextCompare: false) != 0)))
				{
					goto IL_0478;
				}
				result = false;
			}
			goto end_IL_0020;
			IL_03c9:
			text2 = " Update tblrcmsconfiguration set config_value = 'False'  where config_name = 'chkOldDB' ";
			SqlTransaction trans6 = sqlTransaction;
			string commandText6 = text2.ToString();
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans6, CommandType.Text, commandText6, null, ref RecrodAffected);
			text2 = "Update master.dbo.tblChangeTracking  set Status = 'OK'   Where DatabaseName = '" + text3 + "' And Status = 'Error'";
			SqlTransaction trans7 = sqlTransaction;
			string commandText7 = text2.ToString();
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans7, CommandType.Text, commandText7, null, ref RecrodAffected);
			goto IL_0478;
			end_IL_0020:;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			result = false;
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
		return result;
	}

	private void SubscriptionExpiry()
	{
		try
		{
			if (IsReplicationDone())
			{
				return;
			}
			string[] array = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("License_Model"), "f").Split('|');
			string[] array2 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Subscription_Expire_Date"), "f").Split('|');
			frmProductSubscriptionExpiry frmProductSubscriptionExpiry2 = new frmProductSubscriptionExpiry();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[0].ToString(), "Subscription", TextCompare: false) == 0)
			{
				int num = -1;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[0].ToString(), "", TextCompare: false) != 0)
				{
					num = DateTime.Parse(array2[0]).Subtract(DateTime.Now).Days;
				}
				if ((num <= 7) & (num >= 0))
				{
					ModUtlVariables.ActivateIt = true;
					frmProductSubscriptionExpiry2.ShowDialog();
				}
				else if (num < 0)
				{
					frmProductSubscriptionExpiry2.btnContinue.Enabled = false;
					frmProductSubscriptionExpiry2.ShowDialog();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool LoginUser()
	{
		bool result = default(bool);
		try
		{
			SecurityUserDAL securityUserDAL = new SecurityUserDAL();
			string text = string.Empty;
			string text2 = string.Empty;
			if (!isConnectionSwapped)
			{
				isValidateConnString();
			}
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(btnQuickLogin.Tag, "Back", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MyProject.Forms.frmPOSLogin.SwapVariable, "Back", TextCompare: false) == 0)))
			{
				txtLoginID.ReadOnly = true;
				string empty = string.Empty;
				empty = ((!isPOSEnabledLogin()) ? txtLoginID.Text : poslogInId);
				try
				{
					if (isPOSEnabledLogin())
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(poslogInId, string.Empty, TextCompare: false) != 0)
						{
							text = empty.Split('=')[0];
							text2 = empty.Split('=')[1];
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtLoginID.Text, string.Empty, TextCompare: false) != 0)
					{
						text = empty.Split('=')[0];
						text2 = empty.Split('=')[1];
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					text2 = "";
					ProjectData.ClearProjectError();
				}
				goto IL_023c;
			}
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Bussinesstype").ToUpper(), "RESTAURANT", TextCompare: false) == 0) & !isPOSEnabledLogin()))
			{
				if (isPOSEnabledLogin())
				{
					text = poslogInId;
					text2 = posLogPwd;
				}
				else
				{
					text = txtLoginID.Text;
					text2 = txtLoginPassword.Text;
				}
				goto IL_023c;
			}
			text = Conversions.ToString(lstwaiter.SelectedValue);
			text2 = txtResturantPass.Text;
			if ((text != null || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) != 0) && 0 == 0)
			{
				goto IL_023c;
			}
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgRestartCandela"));
			goto end_IL_0002;
			IL_023c:
			ModUtlVariables.gObjUserInfo = securityUserDAL.FindValidUser(text, text2);
			global::Utility.Utility.gobjUserGroup = Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType);
			global::Utility.Utility.gobjUserShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			global::Utility.Utility.gobjUserID = ModUtlVariables.gObjUserInfo.UserID;
			global::Utility.Utility.gobjPOSCode = ModUtlVariables.gObjUserInfo.POSCode;
			result = true;
			return result;
			end_IL_0002:;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (isPOSEnabledLogin())
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, "Login ID not found.", TextCompare: false) == 0)
				{
					MyProject.Forms.frmPOSLogin.txtUserName.Focus();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, "Invalid Password.", TextCompare: false) == 0)
				{
					MyProject.Forms.frmPOSLogin.txtPwd.Focus();
				}
				throw ex4;
			}
			if (!isInActive())
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, "Login ID not found.", TextCompare: false) == 0)
				{
					txtLoginID.Focus();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, "Invalid Password.", TextCompare: false) == 0)
				{
					txtLoginPassword.Focus();
				}
				throw ex4;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, "Computer not found!", TextCompare: false) == 0)
			{
				txtLoginID.Focus();
				throw new Exception("This computer is inactive, so can't login");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, "Login ID not found.", TextCompare: false) == 0)
			{
				txtLoginID.Focus();
				throw new Exception("Login ID not found and also computer is inactive, so can't login");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, "Invalid Password.", TextCompare: false) == 0)
			{
				txtLoginPassword.Focus();
				throw new Exception("Invalid Password and also computer is inactive, so can't login");
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			SecurityUserDAL securityUserDAL = null;
		}
		return result;
	}

	private void btnLogin_Click(object sender, EventArgs e)
	{
	}

	private void DiableHeadOfficeControls(MDIParent1 objForm)
	{
		try
		{
			objForm.mnuConfiguration.Enabled = false;
			objForm.mnuInventoryMgmt.Enabled = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnblePurchaseAtReplicatedShop"), "", TextCompare: false) != 0 && Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsEnblePurchaseAtReplicatedShop")))
			{
				objForm.mnuSupplier.Visible = true;
			}
			else
			{
				objForm.mnuSupplier.Visible = false;
			}
			objForm.mnuSecurityToolStrip.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, "Error");
			ProjectData.ClearProjectError();
		}
	}

	public static bool IsPublisher(string ServerName = ".")
	{
		bool result = default(bool);
		try
		{
			ServerName = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("PublisherName");
			Regex regex = new Regex("\\b(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\b");
			if (regex.IsMatch(ServerName))
			{
				IPHostEntry iPHostEntry = Dns.Resolve(systemConfigurationValue);
				IPAddress[] addressList = iPHostEntry.AddressList;
				foreach (IPAddress iPAddress in addressList)
				{
					if (iPAddress.ToString().Equals(ServerName.Split('\\')[0]))
					{
						result = true;
						return result;
					}
				}
				result = false;
				return result;
			}
			if (ServerName.Contains(".cloudapp.net"))
			{
				ServerName = ServerName.Substring(0, ServerName.IndexOf(".cloudapp.net"));
			}
			if (ServerName.Split('\\')[0].Equals(systemConfigurationValue.ToString(), StringComparison.CurrentCultureIgnoreCase))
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

	public static bool IsReplicationDone()
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		string empty = string.Empty;
		bool result = default(bool);
		try
		{
			empty = "SELECT IsReplecatedShop From tblDefShops where IsReplecatedShop > 0";
			dataTable2 = new DALReports().GetDataTable(empty);
			if (dataTable2.Rows.Count > 0)
			{
				dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMushroomCommonList.ToString()];
				if (dataTable.Rows.Count > 0)
				{
					result = Conversions.ToBoolean(dataTable.Rows[0]["replication status"]);
					return result;
				}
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
			dataTable = null;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	public void Label1_Click(object sender, EventArgs e)
	{
		Label label = (Label)sender;
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(label.Name, btnLogin.Name, TextCompare: false) == 0)
			{
				txtLoginID.ReadOnly = true;
				txtLoginPassword.ReadOnly = true;
				label.Enabled = false;
				if (!TerminalLicenseCheck())
				{
					ModUtlGlobalFunctions.ShowInformationMessage("This computer is not found in the list.");
				}
				else
				{
					if (!LoginUser())
					{
						return;
					}
					string text = ConfigurationSettings.AppSettings["StrDBName"];
					StatusStrip1.Visible = true;
					if (isPOSEnabledLogin())
					{
						MyProject.Forms.frmPOSLogin.StatusStrip1.Visible = true;
					}
					if (!IsOldDatabase())
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOldDatabase"));
						return;
					}
					Process[] processesByName = Process.GetProcessesByName("Candela");
					object machineName = Environment.MachineName;
					if (processesByName.Length > 1)
					{
						try
						{
							string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select isnull(POSID,0) from tblComputerList where computer_name = '", machineName), "' "));
							DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0][0].ToString(), "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0][0].ToString(), "0", TextCompare: false) != 0))
							{
								int id = Process.GetCurrentProcess().Id;
								Process processById = Process.GetProcessById(id);
								processById.Kill();
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
					}
					ModUtlGlobalFunctions.SetVariablesAfterLogin();
					if (!global::Utility.Utility.gblnIsOfflineTill)
					{
						SecurityUserDAL securityUserDAL = new SecurityUserDAL();
						if (!securityUserDAL.ChkDbConfig(ModUtlVariables.gObjUserInfo))
						{
							throw new Exception("An error occurred while loading DB configurations.");
						}
					}
					global::Utility.Utility.gstrSystemLanguage = ModUtlVariables.gObjUserInfo.SystemLanguage.ToString();
					ModUtlGlobalFunctions.SetActiveLanguage((global::Utility.Utility.EnumLanguagConstants)Conversions.ToInteger(Enum.Parse(typeof(global::Utility.Utility.EnumLanguagConstants), global::Utility.Utility.gstrSystemLanguage, ignoreCase: true)));
					ModUtlVariables.gEnumIsRightToLeft = (RightToLeft)Conversions.ToInteger(Interaction.IIf(Conversions.ToBoolean(ModUtlVariables.gObjUserInfo.IsRightToLeft.ToString()), RightToLeft.Yes, RightToLeft.No));
					ModUtlGlobalFunctions.SetMyImageList();
					ModUtlVariables.gstrReportPath = Application.StartupPath + "\\Reports";
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
					{
						RegisterNewClientDAL registerNewClientDAL = new RegisterNewClientDAL();
						int intNoOfPOSLicenses = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_License"), "", TextCompare: false) == 0) ? 1 : Conversions.ToInteger(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("POS_License"), "f")));
						if (!registerNewClientDAL.ValidateNoOfLicenses(intNoOfPOSLicenses))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgTerminalLicense"));
							global::Utility.Utility.IsTrialVersion = true;
							NextBlock();
							return;
						}
					}
					FillReplicatedTableList();
					NextBlock();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(label.Name, btnEnd.Name, TextCompare: false) == 0)
			{
				ProjectData.EndApp();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (isPOSEnabledLogin())
			{
				isLoginSuccess = false;
			}
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			txtLoginID.ReadOnly = false;
			txtLoginPassword.ReadOnly = false;
			label.Enabled = true;
		}
	}

	private void frmLogin_Activated(object sender, EventArgs e)
	{
		txtLoginID.Focus();
		if (isPOSEnabledLogin())
		{
			MyProject.Forms.frmPOSLogin.lblVersion.Text = lblVersion.Text;
			ShowInTaskbar = false;
			MyProject.Forms.frmPOSLogin.Show();
		}
	}

	private void frmLogin_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.KeyCode == Keys.Return) & btnLogin.Enabled)
			{
				Label1_Click(btnLogin, new EventArgs());
			}
			else if ((e.KeyCode == Keys.Escape) & btnLogin.Enabled)
			{
				Label1_Click(btnEnd, new EventArgs());
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmLogin_Paint(object sender, PaintEventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmLogin_MouseDown(object sender, MouseEventArgs e)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void frmLogin_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string strSql = "select  distinct tblsecurityuser.Shop_ID , isreplecatedshop,  Shop_Code from tblsecurityuser inner join tbldefShops on tblsecurityuser.shop_ID = tbldefShops.shop_ID where isnull(tblsecurityuser.shop_ID ,0) <> 0 ";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				bool flag = false;
				if (Conversions.ToBoolean((!Conversions.ToBoolean(dataTable.Rows.Count == 1) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[0][1], 1, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[0][1], true, TextCompare: false)))) ? ((object)false) : ((object)true)))
				{
					flag = true;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) != 0 && flag && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Environment.MachineName.ToUpper(), ConfigurationManager.AppSettings["StrDBServerName"].Split('\\')[0].ToUpper(), TextCompare: false) == 0) ? true : false)
				{
					ModUtlVariables.gObjUserInfo = new SecurityUser();
					ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode = Conversions.ToString(dataTable.Rows[0][2]);
					ModUtlVariables.gObjUserInfo.ShopInfo.ShopID = Conversions.ToInteger(dataTable.Rows[0][0]);
					short num = Conversions.ToShort(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "Shop_Auto_Replication"));
					if (num > 0)
					{
						tmrAutoDataSynchAtShopWS.Enabled = true;
						tmrAutoDataSynchAtShopWS.Interval = num * 60 * 1000;
					}
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "delete from tbltmpDataSync", null);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if (!isPOSEnabledLogin() && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Restaurant".ToUpper(), TextCompare: false) == 0)
			{
				txtResturantPass.Text = string.Empty;
				fillListWaiters();
			}
			bool result = false;
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			try
			{
				bool.TryParse(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Candela Basic"), "f"), out result);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0) & result)
			{
				lblVersion.Text = ModUtlGlobalFunctions.GetMessageString("gMsgCandelaBasic") + " " + MyProject.Application.Info.Version.ToString(4);
			}
			else
			{
				lblVersion.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0, ModUtlVariables.gStrMsgPersonalEdition, RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 2.0, ModUtlVariables.gStrMsgProfessionalEdition, ModUtlVariables.gStrMsgEnterPriseEdition))), " "), MyProject.Application.Info.Version.ToString(4)));
			}
			try
			{
				Icon = Icon.FromHandle(((Bitmap)Image.FromFile("images\\Candela2.ico")).GetHicon());
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Restaurant".ToUpper(), TextCompare: false) == 0)
				{
					lblVersion.Font = new Font(lblVersion.Font.FontFamily, 10f, FontStyle.Regular, GraphicsUnit.Point);
				}
				else
				{
					lblVersion.Font = new Font(lblVersion.Font.FontFamily, 15f, FontStyle.Bold, GraphicsUnit.Point);
				}
			}
			if (global::Utility.Utility.IsTrialVersion)
			{
				txtLoginID.Text = "demo";
				txtLoginPassword.Text = "demo";
			}
			if (isPOSEnabledLogin())
			{
				MyProject.Forms.frmPOSLogin.lblVersion.Text = lblVersion.Text;
				ShowInTaskbar = false;
				MyProject.Forms.frmPOSLogin.Show();
			}
			if (ModUtlVariables.gblnIsTrainingMode)
			{
				Panel1.BackgroundImage = Resources.login_bg_trainingmode;
				lblLoginID.ForeColor = Color.Black;
				lblPassword.ForeColor = Color.Black;
				btnQuickLogin.Left -= 2;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
				{
					btnQuickLogin.Top -= 1;
				}
				else
				{
					btnQuickLogin.Top -= 15;
				}
				btnQuickLogin.BackColor = Color.Transparent;
				btnQuickLogin.ForeColor = Color.Black;
				Label label = lblVersion;
				Point location = new Point(12, 118);
				label.Location = location;
				lblVersion.ForeColor = Color.Black;
				lblVersion.Font = new Font("Arial", 9f, FontStyle.Regular);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
				{
					Label label2 = lblVersion;
					location = new Point(12, 155);
					label2.Location = location;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "RESTAURANT", TextCompare: false) == 0)
				{
					Label label3 = lblVersion;
					Point location2 = new Point(lblVersion.Location.X, lblVersion.Location.Y - 100);
					label3.Location = location2;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "GENERAL", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "", TextCompare: false) == 0))
				{
					btnLogin.ImageKey = "Button_OK.PNG";
					btnEnd.ImageKey = "Button_Cancel.PNG";
					btnQuickLogin.Image = Image.FromFile(Application.StartupPath + "\\Images\\Quick_Login.PNG");
					Label label4 = btnEnd;
					Point location2 = new Point(200, 200);
					label4.Location = location2;
					Label label5 = btnLogin;
					location2 = new Point(160, 200);
					label5.Location = location2;
					Label label6 = btnQuickLogin;
					location2 = new Point(10, 200);
					label6.Location = location2;
				}
			}
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "GENERAL", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "", TextCompare: false) == 0)) & !ModUtlVariables.gblnIsTrainingMode)
			{
				Panel1.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Candela_Login_Screen.png");
				btnQuickLogin.Image = Image.FromFile(Application.StartupPath + "\\Images\\Quick_Login_General.PNG");
				btnLogin.Image = Image.FromFile(Application.StartupPath + "\\Images\\OK.PNG");
				btnEnd.Image = Image.FromFile(Application.StartupPath + "\\Images\\Cancel.PNG");
			}
			if (ModUtlVariables.gblnIsTrainingMode)
			{
			}
			lblSwapCard.Visible = false;
		}
	}

	private void NextBlock()
	{
		MDIParent1 mDIParent = new MDIParent1();
		ModUtlGlobalFunctions.AddComputerListToHashTable();
		mDIParent.SetMenusAsPerVersion();
		ModUtlGlobalFunctions.ApplyStyleSheet(mDIParent, Conversions.ToString(1));
		if (IsReplicationDone())
		{
			if (!IsPublisher(ConfigurationManager.AppSettings["StrDBServerName"].ToString()))
			{
				DiableHeadOfficeControls(mDIParent);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHOUserValiadtion"));
					txtLoginID.Focus();
					mDIParent = null;
					return;
				}
				global::Utility.Utility.gblnIsReplicatedShop = mDIParent.mnuReplication.Enabled;
			}
			else
			{
				global::Utility.Utility.gblnISPublisher = true;
				string commandText = "select IsReplecatedShop from tblDefShops where shop_id =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ";
				SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					global::Utility.Utility.gblnIsReplicatedShop = Conversions.ToBoolean(sqlDataReader["IsReplecatedShop"]);
					if (global::Utility.Utility.gblnIsReplicatedShop)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReplUserValidation"));
						txtLoginID.Focus();
						sqlDataReader = null;
						mDIParent = null;
						return;
					}
				}
				sqlDataReader = null;
				mDIParent.mnuReplication.Enabled = false;
				mDIParent.mnuSynchData.Enabled = false;
			}
		}
		else
		{
			mDIParent.mnuReplication.Enabled = false;
			mDIParent.mnuSynchData.Enabled = false;
		}
		if (!isPOSEnabledLogin())
		{
			ModUtlGlobalFunctions.FillApplicationHashTable();
		}
		else
		{
			ModUtlGlobalFunctions.FillApplicationHashTablePOS();
			MyProject.Forms.frmPOSLogin.ShowInTaskbar = false;
			MyProject.Forms.frmPOSLogin.Visible = false;
		}
		try
		{
			if (isPOSEnabledLogin())
			{
				isLoginSuccess = true;
			}
			mDIParent.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
		txtLoginID.Text = "";
		txtLoginPassword.Text = "";
		txtResturantPass.Text = "";
		StatusStrip1.Visible = false;
		Visible = false;
		try
		{
			if (File.Exists(Application.StartupPath + "\\Autoalert.exe"))
			{
				if (!File.Exists(Application.StartupPath + "\\Autoalert.exe.config"))
				{
					File.Copy("Candela.exe.config", "Autoalert.exe.config");
				}
				if (!CheckIfRunning())
				{
					Interaction.Shell(Application.StartupPath + "\\Autoalert.exe");
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	private bool CheckIfRunning()
	{
		bool result;
		try
		{
			int num = 0;
			Process[] processesByName = Process.GetProcessesByName("AutoAlert");
			Process[] processesByName2 = Process.GetProcessesByName("AutoAlert.vshost");
			Process[] processesByName3 = Process.GetProcessesByName("TestProject");
			result = (((processesByName.Length >= 1) | (processesByName3.Length >= 1) | (processesByName2.Length >= 1)) ? true : false);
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

	private void btnQuickLogin_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(btnQuickLogin.Tag, "Back", TextCompare: false))
			{
				txtLoginID.Text = "";
				txtLoginPassword.Text = "";
				txtLoginID.PasswordChar = '\0';
				lblPassword.Visible = true;
				txtLoginPassword.Visible = true;
				btnLogin.Visible = true;
				btnEnd.Visible = true;
				txtLoginID.Focus();
				btnQuickLogin.Tag = "";
				btnQuickLogin.Text = "";
				lblLoginID.Text = "";
				lblLoginID.Text = "User ID";
				lblSwapCard.Visible = false;
				return;
			}
			txtLoginID.Text = "";
			txtLoginPassword.Text = "";
			txtLoginID.PasswordChar = '*';
			lblPassword.Visible = false;
			txtLoginPassword.Visible = false;
			btnLogin.Visible = false;
			btnEnd.Visible = false;
			txtLoginID.Focus();
			btnQuickLogin.Tag = "Back";
			btnQuickLogin.Text = "";
			lblSwapCard.Visible = true;
			if (ModUtlVariables.gblnIsTrainingMode)
			{
				lblSwapCard.ForeColor = Color.Black;
			}
			else
			{
				lblSwapCard.ForeColor = Color.White;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void lblLoginID_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
	{
	}

	private void txtResturantPass_GotFocus(object sender, EventArgs e)
	{
		try
		{
			UictrlNumPad1.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void fillListWaiters()
	{
		try
		{
			string empty = string.Empty;
			empty = ((!IsReplicationDone()) ? "select [user_id],user_log_id from tblsecurityuser where end_date is null " : ((!IsPublisher()) ? "select [user_id],user_log_id from tblsecurityuser where shop_id <> 0 and end_date is null " : "SELECT     [user_id],user_log_id  FROM         TblSecurityUser LEFT OUTER JOIN  tblDefShops ON TblSecurityUser.Shop_id = tblDefShops.shop_id  WHERE    ( (tblDefShops.IsReplecatedShop = 0) OR  (TblSecurityUser.Shop_id = 0) )   and TblSecurityUser.end_date is null "));
			DataTable dataTable = new DAL.DALReports().GetDataTable(empty);
			lstwaiter.DataSource = dataTable;
			lstwaiter.DisplayMember = "user_log_id";
			lstwaiter.ValueMember = "user_log_id";
			lstwaiter.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void UictrlNumPad1_OnLoginButtonClick()
	{
		Label1_Click(btnLogin, new EventArgs());
	}

	public void isValidateConnString()
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			string dataSource = sqlConnection.DataSource;
			string text = ConfigurationSettings.AppSettings["StrDBServerName"];
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataSource.ToUpper(), text.ToUpper(), TextCompare: false) != 0)
			{
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidAppFile"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FillReplicatedTableList()
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				return;
			}
			DataTable dataTable;
			if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString()] == null)
			{
				string strSql = "select * from [tblListOfReplicatedTables]";
				dataTable = new DAL.DALReports().GetDataTable(strSql);
				dataTable.TableName = global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString();
				if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString()))
				{
					global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString());
				}
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString(), dataTable);
			}
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString()]).Copy();
			if (dataTable.Rows.Count < 257)
			{
				FillListOfReplicateTable();
				string strSql2 = "select * from [tblListOfReplicatedTables]";
				dataTable = new DAL.DALReports().GetDataTable(strSql2);
				dataTable.TableName = global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString();
				global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString()] = dataTable;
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

	public static void FillListOfReplicateTable()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboBudgetPeriod')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboBudgetPeriod',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboDeliveryMedia')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboDeliveryMedia',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboDiscountChargedTo')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboDiscountChargedTo',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboDiscountDuration')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboDiscountDuration',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboDiscountTypes')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboDiscountTypes',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboDispatchStatus')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboDispatchStatus',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboGlVoucherType')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboGlVoucherType',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboMembershipStatus')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboMembershipStatus',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboProductAcquireType')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboProductAcquireType',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboProductGender')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboProductGender',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboProductLifeType')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboProductLifeType',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboProductManufacturedBy')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboProductManufacturedBy',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboProductPurchaseType')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboProductPurchaseType',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboReceiveStatus')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboReceiveStatus',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboShopPriority')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboShopPriority',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboShopType')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboShopType',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboSTRMode')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboSTRMode',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboSTRStatus')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboSTRStatus',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'cboTableCollection')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboTableCollection',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblAccountShopBAB')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblAccountShopBAB',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblTemplateProductBarcode')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblTemplateProductBarcode',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'TblAccountTransactions')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('TblAccountTransactions',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblAllowShopstoSearchProducts')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblAllowShopstoSearchProducts',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblBlockPrdctsForSale')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblBlockPrdctsForSale',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblcampaignmembers')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblcampaignmembers',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblCardDispatchCategory')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCardDispatchCategory',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblCardDispatchDtl')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCardDispatchDtl',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblCashBankClosing')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCashBankClosing',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblComputerList')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblComputerList',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblconfigcreditcardmachine')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblconfigcreditcardmachine',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblCouponDtl')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCouponDtl',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblCouponLineItemDtl')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCouponLineItemDtl',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblCouponMaster')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCouponMaster',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblcreditcardinfo')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblcreditcardinfo',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblCRequisition')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCRequisition',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblCRequistionDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCRequistionDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblcurrencyrates')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblcurrencyrates',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblCustomFieldsDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCustomFieldsDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDataLog')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDataLog',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDatalogTemp')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDatalogTemp',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefAccountHeads')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefAccountHeads',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefAgeGroups')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefAgeGroups',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefCalendarSeasons')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCalendarSeasons',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbldefCards')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefCards',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbldefcardtype')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefcardtype',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefCategory')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCategory',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefCities')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCities',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefCityAreas')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCityAreas',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefCombinitions')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCombinitions',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefCreditCards')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCreditCards',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbldefcurrency')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefcurrency',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbldefCustomerOrderCustomFields')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefCustomerOrderCustomFields',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbldefCustomerPatients')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefCustomerPatients',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefDefects')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefDefects',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefDeliveryMan')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefDeliveryMan',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefDiscountCustomerType')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefDiscountCustomerType',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefDiscountProducts')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefDiscountProducts',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefDiscounts')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefDiscounts',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefDiscountShops')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefDiscountShops',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbldefDoctors')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefDoctors',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefEmployeeType')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefEmployeeType',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefGroupPolicy')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefGroupPolicy',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbldefGroupPolicyDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefGroupPolicyDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefLineItems')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefLineItems',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefLocations')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefLocations',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefLoyaltyClubPromoPoints')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefLoyaltyClubPromoPoints',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefLoyaltyClubPromoPointsDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefLoyaltyClubPromoPointsDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefLoyaltyClubThershold')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefLoyaltyClubThershold',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbldefmembercardrenewal')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefmembercardrenewal',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefMembershipGroups')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefMembershipGroups',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefMemberTypes')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefMemberTypes',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefNestedProductPriceCustomerBased')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefNestedProductPriceCustomerBased',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefNestedProductPriceShopBased')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefNestedProductPriceShopBased',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefOrderAttributes')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefOrderAttributes',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefPackagingCodes')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefPackagingCodes',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefproductAlternateBarcode')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefproductAlternateBarcode',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefproductAlternateBarcodePrice')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefproductAlternateBarcodePrice',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefProductAssembly')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductAssembly',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefProductGroups')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductGroups',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefProductPrice')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductPrice',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefProductPriceCustomerBased')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductPriceCustomerBased',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefProductPriceShopBased')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductPriceShopBased',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefProducts')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProducts',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefProductValueAdditionBy')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductValueAdditionBy',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefProductInvLevelNBlock')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductInvLevelNBlock',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefSeasons')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefSeasons',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefShopCommissionSharing')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopCommissionSharing',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefShopCommissionSharingAttrbased')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopCommissionSharingAttrbased',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefShopCreditCards')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopCreditCards',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDEFShopDepartment')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDEFShopDepartment',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefShopEmployees')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopEmployees',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefShopExpenseSharing')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopExpenseSharing',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefShopGroups')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopGroups',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'TblDefShopOpenBalance')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('TblDefShopOpenBalance',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefShops')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShops',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefShopSeasons')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopSeasons',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefSizes')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefSizes',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefSuppliers')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefSuppliers',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbldefTaxCodes')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefTaxCodes',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefWastages')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefWastages',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDetailTemplate')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDetailTemplate',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDispatchManagment')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDispatchManagment',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblEmployeeAttendance')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblEmployeeAttendance',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblExchangeRequestItems')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblExchangeRequestItems',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblExchangeRequests')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblExchangeRequests',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGiftCardLedger')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGiftCardLedger',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGiftCardRegions')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGiftCardRegions',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGiftCardTender')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGiftCardTender',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGLActivityLog')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGLActivityLog',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlCOAMain')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlCOAMain',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlCOAMainSub')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlCOAMainSub',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlCOAMainSubSub')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlCOAMainSubSub',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlCOAMainSubSubDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlCOAMainSubSubDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlConfiguration')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlConfiguration',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlDefFinancialYear')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlDefFinancialYear',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlDefFinancialYearstatus')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlDefFinancialYearstatus',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlDefGLCostCenter')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlDefGLCostCenter',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlDefGLNotes')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlDefGLNotes',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlDefLocation')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlDefLocation',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlDefVoucherType')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlDefVoucherType',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGLSecurityForm')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGLSecurityForm',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGLSecurityFormRight')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGLSecurityFormRight',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGLSecurityGroup')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGLSecurityGroup',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGLSecurityUser')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGLSecurityUser',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGLSecurityUserLocation')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGLSecurityUserLocation',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlVoucher')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlVoucher',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlVoucherDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlVoucherDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlVoucherTemp')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlVoucherTemp',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGlVoucherTempDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlVoucherTempDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblGRNPosting')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGRNPosting',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblstrrequest')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblstrrequest',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblstrrequestdetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblstrrequestdetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblStrs')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblStrs',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblHomeDeliveryDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblHomeDeliveryDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblHomeDeliveryMaster')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblHomeDeliveryMaster',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblLineItemShopBasedInventoryConfiguration')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblLineItemShopBasedInventoryConfiguration',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblLoyatyClubConfiguration')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblLoyatyClubConfiguration',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblMemberCardStatus')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberCardStatus',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblMemberChildren')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberChildren',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblMemberClosing')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberClosing',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblmembercomplaint')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblmembercomplaint',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblmembercomplaintdtl')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblmembercomplaintdtl',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblMemberComplaintStatus')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberComplaintStatus',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblMemberInfo')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberInfo',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblmemberpointsearnings')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblmemberpointsearnings',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblmemberpointsredeemed')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblmemberpointsredeemed',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblMemberReceipts')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberReceipts',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblMemberTransType')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberTransType',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblMissedSale')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMissedSale',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblMOQ')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMOQ',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblMushroomCommon')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMushroomCommon',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblNeoDynamicBCTemplates')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblNeoDynamicBCTemplates',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblofflinePOSinfo')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblofflinePOSinfo',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblOneLoadDetails')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblOneLoadDetails',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblPaymentType')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPaymentType',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblPersonInCharge')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPersonInCharge',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblPhysicalInventoryChecks')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPhysicalInventoryChecks',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblPhysicalInventoryItems')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPhysicalInventoryItems',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblPosCashFlowReport')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPosCashFlowReport',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblPOSCashManagement')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPOSCashManagement',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblPOSCashManagementDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPOSCashManagementDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblPosOpeningBalance')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPosOpeningBalance',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblProductionInventory')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblProductionInventory',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblProductItem')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblProductItem',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblProductSeasonFitness')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblProductSeasonFitness',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblPurchaseOrderDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPurchaseOrderDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblPurchaseOrders')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPurchaseOrders',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblRCMSConfiguration')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblRCMSConfiguration',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblregionwiseDefltSupp')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblregionwiseDefltSupp',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblRequisitionRequest')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblRequisitionRequest',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblRequisitionRequestDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblRequisitionRequestDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSaleOrderCustomFieldsDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSaleOrderCustomFieldsDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSales')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSales',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesAdvanceOrders')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesAdvanceOrders',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesAssembly')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesAssembly',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesCashTenders')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesCashTenders',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesLineItems')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesLineItems',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesLineItemsAdvanceOrders')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesLineItemsAdvanceOrders',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSecurityControlRight')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSecurityControlRight',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSecurityGroup')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSecurityGroup',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'TblSecurityUser')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('TblSecurityUser',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSerializedInventory')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSerializedInventory',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblshopcashmanagement')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblshopcashmanagement',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblShopConfiguration')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopConfiguration',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblShopDailyReport')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopDailyReport',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblShopMessages')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopMessages',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblShopOrderAlteration')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopOrderAlteration',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblShopOrderAttribute')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopOrderAttribute',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblShopOrderDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopOrderDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblShopProductInventory')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopProductInventory',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblShopServerInfo')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopServerInfo',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblShopWastage')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopWastage',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblShopWastageDetails')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopWastageDetails',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblShopwiseWastageDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopwiseWastageDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSMSConfiguration')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSMSConfiguration',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblStrBatch')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblStrBatch',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblStrChain')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblStrChain',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblStrItemAdjustment')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblStrItemAdjustment',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblStrItems')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblStrItems',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblStrMaster')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblStrMaster',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSupplierAccounts')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSupplierAccounts',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSupplierClosingBalance')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSupplierClosingBalance',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSupplierInvoice')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSupplierInvoice',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSupplierPayments')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSupplierPayments',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSuppPurchaseReturn')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSuppPurchaseReturn',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblTalkTimePin')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblTalkTimePin',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblTemplate')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblTemplate',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblCashTenders')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCashTenders',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'TblDefReturnReasons')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('TblDefReturnReasons',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblWebstoreSale')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblWebstoreSale',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblEmployeeLicenseInfo')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblEmployeeLicenseInfo',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblPromotionProducts')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPromotionProducts',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblPOBudgetLimit')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPOBudgetLimit',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblProductRFID')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblProductRFID',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbldefdiscountProductsTier')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefdiscountProductsTier',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSaleRFID')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSaleRFID',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblgrnrfid')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblgrnrfid',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefTourCompanies')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefTourCompanies',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefTourLeaders')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefTourLeaders',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefTourGuides')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefTourGuides',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefTourBusDrivers')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefTourBusDrivers',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbldefRegisterTransports')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefRegisterTransports',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefTourCommissions')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefTourCommissions',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblAuditRFID')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblAuditRFID',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblLogisticPartner')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblLogisticPartner',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblTourMaster')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblTourMaster',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbltourdetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbltourdetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblFBRSales')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblFBRSales',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblFBRSalesLineitems')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblFBRSalesLineitems',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblRackAllocation')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblRackAllocation',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefRacks')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefRacks',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefAdjustmentReason')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefAdjustmentReason',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesAdvanceOrdersAssembly')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesAdvanceOrdersAssembly',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalespersonCommission')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalespersonCommission',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefCustomerFeedback')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCustomerFeedback',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesDeletedLog')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesDeletedLog',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefOrderType')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefOrderType',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefBuyingpurpose')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefBuyingpurpose',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalespersonPayments')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalespersonPayments',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblsalesrestaurant')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblsalesrestaurant',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblsalesrestaurantdetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblsalesrestaurantdetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalespersonCommissionSlab')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalespersonCommissionSlab',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblsalespersoncommissionslabdetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblsalespersoncommissionslabdetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefBirthdayPolicy')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefBirthdayPolicy',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesTemp')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesTemp',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesLineItemsTemp')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesLineItemsTemp',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblmultirowdata')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblmultirowdata',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblRPO')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblRPO',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblMRPO')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMRPO',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblRPODetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblRPODetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblProductGroups')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblProductGroups',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefKDS')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefKDS',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefTouchGroups')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefTouchGroups',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefTouchSubGroups')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefTouchSubGroups',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefTouchGroupProduct')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefTouchGroupProduct',getDate());");
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null);
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesRestaurantDetail_Order')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesRestaurantDetail_Order',getDate());");
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null);
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesRestaurant_Order')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesRestaurant_Order',getDate());");
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null);
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesRestaurantItemDetail_Order')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesRestaurantItemDetail_Order',getDate());");
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null);
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesLineItems_Order')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesLineItems_Order',getDate());");
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null);
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSales_Order')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSales_Order',getDate());");
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("Problem in filling replicated tables list");
		}
	}

	public bool isPOSEnabledLogin()
	{
		bool flag = false;
		bool result = default(bool);
		try
		{
			object machineName = Environment.MachineName;
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select IsTouchPOSEnabled from tblComputerList where computer_name = '", machineName), "' "));
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			flag = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])));
			result = flag;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			flag = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool isInActive()
	{
		bool flag = false;
		bool result = default(bool);
		try
		{
			object machineName = Environment.MachineName;
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select inActive from tblComputerList where computer_name = '", machineName), "' "));
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			flag = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])));
			result = flag;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			flag = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void tmrAutoDataSynchAtShopWS_Tick(object sender, EventArgs e)
	{
		try
		{
			tmrAutoDataSynchAtShopWS.Enabled = false;
			Service service = new Service();
			WriteLogForAuotDatasynchAtShopWS("Checking Session...");
			string text = "";
			text = MaintainDSyncSession(CreateSession: true, "ShopAuto", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "Ready", TextCompare: false) != 0)
			{
				MaintainDSyncSession(CreateSession: false, "ShopAuto", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
				tmrAutoDataSynchAtShopWS.Enabled = true;
				throw new Exception("Data transfer already in process. Please try again later. Status: " + text);
			}
			object obj = "select count(*) from sys.dm_tran_locks tr inner join sys.objects ob on tr.resource_associated_entity_id = ob.object_id   where resource_database_id = db_id() and  resource_type='OBJECT' and ob.name = 'tblDatalogShopwisetemp'";
			short num = Conversions.ToShort(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null));
			if (num > 1)
			{
				MaintainDSyncSession(CreateSession: false, "ShopAuto", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
				tmrAutoDataSynchAtShopWS.Enabled = true;
				throw new Exception("Table is already busy with some other process");
			}
			if (num == 1)
			{
				WriteLogForAuotDatasynchAtShopWS("System is bussy and will try after 10 mili seconds");
				Thread.Sleep(10);
			}
			num = Conversions.ToShort(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null));
			if (num >= 1)
			{
				MaintainDSyncSession(CreateSession: false, "ShopAuto", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
				tmrAutoDataSynchAtShopWS.Enabled = true;
				throw new Exception("Table is already busy or transaction may be stuck with some other process ");
			}
			bool flag = false;
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
			{
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gObjUserInfoShopInfoShopIDZero"));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "3", TextCompare: false) == 0)
			{
				bgAutoDownloadAtShopWS.RunWorkerAsync();
				bgAutoUploadFromShopWS.RunWorkerAsync();
				flag = true;
			}
			if (!flag)
			{
				bgAutoDataDeleteAtShopWS.RunWorkerAsync();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			try
			{
				WriteLogForAuotDatasynchAtShopWS(ex2.GetType().ToString() + ": " + ex2.Message);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			try
			{
				WriteLogForAuotDatasynchAtShopWS("Killing Session...");
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			try
			{
				MaintainDSyncSession(CreateSession: false, "ShopAuto", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				ProjectData.ClearProjectError();
			}
			try
			{
				WriteLogForAuotDatasynchAtShopWS("Enabling Auto Data Sync Timer...");
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				ProjectData.ClearProjectError();
			}
			tmrAutoDataSynchAtShopWS.Enabled = true;
			try
			{
				WriteLogForAuotDatasynchAtShopWS("Auto Data Sync Next Run: " + CBOCollectionDAL.GetServerDateTime().AddMilliseconds(tmrAutoDataSynchAtShopWS.Interval).ToString("dd/MMM/yyyy hh:mm:ss tt"));
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				ProjectData.ClearProjectError();
			}
			ProjectData.ClearProjectError();
		}
	}

	/// <summary>
	///  CR # 1335 download and execute data
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void bgAutoDownloadAtShopWS_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			Service service = new Service();
			WriteLogForAuotDatasynchAtShopWS("Checking Authorization...");
			string licenseKey = service.GetLicenseKey();
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(licenseKey.ToUpper(), systemConfigurationValue.ToUpper(), TextCompare: false) != 0)
			{
				throw new Exception("You are not Authorized to Sync the Data.");
			}
			string strSql = "select isnull(max(Exec_Seq_No),0) from tblDataLogReceivedForExecution where Shop_ID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			long maxTransferedID = 0L;
			int num = 0;
			short num2 = 1;
			bgAutoDownloadAtShopWS.ReportProgress(10, "Fetcing total number of datalog...");
			string empty = string.Empty;
			DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				maxTransferedID = Conversions.ToLong(dataRow[0]);
			}
			empty = service.GetDataLogCount(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, maxTransferedID, 0);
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
					bgAutoDownloadAtShopWS.ReportProgress(10, "Fetching Max Received ID...");
					dataRow = new DAL.DALReports().ReturnDataRow(strSql);
					if (dataRow != null)
					{
						maxTransferedID = Conversions.ToLong(dataRow[0]);
					}
					bgAutoDownloadAtShopWS.ReportProgress(10, "Downloading Datalog at Shop ( " + Conversions.ToString((int)num2) + " of " + empty + " ...");
					DataLog[] array2 = service.FetchDataLog(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, maxTransferedID, 0);
					num = array2.Length;
					num2 = checked((short)(num2 + 1));
					bgAutoDownloadAtShopWS.ReportProgress(10, "Saving Datalog at Shop...");
					if (array2.Length > 0)
					{
						new frmSychDataWCF().InsertDataLog(array2);
					}
				}
				while (num2 <= num3);
			}
			bgAutoDownloadAtShopWS.ReportProgress(10, "Executing at Shop...");
			new frmSychDataWCF().ExecuteData();
			bgAutoDownloadAtShopWS.ReportProgress(10, "C");
		}
		catch (SoapHeaderException ex3)
		{

			ProjectData.SetProjectError(ex3);
			SoapHeaderException ex4 = ex3;
			throw ex4;
		}
		catch (SoapException ex)
		{

			ProjectData.SetProjectError(ex);
			SoapException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
	}

	private void bgAutoUploadFromShopWS_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			Service service = new Service();
			WriteLogForAuotDatasynchAtShopWS("Checking Authorization...");
			string licenseKey = service.GetLicenseKey();
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(licenseKey.ToUpper(), systemConfigurationValue.ToUpper(), TextCompare: false) != 0)
			{
				throw new Exception("You are not Authorized to Sync the Data.");
			}
			bgAutoUploadFromShopWS.ReportProgress(10, "Preparing Data for HO...");
			new frmSychDataWCF().PrepareData();
			long num = 0L;
			bgAutoUploadFromShopWS.ReportProgress(10, "Fetcing Max trasferred id from HO...");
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
				bgAutoUploadFromShopWS.ReportProgress(10, "Making datalog objects for HO...");
				list = new frmSychDataWCF().PrepareDataLog(num);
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
						bgAutoUploadFromShopWS.ReportProgress(10, "Uploading Data to HO ( " + Conversions.ToString(num3) + " of " + Conversions.ToString(unchecked((int)num4)) + " ) " + Conversions.ToString(num2) + " / " + Conversions.ToString(list.Count) + "...");
						service.TransferDataLog(list2.ToArray());
						num5 = 0;
						list2.Clear();
						num3++;
					}
				}
			}
			if ((list2 != null && list2.Count > 0) ? true : false)
			{
				bgAutoUploadFromShopWS.ReportProgress(10, "Uploading Data to HO ( " + Conversions.ToString(num3) + " of " + Conversions.ToString((int)num4) + " ) " + Conversions.ToString(num2) + " / " + Conversions.ToString(list.Count) + "...");
				service.TransferDataLog(list2.ToArray());
				list2.Clear();
			}
			bgAutoUploadFromShopWS.ReportProgress(10, "C");
		}
		catch (SoapHeaderException ex5)
		{

			ProjectData.SetProjectError(ex5);
			SoapHeaderException ex6 = ex5;
			throw ex6;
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

	/// <summary>
	///  CR # 1335 this fuction is used to report progress of the back ground worker
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void bgAutoDownloadAtShopWS_ProgressChanged(object sender, ProgressChangedEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.UserState.ToString().ToUpper(), "C", TextCompare: false) == 0)
			{
				WriteLogForAuotDatasynchAtShopWS("Data Synch has been completed successfully  at shop!");
			}
			else
			{
				WriteLogForAuotDatasynchAtShopWS(e.UserState.ToString());
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void bgAutoUploadFromShopWS_ProgressChanged(object sender, ProgressChangedEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.UserState.ToString().ToUpper(), "C", TextCompare: false) == 0)
			{
				WriteLogForAuotDatasynchAtShopWS("Data has been successfully transferred to HO!!");
			}
			else
			{
				WriteLogForAuotDatasynchAtShopWS(e.UserState.ToString());
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	/// <summary>
	///  CR # 1335
	///  this function is used write every event of auto data synch in even log    ''' 
	///  </summary>
	/// <param name="Entery"></param>
	/// <remarks></remarks>
	private void WriteLogForAuotDatasynchAtShopWS(string Entery)
	{
		try
		{
			global::Utility.Utility.BuildEventLog("AutoDataSynchAtShopWS", Entery, SQLHelper.CON_STR);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public string MaintainDSyncSession(bool CreateSession, string StartedBy, string ShopCode, string IPAddress = "", string DBName = "", bool atRemote = false)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		string empty4 = string.Empty;
		string result;
		try
		{
			empty3 = Environment.MachineName;
			empty4 = Dns.GetHostByName(empty3).AddressList[0].ToString();
			if (CreateSession)
			{
				if (!atRemote)
				{
					empty = "EXEC usp_Dsync_SyncProcess 'Ins','" + StartedBy + "','" + ShopCode + "', '" + empty3 + "','" + empty4 + "'";
					goto IL_029c;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IPAddress, "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DBName, "", TextCompare: false) != 0))
				{
					empty = "EXEC [" + IPAddress + "]." + DBName + ".dbo.usp_Dsync_SyncProcess 'Ins','" + StartedBy + "','" + ShopCode + "', '" + empty3 + "','" + empty4 + "'";
					goto IL_029c;
				}
				result = string.Empty;
			}
			else
			{
				if (!atRemote)
				{
					empty = "EXEC usp_Dsync_SyncProcess 'Del','" + StartedBy + "','" + ShopCode + "', '" + empty3 + "','" + empty4 + "'";
					goto IL_029c;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IPAddress, "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DBName, "", TextCompare: false) != 0))
				{
					empty = "EXEC [" + IPAddress + "]." + DBName + ".dbo.usp_Dsync_SyncProcess 'Del','" + StartedBy + "','" + ShopCode + "', '" + empty3 + "','" + empty4 + "'";
					goto IL_029c;
				}
				result = string.Empty;
			}
			goto end_IL_001b;
			IL_029c:
			empty2 = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
			result = empty2;
			end_IL_001b:;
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

	/// <summary>
	///  CR # 1335 back ground worker raise this event after completeion
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void bgAutoUploadFromShopWS_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			if (!bgAutoDownloadAtShopWS.IsBusy)
			{
				bgAutoDataDeleteAtShopWS.RunWorkerAsync();
			}
			if (e.Error != null)
			{
				WriteLogForAuotDatasynchAtShopWS("Transfer to HO: Exception Type: " + e.Error.GetType().ToString() + " " + e.Error.Message);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void bgAutoDownloadAtShopWS_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			if (!bgAutoUploadFromShopWS.IsBusy)
			{
				bgAutoDataDeleteAtShopWS.RunWorkerAsync();
			}
			if (e.Error != null)
			{
				WriteLogForAuotDatasynchAtShopWS("Dwonload at Shop: Exception Type: " + e.Error.GetType().ToString() + " " + e.Error.Message);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	/// <summary>
	///  'CR # 1335, this back ground worker is used to clean old data from data synch related tables
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void BGWAutoDataDeleteAtShopWS_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			string commandText = "select Count(PK_ID) as ID from tbldatalog";
			long num = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
			if (num < 5000)
			{
				bgAutoDataDeleteAtShopWS.ReportProgress(10, "C");
				return;
			}
			Service service = new Service();
			long num2 = 0L;
			bgAutoDataDeleteAtShopWS.ReportProgress(10, "Fetcing Max trasferred id from HO...");
			num2 = service.GetMaxTransferedID(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			bgAutoDataDeleteAtShopWS.ReportProgress(10, "Deleting Data...");
			commandText = "exec usp_Dsync_DeleteLogs '" + Strings.Format(DateTime.Today.AddMonths(-1), "yyyy-MM-dd") + " 23:59:59.999', 0, 0, 'Shop'," + Conversions.ToString(num2);
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			bgAutoDataDeleteAtShopWS.ReportProgress(10, "C");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void bgAutoDataDeleteAtShopWS_ProgressChanged(object sender, ProgressChangedEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.UserState.ToString().ToUpper(), "C", TextCompare: false) == 0)
			{
				WriteLogForAuotDatasynchAtShopWS("Data Deletion has been successfully Completed at Shop!!");
			}
			else
			{
				WriteLogForAuotDatasynchAtShopWS(e.UserState.ToString());
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	/// <summary>
	///  CR # 1335 write error in event log if any
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void bgAutoDataDeleteAtShopWS_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		try
		{
			try
			{
				WriteLogForAuotDatasynchAtShopWS("Killing Session...");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			try
			{
				MaintainDSyncSession(CreateSession: false, "ShopAuto", ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			try
			{
				WriteLogForAuotDatasynchAtShopWS("Enabling Auto Data Sync Timer...");
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			tmrAutoDataSynchAtShopWS.Enabled = true;
			try
			{
				WriteLogForAuotDatasynchAtShopWS("Auto Data Sync Next Run: " + CBOCollectionDAL.GetServerDateTime().AddMilliseconds(tmrAutoDataSynchAtShopWS.Interval).ToString("dd/MMM/yyyy hh:mm:ss tt"));
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				ProjectData.ClearProjectError();
			}
			if (e.Error != null)
			{
				WriteLogForAuotDatasynchAtShopWS("Data Deletion at Shop: Exception Type: " + e.Error.GetType().ToString() + " " + e.Error.Message);
			}
		}
		catch (Exception ex9)
		{
			ProjectData.SetProjectError(ex9);
			Exception ex10 = ex9;
			ProjectData.ClearProjectError();
		}
	}

	private bool TerminalLicenseCheck()
	{
		//Discarded unreachable code: IL_00e3, IL_011a, IL_011c
		string text = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
		string strSql = "select isnull(convert(nvarchar(1000),DECRYPTBYPASSPHRASE('" + text + "',config_value)),99) as LoginValidation from tblrcmsconfiguration where config_Name = 'LoginValidation' ";
		DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
		if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(dataRow[0].ToString(), 1), "0", TextCompare: false) == 0)
		{
			return true;
		}
		dataRow = null;
		string originalComputerName = GetOriginalComputerName();
		string strSql2 = "Select computer_name from tblComputerList where computer_name = '" + originalComputerName + "' ";
		DataTable dataTable = new DAL.DALReports().GetDataTable(strSql2);
		if (dataTable != null)
		{
			if (dataTable.Rows.Count > 0)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private string GetOriginalComputerName()
	{
		string variable = "CLIENTNAME";
		string text = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrEmpty(text))
		{
			text = Environment.MachineName;
		}
		return text;
	}
}
