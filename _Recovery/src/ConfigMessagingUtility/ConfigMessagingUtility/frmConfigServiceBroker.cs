using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Management;
using System.Net;
using System.Runtime.CompilerServices;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using ConfigMessagingUtility.My;
using EncryptionClassLibrary.Encryption;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace ConfigMessagingUtility;

[DesignerGenerated]
public class frmConfigServiceBroker : Form
{
	public class SymmetricEncryption
	{
		public static string Encrypt(string strData, string strKey)
		{
			try
			{
				Symmetric symmetric = new Symmetric(Symmetric.Provider.Rijndael);
				Data key = new Data(strKey);
				Data data = symmetric.Encrypt(new Data(strData), key);
				return data.Hex.ToString();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}

		public static string Decrypt(string strEncryptedData, string strKey)
		{
			try
			{
				Symmetric symmetric = new Symmetric(Symmetric.Provider.Rijndael);
				Data key = new Data(strKey);
				Data data = new Data();
				data.Hex = strEncryptedData;
				Data data2 = symmetric.Decrypt(data, key);
				return data2.ToString();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("BtnConnect")]
	private Button _BtnConnect;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("BtnCreateShopLinkServer")]
	private Button _BtnCreateShopLinkServer;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("BtnCreateLinkServer")]
	private Button _BtnCreateLinkServer;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("BtnCreateQueue")]
	private Button _BtnCreateQueue;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lstComputer")]
	private ListBox _lstComputer;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lstShop")]
	private ListBox _lstShop;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("BtnCreateDatabaseOnShop")]
	private Button _BtnCreateDatabaseOnShop;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnDeletefromShop")]
	private Button _btnDeletefromShop;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnVarifyData")]
	private Button _btnVarifyData;

	private string SQLMaster;

	private string SQLCandela;

	private string SQLClient;

	private string SQLClientMaster;

	private string SQLScript;

	private string strSQL;

	private bool bConnected;

	private int intRShopLicense;

	public SqlConnection gConn;

	private string strServerFileLocation;

	private string strShopFileLocation;

	private const string USER_ID = "sa";

	private string PASSWORD;

	private frmDatePickerPOPup objPOPup;

	private string fileLoc;

	private int shopid;

	[field: AccessedThroughProperty("GroupBox1")]
	internal virtual GroupBox GroupBox1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label3")]
	internal virtual Label Label3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblShopsLicense")]
	internal virtual TextBox lblShopsLicense
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtDatabaseName")]
	internal virtual TextBox txtDatabaseName
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtServerName")]
	internal virtual TextBox txtServerName
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label2")]
	internal virtual Label Label2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label1")]
	internal virtual Label Label1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button BtnConnect
	{
		[CompilerGenerated]
		get
		{
			return _BtnConnect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = BtnConnect_Click;
			Button button = _BtnConnect;
			if (button != null)
			{
				button.Click -= value2;
			}
			_BtnConnect = value;
			button = _BtnConnect;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("tabConfigService")]
	internal virtual TabControl tabConfigService
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("tabPgConfigNewShop")]
	internal virtual TabPage tabPgConfigNewShop
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label13")]
	internal virtual Label Label13
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label12")]
	internal virtual Label Label12
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label11")]
	internal virtual Label Label11
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button BtnCreateShopLinkServer
	{
		[CompilerGenerated]
		get
		{
			return _BtnCreateShopLinkServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = BtnCreateShopLinkServer_Click;
			Button button = _BtnCreateShopLinkServer;
			if (button != null)
			{
				button.Click -= value2;
			}
			_BtnCreateShopLinkServer = value;
			button = _BtnCreateShopLinkServer;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button BtnCreateLinkServer
	{
		[CompilerGenerated]
		get
		{
			return _BtnCreateLinkServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = BtnCreateLinkServer_Click;
			Button button = _BtnCreateLinkServer;
			if (button != null)
			{
				button.Click -= value2;
			}
			_BtnCreateLinkServer = value;
			button = _BtnCreateLinkServer;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button BtnCreateQueue
	{
		[CompilerGenerated]
		get
		{
			return _BtnCreateQueue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = BtnCreateQueue_Click;
			Button button = _BtnCreateQueue;
			if (button != null)
			{
				button.Click -= value2;
			}
			_BtnCreateQueue = value;
			button = _BtnCreateQueue;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("txtSubscriberName")]
	internal virtual TextBox txtSubscriberName
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label7")]
	internal virtual Label Label7
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtPublicationName")]
	internal virtual TextBox txtPublicationName
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label6")]
	internal virtual Label Label6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual ListBox lstComputer
	{
		[CompilerGenerated]
		get
		{
			return _lstComputer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lstComputer_SelectedIndexChanged;
			ListBox listBox = _lstComputer;
			if (listBox != null)
			{
				listBox.SelectedIndexChanged -= value2;
			}
			_lstComputer = value;
			listBox = _lstComputer;
			if (listBox != null)
			{
				listBox.SelectedIndexChanged += value2;
			}
		}
	}

	[field: AccessedThroughProperty("Label5")]
	internal virtual Label Label5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual ListBox lstShop
	{
		[CompilerGenerated]
		get
		{
			return _lstShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lstShop_SelectedIndexChanged;
			ListBox listBox = _lstShop;
			if (listBox != null)
			{
				listBox.SelectedIndexChanged -= value2;
			}
			_lstShop = value;
			listBox = _lstShop;
			if (listBox != null)
			{
				listBox.SelectedIndexChanged += value2;
			}
		}
	}

	[field: AccessedThroughProperty("Label4")]
	internal virtual Label Label4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("tabPgConfigOldShop")]
	internal virtual TabPage tabPgConfigOldShop
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("GroupBox2")]
	internal virtual GroupBox GroupBox2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lblStatus")]
	internal virtual Label lblStatus
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Bar")]
	internal virtual ProgressBar Bar
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("GroupBox4")]
	internal virtual GroupBox GroupBox4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtPassword")]
	internal virtual TextBox txtPassword
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label15")]
	internal virtual Label Label15
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("txtUserName")]
	internal virtual TextBox txtUserName
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label10")]
	internal virtual Label Label10
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label8")]
	internal virtual Label Label8
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button BtnCreateDatabaseOnShop
	{
		[CompilerGenerated]
		get
		{
			return _BtnCreateDatabaseOnShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = BtnCreateDatabaseOnShop_Click;
			Button button = _BtnCreateDatabaseOnShop;
			if (button != null)
			{
				button.Click -= value2;
			}
			_BtnCreateDatabaseOnShop = value;
			button = _BtnCreateDatabaseOnShop;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("txtSubscriberReconfig")]
	internal virtual TextBox txtSubscriberReconfig
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("cmdStartReplication")]
	internal virtual Button cmdStartReplication
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("cmdCreateSnapShot1")]
	internal virtual Button cmdCreateSnapShot1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("cmdDeletePublication")]
	internal virtual Button cmdDeletePublication
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lstComputers")]
	internal virtual ListBox lstComputers
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label14")]
	internal virtual Label Label14
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("lstPublications")]
	internal virtual ListBox lstPublications
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label16")]
	internal virtual Label Label16
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button btnDelete
	{
		[CompilerGenerated]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnDelete_Click;
			Button button = _btnDelete;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnDelete = value;
			button = _btnDelete;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("lstOldShops")]
	internal virtual ListBox lstOldShops
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label17")]
	internal virtual Label Label17
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button btnDeletefromShop
	{
		[CompilerGenerated]
		get
		{
			return _btnDeletefromShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnDelete_Click;
			Button button = _btnDeletefromShop;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnDeletefromShop = value;
			button = _btnDeletefromShop;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("btnRestore")]
	internal virtual Button btnRestore
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label18")]
	internal virtual Label Label18
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("MtxtIP1")]
	internal virtual MaskedTextBox MtxtIP1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("GrpBoxIP")]
	internal virtual GroupBox GrpBoxIP
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("MtxtIP3")]
	internal virtual MaskedTextBox MtxtIP3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("MtxtIP2")]
	internal virtual MaskedTextBox MtxtIP2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label19")]
	internal virtual Label Label19
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label9")]
	internal virtual Label Label9
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button btnVarifyData
	{
		[CompilerGenerated]
		get
		{
			return _btnVarifyData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnVarifyData_Click;
			Button button = _btnVarifyData;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnVarifyData = value;
			button = _btnVarifyData;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("Label20")]
	internal virtual Label Label20
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("CmbListOfIPs")]
	internal virtual ComboBox CmbListOfIPs
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label21")]
	internal virtual Label Label21
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigMessagingUtility.frmConfigServiceBroker));
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.CmbListOfIPs = new System.Windows.Forms.ComboBox();
		this.GrpBoxIP = new System.Windows.Forms.GroupBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.MtxtIP3 = new System.Windows.Forms.MaskedTextBox();
		this.MtxtIP1 = new System.Windows.Forms.MaskedTextBox();
		this.MtxtIP2 = new System.Windows.Forms.MaskedTextBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.lblShopsLicense = new System.Windows.Forms.TextBox();
		this.txtDatabaseName = new System.Windows.Forms.TextBox();
		this.txtServerName = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.BtnConnect = new System.Windows.Forms.Button();
		this.tabConfigService = new System.Windows.Forms.TabControl();
		this.tabPgConfigNewShop = new System.Windows.Forms.TabPage();
		this.Label20 = new System.Windows.Forms.Label();
		this.btnRestore = new System.Windows.Forms.Button();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.BtnCreateDatabaseOnShop = new System.Windows.Forms.Button();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.btnVarifyData = new System.Windows.Forms.Button();
		this.BtnCreateShopLinkServer = new System.Windows.Forms.Button();
		this.BtnCreateLinkServer = new System.Windows.Forms.Button();
		this.BtnCreateQueue = new System.Windows.Forms.Button();
		this.txtSubscriberName = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtPublicationName = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.lstComputer = new System.Windows.Forms.ListBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.lstShop = new System.Windows.Forms.ListBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.tabPgConfigOldShop = new System.Windows.Forms.TabPage();
		this.btnDeletefromShop = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.lstOldShops = new System.Windows.Forms.ListBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lblStatus = new System.Windows.Forms.Label();
		this.Bar = new System.Windows.Forms.ProgressBar();
		this.txtSubscriberReconfig = new System.Windows.Forms.TextBox();
		this.cmdStartReplication = new System.Windows.Forms.Button();
		this.cmdCreateSnapShot1 = new System.Windows.Forms.Button();
		this.cmdDeletePublication = new System.Windows.Forms.Button();
		this.lstComputers = new System.Windows.Forms.ListBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.lstPublications = new System.Windows.Forms.ListBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.GroupBox1.SuspendLayout();
		this.GrpBoxIP.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.tabConfigService.SuspendLayout();
		this.tabPgConfigNewShop.SuspendLayout();
		this.tabPgConfigOldShop.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		base.SuspendLayout();
		this.GroupBox1.Controls.Add(this.Label21);
		this.GroupBox1.Controls.Add(this.CmbListOfIPs);
		this.GroupBox1.Controls.Add(this.GrpBoxIP);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.lblShopsLicense);
		this.GroupBox1.Controls.Add(this.txtDatabaseName);
		this.GroupBox1.Controls.Add(this.txtServerName);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.BtnConnect);
		this.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top;
		this.GroupBox1.Location = new System.Drawing.Point(0, 0);
		this.GroupBox1.Name = "GroupBox1";
		this.GroupBox1.Size = new System.Drawing.Size(725, 99);
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.Label21.AutoSize = true;
		this.Label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label21.Location = new System.Drawing.Point(6, 76);
		this.Label21.Name = "Label21";
		this.Label21.Size = new System.Drawing.Size(84, 13);
		this.Label21.TabIndex = 23;
		this.Label21.Text = "Select Server IP";
		this.CmbListOfIPs.FormattingEnabled = true;
		this.CmbListOfIPs.Location = new System.Drawing.Point(98, 71);
		this.CmbListOfIPs.Name = "CmbListOfIPs";
		this.CmbListOfIPs.Size = new System.Drawing.Size(145, 21);
		this.CmbListOfIPs.TabIndex = 22;
		this.GrpBoxIP.Controls.Add(this.Label19);
		this.GrpBoxIP.Controls.Add(this.MtxtIP3);
		this.GrpBoxIP.Controls.Add(this.MtxtIP1);
		this.GrpBoxIP.Controls.Add(this.MtxtIP2);
		this.GrpBoxIP.Location = new System.Drawing.Point(600, 38);
		this.GrpBoxIP.Name = "GrpBoxIP";
		this.GrpBoxIP.Size = new System.Drawing.Size(120, 25);
		this.GrpBoxIP.TabIndex = 8;
		this.GrpBoxIP.TabStop = false;
		this.GrpBoxIP.Text = "Server IP Address";
		this.GrpBoxIP.Visible = false;
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label19.ForeColor = System.Drawing.Color.Red;
		this.Label19.Location = new System.Drawing.Point(2, 19);
		this.Label19.Name = "Label19";
		this.Label19.Size = new System.Drawing.Size(13, 16);
		this.Label19.TabIndex = 10;
		this.Label19.Text = "*";
		this.MtxtIP3.Location = new System.Drawing.Point(16, 60);
		this.MtxtIP3.Margin = new System.Windows.Forms.Padding(0);
		this.MtxtIP3.Name = "MtxtIP3";
		this.MtxtIP3.Size = new System.Drawing.Size(100, 20);
		this.MtxtIP3.TabIndex = 9;
		this.MtxtIP3.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
		this.MtxtIP1.Location = new System.Drawing.Point(16, 16);
		this.MtxtIP1.Margin = new System.Windows.Forms.Padding(0);
		this.MtxtIP1.Name = "MtxtIP1";
		this.MtxtIP1.Size = new System.Drawing.Size(100, 20);
		this.MtxtIP1.TabIndex = 9;
		this.MtxtIP1.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
		this.MtxtIP2.Location = new System.Drawing.Point(16, 38);
		this.MtxtIP2.Margin = new System.Windows.Forms.Padding(0);
		this.MtxtIP2.Name = "MtxtIP2";
		this.MtxtIP2.Size = new System.Drawing.Size(100, 20);
		this.MtxtIP2.TabIndex = 9;
		this.MtxtIP2.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
		this.GroupBox4.Controls.Add(this.txtPassword);
		this.GroupBox4.Controls.Add(this.Label15);
		this.GroupBox4.Controls.Add(this.txtUserName);
		this.GroupBox4.Controls.Add(this.Label10);
		this.GroupBox4.Location = new System.Drawing.Point(251, 40);
		this.GroupBox4.Name = "GroupBox4";
		this.GroupBox4.Size = new System.Drawing.Size(343, 20);
		this.GroupBox4.TabIndex = 7;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Server Windows User Name && Password";
		this.GroupBox4.Visible = false;
		this.txtPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.txtPassword.Location = new System.Drawing.Point(240, 19);
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.PasswordChar = '*';
		this.txtPassword.Size = new System.Drawing.Size(96, 20);
		this.txtPassword.TabIndex = 3;
		this.Label15.AutoSize = true;
		this.Label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label15.Location = new System.Drawing.Point(181, 22);
		this.Label15.Name = "Label15";
		this.Label15.Size = new System.Drawing.Size(53, 13);
		this.Label15.TabIndex = 2;
		this.Label15.Text = "Password";
		this.txtUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.txtUserName.Location = new System.Drawing.Point(72, 19);
		this.txtUserName.Name = "txtUserName";
		this.txtUserName.Size = new System.Drawing.Size(98, 20);
		this.txtUserName.TabIndex = 1;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label10.Location = new System.Drawing.Point(6, 22);
		this.Label10.Name = "Label10";
		this.Label10.Size = new System.Drawing.Size(60, 13);
		this.Label10.TabIndex = 0;
		this.Label10.Text = "User Name";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.Location = new System.Drawing.Point(352, 20);
		this.Label3.Name = "Label3";
		this.Label3.Size = new System.Drawing.Size(126, 13);
		this.Label3.TabIndex = 5;
		this.Label3.Text = "Replicated Shop License";
		this.lblShopsLicense.Enabled = false;
		this.lblShopsLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.lblShopsLicense.Location = new System.Drawing.Point(484, 17);
		this.lblShopsLicense.Name = "lblShopsLicense";
		this.lblShopsLicense.Size = new System.Drawing.Size(103, 20);
		this.lblShopsLicense.TabIndex = 6;
		this.lblShopsLicense.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtDatabaseName.Location = new System.Drawing.Point(98, 44);
		this.txtDatabaseName.Name = "txtDatabaseName";
		this.txtDatabaseName.ReadOnly = true;
		this.txtDatabaseName.Size = new System.Drawing.Size(147, 20);
		this.txtDatabaseName.TabIndex = 4;
		this.txtServerName.Location = new System.Drawing.Point(98, 17);
		this.txtServerName.Name = "txtServerName";
		this.txtServerName.ReadOnly = true;
		this.txtServerName.Size = new System.Drawing.Size(147, 20);
		this.txtServerName.TabIndex = 1;
		this.Label2.AutoSize = true;
		this.Label2.Location = new System.Drawing.Point(6, 47);
		this.Label2.Name = "Label2";
		this.Label2.Size = new System.Drawing.Size(53, 13);
		this.Label2.TabIndex = 3;
		this.Label2.Text = "Database";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.Location = new System.Drawing.Point(6, 20);
		this.Label1.Name = "Label1";
		this.Label1.Size = new System.Drawing.Size(38, 13);
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Server";
		this.BtnConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.BtnConnect.Location = new System.Drawing.Point(246, 15);
		this.BtnConnect.Name = "BtnConnect";
		this.BtnConnect.Size = new System.Drawing.Size(82, 23);
		this.BtnConnect.TabIndex = 2;
		this.BtnConnect.Text = "Connect";
		this.BtnConnect.UseVisualStyleBackColor = true;
		this.tabConfigService.Controls.Add(this.tabPgConfigNewShop);
		this.tabConfigService.Controls.Add(this.tabPgConfigOldShop);
		this.tabConfigService.Dock = System.Windows.Forms.DockStyle.Top;
		this.tabConfigService.Enabled = false;
		this.tabConfigService.Location = new System.Drawing.Point(0, 99);
		this.tabConfigService.Name = "tabConfigService";
		this.tabConfigService.SelectedIndex = 0;
		this.tabConfigService.Size = new System.Drawing.Size(725, 372);
		this.tabConfigService.TabIndex = 1;
		this.tabPgConfigNewShop.Controls.Add(this.Label20);
		this.tabPgConfigNewShop.Controls.Add(this.btnRestore);
		this.tabPgConfigNewShop.Controls.Add(this.Label18);
		this.tabPgConfigNewShop.Controls.Add(this.Label8);
		this.tabPgConfigNewShop.Controls.Add(this.BtnCreateDatabaseOnShop);
		this.tabPgConfigNewShop.Controls.Add(this.Label9);
		this.tabPgConfigNewShop.Controls.Add(this.Label13);
		this.tabPgConfigNewShop.Controls.Add(this.Label12);
		this.tabPgConfigNewShop.Controls.Add(this.Label11);
		this.tabPgConfigNewShop.Controls.Add(this.btnVarifyData);
		this.tabPgConfigNewShop.Controls.Add(this.BtnCreateShopLinkServer);
		this.tabPgConfigNewShop.Controls.Add(this.BtnCreateLinkServer);
		this.tabPgConfigNewShop.Controls.Add(this.BtnCreateQueue);
		this.tabPgConfigNewShop.Controls.Add(this.txtSubscriberName);
		this.tabPgConfigNewShop.Controls.Add(this.Label7);
		this.tabPgConfigNewShop.Controls.Add(this.txtPublicationName);
		this.tabPgConfigNewShop.Controls.Add(this.Label6);
		this.tabPgConfigNewShop.Controls.Add(this.lstComputer);
		this.tabPgConfigNewShop.Controls.Add(this.Label5);
		this.tabPgConfigNewShop.Controls.Add(this.lstShop);
		this.tabPgConfigNewShop.Controls.Add(this.Label4);
		this.tabPgConfigNewShop.ForeColor = System.Drawing.Color.Black;
		this.tabPgConfigNewShop.Location = new System.Drawing.Point(4, 22);
		this.tabPgConfigNewShop.Name = "tabPgConfigNewShop";
		this.tabPgConfigNewShop.Padding = new System.Windows.Forms.Padding(3);
		this.tabPgConfigNewShop.Size = new System.Drawing.Size(717, 346);
		this.tabPgConfigNewShop.TabIndex = 0;
		this.tabPgConfigNewShop.Text = " Configure Shop";
		this.tabPgConfigNewShop.UseVisualStyleBackColor = true;
		this.Label20.AutoSize = true;
		this.Label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label20.ForeColor = System.Drawing.Color.Red;
		this.Label20.Location = new System.Drawing.Point(613, 13);
		this.Label20.Name = "Label20";
		this.Label20.Size = new System.Drawing.Size(109, 224);
		this.Label20.TabIndex = 21;
		this.Label20.Text = "Please \r\nstop \r\nall \r\ntransactions\r\nand\r\nconfigurations \r\non \r\ncandela \r\nat \r\nHO \r\nduring \r\nshop\r\ncreation \r\nprocess.";
		this.btnRestore.Enabled = false;
		this.btnRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnRestore.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnRestore.Location = new System.Drawing.Point(108, 185);
		this.btnRestore.Name = "btnRestore";
		this.btnRestore.Size = new System.Drawing.Size(505, 30);
		this.btnRestore.TabIndex = 20;
		this.btnRestore.Text = "Restore Database At Shop";
		this.btnRestore.UseVisualStyleBackColor = true;
		this.Label18.AutoSize = true;
		this.Label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label18.Location = new System.Drawing.Point(51, 278);
		this.Label18.Name = "Label18";
		this.Label18.Size = new System.Drawing.Size(44, 13);
		this.Label18.TabIndex = 19;
		this.Label18.Text = "Step 4";
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label8.Location = new System.Drawing.Point(51, 194);
		this.Label8.Name = "Label8";
		this.Label8.Size = new System.Drawing.Size(44, 13);
		this.Label8.TabIndex = 15;
		this.Label8.Text = "Step 1";
		this.BtnCreateDatabaseOnShop.Enabled = false;
		this.BtnCreateDatabaseOnShop.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BtnCreateDatabaseOnShop.Location = new System.Drawing.Point(108, 269);
		this.BtnCreateDatabaseOnShop.Name = "BtnCreateDatabaseOnShop";
		this.BtnCreateDatabaseOnShop.Size = new System.Drawing.Size(506, 30);
		this.BtnCreateDatabaseOnShop.TabIndex = 16;
		this.BtnCreateDatabaseOnShop.Text = "Transfer Initial Data for shop";
		this.BtnCreateDatabaseOnShop.UseVisualStyleBackColor = true;
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label9.Location = new System.Drawing.Point(327, 317);
		this.Label9.Name = "Label9";
		this.Label9.Size = new System.Drawing.Size(44, 13);
		this.Label9.TabIndex = 13;
		this.Label9.Text = "Step 6";
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label13.Location = new System.Drawing.Point(50, 317);
		this.Label13.Name = "Label13";
		this.Label13.Size = new System.Drawing.Size(44, 13);
		this.Label13.TabIndex = 13;
		this.Label13.Text = "Step 5";
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label12.Location = new System.Drawing.Point(327, 238);
		this.Label12.Name = "Label12";
		this.Label12.Size = new System.Drawing.Size(44, 13);
		this.Label12.TabIndex = 10;
		this.Label12.Text = "Step 3";
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label11.Location = new System.Drawing.Point(50, 236);
		this.Label11.Name = "Label11";
		this.Label11.Size = new System.Drawing.Size(44, 13);
		this.Label11.TabIndex = 8;
		this.Label11.Text = "Step 2";
		this.btnVarifyData.Enabled = false;
		this.btnVarifyData.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnVarifyData.Location = new System.Drawing.Point(393, 308);
		this.btnVarifyData.Name = "btnVarifyData";
		this.btnVarifyData.Size = new System.Drawing.Size(221, 30);
		this.btnVarifyData.TabIndex = 11;
		this.btnVarifyData.Text = "Verify Data";
		this.btnVarifyData.UseVisualStyleBackColor = true;
		this.BtnCreateShopLinkServer.Enabled = false;
		this.BtnCreateShopLinkServer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BtnCreateShopLinkServer.Location = new System.Drawing.Point(393, 227);
		this.BtnCreateShopLinkServer.Name = "BtnCreateShopLinkServer";
		this.BtnCreateShopLinkServer.Size = new System.Drawing.Size(221, 30);
		this.BtnCreateShopLinkServer.TabIndex = 11;
		this.BtnCreateShopLinkServer.Text = "Create Shop Linked Server";
		this.BtnCreateShopLinkServer.UseVisualStyleBackColor = true;
		this.BtnCreateLinkServer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BtnCreateLinkServer.Location = new System.Drawing.Point(108, 227);
		this.BtnCreateLinkServer.Name = "BtnCreateLinkServer";
		this.BtnCreateLinkServer.Size = new System.Drawing.Size(204, 30);
		this.BtnCreateLinkServer.TabIndex = 9;
		this.BtnCreateLinkServer.Text = "Create HO Linked Server ";
		this.BtnCreateLinkServer.UseVisualStyleBackColor = true;
		this.BtnCreateQueue.Enabled = false;
		this.BtnCreateQueue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BtnCreateQueue.Location = new System.Drawing.Point(108, 308);
		this.BtnCreateQueue.Name = "BtnCreateQueue";
		this.BtnCreateQueue.Size = new System.Drawing.Size(205, 30);
		this.BtnCreateQueue.TabIndex = 14;
		this.BtnCreateQueue.Text = "Prepare Database";
		this.BtnCreateQueue.UseVisualStyleBackColor = true;
		this.txtSubscriberName.Location = new System.Drawing.Point(430, 154);
		this.txtSubscriberName.Name = "txtSubscriberName";
		this.txtSubscriberName.Size = new System.Drawing.Size(183, 20);
		this.txtSubscriberName.TabIndex = 7;
		this.Label7.AutoSize = true;
		this.Label7.Location = new System.Drawing.Point(318, 154);
		this.Label7.Name = "Label7";
		this.Label7.Size = new System.Drawing.Size(69, 13);
		this.Label7.TabIndex = 6;
		this.Label7.Text = "Server Name";
		this.txtPublicationName.Location = new System.Drawing.Point(108, 151);
		this.txtPublicationName.Name = "txtPublicationName";
		this.txtPublicationName.Size = new System.Drawing.Size(183, 20);
		this.txtPublicationName.TabIndex = 5;
		this.Label6.AutoSize = true;
		this.Label6.Location = new System.Drawing.Point(9, 153);
		this.Label6.Name = "Label6";
		this.Label6.Size = new System.Drawing.Size(90, 13);
		this.Label6.TabIndex = 4;
		this.Label6.Text = "Publication Name";
		this.lstComputer.FormattingEnabled = true;
		this.lstComputer.Location = new System.Drawing.Point(430, 13);
		this.lstComputer.Name = "lstComputer";
		this.lstComputer.Size = new System.Drawing.Size(183, 134);
		this.lstComputer.TabIndex = 3;
		this.Label5.AutoSize = true;
		this.Label5.Location = new System.Drawing.Point(318, 13);
		this.Label5.Name = "Label5";
		this.Label5.Size = new System.Drawing.Size(107, 13);
		this.Label5.TabIndex = 2;
		this.Label5.Text = "Shop Instance Name";
		this.lstShop.FormattingEnabled = true;
		this.lstShop.Location = new System.Drawing.Point(108, 13);
		this.lstShop.Name = "lstShop";
		this.lstShop.Size = new System.Drawing.Size(183, 134);
		this.lstShop.TabIndex = 1;
		this.Label4.AutoSize = true;
		this.Label4.Location = new System.Drawing.Point(9, 13);
		this.Label4.Name = "Label4";
		this.Label4.Size = new System.Drawing.Size(86, 13);
		this.Label4.TabIndex = 0;
		this.Label4.Text = "Replicated Shop";
		this.tabPgConfigOldShop.Controls.Add(this.btnDeletefromShop);
		this.tabPgConfigOldShop.Controls.Add(this.btnDelete);
		this.tabPgConfigOldShop.Controls.Add(this.lstOldShops);
		this.tabPgConfigOldShop.Controls.Add(this.Label17);
		this.tabPgConfigOldShop.Location = new System.Drawing.Point(4, 22);
		this.tabPgConfigOldShop.Name = "tabPgConfigOldShop";
		this.tabPgConfigOldShop.Padding = new System.Windows.Forms.Padding(3);
		this.tabPgConfigOldShop.Size = new System.Drawing.Size(717, 346);
		this.tabPgConfigOldShop.TabIndex = 1;
		this.tabPgConfigOldShop.Text = "Re-configure old shop";
		this.tabPgConfigOldShop.UseVisualStyleBackColor = true;
		this.btnDeletefromShop.Location = new System.Drawing.Point(9, 207);
		this.btnDeletefromShop.Name = "btnDeletefromShop";
		this.btnDeletefromShop.Size = new System.Drawing.Size(183, 25);
		this.btnDeletefromShop.TabIndex = 11;
		this.btnDeletefromShop.Text = "Delete publication from shop";
		this.btnDeletefromShop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnDeletefromShop.UseVisualStyleBackColor = true;
		this.btnDeletefromShop.Visible = false;
		this.btnDelete.Location = new System.Drawing.Point(9, 176);
		this.btnDelete.Name = "btnDelete";
		this.btnDelete.Size = new System.Drawing.Size(183, 25);
		this.btnDelete.TabIndex = 11;
		this.btnDelete.Text = "Delete publication from HO";
		this.btnDelete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnDelete.UseVisualStyleBackColor = true;
		this.lstOldShops.FormattingEnabled = true;
		this.lstOldShops.Location = new System.Drawing.Point(9, 23);
		this.lstOldShops.Name = "lstOldShops";
		this.lstOldShops.Size = new System.Drawing.Size(183, 147);
		this.lstOldShops.TabIndex = 10;
		this.Label17.AutoSize = true;
		this.Label17.Location = new System.Drawing.Point(5, 7);
		this.Label17.Name = "Label17";
		this.Label17.Size = new System.Drawing.Size(91, 13);
		this.Label17.TabIndex = 9;
		this.Label17.Text = "Replicated Shops";
		this.GroupBox2.Controls.Add(this.lblStatus);
		this.GroupBox2.Controls.Add(this.Bar);
		this.GroupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.GroupBox2.Location = new System.Drawing.Point(0, 477);
		this.GroupBox2.Name = "GroupBox2";
		this.GroupBox2.Size = new System.Drawing.Size(725, 76);
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.lblStatus.AutoSize = true;
		this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblStatus.Location = new System.Drawing.Point(10, 51);
		this.lblStatus.Name = "lblStatus";
		this.lblStatus.Size = new System.Drawing.Size(51, 13);
		this.lblStatus.TabIndex = 1;
		this.lblStatus.Text = "Status :";
		this.Bar.Location = new System.Drawing.Point(13, 20);
		this.Bar.Name = "Bar";
		this.Bar.Size = new System.Drawing.Size(605, 23);
		this.Bar.TabIndex = 0;
		this.txtSubscriberReconfig.Location = new System.Drawing.Point(431, 165);
		this.txtSubscriberReconfig.Name = "txtSubscriberReconfig";
		this.txtSubscriberReconfig.Size = new System.Drawing.Size(183, 20);
		this.txtSubscriberReconfig.TabIndex = 14;
		this.cmdStartReplication.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.cmdStartReplication.Location = new System.Drawing.Point(108, 245);
		this.cmdStartReplication.Name = "cmdStartReplication";
		this.cmdStartReplication.Size = new System.Drawing.Size(505, 30);
		this.cmdStartReplication.TabIndex = 15;
		this.cmdStartReplication.Text = "Start Replication";
		this.cmdStartReplication.UseVisualStyleBackColor = true;
		this.cmdCreateSnapShot1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.cmdCreateSnapShot1.Location = new System.Drawing.Point(108, 211);
		this.cmdCreateSnapShot1.Name = "cmdCreateSnapShot1";
		this.cmdCreateSnapShot1.Size = new System.Drawing.Size(505, 30);
		this.cmdCreateSnapShot1.TabIndex = 14;
		this.cmdCreateSnapShot1.Text = "Create SnapShot";
		this.cmdCreateSnapShot1.UseVisualStyleBackColor = true;
		this.cmdDeletePublication.Location = new System.Drawing.Point(108, 162);
		this.cmdDeletePublication.Name = "cmdDeletePublication";
		this.cmdDeletePublication.Size = new System.Drawing.Size(183, 25);
		this.cmdDeletePublication.TabIndex = 8;
		this.cmdDeletePublication.Text = "Delete selected publication";
		this.cmdDeletePublication.UseVisualStyleBackColor = true;
		this.lstComputers.FormattingEnabled = true;
		this.lstComputers.Location = new System.Drawing.Point(431, 13);
		this.lstComputers.Name = "lstComputers";
		this.lstComputers.Size = new System.Drawing.Size(183, 147);
		this.lstComputers.TabIndex = 7;
		this.Label14.AutoSize = true;
		this.Label14.Location = new System.Drawing.Point(327, 13);
		this.Label14.Name = "Label14";
		this.Label14.Size = new System.Drawing.Size(88, 13);
		this.Label14.TabIndex = 6;
		this.Label14.Text = "Subscriber Name";
		this.lstPublications.FormattingEnabled = true;
		this.lstPublications.Location = new System.Drawing.Point(108, 13);
		this.lstPublications.Name = "lstPublications";
		this.lstPublications.Size = new System.Drawing.Size(183, 147);
		this.lstPublications.TabIndex = 5;
		this.Label16.AutoSize = true;
		this.Label16.Location = new System.Drawing.Point(19, 13);
		this.Label16.Name = "Label16";
		this.Label16.Size = new System.Drawing.Size(59, 13);
		this.Label16.TabIndex = 4;
		this.Label16.Text = "Publication";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(725, 553);
		base.Controls.Add(this.GroupBox2);
		base.Controls.Add(this.tabConfigService);
		base.Controls.Add(this.GroupBox1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "frmConfigServiceBroker";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Configure Data Transfer";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GrpBoxIP.ResumeLayout(false);
		this.GrpBoxIP.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.tabConfigService.ResumeLayout(false);
		this.tabPgConfigNewShop.ResumeLayout(false);
		this.tabPgConfigNewShop.PerformLayout();
		this.tabPgConfigOldShop.ResumeLayout(false);
		this.tabPgConfigOldShop.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		base.ResumeLayout(false);
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	public frmConfigServiceBroker()
	{
		base.FormClosed += frmConfigServiceBroker_FormClosed;
		base.Load += frmConfigServiceBroker_Load;
		SQLMaster = string.Empty;
		SQLCandela = string.Empty;
		SQLClient = string.Empty;
		SQLClientMaster = string.Empty;
		gConn = new SqlConnection();
		objPOPup = new frmDatePickerPOPup();
		fileLoc = string.Empty;
		InitializeComponent();
		string cON_STR = SQLHelper.CON_STR;
		if (!cON_STR.Contains("Data Source"))
		{
			cON_STR = SymmetricEncryption.Decrypt(cON_STR, "f");
			SQLHelper.CON_STR = cON_STR;
		}
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		try
		{
			sqlConnection.Open();
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (ex2.ErrorCode == -2146232060)
			{
				MessageBox.Show("An error has occurred while establishing connection \r\n with the server", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
				ProjectData.EndApp();
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection = null;
		}
	}

	public string funReadConnStingFile()
	{
		string text;
		string text2;
		if (!SQLHelper.CON_STR_Test.Contains("Data Source"))
		{
			text = SymmetricEncryption.Decrypt(ConfigurationManager.AppSettings["StrUserName"].ToString(), "f");
			text2 = SymmetricEncryption.Decrypt(ConfigurationManager.AppSettings["StrPassword"].ToString(), "f");
		}
		else
		{
			text = ConfigurationManager.AppSettings["StrUserName"].ToString();
			text2 = ConfigurationManager.AppSettings["StrPassword"].ToString();
		}
		string text3 = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
		string text4 = ConfigurationManager.AppSettings["strDBName"].ToString();
		return ("Password=" + text2 + ";Persist Security Info=True;User ID=" + text + ";Initial Catalog=" + text4 + ";Data Source=" + text3) ?? "";
	}

	private void SetStatusMessage(string MessageContext)
	{
		lblStatus.Text = "Status: " + MessageContext;
	}

	private string GetCandelaConnectionString()
	{
		string text;
		string text2;
		if (!SQLHelper.CON_STR_Test.Contains("Data Source"))
		{
			text = SymmetricEncryption.Decrypt(ConfigurationManager.AppSettings["StrUserName"].ToString(), "f");
			text2 = SymmetricEncryption.Decrypt(ConfigurationManager.AppSettings["StrPassword"].ToString(), "f");
		}
		else
		{
			text = ConfigurationManager.AppSettings["StrUserName"].ToString();
			text2 = ConfigurationManager.AppSettings["StrPassword"].ToString();
		}
		string text3 = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
		string text4 = ConfigurationManager.AppSettings["strDBName"].ToString();
		return ("Data Source=" + text3 + ";Initial Catalog=" + text4 + ";Persist Security Info=True;User ID=" + text + ";Password=" + text2) ?? "";
	}

	private string GetMasterConnectionString()
	{
		string text;
		string text2;
		if (!SQLHelper.CON_STR_Test.Contains("Data Source"))
		{
			text = SymmetricEncryption.Decrypt(ConfigurationManager.AppSettings["StrUserName"].ToString(), "f");
			text2 = SymmetricEncryption.Decrypt(ConfigurationManager.AppSettings["StrPassword"].ToString(), "f");
		}
		else
		{
			text = ConfigurationManager.AppSettings["StrUserName"].ToString();
			text2 = ConfigurationManager.AppSettings["StrPassword"].ToString();
		}
		string text3 = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
		string text4 = ConfigurationManager.AppSettings["strDBName"].ToString();
		return ("Data Source=" + text3 + ";Initial Catalog=Master;Persist Security Info=True;User ID=" + text + ";Password=" + text2) ?? "";
	}

	private string GetClientConnectionString(string Condition)
	{
		string text = "";
		string text2;
		string text3;
		if (!SQLHelper.CON_STR_Test.Contains("Data Source"))
		{
			text2 = SymmetricEncryption.Decrypt(ConfigurationManager.AppSettings["StrUserName"].ToString(), "f");
			text3 = SymmetricEncryption.Decrypt(ConfigurationManager.AppSettings["StrPassword"].ToString(), "f");
		}
		else
		{
			text2 = ConfigurationManager.AppSettings["StrUserName"].ToString();
			text3 = ConfigurationManager.AppSettings["StrPassword"].ToString();
		}
		string text4 = txtSubscriberName.Text;
		text = ((Operators.CompareString(Condition, "Master", TextCompare: false) == 0) ? "Master" : ConfigurationManager.AppSettings["strDBName"].ToString());
		return ("Data Source=" + text4 + ";Initial Catalog=" + text + ";Persist Security Info=True;User ID=" + text2 + ";Password=" + text3) ?? "";
	}

	private bool ConnectToServer(string strServerName, string strUserName, string strpassword, bool blnWindowsAuth = false)
	{
		try
		{
			SQLCandela = GetCandelaConnectionString();
			SQLMaster = GetMasterConnectionString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			bool flag = false;
			throw ex2;
		}
		return true;
	}

	private bool ConnectToShopServer(string strServerName, string strUserName, string strpassword, bool blnWindowsAuth = false)
	{
		try
		{
			SQLClient = GetClientConnectionString("Database");
			SQLClientMaster = GetClientConnectionString("Master");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			bool flag = false;
			throw ex2;
		}
		return true;
	}

	private void GetNetworkServerList(ListBox lstName)
	{
		if (!bConnected)
		{
			return;
		}
		string commandText;
		try
		{
			commandText = "sp_configure 'show advanced options', 1";
			SQLHelper.ExecuteNonQuery(SQLMaster, CommandType.Text, commandText, null);
			commandText = "RECONFIGURE";
			SQLHelper.ExecuteNonQuery(SQLMaster, CommandType.Text, commandText, null);
			commandText = "sp_configure 'xp_cmdshell', 1";
			SQLHelper.ExecuteNonQuery(SQLMaster, CommandType.Text, commandText, null);
			commandText = "RECONFIGURE";
			SQLHelper.ExecuteNonQuery(SQLMaster, CommandType.Text, commandText, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			commandText = "sp_configure 'show advanced options', 1";
			SQLHelper.ExecuteNonQuery(SQLMaster, CommandType.Text, commandText, null);
			commandText = "RECONFIGURE WITH OVERRIDE";
			SQLHelper.ExecuteNonQuery(SQLMaster, CommandType.Text, commandText, null);
			commandText = "sp_configure 'xp_cmdshell', 1";
			SQLHelper.ExecuteNonQuery(SQLMaster, CommandType.Text, commandText, null);
			commandText = "RECONFIGURE WITH OVERRIDE";
			SQLHelper.ExecuteNonQuery(SQLMaster, CommandType.Text, commandText, null);
			ProjectData.ClearProjectError();
		}
		commandText = "SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ListLocalServers]') AND type in (N'P', N'PC')";
		DataRow dataRow = SQLHelper.GetDataRow(commandText);
		if (dataRow == null)
		{
			commandText = "CREATE PROCEDURE dbo.ListLocalServers \n";
			commandText += "AS\n";
			commandText += "BEGIN\n";
			commandText += "    SET NOCOUNT ON\n";
			commandText += "    CREATE TABLE #servers(sname VARCHAR(255))\n";
			commandText += "    INSERT #servers EXEC master..XP_CMDShell 'OSQL -L'\n";
			commandText += "   -- play with ISQL -L too, results differ slightly\n";
			commandText += "    DELETE #servers WHERE sname='Servers:'\n";
			commandText += "    SELECT LTRIM(sname) FROM #servers WHERE sname != 'NULL'\n";
			commandText += "    DROP TABLE #servers\n";
			commandText += "End";
			SqlCommand sqlCommand = new SqlCommand(commandText, gConn);
			sqlCommand.ExecuteNonQuery();
		}
		commandText = "Exec ListLocalServers";
		DataTable dataTable = SQLHelper.GetDataTable(commandText);
		if (dataTable.Rows.Count <= 0)
		{
			return;
		}
		lstName.Items.Clear();
		foreach (DataRow row in dataTable.Rows)
		{
			if (Operators.CompareString(row[0].ToString(), "(local)", TextCompare: false) != 0)
			{
				lstName.Items.Add(row[0].ToString());
				Application.DoEvents();
			}
		}
	}

	private long GetListIndex(ref ListBox ListBoxName, string ListItem)
	{
		checked
		{
			long result = default(long);
			try
			{
				long num = ListBoxName.Items.Count - 1;
				for (long num2 = 0L; num2 <= num; num2++)
				{
					if (Operators.ConditionalCompareObjectEqual(ListBoxName.Items[(int)num2], ListItem, TextCompare: false))
					{
						result = num2;
						return result;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox(Information.Err().Description, MsgBoxStyle.Critical, "Error");
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private void GetShopList(ref ListBox ListName)
	{
		try
		{
			string strSql = "SELECT shop_id, shop_code,shop_name FROM tblDefShops  where IsReplecatedShop = 0 and isnull(IsDisableDataSync, 0) = 0 and  closing_date is null ";
			DataTable dataTable = SQLHelper.GetDataTable(strSql);
			ListName.DisplayMember = "shop_name";
			ListName.ValueMember = "shop_code";
			ListName.DataSource = dataTable;
			strSql = "SELECT shop_id, shop_code,shop_name FROM tblDefShops   where IsReplecatedShop = 1 and closing_date is null";
			DataTable dataTable2 = SQLHelper.GetDataTable(strSql);
			lstOldShops.DisplayMember = "shop_name";
			lstOldShops.ValueMember = "shop_code";
			lstOldShops.DataSource = dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void proDisplayReplicatedShopLicense()
	{
		try
		{
			string strSql = "SELECT config_no, config_name, config_value From tblRCMSConfiguration WHERE (config_name = 'replicated_shop_license')";
			DataRow dataRow = SQLHelper.GetDataRow(strSql);
			if (dataRow != null)
			{
				string text = dataRow["config_value"].ToString();
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					text = SymmetricEncryption.Decrypt(text, "f");
					intRShopLicense = checked((int)Math.Round(Conversion.Val(text)));
					lblShopsLicense.Text = Conversions.ToString(Conversion.Val(text));
				}
				else
				{
					lblShopsLicense.Text = Conversions.ToString(0);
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

	public bool isReplicationAllowed()
	{
		try
		{
			string strSql = "SELECT config_no, config_name, config_value From tblRCMSConfiguration WHERE (config_name = 'replicated_shop_license')";
			DataRow dataRow = SQLHelper.GetDataRow(strSql);
			int num = 0;
			int num2 = 0;
			strSql = " select count(shop_id) from tbldefshops where isreplecatedshop =1  and  closing_date is null";
			num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql.ToString(), null));
			if (dataRow != null)
			{
				string text = dataRow["config_value"].ToString();
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					text = SymmetricEncryption.Decrypt(text, "f");
					num = checked((int)Math.Round(Conversion.Val(text)));
					if (num2 < num)
					{
						return true;
					}
					return false;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	public bool isUnregisteredCandela()
	{
		try
		{
			string text = "SELECT config_value From tblRCMSConfiguration WHERE (config_name = 'CANDELA_ID2')";
			string strEncryptedData = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null));
			strEncryptedData = SymmetricEncryption.Decrypt(strEncryptedData, "f");
			text = "SELECT config_value From tblRCMSConfiguration WHERE (config_name = 'CANDELA_ID3')";
			string left = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null));
			if (Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(strEncryptedData, "", TextCompare: false) != 0, Operators.CompareString(left, strEncryptedData, TextCompare: false) == 0, false)))
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetDataTable(string strSql, SqlTransaction trans = null, CommandType cmdtype = CommandType.Text)
	{
		SqlConnection sqlConnection = ((trans != null) ? trans.Connection : new SqlConnection(SQLHelper.CON_STR));
		SqlCommand sqlCommand = new SqlCommand(strSql);
		sqlCommand.CommandType = cmdtype;
		try
		{
			sqlCommand.CommandTimeout = 9000;
			sqlCommand.Connection = sqlConnection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = sqlCommand;
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
			if (trans == null)
			{
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
				sqlConnection.Dispose();
			}
		}
	}

	private void FillListOfReplicateTable()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Application.DoEvents();
			stringBuilder.AppendLine("if (select Count(*) from tbllistofreplicatedtables) < 255  ");
			stringBuilder.AppendLine("if (select Count(*) from tbllistofreplicatedtables) < 265  ");
			stringBuilder.AppendLine("Begin ");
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
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'TblDefReturnReasons')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('TblDefReturnReasons',getDate());");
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
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSaleRfID')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSaleRfID',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblgrnrfid')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblgrnrfid',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblCashTenders')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCashTenders',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblWebstoreSale')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblWebstoreSale',getDate());");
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
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblLogisticPartner')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblLogisticPartner',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblTourMaster')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblTourMaster',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tbltourdetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbltourdetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblFBRSales')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblFBRSales',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblFBRSaleslineitems')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblFBRSaleslineitems',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblAuditRfID')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblAuditRfID',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblRackAllocation')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblRackAllocation',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefRacks')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefRacks',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblVendorCost')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblVendorCost',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefAdjustmentReason')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefAdjustmentReason',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesAdvanceOrdersAssembly')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesAdvanceOrdersAssembly',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalespersonCommission')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalespersonCommission',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefCustomerFeedback')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCustomerFeedback',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalespersonPayments')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalespersonPayments',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesRestaurant')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesRestaurant',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesDeletedLog')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesDeletedLog',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefOrderType')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefOrderType',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefBuyingpurpose')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefBuyingpurpose',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalespersonCommissionSlab')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalespersonCommissionSlab',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalespersonCommissionSlabDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalespersonCommissionSlabDetail',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblDefBirthdayPolicy')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefBirthdayPolicy',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblsalestemp')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblsalestemp',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesLineItemsTemp')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesLineItemsTemp',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblMultiRowData')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMultiRowData',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesRestaurantDetail')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesRestaurantDetail',getDate());");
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
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSales_Order')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSales_Order',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesLineItems_Order')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesLineItems_Order',getDate());");
			stringBuilder.AppendLine("if not exists (select * from tblListOfReplicatedTables where TableName = 'tblSalesCashTenders_Order')");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesCashTenders_Order',getDate());");
			stringBuilder.AppendLine("end ");
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null);
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
			sqlConnectionStringBuilder.DataSource = txtSubscriberName.Text;
			SQLHelper.ExecuteNonQuery(sqlConnectionStringBuilder.ToString(), CommandType.Text, stringBuilder.ToString(), null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			throw new Exception("Problem in filling replicated tables list");
		}
	}

	private void frmConfigServiceBroker_FormClosed(object sender, FormClosedEventArgs e)
	{
		if (gConn.State == ConnectionState.Open)
		{
			gConn.Close();
			gConn = null;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void frmConfigServiceBroker_Load(object sender, EventArgs e)
	{
		try
		{
			Text = Text + " " + MyProject.Application.Info.Version.ToString();
			string text = string.Empty;
			try
			{
				strSQL = "SELECT * FROM tblrcmsconfiguration  where  config_name ='MsgUtilVer' ";
				DataTable dataTable = SQLHelper.GetDataTable(strSQL);
				text = dataTable.Rows[0]["Config_value"].ToString();
				if (!text.Trim().Equals(MyProject.Application.Info.Version.ToString().Replace(".", "")))
				{
					MessageBox.Show("Shop utility version is not compatible with current version of Candela. Please change the shop utility to version " + text + ".", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					ProjectData.EndApp();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show("Shop utility version is not compatible with current version of Candela. Please change the shop utility to version " + text + ".", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.EndApp();
				ProjectData.ClearProjectError();
			}
			if (gConn.State == ConnectionState.Open)
			{
				gConn.Close();
			}
			gConn.ConnectionString = funReadConnStingFile();
			if (gConn.State == ConnectionState.Closed)
			{
				gConn.Open();
			}
			txtServerName.Text = gConn.DataSource.ToString();
			txtDatabaseName.Text = gConn.Database.ToString();
			if (!SQLHelper.CON_STR_Test.Contains("Data Source"))
			{
				PASSWORD = SymmetricEncryption.Decrypt(ConfigurationManager.AppSettings["StrPassword"].ToString(), "f");
			}
			else
			{
				PASSWORD = ConfigurationManager.AppSettings["StrPassword"].ToString();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message, "Data Transfer", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void BtnConnect_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Operators.CompareString(BtnConnect.Text, "Connect", TextCompare: false) == 0)
				{
					BtnConnect.Enabled = false;
					Bar.Maximum = 10;
					try
					{
						string name = "Browser";
						ServiceController serviceController = new ServiceController(name);
						if (serviceController.Status == ServiceControllerStatus.Stopped)
						{
							serviceController.Start();
						}
						if (serviceController.Status == ServiceControllerStatus.Paused)
						{
							serviceController.Continue();
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						MessageBox.Show("Please start SERVER's Computer Browser service manually. ");
						BtnConnect.Enabled = true;
						ProjectData.ClearProjectError();
						return;
					}
					SetStatusMessage("Connecting to Server '" + txtServerName.Text + "'");
					Bar.Value = 2;
					Application.DoEvents();
					string strServerName = txtServerName.Text;
					bConnected = ConnectToServer(strServerName, "sa", PASSWORD);
					ConnectToShopServer(txtSubscriberName.Text, "sa", PASSWORD);
					Thread.Sleep(200);
					if (bConnected)
					{
						BtnCreateLinkServer.Enabled = true;
						BtnCreateShopLinkServer.Enabled = false;
						BtnCreateDatabaseOnShop.Enabled = false;
						BtnCreateQueue.Enabled = false;
						SetStatusMessage("Connected with Server '" + txtServerName.Text + "'");
						tabConfigService.Enabled = true;
						SetStatusMessage("Getting Publication list...");
						Bar.Value = 4;
						Application.DoEvents();
						SetStatusMessage("Getting Network SQL Servers list...");
						Bar.Value = 6;
						Application.DoEvents();
						GetNetworkServerList(lstComputer);
						ListBox ListBoxName = lstComputer;
						long listIndex = GetListIndex(ref ListBoxName, txtServerName.Text);
						lstComputer = ListBoxName;
						long num = listIndex;
						if (num != 0)
						{
							lstComputer.Items.RemoveAt((int)num);
						}
						SetStatusMessage("Getting Shop list...");
						Bar.Value = 8;
						Application.DoEvents();
						ListBoxName = lstShop;
						GetShopList(ref ListBoxName);
						lstShop = ListBoxName;
						SetStatusMessage("Getting Shop Replication License...");
						Bar.Value = 10;
						Application.DoEvents();
						proDisplayReplicatedShopLicense();
						SetStatusMessage("Connected");
						BtnConnect.Text = "Disconnect";
						BtnConnect.Enabled = true;
					}
				}
				else if (Operators.CompareString(BtnConnect.Text, "Disconnect", TextCompare: false) == 0 && bConnected)
				{
					BtnConnect.Enabled = false;
					BtnConnect.Enabled = true;
					BtnConnect.Text = "Connect";
					tabConfigService.Enabled = false;
				}
				try
				{
					string text = "";
					text = ((Strings.InStr(1, txtServerName.Text, "\\SQLEXPRESS", CompareMethod.Text) <= 0) ? txtServerName.Text : Strings.Mid(txtServerName.Text, 1, Strings.InStr(1, txtServerName.Text, "\\") - 1));
					CmbListOfIPs.Items.Clear();
					IPAddress[] addressList = Dns.GetHostByName(text).AddressList;
					foreach (IPAddress iPAddress in addressList)
					{
						CmbListOfIPs.Items.Add(iPAddress.ToString());
					}
					if (CmbListOfIPs.Items.Count > 0)
					{
						CmbListOfIPs.SelectedIndex = 0;
					}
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
				MessageBox.Show(ex6.Message, "Data Transfer", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void lstShop_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (lstShop.Items.Count != 0)
		{
			txtPublicationName.Text = lstShop.Text;
			txtPublicationName.Tag = RuntimeHelpers.GetObjectValue(lstShop.SelectedValue);
			shopid = Conversions.ToInteger(((DataRowView)lstShop.SelectedItem)["Shop_id"]);
			string empty = string.Empty;
			if (Strings.InStr(1, txtSubscriberName.Text, "\\SQLEXPRESS", CompareMethod.Text) > 0)
			{
				empty = Strings.Mid(txtSubscriberName.Text, 1, checked(Strings.InStr(1, txtSubscriberName.Text, "\\") - 1));
				empty += "sqlexpress";
			}
			else
			{
				empty = txtSubscriberName.Text;
			}
			fileLoc = Application.StartupPath + "\\" + txtDatabaseName.Text + txtPublicationName.Text + empty + ".txt";
			Chkstatus(fileLoc);
		}
	}

	private void lstComputer_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (lstComputer.Items.Count != 0)
		{
			txtSubscriberName.Text = lstComputer.Text;
			int num = Conversions.ToInteger(((DataRowView)lstShop.SelectedItem)["Shop_id"]);
			string empty = string.Empty;
			if (Strings.InStr(1, txtSubscriberName.Text, "\\SQLEXPRESS", CompareMethod.Text) > 0)
			{
				empty = Strings.Mid(txtSubscriberName.Text, 1, checked(Strings.InStr(1, txtSubscriberName.Text, "\\") - 1));
				empty += "sqlexpress";
			}
			else
			{
				empty = txtSubscriberName.Text;
			}
			fileLoc = Application.StartupPath + "\\" + txtDatabaseName.Text + txtPublicationName.Text + empty.Replace("\\", "") + ".txt";
			Chkstatus(fileLoc);
		}
	}

	private void BtnCreateLinkServer_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(txtSubscriberName.Text, string.Empty, TextCompare: false) == 0)
		{
			Interaction.MsgBox("Please select the following value: Server Name", MsgBoxStyle.Exclamation, "Data Transfer");
			lstComputer.Focus();
			return;
		}
		if (lstShop.Items.Count == 0)
		{
			Interaction.MsgBox("There is no shop to configure", MsgBoxStyle.Exclamation, "Data Transfer");
			lstShop.Focus();
			return;
		}
		try
		{
			BtnCreateLinkServer.Enabled = false;
			SqlDataReader sqlDataReader = default(SqlDataReader);
			string commandText;
			try
			{
				commandText = "select count(*) from tblsecurityuser where shop_id = " + Conversions.ToString(shopid) + " and end_date is null ";
				sqlDataReader = SQLHelper.ExecuteReader(SQLCandela, CommandType.Text, commandText, null);
				sqlDataReader.Read();
				if (Operators.ConditionalCompareObjectEqual(sqlDataReader[0], 0, TextCompare: false))
				{
					MessageBox.Show("No 'Active' user is defined against this shop.");
					BtnCreateLinkServer.Enabled = true;
					return;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show("Error on checking shop users");
				ProjectData.ClearProjectError();
				return;
			}
			finally
			{
				sqlDataReader.Close();
			}
			SetStatusMessage("Create Shop Link");
			Bar.Value = 0;
			Bar.Maximum = 100;
			string hostName = txtSubscriberName.Text.Trim().Split('\\')[0];
			string text = Dns.GetHostByName(hostName).AddressList[0].ToString();
			Bar.Value = 25;
			commandText = "SELECT * FROM sysservers where srvname='" + text + "' AND srvproduct=''";
			if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLMaster, CommandType.Text, commandText, null)) == 0)
			{
				Bar.Value = 50;
				commandText = "EXEC sp_addlinkedserver @server=N'" + text + "',@srvproduct=N'',@provider=N'SQLNCLI',@datasrc=N'" + txtSubscriberName.Text + "';";
				SQLHelper.ExecuteNonQuery(SQLMaster, CommandType.Text, commandText, null);
				Bar.Value = 75;
				commandText = "EXEC sp_serveroption @server='" + text + "', @optname='rpc', @optvalue='true'";
				SQLHelper.ExecuteNonQuery(SQLMaster, CommandType.Text, commandText, null);
				Bar.Value = 100;
				commandText = "EXEC sp_serveroption @server='" + text + "', @optname='rpc out', @optvalue='true'";
				SQLHelper.ExecuteNonQuery(SQLMaster, CommandType.Text, commandText, null);
				commandText = " If not Exists(SELECT * FROM tblShopConfiguration WHERE config_name='ShopLinkedServer' and shop_ID = " + Conversions.ToString(shopid) + ")  Begin  Declare @ConfigNo int  \tSelect @ConfigNo= Isnull(Max(config_no),0) + 1 from tblShopConfiguration where shop_ID = " + Conversions.ToString(shopid) + " \tINSERT INTO [dbo].[tblShopConfiguration]( [config_no],Shop_ID, [config_name],[config_value])  VALUES ( @ConfigNo," + Conversions.ToString(shopid) + ",'ShopLinkedServer','" + text + "')  End  else  Update tblShopConfiguration set config_value ='" + text + "'  Where shop_id = " + Conversions.ToString(shopid) + " and config_name = 'ShopLinkedServer'";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, commandText, null);
			}
			if (!File.Exists(fileLoc))
			{
				FileStream fileStream = new FileStream(fileLoc, FileMode.Create, FileAccess.ReadWrite);
				fileStream.Flush();
				fileStream.Close();
				fileStream.Dispose();
				using StreamWriter streamWriter = new StreamWriter(fileLoc);
				streamWriter.Write("Step2");
				streamWriter.Close();
			}
			BtnCreateShopLinkServer.Enabled = true;
			SetStatusMessage("Shop link server created successfully");
			Bar.Value = 100;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message, "Data Transfer", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			BtnCreateLinkServer.Enabled = true;
			Bar.Value = 0;
			ProjectData.ClearProjectError();
		}
	}

	private void BtnCreateShopLinkServer_Click(object sender, EventArgs e)
	{
		try
		{
			BtnCreateShopLinkServer.Enabled = false;
			string text = "";
			string text2 = "";
			string text3 = "";
			SetStatusMessage("Create Head Office Linked at Shop");
			Bar.Value = 0;
			Bar.Maximum = 100;
			text = txtSubscriberName.Text.Trim().Split('\\')[0];
			text = "[" + text + "]";
			text2 = txtServerName.Text.Trim().Split('\\')[0];
			ConnectToShopServer(txtSubscriberName.Text, "sa", PASSWORD);
			Bar.Value = 25;
			Bar.Value = 50;
			string text4 = Dns.GetHostByName(text2).AddressList[0].ToString();
			text3 = "SELECT * FROM sysservers where srvname='" + text4 + "' AND srvproduct=''";
			if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLClientMaster, CommandType.Text, text3, null)) == 0)
			{
				text3 = "dbo.sp_addlinkedserver @server=N'" + text4 + "',@srvproduct=N'',@provider=N'SQLNCLI',@datasrc=N'" + txtServerName.Text + "';";
				SQLHelper.ExecuteNonQuery(SQLClientMaster, CommandType.Text, text3, null);
				Bar.Value = 75;
				text3 = "dbo.sp_serveroption @server='" + text4 + "', @optname='rpc', @optvalue='true'";
				SQLHelper.ExecuteNonQuery(SQLClientMaster, CommandType.Text, text3, null);
				Bar.Value = 100;
				text3 = "dbo.sp_serveroption @server='" + text4 + "', @optname='rpc out', @optvalue='true'";
				SQLHelper.ExecuteNonQuery(SQLClientMaster, CommandType.Text, text3, null);
			}
			Bar.Value = 100;
			SetStatusMessage("Head office link server created successfully at shop");
			BtnCreateDatabaseOnShop.Enabled = true;
			if (File.Exists(fileLoc))
			{
				using (StreamWriter streamWriter = new StreamWriter(fileLoc))
				{
					streamWriter.Write("Step3");
					return;
				}
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			MessageBox.Show(ex2.Message, "Data Transfer", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			BtnCreateShopLinkServer.Enabled = true;
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			BtnCreateShopLinkServer.Enabled = true;
			if ((ex4.InnerException != null) & ex4.InnerException.Message.Contains("The server"))
			{
				MessageBox.Show(ex4.InnerException.Message, "Data Transfer", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				SetStatusMessage(ex4.InnerException.Message);
			}
			else
			{
				MessageBox.Show(ex4.Message, "Data Transfer", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			Bar.Value = 0;
			ProjectData.ClearProjectError();
		}
	}

	private void CreatePhysicalAuditTrigger()
	{
		try
		{
			strSQL = "create TRIGGER [PhysicalAudit_insert] ON [dbo].[tblPhysicalInventoryItems] FOR INSERT AS  Declare @DataLogEntry nvarchar(10)  Declare @Version nvarchar(20)  set @DataLogEntry = (Select Config_value from tblRCMSConfiguration where Config_Name = 'DataLogEntery')  set @Version = (Select Config_value from tblRCMSConfiguration where Config_Name = 'Version')  if @DatalogEntry = 'True' and @Version <> '2939F1166AD1C7B2C0A1A1870E5DA5B8'  begin  DECLARE @SQL nvarchar(4000)  declare @PcheckItemID numeric(10,0)  declare @PcheckID numeric(10,0)  declare @ShopID numeric(10,0)  declare @SysQty numeric(18,4)  declare @PhyQty numeric(18,4)  declare @chargedTo nvarchar(250)  declare @comments nvarchar(4000)  declare @ProductPrice numeric(18,4)  declare @OtherDiscountID numeric(10,0)  declare @OtherDiscountAmount numeric(18,4)  declare @MemDiscountAmount numeric(18,4)  declare @ProductItemID numeric(10,0)  declare @DisplayItem bit  declare @CostPrice numeric(18,4)  Set @PcheckItemID = (select pcheck_items_id from inserted)  Set @PcheckID = (select [pcheck_id] from inserted)  Set @ShopID = (select [shop_id] from inserted)  Set @SysQty = (select [System_Quantity] from inserted)  Set @PhyQty =(select [Physical_Quantity] from inserted)  Set @chargedTo =(select [charged_to] from inserted)  Set @Comments =(select [comments] from inserted)  Set @ProductPrice =(select [Product_price] from inserted)  Set @OtherDiscountID =(select [Other_Discount_id] from inserted)  Set @OtherDiscountAmount =(select [Other_Discount_amount] from inserted)  Set @MemDiscountAmount =(select [mem_Discount_amount] from inserted)  Set @ProductItemID =(select [Product_Item_ID] from inserted)  Set @DisplayItem =(select [Display_Item] from inserted)  Set @CostPrice =(select [cost_price] from inserted)  set @SQl = 'Insert into tblPhysicalInventoryItems (pcheck_items_id , [shop_id]' IF not @PcheckID is null  Begin  Set @SQl = @SQl + ', [pcheck_id]'  End  IF not @SysQty is null  Begin  Set @SQl = @SQl + ', [System_Quantity] '  End  IF not @PhyQty is null  Begin  Set @SQl = @SQl + ', [Physical_Quantity] '  End  IF not @chargedTo is null  Begin  Set @SQl = @SQl + ', [charged_to] '  End  IF not @Comments is null  Begin  Set @SQl = @SQl + ', [comments] 'End IF not @ProductPrice is null Begin Set @SQl = @SQl + ', [Product_price] ' End  IF not @OtherDiscountID is null Begin  Set @SQl = @SQl + ', [Other_Discount_id] '  End  IF not @OtherDiscountAmount is null Begin  Set @SQl = @SQl + ', [Other_Discount_amount] '  End  IF not @MemDiscountAmount is null  Begin  Set @SQl = @SQl + ', [mem_Discount_amount] '  End  IF not @ProductItemID is null Begin  Set @SQl = @SQl + ', [Product_Item_ID] '  End  IF not @DisplayItem is null  Begin  Set @SQl = @SQl + ', [Display_Item] '  End  IF not @CostPrice is null  Begin  Set @SQl = @SQl + ', [cost_price] '  End  set @SQl = @SQl + ' ) values(' + convert(nvarchar(100),@PcheckItemID) + ', ' +  convert(nvarchar(100),@ShopID)  IF not @PcheckID is null  Begin  Set @SQl = @SQl + ', ' + convert(nvarchar(100),@PcheckID)  End  IF not @SysQty is null Begin  Set @SQl = @SQl + ', ' + convert(nvarchar(100),@SysQty) End  IF not @PhyQty is null  Begin  Set @SQl = @SQl + ', ' + convert(nvarchar(100),  @PhyQty)  End  IF not @chargedTo is null  Begin  Set @SQl = @SQl + ', ''' + @chargedTo + ''''  End  IF not @Comments is null Begin  Set @SQl = @SQl + ', ''' + @Comments + ''''  End  IF not @ProductPrice is null  Begin  Set @SQl = @SQl + ',' + convert(nvarchar(100),  @ProductPrice)  End  IF not @OtherDiscountID is null  Begin  Set @SQl = @SQl + ', ' + convert(nvarchar(100),  @OtherDiscountID)  End  IF not @OtherDiscountAmount is null  Begin  Set @SQl = @SQl + ', ' + convert(nvarchar(100),  @OtherDiscountAmount)   End  IF not @MemDiscountAmount is null  Begin Set @SQl = @SQl + ', ' + convert(nvarchar(100),  @MemDiscountAmount)  End  IF not @ProductItemID is null  Begin  Set @SQl = @SQl + ', ' + convert(nvarchar(100),  @ProductItemID)  End  IF not @DisplayItem is null  Begin  Set @SQl = @SQl + ', ' + convert(nvarchar(100),  @DisplayItem)  End  IF not @CostPrice is null  Begin  Set @SQl = @SQl + ', ' + convert(nvarchar(100),  @CostPrice)   End  Set @SQl = @SQl + ')' insert into tbldatalogtemp(time_stamp,sql_type,table_name,sql_statement,shop_ids,[Shop_Id])  values (getdate() , 'INSERT','tblPhysicalInventoryItems', @SQL , @ShopID , @ShopID ) End";
			SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSQL, null);
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void BtnCreateQueue_Click(object sender, EventArgs e)
	{
		if ((Operators.CompareString(txtSubscriberName.Text.Trim(), string.Empty, TextCompare: false) == 0) | (Operators.CompareString(txtSubscriberName.Text, txtServerName.Text, TextCompare: false) == 0))
		{
			MessageBox.Show("Shop server name is required and should not match with HO server name.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			txtSubscriberName.Focus();
			return;
		}
		checked
		{
			try
			{
				BtnCreateQueue.Enabled = false;
				string text = "";
				string text2 = "";
				string text3 = "";
				string text4 = "";
				SqlDataReader sqlDataReader = null;
				Bar.Value = 0;
				Bar.Maximum = 100;
				Application.DoEvents();
				Bar.Value = 5;
				Bar.Value = 50;
				ConnectToServer(txtServerName.Text, "sa", PASSWORD);
				if (Operators.CompareString(txtPublicationName.Text, string.Empty, TextCompare: false) == 0)
				{
					Interaction.MsgBox("Please select the following value: Publication Name", MsgBoxStyle.Exclamation, "Data Transfer");
					lstShop.Focus();
					return;
				}
				if (Operators.CompareString(txtSubscriberName.Text, string.Empty, TextCompare: false) == 0)
				{
					Interaction.MsgBox("Please select the following value: Server Name", MsgBoxStyle.Exclamation, "Data Transfer");
					lstComputer.Focus();
					return;
				}
				Bar.Value = 65;
				lblStatus.Text = "Registering shop computer";
				ConnectToShopServer(txtSubscriberName.Text, "sa", PASSWORD);
				if (Strings.InStr(1, txtServerName.Text, "\\SQLEXPRESS", CompareMethod.Text) > 0)
				{
					string text5 = Strings.Mid(txtServerName.Text, 1, Strings.InStr(1, txtServerName.Text, "\\") - 1);
				}
				else
				{
					string text5 = txtServerName.Text;
				}
				string text6 = ((Strings.InStr(1, txtSubscriberName.Text, "\\SQLEXPRESS", CompareMethod.Text) <= 0) ? txtSubscriberName.Text : Strings.Mid(txtSubscriberName.Text, 1, Strings.InStr(1, txtSubscriberName.Text, "\\") - 1));
				text3 = strServerFileLocation;
				text = strServerFileLocation;
				string text7 = "002";
				string strSql = " select * from tblcomputerlist where computer_name = '" + text6 + "'";
				DataTable dataTable = SQLHelper.GetDataTable(strSql);
				if (dataTable.Rows.Count == 0)
				{
					strSql = "select distinct pos_code as [POS Code], max(sale_date) as [Last Transaction Date],cast(0 as bit) as chk from tblsales where shop_id = " + Conversions.ToString(shopid) + "  group by pos_code ";
					DataTable dataTable2 = SQLHelper.GetDataTable(strSql);
					if (dataTable2.Rows.Count > 0)
					{
						if (dataTable2.Rows.Count == 1)
						{
							text7 = dataTable2.Rows[0][0].ToString();
						}
						else
						{
							frmShopPOS frmShopPOS2 = new frmShopPOS();
							frmShopPOS2.grdAllRecords.DataSource = dataTable2;
							frmShopPOS2.ShowDialog();
							text7 = frmShopPOS2.POSCode;
							while (Operators.CompareString(text7, string.Empty, TextCompare: false) == 0)
							{
								frmShopPOS2.ShowDialog();
								text7 = frmShopPOS2.POSCode;
							}
						}
					}
					else
					{
						strSql = "SELECT MAX(POS_code) + 1 AS MaxPOS FROM tblComputerList";
						SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, strSql, null);
						if (sqlDataReader2.HasRows)
						{
							sqlDataReader2.Read();
							text7 = sqlDataReader2["MaxPOS"].ToString().Trim().PadLeft(3, '0');
						}
					}
				}
				strSql = " if not exists(select * from tblcomputerlist where computer_name = '" + text6 + "')   begin  INSERT INTO tblComputerList (computer_name, POS_code, ISHeadOfficeComputer)  VALUES ('" + text6 + "', '" + text7 + "', 0)  End ";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql, null);
				Bar.Value = 70;
				lblStatus.Text = "Enabling triggers";
				strSql = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[PhysicalAudit_insert]')";
				sqlDataReader = SQLHelper.ExecuteReader(SQLClient, CommandType.Text, strSql, null);
				if (!sqlDataReader.HasRows)
				{
					sqlDataReader.Close();
					CreatePhysicalAuditTrigger();
				}
				else
				{
					sqlDataReader.Close();
					SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, "drop trigger [PhysicalAudit_insert]", null);
					CreatePhysicalAuditTrigger();
				}
				strSql = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[DataLog_insert]')";
				sqlDataReader = SQLHelper.ExecuteReader(SQLClient, CommandType.Text, strSql, null);
				if (!sqlDataReader.HasRows)
				{
					sqlDataReader.Close();
				}
				else
				{
					sqlDataReader.Close();
					SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, "drop trigger [DataLog_insert]", null);
				}
				strSql = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[DataLogTemp_insert]')";
				sqlDataReader = SQLHelper.ExecuteReader(SQLClient, CommandType.Text, strSql, null);
				if (!sqlDataReader.HasRows)
				{
					sqlDataReader.Close();
					SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, File.ReadAllText("Scripts\\6_Triger For Shop.sql"), null);
				}
				else
				{
					sqlDataReader.Close();
					SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, "drop trigger [DataLogTemp_insert]", null);
					SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, File.ReadAllText("Scripts\\6_Triger For Shop.sql"), null);
				}
				strSql = " If not Exists(SELECT * FROM tblRCMSConfiguration WHERE config_name='Total Send Record Per Queue' ) ";
				strSql += " Begin ";
				strSql += " INSERT INTO [dbo].[tblRCMSConfiguration]([config_no],[config_name],[config_value]) ";
				strSql += " VALUES (211,'Total Send Record Per Queue','5000') ";
				strSql += " End ";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql.ToString(), null);
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql.ToString(), null);
				strSql += " If not Exists(SELECT * FROM tblRCMSConfiguration WHERE config_name='DataLogEntery' ) ";
				strSql += " Begin ";
				strSql += " INSERT INTO [dbo].[tblRCMSConfiguration]([config_no],[config_name],[config_value]) ";
				strSql += " VALUES (209,'DataLogEntery','True') ";
				strSql += " End ";
				strSql += " Else ";
				strSql += " update [tblRCMSConfiguration] set Config_Value = 'True' where Config_name  = 'DataLogEntery' ";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql.ToString(), null);
				strSql = " delete from tbldatalogshopwise where shopid = " + Conversions.ToString(shopid);
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				strSql = " delete from tbldatalog where shop_id = " + Conversions.ToString(shopid);
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				strSql = " delete from tbldatalogshopwisetemp where shopid = " + Conversions.ToString(shopid);
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				strSql = " delete from tbldatalogtemp where shop_id = " + Conversions.ToString(shopid);
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				strSql = " If not Exists(SELECT * FROM tblShopConfiguration WHERE config_name='SSB_Status' and shop_ID = " + Conversions.ToString(shopid) + ") ";
				strSql += " Begin ";
				strSql += " Declare @ConfigNo int ";
				strSql = strSql + " \tSelect @ConfigNo= isnull(Max(config_no),0) + 1 from [tblShopConfiguration] where shop_ID = " + Conversions.ToString(shopid) + " ";
				strSql += " \tINSERT INTO [dbo].[tblShopConfiguration]([config_no],Shop_ID, [config_name],[config_value]) ";
				strSql = strSql + " VALUES (@ConfigNo," + Conversions.ToString(shopid) + ",'SSB_Status','') ";
				strSql += " End ";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql.ToString(), null);
				strSql = " If not Exists(SELECT * FROM tblShopConfiguration WHERE config_name='LastSyncDateTime' and shop_ID = " + Conversions.ToString(shopid) + ") ";
				strSql += " Begin ";
				strSql += " Declare @ConfigNo int ";
				strSql = strSql + " \tSelect @ConfigNo= isnull(Max(config_no),0) + 1  from [tblShopConfiguration] where shop_ID = " + Conversions.ToString(shopid) + " ";
				strSql += " \tINSERT INTO [dbo].[tblShopConfiguration]([config_no],Shop_ID, [config_name],[config_value]) ";
				strSql = strSql + " VALUES (@ConfigNo," + Conversions.ToString(shopid) + ",'LastSyncDateTime','1900-01-01') ";
				strSql += " End ";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql.ToString(), null);
				Bar.Value = 75;
				lblStatus.Text = "Configuring Database";
				PrepareData();
				strSql = " select isnull(max(pk_id), 0) from tbldatalog";
				long num = Conversions.ToLong(SQLHelper.ExecuteScaler(SQLCandela, CommandType.Text, strSql, null));
				if (num > 0)
				{
					strSql = "insert into tbldatalogreceivedforexecution (Exec_seq_no, shop_id, sql_statement, time_stamp) values ( " + Conversions.ToString(num) + ", " + Conversions.ToString(shopid) + ", 'Shop Reconfigured', getdate()) Select Ident_Current('tbldatalogreceivedforexecution')";
					int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLClient, CommandType.Text, strSql, null));
					strSql = "insert into tblDataLogReceivedForExecutionStatus (datalogid, shop_id,ExecuteStatus) values ( " + Conversions.ToString(num2) + ", " + Conversions.ToString(shopid) + ", 'Executed')";
					SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql, null);
					int num3 = 0;
					strSql = "Select isnull(MAX(exec_seq_no), 0) from tblDataLogReceivedForExecution";
					num3 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLClient, CommandType.Text, strSql, null));
					if (num3 != num)
					{
						strSql = "insert into tbldatalogreceivedforexecution (Exec_seq_no, shop_id, sql_statement, time_stamp) values ( " + Conversions.ToString(num) + ", " + Conversions.ToString(shopid) + ", 'Shop Reconfigured', getdate()) Select Ident_Current('tbldatalogreceivedforexecution')";
						num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLClient, CommandType.Text, strSql, null));
						strSql = "insert into tblDataLogReceivedForExecutionStatus (datalogid, shop_id,ExecuteStatus) values ( " + Conversions.ToString(num2) + ", " + Conversions.ToString(shopid) + ", 'Executed')";
						SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql, null);
					}
				}
				strSql = "UPDATE tblDefShops Set IsReplecatedShop = 1 WHERE (shop_id = " + Conversions.ToString(shopid) + ")";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql, null);
				strSql = "INSERT INTO tblDataLogTemp  ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[shop_id] ,[user_id], Shop_ids)  VALUES( getdate()  , 'UPDATE', 'tblDefShops' , '" + strSql.Replace("'", "''") + "' , 0 ,  NULL ,'0')";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				strSql = "UPDATE tblMushroomCommon SET replication_status = 1";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql, null);
				strSql = "INSERT INTO tblDataLogTemp  ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[shop_id] ,[user_id], Shop_ids)  VALUES( getdate()  , 'Update', 'tblMushroomCommon' , '" + strSql.Replace("'", "''") + "' , 0 ,  NULL ,'0')";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				Bar.Value = 80;
				lblStatus.Text = "Filling List of replicated tables";
				FillListOfReplicateTable();
				Bar.Value = 85;
				lblStatus.Text = "Clearing previous log for shop";
				strSql = "DELETE FROM tblDataLogShopWiseTemp WHERE (ShopId = " + Conversions.ToString(shopid) + ")";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				Bar.Value = 90;
				lblStatus.Text = "Reseeding identity for shop";
				strSql = "select top(1) isnull(max(max_id),0) from tblDataLogReceivedMaxID Where shop_id = " + Conversions.ToString(shopid);
				int num4 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLCandela, CommandType.Text, strSql, null));
				num4++;
				strSql = "DBCC CHECKIDENT (tblDatalog, reseed, " + Conversions.ToString(num4) + ")";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql, null);
				Bar.Value = 95;
				lblStatus.Text = "Deleting executed data for";
				strSql = "delete from tbldatalogexecuted Where shop_id = " + Conversions.ToString(shopid);
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				Bar.Value = 100;
				lblStatus.Text = "Database preparation completed";
				strSql = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[PhysicalAudit_insert]')";
				sqlDataReader = SQLHelper.ExecuteReader(SQLCandela, CommandType.Text, strSql, null);
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Close();
					SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, "drop trigger [PhysicalAudit_insert]", null);
				}
				strSql = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[PhysicalAudit_insert]')";
				sqlDataReader = SQLHelper.ExecuteReader(SQLCandela, CommandType.Text, strSql, null);
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Close();
					SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, "drop trigger [PhysicalAudit_insert]", null);
				}
				strSql = " If not Exists(SELECT * FROM tblShopConfiguration WHERE config_name='ShopReConfiguredDate' and shop_ID = " + Conversions.ToString(shopid) + ") ";
				strSql += " Begin ";
				strSql += " Declare @ConfigNo int ";
				strSql = strSql + " \tSelect @ConfigNo= isnull(Max(config_no),0) + 1 from [tblShopConfiguration] where shop_ID = " + Conversions.ToString(shopid) + " ";
				strSql += " \tINSERT INTO [dbo].[tblShopConfiguration]([config_no],Shop_ID, [config_name],[config_value]) ";
				strSql = strSql + " VALUES (@ConfigNo," + Conversions.ToString(shopid) + ",'ShopReConfiguredDate','') ";
				strSql += " End ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql, null);
				strSql = " Update tblrcmsconfiguration set config_value = 'True'  where config_name = 'chkOldDB' ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql, null);
				strSql = "update tblshopconfiguration set config_value = '" + Strings.Format(DateTime.Now, "yyyy/MM/dd hh:mm:ss tt") + "' where config_name ='ShopReConfiguredDate' ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql, null);
				strSql = " if exists (Select * from sys.triggers Where name = 'trg_Delete_in_Webstore')  begin  ENABLE TRIGGER dbo.[trg_Delete_in_Webstore] ON dbo.[tblShopProductInventory]  End ";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				strSql = " if exists (Select * from sys.triggers Where name = 'trg_Update_in_Webstore')  begin  ENABLE TRIGGER dbo.[trg_Update_in_Webstore] ON dbo.[tblShopProductInventory]  End ";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				strSql = " if exists (Select * from sys.triggers Where name = 'trg_Insert_in_Webstore')  begin  ENABLE TRIGGER dbo.[trg_Insert_in_Webstore] ON dbo.[tblShopProductInventory]  End ";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSql, null);
				strSql = " if exists (Select * from sys.triggers Where name = 'trg_ProductPrice_B4Insert')  begin  ENABLE TRIGGER dbo.[trg_ProductPrice_B4Insert] ON dbo.[tblDefProductPrice]  End ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql, null);
				strSql = " if exists (Select * from sys.triggers Where name = 'trg_ProductPrice_InsteadofUpdate')  begin  ENABLE TRIGGER dbo.[trg_ProductPrice_InsteadofUpdate] ON dbo.[tblDefProductPrice]  End ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, strSql, null);
				MessageBox.Show("Database has been prepared successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (File.Exists(fileLoc))
				{
					File.Delete(fileLoc);
				}
				Dialog1 dialog = new Dialog1();
				dialog.ShowDialog(this);
				BtnCreateLinkServer.Enabled = true;
				CreateTriggers();
				ListBox ListName = lstShop;
				GetShopList(ref ListName);
				lstShop = ListName;
				btnVarifyData.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Data Transfer", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				BtnCreateQueue.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		try
		{
			if (lstOldShops.SelectedIndex < 0)
			{
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = MessageBox.Show("Are you sure you want to delete this shop?", "Messaging Utility", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
			if (dialogResult == DialogResult.No)
			{
				return;
			}
			ConnectToServer(txtServerName.Text, "sa", PASSWORD);
			Button button = (Button)sender;
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				stringBuilder.Append(Operators.ConcatenateObject("exec sp_DSync_ProcessReceivedLogHO ", NewLateBinding.LateGet(lstOldShops.SelectedItem, null, "Item", new object[1] { 0 }, null, null, null)));
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, stringBuilder.ToString(), null);
			}
			catch (SqlException ex)
			{
				ProjectData.SetProjectError(ex);
				SqlException ex2 = ex;
				int num = 0;
				string text = "";
				text = Conversions.ToString(Operators.ConcatenateObject("Select Count(pk_id) from tblDataLogReceivedForExecution where shop_id = ", NewLateBinding.LateGet(lstOldShops.SelectedItem, null, "Item", new object[1] { 0 }, null, null, null)));
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLCandela, CommandType.Text, text.ToString(), null));
				if (num <= 0)
				{
					MessageBox.Show(ex2.Message, "Shop Utility", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
					ProjectData.ClearProjectError();
					return;
				}
				dialogResult = MessageBox.Show("There is some pending data for this shop which needs to be executed or deleted. Are you sure you want to delete pending data of '" + lstOldShops.Text + "' which is causing error? Deleting data will result in loss of data. For more information contact Lumensoft technologies. ", "Messaging Utility", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
				if (dialogResult != DialogResult.Yes)
				{
					ProjectData.ClearProjectError();
					return;
				}
				dialogResult = MessageBox.Show("There is some pending data for this shop which needs to be executed or deleted. Are you sure you want to delete pending data of '" + lstOldShops.Text + "' which is causing error? Deleting data will result in loss of data. For more information contact Lumensoft technologies. ", "Messaging Utility", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
				if (dialogResult != DialogResult.Yes)
				{
					ProjectData.ClearProjectError();
					return;
				}
				text = Conversions.ToString(Operators.ConcatenateObject("Delete from tblDataLogReceivedForExecution where shop_id = ", NewLateBinding.LateGet(lstOldShops.SelectedItem, null, "Item", new object[1] { 0 }, null, null, null)));
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, text.ToString(), null);
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE tblDefShops Set IsReplecatedShop =  0 where shop_Code = '", lstOldShops.SelectedValue), "'")));
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, stringBuilder.ToString(), null);
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" INSERT INTO tblDataLogTemp  ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[shop_id] ,[user_id], Shop_ids) ");
				stringBuilder.AppendLine(" VALUES( getdate()  , 'Update', 'tblDefShops' , ");
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" 'UPDATE tblDefShops Set IsReplecatedShop =  0 where shop_Code = ''", lstOldShops.SelectedValue), "''',")));
				stringBuilder.AppendLine("  0 ,  NULL ,'0')");
				ListBox ListName = lstShop;
				GetShopList(ref ListName);
				lstShop = ListName;
				MessageBox.Show("Publications deleted from HO", "Messaging Utitlity", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else if (Operators.CompareString(button.Name, btnDeletefromShop.Name, TextCompare: false) != 0)
			{
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			MessageBox.Show(ex6.Message, "Data Transfer", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void BtnCreateDatabaseOnShop_Click(object sender, EventArgs e)
	{
		try
		{
			if (!isReplicationAllowed())
			{
				MessageBox.Show("You are not allowed to create Replicated shop due to license expiry. Please contact Lumensoft Tech pvt Ltd...", "Messaging Utility", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		try
		{
			if (!isUnregisteredCandela())
			{
				MessageBox.Show("You are not allowed to create replicated shop due to unregistered Candela.", "Messaging Utility", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
		sqlConnectionStringBuilder.ConnectTimeout = 600000;
		string text = "[" + CmbListOfIPs.Text.Trim() + "].[" + sqlConnectionStringBuilder.InitialCatalog + "].dbo.";
		sqlConnectionStringBuilder.DataSource = txtSubscriberName.Text;
		DataTable dataTable = new DataTable();
		SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString());
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool flag = false;
		DialogResult dialogResult = DialogResult.Yes;
		dialogResult = MessageBox.Show("Are you sure you want to create '" + lstShop.Text + "' Shop?", "Messaging Utility", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
		if (dialogResult == DialogResult.No)
		{
			return;
		}
		strSQL = Conversions.ToString(Operators.ConcatenateObject("exec sp_DSync_ProcessReceivedLogHO ", NewLateBinding.LateGet(lstShop.SelectedItem, null, "Item", new object[1] { 0 }, null, null, null)));
		SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, strSQL, null);
		try
		{
			strSQL = "select Config_value from " + text + " tblrcmsconfiguration where config_name='MemberClubPointSystemAvailable'";
			flag = Conversions.ToBoolean(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSQL, null));
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
		string text2 = "";
		try
		{
			string text3 = "";
			strSQL = "select config_value from tblrcmsconfiguration where config_name='Schema_Version'";
			text3 = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSQL, null));
			strSQL = "select config_value from " + text + "tblrcmsconfiguration where config_name='Schema_Version'";
			text2 = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSQL, null));
			if (string.IsNullOrEmpty(text3) && string.IsNullOrEmpty(text2))
			{
				throw new Exception("HO Schema version is not compatible with shop schema version. Please restore shop db of version " + text2 + ".");
			}
			if (Operators.CompareString(text3.Trim(), text2.Trim(), TextCompare: false) != 0)
			{
				throw new Exception("HO Schema version is not compatible with shop schema version. Please restore shop db of version " + text2 + ".");
			}
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			MessageBox.Show(ex8.Message, "Shop utility", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
			sqlTransaction.Rollback();
			BtnCreateDatabaseOnShop.Enabled = true;
			sqlConnection.Close();
			Bar.Value = 0;
			ProjectData.ClearProjectError();
			return;
		}
		if ((Operators.CompareString(txtSubscriberName.Text.Trim(), string.Empty, TextCompare: false) == 0) | (Operators.CompareString(txtSubscriberName.Text, txtServerName.Text, TextCompare: false) == 0))
		{
			MessageBox.Show("Shop server name is required and should not match with HO server name.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			txtSubscriberName.Focus();
			return;
		}
		checked
		{
			try
			{
				BtnCreateDatabaseOnShop.Enabled = false;
				string text4 = "";
				text4 = "If not Exists(SELECT * FROM tblRCMSConfiguration WHERE config_name='HoSqlInstanceName' ) Begin declare @confno int select @confno=isnull(max(config_no),0) from tblRCMSConfiguration  INSERT INTO [dbo].[tblRCMSConfiguration]([config_no],[config_name],[config_value]) VALUES (@confno,'HoSqlInstanceName','" + txtServerName.Text + "')   End Else   Begin   update [tblRCMSConfiguration] set config_value='" + txtServerName.Text + "' where config_name='HoSqlInstanceName' End";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, text4, null);
				text4 = "If not Exists(SELECT * FROM tblRCMSConfiguration WHERE config_name='RsInfo' ) Begin declare @confno int select @confno=isnull(max(config_no),0) from tblRCMSConfiguration  INSERT INTO [dbo].[tblRCMSConfiguration]([config_no],[config_name],[config_value]) VALUES (@confno+1 ,'RsInfo','" + txtUserName.Text + "'+'|'+ '" + SymmetricEncryption.Encrypt(txtPassword.Text.Trim(), "f") + "' )   End Else   Begin   update [tblRCMSConfiguration] set config_value='" + txtUserName.Text + "'+'|'+ '" + SymmetricEncryption.Encrypt(txtPassword.Text.Trim(), "f") + "' where config_name='RsInfo' End";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, text4, null);
				text4 = "If not Exists(SELECT * FROM tblRCMSConfiguration WHERE config_name='HoIPAddress' ) Begin declare @confno int select @confno=isnull(max(config_no),0) from tblRCMSConfiguration  INSERT INTO [dbo].[tblRCMSConfiguration]([config_no],[config_name],[config_value]) VALUES (@confno+1 ,'HoIPAddress','" + Strings.Trim(MtxtIP1.Text) + "|" + Strings.Trim(MtxtIP2.Text) + "|" + Strings.Trim(MtxtIP3.Text) + "' )   End Else   Begin   update [tblRCMSConfiguration] set config_value='" + Strings.Trim(MtxtIP1.Text) + "|" + Strings.Trim(MtxtIP2.Text) + "|" + Strings.Trim(MtxtIP3.Text) + "' where config_name='HoIPAddress' End";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, text4, null);
				text4 = "update [tblRCMSConfiguration] set config_value = '" + txtServerName.Text + "' where config_name= 'PublisherName'";
				string commandText = text4;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				text4 = " if exists (Select * from sys.triggers Where name = 'trg_Delete_in_Webstore')  begin  DISABLE TRIGGER dbo.[trg_Delete_in_Webstore] ON dbo.[tblShopProductInventory]  End ";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, text4, null);
				text4 = " if exists (Select * from sys.triggers Where name = 'trg_Update_in_Webstore')  begin  DISABLE TRIGGER dbo.[trg_Update_in_Webstore] ON dbo.[tblShopProductInventory]  End ";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, text4, null);
				text4 = " if exists (Select * from sys.triggers Where name = 'trg_Insert_in_Webstore')  begin  DISABLE TRIGGER dbo.[trg_Insert_in_Webstore] ON dbo.[tblShopProductInventory]  End ";
				SQLHelper.ExecuteNonQuery(SQLCandela, CommandType.Text, text4, null);
				text4 = " if exists (Select * from sys.triggers Where name = 'trg_ProductPrice_B4Insert')  begin  DISABLE TRIGGER dbo.[trg_ProductPrice_B4Insert] ON dbo.[tblDefProductPrice]  End ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, text4, null);
				text4 = " if exists (Select * from sys.triggers Where name = 'trg_ProductPrice_InsteadofUpdate')  begin  DISABLE TRIGGER dbo.[trg_ProductPrice_InsteadofUpdate] ON dbo.[tblDefProductPrice]  End ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, text4, null);
				text4 = "if exists(Select * from sys.triggers Where name = 'trg_Delete_in_Webstore')  begin  drop trigger [trg_Delete_in_Webstore]  End ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, text4, null);
				text4 = "if exists(Select * from sys.triggers Where name = 'trg_Update_in_Webstore')  begin  drop trigger [trg_Update_in_Webstore]  End ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, text4, null);
				text4 = "if exists(Select * from sys.triggers Where name = 'trg_Insert_in_Webstore')  begin  drop trigger [trg_Insert_in_Webstore]  End ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, text4, null);
				text4 = "if exists(Select * from sys.triggers Where name = 'trg_LogInventoryLevelDelete')  begin  drop trigger [trg_LogInventoryLevelDelete]  End ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, text4, null);
				text4 = "if exists(Select * from sys.triggers Where name = 'trg_LogInventoryLevelInsert')  begin  drop trigger [trg_LogInventoryLevelInsert]  End ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, text4, null);
				text4 = "if exists(Select * from sys.triggers Where name = 'trg_LogInventoryLevelUpdate')  begin  drop trigger [trg_LogInventoryLevelUpdate]  End ";
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, text4, null);
				text4 = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[trgInsertingSMS]')";
				DataRow dataRow = SQLHelper.GetDataRow(text4, sqlTransaction);
				if (dataRow != null)
				{
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, "drop trigger [trgInsertingSMS]", null, ref RecrodAffected);
				}
				text4 = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[trg_Location_Fyears]')";
				dataRow = SQLHelper.GetDataRow(text4, sqlTransaction);
				if (dataRow != null)
				{
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, "drop trigger [trg_Location_Fyears]", null, ref RecrodAffected);
				}
				text4 = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[trgInsertCustomerForAllShops]')";
				dataRow = SQLHelper.GetDataRow(text4, sqlTransaction);
				if (dataRow != null)
				{
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, "drop trigger [trgInsertCustomerForAllShops]", null, ref RecrodAffected);
				}
				text4 = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[trg_languagebasedcontrol_update]')";
				dataRow = SQLHelper.GetDataRow(text4, sqlTransaction);
				if (dataRow != null)
				{
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, "drop trigger [trg_languagebasedcontrol_update]", null, ref RecrodAffected);
				}
				text4 = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[trg_securityformcontrol_Update]')";
				dataRow = SQLHelper.GetDataRow(text4, sqlTransaction);
				if (dataRow != null)
				{
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, "drop trigger [trg_securityformcontrol_Update]", null, ref RecrodAffected);
				}
				text4 = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[trg_securityform_update]')";
				dataRow = SQLHelper.GetDataRow(text4, sqlTransaction);
				if (dataRow != null)
				{
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, "drop trigger [trg_securityform_update]", null, ref RecrodAffected);
				}
				text4 = "SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[InsertGeneratorForDiscount]') AND type in (N'P', N'PC')";
				dataRow = SQLHelper.GetDataRow(text4, sqlTransaction);
				if (dataRow == null)
				{
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, "drop proc InsertGeneratorForDiscount", null, ref RecrodAffected);
				}
				text4 = "SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[trg_securityform]')";
				dataRow = SQLHelper.GetDataRow(text4, sqlTransaction);
				if (dataRow != null)
				{
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, "drop trigger [trg_securityform]", null, ref RecrodAffected);
				}
				text4 = "SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[trg_securityformcontrol]')";
				dataRow = SQLHelper.GetDataRow(text4, sqlTransaction);
				if (dataRow != null)
				{
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, "drop trigger [trg_securityformcontrol]", null, ref RecrodAffected);
				}
				text4 = "SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DefProductInvLevelNBlock_insert]') ";
				dataRow = SQLHelper.GetDataRow(text4, sqlTransaction);
				if (dataRow != null)
				{
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, "drop trigger [DefProductInvLevelNBlock_insert]", null, ref RecrodAffected);
				}
				text4 = "SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[trg_languagebasedcontrol]') ";
				dataRow = SQLHelper.GetDataRow(text4, sqlTransaction);
				if (dataRow != null)
				{
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, "drop trigger [trg_languagebasedcontrol]", null, ref RecrodAffected);
				}
				text4 = "SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[trgGenerateSTR]') ";
				dataRow = SQLHelper.GetDataRow(text4, sqlTransaction);
				if (dataRow != null)
				{
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, "drop trigger [trgGenerateSTR]", null, ref RecrodAffected);
				}
				try
				{
					string text5 = "SQLBrowser";
					ServiceController serviceController = new ServiceController(text5);
					string path = "Win32_Service.Name='" + text5 + "'";
					ManagementPath path2 = new ManagementPath(path);
					ManagementObject managementObject = new ManagementObject(path2);
					object[] array = new object[1];
					string text6 = "Automatic";
					array[0] = text6;
					managementObject.InvokeMethod("ChangeStartMode", array);
					if (serviceController.Status == ServiceControllerStatus.Stopped)
					{
						serviceController.Start();
					}
					else if (serviceController.Status == ServiceControllerStatus.Paused)
					{
						serviceController.Continue();
					}
				}
				catch (Exception ex9)
				{
					ProjectData.SetProjectError(ex9);
					Exception ex10 = ex9;
					ProjectData.ClearProjectError();
				}
				string text7 = "";
				try
				{
					text4 = "select config_value from tblrcmsconfiguration where config_name='schema_version'";
					text7 = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				}
				catch (Exception ex11)
				{
					ProjectData.SetProjectError(ex11);
					Exception ex12 = ex11;
					ProjectData.ClearProjectError();
				}
				text4 = "Select max(check_date) from  tblPhysicalInventoryChecks where shop_id = " + Conversions.ToString(shopid) + " and status = 'close' ";
				DataTable dataTable2 = SQLHelper.GetDataTable(text4);
				DateTime dateTime;
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0][0])))
				{
					DataRow dataRow2 = SQLHelper.GetDataRow("select Config_value from tblrcmsconfiguration where config_name = 'BUSINESS_START_DATE'");
					objPOPup.dtpConfigUtilityTransfer.Enabled = false;
					objPOPup.dtpConfigUtilityTransfer.Value = Conversions.ToDate(dataRow2[0]);
					objPOPup.dtpConfigUtilityTransfer.Value.AddDays(1.0);
					dateTime = objPOPup.dtpConfigUtilityTransfer.Value;
					objPOPup.lblAlert.Visible = true;
				}
				else
				{
					MyProject.Forms.frmDatePickerPOPup.dtpConfigUtilityTransfer.Enabled = true;
					dateTime = Conversions.ToDate(dataTable2.Rows[0][0]);
					objPOPup.dtpConfigUtilityTransfer.MaxDate = dateTime.AddDays(1.0);
					objPOPup.dtpConfigUtilityTransfer.Value = dateTime.AddDays(1.0);
					dateTime = dateTime.AddDays(1.0);
					objPOPup.lblAlert.Visible = false;
				}
				text4 = "Select isnull(MIN(sale_date), getdate()) from tblsales where shop_id = " + Conversions.ToString(shopid);
				DateTime dateTime2 = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLCandela, CommandType.Text, text4, null));
				text4 = " If not Exists(SELECT * FROM tblShopConfiguration WHERE config_name='ShopReConfiguredDate' and shop_ID = " + Conversions.ToString(shopid) + ") ";
				text4 += " Begin ";
				text4 += " Declare @ConfigNo int ";
				text4 = text4 + " \tSelect @ConfigNo= isnull(Max(config_no),0) + 1 from [tblShopConfiguration] where shop_ID = " + Conversions.ToString(shopid) + " ";
				text4 += " \tINSERT INTO [dbo].[tblShopConfiguration]([config_no],Shop_ID, [config_name],[config_value]) ";
				text4 = text4 + " VALUES (@ConfigNo," + Conversions.ToString(shopid) + ",'ShopReConfiguredDate','" + Strings.Format(dateTime2.Date, "yyyy/MM/dd") + "') ";
				text4 += " End ";
				if (objPOPup.ShowDialog() != DialogResult.OK)
				{
					BtnCreateDatabaseOnShop.Enabled = true;
					return;
				}
				Bar.Minimum = 0;
				Bar.Maximum = 361;
				Bar.Maximum = 371;
				Bar.Maximum = 387;
				Bar.Maximum = 452;
				text4 = "exec sp_MSForEachTable 'ALTER TABLE ? NOCHECK CONSTRAINT all' ";
				string commandText2 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("Truncating tables");
				Application.DoEvents();
				text4 = "if exists (select * from sys.foreign_keys where name = 'FK_tblStrItems_tblStrs' and parent_object_ID = object_ID('tblStrItems')) ALTER TABLE [dbo].[tblStrItems] DROP CONSTRAINT FK_tblStrItems_tblStrs";
				string commandText3 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				try
				{
					text4 = "if exists ( select * from sys.foreign_keys  where name = 'FK_tblStrItemAdjustment_tblStrItems' and parent_object_Id = object_ID ('tblStrItemAdjustment'))  ALTER TABLE [dbo].[tblStrItemAdjustment] DROP CONSTRAINT [FK_tblStrItemAdjustment_tblStrItems]";
					string commandText4 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				}
				catch (Exception ex13)
				{
					ProjectData.SetProjectError(ex13);
					Exception ex14 = ex13;
					ProjectData.ClearProjectError();
				}
				text4 = "exec Sp_TruncateAllTables";
				string commandText5 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tbldefCustomerOrderCustomFields");
				text4 = " set identity_insert tbldefCustomerOrderCustomFields ON insert into tbldefCustomerOrderCustomFields   (customfieldid,  labelname,  sortorder,   LabelGroup)  select customfieldid,  labelname,  sortorder,  LabelGroup  from  " + text + "tbldefCustomerOrderCustomFields   set identity_insert tbldefCustomerOrderCustomFields OFF";
				string commandText6 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblAlertMessages");
				text4 = " set identity_insert tblAlertMessages on insert into tblAlertMessages (Message_Log_Id,Message_To,Message_Title,Message_Body,Attachment_Path,Message_Type,MasterID)  select Message_Log_Id,Message_To,Message_Title,Message_Body,Attachment_Path,Message_Type,MasterID  from " + text + "tblAlertMessages  set identity_insert tblAlertMessages off ";
				string commandText7 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblAlertsMaster");
				text4 = " set identity_insert tblAlertsMaster on insert into tblAlertsMaster (Alert_Id,Alert_Name,Report_Template_List,User_List,Alert_Type,Daily,Weekly,Monthly,Creation_Date)  select Alert_Id,Alert_Name,Report_Template_List,User_List,Alert_Type,Daily,Weekly,Monthly,Creation_Date  from " + text + "tblAlertsMaster  set identity_insert tblAlertsMaster off ";
				string commandText8 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblAlertsDetail");
				text4 = " set identity_insert tblAlertsDetail on  insert into tblAlertsDetail  (Alert_Detail_id,Alert_Id,Report_Template_id)  select Alert_Detail_id,Alert_Id,Report_Template_id from " + text + "tblAlertsDetail  where Alert_ID in ( select alert_ID from tblAlertsMaster)  set identity_insert tblAlertsDetail off ";
				string commandText9 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblComputerList");
				text4 = " set identity_insert tblComputerList on insert into tblComputerList(computer_id,computer_name,POS_code,ISHeadOfficeComputer,computer_Type,InvoicePrinterName,InvoiceType,TopMargin,BottomMargin,LeftMargin,RightMargin,InvoiceHeight,InvoiceWidth,Sec_InvoicePrinterName,Sec_InvoiceType,Sec_TopMargin,Sec_BottomMargin,Sec_LeftMargin,Sec_RightMargin,Sec_InvoiceHeight,Sec_InvoiceWidth,NP_Till,PortInfo,Shop_ID,IsOfflineTill,CCMachineName,ServerName,CCDeviceID,ShowIntimation,MerchantId,PassCode,IsTouchPOSEnabled,POSID,InActive,FBRLineItemID,POS_IP_ESD,POS_Port_ESD,Port_ESD)  select computer_id,computer_name,POS_code,ISHeadOfficeComputer,computer_Type,InvoicePrinterName,InvoiceType,TopMargin,BottomMargin,LeftMargin,RightMargin,InvoiceHeight,InvoiceWidth,Sec_InvoicePrinterName,Sec_InvoiceType,Sec_TopMargin,Sec_BottomMargin,Sec_LeftMargin,Sec_RightMargin,Sec_InvoiceHeight,Sec_InvoiceWidth,NP_Till,PortInfo,Shop_ID,IsOfflineTill,CCMachineName,ServerName,CCDeviceID,ShowIntimation,MerchantId,PassCode,IsTouchPOSEnabled,POSID,InActive,FBRLineItemID,POS_IP_ESD,POS_Port_ESD,Port_ESD  from " + text + "tblComputerList set identity_insert tblComputerList off ";
				string commandText10 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText10, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDispatchOrder");
				dataTable.Clear();
				text4 = " select dispatch_id,dispatch_no,dispatch_date,shop_id,member_id,order_id,dispatch_ref_no,dispatch_Comment,dispatch_status,membershopID  from " + text + "tblDispatchOrder Where shop_id = " + Conversions.ToString(shopid) + " AND dispatch_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				dataTable = SQLHelper.GetDataTable(text4, sqlTransaction);
				int num;
				int num2;
				if (dataTable.Rows.Count > 0)
				{
					text4 = "  insert into tblDispatchOrder (dispatch_id,dispatch_no,dispatch_date,shop_id,member_id,order_id,dispatch_ref_no,dispatch_Comment,dispatch_status,membershopID)  select dispatch_id,dispatch_no,dispatch_date,shop_id,member_id,order_id,dispatch_ref_no,dispatch_Comment,dispatch_status,membershopID  from " + text + "tblDispatchOrder Where shop_id = " + Conversions.ToString(shopid) + " AND dispatch_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
					string commandText11 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText11, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblDispatchOrderDetail");
					text4 = " insert into tblDispatchOrderDetail  (dispatch_detail_id,shop_id,dispatch_id,unit_price,qty,product_Item_ID)  select dispatch_detail_id,shop_id,dispatch_id,unit_price,qty,product_Item_ID  from " + text + "tblDispatchOrderDetail  Where shop_id = " + Conversions.ToString(shopid) + " AND dispatch_id in (select dispatch_id from tblDispatchOrder)";
					string commandText12 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText12, null, ref RecrodAffected);
				}
				else
				{
					text4 = " select isnull(max(dispatch_id),0)  from " + text + "tblDispatchOrder Where shop_id = " + Conversions.ToString(shopid) + "  ";
					num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
					text4 = " select isnull(max(dispatch_id),0)  from tblDispatchOrder Where shop_id = " + Conversions.ToString(shopid) + "  ";
					num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
					if (num > num2)
					{
						text4 = "  insert into tblDispatchOrder (dispatch_id,dispatch_no,dispatch_date,shop_id,member_id,order_id,dispatch_ref_no,dispatch_Comment,dispatch_status,membershopID)  select dispatch_id,dispatch_no,dispatch_date,shop_id,member_id,order_id,dispatch_ref_no,dispatch_Comment,dispatch_status,membershopID  from " + text + "tblDispatchOrder Where shop_id = " + Conversions.ToString(shopid) + " and dispatch_id = " + Conversions.ToString(num) + " ";
						string commandText13 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText13, null, ref RecrodAffected);
						Application.DoEvents();
						Bar.Value++;
						Application.DoEvents();
						SetStatusMessage("tblDispatchOrderDetail");
						text4 = " insert into tblDispatchOrderDetail  (dispatch_detail_id,shop_id,dispatch_id,unit_price,qty,product_Item_ID)  select dispatch_detail_id,shop_id,dispatch_id,unit_price,qty,product_Item_ID  from " + text + "tblDispatchOrderDetail  Where shop_id = " + Conversions.ToString(shopid) + " AND dispatch_id in (select dispatch_id from tblDispatchOrder where dispatch_id = " + Conversions.ToString(num) + ")";
						string commandText14 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText14, null, ref RecrodAffected);
					}
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblEmployeeAttendance");
				text4 = " insert into  tblEmployeeAttendance (Employee_Attendance_ID,Shop_ID,Employee_ID,Attendance_Date,Time_IN,Time_OUT,Status,Comments)  select Employee_Attendance_ID,Shop_ID,Employee_ID,Attendance_Date,Time_IN,Time_OUT,Status,Comments from " + text + "tblEmployeeAttendance  Where Shop_ID = " + Conversions.ToString(shopid) + " AND Attendance_Date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText15 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText15, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblExchangeRequests");
				text4 = " insert into  tblExchangeRequests (erf_id,shop_id,member_id,sale_id,erf_no,issue_date,comments,Machine,Hand,Dry_Clean,Bleached,Rubbed,Tumbler,Sun,Shade,Dryer,Customer_name,Member_shop_id )  select erf_id,shop_id,member_id,sale_id,erf_no,issue_date,comments,Machine,Hand,Dry_Clean,Bleached,Rubbed,Tumbler,Sun,Shade,Dryer,Customer_name,Member_shop_id  from " + text + "tblExchangeRequests  where shop_id = " + Conversions.ToString(shopid) + "AND issue_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText16 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText16, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblExchangeRequestItems");
				text4 = "  insert into  tblExchangeRequestItems (erf_item_id,erf_id,product_item_id,Customer_comm,Pay_AT_shop_date,pay_at_shop_comm,disp_to_ho_date,recv_at_ho_date,decision_at_ho_date,ho_decision,decision_at_ho_comm,send_to_shop_date,recv_at_shop_from_ho_date,Close_at_shop_date,Close_at_shop_comm,time_barred_date,time_barred_comm,verify_at_ho_date,verify_at_ho_comm,Current_Price,Discount,Member_Percentage,Shop_ID)  select erf_item_id,erf_id,product_item_id,Customer_comm,Pay_AT_shop_date,pay_at_shop_comm,disp_to_ho_date,recv_at_ho_date,decision_at_ho_date,ho_decision,decision_at_ho_comm,send_to_shop_date,recv_at_shop_from_ho_date,Close_at_shop_date,Close_at_shop_comm,time_barred_date,time_barred_comm,verify_at_ho_date,verify_at_ho_comm,Current_Price,Discount,Member_Percentage,Shop_ID from " + text + "tblExchangeRequestItems  Where Shop_ID = " + Conversions.ToString(shopid) + " AND erf_id in (select erf_id from tblExchangeRequests)";
				string commandText17 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText17, null, ref RecrodAffected);
				text4 = (" select isnull(max(erf_id),0)  from " + text + "tblExchangeRequests  where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = (" select isnull(max(erf_id),0)  from tblExchangeRequests  where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into  tblExchangeRequests (erf_id,shop_id,member_id,sale_id,erf_no,issue_date,comments,Machine,Hand,Dry_Clean,Bleached,Rubbed,Tumbler,Sun,Shade,Dryer,Customer_name,Member_shop_id)  select erf_id,shop_id,member_id,sale_id,erf_no,issue_date,comments,Machine,Hand,Dry_Clean,Bleached,Rubbed,Tumbler,Sun,Shade,Dryer,Customer_name,Member_shop_id  from " + text + "tblExchangeRequests  where shop_id = " + Conversions.ToString(shopid) + " and erf_id= " + Conversions.ToString(num) + " ";
					string commandText18 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText18, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblExchangeRequestItems");
					text4 = "  insert into  tblExchangeRequestItems (erf_item_id,erf_id,product_item_id,Customer_comm,Pay_AT_shop_date,pay_at_shop_comm,disp_to_ho_date,recv_at_ho_date,decision_at_ho_date,ho_decision,decision_at_ho_comm,send_to_shop_date,recv_at_shop_from_ho_date,Close_at_shop_date,Close_at_shop_comm,time_barred_date,time_barred_comm,verify_at_ho_date,verify_at_ho_comm,Current_Price,Discount,Member_Percentage,Shop_ID)  select erf_item_id,erf_id,product_item_id,Customer_comm,Pay_AT_shop_date,pay_at_shop_comm,disp_to_ho_date,recv_at_ho_date,decision_at_ho_date,ho_decision,decision_at_ho_comm,send_to_shop_date,recv_at_shop_from_ho_date,Close_at_shop_date,Close_at_shop_comm,time_barred_date,time_barred_comm,verify_at_ho_date,verify_at_ho_comm,Current_Price,Discount,Member_Percentage,Shop_ID from " + text + "tblExchangeRequestItems  Where Shop_ID = " + Conversions.ToString(shopid) + " AND erf_id in (select erf_id from tblExchangeRequests where erf_id = " + Conversions.ToString(num) + ")";
					string commandText19 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText19, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlCOAMain");
				text4 = " set identity_insert tblGlCOAMain on insert into tblGlCOAMain (coa_main_id,main_code,main_title,main_type)  select coa_main_id,main_code,main_title,main_type  from " + text + "tblGlCOAMain  set identity_insert tblGlCOAMain off ";
				string commandText20 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText20, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlCOAMainSub");
				text4 = " set identity_insert tblGlCOAMainSub on insert into tblGlCOAMainSub (main_sub_id,coa_main_id,sub_code,sub_title )  select main_sub_id,coa_main_id,sub_code,sub_title   from " + text + "tblGlCOAMainSub  WHERE coa_main_id IN (select coa_main_id from tblGlCOAMain) set identity_insert tblGlCOAMainSub off ";
				string commandText21 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText21, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlCOAMainSubSub");
				text4 = " set identity_insert tblGlCOAMainSubSub on insert into tblGlCOAMainSubSub(main_sub_sub_id,main_sub_id,sub_sub_code,sub_sub_title,account_type,DrBS_note_id,CrBS_note_id,PL_note_id)  select main_sub_sub_id,main_sub_id,sub_sub_code,sub_sub_title,account_type,DrBS_note_id,CrBS_note_id,PL_note_id  from " + text + "tblGlCOAMainSubSub  WHERE main_sub_id IN (select main_sub_id from tblGlCOAMainSub) set identity_insert tblGlCOAMainSubSub off ";
				string commandText22 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText22, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlCOAMainSubSubDetail");
				text4 = " set identity_insert tblGlCOAMainSubSubDetail ON insert into tblGlCOAMainSubSubDetail(coa_detail_id,main_sub_sub_id,detail_code,detail_title,end_date)  select coa_detail_id,main_sub_sub_id,detail_code,detail_title,end_date  from " + text + "tblGlCOAMainSubSubDetail WHERE main_sub_sub_id IN (select main_sub_sub_id from tblGlCOAMainSubSub) set identity_insert tblGlCOAMainSubSubDetail OFF ";
				string commandText23 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText23, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGLConfiguration");
				text4 = " set identity_insert tblGLConfiguration ON insert into tblGLConfiguration(config_id,config_no,config_name,config_value)  select config_id,config_no,config_name,config_value  from " + text + "tblGLConfiguration  set identity_insert tblGLConfiguration OFF ";
				string commandText24 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText24, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlVoucher");
				text4 = " set identity_insert tblGlVoucher ON  insert into tblGlVoucher (voucher_id,location_id,voucher_code,finiancial_year_id,voucher_type_id,voucher_month,voucher_no,voucher_date,paid_to,coa_detail_id,cheque_no,cheque_date,cheque_paid,cheque_paid_date,post,other_voucher,source,cheque_credited,temp_voucher_id,due_date,shop_id,shop_code)  select voucher_id,location_id,voucher_code,finiancial_year_id,voucher_type_id,voucher_month,voucher_no,voucher_date,paid_to,coa_detail_id,cheque_no,cheque_date,cheque_paid,cheque_paid_date,post,other_voucher,source,cheque_credited,temp_voucher_id,due_date,shop_id,shop_code from " + text + "tblGlVoucher Where shop_id = " + Conversions.ToString(shopid) + " AND voucher_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "'  set identity_insert tblGlVoucher OFF ";
				string commandText25 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText25, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlVoucherDetail");
				text4 = " set identity_insert tblGlVoucherDetail ON  insert into tblGlVoucherDetail (voucher_detail_id,voucher_id,location_id,coa_detail_id,comments,debit_amount,credit_amount,cost_center_id,sp_refrence,direction,shop_id)  select voucher_detail_id,voucher_id,location_id,coa_detail_id,comments,debit_amount,credit_amount,cost_center_id,sp_refrence,direction,shop_id  from " + text + "tblGlVoucherDetail  Where shop_id = " + Conversions.ToString(shopid) + " AND voucher_id IN (SELECT voucher_id FROM tblGlVoucher ) set identity_insert tblGlVoucherDetail OFF";
				string commandText26 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText26, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGRNPosting");
				text4 = " set identity_insert tblGRNPosting ON insert into  tblGRNPosting (GRN_CostPosting_ID,Posting_Timestamp,UserName,Posting_Date)  select GRN_CostPosting_ID,Posting_Timestamp,UserName,Posting_Date from " + text + "tblGRNPosting  set identity_insert tblGRNPosting OFF ";
				string commandText27 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText27, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblLanguageBasedControls");
				text4 = " set identity_insert tblLanguageBasedControls ON insert into  tblLanguageBasedControls (ID,FormID,ControlType,ControlName,ENGL_US,Urdu_PK,Arabic_UAE, swedish, other)  select ID,FormID,ControlType,ControlName,ENGL_US,Urdu_PK,Arabic_UAE, swedish, other  from " + text + "tblLanguageBasedControls  set identity_insert tblLanguageBasedControls OFF ";
				string commandText28 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText28, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblMemberInfo");
				text4 = " insert into tblMemberInfo  (member_id,shop_id,member_no,member_ref_no,fee_exemption,  member_type_id,start_date,expiry_date,member_name,member_occupation,  spouse_name,spouse_occupation,house_address,block_address,street_address,  city_ID,City_Area_ID,country,email,phone_Res,phone_Off,phone_Mobile,  status,mailing_status,group_id,card_duplicate_no,comments,member_dob,  member_anni,nic_no,gender,end_date,Member_Security_Code,credit_limit,  allow_credit,Cust_Address,member_redemption_shop_id,gl_acc_member,Card_Approval, alternate_card_no, family_code,Card_pin_code,GST_Reg_No,ThirdPrtyIntg, CustomerTitle, DefaultBranch,Mobile_Network,Marital_Status,InvoiceNo,customerwebid, external_security_code,external_reference,EnteredBy,EnteredDate,EditedBy,EditedDate,Source)  select member_id,shop_id,member_no,member_ref_no,fee_exemption,  member_type_id,start_date,expiry_date,member_name,member_occupation,  spouse_name,spouse_occupation,house_address,block_address,street_address,  city_ID,City_Area_ID,country,email,phone_Res,phone_Off,phone_Mobile,  status,mailing_status,group_id,card_duplicate_no,comments,member_dob,  member_anni,nic_no,gender,end_date,Member_Security_Code,credit_limit,  allow_credit, Cust_Address, member_redemption_shop_id, gl_acc_member,Card_Approval, alternate_card_no, family_code,Card_pin_code,GST_Reg_No,ThirdPrtyIntg, CustomerTitle, DefaultBranch,Mobile_Network,  Marital_Status,InvoiceNo ,customerwebid, external_security_code,external_reference,EnteredBy,EnteredDate,EditedBy,EditedDate,Source  from  " + text + "tblMemberInfo  ";
				string commandText29 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText29, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblMemberClosing");
				text4 = " insert into  tblMemberClosing (member_closing_id,member_id,shop_id,closing_date,closing_balance,comments,transcation_time,Exchange_Rate)  select member_closing_id,member_id,shop_id,closing_date,closing_balance,comments,transcation_time,Exchange_Rate from " + text + "tblMemberClosing  Where shop_id = " + Conversions.ToString(shopid) + "AND closing_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText30 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText30, null, ref RecrodAffected);
				text4 = (" select isnull(max(member_closing_id),0)  from " + text + "tblMemberClosing  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = (" select isnull(max(member_closing_id),0)  from tblMemberClosing  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into  tblMemberClosing (member_closing_id,member_id,shop_id,closing_date,closing_balance,comments,transcation_time,Exchange_Rate)  select member_closing_id,member_id,shop_id,closing_date,closing_balance,comments,transcation_time,Exchange_Rate from " + text + "tblMemberClosing  Where shop_id = " + Conversions.ToString(shopid) + " and member_closing_id = " + Conversions.ToString(num) + " ";
					string commandText31 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText31, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblMemberReceipts");
				text4 = " select pk_id  from " + text + "tblMemberReceipts  Where shop_id = " + Conversions.ToString(shopid) + " AND transaction_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = " insert into  tblMemberReceipts (pk_id,member_receipt_id,shop_id,member_id,receipt_no,transaction_date,amount,bank_name,cheque_no,payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Exchange_Rate,PaymentID_543Pay,ResCode_543Pay,ResMsg_543Pay,RefNum_543Pay)  select pk_id,member_receipt_id,shop_id,member_id,receipt_no,transaction_date,amount,bank_name,cheque_no,payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Exchange_Rate,PaymentID_543Pay,ResCode_543Pay,ResMsg_543Pay,RefNum_543Pay  from " + text + "tblMemberReceipts  Where shop_id = " + Conversions.ToString(shopid) + "AND transaction_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "'  ";
				string commandText32 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText32, null, ref RecrodAffected);
				text4 = " insert into tblAccountTransactions (account_record_id,shop_id,account_id,transaction_date,GST,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate)  select account_record_id,shop_id,account_id,transaction_date,GST,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate  from " + text + "tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + " AND transaction_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' and Entity_Id in (select member_receipt_id from tblMemberReceipts) and credit_for = 'Customer Sales' ";
				string commandText33 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText33, null, ref RecrodAffected);
				text4 = (" select isnull(max(pk_id),0)  from " + text + "tblMemberReceipts  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = (" select isnull(max(pk_id),0)  from  tblMemberReceipts  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into  tblMemberReceipts (pk_id,member_receipt_id,shop_id,member_id,receipt_no,transaction_date,amount,bank_name,cheque_no,payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Exchange_Rate,PaymentID_543Pay,ResCode_543Pay,ResMsg_543Pay,RefNum_543Pay)  select pk_id,member_receipt_id,shop_id,member_id,receipt_no,transaction_date,amount,bank_name,cheque_no,payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Exchange_Rate,PaymentID_543Pay,ResCode_543Pay,ResMsg_543Pay,RefNum_543Pay  from " + text + "tblMemberReceipts  Where shop_id = " + Conversions.ToString(shopid) + " and pk_id = " + Conversions.ToString(num) + "  ";
					string commandText34 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText34, null, ref RecrodAffected);
					text4 = " insert into tblAccountTransactions (account_record_id,shop_id,account_id,transaction_date,GST,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate)  select account_record_id,shop_id,account_id,transaction_date,GST,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate  from " + text + "tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + " and Entity_id = " + Conversions.ToString(num) + " and credit_for = 'Customer Sales' ";
					string commandText35 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText35, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblMushroomCommon");
				text4 = " set identity_insert tblMushroomCommon ON insert into tblMushroomCommon (mushroom_common_id,expiry_service,membership_fee,renewal_fee,membership_card_expiry,psr_expiry,shop_priority_date,shop_priority_validity,membership_duration,Membership_Signature,LM,TM,label_type,production_product_detail,STR_product_name_report,replication_status )  select mushroom_common_id,expiry_service,membership_fee,renewal_fee,membership_card_expiry,psr_expiry,shop_priority_date,shop_priority_validity,membership_duration,Membership_Signature,LM,TM,label_type,production_product_detail,STR_product_name_report,replication_status   from " + text + "tblMushroomCommon  set identity_insert tblMushroomCommon OFF ";
				string commandText36 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText36, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblPaymentType");
				text4 = " set identity_insert tblPaymentType ON insert into tblPaymentType  (payment_type_id,  payment_type)  select payment_type_id,  payment_type  from  " + text + "tblPaymentType   set identity_insert tblPaymentType OFF";
				string commandText37 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText37, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblVendorCost");
				text4 = " set identity_insert tblVendorCost ON insert into tblVendorCost  (id,  ProductItemId,  VendorCost,  DiscountPercentage,  Discount,  PurchasQty,  FOC )  select id,  ProductItemId,  VendorCost,  DiscountPercentage,  Discount,  PurchasQty,  FOC  from  " + text + "tblVendorCost   set identity_insert tblVendorCost OFF";
				string commandText38 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText38, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblPhysicalInventoryChecks");
				if (Operators.CompareString(dateTime.Date.ToString("yyyy-MM-dd"), objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd"), TextCompare: false) == 0)
				{
					text4 = " select pcheck_id,shop_id,check_date,user_id,status from " + text + "tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(shopid) + " AND check_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.AddDays(-1.0).ToString("yyyy-MM-dd") + "' ";
					dataTable.Clear();
					dataTable = SQLHelper.GetDataTable(text4, sqlTransaction);
					if (dataTable.Rows.Count > 0)
					{
						text4 = " insert into  tblPhysicalInventoryChecks (pcheck_id,shop_id,check_date,user_id,status,Exchange_Rate)  select pcheck_id,shop_id,check_date,user_id,status,Exchange_Rate from " + text + "tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(shopid) + " AND check_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.AddDays(-1.0).ToString("yyyy-MM-dd") + "' ";
						string commandText39 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText39, null, ref RecrodAffected);
						Application.DoEvents();
						Bar.Value++;
						Application.DoEvents();
						SetStatusMessage("tblPhysicalInventoryItems");
						text4 = " insert into tblPhysicalInventoryItems  (pcheck_items_id,pcheck_id,shop_id,System_Quantity,Physical_Quantity,charged_to,comments,Product_price,Other_Discount_id,Other_Discount_amount,mem_Discount_amount,Product_Item_ID,Display_Item,cost_price,Exchange_Rate )  select pcheck_items_id,pcheck_id,shop_id,System_Quantity,Physical_Quantity,charged_to,comments,Product_price,Other_Discount_id,Other_Discount_amount,mem_Discount_amount,Product_Item_ID,Display_Item,cost_price,Exchange_Rate   from " + text + "tblPhysicalInventoryItems Where shop_id = " + Conversions.ToString(shopid) + " and pcheck_id in (select pcheck_id from tblPhysicalInventoryChecks )";
						string commandText40 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText40, null, ref RecrodAffected);
						Application.DoEvents();
						Bar.Value++;
						Application.DoEvents();
						SetStatusMessage("tblAuditRFID");
						text4 = " set identity_insert tblAuditRFID ON  insert into tblAuditRFID ([ID], [RFID], [ProductItemId], [TransactionDate], [AuditID], [ShopID], [Flag], [PreviousLocationID])  select [ID], [RFID], [ProductItemId], [TransactionDate], [AuditID], [ShopID], [Flag], [PreviousLocationID]  from " + text + "tblAuditRFID where ShopID = " + Conversions.ToString(shopid) + " and AuditID in (select pcheck_id from tblPhysicalInventoryChecks ) set identity_insert tblAuditRFID OFF";
						string commandText41 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText41, null, ref RecrodAffected);
					}
					else
					{
						text4 = (" select isnull(max(pcheck_id),0)  from " + text + "tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
						num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
						text4 = (" select isnull(max(pcheck_id),0)  from tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
						num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
						if (num > num2)
						{
							text4 = " insert into  tblPhysicalInventoryChecks (pcheck_id,shop_id,check_date,user_id,status,Exchange_Rate)  select pcheck_id,shop_id,check_date,user_id,status,Exchange_Rate  from " + text + "tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(shopid) + " and pcheck_id = " + Conversions.ToString(num) + " ";
							string commandText42 = text4;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText42, null, ref RecrodAffected);
							Application.DoEvents();
							Bar.Value++;
							Application.DoEvents();
							SetStatusMessage("tblPhysicalInventoryItems");
							text4 = " insert into tblPhysicalInventoryItems  (pcheck_items_id,pcheck_id,shop_id,System_Quantity,Physical_Quantity,charged_to,comments,Product_price,Other_Discount_id,Other_Discount_amount,mem_Discount_amount,Product_Item_ID,Display_Item,cost_price,Exchange_Rate )  select pcheck_items_id,pcheck_id,shop_id,System_Quantity,Physical_Quantity,charged_to,comments,Product_price,Other_Discount_id,Other_Discount_amount,mem_Discount_amount,Product_Item_ID,Display_Item,cost_price,Exchange_Rate   from " + text + "tblPhysicalInventoryItems Where shop_id = " + Conversions.ToString(shopid) + " and pcheck_id in (select pcheck_id from tblPhysicalInventoryChecks where pcheck_id  = " + Conversions.ToString(num) + " ) ";
							string commandText43 = text4;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText43, null, ref RecrodAffected);
							Application.DoEvents();
							Bar.Value++;
							Application.DoEvents();
							SetStatusMessage("tblAuditRFID");
							text4 = " set identity_insert tblAuditRFID ON  insert into tblAuditRFID ([ID], [RFID], [ProductItemId], [TransactionDate], [AuditID], [ShopID], [Flag], [PreviousLocationID])  select [ID], [RFID], [ProductItemId], [TransactionDate], [AuditID], [ShopID], [Flag], [PreviousLocationID]  from " + text + "tblAuditRFID where ShopID = " + Conversions.ToString(shopid) + " and AuditID in (select pcheck_id from tblPhysicalInventoryChecks where pcheck_id  = " + Conversions.ToString(num) + " ) set identity_insert tblAuditRFID OFF";
							string commandText44 = text4;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText44, null, ref RecrodAffected);
						}
					}
				}
				else
				{
					text4 = " select pcheck_id,shop_id,check_date,user_id,status from " + text + "tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(shopid) + " AND check_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
					dataTable.Clear();
					dataTable = SQLHelper.GetDataTable(text4, sqlTransaction);
					if (dataTable.Rows.Count > 0)
					{
						text4 = " insert into  tblPhysicalInventoryChecks (pcheck_id,shop_id,check_date,user_id,status,Exchange_Rate)  select pcheck_id,shop_id,check_date,user_id,status,Exchange_Rate  from " + text + "tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(shopid) + " AND check_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
						string commandText45 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText45, null, ref RecrodAffected);
						Application.DoEvents();
						Bar.Value++;
						Application.DoEvents();
						SetStatusMessage("tblPhysicalInventoryItems");
						text4 = " insert into tblPhysicalInventoryItems  (pcheck_items_id,pcheck_id,shop_id,System_Quantity,Physical_Quantity,charged_to,comments,Product_price,Other_Discount_id,Other_Discount_amount,mem_Discount_amount,Product_Item_ID,Display_Item,cost_price,Exchange_Rate )  select pcheck_items_id,pcheck_id,shop_id,System_Quantity,Physical_Quantity,charged_to,comments,Product_price,Other_Discount_id,Other_Discount_amount,mem_Discount_amount,Product_Item_ID,Display_Item,cost_price,Exchange_Rate   from " + text + "tblPhysicalInventoryItems Where shop_id = " + Conversions.ToString(shopid) + " and pcheck_id in (select pcheck_id from tblPhysicalInventoryChecks) ";
						string commandText46 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText46, null, ref RecrodAffected);
						Application.DoEvents();
						Bar.Value++;
						Application.DoEvents();
						SetStatusMessage("tblAuditRFID");
						text4 = " set identity_insert tblAuditRFID ON  insert into tblAuditRFID ([ID], [RFID], [ProductItemId], [TransactionDate], [AuditID], [ShopID], [Flag], [PreviousLocationID])  select [ID], [RFID], [ProductItemId], [TransactionDate], [AuditID], [ShopID], [Flag], [PreviousLocationID]  from " + text + "tblAuditRFID where ShopID = " + Conversions.ToString(shopid) + " and AuditID in (select pcheck_id from tblPhysicalInventoryChecks) set identity_insert tblAuditRFID OFF";
						string commandText47 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText47, null, ref RecrodAffected);
					}
					else
					{
						text4 = (" select isnull(max(pcheck_id),0)  from " + text + "tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
						num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
						text4 = (" select isnull(max(pcheck_id),0)  from tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
						num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
						if (num > num2)
						{
							text4 = " insert into  tblPhysicalInventoryChecks (pcheck_id,shop_id,check_date,user_id,status,Exchange_Rate)  select pcheck_id,shop_id,check_date,user_id,status,Exchange_Rate from " + text + "tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(shopid) + " and pcheck_id = " + Conversions.ToString(num) + " ";
							string commandText48 = text4;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText48, null, ref RecrodAffected);
							Application.DoEvents();
							Bar.Value++;
							Application.DoEvents();
							SetStatusMessage("tblPhysicalInventoryItems");
							text4 = " insert into tblPhysicalInventoryItems  (pcheck_items_id,pcheck_id,shop_id,System_Quantity,Physical_Quantity,charged_to,comments,Product_price,Other_Discount_id,Other_Discount_amount,mem_Discount_amount,Product_Item_ID,Display_Item,cost_price,Exchange_Rate )  select pcheck_items_id,pcheck_id,shop_id,System_Quantity,Physical_Quantity,charged_to,comments,Product_price,Other_Discount_id,Other_Discount_amount,mem_Discount_amount,Product_Item_ID,Display_Item,cost_price,Exchange_Rate   from " + text + "tblPhysicalInventoryItems Where shop_id = " + Conversions.ToString(shopid) + " and pcheck_id in (select pcheck_id from tblPhysicalInventoryChecks where pcheck_id = " + Conversions.ToString(num) + ") ";
							string commandText49 = text4;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText49, null, ref RecrodAffected);
							Application.DoEvents();
							Bar.Value++;
							Application.DoEvents();
							SetStatusMessage("tblAuditRFID");
							text4 = " set identity_insert tblAuditRFID ON  insert into tblAuditRFID ([ID], [RFID], [ProductItemId], [TransactionDate], [AuditID], [ShopID], [Flag], [PreviousLocationID])  select [ID], [RFID], [ProductItemId], [TransactionDate], [AuditID], [ShopID], [Flag], [PreviousLocationID]  from " + text + "tblAuditRFID where ShopID = " + Conversions.ToString(shopid) + " and AuditID in (select pcheck_id from tblPhysicalInventoryChecks where pcheck_id = " + Conversions.ToString(num) + ")  set identity_insert tblAuditRFID OFF";
							string commandText50 = text4;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText50, null, ref RecrodAffected);
						}
					}
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblPosCashFlowReport");
				text4 = " insert into tblPosCashFlowReport (POS_CashFlowRpt_ID,SDR_ID,Shop_ID,POS_name,SDR_Date,Pos_Msg,Physical_Cash_5,Physical_Cash_10,Physical_Cash_50,Physical_Cash_100,Physical_Cash_500,Physical_Cash_1000,Physical_Cash_5000,Physical_Cash_Other,Checked,Checked_Date,Updated_On,Transaction_Time,shift_name,Submitted_Cash,User_Name,Shift_Code,Physical_Cash_20,Exchange_Rate)  select POS_CashFlowRpt_ID,SDR_ID,Shop_ID,POS_name,SDR_Date,Pos_Msg,Physical_Cash_5,Physical_Cash_10,Physical_Cash_50,Physical_Cash_100,Physical_Cash_500,Physical_Cash_1000,Physical_Cash_5000,Physical_Cash_Other,Checked,Checked_Date,Updated_On,Transaction_Time,shift_name,Submitted_Cash,User_Name,Shift_Code,Physical_Cash_20,Exchange_Rate from " + text + "tblPosCashFlowReport  Where Shop_ID = " + Conversions.ToString(shopid) + "AND convert(datetime, convert (varchar ,left(SDR_Date,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText51 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText51, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblPosOpeningBalance");
				text4 = " insert into  tblPosOpeningBalance (Pos_open_balance_id,Dated,Opening_Balance,shop_id,System_cash,Physical_Cash,Cash_Difference,closing_balance,comments,transaction_time,Pos_name,Pos_Ref_no,Exchange_Rate)  select Pos_open_balance_id,Dated,Opening_Balance,shop_id,System_cash,Physical_Cash,Cash_Difference,closing_balance,comments,transaction_time,Pos_name,Pos_Ref_no,Exchange_Rate  from " + text + "tblPosOpeningBalance  Where shop_id = " + Conversions.ToString(shopid) + "AND convert(datetime, convert (varchar ,left(Dated,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText52 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText52, null, ref RecrodAffected);
				text4 = (" select max(POS_CashFlowRpt_ID)  from " + text + "tblPosCashFlowReport  Where Shop_ID = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = (" select max(POS_CashFlowRpt_ID)  from tblPosCashFlowReport  Where Shop_ID = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into tblPosCashFlowReport (POS_CashFlowRpt_ID,SDR_ID,Shop_ID,POS_name,SDR_Date,Pos_Msg,Physical_Cash_5,Physical_Cash_10,Physical_Cash_50,Physical_Cash_100,Physical_Cash_500,Physical_Cash_1000,Physical_Cash_5000,Physical_Cash_Other,Checked,Checked_Date,Updated_On,Transaction_Time,shift_name,Submitted_Cash,User_Name,Shift_Code,Physical_Cash_20,Exchange_Rate)  select POS_CashFlowRpt_ID,SDR_ID,Shop_ID,POS_name,SDR_Date,Pos_Msg,Physical_Cash_5,Physical_Cash_10,Physical_Cash_50,Physical_Cash_100,Physical_Cash_500,Physical_Cash_1000,Physical_Cash_5000,Physical_Cash_Other,Checked,Checked_Date,Updated_On,Transaction_Time,shift_name,Submitted_Cash,User_Name,Shift_Code,Physical_Cash_20,Exchange_Rate from " + text + "tblPosCashFlowReport  Where Shop_ID = " + Conversions.ToString(shopid) + "and POS_CashFlowRpt_ID = " + Conversions.ToString(num) + " ";
					string commandText53 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText53, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblPosOpeningBalance");
				text4 = (" select isnull(max(Pos_open_balance_id),0)  from " + text + "tblPosOpeningBalance  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = (" select isNull(max(Pos_open_balance_id),0)  from tblPosOpeningBalance  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into  tblPosOpeningBalance (Pos_open_balance_id,Dated,Opening_Balance,shop_id,System_cash,Physical_Cash,Cash_Difference,closing_balance,comments,transaction_time,Pos_name,Pos_Ref_no,Exchange_Rate)  select Pos_open_balance_id,Dated,Opening_Balance,shop_id,System_cash,Physical_Cash,Cash_Difference,closing_balance,comments,transaction_time,Pos_name,Pos_Ref_no,Exchange_Rate  from " + text + "tblPosOpeningBalance  Where shop_id = " + Conversions.ToString(shopid) + "and Pos_open_balance_id = " + Conversions.ToString(num) + " ";
					string commandText54 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText54, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Application.DoEvents();
				SetStatusMessage("tblPOSCashManagement");
				text4 = " insert into  tblPosCashManagement ([POSCashManagementID],[ShopID],[ShopClosingID],[POSCode],[POSDate],[CashCounted] ,[CashSubmitted],[ClosingCash],[Notes],[IsClosed],[NetSales],[Opening],[OpeningTime]  ,[CashSkimmed],[CashReceived],[CashDifference],[UserID],Exchange_Rate)  select [POSCashManagementID],[ShopID],[ShopClosingID],[POSCode],[POSDate],[CashCounted] ,[CashSubmitted],[ClosingCash],[Notes],[IsClosed],[NetSales],[Opening],[OpeningTime]  ,[CashSkimmed],[CashReceived],[CashDifference],[UserID],Exchange_Rate  from " + text + "tblPosCashManagement  Where shopid = " + Conversions.ToString(shopid) + " AND convert(datetime, convert (varchar ,left(POSDate,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText55 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText55, null, ref RecrodAffected);
				text4 = " insert into  tblPOSCashManagementDetail ([POSCashManagementDetailID],[POSCashManagementID],[ShopId],[ShopClosingID],[DetailDate] ,[Amount],[Notes],[Type],Exchange_Rate)  select [POSCashManagementDetailID],[POSCashManagementID],[ShopId],[ShopClosingID],[DetailDate] ,[Amount],[Notes],[Type],Exchange_Rate  from " + text + "tblPOSCashManagementDetail  Where shopid = " + Conversions.ToString(shopid) + " AND POSCashManagementID  in ( select POSCashManagementID from tblPosCashManagement where shopid = " + Conversions.ToString(shopid) + ")";
				string commandText56 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText56, null, ref RecrodAffected);
				text4 = (" select isnull(max(POSCashManagementID),0)  from " + text + "tblPOSCashManagement  Where shopid = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = ("Select isnull(max(POSCashManagementID), 0) from tblPOSCashManagement Where shopid = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into  tblPosCashManagement ([POSCashManagementID],[ShopID],[ShopClosingID],[POSCode],[POSDate],[CashCounted] ,[CashSubmitted],[ClosingCash],[Notes],[IsClosed],[NetSales],[Opening],[OpeningTime]  ,[CashSkimmed],[CashReceived],[CashDifference],[UserID],Exchange_Rate)  select [POSCashManagementID],[ShopID],[ShopClosingID],[POSCode],[POSDate],[CashCounted] ,[CashSubmitted],[ClosingCash],[Notes],[IsClosed],[NetSales],[Opening],[OpeningTime]  ,[CashSkimmed],[CashReceived],[CashDifference],[UserID],Exchange_Rate  from " + text + "tblPosCashManagement  Where shopid = " + Conversions.ToString(shopid) + " and POSCashManagementID = " + Conversions.ToString(num) + " ";
					string commandText57 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText57, null, ref RecrodAffected);
					text4 = " insert into  tblPOSCashManagementDetail ([POSCashManagementDetailID],[POSCashManagementID],[ShopId],[ShopClosingID],[DetailDate] ,[Amount],[Notes],[Type],Exchange_Rate)  select [POSCashManagementDetailID],[POSCashManagementID],[ShopId],[ShopClosingID],[DetailDate] ,[Amount],[Notes],[Type],Exchange_Rate  from " + text + "tblPOSCashManagementDetail  Where shopid = " + Conversions.ToString(shopid) + " and POSCashManagementID = " + Conversions.ToString(num) + " ";
					string commandText58 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText58, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Application.DoEvents();
				SetStatusMessage("tblShopCashManagement");
				text4 = " insert into  tblShopCashManagement ([Shopcashid],[shopid],[Start_time],[End_time],[Close_status],[Opening_cash],[Customer_receipt]  ,[From_Ho],[From_bank],[Expenses],[Supplier_payment],[Cash_To_Ho],[Cash_To_bank],[Skimmed_cash]     ,[Cash_To_POS],[System_cash],[Physical_cash],[Difference],[Cash_submitted],[Closing_cash_in_shop]         ,[Closing_cash_in_POS],[Cash_difference_at_POS],[Cash_difference_at_shop],[Cash_counted]    ,[Cash_submitted_to_bank],[Cash_submitted_to_Ho],[pos_submitted_cash],Exchange_Rate, Misc_Income,Other_InFlow,Other_OutFlow )  select [Shopcashid],[shopid],[Start_time],[End_time],[Close_status],[Opening_cash],[Customer_receipt]  ,[From_Ho],[From_bank],[Expenses],[Supplier_payment],[Cash_To_Ho],[Cash_To_bank],[Skimmed_cash]     ,[Cash_To_POS],[System_cash],[Physical_cash],[Difference],[Cash_submitted],[Closing_cash_in_shop]         ,[Closing_cash_in_POS],[Cash_difference_at_POS],[Cash_difference_at_shop],[Cash_counted]    ,[Cash_submitted_to_bank],[Cash_submitted_to_Ho],[pos_submitted_cash],Exchange_Rate  ,Misc_Income,Other_InFlow,Other_OutFlow from " + text + "tblShopCashManagement  Where shopid = " + Conversions.ToString(shopid) + " AND convert(datetime, convert (varchar ,left(start_time,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText59 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText59, null, ref RecrodAffected);
				text4 = (" select isnull(max(Shopcashid),0)  from " + text + "tblShopCashManagement  Where shopid = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = (" select isnull(max(Shopcashid),0)  from tblShopCashManagement  Where shopid = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into  tblShopCashManagement ([Shopcashid],[shopid],[Start_time],[End_time],[Close_status],[Opening_cash],[Customer_receipt]  ,[From_Ho],[From_bank],[Expenses],[Supplier_payment],[Cash_To_Ho],[Cash_To_bank],[Skimmed_cash]     ,[Cash_To_POS],[System_cash],[Physical_cash],[Difference],[Cash_submitted],[Closing_cash_in_shop]         ,[Closing_cash_in_POS],[Cash_difference_at_POS],[Cash_difference_at_shop],[Cash_counted]    ,[Cash_submitted_to_bank],[Cash_submitted_to_Ho],[pos_submitted_cash],Exchange_Rate, Misc_Income,Other_InFlow,Other_OutFlow )  select [Shopcashid],[shopid],[Start_time],[End_time],[Close_status],[Opening_cash],[Customer_receipt]  ,[From_Ho],[From_bank],[Expenses],[Supplier_payment],[Cash_To_Ho],[Cash_To_bank],[Skimmed_cash]     ,[Cash_To_POS],[System_cash],[Physical_cash],[Difference],[Cash_submitted],[Closing_cash_in_shop]         ,[Closing_cash_in_POS],[Cash_difference_at_POS],[Cash_difference_at_shop],[Cash_counted]    ,[Cash_submitted_to_bank],[Cash_submitted_to_Ho],[pos_submitted_cash],Exchange_Rate  ,Misc_Income,Other_InFlow,Other_OutFlow from " + text + "tblShopCashManagement  Where shopid = " + Conversions.ToString(shopid) + "and Shopcashid = " + Conversions.ToString(num) + " ";
					string commandText60 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText60, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblProductItem");
				text4 = " set identity_insert tblProductItem ON insert into tblProductItem  (Product_Item_ID,Product_ID,Size_ID,Product_Combinition_ID,Avg_Cost_Price,  CustomerSKUCode,Combinition_id,CustomerSKUCode2,CustomerSKUCode3,  CustomerSKUCode4,CustomerSKUCode5,SPCommission,SPCommissionType,OnlineVariantId,ShopifyInventoryItemId, WholeSalePrice ) select Product_Item_ID,Product_ID,Size_ID,Product_Combinition_ID,Avg_Cost_Price,  CustomerSKUCode, Combinition_id ,CustomerSKUCode2,CustomerSKUCode3, CustomerSKUCode4,CustomerSKUCode5,SPCommission,SPCommissionType,OnlineVariantId,ShopifyInventoryItemId, WholeSalePrice from  " + text + "tblProductItem  set identity_insert tblProductItem OFF";
				string commandText61 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText61, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblProductsBlocked");
				text4 = " insert into  tblProductsBlocked (Shop_ID,Product_Item_ID)  select Shop_ID,Product_Item_ID from " + text + "tblProductsBlocked  Where Shop_ID = " + Conversions.ToString(shopid);
				string commandText62 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText62, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblPurchaseOrders");
				text4 = " insert into tblPurchaseOrders (po_id,po_no,po_date,po_inv_level,supplier_id,status,po_type,comments,Delivery_Date,Destination_address,Payment_Terms,po_ref_no,shop_id,UserType,Exchange_Rate,Made_By,Po_Status,Approved_By,Approved_Date,MRPOID,MRPOStatus)  select po_id,po_no,po_date,po_inv_level,supplier_id,status,po_type,comments,Delivery_Date,Destination_address,Payment_Terms,po_ref_no,shop_id,UserType,Exchange_Rate,Made_By,Po_Status,Approved_By,Approved_Date,MRPOID,MRPOStatus  from " + text + "tblPurchaseOrders  Where  shop_id = " + Conversions.ToString(shopid) + " AND po_date>='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText63 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText63, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblPOBudgetLimit");
				text4 = " set identity_insert tblPOBudgetLimit ON ";
				text4 = text4 + " insert into tblPOBudgetLimit (id,Month,Limit,Percentage_alert)  select id,Month,Limit,Percentage_alert  from " + text + "tblPOBudgetLimit  set identity_insert tblPOBudgetLimit OFF ";
				string commandText64 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText64, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblProductRFID");
				text4 = " set identity_insert tblProductRFID ON ";
				text4 = text4 + " insert into tblProductRFID (ProductRFID,ProductItemID,RFID,BatchNo,ExpiryDate,ShopID,DocumentID,DocumentRef, ProductCode, EnteredDateTime)  select ProductRFID,ProductItemID,RFID,BatchNo,ExpiryDate,ShopID,DocumentID,DocumentRef,ProductCode, EnteredDateTime  from " + text + "tblProductRFID  set identity_insert tblProductRFID OFF ";
				string commandText65 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText65, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblPurchaseOrderDetail");
				text4 = " insert into tblPurchaseOrderDetail (po_detail_id,po_id,product_item_id,po_qty,Comments,Product_Unit_Price,Purchase_Unit,Purchase_factor,Net_Unit_Rate,SaleTax,Product_Retail_Price,Supplier_Article_code,shop_id,UserType,Exchange_Rate,Product_Sampling,Product_Scheme,TaxCode,TaxCodeID,Total_ST_Amount,Tax_At_Retail_Price,original_qty,discpercent,discvalue,disctotal,salestaxpercent)  select po_detail_id,po_id,product_item_id,po_qty,Comments,Product_Unit_Price,Purchase_Unit,Purchase_factor,Net_Unit_Rate,SaleTax,Product_Retail_Price,Supplier_Article_code,shop_id,UserType,Exchange_Rate,Product_Sampling,Product_Scheme,TaxCode,TaxCodeID,Total_ST_Amount,Tax_At_Retail_Price,original_qty,discpercent,discvalue,disctotal,salestaxpercent  from " + text + "tblPurchaseOrderDetail  Where shop_id = " + Conversions.ToString(shopid) + " AND po_id  IN (SELECT po_id FROM tblPurchaseOrders) ";
				string commandText66 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText66, null, ref RecrodAffected);
				text4 = " SELECT isnull(max(po_id),0) FROM " + text + " tblPurchaseOrders WHERE shop_id= " + Conversions.ToString(shopid) + " AND UserType = 'Shop'";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = " SELECT isnull(max(po_id),0) FROM tblPurchaseOrders WHERE shop_id= " + Conversions.ToString(shopid) + " AND UserType = 'Shop'";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblPurchaseOrders");
					text4 = " insert into tblPurchaseOrders (po_id,po_no,po_date,po_inv_level,supplier_id,status,po_type,comments,Delivery_Date,Destination_address,Payment_Terms,po_ref_no,shop_id,UserType,Exchange_Rate,Made_By,Po_Status,Approved_By,Approved_Date,MRPOID,MRPOStatus)  select po_id,po_no,po_date,po_inv_level,supplier_id,status,po_type,comments,Delivery_Date,Destination_address,Payment_Terms,po_ref_no,shop_id,UserType,Exchange_Rate,Made_By,Po_Status,Approved_By,Approved_Date,MRPOID,MRPOStatus  from " + text + "tblPurchaseOrders  Where  shop_id = " + Conversions.ToString(shopid) + " and PO_id= " + Conversions.ToString(num) + " ";
					string commandText67 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText67, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblPurchaseOrderDetail");
					text4 = " insert into tblPurchaseOrderDetail (po_detail_id,po_id,product_item_id,po_qty,Comments,Product_Unit_Price,Purchase_Unit,Purchase_factor,Net_Unit_Rate,SaleTax,Product_Retail_Price,Supplier_Article_code,shop_id,UserType,Exchange_Rate,Product_Sampling,Product_Scheme,TaxCode,TaxCodeID,Total_ST_Amount,Tax_At_Retail_Price,original_qty,discpercent,discvalue,disctotal,salestaxpercent)  select po_detail_id,po_id,product_item_id,po_qty,Comments,Product_Unit_Price,Purchase_Unit,Purchase_factor,Net_Unit_Rate,SaleTax,Product_Retail_Price,Supplier_Article_code,shop_id,UserType,Exchange_Rate,Product_Sampling,Product_Scheme,TaxCode,TaxCodeID,Total_ST_Amount,Tax_At_Retail_Price,original_qty,discpercent,discvalue,disctotal,salestaxpercent  from " + text + "tblPurchaseOrderDetail  Where shop_id = " + Conversions.ToString(shopid) + " AND po_id = " + Conversions.ToString(num) + " ";
					string commandText68 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText68, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblRCMSConfiguration");
				text4 = " set identity_insert tblRCMSConfiguration ON insert into tblRCMSConfiguration   (config_id,  config_no,  config_name,  config_value)   select config_id,  config_no,  config_name,  config_value  from  " + text + "tblRCMSConfiguration  set identity_insert tblRCMSConfiguration OFF";
				string commandText69 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText69, null, ref RecrodAffected);
				try
				{
					text4 = "update tblRCMSConfiguration set config_value='" + text7 + "' where config_name='Schema_Version'";
					string commandText70 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText70, null, ref RecrodAffected);
				}
				catch (Exception ex15)
				{
					ProjectData.SetProjectError(ex15);
					Exception ex16 = ex15;
					ProjectData.ClearProjectError();
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblReportsSchedule");
				text4 = " set identity_insert tblReportsSchedule ON insert into  tblReportsSchedule (Report_schedule_id,User_id,Report_no,Form_id,Template_id,SMS_report_no)  select Report_schedule_id,User_id,Report_no,Form_id,Template_id,SMS_report_no from " + text + "tblReportsSchedule  set identity_insert tblReportsSchedule OFF ";
				string commandText71 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText71, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblReportTemplateMain");
				text4 = " set identity_insert tblReportTemplateMain ON insert into tblReportTemplateMain (TEMPLATE_MAIN_ID,REPORT_REFERENCE,TEMPLATE_NAME,REPORT_TITLE_NAME,DEFAULT_FLAG,DATE_TYPE_RANGE_FLAG_FROM,FROM_DATE,TO_DATE,RELATIVE_DAYS_FROM,FROM_PRODUCT_CODE,TO_PRODUCT_CODE,BASIC_ADVANCE_QUERY_TYPE_FLAG,ADVANCE_QUERY,ADVANCE_COMMENTS,LINE_ITEM,CATEGORY,GROUPS,SHOPS,SALESPERSON,PRODUCT_BASE_ATTRIBUTE_1,PRODUCT_BASE_ATTRIBUTE_2,DATE_TYPE_RANGE_FLAG_TO,RELATIVE_DAYS_TO)  select TEMPLATE_MAIN_ID,REPORT_REFERENCE,TEMPLATE_NAME,REPORT_TITLE_NAME,DEFAULT_FLAG,DATE_TYPE_RANGE_FLAG_FROM,FROM_DATE,TO_DATE,RELATIVE_DAYS_FROM,FROM_PRODUCT_CODE,TO_PRODUCT_CODE,BASIC_ADVANCE_QUERY_TYPE_FLAG,ADVANCE_QUERY,ADVANCE_COMMENTS,LINE_ITEM,CATEGORY,GROUPS,SHOPS,SALESPERSON,PRODUCT_BASE_ATTRIBUTE_1,PRODUCT_BASE_ATTRIBUTE_2,DATE_TYPE_RANGE_FLAG_TO,RELATIVE_DAYS_TO  from " + text + "tblReportTemplateMain  set identity_insert tblReportTemplateMain OFF ";
				string commandText72 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText72, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblReportTemplateDetail");
				text4 = " set identity_insert tblReportTemplateDetail ON insert into tblReportTemplateDetail (TEMPLATE_DETAIL_ID,TEMPLATE_MAIN_ID,KEY_NAME,KEY_VALUES)  select TEMPLATE_DETAIL_ID,TEMPLATE_MAIN_ID,KEY_NAME,KEY_VALUES  from " + text + "tblReportTemplateDetail  WHERE TEMPLATE_MAIN_ID IN (SELECT TEMPLATE_MAIN_ID FROM tblReportTemplateMain)  set identity_insert tblReportTemplateDetail OFF ";
				string commandText73 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText73, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDiscountTemplateMain");
				text4 = " set identity_insert tblDiscountTemplateMain ON insert into tblDiscountTemplateMain ([TEMPLATE_MAIN_ID],\t[DISCOUNT_ID],[REPORT_REFERENCE],[TEMPLATE_NAME],[REPORT_TITLE_NAME],[DEFAULT_FLAG],[DATE_TYPE_RANGE_FLAG_FROM],[FROM_DATE],[TO_DATE],[RELATIVE_DAYS_FROM],[FROM_PRODUCT_CODE],[TO_PRODUCT_CODE],[BASIC_ADVANCE_QUERY_TYPE_FLAG],[ADVANCE_QUERY],[ADVANCE_COMMENTS],[LINE_ITEM],[CATEGORY],[GROUPS],[SHOPS],[SALESPERSON],[PRODUCT_BASE_ATTRIBUTE_1],[PRODUCT_BASE_ATTRIBUTE_2],[DATE_TYPE_RANGE_FLAG_TO],[RELATIVE_DAYS_TO],[Products_Query])  select [TEMPLATE_MAIN_ID],\t[DISCOUNT_ID],[REPORT_REFERENCE],[TEMPLATE_NAME],[REPORT_TITLE_NAME],[DEFAULT_FLAG],[DATE_TYPE_RANGE_FLAG_FROM],[FROM_DATE],[TO_DATE],[RELATIVE_DAYS_FROM],[FROM_PRODUCT_CODE],[TO_PRODUCT_CODE],[BASIC_ADVANCE_QUERY_TYPE_FLAG],[ADVANCE_QUERY],[ADVANCE_COMMENTS],[LINE_ITEM],[CATEGORY],[GROUPS],[SHOPS],[SALESPERSON],[PRODUCT_BASE_ATTRIBUTE_1],[PRODUCT_BASE_ATTRIBUTE_2],[DATE_TYPE_RANGE_FLAG_TO],[RELATIVE_DAYS_TO],[Products_Query]   from " + text + "tblDiscountTemplateMain  set identity_insert tblDiscountTemplateMain OFF ";
				string commandText74 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText74, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDiscountTemplateDetail");
				text4 = " set identity_insert tblDiscountTemplateDetail ON insert into tblDiscountTemplateDetail (TEMPLATE_DETAIL_ID, TEMPLATE_MAIN_ID, KEY_NAME, KEY_VALUES)  select TEMPLATE_DETAIL_ID, TEMPLATE_MAIN_ID, KEY_NAME, KEY_VALUES  from " + text + "tblDiscountTemplateDetail  WHERE TEMPLATE_MAIN_ID IN (SELECT TEMPLATE_MAIN_ID FROM tblDiscountTemplateMain)  set identity_insert tblDiscountTemplateDetail OFF ";
				string commandText75 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText75, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSales");
				text4 = "  insert into  tblSales (sale_id,shop_id,member_id,sale_date,credit_card_id,invoice_no,invoice_type,adjustment_amount,GT_amount,Mark_Discount,NT_amount,adjustment_comments,user_id,pos_code,book_no,member_no,sale_ref_no,employee_id,cust_cash,cust_bal,Cust_name,isCreditSale,isMixSale,Cash_amt,Card_amt,vat,PointsEarned,PointsEarnedValue,PointsRedeemed,PointsRedeemedValue,memberShopID,external_ref_id,external_ref_type,Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId,IsMultiplePayments,CreditAmount,OfflineTillSaleID,  CustomerReceipt, CustomerPrevBalance   ,[TableDesc],[TableId],[TableStatus],[SaleReturningNo],[DMNO],[DNO], IsWebSale,CouponNo,Override_UserId, ShowTagPrice,TransactionId,IsManual,Vendor,gift_card_amt,SerialNumber,Additional_Comments,MobileNumber,Email,IsVoided,POSID,FBRInvoiceNo,FBRResponseCode,PaymentID_543Pay,ResCode_543Pay,ResMsg_543Pay,RefNum_543Pay,SaleReturnShopID,TourID,TouristID,Nationality,City,AdjustmentReasonId,MAKGlobalSyncStatus,ESD_INV_Code,ESD_INV_No,ESD_TPIN,ESD_FiscalCode,ESD_TerminalID,ESD_QRCode,OrderTypeID,BuyingPurposeID,CityName,AdvanceOrder_Id,LPONumber,NTNNumber,PrivilegedPerson,RegisterName,TaxAccountName,Currency_id , Currency_denomination,CurrencyCode, StoreCode, MajentoId,OriginalCurrencyPoints  ) select sale_id,shop_id,member_id,sale_date,credit_card_id,invoice_no,invoice_type,adjustment_amount,GT_amount,Mark_Discount,NT_amount,adjustment_comments,user_id,pos_code,book_no,member_no,sale_ref_no,employee_id,cust_cash,cust_bal,Cust_name,isCreditSale,isMixSale,Cash_amt,Card_amt,vat,PointsEarned,PointsEarnedValue,PointsRedeemed,PointsRedeemedValue,memberShopID,external_ref_id,external_ref_type,Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId,IsMultiplePayments,CreditAmount,OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance  ,[TableDesc],[TableId],[TableStatus],SaleReturningNo,DMNO,DNO, IsWebSale,CouponNo,Override_UserId, ShowTagPrice,TransactionId,IsManual,Vendor,gift_card_amt,SerialNumber,Additional_Comments,MobileNumber,Email,IsVoided,POSID,FBRInvoiceNo,FBRResponseCode,PaymentID_543Pay,ResCode_543Pay,ResMsg_543Pay,RefNum_543Pay,SaleReturnShopID,TourID,TouristID,Nationality,City,AdjustmentReasonId,MAKGlobalSyncStatus,ESD_INV_Code,ESD_INV_No,ESD_TPIN,ESD_FiscalCode,ESD_TerminalID,ESD_QRCode,OrderTypeID,BuyingPurposeID,CityName,AdvanceOrder_Id,LPONumber,NTNNumber,PrivilegedPerson,RegisterName,TaxAccountName,Currency_id , Currency_denomination,CurrencyCode, StoreCode, MajentoId,OriginalCurrencyPoints  from " + text + "tblSales  Where shop_id=" + Conversions.ToString(shopid) + "AND convert(datetime, convert (varchar ,left(sale_date,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "'  ";
				string commandText76 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText76, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalesLineItems");
				text4 = " insert into tblSalesLineItems (sale_line_item_id,shop_id,sale_id,Unit_price,discount_ID,product_discount_amount,mem_discount_amount,qty,is_return_item,Product_Item_ID,avg_Cost,product_adj_Discount,product_mkt_Discount,pro_vat,pro_weight,product_batch_no,Taged_Price,additional_tax_percent,additional_tax,Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit,employee_id,VendorId, vat_type,Loyality_CashDiscount,Loyality_EarnedPoints,DiscountCategory,PackSize,Con_Unit, CustomerDiscount, ShopShare,TaxCode,TaxCodeID,BarcodeType,CouponDisc,ReasonID,ReturnReason,SPCommValue, product_code,RRP, IsRelatedItem )  select sale_line_item_id,shop_id,sale_id,Unit_price,discount_ID,product_discount_amount,mem_discount_amount,qty,is_return_item,Product_Item_ID,avg_Cost,product_adj_Discount,product_mkt_Discount,pro_vat,pro_weight,product_batch_no,Taged_Price,additional_tax_percent,additional_tax,Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit,employee_id,VendorId, vat_type ,Loyality_CashDiscount,Loyality_EarnedPoints,DiscountCategory,PackSize,Con_Unit, CustomerDiscount, ShopShare,TaxCode,TaxCodeID,BarcodeType,CouponDisc,ReasonID,ReturnReason,SPCommValue, product_code,RRP, IsRelatedItem  from " + text + "tblSalesLineItems  Where shop_id= " + Conversions.ToString(shopid) + " and sale_id in (select sale_id from tblSales) ";
				string commandText77 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText77, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalesAdvanceOrders");
				text4 = "  insert into  tblSalesAdvanceOrders (sale_id, shop_id, member_id, sale_date, credit_card_id, invoice_no, invoice_type, adjustment_amount, GT_amount, Mark_Discount, NT_amount, adjustment_comments, user_id, pos_code, book_no, member_no, sale_ref_no, employee_id, cust_cash , cust_bal, Cust_name, isCreditSale, isMixSale, Cash_amt, Card_amt, vat, PointsEarned, PointsEarnedValue, PointsRedeemed, PointsRedeemedValue, memberShopID, external_ref_id, external_ref_type, Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId, IsMultiplePayments  , CreditAmount, OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance, TableDesc, TableId, TableStatus, SaleReturningNo, order_date, delivery_date, customer_address, customer_contact_no, AmountPaid, ref_type, status, SaleOrderTechnicalDetail, SaleOrderRemarks, Cancel_Amount, Status_Date, Try_Date,MobileNumber,Email,AdjustmentReasonId,CouponNo,LPONumber,NTNNumber,PrivilegedPerson,RegisterName,TaxAccountName,Nationality,OrderTypeID,BuyingPurposeID,CityName  ) select sale_id, shop_id, member_id, sale_date, credit_card_id, invoice_no, invoice_type, adjustment_amount, GT_amount, Mark_Discount, NT_amount, adjustment_comments, user_id, pos_code, book_no, member_no, sale_ref_no, employee_id, cust_cash , cust_bal, Cust_name, isCreditSale, isMixSale, Cash_amt, Card_amt, vat, PointsEarned, PointsEarnedValue, PointsRedeemed, PointsRedeemedValue, memberShopID, external_ref_id, external_ref_type, Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId, IsMultiplePayments  , CreditAmount, OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance, TableDesc, TableId, TableStatus, SaleReturningNo, order_date, delivery_date, customer_address, customer_contact_no, AmountPaid, ref_type, status, SaleOrderTechnicalDetail, SaleOrderRemarks, Cancel_Amount, Status_Date, Try_Date,MobileNumber,Email,AdjustmentReasonId,CouponNo,LPONumber,NTNNumber,PrivilegedPerson,RegisterName,TaxAccountName,Nationality,OrderTypeID,BuyingPurposeID,CityName  from " + text + "tblSalesAdvanceOrders  Where shop_id=" + Conversions.ToString(shopid) + "AND convert(datetime, convert (varchar ,left(sale_date,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "'  ";
				string commandText78 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText78, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalesLineItemsAdvanceOrders");
				text4 = " insert into tblSalesLineItemsAdvanceOrders (sale_line_item_id, shop_id, sale_id, Unit_price, discount_ID, product_discount_amount, mem_discount_amount, qty,  is_return_item, Product_Item_ID, avg_Cost, product_adj_Discount, product_mkt_Discount, pro_vat, pro_weight, product_batch_no, Taged_Price, additional_tax_percent, additional_tax, Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, employee_id, VendorId, Vat_Type, Loyality_CashDiscount, Loyality_EarnedPoints, DiscountCategory, Product_code, NestedItemId, Con_Unit, PackSize, CustomerDiscount, ShopShare, BarcodeType, TaxCode, TaxCodeID,IsCancelled,CouponDisc,RRP, IsRelatedItem)  select sale_line_item_id, shop_id, sale_id, Unit_price, discount_ID, product_discount_amount, mem_discount_amount, qty,  is_return_item, Product_Item_ID, avg_Cost, product_adj_Discount, product_mkt_Discount, pro_vat, pro_weight, product_batch_no, Taged_Price, additional_tax_percent, additional_tax, Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, employee_id, VendorId, Vat_Type, Loyality_CashDiscount, Loyality_EarnedPoints, DiscountCategory, Product_code, NestedItemId, Con_Unit, PackSize, CustomerDiscount, ShopShare, BarcodeType, TaxCode, TaxCodeID,IsCancelled,CouponDisc,RRP, IsRelatedItem  from " + text + "tblSalesLineItemsAdvanceOrders  Where shop_id= " + Conversions.ToString(shopid) + " and sale_id in (select sale_id from tblSalesAdvanceOrders) ";
				string commandText79 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText79, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSaleOrderCustomFieldsDetail");
				text4 = "set identity_insert tblSaleOrderCustomFieldsDetail ON  insert into tblSaleOrderCustomFieldsDetail  (ID, Shop_ID, Order_ID, CustomFieldID, FieldData)  select ID, Shop_ID, Order_ID, CustomFieldID, FieldData   from " + text + "tblSaleOrderCustomFieldsDetail  Where shop_id= " + Conversions.ToString(shopid) + " and Order_ID in (select sale_id from tblSalesAdvanceOrders)  set identity_insert tblSaleOrderCustomFieldsDetail off";
				string commandText80 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText80, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblFBRSales");
				text4 = "set identity_insert tblFBRSales ON  insert into tblFBRSales  (sale_id, shop_id, member_id, sale_date, credit_card_id, invoice_no, invoice_type, adjustment_amount, GT_amount, Mark_Discount, NT_amount, adjustment_comments, user_id, pos_code, book_no, member_no, sale_ref_no, employee_id, cust_cash, cust_bal, Cust_name, isCreditSale, isMixSale, Cash_amt, Card_amt, vat, PointsEarned, PointsEarnedValue, PointsRedeemed, PointsRedeemedValue, memberShopID, external_ref_id, external_ref_type, Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId, IsMultiplePayments, CreditAmount, OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance, TableDesc, TableId, TableStatus, SaleReturningNo, DMNO, DNO, IsWebSale, CouponNo, Override_UserId, ShowTagPrice, TransactionId, IsManual, Vendor, Gift_Card_amt, TransactionTime, SyncDate, UpdatedSyncDate, SerialNumber, Tender_Cash_Amount, Additional_Comments, IsVoided, MobileNumber, Email, FBRInvoiceNo, POSID, FBRResponseCode, ResCode_543Pay, ResMsg_543Pay, PaymentID_543Pay, RefNum_543Pay, SaleReturnShopID, TourID, TouristID, Nationality, City, shopid, FBR_SaleID)  select sale_id, shop_id, member_id, sale_date, credit_card_id, invoice_no, invoice_type, adjustment_amount, GT_amount, Mark_Discount, NT_amount, adjustment_comments, user_id, pos_code, book_no, member_no, sale_ref_no, employee_id, cust_cash, cust_bal, Cust_name, isCreditSale, isMixSale, Cash_amt, Card_amt, vat, PointsEarned, PointsEarnedValue, PointsRedeemed, PointsRedeemedValue, memberShopID, external_ref_id, external_ref_type, Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId, IsMultiplePayments, CreditAmount, OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance, TableDesc, TableId, TableStatus, SaleReturningNo, DMNO, DNO, IsWebSale, CouponNo, Override_UserId, ShowTagPrice, TransactionId, IsManual, Vendor, Gift_Card_amt, TransactionTime, SyncDate, UpdatedSyncDate, SerialNumber, Tender_Cash_Amount, Additional_Comments, IsVoided, MobileNumber, Email, FBRInvoiceNo, POSID, FBRResponseCode, ResCode_543Pay, ResMsg_543Pay, PaymentID_543Pay, RefNum_543Pay, SaleReturnShopID, TourID, TouristID, Nationality, City, shopid, FBR_SaleID   from " + text + "tblFBRSales  Where shop_id= " + Conversions.ToString(shopid) + "   set identity_insert tblFBRSales off";
				string commandText81 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText81, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblFBRSaleslineitems");
				text4 = "  insert into tblFBRSaleslineitems  (sale_line_item_id, shop_id, sale_id, Unit_price, discount_ID, product_discount_amount, mem_discount_amount, qty, is_return_item, Product_Item_ID, avg_Cost, product_adj_Discount, product_mkt_Discount, pro_vat, pro_weight, product_batch_no, Taged_Price, additional_tax_percent, additional_tax, Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, employee_id, VendorId, Vat_Type, Loyality_CashDiscount, Loyality_EarnedPoints, DiscountCategory, Product_code, NestedItemId, Con_Unit, PackSize, CustomerDiscount, ShopShare, TaxCode, TaxCodeID, BarcodeType, CouponDisc, ReasonID, ReturnReason, GRNDate, BatchNo, POSID, FBR_SaleID)  select sale_line_item_id, shop_id, sale_id, Unit_price, discount_ID, product_discount_amount, mem_discount_amount, qty, is_return_item, Product_Item_ID, avg_Cost, product_adj_Discount, product_mkt_Discount, pro_vat, pro_weight, product_batch_no, Taged_Price, additional_tax_percent, additional_tax, Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, employee_id, VendorId, Vat_Type, Loyality_CashDiscount, Loyality_EarnedPoints, DiscountCategory, Product_code, NestedItemId, Con_Unit, PackSize, CustomerDiscount, ShopShare, TaxCode, TaxCodeID, BarcodeType, CouponDisc, ReasonID, ReturnReason, GRNDate, BatchNo, POSID, FBR_SaleID   from " + text + "tblFBRSaleslineitems  Where shop_id= " + Conversions.ToString(shopid) + "   ";
				string commandText82 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText82, null, ref RecrodAffected);
				text4 = " insert into tblAccountTransactions (account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate)  select account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate  from " + text + "tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + " AND sale_id in (select sale_id from tblSales) and credit_for IN ( 'Cash Sales' ,'Credit Sales') ";
				string commandText83 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText83, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblsalestemp");
				text4 = "  insert into  tblsalestemp (sale_id, shop_id, member_id, sale_date, credit_card_id, invoice_no, invoice_type, adjustment_amount, GT_amount, Mark_Discount, NT_amount, adjustment_comments, user_id, pos_code, book_no, member_no, sale_ref_no, employee_id, cust_cash, cust_bal, Cust_name, isCreditSale, isMixSale, Cash_amt, Card_amt, vat, PointsEarned, PointsEarnedValue, PointsRedeemed, PointsRedeemedValue, memberShopID, external_ref_id, external_ref_type, Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId, IsMultiplePayments, CreditAmount, OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance, TableDesc, TableId, TableStatus, SaleReturningNo, DMNO, DNO, IsWebSale, CouponNo, Override_UserId, ShowTagPrice, TransactionId, IsManual, Vendor, Gift_Card_amt, TransactionTime, SerialNumber, SyncDate, UpdatedSyncDate, Tender_Cash_Amount, Additional_Comments, MobileNumber, Email, IsVoided, POSID, FBRInvoiceNo, FBRResponseCode, ResCode_543Pay, ResMsg_543Pay, PaymentID_543Pay, RefNum_543Pay, SaleReturnShopID, TourID, TouristID, Nationality, City, AdjustmentReasonId, MAKGlobalSyncStatus, ESD_INV_Code, ESD_INV_No, ESD_TPIN, ESD_FiscalCode, ESD_TerminalID, ESD_QRCode, OrderTypeID, BuyingPurposeID, CityName, AdvanceOrder_Id, LPONumber, NTNNumber, PrivilegedPerson, RegisterName, TaxAccountName, Currency_id, Currency_denomination, Status, CurrencyCode, StoreCode, MajentoId,OriginalCurrencyPoints  ) select sale_id, shop_id, member_id, sale_date, credit_card_id, invoice_no, invoice_type, adjustment_amount, GT_amount, Mark_Discount, NT_amount, adjustment_comments, user_id, pos_code, book_no, member_no, sale_ref_no, employee_id, cust_cash, cust_bal, Cust_name, isCreditSale, isMixSale, Cash_amt, Card_amt, vat, PointsEarned, PointsEarnedValue, PointsRedeemed, PointsRedeemedValue, memberShopID, external_ref_id, external_ref_type, Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId, IsMultiplePayments, CreditAmount, OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance, TableDesc, TableId, TableStatus, SaleReturningNo, DMNO, DNO, IsWebSale, CouponNo, Override_UserId, ShowTagPrice, TransactionId, IsManual, Vendor, Gift_Card_amt, TransactionTime, SerialNumber, SyncDate, UpdatedSyncDate, Tender_Cash_Amount, Additional_Comments, MobileNumber, Email, IsVoided, POSID, FBRInvoiceNo, FBRResponseCode, ResCode_543Pay, ResMsg_543Pay, PaymentID_543Pay, RefNum_543Pay, SaleReturnShopID, TourID, TouristID, Nationality, City, AdjustmentReasonId, MAKGlobalSyncStatus, ESD_INV_Code, ESD_INV_No, ESD_TPIN, ESD_FiscalCode, ESD_TerminalID, ESD_QRCode, OrderTypeID, BuyingPurposeID, CityName, AdvanceOrder_Id, LPONumber, NTNNumber, PrivilegedPerson, RegisterName, TaxAccountName, Currency_id, Currency_denomination, Status, CurrencyCode, StoreCode, MajentoId,OriginalCurrencyPoints  from " + text + "tblsalestemp  Where shop_id=" + Conversions.ToString(shopid) + "AND convert(datetime, convert (varchar ,left(sale_date,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "'  ";
				string commandText84 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText84, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalesLineItemsTemp");
				text4 = " insert into tblSalesLineItemsTemp (sale_line_item_id, shop_id, sale_id, Unit_price, discount_ID, product_discount_amount, mem_discount_amount, qty, is_return_item, Product_Item_ID, avg_Cost, product_adj_Discount, product_mkt_Discount, pro_vat, pro_weight, product_batch_no, Taged_Price, additional_tax_percent, additional_tax, Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, employee_id, VendorId, Vat_Type, Loyality_CashDiscount, Loyality_EarnedPoints, DiscountCategory, Product_code, NestedItemId, Con_Unit, PackSize, CustomerDiscount, ShopShare, TaxCode, TaxCodeID, BarcodeType, CouponDisc, ReasonID, ReturnReason, GRNDate, BatchNo, SPCommValue, RRP, IsRelatedItem  )  select sale_line_item_id, shop_id, sale_id, Unit_price, discount_ID, product_discount_amount, mem_discount_amount, qty, is_return_item, Product_Item_ID, avg_Cost, product_adj_Discount, product_mkt_Discount, pro_vat, pro_weight, product_batch_no, Taged_Price, additional_tax_percent, additional_tax, Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, employee_id, VendorId, Vat_Type, Loyality_CashDiscount, Loyality_EarnedPoints, DiscountCategory, Product_code, NestedItemId, Con_Unit, PackSize, CustomerDiscount, ShopShare, TaxCode, TaxCodeID, BarcodeType, CouponDisc, ReasonID, ReturnReason, GRNDate, BatchNo, SPCommValue, RRP, IsRelatedItem  from " + text + "tblSalesLineItemsTemp  Where shop_id= " + Conversions.ToString(shopid) + " and sale_id in (select sale_id from tblSalesTemp) ";
				string commandText85 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText85, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblOneLoadDetails");
				text4 = " insert into tblOneLoadDetails ([One_Load_Id],[Shop_Id],[Sale_Id],[Sale_Date] ,[Product_Item_Id] ,[CardCode] ,[Amount] ,[Status] ,[CardNumber] ,[CardSerialNumber] ,[CardTransactionID] ,[CardRetrivalTime],[IsPrinted] ,[PrintTime] ,[Remarks])  select [One_Load_Id],[Shop_Id],[Sale_Id],[Sale_Date] ,[Product_Item_Id] ,[CardCode] ,[Amount] ,[Status] ,[CardNumber] ,[CardSerialNumber] ,[CardTransactionID] ,[CardRetrivalTime],[IsPrinted] ,[PrintTime] ,[Remarks]  from " + text + "tblOneLoadDetails  Where shop_id= " + Conversions.ToString(shopid) + " and sale_id in (select sale_id from tblSales) ";
				string commandText86 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText86, null, ref RecrodAffected);
				text4 = " select isnull(Max(sale_id),0)  from " + text + "tblSales  Where shop_id=" + Conversions.ToString(shopid) + " ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = " select isnull(Max(sale_id),0)  from tblSales  Where shop_id=" + Conversions.ToString(shopid) + " ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into  tblSales (sale_id,shop_id,member_id,sale_date,credit_card_id,invoice_no,invoice_type,adjustment_amount,GT_amount,Mark_Discount,NT_amount,adjustment_comments,user_id,pos_code,book_no,member_no,sale_ref_no,employee_id,cust_cash,cust_bal,Cust_name,isCreditSale,isMixSale,Cash_amt,Card_amt,vat,PointsEarned,PointsEarnedValue,PointsRedeemed,PointsRedeemedValue,memberShopID,external_ref_id,external_ref_type,Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId,IsMultiplePayments,CreditAmount,OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance   ,[TableDesc],[TableId],[TableStatus],SaleReturningNo, IsWebSale,CouponNo,Override_UserId,ShowTagPrice,TransactionId,IsManual,Vendor,gift_card_amt,SerialNumber,Additional_Comments, MobileNumber, Email,IsVoided,POSID,SaleReturnShopID,TourID,TouristID,Nationality,City,AdjustmentReasonId,MAKGlobalSyncStatus,ESD_INV_Code,ESD_INV_No,ESD_TPIN,ESD_FiscalCode,ESD_TerminalID,ESD_QRCode,OrderTypeID,BuyingPurposeID,CityName,AdvanceOrder_Id,LPONumber,NTNNumber,PrivilegedPerson,RegisterName,TaxAccountName,Currency_id , Currency_denomination,CurrencyCode, StoreCode, MajentoId,OriginalCurrencyPoints  ) select sale_id,shop_id,member_id,sale_date,credit_card_id,invoice_no,invoice_type,adjustment_amount,GT_amount,Mark_Discount,NT_amount,adjustment_comments,user_id,pos_code,book_no,member_no,sale_ref_no,employee_id,cust_cash,cust_bal,Cust_name,isCreditSale,isMixSale,Cash_amt,Card_amt,vat,PointsEarned,PointsEarnedValue,PointsRedeemed,PointsRedeemedValue,memberShopID,external_ref_id,external_ref_type,Exchange_Rate, EmployeeRegNo , EmployeeName, DepartmentName, DepartmentId,IsMultiplePayments,CreditAmount,OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance  ,[TableDesc],[TableId],[TableStatus],SaleReturningNo, IsWebSale,CouponNo,Override_UserId, ShowTagPrice,TransactionId,IsManual,Vendor,gift_card_amt,SerialNumber,Additional_Comments, MobileNumber, Email,IsVoided,POSID,SaleReturnShopID,TourID,TouristID,Nationality,City,AdjustmentReasonId,MAKGlobalSyncStatus,ESD_INV_Code,ESD_INV_No,ESD_TPIN,ESD_FiscalCode,ESD_TerminalID,ESD_QRCode,OrderTypeID,BuyingPurposeID,CityName,AdvanceOrder_Id,LPONumber,NTNNumber,PrivilegedPerson,RegisterName,TaxAccountName,Currency_id , Currency_denomination,CurrencyCode, StoreCode, MajentoId,OriginalCurrencyPoints  from " + text + "tblSales  Where shop_id=" + Conversions.ToString(shopid) + " and sale_id = " + Conversions.ToString(num) + " ";
					string commandText87 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText87, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblSalesLineItems");
					text4 = " insert into tblSalesLineItems (sale_line_item_id,shop_id,sale_id,Unit_price,discount_ID,product_discount_amount,mem_discount_amount,qty,is_return_item,Product_Item_ID,avg_Cost,product_adj_Discount,product_mkt_Discount,pro_vat,pro_weight,product_batch_no,additional_tax_percent,additional_tax,Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit,employee_id,VendorId, vat_type,Loyality_CashDiscount,Loyality_EarnedPoints,DiscountCategory,PackSize,Con_Unit,ShopShare,TaxCode,TaxCodeID,CouponDisc,ReasonID,ReturnReason,SPCommValue, product_code,RRP, IsRelatedItem )  select sale_line_item_id,shop_id,sale_id,Unit_price,discount_ID,product_discount_amount,mem_discount_amount,qty,is_return_item,Product_Item_ID,avg_Cost,product_adj_Discount,product_mkt_Discount,pro_vat,pro_weight,product_batch_no,additional_tax_percent,additional_tax,Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit,employee_id,VendorId, vat_type,Loyality_CashDiscount,Loyality_EarnedPoints ,DiscountCategory,PackSize,Con_Unit, ShopShare,TaxCode,TaxCodeID,CouponDisc,ReasonID,ReturnReason,SPCommValue, product_code,RRP, IsRelatedItem  from " + text + "tblSalesLineItems  Where shop_id= " + Conversions.ToString(shopid) + " and sale_id = " + Conversions.ToString(num);
					string commandText88 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText88, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblAccountTransactions");
					text4 = " insert into tblAccountTransactions (account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate)  select account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate  from " + text + "tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + " and Sale_id = " + Conversions.ToString(num) + " and credit_for IN( 'Cash Sales', 'Credit Sales') ";
					string commandText89 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText89, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblOneLoadDetails");
					text4 = " insert into tblOneLoadDetails ([One_Load_Id],[Shop_Id],[Sale_Id],[Sale_Date] ,[Product_Item_Id] ,[CardCode] ,[Amount] ,[Status] ,[CardNumber] ,[CardSerialNumber] ,[CardTransactionID] ,[CardRetrivalTime],[IsPrinted] ,[PrintTime] ,[Remarks])  select [One_Load_Id],[Shop_Id],[Sale_Id],[Sale_Date] ,[Product_Item_Id] ,[CardCode] ,[Amount] ,[Status] ,[CardNumber] ,[CardSerialNumber] ,[CardTransactionID] ,[CardRetrivalTime],[IsPrinted] ,[PrintTime] ,[Remarks]  from " + text + "tblOneLoadDetails  Where shop_id= " + Conversions.ToString(shopid) + " and sale_id = " + Conversions.ToString(num);
					string commandText90 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText90, null, ref RecrodAffected);
				}
				text4 = " select isnull(Max(sale_id),0)  from " + text + "tblSalesAdvanceOrders  Where shop_id=" + Conversions.ToString(shopid) + " ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = " select isnull(Max(sale_id),0)  from tblSalesAdvanceOrders  Where shop_id=" + Conversions.ToString(shopid) + " ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into  tblSalesAdvanceOrders (sale_id, shop_id, member_id, sale_date, credit_card_id, invoice_no, invoice_type, adjustment_amount, GT_amount, Mark_Discount, NT_amount, adjustment_comments, user_id, pos_code, book_no, member_no, sale_ref_no, employee_id, cust_cash , cust_bal, Cust_name, isCreditSale, isMixSale, Cash_amt, Card_amt, vat, PointsEarned, PointsEarnedValue, PointsRedeemed, PointsRedeemedValue, memberShopID, external_ref_id, external_ref_type, Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId, IsMultiplePayments  , CreditAmount, OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance, TableDesc, TableId, TableStatus, SaleReturningNo, order_date, delivery_date, customer_address, customer_contact_no, AmountPaid, ref_type, status, SaleOrderTechnicalDetail, SaleOrderRemarks, Cancel_Amount, Status_Date, Try_Date, MobileNumber, Email,AdjustmentReasonId,CouponNo,LPONumber,NTNNumber,PrivilegedPerson,RegisterName,TaxAccountName  ) select sale_id, shop_id, member_id, sale_date, credit_card_id, invoice_no, invoice_type, adjustment_amount, GT_amount, Mark_Discount, NT_amount, adjustment_comments, user_id, pos_code, book_no, member_no, sale_ref_no, employee_id, cust_cash , cust_bal, Cust_name, isCreditSale, isMixSale, Cash_amt, Card_amt, vat, PointsEarned, PointsEarnedValue, PointsRedeemed, PointsRedeemedValue, memberShopID, external_ref_id, external_ref_type, Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId, IsMultiplePayments  , CreditAmount, OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance, TableDesc, TableId, TableStatus, SaleReturningNo, order_date, delivery_date, customer_address, customer_contact_no, AmountPaid, ref_type, status, SaleOrderTechnicalDetail, SaleOrderRemarks, Cancel_Amount, Status_Date, Try_Date, MobileNumber, Email,AdjustmentReasonId,CouponNo,LPONumber,NTNNumber,PrivilegedPerson,RegisterName,TaxAccountName,Nationality,OrderTypeID,BuyingPurposeID,CityName  from " + text + "tblSalesAdvanceOrders  Where shop_id=" + Conversions.ToString(shopid) + " and sale_id = " + Conversions.ToString(num) + " ";
					string commandText91 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText91, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblSalesLineItemsAdvanceOrders");
					text4 = " insert into tblSalesLineItemsAdvanceOrders (sale_line_item_id, shop_id, sale_id, Unit_price, discount_ID, product_discount_amount, mem_discount_amount, qty,  is_return_item, Product_Item_ID, avg_Cost, product_adj_Discount, product_mkt_Discount, pro_vat, pro_weight, product_batch_no, Taged_Price, additional_tax_percent, additional_tax, Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, employee_id, VendorId, Vat_Type, Loyality_CashDiscount, Loyality_EarnedPoints, DiscountCategory, Product_code, NestedItemId, Con_Unit, PackSize, CustomerDiscount, ShopShare , BarcodeType, TaxCode, TaxCodeID,IsCancelled,CouponDisc,RRP, IsRelatedItem)  select sale_line_item_id, shop_id, sale_id, Unit_price, discount_ID, product_discount_amount, mem_discount_amount, qty,  is_return_item, Product_Item_ID, avg_Cost, product_adj_Discount, product_mkt_Discount, pro_vat, pro_weight, product_batch_no, Taged_Price, additional_tax_percent, additional_tax, Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, employee_id, VendorId, Vat_Type, Loyality_CashDiscount, Loyality_EarnedPoints, DiscountCategory, Product_code, NestedItemId, Con_Unit, PackSize, CustomerDiscount, ShopShare , BarcodeType, TaxCode, TaxCodeID,IsCancelled,CouponDisc,RRP, IsRelatedItem  from " + text + "tblSalesLineItemsAdvanceOrders  Where shop_id= " + Conversions.ToString(shopid) + " and sale_id = " + Conversions.ToString(num);
					string commandText92 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText92, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblSaleOrderCustomFieldsDetail");
					text4 = string.Concat(" set identity_insert tblSaleOrderCustomFieldsDetail ON insert into tblSaleOrderCustomFieldsDetail  (ID, Shop_ID, Order_ID, CustomFieldID, FieldData)  select ID, Shop_ID, Order_ID, CustomFieldID, FieldData  from " + text + "tblSaleOrderCustomFieldsDetail  Where shop_id= " + Conversions.ToString(shopid) + " and Order_ID = " + Conversions.ToString(num), " set identity_insert tblSaleOrderCustomFieldsDetail OFF");
					string commandText93 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText93, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSecurityControlRight");
				text4 = " set identity_insert tblSecurityControlRight ON insert into tblSecurityControlRight  (RightsID,GroupID,ControlID)  select RightsID,GroupID,ControlID  from  " + text + "tblSecurityControlRight ;  set identity_insert tblSecurityControlRight OFF";
				string commandText94 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText94, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSecurityForm");
				text4 = " set identity_insert tblSecurityForm ON insert into tblSecurityForm (FORM_ID,FORM_NAME,FORM_LABEL,FORM_CATEGORY,IsInUse,SortOrder,  Form_Name_New,EmailAlertsON, VisibleAt)  select FORM_ID,FORM_NAME,FORM_LABEL,FORM_CATEGORY,IsInUse,SortOrder,  Form_Name_New, EmailAlertsON, VisibleAt  from  " + text + "tblSecurityForm  set identity_insert tblSecurityForm OFF";
				string commandText95 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText95, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSecurityFormControl");
				text4 = " set identity_insert tblSecurityFormControl ON insert into tblSecurityFormControl (ControlID,FormID,ControlCaption,ControlName)  select ControlID,FormID,ControlCaption,ControlName  from  " + text + "tblSecurityFormControl   set identity_insert tblSecurityFormControl OFF";
				string commandText96 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText96, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSecurityGroup");
				text4 = " set identity_insert tblSecurityGroup ON insert into tblSecurityGroup (GROUP_ID,SHOP_ID,GROUP_NAME,GROUP_TYPE,GROUP_COMMENTS,IsSelectedShop,SaleReturnLimit,DataViewLimitation)  select GROUP_ID,SHOP_ID,GROUP_NAME,GROUP_TYPE,GROUP_COMMENTS,IsSelectedShop,SaleReturnLimit,DataViewLimitation  from  " + text + "tblSecurityGroup   set identity_insert tblSecurityGroup OFF";
				string commandText97 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText97, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSecurityGroupShops");
				text4 = " set identity_insert tblSecurityGroupShops ON insert into tblSecurityGroupShops  (Region_Group_Id,  Group_Id,  Shop_Id)  select Region_Group_Id,  Group_Id,  Shop_Id  from  " + text + "tblSecurityGroupShops  Where Shop_Id = " + Conversions.ToString(shopid) + " set identity_insert tblSecurityGroupShops OFF";
				string commandText98 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText98, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("TblSecurityUser");
				text4 = " set identity_insert TblSecurityUser ON insert into TblSecurityUser  (User_id,GROUP_ID,User_name,user_log_id,User_log_Password,USER_EMAIL,  USER_COMMENTS,Shop_id,end_date,isCostUser,SystemLanguage,IsRightToLeft,  IsWebUser,ApplyAdjustment,ApplyOpenAdjustment,AllowPOSDiscountEditing,  AllowPOSPriceEditing,RestrictPOSCustomerEntry,RestrictPOSProductEntry,Po_Approval_Limit,IsByPassBudgetValidation,ByPassRFIDRestriction,GlobalUser)  select User_id,GROUP_ID,User_name,user_log_id,User_log_Password,USER_EMAIL,  USER_COMMENTS,case when GlobalUser=1 then " + Conversions.ToString(shopid) + "  Else Shop_id end as ShopId,end_date,isCostUser,SystemLanguage,IsRightToLeft,  IsWebUser,ApplyAdjustment,ApplyOpenAdjustment,AllowPOSDiscountEditing,  AllowPOSPriceEditing, RestrictPOSCustomerEntry, RestrictPOSProductEntry,Po_Approval_Limit,IsByPassBudgetValidation,ByPassRFIDRestriction,GlobalUser  from  " + text + "TblSecurityUser   Where Shop_id = " + Conversions.ToString(shopid) + " or shop_id = 0 or GlobalUser=1 set identity_insert TblSecurityUser OFF";
				string commandText99 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText99, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblShopConfiguration");
				text4 = " set identity_insert tblShopConfiguration ON insert into tblShopConfiguration  (config_id,config_no,shop_id,config_name,config_value)  select config_id,config_no,shop_id,config_name,config_value  from  " + text + "tblShopConfiguration   Where shop_id = " + Conversions.ToString(shopid) + " set identity_insert tblShopConfiguration OFF";
				string commandText100 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText100, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblShopDailyReport");
				text4 = " insert into tblShopDailyReport(SDR_ID,Shop_ID,SDR_Date,Franchise_Msg,Franchise_Paid_To_HO,Physical_Cash_5,Physical_Cash_10,Physical_Cash_50,Physical_Cash_100,Physical_Cash_500,Physical_Cash_1000,Physical_Cash_5000,Physical_Cash_Other,Checked,Checked_Date,Updated_On,shift_name,Transaction_Time)  select SDR_ID,Shop_ID,SDR_Date,Franchise_Msg,Franchise_Paid_To_HO,Physical_Cash_5,Physical_Cash_10,Physical_Cash_50,Physical_Cash_100,Physical_Cash_500,Physical_Cash_1000,Physical_Cash_5000,Physical_Cash_Other,Checked,Checked_Date,Updated_On,shift_name,Transaction_Time  from " + text + "tblShopDailyReport Where Shop_ID = " + Conversions.ToString(shopid) + "AND SDR_Date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText101 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText101, null, ref RecrodAffected);
				text4 = (" select isnull(max(SDR_ID),0)  from " + text + "tblShopDailyReport Where Shop_ID = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = (" select isnull(max(SDR_ID),0)  from tblShopDailyReport Where Shop_ID = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into tblShopDailyReport(SDR_ID,Shop_ID,SDR_Date,Franchise_Msg,Franchise_Paid_To_HO,Physical_Cash_5,Physical_Cash_10,Physical_Cash_50,Physical_Cash_100,Physical_Cash_500,Physical_Cash_1000,Physical_Cash_5000,Physical_Cash_Other,Checked,Checked_Date,Updated_On,shift_name,Transaction_Time)  select SDR_ID,Shop_ID,SDR_Date,Franchise_Msg,Franchise_Paid_To_HO,Physical_Cash_5,Physical_Cash_10,Physical_Cash_50,Physical_Cash_100,Physical_Cash_500,Physical_Cash_1000,Physical_Cash_5000,Physical_Cash_Other,Checked,Checked_Date,Updated_On,shift_name,Transaction_Time  from " + text + "tblShopDailyReport Where Shop_ID = " + Conversions.ToString(shopid) + " and SDR_ID = " + Conversions.ToString(num) + " ";
					string commandText102 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText102, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblShopMessages");
				text4 = " insert into  tblShopMessages (Message_id,message_date,message_from,message_to,message_content,message_status)  select Message_id,message_date,message_from,message_to,message_content,message_status from " + text + "tblShopMessages ";
				string commandText103 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText103, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblShopOrderAlteration");
				text4 = " insert into tblShopOrderAlteration (order_altration_id,shop_id,ref_no,order_no,order_date,delivery_date,customer_name,customer_address,customer_contact_no,total_amount,advance_received,ref_type,status,employee_id,comments,disp_to_ho_date,disp_to_ho_comments,recv_at_ho_date,recv_at_ho_date_comments,send_to_shop_date,send_to_shop_comments,recv_at_shop_from_ho_date,recv_at_shop_from_ho_comments,clear_at_shop_date,clear_at_shop_comments,time_barred_date,time_barred_comments,balance_amount,PaymentMode_forAdvance,Credit_Card_id_forAdvance,PaymentMode_forBalance,Credit_Card_id_forBalance,Try_Date,IsLayWayOrder,Cancel_Amount,Remarks )  select order_altration_id,shop_id,ref_no,order_no,order_date,delivery_date,customer_name,customer_address,customer_contact_no,total_amount,advance_received,ref_type,status,employee_id,comments,disp_to_ho_date,disp_to_ho_comments,recv_at_ho_date,recv_at_ho_date_comments,send_to_shop_date,send_to_shop_comments,recv_at_shop_from_ho_date,recv_at_shop_from_ho_comments,clear_at_shop_date,clear_at_shop_comments,time_barred_date,time_barred_comments,balance_amount,PaymentMode_forAdvance,Credit_Card_id_forAdvance,PaymentMode_forBalance,Credit_Card_id_forBalance,Try_Date,IsLayWayOrder,Cancel_Amount,Remarks   from " + text + "tblShopOrderAlteration  Where shop_id = " + Conversions.ToString(shopid) + "AND order_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText104 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText104, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblShopOrderDetail");
				text4 = " insert into tblShopOrderDetail (order_altration_detail_id,shop_id,order_altration_id,item_name,qty,unit_price,garment,fabric,occasion,embroidery,instructions, unit_disc_amt )  select order_altration_detail_id,shop_id,order_altration_id,item_name,qty,unit_price,garment,fabric,occasion,embroidery,instructions , unit_disc_amt  from " + text + "tblShopOrderDetail  Where shop_id= " + Conversions.ToString(shopid) + " and order_altration_id in ( select order_altration_id from tblShopOrderAlteration)";
				string commandText105 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText105, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblCustomFieldsDetail");
				text4 = "set identity_insert tblCustomFieldsDetail ON  insert into tblCustomFieldsDetail  (ID,Shop_ID,Order_ID,CustomFieldID,FieldData)  select ID,Shop_ID,Order_ID,CustomFieldID,FieldData   from " + text + "tblCustomFieldsDetail  Where shop_id= " + Conversions.ToString(shopid) + " set identity_insert tblCustomFieldsDetail off";
				string commandText106 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText106, null, ref RecrodAffected);
				text4 = (" select isnull(max(order_altration_id),0)  from " + text + "tblShopOrderAlteration  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = (" select isnull(max(order_altration_id),0)  from tblShopOrderAlteration  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into tblShopOrderAlteration (order_altration_id,shop_id,ref_no,order_no,order_date,delivery_date,customer_name,customer_address,customer_contact_no,total_amount,advance_received,ref_type,status,employee_id,comments,disp_to_ho_date,disp_to_ho_comments,recv_at_ho_date,recv_at_ho_date_comments,send_to_shop_date,send_to_shop_comments,recv_at_shop_from_ho_date,recv_at_shop_from_ho_comments,clear_at_shop_date,clear_at_shop_comments,time_barred_date,time_barred_comments,balance_amount,PaymentMode_forAdvance,Credit_Card_id_forAdvance,PaymentMode_forBalance,Credit_Card_id_forBalance,Try_Date,IsLayWayOrder, Cancel_Amount,Remarks )  select order_altration_id,shop_id,ref_no,order_no,order_date,delivery_date,customer_name,customer_address,customer_contact_no,total_amount,advance_received,ref_type,status,employee_id,comments,disp_to_ho_date,disp_to_ho_comments,recv_at_ho_date,recv_at_ho_date_comments,send_to_shop_date,send_to_shop_comments,recv_at_shop_from_ho_date,recv_at_shop_from_ho_comments,clear_at_shop_date,clear_at_shop_comments,time_barred_date,time_barred_comments,balance_amount,PaymentMode_forAdvance,Credit_Card_id_forAdvance,PaymentMode_forBalance,Credit_Card_id_forBalance,Try_Date,IsLayWayOrder, Cancel_Amount,Remarks   from " + text + "tblShopOrderAlteration  Where shop_id = " + Conversions.ToString(shopid) + "and order_altration_id = " + Conversions.ToString(num) + " ";
					string commandText107 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText107, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblShopOrderDetail");
					text4 = " insert into tblShopOrderDetail (order_altration_detail_id,shop_id,order_altration_id,item_name,qty,unit_price,garment,fabric,occasion,embroidery,instructions , unit_disc_amt)  select order_altration_detail_id,shop_id,order_altration_id,item_name,qty,unit_price,garment,fabric,occasion,embroidery,instructions , unit_disc_amt  from " + text + "tblShopOrderDetail  Where shop_id= " + Conversions.ToString(shopid) + " and order_altration_id in ( select order_altration_id from tblShopOrderAlteration where order_altration_id = " + Conversions.ToString(num) + ")";
					string commandText108 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText108, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblShopOrderAttribute");
				text4 = " set identity_insert tblShopOrderAttribute ON insert into tblShopOrderAttribute (shop_order_attribute_id,shop_id,order_altration_id,order_attribute_id,attribute_value)  select shop_order_attribute_id,shop_id,order_altration_id,order_attribute_id,attribute_value   from " + text + "tblShopOrderAttribute Where shop_id = " + Conversions.ToString(shopid) + " set identity_insert tblShopOrderAttribute OFF ";
				string commandText109 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText109, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblShopProductInventory");
				text4 = " insert into tblShopProductInventory (shop_inventory_id,shop_id,quantity,Product_Item_ID,closing_inv)  select shop_inventory_id,shop_id,quantity,Product_Item_ID,closing_inv from " + text + "tblShopProductInventory  Where shop_id = " + Conversions.ToString(shopid);
				string commandText110 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText110, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblShopStockAudit");
				dataTable.Clear();
				text4 = " select shop_stock_audit_id,shop_id,shop_stock_audit_no,shop_stock_audit_Date,comments,pos_code from " + text + "tblShopStockAudit  Where  shop_id = " + Conversions.ToString(shopid) + "AND shop_stock_audit_Date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				dataTable = SQLHelper.GetDataTable(text4, sqlTransaction);
				if (dataTable.Rows.Count > 0)
				{
					text4 = " insert into tblShopStockAudit (shop_stock_audit_id,shop_id,shop_stock_audit_no,shop_stock_audit_Date,comments,pos_code)  select shop_stock_audit_id,shop_id,shop_stock_audit_no,shop_stock_audit_Date,comments,pos_code from " + text + "tblShopStockAudit  Where  shop_id = " + Conversions.ToString(shopid) + "AND shop_stock_audit_Date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
					string commandText111 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText111, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblShopStockAuditDetail");
					text4 = " insert into tblShopStockAuditDetail (shop_stock_audit_detail_id,shop_stock_audit_id,shop_id,product_item_id,unit_price,system_qty,inv1,inv2,inv3,inv4,total_qty)  select shop_stock_audit_detail_id,shop_stock_audit_id,shop_id,product_item_id,unit_price,system_qty,inv1,inv2,inv3,inv4,total_qty from " + text + "tblShopStockAuditDetail  Where shop_id = " + Conversions.ToString(shopid) + " AND shop_stock_audit_id IN (SELECT shop_stock_audit_id from tblShopStockAudit)";
					string commandText112 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText112, null, ref RecrodAffected);
				}
				else
				{
					text4 = (" select isnull(max(shop_stock_audit_id),0)  from " + text + "tblShopStockAudit  Where  shop_id = " + Conversions.ToString(shopid)) ?? "";
					num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
					text4 = (" select isnull(max(shop_stock_audit_id),0)  from tblShopStockAudit  Where  shop_id = " + Conversions.ToString(shopid)) ?? "";
					num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
					if (num > num2)
					{
						text4 = " insert into tblShopStockAudit (shop_stock_audit_id,shop_id,shop_stock_audit_no,shop_stock_audit_Date,comments,pos_code)  select shop_stock_audit_id,shop_id,shop_stock_audit_no,shop_stock_audit_Date,comments,pos_code from " + text + "tblShopStockAudit  Where  shop_id = " + Conversions.ToString(shopid) + " and shop_stock_audit_id = " + Conversions.ToString(num) + " ";
						string commandText113 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText113, null, ref RecrodAffected);
						Application.DoEvents();
						Bar.Value++;
						Application.DoEvents();
						SetStatusMessage("tblShopStockAuditDetail");
						text4 = " insert into tblShopStockAuditDetail (shop_stock_audit_detail_id,shop_stock_audit_id,shop_id,product_item_id,unit_price,system_qty,inv1,inv2,inv3,inv4,total_qty)  select shop_stock_audit_detail_id,shop_stock_audit_id,shop_id,product_item_id,unit_price,system_qty,inv1,inv2,inv3,inv4,total_qty from " + text + "tblShopStockAuditDetail  Where shop_id = " + Conversions.ToString(shopid) + " AND shop_stock_audit_id IN (SELECT shop_stock_audit_id from tblShopStockAudit where shop_stock_audit_id = " + Conversions.ToString(num) + " )";
						string commandText114 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText114, null, ref RecrodAffected);
					}
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblShopWastage");
				text4 = " set identity_insert tblShopWastage ON  insert into tblShopWastage (shop_Wastage_id,Shop_id,wastage_id,Qty,Product_Item_ID   )  select shop_Wastage_id,Shop_id,wastage_id,Qty,Product_Item_ID     from " + text + "tblShopWastage  Where Shop_id = " + Conversions.ToString(shopid) + " set identity_insert tblShopWastage off ";
				string commandText115 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText115, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblShopWastageDetails");
				text4 = " set identity_insert tblShopWastageDetails ON  insert into tblShopWastageDetails (Wastage_Detail_ID,Shop_ID,wastage_id,Product_Item_ID,Dated,Qty,Comments)  select Wastage_Detail_ID,Shop_ID,wastage_id,Product_Item_ID,Dated,Qty,Comments from " + text + "tblShopWastageDetails  Where Shop_ID = " + Conversions.ToString(shopid) + "AND Dated >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "'  AND wastage_id IN (SELECT wastage_id FROM tblShopWastage) set identity_insert tblShopWastageDetails Off ";
				string commandText116 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText116, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblStrMaster");
				text4 = " set identity_insert tblStrMaster ON insert into tblStrMaster  (str_master_id,str_name,src_dest_shop_id,str_date,transfer_mode,Include_Ordered_Qty  )  SELECT distinct tblStrMaster.str_master_id, tblStrMaster.str_name, tblStrMaster.src_dest_shop_id, tblStrMaster.str_date, tblStrMaster.transfer_mode,   tblStrMaster.Include_Ordered_Qty FROM         " + text + "tblStrMaster INNER JOIN  " + text + "tblStrs ON tblStrMaster.str_master_id = tblStrs.str_master_id  WHERE     (tblStrs.dispatch_shop_id = " + Conversions.ToString(shopid) + ") AND (tblStrs.Receive_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "') OR (tblStrs.Receive_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "') AND (tblStrs.receive_shop_id = " + Conversions.ToString(shopid) + ") OR (tblStrs.dispatch_shop_id = " + Conversions.ToString(shopid) + ") AND (tblStrs.str_status <> 'Close') OR (tblStrs.receive_shop_id = " + Conversions.ToString(shopid) + ") AND (tblStrs.str_status <> 'Close')  set identity_insert tblStrMaster OFF ";
				string commandText117 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText117, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblStrs");
				text4 = " set identity_insert tblStrs ON insert into tblStrs (str_id,str_number,str_status,issue_user_id,issue_date,str_mode,dispatch_date,dispatch_shop_id,dispatch_user_id,dispatch_status,receive_date,receive_shop_id,receive_user_id,receive_status,delivery_media,comments,Dispatch_Delivery_Media,Ref_No,str_master_id, Dispatch_Time , Receive_Time,LogisticPartnerID,ConsignmentNo,DriverName,VehicleNumber,NoOfBoxes,WeightofShipment, GatePassNumber)  select str_id,str_number,str_status,issue_user_id,issue_date,str_mode,dispatch_date,dispatch_shop_id,dispatch_user_id,dispatch_status,receive_date,receive_shop_id,receive_user_id,receive_status,delivery_media,comments,Dispatch_Delivery_Media,Ref_No,str_master_id , Dispatch_Time , Receive_Time,LogisticPartnerID,ConsignmentNo,DriverName,VehicleNumber,NoOfBoxes,WeightofShipment, GatePassNumber  from " + text + "tblStrs WHERE str_master_id IN (SELECT str_master_id from tblStrMaster)  set identity_insert tblStrs OFF ";
				string commandText118 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText118, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblStrItems");
				text4 = " insert into tblStrItems (str_item_id,str_id,carton_no,str_quantity,dispatch_quantity,receive_quantity,Product_Item_ID,Dispatch_Shop_ID,Receive_Shop_ID,product_price,cost_price,Net_Dispatch_qty,SourceShop_Exch_Rate,DestinationShop_Exch_Rate)  select str_item_id,str_id,carton_no,str_quantity,dispatch_quantity,receive_quantity,Product_Item_ID,Dispatch_Shop_ID,Receive_Shop_ID,product_price,cost_price,Net_Dispatch_qty,SourceShop_Exch_Rate,DestinationShop_Exch_Rate  from " + text + "tblStrItems  WHERE str_id IN (SELECT str_id FROM tblStrs) ";
				string commandText119 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText119, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblStrItemAdjustment");
				text4 = " set identity_insert tblStrItemAdjustment ON insert into tblStrItemAdjustment (str_item_adj_id,str_item_id,str_swapped,str_loss,str_access,str_new,str_total,str_Shop_Adj,Dispatch_Shop_ID,Receive_Shop_ID, STR_ID)  select str_item_adj_id,str_item_id,str_swapped,str_loss,str_access,str_new,str_total,str_Shop_Adj,Dispatch_Shop_ID,Receive_Shop_ID, STR_ID from " + text + "tblStrItemAdjustment  WHERE str_item_id IN (SELECT str_item_id FROM tblStrItems) and str_id in (SELECT str_id FROM tblStrs) set identity_insert tblStrItemAdjustment OFF ";
				string commandText120 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText120, null, ref RecrodAffected);
				text4 = " UPDATE    tblStrItemAdjustment Set str_Id = tblStrItems.Str_ID FROM         tblStrItemAdjustment INNER JOIN  tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND   tblStrItemAdjustment.Dispatch_Shop_ID = tblStrItems.Dispatch_Shop_ID And tblStrItemAdjustment.Receive_Shop_ID = tblStrItems.Receive_Shop_ID  where tblStrItemAdjustment.str_id Is null";
				string commandText121 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText121, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblStrChain");
				text4 = " set identity_insert tblStrChain ON insert into tblStrChain(str_chain_id,str_id,next_str_id )  select str_chain_id,str_id,next_str_id  from " + text + "tblStrChain where STR_ID in ( SELECT str_id FROM tblStrs) set identity_insert tblStrChain OFF ";
				string commandText122 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText122, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSTRBatch");
				text4 = "  insert into tblSTRBatch(STR_ID,Product_Item_ID,BatchNo,ExpiryDate,Quantity )  select STR_ID,Product_Item_ID,BatchNo,ExpiryDate,Quantity   from " + text + "tblSTRBatch  where STR_ID in ( SELECT str_id FROM tblStrs where (dispatch_shop_id = " + Conversions.ToString(shopid) + " or receive_shop_id = " + Conversions.ToString(shopid) + " ))";
				string commandText123 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText123, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblBatchDetail");
				text4 = " insert into tblBatchDetail(TransactionType,ProductItemID,BatchNo,ExpiryDate,Quantity,ShopID,TransactionRefNo,DestShopID,DoctorName,CustomerName,ConversionFactor, TimeStamp,TransactionDetailID )  select 'STRRecv',ProductItemID,BatchNo,ExpiryDate,abs(Quantity) as Quantity,ShopID,TransactionRefNo,DestShopID,DoctorName,CustomerName,ConversionFactor, TimeStamp,TransactionDetailID  from " + text + "tblBatchDetail  where Destshopid = " + Conversions.ToString(shopid) + " ";
				string commandText124 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText124, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSupplierClosingBalance");
				text4 = " set identity_insert tblSupplierClosingBalance on insert into tblSupplierClosingBalance (closing_id,supplier_id,closing_date,closing_balance,comments,user_id)  select closing_id,supplier_id,closing_date,closing_balance,comments,user_id  from " + text + "tblSupplierClosingBalance  set identity_insert tblSupplierClosingBalance off ";
				string commandText125 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText125, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSupplierInvoice");
				text4 = " insert into tblSupplierInvoice (invoice_id,invoice_no,invoice_date,shop_id,supplier_id,invoice_amount,payment_mode,due_date,bill_no,bill_date,batch_no,adjustment_amount,po_id,sales_tax,GRN_Comment,transaction_time,LoadingExp,FreightExp,OtherExp,IsAssembly,location_id,voucher_id1,voucher_id2,Voucher_Code,Exchange_Rate,Voucher_Code1,Voucher_Code2, GRNSource, GRN_Insertion_Date, GRN_LastUpdation_Date,AttachmentName )  select invoice_id,invoice_no,invoice_date,shop_id,supplier_id,invoice_amount,payment_mode,due_date,bill_no,bill_date,batch_no,adjustment_amount,po_id,sales_tax,GRN_Comment,transaction_time,LoadingExp,FreightExp,OtherExp,IsAssembly,location_id,voucher_id1,voucher_id2,Voucher_Code,Exchange_Rate,Voucher_Code1,Voucher_Code2, GRNSource ,GRN_Insertion_Date ,GRN_LastUpdation_Date,AttachmentName  from " + text + "tblSupplierInvoice  Where shop_id = " + Conversions.ToString(shopid) + "AND convert(datetime, convert (varchar ,left(invoice_date,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText126 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText126, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblProductionInventory");
				text4 = " insert into tblProductionInventory(production_inventory_id,transaction_date,shop_id,transfer_quantity,comments,Batch_No,Product_Item_ID,batch_type,price,Product_distcount,Product_Sampling,Product_scheme,Purchase_Unit,Purchase_factor,Purchase_qty,Product_Unit_Price,expiry_date,product_ref_no,product_batch_no,Tax_At_Retail_Price,Product_Discount_amount,Sale_Tax_Amount,Sale_Tax,pro_Weight,Gross_Unit_Price,Total_Expanse_PerUnit,WeightedAvgCost,Exchange_Rate, TaxCode, TaxCodeId)  select production_inventory_id,transaction_date,shop_id,transfer_quantity,comments,Batch_No,Product_Item_ID,batch_type,price,Product_distcount,Product_Sampling,Product_scheme,Purchase_Unit,Purchase_factor,Purchase_qty,Product_Unit_Price,expiry_date,product_ref_no,product_batch_no,Tax_At_Retail_Price,Product_Discount_amount,Sale_Tax_Amount,Sale_Tax,pro_Weight,Gross_Unit_Price,Total_Expanse_PerUnit,WeightedAvgCost,Exchange_Rate, TaxCode, TaxCodeId  from " + text + "tblProductionInventory  Where shop_id = " + Conversions.ToString(shopid) + "AND batch_no  in ( select batch_no from tblSupplierInvoice)   and batch_type = 'Purchase'";
				string commandText127 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText127, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSerializedInventory");
				text4 = " insert into  tblSerializedInventory (SerializedItemID, ProductItemID, SerialNumber, BatchNo, ShopID, Stock)  select SerializedItemID, ProductItemID, SerialNumber, BatchNo, ShopID, Stock from " + text + "tblSerializedInventory  Where shopid = " + Conversions.ToString(shopid) + "AND BatchNo  in ( select batch_no from tblSupplierInvoice where shop_id = " + Conversions.ToString(shopid) + ")  ";
				string commandText128 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText128, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSupplierAccounts");
				text4 = " insert into tblSupplierAccounts (supp_account_id,shop_id,supplier_id,amount,transaction_id,transaction_type,tranaction_date,cheque_bounce_status,Exchange_Rate)  select supp_account_id,shop_id,supplier_id,amount,transaction_id,transaction_type,tranaction_date,cheque_bounce_status,Exchange_Rate from " + text + "tblSupplierAccounts  Where shop_id = " + Conversions.ToString(shopid) + " and transaction_id IN (select Invoice_id from tblSupplierInvoice) and transaction_type = 'Purchase' ";
				string commandText129 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText129, null, ref RecrodAffected);
				text4 = " insert into tblAccountTransactions (account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate)  select account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate  from " + text + "tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + " and Entity_id in (select supp_account_id from tblSupplierAccounts where transaction_type = 'Purchase' )    and credit_for = 'Vendor Cash Purchase' ";
				string commandText130 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText130, null, ref RecrodAffected);
				text4 = " select isnull(max(invoice_id),0)  from " + text + "tblSupplierInvoice  Where shop_id = " + Conversions.ToString(shopid) + " ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = " select isnull(max(invoice_id),0)  from tblSupplierInvoice  Where shop_id = " + Conversions.ToString(shopid) + " ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into tblSupplierInvoice (invoice_id,invoice_no,invoice_date,shop_id,supplier_id,invoice_amount,payment_mode,due_date,bill_no,bill_date,batch_no,adjustment_amount,po_id,sales_tax,GRN_Comment,transaction_time,LoadingExp,FreightExp,OtherExp,IsAssembly,location_id,voucher_id1,voucher_id2,Voucher_Code,Exchange_Rate,Voucher_Code1,Voucher_Code2, GRNSource ,GRN_Insertion_Date, GRN_LastUpdation_Date,AttachmentName)  select invoice_id,invoice_no,invoice_date,shop_id,supplier_id,invoice_amount,payment_mode,due_date,bill_no,bill_date,batch_no,adjustment_amount,po_id,sales_tax,GRN_Comment,transaction_time,LoadingExp,FreightExp,OtherExp,IsAssembly, location_id,voucher_id1,voucher_id2,Voucher_Code,Exchange_Rate,Voucher_Code1,Voucher_Code2, GRNSource,GRN_Insertion_Date, GRN_LastUpdation_Date,AttachmentName  from " + text + "tblSupplierInvoice  Where shop_id = " + Conversions.ToString(shopid) + "and invoice_id = " + Conversions.ToString(num) + " ";
					string commandText131 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText131, null, ref RecrodAffected);
					text4 = " select batch_no  from " + text + "tblSupplierInvoice  Where shop_id = " + Conversions.ToString(shopid) + " and invoice_id = " + Conversions.ToString(num) + " ";
					num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblProductionInventory");
					text4 = " insert into tblProductionInventory(production_inventory_id,transaction_date,shop_id,transfer_quantity,comments,Batch_No,Product_Item_ID,batch_type,price,Product_distcount,Product_Sampling,Product_scheme,Purchase_Unit,Purchase_factor,Purchase_qty,Product_Unit_Price,expiry_date,product_ref_no,product_batch_no,Tax_At_Retail_Price,Product_Discount_amount,Sale_Tax_Amount,Sale_Tax,pro_Weight,Gross_Unit_Price,Total_Expanse_PerUnit,WeightedAvgCost,Exchange_Rate , TaxCode, TaxCodeId )  select production_inventory_id,transaction_date,shop_id,transfer_quantity,comments,Batch_No,Product_Item_ID,batch_type,price,Product_distcount,Product_Sampling,Product_scheme,Purchase_Unit,Purchase_factor,Purchase_qty,Product_Unit_Price,expiry_date,product_ref_no,product_batch_no,Tax_At_Retail_Price,Product_Discount_amount,Sale_Tax_Amount,Sale_Tax,pro_Weight,Gross_Unit_Price,Total_Expanse_PerUnit,WeightedAvgCost,Exchange_Rate , TaxCode, TaxCodeId from " + text + "tblProductionInventory  Where shop_id = " + Conversions.ToString(shopid) + "AND( batch_no = " + Conversions.ToString(num2) + ")   and batch_type = 'Purchase'";
					string commandText132 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText132, null, ref RecrodAffected);
					text4 = " insert into tblSupplierAccounts (supp_account_id,shop_id,supplier_id,amount,transaction_id,transaction_type,tranaction_date,cheque_bounce_status,Exchange_Rate)  select supp_account_id,shop_id,supplier_id,amount,transaction_id,transaction_type,tranaction_date,cheque_bounce_status,Exchange_Rate  from " + text + "tblSupplierAccounts  Where shop_id = " + Conversions.ToString(shopid) + "and transaction_id = " + Conversions.ToString(num) + " and transaction_type = 'Purchase' ";
					string commandText133 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText133, null, ref RecrodAffected);
					text4 = " insert into tblAccountTransactions (account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate)  select account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate  from " + text + "tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + " and Entity_id = (select supp_account_id from tblSupplierAccounts where transaction_type = 'Purchase' and transaction_id = " + Conversions.ToString(num) + "  ) and credit_for = 'Vendor Cash Purchase' ";
					string commandText134 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText134, null, ref RecrodAffected);
					text4 = " select isnull(max(SerializedItemID),0)  from " + text + "tblSerializedInventory  Where ShopID = " + Conversions.ToString(shopid) + " ";
					num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
					text4 = " select isnull(max(SerializedItemID),0)  from tblSerializedInventory  Where ShopID = " + Conversions.ToString(shopid) + " ";
					num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
					if (num > num2)
					{
						text4 = " insert into  tblSerializedInventory (SerializedItemID, ProductItemID, SerialNumber, BatchNo, ShopID, Stock)  select SerializedItemID, ProductItemID, SerialNumber, BatchNo, ShopID, Stock from " + text + "tblSerializedInventory  Where shopid = " + Conversions.ToString(shopid) + " AND SerializedItemID = " + Conversions.ToString(num);
						string commandText135 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText135, null, ref RecrodAffected);
					}
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSupplierPayments");
				text4 = " set identity_insert tblSupplierPayments ON insert into tblSupplierPayments (supplier_payment_id,shop_id,supplier_id,invoice_id,bank_name,cheque_no,payment_type_id,comments,Exchange_Rate,Invoice_Shop_Id,Voucher_Code )  select supplier_payment_id,shop_id,supplier_id,invoice_id,bank_name,cheque_no,payment_type_id,comments,Exchange_Rate,Invoice_Shop_Id,Voucher_Code  from " + text + "tblSupplierPayments  Where shop_id = " + Conversions.ToString(shopid) + " set identity_insert tblSupplierPayments off";
				string commandText136 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText136, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSupplierAccounts");
				text4 = " insert into tblSupplierAccounts (supp_account_id,shop_id,supplier_id,amount,transaction_id,transaction_type,tranaction_date,cheque_bounce_status,Exchange_Rate)  select supp_account_id,shop_id,supplier_id,amount,transaction_id,transaction_type,tranaction_date,cheque_bounce_status,Exchange_Rate from " + text + "tblSupplierAccounts  Where shop_id = " + Conversions.ToString(shopid) + "and transaction_id in (select supplier_payment_id from tblSupplierPayments )  and transaction_type = 'Payment' ";
				string commandText137 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText137, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblAccountTransactions");
				text4 = " insert into tblAccountTransactions (account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate)  select account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate  from " + text + "tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + " and Entity_id in (select supp_account_id from tblSupplierAccounts where transaction_type = 'Payment' ) and credit_for = 'Vendor Cash Purchase' ";
				string commandText138 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText138, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSuppPaymentType");
				text4 = " set identity_insert tblSuppPaymentType ON insert into tblSuppPaymentType (payment_type_id,payment_type)  select payment_type_id,payment_type from " + text + "tblSuppPaymentType  set identity_insert tblSuppPaymentType OFF ";
				string commandText139 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText139, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSuppPurchaseReturn");
				text4 = "  insert into tblSuppPurchaseReturn (return_id,shop_id,return_no,return_date,supplier_id,invoice_id,return_batchno,comments,IsAssembly,voucher_id,location_id,Voucher_Code)  select return_id,shop_id,return_no,return_date,supplier_id,invoice_id,return_batchno,comments,IsAssembly,voucher_id,location_id,Voucher_Code from " + text + "tblSuppPurchaseReturn  Where shop_id = " + Conversions.ToString(shopid) + "AND convert(datetime, convert (varchar ,left(return_date,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText140 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText140, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblProductionInventory");
				text4 = " insert into tblProductionInventory(production_inventory_id,transaction_date,shop_id,transfer_quantity,comments,Batch_No,Product_Item_ID,batch_type,price,Product_distcount,Product_Sampling,Product_scheme,Purchase_Unit,Purchase_factor,Purchase_qty,Product_Unit_Price,expiry_date,product_ref_no,product_batch_no,Tax_At_Retail_Price,Product_Discount_amount,Sale_Tax_Amount,Sale_Tax,pro_Weight,Gross_Unit_Price,Total_Expanse_PerUnit,WeightedAvgCost,Exchange_Rate, TaxCode, TaxCodeId)  select production_inventory_id,transaction_date,shop_id,transfer_quantity,comments,Batch_No,Product_Item_ID,batch_type,price,Product_distcount,Product_Sampling,Product_scheme,Purchase_Unit,Purchase_factor,Purchase_qty,Product_Unit_Price,expiry_date,product_ref_no,product_batch_no,Tax_At_Retail_Price,Product_Discount_amount,Sale_Tax_Amount,Sale_Tax,pro_Weight,Gross_Unit_Price,Total_Expanse_PerUnit,WeightedAvgCost,Exchange_Rate, TaxCode, TaxCodeId  from " + text + "tblProductionInventory  Where shop_id = " + Conversions.ToString(shopid) + "AND batch_no  in ( select return_batchno from tblSuppPurchaseReturn)  and batch_type = 'Return'";
				string commandText141 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText141, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSupplierAccounts");
				text4 = " insert into tblSupplierAccounts (supp_account_id,shop_id,supplier_id,amount,transaction_id,transaction_type,tranaction_date,cheque_bounce_status,Exchange_Rate)  select supp_account_id,shop_id,supplier_id,amount,transaction_id,transaction_type,tranaction_date,cheque_bounce_status,Exchange_Rate from " + text + "tblSupplierAccounts  Where shop_id = " + Conversions.ToString(shopid) + "and transaction_id in (select return_id from tblSuppPurchaseReturn  )  and transaction_type = 'Return' ";
				string commandText142 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText142, null, ref RecrodAffected);
				text4 = " select isnull(max(return_id),0)  from " + text + "tblSuppPurchaseReturn  Where shop_id = " + Conversions.ToString(shopid) + " ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = " select isnull(max(return_id),0)  from tblSuppPurchaseReturn  Where shop_id = " + Conversions.ToString(shopid) + " ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " Select return_batchno from " + text + "tblSuppPurchaseReturn  Where shop_id = " + Conversions.ToString(shopid) + " and return_id = " + Conversions.ToString(num) + " ";
					num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
					text4 = "  insert into tblSuppPurchaseReturn (return_id,shop_id,return_no,return_date,supplier_id,invoice_id,return_batchno,comments,IsAssembly,voucher_id,location_id,Voucher_Code)  select return_id,shop_id,return_no,return_date,supplier_id,invoice_id,return_batchno,comments,IsAssembly,voucher_id,location_id,Voucher_Code from " + text + "tblSuppPurchaseReturn  Where shop_id = " + Conversions.ToString(shopid) + " and return_id = " + Conversions.ToString(num) + " ";
					string commandText143 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText143, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblProductionInventory");
					text4 = " insert into tblProductionInventory(production_inventory_id,transaction_date,shop_id,transfer_quantity,comments,Batch_No,Product_Item_ID,batch_type,price,Product_distcount,Product_Sampling,Product_scheme,Purchase_Unit,Purchase_factor,Purchase_qty,Product_Unit_Price,expiry_date,product_ref_no,product_batch_no,Tax_At_Retail_Price,Product_Discount_amount,Sale_Tax_Amount,Sale_Tax,pro_Weight,Gross_Unit_Price,Total_Expanse_PerUnit,WeightedAvgCost,Exchange_Rate , TaxCode, TaxCodeId)  select production_inventory_id,transaction_date,shop_id,transfer_quantity,comments,Batch_No,Product_Item_ID,batch_type,price,Product_distcount,Product_Sampling,Product_scheme,Purchase_Unit,Purchase_factor,Purchase_qty,Product_Unit_Price,expiry_date,product_ref_no,product_batch_no,Tax_At_Retail_Price,Product_Discount_amount,Sale_Tax_Amount,Sale_Tax,pro_Weight,Gross_Unit_Price,Total_Expanse_PerUnit,WeightedAvgCost,Exchange_Rate , TaxCode, TaxCodeId from " + text + "tblProductionInventory  Where shop_id = " + Conversions.ToString(shopid) + "AND batch_no  in ( select return_batchno from tblSuppPurchaseReturn where return_batchno = " + Conversions.ToString(num2) + ")  and batch_type = 'Return'";
					string commandText144 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText144, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblSupplierAccounts");
					text4 = " insert into tblSupplierAccounts (supp_account_id,shop_id,supplier_id,amount,transaction_id,transaction_type,tranaction_date,cheque_bounce_status)  select supp_account_id,shop_id,supplier_id,amount,transaction_id,transaction_type,tranaction_date,cheque_bounce_status from " + text + "tblSupplierAccounts  Where shop_id = " + Conversions.ToString(shopid) + "and transaction_id = " + Conversions.ToString(num) + " and transaction_type = 'Return' ";
					string commandText145 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText145, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblTemplateProductBarcode");
				text4 = " set identity_insert tblTemplateProductBarcode ON insert into tblTemplateProductBarcode (template_product_barcode_id,barcode_name,image_name,rpt_file_name,with_size_color,is_active,no_of_rows,no_of_columns,left_margin,top_margin,max_product_code,default_left_margin,default_right_margin)  select template_product_barcode_id,barcode_name,image_name,rpt_file_name,with_size_color,is_active,no_of_rows,no_of_columns,left_margin,top_margin,max_product_code,default_left_margin,default_right_margin from " + text + "tblTemplateProductBarcode  set identity_insert tblTemplateProductBarcode OFF ";
				string commandText146 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText146, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblWarehouseTransfer");
				dataTable.Clear();
				text4 = " select warehouse_Transfer_id,shop_id,warehouse_Transfer_no,warehouse_Transfer_Date,comments from " + text + "tblWarehouseTransfer  Where shop_id = " + Conversions.ToString(shopid) + "AND warehouse_Transfer_Date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				dataTable = SQLHelper.GetDataTable(text4, sqlTransaction);
				if (dataTable.Rows.Count > 0)
				{
					text4 = " insert into tblWarehouseTransfer (warehouse_Transfer_id,shop_id,warehouse_Transfer_no,warehouse_Transfer_Date,comments)  select warehouse_Transfer_id,shop_id,warehouse_Transfer_no,warehouse_Transfer_Date,comments from " + text + "tblWarehouseTransfer  Where shop_id = " + Conversions.ToString(shopid) + "AND warehouse_Transfer_Date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
					string commandText147 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText147, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblWarehouseTransferDetail");
					text4 = " insert into tblWarehouseTransferDetail (warehouse_Transfer_Detail_id,warehouse_Transfer_id,shop_id,product_item_id,unit_price,transfer_Qty,warehouse_Inventory,shop_Inventory)  select warehouse_Transfer_Detail_id,warehouse_Transfer_id,shop_id,product_item_id,unit_price,transfer_Qty,warehouse_Inventory,shop_Inventory from " + text + "tblWarehouseTransferDetail  Where shop_id = " + Conversions.ToString(shopid) + " AND warehouse_Transfer_id IN (SELECT warehouse_Transfer_id FROM tblWarehouseTransfer)";
					string commandText148 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText148, null, ref RecrodAffected);
				}
				else
				{
					text4 = (" select isnull(max(warehouse_Transfer_id),0)  from " + text + "tblWarehouseTransfer  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
					num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
					text4 = (" select isnull(max(warehouse_Transfer_id),0)  from tblWarehouseTransfer  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
					num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
					text4 = " insert into tblWarehouseTransfer (warehouse_Transfer_id,shop_id,warehouse_Transfer_no,warehouse_Transfer_Date,comments)  select warehouse_Transfer_id,shop_id,warehouse_Transfer_no,warehouse_Transfer_Date,comments from " + text + "tblWarehouseTransfer  Where shop_id = " + Conversions.ToString(shopid) + " and warehouse_Transfer_id = " + Conversions.ToString(num) + " ";
					string commandText149 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText149, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblWarehouseTransferDetail");
					text4 = " insert into tblWarehouseTransferDetail (warehouse_Transfer_Detail_id,warehouse_Transfer_id,shop_id,product_item_id,unit_price,transfer_Qty,warehouse_Inventory,shop_Inventory)  select warehouse_Transfer_Detail_id,warehouse_Transfer_id,shop_id,product_item_id,unit_price,transfer_Qty,warehouse_Inventory,shop_Inventory from " + text + "tblWarehouseTransferDetail  Where shop_id = " + Conversions.ToString(shopid) + " AND warehouse_Transfer_id IN (SELECT warehouse_Transfer_id FROM tblWarehouseTransfer where warehouse_Transfer_id = " + Conversions.ToString(num) + ")";
					string commandText150 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText150, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlDefFinancialYear");
				text4 = " set identity_insert tblGlDefFinancialYear ON insert into tblGlDefFinancialYear (financial_year_id,start_date,end_date,year_code,status,location_id)  select financial_year_id,start_date,end_date,year_code,status,location_id  from " + text + "tblGlDefFinancialYear set identity_insert tblGlDefFinancialYear OFF ";
				string commandText151 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText151, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlDefFinancialYearStatus");
				text4 = " set identity_insert tblGlDefFinancialYearStatus ON insert into tblGlDefFinancialYearStatus (financial_year_status_id,financial_year_id,status,location_id )  select financial_year_status_id,financial_year_id,status,location_id   from " + text + "tblGlDefFinancialYearStatus  set identity_insert tblGlDefFinancialYearStatus OFF ";
				string commandText152 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText152, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlDefGLCostCenter");
				text4 = " set identity_insert tblGlDefGLCostCenter ON insert into tblGlDefGLCostCenter (cost_center_id,cost_center_title,cost_center_type )  select cost_center_id,cost_center_title,cost_center_type   from " + text + "tblGlDefGLCostCenter  set identity_insert tblGlDefGLCostCenter OFF  ";
				string commandText153 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText153, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlDefGLNotes");
				text4 = " set identity_insert tblGlDefGLNotes ON insert into tblGlDefGLNotes (gl_note_id,note_title,note_type,note_no,sort_order )  select gl_note_id,note_title,note_type,note_no,sort_order   from " + text + "tblGlDefGLNotes  set identity_insert tblGlDefGLNotes OFF ";
				string commandText154 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText154, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlDefLocation");
				text4 = " set identity_insert tblGlDefLocation ON insert into tblGlDefLocation (location_id,location_code,location_name,comments,sort_order,location_address,location_phone,location_fax,location_url)  select location_id,location_code,location_name,comments,sort_order,location_address,location_phone,location_fax,location_url   from " + text + "tblGlDefLocation  set identity_insert tblGlDefLocation OFF ";
				string commandText155 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText155, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlDefVoucherType");
				text4 = " set identity_insert tblGlDefVoucherType ON insert into tblGlDefVoucherType  (voucher_type_id,voucher_type,comments,gl_type,sort_order,read_only)  select voucher_type_id,voucher_type,comments,gl_type,sort_order,read_only from " + text + "tblGlDefVoucherType  set identity_insert tblGlDefVoucherType OFF ";
				string commandText156 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText156, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlVoucherTemp");
				text4 = " set identity_insert tblGlVoucherTemp ON insert into tblGlVoucherTemp (voucher_id,location_id,voucher_code,finiancial_year_id,voucher_type_id,voucher_month,voucher_no,voucher_date,paid_to,coa_detail_id,cheque_no,cheque_date,cheque_paid,cheque_paid_date,post,other_voucher,source,cheque_credited,shop_id,shop_code,due_date)  select voucher_id,location_id,voucher_code,finiancial_year_id,voucher_type_id,voucher_month,voucher_no,voucher_date,paid_to,coa_detail_id,cheque_no,cheque_date,cheque_paid,cheque_paid_date,post,other_voucher,source,cheque_credited,shop_id,shop_code,due_date  from " + text + "tblGlVoucherTemp Where shop_id = " + Conversions.ToString(shopid) + "AND voucher_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "'  set identity_insert tblGlVoucherTemp OFF ";
				string commandText157 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText157, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGlVoucherTempDetail");
				text4 = " set identity_insert tblGlVoucherTempDetail ON insert into tblGlVoucherTempDetail (voucher_detail_id,voucher_id,location_id,coa_detail_id,comments,debit_amount,credit_amount,cost_center_id,sp_refrence,direction,shop_id)  select voucher_detail_id,voucher_id,location_id,coa_detail_id,comments,debit_amount,credit_amount,cost_center_id,sp_refrence,direction,shop_id  from " + text + "tblGlVoucherTempDetail  Where shop_id = " + Conversions.ToString(shopid) + " AND voucher_id IN (SELECT voucher_id FROM tblGlVoucherTemp) set identity_insert tblGlVoucherTempDetail OFF ";
				string commandText158 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText158, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefAccountHeads");
				text4 = " set identity_insert tblDefAccountHeads ON insert into tblDefAccountHeads (account_id,field_name,account_type,field_code,sort_order,comments,readonly,GL_Account_num, EnteredDate, EnteredBy, EditedDate, EditedBy )  select account_id,field_name,account_type,field_code,sort_order,comments,readonly,GL_Account_num, EnteredDate, EnteredBy, EditedDate, EditedBy  from " + text + "tblDefAccountHeads  set identity_insert tblDefAccountHeads OFF ";
				string commandText159 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText159, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tbldefTaxCodes");
				text4 = " insert into tbldefTaxCodes (ID, Name, Code, IsSelected, DefaultValue, ApplicableFor, Description)  select ID, Name, Code, IsSelected, DefaultValue, ApplicableFor, Description  from " + text + "tbldefTaxCodes ";
				string commandText160 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText160, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefLoyaltyClubThershold");
				text4 = " set identity_insert tblDefLoyaltyClubThershold ON insert into tblDefLoyaltyClubThershold (ThersholdID, member_type_id, UpgradationPoints, UpgradeToType, BonusPointPer, CardDuplicationPoints, Description, CreationDate, ModificationDate)  select ThersholdID, member_type_id, UpgradationPoints, UpgradeToType, BonusPointPer, CardDuplicationPoints, Description, CreationDate, ModificationDate  from " + text + "tblDefLoyaltyClubThershold  set identity_insert tblDefLoyaltyClubThershold OFF ";
				string commandText161 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText161, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefLoyaltyClubPromoPoints");
				text4 = " set identity_insert tblDefLoyaltyClubPromoPoints ON insert into tblDefLoyaltyClubPromoPoints (PromoID, EventID, EventName,ValidFrom,ValidTo,IsHOPromoPoints,HoPromoPoints,SMS)  Select PromoID, EventID, EventName,ValidFrom,ValidTo,IsHOPromoPoints,HoPromoPoints,SMS  from " + text + "tblDefLoyaltyClubPromoPoints  set identity_insert tblDefLoyaltyClubPromoPoints OFF ";
				string commandText162 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText162, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefLoyaltyClubPromoPointsDetail");
				text4 = " set identity_insert tblDefLoyaltyClubPromoPointsDetail ON insert into tblDefLoyaltyClubPromoPointsDetail (PromoDtlID, PromoID, LineItemID,PromoPoints)  Select PromoDtlID, PromoID, LineItemID,PromoPoints   from " + text + "tblDefLoyaltyClubPromoPointsDetail  set identity_insert tblDefLoyaltyClubPromoPointsDetail OFF ";
				string commandText163 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText163, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tbldefCustomerPatients");
				text4 = " set identity_insert tbldefCustomerPatients on  insert into tbldefCustomerPatients  (patientid, customerid, firstname, lastname, mobile1, mobile2, description, customershopid,enteredby, entereddate, editedby, editeddate)  select patientid, customerid, firstname, lastname, mobile1, mobile2, description, customershopid,enteredby, entereddate, editedby, editeddate  from " + text + "tbldefCustomerPatients set identity_insert tbldefCustomerPatients off ";
				string commandText164 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText164, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefDoctors");
				text4 = " set identity_insert tblDefDoctors ON insert into tblDefDoctors (DoctorID, Salutation,FirstName, LastName, Specialization, Education, Mobile1, Mobile2, Landline, Description, EnteredDate, EnteredBy, EditedDate, EditedBy)  Select DoctorID, Salutation,FirstName, LastName, Specialization, Education, Mobile1, Mobile2, Landline, Description, EnteredDate, EnteredBy, EditedDate, EditedBy  from " + text + "tblDefDoctors  set identity_insert tblDefDoctors OFF ";
				string commandText165 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText165, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefDeliveryMan");
				text4 = " set identity_insert tblDefDeliveryMan ON insert into tblDefDeliveryMan (DeliveryManID, FirstName, LastName, Mobile1, Mobile2, Description, EnteredDate, EnteredBy, EditedDate, EditedBy, ShopID)  Select DeliveryManID, FirstName, LastName, Mobile1, Mobile2, Description, EnteredDate, EnteredBy, EditedDate, EditedBy, ShopID  from " + text + "tblDefDeliveryMan  set identity_insert tblDefDeliveryMan OFF ";
				string commandText166 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText166, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblHomeDeliveryMaster");
				text4 = " set identity_insert tblHomeDeliveryMaster ON insert into tblHomeDeliveryMaster (OrderID, CustomerID, PatientID,DoctorID,ShopID,OrderDate,UserID,ActualOrderValue,ReturnValue,DeliveryManID,CustomerCallingNumber,SMSCommunicationNumber,PrescriptionImagePath,PrescriptionExpiry,  Status,Comments,SaleID,DeliveryDate,ReturnSaleID, EnteredDate, EnteredBy, EditedDate, EditedBy, CustomerShopID, CustomerAddress, CancelReason)  Select OrderID, CustomerID, PatientID,DoctorID,ShopID,OrderDate,UserID,ActualOrderValue,ReturnValue,DeliveryManID,CustomerCallingNumber,SMSCommunicationNumber,PrescriptionImagePath,PrescriptionExpiry,  Status,Comments,SaleID,DeliveryDate,ReturnSaleID, EnteredDate, EnteredBy, EditedDate, EditedBy, CustomerShopID, CustomerAddress, CancelReason  from " + text + "tblHomeDeliveryMaster where shopId = " + Conversions.ToString(shopid) + " set identity_insert tblHomeDeliveryMaster OFF ";
				string commandText167 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText167, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblHomeDeliveryDetail");
				text4 = " set identity_insert tblHomeDeliveryDetail ON insert into tblHomeDeliveryDetail (DetailID, OrderID, ShopID, ProductItemID, Qty,ReturnQty, Price, ReturnAmount)  Select DetailID, OrderID, ShopID, ProductItemID, Qty,ReturnQty, Price, ReturnAmount  from " + text + "tblHomeDeliveryDetail where shopId = " + Conversions.ToString(shopid) + " set identity_insert tblHomeDeliveryDetail OFF ";
				string commandText168 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText168, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefLoyaltyClubPromoPoints");
				text4 = " set identity_insert tblDefLoyaltyClubPromoPoints ON insert into tblDefLoyaltyClubPromoPoints (PromoID, EventID, EventName,ValidFrom,ValidTo,IsHOPromoPoints,HoPromoPoints,SMS)  Select PromoID, EventID, EventName,ValidFrom,ValidTo,IsHOPromoPoints,HoPromoPoints,SMS  from " + text + "tblDefLoyaltyClubPromoPoints  set identity_insert tblDefLoyaltyClubPromoPoints OFF ";
				string commandText169 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText169, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefLoyaltyClubPromoPointsDetail");
				text4 = " set identity_insert tblDefLoyaltyClubPromoPointsDetail ON insert into tblDefLoyaltyClubPromoPointsDetail (PromoDtlID, PromoID, LineItemID,PromoPoints)  Select PromoDtlID, PromoID, LineItemID,PromoPoints   from " + text + "tblDefLoyaltyClubPromoPointsDetail  set identity_insert tblDefLoyaltyClubPromoPointsDetail OFF ";
				string commandText170 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText170, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblCouponMaster");
				text4 = " set identity_insert tblCouponMaster ON insert into tblCouponMaster (CouponID, CouponCode, Disc_Amt_limit,Validfrom,ValidTo,EnteredDateTime,EnteredID,IsLoyaltyCoupan)  Select CouponID, CouponCode, Disc_Amt_limit,Validfrom,ValidTo,EnteredDateTime,EnteredID,IsLoyaltyCoupan  from " + text + "tblCouponMaster  set identity_insert tblCouponMaster OFF ";
				string commandText171 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText171, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblCouponLineItemDtl");
				text4 = " set identity_insert tblCouponLineItemDtl ON insert into tblCouponLineItemDtl (CouponLineItemID, CoupnID, LineItemID,Disc_Per)  Select CouponLineItemID, CoupnID, LineItemID,Disc_Per  from " + text + "tblCouponLineItemDtl  set identity_insert tblCouponLineItemDtl OFF ";
				string commandText172 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText172, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblCouponDtl");
				text4 = " set identity_insert tblCouponDtl ON insert into tblCouponDtl (CouponDtlID, CouponID, CouponNo,Status,shop_id)  Select CouponDtlID, CouponID, CouponNo,Status,shop_id  from " + text + "tblCouponDtl  set identity_insert tblCouponDtl OFF ";
				string commandText173 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText173, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblregionwiseDefltSupp");
				text4 = " set identity_insert tblregionwiseDefltSupp ON insert into tblregionwiseDefltSupp (ID, RegionID, SupplierID,PrdItemID,EnteredDateTime,EnteredUserID)  Select ID, RegionID, SupplierID,PrdItemID,EnteredDateTime,EnteredUserID  from " + text + "tblregionwiseDefltSupp  set identity_insert tblregionwiseDefltSupp OFF ";
				string commandText174 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText174, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblMOQ");
				text4 = " insert into tblMOQ (SupplierId,ProductItemId,MOQ,EnteredDate,EnteredBy,ModifiedDate,ModifiedBy)  Select SupplierId,ProductItemId,MOQ,EnteredDate,EnteredBy,ModifiedDate,ModifiedBy  from " + text + "tblMOQ ";
				string commandText175 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText175, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblPersonInCharge");
				text4 = " set identity_insert tblPersonInCharge ON insert into tblPersonInCharge (ID, SupplierID, PrsnInChargeId,Name,Designation,Phone,Email,Area,Remarks)  Select ID, SupplierID, PrsnInChargeId,Name,Designation,Phone,Email,Area,Remarks from " + text + "tblPersonInCharge  set identity_insert tblPersonInCharge OFF ";
				string commandText176 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText176, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblBlockPrdctsForSale");
				text4 = string.Concat(" set identity_insert tblBlockPrdctsForSale ON insert into tblBlockPrdctsForSale (Block_Product_Id,Product_Item_Id,Blocked_Time,User_Id,ShopID)  Select Block_Product_Id,Product_Item_Id,Blocked_Time,User_Id,ShopID from " + text + "tblBlockPrdctsForSale where ShopID = " + Conversions.ToString(shopid), " set identity_insert tblBlockPrdctsForSale OFF ");
				string commandText177 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText177, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblRequisitionRequestDetail");
				text4 = " insert into tblRequisitionRequestDetail (ro_detail_id,ro_id,product_item_id,row_qty,approved_qty,comments,shop_id,EnteredDateTime,EnteredUserID)  Select ro_detail_id,ro_id,product_item_id,row_qty,approved_qty,comments,shop_id,EnteredDateTime,EnteredUserID from " + text + "tblRequisitionRequestDetail where shop_id= " + Conversions.ToString(shopid);
				string commandText178 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText178, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblRequisitionRequest");
				text4 = " insert into tblRequisitionRequest (ro_id,ro_date,rq_status,approved_status,comments,ro_ref_no,shop_id,UserId,EnteredDateTime,EnteredUserID,is_consolidate_by,is_consolidate,consolidate_date,Requisition_Source)  Select ro_id,ro_date,rq_status,approved_status,comments,ro_ref_no,shop_id,UserId,EnteredDateTime,EnteredUserID,is_consolidate_by,is_consolidate,consolidate_date,Requisition_Source  from " + text + "tblRequisitionRequest where shop_id= " + Conversions.ToString(shopid);
				string commandText179 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText179, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblTalkTimePin");
				text4 = "set identity_insert tblTalkTimePin ON insert into tblTalkTimePin (TalkTimePinId,DownloadTime,Active,ProductItemId,UseAtShopId,SendToShopId,ReadyForSale,Pin,SerialNumber,PurchaseId,EnteredDateTime,EditedDateTime,EnteredUserId,EditedUserId,Sale_ID)  Select TalkTimePinId,DownloadTime,Active,ProductItemId,UseAtShopId,SendToShopId,ReadyForSale,Pin,SerialNumber,PurchaseId,EnteredDateTime,EditedDateTime,EnteredUserId,EditedUserId,Sale_ID from " + text + "tblTalkTimePin where SendToShopId= " + Conversions.ToString(shopid) + " set identity_insert tblTalkTimePin OFF ";
				string commandText180 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText180, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblTemplate");
				text4 = " set identity_insert tblTemplate ON insert into tblTemplate (Id,TemplateCode,TemplateName,SupplierId,StartDate)  Select Id,TemplateCode,TemplateName,SupplierId,StartDate from " + text + "tblTemplate  set identity_insert tblTemplate OFF ";
				string commandText181 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText181, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDetailTemplate");
				text4 = " set identity_insert tblDetailTemplate ON insert into tblDetailTemplate (id,P_Id,ProductItemId,MinQuantity,MaxQuantity,DiscountPrice,Sampling,Scheme,FOC,Vendor_Code)  Select id,P_Id,ProductItemId,MinQuantity,MaxQuantity,DiscountPrice,Sampling,Scheme,FOC,Vendor_Code from " + text + "tblDetailTemplate  set identity_insert tblDetailTemplate OFF ";
				string commandText182 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText182, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblMissedSale");
				text4 = " insert into tblMissedSale (Product_Item_ID, Missed_Qty, Entered_Date,Requisition_Id, Shop_id, User_id, Sale_id, Remarks, MissedSaleId)  Select Product_Item_ID, Missed_Qty, Entered_Date,Requisition_Id, Shop_id, User_id, Sale_id, Remarks, MissedSaleId from " + text + "tblMissedSale where Shop_id= " + Conversions.ToString(shopid);
				string commandText183 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText183, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalesCashTenders");
				text4 = " insert into tblSalesCashTenders (SaleID, ShopID, TenderID, TenderAmount, RefNo,CardNo,CardHolderName)  select SaleID, ShopID, TenderID, TenderAmount, RefNo,CardNo,CardHolderName  from " + text + "tblSalesCashTenders ";
				string commandText184 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText184, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalesAssembly");
				text4 = " set identity_insert tblSalesAssembly ON  insert into tblSalesAssembly (Sale_Assembly_ID, Sale_ID, Shop_ID, Product_Item_ID_Assembly, Product_Item_ID_Part, Quantity, Product_Price)  select Sale_Assembly_ID, Sale_ID, Shop_ID, Product_Item_ID_Assembly, Product_Item_ID_Part, Quantity, Product_Price  from " + text + "tblSalesAssembly where shop_id= " + Conversions.ToString(shopid) + "  set identity_insert tblSalesAssembly OFF";
				string commandText185 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText185, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalesAdvanceOrdersAssembly");
				text4 = " set identity_insert tblSalesAdvanceOrdersAssembly ON  insert into tblSalesAdvanceOrdersAssembly (Sale_Assembly_ID, Sale_ID, Shop_ID, Product_Item_ID_Assembly, Product_Item_ID_Part, Quantity, Product_Price)  select Sale_Assembly_ID, Sale_ID, Shop_ID, Product_Item_ID_Assembly, Product_Item_ID_Part, Quantity, Product_Price  from " + text + "tblSalesAdvanceOrdersAssembly where shop_id= " + Conversions.ToString(shopid) + "  set identity_insert tblSalesAdvanceOrdersAssembly OFF";
				string commandText186 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText186, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalespersonCommission");
				text4 = " set identity_insert tblSalespersonCommission ON  insert into tblSalespersonCommission (ID, Salespersonid, shop_id, sale_id, commissionpercentage)  select ID, Salespersonid, shop_id, sale_id, commissionpercentage  from " + text + "tblSalespersonCommission where shop_id= " + Conversions.ToString(shopid) + "  set identity_insert tblSalespersonCommission OFF";
				string commandText187 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText187, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSaleRfID");
				text4 = " set identity_insert tblSaleRfID ON  insert into tblSaleRfID ([ID], [RFID], [ProductItemId], [TransactionDate], [SaleID], [ShopID], [Qty])  select [ID], [RFID], [ProductItemId], [TransactionDate], [SaleID], [ShopID], [Qty]  from " + text + "tblSaleRfID where ShopID = " + Conversions.ToString(shopid) + "  set identity_insert tblSaleRfID OFF";
				string commandText188 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText188, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefAgeGroups");
				text4 = " set identity_insert tblDefAgeGroups ON insert into tblDefAgeGroups   (age_group_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select age_group_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "tblDefAgeGroups   set identity_insert tblDefAgeGroups OFF";
				string commandText189 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText189, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefCalendarSeasons");
				text4 = " set identity_insert tblDefCalendarSeasons ON insert into tblDefCalendarSeasons  (calendar_season_id,field_name,field_code,start_season,end_season,sort_order,  comments,readonly, EnteredDate, EnteredBy, EditedDate, EditedBy)  select calendar_season_id,field_name,field_code,start_season,end_season,sort_order, comments,readonly, EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "tblDefCalendarSeasons   set identity_insert tblDefCalendarSeasons OFF";
				string commandText190 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText190, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefCategory");
				text4 = " set identity_insert tblDefCategory ON insert into tblDefCategory   (category_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly, EnteredDate, EnteredBy, EditedDate, EditedBy)   select category_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly, EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "tblDefCategory   set identity_insert tblDefCategory OFF";
				string commandText191 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText191, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefCities");
				text4 = " set identity_insert tblDefCities ON insert into tblDefCities   (city_id,  field_name,  field_code,  city_preference,  sort_order,  comments,  readonly, EnteredDate, EnteredBy, EditedDate, EditedBy)   select city_id,  field_name,  field_code,  city_preference,  sort_order,  comments,  readonly, EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "tblDefCities   set identity_insert tblDefCities OFF";
				string commandText192 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText192, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefCityAreas");
				text4 = " set identity_insert tblDefCityAreas ON insert into tblDefCityAreas   (city_area_id,  city_id,  field_name,  field_code,  sort_order,  comments,  readonly, EnteredDate, EnteredBy, EditedDate, EditedBy)   select city_area_id,    city_id,  field_name,  field_code,  sort_order,  comments,  readonly, EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "tblDefCityAreas   set identity_insert tblDefCityAreas OFF";
				string commandText193 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText193, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefCombinitions");
				text4 = " set identity_insert tblDefCombinitions ON insert into tblDefCombinitions   (combinition_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly, EnteredDate, EnteredBy, EditedDate, EditedBy,Inactive)   select combinition_id,  line_item_id, field_name,  field_code,  sort_order,  comments,  readonly, EnteredDate, EnteredBy, EditedDate, EditedBy,Inactive  from  " + text + "tblDefCombinitions   set identity_insert tblDefCombinitions OFF";
				string commandText194 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText194, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefCreditCards");
				text4 = " set identity_insert tblDefCreditCards ON insert into tblDefCreditCards   (credit_card_id,  field_name,  field_code,  sort_order,  comments,  readonly, ThirdPartyAccount, EnteredDate, EnteredBy, EditedDate, EditedBy,CardType,FinjaCard)   select credit_card_id,  field_name,  field_code,  sort_order,  comments,  readonly, ThirdPartyAccount, EnteredDate, EnteredBy, EditedDate, EditedBy,CardType,FinjaCard  from  " + text + "tblDefCreditCards   set identity_insert tblDefCreditCards OFF";
				string commandText195 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText195, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefDefects");
				text4 = " set identity_insert tblDefDefects ON insert into tblDefDefects   (defect_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select defect_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "tblDefDefects   set identity_insert tblDefDefects OFF";
				string commandText196 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText196, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefDiscountProducts");
				text4 = " set identity_insert tblDefDiscounts ON insert into tblDefDiscounts (discount_id,discount_name,discount_code,discount_duration,discount_start_date,discount_end_date,sort_order,discount, discount_type,charged_to,which_products,comments,discount_category,which_shops,readonly,mkt_applicable_for,discount_start_time,  discount_end_time, Is_All_Time, Is_All_Days, Days_of_Weeks,Membership_Type,Is_Campaign,Exchange_Rate,which_customer_type, EnteredDate, EnteredBy, EditedDate, EditedBy, QtyDiscountConfiguration, IsShopBasedPrice)  select discount_id,discount_name,discount_code,discount_duration,discount_start_date,discount_end_date,sort_order,discount, discount_type,charged_to,which_products,comments,discount_category,which_shops,readonly,mkt_applicable_for,discount_start_time,  discount_end_time, Is_All_Time, Is_All_Days, Days_of_Weeks,Membership_Type,Is_Campaign,Exchange_Rate,which_customer_type, EnteredDate, EnteredBy, EditedDate, EditedBy, QtyDiscountConfiguration, IsShopBasedPrice from " + text + " tblDefDiscounts  set identity_insert tblDefDiscounts OFF";
				string commandText197 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText197, null, ref RecrodAffected);
				text4 = " set identity_insert tblDefDiscountProducts ON insert into tblDefDiscountProducts  (discount_product_id,discount_id,discount,discount_type,Product_Item_ID,DiscCategory) select discount_product_id,discount_id,discount,discount_type,Product_Item_ID,DiscCategory from  " + text + "tblDefDiscountProducts   set identity_insert tblDefDiscountProducts OFF";
				string commandText198 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText198, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefDiscountShops");
				text4 = " set identity_insert tblDefDiscountShops ON  insert into tblDefDiscountShops  (discount_shop_id,  discount_id, shop_id)  select discount_shop_id,discount_id,shop_id  from " + text + "tblDefDiscountShops set identity_insert tblDefDiscountShops OFF ";
				string commandText199 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText199, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tbldefdiscountProductsTier");
				text4 = " set identity_insert tbldefdiscountProductsTier ON  insert into tbldefdiscountProductsTier  (Tier_ID, Discount_ID, Product_Item_ID, From_Qty, To_Qty, Price)  select Tier_ID, Discount_ID, Product_Item_ID, From_Qty, To_Qty, Price  from " + text + "tbldefdiscountProductsTier set identity_insert tbldefdiscountProductsTier OFF ";
				string commandText200 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText200, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblgrnrfid");
				text4 = " set identity_insert tblgrnrfid ON  insert into tblgrnrfid  (PKID, RFID, ProductItemId, TransactionDate, GRNId, ShopId, BatchNo, ExpiryDate)  select PKID, RFID, ProductItemId, TransactionDate, GRNId, ShopId, BatchNo, ExpiryDate  from " + text + "tblgrnrfid set identity_insert tblgrnrfid OFF ";
				string commandText201 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText201, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefEmployeeType");
				text4 = " set identity_insert tblDefEmployeeType ON insert into tblDefEmployeeType   (employee_type_id,  field_name,  field_code,  sort_order,  comments,  readonly, EnteredDate, EnteredBy, EditedDate, EditedBy)   select employee_type_id,  field_name,  field_code,  sort_order,  comments,  readonly, EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "tblDefEmployeeType   set identity_insert tblDefEmployeeType OFF";
				string commandText202 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText202, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefLineItems");
				text4 = " set identity_insert tblDefLineItems ON insert into tblDefLineItems   (line_item_id,  field_name,  field_code,  product_code,  sort_order,  comments,  readonly,  gl_acc_LineItem,  IsAssortmentEnabled,IsLoyalityClubItem,IsOneLoadLineItem,   EnteredDate, EnteredBy, EditedDate, EditedBy, IsAllowDecimal,IsJewelleryDepertment,ShopifyCollectionId,IsServiceLineItem)  select line_item_id,  field_name,  field_code,  product_code,  sort_order,  comments,  readonly,  gl_acc_LineItem,  IsAssortmentEnabled,  IsLoyalityClubItem,IsOneLoadLineItem,   EnteredDate, EnteredBy, EditedDate, EditedBy, IsAllowDecimal,IsJewelleryDepertment,ShopifyCollectionId,IsServiceLineItem  from  " + text + "tblDefLineItems   set identity_insert tblDefLineItems OFF";
				string commandText203 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText203, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefLocations");
				text4 = " set identity_insert tblDefLocations ON insert into tblDefLocations   (location_id,  parent_location_id,  shop_id,  field_name,  field_code,  sort_order,   comments)   select location_id,  parent_location_id,  shop_id,  field_name,  field_code,  sort_order,  comments  from  " + text + "tblDefLocations  set identity_insert tblDefLocations OFF";
				string commandText204 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText204, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefMembershipGroups");
				text4 = " set identity_insert tblDefMembershipGroups ON insert into tblDefMembershipGroups(group_id,field_name,field_code,sort_order,comments,readonly,group_discount)  select group_id,field_name,field_code,sort_order,comments,readonly,group_discount from " + text + "tblDefMembershipGroups set identity_insert tblDefMembershipGroups OFF ";
				string commandText205 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText205, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefMemberTypes");
				text4 = " set identity_insert tblDefMemberTypes ON insert into tblDefMemberTypes   (member_type_id,  field_name,  field_code,  discount_percentage,  percentage_code,  comments,  readonly,  sort_order,  default_type,  EarningPointsPercentage, TypeCategoryID, IsActive , IsVisibleOnAllShops, IsAutoActivate,   EnteredDate, EnteredBy, EditedDate, EditedBy  ,IsEmployeeDiscOn, PurchaseLimit, DiscountDuration, QtyLimit, DurationMonths,WholeSale)  select member_type_id,  field_name,  field_code,  discount_percentage,  percentage_code,  comments,  readonly,  sort_order,  default_type,  EarningPointsPercentage, TypeCategoryID, IsActive , IsVisibleOnAllShops, IsAutoActivate,  EnteredDate, EnteredBy, EditedDate, EditedBy  ,IsEmployeeDiscOn, PurchaseLimit, DiscountDuration, QtyLimit, DurationMonths,WholeSale  from  " + text + "tblDefMemberTypes   set identity_insert tblDefMemberTypes OFF";
				string commandText206 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText206, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefOrderAttributes");
				text4 = " set identity_insert tblDefOrderAttributes ON insert into tblDefOrderAttributes  (order_attributes_id,field_name,field_code,sort_order,comments,readonly)  select order_attributes_id,field_name,field_code,sort_order,comments,readonly  from " + text + "tblDefOrderAttributes  set identity_insert tblDefOrderAttributes OFF ";
				string commandText207 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText207, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefPackagingCodes");
				text4 = " set identity_insert tblDefPackagingCodes ON insert into tblDefPackagingCodes  (packaging_code_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy)  select packaging_code_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "tblDefPackagingCodes   set identity_insert tblDefPackagingCodes OFF";
				string commandText208 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText208, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefProdInvTemplateDetails");
				text4 = " set identity_insert tblDefProdInvTemplateDetails ON insert into tblDefProdInvTemplateDetails(inventory_level_detail_id,shop_id,min_level,opt_level,max_level,template_name)  select inventory_level_detail_id,shop_id,min_level,opt_level,max_level,template_name from " + text + "tblDefProdInvTemplateDetails set identity_insert tblDefProdInvTemplateDetails OFF ";
				string commandText209 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText209, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefProductAssembly");
				text4 = " set identity_insert tblDefProductAssembly ON insert into tblDefProductAssembly   (Product_Assembly_ID,  Product_Item_ID_Assembly,  Product_Item_ID_Part,  Quantity,  Start_Date, AssemblyConsumptionLevel)   select Product_Assembly_ID,  Product_Item_ID_Assembly,  Product_Item_ID_Part,  Quantity,  Start_Date, AssemblyConsumptionLevel  from  " + text + "tblDefProductAssembly   set identity_insert tblDefProductAssembly OFF";
				string commandText210 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText210, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefProductGroups");
				text4 = " set identity_insert tblDefProductGroups ON insert into tblDefProductGroups  (product_group_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy)  select product_group_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "tblDefProductGroups   set identity_insert tblDefProductGroups OFF";
				string commandText211 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText211, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefProductInvLevelNBlock");
				text4 = " set identity_insert tblDefProductInvLevelNBlock ON insert into tblDefProductInvLevelNBlock (product_inventory_id,shop_id,min_level,opt_level,max_level,block_status,block_date,block_comments,Product_Item_ID,ReOrder_Point    )  select product_inventory_id,shop_id,min_level,opt_level,max_level,block_status,block_date,block_comments,Product_Item_ID,ReOrder_Point     from " + text + "tblDefProductInvLevelNBlock where shop_id = " + Conversions.ToString(shopid) + " set identity_insert tblDefProductInvLevelNBlock OFF ";
				string commandText212 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText212, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefProductPrice");
				text4 = " set identity_insert tblDefProductPrice ON insert into tblDefProductPrice  (product_price_id,product_price,start_date,end_date,readonly,product_item_id,SyncDate,RRP)  select product_price_id,product_price,start_date,end_date,readonly,product_item_id,SyncDate,RRP  from  " + text + "tblDefProductPrice   set identity_insert tblDefProductPrice OFF";
				string commandText213 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText213, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefProductPriceCustomerBased");
				text4 = " set identity_insert tblDefProductPriceCustomerBased ON insert into tblDefProductPriceCustomerBased   (customer_product_price_id,  customer_id,  shop_id,  Item_id,  Price,  Last_updated)   select customer_product_price_id,  customer_id, shop_id,  Item_id,  Price,  Last_updated  from  " + text + "tblDefProductPriceCustomerBased   set identity_insert tblDefProductPriceCustomerBased OFF";
				string commandText214 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText214, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefProductPriceShopBased");
				text4 = " set identity_insert tblDefProductPriceShopBased ON insert into tblDefProductPriceShopBased  (Shop_product_price_id,Shop_id,Item_id,Price,Last_updated)  select Shop_product_price_id,Shop_id,Item_id,Price,Last_updated  from " + text + "tblDefProductPriceShopBased  set identity_insert tblDefProductPriceShopBased OFF";
				string commandText215 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText215, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefProducts");
				text4 = " set identity_insert tblDefProducts ON insert into tblDefProducts  (product_id,line_item_id,item_name,sort_order,category_id,Gender,  Average_cost,product_life_type,Product_code,Product_number,calendar_season_id,  Technical_details,supplier_id,Basic_designed,Value_addition_by_ID,Product_group_id,  Acquire_type,Manufacture_type,Purchase_type,Packaging_code_id,Age_groups_id,  status,IsDefault,mem_discount_criteria,custom_discount,number_of_pieces,  Creation_Date,Product_Thumbnail,Product_Pic,subcategory_id,Cost_Type,IsUserDefine,  Other_Code,Pur_Con_Unit,Pur_Con_factor,Tax_At_Retail_Price,Sale_Tax,Barcode_Print,  vat,vat_type,FloatingPrice,CurrencyID, SalesTaxCodeID, EnteredBy, EnteredDate, EditedBy, EditedDate, InternalComments, Allow_Below_Cost, Allow_Price_Change,HSCode,RFIDProduct,OnlineProductId,NotForDiscount)  select product_id,line_item_id,item_name,sort_order,category_id,Gender,  Average_cost,product_life_type,Product_code,Product_number,calendar_season_id,  Technical_details,supplier_id,Basic_designed,Value_addition_by_ID,Product_group_id,  Acquire_type,Manufacture_type,Purchase_type,Packaging_code_id,Age_groups_id,  status,IsDefault,mem_discount_criteria,custom_discount,number_of_pieces,  Creation_Date,Product_Thumbnail,Product_Pic,subcategory_id,Cost_Type,IsUserDefine,  Other_Code,Pur_Con_Unit,Pur_Con_factor,Tax_At_Retail_Price,Sale_Tax,Barcode_Print,  vat, vat_type,FloatingPrice,CurrencyID, SalesTaxCodeID, EnteredBy, EnteredDate, EditedBy, EditedDate, InternalComments, Allow_Below_Cost, Allow_Price_Change,HSCode,RFIDProduct,OnlineProductId,NotForDiscount  from  " + text + "tblDefProducts   set identity_insert tblDefProducts OFF";
				string commandText216 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText216, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefproductAlternateBarcode");
				text4 = " set identity_insert tbldefProductAlternateBarcode ON insert into tbldefProductAlternateBarcode  ([AlternateBarcode_ID], [Barcode], [Qty],  [Product_item_id],  [Unit] ) SELECT    [AlternateBarcode_ID], [Barcode], [Qty],  [Product_item_id],  [Unit] from  " + text + "tbldefProductAlternateBarcode  set identity_insert tbldefProductAlternateBarcode OFF";
				string commandText217 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText217, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefproductAlternateBarcodePrice");
				text4 = " set identity_insert tblDefproductAlternateBarcodePrice ON insert into tblDefproductAlternateBarcodePrice  ([AlternateBarcodePrice_id] ,   [AlternateBarcode_ID] ,   [Start_date] ,   [End_date] ,   [Price])  SELECT       [AlternateBarcodePrice_id] ,   [AlternateBarcode_ID] ,   [Start_date] ,   [End_date] ,   [Price]  from  " + text + "tblDefproductAlternateBarcodePrice  set identity_insert tblDefproductAlternateBarcodePrice OFF";
				string commandText218 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText218, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefNestedProductPriceShopBased");
				text4 = " set identity_insert tblDefNestedProductPriceShopBased ON insert into tblDefNestedProductPriceShopBased  ([Shop_product_price_id] ,   [Shop_id] ,   [Item_id] ,   [Nested_ID] ,   [Price] ,  [Last_updated] )  SELECT       [Shop_product_price_id] ,   [Shop_id] ,   [Item_id] ,   [Nested_ID] ,   [Price] ,  [Last_updated]  from  " + text + "tblDefNestedProductPriceShopBased  set identity_insert tblDefNestedProductPriceShopBased OFF";
				string commandText219 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText219, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefNestedProductPriceCustomerBased");
				text4 = " set identity_insert tblDefNestedProductPriceCustomerBased ON insert into tblDefNestedProductPriceCustomerBased  ([customer_product_price_id] ,   [customer_id] ,   [item_id] ,   [Nested_ID] ,   [Price] ,  [Last_updated] )  SELECT       [customer_product_price_id] ,   [customer_id] ,   [item_id] ,   [Nested_ID] ,   [Price] ,  [Last_updated]  from  " + text + "tblDefNestedProductPriceCustomerBased  set identity_insert tblDefNestedProductPriceCustomerBased OFF";
				string commandText220 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText220, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("TblDefReturnReasons");
				text4 = " set identity_insert TblDefReturnReasons ON insert into TblDefReturnReasons  ([ReasonID] ,   [ReasonDescription] ,   [EnteredDate] ,   [EnteredBy] ,   [EditedDate] ,  [EditedBy] ,  [sort_order] )  SELECT       [ReasonID] ,   [ReasonDescription] ,   [EnteredDate] ,   [EnteredBy] ,   [EditedDate] ,  [EditedBy] ,  [sort_order]  from  " + text + "TblDefReturnReasons  set identity_insert TblDefReturnReasons OFF";
				string commandText221 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText221, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblLineItemShopBasedInventoryConfiguration");
				text4 = " set identity_insert tblLineItemShopBasedInventoryConfiguration ON insert into tblLineItemShopBasedInventoryConfiguration  ([config_id], [shop_id], [lineitem_id],  [config_value] )  SELECT    [config_id], [shop_id], [lineitem_id],  [config_value]  from  " + text + "tblLineItemShopBasedInventoryConfiguration  set identity_insert tblLineItemShopBasedInventoryConfiguration OFF";
				string commandText222 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText222, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblNeoDynamicBCTemplates");
				text4 = " set identity_insert tblNeoDynamicBCTemplates ON insert into tblNeoDynamicBCTemplates  ([nd_id], [nd_templateName], [nd_columns],  [nd_rows] ,  [nd_labelWidth] ,  [nd_labelHeight] ,  [nd_labelTopGap] ,  [nd_labelLeftGap] ,  [nd_verticalGap] ,  [nd_horizontalGap] ,  [nd_barWidth] ,  [nd_barHeight] ,  [nd_sheetTopMargin] ,  [nd_sheetLeftMargin] ,  [nd_scale] ,  [nd_LaserPrinter] )  SELECT    [nd_id], [nd_templateName], [nd_columns],  [nd_rows],  [nd_labelWidth] ,  [nd_labelHeight] ,  [nd_labelTopGap] ,  [nd_labelLeftGap] ,  [nd_verticalGap] ,  [nd_horizontalGap] ,  [nd_barWidth] ,  [nd_barHeight] ,  [nd_sheetTopMargin] ,  [nd_sheetLeftMargin] ,  [nd_scale] ,  [nd_LaserPrinter]   from  " + text + "tblNeoDynamicBCTemplates  set identity_insert tblNeoDynamicBCTemplates OFF";
				string commandText223 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText223, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblBarcodePrinterTemplate");
				text4 = " set identity_insert tblBarcodePrinterTemplate ON insert into tblBarcodePrinterTemplate  ([bpID], [bpDesc], [bpPrinter],  [bpPrinterPort] ,  [bpLabelWidth] ,  [bpLabelHeight] ,  [bpBarType] ,  [bpColumn] ,  [bpXDistance] ,  [bpBarX] ,  [bpBarY] ,  [bpBarHeight] ,  [bpBarReadable] ,  [bpBarRotation] ,  [bpBarNarrow] ,  [bpBarWide] , [bpMaxLength], [bpBarWidth], [bpPrintAreaWidth], [bpPrintAreaHeight], [PrintLogo], [Font])  SELECT    [bpID], [bpDesc], [bpPrinter],  [bpPrinterPort] ,  [bpLabelWidth] ,  [bpLabelHeight] ,  [bpBarType] ,  [bpColumn] ,  [bpXDistance] ,  [bpBarX] ,  [bpBarY] ,  [bpBarHeight] ,  [bpBarReadable] ,  [bpBarRotation] ,  [bpBarNarrow] ,  [bpBarWide] , [bpMaxLength], [bpBarWidth], [bpPrintAreaWidth], [bpPrintAreaHeight], [PrintLogo], [Font]  from  " + text + "tblBarcodePrinterTemplate  set identity_insert tblBarcodePrinterTemplate OFF";
				string commandText224 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText224, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblBarcodePrinterTemplateDetail");
				text4 = " set identity_insert tblBarcodePrinterTemplateDetail ON insert into tblBarcodePrinterTemplateDetail  ([bpDetailID], [bpID], [bpLabelField],  [bpPrintOnLabel] ,  [bpXPosition] ,  [bpYPosition] ,  [bpFont] ,  [bpFontWidth] ,  [bpFontHeight] ,  [bpRotation] ,  [bpFieldWidth] ,  [bpFieldHeight] ,  [bpFieldLength] ,  [bpPrefix] ,  [isBold] )  SELECT    [bpDetailID], [bpID], [bpLabelField],  [bpPrintOnLabel] ,  [bpXPosition] ,  [bpYPosition] ,  [bpFont] ,  [bpFontWidth] ,  [bpFontHeight] ,  [bpRotation] ,  [bpFieldWidth] ,  [bpFieldHeight] ,  [bpFieldLength] ,  [bpPrefix] ,  [isBold]  from  " + text + "tblBarcodePrinterTemplateDetail  set identity_insert tblBarcodePrinterTemplateDetail OFF";
				string commandText225 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText225, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblCustomToolbar");
				text4 = " set identity_insert tblCustomToolbar ON insert into tblCustomToolbar  ([group_id], [button_index], [Caption],  [ToolTip] ,  [Link_screen_name] ,  [Width] ,  [Height] ,  [Status] ,  [sort_order] ,  [Pk_id] ,  [ButtonImage] )  SELECT    [group_id], [button_index], [Caption],  [ToolTip] ,  [Link_screen_name] ,  [Width] ,  [Height] ,  [Status] ,  [sort_order] ,  [Pk_id] ,  [ButtonImage]  from  " + text + "tblCustomToolbar  set identity_insert tblCustomToolbar OFF";
				string commandText226 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText226, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefProductsDefaultValues");
				text4 = " set identity_insert tblDefProductsDefaultValues ON insert into tblDefProductsDefaultValues (Product_Default_Value_ID,line_item_id,item_name,sort_order,category_id,Gender,Average_cost,product_life_type,Product_code,calendar_season_id,Technical_details,supplier_id,Basic_designed,Value_addition_by_ID,Product_group_id,Acquire_type,Manufacture_type,Purchase_type,Packaging_code_id,Age_groups_id,status,mem_discount_criteria,custom_discount,number_of_pieces,Creation_Date,subcategory_id,Cost_type,Barcode_Print,SalesTaxCodeID,HSCode,vat,sale_tax,WholeSalePrice)  select Product_Default_Value_ID,line_item_id,item_name,sort_order,category_id,Gender,Average_cost,product_life_type,Product_code,calendar_season_id,Technical_details,supplier_id,Basic_designed,Value_addition_by_ID,Product_group_id,Acquire_type,Manufacture_type,Purchase_type,Packaging_code_id,Age_groups_id,status,mem_discount_criteria,custom_discount,number_of_pieces,Creation_Date,subcategory_id,Cost_type,Barcode_Print,SalesTaxCodeID,HSCode,vat,sale_tax,WholeSalePrice from " + text + "tblDefProductsDefaultValues  set identity_insert tblDefProductsDefaultValues OFF ";
				string commandText227 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText227, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefProductValueAdditionBy");
				text4 = " set identity_insert tblDefProductValueAdditionBy ON insert into tblDefProductValueAdditionBy  (Value_Addition_By_ID,  Field_Name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy)  select Value_Addition_By_ID,  Field_Name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "tblDefProductValueAdditionBy   set identity_insert tblDefProductValueAdditionBy OFF";
				string commandText228 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText228, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefSeasons");
				text4 = " set identity_insert tblDefSeasons ON insert into tblDefSeasons  (season_id,  top_season,  field_name,  field_code,  sort_order,  comments,  readonly)  select season_id,  top_season,  field_name,  field_code,  sort_order,  comments,  readonly  from  " + text + "tblDefSeasons   set identity_insert tblDefSeasons OFF";
				string commandText229 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText229, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tbldefcardtype");
				text4 = " set identity_insert tbldefcardtype ON insert into tbldefcardtype  (ID,  Name,  Code,  Comments,created_by,created_date,modified_by,modified_date,ExpireAfterDays )  select ID,  Name,  Code,  Comments,created_by,created_date,modified_by,modified_date,ExpireAfterDays   from  " + text + "tbldefcardtype   set identity_insert tbldefcardtype OFF";
				string commandText230 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText230, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tbldefCards");
				text4 = " set identity_insert tblGiftCardRegions ON insert into tblGiftCardRegions  (Id,  GiftCardType_Id,  Region_Id)  select Id,  GiftCardType_Id,  Region_Id  from  " + text + "tblGiftCardRegions   set identity_insert tblGiftCardRegions OFF";
				string commandText231 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText231, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tbldefCards");
				text4 = " set identity_insert tbldefCards ON insert into tbldefCards  (ID,  Card_no,  Alternate_card_no,  Batch_no,Shop_id,current_Loc,Card_Type_id,No_of_gift_card,is_Fixed_den,amount,Ref_no,Card_Gen_Date,Card_Status,created_by,creation_date,modified_by,modified_date,IsActive,MemberName,PhoneMobile )  select ID,  Card_no,  Alternate_card_no,  Batch_no,Shop_id,current_Loc,Card_Type_id,No_of_gift_card,is_Fixed_den,amount,Ref_no,Card_Gen_Date,Card_Status,created_by,creation_date,modified_by,modified_date,IsActive,MemberName,PhoneMobile  from  " + text + "tbldefCards   set identity_insert tbldefCards OFF";
				string commandText232 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText232, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGiftCardLedger");
				text4 = string.Concat("  insert into tblGiftCardLedger  (ID,  CardID,  cardNo,  Sale_Shop_ID,POS_Code,Sale_Date,top_up_Amt,Cash_Amount,Card_amt,CardExpiryDate,sale_id )  select ID,  CardID,  cardNo,  Sale_Shop_ID,POS_Code,Sale_Date,top_up_Amt,Cash_Amount,Card_amt,CardExpiryDate,sale_id  from  " + text + "tblGiftCardLedger where  Sale_Shop_ID=" + Conversions.ToString(shopid), " ");
				string commandText233 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText233, null, ref RecrodAffected);
				text4 = " insert into tblAccountTransactions (account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate)  select account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate  from " + text + "tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + " and comments in ('Gift Card Sale','Gift Card Sale(Cash)','Gift Card Sale(Credit Card)')";
				string commandText234 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText234, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblGiftCardTender");
				text4 = "  insert into tblGiftCardTender  (ID,  shopID,  TenderID,  TenderAmount )  select ID,  shopID,  TenderID,  TenderAmount  from  " + text + "tblGiftCardTender where shopID=" + Conversions.ToString(shopid) + "  ";
				string commandText235 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText235, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShopCommissionSharing");
				text4 = " set identity_insert tblDefShopCommissionSharing ON insert into tblDefShopCommissionSharing (shop_commision_id,shop_id,gross_sale_percentage,discount_id,discount_percentage,comments,readonly,membership_disc_percentage,start_date,end_date,line_item_id)  select shop_commision_id,shop_id,gross_sale_percentage,discount_id,discount_percentage,comments,readonly,membership_disc_percentage,start_date,end_date,line_item_id from " + text + "tblDefShopCommissionSharing  where Shop_id = " + Conversions.ToString(shopid) + " set identity_insert tblDefShopCommissionSharing OFF ";
				string commandText236 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText236, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShopCommissionSharingAttrbased");
				text4 = " set identity_insert tblDefShopCommissionSharingAttrbased ON insert into tblDefShopCommissionSharingAttrbased (shop_commision_id,shop_id,gross_sale_percentage,discount_id,discount_percentage,comments,readonly,membership_disc_percentage,start_date,end_date,attribute_id, entereddate, enteredby, editeddate, editedby)  select shop_commision_id,shop_id,gross_sale_percentage,discount_id,discount_percentage,comments,readonly,membership_disc_percentage,start_date,end_date,attribute_id, entereddate, enteredby, editeddate, editedby from " + text + "tblDefShopCommissionSharingAttrbased  where Shop_id = " + Conversions.ToString(shopid) + " set identity_insert tblDefShopCommissionSharingAttrbased OFF ";
				string commandText237 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText237, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShopCreditCards");
				text4 = " set identity_insert tblDefShopCreditCards ON insert into tblDefShopCreditCards  (shop_credit_card_id,  shop_id,  credit_card_id,  credit_card_commission,  comments,  sort_order,  readonly, GL_CreditCard_Acc_Id, EnteredDate, EnteredBy, EditedDate, EditedBy, DiscountMaxLimit, DiscountPercentage)  select shop_credit_card_id, shop_id,  credit_card_id,  credit_card_commission,  comments,  sort_order,  readonly, GL_CreditCard_Acc_Id, EnteredDate, EnteredBy, EditedDate, EditedBy , DiscountMaxLimit, DiscountPercentage  from  " + text + "tblDefShopCreditCards   where Shop_id = " + Conversions.ToString(shopid) + " set identity_insert tblDefShopCreditCards OFF";
				string commandText238 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText238, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShopEmployees");
				text4 = " set identity_insert tblDefShopEmployees ON insert into tblDefShopEmployees  (shop_employee_id,  shop_id,  field_name,  field_Code,  employee_type_id,  salary,  start_date,  end_date,  sort_order,  readonly,  IsSalesperson, EnteredDate, EnteredBy, EditedDate, EditedBy,Phone,Email,RegistrationNumber,SPCommission)  select shop_employee_id,  shop_id,  field_name,  field_Code,  employee_type_id,  salary,  start_date,  end_date,  sort_order,  readonly,  IsSalesperson, EnteredDate, EnteredBy, EditedDate, EditedBy,Phone,Email,RegistrationNumber,SPCommission  from  " + text + "tblDefShopEmployees   where Shop_id = " + Conversions.ToString(shopid) + " set identity_insert tblDefShopEmployees OFF";
				string commandText239 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText239, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblEmployeeLicenseInfo");
				text4 = " set identity_insert tblEmployeeLicenseInfo ON insert into tblEmployeeLicenseInfo  (id,  ShopID,  EmployeeID,  StartDate,  EndDate,  LicenseNo )  select id,  ShopID,  EmployeeID,  StartDate,  EndDate,  LicenseNo  from  " + text + "tblEmployeeLicenseInfo   where ShopID = " + Conversions.ToString(shopid) + " set identity_insert tblEmployeeLicenseInfo OFF";
				string commandText240 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText240, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblPromotionProducts");
				text4 = " set identity_insert tblPromotionProducts ON insert into tblPromotionProducts  (PromotionId,  ProductItemId,  Fromdate,  ToDate,  PromotionMessage,  PromotedProductItemId )  select PromotionId,  ProductItemId,  Fromdate,  ToDate,  PromotionMessage,  PromotedProductItemId  from  " + text + "tblPromotionProducts   set identity_insert tblPromotionProducts OFF";
				string commandText241 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText241, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShopExpenseSharing");
				text4 = " set identity_insert tblDefShopExpenseSharing ON insert into tblDefShopExpenseSharing (expense_sharing_id,shop_id,account_id,sharing_percentage,comments,readonly,start_date,end_date)  select expense_sharing_id,shop_id,account_id,sharing_percentage,comments,readonly,start_date,end_date  from " + text + "tblDefShopExpenseSharing  where Shop_id = " + Conversions.ToString(shopid) + " set identity_insert tblDefShopExpenseSharing OFF ";
				string commandText242 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText242, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShopGroups");
				text4 = " set identity_insert tblDefShopGroups ON insert into tblDefShopGroups  (shop_group_id,  field_name,  field_code,  sort_order,  comments,  readonly)  select shop_group_id,  field_name,  field_code,  sort_order,  comments,  readonly  from  " + text + "tblDefShopGroups   set identity_insert tblDefShopGroups OFF";
				string commandText243 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText243, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShopOpenBalance");
				text4 = " insert into tblDefShopOpenBalance (shop_open_balance_id,dated,opening_balance,daily_transaction_closed,shop_id,cash_difference,closing_balance,comments,frenchise_closing_payableTo_Ho,transaction_time,sdr_ref_id,voucher_list,Physical_Cash,Cash_Submitted,System_Cash,voucher_list_new,Voucher_Code_lst)  select shop_open_balance_id,dated,opening_balance,daily_transaction_closed,shop_id,cash_difference,closing_balance,comments,frenchise_closing_payableTo_Ho,transaction_time,sdr_ref_id,voucher_list,Physical_Cash,Cash_Submitted,System_Cash,voucher_list_new,Voucher_Code_lst  from " + text + "tblDefShopOpenBalance  where shop_id = " + Conversions.ToString(shopid);
				string commandText244 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText244, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShopPriorityTemplate");
				text4 = " set identity_insert tblDefShopPriorityTemplate ON insert into tblDefShopPriorityTemplate (shop_priority_template_id,template_name,shop_id,shop_priority)  select shop_priority_template_id,template_name,shop_id,shop_priority from " + text + "tblDefShopPriorityTemplate  set identity_insert tblDefShopPriorityTemplate OFF ";
				string commandText245 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText245, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShopProductLocations");
				text4 = " set identity_insert tblDefShopProductLocations ON insert into tblDefShopProductLocations (shop_product_location_id,shop_id,product_id,location_id,location_string)  select shop_product_location_id,shop_id,product_id,location_id,location_string from " + text + "tblDefShopProductLocations  set identity_insert tblDefShopProductLocations OFF ";
				string commandText246 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText246, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShops");
				text4 = " set identity_insert tblDefShops ON insert into tblDefShops  (shop_id,  shop_name,  shop_code,  shop_priority,  ownership,  shop_group_id,  shop_type,  opening_date,  closing_date,  city_id,  membership_from,  membership_to,  sort_order,  shop_email,  address,  phone1,  phone2, comments, last_membership_no,  member_fee_exemption,  fee_exempt_sdate,  fee_exempt_edate,  last_Invoice,  STN_no,  NTN_no,  Print_STN,  print_NTN,  STPercentage,  STApplicable,  IsReplecatedShop,  new_item_in_str_dispatch, physical_audit_implement,  isWholeSales,  IsMembershipSecurity,  isInvoiceHolding,   ITPercentage,  ShopMembershipCode,  gl_acc_sale,  gl_acc_expense,  gl_acc_phy_audit_expense, gl_acc_cash_in_hand,  gl_acc_COGS,  gl_acc_cr_card_rec,  gl_shop_code, IsDisableDataSync, industrycode, EnteredDate, EnteredBy, EditedDate, EditedBy,Setting_Type,RFIDShop,TaxInfo)  select shop_id,  shop_name,  shop_code,   shop_priority,  ownership,  shop_group_id,  shop_type,  opening_date,  closing_date,  city_id,  membership_from,  membership_to,  sort_order,  shop_email,  address,  phone1,  phone2,  comments,  last_membership_no,  member_fee_exemption,  fee_exempt_sdate,  fee_exempt_edate,  last_Invoice,  STN_no,  NTN_no,  Print_STN,  print_NTN,  STPercentage, STApplicable,  IsReplecatedShop,  new_item_in_str_dispatch,  physical_audit_implement,  isWholeSales,  IsMembershipSecurity,  isInvoiceHolding,  ITPercentage,  ShopMembershipCode,  gl_acc_sale,  gl_acc_expense,  gl_acc_phy_audit_expense,  gl_acc_cash_in_hand,  gl_acc_COGS,  gl_acc_cr_card_rec,  gl_shop_code, IsDisableDataSync  , industrycode, EnteredDate, EnteredBy, EditedDate, EditedBy,Setting_Type,RFIDShop,TaxInfo  from  " + text + "tblDefShops   set identity_insert tblDefShops OFF";
				string commandText247 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText247, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShopSeasons");
				text4 = " set identity_insert tblDefShopSeasons ON insert into tblDefShopSeasons  (shop_season_id,  season_id,  shop_id,  sort_order,  readonly,  comments,  start_date_day,  start_date_month,  end_date_day,  end_date_month)  select shop_season_id,  season_id,  shop_id,  sort_order, readonly,  comments,  start_date_day,  start_date_month,  end_date_day,  end_date_month  from  " + text + "tblDefShopSeasons   where Shop_id = " + Conversions.ToString(shopid) + " set identity_insert tblDefShopSeasons OFF";
				string commandText248 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText248, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefsizes");
				text4 = " set identity_insert tblDefsizes ON insert into tblDefsizes  (size_id,line_item_id,field_name,field_code,sort_order,comments,readonly, EnteredDate, EnteredBy, EditedDate, EditedBy,Inactive)  select size_id,line_item_id,field_name,field_code,sort_order,comments,readonly, EnteredDate, EnteredBy, EditedDate, EditedBy,Inactive  from  " + text + "tblDefsizes    set identity_insert tblDefsizes OFF";
				string commandText249 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText249, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefStrTemplate");
				text4 = " set identity_insert tblDefStrTemplate ON insert into tblDefStrTemplate (str_template_id,field_name,field_code,line_item_id,comments,readonly)  select str_template_id,field_name,field_code,line_item_id,comments,readonly from " + text + "tblDefStrTemplate  set identity_insert tblDefStrTemplate OFF ";
				string commandText250 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText250, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefStrTemplateDetails");
				text4 = " set identity_insert tblDefStrTemplateDetails on insert into tblDefStrTemplateDetails  (str_template_details_id,str_template_id,shop_id,size_id,quantity)  select str_template_details_id,str_template_id,shop_id,size_id,quantity  from " + text + "tblDefStrTemplateDetails  WHERE str_template_id IN (SELECT str_template_id FROM tblDefStrTemplate) set identity_insert tblDefStrTemplateDetails off ";
				string commandText251 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText251, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefSuppliers");
				text4 = " set identity_insert tblDefSuppliers ON insert into  tblDefSuppliers (supplier_id,field_name,field_code,phone1,phone2,mobile,fax,address,READONLY,sort_order,comments,Contact_Person,Supplier_NTN,supplier_City,EMail,gl_acc_supplier,end_date,ThirdPrtyIntg,  EnteredDate, EnteredBy, EditedDate, EditedBy,GST_Reg_No,Company_Name,Supp_Region,Buss_Reg_No,Lead_Time,Credit_limit,MOA,Terms,Remarks,Return_Policy,Is_Sub_Supp,Cmb_Po_To_Main,main_supp,Credit_Days,AdvanceTax_Acc_Supplier,Shop_ID,WithHoldingTax_Perc)  select supplier_id,field_name,field_code,phone1,phone2,mobile,fax,address,READONLY,sort_order,comments,Contact_Person,Supplier_NTN,supplier_City,EMail,gl_acc_supplier,end_date,ThirdPrtyIntg,  EnteredDate, EnteredBy, EditedDate, EditedBy, GST_Reg_No, Company_Name, Supp_Region, Buss_Reg_No, Lead_Time, Credit_limit, MOA, Terms, Remarks, Return_Policy,Is_Sub_Supp,Cmb_Po_To_Main,main_supp,Credit_Days,AdvanceTax_Acc_Supplier,Shop_ID,WithHoldingTax_Perc from " + text + "tblDefSuppliers  set identity_insert tblDefSuppliers OFF ";
				string commandText252 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText252, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefTemplate");
				text4 = " set identity_insert tblDefTemplate ON insert into tblDefTemplate   (template_id,  field_name,  field_code,  sort_order, line_item_id, EnteredDate, EnteredBy, EditedDate, EditedBy)   select template_id,  field_name,  field_code,  sort_order,  line_item_id, EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "tblDefTemplate   set identity_insert tblDefTemplate OFF";
				string commandText253 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText253, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefTouchGroupProduct");
				text4 = " set identity_insert tblDefTouchGroupProduct ON insert into  tblDefTouchGroupProduct (Touch_Product_ID,Touch_Group_ID,TouchProduct_Name,TouchProduct_Item_ID,Touch_Product_order,Touchproduct_image_name,Touch_SubGroup_ID)  select Touch_Product_ID,Touch_Group_ID,TouchProduct_Name,TouchProduct_Item_ID,Touch_Product_order,Touchproduct_image_name,Touch_SubGroup_ID from " + text + "tblDefTouchGroupProduct  set identity_insert tblDefTouchGroupProduct OFF ";
				string commandText254 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText254, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefTouchGroups");
				text4 = " set identity_insert tblDefTouchGroups ON insert into  tblDefTouchGroups (Touch_Group_ID,Touch_Group_Name,Touch_Group_Order,Touch_Group_Image_Name,Color,Product_Pic)  select Touch_Group_ID,Touch_Group_Name,Touch_Group_Order,Touch_Group_Image_Name,Color,Product_Pic from " + text + "tblDefTouchGroups  set identity_insert tblDefTouchGroups OFF ";
				string commandText255 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText255, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefWastages");
				text4 = " set identity_insert tblDefWastages on insert into  tblDefWastages (wastage_id,field_name,field_code,sort_order,comments,readonly)  select wastage_id,field_name,field_code,sort_order,comments,readonly from " + text + "tblDefWastages  set identity_insert tblDefWastages off ";
				string commandText256 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText256, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboBudgetPeriod");
				text4 = " set identity_insert cboBudgetPeriod ON insert into cboBudgetPeriod   (budget_period_id,  field_name,  field_code,  sort_order,  comments,  read_only)   select budget_period_id,  field_name,  field_code,  sort_order,  comments,  read_only from  " + text + "cboBudgetPeriod   set identity_insert cboBudgetPeriod OFF";
				string commandText257 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText257, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboDeliveryMedia");
				text4 = " set identity_insert cboDeliveryMedia ON insert into  cboDeliveryMedia (Delivery_Media_ID,field_name,field_code,sort_order,comments,readonly)  select Delivery_Media_ID,field_name,field_code,sort_order,comments,readonly from " + text + "cboDeliveryMedia  set identity_insert cboDeliveryMedia OFF ";
				string commandText258 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText258, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboDiscountChargedTo");
				text4 = " set identity_insert cboDiscountChargedTo ON insert into  cboDiscountChargedTo (discount_charged_to_id,field_name,field_code,sort_order,comments,readonly)  select discount_charged_to_id,field_name,field_code,sort_order,comments,readonly from " + text + "cboDiscountChargedTo  set identity_insert cboDiscountChargedTo OFF ";
				string commandText259 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText259, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboDiscountDuration");
				text4 = " set identity_insert cboDiscountDuration ON insert into  cboDiscountDuration (discount_duration_id,field_name,field_code,sort_order,comments,readonly)  select discount_duration_id,field_name,field_code,sort_order,comments,readonly from " + text + "cboDiscountDuration  set identity_insert cboDiscountDuration OFF ";
				string commandText260 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText260, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboDiscountTypes");
				text4 = " set identity_insert cboDiscountTypes ON insert into  cboDiscountTypes (discount_type_id,field_name,field_code,sort_order,comments,readonly)  select discount_type_id,field_name,field_code,sort_order,comments,readonly from " + text + "cboDiscountTypes  set identity_insert cboDiscountTypes OFF ";
				string commandText261 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText261, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboDispatchStatus");
				text4 = " set identity_insert cboDispatchStatus ON insert into  cboDispatchStatus (Dispatch_Status_id,field_name,field_code,sort_order,comments,readonly)  select Dispatch_Status_id,field_name,field_code,sort_order,comments,readonly from " + text + "cboDispatchStatus  set identity_insert cboDispatchStatus OFF ";
				string commandText262 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText262, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboGlVoucherType");
				text4 = " set identity_insert cboGlVoucherType ON insert into cboGlVoucherType (voucher_type_id, voucher_name, sort_order)  select voucher_type_id, voucher_name, sort_order  from " + text + "cboGlVoucherType  set identity_insert cboGlVoucherType OFF ";
				string commandText263 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText263, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboMembershipStatus");
				text4 = " set identity_insert cboMembershipStatus ON insert into  cboMembershipStatus (membership_status_id,field_name,field_code,sort_order,comments,read_only)  select membership_status_id,field_name,field_code,sort_order,comments,read_only from " + text + "cboMembershipStatus  set identity_insert cboMembershipStatus OFF ";
				string commandText264 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText264, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboProductAcquireType");
				text4 = " set identity_insert cboProductAcquireType ON  insert into cboProductAcquireType  (Product_Acquire_Type_ID,field_name,field_code,sort_order,comments,  readonly)   select Product_Acquire_Type_ID,field_name,field_code,sort_order,comments,  readonly  from " + text + "cboProductAcquireType set identity_insert cboProductAcquireType OFF";
				string commandText265 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText265, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboProductGender");
				text4 = " set identity_insert cboProductGender ON  insert into cboProductGender   (Product_Gender_ID, field_name,  field_code,  sort_order,  comments,  readonly,   EnteredDate,  EnteredBy,  EditedDate,  EditedBy)  select Product_Gender_ID,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate,  EnteredBy,  EditedDate,  EditedBy  from  " + text + "cboProductGender  set identity_insert cboProductGender OFF";
				string commandText266 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText266, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboProductLifeType");
				text4 = " set identity_insert cboProductLifeType ON  insert into cboProductLifeType   (Product_Life_Type_ID,  field_name,  field_code,  sort_order,  comments,  readonly,     EnteredDate, EnteredBy, EditedDate, EditedBy)  select Product_Life_Type_ID,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "cboProductLifeType  set identity_insert cboProductLifeType OFF";
				string commandText267 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText267, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboProductManufacturedBy");
				text4 = " set identity_insert cboProductManufacturedBy ON insert into  cboProductManufacturedBy (Product_Manufactured_By_Id,field_name,field_code,sort_order,comments,readonly)  select Product_Manufactured_By_Id,field_name,field_code,sort_order,comments,readonly from " + text + "cboProductManufacturedBy  set identity_insert cboProductManufacturedBy OFF ";
				string commandText268 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText268, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboProductPurchaseType");
				text4 = " set identity_insert cboProductPurchaseType ON  insert into cboProductPurchaseType(Product_Purchase_Type_ID,field_name,field_code,sort_order,comments,readonly)  select Product_Purchase_Type_ID,field_name,field_code,sort_order,comments,readonly  from " + text + "cboProductPurchaseType set identity_insert cboProductPurchaseType OFF ";
				string commandText269 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText269, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboReceiveStatus");
				text4 = " set identity_insert cboReceiveStatus ON  insert into cboReceiveStatus (Receive_Status_id,field_name,field_code,sort_order,comments,readonly)  select Receive_Status_id,field_name,field_code,sort_order,comments,readonly  from " + text + "cboReceiveStatus set identity_insert cboReceiveStatus OFF ";
				string commandText270 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText270, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboShopPriority");
				text4 = " set identity_insert cboShopPriority ON  insert into cboShopPriority (priority_id,field_name,field_code,sort_order,comments,readonly)  select priority_id,field_name,field_code,sort_order,comments,readonly  from " + text + "cboShopPriority set identity_insert cboShopPriority OFF ";
				string commandText271 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText271, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboShopType");
				text4 = " set identity_insert cboShopType ON  insert into cboShopType (shop_type_id,field_name,field_code,sort_order,comments,readonly)  select shop_type_id,field_name,field_code,sort_order,comments,readonly  from " + text + "cboShopType set identity_insert cboShopType OFF ";
				string commandText272 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText272, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboSTRMode");
				text4 = " set identity_insert cboSTRMode ON  insert into cboSTRMode (STRMode_id,Field_Name,Field_Code,sort_order,comments,readonly)  select STRMode_id,Field_Name,Field_Code,sort_order,comments,readonly  from " + text + "cboSTRMode  set identity_insert cboSTRMode OFF ";
				string commandText273 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText273, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboSTRStatus");
				text4 = " set identity_insert cboSTRStatus ON  insert into cboSTRStatus (STRStatus_id,Group_Type,field_name,field_code,sort_order,comments,readonly)  select STRStatus_id,Group_Type,field_name,field_code,sort_order,comments,readonly  from " + text + "cboSTRStatus  set identity_insert cboSTRStatus OFF ";
				string commandText274 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText274, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("cboTableCollection");
				text4 = " set identity_insert cboTableCollection ON insert into  cboTableCollection (ID,CboTableName,CboID,ENGL_US,Urdu_PK,Arabic_UAE,SortOrder,Comments,ReadOnly, EnteredDate, EnteredBy, EditedDate, EditedBy, swedish, other)  select ID,CboTableName,CboID,ENGL_US,Urdu_PK,Arabic_UAE,SortOrder,Comments,ReadOnly, EnteredDate, EnteredBy, EditedDate, EditedBy, swedish, other  from " + text + "cboTableCollection   set identity_insert cboTableCollection  OFF ";
				string commandText275 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText275, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblaccountshopbab");
				text4 = " set identity_insert tblaccountshopbab ON insert into  tblaccountshopbab (account_shop_BAB_id, shop_id, account_id, responsibility, budget, account_balance, budget_period, comments, accumulative_balance)  select account_shop_BAB_id, shop_id, account_id, responsibility, budget, account_balance, budget_period, comments, accumulative_balance from " + text + "tblaccountshopbab   where Shop_id = " + Conversions.ToString(shopid) + " set identity_insert tblaccountshopbab  OFF ";
				string commandText276 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText276, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblListOfReplicatedTables");
				text4 = " insert into  tblListOfReplicatedTables ([TableName],[Comments])  select [TableName],[Comments] from " + text + "tblListOfReplicatedTables  ";
				string commandText277 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText277, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblAccountTransactions");
				text4 = " insert into tblAccountTransactions (account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate)  select account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate  from " + text + "tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + " AND convert(datetime, convert (varchar ,left(transaction_date,11),102),102) >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' and credit_for = '' ";
				string commandText278 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText278, null, ref RecrodAffected);
				text4 = " select isnull(max(account_record_id),0)  from " + text + "tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + "  ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = " select isnull(max(account_record_id),0)  from tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + "  ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num > num2)
				{
					text4 = " insert into tblAccountTransactions (account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate)  select account_record_id,shop_id,account_id,transaction_date,amount,comments,sale_id,cc_commission,credit_for,member_id,erf_id,transaction_entity,Entity_id,transaction_time,pos_code,customer_order_id,isCreditSales,Exchange_Rate  from " + text + "tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + " and account_record_id = " + Conversions.ToString(num) + " ";
					string commandText279 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText279, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDispatchManagment");
				text4 = " set identity_insert tblDispatchManagment ON insert into  tblDispatchManagment (Dispatch_id,Batch_id,Gate_pass_no,Quantity,Date,Trans_Type_id,Remarks,Creation_date,Modification_date)  select Dispatch_id,Batch_id,Gate_pass_no,Quantity,Date,Trans_Type_id,Remarks,Creation_date,Modification_date  from " + text + "tblDispatchManagment   set identity_insert tblDispatchManagment  OFF ";
				string commandText280 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText280, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefGroupPolicy");
				text4 = " set identity_insert tblDefGroupPolicy ON insert into  tblDefGroupPolicy (Group_policyID,member_type_id,Policy_Name,SwitchTo,Switch_after_points,Cash_Discount,Points,One_point_equal,Min_pointOf_Redemption,Nearto_Expire,Creation_date,Modification_date)  select Group_policyID,member_type_id,Policy_Name,SwitchTo,Switch_after_points,Cash_Discount,Points,One_point_equal,Min_pointOf_Redemption,Nearto_Expire,Creation_date,Modification_date  from " + text + "tblDefGroupPolicy   set identity_insert tblDefGroupPolicy  OFF ";
				string commandText281 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText281, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tbldefGroupPolicyDetail");
				text4 = " set identity_insert tbldefGroupPolicyDetail ON insert into  tbldefGroupPolicyDetail ([PK_ID],[Group_policyID],[Cash_Discount],[Points],[Line_Item_ID],[Cash_Dis_During_Sales],[Points_Dis_During_Sales] )  select [PK_ID],[Group_policyID],[Cash_Discount],[Points],[Line_Item_ID],[Cash_Dis_During_Sales],[Points_Dis_During_Sales]  from " + text + "tbldefGroupPolicyDetail   set identity_insert tbldefGroupPolicyDetail  OFF ";
				string commandText282 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText282, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefBirthdayPolicy");
				text4 = " set identity_insert tblDefBirthdayPolicy ON insert into  tblDefBirthdayPolicy (Group_policyID, member_type_id, Points, Double_Points, Creation_date, Modification_date)  Select Group_policyID, member_type_id, Points, Double_Points, Creation_date, Modification_date  from " + text + "tblDefBirthdayPolicy   set identity_insert tblDefBirthdayPolicy  OFF ";
				string commandText283 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText283, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblCardDispatchCategory");
				text4 = " set identity_insert tblCardDispatchCategory ON insert into  tblCardDispatchCategory (id,Name,Remarks,Creation_Date,Modification_Date)  select id,Name,Remarks,Creation_Date,Modification_Date  from " + text + "tblCardDispatchCategory   set identity_insert tblCardDispatchCategory  OFF ";
				string commandText284 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText284, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblcampaignmembers");
				text4 = " set identity_insert tblcampaignmembers ON insert into  tblcampaignmembers (Campaign_member_id,member_type_id,member_id,Date,shop_id,Creation_date,Modification_date)  select Campaign_member_id,member_type_id,member_id,Date,shop_id,Creation_date,Modification_date  from " + text + "tblcampaignmembers   set identity_insert tblcampaignmembers  OFF ";
				string commandText285 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText285, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tbldefmembercardrenewal");
				text4 = " set identity_insert tbldefmembercardrenewal ON insert into  tbldefmembercardrenewal (membercard_renewal_id,member_id,shop_id,Prev_card_status_id,PrevCard_id,Renewal_Date,Remarks,Creation_date,Modification_date)  select membercard_renewal_id,member_id,shop_id,Prev_card_status_id,PrevCard_id,Renewal_Date,Remarks,Creation_date,Modification_date  from " + text + "tbldefmembercardrenewal   set identity_insert tbldefmembercardrenewal  OFF ";
				string commandText286 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText286, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblCardDispatchDtl");
				text4 = " set identity_insert tblCardDispatchDtl ON insert into  tblCardDispatchDtl (card_dispatchdtl_id,Batch_id,CN_no,shop_id,Received_by,weight,Creation_date,Modification_date)  select card_dispatchdtl_id,Batch_id,CN_no,shop_id,Received_by,weight,Creation_date,Modification_date  from " + text + "tblCardDispatchDtl   set identity_insert tblCardDispatchDtl  OFF ";
				string commandText287 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText287, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblmemberpointsearnings");
				text4 = " insert into  tblmemberpointsearnings (Earnings_id,sale_id,shop_id,earned_points,earned_points_value,earning_DateTime,Creation_date,Modification_date,member_Id,Member_Shop_Id,remarks,Points_Type,Promo_Event_Id)  select Earnings_id,sale_id,shop_id,earned_points,earned_points_value,earning_DateTime,Creation_date,Modification_date,member_Id,Member_Shop_Id,remarks,Points_Type,Promo_Event_Id  from " + text + "tblmemberpointsearnings   Where shop_id=" + Conversions.ToString(shopid) + "AND convert(datetime, convert (varchar ,left(earning_DateTime,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText288 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText288, null, ref RecrodAffected);
				text4 = "select isnull(max(Earnings_id),0) from " + text + " tblmemberpointsearnings ";
				int num3 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = "select isnull(max(Earnings_id),0) from " + text + " tblmemberpointsearnings ";
				int num4 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num3 > num4)
				{
					text4 = " insert into  tblmemberpointsearnings (Earnings_id,sale_id,shop_id,earned_points,earned_points_value,earning_DateTime,Creation_date,Modification_date,member_Id,Member_Shop_Id,remarks,Points_Type,Promo_Event_Id)  select Earnings_id,sale_id,shop_id,earned_points,earned_points_value,earning_DateTime,Creation_date,Modification_date,member_Id,Member_Shop_Id,remarks,Points_Type,Promo_Event_Id  from " + text + "tblmemberpointsearnings   Where shop_id=" + Conversions.ToString(shopid) + "AND Earnings_id= " + Conversions.ToString(num3) + " ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblmemberpointsredeemed");
				text4 = " insert into  tblmemberpointsredeemed (Redeemed_id,member_id,sale_id,shop_id,Redeemed_points,Redeemed_points_value,Redeemed_DateTime,Creation_date,Modification_date,Member_Shop_Id,OrderId,Points_Type)  select Redeemed_id,member_id,sale_id,shop_id,Redeemed_points,Redeemed_points_value,Redeemed_DateTime,Creation_date,Modification_date,Member_Shop_Id,OrderId,Points_Type  from " + text + "tblmemberpointsredeemed   Where shop_id=" + Conversions.ToString(shopid) + "AND convert(datetime, convert (varchar ,left(Redeemed_DateTime,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				string commandText289 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText289, null, ref RecrodAffected);
				text4 = "select isnull(max(Redeemed_id),0) from tblmemberpointsredeemed";
				int num5 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				text4 = "select isnull(max(Redeemed_id),0) from " + text + "tblmemberpointsredeemed ";
				int num6 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null));
				if (num6 > num5)
				{
					text4 = " insert into  tblmemberpointsredeemed (Redeemed_id,member_id,sale_id,shop_id,Redeemed_points,Redeemed_points_value,Redeemed_DateTime,Creation_date,Modification_date,Member_Shop_Id,OrderId,Points_type)  select Redeemed_id,member_id,sale_id,shop_id,Redeemed_points,Redeemed_points_value,Redeemed_DateTime,Creation_date,Modification_date,Member_Shop_Id,OrderId,Points_type  from " + text + "tblmemberpointsredeemed   Where shop_id=" + Conversions.ToString(shopid) + "AND Redeemed_id= " + Conversions.ToString(num6) + " ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblmembercomplaint");
				text4 = " set identity_insert tblmembercomplaint ON insert into  tblmembercomplaint (Complaint_Id,Complaint_Number,Complaint_Date,Customer_Id,Shop_Id,Complaint_Status_Id,Creation_Date,Created_By,Update_Date,Updated_By)  select Complaint_Id,Complaint_Number,Complaint_Date,Customer_Id,Shop_Id,Complaint_Status_Id,Creation_Date,Created_By,Update_Date,Updated_By  from " + text + "tblmembercomplaint   set identity_insert tblmembercomplaint  OFF ";
				string commandText290 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText290, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefCurrency");
				text4 = " set identity_insert tblDefCurrency ON insert into  tblDefCurrency (Currency_id,Currency,Currency_Name,Iso_Currency_Code,Currency_Symbol,Culture_Identifier,Base_Currency,Secondary_Currency)  select Currency_id,Currency,Currency_Name,Iso_Currency_Code,Currency_Symbol,Culture_Identifier,Base_Currency,Secondary_Currency  from " + text + "tblDefCurrency   set identity_insert tblDefCurrency  OFF ";
				string commandText291 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText291, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblCurrencyRates");
				text4 = " set identity_insert tblCurrencyRates ON insert into  tblCurrencyRates (Currency_Rate_Id,Currency_Id,Base_to_Currency,Exchange_Rate,Start_Date,End_date,last_updated )  select Currency_Rate_Id,Currency_Id,Base_to_Currency,Exchange_Rate,Start_Date,End_date,last_updated  from " + text + "tblCurrencyRates   set identity_insert tblCurrencyRates  OFF ";
				string commandText292 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText292, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblmembercomplaintdtl");
				text4 = " set identity_insert tblmembercomplaintdtl ON insert into  tblmembercomplaintdtl (Id,Complaint_Id,Card_Status_Id,Resolved_Date,Customer_Comments,Remarks,Creation_Date,Created_By,Updation_Date,Updated_By)  select Id,Complaint_Id,Card_Status_Id,Resolved_Date,Customer_Comments,Remarks,Creation_Date,Created_By,Updation_Date,Updated_By  from " + text + "tblmembercomplaintdtl   set identity_insert tblmembercomplaintdtl  OFF ";
				string commandText293 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText293, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShopArea");
				text4 = " set identity_insert tblDefShopArea ON insert into tblDefShopArea  (shop_area_id,  shop_id,  line_item_id,  area,  max_quantity,  max_value,  for_complete_shop, EnteredDate, EnteredBy, EditedDate, EditedBy) select  shop_area_id,  shop_id,  line_item_id,  area,  max_quantity,  max_value,  for_complete_shop, EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + "tblDefShopArea  set identity_insert tblDefShopArea OFF";
				string commandText294 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText294, null, ref RecrodAffected);
				if (flag)
				{
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblMemberCardStatus");
					text4 = " set identity_insert tblMemberCardStatus ON insert into  tblMemberCardStatus (Id,Code,Description,Remarks,Creation_Date,Created_By,Modification_Date,Modified_By)  select Id,Code,Description,Remarks,Creation_Date,Created_By,Modification_Date,Modified_By  from " + text + "tblMemberCardStatus   set identity_insert tblMemberCardStatus  OFF ";
					string commandText295 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText295, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblDefDiscountCustomerType");
					text4 = " set identity_insert tblDefDiscountCustomerType ON insert into  tblDefDiscountCustomerType (Id,Discount_Id,Customer_Type_Id,Remarks)  select Id,Discount_Id,Customer_Type_Id,Remarks  from " + text + "tblDefDiscountCustomerType   set identity_insert tblDefDiscountCustomerType  OFF ";
					string commandText296 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText296, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblMemberComplaintStatus");
					text4 = " set identity_insert tblMemberComplaintStatus ON insert into  tblMemberComplaintStatus (Id,Code,Description,Remarks,Creation_Date,Created_By,Modification_Date,Modified_By,Is_Resolved)  select Id,Code,Description,Remarks,Creation_Date,Created_By,Modification_Date,Modified_By,Is_Resolved  from " + text + "tblMemberComplaintStatus   set identity_insert tblMemberComplaintStatus  OFF ";
					string commandText297 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText297, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblMemberTransType");
					text4 = " set identity_insert tblMemberTransType ON insert into  tblMemberTransType (Id,Code,Description,IsDispatchOut,Remarks,Creation_Date,Created_By,Modification_Date,Modified_By)  select Id,Code,Description,IsDispatchOut,Remarks,Creation_Date,Created_By,Modification_Date,Modified_By  from " + text + "tblMemberTransType   set identity_insert tblMemberTransType  OFF ";
					string commandText298 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText298, null, ref RecrodAffected);
					Application.DoEvents();
					Bar.Value++;
					Application.DoEvents();
					SetStatusMessage("tblloyaltyclubconfiguration");
					text4 = " set identity_insert tblloyatyclubconfiguration ON insert into  tblloyatyclubconfiguration (lc_config_id,lc_config_no,lc_config_name,lc_config_value,lc_CardType_ID)  select lc_config_id,lc_config_no,lc_config_name,lc_config_value,lc_CardType_ID  from " + text + " tblloyatyclubconfiguration   set identity_insert tblloyatyclubconfiguration  OFF ";
					string commandText299 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText299, null, ref RecrodAffected);
				}
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSMSConfiguration");
				text4 = " set identity_insert tblSMSConfiguration ON insert into tblSMSConfiguration  ([SMSConfig_id] ,  [SMS_Code] ,  [Screen_Name] ,  [Mode] ,  [SMS_recipient] ,  [Send_SMS] ,  [IsBranded] ,  [SMS] ,  [PhoneNumber]   ) select  SMSConfig_id,  SMS_Code,  Screen_Name,  Mode,  SMS_recipient,  Send_SMS,  IsBranded , SMS , PhoneNumber   from  " + text + "tblSMSConfiguration  set identity_insert tblSMSConfiguration OFF";
				string commandText300 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText300, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefShopDepartment");
				text4 = " set identity_insert tblDefShopDepartment ON insert into tblDefShopDepartment  ([Dept_Id] ,  [Shop_id] ,  [dept_Code] ,  [dept_Name] ,  [Description] ,  [IsReadOnly] ,  [EnteredDate], [EnteredBy], [EditedDate], [EditedBy] )  Select  [Dept_Id] ,  [Shop_id] ,  [dept_Code] ,  [dept_Name] ,  [Description] ,  [IsReadOnly] ,  [EnteredDate], [EnteredBy], [EditedDate], [EditedBy]   from  " + text + "tblDefShopDepartment where shop_id = " + Conversions.ToString(shopid) + "  set identity_insert tblDefShopDepartment OFF";
				string commandText301 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText301, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSTRrequest");
				text4 = (" insert into tblSTRrequest  ([STR_ID] ,  [Str_shop_ID] ,  [IsDispatch],  [IsReceive] ,  [src_Shop_ID] ,  [Des_Shop_ID] , [Shop_STR_Status] , [HO_STR_Status] , [STR_Date],[STR_NO],[STR_req_comments])  Select  [STR_ID] ,  [Str_shop_ID] ,  [IsDispatch],  [IsReceive] ,  [src_Shop_ID] ,  [Des_Shop_ID] , [Shop_STR_Status] , [HO_STR_Status] , [STR_Date],  [STR_NO],[STR_req_comments]   from  " + text + " tblSTRrequest where Str_shop_ID=" + Conversions.ToString(shopid)) ?? "";
				string commandText302 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText302, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSTRrequestDetail");
				text4 = string.Concat(" set identity_insert tblSTRrequestDetail ON insert into tblSTRrequestDetail  ([Str_Detailt_ID] ,  [Str_ID] ,  [Str_Shop_ID] ,  [Product_item_ID] ,  [Qty])   Select  [Str_Detailt_ID] ,  [Str_ID] ,  [Str_Shop_ID] ,  [Product_item_ID] ,  [Qty]    from  " + text + " tblSTRrequestDetail where Str_shop_ID=" + Conversions.ToString(shopid), " set identity_insert tblSTRrequestDetail OFF");
				string commandText303 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText303, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblcreditcardinfo");
				text4 = " set identity_insert tblcreditcardinfo ON insert into tblcreditcardinfo  ([pk_CCID] ,  [Sale_id] ,  [shop_id] ,  [Msg_Type_identfr] ,  [Trans_Seq_No] ,  [Card_No] ,  [Card_exp_date] ,  [Card_Holder_name] ,  [Amount] ,  [Respnc_code] ,  [Terminal_ID] ,  [Merchant_ID] ,  [Approval_code] ,  [Trans_Ref_no] ,  [Trans_Invc_No] ,  [Trans_Batch_No] ,  [Additional_Data_Field],ManualCharged,TestTransaction,credit_card_id,trans_Date,integrated_machine_id,Auth_no,Response,Credit_Card_Type,Credit_Card_Type_id)   Select  [pk_CCID] ,  [Sale_id] ,  [shop_id] ,  [Msg_Type_identfr] ,  [Trans_Seq_No],   [Card_No],   [Card_exp_date],   [Card_Holder_name],   [Amount],   [Respnc_code],   [Terminal_ID],   [Merchant_ID],   [Approval_code],   [Trans_Ref_no],   [Trans_Invc_No],   [Trans_Batch_No],   [Additional_Data_Field],ManualCharged,TestTransaction,credit_card_id,trans_Date,integrated_machine_id,Auth_no,Response,Credit_Card_Type,Credit_Card_Type_id     from  " + text + " tblcreditcardinfo where shop_id=" + Conversions.ToString(shopid) + " and sale_id in (select sale_id from tblSales)  set identity_insert tblcreditcardinfo OFF";
				string commandText304 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText304, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblconfigcreditcardmachine");
				text4 = "  insert into tblconfigCreditCardMachine   (id,DeviceName,BaudRate )   select id,DeviceName,BaudRate  from  " + text + " tblconfigCreditCardMachine  ";
				string commandText305 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText305, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblShopServerInfo");
				text4 = " set identity_insert tblShopServerInfo ON  insert into tblShopServerInfo   (SS_InfoID,SS_DataSource,SS_InitialCataLog,Last_Sync_Time )   select SS_InfoID,SS_DataSource,SS_InitialCataLog,Last_Sync_Time  from  " + text + " tblShopServerInfo   set identity_insert tblShopServerInfo OFF";
				string commandText306 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText306, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblofflineposinfo");
				text4 = "   insert into tblofflinePOSinfo   (PosCode,ConnectionInfo,DefaultConnectionMode )   select PosCode,ConnectionInfo,DefaultConnectionMode   from  " + text + " tblofflinePOSinfo   ";
				string commandText307 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText307, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblWebstoreSale");
				text4 = " set identity_insert tblWebstoreSale ON  INSERT INTO tblWebstoreSale  (pkid,OrderId,SaleId,ShopId,OrderDate,FirstName,LastName,CustomerEmail,Address,City,Country,State,Telephone,Status,ItemName,Qty,ItemAmount,DiscountAmount,ItemTotal,ShippingCost,ItemSize,   ProductCode,candela_client_id,Product_item_Id,CustomerNo,RedeemedPoints,RedeemedPointsValue,IsProvisionalPoints,ProvisionalPoints,ProvisionalPointsValue,weborderid,Comments)  select pkid,OrderId,SaleId,ShopId,OrderDate,FirstName,LastName,CustomerEmail,Address,City,Country,State,Telephone,Status,ItemName,Qty,ItemAmount,DiscountAmount,ItemTotal,ShippingCost,ItemSize,  ProductCode,candela_client_id,Product_item_Id,CustomerNo,RedeemedPoints,RedeemedPointsValue,IsProvisionalPoints,ProvisionalPoints,ProvisionalPointsValue,weborderid,Comments  from " + text + "tblWebstoreSale  Where shopid=" + Conversions.ToString(shopid) + "  set identity_insert tblWebstoreSale OFF ";
				string commandText308 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText308, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblAllowShopstoSearchProducts");
				text4 = " set identity_insert tblAllowShopstoSearchProducts ON insert into tblAllowShopstoSearchProducts  ([AlowedShopID] ,  [Shop_id] ,  [AllowedShopIds] ,  [IsReadOnly])   Select  [AlowedShopID] ,  [Shop_id] ,  [AllowedShopIds] ,  [IsReadOnly]  from  " + text + "tblAllowShopstoSearchProducts where shop_id = " + Conversions.ToString(shopid) + "  set identity_insert tblAllowShopstoSearchProducts OFF";
				string commandText309 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText309, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblLogisticPartner");
				text4 = " set identity_insert tblLogisticPartner ON  insert into tblLogisticPartner  (LogisticPartnerID,[CompanyName],[Code],[ContactPerson],[Phone],[Mobile],[Email],[Address],[EndDate],[EnteredDateTime],[EnteredBy],[EditedDateTime],[EditedBy])  select LogisticPartnerID,[CompanyName],[Code],[ContactPerson],[Phone],[Mobile],[Email],[Address],[EndDate],[EnteredDateTime],[EnteredBy],[EditedDateTime],[EditedBy]  from " + text + "tblLogisticPartner  set identity_insert tblLogisticPartner OFF ";
				string commandText310 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText310, null, ref RecrodAffected);
				text4 = "EXEC sp_MSForEachTable 'ALTER TABLE ? CHECK CONSTRAINT all'";
				string commandText311 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText311, null, ref RecrodAffected);
				try
				{
					text4 = "delete from tblStrItemAdjustment where str_item_adj_id in  (select str_item_adj_id from tblStrItemAdjustment where str_item_adj_id not in  (select ad.str_item_adj_id from tblStrItemAdjustment ad inner join tblStrItems s on ad.str_id = s.str_id and ad.str_item_id = s.str_item_id ))";
					string commandText312 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText312, null, ref RecrodAffected);
					text4 = "if not exists (select * from sys.foreign_keys  where name = 'FK_tblStrItemAdjustment_tblStrItems' and parent_object_Id = object_ID ('tblStrItemAdjustment')) begin  ALTER TABLE dbo.tblStrItemAdjustment ADD CONSTRAINT FK_tblStrItemAdjustment_tblStrItems FOREIGN KEY  (   str_item_id  ,str_Id  ) REFERENCES dbo.tblStrItems (            str_item_id ,str_id  ) ON UPDATE NO ACTION ON DELETE NO ACTION end";
					string commandText313 = text4;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText313, null, ref RecrodAffected);
				}
				catch (Exception ex17)
				{
					ProjectData.SetProjectError(ex17);
					Exception ex18 = ex17;
					ProjectData.ClearProjectError();
				}
				text4 = "delete from tblStrItems where str_id not in (select str_ID from tblstrs)";
				string commandText314 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText314, null, ref RecrodAffected);
				text4 = "ALTER TABLE dbo.tblStrItems ADD CONSTRAINT FK_tblStrItems_tblStrs FOREIGN KEY   (          str_Id   ) REFERENCES dbo.tblStrs  (          str_id  ) ON UPDATE NO ACTION  ON DELETE NO ACTION";
				string commandText315 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText315, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefTourCompanies");
				text4 = " set identity_insert tblDefTourCompanies ON insert into tblDefTourCompanies  (id, [ParentCompanyID] ,  [Code] ,  [Name] ,  [BranchCode], [ContactPerson] , [ContactNumber] , [Email], [Commissionid], [Address] , [BusinessRegistrationNumber],  [IsHotel] ,[EnteredDate],[EnteredBy],[EditedDate],[EditedBy])   Select id,  [ParentCompanyID] ,  [Code] ,  [Name] ,  [BranchCode], [ContactPerson] , [ContactNumber] , [Email], [Commissionid], [Address] , [BusinessRegistrationNumber],  [IsHotel] ,[EnteredDate],[EnteredBy],[EditedDate],[EditedBy]   from  " + text + "tblDefTourCompanies  set identity_insert tblDefTourCompanies OFF";
				string commandText316 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText316, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				text4 = " set identity_insert tblDefTourLeaders ON insert into tblDefTourLeaders  ([ID] ,  [CompanyID] ,  [Code] ,  [Name], [ContactNumber] , [Commissionid] , [FreelanceCommissionid], [Address], [License] , [IdNumber],  [IsFreelance] ,[EnteredDate],[EnteredBy],[EditedDate],[EditedBy])   Select  [ID] ,  [CompanyID] ,  [Code] ,  [Name], [ContactNumber] , [Commissionid] , [FreelanceCommissionid], [Address], [License] , [IdNumber],  [IsFreelance] ,[EnteredDate],[EnteredBy],[EditedDate],[EditedBy]   from  " + text + "tblDefTourLeaders  set identity_insert tblDefTourLeaders OFF";
				string commandText317 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText317, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				text4 = " set identity_insert tblDefTourGuides ON insert into tblDefTourGuides  ([ID] ,  [CompanyID] ,  [Code] ,  [Name], [ContactNumber] , [Commissionid] , [FreelanceCommissionid], [Address], [License] , [IdNumber],  [IsFreelance] ,[EnteredDate],[EnteredBy],[EditedDate],[EditedBy])   Select  [ID] ,  [CompanyID] ,  [Code] ,  [Name], [ContactNumber] , [Commissionid] , [FreelanceCommissionid], [Address], [License] , [IdNumber],  [IsFreelance] ,[EnteredDate],[EnteredBy],[EditedDate],[EditedBy]   from  " + text + "tblDefTourGuides  set identity_insert tblDefTourGuides OFF";
				string commandText318 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText318, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				text4 = " set identity_insert tblDefTourBusDrivers ON insert into tblDefTourBusDrivers  ([ID] ,  [CompanyID] ,  [Code] ,  [Name], [ContactNumber] , [Commissionid] , [FreelanceCommissionid], [Address], [License] , [IdNumber],  [IsFreelance] ,[EnteredDate],[EnteredBy],[EditedDate],[EditedBy])   Select  [ID] ,  [CompanyID] ,  [Code] ,  [Name], [ContactNumber] , [Commissionid] , [FreelanceCommissionid], [Address], [License] , [IdNumber],  [IsFreelance] ,[EnteredDate],[EnteredBy],[EditedDate],[EditedBy]   from  " + text + "tblDefTourBusDrivers  set identity_insert tblDefTourBusDrivers OFF";
				string commandText319 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText319, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				text4 = " set identity_insert tbldefRegisterTransports ON insert into tbldefRegisterTransports  ([ID] ,  [Mode] ,  [VehicleNumber] ,  [IDNumber], [Name] , [Commissionid] ,  [EnteredDate],[EnteredBy],[EditedDate],[EditedBy])   Select  [ID] ,  [Mode] ,  [VehicleNumber] ,  [IDNumber], [Name] , [Commissionid] ,  [EnteredDate],[EnteredBy],[EditedDate],[EditedBy]   from  " + text + "tbldefRegisterTransports  set identity_insert tbldefRegisterTransports OFF";
				string commandText320 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText320, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefTourCommissions");
				text4 = " set identity_insert tblDefTourCommissions ON insert into tblDefTourCommissions  (id,  [Code] ,  [Name] ,  commission , entereddate, enteredby, editeddate, editedby)  Select  id,   [Code] ,  [Name] ,  commission , entereddate, enteredby, editeddate, editedby  from  " + text + "tblDefTourCommissions  set identity_insert tblDefTourCommissions OFF";
				string commandText321 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText321, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblTourMaster");
				text4 = (" insert into tblTourMaster  ( ID, ShopID, TourCode, StartDate, EndDate, CompanyID, CompanyCommission, LeaderID, LeaderCommission, IsFreeLanceLeader, GuideID, GuideCommission, IsFreeLanceGuide, DriverID, DriverCommission,  IsFreeLanceDriver, TransportMode, VehicleNumber, VehicleDriverName, TransportCommission, EnteredUserID, EnteredDate, EditedUserID, EditedDate, Status, CommissionCalculationDate, CompanyCommissionAmount,  LeaderCommissionAmount, LeaderCommissionClaimed, LeaderCommisionClaimDate, GuideCommissionAmount, GuideCommissionClaimed, GuideCommissionClaimDate, DriverCommissionAmount, DriverCommissionClaimed,  DriverCommissionClaimDate, VehicleCommissionAmount, VehicleCommissionClaimed, VehicleCommissionClaimDate, TotalNetSalesInTour, TotalTAXInTour, DriverCommissionCalimby, TransportCommissionCalimby,  LeaderCommissionCalimby, GuideCommissionCalimby, CompanyCommissionClaimed, CompanyCommissionClaimDate, CompanyCommissionCalimby,CompanyCommisionID,LeaderCommissionID,GuideCommissionID,DriverCommissionID,VehicleCommissionID  )  Select  ID, ShopID, TourCode, StartDate, EndDate, CompanyID, CompanyCommission, LeaderID, LeaderCommission, IsFreeLanceLeader, GuideID, GuideCommission, IsFreeLanceGuide, DriverID, DriverCommission,  IsFreeLanceDriver, TransportMode, VehicleNumber, VehicleDriverName, TransportCommission, EnteredUserID, EnteredDate, EditedUserID, EditedDate, Status, CommissionCalculationDate, CompanyCommissionAmount,  LeaderCommissionAmount, LeaderCommissionClaimed, LeaderCommisionClaimDate, GuideCommissionAmount, GuideCommissionClaimed, GuideCommissionClaimDate, DriverCommissionAmount, DriverCommissionClaimed,  DriverCommissionClaimDate, VehicleCommissionAmount, VehicleCommissionClaimed, VehicleCommissionClaimDate, TotalNetSalesInTour, TotalTAXInTour, DriverCommissionCalimby, TransportCommissionCalimby,  LeaderCommissionCalimby, GuideCommissionCalimby, CompanyCommissionClaimed, CompanyCommissionClaimDate, CompanyCommissionCalimby,CompanyCommisionID,LeaderCommissionID,GuideCommissionID,DriverCommissionID,VehicleCommissionID   from  " + text + " tblTourMaster where shopID=" + Conversions.ToString(shopid)) ?? "";
				string commandText322 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText322, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblTourDetail");
				text4 = (" insert into tblTourDetail  (  ID, TourID, ShopID, VisitorType, Nation, City, Ethnic, Province, Barcode, AgeGroupID  )  Select   ID, TourID, ShopID, VisitorType, Nation, City, Ethnic, Province, Barcode, AgeGroupID   from  " + text + " tblTourDetail where shopID=" + Conversions.ToString(shopid)) ?? "";
				string commandText323 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText323, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("TblDefAdjustmentReason");
				text4 = "set identity_insert TblDefAdjustmentReason ON insert into TblDefAdjustmentReason  ([ReasonID],[ReasonDescription],[EnteredDate],[EnteredBy],[EditedDate],[EditedBy],[sort_order]  )  Select  [ReasonID],[ReasonDescription],[EnteredDate],[EnteredBy],[EditedDate],[EditedBy],[sort_order]   from  " + text + " TblDefAdjustmentReason  set identity_insert TblDefAdjustmentReason OFF";
				string commandText324 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText324, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefRacks");
				text4 = " truncate table tblDefRacks; set identity_insert tblDefRacks on; insert into tblDefRacks   (Rack_id,  Shop_ID,  Rack_name,  EnteredDate, EnteredBy, EditedDate, EditedBy)  select Rack_id,    Shop_ID,  Rack_name,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + " tblDefRacks where Shop_ID = " + Conversions.ToString(shopid) + "  set identity_insert tblDefRacks OFF";
				string commandText325 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText325, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalesDeletedLog");
				text4 = " truncate table tblSalesDeletedLog; set identity_insert tblSalesDeletedLog on; insert into tblSalesDeletedLog   (PKID,  SalesDate,  Shop_ID,  UserID,  POSCode, ProductItemId, Quantity, Price, Cost, Discount, Total,TransactionTimeStamp)  select PKID,    SalesDate,  Shop_ID,  UserID,  POSCode, ProductItemId, Quantity, Price, Cost, Discount, Total,TransactionTimeStamp  from  " + text + " tblSalesDeletedLog where Shop_ID = " + Conversions.ToString(shopid) + "  set identity_insert tblSalesDeletedLog OFF";
				string commandText326 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText326, null, ref RecrodAffected);
				text4 = "EXEC sp_MSForEachTable 'ALTER TABLE ? CHECK CONSTRAINT all'";
				string commandText327 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText327, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblRackAllocation");
				text4 = ("   insert into tblRackAllocation  ([Rack_id], [ShopID], [ProductItemID],  [EnteredDate] , [EnteredBy] , [EditedDate] , [EditedBy] )  SELECT    [Rack_id], [ShopID], [ProductItemID],  [EnteredDate], [EnteredBy] , [EditedDate] , [EditedBy]  from  " + text + "tblRackAllocation where ShopID=" + Conversions.ToString(shopid)) ?? "";
				string commandText328 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText328, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefCustomerFeedback");
				text4 = " truncate table tblDefCustomerFeedback; set identity_insert tblDefCustomerFeedback on; insert into tblDefCustomerFeedback   (Feedback_id,  Shop_ID,  Feedback_value,  EnteredDate)  select Feedback_id,    Shop_ID,  Feedback_value,  EnteredDate  from  " + text + " tblDefCustomerFeedback where Shop_ID = " + Conversions.ToString(shopid) + "  set identity_insert tblDefCustomerFeedback OFF";
				string commandText329 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText329, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefOrderType");
				text4 = " truncate table tblDefOrderType; set identity_insert tblDefOrderType on; insert into tblDefOrderType   (Order_Type_id,  Order_Type_code,  sort_order,  Description,  readonly,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select Order_Type_id,  Order_Type_code,  sort_order,  Description,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + " tblDefOrderType ;  set identity_insert tblDefOrderType off;";
				string commandText330 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText330, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefBuyingpurpose");
				text4 = " truncate table tblDefBuyingpurpose; set identity_insert tblDefBuyingpurpose on; insert into tblDefBuyingpurpose   (Buying_purpose_id,  Buying_purpose_code,  sort_order,  Description,  readonly,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select Buying_purpose_id,  Buying_purpose_code,  sort_order,  Description,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + " tblDefBuyingpurpose ;  set identity_insert tblDefBuyingpurpose off;";
				string commandText331 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText331, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalespersonPayments");
				text4 = ("   insert into tblSalespersonPayments  ([pk_id], [shop_id], [salesperson_id],  receipt_no, transaction_date, amount, bank_name, cheque_no, payment_type_id, transaction_type, comments, CreditCard_ID, Exchange_Rate, SyncDate, Cash_Amount )  SELECT    [pk_id], [shop_id], [salesperson_id],  receipt_no, transaction_date, amount, bank_name, cheque_no, payment_type_id, transaction_type, comments, CreditCard_ID, Exchange_Rate, SyncDate, Cash_Amount  from  " + text + "tblSalespersonPayments where shop_id=" + Conversions.ToString(shopid)) ?? "";
				string commandText332 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText332, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalesRestaurant");
				text4 = ("   insert into tblSalesRestaurant  ([sale_id], [shop_id],[Pk_id], [Kitchen_date],  Provisional_date, Final_date, Mode, IsOrderServe, DeliveryManId, KOT_Number, NoOfPersons, Prepared_Date  )  SELECT    [sale_id], [shop_id],[Pk_id], [Kitchen_date],  Provisional_date, Final_date, Mode, IsOrderServe, DeliveryManId, KOT_Number, NoOfPersons, Prepared_date  from  " + text + "tblSalesRestaurant where shop_id=" + Conversions.ToString(shopid)) ?? "";
				string commandText333 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText333, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalesRestaurantDetail");
				text4 = ("   INSERT INTO tblSalesRestaurantDetail  ([sale_id],[shop_id],[Pk_id], [Mode],  [Time], [Status] )  SELECT    [sale_id],[shop_id],[Pk_id], [Mode],  [Time], [Status] FROM  " + text + "tblSalesRestaurantDetail WHERE shop_id=" + Conversions.ToString(shopid)) ?? "";
				string commandText334 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText334, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalespersonCommissionSlab");
				text4 = " insert into tblSalespersonCommissionSlab   (Slab_id,  Slab_code,  Start_Range,  End_Range,  Commission_Percentage,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select Slab_id,  Slab_code,  Start_Range,  End_Range,  Commission_Percentage,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + " tblSalespersonCommissionSlab ; ";
				string commandText335 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText335, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalespersonCommissionSlabDetail");
				text4 = " insert into tblSalespersonCommissionSlabDetail   (pk_id,  Slab_id,  Salesperson_id,  EnteredDate, EnteredBy, EditedDate, EditedBy)  select pk_id,  Salesperson_id,  Slab_id,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + text + " tblSalespersonCommissionSlabDetail ; ";
				string commandText336 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText336, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblMultiRowData");
				text4 = " insert into tblMultiRowData   (LicenseID,  APIName,  APIDescription,  LicenseValue,   LicenseDate, ApiGroup)  select LicenseID,  APIName,  APIDescription,  LicenseValue,  LicenseDate,  ApiGroup  from  " + text + " tblMultiRowData ; ";
				string commandText337 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText337, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblRPO");
				text4 = " insert into tblRPO   (RPOID, MRPOID, RPOStatus, comments, RPOShopID, UpdatedTime, FinalizedTime)  Select RPOID, MRPOID, RPOStatus, comments, RPOShopID, UpdatedTime, FinalizedTime from  " + text + " tblRPO WHERE RPOShopID=" + Conversions.ToString(shopid) + "; ";
				string commandText338 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText338, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblRPODetail");
				text4 = " insert into tblRPODetail   (RPODetailID, RPOID, Product_item_id, po_qty, shop_qty, final_qty, Comments, Product_Unit_Price, Purchase_Unit, Purchase_factor,  Net_Unit_Rate, SaleTax, Product_Retail_Price, Supplier_Article_code, shop_id,   Product_Sampling, Product_Scheme, TaxCode, TaxCodeID, Total_ST_Amount, Tax_At_Retail_Price, original_qty, DiscPercent, DiscValue, DiscTotal, SalesTaxPercent)  Select RPODetailID, RPOID, Product_item_id, po_qty, shop_qty, final_qty, Comments, Product_Unit_Price, Purchase_Unit, Purchase_factor,  Net_Unit_Rate, SaleTax, Product_Retail_Price, Supplier_Article_code, shop_id,  Product_Sampling, Product_Scheme, TaxCode, TaxCodeID, Total_ST_Amount, Tax_At_Retail_Price, original_qty, DiscPercent, DiscValue, DiscTotal, SalesTaxPercent  from  " + text + " tblRPODetail WHERE shop_id=" + Conversions.ToString(shopid) + "; ";
				string commandText339 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText339, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblMRPO");
				text4 = " insert into tblMRPO   (MRPOID, MRPONO, Transactiondate, po_inv_level, supplier_id, MRPOstatus, comments, Delivery_Date,   MRPORefNo, Exchange_Rate, CreatedBy, CreatedTime, FinalizedBy, FinalizedDate, POEditingHours)   Select MRPOID, MRPONO, Transactiondate, po_inv_level, supplier_id, MRPOstatus, comments, Delivery_Date,  MRPORefNo, Exchange_Rate, CreatedBy, CreatedTime, FinalizedBy, FinalizedDate, POEditingHours  from  " + text + " tblMRPO ; ";
				string commandText340 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText340, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblProductGroups");
				text4 = "   set identity_insert tblProductGroups on;  INSERT INTO tblProductGroups  (PkId,  ProductItemId,  EnteredDateTime,  GroupName)  SELECT    PkId,ProductItemId,EnteredDateTime, GroupName  FROM  " + text + "tblProductGroups  set identity_insert tblProductGroups off;";
				string commandText341 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText341, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("CustomReceiptDesigner");
				text4 = " INSERT INTO CustomReceiptDesigner  (Label,  Visibility,  Font,  Size, Bold, Italic)  SELECT    Label,Visibility,Font,Size,Bold,Italic  FROM  " + text + "CustomReceiptDesigner ";
				string commandText342 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText342, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblsalesinvoices");
				text4 = " INSERT INTO tblsalesinvoices  (Size,  Name,  IsFullName,  IsFBR, isLoyalty, isCustomerLedger, isTagPrice, isWholeSale, isTenders, isUrdu, isArabic, IsNpTill)  SELECT    Size,Name,IsFullName,IsFBR,isLoyalty,isCustomerLedger,isTagPrice,isWholeSale,isTenders,isUrdu,isArabic,IsNpTill  FROM  " + text + "tblsalesinvoices ";
				string commandText343 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText343, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefKDS");
				text4 = " set identity_insert tblDefKDS ON INSERT INTO tblDefKDS  (KdsId,  ShopId,  KdsName,  RestaurantModes,  KitchenIds,  DepartmentIds,  UserId,  IsActive,  EnteredDateTime,  EnteredUserId,  EditedDateTime,  EditedUserId)  SELECT KdsId, ShopId, KdsName, RestaurantModes, KitchenIds, DepartmentIds, UserId, IsActive, EnteredDateTime, EnteredUserId, EditedDateTime, EditedUserId  FROM " + text + "tblDefKDS Where ShopId = " + Conversions.ToString(shopid) + " set identity_insert tblDefKDS OFF";
				string commandText344 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText344, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblDefTouchSubGroups");
				text4 = " set identity_insert tblDefTouchSubGroups ON  INSERT INTO tblDefTouchSubGroups  (Touch_SubGroup_ID,Touch_Group_ID,  Touch_SubGroup_Name,  Touch_SubGroup_Order,  Touch_SubGroup_Image_Name,  Color,  Product_Pic)  SELECT Touch_SubGroup_ID,Touch_Group_ID, Touch_SubGroup_Name, Touch_SubGroup_Order, Touch_SubGroup_Image_Name, Color, Product_Pic  FROM " + text + "tblDefTouchSubGroups set identity_insert tblDefTouchSubGroups OFF";
				string commandText345 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText345, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSales_Order");
				text4 = (" INSERT INTO tblSales_Order  (sale_id,  shop_id,  member_id,  sale_date,  credit_card_id,  invoice_no,  invoice_type,  adjustment_amount,  GT_amount,  Mark_Discount,  NT_amount,  adjustment_comments,  user_id,  pos_code,  book_no,  member_no,  sale_ref_no,  employee_id,  cust_cash,  cust_bal,  Cust_name,  isCreditSale,  isMixSale,  Cash_amt,  Card_amt,  vat,  PointsEarned,  PointsEarnedValue,  PointsRedeemed,  PointsRedeemedValue,  memberShopID,  external_ref_id,  external_ref_type,  Exchange_Rate,  EmployeeRegNo,  EmployeeName,  DepartmentName,  DepartmentId,  IsMultiplePayments,  CreditAmount,  OfflineTillSaleID,  CustomerReceipt,  CustomerPrevBalance,  TableDesc,  TableId,  TableStatus,  SaleReturningNo,  DMNO,  DNO,  IsWebSale,  CouponNo,  Override_UserId,  ShowTagPrice,  TransactionId,  IsManual,  Vendor,  Gift_Card_amt,  TransactionTime,  SerialNumber,  SyncDate,  UpdatedSyncDate,  Tender_Cash_Amount,  Additional_Comments,  MobileNumber,  Email,  IsVoided,  POSID,  FBRInvoiceNo,  FBRResponseCode,  ResCode_543Pay,  ResMsg_543Pay,  PaymentID_543Pay,  RefNum_543Pay,  SaleReturnShopID,  TourID,  TouristID,  Nationality,  City,  AdjustmentReasonId,  MAKGlobalSyncStatus,  ESD_INV_Code,  ESD_INV_No,  ESD_TPIN,  ESD_FiscalCode,  ESD_TerminalID,  ESD_QRCode,  OrderTypeID,  BuyingPurposeID,  CityName,  AdvanceOrder_Id,  LPONumber,  NTNNumber,  PrivilegedPerson,  RegisterName,  TaxAccountName,  Currency_id,  Currency_denomination,  CurrencyCode,  StoreCode,  MajentoId,  OriginalCurrencyPoints,  ShopId_Order,  OrderStatus,  SalesHolding_id,  OrderUpdateTime)  select sale_id,  shop_id,  member_id,  sale_date,  credit_card_id,  invoice_no,  invoice_type,  adjustment_amount,  GT_amount,  Mark_Discount,  NT_amount,  adjustment_comments,  user_id,  pos_code,  book_no,  member_no,  sale_ref_no,  employee_id,  cust_cash,  cust_bal,  Cust_name,  isCreditSale,  isMixSale,  Cash_amt,  Card_amt,  vat,  PointsEarned,  PointsEarnedValue,  PointsRedeemed,  PointsRedeemedValue,  memberShopID,  external_ref_id,  external_ref_type,  Exchange_Rate,  EmployeeRegNo,  EmployeeName,  DepartmentName,  DepartmentId,  IsMultiplePayments,  CreditAmount,  OfflineTillSaleID,  CustomerReceipt,  CustomerPrevBalance,  TableDesc,  TableId,  TableStatus,  SaleReturningNo,  DMNO,  DNO,  IsWebSale,  CouponNo,  Override_UserId,  ShowTagPrice,  TransactionId,  IsManual,  Vendor,  Gift_Card_amt,  TransactionTime,  SerialNumber,  SyncDate,  UpdatedSyncDate,  Tender_Cash_Amount,  Additional_Comments,  MobileNumber,  Email,  IsVoided,  POSID,  FBRInvoiceNo,  FBRResponseCode,  ResCode_543Pay,  ResMsg_543Pay,  PaymentID_543Pay,  RefNum_543Pay,  SaleReturnShopID,  TourID,  TouristID,  Nationality,  City,  AdjustmentReasonId,  MAKGlobalSyncStatus,  ESD_INV_Code,  ESD_INV_No,  ESD_TPIN,  ESD_FiscalCode,  ESD_TerminalID,  ESD_QRCode,  OrderTypeID,  BuyingPurposeID,  CityName,  AdvanceOrder_Id,  LPONumber,  NTNNumber,  PrivilegedPerson,  RegisterName,  TaxAccountName,  Currency_id,  Currency_denomination,  CurrencyCode,  StoreCode,  MajentoId,  OriginalCurrencyPoints,  ShopId_Order,  OrderStatus,  SalesHolding_id,  OrderUpdateTime  FROM " + text + "tblSales_Order Where ShopId_Order=" + Conversions.ToString(shopid)) ?? "";
				string commandText346 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText346, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalesLineItems_Order");
				text4 = (" INSERT INTO tblSalesLineItems_Order  (sale_line_item_id,  shop_id,  sale_id,  Unit_price,  discount_ID,  product_discount_amount,  mem_discount_amount,  qty,  is_return_item,  Product_Item_ID,  avg_Cost,  product_adj_Discount,  product_mkt_Discount,  pro_vat,  pro_weight,  product_batch_no,  Taged_Price,  additional_tax_percent,  additional_tax,  Exchange_Rate,  VatFactor,  PriceIncludeVat,  DiscountFromTagPrice,  VatOnRetailPrice,  PriceForDiscount,  PriceAfterDiscount,  VatChargedPerUnit,  employee_id,  VendorId,  Vat_Type,  Loyality_CashDiscount,  Loyality_EarnedPoints,  DiscountCategory,  Product_code,  NestedItemId,  Con_Unit,  PackSize,  CustomerDiscount,  ShopShare,  TaxCode,  TaxCodeID,  BarcodeType,  CouponDisc,  ReasonID,  ReturnReason,  GRNDate,  BatchNo,  SPCommValue,  RRP,  IsRelatedItem)  select sale_line_item_id,  shop_id,  sale_id,  Unit_price,  discount_ID,  product_discount_amount,  mem_discount_amount,  qty,  is_return_item,  Product_Item_ID,  avg_Cost,  product_adj_Discount,  product_mkt_Discount,  pro_vat,  pro_weight,  product_batch_no,  Taged_Price,  additional_tax_percent,  additional_tax,  Exchange_Rate,  VatFactor,  PriceIncludeVat,  DiscountFromTagPrice,  VatOnRetailPrice,  PriceForDiscount,  PriceAfterDiscount,  VatChargedPerUnit,  employee_id,  VendorId,  Vat_Type,  Loyality_CashDiscount,  Loyality_EarnedPoints,  DiscountCategory,  Product_code,  NestedItemId,  Con_Unit,  PackSize,  CustomerDiscount,  ShopShare,  TaxCode,  TaxCodeID,  BarcodeType,  CouponDisc,  ReasonID,  ReturnReason,  GRNDate,  BatchNo,  SPCommValue,  RRP,  IsRelatedItem  FROM " + text + "tblSalesLineItems_Order Where shop_id=" + Conversions.ToString(shopid)) ?? "";
				string commandText347 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText347, null, ref RecrodAffected);
				Application.DoEvents();
				Bar.Value++;
				Application.DoEvents();
				SetStatusMessage("tblSalesCashTenders_Order");
				text4 = (" INSERT INTO tblSalesCashTenders_Order  (SaleID,  ShopID,  TenderID,  TenderAmount,  RefNo,  CardNo,  CardHolderName)  select SaleID,  ShopID,  TenderID,  TenderAmount,  RefNo,  CardNo,  CardHolderName  FROM " + text + "tblSalesCashTenders_Order Where ShopID=" + Conversions.ToString(shopid)) ?? "";
				string commandText348 = text4;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText348, null, ref RecrodAffected);
				sqlTransaction.Commit();
				Bar.Value = Bar.Maximum;
				MessageBox.Show("Configuration has been transferred successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (File.Exists(fileLoc))
				{
					using StreamWriter streamWriter = new StreamWriter(fileLoc);
					streamWriter.Write("Step4");
					streamWriter.Close();
				}
				BtnCreateQueue.Enabled = true;
			}
			catch (Exception ex19)
			{
				ProjectData.SetProjectError(ex19);
				Exception ex20 = ex19;
				MessageBox.Show(ex20.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				sqlTransaction.Rollback();
				BtnCreateDatabaseOnShop.Enabled = true;
				ProjectData.ClearProjectError();
			}
			finally
			{
				sqlConnection.Close();
				Bar.Value = 0;
			}
		}
	}

	private void btnVarifyData_Click(object sender, EventArgs e)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
		string text = "";
		string text2 = "[" + CmbListOfIPs.Text.Trim() + "].[" + sqlConnectionStringBuilder.InitialCatalog + "].dbo.";
		SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString());
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DataSet dataSet = new DataSet();
		DataTable dataTable = new DataTable();
		DataRow dataRow = dataTable.NewRow();
		dataTable.Columns.Add("Table");
		dataTable.Columns.Add("Server");
		dataTable.Columns.Add("Shop");
		checked
		{
			try
			{
				string text3 = "";
				Bar.Minimum = 0;
				Bar.Maximum = 350;
				text3 = "select count(*) from  " + text2 + "tblAdvanceOrder where shop_id= " + Conversions.ToString(shopid);
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblAdvanceOrder where shop_id= " + Conversions.ToString(shopid);
				int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow[0] = "tblAdvanceOrder";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblAdvanceOrderDetail where shop_id= " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblAdvanceOrderDetail where shop_id= " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAdvanceOrderDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblAlertMessages ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblAlertMessages ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAlertMessages";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblAlertsMaster ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblAlertsMaster ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAlertsMaster";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblAlertsDetail ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblAlertsDetail ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAlertsDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblComputerList ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblComputerList ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblComputerList";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDispatchOrder where shop_id= " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDispatchOrder where shop_id= " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDispatchOrder";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDispatchOrderDetail where shop_id= " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDispatchOrderDetail where shop_id= " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDispatchOrderDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblEmployeeAttendance where shop_id= " + Conversions.ToString(shopid) + " And Attendance_Date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblEmployeeAttendance where shop_id= " + Conversions.ToString(shopid) + " AND Attendance_Date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblEmployeeAttendance";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblExchangeRequests where shop_id= " + Conversions.ToString(shopid) + " AND issue_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblExchangeRequests where shop_id= " + Conversions.ToString(shopid) + " AND issue_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblExchangeRequests";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblExchangeRequestItems where shop_id= " + Conversions.ToString(shopid) + " AND erf_id in (select erf_id from tblExchangeRequests) ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblExchangeRequestItems where shop_id= " + Conversions.ToString(shopid) + " AND erf_id in (select erf_id from tblExchangeRequests) ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblExchangeRequestItems";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblGlCOAMain ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlCOAMain ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlCOAMain";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblGlCOAMainSub ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlCOAMainSub ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlCOAMainSub";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblGlCOAMainSubSub ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlCOAMainSubSub ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlCOAMainSubSub";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblGlCOAMainSubSubDetail ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlCOAMainSubSubDetail ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlCOAMainSubSubDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblGLConfiguration ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGLConfiguration ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGLConfiguration";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblGlVoucher where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlVoucher where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlVoucherDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblGlVoucherDetail where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlVoucherDetail where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlVoucherDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblGRNPosting ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGRNPosting ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGRNPosting";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 2;
				text3 = "select count(*) from  " + text2 + "tblLanguageBasedControls ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblLanguageBasedControls ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblLanguageBasedControls";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 2;
				text3 = "select count(*) from  " + text2 + "tblMemberInfo where shop_id =" + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblMemberInfo where shop_id =" + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblMemberInfo";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 2;
				text3 = "select count(*) from  " + text2 + "tblMemberClosing where shop_id =" + Conversions.ToString(shopid) + " AND closing_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblMemberClosing where shop_id =" + Conversions.ToString(shopid) + " AND closing_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblMemberClosing";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 2;
				text3 = "select count(*) from  " + text2 + "tblMemberReceipts where shop_id =" + Conversions.ToString(shopid) + " AND transaction_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblMemberReceipts where shop_id =" + Conversions.ToString(shopid) + " AND transaction_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "'";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblMemberReceipts";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 2;
				text3 = "select count(*) from  " + text2 + "tblMushroomCommon ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblMushroomCommon ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblMushroomCommon";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 2;
				text3 = "select count(*) from  " + text2 + "tblPaymentType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblPaymentType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPaymentType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 2;
				text3 = "select count(*) from  " + text2 + "tblPhysicalInventoryChecks where shop_id =" + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblPhysicalInventoryChecks where shop_id =" + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPhysicalInventoryChecks";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 2;
				text3 = "select count(*) from  " + text2 + "tblPhysicalInventoryItems where shop_id =" + Conversions.ToString(shopid) + " and pcheck_id in (select pcheck_id from tblPhysicalInventoryChecks )";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblPhysicalInventoryItems where shop_id =" + Conversions.ToString(shopid) + " and pcheck_id in (select pcheck_id from tblPhysicalInventoryChecks )";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPhysicalInventoryItems";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 2;
				text3 = "select count(*) from  " + text2 + "tblAuditRfid where ShopID =" + Conversions.ToString(shopid) + " and AuditID in (select pcheck_id from tblPhysicalInventoryChecks )";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblAuditRfid where ShopID =" + Conversions.ToString(shopid) + " and AuditID in (select pcheck_id from tblPhysicalInventoryChecks )";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAuditRfid";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 2;
				text3 = "select count(*) from  " + text2 + "tblPosCashFlowReport where shop_id =" + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblPosCashFlowReport where shop_id =" + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPosCashFlowReport";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 2;
				text3 = "select count(*) from  " + text2 + "tblPosOpeningBalance where shop_id =" + Conversions.ToString(shopid) + " AND convert(datetime, convert (varchar ,left(Dated,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblPosOpeningBalance where shop_id =" + Conversions.ToString(shopid) + " AND convert(datetime, convert (varchar ,left(Dated,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPosOpeningBalance";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblProductItem ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblProductItem ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblProductItem";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblProductsBlocked where shop_id =" + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblProductsBlocked where shop_id =" + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblProductsBlocked";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblPurchaseOrders where shop_id =" + Conversions.ToString(shopid) + " AND po_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblPurchaseOrders where shop_id =" + Conversions.ToString(shopid) + " AND po_date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPurchaseOrders";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblPurchaseOrderDetail where shop_id =" + Conversions.ToString(shopid) + " AND po_id  IN (SELECT po_id FROM tblPurchaseOrders) ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblPurchaseOrderDetail where shop_id =" + Conversions.ToString(shopid) + " AND po_id  IN (SELECT po_id FROM tblPurchaseOrders) ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPurchaseOrderDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblRCMSConfiguration ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblRCMSConfiguration ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblReportsSchedule";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblReportsSchedule ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblReportsSchedule ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblReportsSchedule";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblReportTemplateMain ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblReportTemplateMain ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblReportTemplateMain";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblReportTemplateDetail ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblReportTemplateDetail ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblReportTemplateDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblSales where shop_id=" + Conversions.ToString(shopid) + " AND convert(datetime, convert (varchar ,left(sale_date,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSales  where shop_id=" + Conversions.ToString(shopid) + " AND convert(datetime, convert (varchar ,left(sale_date,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSales";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblSalesLineItems  where shop_id=" + Conversions.ToString(shopid) + " and sale_id in (select sale_id from tblSales)";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSalesLineItems  where shop_id=" + Conversions.ToString(shopid) + " and sale_id in (select sale_id from tblSales)";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSalesLineItems";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblSalesAdvanceOrders where shop_id=" + Conversions.ToString(shopid) + " AND convert(datetime, convert (varchar ,left(sale_date,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSalesAdvanceOrders  where shop_id=" + Conversions.ToString(shopid) + " AND convert(datetime, convert (varchar ,left(sale_date,11),102),102) >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSalesAdvanceOrders";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblSalesLineItemsAdvanceOrders  where shop_id=" + Conversions.ToString(shopid) + " and sale_id in (select sale_id from tblSalesAdvanceOrders)";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSalesLineItemsAdvanceOrders  where shop_id=" + Conversions.ToString(shopid) + " and sale_id in (select sale_id from tblSalesAdvanceOrders)";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSalesLineItemsAdvanceOrders";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblAccountTransactions   WHERE shop_id = " + Conversions.ToString(shopid) + " AND transaction_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' and Entity_Id in (select member_receipt_id from tblMemberReceipts) and credit_for = 'Customer Sales' ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblAccountTransactions WHERE shop_id = " + Conversions.ToString(shopid) + " AND transaction_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' and Entity_Id in (select member_receipt_id from tblMemberReceipts) and credit_for = 'Customer Sales' ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAccountTransactions";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblSecurityControlRight ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSecurityControlRight ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSecurityControlRight";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblSecurityForm ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSecurityForm ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSecurityForm";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblSecurityFormControl ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSecurityFormControl ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSecurityFormControl";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblSecurityGroup where shop_id=" + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSecurityGroup where shop_id=" + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSecurityGroup";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblSecurityGroupShops where shop_id=" + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSecurityGroupShops where shop_id=" + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSecurityGroupShops";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "TblSecurityUser where shop_id=" + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  TblSecurityUser where shop_id=" + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "TblSecurityUser";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 3;
				text3 = "select count(*) from  " + text2 + "tblShopConfiguration where shop_id=" + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblShopConfiguration where shop_id=" + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopConfiguration";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 4;
				text3 = "select count(*) from  " + text2 + "tblShopDailyReport  Where Shop_ID = " + Conversions.ToString(shopid) + "AND SDR_Date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblShopDailyReport  Where Shop_ID = " + Conversions.ToString(shopid) + "AND SDR_Date >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopDailyReport";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 4;
				text3 = "select count(*) from  " + text2 + "tblShopMessages ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblShopMessages ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopMessages";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 4;
				text3 = "select count(*) from  " + text2 + "tblShopOrderAlteration where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblShopOrderAlteration where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopOrderAlteration";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 4;
				text3 = "select count(*) from  " + text2 + "tblShopOrderDetail where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblShopOrderDetail where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopOrderDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblShopOrderAttribute where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblShopOrderAttribute where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopOrderAttribute";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 4;
				text3 = "select count(*) from  " + text2 + "tblShopProductInventory where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblShopProductInventory where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopProductInventory";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 4;
				text3 = "select count(*) from  " + text2 + "tblShopStockAudit where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblShopStockAudit where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopStockAudit";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 4;
				text3 = "select count(*) from  " + text2 + "tblShopStockAuditDetail where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblShopStockAuditDetail where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopStockAuditDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 4;
				text3 = "select count(*) from  " + text2 + "tblShopWastage where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblShopWastage where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopWastage";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 4;
				text3 = "select count(*) from  " + text2 + "tblShopWastageDetails  Where Shop_ID = " + Conversions.ToString(shopid) + "AND Dated >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' AND wastage_id IN (SELECT wastage_id FROM tblShopWastage) ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblShopWastageDetails  Where Shop_ID = " + Conversions.ToString(shopid) + "AND Dated >='" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "' AND wastage_id IN (SELECT wastage_id FROM tblShopWastage) ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopWastageDetails";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 4;
				text3 = "select count(*)  FROM         " + text2 + "tblStrMaster INNER JOIN  " + text2 + "tblStrs ON tblStrMaster.str_master_id = tblStrs.str_master_id  WHERE     (tblStrs.dispatch_shop_id = " + Conversions.ToString(shopid) + ") AND (tblStrs.Receive_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "') OR (tblStrs.Receive_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "') AND (tblStrs.receive_shop_id = " + Conversions.ToString(shopid) + ") OR (tblStrs.dispatch_shop_id = " + Conversions.ToString(shopid) + ") AND (tblStrs.str_status <> 'Close') OR (tblStrs.receive_shop_id = " + Conversions.ToString(shopid) + ") AND (tblStrs.str_status <> 'Close') ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*)  FROM   tblStrMaster INNER JOIN  tblStrs ON tblStrMaster.str_master_id = tblStrs.str_master_id  WHERE     (tblStrs.dispatch_shop_id = " + Conversions.ToString(shopid) + ") AND (tblStrs.Receive_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "') OR (tblStrs.Receive_date >= '" + objPOPup.dtpConfigUtilityTransfer.Value.Date.ToString("yyyy-MM-dd") + "') AND (tblStrs.receive_shop_id = " + Conversions.ToString(shopid) + ") OR (tblStrs.dispatch_shop_id = " + Conversions.ToString(shopid) + ") AND (tblStrs.str_status <> 'Close') OR (tblStrs.receive_shop_id = " + Conversions.ToString(shopid) + ") AND (tblStrs.str_status <> 'Close') ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblStrMaster";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 4;
				text3 = "select count(*) from  " + text2 + "tblStrs  WHERE     str_master_id IN (SELECT str_master_id from tblStrMaster)";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblStrs WHERE str_master_id IN (SELECT str_master_id from tblStrMaster) ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblStrs";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value += 4;
				text3 = "select count(*) from  " + text2 + "tblStrItems WHERE str_id IN (SELECT str_id FROM tblStrs)";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblStrItems WHERE str_id IN (SELECT str_id FROM tblStrs)";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblStrItems";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblStrItemAdjustment  WHERE str_item_id IN (SELECT str_item_id FROM tblStrItems) and str_id in (SELECT str_id FROM tblStrs)";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblStrItemAdjustment  WHERE str_item_id IN (SELECT str_item_id FROM tblStrItems)  and str_id in (SELECT str_id FROM tblStrs)";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblStrItemAdjustment";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblStrChain where STR_ID in ( SELECT str_id FROM tblStrs)";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblStrChain where STR_ID in ( SELECT str_id FROM tblStrs)";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblStrChain";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblSupplierClosingBalance ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSupplierClosingBalance ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSupplierClosingBalance";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblSupplierInvoice where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSupplierInvoice where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSupplierInvoice";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblProductionInventory where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblProductionInventory where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblProductionInventory";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblSupplierAccounts where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSupplierAccounts where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSupplierAccounts";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblSupplierPayments where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSupplierPayments where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSupplierPayments";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblSuppPaymentType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSuppPaymentType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSuppPaymentType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblSuppPurchaseReturn where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblSuppPurchaseReturn where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSuppPurchaseReturn";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblProductionInventory where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblProductionInventory where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblProductionInventory";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblTemplateProductBarcode ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblTemplateProductBarcode ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblTemplateProductBarcode";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblWarehouseTransfer where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblWarehouseTransfer where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblWarehouseTransfer";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblWarehouseTransferDetail where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblWarehouseTransferDetail where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblWarehouseTransferDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblGlDefFinancialYear ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlDefFinancialYear ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlDefFinancialYear";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblGlDefFinancialYearStatus ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlDefFinancialYearStatus ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlDefFinancialYearStatus";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblGlDefGLCostCenter ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlDefGLCostCenter ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlDefGLCostCenter";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblGlDefGLNotes ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlDefGLNotes ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlDefGLNotes";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblGlDefLocation ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlDefLocation ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlDefLocation";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblGlDefVoucherType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlDefVoucherType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlDefVoucherType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblGlVoucherTemp where shop_id= " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlVoucherTemp  where shop_id= " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlVoucherTemp";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblGlVoucherTempDetail  where shop_id= " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblGlVoucherTempDetail  where shop_id= " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlVoucherTempDetail";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefAccountHeads ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefAccountHeads ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefAccountHeads";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefAgeGroups ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefAgeGroups ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefAgeGroups";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefCalendarSeasons ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefCalendarSeasons ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCalendarSeasons";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefCategory ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefCategory ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCategory";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefCities ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefCities ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCities";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefCityAreas ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefCityAreas ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCityAreas";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefCombinitions ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefCombinitions ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCombinitions";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefCreditCards ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefCreditCards ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCreditCards";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefDefects ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefDefects ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefDefects";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefDiscountProducts ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefDiscountProducts ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefDiscountProducts";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefDiscountShops ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefDiscountShops ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefDiscountShops";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefEmployeeType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefEmployeeType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefEmployeeType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefLineItems ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefLineItems ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefLineItems";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefLocations ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefLocations ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefLocations";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefMembershipGroups ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefMembershipGroups ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefMembershipGroups";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefMemberTypes ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefMemberTypes ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefMemberTypes";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefOrderAttributes ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefOrderAttributes ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefOrderAttributes";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefPackagingCodes ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefPackagingCodes ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefPackagingCodes";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefProdInvTemplateDetails ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefProdInvTemplateDetails ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProdInvTemplateDetails";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefProductAssembly ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefProductAssembly ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductAssembly";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefProductGroups ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefProductGroups ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductGroups";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefProductInvLevelNBlock ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefProductInvLevelNBlock ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductInvLevelNBlock";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefProductPrice ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefProductPrice ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductPrice";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefProductPriceCustomerBased ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefProductPriceCustomerBased ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductPriceCustomerBased";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefProductPriceShopBased ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefProductPriceShopBased ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductPriceShopBased";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefProducts ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefProducts ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProducts";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefProductsDefaultValues ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefProductsDefaultValues ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductsDefaultValues";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefProductValueAdditionBy ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefProductValueAdditionBy ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefProductValueAdditionBy";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefSeasons ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefSeasons ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefSeasons";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefShopCommissionSharing where Shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefShopCommissionSharing where Shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopCommissionSharing";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefShopCreditCards Where Shop_Id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefShopCreditCards Where Shop_Id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopCreditCards";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefShopEmployees  Where Shop_Id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefShopEmployees  Where Shop_Id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopEmployees";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefShopExpenseSharing where Shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefShopExpenseSharing where Shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopExpenseSharing";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefShopGroups ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefShopGroups ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopGroups";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefShopOpenBalance where shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefShopOpenBalance where shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopOpenBalance";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefShopPriorityTemplate ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefShopPriorityTemplate ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopPriorityTemplate";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefShopProductLocations ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefShopProductLocations ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopProductLocations";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblDefShops ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefShops ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShops";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefShopSeasons where Shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefShopSeasons where Shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopSeasons";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefsizes ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefsizes ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefsizes";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefStrTemplate ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefStrTemplate ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefStrTemplate";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefStrTemplateDetails ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefStrTemplateDetails ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefStrTemplateDetails";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefSuppliers ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefSuppliers ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefSuppliers";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefTemplate ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefTemplate ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefTemplate";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefTouchGroupProduct ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefTouchGroupProduct ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefTouchGroupProduct";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefTouchGroups ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefTouchGroups ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefTouchGroups";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefWastages ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefWastages ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefWastages";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefCurrency ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefCurrency ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefCurrency";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "tblDefShopArea where Shop_id = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblDefShopArea where Shop_id = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDefShopArea";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboBudgetPeriod ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboBudgetPeriod ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboBudgetPeriod";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				Bar.Value++;
				text3 = "select count(*) from  " + text2 + "cboDeliveryMedia ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboDeliveryMedia ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboDeliveryMedia";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboDiscountChargedTo ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboDiscountChargedTo ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboDiscountChargedTo";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboDiscountDuration ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboDiscountDuration ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboDiscountDuration";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboDiscountTypes ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboDiscountTypes ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboDiscountTypes";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboDispatchStatus ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboDispatchStatus ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboDispatchStatus";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboGlVoucherType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboGlVoucherType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboGlVoucherType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboMembershipStatus ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboMembershipStatus ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboMembershipStatus";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboProductAcquireType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboProductAcquireType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboProductAcquireType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboProductGender ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboProductGender ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboProductGender";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboProductLifeType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboProductLifeType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboProductLifeType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboProductManufacturedBy ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboProductManufacturedBy ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboProductManufacturedBy";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboProductPurchaseType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboProductPurchaseType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboProductPurchaseType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboReceiveStatus ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboReceiveStatus ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboReceiveStatus";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboShopPriority ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboShopPriority ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboShopPriority";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboShopType ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboShopType ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboShopType";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboSTRMode ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboSTRMode ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboSTRMode";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboSTRStatus ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboSTRStatus ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboSTRStatus";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "cboTableCollection ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  cboTableCollection ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "cboTableCollection";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblaccountshopbab where shop_id=" + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblaccountshopbab where shop_id=" + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblaccountshopbab";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblPOSCashManagement where shopid = " + Conversions.ToString(shopid) + " And POSCashManagementID = ( select isnull(max(POSCashManagementID),0)  from " + text2 + "tblPOSCashManagement Where shopid = " + Conversions.ToString(shopid) + ")";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblPOSCashManagement where shopid = " + Conversions.ToString(shopid) + " And POSCashManagementID = ( select isnull(max(POSCashManagementID),0)  from  tblPOSCashManagement Where shopid = " + Conversions.ToString(shopid) + ")";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPOSCashManagement";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblShopCashManagement where shopid=" + Conversions.ToString(shopid) + " and Shopcashid =( select isnull(max(Shopcashid),0) from " + text2 + "tblShopCashManagement Where shopid = " + Conversions.ToString(shopid) + ")";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblShopCashManagement where shopid=" + Conversions.ToString(shopid) + " and Shopcashid =( select isnull(max(Shopcashid),0) from  tblShopCashManagement Where shopid = " + Conversions.ToString(shopid) + " )";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopCashManagement";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblListOfReplicatedTables ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblListOfReplicatedTables ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblListOfReplicatedTables";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select count(*) from  " + text2 + "tblCurrencyRates ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select count(*) from  tblCurrencyRates ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblCurrencyRates";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = (" select isnull(max(order_id),0)  from " + text2 + "tblAdvanceOrder  where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = (" select isnull(max(order_id),0)  from tblAdvanceOrder  where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAdvanceOrder Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = " select isnull(max(dispatch_id),0)  from " + text2 + "tblDispatchOrder Where shop_id = " + Conversions.ToString(shopid) + "  ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = " select isnull(max(dispatch_id),0)  from tblDispatchOrder Where shop_id = " + Conversions.ToString(shopid) + "  ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblDispatchOrder Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = (" select isnull(max(erf_id),0)  from " + text2 + "tblExchangeRequests  where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = (" select isnull(max(erf_id),0)  from tblExchangeRequests  where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblExchangeRequests Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = "select isnull(max(voucher_id),0) from tblGlVoucher where Shop_ID = " + Conversions.ToString(shopid);
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = "select isnull(max(voucher_id),0) from " + text2 + "tblGlVoucher where Shop_ID = " + Conversions.ToString(shopid);
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblGlVoucher Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = (" select isnull(max(member_closing_id),0)  from " + text2 + "tblMemberClosing  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = (" select isnull(max(member_closing_id),0)  from tblMemberClosing  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblMemberClosing Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = (" select isnull(max(pk_id),0)  from " + text2 + "tblMemberReceipts  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = (" select isnull(max(pk_id),0)  from  tblMemberReceipts  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblMemberReceipts Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = (" select isnull(max(pcheck_id),0)  from " + text2 + "tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = (" select isnull(max(pcheck_id),0)  from tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPhysicalInventoryChecks Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = (" select max(POS_CashFlowRpt_ID)  from " + text2 + "tblPosCashFlowReport  Where Shop_ID = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = (" select max(POS_CashFlowRpt_ID)  from tblPosCashFlowReport  Where Shop_ID = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPosCashFlowReport Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = (" select isnull(max(Pos_open_balance_id),0)  from " + text2 + "tblPosOpeningBalance  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = (" select isNull(max(Pos_open_balance_id),0)  from tblPosOpeningBalance  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPosOpeningBalance Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = " SELECT isnull(max(po_id),0) FROM " + text2 + " tblPurchaseOrders WHERE shop_id= " + Conversions.ToString(shopid) + " AND UserType = 'Shop'";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = " SELECT isnull(max(po_id),0) FROM tblPurchaseOrders WHERE shop_id= " + Conversions.ToString(shopid) + " AND UserType = 'Shop'";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblPurchaseOrders Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = " select isnull(Max(sale_id),0)  from " + text2 + "tblSales  Where shop_id=" + Conversions.ToString(shopid) + " ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = " select isnull(Max(sale_id),0)  from tblSales  Where shop_id=" + Conversions.ToString(shopid) + " ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSales Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = " select isnull(Max(sale_id),0)  from " + text2 + "tblSalesAdvanceOrders  Where shop_id=" + Conversions.ToString(shopid) + " ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = " select isnull(Max(sale_id),0)  from tblSalesAdvanceOrders  Where shop_id=" + Conversions.ToString(shopid) + " ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSalesAdvanceOrders Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = (" select isnull(max(SDR_ID),0)  from " + text2 + "tblShopDailyReport Where Shop_ID = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = (" select isnull(max(SDR_ID),0)  from tblShopDailyReport Where Shop_ID = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopDailyReport Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = (" select isnull(max(order_altration_id),0)  from " + text2 + "tblShopOrderAlteration  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = (" select isnull(max(order_altration_id),0)  from tblShopOrderAlteration  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopOrderAlteration Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = (" select isnull(max(shop_stock_audit_id),0)  from " + text2 + "tblShopStockAudit  Where  shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = (" select isnull(max(shop_stock_audit_id),0)  from tblShopStockAudit  Where  shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblShopStockAudit Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = " select isnull(max(invoice_id),0)  from " + text2 + "tblSupplierInvoice  Where shop_id = " + Conversions.ToString(shopid) + " ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = " select isnull(max(invoice_id),0)  from tblSupplierInvoice  Where shop_id = " + Conversions.ToString(shopid) + " ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSupplierInvoice Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = " select isnull(max(return_id),0)  from " + text2 + "tblSuppPurchaseReturn  Where shop_id = " + Conversions.ToString(shopid) + " ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = " select isnull(max(return_id),0)  from tblSuppPurchaseReturn  Where shop_id = " + Conversions.ToString(shopid) + " ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblSuppPurchaseReturn Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = (" select isnull(max(warehouse_Transfer_id),0)  from " + text2 + "tblWarehouseTransfer  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = (" select isnull(max(warehouse_Transfer_id),0)  from tblWarehouseTransfer  Where shop_id = " + Conversions.ToString(shopid)) ?? "";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblWarehouseTransfer Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				text3 = " select isnull(max(account_record_id),0)  from " + text2 + "tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + "  ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				text3 = " select isnull(max(account_record_id),0)  from tblAccountTransactions  WHERE shop_id = " + Conversions.ToString(shopid) + "  ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null));
				dataRow = dataTable.NewRow();
				dataRow[0] = "tblAccountTransactions Max ID";
				dataRow[1] = num2;
				dataRow[2] = num;
				dataTable.Rows.Add(dataRow);
				dataSet.Tables.Add(dataTable);
				sqlTransaction.Commit();
				Bar.Value++;
				Bar.Value = 300;
				frmVarifiedDataPOPUP frmVarifiedDataPOPUP2 = new frmVarifiedDataPOPUP();
				frmVarifiedDataPOPUP2.datset = dataSet;
				if (frmVarifiedDataPOPUP2.ShowDialog() == DialogResult.OK)
				{
					frmVarifiedDataPOPUP2.Close();
				}
				else
				{
					frmVarifiedDataPOPUP2.Close();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				ProjectData.ClearProjectError();
			}
			finally
			{
				sqlConnection.Close();
				btnVarifyData.Enabled = false;
			}
		}
	}

	public void Chkstatus(string path)
	{
		try
		{
			if (File.Exists(fileLoc))
			{
				using (StreamReader streamReader = new StreamReader(fileLoc))
				{
					string text = streamReader.ReadLine();
					if (Operators.CompareString(text, null, TextCompare: false) == 0)
					{
						BtnCreateLinkServer.Enabled = true;
						BtnCreateShopLinkServer.Enabled = false;
						BtnCreateDatabaseOnShop.Enabled = false;
						BtnCreateQueue.Enabled = false;
					}
					else
					{
						switch (text)
						{
						case "Step2":
							BtnCreateLinkServer.Enabled = false;
							BtnCreateShopLinkServer.Enabled = true;
							BtnCreateDatabaseOnShop.Enabled = false;
							BtnCreateQueue.Enabled = false;
							break;
						case "Step3":
							BtnCreateLinkServer.Enabled = false;
							BtnCreateShopLinkServer.Enabled = false;
							BtnCreateDatabaseOnShop.Enabled = true;
							BtnCreateQueue.Enabled = false;
							break;
						case "Step4":
							BtnCreateLinkServer.Enabled = false;
							BtnCreateShopLinkServer.Enabled = false;
							BtnCreateDatabaseOnShop.Enabled = false;
							BtnCreateQueue.Enabled = true;
							break;
						}
					}
					streamReader.Close();
					return;
				}
			}
			BtnCreateLinkServer.Enabled = true;
			BtnCreateShopLinkServer.Enabled = false;
			BtnCreateDatabaseOnShop.Enabled = false;
			BtnCreateQueue.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void ExecutePendingData(int intShopID)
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

	private bool PrepareData()
	{
		try
		{
			bool flag = false;
			Application.DoEvents();
			SaveLog("Checking Session");
			Application.DoEvents();
			Application.DoEvents();
			SaveLog("Checking table availability");
			Application.DoEvents();
			object obj = "select count(*) from sys.dm_tran_locks tr inner join sys.objects ob on tr.resource_associated_entity_id = ob.object_id   where resource_database_id = db_id() and  resource_type='OBJECT' and ob.name = 'tblDatalogShopwisetemp'";
			short num = Conversions.ToShort(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null));
			if (num > 1)
			{
				SaveLog("Table is already busy");
				throw new Exception("Please Stop all transactions and configurations on candela at HO during shop creation process.");
			}
			if (num == 1)
			{
				Thread.Sleep(10000);
			}
			num = Conversions.ToShort(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null));
			if (num >= 1)
			{
				SaveLog("Table is already busy");
				throw new Exception("Please Stop all transactions and configurations on candela at HO during shop creation process.");
			}
			Application.DoEvents();
			Application.DoEvents();
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				Application.DoEvents();
				SaveLog("Preparing for Data Log");
				Application.DoEvents();
				int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, "select Max(pk_id) from tbldatalogtemp", null));
				int num3 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, "select Max(pk_id) from tbldatalogshopwisetemp", null));
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				SaveLog("Inserting Master Data");
				Application.DoEvents();
				obj = " insert into tbldatalog (time_stamp,sql_type,table_name,sql_statement,shop_ids,user_id,satus,shop_id,temp_id, Source) select time_stamp,sql_type,table_name,sql_statement,shop_ids,user_id,satus,shop_id,pk_id, Source from tbldatalogtemp where(pk_id <= " + Conversions.ToString(num2) + ") Order by tbldatalogtemp.pk_Id";
				string commandText = Conversions.ToString(obj);
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				SaveLog("Inserting Detail Data");
				Application.DoEvents();
				obj = "insert into tbldatalogshopwise (dataid,shopid,sentstatus,file_no) select dl.pk_id,td.shopid,td.sentstatus,td.file_no from tbldatalogshopwisetemp td inner join tbldatalog dl on td.dataid = dl.temp_id where td.pk_id <=" + Conversions.ToString(num3);
				string commandText2 = Conversions.ToString(obj);
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				SaveLog("Deleting temp data");
				Application.DoEvents();
				obj = "delete from tbldatalogtemp where pk_id <=" + Conversions.ToString(num2);
				string commandText3 = Conversions.ToString(obj);
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				obj = "delete from tbldatalogshopwisetemp where pk_id <=" + Conversions.ToString(num3);
				string commandText4 = Conversions.ToString(obj);
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				Application.DoEvents();
				Application.DoEvents();
				sqlTransaction.Commit();
				flag = true;
				SaveLog("Data prepared Successfully");
				return flag;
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
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
		}
	}

	private void SaveLog(string LogText, EventLogEntryType Type = EventLogEntryType.Information)
	{
		try
		{
			BuildEventLog("CandelaProcessingByHO", LogText, SQLHelper.CON_STR);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public static void BuildEventLog(string LogEventName, string MessageEventString, string ConnectionString)
	{
		SqlConnection sqlConnection = new SqlConnection();
		SqlCommand sqlCommand = new SqlCommand();
		try
		{
			sqlConnection.ConnectionString = ConnectionString;
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "INSERT INTO tblEventLog([LogEventName],[LogMessage] ,[LogDate]) VALUES('" + LogEventName.ToString().Trim().Replace("'", "''") + "' , '" + MessageEventString.ToString().Trim().Replace("'", "''") + "', getdate() )";
			sqlCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			try
			{
				sqlCommand.CommandText = "insert  into tblssb_errorlog ( ErrMsg , TimeStamp , ErrDescription ) values ( 'Error Due To Event log Entry in Table tblEventLog'  , getdate() , '" + ex2.Message.ToString().Trim().Replace("'", "''") + "' )";
				sqlCommand.ExecuteNonQuery();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public void CreateTriggers()
	{
		string empty = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		SqlConnection sqlConnection = new SqlConnection();
		SqlCommand sqlCommand = new SqlCommand();
		SqlDataReader sqlDataReader = null;
		try
		{
			BuildEventLog("WebstoreCandela", "---Checking Triggers.---", SQLHelper.CON_STR);
			sqlConnection.ConnectionString = SQLHelper.CON_STR;
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			empty = "IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name ='trg_Insert_in_Webstore')  begin  select 1 as [value] end";
			sqlCommand.CommandText = empty;
			num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar()));
			if (num == 1)
			{
				stringBuilder.AppendLine(" CREATE TRIGGER [dbo].[trg_Insert_in_Webstore] ");
				stringBuilder.AppendLine(" ON  [dbo].[tblShopProductInventory] ");
				stringBuilder.AppendLine(" For Insert AS ");
				stringBuilder.AppendLine(" Declare @Webstore_DataLog nvarchar(10) ");
				stringBuilder.AppendLine(" set @Webstore_DataLog = (Select isnull(Config_value, 'False') from tblRCMSConfiguration where Config_Name = 'Webstore dataLog') ");
				stringBuilder.AppendLine(" if @Webstore_DataLog = 'True' ");
				stringBuilder.AppendLine(" begin ");
				stringBuilder.AppendLine(" Declare @ClientId numeric(20) ");
				stringBuilder.AppendLine(" set @ClientId = (Select convert(int, isnull(config_value, 0)) from tblrcmsconfiguration where config_name= 'Candela_Web_Id') ");
				stringBuilder.AppendLine(" if @ClientId > 0 ");
				stringBuilder.AppendLine(" begin ");
				stringBuilder.AppendLine(" Begin Try ");
				stringBuilder.AppendLine(" Declare @ShopInventoryid numeric(10, 0) ");
				stringBuilder.AppendLine(" Declare @shop_id numeric(10, 0) ");
				stringBuilder.AppendLine(" Declare @quantity numeric(12, 4)  ");
				stringBuilder.AppendLine(" Declare @Product_item_ID numeric(10, 0) ");
				stringBuilder.AppendLine(" Declare @closing_inv numeric(12, 4) ");
				stringBuilder.AppendLine(" Declare @SqlStatement nvarchar(4000) ");
				stringBuilder.AppendLine(" Select @ShopInventoryid = Shop_Inventory_id, ");
				stringBuilder.AppendLine(" @shop_id = shop_id, ");
				stringBuilder.AppendLine(" @quantity = quantity, ");
				stringBuilder.AppendLine(" @Product_item_ID = Product_item_ID, ");
				stringBuilder.AppendLine(" @closing_inv = closing_inv ");
				stringBuilder.AppendLine(" From inserted ");
				stringBuilder.AppendLine(" set @SqlStatement = 'insert into tblshopproductinventory(shop_inventory_id, shop_id, product_item_id' ");
				stringBuilder.AppendLine(" If not @quantity is null ");
				stringBuilder.AppendLine(" Begin  ");
				stringBuilder.AppendLine(" Set @SqlStatement = @SqlStatement + ', quantity' ");
				stringBuilder.AppendLine(" End");
				stringBuilder.AppendLine(" If not @closing_inv is null ");
				stringBuilder.AppendLine(" Begin ");
				stringBuilder.AppendLine(" Set @SqlStatement = @SqlStatement + ', closing_inv' ");
				stringBuilder.AppendLine(" End ");
				stringBuilder.AppendLine(" Set @SqlStatement = @SqlStatement + ' , candela_client_id)' ");
				stringBuilder.AppendLine(" Set @SqlStatement = @SqlStatement +\t'values (' + convert(nvarchar(100),@ShopInventoryid) + ', ' + convert(nvarchar(100),@shop_id) + ', ' + convert(nvarchar(100),@Product_item_ID) ");
				stringBuilder.AppendLine(" If not @quantity is null ");
				stringBuilder.AppendLine(" Begin ");
				stringBuilder.AppendLine(" Set @SqlStatement = @SqlStatement + ', ' + convert(nvarchar(100),@quantity)  ");
				stringBuilder.AppendLine(" End ");
				stringBuilder.AppendLine(" If not @closing_inv is null ");
				stringBuilder.AppendLine(" Begin ");
				stringBuilder.AppendLine(" Set @SqlStatement = @SqlStatement + ', ' + convert(nvarchar(100),@closing_inv)  ");
				stringBuilder.AppendLine(" End ");
				stringBuilder.AppendLine(" Set @SqlStatement = @SqlStatement + ', ' + convert(nvarchar(20),@Clientid) +  ')' ");
				stringBuilder.AppendLine(" Insert into tblDataLogForWebStore(time_stamp, sql_type, table_name, sql_statement, user_id, Shop_id) ");
				stringBuilder.AppendLine(" values (getdate(),'insert', 'tblshopproductinventory', @SqlStatement, 0, @shop_id) ");
				stringBuilder.AppendLine(" End Try ");
				stringBuilder.AppendLine(" Begin Catch ");
				stringBuilder.AppendLine(" Declare @Err nvarchar(4000) ");
				stringBuilder.AppendLine(" set @Err= ERROR_MESSAGE() ");
				stringBuilder.AppendLine(" Raiserror(@Err,1,1)\t");
				stringBuilder.AppendLine(" End Catch ");
				stringBuilder.AppendLine(" End ");
				stringBuilder.AppendLine(" End ");
				sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				sqlCommand.CommandText = stringBuilder.ToString();
				sqlCommand.ExecuteNonQuery();
				BuildEventLog("WebstoreCandela", "---Insert Trigger Created---", SQLHelper.CON_STR);
			}
			empty = "IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name ='trg_Update_in_Webstore')  begin  select 1 as [value] end";
			sqlCommand.CommandText = empty;
			num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar()));
			if (num == 1)
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine(" CREATE TRIGGER [dbo].[trg_Update_in_Webstore]  ");
				stringBuilder.AppendLine(" ON  [dbo].[tblShopProductInventory] ");
				stringBuilder.AppendLine(" For Update AS  ");
				stringBuilder.AppendLine(" Declare @Webstore_DataLog nvarchar(10) ");
				stringBuilder.AppendLine(" set @Webstore_DataLog = (Select isnull(Config_value, 'False') from tblRCMSConfiguration where Config_Name = 'Webstore dataLog') ");
				stringBuilder.AppendLine(" if @Webstore_DataLog = 'True' ");
				stringBuilder.AppendLine(" begin ");
				stringBuilder.AppendLine(" Declare @ClientId numeric(20) ");
				stringBuilder.AppendLine(" set @ClientId = (Select convert(int, isnull(config_value, 0)) from tblrcmsconfiguration where config_name= 'Candela_Web_Id') ");
				stringBuilder.AppendLine(" if @ClientId > 0 ");
				stringBuilder.AppendLine(" begin ");
				stringBuilder.AppendLine(" \tBegin Try ");
				stringBuilder.AppendLine(" \t\tDeclare @ShopInventoryid numeric(10, 0) ");
				stringBuilder.AppendLine(" \t\tDeclare @shop_id numeric(10, 0) ");
				stringBuilder.AppendLine(" \t\tDeclare @quantity numeric(12, 4)  ");
				stringBuilder.AppendLine(" \t\tDeclare @Product_item_ID numeric(10, 0) ");
				stringBuilder.AppendLine(" \t\tDeclare @closing_inv numeric(12, 4) ");
				stringBuilder.AppendLine(" \t\tDeclare @SqlStatement nvarchar(4000) ");
				stringBuilder.AppendLine(" \t\tSelect @ShopInventoryid = Shop_Inventory_id, ");
				stringBuilder.AppendLine(" \t\t@shop_id = shop_id,  ");
				stringBuilder.AppendLine(" \t\t@quantity = quantity,  ");
				stringBuilder.AppendLine(" \t\t@Product_item_ID = Product_item_ID, ");
				stringBuilder.AppendLine(" \t\t@closing_inv = closing_inv ");
				stringBuilder.AppendLine(" \t\tFrom inserted ");
				stringBuilder.AppendLine(" \t\tset @SqlStatement = 'update tblshopproductinventory set '   ");
				stringBuilder.AppendLine(" \t\tif not @closing_inv is null ");
				stringBuilder.AppendLine(" \t\tbegin ");
				stringBuilder.AppendLine(" \t\tset @SqlStatement = @SqlStatement + ' closing_inv = ' + convert(nvarchar(50), @closing_inv) ");
				stringBuilder.AppendLine(" \t\tend ");
				stringBuilder.AppendLine(" \t\tif not @quantity is null and not @closing_inv is null ");
				stringBuilder.AppendLine(" \t\tbegin ");
				stringBuilder.AppendLine(" \t\tset @SqlStatement = @SqlStatement + ', ' ");
				stringBuilder.AppendLine("  \t\tend ");
				stringBuilder.AppendLine(" \t\tif not @quantity is null ");
				stringBuilder.AppendLine(" \t\tbegin ");
				stringBuilder.AppendLine(" \t\tset @SqlStatement = @SqlStatement + ' quantity =  '  + convert(nvarchar(50), @quantity) ");
				stringBuilder.AppendLine(" \t\tend\t ");
				stringBuilder.AppendLine(" \t\tset @SqlStatement = @SqlStatement + ' where product_item_id = ' + convert(nvarchar(50), @Product_item_ID) + ' and shop_id = ' + convert(nvarchar(50), @shop_id) + ' and candela_client_id = ' + convert(nvarchar(20), @Clientid ) ");
				stringBuilder.AppendLine(" \t\tif @SqlStatement is not null ");
				stringBuilder.AppendLine(" \t\tbegin ");
				stringBuilder.AppendLine(" \t\t\t Insert into tblDataLogForWebStore(time_stamp, sql_type, table_name, sql_statement, user_id, Shop_id) ");
				stringBuilder.AppendLine(" \t\t\t values (getdate(),'update', 'tblshopproductinventory', @SqlStatement, 0, @shop_id)\t ");
				stringBuilder.AppendLine(" \t\tend ");
				stringBuilder.AppendLine(" \tEnd Try ");
				stringBuilder.AppendLine(" \tBegin Catch ");
				stringBuilder.AppendLine(" \t\t\tDeclare @Err nvarchar(4000) ");
				stringBuilder.AppendLine(" \t\t\t\tset @Err= ERROR_MESSAGE() ");
				stringBuilder.AppendLine(" \t\t\tRaiserror(@Err,1,1)\t\t ");
				stringBuilder.AppendLine(" \tEnd Catch  ");
				stringBuilder.AppendLine("   End ");
				stringBuilder.AppendLine(" End ");
				sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				sqlCommand.CommandText = stringBuilder.ToString();
				sqlCommand.ExecuteNonQuery();
				BuildEventLog("WebstoreCandela", "---Update Trigger Created---", SQLHelper.CON_STR);
			}
			empty = "IF NOT EXISTS (SELECT * FROM sys.triggers WHERE name ='trg_Delete_in_Webstore')  begin  select 1 as [value] end";
			sqlCommand.CommandText = empty;
			num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar()));
			if (num == 1)
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine(" CREATE TRIGGER [dbo].[trg_Delete_in_Webstore]  ");
				stringBuilder.AppendLine(" ON  [dbo].[tblShopProductInventory] ");
				stringBuilder.AppendLine(" For Delete AS  ");
				stringBuilder.AppendLine(" Declare @Webstore_DataLog nvarchar(10) ");
				stringBuilder.AppendLine(" set @Webstore_DataLog = (Select isnull(Config_value, 'False') from tblRCMSConfiguration where Config_Name = 'Webstore dataLog') ");
				stringBuilder.AppendLine(" if @Webstore_DataLog = 'True' ");
				stringBuilder.AppendLine(" Declare @ClientId nvarchar(20) ");
				stringBuilder.AppendLine(" set @Clientid = (Select convert(int, isnull(config_value, 0)) from tblrcmsconfiguration where config_name= 'Candela_Web_Id') ");
				stringBuilder.AppendLine(" \tBegin Try ");
				stringBuilder.AppendLine(" \t\tDeclare @shop_id numeric(10, 0) ");
				stringBuilder.AppendLine(" \t\tDeclare @Product_item_ID numeric(10, 0) ");
				stringBuilder.AppendLine(" \t\tDeclare @SqlStatement nvarchar(4000) ");
				stringBuilder.AppendLine(" \t\tSelect \t@shop_id = shop_id,  ");
				stringBuilder.AppendLine(" \t\t@Product_item_ID = Product_item_ID ");
				stringBuilder.AppendLine(" \t\tFrom deleted ");
				stringBuilder.AppendLine(" \t\tset @SqlStatement = 'Delete from tblShopProductInventory '   ");
				stringBuilder.AppendLine(" \t\tset @SqlStatement = @SqlStatement + ' Where Product_Item_ID = ' + convert(nvarchar(50), @Product_item_ID) + ' And shop_id = ' + convert(nvarchar(50), @shop_id) + ' And candela_client_id = ' + convert(nvarchar(50), @Clientid) ");
				stringBuilder.AppendLine(" \t\tif @SqlStatement is not null ");
				stringBuilder.AppendLine(" \t\tbegin ");
				stringBuilder.AppendLine(" \t\t\t Insert into tblDataLogForWebStore(time_stamp, sql_type, table_name, sql_statement, user_id, Shop_id) ");
				stringBuilder.AppendLine(" \t\t\t values (getdate(),'Delete', 'tblShopProductInventory', @SqlStatement, 0, @shop_id)\t ");
				stringBuilder.AppendLine(" \t\tend ");
				stringBuilder.AppendLine(" \tEnd Try ");
				stringBuilder.AppendLine(" \tBegin Catch ");
				stringBuilder.AppendLine(" \t\t\tDeclare @Err nvarchar(4000) ");
				stringBuilder.AppendLine(" \t\t\tRaiserror(@Err,1,1)\t\t ");
				stringBuilder.AppendLine(" \tEnd Catch ");
				sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				sqlCommand.CommandText = stringBuilder.ToString();
				sqlCommand.ExecuteNonQuery();
				BuildEventLog("WebstoreCandela", "---Delete Trigger Created---", SQLHelper.CON_STR);
			}
			empty = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[trg_ProductPrice_InsteadofUpdate]')";
			sqlDataReader = SQLHelper.ExecuteReader(SQLClient, CommandType.Text, empty, null);
			if (!sqlDataReader.HasRows)
			{
				sqlDataReader.Close();
				stringBuilder.Clear();
				stringBuilder.AppendLine("Create TRIGGER [dbo].[trg_ProductPrice_InsteadofUpdate]");
				stringBuilder.AppendLine("   ON  [dbo].[tblDefProductPrice] ");
				stringBuilder.AppendLine("   Instead of Update ");
				stringBuilder.AppendLine("AS ");
				stringBuilder.AppendLine("BEGIN");
				stringBuilder.AppendLine("\tDeclare @ShopBasePriceatShop nvarchar(10) ");
				stringBuilder.AppendLine("\tDeclare @ShopIds nvarchar(500) ");
				stringBuilder.AppendLine("\tSELECT @ShopBasePriceatShop = config_value FROM tblRCMSConfiguration WHERE config_name = 'ShopBasePriceAtShop' ");
				stringBuilder.AppendLine("\tSELECT @ShopIds = STUFF((SELECT distinct ', ' + convert(nvarchar(500),[Shop_id]) FROM tblsecurityuser where shop_id <> 0 FOR XML PATH('')),1,1,'')  ");
				stringBuilder.AppendLine("\tSELECT @ShopIds");
				stringBuilder.AppendLine("\tIf CharIndex(',', @ShopIds) > 0");
				stringBuilder.AppendLine("\t\tBegin");
				stringBuilder.AppendLine("\t\t\tReturn");
				stringBuilder.AppendLine("\t\tEnd");
				stringBuilder.AppendLine("\tDeclare @IsReplicated bit");
				stringBuilder.AppendLine("\tSelect @IsReplicated = IsReplecatedShop from tbldefshops where shop_id = @ShopIds ");
				stringBuilder.AppendLine("\tSET NOCOUNT ON; ");
				stringBuilder.AppendLine("\tDeclare @ItemID int ");
				stringBuilder.AppendLine("\tDeclare @product_price_id int ");
				stringBuilder.AppendLine("\tDeclare @Start datetime ");
				stringBuilder.AppendLine("\tDeclare @End datetime ");
				stringBuilder.AppendLine("\tDeclare @SyncDate datetime ");
				stringBuilder.AppendLine("\tDeclare @ItemIDShopBase int ");
				stringBuilder.AppendLine("\tDeclare @ProductPrice numeric(18,4) ");
				stringBuilder.AppendLine("\tDeclare @PriceShopBase numeric(18,4) ");
				stringBuilder.AppendLine("\tSelect @product_price_id = product_price_id, @Start =start_date ,@End = end_date , @SyncDate = SyncDate,  @ItemID = Product_Item_ID, @ProductPrice = Product_Price from inserted ");
				stringBuilder.AppendLine("\tSelect @ItemIDShopBase = item_id, @PriceShopBase = Price from tblDefProductPriceshopbased where item_id = @ItemID and shop_id = @ShopIds ");
				stringBuilder.AppendLine("\tIf @End is not null ");
				stringBuilder.AppendLine("\tBegin ");
				stringBuilder.AppendLine("\t\tupdate tblDefProductPrice set end_date= @End where product_price_id = @product_price_id ");
				stringBuilder.AppendLine("\tEnd ");
				stringBuilder.AppendLine("\tIf @ItemIDShopBase > 0 and @ShopBasePriceatShop = 'True' ");
				stringBuilder.AppendLine("\tBegin ");
				stringBuilder.AppendLine("\t\t Declare @StDate datetime ");
				stringBuilder.AppendLine("\t\t select @product_price_id = product_price_id, @StDate = Start_date from tblDefProductPrice where product_item_id = @ItemID ");
				stringBuilder.AppendLine("\t\t and (start_date <= DATEADD(dd, 0, DATEDIFF(dd, 0, getdate())))  and (end_date >=  DATEADD(dd, 0, DATEDIFF(dd, 0, getdate())) or end_date is null) ");
				stringBuilder.AppendLine("\t\tupdate tblDefProductPrice set product_price = @PriceShopBase where  ");
				stringBuilder.AppendLine("\t\tproduct_item_id = @ItemID and product_price_id = @product_price_id ");
				stringBuilder.AppendLine("\t\tupdate tblDefProductPrice set product_price = @PriceShopBase where  ");
				stringBuilder.AppendLine("\t\tproduct_item_id = @ItemID and Start_date > @StDate ");
				stringBuilder.AppendLine("\tEnd ");
				stringBuilder.AppendLine("\tElse ");
				stringBuilder.AppendLine("\tBegin ");
				stringBuilder.AppendLine("\t\tif @End is not null ");
				stringBuilder.AppendLine("\t\tbegin ");
				stringBuilder.AppendLine("\t\tUPDATE tblDefProductPrice SET end_date = CONVERT(DATETIME, @End, 108),syncdate=getdate() WHERE product_price_id =  ");
				stringBuilder.AppendLine("\t\t(SELECT MAX(product_price_id) FROM tblDefProductPrice WHERE product_item_id = @ItemID AND end_date IS NOT NULL) ");
				stringBuilder.AppendLine("\t\tend ");
				stringBuilder.AppendLine("\t\telse ");
				stringBuilder.AppendLine("\t\tbegin  ");
				stringBuilder.AppendLine("\t\tUPDATE tblDefProductPrice SET  product_price = @ProductPrice,syncdate=getdate(),  start_date = @Start WHERE product_item_id = @ItemID AND end_date IS NULL ");
				stringBuilder.AppendLine("\t\tend ");
				stringBuilder.AppendLine("\tEnd ");
				stringBuilder.AppendLine("END ");
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, stringBuilder.ToString(), null);
				BuildEventLog("WebstoreCandela", "---Shop base price Trigger Created---", SQLHelper.CON_STR);
			}
			empty = "SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[dbo].[trg_ProductPrice_B4Insert]')";
			sqlDataReader = SQLHelper.ExecuteReader(SQLClient, CommandType.Text, empty, null);
			if (!sqlDataReader.HasRows)
			{
				sqlDataReader.Close();
				stringBuilder.Clear();
				stringBuilder.AppendLine("Create TRIGGER [dbo].[trg_ProductPrice_B4Insert]");
				stringBuilder.AppendLine("ON  [dbo].[tblDefProductPrice] ");
				stringBuilder.AppendLine("   Instead of insert");
				stringBuilder.AppendLine("AS ");
				stringBuilder.AppendLine("BEGIN");
				stringBuilder.AppendLine("\tDeclare @ShopBasePriceatShop nvarchar(10)");
				stringBuilder.AppendLine("\tDeclare @ShopIds nvarchar(500)");
				stringBuilder.AppendLine("\tSELECT @ShopBasePriceatShop = config_value FROM tblRCMSConfiguration WHERE config_name = 'ShopBasePriceAtShop'");
				stringBuilder.AppendLine("\tSELECT @ShopIds = STUFF((SELECT distinct ', ' + convert(nvarchar(500),[Shop_id]) FROM tblsecurityuser where shop_id <> 0 FOR XML PATH('')),1,1,'')  ");
				stringBuilder.AppendLine("\tSELECT @ShopIds");
				stringBuilder.AppendLine("\tif @ShopIds is null");
				stringBuilder.AppendLine("\t\tBegin");
				stringBuilder.AppendLine("\t\t\tReturn");
				stringBuilder.AppendLine("\t\tEnd");
				stringBuilder.AppendLine("\tIf CharIndex(',', @ShopIds) > 0");
				stringBuilder.AppendLine("\t\tBegin");
				stringBuilder.AppendLine("\t\t\tReturn");
				stringBuilder.AppendLine("\t\tEnd");
				stringBuilder.AppendLine("\tDeclare @IsReplicated bit");
				stringBuilder.AppendLine("\tSelect @IsReplicated = IsReplecatedShop from tbldefshops where shop_id = @ShopIds");
				stringBuilder.AppendLine("\tSET NOCOUNT ON;");
				stringBuilder.AppendLine("\tDeclare @ItemID int");
				stringBuilder.AppendLine("\tDeclare @product_price_id int");
				stringBuilder.AppendLine("\tDeclare @Start datetime");
				stringBuilder.AppendLine("\tDeclare @End datetime");
				stringBuilder.AppendLine("\tDeclare @SyncDate datetime");
				stringBuilder.AppendLine("\tDeclare @ItemIDShopBase int");
				stringBuilder.AppendLine("\tDeclare @ProductPrice numeric(18,4)");
				stringBuilder.AppendLine("\tDeclare @PriceShopBase numeric(18,4)");
				stringBuilder.AppendLine("\tSelect @product_price_id = product_price_id, @Start =start_date ,@End = end_date , @SyncDate = SyncDate,  @ItemID = Product_Item_ID, @ProductPrice = Product_Price from inserted");
				stringBuilder.AppendLine("\tSelect @ItemIDShopBase = item_id, @PriceShopBase = Price from tblDefProductPriceshopbased where item_id = @ItemID and shop_id = @ShopIds");
				stringBuilder.AppendLine("\tIf @ItemIDShopBase > 0 and @ShopBasePriceatShop = 'True'");
				stringBuilder.AppendLine("\tBegin");
				stringBuilder.AppendLine("\t\tSET IDENTITY_INSERT tblDefProductPrice On");
				stringBuilder.AppendLine("\t\tInsert into tblDefProductPrice (product_price_id, product_price, start_date, end_date, product_item_id,SyncDate)");
				stringBuilder.AppendLine("\t\tvalues (@product_price_id, @PriceShopBase, @Start, @End, @ItemID,  @SyncDate )");
				stringBuilder.AppendLine("\t\tSET IDENTITY_INSERT tblDefProductPrice Off");
				stringBuilder.AppendLine("\tEnd");
				stringBuilder.AppendLine("\tElse");
				stringBuilder.AppendLine("\tBegin");
				stringBuilder.AppendLine("\t\tSET IDENTITY_INSERT tblDefProductPrice On");
				stringBuilder.AppendLine("\t\tInsert into tblDefProductPrice (product_price_id, product_price, start_date, end_date, product_item_id,SyncDate)");
				stringBuilder.AppendLine("\t\tvalues (@product_price_id, @ProductPrice, @Start, @End, @ItemID,  @SyncDate )");
				stringBuilder.AppendLine("\t\tSET IDENTITY_INSERT tblDefProductPrice Off");
				stringBuilder.AppendLine("\tEnd");
				stringBuilder.AppendLine("END");
				SQLHelper.ExecuteNonQuery(SQLClient, CommandType.Text, stringBuilder.ToString(), null);
				BuildEventLog("WebstoreCandela", "---Shop base price Trigger Created---", SQLHelper.CON_STR);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			BuildEventLog("WebstoreCandela", "----Error Occured while checking/creating triggers----" + ex2.Message, SQLHelper.CON_STR);
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
		}
	}
}
