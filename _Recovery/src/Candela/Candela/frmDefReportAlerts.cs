using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDefReportAlerts : Form, IGeneral
{
	private enum EnumGridLineItems
	{
		AlertId,
		AlertName,
		Daily,
		Weekly,
		Monthly,
		UserList,
		ReportTemplateList,
		GeneratedTime
	}

	private enum EnumGridStrConfigurations
	{
		shopId,
		shopName,
		AutoAlertSTREmailAddress,
		AutoRcvStrDays1,
		AutoRcvStrDays2,
		AutoEmailRcvDays1,
		AutoEmailRcvDays2,
		AutoEmailDispatchDays1,
		AutoEmailDispatchDays2
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabAlerts")]
	private TabControl _TabAlerts;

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

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("LinkLabel3")]
	private LinkLabel _LinkLabel3;

	[AccessedThroughProperty("LinkLabel2")]
	private LinkLabel _LinkLabel2;

	[AccessedThroughProperty("LinkLabel1")]
	private LinkLabel _LinkLabel1;

	[AccessedThroughProperty("CheckBox3")]
	private CheckBox _CheckBox3;

	[AccessedThroughProperty("CheckBox2")]
	private CheckBox _CheckBox2;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("UiListControl2")]
	private uiListControl _UiListControl2;

	[AccessedThroughProperty("UiListControl1")]
	private uiListControl _UiListControl1;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnHelpForKeys")]
	private Button _btnHelpForKeys;

	[AccessedThroughProperty("TabPgAutoSTRReceiveConfiguration")]
	private TabPage _TabPgAutoSTRReceiveConfiguration;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdAutoStrReceiveConfiguration")]
	private GridEX _grdAutoStrReceiveConfiguration;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtHOEmailAddress")]
	private TextBox _txtHOEmailAddress;

	[AccessedThroughProperty("btnUpdateSTRConfig")]
	private Button _btnUpdateSTRConfig;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpEmailAlertTime")]
	private DateTimePicker _dtpEmailAlertTime;

	[AccessedThroughProperty("dtpSTRRcvTime")]
	private DateTimePicker _dtpSTRRcvTime;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnSysConfig")]
	private ToolStripMenuItem _btnSysConfig;

	[AccessedThroughProperty("btnSecurityUser")]
	private ToolStripMenuItem _btnSecurityUser;

	[AccessedThroughProperty("btnStoreDef")]
	private ToolStripMenuItem _btnStoreDef;

	[AccessedThroughProperty("btnC31")]
	private ToolStripMenuItem _btnC31;

	[AccessedThroughProperty("btnC42")]
	private ToolStripMenuItem _btnC42;

	[AccessedThroughProperty("btnD26")]
	private ToolStripMenuItem _btnD26;

	[AccessedThroughProperty("btnE17")]
	private ToolStripMenuItem _btnE17;

	[AccessedThroughProperty("btnF03")]
	private ToolStripMenuItem _btnF03;

	private NameValueCollection mobjControlList;

	private ReportAlerts mobjModel;

	private int intPkId;

	internal virtual TabControl TabAlerts
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabAlerts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabAlerts_SelectedIndexChanged;
			if (_TabAlerts != null)
			{
				_TabAlerts.SelectedIndexChanged -= value2;
			}
			_TabAlerts = value;
			if (_TabAlerts != null)
			{
				_TabAlerts.SelectedIndexChanged += value2;
			}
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

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtName = value;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnLast != null)
			{
				_btnLast.Click -= value2;
			}
			_btnLast = value;
			if (_btnLast != null)
			{
				_btnLast.Click += value2;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnFirst != null)
			{
				_btnFirst.Click -= value2;
			}
			_btnFirst = value;
			if (_btnFirst != null)
			{
				_btnFirst.Click += value2;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
			}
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

	internal virtual LinkLabel LinkLabel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkLabel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel3_LinkClicked;
			if (_LinkLabel3 != null)
			{
				_LinkLabel3.LinkClicked -= value2;
			}
			_LinkLabel3 = value;
			if (_LinkLabel3 != null)
			{
				_LinkLabel3.LinkClicked += value2;
			}
		}
	}

	internal virtual LinkLabel LinkLabel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkLabel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel2_LinkClicked;
			if (_LinkLabel2 != null)
			{
				_LinkLabel2.LinkClicked -= value2;
			}
			_LinkLabel2 = value;
			if (_LinkLabel2 != null)
			{
				_LinkLabel2.LinkClicked += value2;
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

	internal virtual CheckBox CheckBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox3_CheckedChanged;
			if (_CheckBox3 != null)
			{
				_CheckBox3.CheckedChanged -= value2;
			}
			_CheckBox3 = value;
			if (_CheckBox3 != null)
			{
				_CheckBox3.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox CheckBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox2 = value;
		}
	}

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox1 = value;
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

	internal virtual uiListControl UiListControl2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiListControl2 = value;
		}
	}

	internal virtual uiListControl UiListControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiListControl1 = value;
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
			EventHandler value2 = ComboBox1_SelectedIndexChanged;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged -= value2;
			}
			_ComboBox1 = value;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged += value2;
			}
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

	internal virtual Button btnHelpForKeys
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelpForKeys;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelpForKeys_Click;
			if (_btnHelpForKeys != null)
			{
				_btnHelpForKeys.Click -= value2;
			}
			_btnHelpForKeys = value;
			if (_btnHelpForKeys != null)
			{
				_btnHelpForKeys.Click += value2;
			}
		}
	}

	internal virtual TabPage TabPgAutoSTRReceiveConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAutoSTRReceiveConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAutoSTRReceiveConfiguration = value;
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

	internal virtual GridEX grdAutoStrReceiveConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAutoStrReceiveConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAutoStrReceiveConfiguration = value;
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

	internal virtual TextBox txtHOEmailAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHOEmailAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHOEmailAddress = value;
		}
	}

	internal virtual Button btnUpdateSTRConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateSTRConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateSTRConfig_Click;
			if (_btnUpdateSTRConfig != null)
			{
				_btnUpdateSTRConfig.Click -= value2;
			}
			_btnUpdateSTRConfig = value;
			if (_btnUpdateSTRConfig != null)
			{
				_btnUpdateSTRConfig.Click += value2;
			}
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

	internal virtual DateTimePicker dtpEmailAlertTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEmailAlertTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEmailAlertTime = value;
		}
	}

	internal virtual DateTimePicker dtpSTRRcvTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSTRRcvTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSTRRcvTime = value;
		}
	}

	internal virtual ToolStrip ToolStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip1 = value;
		}
	}

	internal virtual ToolStripSplitButton btnReports
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReports;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnReports = value;
		}
	}

	internal virtual ToolStripMenuItem btnSysConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSysConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSysConfig_Click;
			if (_btnSysConfig != null)
			{
				_btnSysConfig.Click -= value2;
			}
			_btnSysConfig = value;
			if (_btnSysConfig != null)
			{
				_btnSysConfig.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSecurityUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSecurityUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSecurityUser_Click;
			if (_btnSecurityUser != null)
			{
				_btnSecurityUser.Click -= value2;
			}
			_btnSecurityUser = value;
			if (_btnSecurityUser != null)
			{
				_btnSecurityUser.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnStoreDef
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStoreDef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnStoreDef_Click;
			if (_btnStoreDef != null)
			{
				_btnStoreDef.Click -= value2;
			}
			_btnStoreDef = value;
			if (_btnStoreDef != null)
			{
				_btnStoreDef.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnC31
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnC31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnC31_Click;
			if (_btnC31 != null)
			{
				_btnC31.Click -= value2;
			}
			_btnC31 = value;
			if (_btnC31 != null)
			{
				_btnC31.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnC42
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnC42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnC42_Click;
			if (_btnC42 != null)
			{
				_btnC42.Click -= value2;
			}
			_btnC42 = value;
			if (_btnC42 != null)
			{
				_btnC42.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnD26
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnD26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnD26_Click;
			if (_btnD26 != null)
			{
				_btnD26.Click -= value2;
			}
			_btnD26 = value;
			if (_btnD26 != null)
			{
				_btnD26.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnE17
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnE17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnE17_Click;
			if (_btnE17 != null)
			{
				_btnE17.Click -= value2;
			}
			_btnE17 = value;
			if (_btnE17 != null)
			{
				_btnE17.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnF03
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnF03;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnF03_Click;
			if (_btnF03 != null)
			{
				_btnF03.Click -= value2;
			}
			_btnF03 = value;
			if (_btnF03 != null)
			{
				_btnF03.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmDefReportAlerts()
	{
		base.Activated += frmDefLineItem_Activated;
		base.FormClosing += frmDefReportAlerts_FormClosing;
		base.InputLanguageChanging += frmDefLineItem_InputLanguageChanging;
		base.KeyDown += frmDefLineItem_KeyDown;
		base.Load += frmDefLineItem_Load;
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDefReportAlerts));
		this.TabAlerts = new System.Windows.Forms.TabControl();
		this.TabPgCity = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnHelpForKeys = new System.Windows.Forms.Button();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.UiListControl2 = new Candela.uiListControl();
		this.UiListControl1 = new Candela.uiListControl();
		this.LinkLabel3 = new System.Windows.Forms.LinkLabel();
		this.LinkLabel2 = new System.Windows.Forms.LinkLabel();
		this.LinkLabel1 = new System.Windows.Forms.LinkLabel();
		this.CheckBox3 = new System.Windows.Forms.CheckBox();
		this.CheckBox2 = new System.Windows.Forms.CheckBox();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblName = new System.Windows.Forms.Label();
		this.TabPgAutoSTRReceiveConfiguration = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.dtpSTRRcvTime = new System.Windows.Forms.DateTimePicker();
		this.dtpEmailAlertTime = new System.Windows.Forms.DateTimePicker();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.btnUpdateSTRConfig = new System.Windows.Forms.Button();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtHOEmailAddress = new System.Windows.Forms.TextBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdAutoStrReceiveConfiguration = new Janus.Windows.GridEX.GridEX();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnSysConfig = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSecurityUser = new System.Windows.Forms.ToolStripMenuItem();
		this.btnStoreDef = new System.Windows.Forms.ToolStripMenuItem();
		this.btnC31 = new System.Windows.Forms.ToolStripMenuItem();
		this.btnC42 = new System.Windows.Forms.ToolStripMenuItem();
		this.btnD26 = new System.Windows.Forms.ToolStripMenuItem();
		this.btnE17 = new System.Windows.Forms.ToolStripMenuItem();
		this.btnF03 = new System.Windows.Forms.ToolStripMenuItem();
		this.TabAlerts.SuspendLayout();
		this.TabPgCity.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TabPgAutoSTRReceiveConfiguration.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAutoStrReceiveConfiguration).BeginInit();
		this.Panel1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.SuspendLayout();
		this.TabAlerts.Controls.Add(this.TabPgCity);
		this.TabAlerts.Controls.Add(this.TabPgAutoSTRReceiveConfiguration);
		System.Windows.Forms.TabControl tabAlerts = this.TabAlerts;
		System.Drawing.Point location = new System.Drawing.Point(0, 4);
		tabAlerts.Location = location;
		System.Windows.Forms.TabControl tabAlerts2 = this.TabAlerts;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabAlerts2.Margin = margin;
		this.TabAlerts.Name = "TabAlerts";
		System.Windows.Forms.TabControl tabAlerts3 = this.TabAlerts;
		location = new System.Drawing.Point(0, 0);
		tabAlerts3.Padding = location;
		this.TabAlerts.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabAlerts4 = this.TabAlerts;
		System.Drawing.Size size = new System.Drawing.Size(1028, 549);
		tabAlerts4.Size = size;
		this.TabAlerts.TabIndex = 5;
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
		size = new System.Drawing.Size(1020, 523);
		tabPgCity3.Size = size;
		this.TabPgCity.TabIndex = 0;
		this.TabPgCity.Text = "Report Alerts Configuration";
		this.TabPgCity.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 341);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 183);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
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
		size = new System.Drawing.Size(999, 137);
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
		this.GroupBox1.Controls.Add(this.btnHelpForKeys);
		this.GroupBox1.Controls.Add(this.ComboBox1);
		this.GroupBox1.Controls.Add(this.UiListControl2);
		this.GroupBox1.Controls.Add(this.UiListControl1);
		this.GroupBox1.Controls.Add(this.LinkLabel3);
		this.GroupBox1.Controls.Add(this.LinkLabel2);
		this.GroupBox1.Controls.Add(this.LinkLabel1);
		this.GroupBox1.Controls.Add(this.CheckBox3);
		this.GroupBox1.Controls.Add(this.CheckBox2);
		this.GroupBox1.Controls.Add(this.CheckBox1);
		this.GroupBox1.Controls.Add(this.txtName);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 329);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.btnHelpForKeys.Image = (System.Drawing.Image)resources.GetObject("btnHelpForKeys.Image");
		System.Windows.Forms.Button button = this.btnHelpForKeys;
		location = new System.Drawing.Point(981, 15);
		button.Location = location;
		this.btnHelpForKeys.Name = "btnHelpForKeys";
		System.Windows.Forms.Button button2 = this.btnHelpForKeys;
		size = new System.Drawing.Size(21, 22);
		button2.Size = size;
		this.btnHelpForKeys.TabIndex = 53;
		this.btnHelpForKeys.UseVisualStyleBackColor = true;
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.FormattingEnabled = true;
		this.ComboBox1.Items.AddRange(new object[1] { "E-Mail" });
		System.Windows.Forms.ComboBox comboBox = this.ComboBox1;
		location = new System.Drawing.Point(114, 19);
		comboBox.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox2 = this.ComboBox1;
		size = new System.Drawing.Size(170, 21);
		comboBox2.Size = size;
		this.ComboBox1.TabIndex = 6;
		this.UiListControl2.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControl2.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControl2.BackColor = System.Drawing.Color.Transparent;
		this.UiListControl2.disableWhenChecked = false;
		this.UiListControl2.HeadingLabelName = null;
		this.UiListControl2.HeadingText = "Users";
		Candela.uiListControl uiListControl2 = this.UiListControl2;
		location = new System.Drawing.Point(114, 101);
		uiListControl2.Location = location;
		this.UiListControl2.Name = "UiListControl2";
		this.UiListControl2.OnlyActiveShops = false;
		this.UiListControl2.ShopOwnerID = null;
		this.UiListControl2.ShowAddNewButton = false;
		this.UiListControl2.ShowFilterButton = true;
		this.UiListControl2.ShowInverse = true;
		this.UiListControl2.ShowMagnifierButton = false;
		this.UiListControl2.ShowNoCheck = false;
		this.UiListControl2.ShowResetAllButton = false;
		this.UiListControl2.ShowSelectall = true;
		Candela.uiListControl uiListControl3 = this.UiListControl2;
		size = new System.Drawing.Size(182, 222);
		uiListControl3.Size = size;
		this.UiListControl2.TabIndex = 5;
		this.UiListControl2.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.UiListControl1.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControl1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControl1.BackColor = System.Drawing.Color.Transparent;
		this.UiListControl1.disableWhenChecked = false;
		this.UiListControl1.HeadingLabelName = null;
		this.UiListControl1.HeadingText = "Reports";
		Candela.uiListControl uiListControl4 = this.UiListControl1;
		location = new System.Drawing.Point(302, 101);
		uiListControl4.Location = location;
		this.UiListControl1.Name = "UiListControl1";
		this.UiListControl1.OnlyActiveShops = false;
		this.UiListControl1.ShopOwnerID = null;
		this.UiListControl1.ShowAddNewButton = false;
		this.UiListControl1.ShowFilterButton = true;
		this.UiListControl1.ShowInverse = true;
		this.UiListControl1.ShowMagnifierButton = false;
		this.UiListControl1.ShowNoCheck = false;
		this.UiListControl1.ShowResetAllButton = false;
		this.UiListControl1.ShowSelectall = true;
		Candela.uiListControl uiListControl5 = this.UiListControl1;
		size = new System.Drawing.Size(465, 222);
		uiListControl5.Size = size;
		this.UiListControl1.TabIndex = 5;
		this.UiListControl1.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.LinkLabel3.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.LinkLabel3;
		location = new System.Drawing.Point(436, 79);
		linkLabel.Location = location;
		this.LinkLabel3.Name = "LinkLabel3";
		System.Windows.Forms.LinkLabel linkLabel2 = this.LinkLabel3;
		size = new System.Drawing.Size(19, 13);
		linkLabel2.Size = size;
		this.LinkLabel3.TabIndex = 4;
		this.LinkLabel3.TabStop = true;
		this.LinkLabel3.Text = "05";
		this.LinkLabel2.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel3 = this.LinkLabel2;
		location = new System.Drawing.Point(303, 79);
		linkLabel3.Location = location;
		this.LinkLabel2.Name = "LinkLabel2";
		System.Windows.Forms.LinkLabel linkLabel4 = this.LinkLabel2;
		size = new System.Drawing.Size(45, 13);
		linkLabel4.Size = size;
		this.LinkLabel2.TabIndex = 4;
		this.LinkLabel2.TabStop = true;
		this.LinkLabel2.Text = "Monday";
		this.LinkLabel1.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel5 = this.LinkLabel1;
		location = new System.Drawing.Point(163, 79);
		linkLabel5.Location = location;
		this.LinkLabel1.Name = "LinkLabel1";
		System.Windows.Forms.LinkLabel linkLabel6 = this.LinkLabel1;
		size = new System.Drawing.Size(62, 13);
		linkLabel6.Size = size;
		this.LinkLabel1.TabIndex = 4;
		this.LinkLabel1.TabStop = true;
		this.LinkLabel1.Text = "9:00:00 AM";
		System.Windows.Forms.CheckBox checkBox = this.CheckBox3;
		location = new System.Drawing.Point(373, 79);
		checkBox.Location = location;
		this.CheckBox3.Name = "CheckBox3";
		System.Windows.Forms.CheckBox checkBox2 = this.CheckBox3;
		size = new System.Drawing.Size(63, 17);
		checkBox2.Size = size;
		this.CheckBox3.TabIndex = 3;
		this.CheckBox3.Text = "Monthly";
		this.CheckBox3.UseVisualStyleBackColor = true;
		this.CheckBox2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.CheckBox2;
		location = new System.Drawing.Point(235, 77);
		checkBox3.Location = location;
		this.CheckBox2.Name = "CheckBox2";
		System.Windows.Forms.CheckBox checkBox4 = this.CheckBox2;
		size = new System.Drawing.Size(62, 17);
		checkBox4.Size = size;
		this.CheckBox2.TabIndex = 3;
		this.CheckBox2.Text = "Weekly";
		this.CheckBox2.UseVisualStyleBackColor = true;
		this.CheckBox1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.CheckBox1;
		location = new System.Drawing.Point(114, 78);
		checkBox5.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox6 = this.CheckBox1;
		size = new System.Drawing.Size(49, 17);
		checkBox6.Size = size;
		this.CheckBox1.TabIndex = 3;
		this.CheckBox1.Text = "Daily";
		this.CheckBox1.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtName;
		location = new System.Drawing.Point(114, 46);
		textBox.Location = location;
		this.txtName.MaxLength = 50;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox2 = this.txtName;
		size = new System.Drawing.Size(170, 20);
		textBox2.Size = size;
		this.txtName.TabIndex = 2;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(7, 79);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Frequency";
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(8, 22);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Type";
		System.Windows.Forms.Label label5 = this.lblName;
		location = new System.Drawing.Point(8, 49);
		label5.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label6 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Name";
		this.TabPgAutoSTRReceiveConfiguration.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgAutoSTRReceiveConfiguration = this.TabPgAutoSTRReceiveConfiguration;
		location = new System.Drawing.Point(4, 22);
		tabPgAutoSTRReceiveConfiguration.Location = location;
		this.TabPgAutoSTRReceiveConfiguration.Name = "TabPgAutoSTRReceiveConfiguration";
		System.Windows.Forms.TabPage tabPgAutoSTRReceiveConfiguration2 = this.TabPgAutoSTRReceiveConfiguration;
		size = new System.Drawing.Size(1020, 523);
		tabPgAutoSTRReceiveConfiguration2.Size = size;
		this.TabPgAutoSTRReceiveConfiguration.TabIndex = 1;
		this.TabPgAutoSTRReceiveConfiguration.Text = "Auto STR Receive Configuration";
		this.TabPgAutoSTRReceiveConfiguration.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.dtpSTRRcvTime);
		this.GroupBox3.Controls.Add(this.dtpEmailAlertTime);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.btnUpdateSTRConfig);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.txtHOEmailAddress);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.Controls.Add(this.grdAutoStrReceiveConfiguration);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(1017, 521);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.dtpSTRRcvTime.CustomFormat = "hh:mm:ss tt";
		this.dtpSTRRcvTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpSTRRcvTime;
		location = new System.Drawing.Point(803, 77);
		dateTimePicker.Location = location;
		this.dtpSTRRcvTime.Name = "dtpSTRRcvTime";
		this.dtpSTRRcvTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpSTRRcvTime;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker2.Size = size;
		this.dtpSTRRcvTime.TabIndex = 14;
		this.dtpEmailAlertTime.CustomFormat = "hh:mm:ss tt";
		this.dtpEmailAlertTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpEmailAlertTime;
		location = new System.Drawing.Point(803, 50);
		dateTimePicker3.Location = location;
		this.dtpEmailAlertTime.Name = "dtpEmailAlertTime";
		this.dtpEmailAlertTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpEmailAlertTime;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker4.Size = size;
		this.dtpEmailAlertTime.TabIndex = 13;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(699, 83);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(98, 13);
		label8.Size = size;
		this.Label5.TabIndex = 12;
		this.Label5.Text = "STR Receive Time";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(700, 57);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(82, 13);
		label10.Size = size;
		this.Label4.TabIndex = 11;
		this.Label4.Text = "Email Alert Time";
		System.Windows.Forms.Button button3 = this.btnUpdateSTRConfig;
		location = new System.Drawing.Point(702, 455);
		button3.Location = location;
		this.btnUpdateSTRConfig.Name = "btnUpdateSTRConfig";
		System.Windows.Forms.Button button4 = this.btnUpdateSTRConfig;
		size = new System.Drawing.Size(309, 43);
		button4.Size = size;
		this.btnUpdateSTRConfig.TabIndex = 8;
		this.btnUpdateSTRConfig.Text = "Update Auto STR Configuration";
		this.btnUpdateSTRConfig.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(700, 109);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(92, 13);
		label12.Size = size;
		this.Label3.TabIndex = 7;
		this.Label3.Text = "HO Email Address";
		System.Windows.Forms.TextBox textBox3 = this.txtHOEmailAddress;
		location = new System.Drawing.Point(803, 105);
		textBox3.Location = location;
		this.txtHOEmailAddress.Multiline = true;
		this.txtHOEmailAddress.Name = "txtHOEmailAddress";
		System.Windows.Forms.TextBox textBox4 = this.txtHOEmailAddress;
		size = new System.Drawing.Size(208, 37);
		textBox4.Size = size;
		this.txtHOEmailAddress.TabIndex = 6;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(5, 19);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAutoStrReceiveConfiguration;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(670, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 5;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdAutoStrReceiveConfiguration.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAutoStrReceiveConfiguration.EmptyRows = true;
		this.grdAutoStrReceiveConfiguration.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAutoStrReceiveConfiguration.GroupByBoxVisible = false;
		this.grdAutoStrReceiveConfiguration.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAutoStrReceiveConfiguration;
		location = new System.Drawing.Point(12, 52);
		gridEX3.Location = location;
		this.grdAutoStrReceiveConfiguration.Name = "grdAutoStrReceiveConfiguration";
		this.grdAutoStrReceiveConfiguration.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAutoStrReceiveConfiguration;
		size = new System.Drawing.Size(663, 446);
		gridEX4.Size = size;
		this.grdAutoStrReceiveConfiguration.TabIndex = 4;
		this.grdAutoStrReceiveConfiguration.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAutoStrReceiveConfiguration.Tag = "NotSearchScreen";
		System.Windows.Forms.Button button5 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button5.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button6 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button7.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button8 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button9.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button10 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button11.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button12 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button13.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button14 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button19.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button20 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button21.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button22 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button23.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button24 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.ToolStrip1);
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
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 6;
		this.ToolStrip1.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(658, 6);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 55;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this.btnSysConfig, this.btnSecurityUser, this.btnStoreDef, this.btnC31, this.btnC42, this.btnD26, this.btnE17, this.btnF03 });
		this.btnReports.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Red;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnReports.ToolTipText = "Related Operations";
		this.btnSysConfig.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSysConfig.Name = "btnSysConfig";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnSysConfig;
		size = new System.Drawing.Size(278, 22);
		toolStripMenuItem.Size = size;
		this.btnSysConfig.Text = "System Configuration";
		this.btnSecurityUser.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSecurityUser.Name = "btnSecurityUser";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnSecurityUser;
		size = new System.Drawing.Size(278, 22);
		toolStripMenuItem2.Size = size;
		this.btnSecurityUser.Text = "Security Users";
		this.btnStoreDef.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnStoreDef.Name = "btnStoreDef";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnStoreDef;
		size = new System.Drawing.Size(278, 22);
		toolStripMenuItem3.Size = size;
		this.btnStoreDef.Text = "Store Definition";
		this.btnC31.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnC31.Name = "btnC31";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnC31;
		size = new System.Drawing.Size(278, 22);
		toolStripMenuItem4.Size = size;
		this.btnC31.Text = "C-31 Day Wise Sales Report";
		this.btnC42.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnC42.Name = "btnC42";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnC42;
		size = new System.Drawing.Size(278, 22);
		toolStripMenuItem5.Size = size;
		this.btnC42.Text = "C-42 Shop Wise Sales Summary Report";
		this.btnD26.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnD26.Name = "btnD26";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.btnD26;
		size = new System.Drawing.Size(278, 22);
		toolStripMenuItem6.Size = size;
		this.btnD26.Text = "D-26 Inventory Snapshot Report";
		this.btnE17.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnE17.Name = "btnE17";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7 = this.btnE17;
		size = new System.Drawing.Size(278, 22);
		toolStripMenuItem7.Size = size;
		this.btnE17.Text = "E-17 Article Movement Report";
		this.btnF03.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnF03.Name = "btnF03";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8 = this.btnF03;
		size = new System.Drawing.Size(278, 22);
		toolStripMenuItem8.Size = size;
		this.btnF03.Text = "F-03 GRN Item Wise Report";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 606);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.TabAlerts);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDefReportAlerts";
		this.Text = "Report Alerts Configuration";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabAlerts.ResumeLayout(false);
		this.TabPgCity.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgAutoSTRReceiveConfiguration.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAutoStrReceiveConfiguration).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[1].Width = 200;
			grdAllRecords.RootTable.Columns[2].Width = 100;
			grdAllRecords.RootTable.Columns[3].Width = 100;
			grdAllRecords.RootTable.Columns[4].Width = 100;
			grdAllRecords.RootTable.Columns[7].Visible = true;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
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
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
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
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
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
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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
		checked
		{
			try
			{
				FillModel();
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes && new ReportAlertsDal().Deleted(mobjModel))
				{
					int num = grdAllRecords.Row;
					grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
					GetAllRecords();
					grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
					if (num > grdAllRecords.RowCount - 1)
					{
						num = grdAllRecords.RowCount - 1;
					}
					if (num >= 0)
					{
						grdAllRecords.Row = num;
					}
					grdAllRecords_SelectionChanged(null, null);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, global::Utility.Utility.gstrMsgDuplicateName, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, global::Utility.Utility.gstrMsgDuplicateCode, TextCompare: false) != 0)
					{
						txtName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			DALReports dALReports = new DALReports();
			string strSql = "SELECT TblSecurityUser.User_name, TblSecurityUser.User_id FROM tblSecurityGroup INNER JOIN  TblSecurityUser ON tblSecurityGroup.GROUP_ID = TblSecurityUser.GROUP_ID  WHERE end_date is null and (tblSecurityGroup.GROUP_TYPE = 1 OR tblSecurityGroup.GROUP_TYPE = 2)  Order By TblSecurityUser.User_name ";
			DataTable dataTable = dALReports.GetDataTable(strSql);
			UiListControl2.ListItem.DisplayMember = dataTable.Columns["user_name"].ColumnName.ToString();
			UiListControl2.ListItem.ValueMember = dataTable.Columns["user_id"].ColumnName.ToString();
			UiListControl2.ListItem.DataSource = dataTable;
			strSql = string.Empty;
			strSql = " SELECT     dbo.tblReportTemplateMain.TEMPLATE_MAIN_ID, ";
			strSql += "           dbo.tblSecurityForm.FORM_LABEL + ' > ' + dbo.tblReportTemplateMain.TEMPLATE_NAME AS ReportName ";
			strSql += " FROM         dbo.tblReportTemplateMain INNER JOIN ";
			strSql += "             dbo.tblSecurityForm ON dbo.tblReportTemplateMain.REPORT_REFERENCE COLLATE Arabic_CI_AS = dbo.tblSecurityForm.FORM_NAME_NEW ";
			strSql += " WHERE     (tblSecurityForm.EmailAlertsON = 1) ";
			DataTable dataTable2 = dALReports.GetDataTable(strSql);
			UiListControl1.ListItem.DisplayMember = dataTable2.Columns[1].ColumnName.ToString();
			UiListControl1.ListItem.ValueMember = dataTable2.Columns[0].ColumnName.ToString();
			UiListControl1.ListItem.DataSource = dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new ReportAlerts();
			ReportAlerts reportAlerts = mobjModel;
			reportAlerts.LineItemID = intPkId;
			reportAlerts.AlertName = txtName.Text.Trim();
			reportAlerts.AlertType = ComboBox1.Text;
			reportAlerts.Daily = CheckBox1.Checked;
			reportAlerts.Weekly = CheckBox2.Checked;
			reportAlerts.Monthly = CheckBox3.Checked;
			reportAlerts.UserList = UiListControl2.SelectedIDs;
			reportAlerts.Report_Template_List = UiListControl1.SelectedIDs;
			reportAlerts.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			reportAlerts.ActivityLog.ScreenTitle = TabPgCity.Text;
			reportAlerts.ActivityLog.LogGroup = "Definition";
			reportAlerts.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			reportAlerts.GeneratedTime = LinkLabel1.Text;
			reportAlerts.GeneratedStatus = false;
			string left = global::Utility.Utility.DecryptWithALP(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
			}
			reportAlerts = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			DataTable all = new ReportAlertsDal().GetAll(ComboBox1.Text);
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					txtName.Focus();
					return false;
				}
				if (!CheckBox1.Checked & !CheckBox2.Checked & !CheckBox3.Checked)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please select a frequency");
					return false;
				}
				if (UiListControl2.SelectedIDs.Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please select a user");
					return false;
				}
				if (UiListControl1.SelectedIDs.Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please select a template");
					return false;
				}
			}
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				return new ReportAlertsDal().IsValidateForDelete(mobjModel);
			}
			new ReportAlertsDal().IsValidateForSave(mobjModel);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			intPkId = 0;
			txtName.Text = string.Empty;
			txtName.Tag = null;
			txtName.Focus();
			CheckBox1.Checked = false;
			CheckBox2.Checked = false;
			CheckBox3.Checked = false;
			UiListControl1.DeSelect();
			UiListControl2.DeSelect();
			LinkLabel1.Text = Strings.Format(DateAndTime.Now, "hh:mm:ss tt");
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						FillModel();
						if (new ReportAlertsDal().Add(mobjModel))
						{
							GetAllRecords();
							short num = (short)(grdAllRecords.RowCount - 1);
							short num2 = 0;
							while (true)
							{
								short num3 = num2;
								short num4 = num;
								if (num3 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.LineItemID, TextCompare: false))
								{
									grdAllRecords.Row = num2;
									break;
								}
								num2 = (short)unchecked(num2 + 1);
							}
							grdAllRecords_SelectionChanged(null, null);
							ReSetControls();
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, global::Utility.Utility.gstrMsgDuplicateName, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, global::Utility.Utility.gstrMsgDuplicateCode, TextCompare: false) != 0)
					{
						txtName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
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

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
		LinkLabel2.Text = global::Utility.Utility.GetSystemConfigurationValue("AlertWeekDay");
		LinkLabel3.Text = global::Utility.Utility.GetSystemConfigurationValue("AlertMonthDay").PadLeft(2, '0');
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

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new ReportAlertsDal().Update(mobjModel))
					{
						GetAllRecords();
						short num = (short)(grdAllRecords.RowCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.LineItemID, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						grdAllRecords_SelectionChanged(null, null);
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, global::Utility.Utility.gstrMsgDuplicateName, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, global::Utility.Utility.gstrMsgDuplicateCode, TextCompare: false) != 0)
					{
						txtName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmDefLineItem_Activated(object sender, EventArgs e)
	{
	}

	private void frmDefReportAlerts_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefLineItem_InputLanguageChanging(object sender, InputLanguageChangingEventArgs e)
	{
	}

	private void frmDefLineItem_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Report Alerts Configuration");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefLineItem_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			GetAllRecords();
			FillCombos();
			ReSetControls();
			SetConfigurationBaseSetting();
			ComboBox1.SelectedIndex = 0;
			txtHOEmailAddress.Text = global::Utility.Utility.GetSystemConfigurationValue("HOEmailAddressForAutoSTRAlert");
			dtpEmailAlertTime.Value = Conversions.ToDate(Conversions.ToString(DateAndTime.Now.Date) + " " + global::Utility.Utility.GetSystemConfigurationValue("DailySTREmailAltertTime"));
			dtpSTRRcvTime.Value = Conversions.ToDate(Conversions.ToString(DateAndTime.Now.Date) + " " + global::Utility.Utility.GetSystemConfigurationValue("DailySTRReceiveTime"));
			GetAutoStrConfiguration();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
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
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				grdAllRecords_SelectionChanged(null, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
		finally
		{
			mobjModel = null;
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
				return;
			}
			if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				return;
			}
			intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Conversion.Val(grdAllRecords.GetValue(0).ToString())));
			txtName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
			CheckBox1.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), false, grdAllRecords.GetValue(2).ToString()));
			CheckBox2.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), false, grdAllRecords.GetValue(3).ToString()));
			CheckBox3.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), false, grdAllRecords.GetValue(4).ToString()));
			UiListControl2.DeSelect();
			if (Information.IsDBNull(grdAllRecords.GetValue(5).ToString()))
			{
				UiListControl2.DeSelect();
			}
			else
			{
				UiListControl2.SelectItemsByIDs(grdAllRecords.GetValue(5).ToString());
			}
			UiListControl1.DeSelect();
			if (Information.IsDBNull(grdAllRecords.GetValue(6).ToString()))
			{
				UiListControl1.DeSelect();
			}
			else
			{
				UiListControl1.SelectItemsByIDs(grdAllRecords.GetValue(6).ToString());
			}
			LinkLabel1.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), global::Utility.Utility.GetSystemConfigurationValue("Alert_daily_time"), grdAllRecords.GetValue(7).ToString()));
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			SetConfigurationBaseSetting();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmAlertRcmsConfigurations, "Test");
			MyProject.Forms.frmAlertRcmsConfigurations.TabControl1.SelectTab(0);
			MyProject.Forms.frmAlertRcmsConfigurations.dtpAlertDailyTime.Text = LinkLabel1.Text;
			MyProject.Forms.frmAlertRcmsConfigurations.ShowDialog();
			SetConfigurationBaseSetting();
			LinkLabel1.Text = MyProject.Forms.frmAlertRcmsConfigurations.dtpAlertDailyTime.Text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void LinkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmAlertRcmsConfigurations, "Test");
			MyProject.Forms.frmAlertRcmsConfigurations.TabControl1.SelectTab(1);
			MyProject.Forms.frmAlertRcmsConfigurations.ShowDialog();
			SetConfigurationBaseSetting();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void LinkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmAlertRcmsConfigurations, "Test");
			MyProject.Forms.frmAlertRcmsConfigurations.TabControl1.SelectTab(2);
			MyProject.Forms.frmAlertRcmsConfigurations.ShowDialog();
			SetConfigurationBaseSetting();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void CheckBox3_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void btnHelpForKeys_Click(object sender, EventArgs e)
	{
		try
		{
			frmReportAlertsHelp frmReportAlertsHelp2 = new frmReportAlertsHelp();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmReportAlertsHelp2, frmReportAlertsHelp2.Name);
			frmReportAlertsHelp2.ShowDialog();
			frmReportAlertsHelp2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void GetAutoStrConfiguration(string Condition = "")
	{
		try
		{
			DataTable autoStrConfiguration = new ReportAlertsDal().GetAutoStrConfiguration();
			grdAutoStrReceiveConfiguration.DataSource = autoStrConfiguration;
			grdAutoStrReceiveConfiguration.RetrieveStructure();
			ApplySTRConfigGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ApplySTRConfigGridSettings()
	{
		try
		{
			grdAutoStrReceiveConfiguration.RootTable.HeaderLines = 2;
			grdAutoStrReceiveConfiguration.RootTable.Columns[1].Width = 250;
			grdAutoStrReceiveConfiguration.RootTable.Columns[0].Visible = false;
			grdAutoStrReceiveConfiguration.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAutoStrReceiveConfiguration.RootTable.Columns[3].Visible = false;
			grdAutoStrReceiveConfiguration.RootTable.Columns[4].EditType = EditType.IntegerUpDownCombo;
			grdAutoStrReceiveConfiguration.RootTable.Columns[5].Visible = false;
			grdAutoStrReceiveConfiguration.RootTable.Columns[6].EditType = EditType.IntegerUpDownCombo;
			grdAutoStrReceiveConfiguration.RootTable.Columns[7].Visible = false;
			grdAutoStrReceiveConfiguration.RootTable.Columns[8].EditType = EditType.IntegerUpDownCombo;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnUpdateSTRConfig_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dtModel = (DataTable)grdAutoStrReceiveConfiguration.DataSource;
			if (new ReportAlertsDal().UpdateSTRConfiguration(dtModel, txtHOEmailAddress.Text, dtpEmailAlertTime.Value.ToString("hh:mm:ss tt"), dtpSTRRcvTime.Value.ToString("hh:mm:ss tt")) && ModUtlVariables.gblnShowAfterUpdateMessages)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
			}
			GetAutoStrConfiguration();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabAlerts_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabAlerts.SelectedIndex == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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

	private void btnSysConfig_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmSystemConfiguration);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSecurityUser_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmDefSecurityUser);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnStoreDef_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmDefShop);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnC31_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.rptDayWiseSaleReport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnD26_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmAtsInventorySnapshot);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnC42_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.rptShopWiseSalesReport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnE17_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmArticleMovementReportMultipleShop);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnF03_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmRptGrnReport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}
}
