using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.PointOfService;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmShopDeviceConfig : Form, IGeneral
{
	private enum EnumTabPages
	{
		pgDeviceConfig,
		pgEmailConfig
	}

	private enum DeviceType
	{
		CashDrawer,
		LineDisplay,
		PosPrinter
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabShopDeviceConfig")]
	private TabControl _TabShopDeviceConfig;

	[AccessedThroughProperty("TabPgShopDeviceConfig")]
	private TabPage _TabPgShopDeviceConfig;

	[AccessedThroughProperty("grpBoxScanner")]
	private GroupBox _grpBoxScanner;

	[AccessedThroughProperty("cboScannerPorts")]
	private ComboBox _cboScannerPorts;

	[AccessedThroughProperty("lblEnableScannerCOMPort")]
	private Label _lblEnableScannerCOMPort;

	[AccessedThroughProperty("lblScannerCOMPort")]
	private Label _lblScannerCOMPort;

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

	[AccessedThroughProperty("chkEnableScannerCOMPort")]
	private CheckBox _chkEnableScannerCOMPort;

	[AccessedThroughProperty("grpBoxCashDrawer")]
	private GroupBox _grpBoxCashDrawer;

	[AccessedThroughProperty("chkEnableCashDrawer")]
	private CheckBox _chkEnableCashDrawer;

	[AccessedThroughProperty("cboCashDrawerPorts")]
	private ComboBox _cboCashDrawerPorts;

	[AccessedThroughProperty("lblEnableCashDrawer")]
	private Label _lblEnableCashDrawer;

	[AccessedThroughProperty("lblCashDrawerPort")]
	private Label _lblCashDrawerPort;

	[AccessedThroughProperty("grpBoxPoleDisplay")]
	private GroupBox _grpBoxPoleDisplay;

	[AccessedThroughProperty("chkEnablePoleDisplay")]
	private CheckBox _chkEnablePoleDisplay;

	[AccessedThroughProperty("cboPoleDisplayPorts")]
	private ComboBox _cboPoleDisplayPorts;

	[AccessedThroughProperty("lblEnablePoleDisplay")]
	private Label _lblEnablePoleDisplay;

	[AccessedThroughProperty("lblPoleDisplayPort")]
	private Label _lblPoleDisplayPort;

	[AccessedThroughProperty("srlPrtScanner")]
	private SerialPort _srlPrtScanner;

	[AccessedThroughProperty("chkDisplayOPOSSupported")]
	private CheckBox _chkDisplayOPOSSupported;

	[AccessedThroughProperty("lblDisplayOPOSSupported")]
	private Label _lblDisplayOPOSSupported;

	[AccessedThroughProperty("chkScannerOPOSSupported")]
	private CheckBox _chkScannerOPOSSupported;

	[AccessedThroughProperty("lblScannerOPOSSupported")]
	private Label _lblScannerOPOSSupported;

	[AccessedThroughProperty("chkDrawerOPOSSupported")]
	private CheckBox _chkDrawerOPOSSupported;

	[AccessedThroughProperty("lblDrawerOPOSSupported")]
	private Label _lblDrawerOPOSSupported;

	[AccessedThroughProperty("cboPOS")]
	private ComboBox _cboPOS;

	[AccessedThroughProperty("lblPOS")]
	private Label _lblPOS;

	[AccessedThroughProperty("cboParity")]
	private ComboBox _cboParity;

	[AccessedThroughProperty("lblParity")]
	private Label _lblParity;

	[AccessedThroughProperty("TabPgShopEmailConfig")]
	private TabPage _TabPgShopEmailConfig;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	[AccessedThroughProperty("lblUserName")]
	private Label _lblUserName;

	[AccessedThroughProperty("txtUserName")]
	private TextBox _txtUserName;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("txtEmail")]
	private TextBox _txtEmail;

	[AccessedThroughProperty("chkSSL")]
	private CheckBox _chkSSL;

	[AccessedThroughProperty("lblServer")]
	private Label _lblServer;

	[AccessedThroughProperty("txtMailServer")]
	private TextBox _txtMailServer;

	[AccessedThroughProperty("btnTestDraw")]
	private Button _btnTestDraw;

	[AccessedThroughProperty("txtDisplayDeviceName")]
	private ComboBox _txtDisplayDeviceName;

	[AccessedThroughProperty("txtDrawerName")]
	private ComboBox _txtDrawerName;

	[AccessedThroughProperty("txtScannerName")]
	private ComboBox _txtScannerName;

	[AccessedThroughProperty("cmbDeviceType")]
	private ComboBox _cmbDeviceType;

	[AccessedThroughProperty("lblDeviceType")]
	private Label _lblDeviceType;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnTestCC")]
	private Button _btnTestCC;

	[AccessedThroughProperty("chkEnblCreditCardMachine")]
	private CheckBox _chkEnblCreditCardMachine;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("cmbCreditCard")]
	private ComboBox _cmbCreditCard;

	[AccessedThroughProperty("ComboBox2")]
	private ComboBox _ComboBox2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ddlCreditCard")]
	private ComboBox _ddlCreditCard;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtAmount")]
	private TextBox _txtAmount;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("chkExtrInteg")]
	private CheckBox _chkExtrInteg;

	[AccessedThroughProperty("txtPass")]
	private TextBox _txtPass;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtDbName")]
	private TextBox _txtDbName;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtServerName")]
	private TextBox _txtServerName;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtDbUserName")]
	private TextBox _txtDbUserName;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("cboCCMachineName")]
	private ComboBox _cboCCMachineName;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("ddlCardName")]
	private ComboBox _ddlCardName;

	[AccessedThroughProperty("btnSavePath")]
	private Button _btnSavePath;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("WeighingScalePath")]
	private TextBox _WeighingScalePath;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("chkIsUSBDrawer")]
	private CheckBox _chkIsUSBDrawer;

	private NameValueCollection mobjControlList;

	private RegisterNewClient mobjModel;

	private ShopEmail mobjShopEmail;

	private string path;

	internal virtual TabControl TabShopDeviceConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShopDeviceConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabShopDeviceConfig_Selecting;
			if (_TabShopDeviceConfig != null)
			{
				_TabShopDeviceConfig.Selecting -= value2;
			}
			_TabShopDeviceConfig = value;
			if (_TabShopDeviceConfig != null)
			{
				_TabShopDeviceConfig.Selecting += value2;
			}
		}
	}

	internal virtual TabPage TabPgShopDeviceConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShopDeviceConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShopDeviceConfig = value;
		}
	}

	internal virtual GroupBox grpBoxScanner
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxScanner;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxScanner = value;
		}
	}

	internal virtual ComboBox cboScannerPorts
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboScannerPorts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboScannerPorts = value;
		}
	}

	internal virtual Label lblEnableScannerCOMPort
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEnableScannerCOMPort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEnableScannerCOMPort = value;
		}
	}

	internal virtual Label lblScannerCOMPort
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblScannerCOMPort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblScannerCOMPort = value;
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

	internal virtual CheckBox chkEnableScannerCOMPort
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnableScannerCOMPort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkEnableScannerCOMPort_CheckedChanged;
			if (_chkEnableScannerCOMPort != null)
			{
				_chkEnableScannerCOMPort.CheckedChanged -= value2;
			}
			_chkEnableScannerCOMPort = value;
			if (_chkEnableScannerCOMPort != null)
			{
				_chkEnableScannerCOMPort.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpBoxCashDrawer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxCashDrawer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxCashDrawer = value;
		}
	}

	internal virtual CheckBox chkEnableCashDrawer
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnableCashDrawer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkEnableScannerCOMPort_CheckedChanged;
			if (_chkEnableCashDrawer != null)
			{
				_chkEnableCashDrawer.CheckedChanged -= value2;
			}
			_chkEnableCashDrawer = value;
			if (_chkEnableCashDrawer != null)
			{
				_chkEnableCashDrawer.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cboCashDrawerPorts
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCashDrawerPorts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboCashDrawerPorts = value;
		}
	}

	internal virtual Label lblEnableCashDrawer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEnableCashDrawer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEnableCashDrawer = value;
		}
	}

	internal virtual Label lblCashDrawerPort
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashDrawerPort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCashDrawerPort = value;
		}
	}

	internal virtual GroupBox grpBoxPoleDisplay
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxPoleDisplay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxPoleDisplay = value;
		}
	}

	internal virtual CheckBox chkEnablePoleDisplay
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnablePoleDisplay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkEnableScannerCOMPort_CheckedChanged;
			if (_chkEnablePoleDisplay != null)
			{
				_chkEnablePoleDisplay.CheckedChanged -= value2;
			}
			_chkEnablePoleDisplay = value;
			if (_chkEnablePoleDisplay != null)
			{
				_chkEnablePoleDisplay.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cboPoleDisplayPorts
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboPoleDisplayPorts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboPoleDisplayPorts = value;
		}
	}

	internal virtual Label lblEnablePoleDisplay
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEnablePoleDisplay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEnablePoleDisplay = value;
		}
	}

	internal virtual Label lblPoleDisplayPort
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPoleDisplayPort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPoleDisplayPort = value;
		}
	}

	internal virtual SerialPort srlPrtScanner
	{
		[DebuggerNonUserCode]
		get
		{
			return _srlPrtScanner;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_srlPrtScanner = value;
		}
	}

	internal virtual CheckBox chkDisplayOPOSSupported
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDisplayOPOSSupported;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDisplayOPOSSupported_CheckedChanged;
			if (_chkDisplayOPOSSupported != null)
			{
				_chkDisplayOPOSSupported.CheckedChanged -= value2;
			}
			_chkDisplayOPOSSupported = value;
			if (_chkDisplayOPOSSupported != null)
			{
				_chkDisplayOPOSSupported.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblDisplayOPOSSupported
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDisplayOPOSSupported;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDisplayOPOSSupported = value;
		}
	}

	internal virtual CheckBox chkScannerOPOSSupported
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkScannerOPOSSupported;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDisplayOPOSSupported_CheckedChanged;
			if (_chkScannerOPOSSupported != null)
			{
				_chkScannerOPOSSupported.CheckedChanged -= value2;
			}
			_chkScannerOPOSSupported = value;
			if (_chkScannerOPOSSupported != null)
			{
				_chkScannerOPOSSupported.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblScannerOPOSSupported
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblScannerOPOSSupported;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblScannerOPOSSupported = value;
		}
	}

	internal virtual CheckBox chkDrawerOPOSSupported
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDrawerOPOSSupported;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDisplayOPOSSupported_CheckedChanged;
			if (_chkDrawerOPOSSupported != null)
			{
				_chkDrawerOPOSSupported.CheckedChanged -= value2;
			}
			_chkDrawerOPOSSupported = value;
			if (_chkDrawerOPOSSupported != null)
			{
				_chkDrawerOPOSSupported.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblDrawerOPOSSupported
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDrawerOPOSSupported;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDrawerOPOSSupported = value;
		}
	}

	internal virtual ComboBox cboPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboPOS_SelectedIndexChanged;
			if (_cboPOS != null)
			{
				_cboPOS.SelectedIndexChanged -= value2;
			}
			_cboPOS = value;
			if (_cboPOS != null)
			{
				_cboPOS.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPOS = value;
		}
	}

	internal virtual ComboBox cboParity
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboParity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboParity = value;
		}
	}

	internal virtual Label lblParity
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblParity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblParity = value;
		}
	}

	internal virtual TabPage TabPgShopEmailConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShopEmailConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShopEmailConfig = value;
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

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual TextBox txtEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEmail = value;
		}
	}

	internal virtual CheckBox chkSSL
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSSL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSSL = value;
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

	internal virtual TextBox txtMailServer
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMailServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMailServer = value;
		}
	}

	internal virtual Button btnTestDraw
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTestDraw;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTestDraw_Click;
			if (_btnTestDraw != null)
			{
				_btnTestDraw.Click -= value2;
			}
			_btnTestDraw = value;
			if (_btnTestDraw != null)
			{
				_btnTestDraw.Click += value2;
			}
		}
	}

	internal virtual ComboBox txtDisplayDeviceName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDisplayDeviceName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDisplayDeviceName = value;
		}
	}

	internal virtual ComboBox txtDrawerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDrawerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDrawerName = value;
		}
	}

	internal virtual ComboBox txtScannerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtScannerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtScannerName = value;
		}
	}

	internal virtual ComboBox cmbDeviceType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDeviceType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDeviceType = value;
		}
	}

	internal virtual Label lblDeviceType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDeviceType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDeviceType = value;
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

	internal virtual Button btnTestCC
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTestCC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTestCC_Click;
			if (_btnTestCC != null)
			{
				_btnTestCC.Click -= value2;
			}
			_btnTestCC = value;
			if (_btnTestCC != null)
			{
				_btnTestCC.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkEnblCreditCardMachine
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnblCreditCardMachine;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkEnblCreditCardMachine_CheckedChanged;
			if (_chkEnblCreditCardMachine != null)
			{
				_chkEnblCreditCardMachine.CheckedChanged -= value2;
			}
			_chkEnblCreditCardMachine = value;
			if (_chkEnblCreditCardMachine != null)
			{
				_chkEnblCreditCardMachine.CheckedChanged += value2;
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

	internal virtual ComboBox cmbCreditCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCreditCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCreditCard = value;
		}
	}

	internal virtual ComboBox ComboBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox2 = value;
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

	internal virtual ComboBox ddlCreditCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlCreditCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlCreditCard = value;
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

	internal virtual TextBox txtAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAmount = value;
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

	internal virtual CheckBox chkExtrInteg
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkExtrInteg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkExtrInteg_CheckedChanged;
			if (_chkExtrInteg != null)
			{
				_chkExtrInteg.CheckedChanged -= value2;
			}
			_chkExtrInteg = value;
			if (_chkExtrInteg != null)
			{
				_chkExtrInteg.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtPass
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPass = value;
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

	internal virtual TextBox txtDbUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDbUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDbUserName = value;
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

	internal virtual ComboBox cboCCMachineName
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCCMachineName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboCCMachineName = value;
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

	internal virtual ComboBox ddlCardName
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlCardName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlCardName = value;
		}
	}

	internal virtual Button btnSavePath
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSavePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSavePath_Click;
			if (_btnSavePath != null)
			{
				_btnSavePath.Click -= value2;
			}
			_btnSavePath = value;
			if (_btnSavePath != null)
			{
				_btnSavePath.Click += value2;
			}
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

	internal virtual TextBox WeighingScalePath
	{
		[DebuggerNonUserCode]
		get
		{
			return _WeighingScalePath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_WeighingScalePath = value;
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

	internal virtual CheckBox chkIsUSBDrawer
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsUSBDrawer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIsUSBDrawer = value;
		}
	}

	[DebuggerNonUserCode]
	public frmShopDeviceConfig()
	{
		base.FormClosing += frmShopDeviceConfig_FormClosing;
		base.KeyDown += frmShopDeviceConfig_KeyDown;
		base.Load += frmShopDeviceConfig_Load;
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
		this.TabShopDeviceConfig = new System.Windows.Forms.TabControl();
		this.TabPgShopDeviceConfig = new System.Windows.Forms.TabPage();
		this.WeighingScalePath = new System.Windows.Forms.TextBox();
		this.btnSavePath = new System.Windows.Forms.Button();
		this.Label11 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.ddlCardName = new System.Windows.Forms.ComboBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.cboCCMachineName = new System.Windows.Forms.ComboBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.btnTestCC = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtAmount = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.ddlCreditCard = new System.Windows.Forms.ComboBox();
		this.chkEnblCreditCardMachine = new System.Windows.Forms.CheckBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbCreditCard = new System.Windows.Forms.ComboBox();
		this.ComboBox2 = new System.Windows.Forms.ComboBox();
		this.cboPOS = new System.Windows.Forms.ComboBox();
		this.lblPOS = new System.Windows.Forms.Label();
		this.grpBoxCashDrawer = new System.Windows.Forms.GroupBox();
		this.chkIsUSBDrawer = new System.Windows.Forms.CheckBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.btnTestDraw = new System.Windows.Forms.Button();
		this.chkDrawerOPOSSupported = new System.Windows.Forms.CheckBox();
		this.chkEnableCashDrawer = new System.Windows.Forms.CheckBox();
		this.lblDrawerOPOSSupported = new System.Windows.Forms.Label();
		this.lblEnableCashDrawer = new System.Windows.Forms.Label();
		this.lblCashDrawerPort = new System.Windows.Forms.Label();
		this.cboCashDrawerPorts = new System.Windows.Forms.ComboBox();
		this.txtDrawerName = new System.Windows.Forms.ComboBox();
		this.grpBoxPoleDisplay = new System.Windows.Forms.GroupBox();
		this.cmbDeviceType = new System.Windows.Forms.ComboBox();
		this.lblDeviceType = new System.Windows.Forms.Label();
		this.txtDisplayDeviceName = new System.Windows.Forms.ComboBox();
		this.cboParity = new System.Windows.Forms.ComboBox();
		this.lblParity = new System.Windows.Forms.Label();
		this.chkDisplayOPOSSupported = new System.Windows.Forms.CheckBox();
		this.chkEnablePoleDisplay = new System.Windows.Forms.CheckBox();
		this.lblDisplayOPOSSupported = new System.Windows.Forms.Label();
		this.lblEnablePoleDisplay = new System.Windows.Forms.Label();
		this.lblPoleDisplayPort = new System.Windows.Forms.Label();
		this.cboPoleDisplayPorts = new System.Windows.Forms.ComboBox();
		this.grpBoxScanner = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtDbUserName = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtPass = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtDbName = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtServerName = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.chkExtrInteg = new System.Windows.Forms.CheckBox();
		this.chkScannerOPOSSupported = new System.Windows.Forms.CheckBox();
		this.lblScannerOPOSSupported = new System.Windows.Forms.Label();
		this.chkEnableScannerCOMPort = new System.Windows.Forms.CheckBox();
		this.lblEnableScannerCOMPort = new System.Windows.Forms.Label();
		this.lblScannerCOMPort = new System.Windows.Forms.Label();
		this.cboScannerPorts = new System.Windows.Forms.ComboBox();
		this.txtScannerName = new System.Windows.Forms.ComboBox();
		this.TabPgShopEmailConfig = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.lblPassword = new System.Windows.Forms.Label();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.lblUserName = new System.Windows.Forms.Label();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtEmail = new System.Windows.Forms.TextBox();
		this.chkSSL = new System.Windows.Forms.CheckBox();
		this.lblServer = new System.Windows.Forms.Label();
		this.txtMailServer = new System.Windows.Forms.TextBox();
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
		this.srlPrtScanner = new System.IO.Ports.SerialPort(this.components);
		this.TabShopDeviceConfig.SuspendLayout();
		this.TabPgShopDeviceConfig.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpBoxCashDrawer.SuspendLayout();
		this.grpBoxPoleDisplay.SuspendLayout();
		this.grpBoxScanner.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPgShopEmailConfig.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabShopDeviceConfig.Controls.Add(this.TabPgShopDeviceConfig);
		this.TabShopDeviceConfig.Controls.Add(this.TabPgShopEmailConfig);
		System.Windows.Forms.TabControl tabShopDeviceConfig = this.TabShopDeviceConfig;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabShopDeviceConfig.Location = location;
		System.Windows.Forms.TabControl tabShopDeviceConfig2 = this.TabShopDeviceConfig;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabShopDeviceConfig2.Margin = margin;
		this.TabShopDeviceConfig.Name = "TabShopDeviceConfig";
		System.Windows.Forms.TabControl tabShopDeviceConfig3 = this.TabShopDeviceConfig;
		location = new System.Drawing.Point(0, 0);
		tabShopDeviceConfig3.Padding = location;
		this.TabShopDeviceConfig.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopDeviceConfig4 = this.TabShopDeviceConfig;
		System.Drawing.Size size = new System.Drawing.Size(1028, 553);
		tabShopDeviceConfig4.Size = size;
		this.TabShopDeviceConfig.TabIndex = 6;
		this.TabPgShopDeviceConfig.BackColor = System.Drawing.Color.Transparent;
		this.TabPgShopDeviceConfig.Controls.Add(this.WeighingScalePath);
		this.TabPgShopDeviceConfig.Controls.Add(this.btnSavePath);
		this.TabPgShopDeviceConfig.Controls.Add(this.Label11);
		this.TabPgShopDeviceConfig.Controls.Add(this.GroupBox1);
		this.TabPgShopDeviceConfig.Controls.Add(this.cboPOS);
		this.TabPgShopDeviceConfig.Controls.Add(this.lblPOS);
		this.TabPgShopDeviceConfig.Controls.Add(this.grpBoxCashDrawer);
		this.TabPgShopDeviceConfig.Controls.Add(this.grpBoxPoleDisplay);
		this.TabPgShopDeviceConfig.Controls.Add(this.grpBoxScanner);
		System.Windows.Forms.TabPage tabPgShopDeviceConfig = this.TabPgShopDeviceConfig;
		location = new System.Drawing.Point(4, 22);
		tabPgShopDeviceConfig.Location = location;
		System.Windows.Forms.TabPage tabPgShopDeviceConfig2 = this.TabPgShopDeviceConfig;
		margin = new System.Windows.Forms.Padding(0);
		tabPgShopDeviceConfig2.Margin = margin;
		this.TabPgShopDeviceConfig.Name = "TabPgShopDeviceConfig";
		System.Windows.Forms.TabPage tabPgShopDeviceConfig3 = this.TabPgShopDeviceConfig;
		size = new System.Drawing.Size(1020, 527);
		tabPgShopDeviceConfig3.Size = size;
		this.TabPgShopDeviceConfig.TabIndex = 0;
		this.TabPgShopDeviceConfig.Text = "Shop Device Configuration";
		this.TabPgShopDeviceConfig.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox weighingScalePath = this.WeighingScalePath;
		location = new System.Drawing.Point(573, 7);
		weighingScalePath.Location = location;
		this.WeighingScalePath.MaxLength = 100;
		this.WeighingScalePath.Name = "WeighingScalePath";
		System.Windows.Forms.TextBox weighingScalePath2 = this.WeighingScalePath;
		size = new System.Drawing.Size(244, 20);
		weighingScalePath2.Size = size;
		this.WeighingScalePath.TabIndex = 24;
		this.WeighingScalePath.Tag = "";
		System.Windows.Forms.Button button = this.btnSavePath;
		location = new System.Drawing.Point(823, 5);
		button.Location = location;
		this.btnSavePath.Name = "btnSavePath";
		System.Windows.Forms.Button button2 = this.btnSavePath;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnSavePath.TabIndex = 23;
		this.btnSavePath.Text = "Update";
		this.btnSavePath.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.Label11;
		location = new System.Drawing.Point(420, 9);
		label.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label2 = this.Label11;
		size = new System.Drawing.Size(159, 18);
		label2.Size = size;
		this.Label11.TabIndex = 21;
		this.Label11.Text = "Weighing scale Export file path";
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.ddlCreditCard);
		this.GroupBox1.Controls.Add(this.chkEnblCreditCardMachine);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.cmbCreditCard);
		this.GroupBox1.Controls.Add(this.ComboBox2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(5, 409);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(996, 110);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 14;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Credit Card Machine Configuration";
		this.GroupBox2.Controls.Add(this.ddlCardName);
		this.GroupBox2.Controls.Add(this.Label10);
		this.GroupBox2.Controls.Add(this.cboCCMachineName);
		this.GroupBox2.Controls.Add(this.Label9);
		this.GroupBox2.Controls.Add(this.btnTestCC);
		this.GroupBox2.Controls.Add(this.Label4);
		this.GroupBox2.Controls.Add(this.txtAmount);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(386, 36);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(501, 66);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 23;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Test Credit Card Machine Configuration";
		this.ddlCardName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlCardName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlCardName;
		location = new System.Drawing.Point(280, 13);
		comboBox.Location = location;
		this.ddlCardName.Name = "ddlCardName";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlCardName;
		size = new System.Drawing.Size(214, 21);
		comboBox2.Size = size;
		this.ddlCardName.TabIndex = 24;
		System.Windows.Forms.Label label3 = this.Label10;
		location = new System.Drawing.Point(244, 16);
		label3.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label4 = this.Label10;
		size = new System.Drawing.Size(30, 15);
		label4.Size = size;
		this.Label10.TabIndex = 25;
		this.Label10.Text = "Card";
		this.cboCCMachineName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCCMachineName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboCCMachineName;
		location = new System.Drawing.Point(110, 14);
		comboBox3.Location = location;
		this.cboCCMachineName.Name = "cboCCMachineName";
		System.Windows.Forms.ComboBox comboBox4 = this.cboCCMachineName;
		size = new System.Drawing.Size(128, 21);
		comboBox4.Size = size;
		this.cboCCMachineName.TabIndex = 21;
		System.Windows.Forms.Label label5 = this.Label9;
		location = new System.Drawing.Point(4, 17);
		label5.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label6 = this.Label9;
		size = new System.Drawing.Size(119, 15);
		label6.Size = size;
		this.Label9.TabIndex = 20;
		this.Label9.Text = "Credit Card Machine";
		System.Windows.Forms.Button button3 = this.btnTestCC;
		location = new System.Drawing.Point(420, 41);
		button3.Location = location;
		this.btnTestCC.Name = "btnTestCC";
		System.Windows.Forms.Button button4 = this.btnTestCC;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnTestCC.TabIndex = 19;
		this.btnTestCC.Text = "Test";
		this.btnTestCC.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(5, 46);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(43, 13);
		label8.Size = size;
		this.Label4.TabIndex = 1;
		this.Label4.Text = "Amount";
		this.txtAmount.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtAmount;
		location = new System.Drawing.Point(111, 41);
		textBox.Location = location;
		this.txtAmount.Name = "txtAmount";
		this.txtAmount.ReadOnly = true;
		this.txtAmount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox2 = this.txtAmount;
		size = new System.Drawing.Size(127, 20);
		textBox2.Size = size;
		this.txtAmount.TabIndex = 0;
		this.txtAmount.Text = "2";
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(8, 82);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.Label1.TabIndex = 21;
		this.Label1.Text = "Integrated machine";
		this.ddlCreditCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlCreditCard.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.ddlCreditCard;
		location = new System.Drawing.Point(159, 79);
		comboBox5.Location = location;
		this.ddlCreditCard.Name = "ddlCreditCard";
		System.Windows.Forms.ComboBox comboBox6 = this.ddlCreditCard;
		size = new System.Drawing.Size(212, 21);
		comboBox6.Size = size;
		this.ddlCreditCard.TabIndex = 22;
		this.chkEnblCreditCardMachine.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkEnblCreditCardMachine;
		location = new System.Drawing.Point(161, 21);
		checkBox.Location = location;
		this.chkEnblCreditCardMachine.Name = "chkEnblCreditCardMachine";
		System.Windows.Forms.CheckBox checkBox2 = this.chkEnblCreditCardMachine;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkEnblCreditCardMachine.TabIndex = 10;
		this.chkEnblCreditCardMachine.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(8, 21);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(147, 15);
		label12.Size = size;
		this.Label2.TabIndex = 9;
		this.Label2.Text = "Enable Credit Card Machine";
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(8, 50);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.Label3.TabIndex = 0;
		this.Label3.Text = "Credit Card port";
		this.cmbCreditCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCreditCard.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cmbCreditCard;
		location = new System.Drawing.Point(161, 47);
		comboBox7.Location = location;
		this.cmbCreditCard.Name = "cmbCreditCard";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbCreditCard;
		size = new System.Drawing.Size(212, 21);
		comboBox8.Size = size;
		this.cmbCreditCard.TabIndex = 1;
		this.ComboBox2.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.ComboBox2;
		location = new System.Drawing.Point(161, 47);
		comboBox9.Location = location;
		this.ComboBox2.Name = "ComboBox2";
		System.Windows.Forms.ComboBox comboBox10 = this.ComboBox2;
		size = new System.Drawing.Size(212, 21);
		comboBox10.Size = size;
		this.ComboBox2.TabIndex = 20;
		this.cboPOS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboPOS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox11 = this.cboPOS;
		location = new System.Drawing.Point(164, 9);
		comboBox11.Location = location;
		this.cboPOS.Name = "cboPOS";
		System.Windows.Forms.ComboBox comboBox12 = this.cboPOS;
		size = new System.Drawing.Size(212, 21);
		comboBox12.Size = size;
		this.cboPOS.TabIndex = 13;
		this.lblPOS.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblPOS;
		location = new System.Drawing.Point(8, 13);
		label15.Location = location;
		this.lblPOS.Name = "lblPOS";
		System.Windows.Forms.Label label16 = this.lblPOS;
		size = new System.Drawing.Size(29, 13);
		label16.Size = size;
		this.lblPOS.TabIndex = 13;
		this.lblPOS.Text = "POS";
		this.grpBoxCashDrawer.Controls.Add(this.chkIsUSBDrawer);
		this.grpBoxCashDrawer.Controls.Add(this.Label12);
		this.grpBoxCashDrawer.Controls.Add(this.btnTestDraw);
		this.grpBoxCashDrawer.Controls.Add(this.chkDrawerOPOSSupported);
		this.grpBoxCashDrawer.Controls.Add(this.chkEnableCashDrawer);
		this.grpBoxCashDrawer.Controls.Add(this.lblDrawerOPOSSupported);
		this.grpBoxCashDrawer.Controls.Add(this.lblEnableCashDrawer);
		this.grpBoxCashDrawer.Controls.Add(this.lblCashDrawerPort);
		this.grpBoxCashDrawer.Controls.Add(this.cboCashDrawerPorts);
		this.grpBoxCashDrawer.Controls.Add(this.txtDrawerName);
		this.grpBoxCashDrawer.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.grpBoxCashDrawer;
		location = new System.Drawing.Point(3, 267);
		groupBox5.Location = location;
		this.grpBoxCashDrawer.Name = "grpBoxCashDrawer";
		System.Windows.Forms.GroupBox groupBox6 = this.grpBoxCashDrawer;
		size = new System.Drawing.Size(996, 136);
		groupBox6.Size = size;
		this.grpBoxCashDrawer.TabIndex = 12;
		this.grpBoxCashDrawer.TabStop = false;
		this.grpBoxCashDrawer.Text = "Cash Drawer Configuration";
		this.chkIsUSBDrawer.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkIsUSBDrawer;
		location = new System.Drawing.Point(161, 113);
		checkBox3.Location = location;
		this.chkIsUSBDrawer.Name = "chkIsUSBDrawer";
		System.Windows.Forms.CheckBox checkBox4 = this.chkIsUSBDrawer;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chkIsUSBDrawer.TabIndex = 22;
		this.chkIsUSBDrawer.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label17 = this.Label12;
		location = new System.Drawing.Point(10, 112);
		label17.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label18 = this.Label12;
		size = new System.Drawing.Size(147, 15);
		label18.Size = size;
		this.Label12.TabIndex = 21;
		this.Label12.Text = "Is USB Drawer";
		System.Windows.Forms.Button button5 = this.btnTestDraw;
		location = new System.Drawing.Point(630, 10);
		button5.Location = location;
		this.btnTestDraw.Name = "btnTestDraw";
		System.Windows.Forms.Button button6 = this.btnTestDraw;
		size = new System.Drawing.Size(75, 23);
		button6.Size = size;
		this.btnTestDraw.TabIndex = 19;
		this.btnTestDraw.Text = "Test";
		this.btnTestDraw.UseVisualStyleBackColor = true;
		this.btnTestDraw.Visible = false;
		this.chkDrawerOPOSSupported.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkDrawerOPOSSupported;
		location = new System.Drawing.Point(161, 82);
		checkBox5.Location = location;
		this.chkDrawerOPOSSupported.Name = "chkDrawerOPOSSupported";
		System.Windows.Forms.CheckBox checkBox6 = this.chkDrawerOPOSSupported;
		size = new System.Drawing.Size(15, 14);
		checkBox6.Size = size;
		this.chkDrawerOPOSSupported.TabIndex = 16;
		this.chkDrawerOPOSSupported.UseVisualStyleBackColor = true;
		this.chkEnableCashDrawer.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkEnableCashDrawer;
		location = new System.Drawing.Point(161, 21);
		checkBox7.Location = location;
		this.chkEnableCashDrawer.Name = "chkEnableCashDrawer";
		System.Windows.Forms.CheckBox checkBox8 = this.chkEnableCashDrawer;
		size = new System.Drawing.Size(15, 14);
		checkBox8.Size = size;
		this.chkEnableCashDrawer.TabIndex = 10;
		this.chkEnableCashDrawer.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label19 = this.lblDrawerOPOSSupported;
		location = new System.Drawing.Point(8, 82);
		label19.Location = location;
		this.lblDrawerOPOSSupported.Name = "lblDrawerOPOSSupported";
		System.Windows.Forms.Label label20 = this.lblDrawerOPOSSupported;
		size = new System.Drawing.Size(147, 15);
		label20.Size = size;
		this.lblDrawerOPOSSupported.TabIndex = 15;
		this.lblDrawerOPOSSupported.Text = "OPOS Supported";
		System.Windows.Forms.Label label21 = this.lblEnableCashDrawer;
		location = new System.Drawing.Point(8, 21);
		label21.Location = location;
		this.lblEnableCashDrawer.Name = "lblEnableCashDrawer";
		System.Windows.Forms.Label label22 = this.lblEnableCashDrawer;
		size = new System.Drawing.Size(147, 15);
		label22.Size = size;
		this.lblEnableCashDrawer.TabIndex = 9;
		this.lblEnableCashDrawer.Text = "Enable Cash Drawer";
		System.Windows.Forms.Label label23 = this.lblCashDrawerPort;
		location = new System.Drawing.Point(8, 50);
		label23.Location = location;
		this.lblCashDrawerPort.Name = "lblCashDrawerPort";
		System.Windows.Forms.Label label24 = this.lblCashDrawerPort;
		size = new System.Drawing.Size(100, 15);
		label24.Size = size;
		this.lblCashDrawerPort.TabIndex = 0;
		this.lblCashDrawerPort.Text = "Cash Drawer Port";
		this.cboCashDrawerPorts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCashDrawerPorts.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox13 = this.cboCashDrawerPorts;
		location = new System.Drawing.Point(161, 47);
		comboBox13.Location = location;
		this.cboCashDrawerPorts.Name = "cboCashDrawerPorts";
		System.Windows.Forms.ComboBox comboBox14 = this.cboCashDrawerPorts;
		size = new System.Drawing.Size(212, 21);
		comboBox14.Size = size;
		this.cboCashDrawerPorts.TabIndex = 1;
		this.txtDrawerName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox15 = this.txtDrawerName;
		location = new System.Drawing.Point(161, 47);
		comboBox15.Location = location;
		this.txtDrawerName.Name = "txtDrawerName";
		System.Windows.Forms.ComboBox comboBox16 = this.txtDrawerName;
		size = new System.Drawing.Size(212, 21);
		comboBox16.Size = size;
		this.txtDrawerName.TabIndex = 20;
		this.grpBoxPoleDisplay.Controls.Add(this.cmbDeviceType);
		this.grpBoxPoleDisplay.Controls.Add(this.lblDeviceType);
		this.grpBoxPoleDisplay.Controls.Add(this.txtDisplayDeviceName);
		this.grpBoxPoleDisplay.Controls.Add(this.cboParity);
		this.grpBoxPoleDisplay.Controls.Add(this.lblParity);
		this.grpBoxPoleDisplay.Controls.Add(this.chkDisplayOPOSSupported);
		this.grpBoxPoleDisplay.Controls.Add(this.chkEnablePoleDisplay);
		this.grpBoxPoleDisplay.Controls.Add(this.lblDisplayOPOSSupported);
		this.grpBoxPoleDisplay.Controls.Add(this.lblEnablePoleDisplay);
		this.grpBoxPoleDisplay.Controls.Add(this.lblPoleDisplayPort);
		this.grpBoxPoleDisplay.Controls.Add(this.cboPoleDisplayPorts);
		this.grpBoxPoleDisplay.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.grpBoxPoleDisplay;
		location = new System.Drawing.Point(3, 152);
		groupBox7.Location = location;
		this.grpBoxPoleDisplay.Name = "grpBoxPoleDisplay";
		System.Windows.Forms.GroupBox groupBox8 = this.grpBoxPoleDisplay;
		size = new System.Drawing.Size(996, 111);
		groupBox8.Size = size;
		this.grpBoxPoleDisplay.TabIndex = 11;
		this.grpBoxPoleDisplay.TabStop = false;
		this.grpBoxPoleDisplay.Text = "Customer Display Unit Configuration";
		this.cmbDeviceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDeviceType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox17 = this.cmbDeviceType;
		location = new System.Drawing.Point(484, 74);
		comboBox17.Location = location;
		this.cmbDeviceType.Name = "cmbDeviceType";
		System.Windows.Forms.ComboBox comboBox18 = this.cmbDeviceType;
		size = new System.Drawing.Size(121, 21);
		comboBox18.Size = size;
		this.cmbDeviceType.TabIndex = 22;
		this.cmbDeviceType.Visible = false;
		this.lblDeviceType.AutoSize = true;
		System.Windows.Forms.Label label25 = this.lblDeviceType;
		location = new System.Drawing.Point(411, 77);
		label25.Location = location;
		this.lblDeviceType.Name = "lblDeviceType";
		System.Windows.Forms.Label label26 = this.lblDeviceType;
		size = new System.Drawing.Size(68, 13);
		label26.Size = size;
		this.lblDeviceType.TabIndex = 21;
		this.lblDeviceType.Text = "Device Type";
		this.lblDeviceType.Visible = false;
		this.txtDisplayDeviceName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox19 = this.txtDisplayDeviceName;
		location = new System.Drawing.Point(161, 47);
		comboBox19.Location = location;
		this.txtDisplayDeviceName.Name = "txtDisplayDeviceName";
		System.Windows.Forms.ComboBox comboBox20 = this.txtDisplayDeviceName;
		size = new System.Drawing.Size(212, 21);
		comboBox20.Size = size;
		this.txtDisplayDeviceName.TabIndex = 20;
		this.cboParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboParity.FormattingEnabled = true;
		this.cboParity.Items.AddRange(new object[5] { "None", "Odd", "Even", "Mark", "Space" });
		System.Windows.Forms.ComboBox comboBox21 = this.cboParity;
		location = new System.Drawing.Point(484, 47);
		comboBox21.Location = location;
		this.cboParity.Name = "cboParity";
		System.Windows.Forms.ComboBox comboBox22 = this.cboParity;
		size = new System.Drawing.Size(121, 21);
		comboBox22.Size = size;
		this.cboParity.TabIndex = 17;
		this.cboParity.Visible = false;
		this.lblParity.AutoSize = true;
		System.Windows.Forms.Label label27 = this.lblParity;
		location = new System.Drawing.Point(411, 50);
		label27.Location = location;
		this.lblParity.Name = "lblParity";
		System.Windows.Forms.Label label28 = this.lblParity;
		size = new System.Drawing.Size(33, 13);
		label28.Size = size;
		this.lblParity.TabIndex = 16;
		this.lblParity.Text = "Parity";
		this.lblParity.Visible = false;
		this.chkDisplayOPOSSupported.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkDisplayOPOSSupported;
		location = new System.Drawing.Point(161, 81);
		checkBox9.Location = location;
		this.chkDisplayOPOSSupported.Name = "chkDisplayOPOSSupported";
		System.Windows.Forms.CheckBox checkBox10 = this.chkDisplayOPOSSupported;
		size = new System.Drawing.Size(15, 14);
		checkBox10.Size = size;
		this.chkDisplayOPOSSupported.TabIndex = 14;
		this.chkDisplayOPOSSupported.UseVisualStyleBackColor = true;
		this.chkEnablePoleDisplay.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkEnablePoleDisplay;
		location = new System.Drawing.Point(161, 21);
		checkBox11.Location = location;
		this.chkEnablePoleDisplay.Name = "chkEnablePoleDisplay";
		System.Windows.Forms.CheckBox checkBox12 = this.chkEnablePoleDisplay;
		size = new System.Drawing.Size(15, 14);
		checkBox12.Size = size;
		this.chkEnablePoleDisplay.TabIndex = 10;
		this.chkEnablePoleDisplay.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label29 = this.lblDisplayOPOSSupported;
		location = new System.Drawing.Point(8, 81);
		label29.Location = location;
		this.lblDisplayOPOSSupported.Name = "lblDisplayOPOSSupported";
		System.Windows.Forms.Label label30 = this.lblDisplayOPOSSupported;
		size = new System.Drawing.Size(147, 15);
		label30.Size = size;
		this.lblDisplayOPOSSupported.TabIndex = 13;
		this.lblDisplayOPOSSupported.Text = "OPOS Supported";
		System.Windows.Forms.Label label31 = this.lblEnablePoleDisplay;
		location = new System.Drawing.Point(8, 21);
		label31.Location = location;
		this.lblEnablePoleDisplay.Name = "lblEnablePoleDisplay";
		System.Windows.Forms.Label label32 = this.lblEnablePoleDisplay;
		size = new System.Drawing.Size(147, 15);
		label32.Size = size;
		this.lblEnablePoleDisplay.TabIndex = 9;
		this.lblEnablePoleDisplay.Text = "Enable Customer Display Unit";
		System.Windows.Forms.Label label33 = this.lblPoleDisplayPort;
		location = new System.Drawing.Point(8, 50);
		label33.Location = location;
		this.lblPoleDisplayPort.Name = "lblPoleDisplayPort";
		System.Windows.Forms.Label label34 = this.lblPoleDisplayPort;
		size = new System.Drawing.Size(144, 15);
		label34.Size = size;
		this.lblPoleDisplayPort.TabIndex = 0;
		this.lblPoleDisplayPort.Text = "Customer Display Unit Port";
		this.cboPoleDisplayPorts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboPoleDisplayPorts.Enabled = false;
		this.cboPoleDisplayPorts.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox23 = this.cboPoleDisplayPorts;
		location = new System.Drawing.Point(161, 47);
		comboBox23.Location = location;
		this.cboPoleDisplayPorts.Name = "cboPoleDisplayPorts";
		System.Windows.Forms.ComboBox comboBox24 = this.cboPoleDisplayPorts;
		size = new System.Drawing.Size(212, 21);
		comboBox24.Size = size;
		this.cboPoleDisplayPorts.TabIndex = 1;
		this.grpBoxScanner.Controls.Add(this.GroupBox3);
		this.grpBoxScanner.Controls.Add(this.chkScannerOPOSSupported);
		this.grpBoxScanner.Controls.Add(this.lblScannerOPOSSupported);
		this.grpBoxScanner.Controls.Add(this.chkEnableScannerCOMPort);
		this.grpBoxScanner.Controls.Add(this.lblEnableScannerCOMPort);
		this.grpBoxScanner.Controls.Add(this.lblScannerCOMPort);
		this.grpBoxScanner.Controls.Add(this.cboScannerPorts);
		this.grpBoxScanner.Controls.Add(this.txtScannerName);
		this.grpBoxScanner.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.grpBoxScanner;
		location = new System.Drawing.Point(5, 36);
		groupBox9.Location = location;
		this.grpBoxScanner.Name = "grpBoxScanner";
		System.Windows.Forms.GroupBox groupBox10 = this.grpBoxScanner;
		size = new System.Drawing.Size(996, 111);
		groupBox10.Size = size;
		this.grpBoxScanner.TabIndex = 1;
		this.grpBoxScanner.TabStop = false;
		this.grpBoxScanner.Text = "Printer Configuration";
		this.GroupBox3.Controls.Add(this.txtDbUserName);
		this.GroupBox3.Controls.Add(this.Label8);
		this.GroupBox3.Controls.Add(this.txtPass);
		this.GroupBox3.Controls.Add(this.Label7);
		this.GroupBox3.Controls.Add(this.txtDbName);
		this.GroupBox3.Controls.Add(this.Label6);
		this.GroupBox3.Controls.Add(this.txtServerName);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.chkExtrInteg);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(412, 0);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(499, 100);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 21;
		this.GroupBox3.TabStop = false;
		this.txtDbUserName.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtDbUserName;
		location = new System.Drawing.Point(85, 50);
		textBox3.Location = location;
		this.txtDbUserName.Name = "txtDbUserName";
		System.Windows.Forms.TextBox textBox4 = this.txtDbUserName;
		size = new System.Drawing.Size(161, 20);
		textBox4.Size = size;
		this.txtDbUserName.TabIndex = 4;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label8;
		location = new System.Drawing.Point(6, 50);
		label35.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label36 = this.Label8;
		size = new System.Drawing.Size(63, 13);
		label36.Size = size;
		this.Label8.TabIndex = 7;
		this.Label8.Text = "User Name:";
		this.txtPass.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtPass;
		location = new System.Drawing.Point(330, 50);
		textBox5.Location = location;
		this.txtPass.Name = "txtPass";
		this.txtPass.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox6 = this.txtPass;
		size = new System.Drawing.Size(161, 20);
		textBox6.Size = size;
		this.txtPass.TabIndex = 6;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label7;
		location = new System.Drawing.Point(251, 50);
		label37.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label38 = this.Label7;
		size = new System.Drawing.Size(56, 13);
		label38.Size = size;
		this.Label7.TabIndex = 5;
		this.Label7.Text = "Password:";
		this.txtDbName.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtDbName;
		location = new System.Drawing.Point(330, 23);
		textBox7.Location = location;
		this.txtDbName.Name = "txtDbName";
		System.Windows.Forms.TextBox textBox8 = this.txtDbName;
		size = new System.Drawing.Size(161, 20);
		textBox8.Size = size;
		this.txtDbName.TabIndex = 3;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label6;
		location = new System.Drawing.Point(251, 23);
		label39.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label40 = this.Label6;
		size = new System.Drawing.Size(56, 13);
		label40.Size = size;
		this.Label6.TabIndex = 3;
		this.Label6.Text = "DB Name:";
		this.txtServerName.Enabled = false;
		System.Windows.Forms.TextBox textBox9 = this.txtServerName;
		location = new System.Drawing.Point(85, 21);
		textBox9.Location = location;
		this.txtServerName.Name = "txtServerName";
		System.Windows.Forms.TextBox textBox10 = this.txtServerName;
		size = new System.Drawing.Size(161, 20);
		textBox10.Size = size;
		this.txtServerName.TabIndex = 2;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label5;
		location = new System.Drawing.Point(6, 23);
		label41.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label42 = this.Label5;
		size = new System.Drawing.Size(72, 13);
		label42.Size = size;
		this.Label5.TabIndex = 1;
		this.Label5.Text = "Server Name:";
		this.chkExtrInteg.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkExtrInteg;
		location = new System.Drawing.Point(6, 0);
		checkBox13.Location = location;
		this.chkExtrInteg.Name = "chkExtrInteg";
		System.Windows.Forms.CheckBox checkBox14 = this.chkExtrInteg;
		size = new System.Drawing.Size(117, 17);
		checkBox14.Size = size;
		this.chkExtrInteg.TabIndex = 0;
		this.chkExtrInteg.Text = "External Integration";
		this.chkExtrInteg.UseVisualStyleBackColor = true;
		this.chkScannerOPOSSupported.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkScannerOPOSSupported;
		location = new System.Drawing.Point(161, 82);
		checkBox15.Location = location;
		this.chkScannerOPOSSupported.Name = "chkScannerOPOSSupported";
		System.Windows.Forms.CheckBox checkBox16 = this.chkScannerOPOSSupported;
		size = new System.Drawing.Size(15, 14);
		checkBox16.Size = size;
		this.chkScannerOPOSSupported.TabIndex = 12;
		this.chkScannerOPOSSupported.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label43 = this.lblScannerOPOSSupported;
		location = new System.Drawing.Point(8, 81);
		label43.Location = location;
		this.lblScannerOPOSSupported.Name = "lblScannerOPOSSupported";
		System.Windows.Forms.Label label44 = this.lblScannerOPOSSupported;
		size = new System.Drawing.Size(147, 15);
		label44.Size = size;
		this.lblScannerOPOSSupported.TabIndex = 11;
		this.lblScannerOPOSSupported.Text = "OPOS Supported";
		this.chkEnableScannerCOMPort.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkEnableScannerCOMPort;
		location = new System.Drawing.Point(161, 21);
		checkBox17.Location = location;
		this.chkEnableScannerCOMPort.Name = "chkEnableScannerCOMPort";
		System.Windows.Forms.CheckBox checkBox18 = this.chkEnableScannerCOMPort;
		size = new System.Drawing.Size(15, 14);
		checkBox18.Size = size;
		this.chkEnableScannerCOMPort.TabIndex = 10;
		this.chkEnableScannerCOMPort.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label45 = this.lblEnableScannerCOMPort;
		location = new System.Drawing.Point(8, 21);
		label45.Location = location;
		this.lblEnableScannerCOMPort.Name = "lblEnableScannerCOMPort";
		System.Windows.Forms.Label label46 = this.lblEnableScannerCOMPort;
		size = new System.Drawing.Size(147, 15);
		label46.Size = size;
		this.lblEnableScannerCOMPort.TabIndex = 9;
		this.lblEnableScannerCOMPort.Text = "Enable Printer COM Port";
		System.Windows.Forms.Label label47 = this.lblScannerCOMPort;
		location = new System.Drawing.Point(8, 50);
		label47.Location = location;
		this.lblScannerCOMPort.Name = "lblScannerCOMPort";
		System.Windows.Forms.Label label48 = this.lblScannerCOMPort;
		size = new System.Drawing.Size(100, 15);
		label48.Size = size;
		this.lblScannerCOMPort.TabIndex = 0;
		this.lblScannerCOMPort.Text = "Printer COM Port";
		this.cboScannerPorts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboScannerPorts.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox25 = this.cboScannerPorts;
		location = new System.Drawing.Point(161, 47);
		comboBox25.Location = location;
		this.cboScannerPorts.Name = "cboScannerPorts";
		System.Windows.Forms.ComboBox comboBox26 = this.cboScannerPorts;
		size = new System.Drawing.Size(212, 21);
		comboBox26.Size = size;
		this.cboScannerPorts.TabIndex = 1;
		this.txtScannerName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox27 = this.txtScannerName;
		location = new System.Drawing.Point(161, 47);
		comboBox27.Location = location;
		this.txtScannerName.Name = "txtScannerName";
		System.Windows.Forms.ComboBox comboBox28 = this.txtScannerName;
		size = new System.Drawing.Size(212, 21);
		comboBox28.Size = size;
		this.txtScannerName.TabIndex = 20;
		this.TabPgShopEmailConfig.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPgShopEmailConfig = this.TabPgShopEmailConfig;
		location = new System.Drawing.Point(4, 22);
		tabPgShopEmailConfig.Location = location;
		this.TabPgShopEmailConfig.Name = "TabPgShopEmailConfig";
		System.Windows.Forms.TabPage tabPgShopEmailConfig2 = this.TabPgShopEmailConfig;
		size = new System.Drawing.Size(1020, 527);
		tabPgShopEmailConfig2.Size = size;
		this.TabPgShopEmailConfig.TabIndex = 1;
		this.TabPgShopEmailConfig.Text = "Shop Email Configuration";
		this.TabPgShopEmailConfig.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.lblPassword);
		this.GroupBox5.Controls.Add(this.txtPassword);
		this.GroupBox5.Controls.Add(this.lblUserName);
		this.GroupBox5.Controls.Add(this.txtUserName);
		this.GroupBox5.Controls.Add(this.Label15);
		this.GroupBox5.Controls.Add(this.txtEmail);
		this.GroupBox5.Controls.Add(this.chkSSL);
		this.GroupBox5.Controls.Add(this.lblServer);
		this.GroupBox5.Controls.Add(this.txtMailServer);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox5;
		location = new System.Drawing.Point(302, 110);
		groupBox13.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox5;
		size = new System.Drawing.Size(417, 162);
		groupBox14.Size = size;
		this.GroupBox5.TabIndex = 16;
		this.GroupBox5.TabStop = false;
		System.Windows.Forms.Label label49 = this.lblPassword;
		location = new System.Drawing.Point(16, 104);
		label49.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label50 = this.lblPassword;
		size = new System.Drawing.Size(100, 15);
		label50.Size = size;
		this.lblPassword.TabIndex = 25;
		this.lblPassword.Text = "Password:";
		System.Windows.Forms.TextBox textBox11 = this.txtPassword;
		location = new System.Drawing.Point(176, 101);
		textBox11.Location = location;
		this.txtPassword.MaxLength = 100;
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.PasswordChar = '|';
		System.Windows.Forms.TextBox textBox12 = this.txtPassword;
		size = new System.Drawing.Size(212, 20);
		textBox12.Size = size;
		this.txtPassword.TabIndex = 13;
		this.txtPassword.Tag = "MailServerPassword";
		System.Windows.Forms.Label label51 = this.lblUserName;
		location = new System.Drawing.Point(16, 78);
		label51.Location = location;
		this.lblUserName.Name = "lblUserName";
		System.Windows.Forms.Label label52 = this.lblUserName;
		size = new System.Drawing.Size(154, 15);
		label52.Size = size;
		this.lblUserName.TabIndex = 23;
		this.lblUserName.Text = "User Name:";
		System.Windows.Forms.TextBox textBox13 = this.txtUserName;
		location = new System.Drawing.Point(176, 75);
		textBox13.Location = location;
		this.txtUserName.MaxLength = 100;
		this.txtUserName.Name = "txtUserName";
		System.Windows.Forms.TextBox textBox14 = this.txtUserName;
		size = new System.Drawing.Size(212, 20);
		textBox14.Size = size;
		this.txtUserName.TabIndex = 12;
		this.txtUserName.Tag = "MailServerUser";
		System.Windows.Forms.Label label53 = this.Label15;
		location = new System.Drawing.Point(16, 51);
		label53.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label54 = this.Label15;
		size = new System.Drawing.Size(100, 15);
		label54.Size = size;
		this.Label15.TabIndex = 21;
		this.Label15.Text = "Email Address:";
		System.Windows.Forms.TextBox textBox15 = this.txtEmail;
		location = new System.Drawing.Point(176, 48);
		textBox15.Location = location;
		this.txtEmail.MaxLength = 100;
		this.txtEmail.Name = "txtEmail";
		System.Windows.Forms.TextBox textBox16 = this.txtEmail;
		size = new System.Drawing.Size(212, 20);
		textBox16.Size = size;
		this.txtEmail.TabIndex = 11;
		this.txtEmail.Tag = "EMailFromAddress";
		this.chkSSL.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox19 = this.chkSSL;
		location = new System.Drawing.Point(16, 127);
		checkBox19.Location = location;
		this.chkSSL.Name = "chkSSL";
		System.Windows.Forms.CheckBox checkBox20 = this.chkSSL;
		size = new System.Drawing.Size(175, 24);
		checkBox20.Size = size;
		this.chkSSL.TabIndex = 16;
		this.chkSSL.Tag = "MailServerSSL";
		this.chkSSL.Text = "Enable SSL:";
		this.chkSSL.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label55 = this.lblServer;
		location = new System.Drawing.Point(16, 25);
		label55.Location = location;
		this.lblServer.Name = "lblServer";
		System.Windows.Forms.Label label56 = this.lblServer;
		size = new System.Drawing.Size(154, 17);
		label56.Size = size;
		this.lblServer.TabIndex = 9;
		this.lblServer.Text = "Outgoing Mail Server (SMTP):";
		System.Windows.Forms.TextBox textBox17 = this.txtMailServer;
		location = new System.Drawing.Point(176, 22);
		textBox17.Location = location;
		this.txtMailServer.MaxLength = 100;
		this.txtMailServer.Name = "txtMailServer";
		System.Windows.Forms.TextBox textBox18 = this.txtMailServer;
		size = new System.Drawing.Size(212, 20);
		textBox18.Size = size;
		this.txtMailServer.TabIndex = 9;
		this.txtMailServer.Tag = "Pop3Server";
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
		location = new System.Drawing.Point(0, 555);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 603);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopDeviceConfig);
		this.KeyPreview = true;
		this.Name = "frmShopDeviceConfig";
		this.Text = "Shop Configurations";
		this.TabShopDeviceConfig.ResumeLayout(false);
		this.TabPgShopDeviceConfig.ResumeLayout(false);
		this.TabPgShopDeviceConfig.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpBoxCashDrawer.ResumeLayout(false);
		this.grpBoxCashDrawer.PerformLayout();
		this.grpBoxPoleDisplay.ResumeLayout(false);
		this.grpBoxPoleDisplay.PerformLayout();
		this.grpBoxScanner.ResumeLayout(false);
		this.grpBoxScanner.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPgShopEmailConfig.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private string[] GetDevices(DeviceType DevicesType)
	{
		checked
		{
			string[] array2 = default(string[]);
			try
			{
				PosExplorer posExplorer = new PosExplorer();
				DeviceCollection devices = posExplorer.GetDevices(DevicesType.ToString(), DeviceCompatibilities.OposAndCompatibilityLevel1);
				foreach (DeviceInfo item in devices)
				{
					string[] array = ((array2 != null) ? new string[array2.GetUpperBound(0) + 1 + 1] : new string[1]);
					if (array2 != null)
					{
						Array.Copy(array2, array, array2.GetUpperBound(0) + 1);
					}
					array[array.GetUpperBound(0)] = item.Description;
					array2 = array;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			return array2;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
		checked
		{
			try
			{
				DataTable dataTable = new DALReports().GetDataTable("select ID,DeviceName from tblconfigCreditcardMachine");
				DataRow dataRow = dataTable.NewRow();
				dataRow["ID"] = 0;
				dataRow["DeviceName"] = ModUtlVariables.gstrComboZeroIndexString;
				dataTable.Rows.InsertAt(dataRow, 0);
				cboCCMachineName.DisplayMember = "DeviceName";
				cboCCMachineName.ValueMember = "ID";
				cboCCMachineName.DataSource = dataTable;
				string[] portNames = SerialPort.GetPortNames();
				DataTable dataTable2 = new DataTable();
				dataTable2.Columns.Add(new DataColumn("id"));
				dataTable2.Columns.Add(new DataColumn("PortName"));
				DataRow dataRow2 = dataTable2.NewRow();
				dataRow2["id"] = 0;
				dataRow2["PortName"] = ModUtlVariables.gstrComboZeroIndexString;
				dataTable2.Rows.Add(dataRow2);
				int num = portNames.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow3 = dataTable2.NewRow();
					dataRow3["id"] = portNames[num2];
					dataRow3["PortName"] = portNames[num2];
					dataTable2.Rows.Add(dataRow3);
					num2++;
				}
				cmbCreditCard.DisplayMember = "PortName";
				cmbCreditCard.ValueMember = "id";
				cmbCreditCard.DataSource = dataTable2.Copy();
				cmbCreditCard.SelectedIndex = 0;
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCreditCardList.ToString()], "");
				ddlCardName.DisplayMember = "Credit Card Name";
				ddlCardName.ValueMember = "Credit Card ID";
				ddlCardName.DataSource = filterDataFromDataTable;
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCreditCardList.ToString()], "");
				ddlCreditCard.DisplayMember = "Credit Card Name";
				ddlCreditCard.ValueMember = "Credit Card ID";
				ddlCreditCard.DataSource = filterDataFromDataTable2;
				cboScannerPorts.DisplayMember = "PortName";
				cboScannerPorts.ValueMember = "id";
				cboScannerPorts.DataSource = dataTable2;
				cboScannerPorts.SelectedIndex = 0;
				cboPoleDisplayPorts.DisplayMember = "PortName";
				cboPoleDisplayPorts.ValueMember = "id";
				cboPoleDisplayPorts.DataSource = dataTable2.Copy();
				cboPoleDisplayPorts.SelectedIndex = 0;
				cboParity.SelectedIndex = 0;
				cboCashDrawerPorts.DisplayMember = "PortName";
				cboCashDrawerPorts.ValueMember = "id";
				cboCashDrawerPorts.DataSource = dataTable2.Copy();
				cboCashDrawerPorts.SelectedIndex = 0;
				DataTable dataTable3 = new DataTable();
				dataTable3 = new RegisterNewClientDAL().GetAll();
				dataTable3.Columns.Add("PName", typeof(string), "[POS Code]+'-'+[Computer Name]");
				cboPOS.DisplayMember = "PName";
				cboPOS.ValueMember = "Computer ID";
				cboPOS.DataSource = dataTable3;
				txtScannerName.DataSource = GetDevices(DeviceType.PosPrinter);
				txtDrawerName.DataSource = GetDevices(DeviceType.CashDrawer);
				txtDisplayDeviceName.DataSource = GetDevices(DeviceType.LineDisplay);
				cboPOS.SelectedValue = RuntimeHelpers.GetObjectValue(global::Utility.Utility.GetFilterDataFromDataTable(dataTable3, "[Pos Code]='" + ModUtlVariables.gObjUserInfo.POSCode + "'")[0].Row[0]);
				DataTable dataTable4 = new DataTable();
				dataTable4.Columns.Add(new DataColumn("Device Id"));
				dataTable4.Columns.Add(new DataColumn("Device Name"));
				DataRow dataRow4 = dataTable4.NewRow();
				dataRow4["Device Id"] = 0;
				dataRow4["Device Name"] = "Default";
				dataTable4.Rows.Add(dataRow4);
				DataRow dataRow5 = dataTable4.NewRow();
				dataRow5["Device Id"] = 1;
				dataRow5["Device Name"] = "VFD-650 Series";
				dataTable4.Rows.Add(dataRow5);
				cmbDeviceType.DisplayMember = "Device Name";
				cmbDeviceType.ValueMember = "Device Id";
				cmbDeviceType.DataSource = dataTable4;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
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
			if (TabShopDeviceConfig.SelectedIndex == 0)
			{
				mobjModel = new RegisterNewClient();
				string text = "";
				if (chkEnableScannerCOMPort.Checked)
				{
					text = ((!chkScannerOPOSSupported.Checked) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Scanner-", cboScannerPorts.SelectedValue), "/"), Interaction.IIf(chkScannerOPOSSupported.Checked, "Y", "N")))) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Scanner-" + txtScannerName.Text, "/"), Interaction.IIf(chkScannerOPOSSupported.Checked, "Y", "N")))));
				}
				text += ",";
				if (chkEnablePoleDisplay.Checked)
				{
					text = ((!chkDisplayOPOSSupported.Checked) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Display-", cboPoleDisplayPorts.SelectedValue), "/"), Interaction.IIf(chkDisplayOPOSSupported.Checked, "Y", "N")), "/"), cboParity.Text), "/"), cmbDeviceType.SelectedValue.ToString()))) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Display-" + txtDisplayDeviceName.Text, "/"), Interaction.IIf(chkDisplayOPOSSupported.Checked, "Y", "N")))));
				}
				text += ",";
				if (chkEnableCashDrawer.Checked)
				{
					if (chkDrawerOPOSSupported.Checked)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Drawer-" + txtDrawerName.Text, "/"), Interaction.IIf(chkDrawerOPOSSupported.Checked, "Y", "N"))));
						if (chkIsUSBDrawer.Checked)
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("/", Interaction.IIf(chkIsUSBDrawer.Checked, "Y", "N"))));
						}
					}
					else
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Drawer-", cboCashDrawerPorts.SelectedValue), "/"), Interaction.IIf(chkDrawerOPOSSupported.Checked, "Y", "N"))));
					}
				}
				if (chkEnableCashDrawer.Checked & chkEnblCreditCardMachine.Checked)
				{
					text += ",";
				}
				if (chkEnblCreditCardMachine.Checked)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("CCMachine-", cmbCreditCard.SelectedValue), "/"), Interaction.IIf(chkEnblCreditCardMachine.Checked, "Y", "N"))));
				}
				if (chkExtrInteg.Checked)
				{
					text = text + "ServerPass-" + txtPass.Text + "/,DBName-" + txtDbName.Text + "/,ServerDbUserName-" + txtDbUserName.Text + "/";
				}
				RegisterNewClient registerNewClient = mobjModel;
				registerNewClient.ComputerID = Conversions.ToInteger(cboPOS.SelectedValue);
				registerNewClient.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
				registerNewClient.PortInfo = text;
				if (chkEnblCreditCardMachine.Checked)
				{
					registerNewClient.IntegratedBank = Conversions.ToInteger(ddlCreditCard.SelectedValue);
					registerNewClient.CCDeviceID = Conversions.ToInteger(cboCCMachineName.SelectedValue);
				}
				else
				{
					registerNewClient.IntegratedBank = 0;
					registerNewClient.CCDeviceID = 0;
				}
				registerNewClient.ServerName = txtServerName.Text;
				registerNewClient.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
				registerNewClient.ActivityLog.ScreenTitle = "Shop Configurations";
				registerNewClient.ActivityLog.LogGroup = "Utilities > Setup & Configuration";
				registerNewClient.ActivityLog.Source = "Shop Configurations";
				registerNewClient = null;
			}
			else if (TabShopDeviceConfig.SelectedIndex == 1)
			{
				mobjShopEmail = new ShopEmail();
				ShopEmail shopEmail = mobjShopEmail;
				shopEmail.Shop = new Shop();
				shopEmail.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				shopEmail.MailServer = txtMailServer.Text;
				shopEmail.EmailAddress = txtEmail.Text;
				shopEmail.UserName = txtUserName.Text;
				shopEmail.Password = txtPassword.Text;
				shopEmail.EnableSSL = chkSSL.CheckState != CheckState.Unchecked;
				shopEmail.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
				shopEmail.ActivityLog.ScreenTitle = "Shop Configurations";
				shopEmail.ActivityLog.LogGroup = "Utilities > Setup & Configuration";
				shopEmail.ActivityLog.Source = "Shop Configurations";
				shopEmail = null;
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

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			if (TabShopDeviceConfig.SelectedIndex == 0)
			{
				DataTable dataTable = new DataTable();
				cboScannerPorts.SelectedIndex = 0;
				txtScannerName.Text = "";
				cboPoleDisplayPorts.SelectedIndex = 0;
				txtDisplayDeviceName.Text = "";
				cboCashDrawerPorts.SelectedIndex = 0;
				txtDrawerName.Text = "";
				dataTable = new ShopDeviceConfigDAL().GetDeviceInfo(((DataRowView)cboPOS.SelectedItem)["POS Code"].ToString());
				if (dataTable.Rows.Count > 0)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "Scanner", TextCompare: false))
						{
							chkEnableScannerCOMPort.Checked = true;
							chkEnableScannerCOMPort_CheckedChanged(chkEnableScannerCOMPort, null);
							chkScannerOPOSSupported.Checked = Conversions.ToBoolean(row["IsOPOSEnabled"]);
							if (Conversions.ToBoolean(row["IsOPOSEnabled"]))
							{
								txtScannerName.Text = Conversions.ToString(row["PortNo"]);
							}
							else
							{
								cboScannerPorts.SelectedValue = RuntimeHelpers.GetObjectValue(row["PortNo"]);
							}
							chkDisplayOPOSSupported_CheckedChanged(chkScannerOPOSSupported, null);
						}
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["DeviceType"], "Drawer", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(row["PortNo"], "COM5", TextCompare: false))))
						{
							chkEnableCashDrawer.Checked = true;
							chkEnableScannerCOMPort_CheckedChanged(chkEnableCashDrawer, null);
							chkDrawerOPOSSupported.Checked = Conversions.ToBoolean(row["IsOPOSEnabled"]);
							chkIsUSBDrawer.Checked = Conversions.ToBoolean(row["IsUSBdrawer"]);
							if (Conversions.ToBoolean(row["IsOPOSEnabled"]))
							{
								txtDrawerName.Text = Conversions.ToString(row["PortNo"]);
							}
							else
							{
								cboCashDrawerPorts.SelectedValue = RuntimeHelpers.GetObjectValue(row["PortNo"]);
							}
							chkDisplayOPOSSupported_CheckedChanged(chkDrawerOPOSSupported, null);
							chkEnblCreditCardMachine_CheckedChanged(chkEnblCreditCardMachine, null);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "Display", TextCompare: false))
						{
							chkEnablePoleDisplay.Checked = true;
							chkEnableScannerCOMPort_CheckedChanged(chkEnablePoleDisplay, null);
							chkDisplayOPOSSupported.Checked = Conversions.ToBoolean(row["IsOPOSEnabled"]);
							if (Conversions.ToBoolean(row["IsOPOSEnabled"]))
							{
								txtDisplayDeviceName.Text = Conversions.ToString(row["PortNo"]);
								cboParity.SelectedIndex = 0;
							}
							else
							{
								cboPoleDisplayPorts.SelectedValue = RuntimeHelpers.GetObjectValue(row["PortNo"]);
								if (row["Parity"].ToString().Length > 0)
								{
									cboParity.Text = row["Parity"].ToString();
								}
								else
								{
									cboParity.Text = "None";
								}
								if (row["DeviceName"].ToString().Length > 0)
								{
									cmbDeviceType.SelectedValue = Conversion.Val(row["DeviceName"].ToString());
								}
							}
							chkDisplayOPOSSupported_CheckedChanged(chkDisplayOPOSSupported, null);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "CCDeviceID", TextCompare: false))
						{
							chkEnblCreditCardMachine.Checked = true;
							chkEnblCreditCardMachine_CheckedChanged(chkEnblCreditCardMachine, null);
							DataRow integratedMachine = new ShopDeviceConfigDAL().GetIntegratedMachine(((DataRowView)cboPOS.SelectedItem)["POS Code"].ToString());
							ddlCreditCard.SelectedValue = Conversions.ToInteger(integratedMachine[0]);
							ddlCardName.SelectedValue = Conversions.ToInteger(integratedMachine[0]);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "ServerName", TextCompare: false))
						{
							chkExtrInteg.Checked = true;
							txtServerName.Text = Conversions.ToString(row["PortNo"]);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "ServerPass", TextCompare: false))
						{
							chkExtrInteg.Checked = true;
							txtPass.Text = Conversions.ToString(row["PortNo"]);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "DBName", TextCompare: false))
						{
							chkExtrInteg.Checked = true;
							txtDbName.Text = Conversions.ToString(row["PortNo"]);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "ServerDbUserName", TextCompare: false))
						{
							chkExtrInteg.Checked = true;
							txtDbUserName.Text = Conversions.ToString(row["PortNo"]);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "CCDeviceID", TextCompare: false))
						{
							cboCCMachineName.SelectedValue = Conversions.ToInteger(row["PortNo"]);
						}
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["DeviceType"], "NCCMachine", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["DeviceType"], "CCMachine", TextCompare: false))))
						{
							cmbCreditCard.SelectedValue = RuntimeHelpers.GetObjectValue(row["PortNo"]);
						}
					}
				}
				else
				{
					ReSetControls();
				}
				chkEnableScannerCOMPort_CheckedChanged(chkEnableScannerCOMPort, null);
				chkEnableScannerCOMPort_CheckedChanged(chkEnableCashDrawer, null);
				chkEnableScannerCOMPort_CheckedChanged(chkEnablePoleDisplay, null);
			}
			else if (TabShopDeviceConfig.SelectedIndex == 1)
			{
				DataTable all = new ShopEmailDAL().GetAll(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				if (all.Rows.Count > 0)
				{
					txtMailServer.Text = all.Rows[0]["config_value"].ToString();
					txtEmail.Text = all.Rows[1]["config_value"].ToString();
					txtUserName.Text = all.Rows[2]["config_value"].ToString();
					txtPassword.Text = all.Rows[3]["config_value"].ToString();
					string value = all.Rows[4]["config_value"].ToString();
					CheckBox checkBox = chkSSL;
					bool result = checkBox.Checked;
					bool.TryParse(value, out result);
					checkBox.Checked = result;
				}
				else
				{
					txtMailServer.Text = string.Empty;
					txtEmail.Text = string.Empty;
					txtUserName.Text = string.Empty;
					txtPassword.Text = string.Empty;
					chkSSL.Checked = false;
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
			if (TabShopDeviceConfig.SelectedIndex == 0)
			{
				if (chkEnableScannerCOMPort.Checked)
				{
					if (chkScannerOPOSSupported.Checked)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtScannerName.Text.Trim(), "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectPrinterNameValidation"));
							txtScannerName.Focus();
							result = false;
							return result;
						}
					}
					else if (cboScannerPorts.SelectedIndex <= 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgScannerPortValidation"));
						cboScannerPorts.Focus();
						result = false;
						return result;
					}
				}
				if (chkEnableCashDrawer.Checked)
				{
					if (chkDrawerOPOSSupported.Checked)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDrawerName.Text.Trim(), "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please enter drawer name");
							txtDrawerName.Focus();
							result = false;
							return result;
						}
					}
					else if (cboCashDrawerPorts.SelectedIndex <= 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDrawerPortValidation"));
						cboCashDrawerPorts.Focus();
						result = false;
						return result;
					}
				}
				if (chkEnablePoleDisplay.Checked)
				{
					if (chkDisplayOPOSSupported.Checked)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDisplayDeviceName.Text.Trim(), "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please enter display device name");
							txtDisplayDeviceName.Focus();
							result = false;
							return result;
						}
					}
					else if (cboPoleDisplayPorts.SelectedIndex <= 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDisplayPortValidation"));
						cboPoleDisplayPorts.Focus();
						result = false;
						return result;
					}
				}
				if (chkEnblCreditCardMachine.Checked)
				{
					if (cmbCreditCard.SelectedIndex == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCCMachineConfig"));
						cmbCreditCard.Focus();
						result = false;
						return result;
					}
					if (ddlCreditCard.SelectedIndex == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidDeviceName"));
						ddlCreditCard.Focus();
						result = false;
						return result;
					}
					if (cboCCMachineName.SelectedIndex == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectBank"));
						cboCCMachineName.Focus();
						result = false;
						return result;
					}
				}
				if (chkExtrInteg.Checked)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtServerName.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgExtrnlIntgServer"));
						txtServerName.Focus();
						result = false;
						return result;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPass.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgExtrnlIntgPass"));
						txtPass.Focus();
						result = false;
						return result;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDbName.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgExtrnlIntgDBName"));
						txtDbName.Focus();
						result = false;
						return result;
					}
				}
				FillModel();
				result = true;
				return result;
			}
			if (TabShopDeviceConfig.SelectedIndex == 1)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtEmail.Text, txtUserName.Text, TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgEmailDoesNotMatch"));
					result = false;
					return result;
				}
				FillModel();
				result = true;
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
		try
		{
			chkEnableScannerCOMPort.Checked = false;
			chkEnableScannerCOMPort_CheckedChanged(chkEnableScannerCOMPort, null);
			chkEnablePoleDisplay.Checked = false;
			chkEnableScannerCOMPort_CheckedChanged(chkEnablePoleDisplay, null);
			chkEnableCashDrawer.Checked = false;
			chkEnableScannerCOMPort_CheckedChanged(chkEnableCashDrawer, null);
			chkEnblCreditCardMachine.Checked = false;
			chkEnblCreditCardMachine_CheckedChanged(chkEnblCreditCardMachine, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
			btnFirst.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			btnLast.Enabled = false;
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
		try
		{
			if (TabShopDeviceConfig.SelectedIndex == 0)
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new ShopDeviceConfigDAL().Update(mobjModel))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopDevicesConfigured"));
						GetAllRecords();
					}
				}
			}
			else if (TabShopDeviceConfig.SelectedIndex == 1 && IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				DialogResult dialogResult2 = DialogResult.Yes;
				dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult2 == DialogResult.Yes && new ShopEmailDAL().Update(mobjShopEmail, "frmShopDeviceConfig"))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					GetAllRecords();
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

	private void frmShopDeviceConfig_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmShopDeviceConfig_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Shop Configuration");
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

	private void frmShopDeviceConfig_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			FillCombos();
			cboPOS.SelectedItem = ModUtlVariables.gObjUserInfo.POSCode;
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0)
			{
				path = new ShopDeviceConfigDAL().getPath(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				WeighingScalePath.Text = path;
			}
			else
			{
				btnSavePath.Enabled = false;
				WeighingScalePath.Enabled = false;
			}
			GetAllRecords();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			bool result = false;
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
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
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0) & result)
			{
				TabShopDeviceConfig.TabPages.Remove(TabPgShopEmailConfig);
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				btnTestCC.Enabled = false;
			}
			else
			{
				btnTestCC.Enabled = true;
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
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
		}
	}

	private void chkEnableScannerCOMPort_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(checkBox.Name, "chkEnableScannerCOMPort", TextCompare: false) == 0)
			{
				cboScannerPorts.Enabled = checkBox.Checked;
				chkScannerOPOSSupported.Enabled = checkBox.Checked;
				if (!checkBox.Checked)
				{
					cboScannerPorts.SelectedIndex = 0;
					chkScannerOPOSSupported.Checked = false;
					chkDisplayOPOSSupported_CheckedChanged(chkScannerOPOSSupported, null);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(checkBox.Name, "chkEnablePoleDisplay", TextCompare: false) == 0)
			{
				cboPoleDisplayPorts.Enabled = checkBox.Checked;
				chkDisplayOPOSSupported.Enabled = checkBox.Checked;
				cboParity.Visible = checkBox.Checked;
				lblParity.Visible = checkBox.Checked;
				lblDeviceType.Visible = checkBox.Checked;
				cmbDeviceType.Visible = checkBox.Checked;
				if (chkDisplayOPOSSupported.Checked)
				{
					cboParity.SelectedIndex = 0;
					cboParity.Visible = false;
					lblParity.Visible = false;
					lblDeviceType.Visible = false;
					if (cmbDeviceType.DataSource != null)
					{
						cmbDeviceType.SelectedIndex = 0;
					}
					cmbDeviceType.Visible = false;
				}
				if (!checkBox.Checked)
				{
					cboParity.SelectedIndex = 0;
					cboPoleDisplayPorts.SelectedIndex = 0;
					chkDisplayOPOSSupported.Checked = false;
					chkDisplayOPOSSupported_CheckedChanged(chkDisplayOPOSSupported, null);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(checkBox.Name, "chkEnableCashDrawer", TextCompare: false) == 0)
			{
				cboCashDrawerPorts.Enabled = checkBox.Checked;
				chkDrawerOPOSSupported.Enabled = checkBox.Checked;
				if (!checkBox.Checked)
				{
					cboCashDrawerPorts.SelectedIndex = 0;
					chkDrawerOPOSSupported.Checked = false;
					chkDisplayOPOSSupported_CheckedChanged(chkDrawerOPOSSupported, null);
					chkIsUSBDrawer.Enabled = false;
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

	private void cboPOS_SelectedIndexChanged(object sender, EventArgs e)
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

	private void chkDisplayOPOSSupported_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			switch (checkBox.Name)
			{
			case "chkScannerOPOSSupported":
				if (checkBox.Checked)
				{
					cboScannerPorts.Visible = false;
					cboScannerPorts.SendToBack();
					txtScannerName.Visible = true;
					txtScannerName.BringToFront();
				}
				else
				{
					cboScannerPorts.Visible = true;
					cboScannerPorts.BringToFront();
					txtScannerName.Visible = false;
					txtScannerName.SendToBack();
				}
				break;
			case "chkDisplayOPOSSupported":
				if (checkBox.Checked)
				{
					cboPoleDisplayPorts.Visible = false;
					cboPoleDisplayPorts.SendToBack();
					txtDisplayDeviceName.Visible = true;
					txtDisplayDeviceName.BringToFront();
					cboParity.Visible = false;
					cboParity.SendToBack();
					lblParity.Visible = false;
					cmbDeviceType.Visible = false;
					lblDeviceType.Visible = false;
					break;
				}
				cboPoleDisplayPorts.Visible = true;
				cboPoleDisplayPorts.BringToFront();
				txtDisplayDeviceName.Visible = false;
				txtDisplayDeviceName.SendToBack();
				if (chkEnablePoleDisplay.Checked)
				{
					cboParity.Visible = true;
					lblParity.Visible = true;
					lblDeviceType.Visible = true;
					cmbDeviceType.Visible = true;
				}
				break;
			case "chkDrawerOPOSSupported":
				if (checkBox.Checked)
				{
					cboCashDrawerPorts.Visible = false;
					cboCashDrawerPorts.SendToBack();
					txtDrawerName.Visible = true;
					txtDrawerName.BringToFront();
					chkIsUSBDrawer.Enabled = true;
				}
				else
				{
					cboCashDrawerPorts.Visible = true;
					cboCashDrawerPorts.BringToFront();
					txtDrawerName.Visible = false;
					txtDrawerName.SendToBack();
					chkIsUSBDrawer.Enabled = false;
				}
				break;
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

	private void TabShopDeviceConfig_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if (TabShopDeviceConfig.SelectedIndex == 0)
		{
			GetAllRecords();
		}
		else if (TabShopDeviceConfig.SelectedIndex == 1)
		{
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3) | !global::Utility.Utility.gblnIsReplicatedShop)
			{
				e.Cancel = true;
			}
			else
			{
				GetAllRecords();
			}
		}
	}

	private void btnTestDraw_Click(object sender, EventArgs e)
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

	private void chkEnblCreditCardMachine_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkEnblCreditCardMachine.Checked)
			{
				cmbCreditCard.Enabled = true;
				cboCCMachineName.Enabled = true;
				ddlCardName.Enabled = true;
				ddlCreditCard.Enabled = true;
				return;
			}
			cmbCreditCard.SelectedIndex = 0;
			cmbCreditCard.Enabled = false;
			if (cboCCMachineName.DataSource != null)
			{
				cboCCMachineName.SelectedIndex = 0;
			}
			cboCCMachineName.Enabled = false;
			ddlCardName.SelectedIndex = 0;
			ddlCardName.Enabled = false;
			cboCCMachineName.SelectedIndex = 0;
			cboCCMachineName.Enabled = false;
			DataRow integratedMachine = new ShopDeviceConfigDAL().GetIntegratedMachine(((DataRowView)cboPOS.SelectedItem)["POS Code"].ToString());
			ddlCreditCard.SelectedValue = 0;
			ddlCreditCard.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnTestCC_Click(object sender, EventArgs e)
	{
		try
		{
			if (cmbCreditCard.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCCMachineConfig"));
				cmbCreditCard.Focus();
				return;
			}
			if (cboCCMachineName.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectBank"));
				cboCCMachineName.Focus();
				return;
			}
			if (ddlCardName.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select a card.");
				cboCCMachineName.Focus();
				return;
			}
			int baudRate = Conversions.ToInteger(new DALReports().GetDataTable(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select isnull(BaudRate,0) from tblConfigCreditCardMachine where id=", cboCCMachineName.SelectedValue), ""))).Rows[0][0]);
			string request = Request(cboCCMachineName.Text);
			frmCreditCardInfo frmCreditCardInfo2 = new frmCreditCardInfo();
			frmCreditCardInfo2.Request = request;
			frmCreditCardInfo2.BaudRate = baudRate;
			frmCreditCardInfo2.CCDeviceName = cboCCMachineName.Text;
			frmCreditCardInfo2.CreditcardId = Conversions.ToInteger(ddlCardName.SelectedValue);
			frmCreditCardInfo2.SaleDate = CBOCollectionDAL.GetServerDateTime();
			frmCreditCardInfo2.integratedMachine = Conversions.ToInteger(cboCCMachineName.SelectedValue);
			frmCreditCardInfo2.ScreenName = "Testing";
			frmCreditCardInfo2.Amount = txtAmount.Text;
			frmCreditCardInfo2.serialPortName = cmbCreditCard.Text;
			frmCreditCardInfo2.BankName = ddlCardName.Text;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmCreditCardInfo2, frmCreditCardInfo2.Name);
			frmCreditCardInfo2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public string Request(string DeviceName = "")
	{
		checked
		{
			string result = default(string);
			try
			{
				string text = string.Empty;
				string empty = string.Empty;
				string text2 = string.Empty;
				if (Conversions.ToDouble(txtAmount.Text) > 0.0)
				{
					empty = ((global::Utility.Utility.gintAmountRound <= 2) ? txtAmount.Text : Conversions.ToString(Math.Round(Conversions.ToDecimal(txtAmount.Text), 2)));
					text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DeviceName, "VX-510", TextCompare: false) != 0) ? "0200" : "0200000000");
					if (empty.Contains("."))
					{
						string[] array = empty.Split('.');
						if (array[1].Length == 2)
						{
							text2 = array[0] + array[1];
						}
						else if (array[1].Length == 1)
						{
							text2 = array[0] + array[1] + "0";
						}
					}
					else
					{
						text2 = empty + "00";
					}
					int length = text2.Length;
					if (length < 12)
					{
						int num = 12 - text2.Length;
						int num2 = num;
						int num3 = 1;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							text2 = "0" + text2;
							num3++;
						}
					}
					text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DeviceName, "VX-510", TextCompare: false) != 0) ? (text + text2) : (text + text2 + "00000000000000000000"));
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
	}

	private void chkExtrInteg_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkExtrInteg.Checked)
			{
				txtServerName.Enabled = true;
				txtDbName.Enabled = true;
				txtPass.Enabled = true;
				txtDbUserName.Enabled = true;
				return;
			}
			txtServerName.Enabled = false;
			txtDbName.Enabled = false;
			txtPass.Enabled = false;
			txtDbUserName.Enabled = false;
			txtServerName.Text = string.Empty;
			txtDbName.Text = string.Empty;
			txtPass.Text = string.Empty;
			txtDbUserName.Text = string.Empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSavePath_Click(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(WeighingScalePath.Text, string.Empty, TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage("no path entered");
		}
		else if (new ShopDeviceConfigDAL().UpdatePath(WeighingScalePath.Text, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("File path updated successfully");
		}
	}
}
