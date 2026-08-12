using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmReplicationLog : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("tabAutoReplilcationLog")]
	private TabPage _tabAutoReplilcationLog;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnClearLog")]
	private Button _btnClearLog;

	[AccessedThroughProperty("btnCheckLog")]
	private Button _btnCheckLog;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("lblAutoReplicationLog")]
	private Label _lblAutoReplicationLog;

	[AccessedThroughProperty("tabWebstoreLog")]
	private TabPage _tabWebstoreLog;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnClearLogWebstore")]
	private Button _btnClearLogWebstore;

	[AccessedThroughProperty("btnChkLogWebstore")]
	private Button _btnChkLogWebstore;

	[AccessedThroughProperty("grdAllRecordsForWebStore")]
	private GridEX _grdAllRecordsForWebStore;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("CachedrptMembershipMailingLabel1")]
	private CachedrptMembershipMailingLabel _CachedrptMembershipMailingLabel1;

	[AccessedThroughProperty("lblTime")]
	private Label _lblTime;

	[AccessedThroughProperty("lblTimer")]
	private Label _lblTimer;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	[AccessedThroughProperty("tabEconnectLog")]
	private TabPage _tabEconnectLog;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnClearLogEconnect")]
	private Button _btnClearLogEconnect;

	[AccessedThroughProperty("btnChkLogEconnect")]
	private Button _btnChkLogEconnect;

	[AccessedThroughProperty("grdAllRecordsForEconnect")]
	private GridEX _grdAllRecordsForEconnect;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("optOrders")]
	private RadioButton _optOrders;

	[AccessedThroughProperty("optCustomers")]
	private RadioButton _optCustomers;

	[AccessedThroughProperty("lblWebstoreReplicaitonLog")]
	private Label _lblWebstoreReplicaitonLog;

	[AccessedThroughProperty("lblEconnectDownloadLog")]
	private Label _lblEconnectDownloadLog;

	private NameValueCollection mobjControlList;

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

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage tabAutoReplilcationLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabAutoReplilcationLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabAutoReplilcationLog = value;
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

	internal virtual Button btnClearLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClearLog_Click;
			if (_btnClearLog != null)
			{
				_btnClearLog.Click -= value2;
			}
			_btnClearLog = value;
			if (_btnClearLog != null)
			{
				_btnClearLog.Click += value2;
			}
		}
	}

	internal virtual Button btnCheckLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCheckLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCheckLog_Click;
			if (_btnCheckLog != null)
			{
				_btnCheckLog.Click -= value2;
			}
			_btnCheckLog = value;
			if (_btnCheckLog != null)
			{
				_btnCheckLog.Click += value2;
			}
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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
			}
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

	internal virtual Label lblAutoReplicationLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAutoReplicationLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAutoReplicationLog = value;
		}
	}

	internal virtual TabPage tabWebstoreLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabWebstoreLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabWebstoreLog = value;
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

	internal virtual Button btnClearLogWebstore
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearLogWebstore;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClearLogWebstore_Click;
			if (_btnClearLogWebstore != null)
			{
				_btnClearLogWebstore.Click -= value2;
			}
			_btnClearLogWebstore = value;
			if (_btnClearLogWebstore != null)
			{
				_btnClearLogWebstore.Click += value2;
			}
		}
	}

	internal virtual Button btnChkLogWebstore
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnChkLogWebstore;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnChkLogWebstore_Click;
			if (_btnChkLogWebstore != null)
			{
				_btnChkLogWebstore.Click -= value2;
			}
			_btnChkLogWebstore = value;
			if (_btnChkLogWebstore != null)
			{
				_btnChkLogWebstore.Click += value2;
			}
		}
	}

	internal virtual GridEX grdAllRecordsForWebStore
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecordsForWebStore;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecordsForWebStore = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
		}
	}

	internal virtual CachedrptMembershipMailingLabel CachedrptMembershipMailingLabel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CachedrptMembershipMailingLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CachedrptMembershipMailingLabel1 = value;
		}
	}

	internal virtual Label lblTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTime = value;
		}
	}

	internal virtual Label lblTimer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTimer = value;
		}
	}

	internal virtual Label lblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatus = value;
		}
	}

	internal virtual Timer Timer1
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

	internal virtual TabPage tabEconnectLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabEconnectLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabEconnectLog = value;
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

	internal virtual Button btnClearLogEconnect
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearLogEconnect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClearLogEconnect_Click;
			if (_btnClearLogEconnect != null)
			{
				_btnClearLogEconnect.Click -= value2;
			}
			_btnClearLogEconnect = value;
			if (_btnClearLogEconnect != null)
			{
				_btnClearLogEconnect.Click += value2;
			}
		}
	}

	internal virtual Button btnChkLogEconnect
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnChkLogEconnect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnChkLogEconnect_Click;
			if (_btnChkLogEconnect != null)
			{
				_btnChkLogEconnect.Click -= value2;
			}
			_btnChkLogEconnect = value;
			if (_btnChkLogEconnect != null)
			{
				_btnChkLogEconnect.Click += value2;
			}
		}
	}

	internal virtual GridEX grdAllRecordsForEconnect
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecordsForEconnect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecordsForEconnect = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar3 = value;
		}
	}

	internal virtual RadioButton optOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optOrders = value;
		}
	}

	internal virtual RadioButton optCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCustomers = value;
		}
	}

	internal virtual Label lblWebstoreReplicaitonLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblWebstoreReplicaitonLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblWebstoreReplicaitonLog = value;
		}
	}

	internal virtual Label lblEconnectDownloadLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEconnectDownloadLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEconnectDownloadLog = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReplicationLog()
	{
		base.Load += frmReplicationLog_Load;
		base.KeyDown += frmReplicationLog_KeyDown;
		base.FormClosed += frmReplicationLog_FormClosed;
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
		this.components = new System.ComponentModel.Container();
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
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.tabAutoReplilcationLog = new System.Windows.Forms.TabPage();
		this.lblTime = new System.Windows.Forms.Label();
		this.lblTimer = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnClearLog = new System.Windows.Forms.Button();
		this.btnCheckLog = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.lblAutoReplicationLog = new System.Windows.Forms.Label();
		this.tabWebstoreLog = new System.Windows.Forms.TabPage();
		this.lblWebstoreReplicaitonLog = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnClearLogWebstore = new System.Windows.Forms.Button();
		this.btnChkLogWebstore = new System.Windows.Forms.Button();
		this.grdAllRecordsForWebStore = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.tabEconnectLog = new System.Windows.Forms.TabPage();
		this.lblEconnectDownloadLog = new System.Windows.Forms.Label();
		this.optCustomers = new System.Windows.Forms.RadioButton();
		this.optOrders = new System.Windows.Forms.RadioButton();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnClearLogEconnect = new System.Windows.Forms.Button();
		this.btnChkLogEconnect = new System.Windows.Forms.Button();
		this.grdAllRecordsForEconnect = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.CachedrptMembershipMailingLabel1 = new Candela.CachedrptMembershipMailingLabel();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.Panel1.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.tabAutoReplilcationLog.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.tabWebstoreLog.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsForWebStore).BeginInit();
		this.tabEconnectLog.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsForEconnect).BeginInit();
		this.SuspendLayout();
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
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(1, 557);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1027, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 9;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabControl1.Controls.Add(this.tabAutoReplilcationLog);
		this.TabControl1.Controls.Add(this.tabWebstoreLog);
		this.TabControl1.Controls.Add(this.tabEconnectLog);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(8, 1);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.TabControl1.Name = "TabControl1";
		System.Windows.Forms.TabControl tabControl3 = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.TabControl1;
		size = new System.Drawing.Size(1028, 561);
		tabControl4.Size = size;
		this.TabControl1.TabIndex = 8;
		this.tabAutoReplilcationLog.Controls.Add(this.lblTime);
		this.tabAutoReplilcationLog.Controls.Add(this.lblTimer);
		this.tabAutoReplilcationLog.Controls.Add(this.lblStatus);
		this.tabAutoReplilcationLog.Controls.Add(this.GroupBox2);
		this.tabAutoReplilcationLog.Controls.Add(this.lblAutoReplicationLog);
		System.Windows.Forms.TabPage tabPage = this.tabAutoReplilcationLog;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		System.Windows.Forms.TabPage tabPage2 = this.tabAutoReplilcationLog;
		margin = new System.Windows.Forms.Padding(0);
		tabPage2.Margin = margin;
		this.tabAutoReplilcationLog.Name = "tabAutoReplilcationLog";
		System.Windows.Forms.TabPage tabPage3 = this.tabAutoReplilcationLog;
		size = new System.Drawing.Size(1020, 535);
		tabPage3.Size = size;
		this.tabAutoReplilcationLog.TabIndex = 0;
		this.tabAutoReplilcationLog.Text = "Replication Log";
		this.tabAutoReplilcationLog.UseVisualStyleBackColor = true;
		this.lblTime.AutoSize = true;
		this.lblTime.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label = this.lblTime;
		location = new System.Drawing.Point(806, 6);
		label.Location = location;
		this.lblTime.Name = "lblTime";
		System.Windows.Forms.Label label2 = this.lblTime;
		size = new System.Drawing.Size(40, 13);
		label2.Size = size;
		this.lblTime.TabIndex = 13;
		this.lblTime.Text = "lblTime";
		this.lblTimer.AutoSize = true;
		this.lblTimer.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label3 = this.lblTimer;
		location = new System.Drawing.Point(524, 6);
		label3.Location = location;
		this.lblTimer.Name = "lblTimer";
		System.Windows.Forms.Label label4 = this.lblTimer;
		size = new System.Drawing.Size(43, 13);
		label4.Size = size;
		this.lblTimer.TabIndex = 12;
		this.lblTimer.Text = "lblTimer";
		this.lblStatus.AutoSize = true;
		this.lblStatus.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label5 = this.lblStatus;
		location = new System.Drawing.Point(524, 24);
		label5.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label6 = this.lblStatus;
		size = new System.Drawing.Size(47, 13);
		label6.Size = size;
		this.lblStatus.TabIndex = 11;
		this.lblStatus.Text = "lblStatus";
		this.GroupBox2.Controls.Add(this.btnClearLog);
		this.GroupBox2.Controls.Add(this.btnCheckLog);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(5, 45);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 483);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 10;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button21 = this.btnClearLog;
		location = new System.Drawing.Point(863, 431);
		button21.Location = location;
		this.btnClearLog.Name = "btnClearLog";
		System.Windows.Forms.Button button22 = this.btnClearLog;
		size = new System.Drawing.Size(142, 44);
		button22.Size = size;
		this.btnClearLog.TabIndex = 6;
		this.btnClearLog.Text = "Clear Log";
		this.btnClearLog.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnCheckLog;
		location = new System.Drawing.Point(715, 431);
		button23.Location = location;
		this.btnCheckLog.Name = "btnCheckLog";
		System.Windows.Forms.Button button24 = this.btnCheckLog;
		size = new System.Drawing.Size(142, 44);
		button24.Size = size;
		this.btnCheckLog.TabIndex = 5;
		this.btnCheckLog.Text = "Check Log";
		this.btnCheckLog.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 385);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.lblAutoReplicationLog.AutoSize = true;
		this.lblAutoReplicationLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAutoReplicationLog.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label7 = this.lblAutoReplicationLog;
		location = new System.Drawing.Point(8, 15);
		label7.Location = location;
		this.lblAutoReplicationLog.Name = "lblAutoReplicationLog";
		System.Windows.Forms.Label label8 = this.lblAutoReplicationLog;
		size = new System.Drawing.Size(160, 25);
		label8.Size = size;
		this.lblAutoReplicationLog.TabIndex = 3;
		this.lblAutoReplicationLog.Text = "Replication Log";
		this.tabWebstoreLog.Controls.Add(this.lblWebstoreReplicaitonLog);
		this.tabWebstoreLog.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage4 = this.tabWebstoreLog;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		System.Windows.Forms.TabPage tabPage5 = this.tabWebstoreLog;
		margin = new System.Windows.Forms.Padding(0);
		tabPage5.Margin = margin;
		this.tabWebstoreLog.Name = "tabWebstoreLog";
		System.Windows.Forms.TabPage tabPage6 = this.tabWebstoreLog;
		size = new System.Drawing.Size(1020, 535);
		tabPage6.Size = size;
		this.tabWebstoreLog.TabIndex = 2;
		this.tabWebstoreLog.Text = "Econnect Replication Log";
		this.tabWebstoreLog.UseVisualStyleBackColor = true;
		this.lblWebstoreReplicaitonLog.AutoSize = true;
		this.lblWebstoreReplicaitonLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWebstoreReplicaitonLog.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label9 = this.lblWebstoreReplicaitonLog;
		location = new System.Drawing.Point(8, 15);
		label9.Location = location;
		this.lblWebstoreReplicaitonLog.Name = "lblWebstoreReplicaitonLog";
		System.Windows.Forms.Label label10 = this.lblWebstoreReplicaitonLog;
		size = new System.Drawing.Size(256, 25);
		label10.Size = size;
		this.lblWebstoreReplicaitonLog.TabIndex = 11;
		this.lblWebstoreReplicaitonLog.Text = "Econnect Replication Log";
		this.GroupBox1.Controls.Add(this.btnClearLogWebstore);
		this.GroupBox1.Controls.Add(this.btnChkLogWebstore);
		this.GroupBox1.Controls.Add(this.grdAllRecordsForWebStore);
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 45);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1011, 483);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 10;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button25 = this.btnClearLogWebstore;
		location = new System.Drawing.Point(863, 431);
		button25.Location = location;
		this.btnClearLogWebstore.Name = "btnClearLogWebstore";
		System.Windows.Forms.Button button26 = this.btnClearLogWebstore;
		size = new System.Drawing.Size(142, 44);
		button26.Size = size;
		this.btnClearLogWebstore.TabIndex = 6;
		this.btnClearLogWebstore.Text = "Clear Log";
		this.btnClearLogWebstore.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnChkLogWebstore;
		location = new System.Drawing.Point(715, 431);
		button27.Location = location;
		this.btnChkLogWebstore.Name = "btnChkLogWebstore";
		System.Windows.Forms.Button button28 = this.btnChkLogWebstore;
		size = new System.Drawing.Size(142, 44);
		button28.Size = size;
		this.btnChkLogWebstore.TabIndex = 5;
		this.btnChkLogWebstore.Text = "Check Log";
		this.btnChkLogWebstore.UseVisualStyleBackColor = true;
		this.grdAllRecordsForWebStore.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecordsForWebStore.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecordsForWebStore.EmptyRows = true;
		this.grdAllRecordsForWebStore.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecordsForWebStore.GroupByBoxVisible = false;
		this.grdAllRecordsForWebStore.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecordsForWebStore;
		location = new System.Drawing.Point(6, 40);
		gridEX3.Location = location;
		this.grdAllRecordsForWebStore.Name = "grdAllRecordsForWebStore";
		this.grdAllRecordsForWebStore.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecordsForWebStore;
		size = new System.Drawing.Size(999, 385);
		gridEX4.Size = size;
		this.grdAllRecordsForWebStore.TabIndex = 4;
		this.grdAllRecordsForWebStore.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecordsForWebStore.Tag = "NotSearchScreen";
		this.grdAllRecordsForWebStore.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecordsForWebStore;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 3;
		this.UiCtrlGridBar2.TabStop = false;
		this.tabEconnectLog.Controls.Add(this.lblEconnectDownloadLog);
		this.tabEconnectLog.Controls.Add(this.optCustomers);
		this.tabEconnectLog.Controls.Add(this.optOrders);
		this.tabEconnectLog.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage7 = this.tabEconnectLog;
		location = new System.Drawing.Point(4, 22);
		tabPage7.Location = location;
		System.Windows.Forms.TabPage tabPage8 = this.tabEconnectLog;
		margin = new System.Windows.Forms.Padding(0);
		tabPage8.Margin = margin;
		this.tabEconnectLog.Name = "tabEconnectLog";
		System.Windows.Forms.TabPage tabPage9 = this.tabEconnectLog;
		size = new System.Drawing.Size(1020, 535);
		tabPage9.Size = size;
		this.tabEconnectLog.TabIndex = 4;
		this.tabEconnectLog.Text = "Econnect Download Log";
		this.tabEconnectLog.UseVisualStyleBackColor = true;
		this.lblEconnectDownloadLog.AutoSize = true;
		this.lblEconnectDownloadLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblEconnectDownloadLog.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label11 = this.lblEconnectDownloadLog;
		location = new System.Drawing.Point(26, 18);
		label11.Location = location;
		this.lblEconnectDownloadLog.Name = "lblEconnectDownloadLog";
		System.Windows.Forms.Label label12 = this.lblEconnectDownloadLog;
		size = new System.Drawing.Size(245, 25);
		label12.Size = size;
		this.lblEconnectDownloadLog.TabIndex = 14;
		this.lblEconnectDownloadLog.Text = "Econnect Download Log";
		this.optCustomers.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton = this.optCustomers;
		location = new System.Drawing.Point(587, 22);
		radioButton.Location = location;
		System.Windows.Forms.RadioButton radioButton2 = this.optCustomers;
		margin = new System.Windows.Forms.Padding(0);
		radioButton2.Margin = margin;
		this.optCustomers.Name = "optCustomers";
		System.Windows.Forms.RadioButton radioButton3 = this.optCustomers;
		size = new System.Drawing.Size(121, 17);
		radioButton3.Size = size;
		this.optCustomers.TabIndex = 13;
		this.optCustomers.Text = "Customers";
		this.optCustomers.UseVisualStyleBackColor = true;
		this.optOrders.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optOrders.Checked = true;
		System.Windows.Forms.RadioButton radioButton4 = this.optOrders;
		location = new System.Drawing.Point(417, 23);
		radioButton4.Location = location;
		System.Windows.Forms.RadioButton radioButton5 = this.optOrders;
		margin = new System.Windows.Forms.Padding(0);
		radioButton5.Margin = margin;
		this.optOrders.Name = "optOrders";
		System.Windows.Forms.RadioButton radioButton6 = this.optOrders;
		size = new System.Drawing.Size(121, 17);
		radioButton6.Size = size;
		this.optOrders.TabIndex = 12;
		this.optOrders.TabStop = true;
		this.optOrders.Text = "Orders";
		this.optOrders.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
		this.optOrders.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.btnClearLogEconnect);
		this.GroupBox3.Controls.Add(this.btnChkLogEconnect);
		this.GroupBox3.Controls.Add(this.grdAllRecordsForEconnect);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(4, 45);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 483);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 10;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button29 = this.btnClearLogEconnect;
		location = new System.Drawing.Point(863, 431);
		button29.Location = location;
		this.btnClearLogEconnect.Name = "btnClearLogEconnect";
		System.Windows.Forms.Button button30 = this.btnClearLogEconnect;
		size = new System.Drawing.Size(142, 44);
		button30.Size = size;
		this.btnClearLogEconnect.TabIndex = 6;
		this.btnClearLogEconnect.Text = "Clear Log";
		this.btnClearLogEconnect.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnChkLogEconnect;
		location = new System.Drawing.Point(715, 431);
		button31.Location = location;
		this.btnChkLogEconnect.Name = "btnChkLogEconnect";
		System.Windows.Forms.Button button32 = this.btnChkLogEconnect;
		size = new System.Drawing.Size(142, 44);
		button32.Size = size;
		this.btnChkLogEconnect.TabIndex = 5;
		this.btnChkLogEconnect.Text = "Check Log";
		this.btnChkLogEconnect.UseVisualStyleBackColor = true;
		this.grdAllRecordsForEconnect.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecordsForEconnect.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecordsForEconnect.EmptyRows = true;
		this.grdAllRecordsForEconnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecordsForEconnect.GroupByBoxVisible = false;
		this.grdAllRecordsForEconnect.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdAllRecordsForEconnect;
		location = new System.Drawing.Point(6, 40);
		gridEX5.Location = location;
		this.grdAllRecordsForEconnect.Name = "grdAllRecordsForEconnect";
		this.grdAllRecordsForEconnect.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdAllRecordsForEconnect;
		size = new System.Drawing.Size(999, 385);
		gridEX6.Size = size;
		this.grdAllRecordsForEconnect.TabIndex = 4;
		this.grdAllRecordsForEconnect.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecordsForEconnect.Tag = "NotSearchScreen";
		this.grdAllRecordsForEconnect.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdAllRecordsForEconnect;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar3.TabIndex = 3;
		this.UiCtrlGridBar3.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 610);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmReplicationLog";
		this.Text = "Replication Log (New Way DataTransfer)";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.tabAutoReplilcationLog.ResumeLayout(false);
		this.tabAutoReplilcationLog.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.tabWebstoreLog.ResumeLayout(false);
		this.tabWebstoreLog.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsForWebStore).EndInit();
		this.tabEconnectLog.ResumeLayout(false);
		this.tabEconnectLog.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsForEconnect).EndInit();
		this.ResumeLayout(false);
	}

	private void btnCheckLog_Click(object sender, EventArgs e)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			DataTable dataTable = new DataTable();
			dataTable = (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3 || !ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop) && 0 == 0) ? global::Utility.Utility.GetSystemEventLog("CandelaProcessingByHO", SQLHelper.CON_STR) : global::Utility.Utility.GetSystemEventLog("AutoDataSynchAtShopWS", SQLHelper.CON_STR));
			if (dataTable.Rows.Count > 0)
			{
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				grdAllRecords.RootTable.Columns["Time"].Width = 150;
				grdAllRecords.RootTable.Columns["Detail"].Width = 500;
			}
			else
			{
				grdAllRecords.DataSource = null;
				grdAllRecords.RetrieveStructure();
			}
			ApplyGridSettings();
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
			Cursor = Cursors.Default;
		}
	}

	private void frmReplicationLog_KeyDown(object sender, KeyEventArgs e)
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

	public static string GetLastSyncCompletedTime()
	{
		try
		{
			string strSql = ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) ? "  select top (1) convert(varchar(8), logdate, 108) as time from tbleventlog where logmessage like '%Auto Data Sync Next Run%' order by logid desc " : "  select top (1) convert(varchar(8), logdate, 108) as time from tbleventlog where logmessage = 'Backgroud worker done' order by logid desc ");
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				return dataRow["time"].ToString();
			}
			return "00:00:00";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static string GetSyncStatus()
	{
		try
		{
			string strSql = "  select top (1) logmessage as msg  from tbleventlog order by logid desc ";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				string text = dataRow["msg"].ToString();
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3)
				{
					if (Operators.CompareString(text, "Backgroud worker done", TextCompare: false) == 0)
					{
						return "Status : Idle";
					}
					return "Status : In Process : " + text;
				}
				if (text.Contains("Auto Data Sync Next Run"))
				{
					return "Status : In Process";
				}
				return "Status : In Process : " + text;
			}
			return "Status : Data Sync not started";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		try
		{
			lblTimer.Text = "Last Data Sync Completed at " + GetLastSyncCompletedTime();
			lblStatus.Text = GetSyncStatus().ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmReplicationLog_FormClosed(object sender, FormClosedEventArgs e)
	{
		try
		{
			Timer1.Stop();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmReplicationLog_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			lblAutoReplicationLog.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Bold);
			lblWebstoreReplicaitonLog.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Bold);
			lblEconnectDownloadLog.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Bold);
			if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("Candela_Web_Id")) == 0.0)
			{
				TabControl1.TabPages.Remove(tabWebstoreLog);
			}
			if ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("3"))
			{
				lblTime.Text = "Data Sync after every " + Conversions.ToString(Conversion.Val(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "Shop_Auto_Replication").ToString())) + " minute(s)";
			}
			else if (((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("2")) | ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("1")))
			{
				lblTime.Text = "Data Sync after every " + Conversions.ToString(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("IsNewWayTransfer").ToString())) + " minute(s)";
			}
			Timer1.Interval = 1000;
			Timer1.Start();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnClearLog_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No record exist");
			}
			else if (ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure you want to clear log?", MessageBoxDefaultButton.Button2) == DialogResult.Yes)
			{
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3 && ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop) ? true : false)
				{
					global::Utility.Utility.DeleteEventLog("AutoDataSynchAtShopWS", SQLHelper.CON_STR);
				}
				else
				{
					global::Utility.Utility.DeleteEventLog("CandelaProcessingByHO", SQLHelper.CON_STR);
				}
				grdAllRecords.DataSource = null;
				grdAllRecords.RetrieveStructure();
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

	public void ApplyWebStoreGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecordsForWebStore.FilterMode = FilterMode.Automatic;
			if (grdAllRecordsForWebStore.RootTable != null)
			{
				grdAllRecordsForWebStore.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
				grdAllRecordsForWebStore.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdAllRecordsForWebStore.RootTable.Columns["Detail"], ConditionOperator.BeginsWith, "Data uploaded successfully!");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Green;
				grdAllRecordsForWebStore.RootTable.FormatConditions.Add(gridEXFormatCondition);
				gridEXFormatCondition = new GridEXFormatCondition(grdAllRecordsForWebStore.RootTable.Columns["Detail"], ConditionOperator.Contains, "Error");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdAllRecordsForWebStore.RootTable.FormatConditions.Add(gridEXFormatCondition);
				grdAllRecordsForWebStore.RootTable.Columns[0].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				UiCtrlGridBar2.txtGridTitle.Text = "Webstore Replication Log Report";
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

	public void ApplyEconnectGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecordsForEconnect.FilterMode = FilterMode.Automatic;
			if (grdAllRecordsForEconnect.RootTable != null)
			{
				grdAllRecordsForEconnect.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
				grdAllRecordsForEconnect.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdAllRecordsForEconnect.RootTable.Columns["Detail"], ConditionOperator.BeginsWith, "Data uploaded successfully!");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Green;
				grdAllRecordsForEconnect.RootTable.FormatConditions.Add(gridEXFormatCondition);
				gridEXFormatCondition = new GridEXFormatCondition(grdAllRecordsForEconnect.RootTable.Columns["Detail"], ConditionOperator.Contains, "Error");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdAllRecordsForEconnect.RootTable.FormatConditions.Add(gridEXFormatCondition);
				grdAllRecordsForEconnect.RootTable.Columns[0].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				UiCtrlGridBar3.txtGridTitle.Text = "Econnect Download Log Report";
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.FilterMode = FilterMode.Automatic;
			if (grdAllRecords.RootTable != null)
			{
				grdAllRecords.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns["Detail"], ConditionOperator.BeginsWith, "Replication has been done ");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Green;
				grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
				gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns["Detail"], ConditionOperator.Contains, "Error");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
				gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns["Detail"], ConditionOperator.Contains, "Exception");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
				gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns["Detail"], ConditionOperator.BeginsWith, "Prepare data at Head Office completed, status: Fail.");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
				gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns["Detail"], ConditionOperator.Contains, "Data sync has stopped working");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
				UiCtrlGridBar1.txtGridTitle.Text = "Candela Replication Log Report [NewWay DataTransfer]";
				grdAllRecords.RootTable.Columns[0].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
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
			if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
				grdAllRecords.AllowEdit = InheritableBoolean.True;
				grdAllRecordsForWebStore.Enabled = true;
			}
			else if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
			}
			else if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			else if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
				UiCtrlGridBar3.btnPrint.Enabled = false;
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
		try
		{
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
				break;
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.GetRow() != null)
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

	private void btnChkLogWebstore_Click(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable();
		if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("Candela_Web_Id")) == 0.0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Webstore is not configured.");
			return;
		}
		dataTable = global::Utility.Utility.GetSystemEventLog("WebstoreCandela", SQLHelper.CON_STR);
		if (dataTable.Rows.Count > 0)
		{
			grdAllRecordsForWebStore.DataSource = dataTable;
			grdAllRecordsForWebStore.RetrieveStructure();
			grdAllRecordsForWebStore.RootTable.Columns["Time"].Width = 150;
			grdAllRecordsForWebStore.RootTable.Columns["Detail"].Width = 500;
		}
		else
		{
			grdAllRecordsForWebStore.DataSource = null;
			grdAllRecordsForWebStore.RetrieveStructure();
		}
		ApplyWebStoreGridSettings();
	}

	private void btnClearLogWebstore_Click(object sender, EventArgs e)
	{
		try
		{
			if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("Candela_Web_Id")) == 0.0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Webstore is not configured.");
			}
			else if (grdAllRecordsForWebStore.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No record exist for Webstore");
			}
			else if (ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure you want to clear log?", MessageBoxDefaultButton.Button2) == DialogResult.Yes)
			{
				global::Utility.Utility.DeleteEventLog("WebstoreCandela", SQLHelper.CON_STR);
				grdAllRecordsForWebStore.DataSource = null;
				grdAllRecordsForWebStore.RetrieveStructure();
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

	private void btnChkLogEconnect_Click(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable();
		if (optOrders.Checked)
		{
			if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("Candela_Web_Id")) == 0.0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Webstore is not configured.");
				return;
			}
			dataTable = global::Utility.Utility.GetSystemEventLog("WebstoreCandela-Download", SQLHelper.CON_STR);
			if (dataTable.Rows.Count > 0)
			{
				grdAllRecordsForEconnect.DataSource = dataTable;
				grdAllRecordsForEconnect.RetrieveStructure();
				grdAllRecordsForEconnect.RootTable.Columns["Time"].Width = 150;
				grdAllRecordsForEconnect.RootTable.Columns["Detail"].Width = 500;
			}
			else
			{
				grdAllRecordsForEconnect.DataSource = null;
				grdAllRecordsForEconnect.RetrieveStructure();
			}
			ApplyEconnectGridSettings();
		}
		else
		{
			if (!optCustomers.Checked)
			{
				return;
			}
			if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("Candela_Web_Id")) == 0.0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Webstore is not configured.");
				return;
			}
			dataTable = global::Utility.Utility.GetSystemEventLog("WebstoreCandela-Download-Customers", SQLHelper.CON_STR);
			if (dataTable.Rows.Count > 0)
			{
				grdAllRecordsForEconnect.DataSource = dataTable;
				grdAllRecordsForEconnect.RetrieveStructure();
				grdAllRecordsForEconnect.RootTable.Columns["Time"].Width = 150;
				grdAllRecordsForEconnect.RootTable.Columns["Detail"].Width = 500;
			}
			else
			{
				grdAllRecordsForEconnect.DataSource = null;
				grdAllRecordsForEconnect.RetrieveStructure();
			}
			ApplyEconnectGridSettings();
		}
	}

	private void btnClearLogEconnect_Click(object sender, EventArgs e)
	{
		try
		{
			if (optOrders.Checked)
			{
				if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("Candela_Web_Id")) == 0.0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Webstore is not configured.");
				}
				else if (grdAllRecordsForEconnect.RowCount <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("No record exist for Econnect");
				}
				else if (ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure you want to clear log?", MessageBoxDefaultButton.Button2) == DialogResult.Yes)
				{
					global::Utility.Utility.DeleteEventLog("WebstoreCandela-Download", SQLHelper.CON_STR);
					grdAllRecordsForEconnect.DataSource = null;
					grdAllRecordsForEconnect.RetrieveStructure();
				}
			}
			else if (optCustomers.Checked)
			{
				if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("Candela_Web_Id")) == 0.0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Webstore is not configured.");
				}
				else if (grdAllRecordsForEconnect.RowCount <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("No record exist for Econnect");
				}
				else if (ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure you want to clear log?", MessageBoxDefaultButton.Button2) == DialogResult.Yes)
				{
					global::Utility.Utility.DeleteEventLog("WebstoreCandela-Download-Customers", SQLHelper.CON_STR);
					grdAllRecordsForEconnect.DataSource = null;
					grdAllRecordsForEconnect.RetrieveStructure();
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
}
