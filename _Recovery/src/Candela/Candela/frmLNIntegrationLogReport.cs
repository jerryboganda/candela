using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmLNIntegrationLogReport : Form, IGeneral
{
	public enum EnumGridHelp
	{
		pkid = 0,
		documentname = 1,
		shopid = 2,
		documentid = 3,
		message = 4,
		requestData = 6,
		completeDataSynced = 7,
		requestTime = 8,
		responseTime = 9,
		created = 5
	}

	public enum EnumGridError
	{
		pkid,
		documentname,
		shopid,
		documentid,
		message,
		requestData,
		created,
		requestTime,
		responseTime,
		Push,
		Delete
	}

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

	[AccessedThroughProperty("CachedrptMembershipMailingLabel1")]
	private CachedrptMembershipMailingLabel _CachedrptMembershipMailingLabel1;

	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	[AccessedThroughProperty("tabErrorLogs")]
	private TabPage _tabErrorLogs;

	[AccessedThroughProperty("lblEconnectDownloadLog")]
	private Label _lblEconnectDownloadLog;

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

	[AccessedThroughProperty("tabSuccessLogs")]
	private TabPage _tabSuccessLogs;

	[AccessedThroughProperty("lblWebstoreReplicaitonLog")]
	private Label _lblWebstoreReplicaitonLog;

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

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("RadioBtnYesterday")]
	private RadioButton _RadioBtnYesterday;

	[AccessedThroughProperty("RadioBtn30Days")]
	private RadioButton _RadioBtn30Days;

	[AccessedThroughProperty("RadioBtn3Days")]
	private RadioButton _RadioBtn3Days;

	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	[AccessedThroughProperty("RadioButton3")]
	private RadioButton _RadioButton3;

	[AccessedThroughProperty("RadioButton2")]
	private RadioButton _RadioButton2;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("RadioBtnAll")]
	private RadioButton _RadioBtnAll;

	[AccessedThroughProperty("RadioButton4")]
	private RadioButton _RadioButton4;

	private NameValueCollection mobjControlList;

	private string strQry;

	private DALReports objDALReport;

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
			_Timer1 = value;
		}
	}

	internal virtual TabPage tabErrorLogs
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabErrorLogs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabErrorLogs = value;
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
			ColumnActionEventHandler value2 = grdAllRecordsForEconnect_ColumnButtonClick;
			if (_grdAllRecordsForEconnect != null)
			{
				_grdAllRecordsForEconnect.ColumnButtonClick -= value2;
			}
			_grdAllRecordsForEconnect = value;
			if (_grdAllRecordsForEconnect != null)
			{
				_grdAllRecordsForEconnect.ColumnButtonClick += value2;
			}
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

	internal virtual TabPage tabSuccessLogs
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabSuccessLogs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabSuccessLogs = value;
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

	internal virtual RadioButton RadioBtnYesterday
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioBtnYesterday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioBtnYesterday = value;
		}
	}

	internal virtual RadioButton RadioBtn30Days
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioBtn30Days;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioBtn30Days = value;
		}
	}

	internal virtual RadioButton RadioBtn3Days
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioBtn3Days;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioBtn3Days = value;
		}
	}

	internal virtual RadioButton RadioButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton1 = value;
		}
	}

	internal virtual RadioButton RadioButton3
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton3 = value;
		}
	}

	internal virtual RadioButton RadioButton2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton2 = value;
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	internal virtual RadioButton RadioBtnAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioBtnAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioBtnAll = value;
		}
	}

	internal virtual RadioButton RadioButton4
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton4 = value;
		}
	}

	public frmLNIntegrationLogReport()
	{
		base.KeyDown += frmLNIntegrationLogReport_KeyDown;
		base.Load += frmLNIntegrationLogReport_Load;
		__ENCAddToList(this);
		strQry = string.Empty;
		objDALReport = new DALReports();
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
		this.CachedrptMembershipMailingLabel1 = new Candela.CachedrptMembershipMailingLabel();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.tabErrorLogs = new System.Windows.Forms.TabPage();
		this.RadioButton4 = new System.Windows.Forms.RadioButton();
		this.RadioButton3 = new System.Windows.Forms.RadioButton();
		this.RadioButton2 = new System.Windows.Forms.RadioButton();
		this.RadioButton1 = new System.Windows.Forms.RadioButton();
		this.lblEconnectDownloadLog = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnClearLogEconnect = new System.Windows.Forms.Button();
		this.btnChkLogEconnect = new System.Windows.Forms.Button();
		this.grdAllRecordsForEconnect = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.tabSuccessLogs = new System.Windows.Forms.TabPage();
		this.RadioBtnAll = new System.Windows.Forms.RadioButton();
		this.RadioBtn30Days = new System.Windows.Forms.RadioButton();
		this.RadioBtn3Days = new System.Windows.Forms.RadioButton();
		this.RadioBtnYesterday = new System.Windows.Forms.RadioButton();
		this.lblWebstoreReplicaitonLog = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnClearLogWebstore = new System.Windows.Forms.Button();
		this.btnChkLogWebstore = new System.Windows.Forms.Button();
		this.grdAllRecordsForWebStore = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.Panel1.SuspendLayout();
		this.tabErrorLogs.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsForEconnect).BeginInit();
		this.tabSuccessLogs.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsForWebStore).BeginInit();
		this.TabControl1.SuspendLayout();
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
		this.ToolTip1.SetToolTip(this.btnExit, "Exit");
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
		this.tabErrorLogs.Controls.Add(this.RadioButton4);
		this.tabErrorLogs.Controls.Add(this.RadioButton3);
		this.tabErrorLogs.Controls.Add(this.RadioButton2);
		this.tabErrorLogs.Controls.Add(this.RadioButton1);
		this.tabErrorLogs.Controls.Add(this.lblEconnectDownloadLog);
		this.tabErrorLogs.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage = this.tabErrorLogs;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		System.Windows.Forms.TabPage tabPage2 = this.tabErrorLogs;
		margin = new System.Windows.Forms.Padding(0);
		tabPage2.Margin = margin;
		this.tabErrorLogs.Name = "tabErrorLogs";
		System.Windows.Forms.TabPage tabPage3 = this.tabErrorLogs;
		size = new System.Drawing.Size(1020, 535);
		tabPage3.Size = size;
		this.tabErrorLogs.TabIndex = 4;
		this.tabErrorLogs.Text = "LN Integration Error Logs";
		this.tabErrorLogs.UseVisualStyleBackColor = true;
		this.RadioButton4.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton = this.RadioButton4;
		location = new System.Drawing.Point(842, 23);
		radioButton.Location = location;
		System.Windows.Forms.RadioButton radioButton2 = this.RadioButton4;
		margin = new System.Windows.Forms.Padding(0);
		radioButton2.Margin = margin;
		this.RadioButton4.Name = "RadioButton4";
		System.Windows.Forms.RadioButton radioButton3 = this.RadioButton4;
		size = new System.Drawing.Size(121, 17);
		radioButton3.Size = size;
		this.RadioButton4.TabIndex = 17;
		this.RadioButton4.Text = "All";
		this.RadioButton4.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
		this.RadioButton4.UseVisualStyleBackColor = true;
		this.RadioButton3.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton4 = this.RadioButton3;
		location = new System.Drawing.Point(721, 23);
		radioButton4.Location = location;
		System.Windows.Forms.RadioButton radioButton5 = this.RadioButton3;
		margin = new System.Windows.Forms.Padding(0);
		radioButton5.Margin = margin;
		this.RadioButton3.Name = "RadioButton3";
		System.Windows.Forms.RadioButton radioButton6 = this.RadioButton3;
		size = new System.Drawing.Size(121, 17);
		radioButton6.Size = size;
		this.RadioButton3.TabIndex = 16;
		this.RadioButton3.Text = "Last 30 Days";
		this.RadioButton3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
		this.RadioButton3.UseVisualStyleBackColor = true;
		this.RadioButton2.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.RadioButton2.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.RadioButton2;
		location = new System.Drawing.Point(456, 23);
		radioButton7.Location = location;
		System.Windows.Forms.RadioButton radioButton8 = this.RadioButton2;
		margin = new System.Windows.Forms.Padding(0);
		radioButton8.Margin = margin;
		this.RadioButton2.Name = "RadioButton2";
		System.Windows.Forms.RadioButton radioButton9 = this.RadioButton2;
		size = new System.Drawing.Size(121, 17);
		radioButton9.Size = size;
		this.RadioButton2.TabIndex = 15;
		this.RadioButton2.TabStop = true;
		this.RadioButton2.Text = "Last 3 Days";
		this.RadioButton2.UseVisualStyleBackColor = true;
		this.RadioButton1.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton10 = this.RadioButton1;
		location = new System.Drawing.Point(598, 23);
		radioButton10.Location = location;
		System.Windows.Forms.RadioButton radioButton11 = this.RadioButton1;
		margin = new System.Windows.Forms.Padding(0);
		radioButton11.Margin = margin;
		this.RadioButton1.Name = "RadioButton1";
		System.Windows.Forms.RadioButton radioButton12 = this.RadioButton1;
		size = new System.Drawing.Size(121, 17);
		radioButton12.Size = size;
		this.RadioButton1.TabIndex = 15;
		this.RadioButton1.Text = "1 Week";
		this.RadioButton1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
		this.RadioButton1.UseVisualStyleBackColor = true;
		this.lblEconnectDownloadLog.AutoSize = true;
		this.lblEconnectDownloadLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblEconnectDownloadLog.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label = this.lblEconnectDownloadLog;
		location = new System.Drawing.Point(8, 15);
		label.Location = location;
		this.lblEconnectDownloadLog.Name = "lblEconnectDownloadLog";
		System.Windows.Forms.Label label2 = this.lblEconnectDownloadLog;
		size = new System.Drawing.Size(253, 25);
		label2.Size = size;
		this.lblEconnectDownloadLog.TabIndex = 14;
		this.lblEconnectDownloadLog.Text = "LN Integration Error Logs";
		this.GroupBox3.Controls.Add(this.btnClearLogEconnect);
		this.GroupBox3.Controls.Add(this.btnChkLogEconnect);
		this.GroupBox3.Controls.Add(this.grdAllRecordsForEconnect);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(4, 45);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 483);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 10;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button21 = this.btnClearLogEconnect;
		location = new System.Drawing.Point(863, 431);
		button21.Location = location;
		this.btnClearLogEconnect.Name = "btnClearLogEconnect";
		System.Windows.Forms.Button button22 = this.btnClearLogEconnect;
		size = new System.Drawing.Size(142, 44);
		button22.Size = size;
		this.btnClearLogEconnect.TabIndex = 6;
		this.btnClearLogEconnect.Text = "Clear Log";
		this.btnClearLogEconnect.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnChkLogEconnect;
		location = new System.Drawing.Point(715, 431);
		button23.Location = location;
		this.btnChkLogEconnect.Name = "btnChkLogEconnect";
		System.Windows.Forms.Button button24 = this.btnChkLogEconnect;
		size = new System.Drawing.Size(142, 44);
		button24.Size = size;
		this.btnChkLogEconnect.TabIndex = 5;
		this.btnChkLogEconnect.Text = "Check Log";
		this.btnChkLogEconnect.UseVisualStyleBackColor = true;
		this.grdAllRecordsForEconnect.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecordsForEconnect.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecordsForEconnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecordsForEconnect.GroupByBoxVisible = false;
		this.grdAllRecordsForEconnect.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecordsForEconnect;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdAllRecordsForEconnect.Name = "grdAllRecordsForEconnect";
		this.grdAllRecordsForEconnect.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecordsForEconnect;
		size = new System.Drawing.Size(999, 385);
		gridEX2.Size = size;
		this.grdAllRecordsForEconnect.TabIndex = 4;
		this.grdAllRecordsForEconnect.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecordsForEconnect.Tag = "NotSearchScreen";
		this.grdAllRecordsForEconnect.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdAllRecordsForEconnect;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar3.TabIndex = 3;
		this.UiCtrlGridBar3.TabStop = false;
		this.tabSuccessLogs.Controls.Add(this.RadioBtnAll);
		this.tabSuccessLogs.Controls.Add(this.RadioBtn30Days);
		this.tabSuccessLogs.Controls.Add(this.RadioBtn3Days);
		this.tabSuccessLogs.Controls.Add(this.RadioBtnYesterday);
		this.tabSuccessLogs.Controls.Add(this.lblWebstoreReplicaitonLog);
		this.tabSuccessLogs.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage4 = this.tabSuccessLogs;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		System.Windows.Forms.TabPage tabPage5 = this.tabSuccessLogs;
		margin = new System.Windows.Forms.Padding(0);
		tabPage5.Margin = margin;
		this.tabSuccessLogs.Name = "tabSuccessLogs";
		System.Windows.Forms.TabPage tabPage6 = this.tabSuccessLogs;
		size = new System.Drawing.Size(1020, 535);
		tabPage6.Size = size;
		this.tabSuccessLogs.TabIndex = 2;
		this.tabSuccessLogs.Text = "LN Integration Success Logs";
		this.tabSuccessLogs.UseVisualStyleBackColor = true;
		this.RadioBtnAll.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioBtnAll = this.RadioBtnAll;
		location = new System.Drawing.Point(806, 25);
		radioBtnAll.Location = location;
		System.Windows.Forms.RadioButton radioBtnAll2 = this.RadioBtnAll;
		margin = new System.Windows.Forms.Padding(0);
		radioBtnAll2.Margin = margin;
		this.RadioBtnAll.Name = "RadioBtnAll";
		System.Windows.Forms.RadioButton radioBtnAll3 = this.RadioBtnAll;
		size = new System.Drawing.Size(121, 17);
		radioBtnAll3.Size = size;
		this.RadioBtnAll.TabIndex = 16;
		this.RadioBtnAll.Text = "All";
		this.RadioBtnAll.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
		this.RadioBtnAll.UseVisualStyleBackColor = true;
		this.RadioBtn30Days.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioBtn30Days = this.RadioBtn30Days;
		location = new System.Drawing.Point(685, 23);
		radioBtn30Days.Location = location;
		System.Windows.Forms.RadioButton radioBtn30Days2 = this.RadioBtn30Days;
		margin = new System.Windows.Forms.Padding(0);
		radioBtn30Days2.Margin = margin;
		this.RadioBtn30Days.Name = "RadioBtn30Days";
		System.Windows.Forms.RadioButton radioBtn30Days3 = this.RadioBtn30Days;
		size = new System.Drawing.Size(121, 17);
		radioBtn30Days3.Size = size;
		this.RadioBtn30Days.TabIndex = 15;
		this.RadioBtn30Days.Text = "Last 30 Days";
		this.RadioBtn30Days.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
		this.RadioBtn30Days.UseVisualStyleBackColor = true;
		this.RadioBtn3Days.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.RadioBtn3Days.Checked = true;
		System.Windows.Forms.RadioButton radioBtn3Days = this.RadioBtn3Days;
		location = new System.Drawing.Point(443, 22);
		radioBtn3Days.Location = location;
		System.Windows.Forms.RadioButton radioBtn3Days2 = this.RadioBtn3Days;
		margin = new System.Windows.Forms.Padding(0);
		radioBtn3Days2.Margin = margin;
		this.RadioBtn3Days.Name = "RadioBtn3Days";
		System.Windows.Forms.RadioButton radioBtn3Days3 = this.RadioBtn3Days;
		size = new System.Drawing.Size(121, 17);
		radioBtn3Days3.Size = size;
		this.RadioBtn3Days.TabIndex = 14;
		this.RadioBtn3Days.TabStop = true;
		this.RadioBtn3Days.Text = "Last 3 Days";
		this.RadioBtn3Days.UseVisualStyleBackColor = true;
		this.RadioBtnYesterday.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioBtnYesterday = this.RadioBtnYesterday;
		location = new System.Drawing.Point(564, 22);
		radioBtnYesterday.Location = location;
		System.Windows.Forms.RadioButton radioBtnYesterday2 = this.RadioBtnYesterday;
		margin = new System.Windows.Forms.Padding(0);
		radioBtnYesterday2.Margin = margin;
		this.RadioBtnYesterday.Name = "RadioBtnYesterday";
		System.Windows.Forms.RadioButton radioBtnYesterday3 = this.RadioBtnYesterday;
		size = new System.Drawing.Size(121, 17);
		radioBtnYesterday3.Size = size;
		this.RadioBtnYesterday.TabIndex = 13;
		this.RadioBtnYesterday.Text = "1 Week";
		this.RadioBtnYesterday.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
		this.RadioBtnYesterday.UseVisualStyleBackColor = true;
		this.lblWebstoreReplicaitonLog.AutoSize = true;
		this.lblWebstoreReplicaitonLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWebstoreReplicaitonLog.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label3 = this.lblWebstoreReplicaitonLog;
		location = new System.Drawing.Point(8, 15);
		label3.Location = location;
		this.lblWebstoreReplicaitonLog.Name = "lblWebstoreReplicaitonLog";
		System.Windows.Forms.Label label4 = this.lblWebstoreReplicaitonLog;
		size = new System.Drawing.Size(289, 25);
		label4.Size = size;
		this.lblWebstoreReplicaitonLog.TabIndex = 11;
		this.lblWebstoreReplicaitonLog.Text = "LN Integration Success Logs";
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
		this.TabControl1.Controls.Add(this.tabSuccessLogs);
		this.TabControl1.Controls.Add(this.tabErrorLogs);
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
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 610);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmLNIntegrationLogReport";
		this.Text = "K-14  LN Integration Data Log Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.tabErrorLogs.ResumeLayout(false);
		this.tabErrorLogs.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsForEconnect).EndInit();
		this.tabSuccessLogs.ResumeLayout(false);
		this.tabSuccessLogs.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsForWebStore).EndInit();
		this.TabControl1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmLNIntegrationLogReport_KeyDown(object sender, KeyEventArgs e)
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

	private void frmLNIntegrationLogReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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
			if (TabControl1.SelectedTab == tabSuccessLogs)
			{
				grdAllRecordsForWebStore.RootTable.Columns[0].Visible = false;
				grdAllRecordsForWebStore.RootTable.Columns[1].Width = 150;
				grdAllRecordsForWebStore.RootTable.Columns[4].Width = 300;
				grdAllRecordsForWebStore.RootTable.Columns[5].Width = 150;
				grdAllRecordsForWebStore.RootTable.Columns[8].Width = 150;
				grdAllRecordsForWebStore.RootTable.Columns[9].Width = 150;
				grdAllRecordsForWebStore.RootTable.Columns[6].Width = 287;
				grdAllRecordsForWebStore.RootTable.Columns[7].Width = 125;
				grdAllRecordsForWebStore.RootTable.Columns[5].FormatString = "dd-MMM-yyyy hh:mm:ss tt";
				grdAllRecordsForWebStore.RootTable.Columns[8].FormatString = "dd-MMM-yyyy hh:mm:ss tt";
				grdAllRecordsForWebStore.RootTable.Columns[9].FormatString = "dd-MMM-yyyy hh:mm:ss tt";
				return;
			}
			grdAllRecordsForEconnect.RootTable.Columns[0].Visible = false;
			grdAllRecordsForEconnect.RootTable.Columns[1].Width = 150;
			grdAllRecordsForEconnect.RootTable.Columns[5].Width = 312;
			grdAllRecordsForEconnect.RootTable.Columns[4].Width = 300;
			grdAllRecordsForEconnect.RootTable.Columns[6].Width = 150;
			grdAllRecordsForEconnect.RootTable.Columns[7].Width = 150;
			grdAllRecordsForEconnect.RootTable.Columns[8].Width = 150;
			grdAllRecordsForEconnect.RootTable.Columns[9].Selectable = true;
			grdAllRecordsForEconnect.RootTable.Columns[9].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecordsForEconnect.RootTable.Columns[9].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecordsForEconnect.RootTable.Columns[9].ButtonText = "Move To Success";
			grdAllRecordsForEconnect.RootTable.Columns[9].Visible = true;
			grdAllRecordsForEconnect.RootTable.Columns[9].Width = 100;
			grdAllRecordsForEconnect.RootTable.Columns[10].Selectable = true;
			grdAllRecordsForEconnect.RootTable.Columns[10].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecordsForEconnect.RootTable.Columns[10].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecordsForEconnect.RootTable.Columns[10].ButtonText = "Delete";
			grdAllRecordsForEconnect.RootTable.Columns[10].Visible = true;
			grdAllRecordsForEconnect.RootTable.Columns[10].Width = 100;
			grdAllRecordsForEconnect.RootTable.Columns[6].FormatString = "dd-MMM-yyyy hh:mm:ss tt";
			grdAllRecordsForEconnect.RootTable.Columns[7].FormatString = "dd-MMM-yyyy hh:mm:ss tt";
			grdAllRecordsForEconnect.RootTable.Columns[8].FormatString = "dd-MMM-yyyy hh:mm:ss tt";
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			btnLast.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnFirst.Enabled = false;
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
		if (RadioBtnYesterday.Checked)
		{
			strQry = "select * from tblLNIntegrationLog where cast(created as date)>'" + DateTime.Now.AddDays(-7.0).ToString("yyyy-MM-dd") + "' order by created desc";
		}
		else if (RadioBtn3Days.Checked)
		{
			strQry = "select * from tblLNIntegrationLog where cast(created as date)>'" + DateTime.Now.AddDays(-3.0).ToString("yyyy-MM-dd") + "' order by created desc";
		}
		else if (RadioBtn30Days.Checked)
		{
			strQry = "select * from tblLNIntegrationLog where cast(created as date)>'" + DateTime.Now.AddDays(-30.0).ToString("yyyy-MM-dd") + "' order by created desc";
		}
		else if (RadioBtnAll.Checked)
		{
			strQry = "select * from tblLNIntegrationLog order by created desc";
		}
		DataTable dataTable = new DALReports().GetDataTable(strQry);
		if (dataTable.Rows.Count > 0)
		{
			foreach (DataRow row in dataTable.Rows)
			{
				if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblsales", TextCompare: false))
				{
					row["documentname"] = "Cash Sale";
				}
				else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblMemberReceipts_JV", TextCompare: false))
				{
					row["documentname"] = "Advance Order (Cash Sale)";
				}
				else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblSalesLineItemsAdvanceOrders", TextCompare: false))
				{
					row["documentname"] = "Advance Order (Credit Sale)";
				}
				else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblSalesLineItems", TextCompare: false))
				{
					row["documentname"] = "Non Credit Sale";
				}
				else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblSalesLineItems(Credit)", TextCompare: false))
				{
					row["documentname"] = "Credit Sales";
				}
				else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblTourMaster", TextCompare: false))
				{
					row["documentname"] = "Tour Guide";
				}
				else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblSTRs", TextCompare: false))
				{
					row["documentname"] = "Str";
				}
				else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblPhysicalInventoryChecks", TextCompare: false))
				{
					row["documentname"] = "Audit";
				}
			}
			grdAllRecordsForWebStore.DataSource = dataTable;
			grdAllRecordsForWebStore.RetrieveStructure();
			ApplyGridSettings();
		}
		else
		{
			grdAllRecordsForWebStore.DataSource = null;
			grdAllRecordsForWebStore.RetrieveStructure();
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoRecordFound"));
		}
	}

	private void btnClearLogWebstore_Click(object sender, EventArgs e)
	{
		try
		{
			grdAllRecordsForWebStore.DataSource = null;
			grdAllRecordsForWebStore.RetrieveStructure();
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
		try
		{
			if (RadioButton1.Checked)
			{
				strQry = "select * from tblLNIntegrationErrorLog where cast(created as date)>'" + DateTime.Now.AddDays(-7.0).ToString("yyyy-MM-dd") + "' order by created desc";
			}
			else if (RadioButton2.Checked)
			{
				strQry = "select * from tblLNIntegrationErrorLog where cast(created as date)>'" + DateTime.Now.AddDays(-3.0).ToString("yyyy-MM-dd") + "' order by created desc";
			}
			else if (RadioButton3.Checked)
			{
				strQry = "select * from tblLNIntegrationErrorLog where cast(created as date)>'" + DateTime.Now.AddDays(-30.0).ToString("yyyy-MM-dd") + "' order by created desc";
			}
			else if (RadioButton4.Checked)
			{
				strQry = "select * from tblLNIntegrationErrorLog order by created desc";
			}
			DataTable dataTable = new DALReports().GetDataTable(strQry);
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblsales", TextCompare: false))
					{
						row["documentname"] = "Cash Sale";
					}
					else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblMemberReceipts_JV", TextCompare: false))
					{
						row["documentname"] = "Advance Order (Cash Sale)";
					}
					else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblSalesLineItemsAdvanceOrders", TextCompare: false))
					{
						row["documentname"] = "Advance Order (Credit Sale)";
					}
					else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblSalesLineItems", TextCompare: false))
					{
						row["documentname"] = "Non Credit Sale";
					}
					else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblSalesLineItems(Credit)", TextCompare: false))
					{
						row["documentname"] = "Credit Sales";
					}
					else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblTourMaster", TextCompare: false))
					{
						row["documentname"] = "Tour Guide";
					}
					else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblSTRs", TextCompare: false))
					{
						row["documentname"] = "Str";
					}
					else if (Operators.ConditionalCompareObjectEqual(row["documentname"], "tblPhysicalInventoryChecks", TextCompare: false))
					{
						row["documentname"] = "Audit";
					}
				}
				DataColumn column = new DataColumn("Push", typeof(string));
				dataTable.Columns.Add(column);
				DataColumn column2 = new DataColumn("Delete", typeof(string));
				dataTable.Columns.Add(column2);
				grdAllRecordsForEconnect.DataSource = dataTable;
				grdAllRecordsForEconnect.RetrieveStructure();
				ApplyGridSettings();
			}
			else
			{
				grdAllRecordsForEconnect.DataSource = null;
				grdAllRecordsForEconnect.RetrieveStructure();
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoRecordFound"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnClearLogEconnect_Click(object sender, EventArgs e)
	{
		try
		{
			grdAllRecordsForEconnect.DataSource = null;
			grdAllRecordsForEconnect.RetrieveStructure();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecordsForEconnect_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		grdAllRecordsForEconnect.UpdateData();
		object obj = (DataTable)grdAllRecordsForEconnect.DataSource;
		int num = Conversions.ToInteger(grdAllRecordsForEconnect.GetRow().Cells[0].Value);
		int num2 = Conversions.ToInteger(grdAllRecordsForEconnect.GetRow().Cells[2].Value);
		int num3 = Conversions.ToInteger(grdAllRecordsForEconnect.GetRow().Cells[3].Value);
		string text = Conversions.ToString(grdAllRecordsForEconnect.GetRow().Cells[1].Value);
		if (Operators.CompareString(e.Column.Key, "Delete", TextCompare: false) == 0)
		{
			if (ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to delete it permanentaly ?".ToString(), MessageBoxDefaultButton.Button1) == DialogResult.Yes)
			{
				string text2 = "";
				text2 = "Delete from tblLNIntegrationErrorLog where pkid=" + Conversions.ToString(num);
				objDALReport.ExecuteQuery(text2);
				ModUtlGlobalFunctions.ShowInformationMessage("Record has been removed permanently");
				grdAllRecordsForEconnect.Refetch();
			}
			return;
		}
		DataRow[] array = (DataRow[])NewLateBinding.LateGet(obj, null, "Select", new object[1] { "pkid=" + Conversions.ToString(num) + "" }, null, null, null);
		string text3 = Conversions.ToString(array[0]["documentname"]);
		if (Operators.ConditionalCompareObjectEqual(array[0]["documentname"], "Cash Sale", TextCompare: false))
		{
			text3 = "tblsales";
		}
		else if (Operators.ConditionalCompareObjectEqual(array[0]["documentname"], "Advance Order (Cash Sale)", TextCompare: false))
		{
			text3 = "tblMemberReceipts_JV";
		}
		else if (Operators.ConditionalCompareObjectEqual(array[0]["documentname"], "Advance Order (Credit Sale)", TextCompare: false))
		{
			text3 = "tblSalesLineItemsAdvanceOrders";
		}
		else if (Operators.ConditionalCompareObjectEqual(array[0]["documentname"], "Non Credit Sale", TextCompare: false))
		{
			text3 = "tblSalesLineItems";
		}
		else if (Operators.ConditionalCompareObjectEqual(array[0]["documentname"], "Credit Sales", TextCompare: false))
		{
			text3 = "tblSalesLineItems(Credit)";
		}
		else if (Operators.ConditionalCompareObjectEqual(array[0]["documentname"], "Tour Guide", TextCompare: false))
		{
			text3 = "tblTourMaster";
		}
		else if (Operators.ConditionalCompareObjectEqual(array[0]["documentname"], "Str", TextCompare: false))
		{
			text3 = "tblSTRs";
		}
		else if (Operators.ConditionalCompareObjectEqual(array[0]["documentname"], "Audit", TextCompare: false))
		{
			text3 = "tblPhysicalInventoryChecks";
		}
		string strSql = "Select * from tblLNIntegrationLog where documentname='" + text3 + "' and shopid=" + Conversions.ToString(num2) + " and documentid=" + Conversions.ToString(num3) + "";
		DataTable dataTable = new DALReports().GetDataTable(strSql);
		if ((dataTable == null) | (dataTable.Rows.Count == 0))
		{
			strSql = "";
			strSql = "insert into tblLNIntegrationLog (documentname,shopid,documentid,message,requestData,completeDataSynced) values('" + text3 + "'," + Conversions.ToString(num2) + "," + Conversions.ToString(num3) + ",'Manually','',1)";
			objDALReport.ExecuteQuery(strSql);
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDataPushed"));
		}
		else
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAlreadyInserted"));
		}
		grdAllRecordsForEconnect.DataSource = RuntimeHelpers.GetObjectValue(obj);
	}
}
