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
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmOffilePosConfiguration : Form, IGeneral
{
	private enum OfflinePOS
	{
		PosCode,
		OfflineEnabled
	}

	private enum EnumPOSPushPriceStatus
	{
		POSCode,
		Status,
		Message
	}

	private enum EnumGrid
	{
		ProductCode,
		ProductName,
		RetailPrice,
		weight,
		ExpiryDate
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

	[AccessedThroughProperty("TabPos")]
	private TabControl _TabPos;

	[AccessedThroughProperty("TabPgPosConfiguration")]
	private TabPage _TabPgPosConfiguration;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("cmbShop")]
	private ComboBox _cmbShop;

	[AccessedThroughProperty("cmbPOS")]
	private ComboBox _cmbPOS;

	[AccessedThroughProperty("numSalesMins")]
	private NumericUpDown _numSalesMins;

	[AccessedThroughProperty("chSyncSales")]
	private CheckBox _chSyncSales;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("chkOfflinePos")]
	private CheckBox _chkOfflinePos;

	[AccessedThroughProperty("chkSyncConfig")]
	private CheckBox _chkSyncConfig;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("numConfigMins")]
	private NumericUpDown _numConfigMins;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("TabPgPosConnectionInfo")]
	private TabPage _TabPgPosConnectionInfo;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("cmbPosConnection")]
	private ComboBox _cmbPosConnection;

	[AccessedThroughProperty("lblPosCode")]
	private Label _lblPosCode;

	[AccessedThroughProperty("txtServerName")]
	private TextBox _txtServerName;

	[AccessedThroughProperty("lblDbServerName")]
	private Label _lblDbServerName;

	[AccessedThroughProperty("txtDbName")]
	private TextBox _txtDbName;

	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	[AccessedThroughProperty("txtUserName")]
	private TextBox _txtUserName;

	[AccessedThroughProperty("lblDatabase")]
	private Label _lblDatabase;

	[AccessedThroughProperty("lblUserName")]
	private Label _lblUserName;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("btnTestConnection")]
	private Button _btnTestConnection;

	[AccessedThroughProperty("TabpgDataSyncTroubleshooting")]
	private TabPage _TabpgDataSyncTroubleshooting;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("btnStart")]
	private Button _btnStart;

	[AccessedThroughProperty("btnStop")]
	private Button _btnStop;

	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	[AccessedThroughProperty("gBox")]
	private GroupBox _gBox;

	[AccessedThroughProperty("Grid_ServiceLog")]
	private GridEX _Grid_ServiceLog;

	[AccessedThroughProperty("btn_Clear")]
	private Button _btn_Clear;

	[AccessedThroughProperty("btn_GetLog")]
	private Button _btn_GetLog;

	[AccessedThroughProperty("btnConfigTransfer")]
	private Button _btnConfigTransfer;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("chkOnlineTill")]
	private CheckBox _chkOnlineTill;

	[AccessedThroughProperty("TimerTestConnection")]
	private Timer _TimerTestConnection;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("btnPushPricesOffline")]
	private Button _btnPushPricesOffline;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("GridEX2")]
	private GridEX _GridEX2;

	private NameValueCollection mobjControlList;

	private RegisterNewClient mobjModel;

	private int intPkId;

	private ServiceController service;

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

	internal virtual TabControl TabPos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPos_SelectedIndexChanged;
			if (_TabPos != null)
			{
				_TabPos.SelectedIndexChanged -= value2;
			}
			_TabPos = value;
			if (_TabPos != null)
			{
				_TabPos.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgPosConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPosConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgPosConfiguration = value;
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

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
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

	internal virtual ComboBox cmbShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbShop_SelectedIndexChanged;
			if (_cmbShop != null)
			{
				_cmbShop.SelectedIndexChanged -= value2;
			}
			_cmbShop = value;
			if (_cmbShop != null)
			{
				_cmbShop.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbPOS = value;
		}
	}

	internal virtual NumericUpDown numSalesMins
	{
		[DebuggerNonUserCode]
		get
		{
			return _numSalesMins;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_numSalesMins = value;
		}
	}

	internal virtual CheckBox chSyncSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _chSyncSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chSyncSales_CheckedChanged;
			if (_chSyncSales != null)
			{
				_chSyncSales.CheckedChanged -= value2;
			}
			_chSyncSales = value;
			if (_chSyncSales != null)
			{
				_chSyncSales.CheckedChanged += value2;
			}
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

	internal virtual CheckBox chkOfflinePos
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOfflinePos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkOfflinePos_CheckedChanged;
			if (_chkOfflinePos != null)
			{
				_chkOfflinePos.CheckedChanged -= value2;
			}
			_chkOfflinePos = value;
			if (_chkOfflinePos != null)
			{
				_chkOfflinePos.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkSyncConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSyncConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chSyncSales_CheckedChanged;
			if (_chkSyncConfig != null)
			{
				_chkSyncConfig.CheckedChanged -= value2;
			}
			_chkSyncConfig = value;
			if (_chkSyncConfig != null)
			{
				_chkSyncConfig.CheckedChanged += value2;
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

	internal virtual NumericUpDown numConfigMins
	{
		[DebuggerNonUserCode]
		get
		{
			return _numConfigMins;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_numConfigMins = value;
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

	internal virtual TabPage TabPgPosConnectionInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPosConnectionInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgPosConnectionInfo = value;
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

	internal virtual ComboBox cmbPosConnection
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPosConnection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbPosConnection_SelectedIndexChanged;
			if (_cmbPosConnection != null)
			{
				_cmbPosConnection.SelectedIndexChanged -= value2;
			}
			_cmbPosConnection = value;
			if (_cmbPosConnection != null)
			{
				_cmbPosConnection.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblPosCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPosCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPosCode = value;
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

	internal virtual Label lblDbServerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDbServerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDbServerName = value;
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

	internal virtual Label lblDatabase
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDatabase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDatabase = value;
		}
	}

	internal virtual Label lblUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUserName = value;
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

	internal virtual Button btnTestConnection
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTestConnection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTestConnection_Click;
			if (_btnTestConnection != null)
			{
				_btnTestConnection.Click -= value2;
			}
			_btnTestConnection = value;
			if (_btnTestConnection != null)
			{
				_btnTestConnection.Click += value2;
			}
		}
	}

	internal virtual TabPage TabpgDataSyncTroubleshooting
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgDataSyncTroubleshooting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgDataSyncTroubleshooting = value;
		}
	}

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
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

	internal virtual Button btnStart
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_btnStart != null)
			{
				_btnStart.Click -= value2;
			}
			_btnStart = value;
			if (_btnStart != null)
			{
				_btnStart.Click += value2;
			}
		}
	}

	internal virtual Button btnStop
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnStop_Click;
			if (_btnStop != null)
			{
				_btnStop.Click -= value2;
			}
			_btnStop = value;
			if (_btnStop != null)
			{
				_btnStop.Click += value2;
			}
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

	internal virtual GroupBox gBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _gBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gBox = value;
		}
	}

	internal virtual GridEX Grid_ServiceLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _Grid_ServiceLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Grid_ServiceLog = value;
		}
	}

	internal virtual Button btn_Clear
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_Clear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_Clear_Click;
			if (_btn_Clear != null)
			{
				_btn_Clear.Click -= value2;
			}
			_btn_Clear = value;
			if (_btn_Clear != null)
			{
				_btn_Clear.Click += value2;
			}
		}
	}

	internal virtual Button btn_GetLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_GetLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_GetLog_Click;
			if (_btn_GetLog != null)
			{
				_btn_GetLog.Click -= value2;
			}
			_btn_GetLog = value;
			if (_btn_GetLog != null)
			{
				_btn_GetLog.Click += value2;
			}
		}
	}

	internal virtual Button btnConfigTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnConfigTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnConfigTransfer_Click;
			if (_btnConfigTransfer != null)
			{
				_btnConfigTransfer.Click -= value2;
			}
			_btnConfigTransfer = value;
			if (_btnConfigTransfer != null)
			{
				_btnConfigTransfer.Click += value2;
			}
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

	internal virtual PictureBox PictureBox1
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

	internal virtual CheckBox chkOnlineTill
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOnlineTill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkOnlineTill = value;
		}
	}

	internal virtual Timer TimerTestConnection
	{
		[DebuggerNonUserCode]
		get
		{
			return _TimerTestConnection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TimerTestConnection = value;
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

	internal virtual Button btnPushPricesOffline
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPushPricesOffline;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPushPricesOffline_Click;
			if (_btnPushPricesOffline != null)
			{
				_btnPushPricesOffline.Click -= value2;
			}
			_btnPushPricesOffline = value;
			if (_btnPushPricesOffline != null)
			{
				_btnPushPricesOffline.Click += value2;
			}
		}
	}

	internal virtual GridEX GridEX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowLoadEventHandler value2 = GridEX1_FormattingRow;
			if (_GridEX1 != null)
			{
				_GridEX1.FormattingRow -= value2;
			}
			_GridEX1 = value;
			if (_GridEX1 != null)
			{
				_GridEX1.FormattingRow += value2;
			}
		}
	}

	internal virtual GridEX GridEX2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX2 = value;
		}
	}

	public frmOffilePosConfiguration()
	{
		base.Resize += frmSalesStatus_Resize;
		base.Load += frmSalesStatus_Load;
		base.Activated += frmSalesStatus_Activated;
		base.KeyDown += frmSalesStatus_KeyDown;
		__ENCAddToList(this);
		service = new ServiceController();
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
		this.TabPos = new System.Windows.Forms.TabControl();
		this.TabPgPosConfiguration = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.cmbPOS = new System.Windows.Forms.ComboBox();
		this.lblCode = new System.Windows.Forms.Label();
		this.chkOfflinePos = new System.Windows.Forms.CheckBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chSyncSales = new System.Windows.Forms.CheckBox();
		this.numConfigMins = new System.Windows.Forms.NumericUpDown();
		this.Label2 = new System.Windows.Forms.Label();
		this.numSalesMins = new System.Windows.Forms.NumericUpDown();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.chkSyncConfig = new System.Windows.Forms.CheckBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.cmbShop = new System.Windows.Forms.ComboBox();
		this.lblName = new System.Windows.Forms.Label();
		this.TabPgPosConnectionInfo = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.btnPushPricesOffline = new System.Windows.Forms.Button();
		this.Label5 = new System.Windows.Forms.Label();
		this.chkOnlineTill = new System.Windows.Forms.CheckBox();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.btnConfigTransfer = new System.Windows.Forms.Button();
		this.btnTestConnection = new System.Windows.Forms.Button();
		this.txtDbName = new System.Windows.Forms.TextBox();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.txtServerName = new System.Windows.Forms.TextBox();
		this.cmbPosConnection = new System.Windows.Forms.ComboBox();
		this.lblDatabase = new System.Windows.Forms.Label();
		this.lblUserName = new System.Windows.Forms.Label();
		this.lblPassword = new System.Windows.Forms.Label();
		this.lblDbServerName = new System.Windows.Forms.Label();
		this.lblPosCode = new System.Windows.Forms.Label();
		this.GridEX2 = new Janus.Windows.GridEX.GridEX();
		this.TabpgDataSyncTroubleshooting = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.gBox = new System.Windows.Forms.GroupBox();
		this.btn_Clear = new System.Windows.Forms.Button();
		this.btn_GetLog = new System.Windows.Forms.Button();
		this.Grid_ServiceLog = new Janus.Windows.GridEX.GridEX();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.btnStart = new System.Windows.Forms.Button();
		this.btnStop = new System.Windows.Forms.Button();
		this.TextBox2 = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.TimerTestConnection = new System.Windows.Forms.Timer(this.components);
		this.Panel1.SuspendLayout();
		this.TabPos.SuspendLayout();
		this.TabPgPosConfiguration.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numConfigMins).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numSalesMins).BeginInit();
		this.TabPgPosConnectionInfo.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.GridEX2).BeginInit();
		this.TabpgDataSyncTroubleshooting.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.gBox.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Grid_ServiceLog).BeginInit();
		this.GroupBox7.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 6;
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
		this.TabPos.Controls.Add(this.TabPgPosConfiguration);
		this.TabPos.Controls.Add(this.TabPgPosConnectionInfo);
		this.TabPos.Controls.Add(this.TabpgDataSyncTroubleshooting);
		System.Windows.Forms.TabControl tabPos = this.TabPos;
		location = new System.Drawing.Point(0, 0);
		tabPos.Location = location;
		System.Windows.Forms.TabControl tabPos2 = this.TabPos;
		margin = new System.Windows.Forms.Padding(0);
		tabPos2.Margin = margin;
		this.TabPos.Name = "TabPos";
		System.Windows.Forms.TabControl tabPos3 = this.TabPos;
		location = new System.Drawing.Point(0, 0);
		tabPos3.Padding = location;
		this.TabPos.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPos4 = this.TabPos;
		size = new System.Drawing.Size(1028, 556);
		tabPos4.Size = size;
		this.TabPos.TabIndex = 5;
		this.TabPgPosConfiguration.Controls.Add(this.GroupBox2);
		this.TabPgPosConfiguration.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgPosConfiguration = this.TabPgPosConfiguration;
		location = new System.Drawing.Point(4, 22);
		tabPgPosConfiguration.Location = location;
		System.Windows.Forms.TabPage tabPgPosConfiguration2 = this.TabPgPosConfiguration;
		margin = new System.Windows.Forms.Padding(0);
		tabPgPosConfiguration2.Margin = margin;
		this.TabPgPosConfiguration.Name = "TabPgPosConfiguration";
		System.Windows.Forms.TabPage tabPgPosConfiguration3 = this.TabPgPosConfiguration;
		size = new System.Drawing.Size(1020, 530);
		tabPgPosConfiguration3.Size = size;
		this.TabPgPosConfiguration.TabIndex = 0;
		this.TabPgPosConfiguration.Text = "Offline POS Configuration";
		this.TabPgPosConfiguration.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 124);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 400);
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
		size = new System.Drawing.Size(999, 337);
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
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.cmbShop);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 118);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox4.Controls.Add(this.cmbPOS);
		this.GroupBox4.Controls.Add(this.lblCode);
		this.GroupBox4.Controls.Add(this.chkOfflinePos);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(3, 44);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(379, 68);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 11;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "POS Configurations";
		this.cmbPOS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPOS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbPOS;
		location = new System.Drawing.Point(157, 16);
		comboBox.Location = location;
		this.cmbPOS.Name = "cmbPOS";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbPOS;
		size = new System.Drawing.Size(212, 21);
		comboBox2.Size = size;
		this.cmbPOS.TabIndex = 7;
		System.Windows.Forms.Label label = this.lblCode;
		location = new System.Drawing.Point(7, 17);
		label.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label2 = this.lblCode;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblCode.TabIndex = 6;
		this.lblCode.Text = "POS Code";
		this.chkOfflinePos.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkOfflinePos;
		location = new System.Drawing.Point(7, 39);
		checkBox.Location = location;
		this.chkOfflinePos.Name = "chkOfflinePos";
		System.Windows.Forms.CheckBox checkBox2 = this.chkOfflinePos;
		size = new System.Drawing.Size(165, 21);
		checkBox2.Size = size;
		this.chkOfflinePos.TabIndex = 8;
		this.chkOfflinePos.Text = "Offline POS";
		this.chkOfflinePos.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.chSyncSales);
		this.GroupBox3.Controls.Add(this.numConfigMins);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.numSalesMins);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.chkSyncConfig);
		this.GroupBox3.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(385, 45);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(280, 67);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 10;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Auto sync data on shop";
		this.chSyncSales.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chSyncSales;
		location = new System.Drawing.Point(6, 17);
		checkBox3.Location = location;
		this.chSyncSales.Name = "chSyncSales";
		System.Windows.Forms.CheckBox checkBox4 = this.chSyncSales;
		size = new System.Drawing.Size(164, 21);
		checkBox4.Size = size;
		this.chSyncSales.TabIndex = 8;
		this.chSyncSales.Text = "Auto sync sales";
		this.chSyncSales.UseVisualStyleBackColor = true;
		System.Windows.Forms.NumericUpDown numericUpDown = this.numConfigMins;
		location = new System.Drawing.Point(155, 99);
		numericUpDown.Location = location;
		System.Windows.Forms.NumericUpDown numericUpDown2 = this.numConfigMins;
		decimal maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		numericUpDown2.Maximum = maximum;
		maximum = (this.numConfigMins.Minimum = new decimal(new int[4] { 15, 0, 0, 0 }));
		this.numConfigMins.Name = "numConfigMins";
		System.Windows.Forms.NumericUpDown numericUpDown3 = this.numConfigMins;
		size = new System.Drawing.Size(58, 20);
		numericUpDown3.Size = size;
		this.numConfigMins.TabIndex = 9;
		maximum = (this.numConfigMins.Value = new decimal(new int[4] { 240, 0, 0, 0 }));
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(218, 46);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(53, 15);
		label4.Size = size;
		this.Label2.TabIndex = 6;
		this.Label2.Text = "mins";
		System.Windows.Forms.NumericUpDown numericUpDown4 = this.numSalesMins;
		location = new System.Drawing.Point(154, 44);
		numericUpDown4.Location = location;
		maximum = (this.numSalesMins.Minimum = new decimal(new int[4] { 2, 0, 0, 0 }));
		this.numSalesMins.Name = "numSalesMins";
		System.Windows.Forms.NumericUpDown numericUpDown5 = this.numSalesMins;
		size = new System.Drawing.Size(58, 20);
		numericUpDown5.Size = size;
		this.numSalesMins.TabIndex = 9;
		maximum = (this.numSalesMins.Value = new decimal(new int[4] { 60, 0, 0, 0 }));
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(6, 46);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.Label1.TabIndex = 6;
		this.Label1.Text = "Sync sales after";
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(219, 101);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(53, 15);
		label8.Size = size;
		this.Label3.TabIndex = 6;
		this.Label3.Text = "mins";
		this.chkSyncConfig.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkSyncConfig;
		location = new System.Drawing.Point(6, 72);
		checkBox5.Location = location;
		this.chkSyncConfig.Name = "chkSyncConfig";
		System.Windows.Forms.CheckBox checkBox6 = this.chkSyncConfig;
		size = new System.Drawing.Size(164, 21);
		checkBox6.Size = size;
		this.chkSyncConfig.TabIndex = 8;
		this.chkSyncConfig.Text = "Auto sync configuration";
		this.chkSyncConfig.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(7, 101);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(142, 15);
		label10.Size = size;
		this.Label4.TabIndex = 6;
		this.Label4.Text = "Sync configuration after";
		this.cmbShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbShop;
		location = new System.Drawing.Point(161, 17);
		comboBox3.Location = location;
		this.cmbShop.Name = "cmbShop";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbShop;
		size = new System.Drawing.Size(212, 21);
		comboBox4.Size = size;
		this.cmbShop.TabIndex = 7;
		System.Windows.Forms.Label label11 = this.lblName;
		location = new System.Drawing.Point(11, 20);
		label11.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label12 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Shop";
		this.TabPgPosConnectionInfo.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPgPosConnectionInfo = this.TabPgPosConnectionInfo;
		location = new System.Drawing.Point(4, 22);
		tabPgPosConnectionInfo.Location = location;
		this.TabPgPosConnectionInfo.Name = "TabPgPosConnectionInfo";
		System.Windows.Forms.TabPage tabPgPosConnectionInfo2 = this.TabPgPosConnectionInfo;
		margin = new System.Windows.Forms.Padding(3);
		tabPgPosConnectionInfo2.Padding = margin;
		System.Windows.Forms.TabPage tabPgPosConnectionInfo3 = this.TabPgPosConnectionInfo;
		size = new System.Drawing.Size(1020, 530);
		tabPgPosConnectionInfo3.Size = size;
		this.TabPgPosConnectionInfo.TabIndex = 1;
		this.TabPgPosConnectionInfo.Text = "Offline POS Connection Info";
		this.TabPgPosConnectionInfo.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.GridEX1);
		this.GroupBox5.Controls.Add(this.btnPushPricesOffline);
		this.GroupBox5.Controls.Add(this.Label5);
		this.GroupBox5.Controls.Add(this.chkOnlineTill);
		this.GroupBox5.Controls.Add(this.PictureBox1);
		this.GroupBox5.Controls.Add(this.btnConfigTransfer);
		this.GroupBox5.Controls.Add(this.btnTestConnection);
		this.GroupBox5.Controls.Add(this.txtDbName);
		this.GroupBox5.Controls.Add(this.txtPassword);
		this.GroupBox5.Controls.Add(this.txtUserName);
		this.GroupBox5.Controls.Add(this.txtServerName);
		this.GroupBox5.Controls.Add(this.cmbPosConnection);
		this.GroupBox5.Controls.Add(this.lblDatabase);
		this.GroupBox5.Controls.Add(this.lblUserName);
		this.GroupBox5.Controls.Add(this.lblPassword);
		this.GroupBox5.Controls.Add(this.lblDbServerName);
		this.GroupBox5.Controls.Add(this.lblPosCode);
		this.GroupBox5.Controls.Add(this.GridEX2);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(4, 6);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 518);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 2;
		this.GroupBox5.TabStop = false;
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.GridEX1;
		location = new System.Drawing.Point(9, 363);
		gridEX3.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.GridEX1;
		size = new System.Drawing.Size(733, 149);
		gridEX4.Size = size;
		this.GridEX1.TabIndex = 16;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GridEX1.Visible = false;
		System.Windows.Forms.Button button21 = this.btnPushPricesOffline;
		location = new System.Drawing.Point(9, 323);
		button21.Location = location;
		this.btnPushPricesOffline.Name = "btnPushPricesOffline";
		System.Windows.Forms.Button button22 = this.btnPushPricesOffline;
		size = new System.Drawing.Size(212, 34);
		button22.Size = size;
		this.btnPushPricesOffline.TabIndex = 15;
		this.btnPushPricesOffline.Text = "Push Prices to Offline";
		this.btnPushPricesOffline.UseVisualStyleBackColor = true;
		this.Label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		System.Windows.Forms.Label label13 = this.Label5;
		location = new System.Drawing.Point(9, 315);
		label13.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label14 = this.Label5;
		size = new System.Drawing.Size(995, 2);
		label14.Size = size;
		this.Label5.TabIndex = 14;
		this.chkOnlineTill.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkOnlineTill;
		location = new System.Drawing.Point(190, 150);
		checkBox7.Location = location;
		this.chkOnlineTill.Name = "chkOnlineTill";
		System.Windows.Forms.CheckBox checkBox8 = this.chkOnlineTill;
		size = new System.Drawing.Size(72, 17);
		checkBox8.Size = size;
		this.chkOnlineTill.TabIndex = 13;
		this.chkOnlineTill.Text = "Online Till";
		this.chkOnlineTill.UseVisualStyleBackColor = true;
		this.PictureBox1.Image = Candela.My.Resources.Resources.DDDDDDDDDD;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(536, 19);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(398, 290);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox1.TabIndex = 12;
		this.PictureBox1.TabStop = false;
		this.PictureBox1.Visible = false;
		this.btnConfigTransfer.Enabled = false;
		System.Windows.Forms.Button button23 = this.btnConfigTransfer;
		location = new System.Drawing.Point(190, 190);
		button23.Location = location;
		this.btnConfigTransfer.Name = "btnConfigTransfer";
		System.Windows.Forms.Button button24 = this.btnConfigTransfer;
		size = new System.Drawing.Size(212, 38);
		button24.Size = size;
		this.btnConfigTransfer.TabIndex = 11;
		this.btnConfigTransfer.Text = "Export Configurations to Till";
		this.btnConfigTransfer.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnTestConnection;
		location = new System.Drawing.Point(305, 150);
		button25.Location = location;
		this.btnTestConnection.Name = "btnTestConnection";
		System.Windows.Forms.Button button26 = this.btnTestConnection;
		size = new System.Drawing.Size(97, 23);
		button26.Size = size;
		this.btnTestConnection.TabIndex = 10;
		this.btnTestConnection.Text = "Test Connection";
		this.btnTestConnection.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtDbName;
		location = new System.Drawing.Point(190, 124);
		textBox.Location = location;
		this.txtDbName.Name = "txtDbName";
		System.Windows.Forms.TextBox textBox2 = this.txtDbName;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtDbName.TabIndex = 9;
		System.Windows.Forms.TextBox textBox3 = this.txtPassword;
		location = new System.Drawing.Point(190, 96);
		textBox3.Location = location;
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox4 = this.txtPassword;
		size = new System.Drawing.Size(212, 20);
		textBox4.Size = size;
		this.txtPassword.TabIndex = 7;
		System.Windows.Forms.TextBox textBox5 = this.txtUserName;
		location = new System.Drawing.Point(190, 72);
		textBox5.Location = location;
		this.txtUserName.Name = "txtUserName";
		System.Windows.Forms.TextBox textBox6 = this.txtUserName;
		size = new System.Drawing.Size(212, 20);
		textBox6.Size = size;
		this.txtUserName.TabIndex = 5;
		System.Windows.Forms.TextBox textBox7 = this.txtServerName;
		location = new System.Drawing.Point(190, 46);
		textBox7.Location = location;
		this.txtServerName.Name = "txtServerName";
		System.Windows.Forms.TextBox textBox8 = this.txtServerName;
		size = new System.Drawing.Size(212, 20);
		textBox8.Size = size;
		this.txtServerName.TabIndex = 3;
		this.cmbPosConnection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPosConnection.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbPosConnection;
		location = new System.Drawing.Point(190, 19);
		comboBox5.Location = location;
		this.cmbPosConnection.Name = "cmbPosConnection";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbPosConnection;
		size = new System.Drawing.Size(212, 21);
		comboBox6.Size = size;
		this.cmbPosConnection.TabIndex = 1;
		System.Windows.Forms.Label label15 = this.lblDatabase;
		location = new System.Drawing.Point(6, 127);
		label15.Location = location;
		this.lblDatabase.Name = "lblDatabase";
		System.Windows.Forms.Label label16 = this.lblDatabase;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.lblDatabase.TabIndex = 8;
		this.lblDatabase.Text = "Database:";
		System.Windows.Forms.Label label17 = this.lblUserName;
		location = new System.Drawing.Point(6, 75);
		label17.Location = location;
		this.lblUserName.Name = "lblUserName";
		System.Windows.Forms.Label label18 = this.lblUserName;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.lblUserName.TabIndex = 4;
		this.lblUserName.Text = "SQL User Name:";
		System.Windows.Forms.Label label19 = this.lblPassword;
		location = new System.Drawing.Point(6, 101);
		label19.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label20 = this.lblPassword;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.lblPassword.TabIndex = 6;
		this.lblPassword.Text = "SQL Password:";
		System.Windows.Forms.Label label21 = this.lblDbServerName;
		location = new System.Drawing.Point(6, 49);
		label21.Location = location;
		this.lblDbServerName.Name = "lblDbServerName";
		System.Windows.Forms.Label label22 = this.lblDbServerName;
		size = new System.Drawing.Size(163, 15);
		label22.Size = size;
		this.lblDbServerName.TabIndex = 2;
		this.lblDbServerName.Text = "Offline Till DB Server Name:";
		System.Windows.Forms.Label label23 = this.lblPosCode;
		location = new System.Drawing.Point(6, 22);
		label23.Location = location;
		this.lblPosCode.Name = "lblPosCode";
		System.Windows.Forms.Label label24 = this.lblPosCode;
		size = new System.Drawing.Size(131, 15);
		label24.Size = size;
		this.lblPosCode.TabIndex = 0;
		this.lblPosCode.Text = "Offline Till POS Code:";
		this.GridEX2.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GridEX2.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX2.EmptyRows = true;
		this.GridEX2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX2.GroupByBoxVisible = false;
		this.GridEX2.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.GridEX2;
		location = new System.Drawing.Point(9, 234);
		gridEX5.Location = location;
		this.GridEX2.Name = "GridEX2";
		this.GridEX2.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.GridEX2;
		size = new System.Drawing.Size(71, 75);
		gridEX6.Size = size;
		this.GridEX2.TabIndex = 17;
		this.GridEX2.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX2.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GridEX2.Visible = false;
		this.TabpgDataSyncTroubleshooting.Controls.Add(this.GroupBox6);
		System.Windows.Forms.TabPage tabpgDataSyncTroubleshooting = this.TabpgDataSyncTroubleshooting;
		location = new System.Drawing.Point(4, 22);
		tabpgDataSyncTroubleshooting.Location = location;
		this.TabpgDataSyncTroubleshooting.Name = "TabpgDataSyncTroubleshooting";
		System.Windows.Forms.TabPage tabpgDataSyncTroubleshooting2 = this.TabpgDataSyncTroubleshooting;
		margin = new System.Windows.Forms.Padding(3);
		tabpgDataSyncTroubleshooting2.Padding = margin;
		System.Windows.Forms.TabPage tabpgDataSyncTroubleshooting3 = this.TabpgDataSyncTroubleshooting;
		size = new System.Drawing.Size(1020, 530);
		tabpgDataSyncTroubleshooting3.Size = size;
		this.TabpgDataSyncTroubleshooting.TabIndex = 2;
		this.TabpgDataSyncTroubleshooting.Text = "Data Sync Troubleshooting";
		this.TabpgDataSyncTroubleshooting.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.Label12);
		this.GroupBox6.Controls.Add(this.gBox);
		this.GroupBox6.Controls.Add(this.GroupBox7);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox6;
		location = new System.Drawing.Point(5, 6);
		groupBox11.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox6;
		size = new System.Drawing.Size(1010, 518);
		groupBox12.Size = size;
		this.GroupBox6.TabIndex = 3;
		this.GroupBox6.TabStop = false;
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label12.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label25 = this.Label12;
		location = new System.Drawing.Point(403, 19);
		label25.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label26 = this.Label12;
		size = new System.Drawing.Size(214, 25);
		label26.Size = size;
		this.Label12.TabIndex = 2;
		this.Label12.Text = "Candela Service Log";
		this.gBox.Controls.Add(this.btn_Clear);
		this.gBox.Controls.Add(this.btn_GetLog);
		this.gBox.Controls.Add(this.Grid_ServiceLog);
		System.Windows.Forms.GroupBox groupBox13 = this.gBox;
		location = new System.Drawing.Point(404, 43);
		groupBox13.Location = location;
		this.gBox.Name = "gBox";
		System.Windows.Forms.GroupBox groupBox14 = this.gBox;
		size = new System.Drawing.Size(578, 408);
		groupBox14.Size = size;
		this.gBox.TabIndex = 1;
		this.gBox.TabStop = false;
		System.Windows.Forms.Button button27 = this.btn_Clear;
		location = new System.Drawing.Point(497, 379);
		button27.Location = location;
		this.btn_Clear.Name = "btn_Clear";
		System.Windows.Forms.Button button28 = this.btn_Clear;
		size = new System.Drawing.Size(75, 23);
		button28.Size = size;
		this.btn_Clear.TabIndex = 6;
		this.btn_Clear.Text = "Clear";
		this.btn_Clear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btn_GetLog;
		location = new System.Drawing.Point(416, 379);
		button29.Location = location;
		this.btn_GetLog.Name = "btn_GetLog";
		System.Windows.Forms.Button button30 = this.btn_GetLog;
		size = new System.Drawing.Size(75, 23);
		button30.Size = size;
		this.btn_GetLog.TabIndex = 6;
		this.btn_GetLog.Text = "Check Log";
		this.btn_GetLog.UseVisualStyleBackColor = true;
		this.Grid_ServiceLog.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.Grid_ServiceLog.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.Grid_ServiceLog.EmptyRows = true;
		this.Grid_ServiceLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Grid_ServiceLog.GroupByBoxVisible = false;
		this.Grid_ServiceLog.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX grid_ServiceLog = this.Grid_ServiceLog;
		location = new System.Drawing.Point(6, 19);
		grid_ServiceLog.Location = location;
		this.Grid_ServiceLog.Name = "Grid_ServiceLog";
		this.Grid_ServiceLog.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX grid_ServiceLog2 = this.Grid_ServiceLog;
		size = new System.Drawing.Size(566, 357);
		grid_ServiceLog2.Size = size;
		this.Grid_ServiceLog.TabIndex = 5;
		this.Grid_ServiceLog.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.Grid_ServiceLog.Tag = "NotSearchScreen";
		this.Grid_ServiceLog.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox7.Controls.Add(this.btnStart);
		this.GroupBox7.Controls.Add(this.btnStop);
		this.GroupBox7.Controls.Add(this.TextBox2);
		this.GroupBox7.Controls.Add(this.Label11);
		this.GroupBox7.Controls.Add(this.Label10);
		this.GroupBox7.Controls.Add(this.TextBox1);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox7;
		location = new System.Drawing.Point(22, 19);
		groupBox15.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox7;
		size = new System.Drawing.Size(325, 125);
		groupBox16.Size = size;
		this.GroupBox7.TabIndex = 0;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Candela Service";
		this.btnStart.Enabled = false;
		System.Windows.Forms.Button button31 = this.btnStart;
		location = new System.Drawing.Point(143, 90);
		button31.Location = location;
		this.btnStart.Name = "btnStart";
		System.Windows.Forms.Button button32 = this.btnStart;
		size = new System.Drawing.Size(75, 23);
		button32.Size = size;
		this.btnStart.TabIndex = 0;
		this.btnStart.Text = "Start";
		this.btnStart.UseVisualStyleBackColor = true;
		this.btnStop.Enabled = false;
		System.Windows.Forms.Button button33 = this.btnStop;
		location = new System.Drawing.Point(232, 90);
		button33.Location = location;
		this.btnStop.Name = "btnStop";
		System.Windows.Forms.Button button34 = this.btnStop;
		size = new System.Drawing.Size(75, 23);
		button34.Size = size;
		this.btnStop.TabIndex = 0;
		this.btnStop.Text = "Stop";
		this.btnStop.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox9 = this.TextBox2;
		location = new System.Drawing.Point(95, 57);
		textBox9.Location = location;
		this.TextBox2.Name = "TextBox2";
		System.Windows.Forms.TextBox textBox10 = this.TextBox2;
		size = new System.Drawing.Size(212, 20);
		textBox10.Size = size;
		this.TextBox2.TabIndex = 3;
		this.TextBox2.Tag = "ReadOnly";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label11;
		location = new System.Drawing.Point(15, 64);
		label27.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label28 = this.Label11;
		size = new System.Drawing.Size(37, 13);
		label28.Size = size;
		this.Label11.TabIndex = 2;
		this.Label11.Text = "Status";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label10;
		location = new System.Drawing.Point(15, 30);
		label29.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label30 = this.Label10;
		size = new System.Drawing.Size(74, 13);
		label30.Size = size;
		this.Label10.TabIndex = 1;
		this.Label10.Text = "Service Name";
		System.Windows.Forms.TextBox textBox11 = this.TextBox1;
		location = new System.Drawing.Point(95, 23);
		textBox11.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox12 = this.TextBox1;
		size = new System.Drawing.Size(212, 20);
		textBox12.Size = size;
		this.TextBox1.TabIndex = 0;
		this.TextBox1.Tag = "ReadOnly";
		this.Timer1.Interval = 1000;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 609);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPos);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmOffilePosConfiguration";
		this.Text = "Offline POS Configuration";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabPos.ResumeLayout(false);
		this.TabPgPosConfiguration.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.numConfigMins).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numSalesMins).EndInit();
		this.TabPgPosConnectionInfo.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.GridEX2).EndInit();
		this.TabpgDataSyncTroubleshooting.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.gBox.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.Grid_ServiceLog).EndInit();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
		DataTable all = new ShopDAL().GetAll();
		DataRow dataRow = all.NewRow();
		dataRow[1] = ModUtlVariables.gstrComboZeroIndexString;
		dataRow[0] = 0;
		all.Rows.InsertAt(dataRow, 0);
		cmbShop.DataSource = all;
		cmbShop.DisplayMember = all.Columns[1].ColumnName;
		cmbShop.ValueMember = all.Columns[0].ColumnName;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Shop", TextCompare: false) != 0)
		{
			DataTable dataTable = new DataTable();
			dataTable = new RegisterNewClientDAL().GetAll();
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2[2] = ModUtlVariables.gstrComboZeroIndexString;
			dataRow2[0] = 0;
			dataTable.Rows.InsertAt(dataRow2, 0);
			cmbPOS.DataSource = dataTable;
			cmbPOS.DisplayMember = dataTable.Columns[2].ColumnName;
			cmbPOS.ValueMember = dataTable.Columns[0].ColumnName;
		}
		DataTable offlineTills = new RegisterNewClientDAL().GetOfflineTills(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		DataRow dataRow3 = offlineTills.NewRow();
		dataRow3[0] = ModUtlVariables.gstrComboZeroIndexString;
		offlineTills.Rows.InsertAt(dataRow3, 0);
		cmbPosConnection.DataSource = offlineTills;
		cmbPosConnection.DisplayMember = offlineTills.Columns[0].ColumnName;
		cmbPosConnection.ValueMember = offlineTills.Columns[0].ColumnName;
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabPgPosConnectionInfo.Name, TextCompare: false) == 0)
			{
				DataTable dataTable = new DataTable();
				dataTable = new DALReports().GetDataTable("SELECT     PosCode, ConnectionInfo,isnull(defaultconnectionMode ,0) as defaultconnectionmode FROM         tblOfflinePosInfo where POSCode='" + cmbPosConnection.Text.ToString() + "'");
				if (dataTable.Rows.Count > 0)
				{
					if (dataTable.Rows[0][1].ToString().Split('|').Length >= 4)
					{
						txtServerName.Text = dataTable.Rows[0][1].ToString().Split('|')[0].ToString();
						txtUserName.Text = dataTable.Rows[0][1].ToString().Split('|')[1].ToString();
						txtPassword.Text = dataTable.Rows[0][1].ToString().Split('|')[2].ToString();
						txtDbName.Text = dataTable.Rows[0][1].ToString().Split('|')[3].ToString();
					}
					chkOnlineTill.Checked = Conversions.ToBoolean(dataTable.Rows[0][2]);
				}
				return;
			}
			if (cmbShop.SelectedIndex <= 0)
			{
				grdAllRecords.DataSource = null;
				return;
			}
			string empty = string.Empty;
			empty = ShopDAL.GetShopConfigurationValue(Conversions.ToLong(cmbShop.SelectedValue), "SyncOfflinePosData");
			try
			{
				string[] array = empty.Split('|');
				if (array.Length > 0)
				{
					chkSyncConfig.Checked = Conversions.ToBoolean(Interaction.IIf(Conversion.Val(array[0].ToString()) == 0.0, false, true));
					chSyncSales.Checked = Conversions.ToBoolean(Interaction.IIf(Conversion.Val(array[1].ToString()) == 0.0, false, true));
					numConfigMins.Value = Conversions.ToDecimal(Interaction.IIf(Conversion.Val(array[0].ToString()) == 0.0, Conversion.Val(RuntimeHelpers.GetObjectValue(numConfigMins.Tag)), Conversion.Val(array[0].ToString())));
					numSalesMins.Value = Conversions.ToDecimal(Interaction.IIf(Conversion.Val(array[1].ToString()) == 0.0, Conversion.Val(RuntimeHelpers.GetObjectValue(numSalesMins.Tag)), Conversion.Val(array[1].ToString())));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			DataTable dataTable2 = new RegisterNewClientDAL().GetOfflineTills(Conversions.ToInteger(cmbShop.SelectedValue));
			if (dataTable2.Rows.Count > 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "", "[Pos Code]");
				dataTable2 = filterDataFromDataTable.ToTable("Pos");
			}
			grdAllRecords.DataSource = dataTable2;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabPgPosConnectionInfo.Name, TextCompare: false) == 0)
			{
				txtUserName.Text = string.Empty;
				txtServerName.Text = string.Empty;
				txtPassword.Text = string.Empty;
				txtDbName.Text = string.Empty;
				chkOnlineTill.Checked = false;
				return;
			}
			if (cmbPOS.DataSource != null)
			{
				cmbPOS.SelectedIndex = 0;
			}
			cmbPOS.Enabled = true;
			chkOfflinePos.Checked = false;
			if (grdAllRecords.RowCount <= 0)
			{
			}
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabPgPosConnectionInfo.Name, TextCompare: false) == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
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
				UiCtrlGridBar1.btnCSV.Enabled = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabPgPosConnectionInfo.Name, TextCompare: false) == 0)
			{
				if (cmbPosConnection.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					cmbPosConnection.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtServerName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgServerNameMissing"));
					txtServerName.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtUserName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgUserNameMissing"));
					txtUserName.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPassword.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSQLPasswordMissing"));
					txtPassword.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDbName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDBNameMissing"));
					txtDbName.Focus();
					return false;
				}
				FillModel(Condition);
				return true;
			}
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (cmbShop.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					cmbShop.Focus();
					return false;
				}
				if (cmbPOS.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgPosCodRequired"));
					cmbPOS.Focus();
					return false;
				}
			}
			FillModel(Condition);
			if ((cmbPOS.SelectedIndex > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) != 0) ? true : false)
			{
				new RegisterNewClientDAL().IsValidateForSaveOffline(mobjModel, Conversions.ToString(Interaction.IIf(Mode == global::Utility.Utility.EnumDataMode.New, "Save", "Update")));
			}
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

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new RegisterNewClient();
			DataRow dataRow = ((DataTable)cmbPOS.DataSource).Rows[cmbPOS.SelectedIndex];
			RegisterNewClient registerNewClient = mobjModel;
			registerNewClient.ComputerID = Conversions.ToInteger(cmbPOS.SelectedValue);
			registerNewClient.ComputerName = cmbPOS.Text;
			registerNewClient.ComputerType = "POS";
			registerNewClient.ShopID = Conversions.ToInteger(cmbShop.SelectedValue);
			registerNewClient.IsOnlineTill = chkOnlineTill.Checked;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabPgPosConnectionInfo.Name, TextCompare: false) == 0)
			{
				registerNewClient.SyncOfflinePosData = txtServerName.Text + "|" + txtUserName.Text + "|" + txtPassword.Text + "|" + txtDbName.Text;
				registerNewClient.POSCode = cmbPosConnection.Text.ToString();
			}
			else
			{
				registerNewClient.POSCode = dataRow[2].ToString();
				registerNewClient.SyncOfflinePosData = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(chkSyncConfig.Checked, numConfigMins.Value, 0), "|"), Interaction.IIf(chSyncSales.Checked, numSalesMins.Value, 0));
				string text = string.Empty;
				if ((cmbPOS.SelectedIndex > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) != 0) ? true : false)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(registerNewClient.POSCode + ",", Interaction.IIf(chkOfflinePos.Checked, 1, 0)), "|"));
				}
				GridEXRow[] rows = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(gridEXRow.Cells[0].Value, registerNewClient.POSCode, TextCompare: false))))
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, gridEXRow.Cells[0].Value), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow.Cells[1].Value, true, TextCompare: false), 1, 0)), "|"));
					}
				}
				registerNewClient.OffilineSetting = text;
			}
			registerNewClient.ActivityLog.ShopID = -1;
			registerNewClient.ActivityLog.ScreenTitle = TabPgPosConfiguration.Text;
			registerNewClient.ActivityLog.LogGroup = "Utilities";
			registerNewClient.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			registerNewClient = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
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
				if (dialogResult == DialogResult.Yes && new RegisterNewClientDAL().AddOfflineTill(mobjModel, Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabPgPosConnectionInfo.Name, TextCompare: false) == 0, "Connection", ""))))
				{
					GetAllRecords();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabPgPosConnectionInfo.Name, TextCompare: false) == 0)
					{
						cmbPosConnection.SelectedIndex = 0;
						cmbPosConnection.Focus();
					}
					else
					{
						ReSetControls();
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOSDefines"));
					}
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

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new RegisterNewClientDAL().AddOfflineTill(mobjModel, Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabPgPosConnectionInfo.Name, TextCompare: false) == 0, "Connection", ""))))
				{
					GetAllRecords();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabPgPosConnectionInfo.Name, TextCompare: false) == 0)
					{
						cmbPosConnection.SelectedIndex = 0;
						cmbPosConnection.Focus();
					}
					grdAllRecords_SelectionChanged(null, null);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOSUpdated"));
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

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "Delete"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new RegisterNewClientDAL().AddOfflineTill(mobjModel, Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabPgPosConnectionInfo.Name, TextCompare: false) == 0, "Connection", ""))))
					{
						int num = grdAllRecords.Row;
						grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
						GetAllRecords();
						ReSetControls();
						grdAllRecords_SelectionChanged(grdAllRecords, null);
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
						}
						grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOSDeleted"));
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
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	private void frmSalesStatus_Resize(object sender, EventArgs e)
	{
	}

	private void frmSalesStatus_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("PushDiffPriceOfflineTill").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					btnPushPricesOffline.Visible = true;
				}
				else
				{
					btnPushPricesOffline.Visible = false;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				btnPushPricesOffline.Visible = false;
				ProjectData.ClearProjectError();
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			numConfigMins.Tag = numConfigMins.Value;
			numSalesMins.Tag = numSalesMins.Value;
			SetButtonImages();
			FillCombos();
			GetAllRecords();
			ReSetControls();
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) != 0))
			{
				if (TabPos.Contains(TabPgPosConnectionInfo))
				{
					TabPos.TabPages.Remove(TabPgPosConnectionInfo);
				}
				if (TabPos.Contains(TabpgDataSyncTroubleshooting))
				{
					TabPos.TabPages.Remove(TabpgDataSyncTroubleshooting);
				}
			}
			else
			{
				if (TabPos.Contains(TabPgPosConfiguration))
				{
					TabPos.TabPages.Remove(TabPgPosConfiguration);
				}
				if (TabPos.Contains(TabpgDataSyncTroubleshooting))
				{
					TabPos.TabPages.Remove(TabpgDataSyncTroubleshooting);
				}
			}
			GroupBox4.Visible = false;
			chkOfflinePos_CheckedChanged(chkOfflinePos, null);
			chSyncSales_CheckedChanged(chSyncSales, null);
			if (TabPos.Contains(TabpgDataSyncTroubleshooting))
			{
				TabPos.TabPages.Remove(TabpgDataSyncTroubleshooting);
			}
			lblPosCode.Text = "Offline Till POS Code:";
			lblDbServerName.Text = "Offline Till DB Server Name:";
			lblUserName.Text = "SQL User Name:";
			lblPassword.Text = "SQL Password:";
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSalesStatus_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				GetAllRecords();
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabPgPosConnectionInfo.Name, TextCompare: false) == 0)
				{
					cmbPosConnection.SelectedIndex = 0;
					cmbPosConnection.Focus();
					btnConfigTransfer.Enabled = false;
				}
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
			}
			else if (grdAllRecords.GetRow() != null)
			{
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
					return;
				}
				cmbPOS.Text = grdAllRecords.GetValue(0).ToString();
				cmbPOS.Enabled = false;
				chkOfflinePos.Checked = Conversions.ToBoolean(grdAllRecords.GetValue(1).ToString());
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void frmSalesStatus_KeyDown(object sender, KeyEventArgs e)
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
			else if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				ModUtlVariables.gblnShowHelp = false;
				if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
				{
					Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Offline Pos Configuration");
					ModUtlVariables.gblnShowHelp = true;
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void cmbShop_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			chSyncSales.Checked = false;
			chkSyncConfig.Checked = false;
			numConfigMins.Value = new decimal(Conversion.Val(RuntimeHelpers.GetObjectValue(numConfigMins.Tag)));
			numSalesMins.Value = new decimal(Conversion.Val(RuntimeHelpers.GetObjectValue(numSalesMins.Tag)));
			if (cmbShop.SelectedIndex == 0)
			{
				GroupBox3.Enabled = false;
			}
			else
			{
				GroupBox3.Enabled = true;
			}
			ReSetControls();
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

	private void chkOfflinePos_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void chSyncSales_CheckedChanged(object sender, EventArgs e)
	{
		numSalesMins.Enabled = chSyncSales.Checked;
		numConfigMins.Enabled = chkSyncConfig.Checked;
	}

	private void cmbPosConnection_SelectedIndexChanged(object sender, EventArgs e)
	{
		ReSetControls();
		btnConfigTransfer.Enabled = false;
		if (cmbPosConnection.SelectedIndex > 0)
		{
			GetAllRecords("Connection");
		}
	}

	private void btnTestConnection_Click(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection("Password=" + txtPassword.Text + ";Persist Security Info=True;User ID=" + txtUserName.Text + ";Initial Catalog=" + txtDbName.Text + ";Data Source=" + txtServerName.Text);
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				Cursor = Cursors.WaitCursor;
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				ModUtlGlobalFunctions.ShowProgressBar("Establishing Connection....", this);
				Application.DoEvents();
				sqlConnection.Open();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				ModUtlGlobalFunctions.EndProgressBar(this);
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.ShowInformationMessage("Test connection succeeded");
				FillModel();
				if (new RegisterNewClientDAL().AddOfflineTill(mobjModel, Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabPgPosConnectionInfo.Name, TextCompare: false) == 0, "Connection", ""))))
				{
				}
				DataRowView dataRowView = (DataRowView)cmbPosConnection.SelectedItem;
				btnConfigTransfer.Enabled = Conversions.ToBoolean(dataRowView[1].ToString());
				PictureBox1.Visible = Conversions.ToBoolean(dataRowView[1].ToString());
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (ex2.Message.Contains("Cannot open database"))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDBIncorrect"));
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			ModUtlGlobalFunctions.EndProgressBar(this);
			Cursor = Cursors.Default;
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			ModUtlGlobalFunctions.EndProgressBar(this);
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}

	private void TabPos_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabPos.SelectedTab.Name, TabpgDataSyncTroubleshooting.Name, TextCompare: false) == 0)
		{
			try
			{
				GroupBox6.Visible = true;
				if (btnCancel.Enabled)
				{
					btnCancel.Enabled = false;
				}
				if (btnSave.Enabled)
				{
					btnSave.Enabled = false;
				}
				if (btnUpdate.Enabled)
				{
					btnUpdate.Enabled = false;
				}
				if (btnDelete.Enabled)
				{
					btnDelete.Enabled = false;
				}
				if (btnNew.Enabled)
				{
					btnNew.Enabled = false;
				}
				TextBox1.Text = "Candela Scheduler";
				service = new ServiceController(TextBox1.Text.Trim());
				ServiceController[] services = ServiceController.GetServices();
				ServiceController[] array = services;
				for (int i = 0; i < array.Length; i = checked(i + 1))
				{
					service = array[i];
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(service.ServiceName, "CandelaScheduler", TextCompare: false) == 0)
					{
						TextBox2.Text = service.Status.ToString();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TextBox2.Text, "Running", TextCompare: false) == 0)
						{
							btnStop.Enabled = true;
						}
						else
						{
							btnStart.Enabled = true;
						}
						return;
					}
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCandelaSchdService"));
				return;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, "Exception Error");
				ProjectData.ClearProjectError();
				return;
			}
		}
		if (!btnCancel.Enabled)
		{
			btnCancel.Enabled = true;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		try
		{
			service = new ServiceController(TextBox1.Text.Trim());
			service.Start();
			Timer1.Interval = Conversions.ToInteger("100");
			Timer1.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, "Exception Error");
			ProjectData.ClearProjectError();
		}
	}

	private void btnStop_Click(object sender, EventArgs e)
	{
		try
		{
			service = new ServiceController(TextBox1.Text.Trim());
			if (service.CanStop)
			{
				service.Stop();
				Timer1.Interval = Conversions.ToInteger("100");
				Timer1.Enabled = true;
			}
			else
			{
				Interaction.MsgBox("Service Already Stopped.", MsgBoxStyle.Critical, "Error");
				Timer1_Tick(this, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, "Exception Error");
			ProjectData.ClearProjectError();
		}
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		Timer1.Enabled = false;
		service = new ServiceController(TextBox1.Text.Trim());
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(service.Status.ToString(), "Running", TextCompare: false) == 0)
		{
			Timer1.Interval = Conversions.ToInteger("30000");
			btnStop.Enabled = true;
			btnStart.Enabled = false;
			TextBox2.Text = service.Status.ToString();
			btn_GetLog_Click(this, null);
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(service.Status.ToString(), "Stopped", TextCompare: false) == 0)
		{
			Timer1.Interval = Conversions.ToInteger("10000");
			btnStop.Enabled = false;
			btnStart.Enabled = true;
			TextBox2.Text = service.Status.ToString();
			btn_GetLog_Click(this, null);
		}
		else
		{
			Timer1.Interval = Conversions.ToInteger("10000");
			TextBox2.Text = service.Status.ToString();
			btnStop.Enabled = false;
			btnStart.Enabled = false;
			btn_GetLog_Click(this, null);
		}
		Timer1.Enabled = true;
	}

	private void btn_GetLog_Click(object sender, EventArgs e)
	{
		try
		{
			EventLog eventLog = new EventLog("CandelaLog");
			DataTable dataTable = new DataTable();
			DataColumn dataColumn = new DataColumn("Time", typeof(string));
			DataColumn dataColumn2 = new DataColumn("Detail", typeof(string));
			dataColumn.Caption = "Time";
			dataColumn2.Caption = "Detail";
			dataTable.Columns.Add(dataColumn);
			dataTable.Columns.Add(dataColumn2);
			foreach (EventLogEntry entry in eventLog.Entries)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Time"] = entry.TimeGenerated.ToString();
				dataRow["Detail"] = entry.Message;
				dataTable.Rows.InsertAt(dataRow, 0);
				dataTable.AcceptChanges();
			}
			if (dataTable.Rows.Count > 0)
			{
				Grid_ServiceLog.DataSource = dataTable;
				Grid_ServiceLog.RetrieveStructure();
				Grid_ServiceLog.RootTable.Columns["Time"].Width = 150;
				Grid_ServiceLog.RootTable.Columns["Detail"].Width = 350;
			}
			else
			{
				Grid_ServiceLog.DataSource = null;
				Grid_ServiceLog.RetrieveStructure();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btn_Clear_Click(object sender, EventArgs e)
	{
		try
		{
			if (Grid_ServiceLog.RowCount <= 0)
			{
				Interaction.MsgBox("No record exists.", MsgBoxStyle.Information, "Candela Service Log");
			}
			else if (Interaction.MsgBox("Are you sure to clear the log?", MsgBoxStyle.YesNo, "Candela") == MsgBoxResult.Yes)
			{
				EventLog eventLog = new EventLog("CandelaLog");
				eventLog.Clear();
				Grid_ServiceLog.DataSource = null;
				Grid_ServiceLog.RetrieveStructure();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnConfigTransfer_Click(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtServerName.Text.Trim(), string.Empty, TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please enter server name");
			txtServerName.Focus();
			return;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDbName.Text.Trim(), string.Empty, TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please enter database name");
			txtDbName.Focus();
			return;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtUserName.Text.Trim(), string.Empty, TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please enter user name");
			txtUserName.Focus();
			return;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPassword.Text.Trim(), string.Empty, TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please enter password");
			txtPassword.Focus();
		}
		if (ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to Export configuration data to selected database?", MessageBoxDefaultButton.Button1) != DialogResult.Yes)
		{
			return;
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.DataSource = txtServerName.Text.Trim();
		sqlConnectionStringBuilder.InitialCatalog = txtDbName.Text.Trim();
		sqlConnectionStringBuilder.UserID = txtUserName.Text.Trim();
		sqlConnectionStringBuilder.Password = txtPassword.Text.Trim();
		OfflinePOSConfigDAL offlinePOSConfigDAL = new OfflinePOSConfigDAL();
		try
		{
			frmProgressBar_Dynamic frmPrgBar = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Creating link server", "Exporting Configuration");
			if (offlinePOSConfigDAL.importConfiguration(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ref frmPrgBar, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.GetSystemConfigurationValue("PushDiffPriceOfflineTill"), global::Utility.Utility.GetSystemConfigurationValue("ImportConfigWhileLogin"), cmbPosConnection.Text.ToString(), "OfflineTill"))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Configuration has been transferred successfully");
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Could not transfer configurations please try again.");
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

	private void btnPushPricesOffline_Click(object sender, EventArgs e)
	{
		DataTable offlineTills = new RegisterNewClientDAL().GetOfflineTills(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		GridEX1.DataSource = null;
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("POS Code");
		dataTable.Columns.Add("Status");
		dataTable.Columns.Add("Message");
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		DataTable dataTable4 = new DataTable();
		GridEX1.DataSource = null;
		GridEX1.DataSource = dataTable;
		GridEX1.RetrieveStructure();
		GridEX1.Visible = true;
		applyGridSettingsForStatus();
		DataTable dataTable5 = new DataTable();
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		DataTable dataTable6 = new DataTable();
		DataTable dataTable7 = new DataTable();
		int num2 = 0;
		dataTable6 = new DALReports().GetDataTable("SELECT CONVERT(DATETIME, CONVERT(VARCHAR(19),max(DeletedDateTime), 120)) from tblDeletedPriceInfo where tablename='tbldefproductprice'");
		if (dataTable6.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable6.Rows[0][0].ToString()))
		{
			DateTime dateTime = Conversions.ToDate(dataTable6.Rows[0][0]);
			num = 1;
		}
		dataTable7 = new DALReports().GetDataTable("SELECT CONVERT(DATETIME, CONVERT(VARCHAR(19),max(DeletedDateTime), 120)) from tblDeletedPriceInfo where tablename='tbldefproductpriceShopBased'");
		if (dataTable7.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable7.Rows[0][0].ToString()))
		{
			DateTime dateTime2 = Conversions.ToDate(dataTable7.Rows[0][0]);
			num2 = 1;
		}
		dataTable5 = new DALReports().GetDataTable("SELECT CONVERT(DATETIME, CONVERT(VARCHAR(19),max(syncdate), 120)) from tbldefproductprice");
		DateTime dateTime3 = default(DateTime);
		if (dataTable5.Rows.Count > 0)
		{
			dateTime3 = Conversions.ToDate(dataTable5.Rows[0][0]);
		}
		bool flag3 = false;
		DataTable dataTable8 = new DataTable();
		dataTable8 = new DALReports().GetDataTable("SELECT CONVERT(DATETIME, CONVERT(VARCHAR(19),max(last_updated), 120)) from tbldefproductpriceshopbased");
		DateTime dateTime4;
		if (dataTable8.Rows.Count > 0)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable8.Rows[0][0])))
			{
				dateTime4 = Conversions.ToDate(dataTable8.Rows[0][0]);
				flag3 = true;
			}
			else
			{
				dateTime4 = DateTime.Now;
			}
		}
		else
		{
			dateTime4 = DateTime.Now;
		}
		bool flag4 = false;
		DataTable dataTable9 = new DataTable();
		dataTable9 = new DALReports().GetDataTable("select case when CONVERT(DATETIME, CONVERT(VARCHAR(19),entereddate, 120)) > CONVERT(DATETIME, CONVERT(VARCHAR(19),editeddate, 120))  then CONVERT(DATETIME, CONVERT(VARCHAR(19),entereddate, 120))  else CONVERT(DATETIME, CONVERT(VARCHAR(19),editeddate, 120))  end as maxdate from(select CONVERT(DATETIME, CONVERT(VARCHAR(19),max(entereddate), 120))  as entereddate,CONVERT(DATETIME, CONVERT(VARCHAR(19),isnull(max(editeddate),max(entereddate)), 120))  as editeddate from tbldefdiscounts) b");
		DateTime dateTime5 = default(DateTime);
		if (dataTable9.Rows.Count > 0 && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable9.Rows[0][0])))
		{
			dateTime5 = Conversions.ToDate(dataTable9.Rows[0][0]);
			flag4 = true;
		}
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Creating link server", "Transferring prices to offline till(s)");
				frmProgressBar_Dynamic2.PB.Maximum = offlineTills.Rows.Count;
				if (offlineTills.Rows.Count > 0)
				{
				}
				OfflinePOSConfigDAL offlinePOSConfigDAL = new OfflinePOSConfigDAL();
				DateTime dateTime6 = default(DateTime);
				DateTime dateTime7 = default(DateTime);
				DateTime t = default(DateTime);
				foreach (DataRow row in offlineTills.Rows)
				{
					SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
					DataTable dataTable10 = new DataTable();
					string text = Conversions.ToString(row["POS Code"]);
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					Application.DoEvents();
					frmProgressBar_Dynamic2.lblStatus.Text = "Adding Shop Server Prices at " + text;
					DataTable dataTable11 = new DataTable();
					dataTable11 = new DALReports().GetDataTable("SELECT PosCode, ConnectionInfo,isnull(defaultconnectionMode ,0) as defaultconnectionmode FROM         tblOfflinePosInfo where POSCode='" + text + "'");
					if (dataTable11.Rows.Count <= 0)
					{
						continue;
					}
					if (dataTable11.Rows[0][1].ToString().Split('|').Length >= 4)
					{
						string dataSource = dataTable11.Rows[0][1].ToString().Split('|')[0].ToString();
						string userID = dataTable11.Rows[0][1].ToString().Split('|')[1].ToString();
						string password = dataTable11.Rows[0][1].ToString().Split('|')[2].ToString();
						string initialCatalog = dataTable11.Rows[0][1].ToString().Split('|')[3].ToString();
						sqlConnectionStringBuilder.DataSource = dataSource;
						sqlConnectionStringBuilder.InitialCatalog = initialCatalog;
						sqlConnectionStringBuilder.UserID = userID;
						sqlConnectionStringBuilder.Password = password;
					}
					if (flag4)
					{
						bool flag5 = false;
						dataTable10 = new DALReports().GetDataTable("select LastSyncTime from tblOfflineSync where tablename='tblDefDiscounts' and OfflinePOSCode='" + text + "'");
						if (dataTable10.Rows.Count > 0)
						{
							dateTime6 = Conversions.ToDate(dataTable10.Rows[0][0]);
						}
						else
						{
							try
							{
								offlinePOSConfigDAL.ImportProductPriceTable(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text.ToString(), IsAlreadyAdded: false, "tblDefDiscounts");
								offlinePOSConfigDAL.ImportProductPriceTable(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text.ToString(), IsAlreadyAdded: false, "tblDefDiscountProducts");
								offlinePOSConfigDAL.ImportProductPriceTable(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text.ToString(), IsAlreadyAdded: false, "tblDefDiscountShops");
								offlinePOSConfigDAL.ImportProductPriceTable(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text.ToString(), IsAlreadyAdded: false, "tbldefdiscountProductsTier");
								DataRow dataRow2 = dataTable.NewRow();
								dataRow2["POS Code"] = text;
								dataRow2["Status"] = "Success";
								dataRow2["Message"] = "Discounts transferred successfully";
								dataTable.Rows.Add(dataRow2);
								GridEX1.DataSource = null;
								GridEX1.DataSource = dataTable;
								GridEX1.RetrieveStructure();
								applyGridSettingsForStatus();
								string commandText = "Insert into tblOfflineSync(OfflinePOSCode,TableName,LastSyncTime) values('" + text.ToString() + "','tblDefDiscounts','" + dateTime5.ToString("yyyy-MM-dd HH:mm:ss") + "')";
								SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								DataRow dataRow3 = dataTable.NewRow();
								dataRow3["POS Code"] = text;
								dataRow3["Status"] = "Error";
								dataRow3["Message"] = "Error While transfering Discounts. Please Relogin Candela at that till '" + text + "'";
								dataTable.Rows.Add(dataRow3);
								GridEX1.DataSource = null;
								GridEX1.DataSource = dataTable;
								GridEX1.RetrieveStructure();
								applyGridSettingsForStatus();
								ProjectData.ClearProjectError();
							}
							flag5 = true;
						}
						if (!flag5)
						{
							try
							{
								dataTable4 = new DALReports().GetDataTable("select * from tbldefdiscounts  where CONVERT(DATETIME, CONVERT(VARCHAR(19),enteredDate, 120)) >'" + dateTime6.ToString("yyyy-MM-dd HH:mm:ss") + "'or CONVERT(DATETIME, CONVERT(VARCHAR(19),editeddate, 120))>'" + dateTime6.ToString("yyyy-MM-dd HH:mm:ss") + "'");
								foreach (DataRow row2 in dataTable4.Rows)
								{
									int num3 = Conversions.ToInteger(row2["Discount_id"]);
									offlinePOSConfigDAL.ImportProductPriceTable(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text, IsAlreadyAdded: true, "tbldefdiscounts", num3);
									DataTable dataTable12 = new DALReports().GetDataTable("select * from tblDefDiscountShops  where Discount_ID =" + Conversions.ToString(num3));
									DataTable dataTable13 = new DALReports().GetDataTable("select * from tbldefdiscountProductsTier   where Discount_ID =" + Conversions.ToString(num3));
									DataTable dataTable14 = new DALReports().GetDataTable("select * from tblDefDiscountProducts  where Discount_ID =" + Conversions.ToString(num3));
									foreach (DataRow row3 in dataTable12.Rows)
									{
										int productPriceId = Conversions.ToInteger(row3["discount_shop_id"]);
										offlinePOSConfigDAL.ImportProductPriceTable(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text, IsAlreadyAdded: true, "tblDefDiscountShops", productPriceId);
									}
									foreach (DataRow row4 in dataTable13.Rows)
									{
										int productPriceId2 = Conversions.ToInteger(row4["Tier_ID"]);
										offlinePOSConfigDAL.ImportProductPriceTable(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text, IsAlreadyAdded: true, "tbldefdiscountProductsTier", productPriceId2);
									}
									foreach (DataRow row5 in dataTable14.Rows)
									{
										int productPriceId3 = Conversions.ToInteger(row5["discount_product_id"]);
										offlinePOSConfigDAL.ImportProductPriceTable(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text, IsAlreadyAdded: true, "tblDefDiscountProducts", productPriceId3);
									}
								}
								string text2 = "";
								text2 = "Update tblOfflineSync set LastSyncTime='" + dateTime5.ToString("yyyy-MM-dd HH:mm:ss") + "',TransferCount=" + Conversions.ToString(dataTable4.Rows.Count) + " where tablename='tblDefDiscounts' and OfflinePOSCode='" + text + "';";
								SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text2, null);
								if (dataTable4.Rows.Count == 0)
								{
									DataRow dataRow8 = dataTable.NewRow();
									dataRow8["POS Code"] = text;
									dataRow8["Status"] = "Success";
									dataRow8["Message"] = "Discounts are already updated.";
									dataTable.Rows.Add(dataRow8);
									GridEX1.DataSource = null;
									GridEX1.DataSource = dataTable;
									GridEX1.RetrieveStructure();
									applyGridSettingsForStatus();
								}
								else
								{
									DataRow dataRow9 = dataTable.NewRow();
									dataRow9["POS Code"] = text;
									dataRow9["Status"] = "Success";
									dataRow9["Message"] = "Product Discounts prices transferred successfully";
									dataTable.Rows.Add(dataRow9);
									GridEX1.DataSource = null;
									GridEX1.DataSource = dataTable;
									GridEX1.RetrieveStructure();
									applyGridSettingsForStatus();
								}
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								DataRow dataRow10 = dataTable.NewRow();
								dataRow10["POS Code"] = text;
								dataRow10["Status"] = "Error";
								dataRow10["Message"] = "Error While transfering Discounts. Please Relogin Candela at that till '" + text + "'" + ex4.Message.ToString();
								dataTable.Rows.Add(dataRow10);
								GridEX1.DataSource = null;
								GridEX1.DataSource = dataTable;
								GridEX1.RetrieveStructure();
								applyGridSettingsForStatus();
								ProjectData.ClearProjectError();
							}
						}
					}
					if (flag3)
					{
						bool flag6 = false;
						dataTable10 = new DALReports().GetDataTable("select LastSyncTime from tblOfflineSync where tablename='tbldefproductpriceshopbased' and OfflinePOSCode='" + text + "'");
						if (dataTable10.Rows.Count > 0)
						{
							dateTime7 = Conversions.ToDate(dataTable10.Rows[0][0]);
						}
						else
						{
							try
							{
								offlinePOSConfigDAL.ImportProductPriceTable(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text.ToString(), IsAlreadyAdded: false, "tbldefproductpriceshopbased");
								DataRow dataRow11 = dataTable.NewRow();
								dataRow11["POS Code"] = text;
								dataRow11["Status"] = "Success";
								dataRow11["Message"] = "Shop Based Product prices transferred successfully";
								dataTable.Rows.Add(dataRow11);
								GridEX1.DataSource = null;
								GridEX1.DataSource = dataTable;
								GridEX1.RetrieveStructure();
								applyGridSettingsForStatus();
								string commandText2 = "Insert into tblOfflineSync(OfflinePOSCode,TableName,LastSyncTime) values('" + text.ToString() + "','tbldefproductpriceshopbased','" + dateTime3.ToString("yyyy-MM-dd HH:mm:ss") + "')";
								SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText2, null);
							}
							catch (Exception ex5)
							{
								ProjectData.SetProjectError(ex5);
								Exception ex6 = ex5;
								DataRow dataRow12 = dataTable.NewRow();
								dataRow12["POS Code"] = text;
								dataRow12["Status"] = "Error";
								dataRow12["Message"] = "Error While Transfering Shop Based Product price" + ex6.Message.ToString();
								dataTable.Rows.Add(dataRow12);
								GridEX1.DataSource = null;
								GridEX1.DataSource = dataTable;
								GridEX1.RetrieveStructure();
								applyGridSettingsForStatus();
								ProjectData.ClearProjectError();
							}
							flag6 = true;
						}
						if (!flag6)
						{
							try
							{
								if ((num2 > 0) & !flag2)
								{
									DataTable dataTable15 = new DALReports().GetDataTable("Select deletedRecordId from tblDeletedPriceInfo where CONVERT(DATETIME, CONVERT(VARCHAR(19),DeletedDateTime, 120)) >'" + dateTime7.ToString("yyyy-MM-dd HH:mm:ss") + "' and tablename='tbldefproductpriceshopbased'");
									foreach (DataRow row6 in dataTable15.Rows)
									{
										int deletedRecordId = Conversions.ToInteger(row6["deletedRecordId"]);
										offlinePOSConfigDAL.DeleteRecords(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text, deletedRecordId, "tbldefproductpriceshopbased");
									}
								}
							}
							catch (Exception ex7)
							{
								ProjectData.SetProjectError(ex7);
								Exception ex8 = ex7;
								ProjectData.ClearProjectError();
							}
							flag2 = false;
							if (DateTime.Compare(dateTime4, dateTime7) > 0)
							{
								if (dataTable3.Rows.Count <= 0)
								{
									dataTable3 = new DALReports().GetDataTable("SELECt * from tbldefproductpriceshopbased where CONVERT(DATETIME, CONVERT(VARCHAR(19),Last_updated, 120)) >'" + dateTime7.ToString("yyyy-MM-dd HH:mm:ss") + "'");
									t = dateTime7;
								}
								else if (DateTime.Compare(t, dateTime7) > 0)
								{
									dataTable3 = new DALReports().GetDataTable("SELECt * from tbldefproductpriceshopbased where CONVERT(DATETIME, CONVERT(VARCHAR(19),Last_updated, 120)) >'" + dateTime7.ToString("yyyy-MM-dd HH:mm:ss") + "'");
									t = dateTime7;
								}
								try
								{
									foreach (DataRow row7 in dataTable3.Rows)
									{
										int productPriceId4 = Conversions.ToInteger(row7["Shop_product_price_id"]);
										offlinePOSConfigDAL.ImportProductPriceTable(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text, IsAlreadyAdded: true, "tbldefproductpriceshopbased", productPriceId4);
									}
									string text3 = "";
									text3 = "Update tblOfflineSync set LastSyncTime='" + dateTime4.ToString("yyyy-MM-dd HH:mm:ss") + "',TransferCount=" + Conversions.ToString(dataTable3.Rows.Count) + " where tablename='tbldefproductpriceshopbased' and OfflinePOSCode='" + text + "';";
									SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text3, null);
									DataRow dataRow15 = dataTable.NewRow();
									dataRow15["POS Code"] = text;
									dataRow15["Status"] = "Success";
									dataRow15["Message"] = "Shop Based Product prices transferred successfully";
									dataTable.Rows.Add(dataRow15);
									GridEX1.DataSource = null;
									GridEX1.DataSource = dataTable;
									GridEX1.RetrieveStructure();
									applyGridSettingsForStatus();
								}
								catch (Exception ex9)
								{
									ProjectData.SetProjectError(ex9);
									Exception ex10 = ex9;
									flag2 = true;
									DataRow dataRow16 = dataTable.NewRow();
									dataRow16["POS Code"] = text;
									dataRow16["Status"] = "Error";
									dataRow16["Message"] = "Error While Transfering Shop Based Product price" + ex10.Message.ToString();
									dataTable.Rows.Add(dataRow16);
									GridEX1.DataSource = null;
									GridEX1.DataSource = dataTable;
									GridEX1.RetrieveStructure();
									applyGridSettingsForStatus();
									ProjectData.ClearProjectError();
								}
							}
							else
							{
								DataRow dataRow17 = dataTable.NewRow();
								dataRow17["POS Code"] = text;
								dataRow17["Status"] = "Success";
								dataRow17["Message"] = "Shop Based Product prices are already updated.";
								dataTable.Rows.Add(dataRow17);
								GridEX1.DataSource = null;
								GridEX1.DataSource = dataTable;
								GridEX1.RetrieveStructure();
								applyGridSettingsForStatus();
							}
						}
					}
					else
					{
						try
						{
							offlinePOSConfigDAL.DeleteRecordsAll(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text, "tbldefproductpriceshopbased");
						}
						catch (Exception ex11)
						{
							ProjectData.SetProjectError(ex11);
							Exception ex12 = ex11;
							ProjectData.ClearProjectError();
						}
					}
					dataTable10 = new DALReports().GetDataTable("select LastSyncTime from tblOfflineSync where tablename='tbldefProductprice' and OfflinePOSCode='" + text + "'");
					if (dataTable10.Rows.Count > 0)
					{
						DateTime dateTime8 = Conversions.ToDate(dataTable10.Rows[0][0]);
						flag = false;
						try
						{
							if ((num > 0) & !flag)
							{
								DataTable dataTable16 = new DALReports().GetDataTable("Select deletedRecordId from tblDeletedPriceInfo where CONVERT(DATETIME, CONVERT(VARCHAR(19),DeletedDateTime, 120)) >'" + dateTime8.ToString("yyyy-MM-dd HH:mm:ss") + "' and tablename='tbldefproductprice'");
								foreach (DataRow row8 in dataTable16.Rows)
								{
									int deletedRecordId2 = Conversions.ToInteger(row8["deletedRecordId"]);
									offlinePOSConfigDAL.DeleteRecords(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text, deletedRecordId2, "tbldefproductprice");
								}
							}
						}
						catch (Exception ex13)
						{
							ProjectData.SetProjectError(ex13);
							Exception ex14 = ex13;
							ProjectData.ClearProjectError();
						}
						if (DateTime.Compare(dateTime3, dateTime8) > 0)
						{
							if (dataTable2.Rows.Count <= 0)
							{
								dataTable2 = new DALReports().GetDataTable("SELECt * from tbldefproductprice where CONVERT(DATETIME, CONVERT(VARCHAR(19),syncdate, 120)) >'" + dateTime8.ToString("yyyy-MM-dd HH:mm:ss") + "'");
								t = dateTime8;
							}
							else if (DateTime.Compare(t, dateTime8) > 0)
							{
								dataTable2 = new DALReports().GetDataTable("SELECt * from tbldefproductprice where CONVERT(DATETIME, CONVERT(VARCHAR(19),syncdate, 120)) >'" + dateTime8.ToString("yyyy-MM-dd HH:mm:ss") + "'");
								t = dateTime8;
							}
							try
							{
								foreach (DataRow row9 in dataTable2.Rows)
								{
									int productPriceId5 = Conversions.ToInteger(row9["product_price_id"]);
									offlinePOSConfigDAL.ImportProductPriceTable(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text, IsAlreadyAdded: true, "tbldefproductprice", productPriceId5);
								}
								string commandText3 = "Update tblOfflineSync set LastSyncTime='" + dateTime3.ToString("yyyy-MM-dd HH:mm:ss") + "',TransferCount=" + Conversions.ToString(dataTable2.Rows.Count) + " where tablename='tblDefProductPrice' and OfflinePOSCode='" + text + "';";
								SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText3, null);
								DataRow dataRow20 = dataTable.NewRow();
								dataRow20["POS Code"] = text;
								dataRow20["Status"] = "Success";
								dataRow20["Message"] = "Product prices transferred successfully";
								dataTable.Rows.Add(dataRow20);
								GridEX1.DataSource = null;
								GridEX1.DataSource = dataTable;
								GridEX1.RetrieveStructure();
								applyGridSettingsForStatus();
							}
							catch (Exception ex15)
							{
								ProjectData.SetProjectError(ex15);
								Exception ex16 = ex15;
								flag = true;
								DataRow dataRow21 = dataTable.NewRow();
								dataRow21["POS Code"] = text;
								dataRow21["Status"] = "Error";
								dataRow21["Message"] = ex16.Message.ToString();
								dataTable.Rows.Add(dataRow21);
								GridEX1.DataSource = null;
								GridEX1.DataSource = dataTable;
								GridEX1.RetrieveStructure();
								applyGridSettingsForStatus();
								ProjectData.ClearProjectError();
							}
						}
						else
						{
							DataRow dataRow22 = dataTable.NewRow();
							dataRow22["POS Code"] = text;
							dataRow22["Status"] = "Success";
							dataRow22["Message"] = "Product prices are already updated.";
							dataTable.Rows.Add(dataRow22);
							GridEX1.DataSource = null;
							GridEX1.DataSource = dataTable;
							GridEX1.RetrieveStructure();
							applyGridSettingsForStatus();
						}
					}
					else
					{
						try
						{
							offlinePOSConfigDAL.ImportProductPriceTable(sqlConnectionStringBuilder.ToString(), SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text.ToString(), IsAlreadyAdded: false, "tbldefproductprice");
							DataRow dataRow23 = dataTable.NewRow();
							dataRow23["POS Code"] = text;
							dataRow23["Status"] = "Success";
							dataRow23["Message"] = "Product prices transferred successfully";
							dataTable.Rows.Add(dataRow23);
							GridEX1.DataSource = null;
							GridEX1.DataSource = dataTable;
							GridEX1.RetrieveStructure();
							applyGridSettingsForStatus();
							string commandText4 = "Insert into tblOfflineSync(OfflinePOSCode,TableName,LastSyncTime) values('" + text.ToString() + "','tblDefProductPrice','" + dateTime3.ToString("yyyy-MM-dd HH:mm:ss") + "')";
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText4, null);
						}
						catch (Exception ex17)
						{
							ProjectData.SetProjectError(ex17);
							Exception ex18 = ex17;
							DataRow dataRow24 = dataTable.NewRow();
							dataRow24["POS Code"] = text;
							dataRow24["Status"] = "Error";
							dataRow24["Message"] = ex18.Message.ToString();
							dataTable.Rows.Add(dataRow24);
							GridEX1.DataSource = null;
							GridEX1.DataSource = dataTable;
							GridEX1.RetrieveStructure();
							applyGridSettingsForStatus();
							ProjectData.ClearProjectError();
						}
					}
				}
				frmProgressBar_Dynamic2?.Close();
				string path = new ShopDeviceConfigDAL().getPath(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				DataTable dataTable17 = new DataTable();
				DataTable dataTable18 = new DataTable();
				DataTable dataTable19 = new DataTable();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(path, string.Empty, TextCompare: false) != 0)
				{
					dataTable17 = new DALReports().GetDataTable("select LastSyncTime-1 from tblOfflineSync where OfflinePOSCode='weighingPrice'");
					DateTime lasSyncTime;
					if (dataTable17.Rows.Count > 0)
					{
						lasSyncTime = Conversions.ToDate(dataTable17.Rows[0][0]);
					}
					else
					{
						string commandText5 = "Insert into tblOfflineSync(OfflinePOSCode,TableName,LastSyncTime,TransferCount) values('weighingPrice','',getdate()-1,null)";
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText5, null);
						dataTable17 = new DALReports().GetDataTable("select LastSyncTime from tblOfflineSync where OfflinePOSCode='weighingPrice'");
						lasSyncTime = Conversions.ToDate(dataTable17.Rows[0][0]);
					}
					dataTable19 = GenerateWeighningReport(lasSyncTime, dateTime3, dateTime4);
					GridEX2.DataSource = dataTable19;
					GridEX2.RetrieveStructure();
					applyGridSettingsForCSV();
					if (dataTable19.Rows.Count > 0 && ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0)
					{
						string path2 = new ShopDeviceConfigDAL().getPath(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
						path2 += "\\digiscale.csv";
						if (path2.Length > 0)
						{
							StringBuilder stringBuilder = new StringBuilder();
							StreamWriter streamWriter;
							if (!File.Exists(path2))
							{
								streamWriter = new StreamWriter(path2);
							}
							else
							{
								File.Delete(path2);
								streamWriter = new StreamWriter(path2);
							}
							StringBuilder stringBuilder2 = stringBuilder;
							object obj = "";
							int num4 = GridEX2.RootTable.Columns.Count - 1;
							int num5 = 0;
							while (true)
							{
								int num6 = num5;
								int num7 = num4;
								if (num6 > num7)
								{
									break;
								}
								if (GridEX2.RootTable.Columns[num5].Visible)
								{
									obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, GridEX2.RootTable.Columns[num5].Caption.Replace(",", "").ToString().Replace("\r\n", " ")), ", ");
								}
								num5++;
							}
							stringBuilder2.AppendLine(Conversions.ToString(obj));
							obj = ", ";
							int num8 = GridEX2.RootTable.ChildTables.Count - 1;
							int num9 = 0;
							while (true)
							{
								int num10 = num9;
								int num7 = num8;
								if (num10 > num7)
								{
									break;
								}
								int num11 = GridEX2.RootTable.ChildTables[num9].Columns.Count - 1;
								int num12 = 0;
								while (true)
								{
									int num13 = num12;
									num7 = num11;
									if (num13 > num7)
									{
										break;
									}
									if (GridEX2.RootTable.ChildTables[num9].Columns[num12].Visible)
									{
										obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, Strings.Replace(GridEX2.RootTable.ChildTables[num9].Columns[num12].Caption, ",", "")), ", ");
									}
									num12++;
								}
								stringBuilder2.AppendLine(Conversions.ToString(obj));
								num9++;
							}
							int num14 = GridEX2.RowCount - 1;
							int num15 = 0;
							while (true)
							{
								int num16 = num15;
								int num7 = num14;
								if (num16 > num7)
								{
									break;
								}
								obj = "";
								int num17 = GridEX2.RootTable.Columns.Count - 1;
								int num18 = 0;
								while (true)
								{
									int num19 = num18;
									num7 = num17;
									if (num19 > num7)
									{
										break;
									}
									if (GridEX2.RootTable.Columns[num18].Visible)
									{
										obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, Strings.Replace(GridEX2.GetRow(num15).Cells[num18].Text, ",", "")), ", ");
									}
									num18++;
								}
								stringBuilder2.AppendLine(Conversions.ToString(obj));
								num15++;
							}
							stringBuilder2 = null;
							streamWriter.Write(stringBuilder.ToString());
							streamWriter.AutoFlush = true;
							streamWriter.Close();
							stringBuilder = null;
						}
					}
					string commandText6 = "Update tblOfflineSync set LastSyncTime= '" + dateTime3.ToString("yyyy-MM-dd HH:mm:ss") + "' where  OfflinePOSCode='weighingPrice';";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText6, null);
				}
				GridEX1.DataSource = null;
				GridEX1.DataSource = dataTable;
				GridEX1.RetrieveStructure();
				applyGridSettingsForStatus();
				if (dataTable.Rows.Count <= 0)
				{
					GridEX1.Visible = false;
				}
				ModUtlGlobalFunctions.ShowInformationMessage("Process has been completed successfully");
			}
			catch (Exception ex19)
			{
				ProjectData.SetProjectError(ex19);
				Exception ex20 = ex19;
				frmProgressBar_Dynamic2?.Close();
				ModUtlGlobalFunctions.ShowErrorMessage(ex20.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public DataTable GenerateWeighningReport(DateTime lasSyncTime, DateTime MaxDateTime, [Optional][DateTimeConstant(0L)] DateTime MaxDateTimeshop)
	{
		try
		{
			int num = 0;
			num = checked((int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology").ToString())));
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder.AppendLine(" select case when tbldeflineitems.isassortmentenabled=1 then tbldefproducts.product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tbldefproducts.product_code end AS product_code, item_name,product_price,tblDefProductValueAdditionBy.field_name as weight, exp.Expiry_Date as [Expiry Date]");
			stringBuilder.AppendLine("  from tblDefProductPrice inner join(select Product_Item_ID, max(start_Date) SD from tblDefProductPrice");
			stringBuilder.AppendLine(" where  ( CONVERT(DATETIME, CONVERT(VARCHAR(19),syncdate, 120))  BETWEEN '" + lasSyncTime.ToString("yyyy-MM-dd HH:mm:ss") + "'  AND  '" + MaxDateTime.ToString("yyyy-MM-dd HH:mm:ss") + "') group by Product_Item_ID) Pr on Pr.Product_Item_ID = tblDefProductPrice.Product_Item_ID and PR.SD = tblDefProductPrice.start_date");
			stringBuilder.AppendLine(" inner join tblproductitem p on p.Product_Item_ID = tblDefProductPrice.Product_Item_ID inner join tbldefproducts on p.product_id = tbldefproducts.product_id  INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
			stringBuilder.AppendLine(" tblDefCombinitions ON p.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON p.Size_ID = tblDefSizes.size_id");
			stringBuilder.AppendLine("  inner join tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_addition_by_ID");
			stringBuilder.AppendLine("Left outer join (select product_item_id, max(expiry_date) as Expiry_Date from tblproductioninventory where expiry_date is not null group by product_item_id) Exp ");
			stringBuilder.AppendLine(" on p.Product_Item_ID = exp.product_item_id ");
			stringBuilder.AppendLine(" where ( CONVERT(DATETIME, CONVERT(VARCHAR(19),syncdate, 120))  BETWEEN '" + lasSyncTime.ToString("yyyy-MM-dd HH:mm:ss") + "'  AND  '" + MaxDateTime.ToString("yyyy-MM-dd HH:mm:ss") + "')  and tblDefProductValueAdditionBy.field_name <> '' ");
			DataTable records = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
			if ((num == 2) | (num == 3))
			{
				stringBuilder2.AppendLine("SELECT CASE WHEN tbldeflineitems.isassortmentenabled = 1 THEN products.product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE products.product_code END AS product_code,products.item_name,tbldefproductpriceshopbased.price AS [product_price], tblDefProductValueAdditionBy.field_name as [weight],Exp.expiry_date as [Expiry Date]FROM tbldefproductpriceshopbased ");
				stringBuilder2.AppendLine("inner join tblproductitem proditem on proditem.product_item_id=tbldefproductpriceshopbased.item_id inner join tblDefProducts products on products.Product_Id=proditem.Product_Id ");
				stringBuilder2.AppendLine(" LEFT OUTER JOIN (SELECT product_item_id,MAX(expiry_date) AS Expiry_Date FROM tblproductioninventory WHERE expiry_date IS NOT NULL GROUP BY product_item_id) Exp on proditem.Product_Item_Id=Exp.Product_Item_Id ");
				stringBuilder2.AppendLine(" INNER JOIN\t tblDefProductValueAdditionBy ON products.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_addition_by_ID   INNER JOIN tblDefLineItems ON products.line_item_id = tblDefLineItems.line_item_id INNER JOIN tblDefCombinitions ON proditem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON proditem.Size_ID = tblDefSizes.size_id WHERE  tbldefproductpriceshopbased.shop_id= " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and  last_updated  BETWEEN '" + lasSyncTime.ToString("yyyy-MM-dd HH:mm:ss") + "'  AND  '" + MaxDateTimeshop.ToString("yyyy-MM-dd HH:mm:ss") + "'  and tblDefProductValueAdditionBy.field_name <> ''   ");
				DataTable records2 = new ShopSalesReportDAL().GetRecords(stringBuilder2.ToString());
				UniqueConstraint constraint = new UniqueConstraint("prod", records.Columns["product_code"], isPrimaryKey: true);
				records.Constraints.Add(constraint);
				records.Merge(records2);
			}
			return records;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	public object applyGridSettingsForStatus()
	{
		GridEX1.RootTable.Columns[2].FormatString = "";
		GridEX1.RootTable.Columns[2].Width = 532;
		GridEX1.FilterMode = FilterMode.None;
		GridEX1.RecordNavigator = false;
		GridEX1.TotalRow = InheritableBoolean.False;
		GridEX1.RowHeaders = InheritableBoolean.False;
		GridEX1.HideSelection = HideSelection.HideSelection;
		object result = default(object);
		return result;
	}

	public object applyGridSettingsForCSV()
	{
		try
		{
			GridEX2.RootTable.Columns[2].Caption = "Retail Price";
			GridEX2.RootTable.Columns[0].Caption = "Item Code";
			GridEX2.RootTable.Columns[1].Caption = "Item Description";
			GridEX2.RootTable.Columns[3].Caption = "weight/pcs";
			GridEX2.RootTable.Columns[1].Width = 300;
			GridEX2.RootTable.Columns[0].Width = 150;
			GridEX2.RootTable.Columns[2].Width = 150;
			GridEX2.RootTable.Columns[3].FormatString = "";
			GridEX2.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridEX2.RootTable.Columns[4].FormatString = "dd-MMM-yyy";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		object result = default(object);
		return result;
	}

	private void GridEX1_FormattingRow(object sender, RowLoadEventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Row.Cells[1].Text, "Success", TextCompare: false) == 0)
		{
			GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle();
			gridEXFormatStyle.ForeColor = Color.Green;
			e.Row.Cells[1].FormatStyle = gridEXFormatStyle;
			e.Row.Cells[0].FormatStyle = gridEXFormatStyle;
			e.Row.Cells[2].FormatStyle = gridEXFormatStyle;
		}
		else
		{
			GridEXFormatStyle gridEXFormatStyle2 = new GridEXFormatStyle();
			gridEXFormatStyle2.ForeColor = Color.Red;
			e.Row.Cells[1].FormatStyle = gridEXFormatStyle2;
			e.Row.Cells[0].FormatStyle = gridEXFormatStyle2;
			e.Row.Cells[2].FormatStyle = gridEXFormatStyle2;
		}
	}
}
