using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Management;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public sealed class AboutBox1 : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[AccessedThroughProperty("TextBoxDescription")]
	private TextBox _TextBoxDescription;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	private IContainer components;

	[AccessedThroughProperty("btnSystemInfo")]
	private Button _btnSystemInfo;

	[AccessedThroughProperty("lblURL")]
	private LinkLabel _lblURL;

	[AccessedThroughProperty("lblVersion")]
	private Label _lblVersion;

	[AccessedThroughProperty("lblSchemaVersion")]
	private Label _lblSchemaVersion;

	[AccessedThroughProperty("lblCopyRight")]
	private Label _lblCopyRight;

	[AccessedThroughProperty("lblMaintancedate")]
	private Label _lblMaintancedate;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("lblVersionType")]
	private Label _lblVersionType;

	[AccessedThroughProperty("LogoPictureBox")]
	private PictureBox _LogoPictureBox;

	[AccessedThroughProperty("lblShopLicense")]
	private Label _lblShopLicense;

	[AccessedThroughProperty("lblPOSLicense")]
	private Label _lblPOSLicense;

	[AccessedThroughProperty("lblGLIntegration")]
	private Label _lblGLIntegration;

	[AccessedThroughProperty("lblOfflinePOS")]
	private Label _lblOfflinePOS;

	[AccessedThroughProperty("lblSubscription_Expire_Date")]
	private Label _lblSubscription_Expire_Date;

	[AccessedThroughProperty("lblAutoReOrderLevelAllowed")]
	private Label _lblAutoReOrderLevelAllowed;

	[AccessedThroughProperty("lblLoyaltyAllowed")]
	private Label _lblLoyaltyAllowed;

	[AccessedThroughProperty("txtEConnect")]
	private Label _txtEConnect;

	[AccessedThroughProperty("txtHomeDelivery")]
	private Label _txtHomeDelivery;

	[AccessedThroughProperty("txtRestaurant")]
	private Label _txtRestaurant;

	[AccessedThroughProperty("txtBIExpiry")]
	private Label _txtBIExpiry;

	[AccessedThroughProperty("txtERPIntegration")]
	private Label _txtERPIntegration;

	[AccessedThroughProperty("lblApiKey")]
	private Label _lblApiKey;

	[AccessedThroughProperty("lblEConnectApi")]
	private Label _lblEConnectApi;

	[AccessedThroughProperty("lblBIApiExpiry")]
	private Label _lblBIApiExpiry;

	[AccessedThroughProperty("txtLicenseKey")]
	private TextBox _txtLicenseKey;

	[AccessedThroughProperty("lblLicenseKey")]
	private Label _lblLicenseKey;

	[AccessedThroughProperty("lblLicensedTo")]
	private Label _lblLicensedTo;

	[AccessedThroughProperty("txtLicensedTo")]
	private TextBox _txtLicensedTo;

	[AccessedThroughProperty("lblShopify")]
	private Label _lblShopify;

	[AccessedThroughProperty("lblHankersEnabled")]
	private Label _lblHankersEnabled;

	[AccessedThroughProperty("lblAvgSalesBase")]
	private Label _lblAvgSalesBase;

	[AccessedThroughProperty("txtFBREnable")]
	private Label _txtFBREnable;

	[AccessedThroughProperty("btnAPI")]
	private Button _btnAPI;

	[AccessedThroughProperty("lblReplicatedShopLicense")]
	private Label _lblReplicatedShopLicense;

	[AccessedThroughProperty("lblAllowedTab")]
	private Label _lblAllowedTab;

	[AccessedThroughProperty("lblAdditionalTerminal")]
	private Label _lblAdditionalTerminal;

	private const int READ_CONTROL = 131072;

	private const int KEY_QUERY_VALUE = 1;

	private const int KEY_SET_VALUE = 2;

	private const int KEY_CREATE_SUB_KEY = 4;

	private const int KEY_ENUMERATE_SUB_KEYS = 8;

	private const int KEY_NOTIFY = 16;

	private const int KEY_CREATE_LINK = 32;

	private const int KEY_ALL_ACCESS = 131135;

	private const int HKEY_LOCAL_MACHINE = -2147483646;

	private const int ERROR_SUCCESS = 0;

	private const int REG_SZ = 1;

	private const int REG_DWORD = 4;

	private const string gREGKEYSYSINFOLOC = "SOFTWARE\\Microsoft\\Shared Tools Location";

	private const string gREGVALSYSINFOLOC = "MSINFO";

	private const string gREGKEYSYSINFO = "SOFTWARE\\Microsoft\\Shared Tools\\MSINFO";

	private const string gREGVALSYSINFO = "PATH";

	internal TextBox TextBoxDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBoxDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBoxDescription = value;
		}
	}

	internal Button btnOK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OKButton_Click;
			if (_btnOK != null)
			{
				_btnOK.Click -= value2;
			}
			_btnOK = value;
			if (_btnOK != null)
			{
				_btnOK.Click += value2;
			}
		}
	}

	internal Button btnSystemInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSystemInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSystemInfo_Click;
			if (_btnSystemInfo != null)
			{
				_btnSystemInfo.Click -= value2;
			}
			_btnSystemInfo = value;
			if (_btnSystemInfo != null)
			{
				_btnSystemInfo.Click += value2;
			}
		}
	}

	internal LinkLabel lblURL
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblURL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lblURL_LinkClicked;
			if (_lblURL != null)
			{
				_lblURL.LinkClicked -= value2;
			}
			_lblURL = value;
			if (_lblURL != null)
			{
				_lblURL.LinkClicked += value2;
			}
		}
	}

	internal Label lblVersion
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

	internal Label lblSchemaVersion
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSchemaVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSchemaVersion = value;
		}
	}

	internal Label lblCopyRight
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCopyRight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCopyRight = value;
		}
	}

	internal Label lblMaintancedate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMaintancedate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMaintancedate = value;
		}
	}

	internal Label lblTitle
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

	internal GroupBox GroupBox1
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

	internal PictureBox PictureBox1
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

	internal Label lblVersionType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblVersionType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblVersionType = value;
		}
	}

	internal PictureBox LogoPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _LogoPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LogoPictureBox = value;
		}
	}

	internal Label lblShopLicense
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopLicense;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopLicense = value;
		}
	}

	internal Label lblPOSLicense
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPOSLicense;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPOSLicense = value;
		}
	}

	internal Label lblGLIntegration
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGLIntegration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGLIntegration = value;
		}
	}

	internal Label lblOfflinePOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOfflinePOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOfflinePOS = value;
		}
	}

	internal Label lblSubscription_Expire_Date
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSubscription_Expire_Date;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSubscription_Expire_Date = value;
		}
	}

	internal Label lblAutoReOrderLevelAllowed
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAutoReOrderLevelAllowed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAutoReOrderLevelAllowed = value;
		}
	}

	internal Label lblLoyaltyAllowed
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLoyaltyAllowed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLoyaltyAllowed = value;
		}
	}

	internal Label txtEConnect
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEConnect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEConnect = value;
		}
	}

	internal Label txtHomeDelivery
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHomeDelivery;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHomeDelivery = value;
		}
	}

	internal Label txtRestaurant
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRestaurant;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRestaurant = value;
		}
	}

	internal Label txtBIExpiry
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBIExpiry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBIExpiry = value;
		}
	}

	internal Label txtERPIntegration
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtERPIntegration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtERPIntegration = value;
		}
	}

	internal Label lblApiKey
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblApiKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblApiKey = value;
		}
	}

	internal Label lblEConnectApi
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEConnectApi;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEConnectApi = value;
		}
	}

	internal Label lblBIApiExpiry
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBIApiExpiry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBIApiExpiry = value;
		}
	}

	internal TextBox txtLicenseKey
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLicenseKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLicenseKey = value;
		}
	}

	internal Label lblLicenseKey
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLicenseKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLicenseKey = value;
		}
	}

	internal Label lblLicensedTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLicensedTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLicensedTo = value;
		}
	}

	internal TextBox txtLicensedTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLicensedTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLicensedTo = value;
		}
	}

	internal Label lblShopify
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopify;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopify = value;
		}
	}

	internal Label lblHankersEnabled
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblHankersEnabled;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblHankersEnabled = value;
		}
	}

	internal Label lblAvgSalesBase
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAvgSalesBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAvgSalesBase = value;
		}
	}

	internal Label txtFBREnable
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFBREnable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFBREnable = value;
		}
	}

	internal Button btnAPI
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAPI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAPI_Click;
			if (_btnAPI != null)
			{
				_btnAPI.Click -= value2;
			}
			_btnAPI = value;
			if (_btnAPI != null)
			{
				_btnAPI.Click += value2;
			}
		}
	}

	internal Label lblReplicatedShopLicense
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReplicatedShopLicense;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReplicatedShopLicense = value;
		}
	}

	internal Label lblAllowedTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllowedTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllowedTab = value;
		}
	}

	internal Label lblAdditionalTerminal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAdditionalTerminal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAdditionalTerminal = value;
		}
	}

	[DebuggerNonUserCode]
	public AboutBox1()
	{
		base.Load += AboutBox1_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.AboutBox1));
		this.btnOK = new System.Windows.Forms.Button();
		this.TextBoxDescription = new System.Windows.Forms.TextBox();
		this.btnSystemInfo = new System.Windows.Forms.Button();
		this.lblURL = new System.Windows.Forms.LinkLabel();
		this.lblVersion = new System.Windows.Forms.Label();
		this.lblSchemaVersion = new System.Windows.Forms.Label();
		this.lblCopyRight = new System.Windows.Forms.Label();
		this.lblMaintancedate = new System.Windows.Forms.Label();
		this.lblTitle = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.lblVersionType = new System.Windows.Forms.Label();
		this.LogoPictureBox = new System.Windows.Forms.PictureBox();
		this.lblShopLicense = new System.Windows.Forms.Label();
		this.lblPOSLicense = new System.Windows.Forms.Label();
		this.lblGLIntegration = new System.Windows.Forms.Label();
		this.lblOfflinePOS = new System.Windows.Forms.Label();
		this.lblSubscription_Expire_Date = new System.Windows.Forms.Label();
		this.lblAutoReOrderLevelAllowed = new System.Windows.Forms.Label();
		this.lblLoyaltyAllowed = new System.Windows.Forms.Label();
		this.txtEConnect = new System.Windows.Forms.Label();
		this.txtHomeDelivery = new System.Windows.Forms.Label();
		this.txtRestaurant = new System.Windows.Forms.Label();
		this.txtBIExpiry = new System.Windows.Forms.Label();
		this.txtERPIntegration = new System.Windows.Forms.Label();
		this.lblApiKey = new System.Windows.Forms.Label();
		this.lblEConnectApi = new System.Windows.Forms.Label();
		this.lblBIApiExpiry = new System.Windows.Forms.Label();
		this.txtLicenseKey = new System.Windows.Forms.TextBox();
		this.lblLicenseKey = new System.Windows.Forms.Label();
		this.lblLicensedTo = new System.Windows.Forms.Label();
		this.txtLicensedTo = new System.Windows.Forms.TextBox();
		this.lblShopify = new System.Windows.Forms.Label();
		this.lblHankersEnabled = new System.Windows.Forms.Label();
		this.lblAvgSalesBase = new System.Windows.Forms.Label();
		this.txtFBREnable = new System.Windows.Forms.Label();
		this.btnAPI = new System.Windows.Forms.Button();
		this.lblReplicatedShopLicense = new System.Windows.Forms.Label();
		this.lblAllowedTab = new System.Windows.Forms.Label();
		this.lblAdditionalTerminal = new System.Windows.Forms.Label();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.LogoPictureBox).BeginInit();
		this.SuspendLayout();
		this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnOK.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button = this.btnOK;
		System.Drawing.Point location = new System.Drawing.Point(802, 400);
		button.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button2 = this.btnOK;
		System.Drawing.Size size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnOK.TabIndex = 0;
		this.btnOK.Text = "&OK";
		System.Windows.Forms.TextBox textBoxDescription = this.TextBoxDescription;
		location = new System.Drawing.Point(149, 338);
		textBoxDescription.Location = location;
		System.Windows.Forms.TextBox textBoxDescription2 = this.TextBoxDescription;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(6, 3, 3, 3);
		textBoxDescription2.Margin = margin;
		this.TextBoxDescription.Multiline = true;
		this.TextBoxDescription.Name = "TextBoxDescription";
		this.TextBoxDescription.ReadOnly = true;
		this.TextBoxDescription.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		System.Windows.Forms.TextBox textBoxDescription3 = this.TextBoxDescription;
		size = new System.Drawing.Size(727, 56);
		textBoxDescription3.Size = size;
		this.TextBoxDescription.TabIndex = 0;
		this.TextBoxDescription.TabStop = false;
		this.TextBoxDescription.Text = resources.GetString("TextBoxDescription.Text");
		this.btnSystemInfo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnSystemInfo;
		location = new System.Drawing.Point(704, 400);
		button3.Location = location;
		this.btnSystemInfo.Name = "btnSystemInfo";
		System.Windows.Forms.Button button4 = this.btnSystemInfo;
		size = new System.Drawing.Size(92, 23);
		button4.Size = size;
		this.btnSystemInfo.TabIndex = 2;
		this.btnSystemInfo.Text = "System Info....";
		this.btnSystemInfo.Visible = false;
		this.lblURL.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.lblURL;
		location = new System.Drawing.Point(146, 313);
		linkLabel.Location = location;
		this.lblURL.Name = "lblURL";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lblURL;
		size = new System.Drawing.Size(126, 13);
		linkLabel2.Size = size;
		this.lblURL.TabIndex = 3;
		this.lblURL.TabStop = true;
		this.lblURL.Text = "http://www.lumensoft.biz";
		System.Windows.Forms.Label label = this.lblVersion;
		location = new System.Drawing.Point(146, 8);
		label.Location = location;
		this.lblVersion.Name = "lblVersion";
		System.Windows.Forms.Label label2 = this.lblVersion;
		size = new System.Drawing.Size(260, 20);
		label2.Size = size;
		this.lblVersion.TabIndex = 6;
		this.lblVersion.Text = "Label3";
		this.lblSchemaVersion.ForeColor = System.Drawing.Color.FromArgb(192, 64, 0);
		System.Windows.Forms.Label label3 = this.lblSchemaVersion;
		location = new System.Drawing.Point(146, 28);
		label3.Location = location;
		this.lblSchemaVersion.Name = "lblSchemaVersion";
		System.Windows.Forms.Label label4 = this.lblSchemaVersion;
		size = new System.Drawing.Size(260, 20);
		label4.Size = size;
		this.lblSchemaVersion.TabIndex = 7;
		this.lblSchemaVersion.Text = "Label4";
		System.Windows.Forms.Label label5 = this.lblCopyRight;
		location = new System.Drawing.Point(146, 48);
		label5.Location = location;
		this.lblCopyRight.Name = "lblCopyRight";
		System.Windows.Forms.Label label6 = this.lblCopyRight;
		size = new System.Drawing.Size(260, 20);
		label6.Size = size;
		this.lblCopyRight.TabIndex = 8;
		this.lblCopyRight.Text = "Label5";
		System.Windows.Forms.Label label7 = this.lblMaintancedate;
		location = new System.Drawing.Point(146, 68);
		label7.Location = location;
		this.lblMaintancedate.Name = "lblMaintancedate";
		System.Windows.Forms.Label label8 = this.lblMaintancedate;
		size = new System.Drawing.Size(260, 20);
		label8.Size = size;
		this.lblMaintancedate.TabIndex = 9;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.lblTitle;
		location = new System.Drawing.Point(146, 204);
		label9.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label10 = this.lblTitle;
		size = new System.Drawing.Size(260, 20);
		label10.Size = size;
		this.lblTitle.TabIndex = 10;
		this.lblTitle.Text = "Label2";
		this.GroupBox1.BackColor = System.Drawing.Color.White;
		this.GroupBox1.Controls.Add(this.PictureBox1);
		this.GroupBox1.Controls.Add(this.lblVersionType);
		this.GroupBox1.Controls.Add(this.LogoPictureBox);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(2, -6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(137, 337);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 12;
		this.GroupBox1.TabStop = false;
		this.PictureBox1.Image = (System.Drawing.Image)resources.GetObject("PictureBox1.Image");
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(32, 26);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(64, 81);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.PictureBox1.TabIndex = 14;
		this.PictureBox1.TabStop = false;
		this.lblVersionType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVersionType.ForeColor = System.Drawing.Color.FromArgb(0, 0, 192);
		System.Windows.Forms.Label label11 = this.lblVersionType;
		location = new System.Drawing.Point(3, 201);
		label11.Location = location;
		this.lblVersionType.Name = "lblVersionType";
		System.Windows.Forms.Label label12 = this.lblVersionType;
		size = new System.Drawing.Size(126, 20);
		label12.Size = size;
		this.lblVersionType.TabIndex = 13;
		this.lblVersionType.Text = "Label1";
		this.lblVersionType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.LogoPictureBox.Image = (System.Drawing.Image)resources.GetObject("LogoPictureBox.Image");
		System.Windows.Forms.PictureBox logoPictureBox = this.LogoPictureBox;
		location = new System.Drawing.Point(2, 148);
		logoPictureBox.Location = location;
		this.LogoPictureBox.Name = "LogoPictureBox";
		System.Windows.Forms.PictureBox logoPictureBox2 = this.LogoPictureBox;
		size = new System.Drawing.Size(128, 50);
		logoPictureBox2.Size = size;
		this.LogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.LogoPictureBox.TabIndex = 12;
		this.LogoPictureBox.TabStop = false;
		System.Windows.Forms.Label label13 = this.lblShopLicense;
		location = new System.Drawing.Point(146, 88);
		label13.Location = location;
		this.lblShopLicense.Name = "lblShopLicense";
		System.Windows.Forms.Label label14 = this.lblShopLicense;
		size = new System.Drawing.Size(260, 20);
		label14.Size = size;
		this.lblShopLicense.TabIndex = 8;
		this.lblShopLicense.Text = "Label5";
		System.Windows.Forms.Label label15 = this.lblPOSLicense;
		location = new System.Drawing.Point(146, 127);
		label15.Location = location;
		this.lblPOSLicense.Name = "lblPOSLicense";
		System.Windows.Forms.Label label16 = this.lblPOSLicense;
		size = new System.Drawing.Size(261, 20);
		label16.Size = size;
		this.lblPOSLicense.TabIndex = 8;
		this.lblPOSLicense.Text = "Label5";
		System.Windows.Forms.Label label17 = this.lblGLIntegration;
		location = new System.Drawing.Point(146, 185);
		label17.Location = location;
		this.lblGLIntegration.Name = "lblGLIntegration";
		System.Windows.Forms.Label label18 = this.lblGLIntegration;
		size = new System.Drawing.Size(261, 20);
		label18.Size = size;
		this.lblGLIntegration.TabIndex = 14;
		this.lblGLIntegration.Text = "GL Integration";
		System.Windows.Forms.Label label19 = this.lblOfflinePOS;
		location = new System.Drawing.Point(146, 165);
		label19.Location = location;
		this.lblOfflinePOS.Name = "lblOfflinePOS";
		System.Windows.Forms.Label label20 = this.lblOfflinePOS;
		size = new System.Drawing.Size(260, 20);
		label20.Size = size;
		this.lblOfflinePOS.TabIndex = 13;
		this.lblOfflinePOS.Text = "Offline POS";
		System.Windows.Forms.Label label21 = this.lblSubscription_Expire_Date;
		location = new System.Drawing.Point(146, 207);
		label21.Location = location;
		this.lblSubscription_Expire_Date.Name = "lblSubscription_Expire_Date";
		System.Windows.Forms.Label label22 = this.lblSubscription_Expire_Date;
		size = new System.Drawing.Size(261, 20);
		label22.Size = size;
		this.lblSubscription_Expire_Date.TabIndex = 15;
		System.Windows.Forms.Label label23 = this.lblAutoReOrderLevelAllowed;
		location = new System.Drawing.Point(147, 221);
		label23.Location = location;
		this.lblAutoReOrderLevelAllowed.Name = "lblAutoReOrderLevelAllowed";
		System.Windows.Forms.Label label24 = this.lblAutoReOrderLevelAllowed;
		size = new System.Drawing.Size(261, 20);
		label24.Size = size;
		this.lblAutoReOrderLevelAllowed.TabIndex = 17;
		this.lblAutoReOrderLevelAllowed.Text = "Auto Re-Order Level Allowed";
		System.Windows.Forms.Label label25 = this.lblLoyaltyAllowed;
		location = new System.Drawing.Point(147, 201);
		label25.Location = location;
		this.lblLoyaltyAllowed.Name = "lblLoyaltyAllowed";
		System.Windows.Forms.Label label26 = this.lblLoyaltyAllowed;
		size = new System.Drawing.Size(260, 20);
		label26.Size = size;
		this.lblLoyaltyAllowed.TabIndex = 16;
		this.lblLoyaltyAllowed.Text = "Loyalty Club Allowed";
		System.Windows.Forms.Label label27 = this.txtEConnect;
		location = new System.Drawing.Point(450, 8);
		label27.Location = location;
		this.txtEConnect.Name = "txtEConnect";
		System.Windows.Forms.Label label28 = this.txtEConnect;
		size = new System.Drawing.Size(260, 20);
		label28.Size = size;
		this.txtEConnect.TabIndex = 18;
		this.txtEConnect.Text = "E.Connect License";
		System.Windows.Forms.Label label29 = this.txtHomeDelivery;
		location = new System.Drawing.Point(450, 28);
		label29.Location = location;
		this.txtHomeDelivery.Name = "txtHomeDelivery";
		System.Windows.Forms.Label label30 = this.txtHomeDelivery;
		size = new System.Drawing.Size(260, 20);
		label30.Size = size;
		this.txtHomeDelivery.TabIndex = 19;
		this.txtHomeDelivery.Text = "Home Delivery Module";
		System.Windows.Forms.Label label31 = this.txtRestaurant;
		location = new System.Drawing.Point(450, 48);
		label31.Location = location;
		this.txtRestaurant.Name = "txtRestaurant";
		System.Windows.Forms.Label label32 = this.txtRestaurant;
		size = new System.Drawing.Size(260, 20);
		label32.Size = size;
		this.txtRestaurant.TabIndex = 20;
		this.txtRestaurant.Text = "Restaurant Version";
		System.Windows.Forms.Label label33 = this.txtBIExpiry;
		location = new System.Drawing.Point(450, 130);
		label33.Location = location;
		this.txtBIExpiry.Name = "txtBIExpiry";
		System.Windows.Forms.Label label34 = this.txtBIExpiry;
		size = new System.Drawing.Size(260, 20);
		label34.Size = size;
		this.txtBIExpiry.TabIndex = 21;
		this.txtBIExpiry.Text = "BI Expiry Date";
		System.Windows.Forms.Label label35 = this.txtERPIntegration;
		location = new System.Drawing.Point(450, 68);
		label35.Location = location;
		this.txtERPIntegration.Name = "txtERPIntegration";
		System.Windows.Forms.Label label36 = this.txtERPIntegration;
		size = new System.Drawing.Size(260, 20);
		label36.Size = size;
		this.txtERPIntegration.TabIndex = 22;
		this.txtERPIntegration.Text = "ERP Integration";
		System.Windows.Forms.Label label37 = this.lblApiKey;
		location = new System.Drawing.Point(450, 150);
		label37.Location = location;
		this.lblApiKey.Name = "lblApiKey";
		System.Windows.Forms.Label label38 = this.lblApiKey;
		size = new System.Drawing.Size(423, 20);
		label38.Size = size;
		this.lblApiKey.TabIndex = 23;
		this.lblApiKey.Text = "API Key:";
		System.Windows.Forms.Label label39 = this.lblEConnectApi;
		location = new System.Drawing.Point(450, 170);
		label39.Location = location;
		this.lblEConnectApi.Name = "lblEConnectApi";
		System.Windows.Forms.Label label40 = this.lblEConnectApi;
		size = new System.Drawing.Size(260, 20);
		label40.Size = size;
		this.lblEConnectApi.TabIndex = 24;
		this.lblEConnectApi.Text = "EConnect API Expiry:";
		System.Windows.Forms.Label label41 = this.lblBIApiExpiry;
		location = new System.Drawing.Point(450, 190);
		label41.Location = location;
		this.lblBIApiExpiry.Name = "lblBIApiExpiry";
		System.Windows.Forms.Label label42 = this.lblBIApiExpiry;
		size = new System.Drawing.Size(260, 20);
		label42.Size = size;
		this.lblBIApiExpiry.TabIndex = 25;
		this.lblBIApiExpiry.Text = "BI API Expiry:";
		this.txtLicenseKey.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtLicenseKey;
		location = new System.Drawing.Point(526, 82);
		textBox.Location = location;
		this.txtLicenseKey.Name = "txtLicenseKey";
		this.txtLicenseKey.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtLicenseKey;
		size = new System.Drawing.Size(280, 20);
		textBox2.Size = size;
		this.txtLicenseKey.TabIndex = 26;
		this.lblLicenseKey.AutoSize = true;
		System.Windows.Forms.Label label43 = this.lblLicenseKey;
		location = new System.Drawing.Point(450, 87);
		label43.Location = location;
		this.lblLicenseKey.Name = "lblLicenseKey";
		System.Windows.Forms.Label label44 = this.lblLicenseKey;
		size = new System.Drawing.Size(68, 13);
		label44.Size = size;
		this.lblLicenseKey.TabIndex = 27;
		this.lblLicenseKey.Text = "License Key:";
		this.lblLicensedTo.AutoSize = true;
		System.Windows.Forms.Label label45 = this.lblLicensedTo;
		location = new System.Drawing.Point(450, 110);
		label45.Location = location;
		this.lblLicensedTo.Name = "lblLicensedTo";
		System.Windows.Forms.Label label46 = this.lblLicensedTo;
		size = new System.Drawing.Size(69, 13);
		label46.Size = size;
		this.lblLicensedTo.TabIndex = 28;
		this.lblLicensedTo.Text = "Licensed To:";
		this.txtLicensedTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtLicensedTo;
		location = new System.Drawing.Point(526, 105);
		textBox3.Location = location;
		this.txtLicensedTo.Name = "txtLicensedTo";
		this.txtLicensedTo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtLicensedTo;
		size = new System.Drawing.Size(280, 20);
		textBox4.Size = size;
		this.txtLicensedTo.TabIndex = 29;
		System.Windows.Forms.Label label47 = this.lblShopify;
		location = new System.Drawing.Point(148, 259);
		label47.Location = location;
		this.lblShopify.Name = "lblShopify";
		System.Windows.Forms.Label label48 = this.lblShopify;
		size = new System.Drawing.Size(260, 20);
		label48.Size = size;
		this.lblShopify.TabIndex = 30;
		this.lblShopify.Text = "Shopify Enabled: ";
		System.Windows.Forms.Label label49 = this.lblHankersEnabled;
		location = new System.Drawing.Point(148, 277);
		label49.Location = location;
		this.lblHankersEnabled.Name = "lblHankersEnabled";
		System.Windows.Forms.Label label50 = this.lblHankersEnabled;
		size = new System.Drawing.Size(260, 20);
		label50.Size = size;
		this.lblHankersEnabled.TabIndex = 31;
		this.lblHankersEnabled.Text = "Hankers Enabled: ";
		System.Windows.Forms.Label label51 = this.lblAvgSalesBase;
		location = new System.Drawing.Point(148, 295);
		label51.Location = location;
		this.lblAvgSalesBase.Name = "lblAvgSalesBase";
		System.Windows.Forms.Label label52 = this.lblAvgSalesBase;
		size = new System.Drawing.Size(260, 20);
		label52.Size = size;
		this.lblAvgSalesBase.TabIndex = 32;
		this.lblAvgSalesBase.Text = "Avg Sales Base Inv:";
		System.Windows.Forms.Label label53 = this.txtFBREnable;
		location = new System.Drawing.Point(148, 241);
		label53.Location = location;
		this.txtFBREnable.Name = "txtFBREnable";
		System.Windows.Forms.Label label54 = this.txtFBREnable;
		size = new System.Drawing.Size(260, 20);
		label54.Size = size;
		this.txtFBREnable.TabIndex = 33;
		this.txtFBREnable.Text = "FBR Enabled";
		System.Windows.Forms.Button button5 = this.btnAPI;
		location = new System.Drawing.Point(539, 400);
		button5.Location = location;
		this.btnAPI.Name = "btnAPI";
		System.Windows.Forms.Button button6 = this.btnAPI;
		size = new System.Drawing.Size(159, 23);
		button6.Size = size;
		this.btnAPI.TabIndex = 34;
		this.btnAPI.Text = "Get API License Info";
		this.btnAPI.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label55 = this.lblReplicatedShopLicense;
		location = new System.Drawing.Point(146, 107);
		label55.Location = location;
		this.lblReplicatedShopLicense.Name = "lblReplicatedShopLicense";
		System.Windows.Forms.Label label56 = this.lblReplicatedShopLicense;
		size = new System.Drawing.Size(260, 20);
		label56.Size = size;
		this.lblReplicatedShopLicense.TabIndex = 35;
		this.lblReplicatedShopLicense.Text = "Replicated Shop License";
		System.Windows.Forms.Label label57 = this.lblAllowedTab;
		location = new System.Drawing.Point(450, 207);
		label57.Location = location;
		this.lblAllowedTab.Name = "lblAllowedTab";
		System.Windows.Forms.Label label58 = this.lblAllowedTab;
		size = new System.Drawing.Size(260, 20);
		label58.Size = size;
		this.lblAllowedTab.TabIndex = 36;
		this.lblAllowedTab.Text = "Allowed Tab: ";
		System.Windows.Forms.Label label59 = this.lblAdditionalTerminal;
		location = new System.Drawing.Point(146, 146);
		label59.Location = location;
		this.lblAdditionalTerminal.Name = "lblAdditionalTerminal";
		System.Windows.Forms.Label label60 = this.lblAdditionalTerminal;
		size = new System.Drawing.Size(261, 20);
		label60.Size = size;
		this.lblAdditionalTerminal.TabIndex = 36;
		this.lblAdditionalTerminal.Text = "Label6";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(885, 435);
		this.ClientSize = size;
		this.Controls.Add(this.lblAllowedTab);
		this.Controls.Add(this.lblAdditionalTerminal);
		this.Controls.Add(this.lblReplicatedShopLicense);
		this.Controls.Add(this.btnAPI);
		this.Controls.Add(this.txtFBREnable);
		this.Controls.Add(this.lblAvgSalesBase);
		this.Controls.Add(this.lblHankersEnabled);
		this.Controls.Add(this.lblShopify);
		this.Controls.Add(this.txtLicensedTo);
		this.Controls.Add(this.lblLicensedTo);
		this.Controls.Add(this.lblLicenseKey);
		this.Controls.Add(this.txtLicenseKey);
		this.Controls.Add(this.lblBIApiExpiry);
		this.Controls.Add(this.lblEConnectApi);
		this.Controls.Add(this.lblApiKey);
		this.Controls.Add(this.txtERPIntegration);
		this.Controls.Add(this.txtBIExpiry);
		this.Controls.Add(this.txtRestaurant);
		this.Controls.Add(this.txtHomeDelivery);
		this.Controls.Add(this.txtEConnect);
		this.Controls.Add(this.lblAutoReOrderLevelAllowed);
		this.Controls.Add(this.lblLoyaltyAllowed);
		this.Controls.Add(this.lblSubscription_Expire_Date);
		this.Controls.Add(this.lblGLIntegration);
		this.Controls.Add(this.lblOfflinePOS);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.lblTitle);
		this.Controls.Add(this.lblMaintancedate);
		this.Controls.Add(this.lblPOSLicense);
		this.Controls.Add(this.lblShopLicense);
		this.Controls.Add(this.lblCopyRight);
		this.Controls.Add(this.lblSchemaVersion);
		this.Controls.Add(this.lblVersion);
		this.Controls.Add(this.lblURL);
		this.Controls.Add(this.btnSystemInfo);
		this.Controls.Add(this.btnOK);
		this.Controls.Add(this.TextBoxDescription);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "AboutBox1";
		margin = new System.Windows.Forms.Padding(9);
		this.Padding = margin;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "AboutBox1";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.LogoPictureBox).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	[DllImport("advapi32", CharSet = CharSet.Ansi, EntryPoint = "RegOpenKeyExA", ExactSpelling = true, SetLastError = true)]
	private static extern long RegOpenKeyEx(long hKey, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpSubKey, long ulOptions, long samDesired, ref long phkResult);

	[DllImport("advapi32", CharSet = CharSet.Ansi, EntryPoint = "RegQueryValueExA", ExactSpelling = true, SetLastError = true)]
	private static extern long RegQueryValueEx(long hKey, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpValueName, long lpReserved, ref long lpType, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpData, ref long lpcbData);

	[DllImport("advapi32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long RegCloseKey(long hKey);

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void AboutBox1_Load(object sender, EventArgs e)
	{
		bool result = false;
		string text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
		checked
		{
			try
			{
				try
				{
					bool.TryParse(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Candela Basic"), "f"), out result);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				string oSBitInfo = GetOSBitInfo();
				string arg = ((Operators.CompareString(MyProject.Application.Info.Title, "", TextCompare: false) == 0) ? Path.GetFileNameWithoutExtension(MyProject.Application.Info.AssemblyName) : MyProject.Application.Info.Title);
				Text = $"About {arg}";
				lblVersion.Text = $"Version {MyProject.Application.Info.Version.ToString()}" + " " + global::Utility.Utility.ApplicationPlatform + "";
				lblSchemaVersion.Text = "Schema Version  " + global::Utility.Utility.GetSystemConfigurationValue("Schema_Version");
				lblTitle.Text = ConfigurationManager.AppSettings["StrDBName"].ToString();
				lblCopyRight.Text = MyProject.Application.Info.Copyright;
				lblURL.Text = "http://www.lumensoft.biz";
				try
				{
					string text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("CandelaLED"), "f");
					if (text2.Contains("/"))
					{
						text2 = ModUtlGlobalFunctions.FormatDateToCandela(text2).ToString("yyyy-MM-dd");
					}
					text2 = Convert.ToDateTime(text2).ToString("yyyy-MM-dd");
					if (text2.Length > 0)
					{
						string[] array = text2.Split('-');
						string text3 = array[0].ToString() + "-" + array[1].ToString() + "-" + array[2].ToString();
						lblMaintancedate.Text = "Maintenance expiry date: " + text3;
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					string value = global::Utility.Utility.GetSystemConfigurationValue("CandelaLED").ToString();
					value = Convert.ToDateTime(value).ToString("yyyy-MM-dd");
					if (value.Length > 0)
					{
						string[] array2 = value.Split('-');
						string text4 = array2[0].ToString() + "-" + array2[1].ToString() + "-" + array2[2].ToString();
						lblMaintancedate.Text = "Maintenance expiry date: " + text4;
					}
					ProjectData.ClearProjectError();
				}
				string text5 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Shop_License"), "f");
				lblShopLicense.Text = "Shop License: " + text5;
				string text6 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("replicated_shop_license"), "f");
				lblReplicatedShopLicense.Text = "Replicated Shop License: " + text6;
				string text7 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("POS_License"), "f");
				lblPOSLicense.Text = "POS License: " + text7;
				lblAdditionalTerminal.Text = "Additional Terminal/POS: " + Conversions.ToString(Conversions.ToDouble(text7) - Conversions.ToDouble(text5) - 1.0);
				if ((Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "2", TextCompare: false) == 0 && !result) ? true : false)
				{
					lblVersionType.Text = ModUtlVariables.gStrMsgProfessionalEdition;
				}
				else if ((Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "3", TextCompare: false) == 0 && !result) ? true : false)
				{
					lblVersionType.Text = ModUtlVariables.gStrMsgEnterPriseEdition;
				}
				else if ((Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0 && !result) ? true : false)
				{
					lblVersionType.Text = ModUtlVariables.gStrMsgPersonalEdition;
				}
				else if ((Operators.CompareString(text, "1", TextCompare: false) == 0 && result) ? true : false)
				{
					lblVersionType.Text = ModUtlGlobalFunctions.GetMessageString("gMsgCandelaBasic");
				}
				lblOfflinePOS.Text = "Offline POS: " + global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("OfflinePOS_License"), "f");
				lblGLIntegration.Text = Conversions.ToString(Operators.ConcatenateObject("GL Integration  Allowed: ", Interaction.IIf(Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("GLIntegration_License"), "f").ToUpper(), "TRUE", TextCompare: false) == 0, "Yes", "No")));
				if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("License_Model"), "f").Split('|')[0], "Subscription", TextCompare: false) == 0)
				{
					string[] array3 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Subscription_Expire_Date"), "f").Split('|');
					lblSubscription_Expire_Date.Text = "Subscription expiry date : " + array3[0].ToString();
				}
				string[] array4 = Strings.Split(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("44FB0CEF95ACBB3D7E240B9B48B8D2D4FBCF49C720CE402F82A694CBFF37D481"), "f", "Loyalty Club", "About Box"), "-");
				string[] array5 = Strings.Split(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), "-");
				if (Conversions.ToBoolean(Operators.OrObject(Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 3.0, (!Conversions.ToBoolean(Operators.CompareString(array4[0], "OfferValidLC", TextCompare: false) == 0) || !Conversions.ToBoolean(Operators.CompareObjectEqual(Interaction.IIf(array4.Length > 1, array4[1], "-99"), array5[array5.Length - 1], TextCompare: false))) ? ((object)false) : ((object)true))))
				{
					lblLoyaltyAllowed.Text = "Loyalty Club Allowed: Yes";
				}
				else
				{
					lblLoyaltyAllowed.Text = "Loyalty Club Allowed: No";
				}
				string[] array6 = Strings.Split(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("ECE52DFD60871F3003E2F1B791352A25204EF229E36BBF31D67F888ED9BB147C"), "f", "Auto Inventory", "About Box"), "-");
				if ((Operators.CompareString(array6[0], "OfferValidInv", TextCompare: false) == 0 && Operators.ConditionalCompareObjectEqual(Interaction.IIf(array6.Length > 1, array6[1], "-99"), array5[array5.Length - 1], TextCompare: false)) ? true : false)
				{
					lblAutoReOrderLevelAllowed.Text = "Auto Re-Order Level Allowed: Yes";
				}
				else
				{
					lblAutoReOrderLevelAllowed.Text = "Auto Re-Order Level Allowed: No";
				}
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("0886B925CF1555059B3980631F6E4BA8");
				if (Operators.CompareString(systemConfigurationValue, "4A5D09ABBB68A0388624F4C5F8F05B6C", TextCompare: false) != 0)
				{
					txtEConnect.Text = "E.Connect License: No";
				}
				else
				{
					txtEConnect.Text = "E.Connect License: Yes";
				}
				string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("3FF26094E9D0E2C676615C96FC6E372E");
				string text8 = "";
				string text9 = "";
				string text10 = "";
				string text11 = "";
				if (Operators.CompareString(systemConfigurationValue2, "", TextCompare: false) != 0)
				{
					text8 = global::Utility.Utility.GetSystemConfigurationValue("9D5B14B75F29B8C7432010EAACA54433");
					text9 = global::Utility.Utility.GetSystemConfigurationValue("C45893EEF9D70191EF363F944D0793E0");
					text10 = global::Utility.Utility.GetSystemConfigurationValue("9AAC8F86BE7163E4D21DAFA9A7E4AFB5ECFD0721A386870DF91E6391E8771F3E");
					text11 = global::Utility.Utility.GetSystemConfigurationValue("E9D0A10DF57B85989AF8C708DA2AA5D2");
				}
				if (Operators.CompareString(text8, "", TextCompare: false) != 0)
				{
					lblApiKey.Text = "API Key: " + global::Utility.Utility.SymmetricEncryption.Decrypt(text8, "f", "App Key", "About Box");
				}
				else
				{
					lblApiKey.Visible = false;
				}
				if ((Operators.CompareString(text10, "", TextCompare: false) != 0) & (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(text10, "f", "EConnect Expiry", "About Box"), "12:00:00 AM", TextCompare: false) != 0))
				{
					lblEConnectApi.Text = "EConnect API Expiry: " + global::Utility.Utility.SymmetricEncryption.Decrypt(text10, "f", "EConnect Expiry", "About Box");
				}
				else
				{
					lblEConnectApi.Visible = false;
				}
				if ((Operators.CompareString(text11, "", TextCompare: false) != 0) & (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(text11, "f", "BI Expiry", "About Box"), "12:00:00 AM", TextCompare: false) != 0))
				{
					lblBIApiExpiry.Text = "BI API Expiry: " + global::Utility.Utility.SymmetricEncryption.Decrypt(text11, "f", "BI Expiry", "About Box");
				}
				else
				{
					lblBIApiExpiry.Visible = false;
				}
				object systemConfigurationValue3 = global::Utility.Utility.GetSystemConfigurationValue("AllowedTab");
				lblAllowedTab.Text = "Allowed Tab: " + global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(systemConfigurationValue3), "f", "AllowedTab", "About Box");
				if (ModUtlGlobalFunctions.HomeDeliveryModule())
				{
					txtHomeDelivery.Text = "Home Delivery Module: Yes";
				}
				else
				{
					txtHomeDelivery.Text = "Home Delivery Module: No";
				}
				frmSaleAndReturn frmSaleAndReturn2 = new frmSaleAndReturn();
				if (frmSaleAndReturn2.IsHankersEnabled())
				{
					lblHankersEnabled.Text = "Hankers Enabled: Yes";
				}
				else
				{
					lblHankersEnabled.Text = "Hankers Enabled: No";
				}
				if (ModUtlGlobalFunctions.RestaurantModule())
				{
					txtRestaurant.Text = "Restaurant Version: Yes";
				}
				else
				{
					txtRestaurant.Text = "Restaurant Version: No";
				}
				string text12 = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
				try
				{
					string strSql = "select isnull(convert(varchar(100),DECRYPTBYPASSPHRASE('" + text12 + "',config_value)),0) as BISubscription from tblrcmsconfiguration where config_Name = 'BISubscription' ";
					DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
					if (dataRow != null)
					{
						if ((Operators.CompareString(dataRow[0].ToString(), "0", TextCompare: false) != 0 && dataRow[0].ToString().Contains("True")) ? true : false)
						{
							string strSql2 = "select isnull(convert(varchar(100),DECRYPTBYPASSPHRASE('" + text12 + "',config_value)),0) as BIExpiry from tblrcmsconfiguration where config_Name = 'BIExpiry' ";
							DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(strSql2);
							if (dataRow2 != null && Operators.CompareString(dataRow2[0].ToString(), "0", TextCompare: false) != 0 && Information.IsDate(Strings.Replace(dataRow2[0].ToString(), Strings.Right(dataRow2[0].ToString(), 6), "")))
							{
								try
								{
									txtBIExpiry.Text = "Business Intelligence Expiry Date: " + Strings.Format(Conversions.ToDate(Strings.Replace(dataRow2[0].ToString(), Strings.Right(dataRow2[0].ToString(), 6), "")), "dd-MMM-yyyy");
								}
								catch (Exception ex5)
								{
									ProjectData.SetProjectError(ex5);
									Exception ex6 = ex5;
									txtBIExpiry.Text = "";
									ProjectData.ClearProjectError();
								}
							}
						}
						else
						{
							txtBIExpiry.Text = "";
						}
					}
					else
					{
						txtBIExpiry.Text = "";
					}
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					ProjectData.ClearProjectError();
				}
				txtLicenseKey.Text = global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey");
				txtLicensedTo.Text = global::Utility.Utility.GetSystemConfigurationValue("LicenseCompanyName");
				try
				{
					string strSql3 = "select isnull(convert(varchar(100),DECRYPTBYPASSPHRASE('" + text12 + "',config_value)),0) as ERPIntegration from tblrcmsconfiguration where config_Name = 'SAPIntegration' ";
					DataRow dataRow3 = new DAL.DALReports().ReturnDataRow(strSql3);
					if (dataRow3 != null)
					{
						if ((Operators.CompareString(dataRow3[0].ToString(), "0", TextCompare: false) != 0 && dataRow3[0].ToString().Contains("Integrated")) ? true : false)
						{
							txtERPIntegration.Text = "ERP Integration: Yes";
						}
						else
						{
							txtERPIntegration.Text = "ERP Integration: No";
						}
					}
					else
					{
						txtERPIntegration.Text = "ERP Integration: No";
					}
				}
				catch (Exception ex9)
				{
					ProjectData.SetProjectError(ex9);
					Exception ex10 = ex9;
					txtERPIntegration.Text = "ERP Integration: No";
					ProjectData.ClearProjectError();
				}
				try
				{
					string systemConfigurationValue4 = global::Utility.Utility.GetSystemConfigurationValue("IsEnabledShopifyIntegration");
					string text13;
					try
					{
						text13 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("ShopifyDate"), "f");
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						text13 = "";
						ProjectData.ClearProjectError();
					}
					if (systemConfigurationValue4.Length > 0)
					{
						lblShopify.Text = lblShopify.Text + "Yes     Expiry Date: " + text13;
					}
					else
					{
						lblShopify.Text += "No";
					}
				}
				catch (Exception ex13)
				{
					ProjectData.SetProjectError(ex13);
					Exception ex14 = ex13;
					lblShopify.Text += "No";
					ProjectData.ClearProjectError();
				}
				try
				{
					string systemConfigurationValue5 = global::Utility.Utility.GetSystemConfigurationValue("AvgSalesBaseInv");
					if (systemConfigurationValue5.Length > 0)
					{
						lblAvgSalesBase.Text += " Yes";
					}
					else
					{
						lblAvgSalesBase.Text += " No";
					}
				}
				catch (Exception ex15)
				{
					ProjectData.SetProjectError(ex15);
					Exception ex16 = ex15;
					lblAvgSalesBase.Text += "No";
					ProjectData.ClearProjectError();
				}
				if (Conversions.ToDouble(text) != 1.0)
				{
					lblAvgSalesBase.Text = "Avg Sales Base Inv: Yes";
				}
				try
				{
					if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("EnableFBRIntegration"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						txtFBREnable.Text = "FBR Enabled: Yes";
					}
					else
					{
						txtFBREnable.Text = "FBR Enabled: No";
					}
				}
				catch (Exception ex17)
				{
					ProjectData.SetProjectError(ex17);
					Exception ex18 = ex17;
					txtFBREnable.Text = "FBR Enabled: No";
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex19)
			{
				ProjectData.SetProjectError(ex19);
				Exception ex20 = ex19;
				MessageBox.Show(ex20.Message.ToString());
				ProjectData.ClearProjectError();
			}
		}
	}

	private void OKButton_Click(object sender, EventArgs e)
	{
		Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	public void StartSysInfo()
	{
		try
		{
			string KeyVal = default(string);
			if (!GetKeyValueNew(-2147483646L, "SOFTWARE\\Microsoft\\Shared Tools\\MSINFO", "PATH", ref KeyVal))
			{
				if (!GetKeyValueNew(-2147483646L, "SOFTWARE\\Microsoft\\Shared Tools Location", "MSINFO", ref KeyVal))
				{
					throw new Exception();
				}
				if (Operators.CompareString(FileSystem.Dir(KeyVal + "\\MSINFO32.EXE"), "", TextCompare: false) == 0)
				{
					throw new Exception();
				}
				KeyVal += "\\MSINFO32.EXE";
			}
			Interaction.Shell(KeyVal, AppWinStyle.NormalFocus);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("System Information Is Unavailable At This Time");
			ProjectData.ClearProjectError();
		}
	}

	public bool GetKeyValueNew(long KeyRoot, string KeyName, string SubKeyRef, ref string KeyVal)
	{
		checked
		{
			long phkResult = default(long);
			bool result;
			try
			{
				long num = RegOpenKeyEx(KeyRoot, ref KeyName, 0L, 131135L, ref phkResult);
				if (num != 0)
				{
					throw new Exception();
				}
				string lpData = Strings.Space(1024);
				long lpcbData = 1024L;
				long lpType = default(long);
				num = RegQueryValueEx(phkResult, ref SubKeyRef, 0L, ref lpType, ref lpData, ref lpcbData);
				if (num != 0)
				{
					throw new Exception();
				}
				lpData = ((Strings.Asc(Strings.Mid(lpData, (int)lpcbData, 1)) != 0) ? Strings.Left(lpData, (int)lpcbData) : Strings.Left(lpData, (int)(lpcbData - 1)));
				long num2 = lpType;
				if (num2 <= 4 && num2 >= 1)
				{
					switch (unchecked((int)(num2 - 1)))
					{
					case 0:
						KeyVal = lpData;
						break;
					case 3:
					{
						long num3 = Strings.Len(lpData);
						while (true)
						{
							long num4 = num3;
							long num5 = 1L;
							if (num4 < num5)
							{
								break;
							}
							KeyVal += Conversion.Hex(Strings.Asc(Strings.Mid(lpData, (int)num3, 1)));
							num3 += -1;
						}
						KeyVal = Strings.Format("&h" + KeyVal);
						break;
					}
					}
				}
				result = true;
				num = RegCloseKey(phkResult);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				KeyVal = "";
				result = false;
				long num = RegCloseKey(phkResult);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private void btnSystemInfo_Click(object sender, EventArgs e)
	{
		StartSysInfo();
	}

	private void lblURL_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start("http://www.lumensoft.biz");
		lblURL.LinkVisited = true;
	}

	public string GetOSBitInfo()
	{
		string result = default(string);
		try
		{
			string text = null;
			string oSFullName = MyProject.Computer.Info.OSFullName;
			oSFullName = MyProject.Computer.Info.OSVersion;
			string text2 = Conversions.ToString(Environment.OSVersion.Version.Major);
			string text3 = Conversions.ToString(Environment.OSVersion.Version.Minor);
			string text4 = Conversions.ToString((int)Environment.OSVersion.Version.MajorRevision);
			string text5 = Conversions.ToString((int)Environment.OSVersion.Version.MinorRevision);
			if ((Operators.CompareString(text2.ToString(), "5", TextCompare: false) == 0) & (Operators.CompareString(text3.ToString(), "2", TextCompare: false) == 0) & oSFullName.Contains("Windows XP"))
			{
				text = "64-Bit";
			}
			else if ((Operators.CompareString(text2.ToString(), "5", TextCompare: false) == 0) & (Operators.CompareString(text3.ToString(), "1", TextCompare: false) == 0))
			{
				text = "32-Bit";
			}
			else if (Conversions.ToDouble(text2) >= 6.0)
			{
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\cimv2", "SELECT * From Win32_OperatingSystem");
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					text = Conversions.ToString(item["OSArchitecture"]);
				}
			}
			result = text;
			return result;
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

	private void btnAPI_Click(object sender, EventArgs e)
	{
		frmAPILicense frmAPILicense2 = new frmAPILicense();
		frmAPILicense2.ShowDialog();
	}
}
