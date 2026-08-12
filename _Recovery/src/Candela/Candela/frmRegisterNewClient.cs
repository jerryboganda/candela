using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRegisterNewClient : Form, IGeneral
{
	public enum EnumGridComputerList
	{
		ComputerID,
		CompputerName,
		POSCode,
		IsHeadOfficeComputer,
		ComputerType,
		NonPaymentTill,
		ShopID,
		ShopName,
		OfflineTill,
		MerchantId,
		TouchPOS,
		Passcode,
		POSID,
		InActive,
		LineItemID,
		POSIP,
		POSPortNo,
		Active,
		Port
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

	[AccessedThroughProperty("TabRegNewClients")]
	private TabControl _TabRegNewClients;

	[AccessedThroughProperty("TabPgRegNewClients")]
	private TabPage _TabPgRegNewClients;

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

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("chkIsHeadOffice")]
	private CheckBox _chkIsHeadOffice;

	[AccessedThroughProperty("chkIsNonPaymentTill")]
	private CheckBox _chkIsNonPaymentTill;

	[AccessedThroughProperty("lblShop")]
	private Label _lblShop;

	[AccessedThroughProperty("ddlShop")]
	private ComboBox _ddlShop;

	[AccessedThroughProperty("chkIsOfflineTill")]
	private CheckBox _chkIsOfflineTill;

	[AccessedThroughProperty("lblMerchantId")]
	private Label _lblMerchantId;

	[AccessedThroughProperty("txtMerchantId")]
	private TextBox _txtMerchantId;

	[AccessedThroughProperty("chkPOS")]
	private CheckBox _chkPOS;

	[AccessedThroughProperty("lblPassCode")]
	private Label _lblPassCode;

	[AccessedThroughProperty("txtPassCode")]
	private TextBox _txtPassCode;

	[AccessedThroughProperty("chkBoxTouchPOS")]
	private CheckBox _chkBoxTouchPOS;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtPOSID")]
	private TextBox _txtPOSID;

	[AccessedThroughProperty("chkInActive")]
	private CheckBox _chkInActive;

	[AccessedThroughProperty("lblLineItem")]
	private Label _lblLineItem;

	[AccessedThroughProperty("ddlLineItem")]
	private ComboBox _ddlLineItem;

	[AccessedThroughProperty("lblPOSPort")]
	private Label _lblPOSPort;

	[AccessedThroughProperty("txtPOSPort")]
	private TextBox _txtPOSPort;

	[AccessedThroughProperty("lblPOSIP")]
	private Label _lblPOSIP;

	[AccessedThroughProperty("txtPOSIP")]
	private TextBox _txtPOSIP;

	[AccessedThroughProperty("lblPort")]
	private Label _lblPort;

	[AccessedThroughProperty("cmbPort")]
	private ComboBox _cmbPort;

	private NameValueCollection mobjControlList;

	private RegisterNewClient mobjModel;

	private int intPkId;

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

	internal virtual TabControl TabRegNewClients
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabRegNewClients;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabRegNewClients = value;
		}
	}

	internal virtual TabPage TabPgRegNewClients
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgRegNewClients;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgRegNewClients = value;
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

	internal virtual TextBox txtCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode = value;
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

	internal virtual CheckBox chkIsHeadOffice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsHeadOffice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIsHeadOffice = value;
		}
	}

	internal virtual CheckBox chkIsNonPaymentTill
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsNonPaymentTill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIsNonPaymentTill = value;
		}
	}

	internal virtual Label lblShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShop = value;
		}
	}

	internal virtual ComboBox ddlShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShop = value;
		}
	}

	internal virtual CheckBox chkIsOfflineTill
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsOfflineTill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIsOfflineTill = value;
		}
	}

	internal virtual Label lblMerchantId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMerchantId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMerchantId = value;
		}
	}

	internal virtual TextBox txtMerchantId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMerchantId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMerchantId = value;
		}
	}

	internal virtual CheckBox chkPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPOS = value;
		}
	}

	internal virtual Label lblPassCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPassCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPassCode = value;
		}
	}

	internal virtual TextBox txtPassCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPassCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPassCode = value;
		}
	}

	internal virtual CheckBox chkBoxTouchPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBoxTouchPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkBoxTouchPOS = value;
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

	internal virtual TextBox txtPOSID
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPOSID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPOSID_MouseHover;
			KeyPressEventHandler value3 = txtPOSID_KeyPress;
			if (_txtPOSID != null)
			{
				_txtPOSID.MouseHover -= value2;
				_txtPOSID.KeyPress -= value3;
			}
			_txtPOSID = value;
			if (_txtPOSID != null)
			{
				_txtPOSID.MouseHover += value2;
				_txtPOSID.KeyPress += value3;
			}
		}
	}

	internal virtual CheckBox chkInActive
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkInActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkInActive = value;
		}
	}

	internal virtual Label lblLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLineItem = value;
		}
	}

	internal virtual ComboBox ddlLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlLineItem = value;
		}
	}

	internal virtual Label lblPOSPort
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPOSPort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPOSPort = value;
		}
	}

	internal virtual TextBox txtPOSPort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPOSPort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPOSPort = value;
		}
	}

	internal virtual Label lblPOSIP
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPOSIP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPOSIP = value;
		}
	}

	internal virtual TextBox txtPOSIP
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPOSIP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPOSIP = value;
		}
	}

	internal virtual Label lblPort
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPort = value;
		}
	}

	internal virtual ComboBox cmbPort
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbPort = value;
		}
	}

	[DebuggerNonUserCode]
	public frmRegisterNewClient()
	{
		base.Activated += frmRegisterNewClient_Activated;
		base.KeyDown += frmRegisterNewClient_KeyDown;
		base.Load += frmRegisterNewClient_Load;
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
		this.TabRegNewClients = new System.Windows.Forms.TabControl();
		this.TabPgRegNewClients = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbPort = new System.Windows.Forms.ComboBox();
		this.lblPort = new System.Windows.Forms.Label();
		this.lblPOSPort = new System.Windows.Forms.Label();
		this.txtPOSPort = new System.Windows.Forms.TextBox();
		this.lblPOSIP = new System.Windows.Forms.Label();
		this.txtPOSIP = new System.Windows.Forms.TextBox();
		this.ddlLineItem = new System.Windows.Forms.ComboBox();
		this.lblLineItem = new System.Windows.Forms.Label();
		this.chkInActive = new System.Windows.Forms.CheckBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtPOSID = new System.Windows.Forms.TextBox();
		this.chkBoxTouchPOS = new System.Windows.Forms.CheckBox();
		this.lblPassCode = new System.Windows.Forms.Label();
		this.txtPassCode = new System.Windows.Forms.TextBox();
		this.chkPOS = new System.Windows.Forms.CheckBox();
		this.lblMerchantId = new System.Windows.Forms.Label();
		this.txtMerchantId = new System.Windows.Forms.TextBox();
		this.chkIsOfflineTill = new System.Windows.Forms.CheckBox();
		this.ddlShop = new System.Windows.Forms.ComboBox();
		this.lblShop = new System.Windows.Forms.Label();
		this.chkIsNonPaymentTill = new System.Windows.Forms.CheckBox();
		this.chkIsHeadOffice = new System.Windows.Forms.CheckBox();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.Panel1.SuspendLayout();
		this.TabRegNewClients.SuspendLayout();
		this.TabPgRegNewClients.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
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
		this.TabRegNewClients.Controls.Add(this.TabPgRegNewClients);
		System.Windows.Forms.TabControl tabRegNewClients = this.TabRegNewClients;
		location = new System.Drawing.Point(0, 0);
		tabRegNewClients.Location = location;
		System.Windows.Forms.TabControl tabRegNewClients2 = this.TabRegNewClients;
		margin = new System.Windows.Forms.Padding(0);
		tabRegNewClients2.Margin = margin;
		this.TabRegNewClients.Name = "TabRegNewClients";
		System.Windows.Forms.TabControl tabRegNewClients3 = this.TabRegNewClients;
		location = new System.Drawing.Point(0, 0);
		tabRegNewClients3.Padding = location;
		this.TabRegNewClients.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabRegNewClients4 = this.TabRegNewClients;
		size = new System.Drawing.Size(1028, 556);
		tabRegNewClients4.Size = size;
		this.TabRegNewClients.TabIndex = 5;
		this.TabPgRegNewClients.Controls.Add(this.GroupBox2);
		this.TabPgRegNewClients.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgRegNewClients = this.TabPgRegNewClients;
		location = new System.Drawing.Point(4, 22);
		tabPgRegNewClients.Location = location;
		System.Windows.Forms.TabPage tabPgRegNewClients2 = this.TabPgRegNewClients;
		margin = new System.Windows.Forms.Padding(0);
		tabPgRegNewClients2.Margin = margin;
		this.TabPgRegNewClients.Name = "TabPgRegNewClients";
		System.Windows.Forms.TabPage tabPgRegNewClients3 = this.TabPgRegNewClients;
		size = new System.Drawing.Size(1020, 530);
		tabPgRegNewClients3.Size = size;
		this.TabPgRegNewClients.TabIndex = 0;
		this.TabPgRegNewClients.Text = "Register New Clients";
		this.TabPgRegNewClients.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 144);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 383);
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
		this.GroupBox1.Controls.Add(this.cmbPort);
		this.GroupBox1.Controls.Add(this.lblPort);
		this.GroupBox1.Controls.Add(this.lblPOSPort);
		this.GroupBox1.Controls.Add(this.txtPOSPort);
		this.GroupBox1.Controls.Add(this.lblPOSIP);
		this.GroupBox1.Controls.Add(this.txtPOSIP);
		this.GroupBox1.Controls.Add(this.ddlLineItem);
		this.GroupBox1.Controls.Add(this.lblLineItem);
		this.GroupBox1.Controls.Add(this.chkInActive);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtPOSID);
		this.GroupBox1.Controls.Add(this.chkBoxTouchPOS);
		this.GroupBox1.Controls.Add(this.lblPassCode);
		this.GroupBox1.Controls.Add(this.txtPassCode);
		this.GroupBox1.Controls.Add(this.chkPOS);
		this.GroupBox1.Controls.Add(this.lblMerchantId);
		this.GroupBox1.Controls.Add(this.txtMerchantId);
		this.GroupBox1.Controls.Add(this.chkIsOfflineTill);
		this.GroupBox1.Controls.Add(this.ddlShop);
		this.GroupBox1.Controls.Add(this.lblShop);
		this.GroupBox1.Controls.Add(this.chkIsNonPaymentTill);
		this.GroupBox1.Controls.Add(this.chkIsHeadOffice);
		this.GroupBox1.Controls.Add(this.lblCode);
		this.GroupBox1.Controls.Add(this.txtCode);
		this.GroupBox1.Controls.Add(this.txtName);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(7, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 132);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.cmbPort.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbPort.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cmbPort.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbPort;
		location = new System.Drawing.Point(683, 99);
		comboBox.Location = location;
		this.cmbPort.Name = "cmbPort";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbPort;
		size = new System.Drawing.Size(171, 21);
		comboBox2.Size = size;
		this.cmbPort.TabIndex = 28;
		System.Windows.Forms.Label label = this.lblPort;
		location = new System.Drawing.Point(606, 102);
		label.Location = location;
		this.lblPort.Name = "lblPort";
		System.Windows.Forms.Label label2 = this.lblPort;
		size = new System.Drawing.Size(71, 18);
		label2.Size = size;
		this.lblPort.TabIndex = 27;
		this.lblPort.Text = "Port (ESD)";
		System.Windows.Forms.Label label3 = this.lblPOSPort;
		location = new System.Drawing.Point(335, 74);
		label3.Location = location;
		this.lblPOSPort.Name = "lblPOSPort";
		System.Windows.Forms.Label label4 = this.lblPOSPort;
		size = new System.Drawing.Size(88, 18);
		label4.Size = size;
		this.lblPOSPort.TabIndex = 26;
		this.lblPOSPort.Text = "POS Port (ESD)";
		System.Windows.Forms.TextBox textBox = this.txtPOSPort;
		location = new System.Drawing.Point(424, 72);
		textBox.Location = location;
		this.txtPOSPort.MaxLength = 9;
		this.txtPOSPort.Name = "txtPOSPort";
		System.Windows.Forms.TextBox textBox2 = this.txtPOSPort;
		size = new System.Drawing.Size(171, 20);
		textBox2.Size = size;
		this.txtPOSPort.TabIndex = 25;
		this.txtPOSPort.Tag = "";
		System.Windows.Forms.Label label5 = this.lblPOSIP;
		location = new System.Drawing.Point(7, 72);
		label5.Location = location;
		this.lblPOSIP.Name = "lblPOSIP";
		System.Windows.Forms.Label label6 = this.lblPOSIP;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblPOSIP.TabIndex = 24;
		this.lblPOSIP.Text = "POS IP (ESD)";
		System.Windows.Forms.TextBox textBox3 = this.txtPOSIP;
		location = new System.Drawing.Point(114, 72);
		textBox3.Location = location;
		this.txtPOSIP.MaxLength = 20;
		this.txtPOSIP.Name = "txtPOSIP";
		System.Windows.Forms.TextBox textBox4 = this.txtPOSIP;
		size = new System.Drawing.Size(212, 20);
		textBox4.Size = size;
		this.txtPOSIP.TabIndex = 23;
		this.txtPOSIP.Tag = "IsRequired";
		this.ddlLineItem.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlLineItem.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlLineItem;
		location = new System.Drawing.Point(683, 72);
		comboBox3.Location = location;
		this.ddlLineItem.Name = "ddlLineItem";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlLineItem;
		size = new System.Drawing.Size(171, 21);
		comboBox4.Size = size;
		this.ddlLineItem.TabIndex = 22;
		this.ddlLineItem.Visible = false;
		System.Windows.Forms.Label label7 = this.lblLineItem;
		location = new System.Drawing.Point(606, 75);
		label7.Location = location;
		this.lblLineItem.Name = "lblLineItem";
		System.Windows.Forms.Label label8 = this.lblLineItem;
		size = new System.Drawing.Size(71, 18);
		label8.Size = size;
		this.lblLineItem.TabIndex = 21;
		this.lblLineItem.Text = "Line Item";
		this.lblLineItem.Visible = false;
		this.chkInActive.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkInActive;
		location = new System.Drawing.Point(884, 17);
		checkBox.Location = location;
		this.chkInActive.Name = "chkInActive";
		System.Windows.Forms.CheckBox checkBox2 = this.chkInActive;
		size = new System.Drawing.Size(77, 22);
		checkBox2.Size = size;
		this.chkInActive.TabIndex = 20;
		this.chkInActive.Text = "InActive";
		this.chkInActive.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(606, 46);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(71, 18);
		label10.Size = size;
		this.Label1.TabIndex = 19;
		this.Label1.Text = "POS ID";
		System.Windows.Forms.TextBox textBox5 = this.txtPOSID;
		location = new System.Drawing.Point(683, 44);
		textBox5.Location = location;
		this.txtPOSID.MaxLength = 20;
		this.txtPOSID.Name = "txtPOSID";
		this.txtPOSID.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox6 = this.txtPOSID;
		size = new System.Drawing.Size(171, 20);
		textBox6.Size = size;
		this.txtPOSID.TabIndex = 18;
		this.txtPOSID.Tag = "";
		this.chkBoxTouchPOS.AutoSize = true;
		this.chkBoxTouchPOS.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkBoxTouchPOS;
		location = new System.Drawing.Point(466, 104);
		checkBox3.Location = location;
		this.chkBoxTouchPOS.Name = "chkBoxTouchPOS";
		System.Windows.Forms.CheckBox checkBox4 = this.chkBoxTouchPOS;
		size = new System.Drawing.Size(82, 17);
		checkBox4.Size = size;
		this.chkBoxTouchPOS.TabIndex = 17;
		this.chkBoxTouchPOS.Text = "Touch POS";
		this.chkBoxTouchPOS.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label11 = this.lblPassCode;
		location = new System.Drawing.Point(606, 19);
		label11.Location = location;
		this.lblPassCode.Name = "lblPassCode";
		System.Windows.Forms.Label label12 = this.lblPassCode;
		size = new System.Drawing.Size(71, 18);
		label12.Size = size;
		this.lblPassCode.TabIndex = 16;
		this.lblPassCode.Text = "Passcode";
		System.Windows.Forms.TextBox textBox7 = this.txtPassCode;
		location = new System.Drawing.Point(683, 17);
		textBox7.Location = location;
		this.txtPassCode.MaxLength = 50;
		this.txtPassCode.Name = "txtPassCode";
		this.txtPassCode.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox8 = this.txtPassCode;
		size = new System.Drawing.Size(171, 20);
		textBox8.Size = size;
		this.txtPassCode.TabIndex = 15;
		this.txtPassCode.Tag = "";
		this.chkPOS.AutoSize = true;
		this.chkPOS.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkPOS;
		location = new System.Drawing.Point(387, 104);
		checkBox5.Location = location;
		this.chkPOS.Name = "chkPOS";
		System.Windows.Forms.CheckBox checkBox6 = this.chkPOS;
		size = new System.Drawing.Size(48, 17);
		checkBox6.Size = size;
		this.chkPOS.TabIndex = 14;
		this.chkPOS.Text = "POS";
		this.chkPOS.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label13 = this.lblMerchantId;
		location = new System.Drawing.Point(335, 48);
		label13.Location = location;
		this.lblMerchantId.Name = "lblMerchantId";
		System.Windows.Forms.Label label14 = this.lblMerchantId;
		size = new System.Drawing.Size(71, 18);
		label14.Size = size;
		this.lblMerchantId.TabIndex = 13;
		this.lblMerchantId.Text = "Merchant Id";
		System.Windows.Forms.TextBox textBox9 = this.txtMerchantId;
		location = new System.Drawing.Point(424, 44);
		textBox9.Location = location;
		this.txtMerchantId.MaxLength = 10;
		this.txtMerchantId.Name = "txtMerchantId";
		System.Windows.Forms.TextBox textBox10 = this.txtMerchantId;
		size = new System.Drawing.Size(171, 20);
		textBox10.Size = size;
		this.txtMerchantId.TabIndex = 12;
		this.txtMerchantId.Tag = "";
		this.chkIsOfflineTill.AutoSize = true;
		this.chkIsOfflineTill.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox7 = this.chkIsOfflineTill;
		location = new System.Drawing.Point(275, 104);
		checkBox7.Location = location;
		this.chkIsOfflineTill.Name = "chkIsOfflineTill";
		System.Windows.Forms.CheckBox checkBox8 = this.chkIsOfflineTill;
		size = new System.Drawing.Size(72, 17);
		checkBox8.Size = size;
		this.chkIsOfflineTill.TabIndex = 11;
		this.chkIsOfflineTill.Text = "Offline Till";
		this.chkIsOfflineTill.UseVisualStyleBackColor = true;
		this.ddlShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.ddlShop;
		location = new System.Drawing.Point(424, 18);
		comboBox5.Location = location;
		this.ddlShop.Name = "ddlShop";
		System.Windows.Forms.ComboBox comboBox6 = this.ddlShop;
		size = new System.Drawing.Size(171, 21);
		comboBox6.Size = size;
		this.ddlShop.TabIndex = 10;
		System.Windows.Forms.Label label15 = this.lblShop;
		location = new System.Drawing.Point(335, 22);
		label15.Location = location;
		this.lblShop.Name = "lblShop";
		System.Windows.Forms.Label label16 = this.lblShop;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.lblShop.TabIndex = 9;
		this.lblShop.Text = "Shop";
		this.chkIsNonPaymentTill.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox9 = this.chkIsNonPaymentTill;
		location = new System.Drawing.Point(138, 104);
		checkBox9.Location = location;
		this.chkIsNonPaymentTill.Name = "chkIsNonPaymentTill";
		System.Windows.Forms.CheckBox checkBox10 = this.chkIsNonPaymentTill;
		size = new System.Drawing.Size(112, 17);
		checkBox10.Size = size;
		this.chkIsNonPaymentTill.TabIndex = 8;
		this.chkIsNonPaymentTill.Text = "Non-Payment Till          ";
		this.chkIsNonPaymentTill.UseVisualStyleBackColor = true;
		this.chkIsHeadOffice.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox11 = this.chkIsHeadOffice;
		location = new System.Drawing.Point(7, 104);
		checkBox11.Location = location;
		this.chkIsHeadOffice.Name = "chkIsHeadOffice";
		System.Windows.Forms.CheckBox checkBox12 = this.chkIsHeadOffice;
		size = new System.Drawing.Size(96, 17);
		checkBox12.Size = size;
		this.chkIsHeadOffice.TabIndex = 7;
		this.chkIsHeadOffice.Text = "Head Office             ";
		this.chkIsHeadOffice.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label17 = this.lblCode;
		location = new System.Drawing.Point(7, 45);
		label17.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label18 = this.lblCode;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.lblCode.TabIndex = 6;
		this.lblCode.Text = "Code";
		System.Windows.Forms.TextBox textBox11 = this.txtCode;
		location = new System.Drawing.Point(114, 45);
		textBox11.Location = location;
		this.txtCode.MaxLength = 3;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox12 = this.txtCode;
		size = new System.Drawing.Size(212, 20);
		textBox12.Size = size;
		this.txtCode.TabIndex = 3;
		this.txtCode.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox13 = this.txtName;
		location = new System.Drawing.Point(114, 19);
		textBox13.Location = location;
		this.txtName.MaxLength = 50;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox14 = this.txtName;
		size = new System.Drawing.Size(212, 20);
		textBox14.Size = size;
		this.txtName.TabIndex = 2;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label19 = this.lblName;
		location = new System.Drawing.Point(7, 20);
		label19.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label20 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Name";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabRegNewClients);
		this.KeyPreview = true;
		this.Name = "frmRegisterNewClient";
		this.Text = "Register New Client";
		this.Panel1.ResumeLayout(false);
		this.TabRegNewClients.ResumeLayout(false);
		this.TabPgRegNewClients.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = true;
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].FormatString = "";
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("EnableFBRIntegration"), "f").ToString(), "", TextCompare: false) == 0, "FALSE", global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("EnableFBRIntegration"), "f").ToString().ToUpper()), "FALSE", TextCompare: false))
			{
				grdAllRecords.RootTable.Columns[12].Visible = false;
			}
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[15].Visible = false;
			grdAllRecords.RootTable.Columns[16].Visible = false;
			grdAllRecords.RootTable.Columns[17].Visible = true;
			grdAllRecords.RootTable.Columns[18].Visible = false;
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

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new RegisterNewClientDAL().Deleted(mobjModel))
					{
						int num = grdAllRecords.Row;
						GetAllRecords();
						grdAllRecords_SelectionChanged(null, null);
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				txtName.Focus();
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

	public void FillCombos(string Condition = "")
	{
		try
		{
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, " closing_date is null ");
				ddlShop.DisplayMember = "Shop";
				ddlShop.ValueMember = "Shop ID";
				ddlShop.DataSource = filterDataFromDataTable;
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("EnableFBRIntegration"), "f").ToUpper(), "TRUE", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false)
				{
					DataRow dataRow = null;
					DataTable dataTable = new DataTable();
					dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
					ddlLineItem.DisplayMember = "Line Item Name";
					ddlLineItem.ValueMember = "Line Item ID";
					ddlLineItem.DataSource = dataTable;
					ddlLineItem.AutoCompleteMode = AutoCompleteMode.Suggest;
					ddlLineItem.AutoCompleteSource = AutoCompleteSource.ListItems;
					DataView dataView = null;
				}
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and closing_date is null ");
				ddlShop.DisplayMember = "Shop";
				ddlShop.ValueMember = "Shop ID";
				ddlShop.DataSource = filterDataFromDataTable2;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableMobilePayments").ToUpper(), "FALSE", TextCompare: false) == 0)
			{
				txtMerchantId.Enabled = false;
				txtPassCode.Enabled = false;
			}
			cmbPort.DataSource = SerialPort.GetPortNames();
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
			mobjModel = new RegisterNewClient();
			RegisterNewClient registerNewClient = mobjModel;
			registerNewClient.ComputerID = intPkId;
			registerNewClient.ComputerName = txtName.Text;
			registerNewClient.POSCode = txtCode.Text;
			registerNewClient.IsHeadOfficeComputer = chkIsHeadOffice.Checked;
			if (chkPOS.Checked)
			{
				registerNewClient.ComputerType = "POS";
			}
			else
			{
				registerNewClient.ComputerType = "";
			}
			registerNewClient.IsNonPaymentTill = chkIsNonPaymentTill.Checked;
			registerNewClient.ShopID = Conversions.ToInteger(ddlShop.SelectedValue);
			if (string.IsNullOrEmpty(txtMerchantId.Text.ToString()))
			{
				registerNewClient.MerchantId = "";
			}
			else
			{
				registerNewClient.MerchantId = txtMerchantId.Text;
			}
			if (string.IsNullOrEmpty(txtPassCode.Text.ToString()))
			{
				registerNewClient.Passcode = "";
			}
			else
			{
				registerNewClient.Passcode = txtPassCode.Text;
			}
			registerNewClient.IsTouchPOS = chkBoxTouchPOS.Checked;
			registerNewClient.InActive = chkInActive.Checked;
			registerNewClient.POSID = Conversions.ToDecimal(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPOSID.Text.Trim(), string.Empty, TextCompare: false) == 0, 0, txtPOSID.Text.Trim()));
			registerNewClient.IsOfflineTill = chkIsOfflineTill.Checked;
			registerNewClient.ActivityLog.ShopID = -1;
			registerNewClient.ActivityLog.ScreenTitle = TabPgRegNewClients.Text;
			registerNewClient.ActivityLog.LogGroup = "Utilities";
			registerNewClient.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			registerNewClient.LineItemID = Conversions.ToInteger(ddlLineItem.SelectedValue);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsESDIntegrationEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				registerNewClient.POSIP = txtPOSIP.Text;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPOSPort.Text, string.Empty, TextCompare: false) != 0)
				{
					registerNewClient.POSPort = Conversions.ToInteger(txtPOSPort.Text);
				}
			}
			registerNewClient.Port = cmbPort.Text;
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

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = new RegisterNewClientDAL().GetAll();
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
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
		checked
		{
			try
			{
				if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsESDIntegrationEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbPort.Text, string.Empty, TextCompare: false) == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPOSIP.Text, string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please Enter POS IP");
							txtPOSIP.Focus();
							return false;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPOSPort.Text.Trim(), string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please Enter POS Port No.");
							txtPOSPort.Focus();
							return false;
						}
						if (!Versioned.IsNumeric(txtPOSPort.Text))
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Numeric value is required.");
							txtPOSPort.Focus();
							return false;
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtName.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
						txtName.Focus();
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
						txtCode.Focus();
						return false;
					}
					if ((chkIsOfflineTill.Checked && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(ddlShop.SelectedValue, 0, TextCompare: false)) ? true : false)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Shop Name Required");
						ddlShop.Focus();
						return false;
					}
					if ((!chkIsHeadOffice.Checked && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(ddlShop.SelectedValue, 0, TextCompare: false)) ? true : false)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Please select a shop");
						ddlShop.Focus();
						return false;
					}
					if (Mode == global::Utility.Utility.EnumDataMode.New && !new RegisterNewClientDAL().MoreLicensesAllowed(mobjModel))
					{
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgLicenseReqPOS"));
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPOSID.Text.Trim(), string.Empty, TextCompare: false) != 0 && !Versioned.IsNumeric(txtPOSID.Text.ToString()))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgnumericrequired"));
					txtPOSID.Focus();
					return false;
				}
				if (!string.IsNullOrEmpty(txtMerchantId.Text.ToString()) & !Versioned.IsNumeric(txtMerchantId.Text.ToString()))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Numeric value is required.");
					txtMerchantId.Focus();
					return false;
				}
				if (!chkInActive.Checked)
				{
					int num = (int)Math.Round(Conversion.Val(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("POS_License"), "f") + ""));
					DataRow dataRow = new DAL.DALReports().ReturnDataRow("Select count(*) as POS from tblcomputerlist where isnull(inactive,0) = 0");
					int num2 = default(int);
					if (dataRow != null)
					{
						num2 = (int)Math.Round(Conversion.Val(dataRow[0].ToString() + ""));
					}
					if (num2 > num)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Total defined terminals are more than the licensed terminals. Please deactivate some unused terminals");
						return false;
					}
				}
				FillModel();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPOSID.Text, string.Empty, TextCompare: false) == 0, 0, txtPOSID.Text.Trim()), 0, TextCompare: false) && !new RegisterNewClientDAL().IsValidPOSID(mobjModel))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgdupPOSID"));
					txtPOSID.Focus();
					return false;
				}
				if ((chkIsOfflineTill.Checked && !new OfflinePOSConfigDAL().MoreOfflineLicensesAllowed(intPkId)) ? true : false)
				{
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgLicenseReqOfflinePOS"));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
				{
					return new RegisterNewClientDAL().IsValidForDelete(mobjModel);
				}
				new RegisterNewClientDAL().IsValidateForSave(mobjModel, Conversions.ToString(Interaction.IIf(Mode == global::Utility.Utility.EnumDataMode.New, "Save", "")));
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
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
			intPkId = 0;
			txtName.Text = string.Empty;
			txtName.Tag = null;
			txtCode.Text = string.Empty;
			chkIsHeadOffice.Checked = false;
			chkPOS.Checked = true;
			chkBoxTouchPOS.Checked = false;
			chkInActive.Checked = false;
			txtName.Focus();
			ddlShop.SelectedIndex = 0;
			chkIsNonPaymentTill.Checked = false;
			txtMerchantId.Clear();
			txtPassCode.Clear();
			txtPOSID.Text = Conversions.ToString(0);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("EnableFBRIntegration"), "f").ToUpper(), "TRUE", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false)
			{
				lblLineItem.Visible = true;
				ddlLineItem.Visible = true;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsESDIntegrationEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				lblPOSIP.Visible = true;
				lblPOSPort.Visible = true;
				txtPOSIP.Visible = true;
				txtPOSPort.Visible = true;
				txtPOSIP.Text = "";
				txtPOSPort.Text = "";
				cmbPort.Visible = true;
				lblPort.Visible = true;
			}
			cmbPort.Text = "";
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
					if (dialogResult == DialogResult.Yes && new RegisterNewClientDAL().Add(mobjModel))
					{
						GetAllRecords();
						ModUtlGlobalFunctions.AddComputerListToHashTable();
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.ComputerID, TextCompare: false))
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
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						txtName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtCode.Focus();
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
					if (dialogResult == DialogResult.Yes && new RegisterNewClientDAL().Update(mobjModel))
					{
						GetAllRecords();
						ModUtlGlobalFunctions.AddComputerListToHashTable();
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.ComputerID, TextCompare: false))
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						txtName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtCode.Focus();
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

	private void frmRegisterNewClient_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
	}

	private void frmRegisterNewClient_KeyDown(object sender, KeyEventArgs e)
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

	private void frmRegisterNewClient_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			GetAllRecords();
			FillCombos();
			ReSetControls();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsESDIntegrationEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) != 0)
			{
				lblPOSIP.Visible = false;
				lblPOSPort.Visible = false;
				txtPOSIP.Visible = false;
				txtPOSPort.Visible = false;
				cmbPort.Visible = false;
				lblPort.Visible = false;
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
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else if (grdAllRecords.GetRow() != null)
			{
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					txtName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
					txtCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
					chkIsHeadOffice.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), false, RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(3), "Yes", TextCompare: false), true, false))));
					chkIsNonPaymentTill.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), false, RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(5), "Yes", TextCompare: false), true, false))));
					chkIsOfflineTill.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(8).ToString()), false, RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(8), "Yes", TextCompare: false), true, false))));
					ddlShop.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(6))), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(6))));
					txtMerchantId.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), " ", grdAllRecords.GetValue(9).ToString()));
					chkPOS.Checked = Conversions.ToBoolean(Interaction.IIf(string.IsNullOrEmpty(grdAllRecords.GetValue(4).ToString()), false, true));
					chkBoxTouchPOS.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(10).ToString()), false, RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(10), "Yes", TextCompare: false), true, false))));
					chkInActive.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(13).ToString()), false, RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(13), "Yes", TextCompare: false), true, false))));
					txtPassCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(11).ToString()), "", global::Utility.Utility.SymmetricEncryption.Decrypt(grdAllRecords.GetValue(11).ToString(), "f")));
					txtPOSID.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(12))), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(12))));
					ddlLineItem.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(14))), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(14))));
					txtPOSIP.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(15))), "", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(15))));
					txtPOSPort.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(16))), "", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(16))));
					cmbPort.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(18))), "", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(18))));
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void txtPOSID_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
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

	private void txtPOSID_MouseHover(object sender, EventArgs e)
	{
		try
		{
			ToolTip toolTip = new ToolTip();
			ToolTip toolTip2 = toolTip;
			toolTip2.ToolTipTitle = ModUtlGlobalFunctions.GetMessageString("gMsgchkIsEnableFBR");
			toolTip2.UseFading = true;
			toolTip2.UseAnimation = true;
			toolTip2.IsBalloon = true;
			toolTip2.ShowAlways = true;
			toolTip2.AutoPopDelay = 5000;
			toolTip2.InitialDelay = 1000;
			toolTip2.ToolTipIcon = ToolTipIcon.Info;
			toolTip2.ReshowDelay = 500;
			toolTip2.BackColor = Color.WhiteSmoke;
			toolTip2.IsBalloon = true;
			toolTip2.SetToolTip(txtPOSID, ModUtlGlobalFunctions.GetMessageString("gmsgFBRIntegHelp"));
			toolTip2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}
}
