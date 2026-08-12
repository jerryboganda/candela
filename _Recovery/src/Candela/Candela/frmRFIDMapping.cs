using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Phychips.Driver;
using Phychips.Helper;
using Phychips.Rcp;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRFIDMapping : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductItemId,
		RFID,
		ProductCode,
		ProductName
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCity")]
	private TabControl _TabCity;

	[AccessedThroughProperty("TabPgCity")]
	private TabPage _TabPgCity;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("btnReadRFID")]
	private Button _btnReadRFID;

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

	[AccessedThroughProperty("Timer1")]
	private System.Windows.Forms.Timer _Timer1;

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

	public static frmRFIDMapping instance;

	private bool InfoReq;

	private Thread monThread;

	private bool m_bAlive;

	private SioData oSioData;

	private static SioCom m_oInstance;

	private string str;

	private SerialPort RFID;

	private string DispString;

	private RFIDMapping mobjModel;

	private DataTable mobjDTProducts;

	private NameValueCollection mobjControlList;

	internal virtual TabControl TabCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCity = value;
		}
	}

	internal virtual TabPage TabPgCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCity = value;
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

	internal virtual GridEX grdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecords = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar1 = value;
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

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
		}
	}

	internal virtual uiCtrlProductCode uiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = uiCtrlProductCode_GetProduct;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct -= obj;
			}
			_uiCtrlProductCode = value;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual Button btnReadRFID
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReadRFID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReadRFID_Click;
			if (_btnReadRFID != null)
			{
				_btnReadRFID.Click -= value2;
			}
			_btnReadRFID = value;
			if (_btnReadRFID != null)
			{
				_btnReadRFID.Click += value2;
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

	public frmRFIDMapping()
	{
		base.KeyDown += frmRFIDMapping_KeyDown;
		base.Load += frmRFIDMapping_Load;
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
		this.TabCity = new System.Windows.Forms.TabControl();
		this.TabPgCity = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnReadRFID = new System.Windows.Forms.Button();
		this.lblName = new System.Windows.Forms.Label();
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
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.TabCity.SuspendLayout();
		this.TabPgCity.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabCity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabCity.Controls.Add(this.TabPgCity);
		System.Windows.Forms.TabControl tabCity = this.TabCity;
		System.Drawing.Point location = new System.Drawing.Point(1, 4);
		tabCity.Location = location;
		System.Windows.Forms.TabControl tabCity2 = this.TabCity;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCity2.Margin = margin;
		this.TabCity.Name = "TabCity";
		System.Windows.Forms.TabControl tabCity3 = this.TabCity;
		location = new System.Drawing.Point(0, 0);
		tabCity3.Padding = location;
		this.TabCity.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCity4 = this.TabCity;
		System.Drawing.Size size = new System.Drawing.Size(927, 650);
		tabCity4.Size = size;
		this.TabCity.TabIndex = 1;
		this.TabPgCity.Controls.Add(this.GroupBox2);
		this.TabPgCity.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCity = this.TabPgCity;
		location = new System.Drawing.Point(4, 22);
		tabPgCity.Location = location;
		System.Windows.Forms.TabPage tabPgCity2 = this.TabPgCity;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCity2.Margin = margin;
		this.TabPgCity.Name = "TabPgCity";
		System.Windows.Forms.TabPage tabPgCity3 = this.TabPgCity;
		size = new System.Drawing.Size(919, 624);
		tabPgCity3.Size = size;
		this.TabPgCity.TabIndex = 0;
		this.TabPgCity.Text = "Mapping RFID";
		this.TabPgCity.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 64);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(911, 557);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(11, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(894, 517);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnReadRFID);
		this.GroupBox1.Controls.Add(this.uiCtrlProductCode);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(911, 55);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button = this.btnReadRFID;
		location = new System.Drawing.Point(333, 20);
		button.Location = location;
		this.btnReadRFID.Name = "btnReadRFID";
		System.Windows.Forms.Button button2 = this.btnReadRFID;
		size = new System.Drawing.Size(109, 22);
		button2.Size = size;
		this.btnReadRFID.TabIndex = 23;
		this.btnReadRFID.Text = "Read RFID Tags";
		this.btnReadRFID.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblName;
		location = new System.Drawing.Point(16, 22);
		label.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label2 = this.lblName;
		size = new System.Drawing.Size(80, 15);
		label2.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Product Code";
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
		location = new System.Drawing.Point(0, 659);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(925, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 11;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(867, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 6;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 8;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 9;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(11, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(894, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.BarcodeType = "";
		this.uiCtrlProductCode.batchNo = "";
		this.uiCtrlProductCode.ClearAfterSelection = false;
		this.uiCtrlProductCode.CombinitionCode = "";
		this.uiCtrlProductCode.CombinitionID = 0;
		this.uiCtrlProductCode.CombinitionName = "";
		this.uiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.uiCtrlProductCode.ConFactor = 1.0;
		this.uiCtrlProductCode.CostPrice = 0.0;
		this.uiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode.EditMask = null;
		this.uiCtrlProductCode.EnableMissedSale = false;
		this.uiCtrlProductCode.EnableProductCodeSecurity = false;
		this.uiCtrlProductCode.FilterByLineItemCombo = null;
		this.uiCtrlProductCode.IsLoyaltyClubItem = false;
		this.uiCtrlProductCode.IsNestedBarcode = false;
		this.uiCtrlProductCode.IsNewRecord = false;
		this.uiCtrlProductCode.IsOneLoadLineItem = false;
		this.uiCtrlProductCode.IsWeightedBarcode = false;
		this.uiCtrlProductCode.KeepFocus = false;
		this.uiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.LastSelectedLineItem = null;
		this.uiCtrlProductCode.LineItemID = 0;
		this.uiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.uiCtrlProductCode;
		location = new System.Drawing.Point(114, 20);
		obj.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NestedBarcodeID = 0L;
		this.uiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.Price = 0.0;
		this.uiCtrlProductCode.ProdControl = null;
		this.uiCtrlProductCode.ProductCode = "";
		this.uiCtrlProductCode.ProductCombinitionID = 0;
		this.uiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductID = 0;
		this.uiCtrlProductCode.ProductItemID = 0;
		this.uiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Remarks = "";
		this.uiCtrlProductCode.RFIDWhere = true;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(213, 20);
		obj2.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 9;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(925, 709);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCity);
		this.KeyPreview = true;
		this.Name = "frmRFIDMapping";
		this.Text = "Mapping RFID with Candela SKU";
		this.TabCity.ResumeLayout(false);
		this.TabPgCity.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.EmptyRows = false;
			if (grdAllRecords.RowCount != 0)
			{
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].Width = 400;
				grdAllRecords.RootTable.Columns[2].Width = 200;
				grdAllRecords.RootTable.Columns[3].Width = 300;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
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
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnExport.Enabled = true;
				UiCtrlGridBar1.btnCSV.Enabled = true;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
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
		mobjModel = new RFIDMapping();
		checked
		{
			int num = grdAllRecords.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					if ((grdAllRecords.GetRow(num2).RowType != RowType.GroupHeader && grdAllRecords.GetRow(num2).RowType != RowType.GroupFooter) ? true : false)
					{
						grdAllRecords.Row = num2;
						mobjModel.ItemID = Convert.ToInt32(grdAllRecords.GetValue(0).ToString());
						mobjModel.ProductCode = uiCtrlProductCode.ProductCode.ToString();
						mobjModel.RFIDDetail = new RFIDMappingDetail();
						mobjModel.RFIDDetail.RFID = grdAllRecords.GetValue(1).ToString();
						mobjModel.RFIDMappingDetail.Add(mobjModel.RFIDDetail);
					}
					num2++;
					continue;
				}
				break;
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
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		checked
		{
			try
			{
				string text = string.Empty;
				int num = grdAllRecords.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if ((grdAllRecords.GetRow(num2).RowType != RowType.GroupHeader && grdAllRecords.GetRow(num2).RowType != RowType.GroupFooter) ? true : false)
					{
						DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select RFID,Product_code from tblProductRFID inner join tblproductItem on tblProductRFID.ProductItemId = tblproductItem.Product_Item_id inner join tbldefProducts on tbldefproducts.product_id = tblproductItem.product_id where RFID='", grdAllRecords.GetRow(num2).Cells[1].Value), "'")));
						if (dataRow != null)
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(text + "\r\n", "RFID Tag "), grdAllRecords.GetRow(num2).Cells[1].Value), " is already mapped with Product ["), dataRow["Product_code"]), "]"));
						}
					}
					num2++;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Duplicate Tags: \r\n" + text);
					return false;
				}
				return true;
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				throw ex3;
			}
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			grdAllRecords.DataSource = null;
			uiCtrlProductCode.ProductCode = string.Empty;
			uiCtrlProductCode.Text = string.Empty;
			uiCtrlProductCode.ProductID = 0;
			uiCtrlProductCode.SizeID = 0;
			uiCtrlProductCode.CombinitionID = 0;
			uiCtrlProductCode.ProductItemID = 0;
			uiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			mobjDTProducts = new DataTable();
			mobjDTProducts.Columns.Add("ProductItemId", typeof(int), "");
			mobjDTProducts.Columns.Add("RFID", Type.GetType("System.String"), "");
			mobjDTProducts.Columns.Add("ProductCode", Type.GetType("System.String"), "");
			mobjDTProducts.Columns.Add("ProductName", Type.GetType("System.String"), "");
			grdAllRecords.DataSource = mobjDTProducts;
			ApplyGridSettings();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReadRFID.Text, "Read RFID Tags", TextCompare: false) != 0)
			{
				StopAutoRead_Click();
				btnReadRFID.Text = "Read RFID Tags";
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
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
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNodatatoMap"));
			}
			else if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					FillModel();
					ModUtlGlobalFunctions.ShowProgressBar("Saving....");
					if (new RFIDMappingDAL().Add(mobjModel, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType))
					{
						ReSetControls();
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex3.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReadRFID.Text, "Close", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please close reading first");
				return;
			}
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				if (grdAllRecords.RecordCount != 0)
				{
					Update();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				if (grdAllRecords.RecordCount != 0)
				{
					Delete();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReadRFID.Text, "Close", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please stop reading first.");
					return;
				}
				Dispose();
				Close();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			mobjModel = null;
		}
	}

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GetProductHelp1()
	{
		try
		{
			uiCtrlProductCode.txtProductCode.Text = uiCtrlProductCode.ProductCode;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnReadRFID_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(uiCtrlProductCode.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select a product.");
				uiCtrlProductCode.txtProductCode.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReadRFID.Text, "Read RFID Tags", TextCompare: false) == 0)
			{
				AutoRead2();
				btnReadRFID.Text = "Close";
				Sio.Instance.EventPortClosed += [SpecialName] [DebuggerStepThrough] (object obj, StringEventArg stringEventArg) =>
				{
					DspCloseMsg();
				};
				RcpProtocol.Instance.RxRspParsed += RxRspEventReceived;
				Timer1.Start();
			}
			else
			{
				StopAutoRead_Click();
				btnReadRFID.Text = "Read RFID Tags";
				Sio.Instance.EventPortClosed -= [SpecialName] [DebuggerStepThrough] (object obj, StringEventArg stringEventArg) =>
				{
					DspCloseMsg();
				};
				RcpProtocol.Instance.RxRspParsed -= RxRspEventReceived;
				Timer1.Stop();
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

	public void StopAutoRead_Click()
	{
		if (RcpProtocol.Instance.SendBytePkt(RcpProtocol.Instance.BuildCmdPacketByte(0, 55, null)))
		{
		}
	}

	private void Timer1_Tick(object sender, EventArgs e)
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

	private void frmRFIDMapping_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				btnExit.PerformClick();
			}
			else if (e.Control & (e.KeyCode == Keys.S))
			{
				btnSave.PerformClick();
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				btnNew.PerformClick();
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

	private void frmRFIDMapping_Load(object sender, EventArgs e)
	{
		try
		{
			ReSetControls();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name.ToString());
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			if (!DesignMode)
			{
				HelperSioSerialize helperSioSerialize = new HelperSioSerialize(oData);
				helperSioSerialize.LoadConfig();
				oData = helperSioSerialize.oData;
				Timer1.Start();
				Show();
				Application.DoEvents();
				uiCtrlProductCode.txtProductCode.Focus();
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[5].ToString(), "K", TextCompare: false) == 0)
							{
								TargetBand = 17;
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[5].ToString(), "U", TextCompare: false) == 0)
							{
								TargetBand = 33;
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[5].ToString(), "E", TextCompare: false) == 0)
							{
								TargetBand = 49;
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[5].ToString(), "J", TextCompare: false) == 0)
							{
								TargetBand = 65;
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[5].ToString(), "C", TextCompare: false) == 0)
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
					MessageBox.Show("there my");
					break;
				case 177:
					MessageBox.Show("there my here");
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
					MessageBox.Show("there my 2");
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
				int num10 = mobjDTProducts.Rows.Count - 1;
				int num11 = 0;
				while (true)
				{
					int num12 = num11;
					int num6 = num10;
					if (num12 > num6)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjDTProducts.Rows[num11]["RFID"].ToString().Trim(), (stringBuilder.ToString().Substring(0, 5) + "-" + stringBuilder.ToString().Substring(6)).Trim(), TextCompare: false) == 0)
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
					string value = stringBuilder.ToString().Substring(0, 5) + "-" + stringBuilder.ToString().Substring(6);
					DataRow dataRow = mobjDTProducts.NewRow();
					dataRow["ProductItemId"] = uiCtrlProductCode.ProductItemID;
					dataRow["RFID"] = value;
					dataRow["ProductCode"] = uiCtrlProductCode.ProductCode;
					dataRow["ProductName"] = uiCtrlProductCode.ProductName;
					mobjDTProducts.Rows.Add(dataRow);
					grdAllRecords.DataSource = mobjDTProducts;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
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

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			StopAutoRead_Click();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void LoadTagsAgainstSelectedProduct(string Tag)
	{
		try
		{
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}
}
