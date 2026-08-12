using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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
public class frmPOSCashManagement : Form, IGeneral, IReportsInterface
{
	private enum EnumCashRecevieSkim
	{
		Received,
		Skimmed
	}

	private enum EnumGrid
	{
		POSCashManagementID,
		ShopID,
		ShopClosingID,
		POSCode,
		POSDate,
		CashCounted,
		CashSubmitted,
		ClosingCash,
		Notes,
		IsClosed,
		NetSales,
		Opening,
		OpeninTime,
		CashSkimmed,
		CashReceived,
		CashDifference,
		UserID,
		UserName
	}

	private enum EnumDetail
	{
		POSCashManagementDetailID,
		POSCashManagementID,
		ShopID,
		ShopClosingID,
		DetailDate,
		Amount,
		Notes,
		Type
	}

	private enum EnumShowDetail
	{
		POSCashManagementDetailID,
		ShopID,
		DetailDate,
		Amount,
		Update
	}

	private enum EnumShopServerStatus
	{
		Connecting,
		Connected,
		Offline
	}

	private enum EnumReport
	{
		landscapeReport,
		rpt3inchReport
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabPOSCashManagement")]
	private TabControl _tabPOSCashManagement;

	[AccessedThroughProperty("tabPgNewPOSCash")]
	private TabPage _tabPgNewPOSCash;

	[AccessedThroughProperty("tabSearch")]
	private TabPage _tabSearch;

	[AccessedThroughProperty("btnGemerateXReport")]
	private Button _btnGemerateXReport;

	[AccessedThroughProperty("btnCashSkimming")]
	private Button _btnCashSkimming;

	[AccessedThroughProperty("btnReceivedCash")]
	private Button _btnReceivedCash;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("lblSkimmedCashVAlue")]
	private Label _lblSkimmedCashVAlue;

	[AccessedThroughProperty("lblSkimmedCash")]
	private Label _lblSkimmedCash;

	[AccessedThroughProperty("lblReceivedCashValue")]
	private Label _lblReceivedCashValue;

	[AccessedThroughProperty("lblReceivedCash")]
	private Label _lblReceivedCash;

	[AccessedThroughProperty("lblOpeningCashValue")]
	private Label _lblOpeningCashValue;

	[AccessedThroughProperty("lblOpenCash")]
	private Label _lblOpenCash;

	[AccessedThroughProperty("lblUserID")]
	private Label _lblUserID;

	[AccessedThroughProperty("lblUser")]
	private Label _lblUser;

	[AccessedThroughProperty("lblTime")]
	private Label _lblTime;

	[AccessedThroughProperty("lblCurrentDate")]
	private Label _lblCurrentDate;

	[AccessedThroughProperty("lblPosNo")]
	private Label _lblPosNo;

	[AccessedThroughProperty("grbReceivedOrSkimmedAmount")]
	private GroupBox _grbReceivedOrSkimmedAmount;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[AccessedThroughProperty("txtAmount")]
	private TextBox _txtAmount;

	[AccessedThroughProperty("btnCashShiftClosing")]
	private Button _btnCashShiftClosing;

	[AccessedThroughProperty("pnlCash")]
	private Panel _pnlCash;

	[AccessedThroughProperty("txtClosingCashInTill")]
	private TextBox _txtClosingCashInTill;

	[AccessedThroughProperty("txtCashSubmitted")]
	private TextBox _txtCashSubmitted;

	[AccessedThroughProperty("txtCashCounted")]
	private TextBox _txtCashCounted;

	[AccessedThroughProperty("lblClosingCashInTill")]
	private Label _lblClosingCashInTill;

	[AccessedThroughProperty("lblCashSubmitted")]
	private Label _lblCashSubmitted;

	[AccessedThroughProperty("lblCashCounted")]
	private Label _lblCashCounted;

	[AccessedThroughProperty("btncancel1")]
	private Button _btncancel1;

	[AccessedThroughProperty("btnOK1")]
	private Button _btnOK1;

