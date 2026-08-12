using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Xml;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmConfigurationTransferUtility : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnConfigTransfer")]
	private Button _btnConfigTransfer;

	[AccessedThroughProperty("cmbServer")]
	private ComboBox _cmbServer;

	[AccessedThroughProperty("cmbDataBases")]
	private ComboBox _cmbDataBases;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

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

	[AccessedThroughProperty("btnTest")]
	private Button _btnTest;

	[AccessedThroughProperty("TabConfigUtility")]
	private TabControl _TabConfigUtility;

	[AccessedThroughProperty("TabPgLineItems")]
	private TabPage _TabPgLineItems;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("lbl_from")]
	private Label _lbl_from;

	[AccessedThroughProperty("DateTimePicker2")]
	private DateTimePicker _DateTimePicker2;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("grdEmail")]
	private GridEX _grdEmail;

	[AccessedThroughProperty("btnSalesTrasfer")]
	private Button _btnSalesTrasfer;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("btnconfigHistory")]
	private Button _btnconfigHistory;

	[AccessedThroughProperty("lbl_to")]
	private Label _lbl_to;

	[AccessedThroughProperty("lblfromm")]
	private Label _lblfromm;

	[AccessedThroughProperty("DateTimePicker3")]
	private DateTimePicker _DateTimePicker3;

	[AccessedThroughProperty("DateTimePicker4")]
	private DateTimePicker _DateTimePicker4;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grpLastTransfers")]
	private GroupBox _grpLastTransfers;

	[AccessedThroughProperty("lblSale")]
	private Label _lblSale;

	[AccessedThroughProperty("lblConfig")]
	private Label _lblConfig;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("lblSaleTransfered")]
	private Label _lblSaleTransfered;

	[AccessedThroughProperty("grpClearSales")]
	private GroupBox _grpClearSales;

	[AccessedThroughProperty("btnClearSales")]
	private Button _btnClearSales;

	[AccessedThroughProperty("dtpClearSales")]
	private DateTimePicker _dtpClearSales;

	[AccessedThroughProperty("lblLastDtae")]
	private Label _lblLastDtae;

	[AccessedThroughProperty("btnResolvePendingSessions")]
	private Button _btnResolvePendingSessions;

	[AccessedThroughProperty("lblPendingInvoices")]
	private Label _lblPendingInvoices;

	[AccessedThroughProperty("grpChangeSchedule")]
	private GroupBox _grpChangeSchedule;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("btnDeleteSchedule")]
	private Button _btnDeleteSchedule;

	[AccessedThroughProperty("btnChangeSchedule")]
	private Button _btnChangeSchedule;

	[AccessedThroughProperty("lnkScheduleTime")]
	private LinkLabel _lnkScheduleTime;

	[AccessedThroughProperty("grpAddSchedule")]
	private GroupBox _grpAddSchedule;

	[AccessedThroughProperty("btnAddSchedule")]
	private Button _btnAddSchedule;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("GrdEventLOg")]
	private GridEX _GrdEventLOg;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("btnDeleteLog")]
	private Button _btnDeleteLog;

	[AccessedThroughProperty("lnkCancelDB")]
	private LinkLabel _lnkCancelDB;

	[AccessedThroughProperty("lnkDBName")]
	private LinkLabel _lnkDBName;

	[AccessedThroughProperty("lnkCancelServer")]
	private LinkLabel _lnkCancelServer;

	[AccessedThroughProperty("lnkServer")]
	private LinkLabel _lnkServer;

	private string strUsername;

	private string strPassword;

	private int Id;

	private string TransType;

	private SaleAndReturn mobjModel;

	private POSCashFlowManagementDAL objDAL;

	private SqlConnection ConFrom;

	private SqlConnection ConTo;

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
			EventHandler value2 = Label1_Click;
			if (_Label1 != null)
			{
				_Label1.Click -= value2;
			}
			_Label1 = value;
			if (_Label1 != null)
			{
				_Label1.Click += value2;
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
			EventHandler value2 = btnTransfer_Click;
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

	internal virtual ComboBox cmbServer
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbServer_SelectedIndexChanged;
			if (_cmbServer != null)
			{
				_cmbServer.SelectedIndexChanged -= value2;
			}
			_cmbServer = value;
			if (_cmbServer != null)
			{
				_cmbServer.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbDataBases
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDataBases;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbDataBases_SelectedIndexChanged;
			if (_cmbDataBases != null)
			{
				_cmbDataBases.SelectedIndexChanged -= value2;
			}
			_cmbDataBases = value;
			if (_cmbDataBases != null)
			{
				_cmbDataBases.SelectedIndexChanged += value2;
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
			EventHandler value2 = Label2_Click;
			if (_Label2 != null)
			{
				_Label2.Click -= value2;
			}
			_Label2 = value;
			if (_Label2 != null)
			{
				_Label2.Click += value2;
			}
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PaintEventHandler value2 = Panel3_Paint;
			if (_Panel3 != null)
			{
				_Panel3.Paint -= value2;
			}
			_Panel3 = value;
			if (_Panel3 != null)
			{
				_Panel3.Paint += value2;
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
			EventHandler value2 = btnCancel_Click;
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
			EventHandler value2 = btnDelete_Click;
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
			EventHandler value2 = btnUpdate_Click;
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
			EventHandler value2 = btnNew_Click;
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

	internal virtual Button btnTest
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTest_Click;
			if (_btnTest != null)
			{
				_btnTest.Click -= value2;
			}
			_btnTest = value;
			if (_btnTest != null)
			{
				_btnTest.Click += value2;
			}
		}
	}

	internal virtual TabControl TabConfigUtility
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabConfigUtility;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabConfigUtility_SelectedIndexChanged;
			if (_TabConfigUtility != null)
			{
				_TabConfigUtility.SelectedIndexChanged -= value2;
			}
			_TabConfigUtility = value;
			if (_TabConfigUtility != null)
			{
				_TabConfigUtility.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPgLineItems_Click;
			if (_TabPgLineItems != null)
			{
				_TabPgLineItems.Click -= value2;
			}
			_TabPgLineItems = value;
			if (_TabPgLineItems != null)
			{
				_TabPgLineItems.Click += value2;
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
			EventHandler value2 = GroupBox3_Enter;
			if (_GroupBox3 != null)
			{
				_GroupBox3.Enter -= value2;
			}
			_GroupBox3 = value;
			if (_GroupBox3 != null)
			{
				_GroupBox3.Enter += value2;
			}
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPage1_Click;
			if (_TabPage1 != null)
			{
				_TabPage1.Click -= value2;
			}
			_TabPage1 = value;
			if (_TabPage1 != null)
			{
				_TabPage1.Click += value2;
			}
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
			EventHandler value2 = GroupBox1_Enter;
			if (_GroupBox1 != null)
			{
				_GroupBox1.Enter -= value2;
			}
			_GroupBox1 = value;
			if (_GroupBox1 != null)
			{
				_GroupBox1.Enter += value2;
			}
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
			EventHandler value2 = GroupBox2_Enter;
			if (_GroupBox2 != null)
			{
				_GroupBox2.Enter -= value2;
			}
			_GroupBox2 = value;
			if (_GroupBox2 != null)
			{
				_GroupBox2.Enter += value2;
			}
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
			EventHandler value2 = Label4_Click;
			if (_Label4 != null)
			{
				_Label4.Click -= value2;
			}
			_Label4 = value;
			if (_Label4 != null)
			{
				_Label4.Click += value2;
			}
		}
	}

	internal virtual Label lbl_from
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl_from;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lbl_from_Click;
			if (_lbl_from != null)
			{
				_lbl_from.Click -= value2;
			}
			_lbl_from = value;
			if (_lbl_from != null)
			{
				_lbl_from.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker DateTimePicker2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DateTimePicker2_ValueChanged;
			if (_DateTimePicker2 != null)
			{
				_DateTimePicker2.ValueChanged -= value2;
			}
			_DateTimePicker2 = value;
			if (_DateTimePicker2 != null)
			{
				_DateTimePicker2.ValueChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker DateTimePicker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DateTimePicker1_ValueChanged;
			if (_DateTimePicker1 != null)
			{
				_DateTimePicker1.ValueChanged -= value2;
			}
			_DateTimePicker1 = value;
			if (_DateTimePicker1 != null)
			{
				_DateTimePicker1.ValueChanged += value2;
			}
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual GridEX grdEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowLoadEventHandler value2 = grdEmail_FormattingRow;
			if (_grdEmail != null)
			{
				_grdEmail.FormattingRow -= value2;
			}
			_grdEmail = value;
			if (_grdEmail != null)
			{
				_grdEmail.FormattingRow += value2;
			}
		}
	}

	internal virtual Button btnSalesTrasfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSalesTrasfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSalesTrasfer_Click;
			if (_btnSalesTrasfer != null)
			{
				_btnSalesTrasfer.Click -= value2;
			}
			_btnSalesTrasfer = value;
			if (_btnSalesTrasfer != null)
			{
				_btnSalesTrasfer.Click += value2;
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
			EventHandler value2 = UiCtrlGridBar1_Load;
			if (_UiCtrlGridBar1 != null)
			{
				_UiCtrlGridBar1.Load -= value2;
			}
			_UiCtrlGridBar1 = value;
			if (_UiCtrlGridBar1 != null)
			{
				_UiCtrlGridBar1.Load += value2;
			}
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPage2_Click;
			if (_TabPage2 != null)
			{
				_TabPage2.Click -= value2;
			}
			_TabPage2 = value;
			if (_TabPage2 != null)
			{
				_TabPage2.Click += value2;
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
			EventHandler value2 = GroupBox4_Enter;
			if (_GroupBox4 != null)
			{
				_GroupBox4.Enter -= value2;
			}
			_GroupBox4 = value;
			if (_GroupBox4 != null)
			{
				_GroupBox4.Enter += value2;
			}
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
			EventHandler value2 = GroupBox6_Enter;
			if (_GroupBox6 != null)
			{
				_GroupBox6.Enter -= value2;
			}
			_GroupBox6 = value;
			if (_GroupBox6 != null)
			{
				_GroupBox6.Enter += value2;
			}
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
			EventHandler value2 = UiCtrlGridBar2_Load;
			if (_UiCtrlGridBar2 != null)
			{
				_UiCtrlGridBar2.Load -= value2;
			}
			_UiCtrlGridBar2 = value;
			if (_UiCtrlGridBar2 != null)
			{
				_UiCtrlGridBar2.Load += value2;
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
			EventHandler value2 = GroupBox5_Enter;
			if (_GroupBox5 != null)
			{
				_GroupBox5.Enter -= value2;
			}
			_GroupBox5 = value;
			if (_GroupBox5 != null)
			{
				_GroupBox5.Enter += value2;
			}
		}
	}

	internal virtual Button btnconfigHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnconfigHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnconfigHistory_Click;
			if (_btnconfigHistory != null)
			{
				_btnconfigHistory.Click -= value2;
			}
			_btnconfigHistory = value;
			if (_btnconfigHistory != null)
			{
				_btnconfigHistory.Click += value2;
			}
		}
	}

	internal virtual Label lbl_to
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl_to;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lbl_to_Click;
			if (_lbl_to != null)
			{
				_lbl_to.Click -= value2;
			}
			_lbl_to = value;
			if (_lbl_to != null)
			{
				_lbl_to.Click += value2;
			}
		}
	}

	internal virtual Label lblfromm
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfromm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblfromm_Click;
			if (_lblfromm != null)
			{
				_lblfromm.Click -= value2;
			}
			_lblfromm = value;
			if (_lblfromm != null)
			{
				_lblfromm.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker DateTimePicker3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DateTimePicker3_ValueChanged;
			if (_DateTimePicker3 != null)
			{
				_DateTimePicker3.ValueChanged -= value2;
			}
			_DateTimePicker3 = value;
			if (_DateTimePicker3 != null)
			{
				_DateTimePicker3.ValueChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker DateTimePicker4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DateTimePicker4_ValueChanged;
			if (_DateTimePicker4 != null)
			{
				_DateTimePicker4.ValueChanged -= value2;
			}
			_DateTimePicker4 = value;
			if (_DateTimePicker4 != null)
			{
				_DateTimePicker4.ValueChanged += value2;
			}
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
			EventHandler value2 = GroupBox7_Enter;
			if (_GroupBox7 != null)
			{
				_GroupBox7.Enter -= value2;
			}
			_GroupBox7 = value;
			if (_GroupBox7 != null)
			{
				_GroupBox7.Enter += value2;
			}
		}
	}

	internal virtual GroupBox grpLastTransfers
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLastTransfers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grpLastTransfers_Enter;
			if (_grpLastTransfers != null)
			{
				_grpLastTransfers.Enter -= value2;
			}
			_grpLastTransfers = value;
			if (_grpLastTransfers != null)
			{
				_grpLastTransfers.Enter += value2;
			}
		}
	}

	internal virtual Label lblSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblSale_Click;
			if (_lblSale != null)
			{
				_lblSale.Click -= value2;
			}
			_lblSale = value;
			if (_lblSale != null)
			{
				_lblSale.Click += value2;
			}
		}
	}

	internal virtual Label lblConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblConfig_Click;
			if (_lblConfig != null)
			{
				_lblConfig.Click -= value2;
			}
			_lblConfig = value;
			if (_lblConfig != null)
			{
				_lblConfig.Click += value2;
			}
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
			EventHandler value2 = Label7_Click;
			if (_Label7 != null)
			{
				_Label7.Click -= value2;
			}
			_Label7 = value;
			if (_Label7 != null)
			{
				_Label7.Click += value2;
			}
		}
	}

	internal virtual Label lblSaleTransfered
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSaleTransfered;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblSaleTransfered_Click;
			if (_lblSaleTransfered != null)
			{
				_lblSaleTransfered.Click -= value2;
			}
			_lblSaleTransfered = value;
			if (_lblSaleTransfered != null)
			{
				_lblSaleTransfered.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpClearSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpClearSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grpClearSales_Enter;
			if (_grpClearSales != null)
			{
				_grpClearSales.Enter -= value2;
			}
			_grpClearSales = value;
			if (_grpClearSales != null)
			{
				_grpClearSales.Enter += value2;
			}
		}
	}

	internal virtual Button btnClearSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClearSales_Click;
			if (_btnClearSales != null)
			{
				_btnClearSales.Click -= value2;
			}
			_btnClearSales = value;
			if (_btnClearSales != null)
			{
				_btnClearSales.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpClearSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpClearSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpClearSales_ValueChanged;
			if (_dtpClearSales != null)
			{
				_dtpClearSales.ValueChanged -= value2;
			}
			_dtpClearSales = value;
			if (_dtpClearSales != null)
			{
				_dtpClearSales.ValueChanged += value2;
			}
		}
	}

	internal virtual Label lblLastDtae
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastDtae;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblLastDtae_Click;
			if (_lblLastDtae != null)
			{
				_lblLastDtae.Click -= value2;
			}
			_lblLastDtae = value;
			if (_lblLastDtae != null)
			{
				_lblLastDtae.Click += value2;
			}
		}
	}

	internal virtual Button btnResolvePendingSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnResolvePendingSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnResolvePendingSessions_Click;
			if (_btnResolvePendingSessions != null)
			{
				_btnResolvePendingSessions.Click -= value2;
			}
			_btnResolvePendingSessions = value;
			if (_btnResolvePendingSessions != null)
			{
				_btnResolvePendingSessions.Click += value2;
			}
		}
	}

	internal virtual Label lblPendingInvoices
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPendingInvoices;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblPendingInvoices_Click;
			if (_lblPendingInvoices != null)
			{
				_lblPendingInvoices.Click -= value2;
			}
			_lblPendingInvoices = value;
			if (_lblPendingInvoices != null)
			{
				_lblPendingInvoices.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpChangeSchedule
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpChangeSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grpChangeSchedule_Enter;
			if (_grpChangeSchedule != null)
			{
				_grpChangeSchedule.Enter -= value2;
			}
			_grpChangeSchedule = value;
			if (_grpChangeSchedule != null)
			{
				_grpChangeSchedule.Enter += value2;
			}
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
			EventHandler value2 = Label8_Click;
			if (_Label8 != null)
			{
				_Label8.Click -= value2;
			}
			_Label8 = value;
			if (_Label8 != null)
			{
				_Label8.Click += value2;
			}
		}
	}

	internal virtual Button btnDeleteSchedule
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeleteSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeleteSchedule_Click;
			if (_btnDeleteSchedule != null)
			{
				_btnDeleteSchedule.Click -= value2;
			}
			_btnDeleteSchedule = value;
			if (_btnDeleteSchedule != null)
			{
				_btnDeleteSchedule.Click += value2;
			}
		}
	}

	internal virtual Button btnChangeSchedule
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnChangeSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnChangeSchedule_Click;
			if (_btnChangeSchedule != null)
			{
				_btnChangeSchedule.Click -= value2;
			}
			_btnChangeSchedule = value;
			if (_btnChangeSchedule != null)
			{
				_btnChangeSchedule.Click += value2;
			}
		}
	}

	internal virtual LinkLabel lnkScheduleTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkScheduleTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkScheduleTime_LinkClicked;
			EventHandler value3 = btnChangeSchedule_Click;
			if (_lnkScheduleTime != null)
			{
				_lnkScheduleTime.LinkClicked -= value2;
				_lnkScheduleTime.Click -= value3;
			}
			_lnkScheduleTime = value;
			if (_lnkScheduleTime != null)
			{
				_lnkScheduleTime.LinkClicked += value2;
				_lnkScheduleTime.Click += value3;
			}
		}
	}

	internal virtual GroupBox grpAddSchedule
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAddSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grpAddSchedule_Enter;
			if (_grpAddSchedule != null)
			{
				_grpAddSchedule.Enter -= value2;
			}
			_grpAddSchedule = value;
			if (_grpAddSchedule != null)
			{
				_grpAddSchedule.Enter += value2;
			}
		}
	}

	internal virtual Button btnAddSchedule
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddSchedule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnChangeSchedule_Click;
			if (_btnAddSchedule != null)
			{
				_btnAddSchedule.Click -= value2;
			}
			_btnAddSchedule = value;
			if (_btnAddSchedule != null)
			{
				_btnAddSchedule.Click += value2;
			}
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
			EventHandler value2 = Label6_Click;
			if (_Label6 != null)
			{
				_Label6.Click -= value2;
			}
			_Label6 = value;
			if (_Label6 != null)
			{
				_Label6.Click += value2;
			}
		}
	}

	internal virtual TabPage TabPage3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPage3_Click;
			if (_TabPage3 != null)
			{
				_TabPage3.Click -= value2;
			}
			_TabPage3 = value;
			if (_TabPage3 != null)
			{
				_TabPage3.Click += value2;
			}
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

	internal virtual GridEX GrdEventLOg
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdEventLOg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrdEventLOg = value;
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_Button2 != null)
			{
				_Button2.Click -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += value2;
			}
		}
	}

	internal virtual Button btnDeleteLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeleteLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeleteLog_Click;
			if (_btnDeleteLog != null)
			{
				_btnDeleteLog.Click -= value2;
			}
			_btnDeleteLog = value;
			if (_btnDeleteLog != null)
			{
				_btnDeleteLog.Click += value2;
			}
		}
	}

	internal virtual LinkLabel lnkCancelDB
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkCancelDB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lnkCancelDB = value;
		}
	}

	internal virtual LinkLabel lnkDBName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkDBName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lnkDBName = value;
		}
	}

	internal virtual LinkLabel lnkCancelServer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkCancelServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkCancelServer_LinkClicked;
			if (_lnkCancelServer != null)
			{
				_lnkCancelServer.LinkClicked -= value2;
			}
			_lnkCancelServer = value;
			if (_lnkCancelServer != null)
			{
				_lnkCancelServer.LinkClicked += value2;
			}
		}
	}

	internal virtual LinkLabel lnkServer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkServer_LinkClicked;
			if (_lnkServer != null)
			{
				_lnkServer.LinkClicked -= value2;
			}
			_lnkServer = value;
			if (_lnkServer != null)
			{
				_lnkServer.LinkClicked += value2;
			}
		}
	}

	public frmConfigurationTransferUtility()
	{
		base.KeyDown += frmDefArea_KeyDown;
		base.Load += frmConfigurationTransferUtility_Load;
		__ENCAddToList(this);
		Id = 0;
		TransType = string.Empty;
		objDAL = new POSCashFlowManagementDAL();
		ConFrom = new SqlConnection(SQLHelper.CON_STR);
		ConTo = new SqlConnection();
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmConfigurationTransferUtility));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new Janus.Windows.GridEX.GridEXLayout();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnConfigTransfer = new System.Windows.Forms.Button();
		this.cmbServer = new System.Windows.Forms.ComboBox();
		this.cmbDataBases = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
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
		this.btnTest = new System.Windows.Forms.Button();
		this.TabConfigUtility = new System.Windows.Forms.TabControl();
		this.TabPgLineItems = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.lnkCancelDB = new System.Windows.Forms.LinkLabel();
		this.lnkDBName = new System.Windows.Forms.LinkLabel();
		this.lnkCancelServer = new System.Windows.Forms.LinkLabel();
		this.lnkServer = new System.Windows.Forms.LinkLabel();
		this.lblPendingInvoices = new System.Windows.Forms.Label();
		this.btnResolvePendingSessions = new System.Windows.Forms.Button();
		this.grpLastTransfers = new System.Windows.Forms.GroupBox();
		this.lblSale = new System.Windows.Forms.Label();
		this.lblConfig = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.lblSaleTransfered = new System.Windows.Forms.Label();
		this.btnSalesTrasfer = new System.Windows.Forms.Button();
		this.grpChangeSchedule = new System.Windows.Forms.GroupBox();
		this.btnDeleteSchedule = new System.Windows.Forms.Button();
		this.btnChangeSchedule = new System.Windows.Forms.Button();
		this.lnkScheduleTime = new System.Windows.Forms.LinkLabel();
		this.Label8 = new System.Windows.Forms.Label();
		this.grpAddSchedule = new System.Windows.Forms.GroupBox();
		this.btnAddSchedule = new System.Windows.Forms.Button();
		this.Label6 = new System.Windows.Forms.Label();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpClearSales = new System.Windows.Forms.GroupBox();
		this.lblLastDtae = new System.Windows.Forms.Label();
		this.btnClearSales = new System.Windows.Forms.Button();
		this.dtpClearSales = new System.Windows.Forms.DateTimePicker();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdEmail = new Janus.Windows.GridEX.GridEX();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.lbl_from = new System.Windows.Forms.Label();
		this.DateTimePicker2 = new System.Windows.Forms.DateTimePicker();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.btnconfigHistory = new System.Windows.Forms.Button();
		this.lbl_to = new System.Windows.Forms.Label();
		this.lblfromm = new System.Windows.Forms.Label();
		this.DateTimePicker3 = new System.Windows.Forms.DateTimePicker();
		this.DateTimePicker4 = new System.Windows.Forms.DateTimePicker();
		this.TabPage3 = new System.Windows.Forms.TabPage();
		this.btnDeleteLog = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.GrdEventLOg = new Janus.Windows.GridEX.GridEX();
		this.Panel3.SuspendLayout();
		this.TabConfigUtility.SuspendLayout();
		this.TabPgLineItems.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpLastTransfers.SuspendLayout();
		this.grpChangeSchedule.SuspendLayout();
		this.grpAddSchedule.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpClearSales.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdEmail).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.TabPage3.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdEventLOg).BeginInit();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(3, 12);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(69, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Server Name";
		this.btnConfigTransfer.Enabled = false;
		System.Windows.Forms.Button button = this.btnConfigTransfer;
		location = new System.Drawing.Point(6, 167);
		button.Location = location;
		this.btnConfigTransfer.Name = "btnConfigTransfer";
		System.Windows.Forms.Button button2 = this.btnConfigTransfer;
		size = new System.Drawing.Size(239, 38);
		button2.Size = size;
		this.btnConfigTransfer.TabIndex = 4;
		this.btnConfigTransfer.Text = "Import Configuration Data";
		this.btnConfigTransfer.UseVisualStyleBackColor = true;
		this.cmbServer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbServer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbServer.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbServer;
		location = new System.Drawing.Point(6, 28);
		comboBox.Location = location;
		this.cmbServer.Name = "cmbServer";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbServer;
		size = new System.Drawing.Size(239, 21);
		comboBox2.Size = size;
		this.cmbServer.TabIndex = 1;
		this.cmbDataBases.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbDataBases.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbDataBases.Enabled = false;
		this.cmbDataBases.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbDataBases;
		location = new System.Drawing.Point(6, 83);
		comboBox3.Location = location;
		this.cmbDataBases.Name = "cmbDataBases";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbDataBases;
		size = new System.Drawing.Size(239, 21);
		comboBox4.Size = size;
		this.cmbDataBases.TabIndex = 3;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(3, 67);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(53, 13);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Database";
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnFirst);
		this.Panel3.Controls.Add(this.btnCancel);
		this.Panel3.Controls.Add(this.btnPrevious);
		this.Panel3.Controls.Add(this.btnDelete);
		this.Panel3.Controls.Add(this.btnNext);
		this.Panel3.Controls.Add(this.btnUpdate);
		this.Panel3.Controls.Add(this.btnLast);
		this.Panel3.Controls.Add(this.btnSave);
		this.Panel3.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel3 = this.Panel3;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel3.TabIndex = 9;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnTest;
		location = new System.Drawing.Point(6, 125);
		button23.Location = location;
		this.btnTest.Name = "btnTest";
		System.Windows.Forms.Button button24 = this.btnTest;
		size = new System.Drawing.Size(107, 23);
		button24.Size = size;
		this.btnTest.TabIndex = 4;
		this.btnTest.Text = "Test Connection";
		this.btnTest.UseVisualStyleBackColor = true;
		this.TabConfigUtility.Controls.Add(this.TabPgLineItems);
		this.TabConfigUtility.Controls.Add(this.TabPage1);
		this.TabConfigUtility.Controls.Add(this.TabPage2);
		this.TabConfigUtility.Controls.Add(this.TabPage3);
		System.Windows.Forms.TabControl tabConfigUtility = this.TabConfigUtility;
		location = new System.Drawing.Point(0, 0);
		tabConfigUtility.Location = location;
		System.Windows.Forms.TabControl tabConfigUtility2 = this.TabConfigUtility;
		margin = new System.Windows.Forms.Padding(0);
		tabConfigUtility2.Margin = margin;
		this.TabConfigUtility.Name = "TabConfigUtility";
		System.Windows.Forms.TabControl tabConfigUtility3 = this.TabConfigUtility;
		location = new System.Drawing.Point(0, 0);
		tabConfigUtility3.Padding = location;
		this.TabConfigUtility.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabConfigUtility4 = this.TabConfigUtility;
		size = new System.Drawing.Size(1028, 556);
		tabConfigUtility4.Size = size;
		this.TabConfigUtility.TabIndex = 10;
		this.TabPgLineItems.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgLineItems = this.TabPgLineItems;
		location = new System.Drawing.Point(4, 22);
		tabPgLineItems.Location = location;
		System.Windows.Forms.TabPage tabPgLineItems2 = this.TabPgLineItems;
		margin = new System.Windows.Forms.Padding(0);
		tabPgLineItems2.Margin = margin;
		this.TabPgLineItems.Name = "TabPgLineItems";
		System.Windows.Forms.TabPage tabPgLineItems3 = this.TabPgLineItems;
		size = new System.Drawing.Size(1020, 530);
		tabPgLineItems3.Size = size;
		this.TabPgLineItems.TabIndex = 0;
		this.TabPgLineItems.Text = "Offline POS Sync";
		this.TabPgLineItems.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.lnkCancelDB);
		this.GroupBox3.Controls.Add(this.lnkDBName);
		this.GroupBox3.Controls.Add(this.lnkCancelServer);
		this.GroupBox3.Controls.Add(this.lnkServer);
		this.GroupBox3.Controls.Add(this.lblPendingInvoices);
		this.GroupBox3.Controls.Add(this.btnResolvePendingSessions);
		this.GroupBox3.Controls.Add(this.grpLastTransfers);
		this.GroupBox3.Controls.Add(this.cmbDataBases);
		this.GroupBox3.Controls.Add(this.cmbServer);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.btnTest);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.btnSalesTrasfer);
		this.GroupBox3.Controls.Add(this.btnConfigTransfer);
		this.GroupBox3.Controls.Add(this.grpChangeSchedule);
		this.GroupBox3.Controls.Add(this.grpAddSchedule);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(-4, 3);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1017, 524);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		this.lnkCancelDB.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.lnkCancelDB;
		location = new System.Drawing.Point(205, 107);
		linkLabel.Location = location;
		this.lnkCancelDB.Name = "lnkCancelDB";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lnkCancelDB;
		size = new System.Drawing.Size(40, 13);
		linkLabel2.Size = size;
		this.lnkCancelDB.TabIndex = 12;
		this.lnkCancelDB.TabStop = true;
		this.lnkCancelDB.Text = "Cancel";
		this.lnkCancelDB.Visible = false;
		this.lnkDBName.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel3 = this.lnkDBName;
		location = new System.Drawing.Point(70, 105);
		linkLabel3.Location = location;
		this.lnkDBName.Name = "lnkDBName";
		System.Windows.Forms.LinkLabel linkLabel4 = this.lnkDBName;
		size = new System.Drawing.Size(105, 13);
		linkLabel4.Size = size;
		this.lnkDBName.TabIndex = 11;
		this.lnkDBName.TabStop = true;
		this.lnkDBName.Text = "Edit Database Name";
		this.lnkDBName.Visible = false;
		this.lnkCancelServer.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel5 = this.lnkCancelServer;
		location = new System.Drawing.Point(205, 52);
		linkLabel5.Location = location;
		this.lnkCancelServer.Name = "lnkCancelServer";
		System.Windows.Forms.LinkLabel linkLabel6 = this.lnkCancelServer;
		size = new System.Drawing.Size(40, 13);
		linkLabel6.Size = size;
		this.lnkCancelServer.TabIndex = 10;
		this.lnkCancelServer.TabStop = true;
		this.lnkCancelServer.Text = "Cancel";
		this.lnkServer.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel7 = this.lnkServer;
		location = new System.Drawing.Point(70, 52);
		linkLabel7.Location = location;
		this.lnkServer.Name = "lnkServer";
		System.Windows.Forms.LinkLabel linkLabel8 = this.lnkServer;
		size = new System.Drawing.Size(90, 13);
		linkLabel8.Size = size;
		this.lnkServer.TabIndex = 8;
		this.lnkServer.TabStop = true;
		this.lnkServer.Text = "Edit Server Name";
		this.lblPendingInvoices.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblPendingInvoices;
		location = new System.Drawing.Point(524, 47);
		label5.Location = location;
		this.lblPendingInvoices.Name = "lblPendingInvoices";
		System.Windows.Forms.Label label6 = this.lblPendingInvoices;
		size = new System.Drawing.Size(89, 13);
		label6.Size = size;
		this.lblPendingInvoices.TabIndex = 1;
		this.lblPendingInvoices.Text = "Pending Invoices";
		this.lblPendingInvoices.Visible = false;
		this.btnResolvePendingSessions.Enabled = false;
		System.Windows.Forms.Button button25 = this.btnResolvePendingSessions;
		location = new System.Drawing.Point(6, 255);
		button25.Location = location;
		this.btnResolvePendingSessions.Name = "btnResolvePendingSessions";
		System.Windows.Forms.Button button26 = this.btnResolvePendingSessions;
		size = new System.Drawing.Size(239, 38);
		button26.Size = size;
		this.btnResolvePendingSessions.TabIndex = 6;
		this.btnResolvePendingSessions.Text = "Resolve Pending Sessions";
		this.btnResolvePendingSessions.UseVisualStyleBackColor = true;
		this.grpLastTransfers.Controls.Add(this.lblSale);
		this.grpLastTransfers.Controls.Add(this.lblConfig);
		this.grpLastTransfers.Controls.Add(this.Label7);
		this.grpLastTransfers.Controls.Add(this.lblSaleTransfered);
		System.Windows.Forms.GroupBox groupBox3 = this.grpLastTransfers;
		location = new System.Drawing.Point(262, 19);
		groupBox3.Location = location;
		this.grpLastTransfers.Name = "grpLastTransfers";
		System.Windows.Forms.GroupBox groupBox4 = this.grpLastTransfers;
		size = new System.Drawing.Size(243, 78);
		groupBox4.Size = size;
		this.grpLastTransfers.TabIndex = 5;
		this.grpLastTransfers.TabStop = false;
		this.grpLastTransfers.Text = "Last Transfers On";
		this.lblSale.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblSale;
		location = new System.Drawing.Point(84, 28);
		label7.Location = location;
		this.lblSale.Name = "lblSale";
		System.Windows.Forms.Label label8 = this.lblSale;
		size = new System.Drawing.Size(0, 13);
		label8.Size = size;
		this.lblSale.TabIndex = 0;
		this.lblConfig.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblConfig;
		location = new System.Drawing.Point(84, 57);
		label9.Location = location;
		this.lblConfig.Name = "lblConfig";
		System.Windows.Forms.Label label10 = this.lblConfig;
		size = new System.Drawing.Size(0, 13);
		label10.Size = size;
		this.lblConfig.TabIndex = 0;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(6, 57);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(69, 13);
		label12.Size = size;
		this.Label7.TabIndex = 0;
		this.Label7.Text = "Configuration";
		this.lblSaleTransfered.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblSaleTransfered;
		location = new System.Drawing.Point(6, 28);
		label13.Location = location;
		this.lblSaleTransfered.Name = "lblSaleTransfered";
		System.Windows.Forms.Label label14 = this.lblSaleTransfered;
		size = new System.Drawing.Size(28, 13);
		label14.Size = size;
		this.lblSaleTransfered.TabIndex = 0;
		this.lblSaleTransfered.Text = "Sale";
		this.btnSalesTrasfer.Enabled = false;
		System.Windows.Forms.Button button27 = this.btnSalesTrasfer;
		location = new System.Drawing.Point(6, 211);
		button27.Location = location;
		this.btnSalesTrasfer.Name = "btnSalesTrasfer";
		System.Windows.Forms.Button button28 = this.btnSalesTrasfer;
		size = new System.Drawing.Size(239, 38);
		button28.Size = size;
		this.btnSalesTrasfer.TabIndex = 4;
		this.btnSalesTrasfer.Text = "Export Sales Data";
		this.btnSalesTrasfer.UseVisualStyleBackColor = true;
		this.grpChangeSchedule.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grpChangeSchedule.Controls.Add(this.btnDeleteSchedule);
		this.grpChangeSchedule.Controls.Add(this.btnChangeSchedule);
		this.grpChangeSchedule.Controls.Add(this.lnkScheduleTime);
		this.grpChangeSchedule.Controls.Add(this.Label8);
		System.Windows.Forms.GroupBox groupBox5 = this.grpChangeSchedule;
		location = new System.Drawing.Point(822, 19);
		groupBox5.Location = location;
		this.grpChangeSchedule.Name = "grpChangeSchedule";
		System.Windows.Forms.GroupBox groupBox6 = this.grpChangeSchedule;
		size = new System.Drawing.Size(189, 86);
		groupBox6.Size = size;
		this.grpChangeSchedule.TabIndex = 7;
		this.grpChangeSchedule.TabStop = false;
		this.grpChangeSchedule.Visible = false;
		System.Windows.Forms.Button button29 = this.btnDeleteSchedule;
		location = new System.Drawing.Point(108, 56);
		button29.Location = location;
		this.btnDeleteSchedule.Name = "btnDeleteSchedule";
		System.Windows.Forms.Button button30 = this.btnDeleteSchedule;
		size = new System.Drawing.Size(75, 23);
		button30.Size = size;
		this.btnDeleteSchedule.TabIndex = 3;
		this.btnDeleteSchedule.Text = "Delete";
		this.btnDeleteSchedule.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnChangeSchedule;
		location = new System.Drawing.Point(9, 56);
		button31.Location = location;
		this.btnChangeSchedule.Name = "btnChangeSchedule";
		System.Windows.Forms.Button button32 = this.btnChangeSchedule;
		size = new System.Drawing.Size(75, 23);
		button32.Size = size;
		this.btnChangeSchedule.TabIndex = 2;
		this.btnChangeSchedule.Text = "Change";
		this.btnChangeSchedule.UseVisualStyleBackColor = true;
		this.lnkScheduleTime.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel9 = this.lnkScheduleTime;
		location = new System.Drawing.Point(158, 16);
		linkLabel9.Location = location;
		this.lnkScheduleTime.Name = "lnkScheduleTime";
		System.Windows.Forms.LinkLabel linkLabel10 = this.lnkScheduleTime;
		size = new System.Drawing.Size(19, 13);
		linkLabel10.Size = size;
		this.lnkScheduleTime.TabIndex = 1;
		this.lnkScheduleTime.TabStop = true;
		this.lnkScheduleTime.Text = "15";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label8;
		location = new System.Drawing.Point(6, 16);
		label15.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label16 = this.Label8;
		size = new System.Drawing.Size(145, 13);
		label16.Size = size;
		this.Label8.TabIndex = 0;
		this.Label8.Text = "Transfer schedule in minutes:";
		this.grpAddSchedule.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grpAddSchedule.Controls.Add(this.btnAddSchedule);
		this.grpAddSchedule.Controls.Add(this.Label6);
		System.Windows.Forms.GroupBox groupBox7 = this.grpAddSchedule;
		location = new System.Drawing.Point(822, 19);
		groupBox7.Location = location;
		this.grpAddSchedule.Name = "grpAddSchedule";
		System.Windows.Forms.GroupBox groupBox8 = this.grpAddSchedule;
		size = new System.Drawing.Size(189, 86);
		groupBox8.Size = size;
		this.grpAddSchedule.TabIndex = 7;
		this.grpAddSchedule.TabStop = false;
		System.Windows.Forms.Button button33 = this.btnAddSchedule;
		location = new System.Drawing.Point(6, 56);
		button33.Location = location;
		this.btnAddSchedule.Name = "btnAddSchedule";
		System.Windows.Forms.Button button34 = this.btnAddSchedule;
		size = new System.Drawing.Size(177, 23);
		button34.Size = size;
		this.btnAddSchedule.TabIndex = 4;
		this.btnAddSchedule.Text = "Add New";
		this.btnAddSchedule.UseVisualStyleBackColor = true;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label6;
		location = new System.Drawing.Point(6, 16);
		label17.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label18 = this.Label6;
		size = new System.Drawing.Size(162, 13);
		label18.Size = size;
		this.Label6.TabIndex = 2;
		this.Label6.Text = "No sales transfer schedule found";
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 530);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "Sales Transfer History";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.grpClearSales);
		this.GroupBox1.Controls.Add(this.GroupBox7);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(2, 3);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(1017, 524);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.grpClearSales.Controls.Add(this.lblLastDtae);
		this.grpClearSales.Controls.Add(this.btnClearSales);
		this.grpClearSales.Controls.Add(this.dtpClearSales);
		this.grpClearSales.Enabled = false;
		System.Windows.Forms.GroupBox groupBox11 = this.grpClearSales;
		location = new System.Drawing.Point(514, 19);
		groupBox11.Location = location;
		this.grpClearSales.Name = "grpClearSales";
		System.Windows.Forms.GroupBox groupBox12 = this.grpClearSales;
		size = new System.Drawing.Size(303, 62);
		groupBox12.Size = size;
		this.grpClearSales.TabIndex = 16;
		this.grpClearSales.TabStop = false;
		this.grpClearSales.Text = "Clear Transferred Sales";
		this.lblLastDtae.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblLastDtae;
		location = new System.Drawing.Point(6, 29);
		label19.Location = location;
		this.lblLastDtae.Name = "lblLastDtae";
		System.Windows.Forms.Label label20 = this.lblLastDtae;
		size = new System.Drawing.Size(53, 13);
		label20.Size = size;
		this.lblLastDtae.TabIndex = 3;
		this.lblLastDtae.Text = "Last Date";
		System.Windows.Forms.Button button35 = this.btnClearSales;
		location = new System.Drawing.Point(208, 25);
		button35.Location = location;
		this.btnClearSales.Name = "btnClearSales";
		System.Windows.Forms.Button button36 = this.btnClearSales;
		size = new System.Drawing.Size(75, 23);
		button36.Size = size;
		this.btnClearSales.TabIndex = 1;
		this.btnClearSales.Text = "Clear";
		this.btnClearSales.UseVisualStyleBackColor = true;
		this.dtpClearSales.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpClearSales;
		location = new System.Drawing.Point(76, 25);
		dateTimePicker.Location = location;
		this.dtpClearSales.Name = "dtpClearSales";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpClearSales;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker2.Size = size;
		this.dtpClearSales.TabIndex = 0;
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox7.Controls.Add(this.grdEmail);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox7;
		location = new System.Drawing.Point(5, 101);
		groupBox13.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox7;
		size = new System.Drawing.Size(1006, 383);
		groupBox14.Size = size;
		this.GroupBox7.TabIndex = 15;
		this.GroupBox7.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(10, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdEmail;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(990, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 14;
		this.grdEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdEmail.AutomaticSort = false;
		gridEXLayout.LayoutString = resources.GetString("grdEmail_DesignTimeLayout.LayoutString");
		this.grdEmail.DesignTimeLayout = gridEXLayout;
		this.grdEmail.EmptyRows = true;
		this.grdEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdEmail.GroupByBoxVisible = false;
		this.grdEmail.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdEmail;
		location = new System.Drawing.Point(9, 50);
		gridEX.Location = location;
		this.grdEmail.Name = "grdEmail";
		this.grdEmail.RecordNavigator = true;
		this.grdEmail.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdEmail;
		size = new System.Drawing.Size(990, 325);
		gridEX2.Size = size;
		this.grdEmail.TabIndex = 13;
		this.grdEmail.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdEmail.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdEmail.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.GroupBox2.Controls.Add(this.Button1);
		this.GroupBox2.Controls.Add(this.Label4);
		this.GroupBox2.Controls.Add(this.lbl_from);
		this.GroupBox2.Controls.Add(this.DateTimePicker2);
		this.GroupBox2.Controls.Add(this.DateTimePicker1);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox2;
		location = new System.Drawing.Point(6, 19);
		groupBox15.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox2;
		size = new System.Drawing.Size(483, 62);
		groupBox16.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Date Range";
		System.Windows.Forms.Button button37 = this.Button1;
		location = new System.Drawing.Point(383, 25);
		button37.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button38 = this.Button1;
		size = new System.Drawing.Size(75, 23);
		button38.Size = size;
		this.Button1.TabIndex = 1;
		this.Button1.Text = "Get History";
		this.Button1.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label4;
		location = new System.Drawing.Point(192, 29);
		label21.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label22 = this.Label4;
		size = new System.Drawing.Size(20, 13);
		label22.Size = size;
		this.Label4.TabIndex = 2;
		this.Label4.Text = "To";
		this.lbl_from.AutoSize = true;
		System.Windows.Forms.Label label23 = this.lbl_from;
		location = new System.Drawing.Point(18, 29);
		label23.Location = location;
		this.lbl_from.Name = "lbl_from";
		System.Windows.Forms.Label label24 = this.lbl_from;
		size = new System.Drawing.Size(33, 13);
		label24.Size = size;
		this.lbl_from.TabIndex = 2;
		this.lbl_from.Text = "From ";
		this.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.DateTimePicker2;
		location = new System.Drawing.Point(221, 25);
		dateTimePicker3.Location = location;
		this.DateTimePicker2.Name = "DateTimePicker2";
		this.DateTimePicker2.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.DateTimePicker2;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker4.Size = size;
		this.DateTimePicker2.TabIndex = 1;
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.DateTimePicker1;
		location = new System.Drawing.Point(57, 25);
		dateTimePicker5.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		this.DateTimePicker1.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.DateTimePicker1;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker6.Size = size;
		this.DateTimePicker1.TabIndex = 0;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.DateTimePicker1;
		System.DateTime value = new System.DateTime(2011, 11, 21, 0, 0, 0, 0);
		dateTimePicker7.Value = value;
		this.TabPage2.Controls.Add(this.GroupBox4);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		margin = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = margin;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(1020, 530);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 2;
		this.TabPage2.Text = "Configuration Transfer History";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.GroupBox6);
		this.GroupBox4.Controls.Add(this.GroupBox5);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox4;
		location = new System.Drawing.Point(2, 3);
		groupBox17.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox4;
		size = new System.Drawing.Size(1017, 524);
		groupBox18.Size = size;
		this.GroupBox4.TabIndex = 3;
		this.GroupBox4.TabStop = false;
		this.GroupBox6.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox6.Controls.Add(this.GridEX1);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox6;
		location = new System.Drawing.Point(5, 93);
		groupBox19.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox6;
		size = new System.Drawing.Size(1006, 383);
		groupBox20.Size = size;
		this.GroupBox6.TabIndex = 15;
		this.GroupBox6.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.GridEX1;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(990, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 14;
		this.GridEX1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GridEX1.AutomaticSort = false;
		gridEXLayout2.LayoutString = resources.GetString("GridEX1_DesignTimeLayout.LayoutString");
		this.GridEX1.DesignTimeLayout = gridEXLayout2;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.GridEX1;
		location = new System.Drawing.Point(5, 50);
		gridEX3.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RecordNavigator = true;
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.GridEX1;
		size = new System.Drawing.Size(990, 325);
		gridEX4.Size = size;
		this.GridEX1.TabIndex = 13;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GridEX1.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.GroupBox5.Controls.Add(this.btnconfigHistory);
		this.GroupBox5.Controls.Add(this.lbl_to);
		this.GroupBox5.Controls.Add(this.lblfromm);
		this.GroupBox5.Controls.Add(this.DateTimePicker3);
		this.GroupBox5.Controls.Add(this.DateTimePicker4);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox5;
		location = new System.Drawing.Point(8, 19);
		groupBox21.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox5;
		size = new System.Drawing.Size(480, 62);
		groupBox22.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Date Range";
		System.Windows.Forms.Button button39 = this.btnconfigHistory;
		location = new System.Drawing.Point(385, 25);
		button39.Location = location;
		this.btnconfigHistory.Name = "btnconfigHistory";
		System.Windows.Forms.Button button40 = this.btnconfigHistory;
		size = new System.Drawing.Size(75, 23);
		button40.Size = size;
		this.btnconfigHistory.TabIndex = 1;
		this.btnconfigHistory.Text = "Get History";
		this.btnconfigHistory.UseVisualStyleBackColor = true;
		this.lbl_to.AutoSize = true;
		System.Windows.Forms.Label label25 = this.lbl_to;
		location = new System.Drawing.Point(192, 29);
		label25.Location = location;
		this.lbl_to.Name = "lbl_to";
		System.Windows.Forms.Label label26 = this.lbl_to;
		size = new System.Drawing.Size(20, 13);
		label26.Size = size;
		this.lbl_to.TabIndex = 2;
		this.lbl_to.Text = "To";
		this.lblfromm.AutoSize = true;
		System.Windows.Forms.Label label27 = this.lblfromm;
		location = new System.Drawing.Point(18, 29);
		label27.Location = location;
		this.lblfromm.Name = "lblfromm";
		System.Windows.Forms.Label label28 = this.lblfromm;
		size = new System.Drawing.Size(33, 13);
		label28.Size = size;
		this.lblfromm.TabIndex = 2;
		this.lblfromm.Text = "From ";
		this.DateTimePicker3.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.DateTimePicker3;
		location = new System.Drawing.Point(221, 25);
		dateTimePicker8.Location = location;
		this.DateTimePicker3.Name = "DateTimePicker3";
		this.DateTimePicker3.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.DateTimePicker3;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker9.Size = size;
		this.DateTimePicker3.TabIndex = 1;
		this.DateTimePicker4.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.DateTimePicker4;
		location = new System.Drawing.Point(57, 25);
		dateTimePicker10.Location = location;
		this.DateTimePicker4.Name = "DateTimePicker4";
		this.DateTimePicker4.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.DateTimePicker4;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker11.Size = size;
		this.DateTimePicker4.TabIndex = 0;
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.DateTimePicker4;
		value = new System.DateTime(2011, 11, 21, 0, 0, 0, 0);
		dateTimePicker12.Value = value;
		this.TabPage3.Controls.Add(this.btnDeleteLog);
		this.TabPage3.Controls.Add(this.Button2);
		this.TabPage3.Controls.Add(this.GroupBox8);
		System.Windows.Forms.TabPage tabPage7 = this.TabPage3;
		location = new System.Drawing.Point(4, 22);
		tabPage7.Location = location;
		this.TabPage3.Name = "TabPage3";
		System.Windows.Forms.TabPage tabPage8 = this.TabPage3;
		margin = new System.Windows.Forms.Padding(3);
		tabPage8.Padding = margin;
		System.Windows.Forms.TabPage tabPage9 = this.TabPage3;
		size = new System.Drawing.Size(1020, 530);
		tabPage9.Size = size;
		this.TabPage3.TabIndex = 3;
		this.TabPage3.Text = "System Event Log";
		this.TabPage3.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button41 = this.btnDeleteLog;
		location = new System.Drawing.Point(873, 27);
		button41.Location = location;
		this.btnDeleteLog.Name = "btnDeleteLog";
		System.Windows.Forms.Button button42 = this.btnDeleteLog;
		size = new System.Drawing.Size(129, 23);
		button42.Size = size;
		this.btnDeleteLog.TabIndex = 18;
		this.btnDeleteLog.Text = "Delete Log";
		this.btnDeleteLog.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button43 = this.Button2;
		location = new System.Drawing.Point(739, 27);
		button43.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button44 = this.Button2;
		size = new System.Drawing.Size(127, 24);
		button44.Size = size;
		this.Button2.TabIndex = 1;
		this.Button2.Text = "Get History";
		this.Button2.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox8.Controls.Add(this.GrdEventLOg);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox8;
		location = new System.Drawing.Point(7, 57);
		groupBox23.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox8;
		size = new System.Drawing.Size(1006, 437);
		groupBox24.Size = size;
		this.GroupBox8.TabIndex = 17;
		this.GroupBox8.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.GrdEventLOg;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(990, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar3.TabIndex = 14;
		this.GrdEventLOg.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GrdEventLOg.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GrdEventLOg.AutomaticSort = false;
		gridEXLayout3.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.GrdEventLOg.DesignTimeLayout = gridEXLayout3;
		this.GrdEventLOg.EmptyRows = true;
		this.GrdEventLOg.FilterMode = Janus.Windows.GridEX.FilterMode.Manual;
		this.GrdEventLOg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.GrdEventLOg.GroupByBoxVisible = false;
		this.GrdEventLOg.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX grdEventLOg = this.GrdEventLOg;
		location = new System.Drawing.Point(5, 50);
		grdEventLOg.Location = location;
		this.GrdEventLOg.Name = "GrdEventLOg";
		this.GrdEventLOg.RecordNavigator = true;
		this.GrdEventLOg.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX grdEventLOg2 = this.GrdEventLOg;
		size = new System.Drawing.Size(990, 381);
		grdEventLOg2.Size = size;
		this.GrdEventLOg.TabIndex = 13;
		this.GrdEventLOg.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GrdEventLOg.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GrdEventLOg.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 606);
		this.ClientSize = size;
		this.Controls.Add(this.TabConfigUtility);
		this.Controls.Add(this.Panel3);
		this.KeyPreview = true;
		this.Name = "frmConfigurationTransferUtility";
		this.Text = "Offline POS Synchronization";
		this.Panel3.ResumeLayout(false);
		this.TabConfigUtility.ResumeLayout(false);
		this.TabPgLineItems.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.grpLastTransfers.ResumeLayout(false);
		this.grpLastTransfers.PerformLayout();
		this.grpChangeSchedule.ResumeLayout(false);
		this.grpChangeSchedule.PerformLayout();
		this.grpAddSchedule.ResumeLayout(false);
		this.grpAddSchedule.PerformLayout();
		this.TabPage1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpClearSales.ResumeLayout(false);
		this.grpClearSales.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdEmail).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.TabPage3.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GrdEventLOg).EndInit();
		this.ResumeLayout(false);
	}

	private void btnTransfer_Click(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbServer.Text.Trim(), string.Empty, TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please enter server name");
			cmbServer.Focus();
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbDataBases.Text.Trim(), string.Empty, TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please enter database name");
			cmbDataBases.Focus();
		}
		else
		{
			if (ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to import configuration data from selected database?", MessageBoxDefaultButton.Button1) != DialogResult.Yes)
			{
				return;
			}
			OfflinePOSConfigDAL offlinePOSConfigDAL = new OfflinePOSConfigDAL();
			try
			{
				btnConfigTransfer.Enabled = false;
				frmProgressBar_Dynamic frmPrgBar = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Creating link server", "Importing Configuration");
				if (offlinePOSConfigDAL.importConfiguration(ConFrom.ConnectionString, ConTo.ConnectionString, ref frmPrgBar, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.GetSystemConfigurationValue("PushDiffPriceOfflineTill"), global::Utility.Utility.GetSystemConfigurationValue("ImportConfigWhileLogin"), ModUtlVariables.gObjUserInfo.POSCode, "OfflineTill"))
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Configuration has been tranfered successfully");
					string empty = string.Empty;
					empty = "SELECT MAX(TransferDate) FROM tblConfigurationTransferHistory";
					lblConfig.Text = SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null).ToString();
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Could not transfer configuration please try again.");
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
				btnConfigTransfer.Enabled = true;
				ReSetConnection();
			}
		}
	}

	public void ReSetConnection()
	{
		try
		{
			string connectionString = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
			if (!connectionString.Contains("Data Source"))
			{
				connectionString = global::Utility.Utility.SymmetricEncryption.Decrypt(connectionString, "f");
				SQLHelper.CON_STR = connectionString;
			}
			else
			{
				SQLHelper.CON_STR = SQLHelper.CON_STR;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmConfigurationTransferUtility_Load(object sender, EventArgs e)
	{
		try
		{
			cmbServer.Enabled = false;
			cmbDataBases.Enabled = false;
			lblPendingInvoices.Visible = false;
			lnkCancelDB.Visible = false;
			lnkCancelServer.Visible = false;
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR.ToString());
			strUsername = sqlConnectionStringBuilder.UserID;
			strPassword = sqlConnectionStringBuilder.Password;
			try
			{
				string empty = string.Empty;
				if (ConfigurationManager.AppSettings["ShopServerInfo"] == null)
				{
					empty = new OfflinePOSConfigDAL().GetShopServerInfo();
					string[] array = empty.Split(';');
					if (array.Length == 2)
					{
						cmbServer.Text = array[0];
						cmbDataBases.Text = array[1];
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Shop Server information is missing");
					}
				}
				else
				{
					string[] array2 = ConfigurationManager.AppSettings["ShopServerInfo"].Split(',');
					if (array2.Length == 2)
					{
						cmbServer.Text = array2[0];
						cmbDataBases.Text = array2[1];
					}
					else
					{
						empty = new OfflinePOSConfigDAL().GetShopServerInfo();
						string[] array = empty.Split(';');
						if (array.Length == 2)
						{
							cmbServer.Text = array[0];
							cmbDataBases.Text = array[1];
						}
						else
						{
							ModUtlGlobalFunctions.ShowInformationMessage("Shop Server information is missing");
						}
					}
				}
				string commandText = "SELECT MAX(TransferDate) FROM tblConfigurationTransferHistory";
				lblConfig.Text = SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null).ToString();
				commandText = "SELECT MAX(TransferDate) FROM tblSalesTransferHistory";
				lblSale.Text = SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null).ToString();
				dtpClearSales.MaxDate = Conversions.ToDate(lblSale.Text.ToString());
				if (File.Exists(ModUtlVariables.gstrReportPath + "\\..\\OfflineSchedule.txt"))
				{
					lnkScheduleTime.Text = Conversions.ToString(Conversion.Val(File.ReadAllText(ModUtlVariables.gstrReportPath + "\\..\\OfflineSchedule.txt").ToString()));
					grpChangeSchedule.Visible = true;
					grpAddSchedule.Visible = false;
				}
				else
				{
					grpChangeSchedule.Visible = false;
					grpAddSchedule.Visible = true;
				}
				btnConfigTransfer.Text = "Import Configurations to Till";
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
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

	private void cmbServer_SelectedIndexChanged(object sender, EventArgs e)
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

	private void frmDefArea_KeyDown(object sender, KeyEventArgs e)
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

	private void btnTest_Click(object sender, EventArgs e)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbServer.Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbDataBases.Text.Trim(), string.Empty, TextCompare: false) == 0))
			{
				btnConfigTransfer.Enabled = false;
				btnSalesTrasfer.Enabled = false;
				ModUtlGlobalFunctions.ShowErrorMessage("Test connection failed.\nShop server not defined.");
				return;
			}
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.DataSource = cmbServer.Text.Trim();
			sqlConnectionStringBuilder.InitialCatalog = cmbDataBases.Text.Trim();
			sqlConnectionStringBuilder.UserID = strUsername;
			sqlConnectionStringBuilder.Password = strPassword;
			SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString());
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Cursor = Cursors.WaitCursor;
			ModUtlGlobalFunctions.ShowProgressBar("Establishing Connection....", this);
			Application.DoEvents();
			sqlConnection.Open();
			ConTo.ConnectionString = sqlConnectionStringBuilder.ToString();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			ModUtlGlobalFunctions.EndProgressBar(this);
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowInformationMessage("Test connection succeeded.");
			sqlConnection.Close();
			btnConfigTransfer.Enabled = true;
			if (CheckingPendingOpenSessions())
			{
				btnSalesTrasfer.Enabled = false;
				btnResolvePendingSessions.Enabled = true;
			}
			else
			{
				btnResolvePendingSessions.Enabled = false;
				btnSalesTrasfer.Enabled = true;
			}
			lblPendingInvoices.Text = "Pending Sales: " + PendingSales() + "";
			lblPendingInvoices.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			ModUtlGlobalFunctions.EndProgressBar(this);
			Cursor = Cursors.Default;
			btnConfigTransfer.Enabled = false;
			btnSalesTrasfer.Enabled = false;
			ModUtlGlobalFunctions.ShowErrorMessage("Test connection failed.\n" + ex2.Message);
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

	private void Button1_Click(object sender, EventArgs e)
	{
		SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
		DateTime dateTime = default(DateTime);
		DateTime dateTime2 = default(DateTime);
		try
		{
			if (DateTimePicker1.Checked)
			{
				dateTime = Conversions.ToDate(DateTimePicker1.Text + " 00:00");
			}
			if (DateTimePicker2.Checked)
			{
				dateTime2 = Conversions.ToDate(DateTimePicker2.Text + " 23:59");
			}
			if (DateTimePicker1.Checked & DateTimePicker2.Checked)
			{
				if (DateTime.Compare(DateTimePicker1.Value, DateTimePicker2.Value) > 0)
				{
					Interaction.MsgBox("To date cannot be less than from date", MsgBoxStyle.Critical);
					return;
				}
				grdEmail.DataSource = saleAndReturnDAL.GetSaleTransferHistory(dateTime, dateTime2);
				grdEmail.AutoSizeColumns();
			}
			else if (DateTime.Compare(dateTime, DateTime.MinValue) != 0)
			{
				grdEmail.DataSource = saleAndReturnDAL.GetSaleTransferHistory(dateTime, DateTime.MinValue);
				grdEmail.AutoSizeColumns();
			}
			else if (DateTime.Compare(dateTime2, DateTime.MinValue) != 0)
			{
				grdEmail.DataSource = saleAndReturnDAL.GetSaleTransferHistory(DateTime.MinValue, dateTime2);
				grdEmail.AutoSizeColumns();
			}
			else
			{
				grdEmail.DataSource = saleAndReturnDAL.GetSaleTransferHistory(DateTime.MinValue, DateTime.MinValue);
				grdEmail.AutoSizeColumns();
			}
			if (grdEmail.RowCount > 0)
			{
				grpClearSales.Enabled = true;
			}
			else
			{
				grpClearSales.Enabled = false;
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

	public void TransferSales(string Condition = "")
	{
		frmProgressBar_Dynamic frmPrgBar = default(frmProgressBar_Dynamic);
		try
		{
			Cursor = Cursors.WaitCursor;
			if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, Condition))
			{
				OfflinePOSConfigDAL offlinePOSConfigDAL = new OfflinePOSConfigDAL();
				frmPrgBar = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Checking Sales data");
				if (offlinePOSConfigDAL.TransferSales(ConTo.ConnectionString, ConFrom.ConnectionString, ref frmPrgBar, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.UserID))
				{
					Cursor = Cursors.Default;
					ModUtlGlobalFunctions.ShowInformationMessage("Sales transfered successfully");
					string empty = string.Empty;
					empty = "SELECT MAX(TransferDate) FROM tblSalesTransferHistory";
					lblSale.Text = SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null).ToString();
					dtpClearSales.MaxDate = Conversions.ToDate(lblSale.Text);
					dtpClearSales.Value = Conversions.ToDate(lblSale.Text);
				}
				else
				{
					frmPrgBar.lblStatus.Text = "No sales found to transfer";
					Application.DoEvents();
					Cursor = Cursors.Default;
					ModUtlGlobalFunctions.ShowInformationMessage("No sales found to transfer");
				}
				if (!CheckingPendingOpenSessions())
				{
					btnSalesTrasfer.Enabled = true;
				}
				else
				{
					btnSalesTrasfer.Enabled = false;
				}
				lblPendingInvoices.Text = "Pending Invoices: " + PendingSales() + "";
				lblPendingInvoices.Visible = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			btnResolvePendingSessions.Enabled = true;
			btnSalesTrasfer.Enabled = false;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
			btnExit.Enabled = true;
			frmPrgBar?.Close();
			ReSetConnection();
		}
	}

	private void btnSalesTrasfer_Click(object sender, EventArgs e)
	{
		btnSalesTrasfer.Enabled = false;
		btnExit.Enabled = false;
		try
		{
			Cursor = Cursors.WaitCursor;
			TransferSales();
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
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)
			{
				string strMsgIfPhyAuditExists = "";
				FillModel("Delete");
				SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
				saleAndReturnDAL.Add(mobjModel, global::Utility.Utility.EnumActions.Delete, ref strMsgIfPhyAuditExists);
				string text = "";
				text = "DELETE FROM tblSalesTransferHistory WHERE SalesId = " + Conversions.ToString(mobjModel.SaleID);
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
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
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				DAL.DALReports dALReports = new DAL.DALReports();
				dataTable = dALReports.GetDataTable("select * from tblSales where sale_id=" + Conversions.ToString(Id));
				mobjModel = new SaleAndReturn();
				SaleAndReturn saleAndReturn = mobjModel;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) == 0)
				{
					saleAndReturn.SaleID = Id;
				}
				else
				{
					saleAndReturn.SaleID = 0;
				}
				saleAndReturn.POSInvoiceNo = string.Empty;
				saleAndReturn.Shop.ShopID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["shop_id"].ToString()));
				saleAndReturn.SaleDateTime = Conversions.ToDate(dataTable.Rows[0]["sale_date"].ToString());
				saleAndReturn.Customer.MemberID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["member_id"].ToString()));
				saleAndReturn.Customer.MemberName = dataTable.Rows[0]["Cust_name"].ToString();
				saleAndReturn.GrossTotal = Conversion.Val(dataTable.Rows[0]["Gt_Amount"].ToString());
				saleAndReturn.MarketingDiscount = Conversion.Val(dataTable.Rows[0]["Mark_Discount"].ToString());
				saleAndReturn.AdjustmentAmount = Conversion.Val(dataTable.Rows[0]["Adjustment_Amount"].ToString());
				saleAndReturn.VATAmount = Conversion.Val(dataTable.Rows[0]["Vat"].ToString());
				saleAndReturn.CreditCard.CreditCardID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["credit_card_id"].ToString()));
				saleAndReturn.NetTotal = Conversion.Val(dataTable.Rows[0]["nt_amount"].ToString());
				saleAndReturn.UserInfo.UserID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["user_id"].ToString()));
				saleAndReturn.UserInfo.POSCode = dataTable.Rows[0]["pos_code"].ToString();
				saleAndReturn.HoldingSaleID = 0;
				saleAndReturn.Employee.ShopEmployeeID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["employee_id"].ToString()));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TransType, "Cash Sales", TextCompare: false) == 0)
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Cash;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TransType, "Credit Card", TextCompare: false) == 0)
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.CreditCard;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TransType, "Credit Sales", TextCompare: false) == 0)
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Credit;
				}
				else
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Mixed;
				}
				saleAndReturn.BalanceAmount = Conversion.Val(dataTable.Rows[0]["cust_bal"].ToString());
				saleAndReturn.CreditCardAmount = Conversion.Val(dataTable.Rows[0]["card_amt"].ToString());
				saleAndReturn.CashAmount = Conversion.Val(dataTable.Rows[0]["cust_cash"].ToString());
				saleAndReturn.Comments = dataTable.Rows[0]["adjustment_comments"].ToString();
				saleAndReturn.IsMultiplePyaments = Conversion.Val(dataTable.Rows[0]["IsMultiplePayments"].ToString()) != 0.0;
				saleAndReturn.CreditAmount = new decimal(Conversion.Val(dataTable.Rows[0]["CreditAmount"].ToString()));
				saleAndReturn.ActivityLog.LogGroup = "Shop Activities";
				saleAndReturn.ActivityLog.ScreenTitle = "Sales and Return";
				saleAndReturn.ActivityLog.UserID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["user_id"].ToString()));
				saleAndReturn.ActivityLog.ShopID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["shop_id"].ToString()));
				saleAndReturn.CustomerShopID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["membershopid"].ToString()));
				saleAndReturn.NoOfCopies = 0;
				DataTable dataTable2 = dALReports.GetDataTable("select * from tblSalesLineItems where sale_id=" + Conversions.ToString(Id) + " and shop_id=" + Conversions.ToString(saleAndReturn.ActivityLog.ShopID));
				foreach (DataRow row in dataTable2.Rows)
				{
					SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(0, (int)Math.Round(Conversion.Val(row["product_item_id"].ToString())), Conversion.Val(row["Qty"].ToString()), Conversion.Val(row["Unit_Price"].ToString()), Conversion.Val(row["Taged_Price"].ToString()));
					double num = 0.0;
					SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
					num = 0.0;
					saleAndReturnItems2.ProductUnitDiscount = Conversion.Val(row["product_discount_amount"].ToString());
					saleAndReturnItems2.VATValue = Conversion.Val(row["pro_vat"].ToString());
					saleAndReturnItems2.AvgCost = Conversion.Val(row["avg_cost"].ToString());
					saleAndReturnItems2.ProductDiscountID = Conversion.Val(row["discount_id"].ToString());
					saleAndReturnItems2.CustomerDiscountPerUnit = Conversion.Val(row["mem_discount_amount"].ToString());
					saleAndReturnItems2.MarketingDiscountOnProduct = Conversion.Val(row["product_mkt_discount"].ToString());
					saleAndReturnItems2.AdjustmentOnProduct = Conversion.Val(row["product_adj_discount"].ToString());
					saleAndReturnItems2.ProductBatchNo = row["product_batch_no"].ToString();
					saleAndReturnItems2.Con_Factor = Conversion.Val(row["pro_weight"].ToString());
					saleAndReturnItems2 = null;
					if (saleAndReturnItems.Qty != 0.0)
					{
						saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
					}
				}
				saleAndReturn = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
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
		try
		{
			if (Process.GetProcessesByName("Candela").Length > 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Data can't be transfered when multiple Candela instance are runing\nPlease close other instances and try again");
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Resolve", TextCompare: false) == 0)
			{
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "Update tblOfflineTillSessions set status ='Error' where status ='InProgress'", null);
			}
			else if (CheckingPendingOpenSessions())
			{
				ModUtlGlobalFunctions.ShowValidationMessage("An other data transfer is already in progress from this machine");
				btnSalesTrasfer.Enabled = false;
				btnResolvePendingSessions.Enabled = true;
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

	private void btnconfigHistory_Click(object sender, EventArgs e)
	{
		SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
		DateTime dateTime = default(DateTime);
		DateTime dateTime2 = default(DateTime);
		try
		{
			if (DateTimePicker4.Checked)
			{
				dateTime = Conversions.ToDate(DateTimePicker4.Text + " 00:00");
			}
			if (DateTimePicker3.Checked)
			{
				dateTime2 = Conversions.ToDate(DateTimePicker3.Text + " 23:59");
			}
			if (DateTimePicker4.Checked & DateTimePicker3.Checked)
			{
				if (DateTime.Compare(DateTimePicker4.Value, DateTimePicker3.Value) > 0)
				{
					Interaction.MsgBox("To date cannot be less than from date", MsgBoxStyle.Critical);
					return;
				}
				GridEX1.DataSource = saleAndReturnDAL.GetConfigurationTransferHistory(dateTime, dateTime2);
				GridEX1.AutoSizeColumns();
			}
			else if (DateTime.Compare(dateTime, DateTime.MinValue) != 0)
			{
				GridEX1.DataSource = saleAndReturnDAL.GetConfigurationTransferHistory(dateTime, DateTime.MinValue);
				GridEX1.AutoSizeColumns();
			}
			else if (DateTime.Compare(dateTime2, DateTime.MinValue) != 0)
			{
				GridEX1.DataSource = saleAndReturnDAL.GetConfigurationTransferHistory(DateTime.MinValue, dateTime2);
				GridEX1.AutoSizeColumns();
			}
			else
			{
				GridEX1.DataSource = saleAndReturnDAL.GetConfigurationTransferHistory(DateTime.MinValue, DateTime.MinValue);
				GridEX1.AutoSizeColumns();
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

	private void btnClearSales_Click(object sender, EventArgs e)
	{
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				}
				if (dialogResult != DialogResult.Yes)
				{
					return;
				}
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Checking Sales data");
				DataTable dataTable = new DataTable();
				string empty = string.Empty;
				DateTime dateTime = default(DateTime);
				empty = "select * from (select *, (CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS MOP, '' as [Transfer Status] from tblSales where 1=1 and sale_id in (select salesid from tblSalesTransferHistory where TransferDate <= '" + Conversions.ToDate(dtpClearSales.Text + " 23:59").ToString() + "')  ) Sales ";
				dataTable = new DALReports().GetDataTable(empty);
				if (dataTable.Rows.Count > 0)
				{
					btnExit.Enabled = false;
					frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count;
					frmProgressBar_Dynamic2.lblStatus.Text = "Deleting sales";
					Application.DoEvents();
					foreach (DataRow row in dataTable.Rows)
					{
						Id = (int)Math.Round(Conversion.Val(row[0].ToString()));
						frmProgressBar_Dynamic2.lblStatus.Text = "Deleting sale no: " + Conversions.ToString(Id);
						Application.DoEvents();
						TransType = row[4].ToString();
						try
						{
							Delete();
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							frmProgressBar_Dynamic2.lblStatus.Text = "Error deleting sales no (" + Conversions.ToString(Id) + ") " + ex2.Message;
							Application.DoEvents();
							ModUtlGlobalFunctions.ShowErrorMessage("Error deleting sales no (" + Conversions.ToString(Id) + ") " + ex2.Message);
							ProjectData.ClearProjectError();
							return;
						}
						if (frmProgressBar_Dynamic2.PB.Maximum > frmProgressBar_Dynamic2.PB.Value)
						{
							frmProgressBar_Dynamic2.PB.Value = frmProgressBar_Dynamic2.PB.Value + 1;
						}
						Application.DoEvents();
					}
					frmProgressBar_Dynamic2.lblStatus.Text = "Sales deletetion process completed successfully";
					Application.DoEvents();
					ModUtlGlobalFunctions.ShowInformationMessage("Sales deleted successfully");
					Button1_Click(null, null);
				}
				else
				{
					frmProgressBar_Dynamic2.lblStatus.Text = "No sales found to delete";
					Application.DoEvents();
					ModUtlGlobalFunctions.ShowInformationMessage("No sales found to delete");
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				btnExit.Enabled = true;
				frmProgressBar_Dynamic2?.Close();
			}
		}
	}

	public object FillModelforPOCashFlowReport(string Condition = "")
	{
		checked
		{
			try
			{
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
				frmProgressBar_Dynamic2.lblStatus.Text = "Getting Data of POS Closing";
				Application.DoEvents();
				string strSql = "SELECT * FROM tblPOSCashFlowReport";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count > 0)
				{
					frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count;
					frmProgressBar_Dynamic2.lblStatus.Text = "Transferring POS Closing Data";
					Application.DoEvents();
					ModelDailyCashFlow modelDailyCashFlow2 = default(ModelDailyCashFlow);
					foreach (DataRow row in dataTable.Rows)
					{
						Id = (int)Math.Round(Conversion.Val(row[0].ToString()));
						frmProgressBar_Dynamic2.lblStatus.Text = "Transfering POS Closing: " + Conversions.ToString(Id);
						Application.DoEvents();
						ModelDailyCashFlow modelDailyCashFlow = modelDailyCashFlow2;
						modelDailyCashFlow.SDRID = Conversions.ToString(Conversion.Val(row["SDR_ID"].ToString()));
						modelDailyCashFlow.Shop.ShopID = (int)Math.Round(Conversion.Val(row["Shop_id"].ToString()));
						modelDailyCashFlow.SDRDate = Conversions.ToDate(row["SDR_Date"].ToString());
						modelDailyCashFlow.PosMsg = row["POS_Msg"].ToString();
						modelDailyCashFlow.POSCode = row["POS_Name"].ToString();
						modelDailyCashFlow.PhysicalCash5 = Conversions.ToDouble(row["Physical_Cash_5"].ToString());
						modelDailyCashFlow.PhysicalCash10 = Conversions.ToDouble(row["Physical_Cash_10"].ToString());
						modelDailyCashFlow.PhysicalCash20 = Conversions.ToDouble(row["Physical_Cash_20"].ToString());
						modelDailyCashFlow.PhysicalCash50 = Conversions.ToDouble(row["Physical_Cash_50"].ToString());
						modelDailyCashFlow.PhysicalCash100 = Conversions.ToDouble(row["Physical_Cash_100"].ToString());
						modelDailyCashFlow.PhysicalCash500 = Conversions.ToDouble(row["Physical_Cash_500"].ToString());
						modelDailyCashFlow.PhysicalCash1000 = Conversions.ToDouble(row["Physical_Cash_1000"].ToString());
						modelDailyCashFlow.PhysicalCash5000 = Conversions.ToDouble(row["Physical_Cash_5000"].ToString());
						modelDailyCashFlow.PhysicalCashOther = Conversions.ToDouble(row["Physical_Cash_Other"].ToString());
						modelDailyCashFlow.UpdatedOn = Conversions.ToDate(row["Updated_On"].ToString());
						modelDailyCashFlow.TransactionDate = Conversions.ToDate(row["Transaction_Time"].ToString());
						modelDailyCashFlow.ShiftName = row["Shift_Name"].ToString();
						modelDailyCashFlow.SumbittedCash = Conversions.ToDouble(row["Submitted_Cash"].ToString());
						modelDailyCashFlow.UserName = row["user_name"].ToString();
						modelDailyCashFlow.PhysicalCashTotal = modelDailyCashFlow.PhysicalCash5 * 5.0 + modelDailyCashFlow.PhysicalCash10 * 10.0 + modelDailyCashFlow.PhysicalCash20 * 20.0 + modelDailyCashFlow.PhysicalCash50 * 50.0 + modelDailyCashFlow.PhysicalCash100 * 100.0 + modelDailyCashFlow.PhysicalCash500 * 500.0 + modelDailyCashFlow.PhysicalCash1000 * 1000.0 + modelDailyCashFlow.PhysicalCash5000 * 5000.0 + modelDailyCashFlow.PhysicalCashOther;
						modelDailyCashFlow = null;
						objDAL.InsertData(modelDailyCashFlow2);
						if (frmProgressBar_Dynamic2.PB.Maximum > frmProgressBar_Dynamic2.PB.Value)
						{
							frmProgressBar_Dynamic2.PB.Value = frmProgressBar_Dynamic2.PB.Value + 1;
						}
						Application.DoEvents();
					}
					frmProgressBar_Dynamic2.lblStatus.Text = "POS Closing data transfered successfully";
					Application.DoEvents();
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("No data in POS Closing");
				}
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
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabConfigUtility.SelectedTab.Name, TabPage2.Name, TextCompare: false) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
					{
						GridEX1.Row = 0;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
					{
						if (GridEX1.Row > 0)
						{
							GridEX1.Row -= 1;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
					{
						if (GridEX1.Row >= 0)
						{
							GridEX1.Row += 1;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
					{
						GridEX1.Row = GridEX1.RowCount - 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdEmail.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdEmail.Row > 0)
					{
						grdEmail.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdEmail.Row >= 0)
					{
						grdEmail.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdEmail.Row = grdEmail.RowCount - 1;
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

	private void TabConfigUtility_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabConfigUtility.SelectedTab.Name, TabPage1.Name, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabConfigUtility.SelectedTab.Name, TabPage2.Name, TextCompare: false) == 0))
			{
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
			}
			else
			{
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private bool CheckingPendingOpenSessions()
	{
		string empty = string.Empty;
		int num = 0;
		try
		{
			empty = "SELECT COUNT(*) FROM tblOfflineTillSessions WHERE status <> 'Completed'";
			num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)));
			if (num > 0)
			{
				return true;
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

	public string PendingSales()
	{
		string empty = string.Empty;
		try
		{
			empty = "select count(*) from tblSales where sale_id > (SELECT ISNULL(MAX(SalesID),0) from tblSalesTransferHistory) OR sale_id in (Select salesid from tblSalesTransferHistory where status = 'InProgress')";
			return Convert.ToString(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int PendingSales(string ConnectionOffline)
	{
		string empty = string.Empty;
		try
		{
			empty = "select count(*) as Count from tblSales where sale_id > (SELECT ISNULL(MAX(SalesID),0) from tblSalesTransferHistory) OR sale_id in (Select salesid from tblSalesTransferHistory where status = 'InProgress')";
			return checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(ConnectionOffline, CommandType.Text, empty, null))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnResolvePendingSessions_Click(object sender, EventArgs e)
	{
		try
		{
			btnResolvePendingSessions.Enabled = false;
			TransferSales("Resolve");
			if (!CheckingPendingOpenSessions())
			{
				lblPendingInvoices.Visible = true;
				btnResolvePendingSessions.Enabled = false;
			}
			else
			{
				lblPendingInvoices.Visible = true;
				btnResolvePendingSessions.Enabled = true;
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

	private void btnChangeSchedule_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmOfflineSalesTransferSchedule, MyProject.Forms.frmOfflineSalesTransferSchedule.Name);
			DialogResult dialogResult = MyProject.Forms.frmOfflineSalesTransferSchedule.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				if (File.Exists(ModUtlVariables.gstrReportPath + "\\..\\OfflineSchedule.txt"))
				{
					lnkScheduleTime.Text = Conversions.ToString(Conversion.Val(File.ReadAllText(ModUtlVariables.gstrReportPath + "\\..\\OfflineSchedule.txt").ToString()));
					grpChangeSchedule.Visible = true;
					grpAddSchedule.Visible = false;
				}
				else
				{
					grpChangeSchedule.Visible = false;
					grpAddSchedule.Visible = true;
				}
				ModUtlGlobalFunctions.ShowInformationMessage("Please restart candela.");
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

	private void btnDeleteSchedule_Click(object sender, EventArgs e)
	{
		try
		{
			File.Delete(ModUtlVariables.gstrReportPath + "\\..\\OfflineSchedule.txt");
			grpChangeSchedule.Visible = false;
			grpAddSchedule.Visible = true;
			ModUtlGlobalFunctions.ShowInformationMessage("Please restart candela.");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabPage3_Click(object sender, EventArgs e)
	{
	}

	private void DateTimePicker4_ValueChanged(object sender, EventArgs e)
	{
	}

	private void DateTimePicker3_ValueChanged(object sender, EventArgs e)
	{
	}

	private void lblfromm_Click(object sender, EventArgs e)
	{
	}

	private void lbl_to_Click(object sender, EventArgs e)
	{
	}

	private void GroupBox5_Enter(object sender, EventArgs e)
	{
	}

	private void GridEX1_FormattingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void UiCtrlGridBar2_Load(object sender, EventArgs e)
	{
	}

	private void GroupBox6_Enter(object sender, EventArgs e)
	{
	}

	private void GroupBox4_Enter(object sender, EventArgs e)
	{
	}

	private void TabPage2_Click(object sender, EventArgs e)
	{
	}

	private void DateTimePicker1_ValueChanged(object sender, EventArgs e)
	{
	}

	private void DateTimePicker2_ValueChanged(object sender, EventArgs e)
	{
	}

	private void lbl_from_Click(object sender, EventArgs e)
	{
	}

	private void Label4_Click(object sender, EventArgs e)
	{
	}

	private void GroupBox2_Enter(object sender, EventArgs e)
	{
	}

	private void grdEmail_FormattingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void UiCtrlGridBar1_Load(object sender, EventArgs e)
	{
	}

	private void GroupBox7_Enter(object sender, EventArgs e)
	{
	}

	private void dtpClearSales_ValueChanged(object sender, EventArgs e)
	{
	}

	private void lblLastDtae_Click(object sender, EventArgs e)
	{
	}

	private void grpClearSales_Enter(object sender, EventArgs e)
	{
	}

	private void GroupBox1_Enter(object sender, EventArgs e)
	{
	}

	private void TabPage1_Click(object sender, EventArgs e)
	{
	}

	private void Label6_Click(object sender, EventArgs e)
	{
	}

	private void grpAddSchedule_Enter(object sender, EventArgs e)
	{
	}

	private void Label8_Click(object sender, EventArgs e)
	{
	}

	private void lnkScheduleTime_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
	}

	private void grpChangeSchedule_Enter(object sender, EventArgs e)
	{
	}

	private void lblSaleTransfered_Click(object sender, EventArgs e)
	{
	}

	private void Label7_Click(object sender, EventArgs e)
	{
	}

	private void lblConfig_Click(object sender, EventArgs e)
	{
	}

	private void lblSale_Click(object sender, EventArgs e)
	{
	}

	private void grpLastTransfers_Enter(object sender, EventArgs e)
	{
	}

	private void lblPendingInvoices_Click(object sender, EventArgs e)
	{
	}

	private void GroupBox3_Enter(object sender, EventArgs e)
	{
	}

	private void TabPgLineItems_Click(object sender, EventArgs e)
	{
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
	}

	private void Panel3_Paint(object sender, PaintEventArgs e)
	{
	}

	private void Label2_Click(object sender, EventArgs e)
	{
	}

	private void cmbDataBases_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void Label1_Click(object sender, EventArgs e)
	{
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		try
		{
			CheckSystemEventDetail();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void CheckSystemEventDetail()
	{
		try
		{
			string logEventName = "OfflineDataTransfer";
			GrdEventLOg.DataSource = global::Utility.Utility.GetSystemEventLog(logEventName, SQLHelper.CON_STR);
			GrdEventLOg.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnDeleteLog_Click(object sender, EventArgs e)
	{
		try
		{
			string logEventName = "OfflineDataTransfer";
			global::Utility.Utility.DeleteEventLog(logEventName, SQLHelper.CON_STR);
			CheckSystemEventDetail();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void lnkServer_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lnkServer.Text, "Edit Server Name", TextCompare: false) == 0)
			{
				cmbServer.Enabled = true;
				lnkServer.Text = "Update";
				lnkCancelServer.Visible = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbServer.Text.Trim(), "", TextCompare: false) != 0)
			{
				UpdateInfo();
				cmbServer.Enabled = false;
				lnkCancelServer.Visible = false;
				lnkServer.Text = "Edit Server Name";
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lnkServer.Focus();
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

	private void lnkCancelServer_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			cmbServer.Enabled = false;
			lnkCancelServer.Visible = false;
			lnkServer.Text = "Edit Server Name";
			string empty = string.Empty;
			if (ConfigurationManager.AppSettings["ShopServerInfo"] == null)
			{
				empty = new OfflinePOSConfigDAL().GetShopServerInfo();
				string[] array = empty.Split(';');
				if (array.Length == 2)
				{
					cmbServer.Text = array[0];
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Shop Server information is missing");
				}
			}
			else
			{
				string[] array2 = ConfigurationManager.AppSettings["ShopServerInfo"].Split(',');
				cmbServer.Text = array2[0];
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

	private bool UpdateInfo()
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + "Candela.exe.config"))
			{
				xmlDocument.Load(AppDomain.CurrentDomain.BaseDirectory + "Candela.exe.config");
				XmlNode documentElement = xmlDocument.DocumentElement;
				foreach (XmlElement item in documentElement)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Name, "appSettings", TextCompare: false) != 0)
					{
						continue;
					}
					foreach (XmlNode childNode in item.ChildNodes)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(childNode.Attributes[0].Value, "ShopServerInfo", TextCompare: false) == 0)
						{
							childNode.Attributes[1].Value = cmbServer.Text + "," + cmbDataBases.Text;
						}
					}
				}
				xmlDocument.Save(AppDomain.CurrentDomain.BaseDirectory + "Candela.exe.config");
				ConfigurationManager.RefreshSection("appSettings");
				return true;
			}
			throw new Exception("Configuration file does not exists.");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
