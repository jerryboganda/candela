using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Phychips.Driver;
using Phychips.Helper;
using Phychips.Rcp;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRFIDTrackingReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGrid
	{
		ProductItemId,
		ProductCode,
		RFID,
		Transaction,
		RefNo,
		TransactionDate,
		Shop
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lblHeader")]
	private Label _lblHeader;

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

	[AccessedThroughProperty("TabTrackingReport")]
	private TabControl _TabTrackingReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpLedger")]
	private GroupBox _grpLedger;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblRFID")]
	private Label _lblRFID;

	[AccessedThroughProperty("txtRFIDTag")]
	private TextBox _txtRFIDTag;

	[AccessedThroughProperty("btnReadRFID")]
	private Button _btnReadRFID;

	[AccessedThroughProperty("Timer1")]
	private System.Windows.Forms.Timer _Timer1;

	[AccessedThroughProperty("btnClear")]
	private Button _btnClear;

	[AccessedThroughProperty("TabPgRecord")]
	private TabPage _TabPgRecord;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	private NameValueCollection mobjControlList;

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual Label lblHeader
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblHeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblHeader = value;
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

	internal virtual TabControl TabTrackingReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabTrackingReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabTrackingReport = value;
		}
	}

	internal virtual TabPage TabPgCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCriteria = value;
		}
	}

	internal virtual Button btnGenerateReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click -= value2;
			}
			_btnGenerateReport = value;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpLedger
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLedger;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpLedger = value;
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

	internal virtual Label lblRFID
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRFID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRFID = value;
		}
	}

	internal virtual TextBox txtRFIDTag
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRFIDTag;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRFIDTag = value;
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

	internal virtual Button btnClear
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

	internal virtual TabPage TabPgRecord
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgRecord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgRecord = value;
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

	public frmRFIDTrackingReport()
	{
		base.KeyDown += frmRFIDTrackingReport_KeyDown;
		base.Load += frmRFIDTrackingReport_Load;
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
		this.Panel2 = new System.Windows.Forms.Panel();
		this.lblHeader = new System.Windows.Forms.Label();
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
		this.TabTrackingReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpLedger = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnReadRFID = new System.Windows.Forms.Button();
		this.lblRFID = new System.Windows.Forms.Label();
		this.txtRFIDTag = new System.Windows.Forms.TextBox();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.btnClear = new System.Windows.Forms.Button();
		this.TabPgRecord = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabTrackingReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpLedger.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgRecord.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.lblHeader);
		System.Windows.Forms.Panel panel = this.Panel2;
		System.Drawing.Point location = new System.Drawing.Point(4, 1);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		System.Drawing.Size size = new System.Drawing.Size(1020, 28);
		panel2.Size = size;
		this.Panel2.TabIndex = 20;
		this.lblHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblHeader.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblHeader;
		location = new System.Drawing.Point(0, 0);
		label.Location = location;
		this.lblHeader.Name = "lblHeader";
		System.Windows.Forms.Label label2 = this.lblHeader;
		size = new System.Drawing.Size(696, 24);
		label2.Size = size;
		this.lblHeader.TabIndex = 2;
		this.lblHeader.Text = "B-20 RFID Tracking Report";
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
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(0, 562);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 22;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 0;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 7;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 14;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 9;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 13;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 10;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 12;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 11;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabTrackingReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabTrackingReport.Controls.Add(this.TabPgCriteria);
		this.TabTrackingReport.Controls.Add(this.TabPgRecord);
		System.Windows.Forms.TabControl tabTrackingReport = this.TabTrackingReport;
		location = new System.Drawing.Point(3, 32);
		tabTrackingReport.Location = location;
		System.Windows.Forms.TabControl tabTrackingReport2 = this.TabTrackingReport;
		margin = new System.Windows.Forms.Padding(0);
		tabTrackingReport2.Margin = margin;
		this.TabTrackingReport.Name = "TabTrackingReport";
		System.Windows.Forms.TabControl tabTrackingReport3 = this.TabTrackingReport;
		location = new System.Drawing.Point(0, 0);
		tabTrackingReport3.Padding = location;
		this.TabTrackingReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabTrackingReport4 = this.TabTrackingReport;
		size = new System.Drawing.Size(1024, 530);
		tabTrackingReport4.Size = size;
		this.TabTrackingReport.TabIndex = 21;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.grpLedger);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1016, 504);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(778, 460);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 1;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpLedger.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpLedger.BackColor = System.Drawing.SystemColors.Control;
		this.grpLedger.Controls.Add(this.GroupBox1);
		System.Windows.Forms.GroupBox groupBox = this.grpLedger;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.grpLedger.Name = "grpLedger";
		System.Windows.Forms.GroupBox groupBox2 = this.grpLedger;
		size = new System.Drawing.Size(1008, 498);
		groupBox2.Size = size;
		this.grpLedger.TabIndex = 0;
		this.grpLedger.TabStop = false;
		this.GroupBox1.Controls.Add(this.btnClear);
		this.GroupBox1.Controls.Add(this.btnReadRFID);
		this.GroupBox1.Controls.Add(this.lblRFID);
		this.GroupBox1.Controls.Add(this.txtRFIDTag);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 10);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(607, 102);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button23 = this.btnReadRFID;
		location = new System.Drawing.Point(364, 26);
		button23.Location = location;
		this.btnReadRFID.Name = "btnReadRFID";
		System.Windows.Forms.Button button24 = this.btnReadRFID;
		size = new System.Drawing.Size(109, 22);
		button24.Size = size;
		this.btnReadRFID.TabIndex = 24;
		this.btnReadRFID.Text = "Read RFID Tags";
		this.btnReadRFID.UseVisualStyleBackColor = true;
		this.lblRFID.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblRFID;
		location = new System.Drawing.Point(6, 31);
		label3.Location = location;
		this.lblRFID.Name = "lblRFID";
		System.Windows.Forms.Label label4 = this.lblRFID;
		size = new System.Drawing.Size(54, 13);
		label4.Size = size;
		this.lblRFID.TabIndex = 1;
		this.lblRFID.Text = "RFID Tag";
		System.Windows.Forms.TextBox textBox = this.txtRFIDTag;
		location = new System.Drawing.Point(66, 28);
		textBox.Location = location;
		this.txtRFIDTag.Name = "txtRFIDTag";
		System.Windows.Forms.TextBox textBox2 = this.txtRFIDTag;
		size = new System.Drawing.Size(291, 20);
		textBox2.Size = size;
		this.txtRFIDTag.TabIndex = 0;
		System.Windows.Forms.Button button25 = this.btnClear;
		location = new System.Drawing.Point(479, 26);
		button25.Location = location;
		this.btnClear.Name = "btnClear";
		System.Windows.Forms.Button button26 = this.btnClear;
		size = new System.Drawing.Size(109, 22);
		button26.Size = size;
		this.btnClear.TabIndex = 25;
		this.btnClear.Text = "Clear";
		this.btnClear.UseVisualStyleBackColor = true;
		this.TabPgRecord.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgRecord = this.TabPgRecord;
		location = new System.Drawing.Point(4, 22);
		tabPgRecord.Location = location;
		this.TabPgRecord.Name = "TabPgRecord";
		System.Windows.Forms.TabPage tabPgRecord2 = this.TabPgRecord;
		margin = new System.Windows.Forms.Padding(3);
		tabPgRecord2.Padding = margin;
		System.Windows.Forms.TabPage tabPgRecord3 = this.TabPgRecord;
		size = new System.Drawing.Size(1016, 504);
		tabPgRecord3.Size = size;
		this.TabPgRecord.TabIndex = 1;
		this.TabPgRecord.Text = "Record";
		this.TabPgRecord.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 501);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 53);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 442);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(999, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 612);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabTrackingReport);
		this.Controls.Add(this.Panel2);
		this.KeyPreview = true;
		this.Name = "frmRFIDTrackingReport";
		this.Text = "B-20 RFID Tracking Report";
		this.Panel2.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.TabTrackingReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpLedger.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgRecord.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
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

	private void frmRFIDTrackingReport_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				btnExit.PerformClick();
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

	private void btnReadRFID_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(btnReadRFID.Text, "Read RFID Tags", TextCompare: false) == 0)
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

	private void frmRFIDTrackingReport_Load(object sender, EventArgs e)
	{
		try
		{
			HelperSioSerialize helperSioSerialize = new HelperSioSerialize(oData);
			helperSioSerialize.LoadConfig();
			oData = helperSioSerialize.oData;
			Timer1.Start();
			Application.DoEvents();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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
				if (!flag)
				{
					nTagCnt++;
					txtRFIDTag.Text = stringBuilder.ToString().Substring(0, 5) + "-" + stringBuilder.ToString().Substring(6);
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
			txtRFIDTag.Text = string.Empty;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			ShowResult();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Width = 150;
			grdAllRecords.RootTable.Columns[2].Width = 250;
			grdAllRecords.RootTable.Columns[3].Width = 100;
			grdAllRecords.RootTable.Columns[4].Width = 100;
			grdAllRecords.RootTable.Columns[5].Width = 200;
			grdAllRecords.RootTable.Columns[6].Width = 200;
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].Caption = "Ref.No.";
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
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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
		try
		{
			if (Operators.CompareString(txtRFIDTag.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please scan a RFID tag first.");
				txtRFIDTag.Focus();
				result = false;
				return result;
			}
			result = true;
			return result;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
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

	public string FunAddReportCriteria()
	{
		string result = default(string);
		return result;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public void FunAddReportPramaters()
	{
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void ShowResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (IsValidate())
			{
				Cursor = Cursors.WaitCursor;
				Application.DoEvents();
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				stringBuilder.AppendLine(" Select TransactionTables.ProductItemId,ProductCode, TransactionTables.RFID, TransactionTables.TransactionType [Transaction], TransactionTables.RefNo, TransactionTables.TransactionDate,TransactionTables.Shop_Name [Shop] ");
				stringBuilder.AppendLine(" from tblproductrfid ProductRFID inner join ");
				stringBuilder.AppendLine(" ( ");
				stringBuilder.AppendLine(" Select ProductItemId,RFID,'GRN' as TransactionType, GrnId as [RefNo], bill_date as [TransactionDate], tbldefshops.shop_name Shop_name ");
				stringBuilder.AppendLine(" from tblGRNRFID inner join tbldefshops on tblgrnrfid.shopid= tbldefshops.shop_id ");
				stringBuilder.AppendLine(" inner join tblSupplierInvoice on tblSupplierInvoice.batch_no = tblGRNRFID.GRNID And tblSupplierInvoice.shop_id = tblGRNRFID.ShopID ");
				stringBuilder.AppendLine(" where RFID='" + txtRFIDTag.Text + "'");
				stringBuilder.AppendLine(" Union ");
				stringBuilder.AppendLine(" Select ProductItemId,RFID,Case when Qty<0 then 'Return' else 'Sale' end as TransactionType, SaleID as [RefNo], sale_date as [TransactionDate], tbldefshops.shop_name Shop_name ");
				stringBuilder.AppendLine(" from tblSaleRFID inner join tbldefshops on tblSaleRFID.shopid= tbldefshops.shop_id ");
				stringBuilder.AppendLine(" inner join tblSales on tblSales.sale_id = tblSaleRFID.SaleID And tblSales.shop_id = tblSaleRFID.ShopID ");
				stringBuilder.AppendLine(" where RFID='" + txtRFIDTag.Text + "'");
				stringBuilder.AppendLine(" Union ");
				stringBuilder.AppendLine(" Select ProductItemId,RFID,'Audit' as TransactionType, AuditID as [RefNo], check_date as [TransactionDate], tbldefshops.shop_name Shop_name ");
				stringBuilder.AppendLine(" from tblAuditRFID inner join tbldefshops on tblAuditRFID.shopid= tbldefshops.shop_id ");
				stringBuilder.AppendLine(" inner join tblphysicalInventorychecks on tblphysicalInventorychecks.pcheck_id = tblAuditRFID.AuditID And tblphysicalInventorychecks.shop_id = tblAuditRFID.ShopID ");
				stringBuilder.AppendLine(" where RFID='" + txtRFIDTag.Text + "'");
				stringBuilder.AppendLine(" Union ");
				stringBuilder.AppendLine(" Select ProductItemId,RFID,Status as TransactionType, STRID as [RefNo], dispatch_date TransactionDate, tbldefshops.shop_name as Shop_name ");
				stringBuilder.AppendLine(" from tblSTRRFID inner join tblstrs on tblstrs.str_id = tblSTRRFID.STRID ");
				stringBuilder.AppendLine(" inner join tbldefshops on tblstrs.dispatch_Shop_id= tbldefshops.shop_id  ");
				stringBuilder.AppendLine(" where RFID='" + txtRFIDTag.Text + "' And Status = 'Dispatch'");
				stringBuilder.AppendLine(" Union ");
				stringBuilder.AppendLine(" Select ProductItemId,RFID,Status as TransactionType, STRID as [RefNo], receive_date TransactionDate, tbldefshops.shop_name as Shop_name ");
				stringBuilder.AppendLine(" from tblSTRRFID inner join  tblstrs on tblstrs.str_id = tblSTRRFID.STRID  ");
				stringBuilder.AppendLine(" inner join tbldefshops on tblstrs.receive_Shop_id= tbldefshops.shop_id  ");
				stringBuilder.AppendLine(" where RFID='" + txtRFIDTag.Text + "' And Status = 'Receive'");
				stringBuilder.AppendLine(" )TransactionTables on ProductRFID.RFID = TransactionTables.RFID");
				stringBuilder.AppendLine(" order by TransactionTables.TransactionDate asc ");
				DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				UiCtrlGridBar1.txtGridTitle.Text = $"RFID Tracking Report";
				if (dataTable.Rows.Count > 0)
				{
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure(retrieveChildTables: true);
					ApplyGridSettings();
					TabTrackingReport.SelectTab(TabPgRecord);
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex3;
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}
}