	[AccessedThroughProperty("btnNotes")]
	private Button _btnNotes;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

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

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("lblPOS")]
	private Label _lblPOS;

	[AccessedThroughProperty("lblDateLabel")]
	private Label _lblDateLabel;

	[AccessedThroughProperty("lblTimeLabel")]
	private Label _lblTimeLabel;

	[AccessedThroughProperty("grpSearch")]
	private GroupBox _grpSearch;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("lblFromDate")]
	private Label _lblFromDate;

	[AccessedThroughProperty("lblToDate")]
	private Label _lblToDate;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("grpDate")]
	private GroupBox _grpDate;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("lblShiftStatusValue")]
	private Label _lblShiftStatusValue;

	[AccessedThroughProperty("lblShiftStatus")]
	private Label _lblShiftStatus;

	[AccessedThroughProperty("lblPOSSearch")]
	private Label _lblPOSSearch;

	[AccessedThroughProperty("cmbPOS")]
	private ComboBox _cmbPOS;

	[AccessedThroughProperty("btnShowDetail")]
	private Button _btnShowDetail;

	[AccessedThroughProperty("grdDetail")]
	private GridEX _grdDetail;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("rptlandscapeReport")]
	private ToolStripMenuItem _rptlandscapeReport;

	[AccessedThroughProperty("rpt3inchReport")]
	private ToolStripMenuItem _rpt3inchReport;

	[AccessedThroughProperty("chkDetailReport")]
	private CheckBox _chkDetailReport;

	[AccessedThroughProperty("lblShopServerStatus")]
	private Label _lblShopServerStatus;

	[AccessedThroughProperty("lblShopServerLable")]
	private Label _lblShopServerLable;

	[AccessedThroughProperty("bgwConnectShopServer")]
	private BackgroundWorker _bgwConnectShopServer;

	[AccessedThroughProperty("dtClosingDate")]
	private DateTimePicker _dtClosingDate;

	[AccessedThroughProperty("lblClosingDate")]
	private Label _lblClosingDate;

	[AccessedThroughProperty("TimerCheckConnection")]
	private Timer _TimerCheckConnection;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ddlShop")]
	private ComboBox _ddlShop;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("chkprintskimrpt")]
	private CheckBox _chkprintskimrpt;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("btnTouchPOS")]
	private Button _btnTouchPOS;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	private NameValueCollection mobjControlList;

	private POSCashManagment mobjModel;

	private int intPKID;

	private int intShopClosingID;

	private bool CanUpdate;

	private DateTime OpeningDate;

	private DateTime ClosingDate;

	private bool IsClosed;

	private Process OSK;

	private string ShopServerStatus;

	private string ShopServerName;

	private string ShopServerDB;

	private string FocusedControl;

	private bool isActualPOS;

	private bool Confirmation;

	public const int DTM_FIRST = 4096;

	public const int DTM_GETMONTHCAL = 4104;

	private const int McmFirst = 4096;

	private const int McmGetminreqrect = 4105;

	private EnumCashRecevieSkim CashMode;

	internal virtual TabControl tabPOSCashManagement
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabPOSCashManagement;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tabPOSCashManagement_SelectedIndexChanged;
			if (_tabPOSCashManagement != null)
			{
				_tabPOSCashManagement.SelectedIndexChanged -= value2;
			}
			_tabPOSCashManagement = value;
			if (_tabPOSCashManagement != null)
			{
				_tabPOSCashManagement.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage tabPgNewPOSCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabPgNewPOSCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tabPgNewPOSCash_Click;
			if (_tabPgNewPOSCash != null)
			{
				_tabPgNewPOSCash.Click -= value2;
			}
			_tabPgNewPOSCash = value;
			if (_tabPgNewPOSCash != null)
			{
				_tabPgNewPOSCash.Click += value2;
			}
		}
	}

	internal virtual TabPage tabSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabSearch = value;
		}
	}

	internal virtual Button btnGemerateXReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGemerateXReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGemerateXReport_Click;
			if (_btnGemerateXReport != null)
			{
				_btnGemerateXReport.Click -= value2;
			}
			_btnGemerateXReport = value;
			if (_btnGemerateXReport != null)
			{
				_btnGemerateXReport.Click += value2;
			}
		}
	}

	internal virtual Button btnCashSkimming
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCashSkimming;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCashSkimming_Click;
			if (_btnCashSkimming != null)
			{
				_btnCashSkimming.Click -= value2;
			}
			_btnCashSkimming = value;
			if (_btnCashSkimming != null)
			{
				_btnCashSkimming.Click += value2;
			}
		}
	}

	internal virtual Button btnReceivedCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReceivedCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReceivedCash_Click;
			if (_btnReceivedCash != null)
			{
				_btnReceivedCash.Click -= value2;
			}
			_btnReceivedCash = value;
			if (_btnReceivedCash != null)
			{
				_btnReceivedCash.Click += value2;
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

	internal virtual Label lblSkimmedCashVAlue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSkimmedCashVAlue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSkimmedCashVAlue = value;
		}
	}

	internal virtual Label lblSkimmedCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSkimmedCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSkimmedCash = value;
		}
	}

	internal virtual Label lblReceivedCashValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReceivedCashValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReceivedCashValue = value;
		}
	}

	internal virtual Label lblReceivedCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReceivedCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReceivedCash = value;
		}
	}

	internal virtual Label lblOpeningCashValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpeningCashValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpeningCashValue = value;
		}
	}

	internal virtual Label lblOpenCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpenCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpenCash = value;
		}
	}

	internal virtual Label lblUserID
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUserID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUserID = value;
		}
	}

	internal virtual Label lblUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUser = value;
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

	internal virtual Label lblCurrentDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCurrentDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCurrentDate = value;
		}
	}

	internal virtual Label lblPosNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPosNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPosNo = value;
		}
	}

	internal virtual GroupBox grbReceivedOrSkimmedAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _grbReceivedOrSkimmedAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grbReceivedOrSkimmedAmount = value;
		}
	}

	internal virtual Button btnClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnClose != null)
			{
				_btnClose.Click -= value2;
			}
			_btnClose = value;
			if (_btnClose != null)
			{
				_btnClose.Click += value2;
			}
		}
	}

	internal virtual Button btnOK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOK_Click;
			if (_btnOK != null)
			{
				_btnOK.Click -= value2;
			}
			_btnOK = value;
			if (_btnOK != null)
			{
				_btnOK.Click += value2;
			}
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
			EventHandler value2 = txtAmount_GotFocus;
			if (_txtAmount != null)
			{
				_txtAmount.GotFocus -= value2;
			}
			_txtAmount = value;
			if (_txtAmount != null)
			{
				_txtAmount.GotFocus += value2;
			}
		}
	}

	internal virtual Button btnCashShiftClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCashShiftClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCashShiftClosing_Click;
			if (_btnCashShiftClosing != null)
			{
				_btnCashShiftClosing.Click -= value2;
			}
			_btnCashShiftClosing = value;
			if (_btnCashShiftClosing != null)
			{
				_btnCashShiftClosing.Click += value2;
			}
		}
	}

	internal virtual Panel pnlCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PaintEventHandler value2 = pnlCash_Paint;
			if (_pnlCash != null)
			{
				_pnlCash.Paint -= value2;
			}
			_pnlCash = value;
			if (_pnlCash != null)
			{
				_pnlCash.Paint += value2;
			}
		}
	}

	internal virtual TextBox txtClosingCashInTill
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClosingCashInTill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtClosingCashInTill = value;
		}
	}

	internal virtual TextBox txtCashSubmitted
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashSubmitted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCashSubmitted_TextChanged;
			EventHandler value3 = txtCashSubmitted_GotFocus;
			EventHandler value4 = txtCashCounted_Leave;
			if (_txtCashSubmitted != null)
			{
				_txtCashSubmitted.TextChanged -= value2;
				_txtCashSubmitted.GotFocus -= value3;
				_txtCashSubmitted.Leave -= value4;
			}
			_txtCashSubmitted = value;
			if (_txtCashSubmitted != null)
			{
				_txtCashSubmitted.TextChanged += value2;
				_txtCashSubmitted.GotFocus += value3;
				_txtCashSubmitted.Leave += value4;
			}
		}
	}

	internal virtual TextBox txtCashCounted
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashCounted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCashCounted_TextChanged;
			EventHandler value3 = txtCashCounted_GotFocus;
			EventHandler value4 = txtCashCounted_Leave;
			if (_txtCashCounted != null)
			{
				_txtCashCounted.TextChanged -= value2;
				_txtCashCounted.GotFocus -= value3;
				_txtCashCounted.Leave -= value4;
			}
			_txtCashCounted = value;
			if (_txtCashCounted != null)
			{
				_txtCashCounted.TextChanged += value2;
				_txtCashCounted.GotFocus += value3;
				_txtCashCounted.Leave += value4;
			}
		}
	}

	internal virtual Label lblClosingCashInTill
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClosingCashInTill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblClosingCashInTill_Click;
			if (_lblClosingCashInTill != null)
			{
				_lblClosingCashInTill.Click -= value2;
			}
			_lblClosingCashInTill = value;
			if (_lblClosingCashInTill != null)
			{
				_lblClosingCashInTill.Click += value2;
			}
		}
	}

	internal virtual Label lblCashSubmitted
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashSubmitted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblCashSubmitted_Click;
			if (_lblCashSubmitted != null)
			{
				_lblCashSubmitted.Click -= value2;
			}
			_lblCashSubmitted = value;
			if (_lblCashSubmitted != null)
			{
				_lblCashSubmitted.Click += value2;
			}
		}
	}

	internal virtual Label lblCashCounted
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashCounted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblCashCounted_Click;
			if (_lblCashCounted != null)
			{
				_lblCashCounted.Click -= value2;
			}
			_lblCashCounted = value;
			if (_lblCashCounted != null)
			{
				_lblCashCounted.Click += value2;
			}
		}
	}

	internal virtual Button btncancel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _btncancel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btncancel1_Click;
			if (_btncancel1 != null)
			{
				_btncancel1.Click -= value2;
			}
			_btncancel1 = value;
			if (_btncancel1 != null)
			{
				_btncancel1.Click += value2;
			}
		}
	}

	internal virtual Button btnOK1
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOK1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOK1_Click;
			if (_btnOK1 != null)
			{
				_btnOK1.Click -= value2;
			}
			_btnOK1 = value;
			if (_btnOK1 != null)
			{
				_btnOK1.Click += value2;
			}
		}
	}

	internal virtual Button btnNotes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNotes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOpen_Click;
			if (_btnNotes != null)
			{
				_btnNotes.Click -= value2;
			}
			_btnNotes = value;
			if (_btnNotes != null)
			{
				_btnNotes.Click += value2;
			}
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
			EventHandler value2 = grbReceivedOrSkimmedAmount_DoubleClick;
			EventHandler value3 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick -= value2;
				_grdAllRecords.SelectionChanged -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick += value2;
				_grdAllRecords.SelectionChanged += value3;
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

	internal virtual Label lblDateLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateLabel = value;
		}
	}

	internal virtual Label lblTimeLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTimeLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTimeLabel = value;
		}
	}

	internal virtual GroupBox grpSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearch = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpFrom_DropDown;
			if (_dtpFrom != null)
			{
				_dtpFrom.DropDown -= value2;
			}
			_dtpFrom = value;
			if (_dtpFrom != null)
			{
				_dtpFrom.DropDown += value2;
			}
		}
	}

	internal virtual Label lblFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFromDate = value;
		}
	}

	internal virtual Label lblToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblToDate = value;
		}
	}

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpTo_DropDown;
			if (_dtpTo != null)
			{
				_dtpTo.DropDown -= value2;
			}
			_dtpTo = value;
			if (_dtpTo != null)
			{
				_dtpTo.DropDown += value2;
			}
		}
	}

	internal virtual GroupBox grpDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDate = value;
		}
	}

	internal virtual Button btnSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearch_Click;
			if (_btnSearch != null)
			{
				_btnSearch.Click -= value2;
			}
			_btnSearch = value;
			if (_btnSearch != null)
			{
				_btnSearch.Click += value2;
			}
		}
	}

	internal virtual Label lblShiftStatusValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShiftStatusValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblShiftStatusValue_TextChanged;
			if (_lblShiftStatusValue != null)
			{
				_lblShiftStatusValue.TextChanged -= value2;
			}
			_lblShiftStatusValue = value;
			if (_lblShiftStatusValue != null)
			{
				_lblShiftStatusValue.TextChanged += value2;
			}
		}
	}

	internal virtual Label lblShiftStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShiftStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShiftStatus = value;
		}
	}

	internal virtual Label lblPOSSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPOSSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPOSSearch = value;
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

	internal virtual Button btnShowDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowDetail_Click;
			if (_btnShowDetail != null)
			{
				_btnShowDetail.Click -= value2;
			}
			_btnShowDetail = value;
			if (_btnShowDetail != null)
			{
				_btnShowDetail.Click += value2;
			}
		}
	}

	internal virtual GridEX grdDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdDetail_ColumnButtonClick;
			if (_grdDetail != null)
			{
				_grdDetail.ColumnButtonClick -= value2;
			}
			_grdDetail = value;
			if (_grdDetail != null)
			{
				_grdDetail.ColumnButtonClick += value2;
			}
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
			EventHandler value2 = btnReports_ButtonClick;
			if (_btnReports != null)
			{
				_btnReports.ButtonClick -= value2;
			}
			_btnReports = value;
			if (_btnReports != null)
			{
				_btnReports.ButtonClick += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem rptlandscapeReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _rptlandscapeReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptprint_ButtonClick;
			if (_rptlandscapeReport != null)
			{
				_rptlandscapeReport.Click -= value2;
			}
			_rptlandscapeReport = value;
			if (_rptlandscapeReport != null)
			{
				_rptlandscapeReport.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem rpt3inchReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _rpt3inchReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptprint_ButtonClick;
			if (_rpt3inchReport != null)
			{
				_rpt3inchReport.Click -= value2;
			}
			_rpt3inchReport = value;
			if (_rpt3inchReport != null)
			{
				_rpt3inchReport.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkDetailReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDetailReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDetailReport_CheckedChanged;
			if (_chkDetailReport != null)
			{
				_chkDetailReport.CheckedChanged -= value2;
			}
			_chkDetailReport = value;
			if (_chkDetailReport != null)
			{
				_chkDetailReport.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblShopServerStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopServerStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblShopServerStatus_TextChanged;
			EventHandler value3 = lblShiftStatusValue_TextChanged;
			if (_lblShopServerStatus != null)
			{
				_lblShopServerStatus.TextChanged -= value2;
				_lblShopServerStatus.TextChanged -= value3;
			}
			_lblShopServerStatus = value;
			if (_lblShopServerStatus != null)
			{
				_lblShopServerStatus.TextChanged += value2;
				_lblShopServerStatus.TextChanged += value3;
			}
		}
	}

	internal virtual Label lblShopServerLable
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopServerLable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopServerLable = value;
		}
	}

	internal virtual BackgroundWorker bgwConnectShopServer
	{
		[DebuggerNonUserCode]
		get
		{
			return _bgwConnectShopServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DoWorkEventHandler value2 = bgwConnectShopServer_DoWork;
			if (_bgwConnectShopServer != null)
			{
				_bgwConnectShopServer.DoWork -= value2;
			}
			_bgwConnectShopServer = value;
			if (_bgwConnectShopServer != null)
			{
				_bgwConnectShopServer.DoWork += value2;
			}
		}
	}

	internal virtual DateTimePicker dtClosingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtClosingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtClosingDate_DropDown;
			EventHandler value3 = dtClosingDate_ValueChanged;
			if (_dtClosingDate != null)
			{
				_dtClosingDate.DropDown -= value2;
				_dtClosingDate.ValueChanged -= value3;
			}
			_dtClosingDate = value;
			if (_dtClosingDate != null)
			{
				_dtClosingDate.DropDown += value2;
				_dtClosingDate.ValueChanged += value3;
			}
		}
	}

	internal virtual Label lblClosingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClosingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblClosingDate = value;
		}
	}

	internal virtual Timer TimerCheckConnection
	{
		[DebuggerNonUserCode]
		get
		{
			return _TimerCheckConnection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TimerCheckConnection_Tick;
			if (_TimerCheckConnection != null)
			{
				_TimerCheckConnection.Tick -= value2;
			}
			_TimerCheckConnection = value;
			if (_TimerCheckConnection != null)
			{
				_TimerCheckConnection.Tick += value2;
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

	internal virtual CheckBox chkprintskimrpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkprintskimrpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkprintskimrpt_CheckedChanged;
			if (_chkprintskimrpt != null)
			{
				_chkprintskimrpt.CheckedChanged -= value2;
			}
			_chkprintskimrpt = value;
			if (_chkprintskimrpt != null)
			{
				_chkprintskimrpt.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOSK_Click;
			if (_btnOSK != null)
			{
				_btnOSK.Click -= value2;
			}
			_btnOSK = value;
			if (_btnOSK != null)
			{
				_btnOSK.Click += value2;
			}
		}
	}

	internal virtual Button btnTouchPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTouchPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTouchPOS_Click;
			if (_btnTouchPOS != null)
			{
				_btnTouchPOS.Click -= value2;
			}
			_btnTouchPOS = value;
			if (_btnTouchPOS != null)
			{
				_btnTouchPOS.Click += value2;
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

	public frmPOSCashManagement()
	{
		base.KeyDown += frmDefCity_KeyDown;
		base.Shown += frmPOSCashManagement_Shown;
		base.FormClosing += frmPOSCashManagement_FormClosing;
		base.Leave += frmPOSCashManagement_Leave;
		base.Load += frmPOSCashManagement_Load;
		__ENCAddToList(this);
		intPKID = 0;
		intShopClosingID = 0;
		CanUpdate = false;
		IsClosed = false;
		ShopServerStatus = EnumShopServerStatus.Connecting.ToString();
		ShopServerName = string.Empty;
		ShopServerDB = string.Empty;
		FocusedControl = string.Empty;
		isActualPOS = true;
		Confirmation = true;
		CashMode = EnumCashRecevieSkim.Received;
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
		this.tabPOSCashManagement = new System.Windows.Forms.TabControl();
		this.tabPgNewPOSCash = new System.Windows.Forms.TabPage();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnTouchPOS = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.chkDetailReport = new System.Windows.Forms.CheckBox();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.rptlandscapeReport = new System.Windows.Forms.ToolStripMenuItem();
		this.rpt3inchReport = new System.Windows.Forms.ToolStripMenuItem();
		this.pnlCash = new System.Windows.Forms.Panel();
		this.lblClosingDate = new System.Windows.Forms.Label();
		this.dtClosingDate = new System.Windows.Forms.DateTimePicker();
		this.btnNotes = new System.Windows.Forms.Button();
		this.txtClosingCashInTill = new System.Windows.Forms.TextBox();
		this.txtCashSubmitted = new System.Windows.Forms.TextBox();
		this.txtCashCounted = new System.Windows.Forms.TextBox();
		this.lblClosingCashInTill = new System.Windows.Forms.Label();
		this.lblCashSubmitted = new System.Windows.Forms.Label();
		this.lblCashCounted = new System.Windows.Forms.Label();
		this.btncancel1 = new System.Windows.Forms.Button();
		this.btnOK1 = new System.Windows.Forms.Button();
		this.grbReceivedOrSkimmedAmount = new System.Windows.Forms.GroupBox();
		this.chkprintskimrpt = new System.Windows.Forms.CheckBox();
		this.grdDetail = new Janus.Windows.GridEX.GridEX();
		this.btnShowDetail = new System.Windows.Forms.Button();
		this.btnClose = new System.Windows.Forms.Button();
		this.btnOK = new System.Windows.Forms.Button();
		this.txtAmount = new System.Windows.Forms.TextBox();
		this.btnCashShiftClosing = new System.Windows.Forms.Button();
		this.btnGemerateXReport = new System.Windows.Forms.Button();
		this.btnCashSkimming = new System.Windows.Forms.Button();
		this.btnReceivedCash = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.lblShopServerStatus = new System.Windows.Forms.Label();
		this.lblShiftStatusValue = new System.Windows.Forms.Label();
		this.lblShopServerLable = new System.Windows.Forms.Label();
		this.lblShiftStatus = new System.Windows.Forms.Label();
		this.lblTimeLabel = new System.Windows.Forms.Label();
		this.lblDateLabel = new System.Windows.Forms.Label();
		this.lblPOS = new System.Windows.Forms.Label();
		this.lblSkimmedCashVAlue = new System.Windows.Forms.Label();
		this.lblSkimmedCash = new System.Windows.Forms.Label();
		this.lblReceivedCashValue = new System.Windows.Forms.Label();
		this.lblReceivedCash = new System.Windows.Forms.Label();
		this.lblOpeningCashValue = new System.Windows.Forms.Label();
		this.lblOpenCash = new System.Windows.Forms.Label();
		this.lblUserID = new System.Windows.Forms.Label();
		this.lblUser = new System.Windows.Forms.Label();
		this.lblTime = new System.Windows.Forms.Label();
		this.lblCurrentDate = new System.Windows.Forms.Label();
		this.lblPosNo = new System.Windows.Forms.Label();
		this.tabSearch = new System.Windows.Forms.TabPage();
		this.grpSearch = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.ddlShop = new System.Windows.Forms.ComboBox();
		this.lblPOSSearch = new System.Windows.Forms.Label();
		this.cmbPOS = new System.Windows.Forms.ComboBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.grpDate = new System.Windows.Forms.GroupBox();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.lblToDate = new System.Windows.Forms.Label();
		this.lblFromDate = new System.Windows.Forms.Label();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.Panel2 = new System.Windows.Forms.Panel();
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
		this.bgwConnectShopServer = new System.ComponentModel.BackgroundWorker();
		this.TimerCheckConnection = new System.Windows.Forms.Timer(this.components);
		this.tabPOSCashManagement.SuspendLayout();
		this.tabPgNewPOSCash.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.pnlCash.SuspendLayout();
		this.grbReceivedOrSkimmedAmount.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDetail).BeginInit();
		this.Panel1.SuspendLayout();
		this.tabSearch.SuspendLayout();
		this.grpSearch.SuspendLayout();
		this.grpDate.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.tabPOSCashManagement.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tabPOSCashManagement.Controls.Add(this.tabPgNewPOSCash);
		this.tabPOSCashManagement.Controls.Add(this.tabSearch);
		System.Windows.Forms.TabControl tabControl = this.tabPOSCashManagement;
		System.Drawing.Point location = new System.Drawing.Point(2, 2);
		tabControl.Location = location;
		this.tabPOSCashManagement.Name = "tabPOSCashManagement";
		this.tabPOSCashManagement.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tabPOSCashManagement;
		System.Drawing.Size size = new System.Drawing.Size(1028, 551);
		tabControl2.Size = size;
		this.tabPOSCashManagement.TabIndex = 0;
		this.tabPgNewPOSCash.AccessibleDescription = "True";
		this.tabPgNewPOSCash.Controls.Add(this.Label2);
		this.tabPgNewPOSCash.Controls.Add(this.btnTouchPOS);
		this.tabPgNewPOSCash.Controls.Add(this.btnOSK);
		this.tabPgNewPOSCash.Controls.Add(this.chkDetailReport);
		this.tabPgNewPOSCash.Controls.Add(this.ToolStrip1);
		this.tabPgNewPOSCash.Controls.Add(this.pnlCash);
		this.tabPgNewPOSCash.Controls.Add(this.grbReceivedOrSkimmedAmount);
		this.tabPgNewPOSCash.Controls.Add(this.btnCashShiftClosing);
		this.tabPgNewPOSCash.Controls.Add(this.btnGemerateXReport);
		this.tabPgNewPOSCash.Controls.Add(this.btnCashSkimming);
		this.tabPgNewPOSCash.Controls.Add(this.btnReceivedCash);
		this.tabPgNewPOSCash.Controls.Add(this.Panel1);
		System.Windows.Forms.TabPage tabPage = this.tabPgNewPOSCash;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabPgNewPOSCash.Name = "tabPgNewPOSCash";
		System.Windows.Forms.TabPage tabPage2 = this.tabPgNewPOSCash;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.tabPgNewPOSCash;
		size = new System.Drawing.Size(1020, 525);
		tabPage3.Size = size;
		this.tabPgNewPOSCash.TabIndex = 0;
		this.tabPgNewPOSCash.Text = "New POS Cash";
		this.tabPgNewPOSCash.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(71, 393);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(85, 13);
		label2.Size = size;
		this.Label2.TabIndex = 60;
		this.Label2.Text = "Summary Report";
		this.btnTouchPOS.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnTouchPOS;
		location = new System.Drawing.Point(903, 102);
		button.Location = location;
		this.btnTouchPOS.Name = "btnTouchPOS";
		System.Windows.Forms.Button button2 = this.btnTouchPOS;
		size = new System.Drawing.Size(107, 59);
		button2.Size = size;
		this.btnTouchPOS.TabIndex = 59;
		this.btnTouchPOS.Text = "Touch POS";
		this.btnTouchPOS.UseVisualStyleBackColor = true;
		this.btnTouchPOS.Visible = false;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnOSK.FlatAppearance.BorderSize = 0;
		this.btnOSK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button3 = this.btnOSK;
		location = new System.Drawing.Point(24, 472);
		button3.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button4 = this.btnOSK;
		size = new System.Drawing.Size(111, 44);
		button4.Size = size;
		this.btnOSK.TabIndex = 58;
		this.ToolTip1.SetToolTip(this.btnOSK, "Display On-Screen Keyboard");
		this.btnOSK.UseVisualStyleBackColor = true;
		this.chkDetailReport.Appearance = System.Windows.Forms.Appearance.Button;
		this.chkDetailReport.Checked = true;
		this.chkDetailReport.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkDetailReport;
		location = new System.Drawing.Point(24, 379);
		checkBox.Location = location;
		this.chkDetailReport.Name = "chkDetailReport";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDetailReport;
		size = new System.Drawing.Size(40, 35);
		checkBox2.Size = size;
		this.chkDetailReport.TabIndex = 57;
		this.chkDetailReport.UseVisualStyleBackColor = true;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(23, 420);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(63, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 56;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.rptlandscapeReport, this.rpt3inchReport });
		this.btnReports.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(60, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.rptlandscapeReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.rptlandscapeReport.Name = "rptlandscapeReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.rptlandscapeReport;
		size = new System.Drawing.Size(151, 22);
		toolStripMenuItem.Size = size;
		this.rptlandscapeReport.Text = "Portrait Report";
		this.rpt3inchReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.rpt3inchReport.Name = "rpt3inchReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.rpt3inchReport;
		size = new System.Drawing.Size(151, 22);
		toolStripMenuItem2.Size = size;
		this.rpt3inchReport.Text = "3 Inch Report";
		this.pnlCash.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.pnlCash.Controls.Add(this.lblClosingDate);
		this.pnlCash.Controls.Add(this.dtClosingDate);
		this.pnlCash.Controls.Add(this.btnNotes);
		this.pnlCash.Controls.Add(this.txtClosingCashInTill);
		this.pnlCash.Controls.Add(this.txtCashSubmitted);
		this.pnlCash.Controls.Add(this.txtCashCounted);
		this.pnlCash.Controls.Add(this.lblClosingCashInTill);
		this.pnlCash.Controls.Add(this.lblCashSubmitted);
		this.pnlCash.Controls.Add(this.lblCashCounted);
		this.pnlCash.Controls.Add(this.btncancel1);
		this.pnlCash.Controls.Add(this.btnOK1);
		System.Windows.Forms.Panel panel = this.pnlCash;
		location = new System.Drawing.Point(168, 274);
		panel.Location = location;
		this.pnlCash.Name = "pnlCash";
		System.Windows.Forms.Panel panel2 = this.pnlCash;
		size = new System.Drawing.Size(706, 245);
		panel2.Size = size;
		this.pnlCash.TabIndex = 4;
		this.pnlCash.Visible = false;
		this.lblClosingDate.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblClosingDate;
		location = new System.Drawing.Point(14, 39);
		label3.Location = location;
		this.lblClosingDate.Name = "lblClosingDate";
		System.Windows.Forms.Label label4 = this.lblClosingDate;
		size = new System.Drawing.Size(70, 13);
		label4.Size = size;
		this.lblClosingDate.TabIndex = 18;
		this.lblClosingDate.Text = "Closing Date ";
		this.dtClosingDate.CustomFormat = "dd-MMM-yyyy   hh:mm:ss tt";
		this.dtClosingDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtClosingDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtClosingDate;
		location = new System.Drawing.Point(126, 35);
		dateTimePicker.Location = location;
		this.dtClosingDate.Name = "dtClosingDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtClosingDate;
		size = new System.Drawing.Size(285, 30);
		dateTimePicker2.Size = size;
		this.dtClosingDate.TabIndex = 17;
		System.Windows.Forms.Button button5 = this.btnNotes;
		location = new System.Drawing.Point(246, 75);
		button5.Location = location;
		this.btnNotes.Name = "btnNotes";
		System.Windows.Forms.Button button6 = this.btnNotes;
		size = new System.Drawing.Size(53, 33);
		button6.Size = size;
		this.btnNotes.TabIndex = 13;
		this.btnNotes.Text = "Notes";
		this.ToolTip1.SetToolTip(this.btnNotes, "Shop Cash Managment");
		this.btnNotes.UseVisualStyleBackColor = true;
		this.txtClosingCashInTill.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtClosingCashInTill;
		location = new System.Drawing.Point(126, 155);
		textBox.Location = location;
		this.txtClosingCashInTill.MaxLength = 12;
		this.txtClosingCashInTill.Name = "txtClosingCashInTill";
		this.txtClosingCashInTill.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtClosingCashInTill;
		size = new System.Drawing.Size(114, 33);
		textBox2.Size = size;
		this.txtClosingCashInTill.TabIndex = 9;
		this.txtClosingCashInTill.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtCashSubmitted.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtCashSubmitted;
		location = new System.Drawing.Point(126, 115);
		textBox3.Location = location;
		this.txtCashSubmitted.MaxLength = 12;
		this.txtCashSubmitted.Name = "txtCashSubmitted";
		System.Windows.Forms.TextBox textBox4 = this.txtCashSubmitted;
		size = new System.Drawing.Size(114, 33);
		textBox4.Size = size;
		this.txtCashSubmitted.TabIndex = 8;
		this.txtCashSubmitted.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtCashCounted.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtCashCounted;
		location = new System.Drawing.Point(126, 75);
		textBox5.Location = location;
		this.txtCashCounted.MaxLength = 12;
		this.txtCashCounted.Name = "txtCashCounted";
		System.Windows.Forms.TextBox textBox6 = this.txtCashCounted;
		size = new System.Drawing.Size(114, 33);
		textBox6.Size = size;
		this.txtCashCounted.TabIndex = 7;
		this.txtCashCounted.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblClosingCashInTill.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblClosingCashInTill;
		location = new System.Drawing.Point(14, 155);
		label5.Location = location;
		this.lblClosingCashInTill.Name = "lblClosingCashInTill";
		System.Windows.Forms.Label label6 = this.lblClosingCashInTill;
		size = new System.Drawing.Size(95, 13);
		label6.Size = size;
		this.lblClosingCashInTill.TabIndex = 6;
		this.lblClosingCashInTill.Text = "Closing Cash in Till";
		this.lblCashSubmitted.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblCashSubmitted;
		location = new System.Drawing.Point(14, 115);
		label7.Location = location;
		this.lblCashSubmitted.Name = "lblCashSubmitted";
		System.Windows.Forms.Label label8 = this.lblCashSubmitted;
		size = new System.Drawing.Size(81, 13);
		label8.Size = size;
		this.lblCashSubmitted.TabIndex = 6;
		this.lblCashSubmitted.Text = "Cash Submitted";
		this.lblCashCounted.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblCashCounted;
		location = new System.Drawing.Point(14, 75);
		label9.Location = location;
		this.lblCashCounted.Name = "lblCashCounted";
		System.Windows.Forms.Label label10 = this.lblCashCounted;
		size = new System.Drawing.Size(77, 13);
		label10.Size = size;
		this.lblCashCounted.TabIndex = 6;
		this.lblCashCounted.Text = "Cash Counted ";
		System.Windows.Forms.Button button7 = this.btncancel1;
		location = new System.Drawing.Point(189, 198);
		button7.Location = location;
		this.btncancel1.Name = "btncancel1";
		System.Windows.Forms.Button button8 = this.btncancel1;
		size = new System.Drawing.Size(51, 40);
		button8.Size = size;
		this.btncancel1.TabIndex = 11;
		this.btncancel1.Text = "Cancel";
		this.btncancel1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnOK1;
		location = new System.Drawing.Point(126, 198);
		button9.Location = location;
		this.btnOK1.Name = "btnOK1";
		System.Windows.Forms.Button button10 = this.btnOK1;
		size = new System.Drawing.Size(51, 40);
		button10.Size = size;
		this.btnOK1.TabIndex = 10;
		this.btnOK1.Text = "OK";
		this.btnOK1.UseVisualStyleBackColor = true;
		this.grbReceivedOrSkimmedAmount.Controls.Add(this.chkprintskimrpt);
		this.grbReceivedOrSkimmedAmount.Controls.Add(this.grdDetail);
		this.grbReceivedOrSkimmedAmount.Controls.Add(this.btnShowDetail);
		this.grbReceivedOrSkimmedAmount.Controls.Add(this.btnClose);
		this.grbReceivedOrSkimmedAmount.Controls.Add(this.btnOK);
		this.grbReceivedOrSkimmedAmount.Controls.Add(this.txtAmount);
		System.Windows.Forms.GroupBox groupBox = this.grbReceivedOrSkimmedAmount;
		location = new System.Drawing.Point(168, 116);
		groupBox.Location = location;
		this.grbReceivedOrSkimmedAmount.Name = "grbReceivedOrSkimmedAmount";
		System.Windows.Forms.GroupBox groupBox2 = this.grbReceivedOrSkimmedAmount;
		size = new System.Drawing.Size(740, 335);
		groupBox2.Size = size;
		this.grbReceivedOrSkimmedAmount.TabIndex = 3;
		this.grbReceivedOrSkimmedAmount.TabStop = false;
		this.grbReceivedOrSkimmedAmount.Text = "Cash Received/Skimmed";
		this.grbReceivedOrSkimmedAmount.Visible = false;
		this.chkprintskimrpt.Appearance = System.Windows.Forms.Appearance.Button;
		System.Windows.Forms.CheckBox checkBox3 = this.chkprintskimrpt;
		location = new System.Drawing.Point(149, 75);
		checkBox3.Location = location;
		this.chkprintskimrpt.Name = "chkprintskimrpt";
		System.Windows.Forms.CheckBox checkBox4 = this.chkprintskimrpt;
		size = new System.Drawing.Size(40, 35);
		checkBox4.Size = size;
		this.chkprintskimrpt.TabIndex = 8;
		this.chkprintskimrpt.UseVisualStyleBackColor = true;
		this.grdDetail.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdDetail.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDetail.EmptyRows = true;
		this.grdDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDetail.GroupByBoxVisible = false;
		this.grdDetail.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdDetail;
		location = new System.Drawing.Point(207, 12);
		gridEX.Location = location;
		this.grdDetail.Name = "grdDetail";
		this.grdDetail.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDetail;
		size = new System.Drawing.Size(528, 316);
		gridEX2.Size = size;
		this.grdDetail.TabIndex = 7;
		this.grdDetail.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDetail.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDetail.Visible = false;
		System.Windows.Forms.Button button11 = this.btnShowDetail;
		location = new System.Drawing.Point(147, 19);
		button11.Location = location;
		this.btnShowDetail.Name = "btnShowDetail";
		System.Windows.Forms.Button button12 = this.btnShowDetail;
		size = new System.Drawing.Size(39, 33);
		button12.Size = size;
		this.btnShowDetail.TabIndex = 3;
		this.btnShowDetail.Tag = "Hide";
		this.btnShowDetail.Text = ">>";
		this.btnShowDetail.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnClose;
		location = new System.Drawing.Point(90, 68);
		button13.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button14 = this.btnClose;
		size = new System.Drawing.Size(51, 42);
		button14.Size = size;
		this.btnClose.TabIndex = 2;
		this.btnClose.Text = "Cancel";
		this.btnClose.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnOK;
		location = new System.Drawing.Point(22, 68);
		button15.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button16 = this.btnOK;
		size = new System.Drawing.Size(51, 42);
		button16.Size = size;
		this.btnOK.TabIndex = 1;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = true;
		this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtAmount;
		location = new System.Drawing.Point(22, 19);
		textBox7.Location = location;
		this.txtAmount.MaxLength = 12;
		this.txtAmount.Name = "txtAmount";
		System.Windows.Forms.TextBox textBox8 = this.txtAmount;
		size = new System.Drawing.Size(119, 33);
		textBox8.Size = size;
		this.txtAmount.TabIndex = 0;
		this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button button17 = this.btnCashShiftClosing;
		location = new System.Drawing.Point(21, 311);
		button17.Location = location;
		this.btnCashShiftClosing.Name = "btnCashShiftClosing";
		System.Windows.Forms.Button button18 = this.btnCashShiftClosing;
		size = new System.Drawing.Size(105, 59);
		button18.Size = size;
		this.btnCashShiftClosing.TabIndex = 2;
		this.btnCashShiftClosing.Text = "Cash / Shift Closing";
		this.btnCashShiftClosing.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnGemerateXReport;
		location = new System.Drawing.Point(21, 246);
		button19.Location = location;
		this.btnGemerateXReport.Name = "btnGemerateXReport";
		System.Windows.Forms.Button button20 = this.btnGemerateXReport;
		size = new System.Drawing.Size(105, 59);
		button20.Size = size;
		this.btnGemerateXReport.TabIndex = 2;
		this.btnGemerateXReport.Text = "Generate X-Report";
		this.btnGemerateXReport.UseVisualStyleBackColor = true;
		this.btnCashSkimming.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this.btnCashSkimming;
		location = new System.Drawing.Point(21, 181);
		button21.Location = location;
		this.btnCashSkimming.Name = "btnCashSkimming";
		System.Windows.Forms.Button button22 = this.btnCashSkimming;
		size = new System.Drawing.Size(105, 59);
		button22.Size = size;
		this.btnCashSkimming.TabIndex = 2;
		this.btnCashSkimming.Text = "Cash Skimming";
		this.btnCashSkimming.UseVisualStyleBackColor = true;
		this.btnReceivedCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this.btnReceivedCash;
		location = new System.Drawing.Point(21, 116);
		button23.Location = location;
		this.btnReceivedCash.Name = "btnReceivedCash";
		System.Windows.Forms.Button button24 = this.btnReceivedCash;
		size = new System.Drawing.Size(107, 59);
		button24.Size = size;
		this.btnReceivedCash.TabIndex = 2;
		this.btnReceivedCash.Text = "Received Cash";
		this.btnReceivedCash.UseVisualStyleBackColor = true;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.lblShopServerStatus);
		this.Panel1.Controls.Add(this.lblShiftStatusValue);
		this.Panel1.Controls.Add(this.lblShopServerLable);
		this.Panel1.Controls.Add(this.lblShiftStatus);
		this.Panel1.Controls.Add(this.lblTimeLabel);
		this.Panel1.Controls.Add(this.lblDateLabel);
		this.Panel1.Controls.Add(this.lblPOS);
		this.Panel1.Controls.Add(this.lblSkimmedCashVAlue);
		this.Panel1.Controls.Add(this.lblSkimmedCash);
		this.Panel1.Controls.Add(this.lblReceivedCashValue);
		this.Panel1.Controls.Add(this.lblReceivedCash);
		this.Panel1.Controls.Add(this.lblOpeningCashValue);
		this.Panel1.Controls.Add(this.lblOpenCash);
		this.Panel1.Controls.Add(this.lblUserID);
		this.Panel1.Controls.Add(this.lblUser);
		this.Panel1.Controls.Add(this.lblTime);
		this.Panel1.Controls.Add(this.lblCurrentDate);
		this.Panel1.Controls.Add(this.lblPosNo);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(18, 16);
		panel3.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel4 = this.Panel1;
		size = new System.Drawing.Size(992, 80);
		panel4.Size = size;
		this.Panel1.TabIndex = 1;
		this.lblShopServerStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblShopServerStatus.AutoSize = true;
		this.lblShopServerStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.lblShopServerStatus;
		location = new System.Drawing.Point(871, 41);
		label11.Location = location;
		this.lblShopServerStatus.Name = "lblShopServerStatus";
		System.Windows.Forms.Label label12 = this.lblShopServerStatus;
		size = new System.Drawing.Size(107, 24);
		label12.Size = size;
		this.lblShopServerStatus.TabIndex = 16;
		this.lblShopServerStatus.Text = "Connecting";
		this.lblShopServerStatus.Visible = false;
		this.lblShiftStatusValue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblShiftStatusValue.AutoSize = true;
		this.lblShiftStatusValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.lblShiftStatusValue;
		location = new System.Drawing.Point(871, 13);
		label13.Location = location;
		this.lblShiftStatusValue.Name = "lblShiftStatusValue";
		System.Windows.Forms.Label label14 = this.lblShiftStatusValue;
		size = new System.Drawing.Size(58, 24);
		label14.Size = size;
		this.lblShiftStatusValue.TabIndex = 16;
		this.lblShiftStatusValue.Text = "Open";
		this.lblShopServerLable.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblShopServerLable.AutoSize = true;
		this.lblShopServerLable.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.lblShopServerLable;
		location = new System.Drawing.Point(745, 41);
		label15.Location = location;
		this.lblShopServerLable.Name = "lblShopServerLable";
		System.Windows.Forms.Label label16 = this.lblShopServerLable;
		size = new System.Drawing.Size(120, 24);
		label16.Size = size;
		this.lblShopServerLable.TabIndex = 15;
		this.lblShopServerLable.Text = "Shop Server:";
		this.lblShopServerLable.Visible = false;
		this.lblShiftStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblShiftStatus.AutoSize = true;
		this.lblShiftStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.lblShiftStatus;
		location = new System.Drawing.Point(745, 13);
		label17.Location = location;
		this.lblShiftStatus.Name = "lblShiftStatus";
		System.Windows.Forms.Label label18 = this.lblShiftStatus;
		size = new System.Drawing.Size(110, 24);
		label18.Size = size;
		this.lblShiftStatus.TabIndex = 15;
		this.lblShiftStatus.Text = "Shift Status :";
		this.lblTimeLabel.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblTimeLabel;
		location = new System.Drawing.Point(379, 13);
		label19.Location = location;
		this.lblTimeLabel.Name = "lblTimeLabel";
		System.Windows.Forms.Label label20 = this.lblTimeLabel;
		size = new System.Drawing.Size(36, 13);
		label20.Size = size;
		this.lblTimeLabel.TabIndex = 14;
		this.lblTimeLabel.Text = "Time :";
		this.lblDateLabel.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblDateLabel;
		location = new System.Drawing.Point(174, 13);
		label21.Location = location;
		this.lblDateLabel.Name = "lblDateLabel";
		System.Windows.Forms.Label label22 = this.lblDateLabel;
		size = new System.Drawing.Size(36, 13);
		label22.Size = size;
		this.lblDateLabel.TabIndex = 13;
		this.lblDateLabel.Text = "Date :";
		this.lblPOS.AutoSize = true;
		System.Windows.Forms.Label label23 = this.lblPOS;
		location = new System.Drawing.Point(13, 13);
		label23.Location = location;
		this.lblPOS.Name = "lblPOS";
		System.Windows.Forms.Label label24 = this.lblPOS;
		size = new System.Drawing.Size(54, 13);
		label24.Size = size;
		this.lblPOS.TabIndex = 12;
		this.lblPOS.Text = "POS NO :";
		this.lblSkimmedCashVAlue.AutoSize = true;
		System.Windows.Forms.Label label25 = this.lblSkimmedCashVAlue;
		location = new System.Drawing.Point(479, 41);
		label25.Location = location;
		this.lblSkimmedCashVAlue.Name = "lblSkimmedCashVAlue";
		System.Windows.Forms.Label label26 = this.lblSkimmedCashVAlue;
		size = new System.Drawing.Size(13, 13);
		label26.Size = size;
		this.lblSkimmedCashVAlue.TabIndex = 8;
		this.lblSkimmedCashVAlue.Text = "0";
		this.lblSkimmedCash.AutoSize = true;
		System.Windows.Forms.Label label27 = this.lblSkimmedCash;
		location = new System.Drawing.Point(380, 41);
		label27.Location = location;
		this.lblSkimmedCash.Name = "lblSkimmedCash";
		System.Windows.Forms.Label label28 = this.lblSkimmedCash;
		size = new System.Drawing.Size(83, 13);
		label28.Size = size;
		this.lblSkimmedCash.TabIndex = 7;
		this.lblSkimmedCash.Text = "Skimmed Cash :";
		this.lblReceivedCashValue.AutoSize = true;
		System.Windows.Forms.Label label29 = this.lblReceivedCashValue;
		location = new System.Drawing.Point(274, 40);
		label29.Location = location;
		this.lblReceivedCashValue.Name = "lblReceivedCashValue";
		System.Windows.Forms.Label label30 = this.lblReceivedCashValue;
		size = new System.Drawing.Size(13, 13);
		label30.Size = size;
		this.lblReceivedCashValue.TabIndex = 9;
		this.lblReceivedCashValue.Text = "0";
		this.lblReceivedCash.AutoSize = true;
		System.Windows.Forms.Label label31 = this.lblReceivedCash;
		location = new System.Drawing.Point(172, 40);
		label31.Location = location;
		this.lblReceivedCash.Name = "lblReceivedCash";
		System.Windows.Forms.Label label32 = this.lblReceivedCash;
		size = new System.Drawing.Size(86, 13);
		label32.Size = size;
		this.lblReceivedCash.TabIndex = 11;
		this.lblReceivedCash.Text = "Received Cash :";
		this.lblOpeningCashValue.AutoSize = true;
		System.Windows.Forms.Label label33 = this.lblOpeningCashValue;
		location = new System.Drawing.Point(100, 40);
		label33.Location = location;
		this.lblOpeningCashValue.Name = "lblOpeningCashValue";
		System.Windows.Forms.Label label34 = this.lblOpeningCashValue;
		size = new System.Drawing.Size(13, 13);
		label34.Size = size;
		this.lblOpeningCashValue.TabIndex = 10;
		this.lblOpeningCashValue.Text = "0";
		this.lblOpenCash.AutoSize = true;
		System.Windows.Forms.Label label35 = this.lblOpenCash;
		location = new System.Drawing.Point(13, 40);
		label35.Location = location;
		this.lblOpenCash.Name = "lblOpenCash";
		System.Windows.Forms.Label label36 = this.lblOpenCash;
		size = new System.Drawing.Size(80, 13);
		label36.Size = size;
		this.lblOpenCash.TabIndex = 6;
		this.lblOpenCash.Text = "Opening Cash :";
		this.lblUserID.AutoSize = true;
		System.Windows.Forms.Label label37 = this.lblUserID;
		location = new System.Drawing.Point(632, 13);
		label37.Location = location;
		this.lblUserID.Name = "lblUserID";
		System.Windows.Forms.Label label38 = this.lblUserID;
		size = new System.Drawing.Size(18, 13);
		label38.Size = size;
		this.lblUserID.TabIndex = 2;
		this.lblUserID.Text = "ID";
		this.lblUser.AutoSize = true;
		System.Windows.Forms.Label label39 = this.lblUser;
		location = new System.Drawing.Point(580, 13);
		label39.Location = location;
		this.lblUser.Name = "lblUser";
		System.Windows.Forms.Label label40 = this.lblUser;
		size = new System.Drawing.Size(35, 13);
		label40.Size = size;
		this.lblUser.TabIndex = 1;
		this.lblUser.Text = "User :";
		this.lblTime.AutoSize = true;
		System.Windows.Forms.Label label41 = this.lblTime;
		location = new System.Drawing.Point(479, 13);
		label41.Location = location;
		this.lblTime.Name = "lblTime";
		System.Windows.Forms.Label label42 = this.lblTime;
		size = new System.Drawing.Size(26, 13);
		label42.Size = size;
		this.lblTime.TabIndex = 3;
		this.lblTime.Text = "time";
		this.lblCurrentDate.AutoSize = true;
		System.Windows.Forms.Label label43 = this.lblCurrentDate;
		location = new System.Drawing.Point(274, 13);
		label43.Location = location;
		this.lblCurrentDate.Name = "lblCurrentDate";
		System.Windows.Forms.Label label44 = this.lblCurrentDate;
		size = new System.Drawing.Size(30, 13);
		label44.Size = size;
		this.lblCurrentDate.TabIndex = 5;
		this.lblCurrentDate.Text = "Date";
		this.lblPosNo.AutoSize = true;
		System.Windows.Forms.Label label45 = this.lblPosNo;
		location = new System.Drawing.Point(100, 13);
		label45.Location = location;
		this.lblPosNo.Name = "lblPosNo";
		System.Windows.Forms.Label label46 = this.lblPosNo;
		size = new System.Drawing.Size(29, 13);
		label46.Size = size;
		this.lblPosNo.TabIndex = 4;
		this.lblPosNo.Text = "POS";
		this.tabSearch.Controls.Add(this.grpSearch);
		this.tabSearch.Controls.Add(this.grdAllRecords);
		this.tabSearch.Controls.Add(this.UiCtrlGridBar2);
		System.Windows.Forms.TabPage tabPage4 = this.tabSearch;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabSearch.Name = "tabSearch";
		System.Windows.Forms.TabPage tabPage5 = this.tabSearch;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.tabSearch;
		size = new System.Drawing.Size(1020, 525);
		tabPage6.Size = size;
		this.tabSearch.TabIndex = 1;
		this.tabSearch.Text = "Search";
		this.tabSearch.UseVisualStyleBackColor = true;
		this.grpSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpSearch.Controls.Add(this.Label1);
		this.grpSearch.Controls.Add(this.ddlShop);
		this.grpSearch.Controls.Add(this.lblPOSSearch);
		this.grpSearch.Controls.Add(this.cmbPOS);
		this.grpSearch.Controls.Add(this.btnSearch);
		this.grpSearch.Controls.Add(this.grpDate);
		System.Windows.Forms.GroupBox groupBox3 = this.grpSearch;
		location = new System.Drawing.Point(10, 14);
		groupBox3.Location = location;
		this.grpSearch.Name = "grpSearch";
		System.Windows.Forms.GroupBox groupBox4 = this.grpSearch;
		size = new System.Drawing.Size(1001, 147);
		groupBox4.Size = size;
		this.grpSearch.TabIndex = 7;
		this.grpSearch.TabStop = false;
		this.grpSearch.Text = "Search Criteria";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label1;
		location = new System.Drawing.Point(22, 96);
		label47.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label48 = this.Label1;
		size = new System.Drawing.Size(32, 13);
		label48.Size = size;
		this.Label1.TabIndex = 7;
		this.Label1.Text = "Shop";
		this.ddlShop.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ddlShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlShop;
		location = new System.Drawing.Point(74, 92);
		comboBox.Location = location;
		this.ddlShop.Name = "ddlShop";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlShop;
		size = new System.Drawing.Size(233, 33);
		comboBox2.Size = size;
		this.ddlShop.TabIndex = 6;
		this.lblPOSSearch.AutoSize = true;
		System.Windows.Forms.Label label49 = this.lblPOSSearch;
		location = new System.Drawing.Point(334, 96);
		label49.Location = location;
		this.lblPOSSearch.Name = "lblPOSSearch";
		System.Windows.Forms.Label label50 = this.lblPOSSearch;
		size = new System.Drawing.Size(29, 13);
		label50.Size = size;
		this.lblPOSSearch.TabIndex = 2;
		this.lblPOSSearch.Text = "POS";
		this.cmbPOS.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbPOS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbPOS;
		location = new System.Drawing.Point(386, 92);
		comboBox3.Location = location;
		this.cmbPOS.Name = "cmbPOS";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbPOS;
		size = new System.Drawing.Size(210, 33);
		comboBox4.Size = size;
		this.cmbPOS.TabIndex = 5;
		System.Windows.Forms.Button button25 = this.btnSearch;
		location = new System.Drawing.Point(637, 79);
		button25.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button26 = this.btnSearch;
		size = new System.Drawing.Size(75, 48);
		button26.Size = size;
		this.btnSearch.TabIndex = 4;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.grpDate.Controls.Add(this.dtpFrom);
		this.grpDate.Controls.Add(this.dtpTo);
		this.grpDate.Controls.Add(this.lblToDate);
		this.grpDate.Controls.Add(this.lblFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.grpDate;
		location = new System.Drawing.Point(6, 23);
		groupBox5.Location = location;
		this.grpDate.Name = "grpDate";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDate;
		size = new System.Drawing.Size(622, 60);
		groupBox6.Size = size;
		this.grpDate.TabIndex = 3;
		this.grpDate.TabStop = false;
		this.grpDate.Text = "Date Range";
		this.dtpFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFrom;
		location = new System.Drawing.Point(68, 19);
		dateTimePicker3.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFrom;
		size = new System.Drawing.Size(233, 30);
		dateTimePicker4.Size = size;
		this.dtpFrom.TabIndex = 0;
		this.dtpTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpTo;
		location = new System.Drawing.Point(380, 19);
		dateTimePicker5.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpTo;
		size = new System.Drawing.Size(210, 30);
		dateTimePicker6.Size = size;
		this.dtpTo.TabIndex = 0;
		this.lblToDate.AutoSize = true;
		System.Windows.Forms.Label label51 = this.lblToDate;
		location = new System.Drawing.Point(328, 23);
		label51.Location = location;
		this.lblToDate.Name = "lblToDate";
		System.Windows.Forms.Label label52 = this.lblToDate;
		size = new System.Drawing.Size(20, 13);
		label52.Size = size;
		this.lblToDate.TabIndex = 1;
		this.lblToDate.Text = "To";
		this.lblFromDate.AutoSize = true;
		System.Windows.Forms.Label label53 = this.lblFromDate;
		location = new System.Drawing.Point(16, 23);
		label53.Location = location;
		this.lblFromDate.Name = "lblFromDate";
		System.Windows.Forms.Label label54 = this.lblFromDate;
		size = new System.Drawing.Size(30, 13);
		label54.Size = size;
		this.lblFromDate.TabIndex = 1;
		this.lblFromDate.Text = "From";
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(10, 194);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(1003, 329);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 6;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 166);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1010, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 0;
		this.UiCtrlGridBar2.TabStop = false;
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.btnExit);
		this.Panel2.Controls.Add(this.btnFirst);
		this.Panel2.Controls.Add(this.btnCancel);
		this.Panel2.Controls.Add(this.btnPrevious);
		this.Panel2.Controls.Add(this.btnDelete);
		this.Panel2.Controls.Add(this.btnNext);
		this.Panel2.Controls.Add(this.btnUpdate);
		this.Panel2.Controls.Add(this.btnLast);
		this.Panel2.Controls.Add(this.btnSave);
		this.Panel2.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel5 = this.Panel2;
		location = new System.Drawing.Point(0, 556);
		panel5.Location = location;
		System.Windows.Forms.Panel panel6 = this.Panel2;
		padding = new System.Windows.Forms.Padding(0);
		panel6.Margin = padding;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel7 = this.Panel2;
		size = new System.Drawing.Size(1030, 50);
		panel7.Size = size;
		this.Panel2.TabIndex = 1;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button27 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button27.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button28 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button29.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button30 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button31 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button31.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button32 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button33.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button34 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button35 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button35.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button36 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button37.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button38 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button39 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button39.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button40 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button40.Size = size;
		this.btnUpdate.TabIndex = 4;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button41 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button41.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button42 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button42.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button43 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button43.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button44 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button44.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button45 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button45.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button46 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button46.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TimerCheckConnection.Interval = 60000;
		this.AccessibleDescription = "True";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.tabPOSCashManagement);
		this.KeyPreview = true;
		this.Name = "frmPOSCashManagement";
		this.Text = "POS Cash Management";
		this.tabPOSCashManagement.ResumeLayout(false);
		this.tabPgNewPOSCash.ResumeLayout(false);
		this.tabPgNewPOSCash.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.pnlCash.ResumeLayout(false);
		this.pnlCash.PerformLayout();
		this.grbReceivedOrSkimmedAmount.ResumeLayout(false);
		this.grbReceivedOrSkimmedAmount.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDetail).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.tabSearch.ResumeLayout(false);
		this.grpSearch.ResumeLayout(false);
		this.grpSearch.PerformLayout();
		this.grpDate.ResumeLayout(false);
		this.grpDate.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	[DllImport("Uxtheme.dll", SetLastError = true)]
	public static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

	[DllImport("User32.dll", EntryPoint = "SendMessageW", SetLastError = true)]
	public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, IntPtr lParam);

	[DllImport("User32.dll")]
	private static extern int GetWindowLong(IntPtr handleToWindow, int offsetToValueToGet);

	[DllImport("User32.dll")]
	private static extern IntPtr GetParent(IntPtr h);

	[DllImport("User32.dll")]
	private static extern int SendMessage(IntPtr h, int msg, int param, ref Rectangle data);

	[DllImport("User32.dll")]
	private static extern int SetWindowLong(IntPtr h, int index, int value);

	[DllImport("User32.dll")]
	private static extern int MoveWindow(IntPtr h, int x, int y, int width, int height, bool repaint);

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, grdAllRecords.Name, TextCompare: false) == 0)
			{
				grdAllRecords.FilterMode = FilterMode.None;
				grdAllRecords.RootTable.Columns[0].FormatString = string.Empty;
				grdAllRecords.RootTable.Columns[2].Visible = false;
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RowHeaders = InheritableBoolean.False;
				grdAllRecords.RootTable.TableHeader = InheritableBoolean.True;
				grdAllRecords.ColumnAutoSizeMode = ColumnAutoSizeMode.AllCellsAndHeader;
				grdAllRecords.AutoSizeColumns(grdAllRecords.RootTable);
				grdAllRecords.RootTable.ChildTables[0].Columns[2].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[3].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[1].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[0].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[6].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[7].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.ChildTables[0].Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.AutoSizeColumns(grdAllRecords.RootTable.ChildTables[0]);
				grdAllRecords.RootTable.ChildTables[1].Columns[2].Visible = false;
				grdAllRecords.RootTable.ChildTables[1].Columns[3].Visible = false;
				grdAllRecords.RootTable.ChildTables[1].Columns[1].Visible = false;
				grdAllRecords.RootTable.ChildTables[1].Columns[0].Visible = false;
				grdAllRecords.RootTable.ChildTables[1].Columns[6].Visible = false;
				grdAllRecords.RootTable.ChildTables[1].Columns[7].Visible = false;
				grdAllRecords.RootTable.ChildTables[1].Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.ChildTables[1].Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.ChildTables[1].Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.AutoSizeColumns(grdAllRecords.RootTable.ChildTables[1]);
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				grdAllRecords.RootTable.ChildTables[1].Columns[4].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				grdAllRecords.RootTable.ChildTables[1].Columns[4].Width = 250;
				grdAllRecords.RootTable.ChildTables[0].Columns[4].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				grdAllRecords.RootTable.ChildTables[0].Columns[4].Width = 250;
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				grdAllRecords.RootTable.Columns[4].Width = 250;
				grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				grdAllRecords.RootTable.RowHeight = 50;
				grdAllRecords.HeaderFormatStyle.FontSize = 13f;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, grdDetail.Name, TextCompare: false) == 0)
			{
				grdDetail.RootTable.Columns[0].Visible = false;
				grdDetail.RootTable.Columns[1].Visible = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					grdDetail.RootTable.Columns[4].Visible = false;
				}
				else
				{
					grdDetail.RootTable.Columns[4].Visible = true;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdDetail.Name, grdDetail);
				grdDetail.RootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				grdDetail.RootTable.Columns[2].Width = 250;
				grdDetail.RootTable.Columns[4].ButtonStyle = ButtonStyle.ButtonCell;
				grdDetail.RootTable.Columns[4].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdDetail.EmptyRows = false;
				grdDetail.TotalRow = InheritableBoolean.False;
				grdDetail.FilterMode = FilterMode.None;
				grdDetail.ScrollBars = Janus.Windows.GridEX.ScrollBars.Automatic;
				grdDetail.RowHeaders = InheritableBoolean.False;
				grdDetail.AllowEdit = InheritableBoolean.False;
				grdDetail.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDetail.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDetail.AutoSizeColumns();
				grdDetail.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				grdDetail.RootTable.RowHeight = 50;
				grdDetail.HeaderFormatStyle.FontSize = 13f;
				grdDetail.RootTable.Columns[2].Width = 250;
				grdDetail.RootTable.Columns[3].Width = 230;
			}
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
			btnGemerateXReport.Enabled = true;
			btnReports.Enabled = true;
			if (((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false) && Mode != global::Utility.Utility.EnumDataMode.Disabled)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				btnNew.Enabled = false;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnReceivedCash.Enabled = false;
				btnCashSkimming.Enabled = false;
				btnCashShiftClosing.Enabled = false;
				btnOK1.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				CanUpdate = false;
				btnNew.Enabled = false;
				btnCancel.Enabled = false;
				btnGemerateXReport.Enabled = true;
				if (mobjControlList["btnPrint"] == null)
				{
					btnReports.Enabled = false;
				}
				else
				{
					btnReports.Enabled = true;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnSave.Enabled = false;
				btnCancel.Enabled = true;
				btnDelete.Enabled = false;
				btnGemerateXReport.Enabled = false;
				btnReports.Enabled = false;
				CanUpdate = false;
				btnNew.Enabled = false;
				btnReports.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnReceivedCash.Enabled = false;
					btnCashSkimming.Enabled = false;
					btnCashShiftClosing.Enabled = false;
				}
				else
				{
					btnReceivedCash.Enabled = true;
					btnCashSkimming.Enabled = true;
					btnCashShiftClosing.Enabled = true;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblShiftStatusValue.Text, "Close", TextCompare: false) == 0)
				{
					btnGemerateXReport.Enabled = true;
				}
				else if ((mobjControlList["chkSystemCash"] == null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblShiftStatusValue.Text, "Open", TextCompare: false) == 0) ? true : false)
				{
					btnGemerateXReport.Enabled = false;
				}
				else if ((mobjControlList["chkSystemCash"] != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblShiftStatusValue.Text, "Open", TextCompare: false) == 0) ? true : false)
				{
					btnGemerateXReport.Enabled = true;
				}
				if (mobjControlList["btnPrint"] == null)
				{
					btnReports.Enabled = false;
				}
				else
				{
					btnReports.Enabled = true;
				}
				btnReceivedCash.Enabled = !IsClosed;
				btnCashSkimming.Enabled = !IsClosed;
				btnCashShiftClosing.Enabled = !IsClosed;
				btnOK1.Enabled = !IsClosed;
				if (mobjControlList["btnUpdate"] == null)
				{
					CanUpdate = false;
				}
				else
				{
					CanUpdate = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnReceivedCash.Enabled = false;
				btnCashSkimming.Enabled = false;
				btnCashShiftClosing.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				CanUpdate = false;
				btnNew.Enabled = false;
				btnCancel.Enabled = false;
				btnGemerateXReport.Enabled = false;
				if (mobjControlList["btnPrint"] == null)
				{
					btnReports.Enabled = false;
				}
				else
				{
					btnReports.Enabled = true;
				}
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, btnDelete.Name))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes)
				{
					if (global::Utility.Utility.gblnIsOfflineTill)
					{
						string empty = string.Empty;
						if (ConfigurationManager.AppSettings["ShopServerInfo"] == null)
						{
							empty = new OfflinePOSConfigDAL().GetShopServerInfo();
							string[] array = empty.Split(';');
							new POSCashManagmentDAL().DeleteShift(intPKID, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, array[0], array[1]);
						}
						else
						{
							string[] array2 = ConfigurationManager.AppSettings["ShopServerInfo"].Split(',');
							if (array2.Length == 2)
							{
								new POSCashManagmentDAL().DeleteShift(intPKID, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, array2[0], array2[1]);
							}
							else
							{
								if (array2.Length == 2)
								{
									throw new Exception("Offline POS is not properly configured.");
								}
								empty = new OfflinePOSConfigDAL().GetShopServerInfo();
								string[] array = empty.Split(';');
								new POSCashManagmentDAL().DeleteShift(intPKID, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, array[0], array[1]);
							}
						}
					}
					else
					{
						new POSCashManagmentDAL().DeleteShift(intPKID, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					}
					grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
					GetAllRecords();
					grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
					grdAllRecords.MoveFirst();
					grdAllRecords_SelectionChanged(null, null);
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

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetComputerList.ToString()]).Copy();
			cmbPOS.DisplayMember = "POS Code";
			cmbPOS.ValueMember = "POS Code";
			cmbPOS.DataSource = dataTable;
			dataTable.Rows[0][1] = ModUtlVariables.gstrComboZeroIndexString;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				cmbPOS.Text = ModUtlVariables.gObjUserInfo.POSCode;
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				dataTable2.Rows.RemoveAt(0);
				ddlShop.DisplayMember = "Shop";
				ddlShop.ValueMember = "Shop ID";
				ddlShop.DataSource = dataTable2;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				ddlShop.DisplayMember = "Shop";
				ddlShop.ValueMember = "Shop ID";
				ddlShop.DataSource = filterDataFromDataTable;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			mobjModel = new POSCashManagment();
			POSCashManagment pOSCashManagment = mobjModel;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, EnumCashRecevieSkim.Received.ToString(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, EnumCashRecevieSkim.Skimmed.ToString(), TextCompare: false) == 0))
			{
				pOSCashManagment.CashCounted = 0.0;
				pOSCashManagment.CashSubmitted = 0.0;
				pOSCashManagment.ClosingCash = 0.0;
				pOSCashManagment.IsClosed = false;
				pOSCashManagment.Notes = "";
				string s = lblOpeningCashValue.Text.Trim();
				POSCashManagment pOSCashManagment2 = pOSCashManagment;
				double result = pOSCashManagment2.Opening;
				double.TryParse(s, out result);
				pOSCashManagment2.Opening = result;
				pOSCashManagment.PosCashManagementID = 0;
				pOSCashManagment.POSCode = lblPosNo.Text;
				pOSCashManagment.POSDate = CBOCollectionDAL.GetServerDateTime();
				pOSCashManagment.ShopClosingID = 0;
				pOSCashManagment.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				pOSCashManagment.Detail = new POSCashManagmentDetail();
				string s2 = txtAmount.Text.Trim();
				POSCashManagmentDetail detail = pOSCashManagment.Detail;
				result = detail.Amount;
				double.TryParse(s2, out result);
				detail.Amount = result;
				pOSCashManagment.Detail.DetailDate = pOSCashManagment.POSDate;
				pOSCashManagment.Detail.Notes = string.Empty;
				pOSCashManagment.Detail.POSCashManagementID = 0;
				pOSCashManagment.Detail.POSCashManagementID = 0;
				pOSCashManagment.Detail.ShopClosingID = 0;
				pOSCashManagment.Detail.ShopId = pOSCashManagment.ShopID;
				pOSCashManagment.Detail.Type = (POSCashManagmentDetailType.POSCashTypes)CashMode;
				pOSCashManagment.Detail.ActivityLog = new ActivityLog();
				pOSCashManagment.Detail.ActivityLog.ScreenTitle = Text;
				pOSCashManagment.Detail.ActivityLog.ShopID = pOSCashManagment.ShopID;
				pOSCashManagment.Detail.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				pOSCashManagment.UserID = ModUtlVariables.gObjUserInfo.UserID;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, btnCashShiftClosing.Name, TextCompare: false) == 0)
			{
				string s3 = txtCashCounted.Text.Trim();
				POSCashManagment pOSCashManagment2 = pOSCashManagment;
				double result = pOSCashManagment2.CashCounted;
				double.TryParse(s3, out result);
				pOSCashManagment2.CashCounted = result;
				string s4 = txtCashSubmitted.Text.Trim();
				pOSCashManagment2 = pOSCashManagment;
				result = pOSCashManagment2.CashSubmitted;
				double.TryParse(s4, out result);
				pOSCashManagment2.CashSubmitted = result;
				string s5 = txtClosingCashInTill.Text.Trim();
				pOSCashManagment2 = pOSCashManagment;
				result = pOSCashManagment2.ClosingCash;
				double.TryParse(s5, out result);
				pOSCashManagment2.ClosingCash = result;
				string s6 = lblOpeningCashValue.Text.Trim();
				pOSCashManagment2 = pOSCashManagment;
				result = pOSCashManagment2.Opening;
				double.TryParse(s6, out result);
				pOSCashManagment2.Opening = result;
				string s7 = lblReceivedCashValue.Text.Trim();
				pOSCashManagment2 = pOSCashManagment;
				result = pOSCashManagment2.CashReceived;
				double.TryParse(s7, out result);
				pOSCashManagment2.CashReceived = result;
				string s8 = lblSkimmedCashVAlue.Text.Trim();
				pOSCashManagment2 = pOSCashManagment;
				result = pOSCashManagment2.CashSkimmed;
				double.TryParse(s8, out result);
				pOSCashManagment2.CashSkimmed = result;
				pOSCashManagment.IsClosed = true;
				if (txtCashCounted.Tag == null)
				{
					pOSCashManagment.Notes = string.Empty;
				}
				else
				{
					pOSCashManagment.Notes = Conversions.ToString(txtCashCounted.Tag);
				}
				pOSCashManagment.PosCashManagementID = intPKID;
				pOSCashManagment.POSCode = lblPosNo.Text;
				pOSCashManagment.POSDate = dtClosingDate.Value;
				pOSCashManagment.OpeningTime = OpeningDate;
				pOSCashManagment.ShopClosingID = intShopClosingID;
				pOSCashManagment.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				DataTable dataTable = new POSCashManagmentDAL().GenerateXReport(mobjModel);
				if (dataTable.Rows.Count == 0)
				{
					pOSCashManagment.NetSales = 0.0;
				}
				else
				{
					string s9 = Conversions.ToString(dataTable.Compute("sum([Cash Received])", ""));
					pOSCashManagment2 = pOSCashManagment;
					result = pOSCashManagment2.NetSales;
					double.TryParse(s9, out result);
					pOSCashManagment2.NetSales = result;
				}
				pOSCashManagment.UserID = ModUtlVariables.gObjUserInfo.UserID;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, btnDelete.Name, TextCompare: false) == 0)
			{
				pOSCashManagment.PosCashManagementID = intPKID;
				pOSCashManagment.ShopClosingID = intShopClosingID;
				pOSCashManagment.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				pOSCashManagment.POSCode = grdAllRecords.GetRow().Cells[3].Text;
				pOSCashManagment.POSDate = Conversions.ToDate(grdAllRecords.GetRow().Cells[4].Value);
			}
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				pOSCashManagment.ExchangeRate = ModUtlVariables.ExchangeRate;
			}
			pOSCashManagment.ActivityLog = new ActivityLog();
			pOSCashManagment.ActivityLog.ScreenTitle = Text;
			pOSCashManagment.ActivityLog.ShopID = pOSCashManagment.ShopID;
			pOSCashManagment.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			pOSCashManagment = null;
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
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Where convert(datetime, convert(varchar, left(POSDate,11),102),102) between '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd"), "' and '"), dtpTo.Value.Date.ToString("yyyy-MM-dd")), "' And ShopID in( "), ddlShop.SelectedValue), " ) "));
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbPOS.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbPOS.Text, string.Empty, TextCompare: false) != 0))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" and POSCode = '", cmbPOS.SelectedValue), "'")));
			}
			DataSet allRecords = new POSCashManagmentDAL().GetAllRecords(text);
			grdAllRecords.DataMember = "Shift Closing";
			grdAllRecords.DataSource = allRecords;
			allRecords.Tables["Shift Closing"].Columns["Cash Difference"].Expression = "isnull([Cash Counted],0) - (isnull(Opening,0) + isnull([Cash Received],0) + isnull([Net Sales],0) - isnull([Cash Skimmed],0) )";
			grdAllRecords.RetrieveStructure(retrieveChildTables: true);
			UiCtrlGridBar2.txtGridTitle.Text = string.Format("Point Of Sale Cash Management ", dtpFrom.Value.ToString("dd/MMM/yyyy"), dtpTo.Value.ToString("dd/MMM/yyyy"));
			ApplyGridSettings(grdAllRecords.Name);
			if (isPOSEnabled())
			{
				grdAllRecords.Font = new Font(grdAllRecords.Font.FontFamily, 10f);
			}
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
		bool result;
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, EnumCashRecevieSkim.Received.ToString(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, EnumCashRecevieSkim.Skimmed.ToString(), TextCompare: false) == 0))
			{
				try
				{
					double num = Convert.ToDouble(txtAmount.Text.Trim());
					if (!(num < 0.0))
					{
						goto end_IL_0037;
					}
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					txtAmount.Focus();
					txtAmount.SelectAll();
					result = false;
					goto end_IL_0002;
					end_IL_0037:;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					txtAmount.Focus();
					txtAmount.SelectAll();
					result = false;
					ProjectData.ClearProjectError();
					goto end_IL_0002;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, btnCashShiftClosing.Name, TextCompare: false) == 0)
			{
				new OfflinePOSConfigDAL().CheckPendingSalesBeforeClosings(ModUtlVariables.gObjUserInfo.POSCode, DateTime.MinValue);
				try
				{
					double num2 = Convert.ToDouble(txtCashCounted.Text.Trim());
					if (!(num2 < 0.0))
					{
						goto end_IL_0113;
					}
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					txtCashCounted.Focus();
					txtCashCounted.SelectAll();
					result = false;
					goto end_IL_0002;
					end_IL_0113:;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					txtCashCounted.Focus();
					txtCashCounted.SelectAll();
					result = false;
					ProjectData.ClearProjectError();
					goto end_IL_0002;
				}
				try
				{
					double num3 = Convert.ToDouble(txtCashSubmitted.Text.Trim());
					if (!(num3 < 0.0))
					{
						goto end_IL_01b3;
					}
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					txtCashSubmitted.Focus();
					txtCashSubmitted.SelectAll();
					result = false;
					goto end_IL_0002;
					end_IL_01b3:;
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					txtCashSubmitted.Focus();
					txtCashSubmitted.SelectAll();
					result = false;
					ProjectData.ClearProjectError();
					goto end_IL_0002;
				}
				try
				{
					double num4 = Convert.ToDouble(txtClosingCashInTill.Text.Trim());
					if (!(num4 < 0.0))
					{
						goto end_IL_0255;
					}
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					txtClosingCashInTill.Focus();
					txtClosingCashInTill.SelectAll();
					result = false;
					goto end_IL_0002;
					end_IL_0255:;
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					txtClosingCashInTill.Focus();
					txtClosingCashInTill.SelectAll();
					result = false;
					ProjectData.ClearProjectError();
					goto end_IL_0002;
				}
			}
			FillModel(Condition);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, btnCashShiftClosing.Name, TextCompare: false) == 0)
			{
				POSCashManagment pOSCashManagment = mobjModel;
				if (((pOSCashManagment.CashDifference != 0.0 && Math.Abs(pOSCashManagment.CashDifference) > 1.0) ? true : false) && MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgPhysicalAndSystemCash"), ModUtlVariables.gstrMsgTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.No)
				{
					result = false;
				}
				else
				{
					DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
					if (DateTime.Compare(dtClosingDate.Value, serverDateTime) <= 0)
					{
						Confirmation = true;
						goto IL_03eb;
					}
					if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidClosingDate"), MessageBoxDefaultButton.Button2) != DialogResult.No)
					{
						Confirmation = false;
						goto IL_03eb;
					}
					dtClosingDate.Focus();
					result = false;
				}
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, btnDelete.Name, TextCompare: false) != 0)
				{
					goto IL_050c;
				}
				if (ConfigurationManager.AppSettings["ShopServerInfo"] != null)
				{
					string[] array = ConfigurationManager.AppSettings["ShopServerInfo"].Split(',');
					if (array.Length != 2)
					{
						goto IL_050c;
					}
					result = new POSCashManagmentDAL().CanDelete(mobjModel.POSCode, mobjModel.ShopID, mobjModel.ShopClosingID, mobjModel.POSDate, array[0], array[1]);
				}
				else
				{
					result = new POSCashManagmentDAL().CanDelete(mobjModel.POSCode, mobjModel.ShopID, mobjModel.ShopClosingID, mobjModel.POSDate);
				}
			}
			goto end_IL_0002;
			IL_050c:
			result = true;
			goto end_IL_0002;
			IL_03eb:
			result = new POSCashManagmentDAL().IsValidPOSClosingDate(mobjModel.ShopID, mobjModel.POSCode, mobjModel.POSDate);
			end_IL_0002:;
		}
		catch (Exception ex9)
		{
			ProjectData.SetProjectError(ex9);
			Exception ex10 = ex9;
			throw ex10;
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
			dtpTo.Value = CBOCollectionDAL.GetServerDateTime();
			int result = 0;
			int.TryParse(Convert.ToString(global::Utility.Utility.GetSystemConfigurationValue("DataViewLimitation")), out result);
			if ((result >= 7) | (result == 0))
			{
				dtpFrom.Value = dtpTo.Value.AddDays(-7.0);
			}
			dtClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
			Confirmation = true;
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

	private void frmPOSCashManagement_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmPOSCashManagement_Leave(object sender, EventArgs e)
	{
	}

	private void frmPOSCashManagement_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				int result = 0;
				int.TryParse(Convert.ToString(global::Utility.Utility.GetSystemConfigurationValue("DataViewLimitation")), out result);
				if (result > 0)
				{
					NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefSecurityUser");
					if (formSecurityControls["DataViewLimitation"] != null)
					{
						dtpFrom.MinDate = CBOCollectionDAL.GetServerDateTime().AddDays(checked(result * -1));
						dtpFrom.MinDate = dtpFrom.MinDate;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFrom);
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			btnReports.Enabled = false;
			string text = "rptlandscapeReport";
			btnReports.Tag = text;
			btnReports.DropDownItems[text].Visible = false;
			btnReports.Text = btnReports.DropDownItems[text].Text;
			ReSetControls();
			FillCombos();
			grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
			GetAllRecords();
			grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
			grdAllRecords.MoveFirst();
			grdAllRecords_SelectionChanged(null, null);
			grbReceivedOrSkimmedAmount.Size = grbReceivedOrSkimmedAmount.GetPreferredSize(grbReceivedOrSkimmedAmount.Size);
			ApplyFontSize();
			chkprintskimrpt.Visible = false;
			if (isPOSEnabled())
			{
				btnTouchPOS.Visible = true;
				SetControlsForPOS();
			}
			txtAmount.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			dtClosingDate.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCashCounted.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCashSubmitted.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtClosingCashInTill.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnOSK.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
			chkDetailReport.Image = Image.FromFile(Application.StartupPath + "\\Images\\checked.jpg");
			chkprintskimrpt.Image = Image.FromFile(Application.StartupPath + "\\Images\\unchecked.jpg");
			dtpFrom.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			dtpTo.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			ddlShop.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbPOS.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.Text = "Summary Report";
			Button button = btnOSK;
			button.Anchor = AnchorStyles.Top | AnchorStyles.Left;
			button = null;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnReceivedCash_Click(object sender, EventArgs e)
	{
		try
		{
			CashMode = EnumCashRecevieSkim.Received;
			grbReceivedOrSkimmedAmount.Text = "Received Amount";
			txtAmount.Text = string.Empty;
			GroupBox groupBox = grbReceivedOrSkimmedAmount;
			Point location = new Point(grbReceivedOrSkimmedAmount.Location.X, btnReceivedCash.Location.Y);
			groupBox.Location = location;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(btnShowDetail.Tag, "Show", TextCompare: false))
			{
				grdDetail.Visible = false;
				grbReceivedOrSkimmedAmount.Size = grbReceivedOrSkimmedAmount.GetPreferredSize(grbReceivedOrSkimmedAmount.Size);
				btnShowDetail.Tag = "Hide";
				btnShowDetail.Text = ">>";
			}
			grbReceivedOrSkimmedAmount.Visible = true;
			chkprintskimrpt.Visible = false;
			txtAmount.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		grbReceivedOrSkimmedAmount.Visible = false;
	}

	private void btnCashSkimming_Click(object sender, EventArgs e)
	{
		try
		{
			CashMode = EnumCashRecevieSkim.Skimmed;
			grbReceivedOrSkimmedAmount.Text = "Skimmed Amount";
			txtAmount.Text = string.Empty;
			GroupBox groupBox = grbReceivedOrSkimmedAmount;
			Point location = new Point(grbReceivedOrSkimmedAmount.Location.X, btnCashSkimming.Location.Y);
			groupBox.Location = location;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(btnShowDetail.Tag, "Show", TextCompare: false))
			{
				grdDetail.Visible = false;
				grbReceivedOrSkimmedAmount.Size = grbReceivedOrSkimmedAmount.GetPreferredSize(grbReceivedOrSkimmedAmount.Size);
				btnShowDetail.Tag = "Hide";
				btnShowDetail.Text = ">>";
			}
			grbReceivedOrSkimmedAmount.Visible = true;
			chkprintskimrpt.Visible = true;
			ToolTip1.SetToolTip(chkprintskimrpt, "Print 3 Inch Skim Cash Report");
			chkprintskimrpt.CheckState = CheckState.Unchecked;
			txtAmount.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCashShiftClosing_Click(object sender, EventArgs e)
	{
		dtClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
		txtCashCounted.Text = string.Empty;
		txtCashSubmitted.Text = string.Empty;
		txtClosingCashInTill.Text = string.Empty;
		pnlCash.Visible = true;
		txtCashCounted.Focus();
	}

	private void btncancel1_Click(object sender, EventArgs e)
	{
		pnlCash.Visible = false;
	}

	private void btnOpen_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				frmCashFlowNotesEntry frmCashFlowNotesEntry2 = new frmCashFlowNotesEntry();
				ModUtlGlobalFunctions.ApplyStyleSheet(frmCashFlowNotesEntry2, frmCashFlowNotesEntry2.Name);
				if (isPOSEnabled())
				{
					frmCashFlowNotesEntry2.Height += 50;
					frmCashFlowNotesEntry2.Width += 90;
				}
				frmCashFlowNotesEntry2.isPOSEnabled = isPOSEnabled();
				if (txtCashCounted.Tag == null)
				{
					frmCashFlowNotesEntry2.NotesDetails = string.Empty;
				}
				else
				{
					frmCashFlowNotesEntry2.NotesDetails = txtCashCounted.Tag.ToString();
				}
				frmCashFlowNotesEntry2.ShowDialog();
				txtCashCounted.Text = Conversions.ToString(frmCashFlowNotesEntry2.Amount);
				txtCashCounted.Tag = frmCashFlowNotesEntry2.NotesDetails;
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

	private void SetPosInfo()
	{
		try
		{
			lblPosNo.Text = ModUtlVariables.gObjUserInfo.POSCode;
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			Label label = lblCurrentDate;
			object instance = serverDateTime.Date;
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
			object[] arguments = array;
			bool[] array2 = new bool[1] { true };
			object obj = NewLateBinding.LateGet(instance, null, "ToString", arguments, null, null, array2);
			if (array2[0])
			{
				global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array[0]);
			}
			label.Text = Conversions.ToString(obj);
			lblTime.Text = serverDateTime.ToString("hh:mm tt");
			lblUserID.Text = ModUtlVariables.gObjUserInfo.UserName;
			lblOpeningCashValue.Text = Conversions.ToString(NewLateBinding.LateGet(new POSCashManagmentDAL().GetPOSOpeningCash(lblPosNo.Text, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), null, "ToString", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))) }, null, null, null));
			DataTable pOSReceivedCash = new POSCashManagmentDAL().GetPOSReceivedCash(lblPosNo.Text, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			if (pOSReceivedCash == null)
			{
				lblReceivedCashValue.Text = "0";
				intPKID = 0;
				intShopClosingID = 0;
				OpeningDate = CBOCollectionDAL.GetServerDateTime();
				ClosingDate = OpeningDate;
				IsClosed = false;
				lblShiftStatusValue.Text = "Open";
			}
			else if (pOSReceivedCash.Rows.Count == 0)
			{
				lblReceivedCashValue.Text = "0";
				intPKID = 0;
				intShopClosingID = 0;
				OpeningDate = CBOCollectionDAL.GetServerDateTime();
				ClosingDate = OpeningDate;
				IsClosed = false;
				lblShiftStatusValue.Text = "Open";
			}
			else
			{
				double result = 0.0;
				double.TryParse(pOSReceivedCash.Rows[0][0].ToString(), out result);
				lblReceivedCashValue.Text = Conversions.ToString(NewLateBinding.LateGet(result, null, "ToString", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))) }, null, null, null));
				intPKID = Conversions.ToInteger(pOSReceivedCash.Rows[0][1]);
				intShopClosingID = Conversions.ToInteger(pOSReceivedCash.Rows[0][2]);
				OpeningDate = Conversions.ToDate(pOSReceivedCash.Rows[0][3]);
				ClosingDate = Conversions.ToDate(pOSReceivedCash.Rows[0][4]);
				IsClosed = Conversions.ToBoolean(pOSReceivedCash.Rows[0][5]);
				lblShiftStatusValue.Text = "Open";
			}
			lblSkimmedCashVAlue.Text = Conversions.ToString(NewLateBinding.LateGet(new POSCashManagmentDAL().GetPOSSkimmedCash(lblPosNo.Text, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), null, "ToString", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))) }, null, null, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void IsPOSOpened()
	{
		try
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			if (btnReceivedCash.Enabled)
			{
				bool enabled = new POSCashManagmentDAL().IsPOSOpened(lblPosNo.Text, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				btnCashSkimming.Enabled = enabled;
				btnGemerateXReport.Enabled = enabled;
				btnCashShiftClosing.Enabled = enabled;
				btnOK1.Enabled = enabled;
				btnReports.Enabled = enabled;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate(global::Utility.Utility.EnumDataMode.Disabled, CashMode.ToString()))
			{
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes)
			{
				if (global::Utility.Utility.gblnIsOfflineTill)
				{
					string empty = string.Empty;
					if (ConfigurationManager.AppSettings["ShopServerInfo"] != null)
					{
						string[] array = ConfigurationManager.AppSettings["ShopServerInfo"].Split(',');
						if (array.Length == 2)
						{
							new POSCashManagmentDAL().ReceiveSkimCash(mobjModel, array[0], array[1]);
							if (chkprintskimrpt.Checked)
							{
								FunAddSkimReportParameters();
							}
						}
						else
						{
							empty = new OfflinePOSConfigDAL().GetShopServerInfo();
							string[] array2 = empty.Split(';');
							if (array2.Length != 2)
							{
								throw new Exception("Shop Server information is missing");
							}
							new POSCashManagmentDAL().ReceiveSkimCash(mobjModel, array2[0], array2[1]);
							if (chkprintskimrpt.Checked)
							{
								FunAddSkimReportParameters();
							}
						}
					}
					else
					{
						empty = new OfflinePOSConfigDAL().GetShopServerInfo();
						string[] array2 = empty.Split(';');
						if (array2.Length != 2)
						{
							throw new Exception("Shop Server information is missing");
						}
						new POSCashManagmentDAL().ReceiveSkimCash(mobjModel, array2[0], array2[1]);
						if (chkprintskimrpt.Checked)
						{
							FunAddSkimReportParameters();
						}
					}
				}
				else
				{
					new POSCashManagmentDAL().ReceiveSkimCash(mobjModel);
					if (chkprintskimrpt.Checked)
					{
						FunAddSkimReportParameters();
					}
				}
				ReSetControls();
				grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
				GetAllRecords();
				grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
				grdAllRecords.MoveFirst();
				grdAllRecords_SelectionChanged(null, null);
			}
			grbReceivedOrSkimmedAmount.Visible = false;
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

	private void FunAddSkimReportParameters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Shop Activiites\\POSCashManagementSkimmed.rdlc");
			hashtable.Add("CompanyNameSkimmed", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(hashtable["CompanyNameSkimmed"], "", TextCompare: false))
			{
				hashtable["CompanyNameSkimmed"] = " ";
			}
			hashtable.Add("CompanyAddressSkimmed", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(hashtable["CompanyAddressSkimmed"], "", TextCompare: false))
			{
				hashtable["CompanyAddressSkimmed"] = " ";
			}
			hashtable.Add("POSCashIDSkimmed", intPKID);
			hashtable.Add("ShopIDSkimmed", RuntimeHelpers.GetObjectValue(ddlShop.SelectedValue));
			hashtable.Add("POSCodeSkimmed", lblPosNo.Text);
			hashtable.Add("UserSkimmed", lblUserID.Text);
			hashtable.Add("SkimCash", txtAmount.Text);
			hashtable.Add("PrintRights", "True");
			ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
			reportViewerFor.Print = false;
			reportViewerFor.paramlist = hashtable;
			reportViewerFor.InvoiceType = "POSCashManagementSkimmed";
			reportViewerFor.ShowDialog();
			reportViewerFor.HideDetail = false;
			reportViewerFor.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnGemerateXReport_Click(object sender, EventArgs e)
	{
		try
		{
			frmGenerateXReport frmGenerateXReport2 = new frmGenerateXReport();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmGenerateXReport2, frmGenerateXReport2.Name);
			POSCashManagment pOSCashManagment = new POSCashManagment();
			pOSCashManagment.PosCashManagementID = intPKID;
			pOSCashManagment.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			pOSCashManagment.POSCode = lblPosNo.Text;
			if (IsClosed)
			{
				pOSCashManagment.POSDate = ClosingDate;
			}
			else
			{
				pOSCashManagment.POSDate = CBOCollectionDAL.GetServerDateTime();
			}
			pOSCashManagment.OpeningTime = OpeningDate;
			DataTable dataTable = new POSCashManagmentDAL().GenerateXReport(pOSCashManagment);
			frmGenerateXReport2.DataTable = dataTable;
			frmGenerateXReport2.TopMost = false;
			frmGenerateXReport2.isPOSEnabled = isPOSEnabled();
			frmGenerateXReport2.ShowDialog(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnOK1_Click(object sender, EventArgs e)
	{
		try
		{
			txtCashCounted_Leave(RuntimeHelpers.GetObjectValue(sender), e);
			if (!IsValidate(global::Utility.Utility.EnumDataMode.Disabled, btnCashShiftClosing.Name))
			{
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (global::Utility.Utility.gblnIsOfflineTill && new POSCashManagmentDAL().CheckPendingSales())
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSomePendingSales"));
				return;
			}
			POSCashManagment pOSCashManagment = new POSCashManagment();
			pOSCashManagment.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			pOSCashManagment.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			pOSCashManagment.OpeningTime = ClosingDate;
			DateTime value = dtClosingDate.Value;
			bool flag = new POSCashManagmentDAL().CheckPendingHoldInvoices(pOSCashManagment, value);
			if (!ModUtlVariables.gblnRestaurant_Sales && ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "HoldInvoiceRestriction") != null)
			{
				int num = Conversions.ToInteger(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "HoldInvoiceRestriction"));
				if (flag)
				{
					switch (num)
					{
					case 1:
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHoldInvoiceWarning"));
						break;
					case 2:
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHoldInvoiceBlock"));
						return;
					}
				}
			}
			if ((ModUtlVariables.gblnShowSaveConfirmationMessages && Confirmation) ? true : false)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes)
			{
				if (global::Utility.Utility.gblnIsOfflineTill)
				{
					string empty = string.Empty;
					if (ConfigurationManager.AppSettings["ShopServerInfo"] == null)
					{
						empty = new OfflinePOSConfigDAL().GetShopServerInfo();
						string[] array = empty.Split(';');
						if (array.Length != 2)
						{
							throw new Exception("Shop Server information is missing");
						}
						new POSCashManagmentDAL().UpdateShiftClosing(mobjModel, array[0], array[1]);
					}
					else
					{
						string[] array2 = ConfigurationManager.AppSettings["ShopServerInfo"].Split(',');
						if (array2.Length == 2)
						{
							new POSCashManagmentDAL().UpdateShiftClosing(mobjModel, array2[0], array2[1]);
						}
						else
						{
							empty = new OfflinePOSConfigDAL().GetShopServerInfo();
							string[] array = empty.Split(';');
							if (array.Length != 2)
							{
								throw new Exception("Shop Server information is missing");
							}
							new POSCashManagmentDAL().UpdateShiftClosing(mobjModel, array[0], array[1]);
						}
					}
				}
				else
				{
					new POSCashManagmentDAL().UpdateShiftClosing(mobjModel);
				}
				ReSetControls();
				grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
				GetAllRecords();
				grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
				grdAllRecords.MoveFirst();
				grdAllRecords_SelectionChanged(null, null);
			}
			pnlCash.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
			GetAllRecords();
			grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
			grdAllRecords.MoveFirst();
			grdAllRecords_SelectionChanged(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				btnSave.PerformClick();
				return;
			}
			if (e.Control & (e.KeyCode == Keys.U))
			{
				btnUpdate.PerformClick();
				return;
			}
			if (e.Control & (e.KeyCode == Keys.D))
			{
				btnDelete.PerformClick();
				return;
			}
			if (e.Control & (e.KeyCode == Keys.N))
			{
				btnNew.PerformClick();
				return;
			}
			if (e.Control & (e.KeyCode == Keys.E))
			{
				btnCancel.PerformClick();
				return;
			}
			if (e.Control & (e.KeyCode == Keys.X))
			{
				btnExit.PerformClick();
				return;
			}
			if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "POS Cash Flow");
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
			if (e.KeyCode != Keys.Escape)
			{
				return;
			}
			try
			{
				OSK.Kill();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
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
				SetPosInfo();
				IsPOSOpened();
				tabPOSCashManagement.SelectedTab = tabPgNewPOSCash;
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
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
			{
				grdAllRecords.MoveFirst();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
			{
				grdAllRecords.MovePrevious();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
			{
				grdAllRecords.MoveNext();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
			{
				grdAllRecords.MoveLast();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public string FunAddReportCriteria()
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
		try
		{
			Hashtable hashtable = new Hashtable();
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
			{
				hashtable.Add("ShowHeader", true);
			}
			else
			{
				hashtable.Add("ShowHeader", false);
			}
			hashtable.Add("ReportPath", "\\Shop Activiites\\rptPOSCashManagement.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()];
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Shop ID] =", ddlShop.SelectedValue)));
				DataTable dataTable = filterDataFromDataTable.ToTable();
				hashtable.Add("StrCompanyAddress", dataTable.Rows[0]["Address"].ToString());
			}
			else
			{
				hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress.ToString());
			}
			hashtable.Add("@POSCashID", intPKID);
			hashtable.Add("@ShopID", RuntimeHelpers.GetObjectValue(ddlShop.SelectedValue));
			hashtable.Add("SubreportView", chkDetailReport.Checked);
			hashtable.Add("ShowSaleDetail", chkDetailReport.Checked);
			hashtable.Add("@POSCode", ModUtlVariables.gObjUserInfo.POSCode);
			hashtable.Add("ShowMultiplePayments", Conversions.ToBoolean("True"));
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void btnShowClosingDetail_Click(object sender, EventArgs e)
	{
		try
		{
			FunAddReportPramaters();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashCounted_GotFocus(object sender, EventArgs e)
	{
		try
		{
			FocusedControl = "CashCounted";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashSubmitted_GotFocus(object sender, EventArgs e)
	{
		try
		{
			FocusedControl = "CashSubmitted";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashCounted_Leave(object sender, EventArgs e)
	{
		try
		{
			double.TryParse(txtCashCounted.Text.Trim(), out var result);
			double.TryParse(txtCashSubmitted.Text.Trim(), out var result2);
			txtClosingCashInTill.Text = Conversions.ToString(NewLateBinding.LateGet(result - result2, null, "ToString", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))) }, null, null, null));
			if (result - result2 < 0.0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCashSubmittedShouldLess"));
				txtCashSubmitted.Focus();
				txtCashSubmitted.SelectAll();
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

	private void grbReceivedOrSkimmedAmount_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RootTable != null && grdAllRecords.RecordCount != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Table.Key, grdAllRecords.RootTable.Key, TextCompare: false) == 0)
			{
				grdAllRecords_SelectionChanged(RuntimeHelpers.GetObjectValue(sender), e);
				tabPOSCashManagement.SelectedTab = tabPgNewPOSCash;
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RootTable == null)
			{
				SetPosInfo();
				IsPOSOpened();
			}
			else if (grdAllRecords.RecordCount == 0)
			{
				SetPosInfo();
				IsPOSOpened();
			}
			else if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Table.Key, grdAllRecords.RootTable.Key, TextCompare: false) != 0) | (grdAllRecords.GetRow().RowType == RowType.TotalRow)))
			{
				if (!grdAllRecords.GetRow().Cells[3].Text.Trim().Equals(ModUtlVariables.gObjUserInfo.POSCode.Trim().ToString()))
				{
					isActualPOS = false;
				}
				else
				{
					isActualPOS = true;
				}
				lblPosNo.Text = grdAllRecords.GetRow().Cells[3].Text;
				DateTime.TryParse(grdAllRecords.GetRow().Cells[4].Text, out var result);
				Label label = lblCurrentDate;
				object instance = result;
				object[] array = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
				bool[] array2 = new bool[1] { true };
				object obj = NewLateBinding.LateGet(instance, null, "ToString", array, null, null, array2);
				if (array2[0])
				{
					global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array[0]);
				}
				label.Text = Conversions.ToString(obj);
				lblTime.Text = result.ToString("hh:mm:ss tt");
				lblOpeningCashValue.Text = grdAllRecords.GetRow().Cells[11].Text;
				lblReceivedCashValue.Text = grdAllRecords.GetRow().Cells[14].Text;
				lblSkimmedCashVAlue.Text = grdAllRecords.GetRow().Cells[13].Text;
				intPKID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Text);
				intShopClosingID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[2].Text);
				DateTime.TryParse(Conversions.ToString(grdAllRecords.GetRow().Cells[12].Value), out OpeningDate);
				DateTime.TryParse(Conversions.ToString(grdAllRecords.GetRow().Cells[4].Value), out ClosingDate);
				bool.TryParse(grdAllRecords.GetRow().Cells[9].Text, out IsClosed);
				lblUserID.Text = grdAllRecords.GetRow().Cells[17].Text;
				if (Convert.ToBoolean(grdAllRecords.GetRow().Cells[9].Text))
				{
					lblShiftStatusValue.Text = "Close";
				}
				else
				{
					lblShiftStatusValue.Text = "Open";
				}
				if (!isActualPOS)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
				if (Convert.ToBoolean(grdAllRecords.GetRow().Cells[9].Text))
				{
					btnNew.Enabled = true;
				}
				else
				{
					btnNew.Enabled = false;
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

	private void btnShowDetail_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(btnShowDetail.Tag, "Show", TextCompare: false))
			{
				grdDetail.Visible = false;
				grbReceivedOrSkimmedAmount.Size = grbReceivedOrSkimmedAmount.GetPreferredSize(grbReceivedOrSkimmedAmount.Size);
				btnShowDetail.Tag = "Hide";
				btnShowDetail.Text = ">>";
				return;
			}
			grdDetail.DataSource = new POSCashManagmentDAL().GetCashReceivedSkimmedDetail(intPKID, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, CashMode.ToString());
			grdDetail.RetrieveStructure();
			ApplyGridSettings(grdDetail.Name);
			btnShowDetail.Tag = "Show";
			btnShowDetail.Text = "<<";
			grdDetail.Visible = true;
			if (isPOSEnabled())
			{
				grdDetail.Font = new Font(grdDetail.Font.FontFamily, 12f);
				GridEX gridEX = grdDetail;
				Point location = new Point(220, grdDetail.Location.Y);
				gridEX.Location = location;
			}
			grbReceivedOrSkimmedAmount.Size = grbReceivedOrSkimmedAmount.GetPreferredSize(grbReceivedOrSkimmedAmount.Size);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDetail_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			new POSCashManagmentDAL().CanDeleteDetail(Conversions.ToInteger(grdDetail.GetRow().Cells[0].Value), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
			if (dialogResult == DialogResult.Yes)
			{
				new POSCashManagmentDAL().DeleteDetailByIDs(Conversions.ToInteger(grdDetail.GetRow().Cells[0].Value), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				grdDetail.AllowDelete = InheritableBoolean.True;
				grdDetail.Delete();
				grdDetail.Refetch();
				grdDetail.AllowDelete = InheritableBoolean.False;
				grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
				GetAllRecords();
				grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
				grdAllRecords.MoveFirst();
				grdAllRecords_SelectionChanged(null, null);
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

	public void ApplyFontSize()
	{
		lblShiftStatus.Font = new Font("Microsoft Sans Serif", 14f);
		lblShiftStatusValue.Font = new Font("Microsoft Sans Serif", 14f);
		lblShopServerStatus.Font = new Font("Microsoft Sans Serif", 14f);
		lblShopServerLable.Font = new Font("Microsoft Sans Serif", 14f);
	}

	private void lblShiftStatusValue_TextChanged(object sender, EventArgs e)
	{
		if (IsClosed)
		{
			lblShiftStatusValue.ForeColor = Color.Red;
		}
		else
		{
			lblShiftStatusValue.ForeColor = Color.Green;
		}
	}

	public void FunAddReport3inchPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("PrintShopNameonReports").ToString()))
			{
				hashtable.Add("ShowHeader", true);
			}
			else
			{
				hashtable.Add("ShowHeader", false);
			}
			hashtable.Add("ReportPath", "\\Shop Activiites\\POSCashManagement.rdlc");
			hashtable.Add("CompanyNamePOS", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(hashtable["CompanyNamePOS"], "", TextCompare: false))
			{
				hashtable["CompanyNamePOS"] = " ";
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()];
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Shop ID] =", ddlShop.SelectedValue)));
				DataTable dataTable = filterDataFromDataTable.ToTable();
				hashtable.Add("AddressPOS", dataTable.Rows[0]["Address"].ToString());
			}
			else
			{
				hashtable.Add("AddressPOS", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress.ToString());
			}
			hashtable.Add("POSCashID", intPKID);
			hashtable.Add("ShopIDPOS", RuntimeHelpers.GetObjectValue(ddlShop.SelectedValue));
			hashtable.Add("POSCode", ModUtlVariables.gObjUserInfo.POSCode);
			hashtable.Add("SubreportShowPOS", chkDetailReport.Checked);
			hashtable.Add("ShowSaleDetailPOS", chkDetailReport.Checked);
			hashtable.Add("UserPOS", lblUserID.Text);
			hashtable.Add("ShopName", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName);
			hashtable.Add("ShowMultiplePaymentsPOS", Conversions.ToBoolean("True"));
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
			reportViewerFor.Print = false;
			reportViewerFor.paramlist = hashtable;
			reportViewerFor.InvoiceType = "POSCashManagement";
			reportViewerFor.ShowDialog();
			reportViewerFor.HideDetail = false;
			reportViewerFor.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnReports_ButtonClick(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), rptlandscapeReport.Name, TextCompare: false) == 0)
			{
				FunAddReportPramaters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), rpt3inchReport.Name, TextCompare: false) == 0)
			{
				FunAddReport3inchPramaters();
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

	private void rptprint_ButtonClick(object sender, EventArgs e)
	{
		try
		{
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, rptlandscapeReport.Name, TextCompare: false) == 0)
			{
				FunAddReportPramaters();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, rpt3inchReport.Name, TextCompare: false) == 0)
			{
				FunAddReport3inchPramaters();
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

	private void chkDetailReport_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDetailReport.Checked)
			{
				chkDetailReport.Image = Image.FromFile(Application.StartupPath + "\\Images\\checked.jpg");
			}
			else
			{
				chkDetailReport.Image = Image.FromFile(Application.StartupPath + "\\Images\\unchecked.jpg");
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

	private void frmPOSCashManagement_Shown(object sender, EventArgs e)
	{
		try
		{
			if (global::Utility.Utility.gblnIsOfflineTill)
			{
				lblShopServerLable.Visible = true;
				lblShopServerStatus.Visible = true;
				lblShopServerStatus.Text = ShopServerStatus;
				bgwConnectShopServer.RunWorkerAsync();
				while (bgwConnectShopServer.IsBusy)
				{
					Application.DoEvents();
				}
				lblShopServerStatus.Text = ShopServerStatus;
				TimerCheckConnection.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void bgwConnectShopServer_DoWork(object sender, DoWorkEventArgs e)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
		string empty = string.Empty;
		SqlConnection sqlConnection = default(SqlConnection);
		try
		{
			if (ConfigurationManager.AppSettings["ShopServerInfo"] == null)
			{
				empty = new OfflinePOSConfigDAL().GetShopServerInfo();
				string[] array = empty.Split(';');
				sqlConnectionStringBuilder.DataSource = array[0];
				sqlConnectionStringBuilder.InitialCatalog = array[1];
				sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
				sqlConnection.Open();
				sqlConnection.Close();
				ShopServerStatus = EnumShopServerStatus.Connected.ToString();
				return;
			}
			string[] array2 = ConfigurationManager.AppSettings["ShopServerInfo"].Split(',');
			if (array2.Length == 2)
			{
				sqlConnectionStringBuilder.DataSource = array2[0];
				sqlConnectionStringBuilder.InitialCatalog = array2[1];
			}
			else
			{
				empty = new OfflinePOSConfigDAL().GetShopServerInfo();
				string[] array = empty.Split(';');
				sqlConnectionStringBuilder.DataSource = array[0];
				sqlConnectionStringBuilder.InitialCatalog = array[1];
			}
			sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
			sqlConnection.Open();
			sqlConnection.Close();
			ShopServerStatus = EnumShopServerStatus.Connected.ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ShopServerStatus = EnumShopServerStatus.Offline.ToString();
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

	private void lblShopServerStatus_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblShopServerStatus.Text, EnumShopServerStatus.Connected.ToString(), TextCompare: false) == 0)
			{
				lblShopServerStatus.ForeColor = Color.Green;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblShopServerStatus.Text, EnumShopServerStatus.Offline.ToString(), TextCompare: false) == 0)
			{
				lblShopServerStatus.ForeColor = Color.Red;
			}
			else
			{
				lblShopServerStatus.ForeColor = Color.Blue;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void lblClosingCashInTill_Click(object sender, EventArgs e)
	{
	}

	private void txtCashSubmitted_TextChanged(object sender, EventArgs e)
	{
	}

	private void lblCashSubmitted_Click(object sender, EventArgs e)
	{
	}

	private void txtCashCounted_TextChanged(object sender, EventArgs e)
	{
	}

	private void lblCashCounted_Click(object sender, EventArgs e)
	{
	}

	private void pnlCash_Paint(object sender, PaintEventArgs e)
	{
	}

	private void tabPgNewPOSCash_Click(object sender, EventArgs e)
	{
	}

	private void TimerCheckConnection_Tick(object sender, EventArgs e)
	{
		try
		{
			TimerCheckConnection.Enabled = false;
			if (global::Utility.Utility.gblnIsOfflineTill)
			{
				lblShopServerLable.Visible = true;
				lblShopServerStatus.Visible = true;
				lblShopServerStatus.Text = ShopServerStatus;
				bgwConnectShopServer.RunWorkerAsync();
				while (bgwConnectShopServer.IsBusy)
				{
					Application.DoEvents();
				}
				lblShopServerStatus.Text = ShopServerStatus;
				TimerCheckConnection.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void tabPOSCashManagement_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void dtClosingDate_ValueChanged(object sender, EventArgs e)
	{
	}

	private void btnOSK_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = "C:\\Windows\\WinSxS\\amd64_microsoft-windows-osk_31bf3856ad364e35_10.0.15063.0_none_bbd0aca592bd6ae9\\osk.exe";
			object obj2 = "C:\\windows\\system32\\osk.exe";
			if (!File.Exists(Conversions.ToString(obj)))
			{
				obj = "C:\\Windows\\winsxs\\amd64_microsoft-windows-osk_31bf3856ad364e35_6.1.7600.16385_none_06b1c513739fb828\\osk.exe";
				if (!File.Exists(Conversions.ToString(obj)))
				{
					obj = "C:\\windows\\system32\\osk.exe";
				}
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Environment.Is64BitOperatingSystem ? obj : obj2);
			Type typeFromHandle = typeof(Process);
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(objectValue) };
			bool[] array2 = new bool[1] { true };
			object obj3 = NewLateBinding.LateGet(null, typeFromHandle, "Start", array, null, null, array2);
			if (array2[0])
			{
				objectValue = RuntimeHelpers.GetObjectValue(array[0]);
			}
			OSK = (Process)obj3;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FocusedControl, "ReceiveCash", TextCompare: false) == 0)
			{
				txtAmount.Focus();
				FocusedControl = string.Empty;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FocusedControl, "CashCounted", TextCompare: false) == 0)
			{
				txtCashCounted.Focus();
				FocusedControl = string.Empty;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FocusedControl, "CashSubmitted", TextCompare: false) == 0)
			{
				txtCashSubmitted.Focus();
				FocusedControl = string.Empty;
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

	private void txtAmount_GotFocus(object sender, EventArgs e)
	{
		try
		{
			FocusedControl = "ReceiveCash";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool isPOSEnabled()
	{
		bool flag = false;
		bool result = default(bool);
		try
		{
			object machineName = Environment.MachineName;
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select IsTouchPOSEnabled from tblComputerList where computer_name = '", machineName), "' "));
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			flag = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])));
			result = flag;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			flag = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public void SetControlsForPOS()
	{
		checked
		{
			try
			{
				ddlShop.Font = new Font(ddlShop.Font.FontFamily, 12f);
				cmbPOS.Font = new Font(cmbPOS.Font.FontFamily, 12f);
				System.Drawing.Size size = new System.Drawing.Size(450, 60);
				grpDate.Size = size;
				grpDate.Font = new Font(grpDate.Font.FontFamily, 10f);
				grpSearch.Font = new Font(grpSearch.Font.FontFamily, 12f);
				Button button = btnSearch;
				Point location = new Point(470, 80);
				button.Location = location;
				lblFromDate.Font = new Font(lblFromDate.Font.FontFamily, 10f);
				size = new System.Drawing.Size(170, 20);
				dtpFrom.Size = size;
				dtpFrom.Font = new Font(dtpFrom.Font.FontFamily, 12f);
				Label label = lblToDate;
				Point location2 = new Point(230, lblToDate.Location.Y);
				label.Location = location2;
				lblToDate.Font = new Font(lblToDate.Font.FontFamily, 10f);
				size = new System.Drawing.Size(170, 20);
				dtpTo.Size = size;
				DateTimePicker dateTimePicker = dtpTo;
				int num = dtpTo.Location.X + 15;
				location = dtpTo.Location;
				Point location3 = new Point(num, location.Y);
				dateTimePicker.Location = location3;
				Label label2 = lblToDate;
				int num2 = lblToDate.Location.X + 15;
				location2 = lblToDate.Location;
				location = new Point(num2, location2.Y);
				label2.Location = location;
				dtpTo.Font = new Font(dtpTo.Font.FontFamily, 12f);
				size = new System.Drawing.Size(40, 13);
				Label1.Size = size;
				Label1.Font = new Font(lblFromDate.Font.FontFamily, 10f);
				size = new System.Drawing.Size(170, 21);
				ddlShop.Size = size;
				location2 = (lblPOSSearch.Location = new Point(230, lblPOSSearch.Location.Y));
				lblPOSSearch.Font = new Font(lblFromDate.Font.FontFamily, 10f);
				size = new System.Drawing.Size(170, 21);
				cmbPOS.Size = size;
				location = (cmbPOS.Location = new Point(cmbPOS.Location.X + 15, cmbPOS.Location.Y));
				location = (lblPOSSearch.Location = new Point(lblPOSSearch.Location.X + 15, lblPOSSearch.Location.Y));
				btnSearch.Font = new Font(btnSearch.Font.FontFamily, 12f);
				lblPOS.Font = new Font(lblPOS.Font.FontFamily, 10f);
				lblPosNo.Font = new Font(lblPosNo.Font.FontFamily, 10f);
				location = (lblPosNo.Location = new Point(lblPosNo.Location.X + 10, lblPOS.Location.Y));
				lblOpenCash.Font = new Font(lblOpenCash.Font.FontFamily, 10f);
				lblOpeningCashValue.Font = new Font(lblOpeningCashValue.Font.FontFamily, 10f);
				location = (lblOpeningCashValue.Location = new Point(lblOpeningCashValue.Location.X + 10, lblOpeningCashValue.Location.Y));
				lblDateLabel.Font = new Font(lblDateLabel.Font.FontFamily, 10f);
				lblCurrentDate.Font = new Font(lblCurrentDate.Font.FontFamily, 10f);
				lblReceivedCash.Font = new Font(lblReceivedCash.Font.FontFamily, 10f);
				lblReceivedCashValue.Font = new Font(lblReceivedCashValue.Font.FontFamily, 10f);
				lblTimeLabel.Font = new Font(lblTimeLabel.Font.FontFamily, 10f);
				lblTimeLabel.Font = new Font(lblTimeLabel.Font.FontFamily, 10f);
				lblTime.Font = new Font(lblTimeLabel.Font.FontFamily, 10f);
				lblSkimmedCash.Font = new Font(lblSkimmedCash.Font.FontFamily, 10f);
				lblSkimmedCashVAlue.Font = new Font(lblSkimmedCashVAlue.Font.FontFamily, 10f);
				lblUser.Font = new Font(lblUser.Font.FontFamily, 10f);
				lblUserID.Font = new Font(lblUserID.Font.FontFamily, 10f);
				location = (lblShiftStatus.Location = new Point(lblShiftStatus.Location.X + 30, lblShiftStatus.Location.Y));
				location = (lblShiftStatusValue.Location = new Point(lblShiftStatusValue.Location.X + 10, lblShiftStatusValue.Location.Y));
				location = (lblShopServerStatus.Location = new Point(lblShopServerStatus.Location.X + 10, lblShopServerStatus.Location.Y));
				location = (lblShiftStatusValue.Location = new Point(lblShiftStatusValue.Location.X + 10, lblShiftStatusValue.Location.Y));
				btnReceivedCash.Font = new Font(btnReceivedCash.Font.FontFamily, 11f);
				btnCashSkimming.Font = new Font(btnCashSkimming.Font.FontFamily, 11f);
				btnGemerateXReport.Font = new Font(btnGemerateXReport.Font.FontFamily, 11f);
				btnCashShiftClosing.Font = new Font(btnCashShiftClosing.Font.FontFamily, 11f);
				btnCashShiftClosing.Font = new Font(btnCashShiftClosing.Font.FontFamily, 11f);
				btnShowDetail.Font = new Font(btnCashShiftClosing.Font.FontFamily, 10f);
				btnClose.Font = new Font(btnCashShiftClosing.Font.FontFamily, 10f);
				btnOK.Font = new Font(btnCashShiftClosing.Font.FontFamily, 10f);
				grbReceivedOrSkimmedAmount.Font = new Font(btnCashShiftClosing.Font.FontFamily, 10f);
				GroupBox groupBox = grbReceivedOrSkimmedAmount;
				System.Drawing.Size size2 = grbReceivedOrSkimmedAmount.Size;
				System.Drawing.Size size3 = new System.Drawing.Size(size2.Width + 50, grbReceivedOrSkimmedAmount.Size.Height);
				groupBox.Size = size3;
				txtAmount.Font = new Font(txtAmount.Font.FontFamily, 18f);
				Button button2 = btnShowDetail;
				size3 = new System.Drawing.Size(btnShowDetail.Width + 25, btnShowDetail.Height);
				button2.Size = size3;
				TextBox textBox = txtAmount;
				size3 = new System.Drawing.Size(txtAmount.Width + 25, txtAmount.Height);
				textBox.Size = size3;
				Button button3 = btnClose;
				size3 = new System.Drawing.Size(btnClose.Width + 25, btnClose.Height);
				button3.Size = size3;
				location = (btnShowDetail.Location = new Point(btnShowDetail.Location.X + 25, btnShowDetail.Location.Y));
				location = (chkprintskimrpt.Location = new Point(chkprintskimrpt.Location.X + 25, chkprintskimrpt.Location.Y));
				size2 = (pnlCash.Size = new System.Drawing.Size(pnlCash.Size.Width + 50, pnlCash.Size.Height));
				lblClosingDate.Font = new Font(lblClosingDate.Font.FontFamily, 10f);
				lblCashCounted.Font = new Font(lblCashCounted.Font.FontFamily, 10f);
				lblCashSubmitted.Font = new Font(lblCashSubmitted.Font.FontFamily, 10f);
				lblClosingCashInTill.Font = new Font(lblClosingCashInTill.Font.FontFamily, 10f);
				txtCashCounted.Font = new Font(txtCashCounted.Font.FontFamily, 14f);
				txtCashSubmitted.Font = new Font(txtCashSubmitted.Font.FontFamily, 14f);
				txtClosingCashInTill.Font = new Font(txtClosingCashInTill.Font.FontFamily, 14f);
				dtClosingDate.Font = new Font(dtClosingDate.Font.FontFamily, 14f);
				DateTimePicker dateTimePicker2 = dtClosingDate;
				size3 = new System.Drawing.Size(dtClosingDate.Width + 50, dtClosingDate.Height);
				dateTimePicker2.Size = size3;
				location = (dtClosingDate.Location = new Point(dtClosingDate.Location.X + 15, dtClosingDate.Location.Y));
				TextBox textBox2 = txtCashCounted;
				size3 = new System.Drawing.Size(txtCashCounted.Width + 30, txtCashCounted.Height);
				textBox2.Size = size3;
				location = (txtCashCounted.Location = new Point(txtCashCounted.Location.X + 15, txtCashCounted.Location.Y));
				location = (btnNotes.Location = new Point(btnNotes.Location.X + 48, btnNotes.Location.Y));
				Button button4 = btnNotes;
				size3 = new System.Drawing.Size(btnNotes.Width + 20, btnNotes.Height);
				button4.Size = size3;
				btnNotes.Font = new Font(btnNotes.Font.FontFamily, 10f);
				TextBox textBox3 = txtCashSubmitted;
				size3 = new System.Drawing.Size(txtCashSubmitted.Width + 30, txtCashSubmitted.Height);
				textBox3.Size = size3;
				location = (txtCashSubmitted.Location = new Point(txtCashSubmitted.Location.X + 15, txtCashSubmitted.Location.Y));
				TextBox textBox4 = txtClosingCashInTill;
				size3 = new System.Drawing.Size(txtClosingCashInTill.Width + 30, txtCashSubmitted.Height);
				textBox4.Size = size3;
				location = (txtClosingCashInTill.Location = new Point(txtClosingCashInTill.Location.X + 15, txtClosingCashInTill.Location.Y));
				btnOK1.Font = new Font(btnOK1.Font.FontFamily, 10f);
				btncancel1.Font = new Font(btncancel1.Font.FontFamily, 10f);
				location = (btnOK1.Location = new Point(btnOK1.Location.X + 15, btnOK1.Location.Y));
				location = (btncancel1.Location = new Point(btncancel1.Location.X + 15, btncancel1.Location.Y));
				size2 = (btncancel1.Size = new System.Drawing.Size(btncancel1.Size.Width + 15, btncancel1.Size.Height));
				btnTouchPOS.Font = new Font(btnTouchPOS.Font.FontFamily, 11f);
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

	private void btnTouchPOS_Click(object sender, EventArgs e)
	{
		try
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmPOS");
			if (formSecurityControls["View"] != null)
			{
				Close();
				MyProject.Forms.frmPOS.ShowDialog();
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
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

	private void dtClosingDate_DropDown(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = 0;
				num = SendMessage(dtClosingDate.Handle, 4104, 0, (IntPtr)0);
				IntPtr intPtr = new IntPtr(num);
				SetWindowTheme(intPtr, "", "");
				int windowLong = GetWindowLong(intPtr, -16);
				SetWindowTheme(intPtr, "", "");
				Rectangle data = default(Rectangle);
				SendMessage(intPtr, 4105, 0, ref data);
				data.Width += 28;
				data.Height += 6;
				SetWindowLong(intPtr, -16, windowLong);
				MoveWindow(intPtr, 0, 0, data.Right, data.Bottom, repaint: true);
				object obj = GetParent(intPtr);
				IntPtr intPtr2 = default(IntPtr);
				MoveWindow((obj != null) ? ((IntPtr)obj) : intPtr2, 0, 0, data.Right, data.Bottom, repaint: true);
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

	private void chkprintskimrpt_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkprintskimrpt.Checked)
			{
				chkprintskimrpt.Image = Image.FromFile(Application.StartupPath + "\\Images\\checked.jpg");
			}
			else
			{
				chkprintskimrpt.Image = Image.FromFile(Application.StartupPath + "\\Images\\unchecked.jpg");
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

	private void dtpFrom_DropDown(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = 0;
				num = SendMessage(dtpFrom.Handle, 4104, 0, (IntPtr)0);
				IntPtr intPtr = new IntPtr(num);
				SetWindowTheme(intPtr, "", "");
				int windowLong = GetWindowLong(intPtr, -16);
				SetWindowTheme(intPtr, "", "");
				Rectangle data = default(Rectangle);
				SendMessage(intPtr, 4105, 0, ref data);
				data.Width += 28;
				data.Height += 6;
				SetWindowLong(intPtr, -16, windowLong);
				MoveWindow(intPtr, 0, 0, data.Right, data.Bottom, repaint: true);
				object obj = GetParent(intPtr);
				IntPtr intPtr2 = default(IntPtr);
				MoveWindow((obj != null) ? ((IntPtr)obj) : intPtr2, 0, 0, data.Right, data.Bottom, repaint: true);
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

	private void dtpTo_DropDown(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = 0;
				num = SendMessage(dtpTo.Handle, 4104, 0, (IntPtr)0);
				IntPtr intPtr = new IntPtr(num);
				SetWindowTheme(intPtr, "", "");
				int windowLong = GetWindowLong(intPtr, -16);
				SetWindowTheme(intPtr, "", "");
				Rectangle data = default(Rectangle);
				SendMessage(intPtr, 4105, 0, ref data);
				data.Width += 28;
				data.Height += 6;
				SetWindowLong(intPtr, -16, windowLong);
				MoveWindow(intPtr, 0, 0, data.Right, data.Bottom, repaint: true);
				object obj = GetParent(intPtr);
				IntPtr intPtr2 = default(IntPtr);
				MoveWindow((obj != null) ? ((IntPtr)obj) : intPtr2, 0, 0, data.Right, data.Bottom, repaint: true);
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
}
