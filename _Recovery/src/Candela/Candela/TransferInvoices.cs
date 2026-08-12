using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class TransferInvoices : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("DateTimePicker2")]
	private DateTimePicker _DateTimePicker2;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("grdEmail")]
	private GridEX _grdEmail;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("chkMix")]
	private CheckBox _chkMix;

	[AccessedThroughProperty("chkCC")]
	private CheckBox _chkCC;

	[AccessedThroughProperty("chkCredit")]
	private CheckBox _chkCredit;

	[AccessedThroughProperty("chkCash")]
	private CheckBox _chkCash;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtDbName")]
	private TextBox _txtDbName;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	[AccessedThroughProperty("txtUser")]
	private TextBox _txtUser;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("btnTest")]
	private Button _btnTest;

	[AccessedThroughProperty("btnTransfer")]
	private Button _btnTransfer;

	[AccessedThroughProperty("grpProgressBar")]
	private GroupBox _grpProgressBar;

	[AccessedThroughProperty("ProgressBar1")]
	private ProgressBar _ProgressBar1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("grpSourceDB")]
	private GroupBox _grpSourceDB;

	[AccessedThroughProperty("btnTestSrc")]
	private Button _btnTestSrc;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtDBNameSrc")]
	private TextBox _txtDBNameSrc;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("txtPasswordSrc")]
	private TextBox _txtPasswordSrc;

	[AccessedThroughProperty("txtUserSrc")]
	private TextBox _txtUserSrc;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("btnUseLocalSrc")]
	private Button _btnUseLocalSrc;

	[AccessedThroughProperty("btnUseLocal")]
	private Button _btnUseLocal;

	[AccessedThroughProperty("LinkLabel1")]
	private LinkLabel _LinkLabel1;

	[AccessedThroughProperty("chkTransfered")]
	private CheckBox _chkTransfered;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("txtServerNameSrc")]
	private ComboBox _txtServerNameSrc;

	[AccessedThroughProperty("txtServerName")]
	private ComboBox _txtServerName;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	private SaleAndReturn mobjModel;

	private int Id;

	private string TransType;

	private NameValueCollection mobjControlList;

	private string Con;

	private string ConSrc;

	internal virtual DateTimePicker DateTimePicker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker1 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker2 = value;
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

	internal virtual TextBox TextBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox2 = value;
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

	internal virtual Button btnSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnSearch != null)
			{
				_btnSearch.Click -= value2;
			}
			_btnSearch = value;
			if (_btnSearch != null)
			{
				_btnSearch.Click += value2;
			}
		}
	}

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox1 = value;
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

	internal virtual GridEX grdEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdEmail = value;
		}
	}

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual CheckBox chkMix
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMix = value;
		}
	}

	internal virtual CheckBox chkCC
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCC = value;
		}
	}

	internal virtual CheckBox chkCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCredit = value;
		}
	}

	internal virtual CheckBox chkCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCash = value;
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

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual TextBox txtDbName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDbName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDbName = value;
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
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
			_txtPassword = value;
		}
	}

	internal virtual TextBox txtUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUser = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Button btnTest
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTest_Click;
			if (_btnTest != null)
			{
				_btnTest.Click -= value2;
			}
			_btnTest = value;
			if (_btnTest != null)
			{
				_btnTest.Click += value2;
			}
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

	internal virtual GroupBox grpProgressBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProgressBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProgressBar = value;
		}
	}

	internal virtual ProgressBar ProgressBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProgressBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProgressBar1 = value;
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

	internal virtual GroupBox grpSourceDB
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSourceDB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSourceDB = value;
		}
	}

	internal virtual Button btnTestSrc
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTestSrc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTestSrc_Click;
			if (_btnTestSrc != null)
			{
				_btnTestSrc.Click -= value2;
			}
			_btnTestSrc = value;
			if (_btnTestSrc != null)
			{
				_btnTestSrc.Click += value2;
			}
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual TextBox txtDBNameSrc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDBNameSrc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDBNameSrc = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual TextBox txtPasswordSrc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPasswordSrc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPasswordSrc = value;
		}
	}

	internal virtual TextBox txtUserSrc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUserSrc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUserSrc = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual Button btnUseLocalSrc
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUseLocalSrc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUseLocalSrc_Click;
			if (_btnUseLocalSrc != null)
			{
				_btnUseLocalSrc.Click -= value2;
			}
			_btnUseLocalSrc = value;
			if (_btnUseLocalSrc != null)
			{
				_btnUseLocalSrc.Click += value2;
			}
		}
	}

	internal virtual Button btnUseLocal
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUseLocal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUseLocal_Click;
			if (_btnUseLocal != null)
			{
				_btnUseLocal.Click -= value2;
			}
			_btnUseLocal = value;
			if (_btnUseLocal != null)
			{
				_btnUseLocal.Click += value2;
			}
		}
	}

	internal virtual LinkLabel LinkLabel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel1_LinkClicked;
			if (_LinkLabel1 != null)
			{
				_LinkLabel1.LinkClicked -= value2;
			}
			_LinkLabel1 = value;
			if (_LinkLabel1 != null)
			{
				_LinkLabel1.LinkClicked += value2;
			}
		}
	}

	internal virtual CheckBox chkTransfered
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTransfered;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTransfered = value;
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

	internal virtual ComboBox txtServerNameSrc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtServerNameSrc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtServerNameSrc = value;
		}
	}

	internal virtual ComboBox txtServerName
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

	public TransferInvoices()
	{
		base.FormClosing += TransferInvoices_FormClosing;
		base.KeyDown += TransferInvoices_KeyDown;
		base.Load += TransferInvoices_Load;
		__ENCAddToList(this);
		Id = 0;
		TransType = string.Empty;
		Con = string.Empty;
		ConSrc = string.Empty;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.TransferInvoices));
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.DateTimePicker2 = new System.Windows.Forms.DateTimePicker();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.TextBox2 = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkTransfered = new System.Windows.Forms.CheckBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.grdEmail = new Janus.Windows.GridEX.GridEX();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.chkMix = new System.Windows.Forms.CheckBox();
		this.chkCC = new System.Windows.Forms.CheckBox();
		this.chkCredit = new System.Windows.Forms.CheckBox();
		this.chkCash = new System.Windows.Forms.CheckBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.txtServerName = new System.Windows.Forms.ComboBox();
		this.btnUseLocal = new System.Windows.Forms.Button();
		this.btnTest = new System.Windows.Forms.Button();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtDbName = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.txtUser = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.btnTransfer = new System.Windows.Forms.Button();
		this.grpProgressBar = new System.Windows.Forms.GroupBox();
		this.ProgressBar1 = new System.Windows.Forms.ProgressBar();
		this.btnExit = new System.Windows.Forms.Button();
		this.grpSourceDB = new System.Windows.Forms.GroupBox();
		this.txtServerNameSrc = new System.Windows.Forms.ComboBox();
		this.btnUseLocalSrc = new System.Windows.Forms.Button();
		this.btnTestSrc = new System.Windows.Forms.Button();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtDBNameSrc = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.txtPasswordSrc = new System.Windows.Forms.TextBox();
		this.txtUserSrc = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.LinkLabel1 = new System.Windows.Forms.LinkLabel();
		this.lblTitle = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdEmail).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.grpProgressBar.SuspendLayout();
		this.grpSourceDB.SuspendLayout();
		this.SuspendLayout();
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.DateTimePicker1;
		System.Drawing.Point location = new System.Drawing.Point(9, 31);
		dateTimePicker.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		this.DateTimePicker1.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.DateTimePicker1;
		System.Drawing.Size size = new System.Drawing.Size(108, 20);
		dateTimePicker2.Size = size;
		this.DateTimePicker1.TabIndex = 1;
		this.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.DateTimePicker2;
		location = new System.Drawing.Point(123, 31);
		dateTimePicker3.Location = location;
		this.DateTimePicker2.Name = "DateTimePicker2";
		this.DateTimePicker2.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.DateTimePicker2;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker4.Size = size;
		this.DateTimePicker2.TabIndex = 3;
		System.Windows.Forms.TextBox textBox = this.TextBox1;
		location = new System.Drawing.Point(6, 31);
		textBox.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox2 = this.TextBox1;
		size = new System.Drawing.Size(64, 20);
		textBox2.Size = size;
		this.TextBox1.TabIndex = 1;
		System.Windows.Forms.TextBox textBox3 = this.TextBox2;
		location = new System.Drawing.Point(76, 31);
		textBox3.Location = location;
		this.TextBox2.Name = "TextBox2";
		System.Windows.Forms.TextBox textBox4 = this.TextBox2;
		size = new System.Drawing.Size(64, 20);
		textBox4.Size = size;
		this.TextBox2.TabIndex = 3;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(6, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(33, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "From:";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(120, 15);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(23, 13);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "To:";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(3, 16);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(33, 13);
		label6.Size = size;
		this.Label3.TabIndex = 0;
		this.Label3.Text = "From:";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(73, 16);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(23, 13);
		label8.Size = size;
		this.Label4.TabIndex = 2;
		this.Label4.Text = "To:";
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.DateTimePicker1);
		this.GroupBox1.Controls.Add(this.DateTimePicker2);
		this.GroupBox1.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(12, 47);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(238, 61);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Date";
		this.GroupBox2.Controls.Add(this.chkTransfered);
		this.GroupBox2.Controls.Add(this.Label3);
		this.GroupBox2.Controls.Add(this.TextBox2);
		this.GroupBox2.Controls.Add(this.Label4);
		this.GroupBox2.Controls.Add(this.TextBox1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(256, 47);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(222, 61);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Invoice";
		this.chkTransfered.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkTransfered;
		location = new System.Drawing.Point(147, 34);
		checkBox.Location = location;
		this.chkTransfered.Name = "chkTransfered";
		System.Windows.Forms.CheckBox checkBox2 = this.chkTransfered;
		size = new System.Drawing.Size(72, 17);
		checkBox2.Size = size;
		this.chkTransfered.TabIndex = 4;
		this.chkTransfered.Text = "Tranfered";
		this.chkTransfered.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(899, 62);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(75, 46);
		button2.Size = size;
		this.btnSearch.TabIndex = 5;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ComboBox1;
		location = new System.Drawing.Point(6, 31);
		comboBox.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox2 = this.ComboBox1;
		size = new System.Drawing.Size(137, 21);
		comboBox2.Size = size;
		this.ComboBox1.TabIndex = 1;
		this.GroupBox3.Controls.Add(this.ComboBox1);
		this.GroupBox3.Controls.Add(this.Label5);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(744, 47);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(149, 61);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 3;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "POS";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(6, 15);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(58, 13);
		label10.Size = size;
		this.Label5.TabIndex = 0;
		this.Label5.Text = "Select Pos";
		this.grdEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout.LayoutString = resources.GetString("grdEmail_DesignTimeLayout.LayoutString");
		this.grdEmail.DesignTimeLayout = gridEXLayout;
		this.grdEmail.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdEmail.EmptyRows = true;
		this.grdEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdEmail.GroupByBoxVisible = false;
		this.grdEmail.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdEmail;
		location = new System.Drawing.Point(12, 115);
		gridEX.Location = location;
		this.grdEmail.Name = "grdEmail";
		this.grdEmail.RecordNavigator = true;
		this.grdEmail.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdEmail;
		size = new System.Drawing.Size(777, 418);
		gridEX2.Size = size;
		this.grdEmail.TabIndex = 11;
		this.grdEmail.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdEmail.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdEmail.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.GroupBox4.Controls.Add(this.chkMix);
		this.GroupBox4.Controls.Add(this.chkCC);
		this.GroupBox4.Controls.Add(this.chkCredit);
		this.GroupBox4.Controls.Add(this.chkCash);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(484, 47);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(254, 61);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 2;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Payment Mode";
		this.chkMix.AutoSize = true;
		this.chkMix.Checked = true;
		this.chkMix.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox3 = this.chkMix;
		location = new System.Drawing.Point(206, 33);
		checkBox3.Location = location;
		this.chkMix.Name = "chkMix";
		System.Windows.Forms.CheckBox checkBox4 = this.chkMix;
		size = new System.Drawing.Size(42, 17);
		checkBox4.Size = size;
		this.chkMix.TabIndex = 3;
		this.chkMix.Text = "Mix";
		this.chkMix.UseVisualStyleBackColor = true;
		this.chkCC.AutoSize = true;
		this.chkCC.Checked = true;
		this.chkCC.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox5 = this.chkCC;
		location = new System.Drawing.Point(122, 33);
		checkBox5.Location = location;
		this.chkCC.Name = "chkCC";
		System.Windows.Forms.CheckBox checkBox6 = this.chkCC;
		size = new System.Drawing.Size(78, 17);
		checkBox6.Size = size;
		this.chkCC.TabIndex = 2;
		this.chkCC.Text = "Credit Card";
		this.chkCC.UseVisualStyleBackColor = true;
		this.chkCredit.AutoSize = true;
		this.chkCredit.Checked = true;
		this.chkCredit.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox7 = this.chkCredit;
		location = new System.Drawing.Point(63, 33);
		checkBox7.Location = location;
		this.chkCredit.Name = "chkCredit";
		System.Windows.Forms.CheckBox checkBox8 = this.chkCredit;
		size = new System.Drawing.Size(53, 17);
		checkBox8.Size = size;
		this.chkCredit.TabIndex = 1;
		this.chkCredit.Text = "Credit";
		this.chkCredit.UseVisualStyleBackColor = true;
		this.chkCash.AutoSize = true;
		this.chkCash.Checked = true;
		this.chkCash.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox9 = this.chkCash;
		location = new System.Drawing.Point(7, 33);
		checkBox9.Location = location;
		this.chkCash.Name = "chkCash";
		System.Windows.Forms.CheckBox checkBox10 = this.chkCash;
		size = new System.Drawing.Size(50, 17);
		checkBox10.Size = size;
		this.chkCash.TabIndex = 0;
		this.chkCash.Text = "Cash";
		this.chkCash.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.txtServerName);
		this.GroupBox5.Controls.Add(this.btnUseLocal);
		this.GroupBox5.Controls.Add(this.btnTest);
		this.GroupBox5.Controls.Add(this.Label9);
		this.GroupBox5.Controls.Add(this.Label8);
		this.GroupBox5.Controls.Add(this.txtDbName);
		this.GroupBox5.Controls.Add(this.Label7);
		this.GroupBox5.Controls.Add(this.txtPassword);
		this.GroupBox5.Controls.Add(this.txtUser);
		this.GroupBox5.Controls.Add(this.Label6);
		this.GroupBox5.Enabled = false;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(12, 536);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(1006, 61);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 6;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Destination Database";
		this.txtServerName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.txtServerName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.txtServerName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.txtServerName;
		location = new System.Drawing.Point(9, 31);
		comboBox3.Location = location;
		this.txtServerName.Name = "txtServerName";
		System.Windows.Forms.ComboBox comboBox4 = this.txtServerName;
		size = new System.Drawing.Size(210, 21);
		comboBox4.Size = size;
		this.txtServerName.TabIndex = 11;
		this.btnUseLocal.Enabled = false;
		System.Windows.Forms.Button button3 = this.btnUseLocal;
		location = new System.Drawing.Point(702, 16);
		button3.Location = location;
		this.btnUseLocal.Name = "btnUseLocal";
		System.Windows.Forms.Button button4 = this.btnUseLocal;
		size = new System.Drawing.Size(75, 38);
		button4.Size = size;
		this.btnUseLocal.TabIndex = 10;
		this.btnUseLocal.Text = "Use Local Databse";
		this.btnUseLocal.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnTest;
		location = new System.Drawing.Point(619, 16);
		button5.Location = location;
		this.btnTest.Name = "btnTest";
		System.Windows.Forms.Button button6 = this.btnTest;
		size = new System.Drawing.Size(75, 38);
		button6.Size = size;
		this.btnTest.TabIndex = 8;
		this.btnTest.Text = "Test Connection";
		this.btnTest.UseVisualStyleBackColor = true;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label9;
		location = new System.Drawing.Point(484, 16);
		label11.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label12 = this.Label9;
		size = new System.Drawing.Size(87, 13);
		label12.Size = size;
		this.Label9.TabIndex = 6;
		this.Label9.Text = "Database Name:";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label8;
		location = new System.Drawing.Point(353, 16);
		label13.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label14 = this.Label8;
		size = new System.Drawing.Size(56, 13);
		label14.Size = size;
		this.Label8.TabIndex = 4;
		this.Label8.Text = "Password:";
		System.Windows.Forms.TextBox textBox5 = this.txtDbName;
		location = new System.Drawing.Point(487, 31);
		textBox5.Location = location;
		this.txtDbName.Name = "txtDbName";
		System.Windows.Forms.TextBox textBox6 = this.txtDbName;
		size = new System.Drawing.Size(125, 20);
		textBox6.Size = size;
		this.txtDbName.TabIndex = 7;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label7;
		location = new System.Drawing.Point(222, 16);
		label15.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label16 = this.Label7;
		size = new System.Drawing.Size(32, 13);
		label16.Size = size;
		this.Label7.TabIndex = 2;
		this.Label7.Text = "User:";
		System.Windows.Forms.TextBox textBox7 = this.txtPassword;
		location = new System.Drawing.Point(356, 31);
		textBox7.Location = location;
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox8 = this.txtPassword;
		size = new System.Drawing.Size(125, 20);
		textBox8.Size = size;
		this.txtPassword.TabIndex = 5;
		System.Windows.Forms.TextBox textBox9 = this.txtUser;
		location = new System.Drawing.Point(225, 31);
		textBox9.Location = location;
		this.txtUser.Name = "txtUser";
		System.Windows.Forms.TextBox textBox10 = this.txtUser;
		size = new System.Drawing.Size(125, 20);
		textBox10.Size = size;
		this.txtUser.TabIndex = 3;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label6;
		location = new System.Drawing.Point(6, 16);
		label17.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label18 = this.Label6;
		size = new System.Drawing.Size(72, 13);
		label18.Size = size;
		this.Label6.TabIndex = 0;
		this.Label6.Text = "Server Name:";
		this.btnTransfer.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnTransfer;
		location = new System.Drawing.Point(801, 552);
		button7.Location = location;
		this.btnTransfer.Name = "btnTransfer";
		System.Windows.Forms.Button button8 = this.btnTransfer;
		size = new System.Drawing.Size(75, 46);
		button8.Size = size;
		this.btnTransfer.TabIndex = 7;
		this.btnTransfer.Text = "Start Transfer";
		this.btnTransfer.UseVisualStyleBackColor = true;
		this.grpProgressBar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grpProgressBar.Controls.Add(this.ProgressBar1);
		System.Windows.Forms.GroupBox groupBox11 = this.grpProgressBar;
		location = new System.Drawing.Point(12, 399);
		groupBox11.Location = location;
		this.grpProgressBar.Name = "grpProgressBar";
		System.Windows.Forms.GroupBox groupBox12 = this.grpProgressBar;
		size = new System.Drawing.Size(783, 61);
		groupBox12.Size = size;
		this.grpProgressBar.TabIndex = 12;
		this.grpProgressBar.TabStop = false;
		this.grpProgressBar.Text = "Please wait ...";
		System.Windows.Forms.ProgressBar progressBar = this.ProgressBar1;
		location = new System.Drawing.Point(6, 19);
		progressBar.Location = location;
		this.ProgressBar1.Name = "ProgressBar1";
		System.Windows.Forms.ProgressBar progressBar2 = this.ProgressBar1;
		size = new System.Drawing.Size(769, 32);
		progressBar2.Size = size;
		this.ProgressBar1.TabIndex = 0;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(968, 550);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 13;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.grpSourceDB.Controls.Add(this.txtServerNameSrc);
		this.grpSourceDB.Controls.Add(this.btnUseLocalSrc);
		this.grpSourceDB.Controls.Add(this.btnTestSrc);
		this.grpSourceDB.Controls.Add(this.Label10);
		this.grpSourceDB.Controls.Add(this.Label11);
		this.grpSourceDB.Controls.Add(this.txtDBNameSrc);
		this.grpSourceDB.Controls.Add(this.Label12);
		this.grpSourceDB.Controls.Add(this.txtPasswordSrc);
		this.grpSourceDB.Controls.Add(this.txtUserSrc);
		this.grpSourceDB.Controls.Add(this.Label13);
		System.Windows.Forms.GroupBox groupBox13 = this.grpSourceDB;
		location = new System.Drawing.Point(12, 47);
		groupBox13.Location = location;
		this.grpSourceDB.Name = "grpSourceDB";
		System.Windows.Forms.GroupBox groupBox14 = this.grpSourceDB;
		size = new System.Drawing.Size(1006, 61);
		groupBox14.Size = size;
		this.grpSourceDB.TabIndex = 14;
		this.grpSourceDB.TabStop = false;
		this.grpSourceDB.Text = "Source Database";
		this.txtServerNameSrc.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.txtServerNameSrc.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.txtServerNameSrc.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.txtServerNameSrc;
		location = new System.Drawing.Point(9, 30);
		comboBox5.Location = location;
		this.txtServerNameSrc.Name = "txtServerNameSrc";
		System.Windows.Forms.ComboBox comboBox6 = this.txtServerNameSrc;
		size = new System.Drawing.Size(210, 21);
		comboBox6.Size = size;
		this.txtServerNameSrc.TabIndex = 10;
		System.Windows.Forms.Button button11 = this.btnUseLocalSrc;
		location = new System.Drawing.Point(700, 16);
		button11.Location = location;
		this.btnUseLocalSrc.Name = "btnUseLocalSrc";
		System.Windows.Forms.Button button12 = this.btnUseLocalSrc;
		size = new System.Drawing.Size(75, 38);
		button12.Size = size;
		this.btnUseLocalSrc.TabIndex = 9;
		this.btnUseLocalSrc.Text = "Use Local Databse";
		this.btnUseLocalSrc.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnTestSrc;
		location = new System.Drawing.Point(619, 16);
		button13.Location = location;
		this.btnTestSrc.Name = "btnTestSrc";
		System.Windows.Forms.Button button14 = this.btnTestSrc;
		size = new System.Drawing.Size(75, 38);
		button14.Size = size;
		this.btnTestSrc.TabIndex = 8;
		this.btnTestSrc.Text = "Test Connection";
		this.btnTestSrc.UseVisualStyleBackColor = true;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label10;
		location = new System.Drawing.Point(484, 16);
		label19.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label20 = this.Label10;
		size = new System.Drawing.Size(87, 13);
		label20.Size = size;
		this.Label10.TabIndex = 6;
		this.Label10.Text = "Database Name:";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label11;
		location = new System.Drawing.Point(353, 16);
		label21.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label22 = this.Label11;
		size = new System.Drawing.Size(56, 13);
		label22.Size = size;
		this.Label11.TabIndex = 4;
		this.Label11.Text = "Password:";
		System.Windows.Forms.TextBox textBox11 = this.txtDBNameSrc;
		location = new System.Drawing.Point(487, 31);
		textBox11.Location = location;
		this.txtDBNameSrc.Name = "txtDBNameSrc";
		System.Windows.Forms.TextBox textBox12 = this.txtDBNameSrc;
		size = new System.Drawing.Size(125, 20);
		textBox12.Size = size;
		this.txtDBNameSrc.TabIndex = 7;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label12;
		location = new System.Drawing.Point(222, 16);
		label23.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label24 = this.Label12;
		size = new System.Drawing.Size(32, 13);
		label24.Size = size;
		this.Label12.TabIndex = 2;
		this.Label12.Text = "User:";
		System.Windows.Forms.TextBox textBox13 = this.txtPasswordSrc;
		location = new System.Drawing.Point(356, 31);
		textBox13.Location = location;
		this.txtPasswordSrc.Name = "txtPasswordSrc";
		this.txtPasswordSrc.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox14 = this.txtPasswordSrc;
		size = new System.Drawing.Size(125, 20);
		textBox14.Size = size;
		this.txtPasswordSrc.TabIndex = 5;
		System.Windows.Forms.TextBox textBox15 = this.txtUserSrc;
		location = new System.Drawing.Point(225, 31);
		textBox15.Location = location;
		this.txtUserSrc.Name = "txtUserSrc";
		System.Windows.Forms.TextBox textBox16 = this.txtUserSrc;
		size = new System.Drawing.Size(125, 20);
		textBox16.Size = size;
		this.txtUserSrc.TabIndex = 3;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label13;
		location = new System.Drawing.Point(6, 16);
		label25.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label26 = this.Label13;
		size = new System.Drawing.Size(72, 13);
		label26.Size = size;
		this.Label13.TabIndex = 0;
		this.Label13.Text = "Server Name:";
		this.LinkLabel1.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.LinkLabel1;
		location = new System.Drawing.Point(899, 46);
		linkLabel.Location = location;
		this.LinkLabel1.Name = "LinkLabel1";
		System.Windows.Forms.LinkLabel linkLabel2 = this.LinkLabel1;
		size = new System.Drawing.Size(101, 13);
		linkLabel2.Size = size;
		this.LinkLabel1.TabIndex = 15;
		this.LinkLabel1.TabStop = true;
		this.LinkLabel1.Text = "Change Connection";
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.AutoSize = true;
		this.lblTitle.BackColor = System.Drawing.Color.Transparent;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label27 = this.lblTitle;
		location = new System.Drawing.Point(17, 9);
		label27.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label28 = this.lblTitle;
		size = new System.Drawing.Size(199, 24);
		label28.Size = size;
		this.lblTitle.TabIndex = 20;
		this.lblTitle.Tag = "";
		this.lblTitle.Text = "Sales Transfer Utility";
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(12, 114);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(777, 420);
		panel2.Size = size;
		this.Panel1.TabIndex = 21;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 605);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.lblTitle);
		this.Controls.Add(this.grpSourceDB);
		this.Controls.Add(this.LinkLabel1);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.grdEmail);
		this.Controls.Add(this.GroupBox4);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.btnTransfer);
		this.Controls.Add(this.btnSearch);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GroupBox5);
		this.Controls.Add(this.grpProgressBar);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "TransferInvoices";
		this.Text = "Upload sales to other database";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdEmail).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.grpProgressBar.ResumeLayout(false);
		this.grpSourceDB.ResumeLayout(false);
		this.grpSourceDB.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		GetAllRecords();
	}

	private void TransferInvoices_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void TransferInvoices_KeyDown(object sender, KeyEventArgs e)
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
				Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Upload Sales to other Databse");
				ModUtlVariables.gblnShowHelp = true;
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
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

	private void TransferInvoices_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name.ToString());
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			btnTransfer.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
	}

	private void btnTest_Click(object sender, EventArgs e)
	{
		Con = "Data Source=" + txtServerName.Text.ToString() + ";Initial Catalog=" + txtDbName.Text.ToString() + ";User ID=" + txtUser.Text.ToString() + ";Password=" + txtPassword.Text.ToString() + "";
		if (!IsValidate())
		{
			return;
		}
		SqlConnection sqlConnection = new SqlConnection(Con);
		try
		{
			sqlConnection.Open();
			if (sqlConnection.State == ConnectionState.Open)
			{
				Interaction.MsgBox("Test connection succeeded");
				sqlConnection.Close();
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox("An error has occured while connecting database, please check your connection information.\n\n" + ex2.Message, MsgBoxStyle.Critical);
			btnTransfer.Enabled = false;
			ProjectData.ClearProjectError();
		}
	}

	private void btnTransfer_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (!IsValidate())
				{
					return;
				}
				if (grdEmail.GetCheckedRows().Length > 0)
				{
					btnTransfer.Enabled = false;
					btnSearch.Enabled = false;
					btnExit.Enabled = false;
					Cursor = Cursors.WaitCursor;
					grdEmail.RootTable.Columns["Transfer Status"].Visible = true;
					ProgressBar1.Maximum = grdEmail.GetCheckedRows().Length;
					grpProgressBar.BringToFront();
					grpProgressBar.Visible = true;
					SqlConnection sqlConnection = new SqlConnection(ConSrc);
					SqlConnection sqlConnection2 = new SqlConnection(Con);
					bool flag = false;
					GridEXRow[] checkedRows = grdEmail.GetCheckedRows();
					foreach (GridEXRow gridEXRow in checkedRows)
					{
						Id = (int)Math.Round(Conversion.Val(gridEXRow.Cells[0].Text.ToString()));
						TransType = gridEXRow.Cells[4].Text.ToString();
						gridEXRow.BeginEdit();
						try
						{
							if (Save())
							{
								gridEXRow.Cells["Transfer Status"].Value = "Transfered successfully";
							}
							string empty = string.Empty;
							empty = " insert into tblSalesTransferHistory (transferDate,ShopId,SalesId,SourceDB, DestinationDB) values('" + Conversions.ToString(DateTime.Now) + "'," + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ," + Conversions.ToString(Id) + " , '" + sqlConnection.DataSource.ToString().ToUpper() + "-" + sqlConnection.Database.ToString().ToUpper() + "', '" + sqlConnection2.DataSource.ToString().ToUpper() + "-" + sqlConnection2.Database.ToString().ToUpper() + "') ";
							SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
							saleAndReturnDAL.AddTransferHistory(empty, ConSrc);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							flag = true;
							gridEXRow.Cells["Transfer Status"].Value = ex2.Message;
							ProjectData.ClearProjectError();
						}
						gridEXRow.EndEdit();
						grdEmail.UpdateData();
						grdEmail.MoveTo(gridEXRow.Position);
						if (ProgressBar1.Maximum > ProgressBar1.Value)
						{
							ProgressBar1.Value += 1;
						}
						Application.DoEvents();
						Cursor = Cursors.WaitCursor;
					}
					grpProgressBar.Visible = false;
					grpProgressBar.SendToBack();
					ProgressBar1.Value = 0;
					if (!flag)
					{
						Interaction.MsgBox("Transferred sucessfully", MsgBoxStyle.Information);
					}
				}
				else
				{
					Interaction.MsgBox("Please select records", MsgBoxStyle.Critical);
				}
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				btnExit.Enabled = true;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (!btnExit.Enabled)
				{
					btnExit.Enabled = true;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor = Cursors.Default;
			}
		}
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
			btnSearch.Enabled = false;
			btnTransfer.Enabled = false;
			if (mobjControlList["btnSearch"] == null)
			{
				btnSearch.Enabled = false;
			}
			else
			{
				btnSearch.Enabled = true;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Src", TextCompare: false) != 0)
			{
				if (mobjControlList["btnTransfer"] == null)
				{
					btnTransfer.Enabled = false;
				}
				else
				{
					btnTransfer.Enabled = true;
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
		DataTable dataTable = new DataTable();
		DAL.DALReports dALReports = new DAL.DALReports();
		dataTable = dALReports.GetDataTable("select distinct pos_code from tblsales");
		DataRow dataRow = dataTable.NewRow();
		dataRow[0] = "< All Pos >";
		dataTable.Rows.InsertAt(dataRow, 0);
		ComboBox1.DataSource = dataTable;
		ComboBox1.DisplayMember = dataTable.Columns[0].ColumnName.ToString();
		dataTable = GetNetworkServerList();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		txtServerNameSrc.DisplayMember = "Column1";
		txtServerNameSrc.ValueMember = "Column1";
		txtServerNameSrc.DataSource = dataTable;
		txtServerName.DisplayMember = "Column1";
		txtServerName.ValueMember = "Column1";
		txtServerName.DataSource = dataTable;
		txtUser.Text = "sa";
		txtDbName.Text = sqlConnection.Database;
		txtUserSrc.Text = "sa";
		txtDBNameSrc.Text = sqlConnection.Database;
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				DAL.DALReports dALReports = new DAL.DALReports();
				dataTable = dALReports.GetDataTable("select * from tblSales where sale_id=" + Conversions.ToString(Id));
				mobjModel = new SaleAndReturn();
				SaleAndReturn saleAndReturn = mobjModel;
				saleAndReturn.SaleID = 0;
				saleAndReturn.POSInvoiceNo = string.Empty;
				saleAndReturn.Shop.ShopID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["shop_id"].ToString()));
				saleAndReturn.SaleDateTime = Conversions.ToDate(dataTable.Rows[0]["sale_date"].ToString());
				saleAndReturn.Customer.MemberID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["member_id"].ToString()));
				saleAndReturn.Customer.MemberName = dataTable.Rows[0]["Cust_name"].ToString();
				saleAndReturn.GrossTotal = Conversion.Val(dataTable.Rows[0]["Gt_Amount"].ToString());
				saleAndReturn.MarketingDiscount = Conversion.Val(dataTable.Rows[0]["Mark_Discount"].ToString());
				saleAndReturn.AdjustmentAmount = Conversion.Val(dataTable.Rows[0]["Adjustment_Amount"].ToString());
				saleAndReturn.VATAmount = Conversion.Val(dataTable.Rows[0]["Vat"].ToString());
				saleAndReturn.CreditCard.CreditCardID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["credit_card_id"].ToString()));
				saleAndReturn.NetTotal = Conversion.Val(dataTable.Rows[0]["nt_amount"].ToString());
				saleAndReturn.UserInfo.UserID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["user_id"].ToString()));
				saleAndReturn.UserInfo.POSCode = dataTable.Rows[0]["pos_code"].ToString();
				saleAndReturn.HoldingSaleID = 0;
				saleAndReturn.Employee.ShopEmployeeID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["employee_id"].ToString()));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TransType, "Cash Sales", TextCompare: false) == 0)
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Cash;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TransType, "Credit Card", TextCompare: false) == 0)
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.CreditCard;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TransType, "Credit Sales", TextCompare: false) == 0)
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Credit;
				}
				else
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Mixed;
				}
				saleAndReturn.BalanceAmount = Conversion.Val(dataTable.Rows[0]["cust_bal"].ToString());
				saleAndReturn.CreditCardAmount = Conversion.Val(dataTable.Rows[0]["card_amt"].ToString());
				saleAndReturn.CashAmount = Conversion.Val(dataTable.Rows[0]["cust_cash"].ToString());
				saleAndReturn.Comments = dataTable.Rows[0]["adjustment_comments"].ToString();
				saleAndReturn.ActivityLog.LogGroup = "Shop Activities";
				saleAndReturn.ActivityLog.ScreenTitle = "Sales and Return";
				saleAndReturn.ActivityLog.UserID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["user_id"].ToString()));
				saleAndReturn.ActivityLog.ShopID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["shop_id"].ToString()));
				saleAndReturn.ActivityLog.Source = "Sale Transfer Util.";
				saleAndReturn.CustomerShopID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["membershopid"].ToString()));
				saleAndReturn.NoOfCopies = 0;
				DataTable dataTable2 = dALReports.GetDataTable("select * from tblSalesLineItems where sale_id=" + Conversions.ToString(Id) + " and shop_id=" + Conversions.ToString(saleAndReturn.ActivityLog.ShopID));
				foreach (DataRow row in dataTable2.Rows)
				{
					SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(0, (int)Math.Round(Conversion.Val(row["product_item_id"].ToString())), Conversion.Val(row["Qty"].ToString()), Conversion.Val(row["Unit_Price"].ToString()), Conversion.Val(row["Taged_Price"].ToString()));
					double num = 0.0;
					SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
					num = 0.0;
					saleAndReturnItems2.ProductUnitDiscount = Conversion.Val(row["product_discount_amount"].ToString());
					saleAndReturnItems2.VATValue = Conversion.Val(row["pro_vat"].ToString());
					saleAndReturnItems2.AvgCost = Conversion.Val(row["avg_cost"].ToString());
					saleAndReturnItems2.ProductDiscountID = Conversion.Val(row["discount_id"].ToString());
					saleAndReturnItems2.CustomerDiscountPerUnit = Conversion.Val(row["mem_discount_amount"].ToString());
					saleAndReturnItems2.MarketingDiscountOnProduct = Conversion.Val(row["product_mkt_discount"].ToString());
					saleAndReturnItems2.AdjustmentOnProduct = Conversion.Val(row["product_adj_discount"].ToString());
					saleAndReturnItems2.ProductBatchNo = row["product_batch_no"].ToString();
					saleAndReturnItems2.Con_Factor = Conversion.Val(row["pro_weight"].ToString());
					saleAndReturnItems2 = null;
					if (saleAndReturnItems.Qty != 0.0)
					{
						saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
					}
				}
				DataTable dataTable3 = dALReports.GetDataTable("select * from tblsalescashtenders where saleid=" + Conversions.ToString(Id) + " and shopid=" + Conversions.ToString(saleAndReturn.ActivityLog.ShopID));
				foreach (DataRow row2 in dataTable3.Rows)
				{
					TenderPaymentDetails tenderPaymentDetails = new TenderPaymentDetails();
					TenderPaymentDetails tenderPaymentDetails2 = tenderPaymentDetails;
					tenderPaymentDetails2.TenderId = (int)Math.Round(Conversion.Val(dataTable3.Rows[0]["TenderID"].ToString()));
					tenderPaymentDetails2.RefNo = dataTable3.Rows[0]["RefNo"].ToString();
					tenderPaymentDetails2.TenderAmount = Conversion.Val(dataTable3.Rows[0]["TenderAmount"].ToString());
					tenderPaymentDetails2.ShopId = (int)Math.Round(Conversion.Val(dataTable3.Rows[0]["ShopID"].ToString()));
					tenderPaymentDetails2.SaleId = (int)Math.Round(Conversion.Val(dataTable3.Rows[0]["SaleID"].ToString()));
					tenderPaymentDetails2 = null;
					if (tenderPaymentDetails != null)
					{
						saleAndReturn.ListOfTenderPaymentDetails.Add(tenderPaymentDetails);
					}
				}
				saleAndReturn = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		DataTable dataTable = new DataTable();
		string empty = string.Empty;
		Cursor = Cursors.WaitCursor;
		empty = "select * from (select *, (CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS MOP, '' as [Transfer Status] from tblSales where 1=1 ";
		empty = (chkTransfered.Checked ? (empty + " and sale_id in (select salesid from tblSalesTransferHistory) ") : (empty + " and sale_id not in (select salesid from tblSalesTransferHistory) "));
		if (DateTimePicker1.Checked)
		{
			empty = empty + " and sale_date >= '" + Conversions.ToString(DateTimePicker1.Value.Date) + " 00:00:00'";
		}
		if (DateTimePicker2.Checked)
		{
			empty = empty + " and sale_date <= '" + Conversions.ToString(DateTimePicker2.Value.Date) + " 23:59:59'";
		}
		if (TextBox1.Text.Length > 0)
		{
			empty = empty + " and sale_id >= '" + Conversions.ToString(Conversion.Val(TextBox1.Text)) + "'";
		}
		if (TextBox2.Text.Length > 0)
		{
			empty = empty + " and sale_id <= '" + Conversions.ToString(Conversion.Val(TextBox2.Text)) + "'";
		}
		if (ComboBox1.SelectedIndex > 0)
		{
			empty = empty + " and pos_code = '" + ComboBox1.Text.ToString() + "'";
		}
		empty += ") Sales where 1=1 ";
		if (!chkMix.Checked)
		{
			empty += " and not MOP='Cash and CC' ";
		}
		if (!chkCredit.Checked)
		{
			empty += " and not MOP='Credit Sales' ";
		}
		if (!chkCC.Checked)
		{
			empty += " and not MOP='Credit Card' ";
		}
		if (!chkCash.Checked)
		{
			empty += " and not MOP='Cash Sales' ";
		}
		empty += " order by 1 ";
		dataTable = GetDataTable(empty);
		grdEmail.DataSource = dataTable;
		grdEmail.RootTable.Columns["Transfer Status"].Visible = false;
		Cursor = Cursors.Default;
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public DataTable GetDataTable(string strSql, SqlConnection ConStr = null)
	{
		SqlCommand sqlCommand = new SqlCommand(strSql);
		sqlCommand.CommandType = CommandType.Text;
		SqlConnection sqlConnection = new SqlConnection(ConSrc);
		try
		{
			sqlCommand.CommandTimeout = 9000;
			sqlCommand.Connection = sqlConnection;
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
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
				sqlConnection.Dispose();
			}
		}
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Src", TextCompare: false) == 0)
		{
			if (txtServerNameSrc.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select server name.");
				txtServerNameSrc.Focus();
				return false;
			}
			if (txtUserSrc.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter user name.");
				txtUserSrc.Focus();
				return false;
			}
			if (txtPasswordSrc.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter password.");
				txtPasswordSrc.Focus();
				return false;
			}
			if (txtDBNameSrc.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter database name.");
				txtDBNameSrc.Focus();
				return false;
			}
			return true;
		}
		SqlConnection sqlConnection = new SqlConnection(ConSrc);
		SqlConnection sqlConnection2 = new SqlConnection(Con);
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "DestLocal", TextCompare: false) != 0)
		{
			if (txtServerName.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select server name.");
				txtServerName.Focus();
				return false;
			}
			if (txtUser.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter user name.");
				txtUser.Focus();
				return false;
			}
			if (txtPassword.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter password.");
				txtPassword.Focus();
				return false;
			}
			if (txtDbName.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter database name.");
				txtDbName.Focus();
				return false;
			}
		}
		else
		{
			txtDbName.Text = sqlConnection2.Database;
			txtServerName.Text = sqlConnection2.DataSource;
			txtUser.Text = "sa";
		}
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection.DataSource.ToString().ToUpper(), sqlConnection2.DataSource.ToString().ToUpper(), TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection.Database.ToString().ToUpper(), sqlConnection2.Database.ToString().ToUpper(), TextCompare: false) == 0) ? true : false)
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Please select different database, you can't transfer invoices to same database.");
			txtDbName.Focus();
			return false;
		}
		if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.DataSource.ToString().ToUpper(), global::Utility.Utility.GetSystemConfigurationValue("PublisherName").ToString().ToUpper(), TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Replicated shop can't transfer to its Publisher");
			return false;
		}
		return true;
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
		try
		{
			string strMsgIfPhyAuditExists = "";
			FillModel();
			SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
			string con = Con;
			saleAndReturnDAL.Add(mobjModel, global::Utility.Utility.EnumActions.Save, ref strMsgIfPhyAuditExists, con);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnUseLocalSrc_Click(object sender, EventArgs e)
	{
		ConSrc = SQLHelper.CON_STR.ToString();
		grpSourceDB.Visible = false;
		GroupBox5.Enabled = true;
		btnUseLocal.Enabled = false;
	}

	private void btnTestSrc_Click(object sender, EventArgs e)
	{
		if (!IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "Src"))
		{
			return;
		}
		ConSrc = "Data Source=" + txtServerNameSrc.Text.ToString() + ";Initial Catalog=" + txtDBNameSrc.Text.ToString() + ";User ID=" + txtUserSrc.Text.ToString() + ";Password=" + txtPasswordSrc.Text.ToString() + "";
		SqlConnection sqlConnection = new SqlConnection(ConSrc);
		try
		{
			sqlConnection.Open();
			if (sqlConnection.State == ConnectionState.Open)
			{
				Interaction.MsgBox("Test connection succeeded");
				sqlConnection.Close();
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.New, "Src");
			grpSourceDB.Visible = false;
			GroupBox5.Enabled = true;
			btnUseLocal.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox("An error has occured while connecting database, please check your connection information.\n\n" + ex2.Message, MsgBoxStyle.Critical);
			btnTransfer.Enabled = false;
			ProjectData.ClearProjectError();
		}
	}

	private void btnUseLocal_Click(object sender, EventArgs e)
	{
		Con = SQLHelper.CON_STR.ToString();
		if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "DestLocal"))
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
	}

	private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GroupBox5.Enabled = false;
		grpSourceDB.Visible = true;
		btnTransfer.Enabled = false;
		btnUseLocal.Enabled = false;
		txtServerNameSrc.Focus();
		grdEmail.DataSource = null;
	}

	private DataTable GetNetworkServerList()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		Server server = new Server(new ServerConnection(sqlConnection));
		string sqlCommand = "sp_configure 'show advanced options', 1";
		server.ConnectionContext.ExecuteNonQuery(sqlCommand);
		sqlCommand = "RECONFIGURE";
		server.ConnectionContext.ExecuteNonQuery(sqlCommand);
		sqlCommand = "sp_configure 'xp_cmdshell', 1";
		server.ConnectionContext.ExecuteNonQuery(sqlCommand);
		sqlCommand = "RECONFIGURE";
		server.ConnectionContext.ExecuteNonQuery(sqlCommand);
		sqlCommand = "SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ListLocalServers]') AND type in (N'P', N'PC')";
		DataRow dataRow = new DALReports().ReturnDataRow(sqlCommand);
		if (dataRow == null)
		{
			sqlCommand = "CREATE PROCEDURE dbo.ListLocalServers \n";
			sqlCommand += "AS\n";
			sqlCommand += "BEGIN\n";
			sqlCommand += "    SET NOCOUNT ON\n";
			sqlCommand += "    CREATE TABLE #servers(sname VARCHAR(255))\n";
			sqlCommand += "    INSERT #servers EXEC master..XP_CMDShell 'OSQL -L'\n";
			sqlCommand += "   -- play with ISQL -L too, results differ slightly\n";
			sqlCommand += "    DELETE #servers WHERE sname='Servers:'\n";
			sqlCommand += "    SELECT LTRIM(sname) FROM #servers WHERE sname != 'NULL'\n";
			sqlCommand += "    DROP TABLE #servers\n";
			sqlCommand += "End";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, sqlCommand, null);
		}
		sqlCommand = "Exec ListLocalServers";
		DataTable dataTable = new DALReports().GetDataTable(sqlCommand);
		DataRow dataRow2 = dataTable.NewRow();
		dataRow2[0] = ModUtlVariables.gstrComboZeroIndexString;
		dataTable.Rows.InsertAt(dataRow2, 0);
		return dataTable;
	}
}
