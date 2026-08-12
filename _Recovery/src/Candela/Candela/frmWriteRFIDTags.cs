using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Phychips.Driver;
using Phychips.Helper;
using Phychips.Rcp;

namespace Candela;

[DesignerGenerated]
public class frmWriteRFIDTags : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl")]
	private TabControl _TabControl;

	[AccessedThroughProperty("TabPageWriteTags")]
	private TabPage _TabPageWriteTags;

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

	[AccessedThroughProperty("btnWrite")]
	private Button _btnWrite;

	[AccessedThroughProperty("btnClear")]
	private Button _btnClear;

	[AccessedThroughProperty("button1")]
	private Button _button1;

	[AccessedThroughProperty("listBox1")]
	private ListBox _listBox1;

	[AccessedThroughProperty("textBoxRwData")]
	private TextBox _textBoxRwData;

	[AccessedThroughProperty("label8")]
	private Label _label8;

	[AccessedThroughProperty("textBoxRwAccessPw")]
	private TextBox _textBoxRwAccessPw;

	[AccessedThroughProperty("Timer1")]
	private System.Windows.Forms.Timer _Timer1;

	[AccessedThroughProperty("btnValidate")]
	private Button _btnValidate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("lbldetail")]
	private Label _lbldetail;

	[AccessedThroughProperty("ProgressBar1")]
	private ProgressBar _ProgressBar1;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	private byte mtnu;

	private byte mtime;

	private bool processing;

	public const byte RDR_MODEL = 0;

	public const byte RDR_SN = 1;

	public const byte RDR_MANFACT = 2;

	public const byte RDR_FREQ = 3;

	public const byte RDR_TAG_TYPE = 4;

	private ushort cycle;

	public SioData oData;

	private ByteBuilder m_oByteRxPkt;

	private StringBuilder msgSb;

	private Thread SyncThread;

	private byte[] m_oReceivedTagMemoryData;

	private byte[] m_oTagMemoryReserved;

	private byte[] m_oTagMemoryEpc;

	private byte[] m_oTagMemoryTid;

	private byte[] m_oTagMemoryUser;

	private byte ReadMod;

	private bool bDisposed;

	public const byte PR9200 = 0;

	public const byte PRM92x = 1;

	public const byte SLRC900 = 16;

	public const byte SLRM900 = 17;

	public const string Thinkify = "Thinkify";

	private int nTagCnt;

	public const byte KOREA = 17;

	public const byte USA = 33;

	public const byte EUROPE = 49;

	public const byte JAPAN = 65;

	public const byte CHINA = 81;

	public byte FirmwareType;

	public string Customer;

	public byte TargetBand;

	public static frmWriteRFIDTags instance;

	private bool InfoReq;

	private Thread monThread;

	private bool m_bAlive;

	private SioData oSioData;

	private static SioCom m_oInstance;

	private string str;

	private SerialPort RFID;

	private string DispString;

	private StreamWriter sw;

	private int count;

	private DataTable dt;

	private DataTable dtOldValue;

	private object Counter;

	private int noOftags;

	private string textTags;

	[SpecialName]
	private StaticLocalInitFlag _0024STATIC_0024GenerateRandomString_0024200E_0024rnd_0024Init;

	[SpecialName]
	private Random _0024STATIC_0024GenerateRandomString_0024200E_0024rnd;

	internal virtual TabControl TabControl
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl = value;
		}
	}

	internal virtual TabPage TabPageWriteTags
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPageWriteTags;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPageWriteTags = value;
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

	private Button btnWrite
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnWrite;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnWrite_Click;
			if (_btnWrite != null)
			{
				_btnWrite.Click -= value2;
			}
			_btnWrite = value;
			if (_btnWrite != null)
			{
				_btnWrite.Click += value2;
			}
		}
	}

	private Button btnClear
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClear_Click;
			if (_btnClear != null)
			{
				_btnClear.Click -= value2;
			}
			_btnClear = value;
			if (_btnClear != null)
			{
				_btnClear.Click += value2;
			}
		}
	}

	private Button button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = button1_Click;
			if (_button1 != null)
			{
				_button1.Click -= value2;
			}
			_button1 = value;
			if (_button1 != null)
			{
				_button1.Click += value2;
			}
		}
	}

	private ListBox listBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _listBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_listBox1 = value;
		}
	}

	private TextBox textBoxRwData
	{
		[DebuggerNonUserCode]
		get
		{
			return _textBoxRwData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_textBoxRwData = value;
		}
	}

	private Label label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_label8 = value;
		}
	}

	private TextBox textBoxRwAccessPw
	{
		[DebuggerNonUserCode]
		get
		{
			return _textBoxRwAccessPw;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_textBoxRwAccessPw = value;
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
			EventHandler value2 = timer1_Tick_1;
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

	internal virtual Button btnValidate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnValidate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnValidate = value;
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

	internal virtual Label lbldetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbldetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbldetail = value;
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

	public frmWriteRFIDTags()
	{
		base.KeyDown += frmWriteRFIDTags_KeyDown;
		base.Load += frmWriteRFIDTags_Load;
		__ENCAddToList(this);
		mtnu = 0;
		mtime = 0;
		processing = false;
		cycle = 0;
		oData = new SioData();
		m_oByteRxPkt = new ByteBuilder();
		msgSb = new StringBuilder();
		SyncThread = null;
		m_oReceivedTagMemoryData = null;
		m_oTagMemoryReserved = null;
		m_oTagMemoryEpc = null;
		m_oTagMemoryTid = null;
		m_oTagMemoryUser = null;
		ReadMod = 0;
		bDisposed = false;
		nTagCnt = 0;
		FirmwareType = 0;
		Customer = "Thinkify";
		TargetBand = 17;
		InfoReq = false;
		monThread = null;
		m_bAlive = false;
		oSioData = new SioData();
		str = "Data Source=.;Initial Catalog=AMS;Integrated Security=True";
		count = 0;
		dt = new DataTable();
		dtOldValue = new DataTable();
		Counter = 1;
		noOftags = 0;
		textTags = string.Empty;
		_0024STATIC_0024GenerateRandomString_0024200E_0024rnd_0024Init = new StaticLocalInitFlag();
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
		this.components = new System.ComponentModel.Container();
		this.TabControl = new System.Windows.Forms.TabControl();
		this.TabPageWriteTags = new System.Windows.Forms.TabPage();
		this.lbldetail = new System.Windows.Forms.Label();
		this.ProgressBar1 = new System.Windows.Forms.ProgressBar();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnValidate = new System.Windows.Forms.Button();
		this.textBoxRwData = new System.Windows.Forms.TextBox();
		this.label8 = new System.Windows.Forms.Label();
		this.textBoxRwAccessPw = new System.Windows.Forms.TextBox();
		this.btnWrite = new System.Windows.Forms.Button();
		this.btnClear = new System.Windows.Forms.Button();
		this.button1 = new System.Windows.Forms.Button();
		this.listBox1 = new System.Windows.Forms.ListBox();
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
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.TextBox2 = new System.Windows.Forms.TextBox();
		this.TabControl.SuspendLayout();
		this.TabPageWriteTags.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabControl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControl.Controls.Add(this.TabPageWriteTags);
		System.Windows.Forms.TabControl tabControl = this.TabControl;
		System.Drawing.Point location = new System.Drawing.Point(2, 0);
		tabControl.Location = location;
		this.TabControl.Name = "TabControl";
		this.TabControl.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl;
		System.Drawing.Size size = new System.Drawing.Size(914, 526);
		tabControl2.Size = size;
		this.TabControl.TabIndex = 0;
		this.TabPageWriteTags.Controls.Add(this.TextBox2);
		this.TabPageWriteTags.Controls.Add(this.lbldetail);
		this.TabPageWriteTags.Controls.Add(this.ProgressBar1);
		this.TabPageWriteTags.Controls.Add(this.TextBox1);
		this.TabPageWriteTags.Controls.Add(this.Label1);
		this.TabPageWriteTags.Controls.Add(this.btnValidate);
		this.TabPageWriteTags.Controls.Add(this.textBoxRwData);
		this.TabPageWriteTags.Controls.Add(this.label8);
		this.TabPageWriteTags.Controls.Add(this.textBoxRwAccessPw);
		this.TabPageWriteTags.Controls.Add(this.btnWrite);
		this.TabPageWriteTags.Controls.Add(this.btnClear);
		this.TabPageWriteTags.Controls.Add(this.button1);
		this.TabPageWriteTags.Controls.Add(this.listBox1);
		System.Windows.Forms.TabPage tabPageWriteTags = this.TabPageWriteTags;
		location = new System.Drawing.Point(4, 22);
		tabPageWriteTags.Location = location;
		this.TabPageWriteTags.Name = "TabPageWriteTags";
		System.Windows.Forms.TabPage tabPageWriteTags2 = this.TabPageWriteTags;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPageWriteTags2.Padding = padding;
		System.Windows.Forms.TabPage tabPageWriteTags3 = this.TabPageWriteTags;
		size = new System.Drawing.Size(906, 500);
		tabPageWriteTags3.Size = size;
		this.TabPageWriteTags.TabIndex = 0;
		this.TabPageWriteTags.Text = "Write RFID Tags";
		this.TabPageWriteTags.UseVisualStyleBackColor = true;
		this.lbldetail.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lbldetail.AutoSize = true;
		this.lbldetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lbldetail;
		location = new System.Drawing.Point(6, 448);
		label.Location = location;
		this.lbldetail.Name = "lbldetail";
		System.Windows.Forms.Label label2 = this.lbldetail;
		size = new System.Drawing.Size(57, 18);
		label2.Size = size;
		this.lbldetail.TabIndex = 81;
		this.lbldetail.Text = "Label2";
		this.ProgressBar1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.ProgressBar progressBar = this.ProgressBar1;
		location = new System.Drawing.Point(3, 472);
		progressBar.Location = location;
		this.ProgressBar1.Name = "ProgressBar1";
		System.Windows.Forms.ProgressBar progressBar2 = this.ProgressBar1;
		size = new System.Drawing.Size(900, 25);
		progressBar2.Size = size;
		this.ProgressBar1.TabIndex = 80;
		this.TextBox1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.TextBox1.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.TextBox1;
		location = new System.Drawing.Point(100, 422);
		textBox.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox2 = this.TextBox1;
		size = new System.Drawing.Size(148, 20);
		textBox2.Size = size;
		this.TextBox1.TabIndex = 79;
		this.TextBox1.Text = "0";
		this.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(8, 425);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(90, 13);
		label4.Size = size;
		this.Label1.TabIndex = 78;
		this.Label1.Text = "No. of Tags read:";
		this.btnValidate.Enabled = false;
		System.Windows.Forms.Button button = this.btnValidate;
		location = new System.Drawing.Point(265, 171);
		button.Location = location;
		this.btnValidate.Name = "btnValidate";
		System.Windows.Forms.Button button2 = this.btnValidate;
		size = new System.Drawing.Size(112, 42);
		button2.Size = size;
		this.btnValidate.TabIndex = 77;
		this.btnValidate.Text = "Validate";
		this.btnValidate.UseVisualStyleBackColor = true;
		this.btnValidate.Visible = false;
		System.Windows.Forms.TextBox textBox3 = this.textBoxRwData;
		location = new System.Drawing.Point(600, 278);
		textBox3.Location = location;
		this.textBoxRwData.Name = "textBoxRwData";
		System.Windows.Forms.TextBox textBox4 = this.textBoxRwData;
		size = new System.Drawing.Size(147, 20);
		textBox4.Size = size;
		this.textBoxRwData.TabIndex = 76;
		this.textBoxRwData.Visible = false;
		System.Windows.Forms.Label label5 = this.label8;
		location = new System.Drawing.Point(507, 335);
		label5.Location = location;
		this.label8.Name = "label8";
		System.Windows.Forms.Label label6 = this.label8;
		size = new System.Drawing.Size(86, 13);
		label6.Size = size;
		this.label8.TabIndex = 74;
		this.label8.Text = "Access PWD";
		this.label8.Visible = false;
		this.textBoxRwAccessPw.Font = new System.Drawing.Font("Arial", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.textBoxRwAccessPw;
		location = new System.Drawing.Point(600, 324);
		textBox5.Location = location;
		System.Windows.Forms.TextBox textBox6 = this.textBoxRwAccessPw;
		padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
		textBox6.Margin = padding;
		this.textBoxRwAccessPw.Name = "textBoxRwAccessPw";
		System.Windows.Forms.TextBox textBox7 = this.textBoxRwAccessPw;
		size = new System.Drawing.Size(147, 30);
		textBox7.Size = size;
		this.textBoxRwAccessPw.TabIndex = 75;
		this.textBoxRwAccessPw.Text = "00 00 00 00";
		this.textBoxRwAccessPw.Visible = false;
		System.Windows.Forms.Button button3 = this.btnWrite;
		location = new System.Drawing.Point(265, 117);
		button3.Location = location;
		this.btnWrite.Name = "btnWrite";
		System.Windows.Forms.Button button4 = this.btnWrite;
		size = new System.Drawing.Size(112, 48);
		button4.Size = size;
		this.btnWrite.TabIndex = 70;
		this.btnWrite.Text = "Rewrite Tags";
		this.btnWrite.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnClear;
		location = new System.Drawing.Point(265, 63);
		button5.Location = location;
		this.btnClear.Name = "btnClear";
		System.Windows.Forms.Button button6 = this.btnClear;
		size = new System.Drawing.Size(112, 48);
		button6.Size = size;
		this.btnClear.TabIndex = 66;
		this.btnClear.Text = "Clear";
		this.btnClear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.button1;
		location = new System.Drawing.Point(265, 9);
		button7.Location = location;
		this.button1.Name = "button1";
		System.Windows.Forms.Button button8 = this.button1;
		size = new System.Drawing.Size(112, 48);
		button8.Size = size;
		this.button1.TabIndex = 65;
		this.button1.Text = "Start";
		this.button1.UseVisualStyleBackColor = true;
		this.listBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.listBox1.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.listBox1;
		location = new System.Drawing.Point(8, 9);
		listBox.Location = location;
		this.listBox1.Name = "listBox1";
		this.listBox1.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
		System.Windows.Forms.ListBox listBox2 = this.listBox1;
		size = new System.Drawing.Size(240, 407);
		listBox2.Size = size;
		this.listBox1.TabIndex = 63;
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 528);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(914, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 15;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(862, 0);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 32;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button11.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnFirst.Visible = false;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button13.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button15.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button16 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnPrevious.Visible = false;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button17.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button18 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnDelete.Visible = false;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button19.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnNext.Visible = false;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button21.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button22 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnUpdate.Visible = false;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button23 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button23.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button24 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnLast.Visible = false;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button25 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button25.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button26 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Visible = false;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button27 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button27.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button28 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.btnNew.Visible = false;
		this.TextBox2.Enabled = false;
		System.Windows.Forms.TextBox textBox8 = this.TextBox2;
		location = new System.Drawing.Point(429, 9);
		textBox8.Location = location;
		this.TextBox2.Multiline = true;
		this.TextBox2.Name = "TextBox2";
		System.Windows.Forms.TextBox textBox9 = this.TextBox2;
		size = new System.Drawing.Size(256, 156);
		textBox9.Size = size;
		this.TextBox2.TabIndex = 82;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(914, 578);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl);
		this.KeyPreview = true;
		this.Name = "frmWriteRFIDTags";
		this.Text = "Write RFID Tags";
		this.TabControl.ResumeLayout(false);
		this.TabPageWriteTags.ResumeLayout(false);
		this.TabPageWriteTags.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void button1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(button1.Text, "Start", TextCompare: false) == 0)
		{
			listBox1.Items.Clear();
			TextBox1.Text = "0";
			AutoRead2();
			button1.Text = "Close";
			Sio.Instance.EventPortClosed += [SpecialName] [DebuggerStepThrough] (object obj, StringEventArg stringEventArg) =>
			{
				DspCloseMsg();
			};
			RcpProtocol.Instance.RxRspParsed += RxRspEventReceived;
		}
		else
		{
			StopAutoRead_Click();
			StopAutoRead();
			button1.Text = "Start";
			Sio.Instance.EventPortClosed -= [SpecialName] [DebuggerStepThrough] (object obj, StringEventArg stringEventArg) =>
			{
				DspCloseMsg();
			};
			RcpProtocol.Instance.RxRspParsed -= RxRspEventReceived;
			if (sender != null)
			{
				noOftags = listBox1.Items.Count;
			}
		}
		if (sender != null)
		{
			dt = new DataTable();
			DataColumn column = new DataColumn("RFID", Type.GetType("System.String"));
			dt.Columns.Add(column);
			Counter = 1;
			ProgressBar1.Value = 0;
			lbldetail.Text = "";
			TextBox2.Text = string.Empty;
			textTags = string.Empty;
		}
	}

	private void AutoRead2()
	{
		byte[] argByte = new byte[5]
		{
			2,
			mtnu,
			mtime,
			checked((byte)(Conversions.ToLong(Conversions.ToString(unchecked((uint)cycle)) + Conversions.ToString(65280u)) >> 8)),
			Conversions.ToByte(Conversions.ToString((uint)cycle) + Conversions.ToString(255u))
		};
		if (RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 54, argByte)))
		{
		}
	}

	private void timer1_Tick_1(object sender, EventArgs e)
	{
		try
		{
			if (!Sio.Instance.Monitoring() && Sio.Instance.Searching())
			{
				tsMenuOpen_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	public void StopAutoRead_Click()
	{
		if (RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 55, null)))
		{
		}
	}

	public void StopAutoRead()
	{
	}

	private void tsMenuOpen_Click(object sender, EventArgs e)
	{
		m_bAlive = false;
		try
		{
			HelperSioSerialize helperSioSerialize = new HelperSioSerialize(oData);
			helperSioSerialize.LoadConfig();
			Sio.Instance.SetConfig(helperSioSerialize.oData);
			if (Sio.Instance.Open())
			{
				helperSioSerialize.SaveConfig();
			}
			buttonReadInfo_Click(RuntimeHelpers.GetObjectValue(sender), e);
			Timer1.Enabled = true;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private void buttonReadInfo_Click(object sender, EventArgs e)
	{
		if (monThread == null || !monThread.IsAlive)
		{
			monThread = new Thread(ThreadReadInfo);
			monThread.Start();
		}
	}

	private void ThreadReadInfo()
	{
		byte[] array = new byte[1];
		InfoReq = true;
		while ((!m_bAlive && Sio.Instance.bConnected) ? true : false)
		{
			ReadMod = 0;
			array[0] = ReadMod;
			Thread.Sleep(20);
			if (!RcpProtocol.Instance.SendBytePktNoMsg(RcpProtocol.Instance.BuildCmdPacketByte(0, 3, array)))
			{
				continue;
			}
			Thread.Sleep(20);
			ReadMod = 1;
			array[0] = ReadMod;
			if (RcpProtocol.Instance.SendBytePktNoMsg(RcpProtocol.Instance.BuildCmdPacketByte(0, 3, array)))
			{
				Thread.Sleep(20);
				ReadMod = 2;
				array[0] = ReadMod;
				if (RcpProtocol.Instance.SendBytePktNoMsg(RcpProtocol.Instance.BuildCmdPacketByte(0, 3, array)))
				{
					syncParameters();
					Thread.Sleep(100);
				}
			}
		}
		Console.WriteLine(" End ThreadReadInfo()");
	}

	private void syncParameters()
	{
		processing = true;
		Thread.Sleep(20);
		if (!RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 11, null)))
		{
			return;
		}
		Thread.Sleep(20);
		if (!RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 13, null)))
		{
		}
		Thread.Sleep(20);
		if (!RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 6, null)))
		{
		}
		Thread.Sleep(20);
		if (!RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 17, null)))
		{
		}
		Thread.Sleep(20);
		if (FirmwareType == 1)
		{
			if (RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 179, null)))
			{
			}
		}
		else if (RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 21, null)))
		{
		}
		Thread.Sleep(20);
		if (!RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 50, null)))
		{
		}
		Thread.Sleep(20);
		if (!RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 19, null)))
		{
		}
		Thread.Sleep(20);
		processing = false;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(button1.Text, "Close", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please stop reading first.");
				return;
			}
			Dispose();
			Close();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmWriteRFIDTags_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				btnExit_Click(null, null);
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmWriteRFIDTags_Load(object sender, EventArgs e)
	{
		try
		{
			if (!DesignMode)
			{
				HelperSioSerialize helperSioSerialize = new HelperSioSerialize(oData);
				helperSioSerialize.LoadConfig();
				oData = helperSioSerialize.oData;
				lbldetail.Font = new Font("Microsoft Sans Serif", 11f, FontStyle.Bold, GraphicsUnit.Point, 0);
				lbldetail.Text = "";
				Counter = 1;
				DataColumn column = new DataColumn("RFID", Type.GetType("System.String"));
				dt.Columns.Add(column);
				Timer1.Start();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void DspCloseMsg()
	{
		Sio.Instance.Close();
		m_bAlive = false;
		Timer1.Enabled = true;
	}

	public void RxRspEventReceived(object sender, byteEventArg e)
	{
		if (IsDisposed)
		{
			return;
		}
		if (!InvokeRequired)
		{
			__ParseRsp(e.Data);
			return;
		}
		Invoke((MethodInvoker)([SpecialName] [DebuggerStepThrough] () =>
		{
			((VB_0024AnonymousDelegate_9<object>)([SpecialName] () =>
			{
				__ParseRsp(e.Data);
				object result = default(object);
				return result;
			}))();
		}));
	}

	private void __ParseRsp(byte[] Data)
	{
		m_bAlive = true;
		checked
		{
			int num = (byte)unchecked((uint)((byte)(Data[3] << 0) + Data[4]));
			int num2 = Data[2];
			StringBuilder stringBuilder = new StringBuilder();
			char[] array = new char[num + 1];
			Decoder decoder = Encoding.UTF8.GetDecoder();
			try
			{
				decoder.GetChars(Data, 5, num, array, 0);
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
			byte b10 = Data[2];
			if (Data.Length >= 8)
			{
				byte b11 = b10;
				switch (b11)
				{
				case 3:
					if (!InfoReq)
					{
						return;
					}
					if (ReadMod == 0)
					{
						switch (new string(array, 0, 5))
						{
						case "PR920":
							FirmwareType = 0;
							break;
						case "PRM92":
							FirmwareType = 1;
							if (Operators.CompareString(array[5].ToString(), "K", TextCompare: false) == 0)
							{
								TargetBand = 17;
							}
							else if (Operators.CompareString(array[5].ToString(), "U", TextCompare: false) == 0)
							{
								TargetBand = 33;
							}
							else if (Operators.CompareString(array[5].ToString(), "E", TextCompare: false) == 0)
							{
								TargetBand = 49;
							}
							else if (Operators.CompareString(array[5].ToString(), "J", TextCompare: false) == 0)
							{
								TargetBand = 65;
							}
							else if (Operators.CompareString(array[5].ToString(), "C", TextCompare: false) == 0)
							{
								TargetBand = 81;
							}
							break;
						case "SLRC9":
							FirmwareType = 16;
							break;
						case "SLRM9":
							FirmwareType = 17;
							break;
						}
					}
					else if (ReadMod == 1)
					{
						string text = new string(array);
						text = text.Replace("__", "&");
						string[] array2 = text.Split(new char[1] { '&' }, StringSplitOptions.RemoveEmptyEntries);
						string[] array3 = array2[1].Split(new char[1] { '_' }, StringSplitOptions.RemoveEmptyEntries);
					}
					return;
				case 34:
				case 39:
				case 41:
				case 54:
					if (true)
					{
						ParseRsp(Data);
						return;
					}
					break;
				}
				if ((b11 == 197 || b11 == 198 || b11 == 6 || b11 == 17 || b11 == 179 || b11 == 21 || b11 == 22 || b11 == 19 || b11 == 48 || b11 == 50 || b11 == 51 || b11 == 7) ? true : false)
				{
					return;
				}
				switch (b11)
				{
				case 8:
					ModUtlGlobalFunctions.ShowInformationMessage("there my");
					break;
				case 177:
					ModUtlGlobalFunctions.ShowInformationMessage("there my here");
					break;
				case 11:
				case 13:
				case 52:
				case 53:
					if (1 == 0)
					{
					}
					break;
				}
			}
			else
			{
				byte b12 = b10;
				if (b12 == 177)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("there my 2");
				}
			}
		}
	}

	public void ParseRsp(byte[] Data)
	{
		checked
		{
			int num = (byte)unchecked((uint)((byte)(Data[3] << 0) + Data[4]));
			int num2 = Data[2];
			if (num > Data.Length - 5)
			{
				num = Data.Length;
			}
			if (Data.Length < 8)
			{
				return;
			}
			switch (Data[2])
			{
			case 34:
			{
				bool flag = false;
				StringBuilder stringBuilder = new StringBuilder();
				string text = "";
				if ((unchecked((byte)(Data[5] >>> 3)) + 1) * 2 + 2 < num)
				{
					text = CalcTagRssi(Data);
					num -= 4;
				}
				int num7 = num + 5 - 1;
				int num8 = 5;
				while (true)
				{
					int num9 = num8;
					int num6 = num7;
					if (num9 > num6)
					{
						break;
					}
					try
					{
						stringBuilder.Append(Data[num8].ToString("X2") + " ");
					}
					catch (Exception ex2)
					{
						ProjectData.SetProjectError(ex2);
						Exception ex3 = ex2;
						ProjectData.ClearProjectError();
						break;
					}
					num8++;
				}
				int num10 = listBox1.Items.Count - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					int num6 = num10;
					if (num12 > num6)
					{
						break;
					}
					if (Operators.CompareString(listBox1.Items[num11].ToString().Trim(), (stringBuilder.ToString().Substring(0, 5) + "-" + stringBuilder.ToString().Substring(6)).Trim(), TextCompare: false) == 0)
					{
						flag = true;
						break;
					}
					num11++;
				}
				if (!flag)
				{
					nTagCnt++;
					ListViewItem listViewItem = new ListViewItem(nTagCnt.ToString());
					listViewItem.SubItems.Add(stringBuilder.ToString().Substring(0, 5));
					listViewItem.SubItems.Add(stringBuilder.ToString().Substring(6));
					listViewItem.SubItems.Add("1");
					listViewItem.Font = new Font("Courier New", 8f);
					listBox1.Items.Add(stringBuilder.ToString().Substring(0, 5) + "-" + stringBuilder.ToString().Substring(6));
					TextBox1.Text = Conversions.ToString(listBox1.Items.Count);
				}
				break;
			}
			case 41:
			{
				m_oReceivedTagMemoryData = new byte[num - 1 + 1];
				int num3 = num - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 <= num6)
					{
						m_oReceivedTagMemoryData[num4] = Data[num4 + 5];
						num4++;
						continue;
					}
					break;
				}
				break;
			}
			case 39:
			case 54:
				break;
			case 35:
			case 36:
			case 37:
			case 38:
			case 40:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
				break;
			}
		}
	}

	private string CalcTagRssi(byte[] Data)
	{
		checked
		{
			int num = Data[Data.Length - 7];
			int num2 = Data[Data.Length - 6];
			int num3 = Data[Data.Length - 5];
			int num4 = Data[Data.Length - 4];
			double num5 = 20.0 * Math.Log10(num) - (double)num3 - 33.0 - 30.0;
			double num6 = 20.0 * Math.Log10(num2) - (double)num4 - 33.0 - 30.0;
			num5 = Math.Pow(10.0, num5 / 20.0);
			num6 = Math.Pow(10.0, num6 / 20.0);
			double num7 = Math.Sqrt(Math.Pow(num5, 2.0) + Math.Pow(num6, 2.0));
			return $"{20.0 * Math.Log10(num7):0.0}";
		}
	}

	private void btnClear_Click(object sender, EventArgs e)
	{
		try
		{
			listBox1.Items.Clear();
			TextBox1.Text = "0";
			dt = new DataTable();
			DataColumn column = new DataColumn("RFID", Type.GetType("System.String"));
			dt.Columns.Add(column);
			button1.Enabled = true;
			btnValidate.Enabled = false;
			btnWrite.Enabled = true;
			lbldetail.Text = "";
			ProgressBar1.Value = 0;
			Counter = 1;
			TextBox2.Text = string.Empty;
			textTags = string.Empty;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnWrite_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Operators.CompareString(button1.Text, "Close", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please close reading first");
					return;
				}
				if (listBox1.Items.Count == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please read at least one tag");
					return;
				}
				lbldetail.Text = "Writing process has started...";
				button1.Enabled = false;
				btnClear.Enabled = false;
				btnWrite.Enabled = false;
				ProgressBar1.Minimum = 0;
				ProgressBar1.Maximum = 100;
				ProgressBar1.Value = 25;
				ProgressBar1.Value = 50;
				WriteTags(listBox1.Items);
				ProgressBar1.Value = 80;
				ProgressBar1.Value = 100;
				dtOldValue = new DataTable();
				DataColumn column = new DataColumn("RFID", Type.GetType("System.String"));
				dtOldValue.Columns.Add(column);
				int num = listBox1.Items.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						DataRow dataRow = dtOldValue.NewRow();
						dataRow["RFID"] = listBox1.Items[num2].ToString();
						dtOldValue.Rows.Add(dataRow);
						num2++;
						continue;
					}
					break;
				}
				while (Operators.ConditionalCompareObjectLessEqual(Counter, 50, TextCompare: false))
				{
					ProgressBar1.Value = 0;
					lbldetail.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Attempt # ", Counter), " of writing has started..."));
					listBox1.Items.Clear();
					TextBox1.Text = "0";
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ProgressBar1.Value = 25;
					button1_Click(null, null);
					Thread.Sleep(10000);
					button1_Click(null, null);
					ProgressBar1.Value = 50;
					Thread.Sleep(20000);
					ProgressBar1.Value = 60;
					Application.DoEvents();
					Application.DoEvents();
					ProgressBar1.Value = 70;
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ProgressBar1.Value = 80;
					listBox1.SelectedItems.Clear();
					int num5 = listBox1.Items.Count - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						DataRow[] array = dtOldValue.Select("RFID='" + listBox1.Items[num6].ToString() + "'");
						if (array.Length != 0)
						{
							listBox1.SelectedIndex = listBox1.Items.IndexOf(listBox1.Items[num6].ToString());
						}
						num6++;
					}
					if (listBox1.SelectedItems.Count == 0)
					{
						ProgressBar1.Value = 100;
						ModUtlGlobalFunctions.ShowInformationMessage("All tags have been written successfully.");
						ProgressBar1.Value = 0;
						lbldetail.Text = "";
						button1.Enabled = true;
						btnClear.Enabled = true;
						btnWrite.Enabled = true;
						break;
					}
					ListBox listBox = new ListBox();
					foreach (object selectedItem in listBox1.SelectedItems)
					{
						string item = Conversions.ToString(selectedItem);
						listBox.Items.Add(item);
					}
					ProgressBar1.Value = 90;
					WriteTags(listBox.Items);
					ProgressBar1.Value = 100;
					lbldetail.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Attempt # ", Counter), " has completed.."));
					textTags = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(textTags + "\r\n", "Attempt # "), Counter), " = "), listBox.Items.Count));
					TextBox2.Text = "No. of Tags written: " + textTags;
					Counter = Operators.AddObject(Counter, 1);
				}
				if (Operators.ConditionalCompareObjectGreater(Counter, 50, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Some tags are not written successfully. Read tags and write them again.");
					ProgressBar1.Value = 0;
					lbldetail.Text = "";
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public string GenerateRandomString()
	{
		string text = "ABCDEF0123456789";
		int num = 24;
		string text2 = text;
		StringBuilder stringBuilder = new StringBuilder(num);
		bool lockTaken = false;
		try
		{
			Monitor.Enter(_0024STATIC_0024GenerateRandomString_0024200E_0024rnd_0024Init, ref lockTaken);
			if (_0024STATIC_0024GenerateRandomString_0024200E_0024rnd_0024Init.State == 0)
			{
				_0024STATIC_0024GenerateRandomString_0024200E_0024rnd_0024Init.State = 2;
				_0024STATIC_0024GenerateRandomString_0024200E_0024rnd = new Random(Convert.ToInt32(DateTime.Now.Ticks & 0x7FFFFFFF));
			}
			else if (_0024STATIC_0024GenerateRandomString_0024200E_0024rnd_0024Init.State == 2)
			{
				throw new IncompleteInitialization();
			}
		}
		finally
		{
			_0024STATIC_0024GenerateRandomString_0024200E_0024rnd_0024Init.State = 1;
			if (lockTaken)
			{
				Monitor.Exit(_0024STATIC_0024GenerateRandomString_0024200E_0024rnd_0024Init);
			}
		}
		string value = string.Empty;
		while (stringBuilder.Length < num)
		{
			string text3 = text2.Substring(_0024STATIC_0024GenerateRandomString_0024200E_0024rnd.Next(0, text2.Length), 1);
			if (!text3.Equals(value))
			{
				stringBuilder.Append(text3);
				value = text3;
			}
		}
		return stringBuilder.ToString();
	}

	private string ValidateRFID(string RFID)
	{
		try
		{
			DataRow dataRow = new DALReports().ReturnDataRow("Select RFID from tblProductRFID where RFID ='" + RFID + "'");
			if (dataRow != null)
			{
				return Conversions.ToString(Value: false);
			}
			dataRow = new DALReports().ReturnDataRow("Select RFID from tblTempRFIDS where RFID ='" + RFID + "'");
			if (dataRow != null)
			{
				return Conversions.ToString(Value: false);
			}
			return Conversions.ToString(Value: true);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private void WriteTags(ListBox.ObjectCollection lb)
	{
		checked
		{
			try
			{
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				foreach (object item in lb)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(item);
					string val = objectValue.ToString().Split('-')[1];
					bool flag = false;
					string text = string.Empty;
					while (!flag)
					{
						text = GenerateRandomString();
						text = text.Substring(0, 2) + " " + text.Substring(2, 2) + " " + text.Substring(4, 2) + " " + text.Substring(6, 2) + " " + text.Substring(8, 2) + " " + text.Substring(10, 2) + " " + text.Substring(12, 2) + " " + text.Substring(14, 2) + " " + text.Substring(16, 2) + " " + text.Substring(18, 2) + " " + text.Substring(20, 2) + " " + text.Substring(22, 2) + "";
						flag = Conversions.ToBoolean(ValidateRFID(objectValue.ToString().Split('-')[0] + "-" + text + ""));
						if (flag && dt.Rows.Count != 0)
						{
							DataRow[] array = dt.Select("[RFID]='" + objectValue.ToString().Split('-')[0] + "-" + text + "'");
							flag = array.Length == 0;
						}
					}
					textBoxRwData.Text = text;
					ByteBuilder byteBuilder = new ByteBuilder();
					byte b10 = 1;
					byte[] array2 = StringHelper.ArgStringHexToByte(textBoxRwAccessPw.Text);
					ushort num = (ushort)StringHelper.ArgStringHexToByte(val).Length;
					ushort num2 = ushort.Parse(Conversions.ToString(2));
					ushort num3 = ushort.Parse(Conversions.ToString(6));
					if (b10 == 1)
					{
						num2--;
					}
					ushort num4 = (ushort)StringHelper.ArgStringHexToByte(textBoxRwData.Text).Length;
					num4 = (ushort)Math.Round((double)unchecked((int)num4) / 2.0);
					byte[] array3 = StringHelper.ArgStringHexToByte(textBoxRwData.Text);
					byte[] array4 = StringHelper.ArgStringHexToByte(objectValue.ToString().Split('-')[0]);
					int num5 = array4[0] & 7;
					if (array2 == null)
					{
						return;
					}
					byteBuilder.Append(array2);
					byteBuilder.Append(num);
					if (num > 0)
					{
						byteBuilder.Append(StringHelper.ArgStringHexToByte(val));
					}
					byteBuilder.Append(b10);
					byteBuilder.Append(num2);
					if (b10 == 1)
					{
						byteBuilder.Append((ushort)(num4 + 1));
						num5 = unchecked((ushort)(num4 << 3)) + num5;
						byteBuilder.Append((byte)num5);
						byteBuilder.Append(array4[1]);
					}
					else
					{
						byteBuilder.Append(num4);
					}
					byteBuilder.Append(array3);
					string commandText = "Insert into tblTempRFIDS    (RFID) Values('" + objectValue.ToString().Split('-')[0] + "-" + text.ToString() + "')";
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					DataRow dataRow = dt.NewRow();
					dataRow["RFID"] = objectValue.ToString().Split('-')[0] + "-" + text + "";
					dt.Rows.Add(dataRow);
					if (RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 70, byteBuilder.GetByteArray())))
					{
					}
				}
				sqlTransaction.Commit();
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				throw ex3;
			}
		}
	}
}
