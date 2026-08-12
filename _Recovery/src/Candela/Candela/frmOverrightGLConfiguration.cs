using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmOverrightGLConfiguration : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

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

	[AccessedThroughProperty("btnOverrightGLConfig")]
	private Button _btnOverrightGLConfig;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("txtDatabaseName")]
	private TextBox _txtDatabaseName;

	[AccessedThroughProperty("LblDatabase")]
	private Label _LblDatabase;

	[AccessedThroughProperty("txtPublisher")]
	private TextBox _txtPublisher;

	[AccessedThroughProperty("txtPublicationName")]
	private TextBox _txtPublicationName;

	[AccessedThroughProperty("lblPublicationName")]
	private Label _lblPublicationName;

	[AccessedThroughProperty("lblConnect")]
	private Label _lblConnect;

	[AccessedThroughProperty("MtxtIP1")]
	private MaskedTextBox _MtxtIP1;

	[AccessedThroughProperty("grpBoxOverwrite")]
	private GroupBox _grpBoxOverwrite;

	[AccessedThroughProperty("lblShopReIndex")]
	private Label _lblShopReIndex;

	[AccessedThroughProperty("btnCancelReIndex")]
	private Button _btnCancelReIndex;

	[AccessedThroughProperty("btnoverwrite")]
	private Button _btnoverwrite;

	[AccessedThroughProperty("txtpass")]
	private TextBox _txtpass;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	private string SQLPASSWORD;

	private bool bConnected;

	private const string SQLUSERID = "sa";

	private NameValueCollection mobjControlList;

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
			_grpBox_RemoteLoginInfo = value;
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
			_txt_R_Password = value;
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
			_txtUserName = value;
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
			_lbl1 = value;
		}
	}

	internal virtual Button btnOverrightGLConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOverrightGLConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOverrightGLConfig_Click;
			if (_btnOverrightGLConfig != null)
			{
				_btnOverrightGLConfig.Click -= value2;
			}
			_btnOverrightGLConfig = value;
			if (_btnOverrightGLConfig != null)
			{
				_btnOverrightGLConfig.Click += value2;
			}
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
			_MtxtIP1 = value;
		}
	}

	internal virtual GroupBox grpBoxOverwrite
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxOverwrite;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxOverwrite = value;
		}
	}

	internal virtual Label lblShopReIndex
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopReIndex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopReIndex = value;
		}
	}

	internal virtual Button btnCancelReIndex
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelReIndex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelReIndex_Click;
			if (_btnCancelReIndex != null)
			{
				_btnCancelReIndex.Click -= value2;
			}
			_btnCancelReIndex = value;
			if (_btnCancelReIndex != null)
			{
				_btnCancelReIndex.Click += value2;
			}
		}
	}

	internal virtual Button btnoverwrite
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnoverwrite;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnoverwrite_Click;
			if (_btnoverwrite != null)
			{
				_btnoverwrite.Click -= value2;
			}
			_btnoverwrite = value;
			if (_btnoverwrite != null)
			{
				_btnoverwrite.Click += value2;
			}
		}
	}

	internal virtual TextBox txtpass
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtpass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtpass_KeyDown;
			if (_txtpass != null)
			{
				_txtpass.KeyDown -= value2;
			}
			_txtpass = value;
			if (_txtpass != null)
			{
				_txtpass.KeyDown += value2;
			}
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

	[DebuggerNonUserCode]
	public frmOverrightGLConfiguration()
	{
		base.KeyDown += frmOverrightGLConfiguration_KeyDown;
		base.Load += frmOverrightGLConfiguration_Load;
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblTitle = new System.Windows.Forms.Label();
		this.MtxtIP1 = new System.Windows.Forms.MaskedTextBox();
		this.grpBoxOverwrite = new System.Windows.Forms.GroupBox();
		this.lblShopReIndex = new System.Windows.Forms.Label();
		this.btnCancelReIndex = new System.Windows.Forms.Button();
		this.btnoverwrite = new System.Windows.Forms.Button();
		this.txtpass = new System.Windows.Forms.TextBox();
		this.lblPassword = new System.Windows.Forms.Label();
		this.lblConnect = new System.Windows.Forms.Label();
		this.txtPublicationName = new System.Windows.Forms.TextBox();
		this.lblPublicationName = new System.Windows.Forms.Label();
		this.txtPublisher = new System.Windows.Forms.TextBox();
		this.txtDatabaseName = new System.Windows.Forms.TextBox();
		this.LblDatabase = new System.Windows.Forms.Label();
		this.btnOverrightGLConfig = new System.Windows.Forms.Button();
		this.grpBox_RemoteLoginInfo = new System.Windows.Forms.GroupBox();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.txt_R_Password = new System.Windows.Forms.Label();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.lbl1 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmdConnect = new System.Windows.Forms.Button();
		this.txtServerName = new System.Windows.Forms.TextBox();
		this.lblServer = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox1.SuspendLayout();
		this.grpBoxOverwrite.SuspendLayout();
		this.grpBox_RemoteLoginInfo.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.lblTitle);
		this.GroupBox1.Controls.Add(this.grpBoxOverwrite);
		this.GroupBox1.Controls.Add(this.txtPublicationName);
		this.GroupBox1.Controls.Add(this.lblPublicationName);
		this.GroupBox1.Controls.Add(this.grpBox_RemoteLoginInfo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(4, 4);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(1004, 535);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(4, 120);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(92, 13);
		label2.Size = size;
		this.Label2.TabIndex = 53;
		this.Label2.Text = "Server IP Address";
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.lblTitle;
		location = new System.Drawing.Point(5, 11);
		label3.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label4 = this.lblTitle;
		size = new System.Drawing.Size(443, 24);
		label4.Size = size;
		this.lblTitle.TabIndex = 0;
		this.lblTitle.Text = "Overwrite GL Configuration";
		this.MtxtIP1.BackColor = System.Drawing.SystemColors.Control;
		this.MtxtIP1.Enabled = false;
		System.Windows.Forms.MaskedTextBox mtxtIP = this.MtxtIP1;
		location = new System.Drawing.Point(162, 115);
		mtxtIP.Location = location;
		System.Windows.Forms.MaskedTextBox mtxtIP2 = this.MtxtIP1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		mtxtIP2.Margin = margin;
		this.MtxtIP1.Name = "MtxtIP1";
		System.Windows.Forms.MaskedTextBox mtxtIP3 = this.MtxtIP1;
		size = new System.Drawing.Size(200, 20);
		mtxtIP3.Size = size;
		this.MtxtIP1.TabIndex = 9;
		this.MtxtIP1.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
		this.grpBoxOverwrite.Controls.Add(this.lblShopReIndex);
		this.grpBoxOverwrite.Controls.Add(this.btnCancelReIndex);
		this.grpBoxOverwrite.Controls.Add(this.btnoverwrite);
		this.grpBoxOverwrite.Controls.Add(this.txtpass);
		this.grpBoxOverwrite.Controls.Add(this.lblPassword);
		System.Windows.Forms.GroupBox groupBox3 = this.grpBoxOverwrite;
		location = new System.Drawing.Point(447, 283);
		groupBox3.Location = location;
		this.grpBoxOverwrite.Name = "grpBoxOverwrite";
		System.Windows.Forms.GroupBox groupBox4 = this.grpBoxOverwrite;
		size = new System.Drawing.Size(249, 83);
		groupBox4.Size = size;
		this.grpBoxOverwrite.TabIndex = 26;
		this.grpBoxOverwrite.TabStop = false;
		this.grpBoxOverwrite.Visible = false;
		this.lblShopReIndex.AutoSize = true;
		this.lblShopReIndex.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblShopReIndex;
		location = new System.Drawing.Point(6, 3);
		label5.Location = location;
		this.lblShopReIndex.Name = "lblShopReIndex";
		System.Windows.Forms.Label label6 = this.lblShopReIndex;
		size = new System.Drawing.Size(179, 17);
		label6.Size = size;
		this.lblShopReIndex.TabIndex = 1;
		this.lblShopReIndex.Text = "Overwrite Configuration";
		System.Windows.Forms.Button button = this.btnCancelReIndex;
		location = new System.Drawing.Point(173, 54);
		button.Location = location;
		this.btnCancelReIndex.Name = "btnCancelReIndex";
		System.Windows.Forms.Button button2 = this.btnCancelReIndex;
		size = new System.Drawing.Size(70, 23);
		button2.Size = size;
		this.btnCancelReIndex.TabIndex = 20;
		this.btnCancelReIndex.Text = "Cancel";
		this.btnCancelReIndex.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnoverwrite;
		location = new System.Drawing.Point(94, 54);
		button3.Location = location;
		this.btnoverwrite.Name = "btnoverwrite";
		System.Windows.Forms.Button button4 = this.btnoverwrite;
		size = new System.Drawing.Size(70, 23);
		button4.Size = size;
		this.btnoverwrite.TabIndex = 19;
		this.btnoverwrite.Text = "Ok";
		this.btnoverwrite.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtpass;
		location = new System.Drawing.Point(94, 30);
		textBox.Location = location;
		this.txtpass.Name = "txtpass";
		this.txtpass.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox2 = this.txtpass;
		size = new System.Drawing.Size(149, 20);
		textBox2.Size = size;
		this.txtpass.TabIndex = 18;
		this.lblPassword.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblPassword;
		location = new System.Drawing.Point(7, 31);
		label7.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label8 = this.lblPassword;
		size = new System.Drawing.Size(81, 13);
		label8.Size = size;
		this.lblPassword.TabIndex = 2;
		this.lblPassword.Text = "Enter Password";
		this.lblConnect.AutoSize = true;
		this.lblConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblConnect.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label9 = this.lblConnect;
		location = new System.Drawing.Point(8, 157);
		label9.Location = location;
		this.lblConnect.Name = "lblConnect";
		System.Windows.Forms.Label label10 = this.lblConnect;
		size = new System.Drawing.Size(129, 20);
		label10.Size = size;
		this.lblConnect.TabIndex = 24;
		this.lblConnect.Text = "Not Connected";
		System.Windows.Forms.TextBox textBox3 = this.txtPublicationName;
		location = new System.Drawing.Point(112, 292);
		textBox3.Location = location;
		this.txtPublicationName.Name = "txtPublicationName";
		this.txtPublicationName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtPublicationName;
		size = new System.Drawing.Size(117, 20);
		textBox4.Size = size;
		this.txtPublicationName.TabIndex = 22;
		this.txtPublicationName.TabStop = false;
		this.txtPublicationName.Visible = false;
		this.lblPublicationName.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblPublicationName;
		location = new System.Drawing.Point(25, 295);
		label11.Location = location;
		this.lblPublicationName.Name = "lblPublicationName";
		System.Windows.Forms.Label label12 = this.lblPublicationName;
		size = new System.Drawing.Size(90, 13);
		label12.Size = size;
		this.lblPublicationName.TabIndex = 21;
		this.lblPublicationName.Text = "Publication Name";
		this.lblPublicationName.Visible = false;
		System.Windows.Forms.TextBox textBox5 = this.txtPublisher;
		location = new System.Drawing.Point(161, 49);
		textBox5.Location = location;
		this.txtPublisher.Name = "txtPublisher";
		this.txtPublisher.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtPublisher;
		size = new System.Drawing.Size(201, 20);
		textBox6.Size = size;
		this.txtPublisher.TabIndex = 3;
		this.txtPublisher.TabStop = false;
		System.Windows.Forms.TextBox textBox7 = this.txtDatabaseName;
		location = new System.Drawing.Point(162, 81);
		textBox7.Location = location;
		this.txtDatabaseName.Name = "txtDatabaseName";
		this.txtDatabaseName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtDatabaseName;
		size = new System.Drawing.Size(200, 20);
		textBox8.Size = size;
		this.txtDatabaseName.TabIndex = 5;
		this.txtDatabaseName.TabStop = false;
		this.LblDatabase.AutoSize = true;
		this.LblDatabase.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lblDatabase = this.LblDatabase;
		location = new System.Drawing.Point(4, 84);
		lblDatabase.Location = location;
		this.LblDatabase.Name = "LblDatabase";
		System.Windows.Forms.Label lblDatabase2 = this.LblDatabase;
		size = new System.Drawing.Size(53, 13);
		lblDatabase2.Size = size;
		this.LblDatabase.TabIndex = 4;
		this.LblDatabase.Text = "Database";
		this.btnOverrightGLConfig.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnOverrightGLConfig;
		location = new System.Drawing.Point(207, 152);
		button5.Location = location;
		this.btnOverrightGLConfig.Name = "btnOverrightGLConfig";
		System.Windows.Forms.Button button6 = this.btnOverrightGLConfig;
		size = new System.Drawing.Size(155, 29);
		button6.Size = size;
		this.btnOverrightGLConfig.TabIndex = 17;
		this.btnOverrightGLConfig.Text = "Overwrite GL Configuration";
		this.btnOverrightGLConfig.UseVisualStyleBackColor = true;
		this.grpBox_RemoteLoginInfo.Controls.Add(this.txtPassword);
		this.grpBox_RemoteLoginInfo.Controls.Add(this.txt_R_Password);
		this.grpBox_RemoteLoginInfo.Controls.Add(this.txtUserName);
		this.grpBox_RemoteLoginInfo.Controls.Add(this.lbl1);
		System.Windows.Forms.GroupBox groupBox5 = this.grpBox_RemoteLoginInfo;
		location = new System.Drawing.Point(16, 264);
		groupBox5.Location = location;
		this.grpBox_RemoteLoginInfo.Name = "grpBox_RemoteLoginInfo";
		System.Windows.Forms.GroupBox groupBox6 = this.grpBox_RemoteLoginInfo;
		size = new System.Drawing.Size(374, 56);
		groupBox6.Size = size;
		this.grpBox_RemoteLoginInfo.TabIndex = 16;
		this.grpBox_RemoteLoginInfo.TabStop = false;
		this.grpBox_RemoteLoginInfo.Text = "Remote Login Information";
		this.grpBox_RemoteLoginInfo.Visible = false;
		System.Windows.Forms.TextBox textBox9 = this.txtPassword;
		location = new System.Drawing.Point(255, 19);
		textBox9.Location = location;
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox10 = this.txtPassword;
		size = new System.Drawing.Size(100, 20);
		textBox10.Size = size;
		this.txtPassword.TabIndex = 3;
		this.txt_R_Password.AutoSize = true;
		System.Windows.Forms.Label label13 = this.txt_R_Password;
		location = new System.Drawing.Point(197, 22);
		label13.Location = location;
		this.txt_R_Password.Name = "txt_R_Password";
		System.Windows.Forms.Label label14 = this.txt_R_Password;
		size = new System.Drawing.Size(59, 13);
		label14.Size = size;
		this.txt_R_Password.TabIndex = 2;
		this.txt_R_Password.Text = "Password :";
		System.Windows.Forms.TextBox textBox11 = this.txtUserName;
		location = new System.Drawing.Point(73, 19);
		textBox11.Location = location;
		this.txtUserName.Name = "txtUserName";
		System.Windows.Forms.TextBox textBox12 = this.txtUserName;
		size = new System.Drawing.Size(118, 20);
		textBox12.Size = size;
		this.txtUserName.TabIndex = 1;
		this.lbl1.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lbl1;
		location = new System.Drawing.Point(6, 22);
		label15.Location = location;
		this.lbl1.Name = "lbl1";
		System.Windows.Forms.Label label16 = this.lbl1;
		size = new System.Drawing.Size(66, 13);
		label16.Size = size;
		this.lbl1.TabIndex = 0;
		this.lbl1.Text = "User Name :";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label1;
		location = new System.Drawing.Point(4, 52);
		label17.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label18 = this.Label1;
		size = new System.Drawing.Size(81, 13);
		label18.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Publisher Name";
		System.Windows.Forms.Button button7 = this.cmdConnect;
		location = new System.Drawing.Point(367, 16);
		button7.Location = location;
		this.cmdConnect.Name = "cmdConnect";
		System.Windows.Forms.Button button8 = this.cmdConnect;
		size = new System.Drawing.Size(82, 23);
		button8.Size = size;
		this.cmdConnect.TabIndex = 6;
		this.cmdConnect.Text = "Connect";
		this.cmdConnect.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox13 = this.txtServerName;
		location = new System.Drawing.Point(161, 19);
		textBox13.Location = location;
		this.txtServerName.Name = "txtServerName";
		this.txtServerName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtServerName;
		size = new System.Drawing.Size(201, 20);
		textBox14.Size = size;
		this.txtServerName.TabIndex = 1;
		this.txtServerName.TabStop = false;
		this.lblServer.AutoSize = true;
		this.lblServer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.lblServer;
		location = new System.Drawing.Point(4, 23);
		label19.Location = location;
		this.lblServer.Name = "lblServer";
		System.Windows.Forms.Label label20 = this.lblServer;
		size = new System.Drawing.Size(38, 13);
		label20.Size = size;
		this.lblServer.TabIndex = 0;
		this.lblServer.Text = "Server";
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(962, 549);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnOverrightGLConfig);
		this.GroupBox2.Controls.Add(this.Label2);
		this.GroupBox2.Controls.Add(this.lblServer);
		this.GroupBox2.Controls.Add(this.lblConnect);
		this.GroupBox2.Controls.Add(this.txtServerName);
		this.GroupBox2.Controls.Add(this.MtxtIP1);
		this.GroupBox2.Controls.Add(this.cmdConnect);
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.Controls.Add(this.LblDatabase);
		this.GroupBox2.Controls.Add(this.txtDatabaseName);
		this.GroupBox2.Controls.Add(this.txtPublisher);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(9, 39);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(454, 199);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 603);
		this.ClientSize = size;
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.GroupBox1);
		this.KeyPreview = true;
		this.Name = "frmOverrightGLConfiguration";
		this.Text = "frmOverrightGLConfiguration";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpBoxOverwrite.ResumeLayout(false);
		this.grpBoxOverwrite.PerformLayout();
		this.grpBox_RemoteLoginInfo.ResumeLayout(false);
		this.grpBox_RemoteLoginInfo.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmOverrightGLConfiguration_KeyDown(object sender, KeyEventArgs e)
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

	private void frmOverrightGLConfiguration_Load(object sender, EventArgs e)
	{
		btnOverrightGLConfig.Enabled = false;
		txtServerName.Text = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
		txtDatabaseName.Text = ConfigurationManager.AppSettings["StrDBName"].ToString();
		txtPublisher.Text = GetPublisherName();
		txtPublicationName.Text = ModUtlVariables.gObjUserInfo.ShopInfo.ShopName;
		SQLPASSWORD = ConfigurationManager.AppSettings["StrPassword"].ToString();
		if (!SQLPASSWORD.Contains("lumensoft"))
		{
			SQLPASSWORD = global::Utility.Utility.SymmetricEncryption.Decrypt(SQLPASSWORD, "f");
		}
		lblServer.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point);
		lblConnect.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Bold, GraphicsUnit.Point);
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
		cmdConnect.Focus();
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

	private void cmdConnect_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(cmdConnect.Text, "Connect", TextCompare: false) == 0)
			{
				GetUserNamePass();
				cmdConnect.Enabled = false;
				string strServerName = txtServerName.Text;
				Cursor = Cursors.WaitCursor;
				bConnected = ConnectToServer(strServerName, "sa", SQLPASSWORD);
				if (bConnected)
				{
					lblConnect.ForeColor = Color.Green;
					lblConnect.Text = "Connected";
				}
				cmdConnect.Text = "Disconnect";
				cmdConnect.Enabled = true;
				Cursor = Cursors.Default;
				if (mobjControlList["btnOverrightGLConfig"] == null)
				{
					btnOverrightGLConfig.Enabled = false;
				}
				else
				{
					btnOverrightGLConfig.Enabled = true;
				}
			}
			else if (Operators.CompareString(cmdConnect.Text, "Disconnect", TextCompare: false) == 0 && bConnected)
			{
				lblConnect.ForeColor = Color.Red;
				lblConnect.Text = "Not Connected";
				cmdConnect.Enabled = true;
				cmdConnect.Text = "Connect";
				btnOverrightGLConfig.Enabled = false;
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
			ProjectData.ClearProjectError();
		}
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
					else if (string.Equals(sqlDataReader["Config_Name"].ToString(), "HoIPAddress", StringComparison.InvariantCultureIgnoreCase))
					{
						string text2 = sqlDataReader["Config_Value"].ToString().Trim();
						if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
						{
							string[] array2 = text2.Split('|');
							MtxtIP1.Text = array2[0].Trim();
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

	private void btnOverrightGLConfig_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(MtxtIP1.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrServerIPAddress"));
			}
			else if (MessageBox.Show("Are you sure to Overwrite Lightwave configuration?", "Configuration tranfer from HO to shop", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				txtPassword.Text = "";
				grpBoxOverwrite.Visible = true;
				AcceptButton = null;
				CancelButton = null;
				txtpass.Focus();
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

	private void btnoverwrite_Click(object sender, EventArgs e)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
		SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString());
		sqlConnection.Open();
		try
		{
			if (Operators.CompareString(txtpass.Text, "GLconfiguration", TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidPasswordTryAgain"));
				txtpass.Text = "";
				txtpass.Focus();
				return;
			}
			Application.DoEvents();
			Application.DoEvents();
			string empty = string.Empty;
			string text = "";
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			ModUtlGlobalFunctions.ShowProgressBar("Transferring GL Data");
			text = MtxtIP1.Text;
			empty = " delete from tblglvoucherdetail  delete from tblglvoucher  delete from tblglcoamainsubsubdetail  delete from tblglcoamainsubsub  delete from tblglcoamainsub delete from tblglcoamain  delete from tblglsecurityformright  delete from tblglsecurityuserlocation  delete from tblglsecurityuser  delete from tblglsecuritygroup  delete from tblglsecurityform  delete from tblglsecuritycontrolright  delete from tblglsecurityformcontrol  delete from tblgldeffinancialyearstatus  delete from tblgldeffinancialyear  delete from tblgldeflocation  delete from dbo.tblGlDefGLCostCenter  delete from dbo.tblgldefglnotes  delete from tblgldefvouchertype  delete from cboglvouchertype  delete from tblGlConfiguration ";
			Application.DoEvents();
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " insert into tblGLConfiguration (config_no,config_name,config_value)  select config_no,config_name,config_value  from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblGLConfiguration ";
			Application.DoEvents();
			string commandText2 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert cboglvouchertype on insert into cboglvouchertype ( voucher_type_id,voucher_name,sort_order) select voucher_type_id,voucher_name,sort_order  from [" + text + "]." + txtDatabaseName.Text + ".dbo.cboglvouchertype  set identity_insert cboglvouchertype off ";
			Application.DoEvents();
			string commandText3 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblGlDefGLCostCenter on  insert into tblGlDefGLCostCenter (cost_center_id,cost_center_title,cost_center_type)  select cost_center_id,cost_center_title,cost_center_type  from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblGlDefGLCostCenter  set identity_insert tblGlDefGLCostCenter off ";
			Application.DoEvents();
			string commandText4 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblgldefvouchertype on  insert into tblgldefvouchertype ( voucher_type_id,voucher_type,comments,gl_type,sort_order,read_only)  select voucher_type_id,voucher_type,comments,gl_type,sort_order,read_only  from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblgldefvouchertype  set identity_insert tblgldefvouchertype off ";
			Application.DoEvents();
			string commandText5 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblgldefglnotes on insert into tblgldefglnotes ( gl_note_id,note_title,note_type,note_no,sort_order) select gl_note_id,note_title,note_type,note_no,sort_order  from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblgldefglnotes set identity_insert tblgldefglnotes off";
			Application.DoEvents();
			string commandText6 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblgldeflocation on  insert into tblgldeflocation (location_id,location_code,location_name,comments,sort_order,location_address,location_phone,location_fax,location_url) select location_id,location_code,location_name,comments,sort_order,location_address,location_phone,location_fax,location_url  from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblgldeflocation  set identity_insert tblgldeflocation off";
			Application.DoEvents();
			string commandText7 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " IF EXISTS(SELECT * FROM sys.triggers WHERE Name = 'trg_Location_Fyears')  DROP TRIGGER  [trg_Location_Fyears] ";
			Application.DoEvents();
			string commandText8 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblgldeffinancialyear on  insert into tblgldeffinancialyear ( financial_year_id,start_date,end_date,year_code,status,location_id) select financial_year_id,start_date,end_date,year_code,status,location_id  from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblgldeffinancialyear  set identity_insert tblgldeffinancialyear off ";
			Application.DoEvents();
			string commandText9 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblgldeffinancialyearstatus on  insert into tblgldeffinancialyearstatus ( financial_year_status_id,financial_year_id,status,location_id) select financial_year_status_id,financial_year_id,status,location_id  from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblgldeffinancialyearstatus  set identity_insert tblgldeffinancialyearstatus off ";
			Application.DoEvents();
			string commandText10 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText10, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblglsecurityform on  insert into tblglsecurityform (form_id,form_name,form_label)  select form_id,form_name,form_label from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblglsecurityform  set identity_insert tblglsecurityform off ";
			Application.DoEvents();
			string commandText11 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText11, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblglsecuritycontrolright on  insert into tblglsecuritycontrolright (RightsID,GroupID,ControlID) select RightsID,GroupID,ControlID from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblglsecuritycontrolright  set identity_insert tblglsecuritycontrolright off ";
			Application.DoEvents();
			string commandText12 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText12, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " delete from tblglsecurityformcontrol  set identity_insert tblglsecurityformcontrol on  insert into tblglsecurityformcontrol (ControlID,FormID,ControlCaption,ControlName)  select ControlID,FormID,ControlCaption,ControlName from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblglsecurityformcontrol  set identity_insert tblglsecurityformcontrol off ";
			Application.DoEvents();
			string commandText13 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText13, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblglsecuritygroup on  insert into tblglsecuritygroup ( group_id,group_name,group_type,group_comments) select group_id,group_name,group_type,group_comments from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblglsecuritygroup  set identity_insert tblglsecuritygroup off ";
			Application.DoEvents();
			string commandText14 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText14, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblglsecurityuser on  insert into tblglsecurityuser ( user_id,group_id,user_name,user_log_id,user_log_password,user_email,user_comments,location_id,Block,Mobile_No)  select user_id,group_id,user_name,user_log_id,user_log_password,user_email,user_comments,location_id,Block,Mobile_No  from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblglsecurityuser set identity_insert tblglsecurityuser off ";
			Application.DoEvents();
			string commandText15 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText15, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblglsecurityuserlocation on  insert into tblglsecurityuserlocation (user_location_id,user_id,location_id)  select user_location_id,user_id,location_id from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblglsecurityuserlocation  set identity_insert tblglsecurityuserlocation off ";
			Application.DoEvents();
			string commandText16 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText16, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblglsecurityformright on  insert into tblglsecurityformright ( form_right_id,group_id,form_id,views,saves,updates,deletes,prints,exports,Post)  select form_right_id,group_id,form_id,views,saves,updates,deletes,prints,exports,Post from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblglsecurityformright  set identity_insert tblglsecurityformright off ";
			Application.DoEvents();
			string commandText17 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText17, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblglcoamain on  insert into tblglcoamain (coa_main_id,main_code,main_title,main_type)  select coa_main_id,main_code,main_title,main_type from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblglcoamain  set identity_insert tblglcoamain off ";
			Application.DoEvents();
			string commandText18 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText18, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblglcoamainsub on  insert into tblglcoamainsub (main_sub_id,coa_main_id,sub_code,sub_title) select main_sub_id,coa_main_id,sub_code,sub_title from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblglcoamainsub set identity_insert tblglcoamainsub off ";
			Application.DoEvents();
			string commandText19 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText19, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblglcoamainsubsub on  insert into tblglcoamainsubsub ( main_sub_sub_id,main_sub_id,sub_sub_code,sub_sub_title,account_type,DrBS_note_id,CrBS_note_id,PL_note_id) select main_sub_sub_id,main_sub_id,sub_sub_code,sub_sub_title,account_type,DrBS_note_id,CrBS_note_id,PL_note_id from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblglcoamainsubsub  set identity_insert tblglcoamainsubsub off ";
			Application.DoEvents();
			string commandText20 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText20, null, ref RecrodAffected);
			Application.DoEvents();
			empty = " set identity_insert tblglcoamainsubsubdetail on  insert into tblglcoamainsubsubdetail ( coa_detail_id,main_sub_sub_id,detail_code,detail_title,end_date)  select coa_detail_id,main_sub_sub_id,detail_code,detail_title,end_date from [" + text + "]." + txtDatabaseName.Text + ".dbo.tblglcoamainsubsubdetail  set identity_insert tblglcoamainsubsubdetail off ";
			Application.DoEvents();
			string commandText21 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText21, null, ref RecrodAffected);
			Application.DoEvents();
			sqlTransaction.Commit();
			ModUtlGlobalFunctions.EndProgressBar();
			MessageBox.Show("Lightwave configuration has been overwritten.", "Configuration Transfered", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			grpBoxOverwrite.Visible = false;
			txtPassword.Text = string.Empty;
			AcceptButton = null;
			CancelButton = null;
			txtpass.Text = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void btnCancelReIndex_Click(object sender, EventArgs e)
	{
		txtPassword.Text = "";
		grpBoxOverwrite.Visible = false;
		AcceptButton = null;
		CancelButton = null;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtpass_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnoverwrite_Click(null, null);
		}
	}
}
