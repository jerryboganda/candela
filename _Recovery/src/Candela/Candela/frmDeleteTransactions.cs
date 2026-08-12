using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDeleteTransactions : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("optSelectedShops")]
	private RadioButton _optSelectedShops;

	[AccessedThroughProperty("optAllShops")]
	private RadioButton _optAllShops;

	[AccessedThroughProperty("cboShops")]
	private ComboBox _cboShops;

	[AccessedThroughProperty("btnDeleteTransactions")]
	private Button _btnDeleteTransactions;

	[AccessedThroughProperty("btnDeleteSQLLog")]
	private Button _btnDeleteSQLLog;

	[AccessedThroughProperty("dtpDeleteUpTo")]
	private DateTimePicker _dtpDeleteUpTo;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("chkDeleteSale")]
	private CheckBox _chkDeleteSale;

	[AccessedThroughProperty("txtInform")]
	private TextBox _txtInform;

	[AccessedThroughProperty("lblprgtext")]
	private Label _lblprgtext;

	[AccessedThroughProperty("lblShopRef")]
	private Label _lblShopRef;

	[AccessedThroughProperty("ShopTimer")]
	private Timer _ShopTimer;

	[AccessedThroughProperty("lblTransTime")]
	private Label _lblTransTime;

	[AccessedThroughProperty("pnlTiming")]
	private Panel _pnlTiming;

	[AccessedThroughProperty("lblLastShopTime")]
	private Label _lblLastShopTime;

	[AccessedThroughProperty("lblLastTransTime")]
	private Label _lblLastTransTime;

	[AccessedThroughProperty("lblShopTime")]
	private Label _lblShopTime;

	[AccessedThroughProperty("lblLastShop")]
	private Label _lblLastShop;

	[AccessedThroughProperty("lblLastTrans")]
	private Label _lblLastTrans;

	[AccessedThroughProperty("lblCurrShop")]
	private Label _lblCurrShop;

	[AccessedThroughProperty("lblCurrTrans")]
	private Label _lblCurrTrans;

	[AccessedThroughProperty("TransTimer")]
	private Timer _TransTimer;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("btnShrink")]
	private Button _btnShrink;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("OptNonReplicated")]
	private RadioButton _OptNonReplicated;

	[AccessedThroughProperty("OptReplicated")]
	private RadioButton _OptReplicated;

	[AccessedThroughProperty("OptReplicatedNoReplicated")]
	private RadioButton _OptReplicatedNoReplicated;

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

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("BtnGetTransaction")]
	private Button _BtnGetTransaction;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("chkGRN")]
	private CheckBox _chkGRN;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("rdoSentMsgs")]
	private RadioButton _rdoSentMsgs;

	[AccessedThroughProperty("rdoAllMsgs")]
	private RadioButton _rdoAllMsgs;

	[AccessedThroughProperty("btnDeleteSMSLog")]
	private Button _btnDeleteSMSLog;

	[AccessedThroughProperty("chkSTR")]
	private CheckBox _chkSTR;

	private const string DATE_FORMAT = "yyyy-MMM-dd";

	private DateTime ShopStartTime;

	private DateTime StartTime;

	private string strSkipedShops;

	private string strHandledShops;

	private string strSkippedShopsIDs;

	private string SaleIDlist;

	private int Max_GRNID;

	private int MaxMemAccountID;

	private int Max_PRID;

	private long MaxSaleDtlID;

	private long MaxDtlID;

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

	internal virtual RadioButton optSelectedShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSelectedShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optSelectedShops_CheckedChanged;
			if (_optSelectedShops != null)
			{
				_optSelectedShops.CheckedChanged -= value2;
			}
			_optSelectedShops = value;
			if (_optSelectedShops != null)
			{
				_optSelectedShops.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAllShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAllShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAllShops = value;
		}
	}

	internal virtual ComboBox cboShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboShops_SelectedIndexChanged;
			if (_cboShops != null)
			{
				_cboShops.SelectedIndexChanged -= value2;
			}
			_cboShops = value;
			if (_cboShops != null)
			{
				_cboShops.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Button btnDeleteTransactions
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeleteTransactions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeleteTransactions_Click;
			if (_btnDeleteTransactions != null)
			{
				_btnDeleteTransactions.Click -= value2;
			}
			_btnDeleteTransactions = value;
			if (_btnDeleteTransactions != null)
			{
				_btnDeleteTransactions.Click += value2;
			}
		}
	}

	internal virtual Button btnDeleteSQLLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeleteSQLLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeleteSQLLog_Click;
			if (_btnDeleteSQLLog != null)
			{
				_btnDeleteSQLLog.Click -= value2;
			}
			_btnDeleteSQLLog = value;
			if (_btnDeleteSQLLog != null)
			{
				_btnDeleteSQLLog.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpDeleteUpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDeleteUpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDeleteUpTo = value;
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

	internal virtual CheckBox chkDeleteSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDeleteSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDeleteSale = value;
		}
	}

	internal virtual TextBox txtInform
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInform;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtInform_KeyPress;
			if (_txtInform != null)
			{
				_txtInform.KeyPress -= value2;
			}
			_txtInform = value;
			if (_txtInform != null)
			{
				_txtInform.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblprgtext
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblprgtext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblprgtext = value;
		}
	}

	internal virtual Label lblShopRef
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopRef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopRef = value;
		}
	}

	internal virtual Timer ShopTimer
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShopTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ShopTimer_Tick;
			if (_ShopTimer != null)
			{
				_ShopTimer.Tick -= value2;
			}
			_ShopTimer = value;
			if (_ShopTimer != null)
			{
				_ShopTimer.Tick += value2;
			}
		}
	}

	internal virtual Label lblTransTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTransTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTransTime = value;
		}
	}

	internal virtual Panel pnlTiming
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlTiming;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlTiming = value;
		}
	}

	internal virtual Label lblLastShopTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastShopTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastShopTime = value;
		}
	}

	internal virtual Label lblLastTransTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastTransTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastTransTime = value;
		}
	}

	internal virtual Label lblShopTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopTime = value;
		}
	}

	internal virtual Label lblLastShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastShop = value;
		}
	}

	internal virtual Label lblLastTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastTrans = value;
		}
	}

	internal virtual Label lblCurrShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCurrShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCurrShop = value;
		}
	}

	internal virtual Label lblCurrTrans
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCurrTrans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCurrTrans = value;
		}
	}

	internal virtual Timer TransTimer
	{
		[DebuggerNonUserCode]
		get
		{
			return _TransTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TransTimer_Tick;
			if (_TransTimer != null)
			{
				_TransTimer.Tick -= value2;
			}
			_TransTimer = value;
			if (_TransTimer != null)
			{
				_TransTimer.Tick += value2;
			}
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

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
		}
	}

	internal virtual Button btnShrink
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShrink;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShrink_Click;
			if (_btnShrink != null)
			{
				_btnShrink.Click -= value2;
			}
			_btnShrink = value;
			if (_btnShrink != null)
			{
				_btnShrink.Click += value2;
			}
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

	internal virtual RadioButton OptNonReplicated
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptNonReplicated;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OptNonReplicated_CheckedChanged;
			if (_OptNonReplicated != null)
			{
				_OptNonReplicated.CheckedChanged -= value2;
			}
			_OptNonReplicated = value;
			if (_OptNonReplicated != null)
			{
				_OptNonReplicated.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton OptReplicated
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptReplicated;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OptReplicated_CheckedChanged;
			if (_OptReplicated != null)
			{
				_OptReplicated.CheckedChanged -= value2;
			}
			_OptReplicated = value;
			if (_OptReplicated != null)
			{
				_OptReplicated.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton OptReplicatedNoReplicated
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptReplicatedNoReplicated;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OptReplicatedNoReplicated = value;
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

	internal virtual Button BtnGetTransaction
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnGetTransaction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnGetTransaction_Click;
			if (_BtnGetTransaction != null)
			{
				_BtnGetTransaction.Click -= value2;
			}
			_BtnGetTransaction = value;
			if (_BtnGetTransaction != null)
			{
				_BtnGetTransaction.Click += value2;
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
			_grdAllRecords = value;
		}
	}

	internal virtual CheckBox chkGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkGRN = value;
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

	internal virtual RadioButton rdoSentMsgs
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoSentMsgs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoSentMsgs = value;
		}
	}

	internal virtual RadioButton rdoAllMsgs
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoAllMsgs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoAllMsgs = value;
		}
	}

	internal virtual Button btnDeleteSMSLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeleteSMSLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeleteSMSLog_Click;
			if (_btnDeleteSMSLog != null)
			{
				_btnDeleteSMSLog.Click -= value2;
			}
			_btnDeleteSMSLog = value;
			if (_btnDeleteSMSLog != null)
			{
				_btnDeleteSMSLog.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSTR = value;
		}
	}

	public frmDeleteTransactions()
	{
		base.Activated += frmDeleteTransactions_Activated;
		base.FormClosing += frmDeleteTransactions_FormClosing;
		base.KeyDown += frmDeleteTransactions_KeyDown;
		base.Load += frmDeleteTransactions_Load;
		__ENCAddToList(this);
		strSkipedShops = string.Empty;
		strHandledShops = string.Empty;
		strSkippedShopsIDs = string.Empty;
		SaleIDlist = string.Empty;
		Max_GRNID = 0;
		MaxMemAccountID = 0;
		Max_PRID = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDeleteTransactions));
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.pnlTiming = new System.Windows.Forms.Panel();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.lblLastShopTime = new System.Windows.Forms.Label();
		this.lblLastTransTime = new System.Windows.Forms.Label();
		this.lblLastShop = new System.Windows.Forms.Label();
		this.lblLastTrans = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.lblCurrShop = new System.Windows.Forms.Label();
		this.lblShopTime = new System.Windows.Forms.Label();
		this.lblTransTime = new System.Windows.Forms.Label();
		this.lblCurrTrans = new System.Windows.Forms.Label();
		this.lblShopRef = new System.Windows.Forms.Label();
		this.lblprgtext = new System.Windows.Forms.Label();
		this.txtInform = new System.Windows.Forms.TextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.btnDeleteSMSLog = new System.Windows.Forms.Button();
		this.rdoSentMsgs = new System.Windows.Forms.RadioButton();
		this.rdoAllMsgs = new System.Windows.Forms.RadioButton();
		this.BtnGetTransaction = new System.Windows.Forms.Button();
		this.btnShrink = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.OptNonReplicated = new System.Windows.Forms.RadioButton();
		this.OptReplicated = new System.Windows.Forms.RadioButton();
		this.OptReplicatedNoReplicated = new System.Windows.Forms.RadioButton();
		this.btnDeleteTransactions = new System.Windows.Forms.Button();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.chkGRN = new System.Windows.Forms.CheckBox();
		this.chkDeleteSale = new System.Windows.Forms.CheckBox();
		this.dtpDeleteUpTo = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnDeleteSQLLog = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.cboShops = new System.Windows.Forms.ComboBox();
		this.optSelectedShops = new System.Windows.Forms.RadioButton();
		this.optAllShops = new System.Windows.Forms.RadioButton();
		this.ShopTimer = new System.Windows.Forms.Timer(this.components);
		this.TransTimer = new System.Windows.Forms.Timer(this.components);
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
		this.lblTitle = new System.Windows.Forms.Label();
		this.chkSTR = new System.Windows.Forms.CheckBox();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.pnlTiming.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.pnlTiming);
		this.GroupBox2.Controls.Add(this.lblShopRef);
		this.GroupBox2.Controls.Add(this.lblprgtext);
		this.GroupBox2.Controls.Add(this.txtInform);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		System.Drawing.Point location = new System.Drawing.Point(4, 129);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		System.Drawing.Size size = new System.Drawing.Size(1015, 413);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 19;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Progress";
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.GroupTotals = Janus.Windows.GridEX.GroupTotals.ExpandedGroup;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(464, 17);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(545, 390);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.pnlTiming.Controls.Add(this.GroupBox5);
		this.pnlTiming.Controls.Add(this.GroupBox4);
		this.pnlTiming.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		System.Windows.Forms.Panel panel = this.pnlTiming;
		location = new System.Drawing.Point(361, 233);
		panel.Location = location;
		this.pnlTiming.Name = "pnlTiming";
		System.Windows.Forms.Panel panel2 = this.pnlTiming;
		size = new System.Drawing.Size(282, 165);
		panel2.Size = size;
		this.pnlTiming.TabIndex = 4;
		this.pnlTiming.Visible = false;
		this.GroupBox5.Controls.Add(this.lblLastShopTime);
		this.GroupBox5.Controls.Add(this.lblLastTransTime);
		this.GroupBox5.Controls.Add(this.lblLastShop);
		this.GroupBox5.Controls.Add(this.lblLastTrans);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(5, 82);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(275, 79);
		groupBox4.Size = size;
		this.GroupBox5.TabIndex = 12;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Immediate Last Process Time Cost";
		this.lblLastShopTime.AutoSize = true;
		this.lblLastShopTime.BackColor = System.Drawing.Color.Silver;
		this.lblLastShopTime.Font = new System.Drawing.Font("Georgia", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLastShopTime.ForeColor = System.Drawing.SystemColors.Menu;
		System.Windows.Forms.Label label = this.lblLastShopTime;
		location = new System.Drawing.Point(181, 22);
		label.Location = location;
		this.lblLastShopTime.Name = "lblLastShopTime";
		System.Windows.Forms.Label label2 = this.lblLastShopTime;
		size = new System.Drawing.Size(78, 18);
		label2.Size = size;
		this.lblLastShopTime.TabIndex = 6;
		this.lblLastShopTime.Text = "Last Shop";
		this.lblLastShopTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblLastTransTime.AutoSize = true;
		this.lblLastTransTime.BackColor = System.Drawing.Color.Silver;
		this.lblLastTransTime.Font = new System.Drawing.Font("Georgia", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLastTransTime.ForeColor = System.Drawing.SystemColors.Menu;
		System.Windows.Forms.Label label3 = this.lblLastTransTime;
		location = new System.Drawing.Point(185, 51);
		label3.Location = location;
		this.lblLastTransTime.Name = "lblLastTransTime";
		System.Windows.Forms.Label label4 = this.lblLastTransTime;
		size = new System.Drawing.Size(85, 18);
		label4.Size = size;
		this.lblLastTransTime.TabIndex = 5;
		this.lblLastTransTime.Text = "Last Trans";
		this.lblLastTransTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblLastShop.AutoSize = true;
		this.lblLastShop.BackColor = System.Drawing.Color.Silver;
		this.lblLastShop.Font = new System.Drawing.Font("Georgia", 12f);
		this.lblLastShop.ForeColor = System.Drawing.SystemColors.Menu;
		System.Windows.Forms.Label label5 = this.lblLastShop;
		location = new System.Drawing.Point(4, 21);
		label5.Location = location;
		this.lblLastShop.Name = "lblLastShop";
		System.Windows.Forms.Label label6 = this.lblLastShop;
		size = new System.Drawing.Size(78, 18);
		label6.Size = size;
		this.lblLastShop.TabIndex = 10;
		this.lblLastShop.Text = "Last Shop";
		this.lblLastShop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblLastTrans.AutoSize = true;
		this.lblLastTrans.BackColor = System.Drawing.Color.Silver;
		this.lblLastTrans.Font = new System.Drawing.Font("Georgia", 12f);
		this.lblLastTrans.ForeColor = System.Drawing.SystemColors.Menu;
		System.Windows.Forms.Label label7 = this.lblLastTrans;
		location = new System.Drawing.Point(1, 54);
		label7.Location = location;
		this.lblLastTrans.Name = "lblLastTrans";
		System.Windows.Forms.Label label8 = this.lblLastTrans;
		size = new System.Drawing.Size(85, 18);
		label8.Size = size;
		this.lblLastTrans.TabIndex = 9;
		this.lblLastTrans.Text = "Last Trans";
		this.lblLastTrans.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.GroupBox4.Controls.Add(this.lblCurrShop);
		this.GroupBox4.Controls.Add(this.lblShopTime);
		this.GroupBox4.Controls.Add(this.lblTransTime);
		this.GroupBox4.Controls.Add(this.lblCurrTrans);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(4, 5);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(275, 73);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 11;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Current Process Time Cost";
		this.lblCurrShop.AutoSize = true;
		this.lblCurrShop.BackColor = System.Drawing.Color.Silver;
		this.lblCurrShop.Font = new System.Drawing.Font("Georgia", 12f);
		this.lblCurrShop.ForeColor = System.Drawing.SystemColors.Menu;
		System.Windows.Forms.Label label9 = this.lblCurrShop;
		location = new System.Drawing.Point(6, 21);
		label9.Location = location;
		this.lblCurrShop.Name = "lblCurrShop";
		System.Windows.Forms.Label label10 = this.lblCurrShop;
		size = new System.Drawing.Size(80, 18);
		label10.Size = size;
		this.lblCurrShop.TabIndex = 8;
		this.lblCurrShop.Text = "Curr Shop";
		this.lblCurrShop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblShopTime.AutoSize = true;
		this.lblShopTime.BackColor = System.Drawing.Color.Silver;
		this.lblShopTime.Font = new System.Drawing.Font("Georgia", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblShopTime.ForeColor = System.Drawing.SystemColors.Menu;
		System.Windows.Forms.Label label11 = this.lblShopTime;
		location = new System.Drawing.Point(183, 16);
		label11.Location = location;
		this.lblShopTime.Name = "lblShopTime";
		System.Windows.Forms.Label label12 = this.lblShopTime;
		size = new System.Drawing.Size(80, 18);
		label12.Size = size;
		this.lblShopTime.TabIndex = 4;
		this.lblShopTime.Text = "Curr Shop";
		this.lblShopTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblTransTime.AutoSize = true;
		this.lblTransTime.BackColor = System.Drawing.Color.Silver;
		this.lblTransTime.Font = new System.Drawing.Font("Georgia", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTransTime.ForeColor = System.Drawing.SystemColors.Menu;
		System.Windows.Forms.Label label13 = this.lblTransTime;
		location = new System.Drawing.Point(182, 49);
		label13.Location = location;
		this.lblTransTime.Name = "lblTransTime";
		System.Windows.Forms.Label label14 = this.lblTransTime;
		size = new System.Drawing.Size(87, 18);
		label14.Size = size;
		this.lblTransTime.TabIndex = 3;
		this.lblTransTime.Text = "Curr Trans";
		this.lblTransTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblCurrTrans.AutoSize = true;
		this.lblCurrTrans.BackColor = System.Drawing.Color.Silver;
		this.lblCurrTrans.Font = new System.Drawing.Font("Georgia", 12f);
		this.lblCurrTrans.ForeColor = System.Drawing.SystemColors.Menu;
		System.Windows.Forms.Label label15 = this.lblCurrTrans;
		location = new System.Drawing.Point(6, 49);
		label15.Location = location;
		this.lblCurrTrans.Name = "lblCurrTrans";
		System.Windows.Forms.Label label16 = this.lblCurrTrans;
		size = new System.Drawing.Size(87, 18);
		label16.Size = size;
		this.lblCurrTrans.TabIndex = 7;
		this.lblCurrTrans.Text = "Curr Trans";
		this.lblCurrTrans.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblShopRef.AutoSize = true;
		this.lblShopRef.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.lblShopRef;
		location = new System.Drawing.Point(19, 20);
		label17.Location = location;
		this.lblShopRef.Name = "lblShopRef";
		System.Windows.Forms.Label label18 = this.lblShopRef;
		size = new System.Drawing.Size(109, 25);
		label18.Size = size;
		this.lblShopRef.TabIndex = 2;
		this.lblShopRef.Text = "Shop Ref";
		this.lblprgtext.AutoSize = true;
		this.lblprgtext.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.lblprgtext;
		location = new System.Drawing.Point(18, 46);
		label19.Location = location;
		this.lblprgtext.Name = "lblprgtext";
		System.Windows.Forms.Label label20 = this.lblprgtext;
		size = new System.Drawing.Size(446, 25);
		label20.Size = size;
		this.lblprgtext.TabIndex = 1;
		this.lblprgtext.Text = "Deletetion is in Progress,wait please.......";
		this.txtInform.Font = new System.Drawing.Font("Arial", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtInform.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.TextBox textBox = this.txtInform;
		location = new System.Drawing.Point(6, 17);
		textBox.Location = location;
		this.txtInform.Multiline = true;
		this.txtInform.Name = "txtInform";
		System.Windows.Forms.TextBox textBox2 = this.txtInform;
		size = new System.Drawing.Size(452, 390);
		textBox2.Size = size;
		this.txtInform.TabIndex = 0;
		this.txtInform.Text = resources.GetString("txtInform.Text");
		this.GroupBox1.Controls.Add(this.GroupBox7);
		this.GroupBox1.Controls.Add(this.BtnGetTransaction);
		this.GroupBox1.Controls.Add(this.btnShrink);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.btnDeleteTransactions);
		this.GroupBox1.Controls.Add(this.GroupBox8);
		this.GroupBox1.Controls.Add(this.btnDeleteSQLLog);
		this.GroupBox1.Controls.Add(this.GroupBox6);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(4, 24);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(1015, 101);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 18;
		this.GroupBox1.TabStop = false;
		this.GroupBox7.Controls.Add(this.btnDeleteSMSLog);
		this.GroupBox7.Controls.Add(this.rdoSentMsgs);
		this.GroupBox7.Controls.Add(this.rdoAllMsgs);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox7;
		location = new System.Drawing.Point(819, 15);
		groupBox9.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox7;
		size = new System.Drawing.Size(192, 80);
		groupBox10.Size = size;
		this.GroupBox7.TabIndex = 22;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Delete SMS Log";
		this.btnDeleteSMSLog.Image = (System.Drawing.Image)resources.GetObject("btnDeleteSMSLog.Image");
		this.btnDeleteSMSLog.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button = this.btnDeleteSMSLog;
		location = new System.Drawing.Point(17, 41);
		button.Location = location;
		this.btnDeleteSMSLog.Name = "btnDeleteSMSLog";
		System.Windows.Forms.Button button2 = this.btnDeleteSMSLog;
		size = new System.Drawing.Size(154, 36);
		button2.Size = size;
		this.btnDeleteSMSLog.TabIndex = 17;
		this.btnDeleteSMSLog.Text = "Delete SMS Log";
		this.btnDeleteSMSLog.UseVisualStyleBackColor = true;
		this.rdoSentMsgs.AutoSize = true;
		this.rdoSentMsgs.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoSentMsgs;
		location = new System.Drawing.Point(92, 19);
		radioButton.Location = location;
		this.rdoSentMsgs.Name = "rdoSentMsgs";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoSentMsgs;
		size = new System.Drawing.Size(98, 17);
		radioButton2.Size = size;
		this.rdoSentMsgs.TabIndex = 1;
		this.rdoSentMsgs.TabStop = true;
		this.rdoSentMsgs.Text = "Sent Messages";
		this.rdoSentMsgs.UseVisualStyleBackColor = true;
		this.rdoAllMsgs.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoAllMsgs;
		location = new System.Drawing.Point(6, 18);
		radioButton3.Location = location;
		this.rdoAllMsgs.Name = "rdoAllMsgs";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoAllMsgs;
		size = new System.Drawing.Size(87, 17);
		radioButton4.Size = size;
		this.rdoAllMsgs.TabIndex = 0;
		this.rdoAllMsgs.TabStop = true;
		this.rdoAllMsgs.Text = "All Messages";
		this.rdoAllMsgs.UseVisualStyleBackColor = true;
		this.BtnGetTransaction.Image = (System.Drawing.Image)resources.GetObject("BtnGetTransaction.Image");
		this.BtnGetTransaction.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button btnGetTransaction = this.BtnGetTransaction;
		location = new System.Drawing.Point(552, 57);
		btnGetTransaction.Location = location;
		this.BtnGetTransaction.Name = "BtnGetTransaction";
		System.Windows.Forms.Button btnGetTransaction2 = this.BtnGetTransaction;
		size = new System.Drawing.Size(132, 36);
		btnGetTransaction2.Size = size;
		this.BtnGetTransaction.TabIndex = 17;
		this.BtnGetTransaction.Text = "Get Transactions";
		this.BtnGetTransaction.UseVisualStyleBackColor = true;
		this.btnShrink.Enabled = false;
		this.btnShrink.Image = (System.Drawing.Image)resources.GetObject("btnShrink.Image");
		this.btnShrink.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button3 = this.btnShrink;
		location = new System.Drawing.Point(686, 16);
		button3.Location = location;
		this.btnShrink.Name = "btnShrink";
		System.Windows.Forms.Button button4 = this.btnShrink;
		size = new System.Drawing.Size(129, 36);
		button4.Size = size;
		this.btnShrink.TabIndex = 17;
		this.btnShrink.Text = "Shrink Data Base";
		this.btnShrink.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.OptNonReplicated);
		this.GroupBox3.Controls.Add(this.OptReplicated);
		this.GroupBox3.Controls.Add(this.OptReplicatedNoReplicated);
		this.GroupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(6, 10);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(347, 38);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 21;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Delete Options";
		this.OptNonReplicated.AutoSize = true;
		System.Windows.Forms.RadioButton optNonReplicated = this.OptNonReplicated;
		location = new System.Drawing.Point(163, 15);
		optNonReplicated.Location = location;
		this.OptNonReplicated.Name = "OptNonReplicated";
		System.Windows.Forms.RadioButton optNonReplicated2 = this.OptNonReplicated;
		size = new System.Drawing.Size(113, 17);
		optNonReplicated2.Size = size;
		this.OptNonReplicated.TabIndex = 2;
		this.OptNonReplicated.Text = "Non Replicated";
		this.OptNonReplicated.UseVisualStyleBackColor = true;
		this.OptReplicated.AutoSize = true;
		this.OptReplicated.Checked = true;
		System.Windows.Forms.RadioButton optReplicated = this.OptReplicated;
		location = new System.Drawing.Point(8, 15);
		optReplicated.Location = location;
		this.OptReplicated.Name = "OptReplicated";
		System.Windows.Forms.RadioButton optReplicated2 = this.OptReplicated;
		size = new System.Drawing.Size(86, 17);
		optReplicated2.Size = size;
		this.OptReplicated.TabIndex = 1;
		this.OptReplicated.TabStop = true;
		this.OptReplicated.Text = "Replicated";
		this.OptReplicated.UseVisualStyleBackColor = true;
		this.OptReplicatedNoReplicated.AutoSize = true;
		System.Windows.Forms.RadioButton optReplicatedNoReplicated = this.OptReplicatedNoReplicated;
		location = new System.Drawing.Point(6, 54);
		optReplicatedNoReplicated.Location = location;
		this.OptReplicatedNoReplicated.Name = "OptReplicatedNoReplicated";
		System.Windows.Forms.RadioButton optReplicatedNoReplicated2 = this.OptReplicatedNoReplicated;
		size = new System.Drawing.Size(233, 17);
		optReplicatedNoReplicated2.Size = size;
		this.OptReplicatedNoReplicated.TabIndex = 0;
		this.OptReplicatedNoReplicated.Text = "Both Replicated and Non Replicated";
		this.OptReplicatedNoReplicated.UseVisualStyleBackColor = true;
		this.OptReplicatedNoReplicated.Visible = false;
		this.btnDeleteTransactions.Image = (System.Drawing.Image)resources.GetObject("btnDeleteTransactions.Image");
		this.btnDeleteTransactions.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button5 = this.btnDeleteTransactions;
		location = new System.Drawing.Point(686, 57);
		button5.Location = location;
		this.btnDeleteTransactions.Name = "btnDeleteTransactions";
		System.Windows.Forms.Button button6 = this.btnDeleteTransactions;
		size = new System.Drawing.Size(129, 36);
		button6.Size = size;
		this.btnDeleteTransactions.TabIndex = 16;
		this.btnDeleteTransactions.Text = "Delete Transactions";
		this.btnDeleteTransactions.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.chkSTR);
		this.GroupBox8.Controls.Add(this.chkGRN);
		this.GroupBox8.Controls.Add(this.chkDeleteSale);
		this.GroupBox8.Controls.Add(this.dtpDeleteUpTo);
		this.GroupBox8.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox8;
		location = new System.Drawing.Point(358, 10);
		groupBox13.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox8;
		size = new System.Drawing.Size(188, 83);
		groupBox14.Size = size;
		this.GroupBox8.TabIndex = 20;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Transactions Deletion Settings";
		this.chkGRN.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkGRN;
		location = new System.Drawing.Point(91, 42);
		checkBox.Location = location;
		this.chkGRN.Name = "chkGRN";
		System.Windows.Forms.CheckBox checkBox2 = this.chkGRN;
		size = new System.Drawing.Size(84, 17);
		checkBox2.Size = size;
		this.chkGRN.TabIndex = 18;
		this.chkGRN.Text = "Delete GRN";
		this.chkGRN.UseVisualStyleBackColor = true;
		this.chkDeleteSale.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkDeleteSale;
		location = new System.Drawing.Point(12, 41);
		checkBox3.Location = location;
		this.chkDeleteSale.Name = "chkDeleteSale";
		System.Windows.Forms.CheckBox checkBox4 = this.chkDeleteSale;
		size = new System.Drawing.Size(81, 17);
		checkBox4.Size = size;
		this.chkDeleteSale.TabIndex = 17;
		this.chkDeleteSale.Text = "Delete Sale";
		this.chkDeleteSale.UseVisualStyleBackColor = true;
		this.dtpDeleteUpTo.CustomFormat = "dd-MMM-yyyy";
		this.dtpDeleteUpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDeleteUpTo;
		location = new System.Drawing.Point(72, 17);
		dateTimePicker.Location = location;
		this.dtpDeleteUpTo.Name = "dtpDeleteUpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDeleteUpTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker2.Size = size;
		this.dtpDeleteUpTo.TabIndex = 10;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label2;
		location = new System.Drawing.Point(9, 21);
		label21.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label22 = this.Label2;
		size = new System.Drawing.Size(46, 13);
		label22.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Till Date";
		this.btnDeleteSQLLog.Image = (System.Drawing.Image)resources.GetObject("btnDeleteSQLLog.Image");
		this.btnDeleteSQLLog.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button7 = this.btnDeleteSQLLog;
		location = new System.Drawing.Point(552, 16);
		button7.Location = location;
		this.btnDeleteSQLLog.Name = "btnDeleteSQLLog";
		System.Windows.Forms.Button button8 = this.btnDeleteSQLLog;
		size = new System.Drawing.Size(132, 36);
		button8.Size = size;
		this.btnDeleteSQLLog.TabIndex = 15;
		this.btnDeleteSQLLog.Text = "Delete SQL Log";
		this.btnDeleteSQLLog.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.cboShops);
		this.GroupBox6.Controls.Add(this.optSelectedShops);
		this.GroupBox6.Controls.Add(this.optAllShops);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox6;
		location = new System.Drawing.Point(6, 50);
		groupBox15.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox6;
		size = new System.Drawing.Size(347, 43);
		groupBox16.Size = size;
		this.GroupBox6.TabIndex = 18;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Shops Selection";
		this.cboShops.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboShops.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboShops;
		location = new System.Drawing.Point(193, 14);
		comboBox.Location = location;
		this.cboShops.Name = "cboShops";
		System.Windows.Forms.ComboBox comboBox2 = this.cboShops;
		size = new System.Drawing.Size(150, 21);
		comboBox2.Size = size;
		this.cboShops.TabIndex = 9;
		this.cboShops.Tag = "IsRequired";
		this.optSelectedShops.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optSelectedShops;
		location = new System.Drawing.Point(87, 15);
		radioButton5.Location = location;
		this.optSelectedShops.Name = "optSelectedShops";
		System.Windows.Forms.RadioButton radioButton6 = this.optSelectedShops;
		size = new System.Drawing.Size(100, 17);
		radioButton6.Size = size;
		this.optSelectedShops.TabIndex = 2;
		this.optSelectedShops.TabStop = true;
		this.optSelectedShops.Text = "Selected Shops";
		this.optSelectedShops.UseVisualStyleBackColor = true;
		this.optAllShops.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optAllShops;
		location = new System.Drawing.Point(8, 15);
		radioButton7.Location = location;
		this.optAllShops.Name = "optAllShops";
		System.Windows.Forms.RadioButton radioButton8 = this.optAllShops;
		size = new System.Drawing.Size(69, 17);
		radioButton8.Size = size;
		this.optAllShops.TabIndex = 1;
		this.optAllShops.TabStop = true;
		this.optAllShops.Text = "All Shops";
		this.optAllShops.UseVisualStyleBackColor = true;
		this.ShopTimer.Interval = 1000;
		this.TransTimer.Interval = 1000;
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
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(-1, 539);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1016, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 9;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(969, 1);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(12, 1);
		button11.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnCancel;
		location = new System.Drawing.Point(565, 1);
		button13.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnPrevious;
		location = new System.Drawing.Point(66, 1);
		button15.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button16 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnDelete;
		location = new System.Drawing.Point(511, 1);
		button17.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button18 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNext;
		location = new System.Drawing.Point(120, 1);
		button19.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(457, 1);
		button21.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button22 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnLast;
		location = new System.Drawing.Point(174, 1);
		button23.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button24 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnSave;
		location = new System.Drawing.Point(403, 1);
		button25.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button26 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnNew;
		location = new System.Drawing.Point(349, 1);
		button27.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button28 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.AutoSize = true;
		this.lblTitle.BackColor = System.Drawing.Color.Transparent;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label23 = this.lblTitle;
		location = new System.Drawing.Point(4, 3);
		label23.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label24 = this.lblTitle;
		size = new System.Drawing.Size(189, 24);
		label24.Size = size;
		this.lblTitle.TabIndex = 10;
		this.lblTitle.Text = "Data Deletion Utility";
		this.chkSTR.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkSTR;
		location = new System.Drawing.Point(12, 60);
		checkBox5.Location = location;
		this.chkSTR.Name = "chkSTR";
		System.Windows.Forms.CheckBox checkBox6 = this.chkSTR;
		size = new System.Drawing.Size(82, 17);
		checkBox6.Size = size;
		this.chkSTR.TabIndex = 19;
		this.chkSTR.Text = "Delete STR";
		this.chkSTR.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 742);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.lblTitle);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmDeleteTransactions";
		this.Text = "Data Deletion Utility";
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.pnlTiming.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				GridEXTable rootTable = grdAllRecords.RootTable;
				int num = rootTable.Columns.Count - 1;
				int num2 = 1;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					rootTable.Columns[num2].FormatString = "";
					rootTable.Columns[num2].TextAlignment = TextAlignment.Far;
					rootTable.Columns[num2].HeaderAlignment = TextAlignment.Far;
					if (Operators.CompareString(rootTable.Columns[num2].Caption, "Shop Inventory", TextCompare: false) == 0)
					{
						rootTable.Columns[num2].Visible = false;
					}
					num2++;
				}
				rootTable = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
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
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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

	public bool IsValidate1(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate1
		return this.IsValidate1(Mode, Condition);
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

	private void frmDeleteTransactions_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDeleteTransactions_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmDeleteTransactions_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Data Deletion Utility");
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

	private void frmDeleteTransactions_Load(object sender, EventArgs e)
	{
		try
		{
			DateTime date = DateAndTime.Now.Date;
			optAllShops.Checked = true;
			optSelectedShops.Checked = false;
			cboShops.Enabled = false;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				optAllShops.Checked = false;
				optAllShops.Enabled = false;
				optSelectedShops.Checked = true;
				cboShops.Enabled = true;
				OptReplicated.Enabled = false;
				OptNonReplicated.Enabled = false;
			}
			else if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				optAllShops.Enabled = true;
				optAllShops.Checked = true;
			}
			lblprgtext.Text = string.Empty;
			lblShopRef.Visible = false;
			btnShrink.Enabled = false;
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optSelectedShops_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (optSelectedShops.Checked)
			{
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
				{
					optAllShops.Enabled = true;
				}
				else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					optAllShops.Enabled = false;
				}
				cboShops.Enabled = true;
				FillShops();
			}
			else
			{
				cboShops.Enabled = false;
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

	private void btnDeleteSQLLog_Click(object sender, EventArgs e)
	{
		DALReports dALReports = new DALReports();
		try
		{
			if (MessageBox.Show("Are you sure you want to delete the SQL/Activity Log?", "Delete SQL Log", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				btnDeleteSQLLog.Enabled = false;
				ModUtlGlobalFunctions.ShowProgressBar("Deleting SQL Log,please wait.....");
				Application.DoEvents();
				lblprgtext.Text = "Deleting SQL Log Data";
				string strSql = "Truncate table tblSQLLog";
				dALReports.ExecuteQuery(strSql);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				lblprgtext.Text = "Deleting Activity Log Data";
				Application.DoEvents();
				strSql = "Truncate table tblActivityLog";
				dALReports.ExecuteQuery(strSql);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				lblprgtext.Text = "Deleting Wastage Detail";
				Application.DoEvents();
				strSql = "Truncate table tblShopWastageDetails";
				dALReports.ExecuteQuery(strSql);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				lblprgtext.Text = "Log Files Deleted Successfully";
				MessageBox.Show("Log Files Deleted Successfully", "Log Deleted", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
			ModUtlGlobalFunctions.EndProgressBar();
			btnDeleteSQLLog.Enabled = true;
			lblprgtext.Text = string.Empty;
		}
	}

	private void btnDeleteTransactions_Click(object sender, EventArgs e)
	{
		try
		{
			strSkipedShops = string.Empty;
			strHandledShops = string.Empty;
			if (ISValidate() && MessageBox.Show("Deletion of data is irreversible step, It is Highly Recommended that you should take the backup before deletion. Are you sure you want to delete data till '" + Conversions.ToString(dtpDeleteUpTo.Value) + "' date?", "Data Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				btnDeleteTransactions.Enabled = false;
				string strSql = "select Count(*) from dbo.sysobjects where id = object_id(N'[dbo].[tbldataDeletionLog]') and OBJECTPROPERTY(id, N'IsUserTable') = 1";
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				int num = Conversions.ToInteger(dataRow[0]);
				if (num != 1)
				{
					strSql = " CREATE TABLE [dbo].[tbldataDeletionLog](  [id] [int] IDENTITY(1,1) NOT NULL,  [ModuleName] [nvarchar](500) NULL,  [SQLStatement] [nvarchar](max) NULL,  [ShopID] [int] NULL,  CONSTRAINT [PK_tbldataDeletionLog] PRIMARY KEY CLUSTERED   (  [id] ASC  )WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]  ) ON [PRIMARY] ";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null);
				}
				else
				{
					strSql = " Truncate table tblDataDeletionLog ";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null);
				}
				if (optAllShops.Checked)
				{
					DeletionShopWise();
				}
				else
				{
					DeleteSingleShopData();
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
		finally
		{
			BtnGetTransaction.Enabled = true;
			lblprgtext.Text = string.Empty;
			strSkipedShops = string.Empty;
			strHandledShops = string.Empty;
			strSkippedShopsIDs = string.Empty;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void BtnGetTransaction_Click(object sender, EventArgs e)
	{
		try
		{
			strSkipedShops = string.Empty;
			strHandledShops = string.Empty;
			if (ISValidate())
			{
				BtnGetTransaction.Enabled = false;
				if (optAllShops.Checked)
				{
					GetShopWiseTransaction("All Shops");
				}
				else
				{
					GetShopWiseTransaction("Selected Shop");
				}
			}
			btnDeleteTransactions.Enabled = true;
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
			BtnGetTransaction.Enabled = true;
			lblprgtext.Text = string.Empty;
			strSkipedShops = string.Empty;
			strHandledShops = string.Empty;
			strSkippedShopsIDs = string.Empty;
		}
	}

	private void btnShrink_Click(object sender, EventArgs e)
	{
		DALReports dALReports = new DALReports();
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Shrinking Data (X.MDF) file,please wait.....");
			Application.DoEvents();
			lblprgtext.Text = "Shrinking Data file";
			string strSql = "GO  BACKUP LOG mushroom WITH TRUNCATE_ONLY  GO  DBCC SHRINKFILE ('MushroomSource_Data','TruncateOnly')";
			dALReports.ExecuteQuery(strSql);
			Application.DoEvents();
			Application.DoEvents();
			lblprgtext.Text = "Shrinking Log file";
			strSql = "DBCC SHRINKFILE (MushroomSource_log, 0,NOTRUNCATE)";
			dALReports.ExecuteQuery(strSql);
			Application.DoEvents();
			lblprgtext.Text = "Files Shrinking completed";
			MessageBox.Show("Files Shrinked Successfully", "Shrinking completed", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
			btnDeleteSQLLog.Enabled = true;
			lblprgtext.Text = string.Empty;
		}
	}

	private void cboShops_SelectedIndexChanged(object sender, EventArgs e)
	{
		btnDeleteTransactions.Enabled = false;
		BtnGetTransaction.Enabled = true;
	}

	private void OptNonReplicated_CheckedChanged(object sender, EventArgs e)
	{
		if (OptNonReplicated.Checked)
		{
			optAllShops.Enabled = true;
			FillShops("NonReplicated");
		}
	}

	private void OptReplicated_CheckedChanged(object sender, EventArgs e)
	{
		if (OptReplicated.Checked)
		{
			optSelectedShops.Checked = true;
			optAllShops.Enabled = false;
			FillShops("Replicated");
		}
	}

	private void ShopTimer_Tick(object sender, EventArgs e)
	{
		try
		{
			TimeSpan timeSpan = DateTime.Now.Subtract(ShopStartTime);
			lblShopTime.Text = timeSpan.Hours + ":" + timeSpan.Minutes + ":" + timeSpan.Seconds;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void TransTimer_Tick(object sender, EventArgs e)
	{
		try
		{
			TimeSpan timeSpan = DateTime.Now.Subtract(StartTime);
			lblTransTime.Text = timeSpan.Hours + ":" + timeSpan.Minutes + ":" + timeSpan.Seconds;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtInform_KeyPress(object sender, KeyPressEventArgs e)
	{
		e.Handled = true;
	}

	public void funSQLLogEntry(string argStrSql, string argtableName, string argSQlType, float argShopid, long argUserid)
	{
		DALReports dALReports = new DALReports();
		try
		{
			string strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblSQLlog(time_stamp, SQL_Statement,Table_Name,sql_type,Shop_id,User_id)  values (getDate(),'" + Strings.Replace(argStrSql, "'", "''", 1, -1, CompareMethod.Text), "','"), Strings.Replace(argtableName, "'", "''", 1, -1, CompareMethod.Text)), "','"), Strings.Replace(argSQlType, "'", "''", 1, -1, CompareMethod.Text)), "',"), Interaction.IIf(Information.IsDBNull(argShopid) | (argShopid == 0f), -1, argShopid)), ","), argUserid), ")"));
			dALReports.ExecuteQuery(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool ISValidate()
	{
		try
		{
			if (cboShops.Enabled && cboShops.SelectedIndex == 0)
			{
				MessageBox.Show("Please select a shop", "No Shop Selected", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return false;
			}
			if (DateTime.Compare(dtpDeleteUpTo.Value.Date, DateAndTime.Now.Date) > 0)
			{
				dtpDeleteUpTo.Focus();
				throw new Exception("To Date can not be greater than current Date");
			}
			if (chkSTR.Checked && !funValidateOpenSTRs())
			{
				return false;
			}
			if (optSelectedShops.Checked)
			{
				if (!funValidatePhysicalAudit())
				{
					return false;
				}
			}
			else if (funValidatePhysicalAudit())
			{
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

	private bool DeleteSTR()
	{
		string empty = string.Empty;
		DALReports dALReports = new DALReports();
		string text = "0";
		int num = 0;
		bool result;
		try
		{
			int num2 = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
			empty = "select isnull(max(str_id),0) From tblStrs WHERE (receive_date<='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "' ) AND (str_status = 'Close') and (dispatch_shop_id=" + Conversions.ToString(num2) + " or receive_shop_id=" + Conversions.ToString(num2) + " )";
			num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
			Application.DoEvents();
			lblprgtext.Text = "Drop Table STR Master Shop Data";
			empty = "Truncate table tblStrMasterShopData";
			dALReports.ExecuteQuery(empty);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			lblprgtext.Text = "Drop Table STR Master Product Shop Data";
			empty = "truncate table tblStrMasterProductShopData";
			dALReports.ExecuteQuery(empty);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			empty = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[tblStrMasterProductData]') and OBJECTPROPERTY(id, N'IsUserTable') = 1) ";
			lblprgtext.Text = "Drop Table STR Master Product Data";
			empty += "  truncate table tblStrMasterProductData";
			dALReports.ExecuteQuery(empty);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			lblprgtext.Text = "Deleting Data from STR Adjustment";
			Application.DoEvents();
			Application.DoEvents();
			lblprgtext.Text = "Deleting Data from STR Items";
			empty = "DELETE FROM tblStrItems WHERE (str_id IN (SELECT DISTINCT str_id FROM tblStrs";
			empty = empty + " WHERE (receive_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (str_status = 'Close')";
			if (num2 != 0)
			{
				empty = empty + " AND ((dispatch_shop_id = " + Conversions.ToString(num2) + ") OR (receive_shop_id = " + Conversions.ToString(num2) + ")) ";
			}
			if (num != 0)
			{
				empty = empty + " and str_id <> " + Conversions.ToString(num) + " ";
			}
			empty += " ))";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("STR", empty.Replace("'", "''"), num2);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			lblprgtext.Text = "Deleting from STR MASTER";
			empty = "DELETE strM From tblStrMaster strM inner join tblstrs on tblstrs.str_master_id=strM.str_master_id  WHERE (tblstrs.receive_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (tblstrs.str_status = 'Close')";
			if (num2 != 0)
			{
				empty = empty + " AND ((tblstrs.dispatch_shop_id = " + Conversions.ToString(num2) + ") OR (tblstrs.receive_shop_id = " + Conversions.ToString(num2) + "))";
			}
			if (num != 0)
			{
				empty = empty + "And tblstrs.str_id <> " + Conversions.ToString(num) + "";
			}
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("STR", empty.Replace("'", "''"), num2);
			Application.DoEvents();
			Application.DoEvents();
			lblprgtext.Text = "Deleting Data from STR";
			empty = "DELETE From tblStrs WHERE (receive_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (str_status = 'Close')";
			if (num2 != 0)
			{
				empty = empty + " AND ((dispatch_shop_id = " + Conversions.ToString(num2) + ") OR (receive_shop_id = " + Conversions.ToString(num2) + "))";
			}
			if (num != 0)
			{
				empty = empty + "And str_id <> " + Conversions.ToString(num) + "";
			}
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("STR", empty.Replace("'", "''"), num2);
			Application.DoEvents();
			Application.DoEvents();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
		return result;
	}

	private bool DeleteSTRShopWise(int ShopId)
	{
		string empty = string.Empty;
		DALReports dALReports = new DALReports();
		string text = "0";
		int num = 0;
		bool result;
		try
		{
			empty = "select isnull(max(str_id),0) From tblStrs WHERE (receive_date<='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "' ) AND (str_status = 'Close') and (receive_shop_id=" + Conversions.ToString(ShopId) + " )";
			num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
			Application.DoEvents();
			lblprgtext.Text = "Deleting data of STR Master Shop Data";
			empty = "truncate table tblStrMasterShopData";
			dALReports.ExecuteQuery(empty);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			lblprgtext.Text = "Delete Data From STR Master Product Shop Data";
			empty = "truncate table tblStrMasterProductShopData";
			dALReports.ExecuteQuery(empty);
			Application.DoEvents();
			Application.DoEvents();
			empty = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[tblStrMasterProductData]') and OBJECTPROPERTY(id, N'IsUserTable') = 1) ";
			lblprgtext.Text = "Drop Table STR Master Product Data";
			empty += " Truncate table tblStrMasterProductData";
			dALReports.ExecuteQuery(empty);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			dALReports.ExecuteQuery(empty);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			lblprgtext.Text = "Deleting Data from STR Items";
			empty = "DELETE FROM tblStrItems WHERE (str_id IN (SELECT DISTINCT str_id FROM tblStrs";
			empty = empty + " WHERE (receive_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (str_status = 'Close')";
			if (ShopId != 0)
			{
				empty = empty + " AND ((dispatch_shop_id = " + Conversions.ToString(ShopId) + ") OR (receive_shop_id = " + Conversions.ToString(ShopId) + "))";
			}
			if (num != 0)
			{
				empty = empty + "and str_id <> " + Conversions.ToString(num) + "";
			}
			empty += " ))";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("STR", empty.Replace("'", "''"), ShopId);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			lblprgtext.Text = "Deleting from STR MASTER";
			empty = "DELETE strM From tblStrMaster strM inner join tblstrs on tblstrs.str_master_id =strM.str_master_id WHERE (tblstrs.receive_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (tblstrs.str_status = 'Close')";
			if (ShopId != 0)
			{
				empty = empty + " AND ((tblstrs.receive_shop_id = " + Conversions.ToString(ShopId) + "))";
			}
			if (num != 0)
			{
				empty = empty + "and tblstrs.str_id <> " + Conversions.ToString(num) + "";
			}
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("STR", empty.Replace("'", "''"), ShopId);
			Application.DoEvents();
			Application.DoEvents();
			lblprgtext.Text = "Deleting Data from STR";
			empty = "DELETE From tblStrs WHERE (receive_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (str_status = 'Close')";
			if (ShopId != 0)
			{
				empty = empty + " AND ((receive_shop_id = " + Conversions.ToString(ShopId) + "))";
			}
			if (num != 0)
			{
				empty = empty + "and str_id <> " + Conversions.ToString(num) + "";
			}
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("STR", empty.Replace("'", "''"), ShopId);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
		return result;
	}

	private bool DeletePhysicalAudit()
	{
		DALReports dALReports = new DALReports();
		bool result;
		try
		{
			int num = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
			Application.DoEvents();
			string commandText = "Select isnull(Max(PCheck_Id),0) as [PhyAud ID] FROM tblPhysicalInventoryChecks   WHERE (check_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (shop_id =" + Conversions.ToString(num) + ")";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			long num2 = default(long);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					num2 = Conversions.ToLong(sqlDataReader["PhyAud ID"]);
					Application.DoEvents();
				}
			}
			commandText = "Select ISNULL(max(pcheck_items_id),0) as [PAudDtl ID] from tblPhysicalInventoryItems where Shop_id=" + Conversions.ToString(num) + " and Pcheck_id=" + Conversions.ToString(num2) + "";
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			long num3 = default(long);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					num3 = Conversions.ToLong(sqlDataReader["PAudDtl ID"]);
					Application.DoEvents();
				}
			}
			Application.DoEvents();
			commandText = "Delete from tblPhysicalInventoryItems   where  pcheck_items_id <= " + Conversions.ToString(num3) + " And Shop_id = " + Conversions.ToString(num) + "";
			dALReports.ExecuteQuery(commandText);
			CreateDataDeletionLog("Physical Audit", commandText.Replace("'", "''"), num);
			Application.DoEvents();
			commandText = "Delete FROM tblPhysicalInventoryChecks  WHERE (check_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (shop_id = " + Conversions.ToString(num) + ")";
			dALReports.ExecuteQuery(commandText);
			CreateDataDeletionLog("Physical Audit", commandText.Replace("'", "''"), num);
			Application.DoEvents();
			commandText = "DELETE FROM tblShopWastageDetails WHERE (Dated <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (shop_id = " + Conversions.ToString(num) + ")";
			dALReports.ExecuteQuery(commandText);
			CreateDataDeletionLog("Physical Audit", commandText.Replace("'", "''"), num);
			Application.DoEvents();
			Application.DoEvents();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool DeletePhysicalAuditShopWise(int ShopID)
	{
		DALReports dALReports = new DALReports();
		bool result;
		try
		{
			Application.DoEvents();
			string commandText = "Select isnull(Max(PCheck_Id),0) as [PhyAud ID] FROM tblPhysicalInventoryChecks   WHERE (check_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (shop_id =" + Conversions.ToString(ShopID) + ")";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			long num = default(long);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					num = Conversions.ToLong(sqlDataReader["PhyAud ID"]);
					Application.DoEvents();
				}
			}
			commandText = "Select ISNULL(max(pcheck_items_id),0) as [PAudDtl ID] from tblPhysicalInventoryItems where Shop_id=" + Conversions.ToString(ShopID) + " and Pcheck_id=" + Conversions.ToString(num) + "";
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			long num2 = default(long);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					num2 = Conversions.ToLong(sqlDataReader["PAudDtl ID"]);
					Application.DoEvents();
				}
			}
			Application.DoEvents();
			commandText = "Delete from tblPhysicalInventoryItems   where  pcheck_items_id <= " + Conversions.ToString(num2) + " And Shop_id = " + Conversions.ToString(ShopID) + "";
			dALReports.ExecuteQuery(commandText);
			CreateDataDeletionLog("Physical Audit", commandText.Replace("'", "''"), ShopID);
			Application.DoEvents();
			commandText = "Delete FROM tblPhysicalInventoryChecks  WHERE (check_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (shop_id = " + Conversions.ToString(ShopID) + ")";
			dALReports.ExecuteQuery(commandText);
			CreateDataDeletionLog("Physical Audit", commandText.Replace("'", "''"), ShopID);
			Application.DoEvents();
			commandText = "DELETE FROM tblShopWastageDetails WHERE (Dated <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (shop_id = " + Conversions.ToString(ShopID) + ")";
			dALReports.ExecuteQuery(commandText);
			CreateDataDeletionLog("Physical Audit", commandText.Replace("'", "''"), ShopID);
			Application.DoEvents();
			Application.DoEvents();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool funValidatePhysicalAudit()
	{
		bool flag = false;
		string text = string.Empty;
		string text2 = string.Empty;
		try
		{
			int num;
			DataTable dataTable;
			string text3;
			if (optSelectedShops.Checked)
			{
				num = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
				text3 = "SELECT shop_id [Shop ID], shop_name [Shop Name] From tblDefShops";
				if (num != 0)
				{
					text3 = text3 + " WHERE shop_id = " + Conversions.ToString(num);
				}
				text3 += " ORDER BY sort_order, shop_name";
				dataTable = new DALReports().GetDataTable(text3);
				foreach (DataRow row in dataTable.Rows)
				{
					text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT pcheck_id  From tblPhysicalInventoryChecks WHERE shop_id = ", row["Shop ID"]), " AND check_date <= '"), Strings.Format(dtpDeleteUpTo.Value, "yyyy-MM-dd")), "' AND status = 'Close'"));
					DataTable dataTable2 = new DALReports().GetDataTable(text3);
					if (dataTable2.Rows.Count == 0)
					{
						flag = true;
						if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
						{
							text = "**********************************************************\r\n";
							text = text + "File Generated by LS Utilities on " + Conversions.ToString(DateAndTime.Now) + " that contains shop(s) having no physical audit before given till date.\r\n";
							text += "**********************************************************\r\n";
							text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "[", row["Shop Name"]), "]"), "\r\n"));
						}
						else
						{
							text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "[", row["Shop Name"]), "]"), "\r\n"));
						}
						text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text2, row["Shop ID"]), ","));
					}
				}
				text += "**********************************************************\r\n";
				text = text + "Please Implement Physical Audit of above mentioned Shops before " + Conversions.ToString(dtpDeleteUpTo.Value.Date) + "\r\n";
				text += "**********************************************************";
				if (flag)
				{
					MessageBox.Show("Shop(s) Physical Audit is not found after till date. Please implement at least one physical audit.", "No Physical Audit exist", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					funWriteToFile(text, "AuditMissing.txt", blnOpenFile: true);
					return false;
				}
				return true;
			}
			strSkippedShopsIDs = string.Empty;
			num = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
			text3 = "SELECT shop_id [Shop ID], shop_name [Shop Name] From tblDefShops";
			if (num != 0)
			{
				text3 = text3 + " WHERE shop_id = " + Conversions.ToString(num);
			}
			text3 += " ORDER BY sort_order, shop_name";
			dataTable = new DALReports().GetDataTable(text3);
			foreach (DataRow row2 in dataTable.Rows)
			{
				text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT pcheck_id  From tblPhysicalInventoryChecks WHERE shop_id = ", row2["Shop ID"]), " AND check_date <= '"), Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd")), "' AND status = 'Close'"));
				DataTable dataTable3 = new DALReports().GetDataTable(text3);
				if (dataTable3.Rows.Count == 0)
				{
					flag = true;
					if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
					{
						text = "**********************************************************\r\n";
						text += "Following shops doesn't contains physical audit before given till date and so theire relevant data can't be deleted\r\n";
						text += "**********************************************************\r\n";
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "[", row2["Shop Name"]), "]"), "\r\n"));
					}
					else
					{
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "[", row2["Shop Name"]), "]"), "\r\n"));
					}
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text2, row2["Shop ID"]), ","));
				}
			}
			if (flag)
			{
				strSkipedShops = text;
				strSkippedShopsIDs = Strings.Left(text2, checked(text2.Length - 1));
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			DataTable dataTable = null;
		}
	}

	private bool funValidateOpenSTRs()
	{
		bool flag = false;
		string text = string.Empty;
		try
		{
			int num = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
			string text2 = "SELECT shop_id [Shop ID], shop_name [Shop Name] From tblDefShops";
			if (num != 0)
			{
				text2 = text2 + " WHERE shop_id = " + Conversions.ToString(num);
			}
			text2 += " ORDER BY sort_order, shop_name";
			DataTable dataTable = new DALReports().GetDataTable(text2);
			foreach (DataRow row in dataTable.Rows)
			{
				text2 = "SELECT tblStrs.str_master_id, tblStrs.str_number, tblStrs.str_status, tblStrs.issue_date, tblDefDispatchShops.shop_name AS DispatchShop, tblDefReceiveShops.shop_name AS ReceiveShop";
				text2 += " FROM tblStrs LEFT OUTER JOIN tblDefShops tblDefDispatchShops ON tblStrs.receive_shop_id = tblDefDispatchShops.shop_id LEFT OUTER JOIN tblDefShops tblDefReceiveShops ON tblStrs.dispatch_shop_id = tblDefReceiveShops.shop_id";
				text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(text2 + " WHERE (tblStrs.str_status = 'Open') AND (tblStrs.issue_date <= '", Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd")), "') AND ((tblStrs.dispatch_shop_id = "), row["Shop ID"]), ") OR (tblStrs.receive_shop_id = "), row["Shop ID"]), "))"));
				text2 += " ORDER BY tblStrs.issue_date DESC";
				DataTable dataTable2 = new DALReports().GetDataTable(text2);
				if (dataTable2.Rows.Count <= 0)
				{
					continue;
				}
				flag = true;
				foreach (DataRow row2 in dataTable2.Rows)
				{
					if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
					{
						text = "**********************************************************\r\n";
						text = text + "File Generated by LS Utilities on " + Conversions.ToString(DateAndTime.Now) + " that contains Open STR's detail.\r\n";
						text += "**********************************************************\r\n";
						text += "[Shop Name]\t[STR Master]\t[STR No]\t[Issue Date]\r\n";
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "[", row["Shop Name"]), "]"), '\t'), "["), row2["str_master_id"]), "]"), '\t'), "["), row2["str_number"]), "]"), '\t'), "["), row2["issue_date"]), "]"), "\r\n"));
					}
					else
					{
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "[", row["Shop Name"]), "]"), '\t'), "["), row2["str_master_id"]), "]"), '\t'), "["), row2["str_number"]), "]"), '\t'), "["), row2["issue_date"]), "]"), "\r\n"));
					}
				}
			}
			text += "**********************************************************";
			if (flag)
			{
				MessageBox.Show("Some open STRs are found before the till date. Please delete them first", "Open STR exist", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				funWriteToFile(text, "OpenSTRs.txt", blnOpenFile: true);
				return false;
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

	private bool funValidateAccountClosing()
	{
		bool flag = false;
		string empty = string.Empty;
		try
		{
			int num = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
			string text = "SELECT shop_id [Shop ID], shop_name [Shop Name] From tblDefShops";
			if (num != 0)
			{
				text = text + " WHERE shop_id = " + Conversions.ToString(num);
			}
			text += " ORDER BY sort_order, shop_name";
			DataTable dataTable = new DALReports().GetDataTable(text);
			empty = "";
			foreach (DataRow row in dataTable.Rows)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT shop_open_balance_id From TblDefShopOpenBalance WHERE (shop_id = ", row["Shop ID"]), ") AND (Dated > '"), Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd")), "')"));
				DataTable dataTable2 = new DALReports().GetDataTable(text);
				if (dataTable2.Rows.Count == 0)
				{
					flag = true;
					empty = ((Operators.CompareString(empty, "", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(empty + ",", row["Shop Name"])) : Conversions.ToString(row["Shop Name"]));
				}
			}
			if (flag)
			{
				if (MessageBox.Show("Shop Closing of " + empty + " not found after till Date,Are you sure to continue", "Shop Closing Missing", MessageBoxButtons.YesNo) == DialogResult.No)
				{
					return false;
				}
				return true;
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

	private bool DeleteSale()
	{
		DALReports dALReports = new DALReports();
		SaleIDlist = string.Empty;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result;
		try
		{
			int num = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
			Application.DoEvents();
			string commandText = "Select top(5) sale_id from TblSales where  Sale_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' AND shop_id = " + Conversions.ToString(num) + " order by sale_id desc";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					if ((object)SaleIDlist == string.Empty)
					{
						if (sqlDataReader["sale_id"] != null)
						{
							SaleIDlist = Conversions.ToString(sqlDataReader["sale_id"]);
						}
					}
					else if (sqlDataReader["sale_id"] != null)
					{
						SaleIDlist = Conversions.ToString(Operators.ConcatenateObject(SaleIDlist + ",", sqlDataReader["sale_id"]));
					}
				}
			}
			if ((object)SaleIDlist != string.Empty)
			{
				commandText = "select distinct TblSales.member_id from TblSales inner join tblmemberinfo on tblsales.member_id=tblmemberinfo.member_id and tblsales.membershopID=tblmemberinfo.shop_id  where  Sale_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' AND TblSales.shop_id = " + Conversions.ToString(num) + " and tblsales.membershopid=" + Conversions.ToString(num) + "   and (not tblsales.sale_id in (" + SaleIDlist + ")) and allow_credit=1";
				DataTable dataTable = new DALReports().GetDataTable(commandText);
				commandText = "delete sl from tblsaleslineitems  sl inner join  (SELECT     sale_line_item_id,tblSalesLineItems.shop_id FROM         tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE     ((Not tblSalesLineItems.sale_id IN (" + SaleIDlist + ")) and tblSalesLineItems.shop_id=" + Conversions.ToString(num) + "  And Sale_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' )) as s on sl.sale_line_item_id=s.sale_line_item_id and sl.Shop_id=s.shop_id and sl.shop_id=" + Conversions.ToString(num) + "";
				dALReports.ExecuteQuery(commandText);
				CreateDataDeletionLog("Sale", commandText.Replace("'", "''"), num);
				commandText = "delete from TblSales where  Sale_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' AND shop_id = " + Conversions.ToString(num) + "   and (not tblsales.sale_id in (" + SaleIDlist + "))";
				dALReports.ExecuteQuery(commandText);
				CreateDataDeletionLog("Sale", commandText.Replace("'", "''"), num);
			}
			sqlTransaction.Commit();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool DeleteSaleShopWise(int ShopID)
	{
		DALReports dALReports = new DALReports();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result;
		try
		{
			Application.DoEvents();
			SaleIDlist = string.Empty;
			string commandText = "Select top(5) sale_id from TblSales where  Sale_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' AND shop_id = " + Conversions.ToString(ShopID) + " order by sale_id desc";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					if ((object)SaleIDlist == string.Empty)
					{
						if (sqlDataReader["sale_id"] != null)
						{
							SaleIDlist = Conversions.ToString(sqlDataReader["sale_id"]);
						}
					}
					else if (sqlDataReader["sale_id"] != null)
					{
						SaleIDlist = Conversions.ToString(Operators.ConcatenateObject(SaleIDlist + ",", sqlDataReader["sale_id"]));
					}
				}
			}
			if ((object)SaleIDlist != string.Empty)
			{
				commandText = "select distinct TblSales.member_id from TblSales inner join tblmemberinfo on tblsales.member_id=tblmemberinfo.member_id and tblsales.membershopID=tblmemberinfo.shop_id  where  Sale_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' AND TblSales.shop_id = " + Conversions.ToString(ShopID) + " and tblsales.membershopid=" + Conversions.ToString(ShopID) + "  and (not tblsales.sale_id in (" + SaleIDlist + ")) and allow_credit=1";
				DataTable dataTable = new DALReports().GetDataTable(commandText);
				commandText = "delete sl from tblsaleslineitems  sl inner join  (SELECT     sale_line_item_id,tblSalesLineItems.shop_id FROM         tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE     ((Not tblSalesLineItems.sale_id IN (" + SaleIDlist + ")) and tblSalesLineItems.shop_id=" + Conversions.ToString(ShopID) + "  And Sale_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' )) as s on sl.sale_line_item_id=s.sale_line_item_id and sl.Shop_id=s.shop_id and sl.shop_id=" + Conversions.ToString(ShopID) + "";
				dALReports.ExecuteQuery(commandText);
				CreateDataDeletionLog("Sale", commandText.Replace("'", "''"), ShopID);
				commandText = "delete from TblSales where  Sale_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' AND shop_id = " + Conversions.ToString(ShopID) + "   and (not tblsales.sale_id in (" + SaleIDlist + "))";
				dALReports.ExecuteQuery(commandText);
				CreateDataDeletionLog("Sale", commandText.Replace("'", "''"), ShopID);
			}
			sqlTransaction.Commit();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool DeleteShopProductInventory()
	{
		DALReports dALReports = new DALReports();
		bool result;
		try
		{
			int num = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
			lblprgtext.Text = "Deleting data from Shop Product Inventory";
			Application.DoEvents();
			string text = "Delete a from tblShopProductInventory a inner join  (SELECT TOP 100 PERCENT tblShopProductInventory.shop_inventory_id, tblShopProductInventory.shop_id  FROM  tblShopProductInventory INNER JOIN tblProductItem ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE  (tblDefProducts.Creation_Date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (tblShopProductInventory.quantity = 0)  ) b on a.shop_inventory_id = b.shop_inventory_id and a.shop_id = b.shop_ID";
			if (num != 0)
			{
				text = text + " AND a.shop_id = " + Conversions.ToString(num);
			}
			dALReports.ExecuteQuery(text);
			Application.DoEvents();
			Application.DoEvents();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool DeleteShopProductInventoryShopWise(int ShopId)
	{
		DALReports dALReports = new DALReports();
		bool result;
		try
		{
			lblprgtext.Text = "Deleting data from Shop Product Inventory";
			Application.DoEvents();
			string text = "Delete a from tblShopProductInventory a inner join  (SELECT TOP 100 PERCENT tblShopProductInventory.shop_inventory_id, tblShopProductInventory.shop_id  FROM  tblShopProductInventory INNER JOIN tblProductItem ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE  (tblDefProducts.Creation_Date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (tblShopProductInventory.quantity = 0)  ) b on a.shop_inventory_id = b.shop_inventory_id and a.shop_id = b.shop_ID";
			text = text + " AND a.shop_id = " + Conversions.ToString(ShopId);
			dALReports.ExecuteQuery(text);
			Application.DoEvents();
			Application.DoEvents();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool UpdateBizStartDate(DateTime dtpBizStartDate)
	{
		DALReports dALReports = new DALReports();
		try
		{
			Application.DoEvents();
			lblprgtext.Text = "Updating Bussiness Start Date";
			string strSql = "update tblRCMSConfiguration set  Config_value='" + Strings.Format(dtpBizStartDate, "yyyy-MM-dd") + "' Where config_No=19";
			dALReports.ExecuteQuery(strSql);
			Application.DoEvents();
			Application.DoEvents();
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool funWriteToFile(string strData, string strFileName, bool blnOpenFile)
	{
		try
		{
			string text = Application.StartupPath + "\\" + strFileName;
			FileInfo fileInfo = new FileInfo(text);
			if (fileInfo.Exists)
			{
				fileInfo.Delete();
			}
			if (!fileInfo.Exists)
			{
				fileInfo.Create();
			}
			File.WriteAllText(text, strData);
			Process.Start(text);
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			FileInfo fileInfo = null;
		}
	}

	private DateTime DeleteDataUpto(int ShopID)
	{
		try
		{
			string commandText = "SELECT max(check_date) as LastPAuditDate From tblPhysicalInventoryChecks Where shop_id =" + Conversions.ToString(ShopID) + " and Check_Date<='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MM-dd") + "'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			Application.DoEvents();
			DateTime dateTime = default(DateTime);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					dateTime = Conversions.ToDate(sqlDataReader["LastPAuditDate"].ToString());
				}
			}
			return dateTime.AddDays(-1.0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillShops(string condition = "")
	{
		try
		{
			cboShops.DataSource = null;
			string strSql = default(string);
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				strSql = ((!OptReplicated.Checked) ? "SELECT '[' + shop_code + ']   ' + shop_name AS [Shop Name], shop_id  as [Shop ID] From tblDefShops where isreplecatedshop=0 ORDER BY sort_order, shop_code" : "SELECT '[' + shop_code + ']   ' + shop_name AS [Shop Name], shop_id  as [Shop ID] From tblDefShops where isreplecatedshop=1 ORDER BY sort_order, shop_code");
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				strSql = "SELECT '[' + shop_code + ']   ' + shop_name AS [Shop Name], shop_id  as [Shop ID] From tblDefShops where shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ORDER BY sort_order, shop_code";
			}
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			DataRow dataRow = dataTable.NewRow();
			dataRow["Shop ID"] = 0;
			dataRow["Shop Name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			cboShops.ValueMember = "Shop ID";
			cboShops.DisplayMember = "Shop Name";
			cboShops.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void DeleteSingleShopData()
	{
		string empty = string.Empty;
		string text = string.Empty;
		DALReports dALReports = new DALReports();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DateTime value = default(DateTime);
		try
		{
			if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
			{
				text = "**********************************************************\r\n";
				text = text + "File Generated by LS Utilities on " + Conversions.ToString(DateAndTime.Now) + " showing log of Deletion process\r\n";
				text += "**********************************************************\r\n";
			}
			value = dtpDeleteUpTo.Value;
			int num = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
			if (!IsShopvalidForDel(num))
			{
				string text2 = string.Empty;
				if (OptNonReplicated.Checked)
				{
					text2 = "Non Replicated";
				}
				else if (OptReplicated.Checked)
				{
					text2 = "Replicated";
				}
				MessageBox.Show("Selected shop is not " + text2 + " Shop", "No Deletion", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("Deletion is in progress.....");
			dtpDeleteUpTo.Value = DeleteDataUpto(num);
			ShopStartTime = DateTime.Now;
			ShopTimer.Start();
			lblCurrShop.Text = cboShops.Text;
			lblLastTrans.Text = lblCurrTrans.Text;
			lblLastTransTime.Text = lblTransTime.Text;
			StartTime = DateTime.Now;
			TransTimer.Start();
			lblCurrTrans.Text = "Sale";
			lblprgtext.Text = "Delete Sale";
			if (chkDeleteSale.Checked)
			{
				empty = "select min(sale_date) saleDate from ( Select top(5) sale_date from TblSales where  Sale_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' AND shop_id = " + Conversions.ToString(num) + " order by sale_id desc ) sales";
				DataTable dataTable = new DALReports().GetDataTable(empty);
				DateTime dateTime = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])), Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59"), RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])));
				SqlConnection sqlConnection2 = new SqlConnection(SQLHelper.CON_STR);
				empty = "select member_id,member_no,shop_id from tblMemberInfo where shop_id=" + Conversions.ToString(num) + "";
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(empty.ToString());
				if (dataTable2.Rows.Count > 0)
				{
					foreach (DataRow row in dataTable2.Rows)
					{
						if (row["member_id"] != null)
						{
							SqlParameter[] commandParameters = new SqlParameter[6]
							{
								SQLHelper.CreateParameter("@ShopId", SqlDbType.Int, RuntimeHelpers.GetObjectValue(row["shop_id"])),
								SQLHelper.CreateParameter("@MemberNO", SqlDbType.Int, RuntimeHelpers.GetObjectValue(row["member_no"])),
								SQLHelper.CreateParameter("@MemberId", SqlDbType.Int, RuntimeHelpers.GetObjectValue(row["member_id"])),
								SQLHelper.CreateParameter("@TransDate", SqlDbType.DateTime, Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59")),
								SQLHelper.CreateParameter("@Type", SqlDbType.VarChar, "Member"),
								SQLHelper.CreateParameter("@SaleDate", SqlDbType.DateTime, Strings.Format(dateTime, "yyyy-MMM-dd 23:59:59"))
							};
							SQLHelper.ExecuteNonQuery(sqlConnection2.ConnectionString, CommandType.StoredProcedure, "sp_InsertCustomerOpeningBalance", commandParameters);
						}
					}
				}
				DeleteSale();
				StartTime = DateTime.Now;
				TransTimer.Start();
				lblCurrTrans.Text = "Account transaction";
				lblprgtext.Text = "Deleting Data from Accounts Transaction";
				Application.DoEvents();
				empty = "DELETE FROM tblAccountTransactions WHERE ";
				empty = ((Operators.CompareString(SaleIDlist, string.Empty, TextCompare: false) == 0) ? (empty + " (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num) + ") and (Not sale_id is NULL  )") : (empty + " (not sale_id in(" + SaleIDlist + ") And (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num) + ") and (Not sale_id is NULL  ))"));
				dALReports.ExecuteQuery(empty);
				CreateDataDeletionLog("Sale", empty.Replace("'", "''"), num);
				TransTimer.Stop();
				Application.DoEvents();
			}
			TransTimer.Stop();
			StartTime = DateTime.Now;
			TransTimer.Start();
			lblCurrTrans.Text = "Account transaction";
			lblprgtext.Text = "Deleting Data from Accounts Transaction";
			Application.DoEvents();
			empty = "DELETE FROM tblAccountTransactions WHERE (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num) + ") and transaction_entity is null and comments <> 'Gift Card Sale(Cash)'  and (sale_id is NULL or sale_id=0)";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("Sale Ex", empty.Replace("'", "''"), num);
			TransTimer.Stop();
			Application.DoEvents();
			StartTime = DateTime.Now;
			TransTimer.Start();
			lblCurrTrans.Text = "Account transaction";
			lblprgtext.Text = "Deleting Data from Accounts Transaction";
			Application.DoEvents();
			empty = "select isnull(max(member_receipt_id),0) as MaxMemID from tblMemberreceipts where (transaction_date < = '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' ) and (shop_id=" + Conversions.ToString(num) + ") ";
			MaxMemAccountID = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
			empty = "DELETE FROM tblAccountTransactions WHERE (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num) + ") and ( Entity_id <> " + Conversions.ToString(MaxMemAccountID) + ") and (transaction_entity='Customer' or transaction_entity='Bank Cheque')  and (sale_id is NULL or sale_id=0)";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("Sale Customer", empty.Replace("'", "''"), num);
			TransTimer.Stop();
			Application.DoEvents();
			lblLastTrans.Text = lblCurrTrans.Text;
			lblLastTransTime.Text = lblTransTime.Text;
			StartTime = DateTime.Now;
			TransTimer.Start();
			lblCurrTrans.Text = "Exchange Requests";
			Application.DoEvents();
			lblprgtext.Text = "Deleting Data from Exchange Requests";
			empty = "DELETE tblExchangeRequestItems FROM tblExchangeRequestItems INNER JOIN tblExchangeRequests ON tblExchangeRequestItems.erf_id = tblExchangeRequests.erf_id AND";
			empty = empty + " tblExchangeRequestItems.shop_id = tblExchangeRequests.shop_id WHERE (tblExchangeRequests.issue_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "')";
			if (num != 0)
			{
				empty = empty + " AND tblExchangeRequestItems.shop_id = " + Conversions.ToString(num);
			}
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("Exchange Request", empty.Replace("'", "''"), num);
			Application.DoEvents();
			empty = "DELETE FROM tblExchangeRequests WHERE (issue_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "')";
			if (num != 0)
			{
				empty = empty + " AND tblExchangeRequests.shop_id  = " + Conversions.ToString(num);
			}
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("Exchange Request", empty.Replace("'", "''"), num);
			TransTimer.Stop();
			Application.DoEvents();
			lblLastTrans.Text = lblCurrTrans.Text;
			lblLastTransTime.Text = lblTransTime.Text;
			StartTime = DateTime.Now;
			TransTimer.Start();
			lblCurrTrans.Text = "Physical Audit";
			lblprgtext.Text = "Delete Data from Physical Audits and Wastage";
			bool flag = DeletePhysicalAudit();
			TransTimer.Stop();
			if (chkSTR.Checked)
			{
				lblLastTrans.Text = lblCurrTrans.Text;
				lblLastTransTime.Text = lblTransTime.Text;
				StartTime = DateTime.Now;
				TransTimer.Start();
				lblCurrTrans.Text = "STR";
				lblprgtext.Text = "Delete Data from STR";
				flag = DeleteSTR();
				TransTimer.Stop();
			}
			lblLastTrans.Text = lblCurrTrans.Text;
			lblLastTransTime.Text = lblTransTime.Text;
			StartTime = DateTime.Now;
			TransTimer.Start();
			lblCurrTrans.Text = "Discount";
			lblprgtext.Text = "Delete Discount";
			if (DelDiscount(num, dtpDeleteUpTo.Value))
			{
			}
			TransTimer.Stop();
			int num2 = 0;
			if (chkGRN.Checked)
			{
				lblLastTrans.Text = lblCurrTrans.Text;
				lblLastTransTime.Text = lblTransTime.Text;
				StartTime = DateTime.Now;
				TransTimer.Start();
				lblCurrTrans.Text = "GRN";
				lblprgtext.Text = "Delete GRN";
				if (DeleteGRN())
				{
				}
				if (DeletePurchaseReturn())
				{
				}
				empty = "select supp_account_id from tblsupplierAccounts where shop_Id=" + Conversions.ToString(num) + " and transaction_id=" + Conversions.ToString(Max_GRNID) + " and transaction_type='Purchase'";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
				empty = "DELETE FROM tblAccountTransactions WHERE ";
				empty = ((num2 == 0) ? (empty + " (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num) + ") and (Entity_id <> " + Conversions.ToString(num2) + ") and transaction_entity = 'Vendor Purchase' and (sale_id is NULL or sale_id=0)") : (empty + " ( (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num) + ") And (Entity_id <> " + Conversions.ToString(num2) + ") and transaction_entity = 'Vendor Purchase') and (sale_id is NULL or sale_id=0)"));
				TransTimer.Stop();
				dALReports.ExecuteQuery(empty);
				CreateDataDeletionLog("GRN", empty.Replace("'", "''"), num);
				lblLastTrans.Text = lblCurrTrans.Text;
				lblLastTransTime.Text = lblTransTime.Text;
				StartTime = DateTime.Now;
				TransTimer.Start();
				lblCurrTrans.Text = "Supplier Payments";
				lblprgtext.Text = "Delete Supplier Paymenst";
				empty = "delete from tblsupplierAccounts where (shop_id=" + Conversions.ToString(num) + ")and (tranaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') and (supp_account_id <> " + Conversions.ToString(num2) + ") and transaction_type='Purchase'";
				dALReports.ExecuteQuery(empty);
				CreateDataDeletionLog("GRN", empty.Replace("'", "''"), num);
				lblLastTrans.Text = lblCurrTrans.Text;
				lblLastTransTime.Text = lblTransTime.Text;
				StartTime = DateTime.Now;
				TransTimer.Start();
				lblCurrTrans.Text = "PO";
				lblprgtext.Text = "Delete PO";
				if (DeletePO())
				{
				}
				TransTimer.Stop();
			}
			lblLastTrans.Text = lblCurrTrans.Text;
			lblLastTransTime.Text = lblTransTime.Text;
			StartTime = DateTime.Now;
			lblLastTrans.Text = lblCurrTrans.Text;
			lblLastTransTime.Text = lblTransTime.Text;
			StartTime = DateTime.Now;
			TransTimer.Start();
			lblCurrTrans.Text = "Customer Receipts";
			lblprgtext.Text = "Delete Customer Receipts";
			lblLastTrans.Text = lblCurrTrans.Text;
			lblLastTransTime.Text = lblTransTime.Text;
			StartTime = DateTime.Now;
			lblLastTrans.Text = lblCurrTrans.Text;
			lblLastTransTime.Text = lblTransTime.Text;
			TransTimer.Stop();
			Application.DoEvents();
			if (chkDeleteSale.Checked)
			{
				lblLastTrans.Text = lblCurrTrans.Text;
				lblLastTransTime.Text = lblTransTime.Text;
				StartTime = DateTime.Now;
				TransTimer.Start();
				lblCurrTrans.Text = "Shop Closing";
				lblprgtext.Text = "Delete Shop Closing";
				DeleteShopClosingShopWise(num, dtpDeleteUpTo.Value);
				lblLastTrans.Text = lblCurrTrans.Text;
				lblLastTransTime.Text = lblTransTime.Text;
				StartTime = DateTime.Now;
				TransTimer.Start();
				lblCurrTrans.Text = "Pos Closing";
				lblprgtext.Text = "Delete Pos Closing";
				DeletePosClosingShopWise(num, dtpDeleteUpTo.Value);
			}
			lblLastShop.Text = lblCurrShop.Text;
			lblLastShopTime.Text = lblShopTime.Text;
			ShopTimer.Stop();
			lblprgtext.Text = "Deletion Completed Successfully";
			text = text + "Data of Shop " + cboShops.Text + " has been Deleted up to " + Conversions.ToString(dtpDeleteUpTo.Value);
			ModUtlGlobalFunctions.EndProgressBar();
			MessageBox.Show("Data Deleted Successfully", "Del Trans", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			funWriteToFile(text, "DelLog.txt", blnOpenFile: true);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			lblprgtext.Text = "Error occured in Deletion Process";
			ModUtlGlobalFunctions.EndProgressBar();
			throw ex2;
		}
		finally
		{
			dtpDeleteUpTo.Value = value;
			Cursor = Cursors.Default;
		}
	}

	private void DeleteShopClosingShopWise(int ShopID, DateTime DelDate)
	{
		DALReports dALReports = new DALReports();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Application.DoEvents();
			string text = " Select  Shopcashid from tblshopcashmanagement where  End_time Is NULL AND shopid = " + Conversions.ToString(ShopID) + "";
			int num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null))));
			text = " delete from tblshopcashmanagement  where (Shopcashid  not in(" + Conversions.ToString(num) + ") ) AND   End_time <= '" + Strings.Format(DelDate, "yyyy-MM-dd 23:59:59") + "' AND shopid = " + Conversions.ToString(ShopID) + "";
			dALReports.ExecuteQuery(text);
			CreateDataDeletionLog("Shop Closing", text.Replace("'", "''"), ShopID);
			text = " select Max(shop_open_balance_id) from  tblDefShopOpenBalance where shop_id= " + Conversions.ToString(ShopID) + " and dated<= '" + Strings.Format(DelDate, "yyyy-MM-dd 23:59:59") + "'";
			int num2 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null))));
			text = " Delete from tblDefShopOpenBalance where (shop_open_balance_id not in(" + Conversions.ToString(num2) + ") ) AND dated<= '" + Strings.Format(DelDate, "yyyy-MM-dd 23:59:59") + "' AND shop_id= " + Conversions.ToString(ShopID) + "";
			dALReports.ExecuteQuery(text);
			CreateDataDeletionLog("Shop Closing", text.Replace("'", "''"), ShopID);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
	}

	private void DeletePosClosingShopWise(int ShopID, DateTime DelDate)
	{
		DALReports dALReports = new DALReports();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Application.DoEvents();
			string text = " Select Max(PosCashManagementID) as POSCashManagementID,POSCode from tblPOSCashManagement where  POSDate <= '" + Strings.Format(DelDate, "yyyy-MM-dd 23:59:59") + "' AND ShopID = " + Conversions.ToString(ShopID) + " group by POSCode ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(text.ToString());
			string text2 = string.Empty;
			string text3 = string.Empty;
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					if (((object)text2 == string.Empty) & ((object)text3 == string.Empty))
					{
						if ((row["PosCashManagementID"] != null) & (row["POSCode"] != null))
						{
							text2 = Conversions.ToString(row["PosCashManagementID"]);
							text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("'", row["POSCode"]), "'"));
						}
					}
					else if ((row["PosCashManagementID"] != null) & (row["POSCode"] != null))
					{
						text2 = Conversions.ToString(Operators.ConcatenateObject(text2 + ",", row["PosCashManagementID"]));
						text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text3 + ",'", row["POSCode"]), "'"));
					}
				}
			}
			if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
			{
				text = " delete from tblPOSCashManagement  where (PosCashManagementID not in(" + text2 + ") ) AND   POSDate <= '" + Strings.Format(DelDate, "yyyy-MM-dd 23:59:59") + "' AND shopid = " + Conversions.ToString(ShopID) + "";
				dALReports.ExecuteQuery(text);
				CreateDataDeletionLog("POS Closing", text.Replace("'", "''"), ShopID);
				text = " delete from tblPOSCashManagementDetail where (PosCashManagementID not in(" + text2 + ")) AND ShopId= " + Conversions.ToString(ShopID) + " AND DetailDate<='" + Strings.Format(DelDate, "yyyy-MM-dd 23:59:59") + "'";
				dALReports.ExecuteQuery(text);
				CreateDataDeletionLog("POS Closing", text.Replace("'", "''"), ShopID);
			}
			text = " select Max(pos_open_balance_id)as pos_open_balance_id,pos_name  from  tblPosOpeningBalance where shop_id= " + Conversions.ToString(ShopID) + " and dated<= '" + Strings.Format(DelDate, "yyyy-MM-dd 23:59:59") + "' group by pos_name ";
			dataTable = new DAL.DALReports().GetDataTable(text.ToString());
			string text4 = string.Empty;
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row2 in dataTable.Rows)
				{
					if ((object)text4 == string.Empty)
					{
						if (row2["pos_open_balance_id"] != null)
						{
							text4 = Conversions.ToString(row2["pos_open_balance_id"]);
						}
					}
					else if (row2["pos_open_balance_id"] != null)
					{
						text4 = Conversions.ToString(Operators.ConcatenateObject(text4 + ",", row2["pos_open_balance_id"]));
					}
				}
			}
			if ((Operators.CompareString(text3, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(text4, string.Empty, TextCompare: false) != 0))
			{
				text = " Delete from tblPosOpeningBalance where (pos_open_balance_id not in(" + text4 + ") ) AND dated<= '" + Strings.Format(DelDate, "yyyy-MM-dd 23:59:59") + "' AND shop_id= " + Conversions.ToString(ShopID) + " AND Pos_name in( " + text3 + ")";
				dALReports.ExecuteQuery(text);
				CreateDataDeletionLog("POS Closing", text.Replace("'", "''"), ShopID);
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
	}

	private void DeletionShopWise()
	{
		string empty = string.Empty;
		string text = string.Empty;
		DateTime t = DateAndTime.Now.Date.AddYears(50);
		int num = 0;
		DALReports dALReports = new DALReports();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DateTime value = default(DateTime);
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Deletion is in progress.....");
			lblShopRef.Visible = true;
			if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
			{
				text = "**********************************************************\r\n";
				text = text + "File Generated by LS Utilities on " + Conversions.ToString(DateAndTime.Now) + " showing log of Deletion process\r\n";
				text += "**********************************************************\r\n";
			}
			value = dtpDeleteUpTo.Value;
			int num2 = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
			empty = "SELECT shop_id [Shop ID], shop_name [Shop Name] From tblDefShops";
			if (num2 != 0)
			{
				empty = empty + " WHERE shop_id = " + Conversions.ToString(num2);
			}
			else if (strSkippedShopsIDs.Length > 0)
			{
				empty = empty + " WHERE shop_id not in (" + strSkippedShopsIDs + ")";
			}
			lblprgtext.Text = "Deleting Data from Accounts Transaction";
			Application.DoEvents();
			empty += " ORDER BY sort_order, shop_name";
			DataTable dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				long num3 = 0L;
				long num4 = 0L;
				foreach (DataRow row in dataTable.Rows)
				{
					Application.DoEvents();
					if (!IsShopvalidForDel(Conversions.ToInteger(row["Shop ID"])))
					{
						string empty2 = string.Empty;
						if (OptNonReplicated.Checked)
						{
							empty2 = "Non Replicated";
						}
						else if (OptReplicated.Checked)
						{
							empty2 = "Replicated";
						}
						continue;
					}
					num = checked(num + 1);
					dtpDeleteUpTo.Value = DeleteDataUpto(Conversions.ToInteger(row["Shop ID"]));
					if (DateTime.Compare(t, dtpDeleteUpTo.Value) > 0)
					{
						t = dtpDeleteUpTo.Value;
					}
					ShopStartTime = DateTime.Now;
					ShopTimer.Start();
					lblCurrShop.Text = Conversions.ToString(row["Shop Name"]);
					num2 = Conversions.ToInteger(row["Shop ID"]);
					lblShopRef.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Deleting Data of '", row["Shop Name"]), "' & Shop up to "), dtpDeleteUpTo.Value));
					StartTime = DateTime.Now;
					TransTimer.Start();
					if (chkDeleteSale.Checked)
					{
						empty = "select min(sale_date) saleDate from ( Select top(5) sale_date from TblSales where  Sale_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' AND shop_id = " + Conversions.ToString(num2) + " order by sale_id desc ) sales";
						DataTable dataTable2 = new DALReports().GetDataTable(empty);
						DateTime dateTime = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0][0])), Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0][0]), "yyyy-MMM-dd 23:59:59")));
						SqlConnection sqlConnection2 = new SqlConnection(SQLHelper.CON_STR);
						empty = "select member_id,member_no,shop_id from tblMemberInfo where shop_id=" + Conversions.ToString(num2) + "";
						DataTable dataTable3 = new DAL.DALReports().GetDataTable(empty.ToString());
						if (dataTable3.Rows.Count > 0)
						{
							foreach (DataRow row2 in dataTable3.Rows)
							{
								if (row2["member_id"] != null)
								{
									SqlParameter[] commandParameters = new SqlParameter[6]
									{
										SQLHelper.CreateParameter("@ShopId", SqlDbType.Int, num2),
										SQLHelper.CreateParameter("@MemberNO", SqlDbType.Int, RuntimeHelpers.GetObjectValue(row2["member_no"])),
										SQLHelper.CreateParameter("@MemberId", SqlDbType.Int, RuntimeHelpers.GetObjectValue(row2["member_id"])),
										SQLHelper.CreateParameter("@TransDate", SqlDbType.DateTime, Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59")),
										SQLHelper.CreateParameter("@Type", SqlDbType.VarChar, "Member"),
										SQLHelper.CreateParameter("@SaleDate", SqlDbType.DateTime, Strings.Format(dateTime, "yyyy-MMM-dd 23:59:59"))
									};
									SQLHelper.ExecuteNonQuery(sqlConnection2.ConnectionString, CommandType.StoredProcedure, "sp_InsertCustomerOpeningBalance", commandParameters);
								}
							}
						}
						DeleteSaleShopWise(Conversions.ToInteger(row["Shop ID"]));
						lblprgtext.Text = "Deleting Data from Accounts Transaction";
						Application.DoEvents();
						empty = "DELETE FROM tblAccountTransactions WHERE ";
						empty = ((Operators.CompareString(SaleIDlist, string.Empty, TextCompare: false) == 0) ? (empty + " (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num2) + ") and (sale_id is NULL or sale_id=0)") : (empty + " (not sale_id in(" + SaleIDlist + ") And (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num2) + ") and (Not sale_id is NULL  ))"));
						dALReports.ExecuteQuery(empty);
						CreateDataDeletionLog("Sale", empty.Replace("'", "''"), num2);
						Application.DoEvents();
						Application.DoEvents();
						TransTimer.Stop();
					}
					StartTime = DateTime.Now;
					TransTimer.Start();
					lblCurrTrans.Text = "Account transaction";
					lblprgtext.Text = "Deleting Data from Accounts Transaction";
					Application.DoEvents();
					empty = "DELETE FROM tblAccountTransactions WHERE (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num2) + ") and transaction_entity is null and comments <> 'Gift Card Sale(Cash)' and (sale_id is NULL or sale_id=0)";
					dALReports.ExecuteQuery(empty);
					CreateDataDeletionLog("Sale Ex", empty.Replace("'", "''"), num2);
					TransTimer.Stop();
					Application.DoEvents();
					StartTime = DateTime.Now;
					TransTimer.Start();
					lblCurrTrans.Text = "Account transaction";
					lblprgtext.Text = "Deleting Data from Accounts Transaction";
					Application.DoEvents();
					empty = "select isnull(max(member_receipt_id),0) as MaxMemID from tblMemberreceipts where (transaction_date < = '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') and (shop_id=" + Conversions.ToString(num2) + ") ";
					MaxMemAccountID = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
					empty = "DELETE FROM tblAccountTransactions WHERE (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num2) + ") and  ( Entity_id <> " + Conversions.ToString(MaxMemAccountID) + ") and (transaction_entity='Customer' or transaction_entity='Bank Cheque') and (sale_id is NULL or sale_id=0)";
					dALReports.ExecuteQuery(empty);
					CreateDataDeletionLog("Sale Customer", empty.Replace("'", "''"), num2);
					TransTimer.Stop();
					Application.DoEvents();
					if (chkGRN.Checked)
					{
						if (DeletePurchaseReturn())
						{
						}
						DeleteGRN(num2);
						empty = "select supp_account_id from tblsupplierAccounts where shop_Id=" + Conversions.ToString(num2) + " and transaction_id=" + Conversions.ToString(Max_GRNID) + " and transaction_type='Purchase'";
						int num5 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
						empty = "DELETE FROM tblAccountTransactions WHERE ";
						empty = ((num5 == 0) ? (empty + " (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num2) + ") and (Entity_id <> " + Conversions.ToString(num5) + ") and transaction_entity = 'Vendor Purchase' and (sale_id=0)") : (empty + " ( (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num2) + ") And (Entity_id <> " + Conversions.ToString(num5) + ") and transaction_entity = 'Vendor Purchase') and (sale_id=0)"));
						TransTimer.Stop();
						dALReports.ExecuteQuery(empty);
						CreateDataDeletionLog("GRN", empty.Replace("'", "''"), num2);
						DeletePO(num2);
						empty = "delete from tblsupplierAccounts where (shop_id=" + Conversions.ToString(num2) + ") and (supp_account_id <> " + Conversions.ToString(num5) + ") and transaction_type='Purchase'";
						dALReports.ExecuteQuery(empty);
						CreateDataDeletionLog("GRN", empty.Replace("'", "''"), num2);
					}
					Application.DoEvents();
					lblLastTrans.Text = lblCurrTrans.Text;
					lblLastTransTime.Text = lblTransTime.Text;
					StartTime = DateTime.Now;
					TransTimer.Start();
					lblprgtext.Text = "Deleting Data from Exchange Requests";
					empty = "DELETE tblExchangeRequestItems FROM tblExchangeRequestItems INNER JOIN tblExchangeRequests ON tblExchangeRequestItems.erf_id = tblExchangeRequests.erf_id AND";
					empty = empty + " tblExchangeRequestItems.shop_id = tblExchangeRequests.shop_id WHERE (tblExchangeRequests.issue_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "')";
					empty = Conversions.ToString(Operators.ConcatenateObject(empty + " AND tblExchangeRequestItems.shop_id = ", row["Shop ID"]));
					dALReports.ExecuteQuery(empty);
					CreateDataDeletionLog("Exchange Request", empty.Replace("'", "''"), num2);
					Application.DoEvents();
					empty = "DELETE FROM tblExchangeRequests WHERE (issue_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "')";
					empty = Conversions.ToString(Operators.ConcatenateObject(empty + " AND tblExchangeRequests.shop_id  = ", row["Shop ID"]));
					dALReports.ExecuteQuery(empty);
					CreateDataDeletionLog("Exchange Request", empty.Replace("'", "''"), num2);
					Application.DoEvents();
					Application.DoEvents();
					TransTimer.Stop();
					Application.DoEvents();
					lblLastTrans.Text = lblCurrTrans.Text;
					lblLastTransTime.Text = lblTransTime.Text;
					StartTime = DateTime.Now;
					TransTimer.Start();
					lblprgtext.Text = "Delete Data from Physical Audits and Wastage";
					if (!DeletePhysicalAuditShopWise(Conversions.ToInteger(row["Shop ID"])))
					{
						return;
					}
					Application.DoEvents();
					TransTimer.Stop();
					Application.DoEvents();
					if (chkSTR.Checked)
					{
						lblLastTrans.Text = lblCurrTrans.Text;
						lblLastTransTime.Text = lblTransTime.Text;
						StartTime = DateTime.Now;
						TransTimer.Start();
						lblprgtext.Text = "Delete Data from STR";
						if (!DeleteSTRShopWise(Conversions.ToInteger(row["Shop ID"])))
						{
							return;
						}
						TransTimer.Stop();
					}
					Application.DoEvents();
					Application.DoEvents();
					lblLastTrans.Text = lblCurrTrans.Text;
					lblLastTransTime.Text = lblTransTime.Text;
					StartTime = DateTime.Now;
					TransTimer.Start();
					if (DelDiscount(Conversions.ToInteger(row["Shop ID"]), dtpDeleteUpTo.Value))
					{
					}
					Application.DoEvents();
					if (chkDeleteSale.Checked)
					{
						StartTime = DateTime.Now;
						TransTimer.Start();
						DeleteShopClosingShopWise(Conversions.ToInteger(row["Shop ID"]), dtpDeleteUpTo.Value);
						Application.DoEvents();
						TransTimer.Stop();
						StartTime = DateTime.Now;
						TransTimer.Start();
						DeletePosClosingShopWise(Conversions.ToInteger(row["Shop ID"]), dtpDeleteUpTo.Value);
						Application.DoEvents();
						TransTimer.Stop();
					}
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "Data of Shop '", row["Shop Name"]), "' has been Deleted up to "), dtpDeleteUpTo.Value), "\r\n"));
					dtpDeleteUpTo.Value = value;
					lblLastShop.Text = lblCurrShop.Text;
					lblLastShopTime.Text = lblShopTime.Text;
					ShopTimer.Stop();
				}
				if (num <= 0)
				{
				}
			}
			ModUtlGlobalFunctions.EndProgressBar();
			if (num > 0)
			{
				lblprgtext.Text = "Deletion Completed Successfully";
				MessageBox.Show("Data Deleted Successfully", "Del Trans", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				funWriteToFile(text + strSkipedShops, "DelLog.txt", blnOpenFile: true);
			}
			else
			{
				MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject("There is no ", Interaction.IIf(OptReplicated.Checked, "Replicated Shop", "Non Replicated Shop"))));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			lblprgtext.Text = "Error occured in Deletion Process";
			ModUtlGlobalFunctions.EndProgressBar();
			throw ex2;
		}
		finally
		{
			lblShopRef.Visible = false;
			dtpDeleteUpTo.Value = value;
			Cursor = Cursors.Default;
		}
	}

	private bool DelDiscount(int ShopId, DateTime DelDate)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		DALReports dALReports = new DALReports();
		try
		{
			empty = "Delete from tblDefDiscountShops  where discount_id in (Select discount_id  from tblDefDiscounts where discount_end_date<='" + Strings.Format(DelDate, "dd/MMM/yyyy") + "')";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("Discount", empty.Replace("'", "''"), ShopId);
			Application.DoEvents();
			empty = "Delete from tblDefDiscountProducts where discount_id in (Select discount_id  from tblDefDiscounts where discount_end_date<='" + Strings.Format(DelDate, "dd/MMM/yyyy") + "')";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("Discount", empty.Replace("'", "''"), ShopId);
			Application.DoEvents();
			empty = "update tblSalesLineitems set discount_id=Null where discount_id in (Select discount_id from tblDefDiscounts where discount_end_date<='" + Strings.Format(DelDate, "dd/MMM/yyyy") + "')";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("Discount", empty.Replace("'", "''"), ShopId);
			Application.DoEvents();
			empty = "Delete from tblDefDiscounts where discount_end_date<='" + Strings.Format(DelDate, "dd/MMM/yyyy") + "'";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("Discount", empty.Replace("'", "''"), ShopId);
			Application.DoEvents();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool IsShopvalidForDel(int shopID)
	{
		DALReports dALReports = new DALReports();
		try
		{
			if (OptReplicatedNoReplicated.Checked)
			{
				return true;
			}
			if (OptReplicated.Checked)
			{
				string commandText = "Select IsReplecatedShop as Replicated from tblDefshops where Shop_ID=" + Conversions.ToString(shopID) + "";
				SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				while (sqlDataReader.Read())
				{
					if (Conversions.ToBoolean(sqlDataReader["Replicated"]))
					{
						return true;
					}
				}
			}
			else if (OptNonReplicated.Checked)
			{
				string commandText = "Select IsReplecatedShop as Replicated from tblDefshops where Shop_ID=" + Conversions.ToString(shopID) + "";
				SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				while (sqlDataReader2.Read())
				{
					if (!Conversions.ToBoolean(sqlDataReader2["Replicated"]))
					{
						return true;
					}
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GetShopWiseTransaction(string Condition)
	{
		string empty = string.Empty;
		DateTime t = DateAndTime.Now.Date.AddYears(50);
		int num = 0;
		DALReports dALReports = new DALReports();
		DateTime value = default(DateTime);
		try
		{
			Cursor = Cursors.WaitCursor;
			ModUtlGlobalFunctions.ShowProgressBar("Transaction calculation is in progress.....");
			grdAllRecords.DataSource = null;
			DataTable dataTable = new DataTable();
			DataColumn column = new DataColumn("Shop", typeof(string));
			dataTable.Columns.Add(column);
			Application.DoEvents();
			Application.DoEvents();
			DataColumn column2 = new DataColumn("Exchange Request", typeof(double));
			dataTable.Columns.Add(column2);
			DataColumn column3 = new DataColumn("Physical Audit", typeof(double));
			dataTable.Columns.Add(column3);
			DataColumn column4 = new DataColumn("Wastage", typeof(double));
			dataTable.Columns.Add(column4);
			DataColumn column5 = new DataColumn("STR", typeof(double));
			dataTable.Columns.Add(column5);
			if (chkGRN.Checked)
			{
				DataColumn column6 = new DataColumn("GRN", typeof(double));
				dataTable.Columns.Add(column6);
				DataColumn column7 = new DataColumn("GRN Accounts Transaction", typeof(double));
				dataTable.Columns.Add(column7);
				DataColumn column8 = new DataColumn("PO", typeof(double));
				dataTable.Columns.Add(column8);
			}
			DataColumn column9 = new DataColumn("Supplier Payments", typeof(double));
			dataTable.Columns.Add(column9);
			Application.DoEvents();
			Application.DoEvents();
			if (chkDeleteSale.Checked)
			{
				DataColumn column10 = new DataColumn("Sale", typeof(double));
				dataTable.Columns.Add(column10);
				DataColumn column11 = new DataColumn("Sale Accounts Transaction", typeof(double));
				dataTable.Columns.Add(column11);
			}
			DataColumn column12 = new DataColumn("Discount", typeof(double));
			dataTable.Columns.Add(column12);
			if (chkDeleteSale.Checked)
			{
				DataColumn column13 = new DataColumn("Shop Closing", typeof(double));
				dataTable.Columns.Add(column13);
				DataColumn column14 = new DataColumn("Pos Closing", typeof(double));
				dataTable.Columns.Add(column14);
			}
			lblShopRef.Visible = true;
			value = dtpDeleteUpTo.Value;
			Application.DoEvents();
			Application.DoEvents();
			int num2 = default(int);
			if (Operators.CompareString(Condition, "All Shops", TextCompare: false) == 0)
			{
				num2 = 0;
			}
			else if (Operators.CompareString(Condition, "Selected Shop", TextCompare: false) == 0)
			{
				num2 = Conversions.ToInteger(cboShops.SelectedValue);
			}
			empty = "SELECT shop_id [Shop ID],shop_name [Shop Name] from tblDefShops";
			if (num2 != 0)
			{
				empty = empty + " WHERE shop_id=" + Conversions.ToString(num2);
			}
			else if (strSkippedShopsIDs.Length > 0)
			{
				empty = empty + " WHERE shop_id NOT IN (" + strSkippedShopsIDs + ")";
			}
			empty += " ORDER BY sort_order,shop_name";
			DataTable dataTable2 = new DALReports().GetDataTable(empty);
			Application.DoEvents();
			Application.DoEvents();
			if (dataTable2.Rows.Count > 0)
			{
				long num3 = 0L;
				long num4 = 0L;
				foreach (DataRow row in dataTable2.Rows)
				{
					Application.DoEvents();
					Application.DoEvents();
					if (!IsShopvalidForDel(Conversions.ToInteger(row["Shop ID"])))
					{
						string empty2 = string.Empty;
						if (OptNonReplicated.Checked)
						{
							empty2 = "Non Replicated";
						}
						else if (OptReplicated.Checked)
						{
							empty2 = "Replicated";
						}
						continue;
					}
					num = checked(num + 1);
					dtpDeleteUpTo.Value = DeleteDataUpto(Conversions.ToInteger(row["Shop ID"]));
					if (DateTime.Compare(t, dtpDeleteUpTo.Value) > 0)
					{
						t = dtpDeleteUpTo.Value;
					}
					Application.DoEvents();
					Application.DoEvents();
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2["Shop"] = RuntimeHelpers.GetObjectValue(row["Shop Name"]);
					ShopStartTime = DateTime.Now;
					ShopTimer.Start();
					lblCurrShop.Text = Conversions.ToString(row["Shop Name"]);
					num2 = Conversions.ToInteger(row["Shop ID"]);
					StartTime = DateTime.Now;
					TransTimer.Start();
					lblprgtext.Text = "Deleting Data from Accounts Transaction";
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					TransTimer.Stop();
					lblLastTrans.Text = lblCurrTrans.Text;
					lblLastTransTime.Text = lblTransTime.Text;
					StartTime = DateTime.Now;
					TransTimer.Start();
					lblprgtext.Text = "Data from Exchange Requests";
					empty = "SELECT  COUNT(distinct erf_Item_id) FROM tblExchangeRequestItems INNER JOIN tblExchangeRequests ON tblExchangeRequestItems.erf_id = tblExchangeRequests.erf_id AND ";
					empty = empty + " tblExchangeRequestItems.shop_id = tblExchangeRequests.shop_id WHERE (tblExchangeRequests.issue_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "')";
					empty = Conversions.ToString(Operators.ConcatenateObject(empty + " AND tblExchangeRequestItems.shop_id = ", row["Shop ID"]));
					dataRow2["Exchange Request"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
					Application.DoEvents();
					Application.DoEvents();
					TransTimer.Stop();
					Application.DoEvents();
					lblLastTrans.Text = lblCurrTrans.Text;
					lblLastTransTime.Text = lblTransTime.Text;
					StartTime = DateTime.Now;
					TransTimer.Start();
					lblprgtext.Text = "Data from Physical Audits and Wastage";
					Application.DoEvents();
					Application.DoEvents();
					empty = "SELECT  Count(distinct pcheck_id) from tblPhysicalInventoryItems Where pcheck_items_id <= " + Conversions.ToString(GetPhysicalAuditShopWiseID(Conversions.ToInteger(row["Shop ID"]))) + " And Shop_id = " + Conversions.ToString(num2);
					dataRow2["Physical Audit"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
					Application.DoEvents();
					Application.DoEvents();
					empty = "SELECT  COUNT(distinct Wastage_Detail_id) FROM tblShopWastageDetails WHERE (Dated <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (shop_id = " + Conversions.ToString(num2) + ")";
					dataRow2["Wastage"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
					TransTimer.Stop();
					Application.DoEvents();
					lblLastTrans.Text = lblCurrTrans.Text;
					lblLastTransTime.Text = lblTransTime.Text;
					StartTime = DateTime.Now;
					TransTimer.Start();
					lblprgtext.Text = "Data from STR";
					empty = "SELECT  COUNT(distinct STR_Item_id) FROM tblSTRItems WHERE (STR_id IN (SELECT DISTINCT STR_id FROM tblSTRs ";
					empty = empty + " WHERE (receive_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (STR_Status = 'Close') ";
					if (num2 != 0)
					{
						empty = empty + " AND ((dispatch_shop_id = " + Conversions.ToString(num2) + ") OR (receive_shop_id = " + Conversions.ToString(num2) + "))";
					}
					empty += " ))";
					dataRow2["STR"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
					Application.DoEvents();
					Application.DoEvents();
					TransTimer.Stop();
					Application.DoEvents();
					lblLastTrans.Text = lblCurrTrans.Text;
					lblLastTransTime.Text = lblTransTime.Text;
					StartTime = DateTime.Now;
					TransTimer.Start();
					if (chkDeleteSale.Checked)
					{
						dataRow2["Sale"] = GetSaleShopWise(Conversions.ToInteger(row["Shop ID"]));
						empty = "SELECT COUNT(Account_record_id) FROM tblAccountTransactions WHERE (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(num2) + ") and (Not sale_id is NULL) and (sale_id <> " + Conversions.ToString(MaxSaleDtlID) + ")";
						dataRow2["Sale Accounts Transaction"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
					}
					if (chkGRN.Checked)
					{
						dataRow2["GRN"] = GetGRNShopWise(Conversions.ToInteger(row["Shop ID"]));
						dataRow2["GRN Accounts Transaction"] = GetGRNAccountTransaactions(Conversions.ToInteger(row["Shop ID"]));
						dataRow2["PO"] = GetPOShopWise(Conversions.ToInteger(row["Shop ID"]));
					}
					Application.DoEvents();
					Application.DoEvents();
					empty = "select count(*) from tblsupplieraccounts where tranaction_date < = '" + Conversions.ToString(dtpDeleteUpTo.Value) + "' and transaction_type='Purchase'";
					dataRow2["Supplier payments"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
					empty = "SELECT  COUNT(distinct Discount_id) from tblDefDiscountProducts Where discount_id IN (SELECT discount_id  from tblDefDiscounts Where discount_end_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "dd/MMM/yyyy") + "')";
					dataRow2["Discount"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
					Application.DoEvents();
					if (chkDeleteSale.Checked)
					{
						TransTimer.Stop();
						lblLastTrans.Text = lblCurrTrans.Text;
						lblLastTransTime.Text = lblTransTime.Text;
						StartTime = DateTime.Now;
						TransTimer.Start();
						lblprgtext.Text = "Data from Shop Closing";
						empty = "SELECT  COUNT(ShopCashId) FROM tblShopCashManagement ";
						empty = empty + "  WHERE (End_time <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MM-dd") + " 23:59:59')";
						empty = Conversions.ToString(Operators.ConcatenateObject(empty + " AND shopid = ", row["Shop ID"]));
						dataRow2["Shop Closing"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
						Application.DoEvents();
						Application.DoEvents();
						TransTimer.Stop();
						TransTimer.Stop();
						lblLastTrans.Text = lblCurrTrans.Text;
						lblLastTransTime.Text = lblTransTime.Text;
						StartTime = DateTime.Now;
						TransTimer.Start();
						lblprgtext.Text = "Data from Pos Closing";
						empty = "SELECT  COUNT(POSCashManagementID) FROM tblPOSCashManagement  ";
						empty = empty + "  WHERE (POSDate <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MM-dd") + " 23:59:59')";
						empty = Conversions.ToString(Operators.ConcatenateObject(empty + " AND shopID = ", row["Shop ID"]));
						dataRow2["Pos Closing"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
						Application.DoEvents();
						Application.DoEvents();
						TransTimer.Stop();
					}
					dtpDeleteUpTo.Value = value;
					lblLastShop.Text = lblCurrShop.Text;
					lblLastShopTime.Text = lblShopTime.Text;
					ShopTimer.Stop();
					dataTable.Rows.Add(dataRow2);
				}
			}
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			ModUtlGlobalFunctions.EndProgressBar();
			if (num == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Operators.ConcatenateObject("There is no ", Interaction.IIf(OptReplicated.Checked, "Replicated Shop", "Non Replicated Shop"))));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			lblprgtext.Text = "Error occured in Transaction count Process";
			ModUtlGlobalFunctions.EndProgressBar();
			throw ex2;
		}
		finally
		{
			lblShopRef.Visible = false;
			dtpDeleteUpTo.Value = value;
			Cursor = Cursors.Default;
		}
	}

	private double GetPhysicalAuditShopWiseID(int ShopID)
	{
		DALReports dALReports = new DALReports();
		double result;
		try
		{
			Application.DoEvents();
			string commandText = "Select ISNULL(Max(PCheck_Id),0) As [PhyAud ID] FROM tblPhysicalInventoryChecks  WHERE (check_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd") + "') AND (shop_id =" + Conversions.ToString(ShopID) + ")";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			long num = default(long);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					num = Conversions.ToLong(sqlDataReader["PhyAud ID"]);
					Application.DoEvents();
				}
			}
			commandText = "Select ISNULL(Max(pcheck_items_id),0) As [PAudDtl ID] from tblPhysicalInventoryItems Where shop_id=" + Conversions.ToString(ShopID) + " And Pcheck_id=" + Conversions.ToString(num);
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			long num2 = default(long);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					num2 = Conversions.ToLong(sqlDataReader["PAudDtl ID"]);
					Application.DoEvents();
				}
			}
			Application.DoEvents();
			result = num2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = 0.0;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private double GetSaleShopWise(int ShopID)
	{
		DALReports dALReports = new DALReports();
		double result;
		try
		{
			Application.DoEvents();
			string text = "Select ISNULL(Max(sale_id),0) As [Sale ID] from tblSales where  sale_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "'";
			text = text + " AND dbo.tblSales.shop_id = " + Conversions.ToString(ShopID);
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			long num = default(long);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					num = Conversions.ToLong(sqlDataReader["Sale ID"]);
					Application.DoEvents();
				}
			}
			text = "Select ISNULL(Max(sale_id),0) as [Sale Dtl ID] from tblSalesLineItems  where sale_id=" + Conversions.ToString(num) + "";
			text = text + " AND shop_id = " + Conversions.ToString(ShopID);
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					MaxSaleDtlID = Conversions.ToLong(sqlDataReader["Sale Dtl ID"]);
					Application.DoEvents();
				}
			}
			text = "SELECT  ISNULL(COUNT(distinct sale_id),0) from tblsales where sale_id <> " + Conversions.ToString(MaxSaleDtlID) + "";
			text = text + " AND shop_id = " + Conversions.ToString(ShopID);
			text = text + " AND sale_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "'";
			result = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = 0.0;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private double GetGRNShopWise(int ShopID)
	{
		DALReports dALReports = new DALReports();
		double result;
		try
		{
			Application.DoEvents();
			string text = "Select ISNULL(Max(batch_no),0) As [GRN ID] from tblsupplierinvoice where  invoice_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "'";
			text = text + " AND dbo.tblsupplierinvoice.shop_id = " + Conversions.ToString(ShopID);
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			long num = default(long);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					num = Conversions.ToLong(sqlDataReader["GRN ID"]);
					Application.DoEvents();
				}
			}
			text = "Select ISNULL(Max(batch_no),0) as [GRN dtl ID] from tblproductioninventory  where batch_no=" + Conversions.ToString(num) + "";
			text = text + " AND shop_id = " + Conversions.ToString(ShopID);
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					MaxDtlID = Conversions.ToLong(sqlDataReader["GRN dtl ID"]);
					Application.DoEvents();
				}
			}
			text = "SELECT  ISNULL(COUNT(distinct batch_no),0) from tblsupplierinvoice where batch_no <> " + Conversions.ToString(MaxDtlID) + "";
			text = text + " AND shop_id = " + Conversions.ToString(ShopID);
			text = text + " AND invoice_date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "'";
			result = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = 0.0;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private double GetPOShopWise(int ShopID)
	{
		DALReports dALReports = new DALReports();
		double result;
		try
		{
			Application.DoEvents();
			string text = "Select ISNULL(Max(PO_id),0) As [PO ID] from tblpurchaseorders where  PO_Date<= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MM-dd") + "'";
			text = text + " AND dbo.tblpurchaseorders.shop_id = " + Conversions.ToString(ShopID);
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			long num = default(long);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					num = Conversions.ToLong(sqlDataReader["PO ID"]);
					Application.DoEvents();
				}
			}
			text = "Select ISNULL(Max(PO_id),0) as [PO dtl ID] from tblpurchaseorderdetail  where PO_id=" + Conversions.ToString(num) + "";
			text = text + " AND shop_id = " + Conversions.ToString(ShopID);
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			long num2 = default(long);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					num2 = Conversions.ToLong(sqlDataReader["PO dtl ID"]);
					Application.DoEvents();
				}
			}
			text = "SELECT  ISNULL(COUNT(distinct PO_ID),0) from tblpurchaseorderdetail where PO_ID <= " + Conversions.ToString(num2) + "";
			text = text + " AND shop_id = " + Conversions.ToString(ShopID);
			result = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = 0.0;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool DeleteGRN(int shopID = 0)
	{
		int lErl = default(int);
		try
		{
			string empty = string.Empty;
			DALReports dALReports = new DALReports();
			int num = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
			if (shopID != 0)
			{
				num = shopID;
			}
			empty = "select isnull(max(tblsupplierinvoice.batch_no),0) as GRNID from tblsupplierinvoice inner join tblproductioninventory on tblproductioninventory.batch_no=tblsupplierinvoice.batch_no and tblproductioninventory.shop_id=tblsupplierinvoice.shop_id where tblsupplierinvoice.shop_Id=" + Conversions.ToString(num) + " and tblsupplierinvoice.invoice_date < = '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "'  and tblproductioninventory.batch_type='Purchase'";
			int num2 = (Max_GRNID = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)));
			lErl = 3;
			empty = "delete p from tblproductioninventory p inner join tblsupplierinvoice on p.batch_no=tblsupplierinvoice.batch_no and p.shop_id=tblsupplierinvoice.shop_id where p.batch_no <> " + Conversions.ToString(num2) + " and  p.shop_id =" + Conversions.ToString(num) + " and tblsupplierinvoice.invoice_date < ='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "'  and p.batch_type='Purchase'";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("GRN", empty.Replace("'", "''"), num);
			empty = "delete  from tblsupplierinvoice where batch_no <> " + Conversions.ToString(num2) + " and shop_id = " + Conversions.ToString(num) + "and invoice_date < = '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' ";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("GRN", empty.Replace("'", "''"), num);
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex, lErl);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool DeletePurchaseReturn(int shopID = 0)
	{
		try
		{
			string empty = string.Empty;
			DALReports dALReports = new DALReports();
			int num = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
			if (shopID != 0)
			{
				num = shopID;
			}
			empty = "select isnull(max(tblsuppPurchaseReturn.return_batchno),0) as PRID from tblsuppPurchaseReturn inner join tblproductioninventory on tblproductioninventory.batch_no=tblsuppPurchaseReturn.return_batchno and tblproductioninventory.shop_id=tblsuppPurchaseReturn.shop_id where tblsuppPurchaseReturn.shop_Id=" + Conversions.ToString(num) + " and tblsuppPurchaseReturn.return_date <= '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' and  tblproductioninventory.batch_type='Return'";
			int num2 = (Max_PRID = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)));
			empty = "delete p from tblProductioninventory p inner join tblsuppPurchaseReturn on p.batch_no=tblsuppPurchaseReturn.return_batchno and p.shop_id=tblsuppPurchaseReturn.shop_id where p.batch_no <> " + Conversions.ToString(num2) + " and  p.shop_id =" + Conversions.ToString(num) + " and tblsuppPurchaseReturn.return_date < ='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "'  and p.batch_type='Return'";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("PurchaseReturn", empty.Replace("'", "''"), num);
			empty = "delete  from tblsuppPurchaseReturn where return_batchno <> " + Conversions.ToString(num2) + " and shop_id = " + Conversions.ToString(num) + "and return_date < = '" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "' ";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("PurchaseReturn", empty.Replace("'", "''"), num);
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool DeletePO(int ShopID = 0)
	{
		try
		{
			string empty = string.Empty;
			DALReports dALReports = new DALReports();
			int num = (cboShops.Enabled ? Conversions.ToInteger(cboShops.SelectedValue) : 0);
			if (ShopID != 0)
			{
				num = ShopID;
			}
			empty = "select isnull(max(PO_ID),0) as POID from tblpurchaseorders where shop_Id=" + Conversions.ToString(num) + " and PO_date < = '" + dtpDeleteUpTo.Value.ToString("yyyy-MM-dd") + "'";
			int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
			empty = "delete p from tblpurchaseorderdetail p inner join tblpurchaseorders on p.PO_ID=tblpurchaseorders.PO_id and p.shop_id=tblpurchaseorders.shop_id where tblpurchaseorders.po_id <> " + Conversions.ToString(num2) + " and  tblpurchaseorders.shop_id =" + Conversions.ToString(num) + " and tblpurchaseorders.PO_date < ='" + dtpDeleteUpTo.Value.ToString("yyyy-MM-dd") + "'";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("PO", empty.Replace("'", "''"), num);
			empty = "delete from tblpurchaseorders where PO_ID <> " + Conversions.ToString(num2) + " and shop_id = " + Conversions.ToString(num) + "and PO_date < = '" + dtpDeleteUpTo.Value.ToString("yyyy-MM-dd") + "'";
			dALReports.ExecuteQuery(empty);
			CreateDataDeletionLog("PO", empty.Replace("'", "''"), num);
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnDeleteSMSLog_Click(object sender, EventArgs e)
	{
		try
		{
			string strSql = string.Empty;
			DALReports dALReports = new DALReports();
			if (rdoAllMsgs.Checked)
			{
				strSql = "Delete from tblsmslog";
			}
			else if (rdoSentMsgs.Checked)
			{
				strSql = "Delete from tblsmslog where send_status=1";
			}
			dALReports.ExecuteQuery(strSql);
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSMSLogDeletedSuccessfully"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public int GetGRNAccountTransaactions(int Shop_id)
	{
		int result = default(int);
		try
		{
			string strSql = "select supp_account_id from tblsupplierAccounts where shop_Id=" + Conversions.ToString(Shop_id) + " and transaction_id=" + Conversions.ToString(MaxDtlID) + " and transaction_type='Purchase'";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			strSql = ((dataRow != null) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT COUNT(isnull(Account_record_id,0)) as cnt FROM tblAccountTransactions WHERE (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59"), "') AND (shop_id = "), Conversions.ToString(Shop_id)), ") and (sale_id is NULL or sale_id=0) and (not Entity_id is NULL) and (transaction_entity='Vendor Purchase') and (entity_id <> "), dataRow[0]), ")")) : ("SELECT COUNT(isnull(Account_record_id,0)) as cnt FROM tblAccountTransactions WHERE (transaction_date <='" + Strings.Format(dtpDeleteUpTo.Value, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(Shop_id) + ") and (sale_id is NULL or sale_id=0) and (not Entity_id is NULL) and (transaction_entity='Vendor Purchase') "));
			DataRow dataRow2 = new DALReports().ReturnDataRow(strSql);
			if (dataRow2 != null)
			{
				if (Operators.ConditionalCompareObjectEqual(dataRow2[0], 0, TextCompare: false))
				{
					result = 0;
					return result;
				}
				result = Conversions.ToInteger(dataRow2[0]);
				return result;
			}
			result = 0;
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

	public void CreateDataDeletionLog(string ModuleName, string sqlStatement, int shopID)
	{
		try
		{
			string commandText = "insert into tbldataDeletionLog(ModuleName,SQLStatement,ShopID) values('" + ModuleName + "','" + sqlStatement + "'," + Conversions.ToString(shopID) + ")";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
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
