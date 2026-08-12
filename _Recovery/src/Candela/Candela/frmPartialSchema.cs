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
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPartialSchema : Form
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

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("ChkDataLog")]
	private CheckBox _ChkDataLog;

	[AccessedThroughProperty("GrpDataLog")]
	private GroupBox _GrpDataLog;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("lblDataLog")]
	private Label _lblDataLog;

	[AccessedThroughProperty("DtpDataLogTo")]
	private DateTimePicker _DtpDataLogTo;

	[AccessedThroughProperty("DtpDataLogeFrom")]
	private DateTimePicker _DtpDataLogeFrom;

	[AccessedThroughProperty("chkShopStockAudit")]
	private CheckBox _chkShopStockAudit;

	[AccessedThroughProperty("chkDispatchOrder")]
	private CheckBox _chkDispatchOrder;

	[AccessedThroughProperty("grpShopStockAudit")]
	private GroupBox _grpShopStockAudit;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("dtpShopAuditTo")]
	private DateTimePicker _dtpShopAuditTo;

	[AccessedThroughProperty("dtpShopAuditFrom")]
	private DateTimePicker _dtpShopAuditFrom;

	[AccessedThroughProperty("grpDispatchOrder")]
	private GroupBox _grpDispatchOrder;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("dtpDispatchTo")]
	private DateTimePicker _dtpDispatchTo;

	[AccessedThroughProperty("dtpDispatchFrom")]
	private DateTimePicker _dtpDispatchFrom;

	[AccessedThroughProperty("chkWarehouseTransfer")]
	private CheckBox _chkWarehouseTransfer;

	[AccessedThroughProperty("chkAdvanceOrder")]
	private CheckBox _chkAdvanceOrder;

	[AccessedThroughProperty("grpWarehouseTransfer")]
	private GroupBox _grpWarehouseTransfer;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("dtpWarehouseTo")]
	private DateTimePicker _dtpWarehouseTo;

	[AccessedThroughProperty("dtpWarehouseFrom")]
	private DateTimePicker _dtpWarehouseFrom;

	[AccessedThroughProperty("grpAdvanceOrder")]
	private GroupBox _grpAdvanceOrder;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("dtpAdvanceOrderTo")]
	private DateTimePicker _dtpAdvanceOrderTo;

	[AccessedThroughProperty("dtpAdvanceOrderFrom")]
	private DateTimePicker _dtpAdvanceOrderFrom;

	[AccessedThroughProperty("chkAccountingTransaction")]
	private CheckBox _chkAccountingTransaction;

	[AccessedThroughProperty("grpAccountingTransaction")]
	private GroupBox _grpAccountingTransaction;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("dtpAccountingTo")]
	private DateTimePicker _dtpAccountingTo;

	[AccessedThroughProperty("dtpAccountingFrom")]
	private DateTimePicker _dtpAccountingFrom;

	[AccessedThroughProperty("chkGL")]
	private CheckBox _chkGL;

	[AccessedThroughProperty("grpGL")]
	private GroupBox _grpGL;

	[AccessedThroughProperty("chkGLSQLLog")]
	private CheckBox _chkGLSQLLog;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("dtpGLLogDateTo")]
	private DateTimePicker _dtpGLLogDateTo;

	[AccessedThroughProperty("dtpGLLogFrom")]
	private DateTimePicker _dtpGLLogFrom;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("dtpVoucherDateTo")]
	private DateTimePicker _dtpVoucherDateTo;

	[AccessedThroughProperty("dtpVoucherDateFrom")]
	private DateTimePicker _dtpVoucherDateFrom;

	[AccessedThroughProperty("chkShopClosing")]
	private CheckBox _chkShopClosing;

	[AccessedThroughProperty("grpShopClosing")]
	private GroupBox _grpShopClosing;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("dtpShopClosingTo")]
	private DateTimePicker _dtpShopClosingTo;

	[AccessedThroughProperty("dtpShopClosingFrom")]
	private DateTimePicker _dtpShopClosingFrom;

	[AccessedThroughProperty("chkSQLLog")]
	private CheckBox _chkSQLLog;

	[AccessedThroughProperty("grpSQLLog")]
	private GroupBox _grpSQLLog;

	[AccessedThroughProperty("txtSQLLog")]
	private TextBox _txtSQLLog;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("chkStr")]
	private CheckBox _chkStr;

	[AccessedThroughProperty("grpStr")]
	private GroupBox _grpStr;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("dtpStrTo")]
	private DateTimePicker _dtpStrTo;

	[AccessedThroughProperty("dtpStrFrom")]
	private DateTimePicker _dtpStrFrom;

	[AccessedThroughProperty("chkDiscount")]
	private CheckBox _chkDiscount;

	[AccessedThroughProperty("grpDiscount")]
	private GroupBox _grpDiscount;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("dtpDiscountTo")]
	private DateTimePicker _dtpDiscountTo;

	[AccessedThroughProperty("dtpDiscountFrom")]
	private DateTimePicker _dtpDiscountFrom;

	[AccessedThroughProperty("chkCustomerOrder")]
	private CheckBox _chkCustomerOrder;

	[AccessedThroughProperty("grpCustomerOrder")]
	private GroupBox _grpCustomerOrder;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("dtpCustomerOrderTo")]
	private DateTimePicker _dtpCustomerOrderTo;

	[AccessedThroughProperty("dtpCustomerOrderFrom")]
	private DateTimePicker _dtpCustomerOrderFrom;

	[AccessedThroughProperty("chkCustomerClaims")]
	private CheckBox _chkCustomerClaims;

	[AccessedThroughProperty("grpCustomerClaims")]
	private GroupBox _grpCustomerClaims;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("dtpClaimTo")]
	private DateTimePicker _dtpClaimTo;

	[AccessedThroughProperty("dtpClaimFrom")]
	private DateTimePicker _dtpClaimFrom;

	[AccessedThroughProperty("chkPhysicalAudit")]
	private CheckBox _chkPhysicalAudit;

	[AccessedThroughProperty("grpAudit")]
	private GroupBox _grpAudit;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("dtpAuditTo")]
	private DateTimePicker _dtpAuditTo;

	[AccessedThroughProperty("dtpAuditFrom")]
	private DateTimePicker _dtpAuditFrom;

	[AccessedThroughProperty("chkPurchaseOrders")]
	private CheckBox _chkPurchaseOrders;

	[AccessedThroughProperty("grpPurchaseOrder")]
	private GroupBox _grpPurchaseOrder;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("dtpPurchaseOrderTo")]
	private DateTimePicker _dtpPurchaseOrderTo;

	[AccessedThroughProperty("dtpPurchaseOrderFrom")]
	private DateTimePicker _dtpPurchaseOrderFrom;

	[AccessedThroughProperty("chkPurchaseReturn")]
	private CheckBox _chkPurchaseReturn;

	[AccessedThroughProperty("grpPurchaseReturn")]
	private GroupBox _grpPurchaseReturn;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("dtpPurchaseReturnTo")]
	private DateTimePicker _dtpPurchaseReturnTo;

	[AccessedThroughProperty("dtpPurchaseReturnFrom")]
	private DateTimePicker _dtpPurchaseReturnFrom;

	[AccessedThroughProperty("chkPurchase")]
	private CheckBox _chkPurchase;

	[AccessedThroughProperty("grpPurchase")]
	private GroupBox _grpPurchase;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("dtpPurchaseTo")]
	private DateTimePicker _dtpPurchaseTo;

	[AccessedThroughProperty("dtpPurchaseFrom")]
	private DateTimePicker _dtpPurchaseFrom;

	[AccessedThroughProperty("chkSales")]
	private CheckBox _chkSales;

	[AccessedThroughProperty("grpSales")]
	private GroupBox _grpSales;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpSalesTo")]
	private DateTimePicker _dtpSalesTo;

	[AccessedThroughProperty("dtpSalesFrom")]
	private DateTimePicker _dtpSalesFrom;

	[AccessedThroughProperty("grpProducts")]
	private GroupBox _grpProducts;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpProductTo")]
	private DateTimePicker _dtpProductTo;

	[AccessedThroughProperty("dtpProductFrom")]
	private DateTimePicker _dtpProductFrom;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("lstShops")]
	private uiListControl _lstShops;

	[AccessedThroughProperty("btnCreate")]
	private Button _btnCreate;

	[AccessedThroughProperty("btnCreateFile")]
	private Button _btnCreateFile;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("dtpPrdcsnEnd")]
	private DateTimePicker _dtpPrdcsnEnd;

	[AccessedThroughProperty("dtpPrdctnStart")]
	private DateTimePicker _dtpPrdctnStart;

	[AccessedThroughProperty("chkProduction")]
	private CheckBox _chkProduction;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label40")]
	private Label _Label40;

	[AccessedThroughProperty("Label41")]
	private Label _Label41;

	[AccessedThroughProperty("dtpReqTo")]
	private DateTimePicker _dtpReqTo;

	[AccessedThroughProperty("dtpReqFrom")]
	private DateTimePicker _dtpReqFrom;

	[AccessedThroughProperty("chkReq")]
	private CheckBox _chkReq;

	private StringBuilder strfiledata;

	private frmDualProgressBar frmPrgBar;

	private StringBuilder strSQL;

	private SqlConnection con;

	private SqlConnection DestinationConnection;

	private SqlBulkCopy bulkcopier;

	private bool IsReplicationDone;

	private SqlConnectionStringBuilder bilder;

	private bool IsLoyaltyClubON;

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
			EventHandler value2 = TabControl1_SelectedIndexChanged;
			if (_TabControl1 != null)
			{
				_TabControl1.SelectedIndexChanged -= value2;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.SelectedIndexChanged += value2;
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
			_TabPage1 = value;
		}
	}

	internal virtual CheckBox ChkDataLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkDataLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_ChkDataLog != null)
			{
				_ChkDataLog.CheckedChanged -= value2;
			}
			_ChkDataLog = value;
			if (_ChkDataLog != null)
			{
				_ChkDataLog.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox GrpDataLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpDataLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpDataLog = value;
		}
	}

	internal virtual Label Label37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label37 = value;
		}
	}

	internal virtual Label lblDataLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDataLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDataLog = value;
		}
	}

	internal virtual DateTimePicker DtpDataLogTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _DtpDataLogTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DtpDataLogTo = value;
		}
	}

	internal virtual DateTimePicker DtpDataLogeFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _DtpDataLogeFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DtpDataLogeFrom = value;
		}
	}

	internal virtual CheckBox chkShopStockAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShopStockAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			EventHandler value3 = chkSales_CheckedChanged;
			if (_chkShopStockAudit != null)
			{
				_chkShopStockAudit.CheckedChanged -= value2;
				_chkShopStockAudit.CheckedChanged -= value3;
			}
			_chkShopStockAudit = value;
			if (_chkShopStockAudit != null)
			{
				_chkShopStockAudit.CheckedChanged += value2;
				_chkShopStockAudit.CheckedChanged += value3;
			}
		}
	}

	internal virtual CheckBox chkDispatchOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDispatchOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			EventHandler value3 = chkSales_CheckedChanged;
			if (_chkDispatchOrder != null)
			{
				_chkDispatchOrder.CheckedChanged -= value2;
				_chkDispatchOrder.CheckedChanged -= value3;
			}
			_chkDispatchOrder = value;
			if (_chkDispatchOrder != null)
			{
				_chkDispatchOrder.CheckedChanged += value2;
				_chkDispatchOrder.CheckedChanged += value3;
			}
		}
	}

	internal virtual GroupBox grpShopStockAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopStockAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopStockAudit = value;
		}
	}

	internal virtual Label Label35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label35 = value;
		}
	}

	internal virtual Label Label36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label36 = value;
		}
	}

	internal virtual DateTimePicker dtpShopAuditTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpShopAuditTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpShopAuditTo = value;
		}
	}

	internal virtual DateTimePicker dtpShopAuditFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpShopAuditFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpShopAuditFrom = value;
		}
	}

	internal virtual GroupBox grpDispatchOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDispatchOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDispatchOrder = value;
		}
	}

	internal virtual Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual DateTimePicker dtpDispatchTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDispatchTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDispatchTo = value;
		}
	}

	internal virtual DateTimePicker dtpDispatchFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDispatchFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDispatchFrom = value;
		}
	}

	internal virtual CheckBox chkWarehouseTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkWarehouseTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			EventHandler value3 = chkSales_CheckedChanged;
			if (_chkWarehouseTransfer != null)
			{
				_chkWarehouseTransfer.CheckedChanged -= value2;
				_chkWarehouseTransfer.CheckedChanged -= value3;
			}
			_chkWarehouseTransfer = value;
			if (_chkWarehouseTransfer != null)
			{
				_chkWarehouseTransfer.CheckedChanged += value2;
				_chkWarehouseTransfer.CheckedChanged += value3;
			}
		}
	}

	internal virtual CheckBox chkAdvanceOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAdvanceOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkAdvanceOrder != null)
			{
				_chkAdvanceOrder.CheckedChanged -= value2;
			}
			_chkAdvanceOrder = value;
			if (_chkAdvanceOrder != null)
			{
				_chkAdvanceOrder.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpWarehouseTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpWarehouseTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpWarehouseTransfer = value;
		}
	}

	internal virtual Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
		}
	}

	internal virtual Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
		}
	}

	internal virtual DateTimePicker dtpWarehouseTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpWarehouseTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpWarehouseTo = value;
		}
	}

	internal virtual DateTimePicker dtpWarehouseFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpWarehouseFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpWarehouseFrom = value;
		}
	}

	internal virtual GroupBox grpAdvanceOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAdvanceOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAdvanceOrder = value;
		}
	}

	internal virtual Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual DateTimePicker dtpAdvanceOrderTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAdvanceOrderTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAdvanceOrderTo = value;
		}
	}

	internal virtual DateTimePicker dtpAdvanceOrderFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAdvanceOrderFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAdvanceOrderFrom = value;
		}
	}

	internal virtual CheckBox chkAccountingTransaction
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAccountingTransaction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkAccountingTransaction != null)
			{
				_chkAccountingTransaction.CheckedChanged -= value2;
			}
			_chkAccountingTransaction = value;
			if (_chkAccountingTransaction != null)
			{
				_chkAccountingTransaction.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpAccountingTransaction
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAccountingTransaction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAccountingTransaction = value;
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual DateTimePicker dtpAccountingTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAccountingTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAccountingTo = value;
		}
	}

	internal virtual DateTimePicker dtpAccountingFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAccountingFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAccountingFrom = value;
		}
	}

	internal virtual CheckBox chkGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkGL != null)
			{
				_chkGL.CheckedChanged -= value2;
			}
			_chkGL = value;
			if (_chkGL != null)
			{
				_chkGL.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpGL = value;
		}
	}

	internal virtual CheckBox chkGLSQLLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGLSQLLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkGLSQLLog != null)
			{
				_chkGLSQLLog.CheckedChanged -= value2;
			}
			_chkGLSQLLog = value;
			if (_chkGLSQLLog != null)
			{
				_chkGLSQLLog.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
		}
	}

	internal virtual DateTimePicker dtpGLLogDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpGLLogDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpGLLogDateTo = value;
		}
	}

	internal virtual DateTimePicker dtpGLLogFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpGLLogFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpGLLogFrom = value;
		}
	}

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
		}
	}

	internal virtual DateTimePicker dtpVoucherDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpVoucherDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpVoucherDateTo = value;
		}
	}

	internal virtual DateTimePicker dtpVoucherDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpVoucherDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpVoucherDateFrom = value;
		}
	}

	internal virtual CheckBox chkShopClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShopClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkShopClosing != null)
			{
				_chkShopClosing.CheckedChanged -= value2;
			}
			_chkShopClosing = value;
			if (_chkShopClosing != null)
			{
				_chkShopClosing.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpShopClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopClosing = value;
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual DateTimePicker dtpShopClosingTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpShopClosingTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpShopClosingTo = value;
		}
	}

	internal virtual DateTimePicker dtpShopClosingFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpShopClosingFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpShopClosingFrom = value;
		}
	}

	internal virtual CheckBox chkSQLLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSQLLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkSQLLog != null)
			{
				_chkSQLLog.CheckedChanged -= value2;
			}
			_chkSQLLog = value;
			if (_chkSQLLog != null)
			{
				_chkSQLLog.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpSQLLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSQLLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSQLLog = value;
		}
	}

	internal virtual TextBox txtSQLLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSQLLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSQLLog = value;
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual CheckBox chkStr
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkStr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkStr != null)
			{
				_chkStr.CheckedChanged -= value2;
			}
			_chkStr = value;
			if (_chkStr != null)
			{
				_chkStr.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpStr
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpStr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpStr = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual DateTimePicker dtpStrTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStrTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStrTo = value;
		}
	}

	internal virtual DateTimePicker dtpStrFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStrFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStrFrom = value;
		}
	}

	internal virtual CheckBox chkDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkDiscount != null)
			{
				_chkDiscount.CheckedChanged -= value2;
			}
			_chkDiscount = value;
			if (_chkDiscount != null)
			{
				_chkDiscount.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDiscount = value;
		}
	}

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual DateTimePicker dtpDiscountTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDiscountTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDiscountTo = value;
		}
	}

	internal virtual DateTimePicker dtpDiscountFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDiscountFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDiscountFrom = value;
		}
	}

	internal virtual CheckBox chkCustomerOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCustomerOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkCustomerOrder != null)
			{
				_chkCustomerOrder.CheckedChanged -= value2;
			}
			_chkCustomerOrder = value;
			if (_chkCustomerOrder != null)
			{
				_chkCustomerOrder.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpCustomerOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerOrder = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual DateTimePicker dtpCustomerOrderTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpCustomerOrderTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpCustomerOrderTo = value;
		}
	}

	internal virtual DateTimePicker dtpCustomerOrderFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpCustomerOrderFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpCustomerOrderFrom = value;
		}
	}

	internal virtual CheckBox chkCustomerClaims
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCustomerClaims;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkCustomerClaims != null)
			{
				_chkCustomerClaims.CheckedChanged -= value2;
			}
			_chkCustomerClaims = value;
			if (_chkCustomerClaims != null)
			{
				_chkCustomerClaims.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpCustomerClaims
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerClaims;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerClaims = value;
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

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual DateTimePicker dtpClaimTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpClaimTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpClaimTo = value;
		}
	}

	internal virtual DateTimePicker dtpClaimFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpClaimFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpClaimFrom = value;
		}
	}

	internal virtual CheckBox chkPhysicalAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPhysicalAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkPhysicalAudit != null)
			{
				_chkPhysicalAudit.CheckedChanged -= value2;
			}
			_chkPhysicalAudit = value;
			if (_chkPhysicalAudit != null)
			{
				_chkPhysicalAudit.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAudit = value;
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

	internal virtual DateTimePicker dtpAuditTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAuditTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAuditTo = value;
		}
	}

	internal virtual DateTimePicker dtpAuditFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAuditFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAuditFrom = value;
		}
	}

	internal virtual CheckBox chkPurchaseOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchaseOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkPurchaseOrders != null)
			{
				_chkPurchaseOrders.CheckedChanged -= value2;
			}
			_chkPurchaseOrders = value;
			if (_chkPurchaseOrders != null)
			{
				_chkPurchaseOrders.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpPurchaseOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPurchaseOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPurchaseOrder = value;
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

	internal virtual DateTimePicker dtpPurchaseOrderTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPurchaseOrderTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPurchaseOrderTo = value;
		}
	}

	internal virtual DateTimePicker dtpPurchaseOrderFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPurchaseOrderFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPurchaseOrderFrom = value;
		}
	}

	internal virtual CheckBox chkPurchaseReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchaseReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkPurchaseReturn != null)
			{
				_chkPurchaseReturn.CheckedChanged -= value2;
			}
			_chkPurchaseReturn = value;
			if (_chkPurchaseReturn != null)
			{
				_chkPurchaseReturn.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpPurchaseReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPurchaseReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPurchaseReturn = value;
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

	internal virtual DateTimePicker dtpPurchaseReturnTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPurchaseReturnTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPurchaseReturnTo = value;
		}
	}

	internal virtual DateTimePicker dtpPurchaseReturnFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPurchaseReturnFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPurchaseReturnFrom = value;
		}
	}

	internal virtual CheckBox chkPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkPurchase != null)
			{
				_chkPurchase.CheckedChanged -= value2;
			}
			_chkPurchase = value;
			if (_chkPurchase != null)
			{
				_chkPurchase.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPurchase = value;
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

	internal virtual DateTimePicker dtpPurchaseTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPurchaseTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPurchaseTo = value;
		}
	}

	internal virtual DateTimePicker dtpPurchaseFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPurchaseFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPurchaseFrom = value;
		}
	}

	internal virtual CheckBox chkSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSales_CheckedChanged;
			if (_chkSales != null)
			{
				_chkSales.CheckedChanged -= value2;
			}
			_chkSales = value;
			if (_chkSales != null)
			{
				_chkSales.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSales = value;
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

	internal virtual DateTimePicker dtpSalesTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSalesTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSalesTo = value;
		}
	}

	internal virtual DateTimePicker dtpSalesFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSalesFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSalesFrom = value;
		}
	}

	internal virtual GroupBox grpProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProducts = value;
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

	internal virtual DateTimePicker dtpProductTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpProductTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpProductTo = value;
		}
	}

	internal virtual DateTimePicker dtpProductFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpProductFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpProductFrom = value;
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
			_TabPage2 = value;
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
			UpdatingCellEventHandler value2 = grdAllRecords_UpdatingCell;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell += value2;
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

	internal virtual uiListControl lstShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShops = value;
		}
	}

	internal virtual Button btnCreate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCreate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCreate_Click;
			if (_btnCreate != null)
			{
				_btnCreate.Click -= value2;
			}
			_btnCreate = value;
			if (_btnCreate != null)
			{
				_btnCreate.Click += value2;
			}
		}
	}

	internal virtual Button btnCreateFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCreateFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCreateFile_Click;
			if (_btnCreateFile != null)
			{
				_btnCreateFile.Click -= value2;
			}
			_btnCreateFile = value;
			if (_btnCreateFile != null)
			{
				_btnCreateFile.Click += value2;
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
			_GroupBox1 = value;
		}
	}

	internal virtual Label Label38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label38 = value;
		}
	}

	internal virtual Label Label39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label39 = value;
		}
	}

	internal virtual DateTimePicker dtpPrdcsnEnd
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPrdcsnEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPrdcsnEnd = value;
		}
	}

	internal virtual DateTimePicker dtpPrdctnStart
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPrdctnStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPrdctnStart = value;
		}
	}

	internal virtual CheckBox chkProduction
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProduction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProduction_CheckedChanged;
			if (_chkProduction != null)
			{
				_chkProduction.CheckedChanged -= value2;
			}
			_chkProduction = value;
			if (_chkProduction != null)
			{
				_chkProduction.CheckedChanged += value2;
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
			_GroupBox2 = value;
		}
	}

	internal virtual Label Label40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label40 = value;
		}
	}

	internal virtual Label Label41
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label41 = value;
		}
	}

	internal virtual DateTimePicker dtpReqTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpReqTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpReqTo = value;
		}
	}

	internal virtual DateTimePicker dtpReqFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpReqFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpReqFrom = value;
		}
	}

	internal virtual CheckBox chkReq
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkReq;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkReq_CheckedChanged;
			if (_chkReq != null)
			{
				_chkReq.CheckedChanged -= value2;
			}
			_chkReq = value;
			if (_chkReq != null)
			{
				_chkReq.CheckedChanged += value2;
			}
		}
	}

	public frmPartialSchema()
	{
		base.FormClosing += frmPartialSchema_FormClosing;
		base.KeyDown += frmDefArea_KeyDown;
		base.KeyPress += frmPartialSchema_KeyPress;
		base.Leave += frmPartialSchema_Leave;
		base.Load += frmPartialSchema_Load;
		__ENCAddToList(this);
		strfiledata = new StringBuilder();
		strSQL = new StringBuilder();
		IsReplicationDone = false;
		bilder = new SqlConnectionStringBuilder();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmPartialSchema));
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
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label40 = new System.Windows.Forms.Label();
		this.Label41 = new System.Windows.Forms.Label();
		this.dtpReqTo = new System.Windows.Forms.DateTimePicker();
		this.dtpReqFrom = new System.Windows.Forms.DateTimePicker();
		this.chkReq = new System.Windows.Forms.CheckBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label38 = new System.Windows.Forms.Label();
		this.Label39 = new System.Windows.Forms.Label();
		this.dtpPrdcsnEnd = new System.Windows.Forms.DateTimePicker();
		this.dtpPrdctnStart = new System.Windows.Forms.DateTimePicker();
		this.chkProduction = new System.Windows.Forms.CheckBox();
		this.ChkDataLog = new System.Windows.Forms.CheckBox();
		this.GrpDataLog = new System.Windows.Forms.GroupBox();
		this.Label37 = new System.Windows.Forms.Label();
		this.lblDataLog = new System.Windows.Forms.Label();
		this.DtpDataLogTo = new System.Windows.Forms.DateTimePicker();
		this.DtpDataLogeFrom = new System.Windows.Forms.DateTimePicker();
		this.chkShopStockAudit = new System.Windows.Forms.CheckBox();
		this.chkDispatchOrder = new System.Windows.Forms.CheckBox();
		this.grpShopStockAudit = new System.Windows.Forms.GroupBox();
		this.Label35 = new System.Windows.Forms.Label();
		this.Label36 = new System.Windows.Forms.Label();
		this.dtpShopAuditTo = new System.Windows.Forms.DateTimePicker();
		this.dtpShopAuditFrom = new System.Windows.Forms.DateTimePicker();
		this.grpDispatchOrder = new System.Windows.Forms.GroupBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.Label32 = new System.Windows.Forms.Label();
		this.dtpDispatchTo = new System.Windows.Forms.DateTimePicker();
		this.dtpDispatchFrom = new System.Windows.Forms.DateTimePicker();
		this.chkAdvanceOrder = new System.Windows.Forms.CheckBox();
		this.grpAdvanceOrder = new System.Windows.Forms.GroupBox();
		this.Label29 = new System.Windows.Forms.Label();
		this.Label30 = new System.Windows.Forms.Label();
		this.dtpAdvanceOrderTo = new System.Windows.Forms.DateTimePicker();
		this.dtpAdvanceOrderFrom = new System.Windows.Forms.DateTimePicker();
		this.chkAccountingTransaction = new System.Windows.Forms.CheckBox();
		this.grpAccountingTransaction = new System.Windows.Forms.GroupBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.dtpAccountingTo = new System.Windows.Forms.DateTimePicker();
		this.dtpAccountingFrom = new System.Windows.Forms.DateTimePicker();
		this.chkGL = new System.Windows.Forms.CheckBox();
		this.grpGL = new System.Windows.Forms.GroupBox();
		this.chkGLSQLLog = new System.Windows.Forms.CheckBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.dtpGLLogDateTo = new System.Windows.Forms.DateTimePicker();
		this.dtpGLLogFrom = new System.Windows.Forms.DateTimePicker();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label26 = new System.Windows.Forms.Label();
		this.dtpVoucherDateTo = new System.Windows.Forms.DateTimePicker();
		this.dtpVoucherDateFrom = new System.Windows.Forms.DateTimePicker();
		this.chkShopClosing = new System.Windows.Forms.CheckBox();
		this.grpShopClosing = new System.Windows.Forms.GroupBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.dtpShopClosingTo = new System.Windows.Forms.DateTimePicker();
		this.dtpShopClosingFrom = new System.Windows.Forms.DateTimePicker();
		this.chkSQLLog = new System.Windows.Forms.CheckBox();
		this.grpSQLLog = new System.Windows.Forms.GroupBox();
		this.txtSQLLog = new System.Windows.Forms.TextBox();
		this.Label24 = new System.Windows.Forms.Label();
		this.chkStr = new System.Windows.Forms.CheckBox();
		this.grpStr = new System.Windows.Forms.GroupBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.dtpStrTo = new System.Windows.Forms.DateTimePicker();
		this.dtpStrFrom = new System.Windows.Forms.DateTimePicker();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.grpDiscount = new System.Windows.Forms.GroupBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.dtpDiscountTo = new System.Windows.Forms.DateTimePicker();
		this.dtpDiscountFrom = new System.Windows.Forms.DateTimePicker();
		this.chkCustomerOrder = new System.Windows.Forms.CheckBox();
		this.grpCustomerOrder = new System.Windows.Forms.GroupBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.dtpCustomerOrderTo = new System.Windows.Forms.DateTimePicker();
		this.dtpCustomerOrderFrom = new System.Windows.Forms.DateTimePicker();
		this.chkCustomerClaims = new System.Windows.Forms.CheckBox();
		this.grpCustomerClaims = new System.Windows.Forms.GroupBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.dtpClaimTo = new System.Windows.Forms.DateTimePicker();
		this.dtpClaimFrom = new System.Windows.Forms.DateTimePicker();
		this.chkPhysicalAudit = new System.Windows.Forms.CheckBox();
		this.grpAudit = new System.Windows.Forms.GroupBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.dtpAuditTo = new System.Windows.Forms.DateTimePicker();
		this.dtpAuditFrom = new System.Windows.Forms.DateTimePicker();
		this.chkPurchaseOrders = new System.Windows.Forms.CheckBox();
		this.grpPurchaseOrder = new System.Windows.Forms.GroupBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.dtpPurchaseOrderTo = new System.Windows.Forms.DateTimePicker();
		this.dtpPurchaseOrderFrom = new System.Windows.Forms.DateTimePicker();
		this.chkPurchaseReturn = new System.Windows.Forms.CheckBox();
		this.grpPurchaseReturn = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.dtpPurchaseReturnTo = new System.Windows.Forms.DateTimePicker();
		this.dtpPurchaseReturnFrom = new System.Windows.Forms.DateTimePicker();
		this.chkPurchase = new System.Windows.Forms.CheckBox();
		this.grpPurchase = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.dtpPurchaseTo = new System.Windows.Forms.DateTimePicker();
		this.dtpPurchaseFrom = new System.Windows.Forms.DateTimePicker();
		this.chkSales = new System.Windows.Forms.CheckBox();
		this.grpSales = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.dtpSalesTo = new System.Windows.Forms.DateTimePicker();
		this.dtpSalesFrom = new System.Windows.Forms.DateTimePicker();
		this.grpProducts = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpProductTo = new System.Windows.Forms.DateTimePicker();
		this.dtpProductFrom = new System.Windows.Forms.DateTimePicker();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.chkWarehouseTransfer = new System.Windows.Forms.CheckBox();
		this.grpWarehouseTransfer = new System.Windows.Forms.GroupBox();
		this.Label33 = new System.Windows.Forms.Label();
		this.Label34 = new System.Windows.Forms.Label();
		this.dtpWarehouseTo = new System.Windows.Forms.DateTimePicker();
		this.dtpWarehouseFrom = new System.Windows.Forms.DateTimePicker();
		this.lstShops = new Candela.uiListControl();
		this.btnCreate = new System.Windows.Forms.Button();
		this.btnCreateFile = new System.Windows.Forms.Button();
		this.Panel1.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GrpDataLog.SuspendLayout();
		this.grpShopStockAudit.SuspendLayout();
		this.grpDispatchOrder.SuspendLayout();
		this.grpAdvanceOrder.SuspendLayout();
		this.grpAccountingTransaction.SuspendLayout();
		this.grpGL.SuspendLayout();
		this.grpShopClosing.SuspendLayout();
		this.grpSQLLog.SuspendLayout();
		this.grpStr.SuspendLayout();
		this.grpDiscount.SuspendLayout();
		this.grpCustomerOrder.SuspendLayout();
		this.grpCustomerClaims.SuspendLayout();
		this.grpAudit.SuspendLayout();
		this.grpPurchaseOrder.SuspendLayout();
		this.grpPurchaseReturn.SuspendLayout();
		this.grpPurchase.SuspendLayout();
		this.grpSales.SuspendLayout();
		this.grpProducts.SuspendLayout();
		this.TabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.grpWarehouseTransfer.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(2, 560);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 28;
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
		this.btnFirst.Enabled = false;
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
		this.btnCancel.Enabled = false;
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
		this.btnPrevious.Enabled = false;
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
		this.btnDelete.Enabled = false;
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
		this.btnNext.Enabled = false;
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
		this.btnUpdate.Enabled = false;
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
		this.btnLast.Enabled = false;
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
		this.btnSave.Enabled = false;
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
		this.btnNew.Enabled = false;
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
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(2, 3);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(779, 560);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 29;
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.chkReq);
		this.TabPage1.Controls.Add(this.GroupBox1);
		this.TabPage1.Controls.Add(this.chkProduction);
		this.TabPage1.Controls.Add(this.ChkDataLog);
		this.TabPage1.Controls.Add(this.GrpDataLog);
		this.TabPage1.Controls.Add(this.chkShopStockAudit);
		this.TabPage1.Controls.Add(this.chkDispatchOrder);
		this.TabPage1.Controls.Add(this.grpShopStockAudit);
		this.TabPage1.Controls.Add(this.grpDispatchOrder);
		this.TabPage1.Controls.Add(this.chkAdvanceOrder);
		this.TabPage1.Controls.Add(this.grpAdvanceOrder);
		this.TabPage1.Controls.Add(this.chkAccountingTransaction);
		this.TabPage1.Controls.Add(this.grpAccountingTransaction);
		this.TabPage1.Controls.Add(this.chkGL);
		this.TabPage1.Controls.Add(this.grpGL);
		this.TabPage1.Controls.Add(this.chkShopClosing);
		this.TabPage1.Controls.Add(this.grpShopClosing);
		this.TabPage1.Controls.Add(this.chkSQLLog);
		this.TabPage1.Controls.Add(this.grpSQLLog);
		this.TabPage1.Controls.Add(this.chkStr);
		this.TabPage1.Controls.Add(this.grpStr);
		this.TabPage1.Controls.Add(this.chkDiscount);
		this.TabPage1.Controls.Add(this.grpDiscount);
		this.TabPage1.Controls.Add(this.chkCustomerOrder);
		this.TabPage1.Controls.Add(this.grpCustomerOrder);
		this.TabPage1.Controls.Add(this.chkCustomerClaims);
		this.TabPage1.Controls.Add(this.grpCustomerClaims);
		this.TabPage1.Controls.Add(this.chkPhysicalAudit);
		this.TabPage1.Controls.Add(this.grpAudit);
		this.TabPage1.Controls.Add(this.chkPurchaseOrders);
		this.TabPage1.Controls.Add(this.grpPurchaseOrder);
		this.TabPage1.Controls.Add(this.chkPurchaseReturn);
		this.TabPage1.Controls.Add(this.grpPurchaseReturn);
		this.TabPage1.Controls.Add(this.chkPurchase);
		this.TabPage1.Controls.Add(this.grpPurchase);
		this.TabPage1.Controls.Add(this.chkSales);
		this.TabPage1.Controls.Add(this.grpSales);
		this.TabPage1.Controls.Add(this.grpProducts);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(771, 534);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "DataBase";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.Label40);
		this.GroupBox2.Controls.Add(this.Label41);
		this.GroupBox2.Controls.Add(this.dtpReqTo);
		this.GroupBox2.Controls.Add(this.dtpReqFrom);
		this.GroupBox2.Enabled = false;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(520, 410);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(250, 63);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 75;
		this.GroupBox2.TabStop = false;
		this.Label40.AutoSize = true;
		System.Windows.Forms.Label label = this.Label40;
		location = new System.Drawing.Point(119, 30);
		label.Location = location;
		this.Label40.Name = "Label40";
		System.Windows.Forms.Label label2 = this.Label40;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label40.TabIndex = 2;
		this.Label40.Text = "_";
		this.Label41.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label41;
		location = new System.Drawing.Point(7, 14);
		label3.Location = location;
		this.Label41.Name = "Label41";
		System.Windows.Forms.Label label4 = this.Label41;
		size = new System.Drawing.Size(85, 13);
		label4.Size = size;
		this.Label41.TabIndex = 1;
		this.Label41.Text = "Requisition Date";
		this.dtpReqTo.Checked = false;
		this.dtpReqTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpReqTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpReqTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker.Location = location;
		this.dtpReqTo.Name = "dtpReqTo";
		this.dtpReqTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpReqTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker2.Size = size;
		this.dtpReqTo.TabIndex = 0;
		this.dtpReqFrom.Checked = false;
		this.dtpReqFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpReqFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpReqFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker3.Location = location;
		this.dtpReqFrom.Name = "dtpReqFrom";
		this.dtpReqFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpReqFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker4.Size = size;
		this.dtpReqFrom.TabIndex = 0;
		this.chkReq.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkReq;
		location = new System.Drawing.Point(523, 394);
		checkBox.Location = location;
		this.chkReq.Name = "chkReq";
		System.Windows.Forms.CheckBox checkBox2 = this.chkReq;
		size = new System.Drawing.Size(78, 17);
		checkBox2.Size = size;
		this.chkReq.TabIndex = 74;
		this.chkReq.Text = "Requisition";
		this.chkReq.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.Label38);
		this.GroupBox1.Controls.Add(this.Label39);
		this.GroupBox1.Controls.Add(this.dtpPrdcsnEnd);
		this.GroupBox1.Controls.Add(this.dtpPrdctnStart);
		this.GroupBox1.Enabled = false;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(519, 329);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(250, 63);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 73;
		this.GroupBox1.TabStop = false;
		this.Label38.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label38;
		location = new System.Drawing.Point(119, 30);
		label5.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label6 = this.Label38;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.Label38.TabIndex = 2;
		this.Label38.Text = "_";
		this.Label39.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label39;
		location = new System.Drawing.Point(7, 14);
		label7.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label8 = this.Label39;
		size = new System.Drawing.Size(84, 13);
		label8.Size = size;
		this.Label39.TabIndex = 1;
		this.Label39.Text = "Production Date";
		this.dtpPrdcsnEnd.Checked = false;
		this.dtpPrdcsnEnd.CustomFormat = "dd/MMM/yyyy";
		this.dtpPrdcsnEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpPrdcsnEnd;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker5.Location = location;
		this.dtpPrdcsnEnd.Name = "dtpPrdcsnEnd";
		this.dtpPrdcsnEnd.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpPrdcsnEnd;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker6.Size = size;
		this.dtpPrdcsnEnd.TabIndex = 0;
		this.dtpPrdctnStart.Checked = false;
		this.dtpPrdctnStart.CustomFormat = "dd/MMM/yyyy";
		this.dtpPrdctnStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpPrdctnStart;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker7.Location = location;
		this.dtpPrdctnStart.Name = "dtpPrdctnStart";
		this.dtpPrdctnStart.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpPrdctnStart;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker8.Size = size;
		this.dtpPrdctnStart.TabIndex = 0;
		this.chkProduction.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkProduction;
		location = new System.Drawing.Point(522, 313);
		checkBox3.Location = location;
		this.chkProduction.Name = "chkProduction";
		System.Windows.Forms.CheckBox checkBox4 = this.chkProduction;
		size = new System.Drawing.Size(77, 17);
		checkBox4.Size = size;
		this.chkProduction.TabIndex = 72;
		this.chkProduction.Text = "Production";
		this.chkProduction.UseVisualStyleBackColor = true;
		this.ChkDataLog.AutoSize = true;
		System.Windows.Forms.CheckBox chkDataLog = this.ChkDataLog;
		location = new System.Drawing.Point(525, 235);
		chkDataLog.Location = location;
		this.ChkDataLog.Name = "ChkDataLog";
		System.Windows.Forms.CheckBox chkDataLog2 = this.ChkDataLog;
		size = new System.Drawing.Size(70, 17);
		chkDataLog2.Size = size;
		this.ChkDataLog.TabIndex = 71;
		this.ChkDataLog.Text = "Data Log";
		this.ChkDataLog.UseVisualStyleBackColor = true;
		this.GrpDataLog.Controls.Add(this.Label37);
		this.GrpDataLog.Controls.Add(this.lblDataLog);
		this.GrpDataLog.Controls.Add(this.DtpDataLogTo);
		this.GrpDataLog.Controls.Add(this.DtpDataLogeFrom);
		this.GrpDataLog.Enabled = false;
		System.Windows.Forms.GroupBox grpDataLog = this.GrpDataLog;
		location = new System.Drawing.Point(515, 246);
		grpDataLog.Location = location;
		this.GrpDataLog.Name = "GrpDataLog";
		System.Windows.Forms.GroupBox grpDataLog2 = this.GrpDataLog;
		size = new System.Drawing.Size(250, 63);
		grpDataLog2.Size = size;
		this.GrpDataLog.TabIndex = 70;
		this.GrpDataLog.TabStop = false;
		this.Label37.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label37;
		location = new System.Drawing.Point(119, 30);
		label9.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label10 = this.Label37;
		size = new System.Drawing.Size(13, 13);
		label10.Size = size;
		this.Label37.TabIndex = 2;
		this.Label37.Text = "_";
		this.lblDataLog.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblDataLog;
		location = new System.Drawing.Point(7, 14);
		label11.Location = location;
		this.lblDataLog.Name = "lblDataLog";
		System.Windows.Forms.Label label12 = this.lblDataLog;
		size = new System.Drawing.Size(77, 13);
		label12.Size = size;
		this.lblDataLog.TabIndex = 1;
		this.lblDataLog.Text = "Data Log Date";
		this.DtpDataLogTo.Checked = false;
		this.DtpDataLogTo.CustomFormat = "dd/MMM/yyyy";
		this.DtpDataLogTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dtpDataLogTo = this.DtpDataLogTo;
		location = new System.Drawing.Point(136, 31);
		dtpDataLogTo.Location = location;
		this.DtpDataLogTo.Name = "DtpDataLogTo";
		this.DtpDataLogTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dtpDataLogTo2 = this.DtpDataLogTo;
		size = new System.Drawing.Size(108, 20);
		dtpDataLogTo2.Size = size;
		this.DtpDataLogTo.TabIndex = 0;
		this.DtpDataLogeFrom.Checked = false;
		this.DtpDataLogeFrom.CustomFormat = "dd/MMM/yyyy";
		this.DtpDataLogeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dtpDataLogeFrom = this.DtpDataLogeFrom;
		location = new System.Drawing.Point(7, 31);
		dtpDataLogeFrom.Location = location;
		this.DtpDataLogeFrom.Name = "DtpDataLogeFrom";
		this.DtpDataLogeFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dtpDataLogeFrom2 = this.DtpDataLogeFrom;
		size = new System.Drawing.Size(108, 20);
		dtpDataLogeFrom2.Size = size;
		this.DtpDataLogeFrom.TabIndex = 0;
		this.chkShopStockAudit.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkShopStockAudit;
		location = new System.Drawing.Point(523, 463);
		checkBox5.Location = location;
		this.chkShopStockAudit.Name = "chkShopStockAudit";
		System.Windows.Forms.CheckBox checkBox6 = this.chkShopStockAudit;
		size = new System.Drawing.Size(109, 17);
		checkBox6.Size = size;
		this.chkShopStockAudit.TabIndex = 66;
		this.chkShopStockAudit.Text = "Shop Stock Audit";
		this.chkShopStockAudit.UseVisualStyleBackColor = true;
		this.chkShopStockAudit.Visible = false;
		this.chkDispatchOrder.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkDispatchOrder;
		location = new System.Drawing.Point(523, 158);
		checkBox7.Location = location;
		this.chkDispatchOrder.Name = "chkDispatchOrder";
		System.Windows.Forms.CheckBox checkBox8 = this.chkDispatchOrder;
		size = new System.Drawing.Size(97, 17);
		checkBox8.Size = size;
		this.chkDispatchOrder.TabIndex = 67;
		this.chkDispatchOrder.Text = "Dispatch Order";
		this.chkDispatchOrder.UseVisualStyleBackColor = true;
		this.grpShopStockAudit.Controls.Add(this.Label35);
		this.grpShopStockAudit.Controls.Add(this.Label36);
		this.grpShopStockAudit.Controls.Add(this.dtpShopAuditTo);
		this.grpShopStockAudit.Controls.Add(this.dtpShopAuditFrom);
		this.grpShopStockAudit.Enabled = false;
		System.Windows.Forms.GroupBox groupBox5 = this.grpShopStockAudit;
		location = new System.Drawing.Point(513, 473);
		groupBox5.Location = location;
		this.grpShopStockAudit.Name = "grpShopStockAudit";
		System.Windows.Forms.GroupBox groupBox6 = this.grpShopStockAudit;
		size = new System.Drawing.Size(250, 63);
		groupBox6.Size = size;
		this.grpShopStockAudit.TabIndex = 63;
		this.grpShopStockAudit.TabStop = false;
		this.grpShopStockAudit.Visible = false;
		this.Label35.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label35;
		location = new System.Drawing.Point(119, 30);
		label13.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label14 = this.Label35;
		size = new System.Drawing.Size(13, 13);
		label14.Size = size;
		this.Label35.TabIndex = 2;
		this.Label35.Text = "_";
		this.Label36.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label36;
		location = new System.Drawing.Point(7, 14);
		label15.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label16 = this.Label36;
		size = new System.Drawing.Size(57, 13);
		label16.Size = size;
		this.Label36.TabIndex = 1;
		this.Label36.Text = "Audit Date";
		this.dtpShopAuditTo.Checked = false;
		this.dtpShopAuditTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpShopAuditTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpShopAuditTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker9.Location = location;
		this.dtpShopAuditTo.Name = "dtpShopAuditTo";
		this.dtpShopAuditTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpShopAuditTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker10.Size = size;
		this.dtpShopAuditTo.TabIndex = 0;
		this.dtpShopAuditFrom.Checked = false;
		this.dtpShopAuditFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpShopAuditFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpShopAuditFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker11.Location = location;
		this.dtpShopAuditFrom.Name = "dtpShopAuditFrom";
		this.dtpShopAuditFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpShopAuditFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker12.Size = size;
		this.dtpShopAuditFrom.TabIndex = 0;
		this.grpDispatchOrder.Controls.Add(this.Label31);
		this.grpDispatchOrder.Controls.Add(this.Label32);
		this.grpDispatchOrder.Controls.Add(this.dtpDispatchTo);
		this.grpDispatchOrder.Controls.Add(this.dtpDispatchFrom);
		this.grpDispatchOrder.Enabled = false;
		System.Windows.Forms.GroupBox groupBox7 = this.grpDispatchOrder;
		location = new System.Drawing.Point(513, 168);
		groupBox7.Location = location;
		this.grpDispatchOrder.Name = "grpDispatchOrder";
		System.Windows.Forms.GroupBox groupBox8 = this.grpDispatchOrder;
		size = new System.Drawing.Size(250, 63);
		groupBox8.Size = size;
		this.grpDispatchOrder.TabIndex = 62;
		this.grpDispatchOrder.TabStop = false;
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label31;
		location = new System.Drawing.Point(119, 30);
		label17.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label18 = this.Label31;
		size = new System.Drawing.Size(13, 13);
		label18.Size = size;
		this.Label31.TabIndex = 2;
		this.Label31.Text = "_";
		this.Label32.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label32;
		location = new System.Drawing.Point(7, 14);
		label19.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label20 = this.Label32;
		size = new System.Drawing.Size(75, 13);
		label20.Size = size;
		this.Label32.TabIndex = 1;
		this.Label32.Text = "Dispatch Date";
		this.dtpDispatchTo.Checked = false;
		this.dtpDispatchTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpDispatchTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker13 = this.dtpDispatchTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker13.Location = location;
		this.dtpDispatchTo.Name = "dtpDispatchTo";
		this.dtpDispatchTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker14 = this.dtpDispatchTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker14.Size = size;
		this.dtpDispatchTo.TabIndex = 0;
		this.dtpDispatchFrom.Checked = false;
		this.dtpDispatchFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpDispatchFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker15 = this.dtpDispatchFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker15.Location = location;
		this.dtpDispatchFrom.Name = "dtpDispatchFrom";
		this.dtpDispatchFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker16 = this.dtpDispatchFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker16.Size = size;
		this.dtpDispatchFrom.TabIndex = 0;
		this.chkAdvanceOrder.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkAdvanceOrder;
		location = new System.Drawing.Point(523, 80);
		checkBox9.Location = location;
		this.chkAdvanceOrder.Name = "chkAdvanceOrder";
		System.Windows.Forms.CheckBox checkBox10 = this.chkAdvanceOrder;
		size = new System.Drawing.Size(98, 17);
		checkBox10.Size = size;
		this.chkAdvanceOrder.TabIndex = 68;
		this.chkAdvanceOrder.Text = "Advance Order";
		this.chkAdvanceOrder.UseVisualStyleBackColor = true;
		this.grpAdvanceOrder.Controls.Add(this.Label29);
		this.grpAdvanceOrder.Controls.Add(this.Label30);
		this.grpAdvanceOrder.Controls.Add(this.dtpAdvanceOrderTo);
		this.grpAdvanceOrder.Controls.Add(this.dtpAdvanceOrderFrom);
		this.grpAdvanceOrder.Enabled = false;
		System.Windows.Forms.GroupBox groupBox9 = this.grpAdvanceOrder;
		location = new System.Drawing.Point(513, 90);
		groupBox9.Location = location;
		this.grpAdvanceOrder.Name = "grpAdvanceOrder";
		System.Windows.Forms.GroupBox groupBox10 = this.grpAdvanceOrder;
		size = new System.Drawing.Size(250, 63);
		groupBox10.Size = size;
		this.grpAdvanceOrder.TabIndex = 65;
		this.grpAdvanceOrder.TabStop = false;
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label29;
		location = new System.Drawing.Point(119, 30);
		label21.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label22 = this.Label29;
		size = new System.Drawing.Size(13, 13);
		label22.Size = size;
		this.Label29.TabIndex = 2;
		this.Label29.Text = "_";
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label30;
		location = new System.Drawing.Point(7, 14);
		label23.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label24 = this.Label30;
		size = new System.Drawing.Size(59, 13);
		label24.Size = size;
		this.Label30.TabIndex = 1;
		this.Label30.Text = "Order Date";
		this.dtpAdvanceOrderTo.Checked = false;
		this.dtpAdvanceOrderTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpAdvanceOrderTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker17 = this.dtpAdvanceOrderTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker17.Location = location;
		this.dtpAdvanceOrderTo.Name = "dtpAdvanceOrderTo";
		this.dtpAdvanceOrderTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker18 = this.dtpAdvanceOrderTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker18.Size = size;
		this.dtpAdvanceOrderTo.TabIndex = 0;
		this.dtpAdvanceOrderFrom.Checked = false;
		this.dtpAdvanceOrderFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpAdvanceOrderFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker19 = this.dtpAdvanceOrderFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker19.Location = location;
		this.dtpAdvanceOrderFrom.Name = "dtpAdvanceOrderFrom";
		this.dtpAdvanceOrderFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker20 = this.dtpAdvanceOrderFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker20.Size = size;
		this.dtpAdvanceOrderFrom.TabIndex = 0;
		this.chkAccountingTransaction.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkAccountingTransaction;
		location = new System.Drawing.Point(520, 3);
		checkBox11.Location = location;
		this.chkAccountingTransaction.Name = "chkAccountingTransaction";
		System.Windows.Forms.CheckBox checkBox12 = this.chkAccountingTransaction;
		size = new System.Drawing.Size(167, 17);
		checkBox12.Size = size;
		this.chkAccountingTransaction.TabIndex = 39;
		this.chkAccountingTransaction.Text = "Shop Accounting Transaction";
		this.chkAccountingTransaction.UseVisualStyleBackColor = true;
		this.grpAccountingTransaction.Controls.Add(this.Label23);
		this.grpAccountingTransaction.Controls.Add(this.Label27);
		this.grpAccountingTransaction.Controls.Add(this.dtpAccountingTo);
		this.grpAccountingTransaction.Controls.Add(this.dtpAccountingFrom);
		this.grpAccountingTransaction.Enabled = false;
		System.Windows.Forms.GroupBox groupBox11 = this.grpAccountingTransaction;
		location = new System.Drawing.Point(513, 13);
		groupBox11.Location = location;
		this.grpAccountingTransaction.Name = "grpAccountingTransaction";
		System.Windows.Forms.GroupBox groupBox12 = this.grpAccountingTransaction;
		size = new System.Drawing.Size(250, 63);
		groupBox12.Size = size;
		this.grpAccountingTransaction.TabIndex = 37;
		this.grpAccountingTransaction.TabStop = false;
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label23;
		location = new System.Drawing.Point(119, 30);
		label25.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label26 = this.Label23;
		size = new System.Drawing.Size(13, 13);
		label26.Size = size;
		this.Label23.TabIndex = 2;
		this.Label23.Text = "_";
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label27;
		location = new System.Drawing.Point(7, 14);
		label27.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label28 = this.Label27;
		size = new System.Drawing.Size(89, 13);
		label28.Size = size;
		this.Label27.TabIndex = 1;
		this.Label27.Text = "Transaction Date";
		this.dtpAccountingTo.Checked = false;
		this.dtpAccountingTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpAccountingTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker21 = this.dtpAccountingTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker21.Location = location;
		this.dtpAccountingTo.Name = "dtpAccountingTo";
		this.dtpAccountingTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker22 = this.dtpAccountingTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker22.Size = size;
		this.dtpAccountingTo.TabIndex = 0;
		this.dtpAccountingFrom.Checked = false;
		this.dtpAccountingFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpAccountingFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker23 = this.dtpAccountingFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker23.Location = location;
		this.dtpAccountingFrom.Name = "dtpAccountingFrom";
		this.dtpAccountingFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker24 = this.dtpAccountingFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker24.Size = size;
		this.dtpAccountingFrom.TabIndex = 0;
		this.chkGL.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkGL;
		location = new System.Drawing.Point(8, 465);
		checkBox13.Location = location;
		this.chkGL.Name = "chkGL";
		System.Windows.Forms.CheckBox checkBox14 = this.chkGL;
		size = new System.Drawing.Size(40, 17);
		checkBox14.Size = size;
		this.chkGL.TabIndex = 61;
		this.chkGL.Text = "GL";
		this.chkGL.UseVisualStyleBackColor = true;
		this.grpGL.Controls.Add(this.chkGLSQLLog);
		this.grpGL.Controls.Add(this.Label28);
		this.grpGL.Controls.Add(this.dtpGLLogDateTo);
		this.grpGL.Controls.Add(this.dtpGLLogFrom);
		this.grpGL.Controls.Add(this.Label25);
		this.grpGL.Controls.Add(this.Label26);
		this.grpGL.Controls.Add(this.dtpVoucherDateTo);
		this.grpGL.Controls.Add(this.dtpVoucherDateFrom);
		this.grpGL.Enabled = false;
		System.Windows.Forms.GroupBox groupBox13 = this.grpGL;
		location = new System.Drawing.Point(1, 475);
		groupBox13.Location = location;
		this.grpGL.Name = "grpGL";
		System.Windows.Forms.GroupBox groupBox14 = this.grpGL;
		size = new System.Drawing.Size(509, 63);
		groupBox14.Size = size;
		this.grpGL.TabIndex = 60;
		this.grpGL.TabStop = false;
		this.chkGLSQLLog.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkGLSQLLog;
		location = new System.Drawing.Point(266, 10);
		checkBox15.Location = location;
		this.chkGLSQLLog.Name = "chkGLSQLLog";
		System.Windows.Forms.CheckBox checkBox16 = this.chkGLSQLLog;
		size = new System.Drawing.Size(68, 17);
		checkBox16.Size = size;
		this.chkGLSQLLog.TabIndex = 29;
		this.chkGLSQLLog.Text = "SQL Log";
		this.chkGLSQLLog.UseVisualStyleBackColor = true;
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label28;
		location = new System.Drawing.Point(378, 27);
		label29.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label30 = this.Label28;
		size = new System.Drawing.Size(13, 13);
		label30.Size = size;
		this.Label28.TabIndex = 3;
		this.Label28.Text = "_";
		this.dtpGLLogDateTo.Checked = false;
		this.dtpGLLogDateTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpGLLogDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker25 = this.dtpGLLogDateTo;
		location = new System.Drawing.Point(395, 30);
		dateTimePicker25.Location = location;
		this.dtpGLLogDateTo.Name = "dtpGLLogDateTo";
		this.dtpGLLogDateTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker26 = this.dtpGLLogDateTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker26.Size = size;
		this.dtpGLLogDateTo.TabIndex = 4;
		this.dtpGLLogFrom.Checked = false;
		this.dtpGLLogFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpGLLogFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker27 = this.dtpGLLogFrom;
		location = new System.Drawing.Point(266, 30);
		dateTimePicker27.Location = location;
		this.dtpGLLogFrom.Name = "dtpGLLogFrom";
		this.dtpGLLogFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker28 = this.dtpGLLogFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker28.Size = size;
		this.dtpGLLogFrom.TabIndex = 3;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label25;
		location = new System.Drawing.Point(119, 30);
		label31.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label32 = this.Label25;
		size = new System.Drawing.Size(13, 13);
		label32.Size = size;
		this.Label25.TabIndex = 2;
		this.Label25.Text = "_";
		this.Label26.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label26;
		location = new System.Drawing.Point(7, 14);
		label33.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label34 = this.Label26;
		size = new System.Drawing.Size(73, 13);
		label34.Size = size;
		this.Label26.TabIndex = 1;
		this.Label26.Text = "Voucher Date";
		this.dtpVoucherDateTo.Checked = false;
		this.dtpVoucherDateTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpVoucherDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker29 = this.dtpVoucherDateTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker29.Location = location;
		this.dtpVoucherDateTo.Name = "dtpVoucherDateTo";
		this.dtpVoucherDateTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker30 = this.dtpVoucherDateTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker30.Size = size;
		this.dtpVoucherDateTo.TabIndex = 0;
		this.dtpVoucherDateFrom.Checked = false;
		this.dtpVoucherDateFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpVoucherDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker31 = this.dtpVoucherDateFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker31.Location = location;
		this.dtpVoucherDateFrom.Name = "dtpVoucherDateFrom";
		this.dtpVoucherDateFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker32 = this.dtpVoucherDateFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker32.Size = size;
		this.dtpVoucherDateFrom.TabIndex = 0;
		this.chkShopClosing.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkShopClosing;
		location = new System.Drawing.Point(267, 386);
		checkBox17.Location = location;
		this.chkShopClosing.Name = "chkShopClosing";
		System.Windows.Forms.CheckBox checkBox18 = this.chkShopClosing;
		size = new System.Drawing.Size(88, 17);
		checkBox18.Size = size;
		this.chkShopClosing.TabIndex = 59;
		this.chkShopClosing.Text = "Shop Closing";
		this.chkShopClosing.UseVisualStyleBackColor = true;
		this.grpShopClosing.Controls.Add(this.Label21);
		this.grpShopClosing.Controls.Add(this.Label22);
		this.grpShopClosing.Controls.Add(this.dtpShopClosingTo);
		this.grpShopClosing.Controls.Add(this.dtpShopClosingFrom);
		this.grpShopClosing.Enabled = false;
		System.Windows.Forms.GroupBox groupBox15 = this.grpShopClosing;
		location = new System.Drawing.Point(260, 396);
		groupBox15.Location = location;
		this.grpShopClosing.Name = "grpShopClosing";
		System.Windows.Forms.GroupBox groupBox16 = this.grpShopClosing;
		size = new System.Drawing.Size(250, 63);
		groupBox16.Size = size;
		this.grpShopClosing.TabIndex = 58;
		this.grpShopClosing.TabStop = false;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label21;
		location = new System.Drawing.Point(119, 30);
		label35.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label36 = this.Label21;
		size = new System.Drawing.Size(13, 13);
		label36.Size = size;
		this.Label21.TabIndex = 2;
		this.Label21.Text = "_";
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label22;
		location = new System.Drawing.Point(7, 14);
		label37.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label38 = this.Label22;
		size = new System.Drawing.Size(95, 13);
		label38.Size = size;
		this.Label22.TabIndex = 1;
		this.Label22.Text = "Shop Closing Date";
		this.dtpShopClosingTo.Checked = false;
		this.dtpShopClosingTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpShopClosingTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker33 = this.dtpShopClosingTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker33.Location = location;
		this.dtpShopClosingTo.Name = "dtpShopClosingTo";
		this.dtpShopClosingTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker34 = this.dtpShopClosingTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker34.Size = size;
		this.dtpShopClosingTo.TabIndex = 0;
		this.dtpShopClosingFrom.Checked = false;
		this.dtpShopClosingFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpShopClosingFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker35 = this.dtpShopClosingFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker35.Location = location;
		this.dtpShopClosingFrom.Name = "dtpShopClosingFrom";
		this.dtpShopClosingFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker36 = this.dtpShopClosingFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker36.Size = size;
		this.dtpShopClosingFrom.TabIndex = 0;
		this.chkSQLLog.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkSQLLog;
		location = new System.Drawing.Point(8, 386);
		checkBox19.Location = location;
		this.chkSQLLog.Name = "chkSQLLog";
		System.Windows.Forms.CheckBox checkBox20 = this.chkSQLLog;
		size = new System.Drawing.Size(68, 17);
		checkBox20.Size = size;
		this.chkSQLLog.TabIndex = 57;
		this.chkSQLLog.Text = "SQL Log";
		this.chkSQLLog.UseVisualStyleBackColor = true;
		this.grpSQLLog.Controls.Add(this.txtSQLLog);
		this.grpSQLLog.Controls.Add(this.Label24);
		this.grpSQLLog.Enabled = false;
		System.Windows.Forms.GroupBox groupBox17 = this.grpSQLLog;
		location = new System.Drawing.Point(1, 396);
		groupBox17.Location = location;
		this.grpSQLLog.Name = "grpSQLLog";
		System.Windows.Forms.GroupBox groupBox18 = this.grpSQLLog;
		size = new System.Drawing.Size(250, 63);
		groupBox18.Size = size;
		this.grpSQLLog.TabIndex = 56;
		this.grpSQLLog.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtSQLLog;
		location = new System.Drawing.Point(75, 32);
		textBox.Location = location;
		this.txtSQLLog.Name = "txtSQLLog";
		System.Windows.Forms.TextBox textBox2 = this.txtSQLLog;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.txtSQLLog.TabIndex = 2;
		this.txtSQLLog.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label24;
		location = new System.Drawing.Point(7, 14);
		label39.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label40 = this.Label24;
		size = new System.Drawing.Size(118, 13);
		label40.Size = size;
		this.Label24.TabIndex = 1;
		this.Label24.Text = "No of latest transacions";
		this.chkStr.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox21 = this.chkStr;
		location = new System.Drawing.Point(267, 312);
		checkBox21.Location = location;
		this.chkStr.Name = "chkStr";
		System.Windows.Forms.CheckBox checkBox22 = this.chkStr;
		size = new System.Drawing.Size(48, 17);
		checkBox22.Size = size;
		this.chkStr.TabIndex = 54;
		this.chkStr.Text = "STR";
		this.chkStr.UseVisualStyleBackColor = true;
		this.grpStr.Controls.Add(this.Label17);
		this.grpStr.Controls.Add(this.Label18);
		this.grpStr.Controls.Add(this.dtpStrTo);
		this.grpStr.Controls.Add(this.dtpStrFrom);
		this.grpStr.Enabled = false;
		System.Windows.Forms.GroupBox groupBox19 = this.grpStr;
		location = new System.Drawing.Point(260, 322);
		groupBox19.Location = location;
		this.grpStr.Name = "grpStr";
		System.Windows.Forms.GroupBox groupBox20 = this.grpStr;
		size = new System.Drawing.Size(247, 63);
		groupBox20.Size = size;
		this.grpStr.TabIndex = 53;
		this.grpStr.TabStop = false;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label17;
		location = new System.Drawing.Point(119, 30);
		label41.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label42 = this.Label17;
		size = new System.Drawing.Size(13, 13);
		label42.Size = size;
		this.Label17.TabIndex = 2;
		this.Label17.Text = "_";
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label18;
		location = new System.Drawing.Point(7, 14);
		label43.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label44 = this.Label18;
		size = new System.Drawing.Size(55, 13);
		label44.Size = size;
		this.Label18.TabIndex = 1;
		this.Label18.Text = "STR Date";
		this.dtpStrTo.Checked = false;
		this.dtpStrTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpStrTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker37 = this.dtpStrTo;
		location = new System.Drawing.Point(133, 30);
		dateTimePicker37.Location = location;
		this.dtpStrTo.Name = "dtpStrTo";
		this.dtpStrTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker38 = this.dtpStrTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker38.Size = size;
		this.dtpStrTo.TabIndex = 0;
		this.dtpStrFrom.Checked = false;
		this.dtpStrFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpStrFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker39 = this.dtpStrFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker39.Location = location;
		this.dtpStrFrom.Name = "dtpStrFrom";
		this.dtpStrFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker40 = this.dtpStrFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker40.Size = size;
		this.dtpStrFrom.TabIndex = 0;
		this.chkDiscount.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox23 = this.chkDiscount;
		location = new System.Drawing.Point(8, 313);
		checkBox23.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox24 = this.chkDiscount;
		size = new System.Drawing.Size(68, 17);
		checkBox24.Size = size;
		this.chkDiscount.TabIndex = 52;
		this.chkDiscount.Text = "Discount";
		this.chkDiscount.UseVisualStyleBackColor = true;
		this.grpDiscount.Controls.Add(this.Label19);
		this.grpDiscount.Controls.Add(this.Label20);
		this.grpDiscount.Controls.Add(this.dtpDiscountTo);
		this.grpDiscount.Controls.Add(this.dtpDiscountFrom);
		this.grpDiscount.Enabled = false;
		System.Windows.Forms.GroupBox groupBox21 = this.grpDiscount;
		location = new System.Drawing.Point(1, 322);
		groupBox21.Location = location;
		this.grpDiscount.Name = "grpDiscount";
		System.Windows.Forms.GroupBox groupBox22 = this.grpDiscount;
		size = new System.Drawing.Size(250, 63);
		groupBox22.Size = size;
		this.grpDiscount.TabIndex = 51;
		this.grpDiscount.TabStop = false;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label19;
		location = new System.Drawing.Point(119, 30);
		label45.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label46 = this.Label19;
		size = new System.Drawing.Size(13, 13);
		label46.Size = size;
		this.Label19.TabIndex = 2;
		this.Label19.Text = "_";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label20;
		location = new System.Drawing.Point(7, 14);
		label47.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label48 = this.Label20;
		size = new System.Drawing.Size(75, 13);
		label48.Size = size;
		this.Label20.TabIndex = 1;
		this.Label20.Text = "Discount Date";
		this.dtpDiscountTo.Checked = false;
		this.dtpDiscountTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpDiscountTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker41 = this.dtpDiscountTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker41.Location = location;
		this.dtpDiscountTo.Name = "dtpDiscountTo";
		this.dtpDiscountTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker42 = this.dtpDiscountTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker42.Size = size;
		this.dtpDiscountTo.TabIndex = 0;
		this.dtpDiscountFrom.Checked = false;
		this.dtpDiscountFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpDiscountFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker43 = this.dtpDiscountFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker43.Location = location;
		this.dtpDiscountFrom.Name = "dtpDiscountFrom";
		this.dtpDiscountFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker44 = this.dtpDiscountFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker44.Size = size;
		this.dtpDiscountFrom.TabIndex = 0;
		this.chkCustomerOrder.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox25 = this.chkCustomerOrder;
		location = new System.Drawing.Point(267, 236);
		checkBox25.Location = location;
		this.chkCustomerOrder.Name = "chkCustomerOrder";
		System.Windows.Forms.CheckBox checkBox26 = this.chkCustomerOrder;
		size = new System.Drawing.Size(155, 17);
		checkBox26.Size = size;
		this.chkCustomerOrder.TabIndex = 50;
		this.chkCustomerOrder.Text = "Customer Order && Alteration";
		this.chkCustomerOrder.UseVisualStyleBackColor = true;
		this.grpCustomerOrder.Controls.Add(this.Label13);
		this.grpCustomerOrder.Controls.Add(this.Label14);
		this.grpCustomerOrder.Controls.Add(this.dtpCustomerOrderTo);
		this.grpCustomerOrder.Controls.Add(this.dtpCustomerOrderFrom);
		this.grpCustomerOrder.Enabled = false;
		System.Windows.Forms.GroupBox groupBox23 = this.grpCustomerOrder;
		location = new System.Drawing.Point(260, 246);
		groupBox23.Location = location;
		this.grpCustomerOrder.Name = "grpCustomerOrder";
		System.Windows.Forms.GroupBox groupBox24 = this.grpCustomerOrder;
		size = new System.Drawing.Size(247, 63);
		groupBox24.Size = size;
		this.grpCustomerOrder.TabIndex = 49;
		this.grpCustomerOrder.TabStop = false;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label13;
		location = new System.Drawing.Point(119, 30);
		label49.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label50 = this.Label13;
		size = new System.Drawing.Size(13, 13);
		label50.Size = size;
		this.Label13.TabIndex = 2;
		this.Label13.Text = "_";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label14;
		location = new System.Drawing.Point(7, 14);
		label51.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label52 = this.Label14;
		size = new System.Drawing.Size(108, 13);
		label52.Size = size;
		this.Label14.TabIndex = 1;
		this.Label14.Text = "Order/Alteration Date";
		this.dtpCustomerOrderTo.Checked = false;
		this.dtpCustomerOrderTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpCustomerOrderTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker45 = this.dtpCustomerOrderTo;
		location = new System.Drawing.Point(133, 31);
		dateTimePicker45.Location = location;
		this.dtpCustomerOrderTo.Name = "dtpCustomerOrderTo";
		this.dtpCustomerOrderTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker46 = this.dtpCustomerOrderTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker46.Size = size;
		this.dtpCustomerOrderTo.TabIndex = 0;
		this.dtpCustomerOrderFrom.Checked = false;
		this.dtpCustomerOrderFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpCustomerOrderFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker47 = this.dtpCustomerOrderFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker47.Location = location;
		this.dtpCustomerOrderFrom.Name = "dtpCustomerOrderFrom";
		this.dtpCustomerOrderFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker48 = this.dtpCustomerOrderFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker48.Size = size;
		this.dtpCustomerOrderFrom.TabIndex = 0;
		this.chkCustomerClaims.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox27 = this.chkCustomerClaims;
		location = new System.Drawing.Point(8, 236);
		checkBox27.Location = location;
		this.chkCustomerClaims.Name = "chkCustomerClaims";
		System.Windows.Forms.CheckBox checkBox28 = this.chkCustomerClaims;
		size = new System.Drawing.Size(103, 17);
		checkBox28.Size = size;
		this.chkCustomerClaims.TabIndex = 48;
		this.chkCustomerClaims.Text = "Customer Claims";
		this.chkCustomerClaims.UseVisualStyleBackColor = true;
		this.grpCustomerClaims.Controls.Add(this.Label15);
		this.grpCustomerClaims.Controls.Add(this.Label16);
		this.grpCustomerClaims.Controls.Add(this.dtpClaimTo);
		this.grpCustomerClaims.Controls.Add(this.dtpClaimFrom);
		this.grpCustomerClaims.Enabled = false;
		System.Windows.Forms.GroupBox groupBox25 = this.grpCustomerClaims;
		location = new System.Drawing.Point(1, 246);
		groupBox25.Location = location;
		this.grpCustomerClaims.Name = "grpCustomerClaims";
		System.Windows.Forms.GroupBox groupBox26 = this.grpCustomerClaims;
		size = new System.Drawing.Size(250, 63);
		groupBox26.Size = size;
		this.grpCustomerClaims.TabIndex = 47;
		this.grpCustomerClaims.TabStop = false;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label15;
		location = new System.Drawing.Point(119, 30);
		label53.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label54 = this.Label15;
		size = new System.Drawing.Size(13, 13);
		label54.Size = size;
		this.Label15.TabIndex = 2;
		this.Label15.Text = "_";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label16;
		location = new System.Drawing.Point(7, 14);
		label55.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label56 = this.Label16;
		size = new System.Drawing.Size(105, 13);
		label56.Size = size;
		this.Label16.TabIndex = 1;
		this.Label16.Text = "Customer Claim Date";
		this.dtpClaimTo.Checked = false;
		this.dtpClaimTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpClaimTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker49 = this.dtpClaimTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker49.Location = location;
		this.dtpClaimTo.Name = "dtpClaimTo";
		this.dtpClaimTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker50 = this.dtpClaimTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker50.Size = size;
		this.dtpClaimTo.TabIndex = 0;
		this.dtpClaimFrom.Checked = false;
		this.dtpClaimFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpClaimFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker51 = this.dtpClaimFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker51.Location = location;
		this.dtpClaimFrom.Name = "dtpClaimFrom";
		this.dtpClaimFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker52 = this.dtpClaimFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker52.Size = size;
		this.dtpClaimFrom.TabIndex = 0;
		this.chkPhysicalAudit.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox29 = this.chkPhysicalAudit;
		location = new System.Drawing.Point(267, 158);
		checkBox29.Location = location;
		this.chkPhysicalAudit.Name = "chkPhysicalAudit";
		System.Windows.Forms.CheckBox checkBox30 = this.chkPhysicalAudit;
		size = new System.Drawing.Size(92, 17);
		checkBox30.Size = size;
		this.chkPhysicalAudit.TabIndex = 46;
		this.chkPhysicalAudit.Text = "Physical Audit";
		this.chkPhysicalAudit.UseVisualStyleBackColor = true;
		this.grpAudit.Controls.Add(this.Label11);
		this.grpAudit.Controls.Add(this.Label12);
		this.grpAudit.Controls.Add(this.dtpAuditTo);
		this.grpAudit.Controls.Add(this.dtpAuditFrom);
		this.grpAudit.Enabled = false;
		System.Windows.Forms.GroupBox groupBox27 = this.grpAudit;
		location = new System.Drawing.Point(260, 167);
		groupBox27.Location = location;
		this.grpAudit.Name = "grpAudit";
		System.Windows.Forms.GroupBox groupBox28 = this.grpAudit;
		size = new System.Drawing.Size(247, 63);
		groupBox28.Size = size;
		this.grpAudit.TabIndex = 45;
		this.grpAudit.TabStop = false;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label11;
		location = new System.Drawing.Point(119, 30);
		label57.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label58 = this.Label11;
		size = new System.Drawing.Size(13, 13);
		label58.Size = size;
		this.Label11.TabIndex = 2;
		this.Label11.Text = "_";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label59 = this.Label12;
		location = new System.Drawing.Point(7, 14);
		label59.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label60 = this.Label12;
		size = new System.Drawing.Size(99, 13);
		label60.Size = size;
		this.Label12.TabIndex = 1;
		this.Label12.Text = "Physical Audit Date";
		this.dtpAuditTo.Checked = false;
		this.dtpAuditTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpAuditTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker53 = this.dtpAuditTo;
		location = new System.Drawing.Point(133, 30);
		dateTimePicker53.Location = location;
		this.dtpAuditTo.Name = "dtpAuditTo";
		this.dtpAuditTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker54 = this.dtpAuditTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker54.Size = size;
		this.dtpAuditTo.TabIndex = 0;
		this.dtpAuditFrom.Checked = false;
		this.dtpAuditFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpAuditFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker55 = this.dtpAuditFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker55.Location = location;
		this.dtpAuditFrom.Name = "dtpAuditFrom";
		this.dtpAuditFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker56 = this.dtpAuditFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker56.Size = size;
		this.dtpAuditFrom.TabIndex = 0;
		this.chkPurchaseOrders.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox31 = this.chkPurchaseOrders;
		location = new System.Drawing.Point(8, 157);
		checkBox31.Location = location;
		this.chkPurchaseOrders.Name = "chkPurchaseOrders";
		System.Windows.Forms.CheckBox checkBox32 = this.chkPurchaseOrders;
		size = new System.Drawing.Size(105, 17);
		checkBox32.Size = size;
		this.chkPurchaseOrders.TabIndex = 44;
		this.chkPurchaseOrders.Text = "Purchase Orders";
		this.chkPurchaseOrders.UseVisualStyleBackColor = true;
		this.grpPurchaseOrder.Controls.Add(this.Label9);
		this.grpPurchaseOrder.Controls.Add(this.Label10);
		this.grpPurchaseOrder.Controls.Add(this.dtpPurchaseOrderTo);
		this.grpPurchaseOrder.Controls.Add(this.dtpPurchaseOrderFrom);
		this.grpPurchaseOrder.Enabled = false;
		System.Windows.Forms.GroupBox groupBox29 = this.grpPurchaseOrder;
		location = new System.Drawing.Point(1, 167);
		groupBox29.Location = location;
		this.grpPurchaseOrder.Name = "grpPurchaseOrder";
		System.Windows.Forms.GroupBox groupBox30 = this.grpPurchaseOrder;
		size = new System.Drawing.Size(250, 63);
		groupBox30.Size = size;
		this.grpPurchaseOrder.TabIndex = 43;
		this.grpPurchaseOrder.TabStop = false;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label61 = this.Label9;
		location = new System.Drawing.Point(119, 30);
		label61.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label62 = this.Label9;
		size = new System.Drawing.Size(13, 13);
		label62.Size = size;
		this.Label9.TabIndex = 2;
		this.Label9.Text = "_";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label63 = this.Label10;
		location = new System.Drawing.Point(7, 14);
		label63.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label64 = this.Label10;
		size = new System.Drawing.Size(107, 13);
		label64.Size = size;
		this.Label10.TabIndex = 1;
		this.Label10.Text = "Purchase Order Date";
		this.dtpPurchaseOrderTo.Checked = false;
		this.dtpPurchaseOrderTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpPurchaseOrderTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker57 = this.dtpPurchaseOrderTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker57.Location = location;
		this.dtpPurchaseOrderTo.Name = "dtpPurchaseOrderTo";
		this.dtpPurchaseOrderTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker58 = this.dtpPurchaseOrderTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker58.Size = size;
		this.dtpPurchaseOrderTo.TabIndex = 0;
		this.dtpPurchaseOrderFrom.Checked = false;
		this.dtpPurchaseOrderFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpPurchaseOrderFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker59 = this.dtpPurchaseOrderFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker59.Location = location;
		this.dtpPurchaseOrderFrom.Name = "dtpPurchaseOrderFrom";
		this.dtpPurchaseOrderFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker60 = this.dtpPurchaseOrderFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker60.Size = size;
		this.dtpPurchaseOrderFrom.TabIndex = 0;
		this.chkPurchaseReturn.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox33 = this.chkPurchaseReturn;
		location = new System.Drawing.Point(267, 77);
		checkBox33.Location = location;
		this.chkPurchaseReturn.Name = "chkPurchaseReturn";
		System.Windows.Forms.CheckBox checkBox34 = this.chkPurchaseReturn;
		size = new System.Drawing.Size(106, 17);
		checkBox34.Size = size;
		this.chkPurchaseReturn.TabIndex = 42;
		this.chkPurchaseReturn.Text = "Purchase Return";
		this.chkPurchaseReturn.UseVisualStyleBackColor = true;
		this.grpPurchaseReturn.Controls.Add(this.Label7);
		this.grpPurchaseReturn.Controls.Add(this.Label8);
		this.grpPurchaseReturn.Controls.Add(this.dtpPurchaseReturnTo);
		this.grpPurchaseReturn.Controls.Add(this.dtpPurchaseReturnFrom);
		this.grpPurchaseReturn.Enabled = false;
		System.Windows.Forms.GroupBox groupBox31 = this.grpPurchaseReturn;
		location = new System.Drawing.Point(260, 90);
		groupBox31.Location = location;
		this.grpPurchaseReturn.Name = "grpPurchaseReturn";
		System.Windows.Forms.GroupBox groupBox32 = this.grpPurchaseReturn;
		size = new System.Drawing.Size(247, 63);
		groupBox32.Size = size;
		this.grpPurchaseReturn.TabIndex = 41;
		this.grpPurchaseReturn.TabStop = false;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label65 = this.Label7;
		location = new System.Drawing.Point(119, 30);
		label65.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label66 = this.Label7;
		size = new System.Drawing.Size(13, 13);
		label66.Size = size;
		this.Label7.TabIndex = 2;
		this.Label7.Text = "_";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label67 = this.Label8;
		location = new System.Drawing.Point(7, 14);
		label67.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label68 = this.Label8;
		size = new System.Drawing.Size(65, 13);
		label68.Size = size;
		this.Label8.TabIndex = 1;
		this.Label8.Text = "Return Date";
		this.dtpPurchaseReturnTo.Checked = false;
		this.dtpPurchaseReturnTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpPurchaseReturnTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker61 = this.dtpPurchaseReturnTo;
		location = new System.Drawing.Point(133, 31);
		dateTimePicker61.Location = location;
		this.dtpPurchaseReturnTo.Name = "dtpPurchaseReturnTo";
		this.dtpPurchaseReturnTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker62 = this.dtpPurchaseReturnTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker62.Size = size;
		this.dtpPurchaseReturnTo.TabIndex = 0;
		this.dtpPurchaseReturnFrom.Checked = false;
		this.dtpPurchaseReturnFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpPurchaseReturnFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker63 = this.dtpPurchaseReturnFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker63.Location = location;
		this.dtpPurchaseReturnFrom.Name = "dtpPurchaseReturnFrom";
		this.dtpPurchaseReturnFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker64 = this.dtpPurchaseReturnFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker64.Size = size;
		this.dtpPurchaseReturnFrom.TabIndex = 0;
		this.chkPurchase.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox35 = this.chkPurchase;
		location = new System.Drawing.Point(8, 77);
		checkBox35.Location = location;
		this.chkPurchase.Name = "chkPurchase";
		System.Windows.Forms.CheckBox checkBox36 = this.chkPurchase;
		size = new System.Drawing.Size(71, 17);
		checkBox36.Size = size;
		this.chkPurchase.TabIndex = 40;
		this.chkPurchase.Text = "Purchase";
		this.chkPurchase.UseVisualStyleBackColor = true;
		this.grpPurchase.Controls.Add(this.Label5);
		this.grpPurchase.Controls.Add(this.Label6);
		this.grpPurchase.Controls.Add(this.dtpPurchaseTo);
		this.grpPurchase.Controls.Add(this.dtpPurchaseFrom);
		this.grpPurchase.Enabled = false;
		System.Windows.Forms.GroupBox groupBox33 = this.grpPurchase;
		location = new System.Drawing.Point(1, 90);
		groupBox33.Location = location;
		this.grpPurchase.Name = "grpPurchase";
		System.Windows.Forms.GroupBox groupBox34 = this.grpPurchase;
		size = new System.Drawing.Size(250, 63);
		groupBox34.Size = size;
		this.grpPurchase.TabIndex = 38;
		this.grpPurchase.TabStop = false;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label69 = this.Label5;
		location = new System.Drawing.Point(119, 30);
		label69.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label70 = this.Label5;
		size = new System.Drawing.Size(13, 13);
		label70.Size = size;
		this.Label5.TabIndex = 2;
		this.Label5.Text = "_";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label71 = this.Label6;
		location = new System.Drawing.Point(7, 14);
		label71.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label72 = this.Label6;
		size = new System.Drawing.Size(78, 13);
		label72.Size = size;
		this.Label6.TabIndex = 1;
		this.Label6.Text = "Purchase Date";
		this.dtpPurchaseTo.Checked = false;
		this.dtpPurchaseTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpPurchaseTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker65 = this.dtpPurchaseTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker65.Location = location;
		this.dtpPurchaseTo.Name = "dtpPurchaseTo";
		this.dtpPurchaseTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker66 = this.dtpPurchaseTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker66.Size = size;
		this.dtpPurchaseTo.TabIndex = 0;
		this.dtpPurchaseFrom.Checked = false;
		this.dtpPurchaseFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpPurchaseFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker67 = this.dtpPurchaseFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker67.Location = location;
		this.dtpPurchaseFrom.Name = "dtpPurchaseFrom";
		this.dtpPurchaseFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker68 = this.dtpPurchaseFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker68.Size = size;
		this.dtpPurchaseFrom.TabIndex = 0;
		this.chkSales.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox37 = this.chkSales;
		location = new System.Drawing.Point(264, 3);
		checkBox37.Location = location;
		this.chkSales.Name = "chkSales";
		System.Windows.Forms.CheckBox checkBox38 = this.chkSales;
		size = new System.Drawing.Size(91, 17);
		checkBox38.Size = size;
		this.chkSales.TabIndex = 36;
		this.chkSales.Text = "Sale && Return";
		this.chkSales.UseVisualStyleBackColor = true;
		this.grpSales.Controls.Add(this.Label3);
		this.grpSales.Controls.Add(this.Label4);
		this.grpSales.Controls.Add(this.dtpSalesTo);
		this.grpSales.Controls.Add(this.dtpSalesFrom);
		this.grpSales.Enabled = false;
		System.Windows.Forms.GroupBox groupBox35 = this.grpSales;
		location = new System.Drawing.Point(257, 13);
		groupBox35.Location = location;
		this.grpSales.Name = "grpSales";
		System.Windows.Forms.GroupBox groupBox36 = this.grpSales;
		size = new System.Drawing.Size(250, 63);
		groupBox36.Size = size;
		this.grpSales.TabIndex = 35;
		this.grpSales.TabStop = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label73 = this.Label3;
		location = new System.Drawing.Point(119, 30);
		label73.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label74 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label74.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "_";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label75 = this.Label4;
		location = new System.Drawing.Point(7, 14);
		label75.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label76 = this.Label4;
		size = new System.Drawing.Size(54, 13);
		label76.Size = size;
		this.Label4.TabIndex = 1;
		this.Label4.Text = "Sale Date";
		this.dtpSalesTo.Checked = false;
		this.dtpSalesTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpSalesTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker69 = this.dtpSalesTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker69.Location = location;
		this.dtpSalesTo.Name = "dtpSalesTo";
		this.dtpSalesTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker70 = this.dtpSalesTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker70.Size = size;
		this.dtpSalesTo.TabIndex = 0;
		this.dtpSalesFrom.Checked = false;
		this.dtpSalesFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpSalesFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker71 = this.dtpSalesFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker71.Location = location;
		this.dtpSalesFrom.Name = "dtpSalesFrom";
		this.dtpSalesFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker72 = this.dtpSalesFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker72.Size = size;
		this.dtpSalesFrom.TabIndex = 0;
		this.grpProducts.Controls.Add(this.Label2);
		this.grpProducts.Controls.Add(this.Label1);
		this.grpProducts.Controls.Add(this.dtpProductTo);
		this.grpProducts.Controls.Add(this.dtpProductFrom);
		System.Windows.Forms.GroupBox groupBox37 = this.grpProducts;
		location = new System.Drawing.Point(1, 12);
		groupBox37.Location = location;
		this.grpProducts.Name = "grpProducts";
		System.Windows.Forms.GroupBox groupBox38 = this.grpProducts;
		size = new System.Drawing.Size(250, 63);
		groupBox38.Size = size;
		this.grpProducts.TabIndex = 34;
		this.grpProducts.TabStop = false;
		this.grpProducts.Text = "Products";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label77 = this.Label2;
		location = new System.Drawing.Point(119, 30);
		label77.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label78 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label78.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "_";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label79 = this.Label1;
		location = new System.Drawing.Point(7, 14);
		label79.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label80 = this.Label1;
		size = new System.Drawing.Size(72, 13);
		label80.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "Creation Date";
		this.dtpProductTo.Checked = false;
		this.dtpProductTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpProductTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker73 = this.dtpProductTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker73.Location = location;
		this.dtpProductTo.Name = "dtpProductTo";
		this.dtpProductTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker74 = this.dtpProductTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker74.Size = size;
		this.dtpProductTo.TabIndex = 0;
		this.dtpProductFrom.Checked = false;
		this.dtpProductFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpProductFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker75 = this.dtpProductFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker75.Location = location;
		this.dtpProductFrom.Name = "dtpProductFrom";
		this.dtpProductFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker76 = this.dtpProductFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker76.Size = size;
		this.dtpProductFrom.TabIndex = 0;
		this.TabPage2.Controls.Add(this.grdAllRecords);
		this.TabPage2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		margin = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = margin;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(771, 534);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "DataTables";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.ColumnAutoResize = true;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 38);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.PreviewRowFormatStyle.FontItalic = Janus.Windows.GridEX.TriState.True;
		this.grdAllRecords.PreviewRowFormatStyle.ForeColor = System.Drawing.Color.Red;
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(759, 490);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 41;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(0, 6);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(768, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 42;
		this.UiCtrlGridBar1.TabStop = false;
		this.chkWarehouseTransfer.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox39 = this.chkWarehouseTransfer;
		location = new System.Drawing.Point(213, 633);
		checkBox39.Location = location;
		this.chkWarehouseTransfer.Name = "chkWarehouseTransfer";
		System.Windows.Forms.CheckBox checkBox40 = this.chkWarehouseTransfer;
		size = new System.Drawing.Size(123, 17);
		checkBox40.Size = size;
		this.chkWarehouseTransfer.TabIndex = 69;
		this.chkWarehouseTransfer.Text = "Warehouse Transfer";
		this.chkWarehouseTransfer.UseVisualStyleBackColor = true;
		this.chkWarehouseTransfer.Visible = false;
		this.grpWarehouseTransfer.Controls.Add(this.Label33);
		this.grpWarehouseTransfer.Controls.Add(this.Label34);
		this.grpWarehouseTransfer.Controls.Add(this.dtpWarehouseTo);
		this.grpWarehouseTransfer.Controls.Add(this.dtpWarehouseFrom);
		this.grpWarehouseTransfer.Enabled = false;
		System.Windows.Forms.GroupBox groupBox39 = this.grpWarehouseTransfer;
		location = new System.Drawing.Point(203, 643);
		groupBox39.Location = location;
		this.grpWarehouseTransfer.Name = "grpWarehouseTransfer";
		System.Windows.Forms.GroupBox groupBox40 = this.grpWarehouseTransfer;
		size = new System.Drawing.Size(250, 63);
		groupBox40.Size = size;
		this.grpWarehouseTransfer.TabIndex = 64;
		this.grpWarehouseTransfer.TabStop = false;
		this.grpWarehouseTransfer.Visible = false;
		this.Label33.AutoSize = true;
		System.Windows.Forms.Label label81 = this.Label33;
		location = new System.Drawing.Point(119, 30);
		label81.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label82 = this.Label33;
		size = new System.Drawing.Size(13, 13);
		label82.Size = size;
		this.Label33.TabIndex = 2;
		this.Label33.Text = "_";
		this.Label34.AutoSize = true;
		System.Windows.Forms.Label label83 = this.Label34;
		location = new System.Drawing.Point(7, 14);
		label83.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label84 = this.Label34;
		size = new System.Drawing.Size(72, 13);
		label84.Size = size;
		this.Label34.TabIndex = 1;
		this.Label34.Text = "Transfer Date";
		this.dtpWarehouseTo.Checked = false;
		this.dtpWarehouseTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpWarehouseTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker77 = this.dtpWarehouseTo;
		location = new System.Drawing.Point(136, 31);
		dateTimePicker77.Location = location;
		this.dtpWarehouseTo.Name = "dtpWarehouseTo";
		this.dtpWarehouseTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker78 = this.dtpWarehouseTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker78.Size = size;
		this.dtpWarehouseTo.TabIndex = 0;
		this.dtpWarehouseFrom.Checked = false;
		this.dtpWarehouseFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpWarehouseFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker79 = this.dtpWarehouseFrom;
		location = new System.Drawing.Point(7, 31);
		dateTimePicker79.Location = location;
		this.dtpWarehouseFrom.Name = "dtpWarehouseFrom";
		this.dtpWarehouseFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker80 = this.dtpWarehouseFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker80.Size = size;
		this.dtpWarehouseFrom.TabIndex = 0;
		this.lstShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShops.BackColor = System.Drawing.Color.Transparent;
		this.lstShops.disableWhenChecked = false;
		this.lstShops.HeadingLabelName = null;
		this.lstShops.HeadingText = "Shops Info";
		Candela.uiListControl obj = this.lstShops;
		location = new System.Drawing.Point(787, 27);
		obj.Location = location;
		this.lstShops.Name = "lstShops";
		this.lstShops.OnlyActiveShops = true;
		this.lstShops.ShopOwnerID = null;
		this.lstShops.ShowAddNewButton = false;
		this.lstShops.ShowFilterButton = true;
		this.lstShops.ShowInverse = true;
		this.lstShops.ShowMagnifierButton = false;
		this.lstShops.ShowNoCheck = false;
		this.lstShops.ShowResetAllButton = false;
		this.lstShops.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShops;
		size = new System.Drawing.Size(234, 478);
		obj2.Size = size;
		this.lstShops.TabIndex = 57;
		this.lstShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		System.Windows.Forms.Button button21 = this.btnCreate;
		location = new System.Drawing.Point(787, 514);
		button21.Location = location;
		this.btnCreate.Name = "btnCreate";
		System.Windows.Forms.Button button22 = this.btnCreate;
		size = new System.Drawing.Size(227, 41);
		button22.Size = size;
		this.btnCreate.TabIndex = 56;
		this.btnCreate.Text = "Create";
		this.btnCreate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnCreateFile;
		location = new System.Drawing.Point(787, 514);
		button23.Location = location;
		this.btnCreateFile.Name = "btnCreateFile";
		System.Windows.Forms.Button button24 = this.btnCreateFile;
		size = new System.Drawing.Size(245, 45);
		button24.Size = size;
		this.btnCreateFile.TabIndex = 58;
		this.btnCreateFile.Text = "Create File";
		this.btnCreateFile.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 742);
		this.ClientSize = size;
		this.Controls.Add(this.btnCreateFile);
		this.Controls.Add(this.lstShops);
		this.Controls.Add(this.btnCreate);
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.grpWarehouseTransfer);
		this.Controls.Add(this.chkWarehouseTransfer);
		this.KeyPreview = true;
		this.Name = "frmPartialSchema";
		this.Text = "Schema Snapshot";
		this.Panel1.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GrpDataLog.ResumeLayout(false);
		this.GrpDataLog.PerformLayout();
		this.grpShopStockAudit.ResumeLayout(false);
		this.grpShopStockAudit.PerformLayout();
		this.grpDispatchOrder.ResumeLayout(false);
		this.grpDispatchOrder.PerformLayout();
		this.grpAdvanceOrder.ResumeLayout(false);
		this.grpAdvanceOrder.PerformLayout();
		this.grpAccountingTransaction.ResumeLayout(false);
		this.grpAccountingTransaction.PerformLayout();
		this.grpGL.ResumeLayout(false);
		this.grpGL.PerformLayout();
		this.grpShopClosing.ResumeLayout(false);
		this.grpShopClosing.PerformLayout();
		this.grpSQLLog.ResumeLayout(false);
		this.grpSQLLog.PerformLayout();
		this.grpStr.ResumeLayout(false);
		this.grpStr.PerformLayout();
		this.grpDiscount.ResumeLayout(false);
		this.grpDiscount.PerformLayout();
		this.grpCustomerOrder.ResumeLayout(false);
		this.grpCustomerOrder.PerformLayout();
		this.grpCustomerClaims.ResumeLayout(false);
		this.grpCustomerClaims.PerformLayout();
		this.grpAudit.ResumeLayout(false);
		this.grpAudit.PerformLayout();
		this.grpPurchaseOrder.ResumeLayout(false);
		this.grpPurchaseOrder.PerformLayout();
		this.grpPurchaseReturn.ResumeLayout(false);
		this.grpPurchaseReturn.PerformLayout();
		this.grpPurchase.ResumeLayout(false);
		this.grpPurchase.PerformLayout();
		this.grpSales.ResumeLayout(false);
		this.grpSales.PerformLayout();
		this.grpProducts.ResumeLayout(false);
		this.grpProducts.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.grpWarehouseTransfer.ResumeLayout(false);
		this.grpWarehouseTransfer.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmPartialSchema_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmPartialSchema_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void frmPartialSchema_Leave(object sender, EventArgs e)
	{
	}

	private void frmPartialSchema_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("MemberClubPointSystemAvailable"), out IsLoyaltyClubON);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			lstShops.ConfigureControl();
			lstShops.Visible = true;
			btnCreate.Visible = true;
			btnCreateFile.Visible = false;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkSales_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			string name = checkBox.Name;
			if (Operators.CompareString(name, chkSales.Name, TextCompare: false) == 0)
			{
				dtpSalesFrom.Checked = chkSales.Checked;
				dtpSalesTo.Checked = chkSales.Checked;
				grpSales.Enabled = chkSales.Checked;
			}
			else if (Operators.CompareString(name, chkPurchase.Name, TextCompare: false) == 0)
			{
				dtpPurchaseFrom.Checked = chkPurchase.Checked;
				dtpPurchaseTo.Checked = chkPurchase.Checked;
				grpPurchase.Enabled = chkPurchase.Checked;
			}
			else if (Operators.CompareString(name, chkPurchaseReturn.Name, TextCompare: false) == 0)
			{
				dtpPurchaseReturnFrom.Checked = chkPurchaseReturn.Checked;
				dtpPurchaseReturnTo.Checked = chkPurchaseReturn.Checked;
				grpPurchaseReturn.Enabled = chkPurchaseReturn.Checked;
			}
			else if (Operators.CompareString(name, chkPurchaseOrders.Name, TextCompare: false) == 0)
			{
				dtpPurchaseOrderFrom.Checked = chkPurchaseOrders.Checked;
				dtpPurchaseOrderTo.Checked = chkPurchaseOrders.Checked;
				grpPurchaseOrder.Enabled = chkPurchaseOrders.Checked;
			}
			else if (Operators.CompareString(name, chkPhysicalAudit.Name, TextCompare: false) == 0)
			{
				dtpAuditFrom.Checked = chkPhysicalAudit.Checked;
				dtpAuditTo.Checked = chkPhysicalAudit.Checked;
				grpAudit.Enabled = chkPhysicalAudit.Checked;
			}
			else if (Operators.CompareString(name, chkCustomerClaims.Name, TextCompare: false) == 0)
			{
				dtpClaimFrom.Checked = chkCustomerClaims.Checked;
				dtpClaimTo.Checked = chkCustomerClaims.Checked;
				grpCustomerClaims.Enabled = chkCustomerClaims.Checked;
			}
			else if (Operators.CompareString(name, chkCustomerOrder.Name, TextCompare: false) == 0)
			{
				dtpCustomerOrderFrom.Checked = chkCustomerOrder.Checked;
				dtpCustomerOrderTo.Checked = chkCustomerOrder.Checked;
				grpCustomerOrder.Enabled = chkCustomerOrder.Checked;
			}
			else if (Operators.CompareString(name, chkDiscount.Name, TextCompare: false) == 0)
			{
				dtpDiscountFrom.Checked = chkDiscount.Checked;
				dtpDiscountTo.Checked = chkDiscount.Checked;
				grpDiscount.Enabled = chkDiscount.Checked;
			}
			else if (Operators.CompareString(name, chkStr.Name, TextCompare: false) == 0)
			{
				dtpStrFrom.Checked = chkStr.Checked;
				dtpStrTo.Checked = chkStr.Checked;
				grpStr.Enabled = chkStr.Checked;
			}
			else if (Operators.CompareString(name, chkSQLLog.Name, TextCompare: false) == 0)
			{
				grpSQLLog.Enabled = chkSQLLog.Checked;
			}
			else if (Operators.CompareString(name, chkShopClosing.Name, TextCompare: false) == 0)
			{
				dtpShopClosingFrom.Checked = chkShopClosing.Checked;
				dtpShopClosingTo.Checked = chkShopClosing.Checked;
				grpShopClosing.Enabled = chkShopClosing.Checked;
			}
			else if (Operators.CompareString(name, chkGL.Name, TextCompare: false) == 0)
			{
				if (!chkGL.Checked)
				{
					chkGLSQLLog.Checked = false;
				}
				dtpVoucherDateFrom.Checked = chkGL.Checked;
				dtpVoucherDateTo.Checked = chkGL.Checked;
				grpGL.Enabled = chkGL.Checked;
			}
			else if (Operators.CompareString(name, chkGLSQLLog.Name, TextCompare: false) == 0)
			{
				dtpGLLogDateTo.Checked = chkGLSQLLog.Checked;
				dtpGLLogFrom.Checked = chkGLSQLLog.Checked;
				dtpGLLogDateTo.Enabled = chkGLSQLLog.Checked;
				dtpGLLogFrom.Enabled = chkGLSQLLog.Checked;
			}
			else if (Operators.CompareString(name, chkAccountingTransaction.Name, TextCompare: false) == 0)
			{
				dtpAccountingFrom.Checked = chkAccountingTransaction.Checked;
				dtpAccountingTo.Checked = chkAccountingTransaction.Checked;
				grpAccountingTransaction.Enabled = chkAccountingTransaction.Checked;
			}
			else if (Operators.CompareString(name, chkAdvanceOrder.Name, TextCompare: false) == 0)
			{
				dtpAdvanceOrderFrom.Checked = chkAdvanceOrder.Checked;
				dtpAdvanceOrderTo.Checked = chkAdvanceOrder.Checked;
				grpAdvanceOrder.Enabled = chkAdvanceOrder.Checked;
			}
			else if (Operators.CompareString(name, chkDispatchOrder.Name, TextCompare: false) == 0)
			{
				dtpDispatchFrom.Checked = chkDispatchOrder.Checked;
				dtpDispatchTo.Checked = chkDispatchOrder.Checked;
				grpDispatchOrder.Enabled = chkDispatchOrder.Checked;
			}
			else if (Operators.CompareString(name, chkWarehouseTransfer.Name, TextCompare: false) == 0)
			{
				grpWarehouseTransfer.Enabled = chkWarehouseTransfer.Checked;
			}
			else if (Operators.CompareString(name, chkShopStockAudit.Name, TextCompare: false) == 0)
			{
				grpShopStockAudit.Enabled = chkShopStockAudit.Checked;
			}
			else if (Operators.CompareString(name, ChkDataLog.Name, TextCompare: false) == 0)
			{
				DtpDataLogeFrom.Checked = ChkDataLog.Checked;
				DtpDataLogTo.Checked = ChkDataLog.Checked;
				GrpDataLog.Enabled = ChkDataLog.Checked;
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
		Close();
	}

	private void frmDefArea_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				Close();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Schema Snapshot");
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

	private void txtBatchFrom_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar != '\b' && !Regex.IsMatch(Conversions.ToString(e.KeyChar), "^\\d$"))
			{
				e.Handled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (TabControl1.SelectedTab == TabPage2)
		{
			if (grdAllRecords.RowCount <= 0)
			{
				FillTable();
			}
			UiCtrlGridBar1.txtGridTitle.Text = "Schema SnapShot Tables";
			btnCreate.Visible = false;
			btnCreateFile.Visible = true;
			lstShops.Visible = false;
		}
		else
		{
			btnCreateFile.Visible = false;
			btnCreate.Visible = true;
			lstShops.Visible = true;
		}
	}

	public void FillTable()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Select name AS [Tables],'' AS [Record Count] from sys.tables order by name ");
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			Application.DoEvents();
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			applygridsetting();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void applygridsetting()
	{
		grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
		grdAllRecords.RootTable.AllowEdit = InheritableBoolean.True;
		grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
		grdAllRecords.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
		grdAllRecords.RootTable.TotalRow = InheritableBoolean.False;
	}

	private void btnCreateFile_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = 0;
				int num2 = 0;
				int num3 = 1;
				if (strfiledata == null)
				{
					strfiledata = new StringBuilder();
				}
				string text = "SnapShot File";
				if (!Directory.Exists(Application.StartupPath + "\\SnapShot Files"))
				{
					Directory.CreateDirectory(Application.StartupPath + "\\SnapShot Files");
				}
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				Application.DoEvents();
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				StreamWriter streamWriter = default(StreamWriter);
				foreach (DataRow row in dataTable.Rows)
				{
					if (Operators.CompareString(row[1].ToString(), "", TextCompare: false) == 0)
					{
						continue;
					}
					string strSql = "exec InsertGenerator_SchemaSnapshot " + row[0].ToString() + ", " + row[1].ToString() + "";
					DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql);
					foreach (DataRow row2 in dataTable2.Rows)
					{
						strfiledata.AppendLine(row2[0].ToString());
						num++;
						if (num == 5000)
						{
							if (!File.Exists("\\SnapShot Files\\" + text + Conversions.ToString(num3) + ".sql"))
							{
								streamWriter = new StreamWriter(Application.StartupPath + "\\SnapShot Files\\" + text + Conversions.ToString(num3) + ".sql");
								num2 = 1;
							}
							else
							{
								streamWriter.Write("");
							}
							streamWriter.Write(strfiledata.ToString());
							streamWriter.AutoFlush = true;
							streamWriter.Close();
							num3++;
							num = 0;
							strfiledata = null;
							strfiledata = new StringBuilder();
						}
					}
				}
				if ((num > 0) & (num <= 5000))
				{
					if (!File.Exists("\\SnapShot Files\\" + text + Conversions.ToString(num3) + ".sql"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\SnapShot Files\\" + text + Conversions.ToString(num3) + ".sql");
						num2 = 1;
					}
					else
					{
						streamWriter.Write("");
					}
					streamWriter.Write(strfiledata.ToString());
					streamWriter.AutoFlush = true;
					streamWriter.Close();
					strfiledata = null;
				}
				if (num2 > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSnapShotFilesCreated"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSnapShotFilesNotCreated"));
				}
				ModUtlGlobalFunctions.EndProgressBar(this);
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
				strfiledata = null;
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (e.Column.Index == grdAllRecords.RootTable.Columns[1].Index && e.Value.ToString().Length > 0 && (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)) | e.Value.ToString().Contains(",") | e.Value.ToString().Contains(".")))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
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

	public void CreateDb()
	{
		checked
		{
			try
			{
				strSQL.AppendLine(" if db_id('schemasnapshot') is not null alter database SchemaSnapshot set single_user with rollback immediate");
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
				Application.DoEvents();
				strSQL = new StringBuilder();
				strSQL.AppendLine(" IF  EXISTS ( ");
				strSQL.AppendLine("             Select name ");
				strSQL.AppendLine(" FROM sys.databases ");
				strSQL.AppendLine(" WHERE Name = N'SchemaSnapshot' ");
				strSQL.AppendLine(" ) ");
				strSQL.AppendLine(" Begin ");
				strSQL.AppendLine(" DECLARE @DatabaseName nvarchar(50) ");
				strSQL.AppendLine(" SET @DatabaseName = 'SchemaSnapShot' ");
				strSQL.AppendLine(" DECLARE @SQL varchar(max) ");
				strSQL.AppendLine(" SET @SQL = '' ");
				strSQL.AppendLine(" SELECT @SQL = @SQL + 'Kill ' + Convert(varchar, SPId) + ';' ");
				strSQL.AppendLine(" FROM MASTER..SysProcesses ");
				strSQL.AppendLine(" WHERE DBId = DB_ID(@DatabaseName) AND SPId <> @@SPId ");
				strSQL.AppendLine(" EXEC(@SQL) ");
				strSQL.AppendLine(" DROP DATABASE SchemaSnapshot ");
				strSQL.AppendLine(" END ");
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				frmPrgBar.lblStatus.Text = "Creating database\"SchemaSnapshot\"";
				strSQL = new StringBuilder();
				strSQL.AppendLine("CREATE DATABASE SchemaSnapshot");
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				frmPrgBar.PBMain.Value++;
				con = new SqlConnection(SQLHelper.CON_STR);
				bilder.DataSource = con.DataSource;
				bilder.InitialCatalog = "SchemaSnapshot";
				string text = ConfigurationManager.AppSettings["StrUserName"];
				string text2 = ConfigurationManager.AppSettings["StrPassword"];
				if (!text.Contains("sa"))
				{
					text = global::Utility.Utility.SymmetricEncryption.Decrypt(text, "f");
				}
				if (!text2.Contains("lumensoft"))
				{
					text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(text2, "f");
				}
				bilder.UserID = text;
				bilder.Password = text2;
				DestinationConnection = new SqlConnection(bilder.ToString());
				bulkcopier = new SqlBulkCopy(DestinationConnection);
				DestinationConnection.Open();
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

	public int GetTotalTablesCount()
	{
		int result = default(int);
		try
		{
			DataRow dataRow = new DALReports().ReturnDataRow("select count(name) from sys.objects where Type in ('U')");
			if (dataRow != null)
			{
				result = Conversions.ToInteger(dataRow[0]);
				return result;
			}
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

	public void CreateDBSchema()
	{
		checked
		{
			try
			{
				frmPrgBar.PBMain.Maximum += 50;
				frmPrgBar.PB.Maximum += 100;
				DataTable dataTable = new DALReports().GetDataTable("select name from sys.objects where Type in ('U')");
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Creating ", dataTable.Rows[num2][0]), ""));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("select * into SchemaSnapShot.dbo.", dataTable.Rows[num2][0]), " from "), dataTable.Rows[num2][0]), " where 1=2 ")), null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
					num2++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblGLVoucher";
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "ALTER TABLE SchemaSnapShot.dbo.tblGLVoucher ADD CONSTRAINT DF_Temp_Voucher_ID DEFAULT 0 FOR Temp_voucher_id ", null);
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
					ProjectData.ClearProjectError();
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblGLVoucher";
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "ALTER TABLE SchemaSnapShot.dbo.tblGLVoucher ADD CONSTRAINT DF_Shop_ID DEFAULT 0 FOR Shop_id ", null);
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
					ProjectData.ClearProjectError();
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblGLVoucherDetail";
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "ALTER TABLE SchemaSnapShot.dbo.tblGLVoucherDetail ADD CONSTRAINT DF_Detail_Shop_ID DEFAULT 0 FOR Shop_id ", null);
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void AddCandelaConfigTableData()
	{
		checked
		{
			try
			{
				frmPrgBar.PB.Value = 0;
				frmPrgBar.lblMain.Text = "Copying tblDefDiscountShops";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				frmPrgBar.lblStatus.Text = "Copying tblDefDiscountShops";
				DataRow dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDiscountShops') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefDiscountShops on insert into schemasnapshot.dbo.tblDefDiscountShops (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDiscountShops set identity_insert schemasnapshot.dbo.tblDefDiscountShops off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tbldefTaxCodes";
				frmPrgBar.lblStatus.Text = "Copying tbldefTaxCodes";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefTaxCodes') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldefTaxCodes on insert into schemasnapshot.dbo.tbldefTaxCodes (", dataRow[0]), ") select "), dataRow[0]), " from tbldefTaxCodes set identity_insert schemasnapshot.dbo.tbldefTaxCodes off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblSaleOrderCustomFieldsDetail";
				frmPrgBar.lblStatus.Text = "Copying tblSaleOrderCustomFieldsDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSaleOrderCustomFieldsDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSaleOrderCustomFieldsDetail on insert into schemasnapshot.dbo.tblSaleOrderCustomFieldsDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblSaleOrderCustomFieldsDetail set identity_insert schemasnapshot.dbo.tblSaleOrderCustomFieldsDetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tbldefGroupPolicy";
				frmPrgBar.lblStatus.Text = "Copying tbldefGroupPolicy";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefGroupPolicy') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldefGroupPolicy on insert into schemasnapshot.dbo.tbldefGroupPolicy (", dataRow[0]), ") select "), dataRow[0]), " from tbldefGroupPolicy set identity_insert schemasnapshot.dbo.tbldefGroupPolicy off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tbldefGroupPolicyDetail";
				frmPrgBar.lblStatus.Text = "Copying tbldefGroupPolicyDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefGroupPolicyDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldefGroupPolicyDetail on insert into schemasnapshot.dbo.tbldefGroupPolicyDetail (", dataRow[0]), ") select "), dataRow[0]), " from tbldefGroupPolicyDetail set identity_insert schemasnapshot.dbo.tbldefGroupPolicyDetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefBirthdayPolicy";
				frmPrgBar.lblStatus.Text = "Copying tblDefBirthdayPolicy";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefBirthdayPolicy') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefBirthdayPolicy on insert into schemasnapshot.dbo.tblDefBirthdayPolicy (", dataRow[0]), ") select "), dataRow[0]), " from tblDefBirthdayPolicy set identity_insert schemasnapshot.dbo.tblDefBirthdayPolicy off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						ModUtlGlobalFunctions.ShowErrorMessage(ex12.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefDiscountCustomerType";
				frmPrgBar.lblStatus.Text = "Copying tblDefDiscountCustomerType";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDiscountCustomerType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefDiscountCustomerType on insert into schemasnapshot.dbo.tblDefDiscountCustomerType (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDiscountCustomerType set identity_insert schemasnapshot.dbo.tblDefDiscountCustomerType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex13)
					{
						ProjectData.SetProjectError(ex13);
						Exception ex14 = ex13;
						ModUtlGlobalFunctions.ShowErrorMessage(ex14.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmembercomplaintstatus";
				frmPrgBar.lblStatus.Text = "Copying tblmembercomplaintstatus";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmembercomplaintstatus') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmembercomplaintstatus on insert into schemasnapshot.dbo.tblmembercomplaintstatus (", dataRow[0]), ") select "), dataRow[0]), " from tblmembercomplaintstatus set identity_insert schemasnapshot.dbo.tblmembercomplaintstatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex15)
					{
						ProjectData.SetProjectError(ex15);
						Exception ex16 = ex15;
						ModUtlGlobalFunctions.ShowErrorMessage(ex16.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblMemberCardStatus";
				frmPrgBar.lblStatus.Text = "Copying tblMemberCardStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberCardStatus') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblMemberCardStatus on insert into schemasnapshot.dbo.tblMemberCardStatus (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberCardStatus set identity_insert schemasnapshot.dbo.tblMemberCardStatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex17)
					{
						ProjectData.SetProjectError(ex17);
						Exception ex18 = ex17;
						ModUtlGlobalFunctions.ShowErrorMessage(ex18.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefLoyaltyClubPromoPoints";
				frmPrgBar.lblStatus.Text = "Copying tblDefLoyaltyClubPromoPoints";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefLoyaltyClubPromoPoints') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefLoyaltyClubPromoPoints on insert into schemasnapshot.dbo.tblDefLoyaltyClubPromoPoints (", dataRow[0]), ") select "), dataRow[0]), " from tblDefLoyaltyClubPromoPoints set identity_insert schemasnapshot.dbo.tblDefLoyaltyClubPromoPoints off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex19)
					{
						ProjectData.SetProjectError(ex19);
						Exception ex20 = ex19;
						ModUtlGlobalFunctions.ShowErrorMessage(ex20.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefLoyaltyClubThershold";
				frmPrgBar.lblStatus.Text = "Copying tblDefLoyaltyClubThershold";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefLoyaltyClubThershold') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefLoyaltyClubThershold on insert into schemasnapshot.dbo.tblDefLoyaltyClubThershold (", dataRow[0]), ") select "), dataRow[0]), " from tblDefLoyaltyClubThershold set identity_insert schemasnapshot.dbo.tblDefLoyaltyClubThershold off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex21)
					{
						ProjectData.SetProjectError(ex21);
						Exception ex22 = ex21;
						ModUtlGlobalFunctions.ShowErrorMessage(ex22.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblMemberTransType";
				frmPrgBar.lblStatus.Text = "Copying tblMemberTransType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberTransType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblMemberTransType on insert into schemasnapshot.dbo.tblMemberTransType (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberTransType set identity_insert schemasnapshot.dbo.tblMemberTransType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex23)
					{
						ProjectData.SetProjectError(ex23);
						Exception ex24 = ex23;
						ModUtlGlobalFunctions.ShowErrorMessage(ex24.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblShopServerInfo";
				frmPrgBar.lblStatus.Text = "Copying tblShopServerInfo";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopServerInfo') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblShopServerInfo on insert into schemasnapshot.dbo.tblShopServerInfo (", dataRow[0]), ") select "), dataRow[0]), " from tblShopServerInfo set identity_insert schemasnapshot.dbo.tblShopServerInfo off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex25)
					{
						ProjectData.SetProjectError(ex25);
						Exception ex26 = ex25;
						ModUtlGlobalFunctions.ShowErrorMessage(ex26.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblofflinePOSinfo";
				frmPrgBar.lblStatus.Text = "Copying tblofflinePOSinfo";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblofflinePOSinfo') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into schemasnapshot.dbo.tblofflinePOSinfo (", dataRow[0]), ") select "), dataRow[0]), " from tblofflinePOSinfo ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex27)
					{
						ProjectData.SetProjectError(ex27);
						Exception ex28 = ex27;
						ModUtlGlobalFunctions.ShowErrorMessage(ex28.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblTemplateProductBarcode";
				frmPrgBar.lblStatus.Text = "Copying tblTemplateProductBarcode";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTemplateProductBarcode') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblTemplateProductBarcode on insert into schemasnapshot.dbo.tblTemplateProductBarcode (", dataRow[0]), ") select "), dataRow[0]), " from tblTemplateProductBarcode set identity_insert schemasnapshot.dbo.tblTemplateProductBarcode off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex29)
					{
						ProjectData.SetProjectError(ex29);
						Exception ex30 = ex29;
						ModUtlGlobalFunctions.ShowErrorMessage(ex30.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblComputerList";
				frmPrgBar.lblStatus.Text = "Copying tblComputerList";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblComputerList') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblComputerList on insert into schemasnapshot.dbo.tblComputerList (", dataRow[0]), ") select "), dataRow[0]), " from tblComputerList set identity_insert schemasnapshot.dbo.tblComputerList off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex31)
					{
						ProjectData.SetProjectError(ex31);
						Exception ex32 = ex31;
						ModUtlGlobalFunctions.ShowErrorMessage(ex32.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblCustomToolbar";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCustomToolbar') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblCustomToolbar on insert into schemasnapshot.dbo.tblCustomToolbar (", dataRow[0]), ") select "), dataRow[0]), " from tblCustomToolbar set identity_insert schemasnapshot.dbo.tblCustomToolbar off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex33)
					{
						ProjectData.SetProjectError(ex33);
						Exception ex34 = ex33;
						ModUtlGlobalFunctions.ShowErrorMessage(ex34.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboTableCollection";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboTableCollection') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboTableCollection on insert into schemasnapshot.dbo.cboTableCollection (", dataRow[0]), ") select "), dataRow[0]), " from cboTableCollection set identity_insert schemasnapshot.dbo.cboTableCollection off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex35)
					{
						ProjectData.SetProjectError(ex35);
						Exception ex36 = ex35;
						ModUtlGlobalFunctions.ShowErrorMessage(ex36.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboMembershipStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboMembershipStatus') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboMembershipStatus on insert into schemasnapshot.dbo.cboMembershipStatus (", dataRow[0]), ") select "), dataRow[0]), " from cboMembershipStatus set identity_insert schemasnapshot.dbo.cboMembershipStatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex37)
					{
						ProjectData.SetProjectError(ex37);
						Exception ex38 = ex37;
						ModUtlGlobalFunctions.ShowErrorMessage(ex38.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboProductAcquireType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboProductAcquireType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboProductAcquireType on insert into schemasnapshot.dbo.cboProductAcquireType (", dataRow[0]), ") select "), dataRow[0]), " from cboProductAcquireType set identity_insert schemasnapshot.dbo.cboProductAcquireType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex39)
					{
						ProjectData.SetProjectError(ex39);
						Exception ex40 = ex39;
						ModUtlGlobalFunctions.ShowErrorMessage(ex40.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboProductGender";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboProductGender') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboProductGender on insert into schemasnapshot.dbo.cboProductGender (", dataRow[0]), ") select "), dataRow[0]), " from cboProductGender set identity_insert schemasnapshot.dbo.cboProductGender off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex41)
					{
						ProjectData.SetProjectError(ex41);
						Exception ex42 = ex41;
						ModUtlGlobalFunctions.ShowErrorMessage(ex42.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboProductLifeType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboProductLifeType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboProductLifeType on insert into schemasnapshot.dbo.cboProductLifeType (", dataRow[0]), ") select "), dataRow[0]), " from cboProductLifeType set identity_insert schemasnapshot.dbo.cboProductLifeType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex43)
					{
						ProjectData.SetProjectError(ex43);
						Exception ex44 = ex43;
						ModUtlGlobalFunctions.ShowErrorMessage(ex44.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboProductManufacturedBy";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboProductManufacturedBy') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboProductManufacturedBy on insert into schemasnapshot.dbo.cboProductManufacturedBy (", dataRow[0]), ") select "), dataRow[0]), " from cboProductManufacturedBy set identity_insert schemasnapshot.dbo.cboProductManufacturedBy off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex45)
					{
						ProjectData.SetProjectError(ex45);
						Exception ex46 = ex45;
						ModUtlGlobalFunctions.ShowErrorMessage(ex46.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboProductPurchaseType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboProductPurchaseType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboProductPurchaseType on insert into schemasnapshot.dbo.cboProductPurchaseType (", dataRow[0]), ") select "), dataRow[0]), " from cboProductPurchaseType set identity_insert schemasnapshot.dbo.cboProductPurchaseType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex47)
					{
						ProjectData.SetProjectError(ex47);
						Exception ex48 = ex47;
						ModUtlGlobalFunctions.ShowErrorMessage(ex48.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboSTRMode";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboSTRMode') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboSTRMode on insert into schemasnapshot.dbo.cboSTRMode (", dataRow[0]), ") select "), dataRow[0]), " from cboSTRMode set identity_insert schemasnapshot.dbo.cboSTRMode off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex49)
					{
						ProjectData.SetProjectError(ex49);
						Exception ex50 = ex49;
						ModUtlGlobalFunctions.ShowErrorMessage(ex50.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboSTRStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboSTRStatus') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboSTRStatus on insert into schemasnapshot.dbo.cboSTRStatus (", dataRow[0]), ") select "), dataRow[0]), " from cboSTRStatus set identity_insert schemasnapshot.dbo.cboSTRStatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex51)
					{
						ProjectData.SetProjectError(ex51);
						Exception ex52 = ex51;
						ModUtlGlobalFunctions.ShowErrorMessage(ex52.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboShopPriority";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboShopPriority') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboShopPriority on insert into schemasnapshot.dbo.cboShopPriority (", dataRow[0]), ") select "), dataRow[0]), " from cboShopPriority set identity_insert schemasnapshot.dbo.cboShopPriority off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex53)
					{
						ProjectData.SetProjectError(ex53);
						Exception ex54 = ex53;
						ModUtlGlobalFunctions.ShowErrorMessage(ex54.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboShopType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboShopType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboShopType on insert into schemasnapshot.dbo.cboShopType (", dataRow[0]), ") select "), dataRow[0]), " from cboShopType set identity_insert schemasnapshot.dbo.cboShopType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex55)
					{
						ProjectData.SetProjectError(ex55);
						Exception ex56 = ex55;
						ModUtlGlobalFunctions.ShowErrorMessage(ex56.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblReportTemplateMain";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblReportTemplateMain') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblReportTemplateMain on insert into schemasnapshot.dbo.tblReportTemplateMain (", dataRow[0]), ") select "), dataRow[0]), " from tblReportTemplateMain set identity_insert schemasnapshot.dbo.tblReportTemplateMain off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex57)
					{
						ProjectData.SetProjectError(ex57);
						Exception ex58 = ex57;
						ModUtlGlobalFunctions.ShowErrorMessage(ex58.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblReportTemplateDetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblReportTemplateDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblReportTemplateDetail on insert into schemasnapshot.dbo.tblReportTemplateDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblReportTemplateDetail set identity_insert schemasnapshot.dbo.tblReportTemplateDetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex59)
					{
						ProjectData.SetProjectError(ex59);
						Exception ex60 = ex59;
						ModUtlGlobalFunctions.ShowErrorMessage(ex60.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefTemplate";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTemplate') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefTemplate on insert into schemasnapshot.dbo.tblDefTemplate (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTemplate set identity_insert schemasnapshot.dbo.tblDefTemplate off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex61)
					{
						ProjectData.SetProjectError(ex61);
						Exception ex62 = ex61;
						ModUtlGlobalFunctions.ShowErrorMessage(ex62.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblReportsSchedule";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblReportsSchedule') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblReportsSchedule on insert into schemasnapshot.dbo.tblReportsSchedule (", dataRow[0]), ") select "), dataRow[0]), " from tblReportsSchedule set identity_insert schemasnapshot.dbo.tblReportsSchedule off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex63)
					{
						ProjectData.SetProjectError(ex63);
						Exception ex64 = ex63;
						ModUtlGlobalFunctions.ShowErrorMessage(ex64.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductPriceShopBased";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductPriceShopBased') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefProductPriceShopBased on insert into schemasnapshot.dbo.tblDefProductPriceShopBased (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductPriceShopBased set identity_insert schemasnapshot.dbo.tblDefProductPriceShopBased off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex65)
					{
						ProjectData.SetProjectError(ex65);
						Exception ex66 = ex65;
						ModUtlGlobalFunctions.ShowErrorMessage(ex66.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductPriceCustomerBased";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductPriceCustomerBased') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefProductPriceCustomerBased on insert into schemasnapshot.dbo.tblDefProductPriceCustomerBased (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductPriceCustomerBased set identity_insert schemasnapshot.dbo.tblDefProductPriceCustomerBased off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex67)
					{
						ProjectData.SetProjectError(ex67);
						Exception ex68 = ex67;
						ModUtlGlobalFunctions.ShowErrorMessage(ex68.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductAssembly";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductAssembly') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefProductAssembly on insert into schemasnapshot.dbo.tblDefProductAssembly (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductAssembly set identity_insert schemasnapshot.dbo.tblDefProductAssembly off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex69)
					{
						ProjectData.SetProjectError(ex69);
						Exception ex70 = ex69;
						ModUtlGlobalFunctions.ShowErrorMessage(ex70.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboBudgetPeriod";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboBudgetPeriod') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboBudgetPeriod on insert into schemasnapshot.dbo.cboBudgetPeriod (", dataRow[0]), ") select "), dataRow[0]), " from cboBudgetPeriod set identity_insert schemasnapshot.dbo.cboBudgetPeriod off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex71)
					{
						ProjectData.SetProjectError(ex71);
						Exception ex72 = ex71;
						ModUtlGlobalFunctions.ShowErrorMessage(ex72.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboDeliveryMedia";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboDeliveryMedia') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboDeliveryMedia on insert into schemasnapshot.dbo.cboDeliveryMedia (", dataRow[0]), ") select "), dataRow[0]), " from cboDeliveryMedia set identity_insert schemasnapshot.dbo.cboDeliveryMedia off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex73)
					{
						ProjectData.SetProjectError(ex73);
						Exception ex74 = ex73;
						ModUtlGlobalFunctions.ShowErrorMessage(ex74.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboDiscountChargedTo";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboDiscountChargedTo') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboDiscountChargedTo on insert into schemasnapshot.dbo.cboDiscountChargedTo (", dataRow[0]), ") select "), dataRow[0]), " from cboDiscountChargedTo set identity_insert schemasnapshot.dbo.cboDiscountChargedTo off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex75)
					{
						ProjectData.SetProjectError(ex75);
						Exception ex76 = ex75;
						ModUtlGlobalFunctions.ShowErrorMessage(ex76.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboDiscountDuration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboDiscountDuration') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboDiscountDuration on insert into schemasnapshot.dbo.cboDiscountDuration (", dataRow[0]), ") select "), dataRow[0]), " from cboDiscountDuration set identity_insert schemasnapshot.dbo.cboDiscountDuration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex77)
					{
						ProjectData.SetProjectError(ex77);
						Exception ex78 = ex77;
						ModUtlGlobalFunctions.ShowErrorMessage(ex78.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboDispatchStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboDispatchStatus') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboDispatchStatus on insert into schemasnapshot.dbo.cboDispatchStatus (", dataRow[0]), ") select "), dataRow[0]), " from cboDispatchStatus set identity_insert schemasnapshot.dbo.cboDispatchStatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex79)
					{
						ProjectData.SetProjectError(ex79);
						Exception ex80 = ex79;
						ModUtlGlobalFunctions.ShowErrorMessage(ex80.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblRCMSConfiguration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRCMSConfiguration') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblRCMSConfiguration on insert into schemasnapshot.dbo.tblRCMSConfiguration (", dataRow[0]), ") select "), dataRow[0]), " from tblRCMSConfiguration set identity_insert schemasnapshot.dbo.tblRCMSConfiguration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex81)
					{
						ProjectData.SetProjectError(ex81);
						Exception ex82 = ex81;
						ModUtlGlobalFunctions.ShowErrorMessage(ex82.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblwebstoresale";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblwebstoresale') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblwebstoresale on insert into schemasnapshot.dbo.tblwebstoresale (", dataRow[0]), ") select "), dataRow[0]), " from tblwebstoresale set identity_insert schemasnapshot.dbo.tblwebstoresale off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex83)
					{
						ProjectData.SetProjectError(ex83);
						Exception ex84 = ex83;
						ModUtlGlobalFunctions.ShowErrorMessage(ex84.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblConfigCreditCardMachine";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblConfigCreditCardMachine') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into schemasnapshot.dbo.tblConfigCreditCardMachine (", dataRow[0]), ") select "), dataRow[0]), " from tblConfigCreditCardMachine ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex85)
					{
						ProjectData.SetProjectError(ex85);
						Exception ex86 = ex85;
						ModUtlGlobalFunctions.ShowErrorMessage(ex86.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefAccountHeads";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefAccountHeads') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefAccountHeads on insert into schemasnapshot.dbo.tblDefAccountHeads (", dataRow[0]), ") select "), dataRow[0]), " from tblDefAccountHeads set identity_insert schemasnapshot.dbo.tblDefAccountHeads off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex87)
					{
						ProjectData.SetProjectError(ex87);
						Exception ex88 = ex87;
						ModUtlGlobalFunctions.ShowErrorMessage(ex88.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefAgeGroups";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefAgeGroups') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefAgeGroups on insert into schemasnapshot.dbo.tblDefAgeGroups (", dataRow[0]), ") select "), dataRow[0]), " from tblDefAgeGroups set identity_insert schemasnapshot.dbo.tblDefAgeGroups off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex89)
					{
						ProjectData.SetProjectError(ex89);
						Exception ex90 = ex89;
						ModUtlGlobalFunctions.ShowErrorMessage(ex90.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCalendarSeasons";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCalendarSeasons') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefCalendarSeasons on insert into schemasnapshot.dbo.tblDefCalendarSeasons (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCalendarSeasons set identity_insert schemasnapshot.dbo.tblDefCalendarSeasons off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex91)
					{
						ProjectData.SetProjectError(ex91);
						Exception ex92 = ex91;
						ModUtlGlobalFunctions.ShowErrorMessage(ex92.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCategory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCategory') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefCategory on insert into schemasnapshot.dbo.tblDefCategory (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCategory set identity_insert schemasnapshot.dbo.tblDefCategory off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex93)
					{
						ProjectData.SetProjectError(ex93);
						Exception ex94 = ex93;
						ModUtlGlobalFunctions.ShowErrorMessage(ex94.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefScreenCustomization";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefScreenCustomization') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefScreenCustomization on insert into schemasnapshot.dbo.tblDefScreenCustomization (", dataRow[0]), ") select "), dataRow[0]), " from tblDefScreenCustomization set identity_insert schemasnapshot.dbo.tblDefScreenCustomization off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex95)
					{
						ProjectData.SetProjectError(ex95);
						Exception ex96 = ex95;
						ModUtlGlobalFunctions.ShowErrorMessage(ex96.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCities";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCities') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefCities on insert into schemasnapshot.dbo.tblDefCities (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCities set identity_insert schemasnapshot.dbo.tblDefCities off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex97)
					{
						ProjectData.SetProjectError(ex97);
						Exception ex98 = ex97;
						ModUtlGlobalFunctions.ShowErrorMessage(ex98.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefCustomerOrderCustomFields";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefCustomerOrderCustomFields') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldefCustomerOrderCustomFields on insert into schemasnapshot.dbo.tbldefCustomerOrderCustomFields (", dataRow[0]), ") select "), dataRow[0]), " from tbldefCustomerOrderCustomFields set identity_insert schemasnapshot.dbo.tbldefCustomerOrderCustomFields off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex99)
					{
						ProjectData.SetProjectError(ex99);
						Exception ex100 = ex99;
						ModUtlGlobalFunctions.ShowErrorMessage(ex100.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblsalesSyncStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsalesSyncStatus') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblsalesSyncStatus on insert into schemasnapshot.dbo.tblsalesSyncStatus (", dataRow[0]), ") select "), dataRow[0]), " from tblsalesSyncStatus set identity_insert schemasnapshot.dbo.tblsalesSyncStatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex101)
					{
						ProjectData.SetProjectError(ex101);
						Exception ex102 = ex101;
						ModUtlGlobalFunctions.ShowErrorMessage(ex102.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblFBRSales";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(max) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblFBRSales') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblFBRSales on insert into schemasnapshot.dbo.tblFBRSales (", dataRow[0]), ") select "), dataRow[0]), " from tblFBRSales set identity_insert schemasnapshot.dbo.tblFBRSales off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex103)
					{
						ProjectData.SetProjectError(ex103);
						Exception ex104 = ex103;
						ModUtlGlobalFunctions.ShowErrorMessage(ex104.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblFBRSalesLineitems";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(max) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblFBRSalesLineitems') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into schemasnapshot.dbo.tblFBRSalesLineitems (", dataRow[0]), ") select "), dataRow[0]), " from tblFBRSalesLineitems")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex105)
					{
						ProjectData.SetProjectError(ex105);
						Exception ex106 = ex105;
						ModUtlGlobalFunctions.ShowErrorMessage(ex106.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCityAreas";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCityAreas') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefCityAreas on insert into schemasnapshot.dbo.tblDefCityAreas (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCityAreas set identity_insert schemasnapshot.dbo.tblDefCityAreas off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex107)
					{
						ProjectData.SetProjectError(ex107);
						Exception ex108 = ex107;
						ModUtlGlobalFunctions.ShowErrorMessage(ex108.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCombinitions";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCombinitions') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefCombinitions on insert into schemasnapshot.dbo.tblDefCombinitions (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCombinitions set identity_insert schemasnapshot.dbo.tblDefCombinitions off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex109)
					{
						ProjectData.SetProjectError(ex109);
						Exception ex110 = ex109;
						ModUtlGlobalFunctions.ShowErrorMessage(ex110.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCreditCards";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCreditCards') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefCreditCards on insert into schemasnapshot.dbo.tblDefCreditCards (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCreditCards set identity_insert schemasnapshot.dbo.tblDefCreditCards off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex111)
					{
						ProjectData.SetProjectError(ex111);
						Exception ex112 = ex111;
						ModUtlGlobalFunctions.ShowErrorMessage(ex112.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefDefects";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDefects') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefDefects on insert into schemasnapshot.dbo.tblDefDefects (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDefects set identity_insert schemasnapshot.dbo.tblDefDefects off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex113)
					{
						ProjectData.SetProjectError(ex113);
						Exception ex114 = ex113;
						ModUtlGlobalFunctions.ShowErrorMessage(ex114.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefEmployeeType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefEmployeeType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefEmployeeType on insert into schemasnapshot.dbo.tblDefEmployeeType (", dataRow[0]), ") select "), dataRow[0]), " from tblDefEmployeeType set identity_insert schemasnapshot.dbo.tblDefEmployeeType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex115)
					{
						ProjectData.SetProjectError(ex115);
						Exception ex116 = ex115;
						ModUtlGlobalFunctions.ShowErrorMessage(ex116.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefLineItems";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefLineItems') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefLineItems on insert into schemasnapshot.dbo.tblDefLineItems (", dataRow[0]), ") select "), dataRow[0]), " from tblDefLineItems set identity_insert schemasnapshot.dbo.tblDefLineItems off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex117)
					{
						ProjectData.SetProjectError(ex117);
						Exception ex118 = ex117;
						ModUtlGlobalFunctions.ShowErrorMessage(ex118.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefLocations";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefLocations') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefLocations on insert into schemasnapshot.dbo.tblDefLocations (", dataRow[0]), ") select "), dataRow[0]), " from tblDefLocations set identity_insert schemasnapshot.dbo.tblDefLocations off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex119)
					{
						ProjectData.SetProjectError(ex119);
						Exception ex120 = ex119;
						ModUtlGlobalFunctions.ShowErrorMessage(ex120.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefMembershipGroups";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefMembershipGroups') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefMembershipGroups on insert into schemasnapshot.dbo.tblDefMembershipGroups (", dataRow[0]), ") select "), dataRow[0]), " from tblDefMembershipGroups set identity_insert schemasnapshot.dbo.tblDefMembershipGroups off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex121)
					{
						ProjectData.SetProjectError(ex121);
						Exception ex122 = ex121;
						ModUtlGlobalFunctions.ShowErrorMessage(ex122.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefMemberTypes";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefMemberTypes') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefMemberTypes on insert into schemasnapshot.dbo.tblDefMemberTypes (", dataRow[0]), ") select "), dataRow[0]), " from tblDefMemberTypes set identity_insert schemasnapshot.dbo.tblDefMemberTypes off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex123)
					{
						ProjectData.SetProjectError(ex123);
						Exception ex124 = ex123;
						ModUtlGlobalFunctions.ShowErrorMessage(ex124.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefOrderAttributes";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefOrderAttributes') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefOrderAttributes on insert into schemasnapshot.dbo.tblDefOrderAttributes (", dataRow[0]), ") select "), dataRow[0]), " from tblDefOrderAttributes set identity_insert schemasnapshot.dbo.tblDefOrderAttributes off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex125)
					{
						ProjectData.SetProjectError(ex125);
						Exception ex126 = ex125;
						ModUtlGlobalFunctions.ShowErrorMessage(ex126.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefPackagingCodes";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefPackagingCodes') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefPackagingCodes on insert into schemasnapshot.dbo.tblDefPackagingCodes (", dataRow[0]), ") select "), dataRow[0]), " from tblDefPackagingCodes set identity_insert schemasnapshot.dbo.tblDefPackagingCodes off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex127)
					{
						ProjectData.SetProjectError(ex127);
						Exception ex128 = ex127;
						ModUtlGlobalFunctions.ShowErrorMessage(ex128.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProdInvTemplateDetails";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProdInvTemplateDetails') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefProdInvTemplateDetails on insert into schemasnapshot.dbo.tblDefProdInvTemplateDetails (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProdInvTemplateDetails set identity_insert schemasnapshot.dbo.tblDefProdInvTemplateDetails off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex129)
					{
						ProjectData.SetProjectError(ex129);
						Exception ex130 = ex129;
						ModUtlGlobalFunctions.ShowErrorMessage(ex130.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductGroups";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductGroups') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefProductGroups on insert into schemasnapshot.dbo.tblDefProductGroups (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductGroups set identity_insert schemasnapshot.dbo.tblDefProductGroups off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex131)
					{
						ProjectData.SetProjectError(ex131);
						Exception ex132 = ex131;
						ModUtlGlobalFunctions.ShowErrorMessage(ex132.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductInvLevelNBlock";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductInvLevelNBlock') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefProductInvLevelNBlock on insert into schemasnapshot.dbo.tblDefProductInvLevelNBlock (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductInvLevelNBlock set identity_insert schemasnapshot.dbo.tblDefProductInvLevelNBlock off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex133)
					{
						ProjectData.SetProjectError(ex133);
						Exception ex134 = ex133;
						ModUtlGlobalFunctions.ShowErrorMessage(ex134.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductsDefaultValues";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductsDefaultValues') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefProductsDefaultValues on insert into schemasnapshot.dbo.tblDefProductsDefaultValues (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductsDefaultValues set identity_insert schemasnapshot.dbo.tblDefProductsDefaultValues off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex135)
					{
						ProjectData.SetProjectError(ex135);
						Exception ex136 = ex135;
						ModUtlGlobalFunctions.ShowErrorMessage(ex136.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductValueAdditionBy";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductValueAdditionBy') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefProductValueAdditionBy on insert into schemasnapshot.dbo.tblDefProductValueAdditionBy (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductValueAdditionBy set identity_insert schemasnapshot.dbo.tblDefProductValueAdditionBy off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex137)
					{
						ProjectData.SetProjectError(ex137);
						Exception ex138 = ex137;
						ModUtlGlobalFunctions.ShowErrorMessage(ex138.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefSeasons";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefSeasons') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefSeasons on insert into schemasnapshot.dbo.tblDefSeasons (", dataRow[0]), ") select "), dataRow[0]), " from tblDefSeasons set identity_insert schemasnapshot.dbo.tblDefSeasons off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex139)
					{
						ProjectData.SetProjectError(ex139);
						Exception ex140 = ex139;
						ModUtlGlobalFunctions.ShowErrorMessage(ex140.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopCommissionSharing";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopCommissionSharing') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefShopCommissionSharing on insert into schemasnapshot.dbo.tblDefShopCommissionSharing (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopCommissionSharing set identity_insert schemasnapshot.dbo.tblDefShopCommissionSharing off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex141)
					{
						ProjectData.SetProjectError(ex141);
						Exception ex142 = ex141;
						ModUtlGlobalFunctions.ShowErrorMessage(ex142.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopCreditCards";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopCreditCards') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefShopCreditCards on insert into schemasnapshot.dbo.tblDefShopCreditCards (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopCreditCards set identity_insert schemasnapshot.dbo.tblDefShopCreditCards off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex143)
					{
						ProjectData.SetProjectError(ex143);
						Exception ex144 = ex143;
						ModUtlGlobalFunctions.ShowErrorMessage(ex144.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopEmployees";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopEmployees') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefShopEmployees on insert into schemasnapshot.dbo.tblDefShopEmployees (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopEmployees set identity_insert schemasnapshot.dbo.tblDefShopEmployees off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex145)
					{
						ProjectData.SetProjectError(ex145);
						Exception ex146 = ex145;
						ModUtlGlobalFunctions.ShowErrorMessage(ex146.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblEmployeeLicenseInfo";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblEmployeeLicenseInfo') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblEmployeeLicenseInfo on insert into schemasnapshot.dbo.tblEmployeeLicenseInfo (", dataRow[0]), ") select "), dataRow[0]), " from tblEmployeeLicenseInfo set identity_insert schemasnapshot.dbo.tblEmployeeLicenseInfo off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex147)
					{
						ProjectData.SetProjectError(ex147);
						Exception ex148 = ex147;
						ModUtlGlobalFunctions.ShowErrorMessage(ex148.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopExpenseSharing";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopExpenseSharing') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefShopExpenseSharing on insert into schemasnapshot.dbo.tblDefShopExpenseSharing (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopExpenseSharing set identity_insert schemasnapshot.dbo.tblDefShopExpenseSharing off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex149)
					{
						ProjectData.SetProjectError(ex149);
						Exception ex150 = ex149;
						ModUtlGlobalFunctions.ShowErrorMessage(ex150.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopGroups";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopGroups') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefShopGroups on insert into schemasnapshot.dbo.tblDefShopGroups (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopGroups set identity_insert schemasnapshot.dbo.tblDefShopGroups off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex151)
					{
						ProjectData.SetProjectError(ex151);
						Exception ex152 = ex151;
						ModUtlGlobalFunctions.ShowErrorMessage(ex152.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopPriorityTemplate";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopPriorityTemplate') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefShopPriorityTemplate on insert into schemasnapshot.dbo.tblDefShopPriorityTemplate (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopPriorityTemplate set identity_insert schemasnapshot.dbo.tblDefShopPriorityTemplate off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex153)
					{
						ProjectData.SetProjectError(ex153);
						Exception ex154 = ex153;
						ModUtlGlobalFunctions.ShowErrorMessage(ex154.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopProductLocations";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopProductLocations') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefShopProductLocations on insert into schemasnapshot.dbo.tblDefShopProductLocations (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopProductLocations set identity_insert schemasnapshot.dbo.tblDefShopProductLocations off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex155)
					{
						ProjectData.SetProjectError(ex155);
						Exception ex156 = ex155;
						ModUtlGlobalFunctions.ShowErrorMessage(ex156.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShops";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShops') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefShops on insert into schemasnapshot.dbo.tblDefShops (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShops set identity_insert schemasnapshot.dbo.tblDefShops off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex157)
					{
						ProjectData.SetProjectError(ex157);
						Exception ex158 = ex157;
						ModUtlGlobalFunctions.ShowErrorMessage(ex158.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopSeasons";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopSeasons') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefShopSeasons on insert into schemasnapshot.dbo.tblDefShopSeasons (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopSeasons set identity_insert schemasnapshot.dbo.tblDefShopSeasons off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex159)
					{
						ProjectData.SetProjectError(ex159);
						Exception ex160 = ex159;
						ModUtlGlobalFunctions.ShowErrorMessage(ex160.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefSizes";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefSizes') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefSizes on insert into schemasnapshot.dbo.tblDefSizes (", dataRow[0]), ") select "), dataRow[0]), " from tblDefSizes set identity_insert schemasnapshot.dbo.tblDefSizes off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex161)
					{
						ProjectData.SetProjectError(ex161);
						Exception ex162 = ex161;
						ModUtlGlobalFunctions.ShowErrorMessage(ex162.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefSuppliers";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefSuppliers') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefSuppliers on insert into schemasnapshot.dbo.tblDefSuppliers (", dataRow[0]), ") select "), dataRow[0]), " from tblDefSuppliers set identity_insert schemasnapshot.dbo.tblDefSuppliers off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex163)
					{
						ProjectData.SetProjectError(ex163);
						Exception ex164 = ex163;
						ModUtlGlobalFunctions.ShowErrorMessage(ex164.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSuppPaymentType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSuppPaymentType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSuppPaymentType on insert into schemasnapshot.dbo.tblSuppPaymentType (", dataRow[0]), ") select "), dataRow[0]), " from tblSuppPaymentType set identity_insert schemasnapshot.dbo.tblSuppPaymentType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex165)
					{
						ProjectData.SetProjectError(ex165);
						Exception ex166 = ex165;
						ModUtlGlobalFunctions.ShowErrorMessage(ex166.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefWastages";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefWastages') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefWastages on insert into schemasnapshot.dbo.tblDefWastages (", dataRow[0]), ") select "), dataRow[0]), " from tblDefWastages set identity_insert schemasnapshot.dbo.tblDefWastages off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex167)
					{
						ProjectData.SetProjectError(ex167);
						Exception ex168 = ex167;
						ModUtlGlobalFunctions.ShowErrorMessage(ex168.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblLanguageBasedControls";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblLanguageBasedControls') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblLanguageBasedControls on insert into schemasnapshot.dbo.tblLanguageBasedControls (", dataRow[0]), ") select "), dataRow[0]), " from tblLanguageBasedControls set identity_insert schemasnapshot.dbo.tblLanguageBasedControls off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex169)
					{
						ProjectData.SetProjectError(ex169);
						Exception ex170 = ex169;
						ModUtlGlobalFunctions.ShowErrorMessage(ex170.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblMemberInfo";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberInfo') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblMemberInfo (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberInfo ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex171)
					{
						ProjectData.SetProjectError(ex171);
						Exception ex172 = ex171;
						ModUtlGlobalFunctions.ShowErrorMessage(ex172.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblMushroomCommon";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMushroomCommon') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblMushroomCommon on insert into schemasnapshot.dbo.tblMushroomCommon (", dataRow[0]), ") select "), dataRow[0]), " from tblMushroomCommon set identity_insert schemasnapshot.dbo.tblMushroomCommon off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex173)
					{
						ProjectData.SetProjectError(ex173);
						Exception ex174 = ex173;
						ModUtlGlobalFunctions.ShowErrorMessage(ex174.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblPaymentType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPaymentType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblPaymentType on insert into schemasnapshot.dbo.tblPaymentType (", dataRow[0]), ") select "), dataRow[0]), " from tblPaymentType set identity_insert schemasnapshot.dbo.tblPaymentType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex175)
					{
						ProjectData.SetProjectError(ex175);
						Exception ex176 = ex175;
						ModUtlGlobalFunctions.ShowErrorMessage(ex176.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblProductSeasonFitness";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblProductSeasonFitness') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblProductSeasonFitness on insert into schemasnapshot.dbo.tblProductSeasonFitness (", dataRow[0]), ") select "), dataRow[0]), " from tblProductSeasonFitness set identity_insert schemasnapshot.dbo.tblProductSeasonFitness off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex177)
					{
						ProjectData.SetProjectError(ex177);
						Exception ex178 = ex177;
						ModUtlGlobalFunctions.ShowErrorMessage(ex178.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityGroupShops";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityGroupShops') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSecurityGroupShops on insert into schemasnapshot.dbo.tblSecurityGroupShops (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityGroupShops set identity_insert schemasnapshot.dbo.tblSecurityGroupShops off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex179)
					{
						ProjectData.SetProjectError(ex179);
						Exception ex180 = ex179;
						ModUtlGlobalFunctions.ShowErrorMessage(ex180.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityGroupLineItems";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityGroupLineItems') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSecurityGroupLineItems on insert into schemasnapshot.dbo.tblSecurityGroupLineItems (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityGroupLineItems set identity_insert schemasnapshot.dbo.tblSecurityGroupLineItems off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex181)
					{
						ProjectData.SetProjectError(ex181);
						Exception ex182 = ex181;
						ModUtlGlobalFunctions.ShowErrorMessage(ex182.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityGroupLineItems";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityGroupLineItems') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSecurityGroupLineItems on insert into schemasnapshot.dbo.tblSecurityGroupLineItems (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityGroupLineItems set identity_insert schemasnapshot.dbo.tblSecurityGroupLineItems off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex183)
					{
						ProjectData.SetProjectError(ex183);
						Exception ex184 = ex183;
						ModUtlGlobalFunctions.ShowErrorMessage(ex184.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityForm";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityForm') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSecurityForm on insert into schemasnapshot.dbo.tblSecurityForm (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityForm set identity_insert schemasnapshot.dbo.tblSecurityForm off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex185)
					{
						ProjectData.SetProjectError(ex185);
						Exception ex186 = ex185;
						ModUtlGlobalFunctions.ShowErrorMessage(ex186.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityFormControl";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityFormControl') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSecurityFormControl on insert into schemasnapshot.dbo.tblSecurityFormControl (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityFormControl set identity_insert schemasnapshot.dbo.tblSecurityFormControl off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex187)
					{
						ProjectData.SetProjectError(ex187);
						Exception ex188 = ex187;
						ModUtlGlobalFunctions.ShowErrorMessage(ex188.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityGroup";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityGroup') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSecurityGroup on insert into schemasnapshot.dbo.tblSecurityGroup (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityGroup set identity_insert schemasnapshot.dbo.tblSecurityGroup off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex189)
					{
						ProjectData.SetProjectError(ex189);
						Exception ex190 = ex189;
						ModUtlGlobalFunctions.ShowErrorMessage(ex190.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying TblSecurityUser";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.TblSecurityUser') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.TblSecurityUser on insert into schemasnapshot.dbo.TblSecurityUser (", dataRow[0]), ") select "), dataRow[0]), " from TblSecurityUser set identity_insert schemasnapshot.dbo.TblSecurityUser off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex191)
					{
						ProjectData.SetProjectError(ex191);
						Exception ex192 = ex191;
						ModUtlGlobalFunctions.ShowErrorMessage(ex192.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityControlRight";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityControlRight') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSecurityControlRight on insert into schemasnapshot.dbo.tblSecurityControlRight (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityControlRight set identity_insert schemasnapshot.dbo.tblSecurityControlRight off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex193)
					{
						ProjectData.SetProjectError(ex193);
						Exception ex194 = ex193;
						ModUtlGlobalFunctions.ShowErrorMessage(ex194.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblShopConfiguration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopConfiguration') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblShopConfiguration on insert into schemasnapshot.dbo.tblShopConfiguration (", dataRow[0]), ") select "), dataRow[0]), " from tblShopConfiguration set identity_insert schemasnapshot.dbo.tblShopConfiguration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex195)
					{
						ProjectData.SetProjectError(ex195);
						Exception ex196 = ex195;
						ModUtlGlobalFunctions.ShowErrorMessage(ex196.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSupplierPayments";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSupplierPayments') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSupplierPayments on insert into schemasnapshot.dbo.tblSupplierPayments (", dataRow[0]), ") select "), dataRow[0]), " from tblSupplierPayments set identity_insert schemasnapshot.dbo.tblSupplierPayments off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex197)
					{
						ProjectData.SetProjectError(ex197);
						Exception ex198 = ex197;
						ModUtlGlobalFunctions.ShowErrorMessage(ex198.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSerializedInventory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSerializedInventory') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblSerializedInventory (", dataRow[0]), ") select "), dataRow[0]), " from tblSerializedInventory ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex199)
					{
						ProjectData.SetProjectError(ex199);
						Exception ex200 = ex199;
						ModUtlGlobalFunctions.ShowErrorMessage(ex200.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblmemberclosing";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmemberclosing') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmemberclosing (", dataRow[0]), ") select "), dataRow[0]), " from tblmemberclosing ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex201)
					{
						ProjectData.SetProjectError(ex201);
						Exception ex202 = ex201;
						ModUtlGlobalFunctions.ShowErrorMessage(ex202.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblMemberReceipts";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberReceipts') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblMemberReceipts (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberReceipts ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex203)
					{
						ProjectData.SetProjectError(ex203);
						Exception ex204 = ex203;
						ModUtlGlobalFunctions.ShowErrorMessage(ex204.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopArea";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopArea') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefShopArea on insert into schemasnapshot.dbo.tblDefShopArea (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopArea set identity_insert schemasnapshot.dbo.tblDefShopArea off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex205)
					{
						ProjectData.SetProjectError(ex205);
						Exception ex206 = ex205;
						ModUtlGlobalFunctions.ShowErrorMessage(ex206.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSMSConfiguration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSMSConfiguration') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSMSConfiguration on insert into schemasnapshot.dbo.tblSMSConfiguration (", dataRow[0]), ") select "), dataRow[0]), " from tblSMSConfiguration set identity_insert schemasnapshot.dbo.tblSMSConfiguration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex207)
					{
						ProjectData.SetProjectError(ex207);
						Exception ex208 = ex207;
						ModUtlGlobalFunctions.ShowErrorMessage(ex208.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopDepartment";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopDepartment') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefShopDepartment on insert into schemasnapshot.dbo.tblDefShopDepartment (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopDepartment set identity_insert schemasnapshot.dbo.tblDefShopDepartment off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex209)
					{
						ProjectData.SetProjectError(ex209);
						Exception ex210 = ex209;
						ModUtlGlobalFunctions.ShowErrorMessage(ex210.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblAllowShopstoSearchProducts";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblAllowShopstoSearchProducts') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblAllowShopstoSearchProducts on insert into schemasnapshot.dbo.tblAllowShopstoSearchProducts (", dataRow[0]), ") select "), dataRow[0]), " from tblAllowShopstoSearchProducts set identity_insert schemasnapshot.dbo.tblAllowShopstoSearchProducts off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex211)
					{
						ProjectData.SetProjectError(ex211);
						Exception ex212 = ex211;
						ModUtlGlobalFunctions.ShowErrorMessage(ex212.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblListOfReplicatedTables";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblListOfReplicatedTables') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblListOfReplicatedTables on insert into schemasnapshot.dbo.tblListOfReplicatedTables (", dataRow[0]), ") select "), dataRow[0]), " from tblListOfReplicatedTables set identity_insert schemasnapshot.dbo.tblListOfReplicatedTables off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex213)
					{
						ProjectData.SetProjectError(ex213);
						Exception ex214 = ex213;
						ModUtlGlobalFunctions.ShowErrorMessage(ex214.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefProductAlternateBarcode";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefProductAlternateBarcode') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldefProductAlternateBarcode on insert into schemasnapshot.dbo.tbldefProductAlternateBarcode (", dataRow[0]), ") select "), dataRow[0]), " from tbldefProductAlternateBarcode set identity_insert schemasnapshot.dbo.tbldefProductAlternateBarcode off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex215)
					{
						ProjectData.SetProjectError(ex215);
						Exception ex216 = ex215;
						ModUtlGlobalFunctions.ShowErrorMessage(ex216.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblLineItemShopBasedInventoryConfiguration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblLineItemShopBasedInventoryConfiguration') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblLineItemShopBasedInventoryConfiguration on insert into schemasnapshot.dbo.tblLineItemShopBasedInventoryConfiguration (", dataRow[0]), ") select "), dataRow[0]), " from tblLineItemShopBasedInventoryConfiguration set identity_insert schemasnapshot.dbo.tblLineItemShopBasedInventoryConfiguration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex217)
					{
						ProjectData.SetProjectError(ex217);
						Exception ex218 = ex217;
						ModUtlGlobalFunctions.ShowErrorMessage(ex218.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblNeoDynamicBCTemplates";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblNeoDynamicBCTemplates') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblNeoDynamicBCTemplates on insert into schemasnapshot.dbo.tblNeoDynamicBCTemplates (", dataRow[0]), ") select "), dataRow[0]), " from tblNeoDynamicBCTemplates set identity_insert schemasnapshot.dbo.tblNeoDynamicBCTemplates off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex219)
					{
						ProjectData.SetProjectError(ex219);
						Exception ex220 = ex219;
						ModUtlGlobalFunctions.ShowErrorMessage(ex220.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefProductAlternateBarcodePrice";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefProductAlternateBarcodePrice') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldefProductAlternateBarcodePrice on insert into schemasnapshot.dbo.tbldefProductAlternateBarcodePrice (", dataRow[0]), ") select "), dataRow[0]), " from tbldefProductAlternateBarcodePrice set identity_insert schemasnapshot.dbo.tbldefProductAlternateBarcodePrice off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex221)
					{
						ProjectData.SetProjectError(ex221);
						Exception ex222 = ex221;
						ModUtlGlobalFunctions.ShowErrorMessage(ex222.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblShopVoucherGeneration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopVoucherGeneration') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblShopVoucherGeneration on insert into schemasnapshot.dbo.tblShopVoucherGeneration (", dataRow[0]), ") select "), dataRow[0]), " from tblShopVoucherGeneration set identity_insert schemasnapshot.dbo.tblShopVoucherGeneration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex223)
					{
						ProjectData.SetProjectError(ex223);
						Exception ex224 = ex223;
						ModUtlGlobalFunctions.ShowErrorMessage(ex224.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblpurchasevoucherposted";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblpurchasevoucherposted') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblpurchasevoucherposted on insert into schemasnapshot.dbo.tblpurchasevoucherposted (", dataRow[0]), ") select "), dataRow[0]), " from tblpurchasevoucherposted set identity_insert schemasnapshot.dbo.tblpurchasevoucherposted off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex225)
					{
						ProjectData.SetProjectError(ex225);
						Exception ex226 = ex225;
						ModUtlGlobalFunctions.ShowErrorMessage(ex226.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSaleOrderCustomFieldsDetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSaleOrderCustomFieldsDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSaleOrderCustomFieldsDetail on insert into schemasnapshot.dbo.tblSaleOrderCustomFieldsDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblSaleOrderCustomFieldsDetail set identity_insert schemasnapshot.dbo.tblSaleOrderCustomFieldsDetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex227)
					{
						ProjectData.SetProjectError(ex227);
						Exception ex228 = ex227;
						ModUtlGlobalFunctions.ShowErrorMessage(ex228.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSalesAdvanceOrders";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(MAX) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesAdvanceOrders') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblSalesAdvanceOrders (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesAdvanceOrders ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex229)
					{
						ProjectData.SetProjectError(ex229);
						Exception ex230 = ex229;
						ModUtlGlobalFunctions.ShowErrorMessage(ex230.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblmmConfiguration";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmConfiguration') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmConfiguration on insert into schemasnapshot.dbo.tblmmConfiguration (", dataRow[0]), ") select "), dataRow[0]), " from tblmmConfiguration set identity_insert schemasnapshot.dbo.tblmmConfiguration off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex231)
					{
						ProjectData.SetProjectError(ex231);
						Exception ex232 = ex231;
						ModUtlGlobalFunctions.ShowErrorMessage(ex232.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmCostSheet";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmCostSheet') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmCostSheet on  insert into schemasnapshot.dbo.tblmmCostSheet (", dataRow[0]), ") select "), dataRow[0]), " from tblmmCostSheet set identity_insert schemasnapshot.dbo.tblmmCostSheet off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex233)
					{
						ProjectData.SetProjectError(ex233);
						Exception ex234 = ex233;
						ModUtlGlobalFunctions.ShowErrorMessage(ex234.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefCodeTemplate";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefCodeTemplate') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmDefCodeTemplate on  insert into schemasnapshot.dbo.tblmmDefCodeTemplate (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefCodeTemplate set identity_insert schemasnapshot.dbo.tblmmDefCodeTemplate off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex235)
					{
						ProjectData.SetProjectError(ex235);
						Exception ex236 = ex235;
						ModUtlGlobalFunctions.ShowErrorMessage(ex236.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefDepartment";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefDepartment') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmDefDepartment on  insert into schemasnapshot.dbo.tblmmDefDepartment (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefDepartment set identity_insert schemasnapshot.dbo.tblmmDefDepartment off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex237)
					{
						ProjectData.SetProjectError(ex237);
						Exception ex238 = ex237;
						ModUtlGlobalFunctions.ShowErrorMessage(ex238.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefDepartmentJobs";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefDepartmentJobs') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmDefDepartmentJobs on  insert into schemasnapshot.dbo.tblmmDefDepartmentJobs (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefDepartmentJobs set identity_insert schemasnapshot.dbo.tblmmDefDepartmentJobs off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex239)
					{
						ProjectData.SetProjectError(ex239);
						Exception ex240 = ex239;
						ModUtlGlobalFunctions.ShowErrorMessage(ex240.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefDepartmentUser";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefDepartmentUser') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmDefDepartmentUser on  insert into schemasnapshot.dbo.tblmmDefDepartmentUser (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefDepartmentUser set identity_insert schemasnapshot.dbo.tblmmDefDepartmentUser off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex241)
					{
						ProjectData.SetProjectError(ex241);
						Exception ex242 = ex241;
						ModUtlGlobalFunctions.ShowErrorMessage(ex242.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefJobTemplate";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefJobTemplate') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmDefJobTemplate on  insert into schemasnapshot.dbo.tblmmDefJobTemplate (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefJobTemplate set identity_insert schemasnapshot.dbo.tblmmDefJobTemplate off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex243)
					{
						ProjectData.SetProjectError(ex243);
						Exception ex244 = ex243;
						ModUtlGlobalFunctions.ShowErrorMessage(ex244.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefJobTemplateDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefJobTemplateDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmDefJobTemplateDetail on  insert into schemasnapshot.dbo.tblmmDefJobTemplateDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefJobTemplateDetail set identity_insert schemasnapshot.dbo.tblmmDefJobTemplateDetail off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex245)
					{
						ProjectData.SetProjectError(ex245);
						Exception ex246 = ex245;
						ModUtlGlobalFunctions.ShowErrorMessage(ex246.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefOperators";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefOperators') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmDefOperators on  insert into schemasnapshot.dbo.tblmmDefOperators (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefOperators set identity_insert schemasnapshot.dbo.tblmmDefOperators off   ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex247)
					{
						ProjectData.SetProjectError(ex247);
						Exception ex248 = ex247;
						ModUtlGlobalFunctions.ShowErrorMessage(ex248.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefProductionLine";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefProductionLine') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmDefProductionLine on  insert into schemasnapshot.dbo.tblmmDefProductionLine (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefProductionLine set identity_insert schemasnapshot.dbo.tblmmDefProductionLine off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex249)
					{
						ProjectData.SetProjectError(ex249);
						Exception ex250 = ex249;
						ModUtlGlobalFunctions.ShowErrorMessage(ex250.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefSeqTemplateDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefSeqTemplateDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmDefSeqTemplateDetail on  insert into schemasnapshot.dbo.tblmmDefSeqTemplateDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefSeqTemplateDetail set identity_insert schemasnapshot.dbo.tblmmDefSeqTemplateDetail off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex251)
					{
						ProjectData.SetProjectError(ex251);
						Exception ex252 = ex251;
						ModUtlGlobalFunctions.ShowErrorMessage(ex252.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefSeqTemplateMaster";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefSeqTemplateMaster') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmDefSeqTemplateMaster on  insert into schemasnapshot.dbo.tblmmDefSeqTemplateMaster (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefSeqTemplateMaster set identity_insert schemasnapshot.dbo.tblmmDefSeqTemplateMaster off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex253)
					{
						ProjectData.SetProjectError(ex253);
						Exception ex254 = ex253;
						ModUtlGlobalFunctions.ShowErrorMessage(ex254.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefUserDeptRights";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefUserDeptRights') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmDefUserDeptRights on  insert into schemasnapshot.dbo.tblmmDefUserDeptRights (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefUserDeptRights set identity_insert schemasnapshot.dbo.tblmmDefUserDeptRights off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex255)
					{
						ProjectData.SetProjectError(ex255);
						Exception ex256 = ex255;
						ModUtlGlobalFunctions.ShowErrorMessage(ex256.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefUserDeptRightsDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefUserDeptRightsDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into schemasnapshot.dbo.tblmmDefUserDeptRightsDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefUserDeptRightsDetail ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex257)
					{
						ProjectData.SetProjectError(ex257);
						Exception ex258 = ex257;
						ModUtlGlobalFunctions.ShowErrorMessage(ex258.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefWastageType";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefWastageType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmDefWastageType on  insert into schemasnapshot.dbo.tblmmDefWastageType (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefWastageType set identity_insert schemasnapshot.dbo.tblmmDefWastageType off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex259)
					{
						ProjectData.SetProjectError(ex259);
						Exception ex260 = ex259;
						ModUtlGlobalFunctions.ShowErrorMessage(ex260.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmOperationCost";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmOperationCost') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmOperationCost on  insert into schemasnapshot.dbo.tblmmOperationCost (", dataRow[0]), ") select "), dataRow[0]), " from tblmmOperationCost set identity_insert schemasnapshot.dbo.tblmmOperationCost off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex261)
					{
						ProjectData.SetProjectError(ex261);
						Exception ex262 = ex261;
						ModUtlGlobalFunctions.ShowErrorMessage(ex262.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmMaterialCost";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmMaterialCost') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmmMaterialCost on  insert into schemasnapshot.dbo.tblmmMaterialCost (", dataRow[0]), ") select "), dataRow[0]), " from tblmmMaterialCost set identity_insert schemasnapshot.dbo.tblmmMaterialCost off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex263)
					{
						ProjectData.SetProjectError(ex263);
						Exception ex264 = ex263;
						ModUtlGlobalFunctions.ShowErrorMessage(ex264.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblAccountShopBAB";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblAccountShopBAB') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblAccountShopBAB on  insert into schemasnapshot.dbo.tblAccountShopBAB (", dataRow[0]), ") select "), dataRow[0]), " from tblAccountShopBAB set identity_insert schemasnapshot.dbo.tblAccountShopBAB off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex265)
					{
						ProjectData.SetProjectError(ex265);
						Exception ex266 = ex265;
						ModUtlGlobalFunctions.ShowErrorMessage(ex266.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefShopCommissionSharingAttrbased";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopCommissionSharingAttrbased') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefShopCommissionSharingAttrbased on insert into schemasnapshot.dbo.tblDefShopCommissionSharingAttrbased (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopCommissionSharingAttrbased set identity_insert schemasnapshot.dbo.tblDefShopCommissionSharingAttrbased off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex267)
					{
						ProjectData.SetProjectError(ex267);
						Exception ex268 = ex267;
						ModUtlGlobalFunctions.ShowErrorMessage(ex268.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tbldefCustomerPatients";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefCustomerPatients') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldefCustomerPatients on insert into schemasnapshot.dbo.tbldefCustomerPatients (", dataRow[0]), ") select "), dataRow[0]), " from tbldefCustomerPatients set identity_insert schemasnapshot.dbo.tbldefCustomerPatients off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex269)
					{
						ProjectData.SetProjectError(ex269);
						Exception ex270 = ex269;
						ModUtlGlobalFunctions.ShowErrorMessage(ex270.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefDoctors";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDoctors') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefDoctors on insert into schemasnapshot.dbo.tblDefDoctors (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDoctors set identity_insert schemasnapshot.dbo.tblDefDoctors off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex271)
					{
						ProjectData.SetProjectError(ex271);
						Exception ex272 = ex271;
						ModUtlGlobalFunctions.ShowErrorMessage(ex272.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefDeliveryMan";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDeliveryMan') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefDeliveryMan on insert into schemasnapshot.dbo.tblDefDeliveryMan (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDeliveryMan set identity_insert schemasnapshot.dbo.tblDefDeliveryMan off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex273)
					{
						ProjectData.SetProjectError(ex273);
						Exception ex274 = ex273;
						ModUtlGlobalFunctions.ShowErrorMessage(ex274.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblHomeDeliveryMaster";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblHomeDeliveryMaster') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblHomeDeliveryMaster on insert into schemasnapshot.dbo.tblHomeDeliveryMaster (", dataRow[0]), ") select "), dataRow[0]), " from tblHomeDeliveryMaster set identity_insert schemasnapshot.dbo.tblHomeDeliveryMaster off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex275)
					{
						ProjectData.SetProjectError(ex275);
						Exception ex276 = ex275;
						ModUtlGlobalFunctions.ShowErrorMessage(ex276.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblHomeDeliveryDetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblHomeDeliveryDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblHomeDeliveryDetail on insert into schemasnapshot.dbo.tblHomeDeliveryDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblHomeDeliveryDetail set identity_insert schemasnapshot.dbo.tblHomeDeliveryDetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex277)
					{
						ProjectData.SetProjectError(ex277);
						Exception ex278 = ex277;
						ModUtlGlobalFunctions.ShowErrorMessage(ex278.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblRegularCustomers";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRegularCustomers') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblRegularCustomers on insert into schemasnapshot.dbo.tblRegularCustomers (", dataRow[0]), ") select "), dataRow[0]), " from tblRegularCustomers set identity_insert schemasnapshot.dbo.tblRegularCustomers off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex279)
					{
						ProjectData.SetProjectError(ex279);
						Exception ex280 = ex279;
						ModUtlGlobalFunctions.ShowErrorMessage(ex280.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblCouponMaster";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCouponMaster') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblCouponMaster on insert into schemasnapshot.dbo.tblCouponMaster (", dataRow[0]), ") select "), dataRow[0]), " from tblCouponMaster set identity_insert schemasnapshot.dbo.tblCouponMaster off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex281)
					{
						ProjectData.SetProjectError(ex281);
						Exception ex282 = ex281;
						ModUtlGlobalFunctions.ShowErrorMessage(ex282.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblCouponLineItemDtl";
				frmPrgBar.lblStatus.Text = "Copying tblCouponLineItemDtl";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCouponLineItemDtl') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblCouponLineItemDtl on insert into schemasnapshot.dbo.tblCouponLineItemDtl (", dataRow[0]), ") select "), dataRow[0]), " from tblCouponLineItemDtl set identity_insert schemasnapshot.dbo.tblCouponLineItemDtl off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex283)
					{
						ProjectData.SetProjectError(ex283);
						Exception ex284 = ex283;
						ModUtlGlobalFunctions.ShowErrorMessage(ex284.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblCouponDtl";
				frmPrgBar.lblStatus.Text = "Copying tblCouponDtl";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCouponDtl') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblCouponDtl on insert into schemasnapshot.dbo.tblCouponDtl (", dataRow[0]), ") select "), dataRow[0]), " from tblCouponDtl set identity_insert schemasnapshot.dbo.tblCouponDtl off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex285)
					{
						ProjectData.SetProjectError(ex285);
						Exception ex286 = ex285;
						ModUtlGlobalFunctions.ShowErrorMessage(ex286.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblregionwiseDefltSupp";
				frmPrgBar.lblStatus.Text = "Copying tblregionwiseDefltSupp";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblregionwiseDefltSupp') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblregionwiseDefltSupp on insert into schemasnapshot.dbo.tblregionwiseDefltSupp (", dataRow[0]), ") select "), dataRow[0]), " from tblregionwiseDefltSupp set identity_insert schemasnapshot.dbo.tblregionwiseDefltSupp off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex287)
					{
						ProjectData.SetProjectError(ex287);
						Exception ex288 = ex287;
						ModUtlGlobalFunctions.ShowErrorMessage(ex288.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblMOQ";
				frmPrgBar.lblStatus.Text = "Copying tblMOQ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMOQ') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into schemasnapshot.dbo.tblMOQ   (", dataRow[0]), ") select "), dataRow[0]), " from tblMOQ   ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex289)
					{
						ProjectData.SetProjectError(ex289);
						Exception ex290 = ex289;
						ModUtlGlobalFunctions.ShowErrorMessage(ex290.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblPersonInCharge";
				frmPrgBar.lblStatus.Text = "Copying tblPersonInCharge";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPersonInCharge') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblPersonInCharge on insert into schemasnapshot.dbo.tblPersonInCharge (", dataRow[0]), ") select "), dataRow[0]), " from tblPersonInCharge set identity_insert schemasnapshot.dbo.tblPersonInCharge off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex291)
					{
						ProjectData.SetProjectError(ex291);
						Exception ex292 = ex291;
						ModUtlGlobalFunctions.ShowErrorMessage(ex292.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblBlockPrdctsForSale";
				frmPrgBar.lblStatus.Text = "Copying tblBlockPrdctsForSale";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblBlockPrdctsForSale') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblBlockPrdctsForSale on insert into schemasnapshot.dbo.tblBlockPrdctsForSale (", dataRow[0]), ") select "), dataRow[0]), " from tblBlockPrdctsForSale set identity_insert schemasnapshot.dbo.tblBlockPrdctsForSale off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex293)
					{
						ProjectData.SetProjectError(ex293);
						Exception ex294 = ex293;
						ModUtlGlobalFunctions.ShowErrorMessage(ex294.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblTemplate";
				frmPrgBar.lblStatus.Text = "Copying tblTemplate";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTemplate') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblTemplate on insert into schemasnapshot.dbo.tblTemplate (", dataRow[0]), ") select "), dataRow[0]), " from tblTemplate set identity_insert schemasnapshot.dbo.tblTemplate off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex295)
					{
						ProjectData.SetProjectError(ex295);
						Exception ex296 = ex295;
						ModUtlGlobalFunctions.ShowErrorMessage(ex296.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblOrderDay";
				frmPrgBar.lblStatus.Text = "Copying tblOrderDay";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblOrderDay') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblOrderDay on insert into schemasnapshot.dbo.tblOrderDay (", dataRow[0]), ") select "), dataRow[0]), " from tblOrderDay set identity_insert schemasnapshot.dbo.tblOrderDay off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex297)
					{
						ProjectData.SetProjectError(ex297);
						Exception ex298 = ex297;
						ModUtlGlobalFunctions.ShowErrorMessage(ex298.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDetailTemplate";
				frmPrgBar.lblStatus.Text = "Copying tblDetailTemplate";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDetailTemplate') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDetailTemplate on insert into schemasnapshot.dbo.tblDetailTemplate (", dataRow[0]), ") select "), dataRow[0]), " from tblDetailTemplate set identity_insert schemasnapshot.dbo.tblDetailTemplate off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex299)
					{
						ProjectData.SetProjectError(ex299);
						Exception ex300 = ex299;
						ModUtlGlobalFunctions.ShowErrorMessage(ex300.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblSalesAssembly";
				frmPrgBar.lblStatus.Text = "Copying tblSalesAssembly";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesAssembly') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSalesAssembly on insert into schemasnapshot.dbo.tblSalesAssembly (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesAssembly set identity_insert schemasnapshot.dbo.tblSalesAssembly off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex301)
					{
						ProjectData.SetProjectError(ex301);
						Exception ex302 = ex301;
						ModUtlGlobalFunctions.ShowErrorMessage(ex302.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblSalesAdvanceOrdersAssembly";
				frmPrgBar.lblStatus.Text = "Copying tblSalesAdvanceOrdersAssembly";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesAdvanceOrdersAssembly') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSalesAdvanceOrdersAssembly on insert into schemasnapshot.dbo.tblSalesAdvanceOrdersAssembly (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesAdvanceOrdersAssembly set identity_insert schemasnapshot.dbo.tblSalesAdvanceOrdersAssembly off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex303)
					{
						ProjectData.SetProjectError(ex303);
						Exception ex304 = ex303;
						ModUtlGlobalFunctions.ShowErrorMessage(ex304.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblSalespersonCommission";
				frmPrgBar.lblStatus.Text = "Copying tblSalespersonCommission";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalespersonCommission') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSalespersonCommission on insert into schemasnapshot.dbo.tblSalespersonCommission (", dataRow[0]), ") select "), dataRow[0]), " from tblSalespersonCommission set identity_insert schemasnapshot.dbo.tblSalespersonCommission off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex305)
					{
						ProjectData.SetProjectError(ex305);
						Exception ex306 = ex305;
						ModUtlGlobalFunctions.ShowErrorMessage(ex306.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblMissedSale";
				frmPrgBar.lblStatus.Text = "Copying tblMissedSale";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMissedSale') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into schemasnapshot.dbo.tblMissedSale (", dataRow[0]), ") select "), dataRow[0]), " from tblMissedSale")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex307)
					{
						ProjectData.SetProjectError(ex307);
						Exception ex308 = ex307;
						ModUtlGlobalFunctions.ShowErrorMessage(ex308.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblTalkTimePin";
				frmPrgBar.lblStatus.Text = "Copying tblTalkTimePin";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTalkTimePin') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblTalkTimePin on insert into schemasnapshot.dbo.tblTalkTimePin (", dataRow[0]), ") select "), dataRow[0]), " from tblTalkTimePin set identity_insert schemasnapshot.dbo.tblTalkTimePin off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex309)
					{
						ProjectData.SetProjectError(ex309);
						Exception ex310 = ex309;
						ModUtlGlobalFunctions.ShowErrorMessage(ex310.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefNestedProductPriceShopBased";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefNestedProductPriceShopBased') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefNestedProductPriceShopBased on insert into schemasnapshot.dbo.tblDefNestedProductPriceShopBased (", dataRow[0]), ") select "), dataRow[0]), " from tblDefNestedProductPriceShopBased set identity_insert schemasnapshot.dbo.tblDefNestedProductPriceShopBased off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex311)
					{
						ProjectData.SetProjectError(ex311);
						Exception ex312 = ex311;
						ModUtlGlobalFunctions.ShowErrorMessage(ex312.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefcardtype";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefcardtype') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldefcardtype on insert into schemasnapshot.dbo.tbldefcardtype (", dataRow[0]), ") select "), dataRow[0]), " from tbldefcardtype set identity_insert schemasnapshot.dbo.tbldefcardtype off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex313)
					{
						ProjectData.SetProjectError(ex313);
						Exception ex314 = ex313;
						ModUtlGlobalFunctions.ShowErrorMessage(ex314.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGiftCardRegions";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGiftCardRegions') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGiftCardRegions on insert into schemasnapshot.dbo.tblGiftCardRegions (", dataRow[0]), ") select "), dataRow[0]), " from tblGiftCardRegions set identity_insert schemasnapshot.dbo.tblGiftCardRegions off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex315)
					{
						ProjectData.SetProjectError(ex315);
						Exception ex316 = ex315;
						ModUtlGlobalFunctions.ShowErrorMessage(ex316.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefCards";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefCards') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldefCards on insert into schemasnapshot.dbo.tbldefCards (", dataRow[0]), ") select "), dataRow[0]), " from tbldefCards set identity_insert schemasnapshot.dbo.tbldefCards off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex317)
					{
						ProjectData.SetProjectError(ex317);
						Exception ex318 = ex317;
						ModUtlGlobalFunctions.ShowErrorMessage(ex318.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGiftCardLedger";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGiftCardLedger') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblGiftCardLedger (", dataRow[0]), ") select "), dataRow[0]), " from tblGiftCardLedger ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex319)
					{
						ProjectData.SetProjectError(ex319);
						Exception ex320 = ex319;
						ModUtlGlobalFunctions.ShowErrorMessage(ex320.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGiftCardTender";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGiftCardTender') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblGiftCardTender (", dataRow[0]), ") select "), dataRow[0]), " from tblGiftCardTender ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex321)
					{
						ProjectData.SetProjectError(ex321);
						Exception ex322 = ex321;
						ModUtlGlobalFunctions.ShowErrorMessage(ex322.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefNestedProductPriceCustomerBased";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefNestedProductPriceCustomerBased') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefNestedProductPriceCustomerBased on insert into schemasnapshot.dbo.tblDefNestedProductPriceCustomerBased (", dataRow[0]), ") select "), dataRow[0]), " from tblDefNestedProductPriceCustomerBased set identity_insert schemasnapshot.dbo.tblDefNestedProductPriceCustomerBased off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex323)
					{
						ProjectData.SetProjectError(ex323);
						Exception ex324 = ex323;
						ModUtlGlobalFunctions.ShowErrorMessage(ex324.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblCashTenders";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCashTenders') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					if (lstShops.SelectedIDs.Length > 0)
					{
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblCashTenders on insert into schemasnapshot.dbo.tblCashTenders (", dataRow[0]), ") select "), dataRow[0]), " from tblCashTenders where ShopId in("), lstShops.SelectedIDs), ") set identity_insert schemasnapshot.dbo.tblCashTenders off")));
					}
					else
					{
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblCashTenders on insert into schemasnapshot.dbo.tblCashTenders (", dataRow[0]), ") select "), dataRow[0]), " from tblCashTenders set identity_insert schemasnapshot.dbo.tblCashTenders off")));
					}
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex325)
					{
						ProjectData.SetProjectError(ex325);
						Exception ex326 = ex325;
						ModUtlGlobalFunctions.ShowErrorMessage(ex326.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying TblDefReturnReasons";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.TblDefReturnReasons') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					if (lstShops.SelectedIDs.Length > 0)
					{
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.TblDefReturnReasons on insert into schemasnapshot.dbo.TblDefReturnReasons (", dataRow[0]), ") select "), dataRow[0]), " from TblDefReturnReasons set identity_insert schemasnapshot.dbo.TblDefReturnReasons off")));
					}
					else
					{
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.TblDefReturnReasons on insert into schemasnapshot.dbo.TblDefReturnReasons (", dataRow[0]), ") select "), dataRow[0]), " from TblDefReturnReasons set identity_insert schemasnapshot.dbo.TblDefReturnReasons off")));
					}
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex327)
					{
						ProjectData.SetProjectError(ex327);
						Exception ex328 = ex327;
						ModUtlGlobalFunctions.ShowErrorMessage(ex328.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblPromotionProducts ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPromotionProducts') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblPromotionProducts on insert into schemasnapshot.dbo.tblPromotionProducts (", dataRow[0]), ") select "), dataRow[0]), " from tblPromotionProducts set identity_insert schemasnapshot.dbo.tblPromotionProducts off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex329)
					{
						ProjectData.SetProjectError(ex329);
						Exception ex330 = ex329;
						ModUtlGlobalFunctions.ShowErrorMessage(ex330.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefTourCompanies ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTourCompanies') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefTourCompanies on insert into schemasnapshot.dbo.tblDefTourCompanies (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTourCompanies set identity_insert schemasnapshot.dbo.tblDefTourCompanies off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex331)
					{
						ProjectData.SetProjectError(ex331);
						Exception ex332 = ex331;
						ModUtlGlobalFunctions.ShowErrorMessage(ex332.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefTourLeaders ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTourLeaders') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefTourLeaders on insert into schemasnapshot.dbo.tblDefTourLeaders (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTourLeaders set identity_insert schemasnapshot.dbo.tblDefTourLeaders off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex333)
					{
						ProjectData.SetProjectError(ex333);
						Exception ex334 = ex333;
						ModUtlGlobalFunctions.ShowErrorMessage(ex334.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefTourGuides ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTourGuides') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefTourGuides on insert into schemasnapshot.dbo.tblDefTourGuides (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTourGuides set identity_insert schemasnapshot.dbo.tblDefTourGuides off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex335)
					{
						ProjectData.SetProjectError(ex335);
						Exception ex336 = ex335;
						ModUtlGlobalFunctions.ShowErrorMessage(ex336.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefTourBusDrivers ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTourBusDrivers') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefTourBusDrivers on insert into schemasnapshot.dbo.tblDefTourBusDrivers (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTourBusDrivers set identity_insert schemasnapshot.dbo.tblDefTourBusDrivers off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex337)
					{
						ProjectData.SetProjectError(ex337);
						Exception ex338 = ex337;
						ModUtlGlobalFunctions.ShowErrorMessage(ex338.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefRegisterTransports ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefRegisterTransports') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldefRegisterTransports on insert into schemasnapshot.dbo.tbldefRegisterTransports (", dataRow[0]), ") select "), dataRow[0]), " from tbldefRegisterTransports set identity_insert schemasnapshot.dbo.tbldefRegisterTransports off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex339)
					{
						ProjectData.SetProjectError(ex339);
						Exception ex340 = ex339;
						ModUtlGlobalFunctions.ShowErrorMessage(ex340.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblLogisticPartner ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblLogisticPartner') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblLogisticPartner on insert into schemasnapshot.dbo.tblLogisticPartner (", dataRow[0]), ") select "), dataRow[0]), " from tblLogisticPartner set identity_insert schemasnapshot.dbo.tblLogisticPartner off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex341)
					{
						ProjectData.SetProjectError(ex341);
						Exception ex342 = ex341;
						ModUtlGlobalFunctions.ShowErrorMessage(ex342.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefTourCommissions ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTourCommissions') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefTourCommissions on insert into schemasnapshot.dbo.tblDefTourCommissions (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTourCommissions set identity_insert schemasnapshot.dbo.tblDefTourCommissions off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex343)
					{
						ProjectData.SetProjectError(ex343);
						Exception ex344 = ex343;
						ModUtlGlobalFunctions.ShowErrorMessage(ex344.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblRackAllocation ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRackAllocation') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into schemasnapshot.dbo.tblRackAllocation (", dataRow[0]), ") select "), dataRow[0]), " from tblRackAllocation")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex345)
					{
						ProjectData.SetProjectError(ex345);
						Exception ex346 = ex345;
						ModUtlGlobalFunctions.ShowErrorMessage(ex346.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefRacks";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefRacks') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefRacks on insert into schemasnapshot.dbo.tblDefRacks (", dataRow[0]), ") select "), dataRow[0]), " from tblDefRacks set identity_insert schemasnapshot.dbo.tblDefRacks off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex347)
					{
						ProjectData.SetProjectError(ex347);
						Exception ex348 = ex347;
						ModUtlGlobalFunctions.ShowErrorMessage(ex348.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PB.Value++;
				frmPrgBar.lblMain.Text = "Copying tblSalesDeletedLog";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesDeletedLog') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSalesDeletedLog on insert into schemasnapshot.dbo.tblSalesDeletedLog (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesDeletedLog set identity_insert schemasnapshot.dbo.tblSalesDeletedLog off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex349)
					{
						ProjectData.SetProjectError(ex349);
						Exception ex350 = ex349;
						ModUtlGlobalFunctions.ShowErrorMessage(ex350.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblVendorCost ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblVendorCost') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblVendorCost on insert into schemasnapshot.dbo.tblVendorCost (", dataRow[0]), ") select "), dataRow[0]), " from tblVendorCost set identity_insert schemasnapshot.dbo.tblVendorCost off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex351)
					{
						ProjectData.SetProjectError(ex351);
						Exception ex352 = ex351;
						ModUtlGlobalFunctions.ShowErrorMessage(ex352.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefAdjustmentReason ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefAdjustmentReason') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefAdjustmentReason on insert into schemasnapshot.dbo.tblDefAdjustmentReason (", dataRow[0]), ") select "), dataRow[0]), " from tblDefAdjustmentReason set identity_insert schemasnapshot.dbo.tblDefAdjustmentReason off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex353)
					{
						ProjectData.SetProjectError(ex353);
						Exception ex354 = ex353;
						ModUtlGlobalFunctions.ShowErrorMessage(ex354.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCustomerFeedback";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCustomerFeedback') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefCustomerFeedback on insert into schemasnapshot.dbo.tblDefCustomerFeedback (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCustomerFeedback set identity_insert schemasnapshot.dbo.tblDefCustomerFeedback off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex355)
					{
						ProjectData.SetProjectError(ex355);
						Exception ex356 = ex355;
						ModUtlGlobalFunctions.ShowErrorMessage(ex356.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefOrderType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefOrderType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefOrderType on insert into schemasnapshot.dbo.tblDefOrderType (", dataRow[0]), ") select "), dataRow[0]), " from tblDefOrderType set identity_insert schemasnapshot.dbo.tblDefOrderType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex357)
					{
						ProjectData.SetProjectError(ex357);
						Exception ex358 = ex357;
						ModUtlGlobalFunctions.ShowErrorMessage(ex358.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefBuyingpurpose";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefBuyingpurpose') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefBuyingpurpose on insert into schemasnapshot.dbo.tblDefBuyingpurpose (", dataRow[0]), ") select "), dataRow[0]), " from tblDefBuyingpurpose set identity_insert schemasnapshot.dbo.tblDefBuyingpurpose off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex359)
					{
						ProjectData.SetProjectError(ex359);
						Exception ex360 = ex359;
						ModUtlGlobalFunctions.ShowErrorMessage(ex360.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSalespersonCommissionSlab";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalespersonCommissionSlab') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSalespersonCommissionSlab on insert into schemasnapshot.dbo.tblSalespersonCommissionSlab (", dataRow[0]), ") select "), dataRow[0]), " from tblSalespersonCommissionSlab set identity_insert schemasnapshot.dbo.tblSalespersonCommissionSlab off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex361)
					{
						ProjectData.SetProjectError(ex361);
						Exception ex362 = ex361;
						ModUtlGlobalFunctions.ShowErrorMessage(ex362.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblsalespersoncommissionslabdetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsalespersoncommissionslabdetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblsalespersoncommissionslabdetail on insert into schemasnapshot.dbo.tblsalespersoncommissionslabdetail (", dataRow[0]), ") select "), dataRow[0]), " from tblsalespersoncommissionslabdetail set identity_insert schemasnapshot.dbo.tblsalespersoncommissionslabdetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex363)
					{
						ProjectData.SetProjectError(ex363);
						Exception ex364 = ex363;
						ModUtlGlobalFunctions.ShowErrorMessage(ex364.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblLicense";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmultirowdata') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblmultirowdata on insert into schemasnapshot.dbo.tblmultirowdata (", dataRow[0]), ") select "), dataRow[0]), " from tblmultirowdata set identity_insert schemasnapshot.dbo.tblmultirowdata off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex365)
					{
						ProjectData.SetProjectError(ex365);
						Exception ex366 = ex365;
						ModUtlGlobalFunctions.ShowErrorMessage(ex366.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblMRPO";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMRPO') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblMRPO (", dataRow[0]), ") select "), dataRow[0]), " from tblMRPO  where 1 = 1  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex367)
					{
						ProjectData.SetProjectError(ex367);
						Exception ex368 = ex367;
						ModUtlGlobalFunctions.ShowErrorMessage(ex368.Message);
						ProjectData.ClearProjectError();
					}
				}
				frmPrgBar.lblMain.Text = "Copying tblProductGroups";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblProductGroups') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblProductGroups on insert into schemasnapshot.dbo.tblProductGroups (", dataRow[0]), ") select "), dataRow[0]), " from tblProductGroups set identity_insert schemasnapshot.dbo.tblProductGroups off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex369)
					{
						ProjectData.SetProjectError(ex369);
						Exception ex370 = ex369;
						ModUtlGlobalFunctions.ShowErrorMessage(ex370.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblRPO";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRPO') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblRPO (", dataRow[0]), ") select "), dataRow[0]), " from tblRPO  where 1 = 1  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex371)
					{
						ProjectData.SetProjectError(ex371);
						Exception ex372 = ex371;
						ModUtlGlobalFunctions.ShowErrorMessage(ex372.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblRPODetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRPODetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblRPODetail (", dataRow[0]), ") select "), dataRow[0]), " from tblRPODetail  where 1 = 1  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex373)
					{
						ProjectData.SetProjectError(ex373);
						Exception ex374 = ex373;
						ModUtlGlobalFunctions.ShowErrorMessage(ex374.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
			}
			catch (Exception ex375)
			{
				ProjectData.SetProjectError(ex375);
				Exception ex376 = ex375;
				ModUtlGlobalFunctions.ShowErrorMessage(ex376.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void AddGLConfigTableData()
	{
		checked
		{
			try
			{
				frmPrgBar.lblMain.Text = "Copying tblGLSecurityControlRight";
				frmPrgBar.PB.Maximum++;
				DataRow dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSecurityControlRight') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGLSecurityControlRight on insert into schemasnapshot.dbo.tblGLSecurityControlRight (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSecurityControlRight set identity_insert schemasnapshot.dbo.tblGLSecurityControlRight off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLSecurityFormControl";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSecurityFormControl') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGLSecurityFormControl on insert into schemasnapshot.dbo.tblGLSecurityFormControl (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSecurityFormControl set identity_insert schemasnapshot.dbo.tblGLSecurityFormControl off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLConfiguration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLConfiguration') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGLConfiguration on insert into schemasnapshot.dbo.tblGLConfiguration (", dataRow[0]), ") select "), dataRow[0]), " from tblGLConfiguration set identity_insert schemasnapshot.dbo.tblGLConfiguration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblCashBankClosing";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCashBankClosing') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblCashBankClosing on insert into schemasnapshot.dbo.tblCashBankClosing (", dataRow[0]), ") select "), dataRow[0]), " from tblCashBankClosing set identity_insert schemasnapshot.dbo.tblCashBankClosing off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboGlVoucherType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboGlVoucherType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.cboGlVoucherType on insert into schemasnapshot.dbo.cboGlVoucherType (", dataRow[0]), ") select "), dataRow[0]), " from cboGlVoucherType set identity_insert schemasnapshot.dbo.cboGlVoucherType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlCOAMain";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlCOAMain') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGlCOAMain on insert into schemasnapshot.dbo.tblGlCOAMain (", dataRow[0]), ") select "), dataRow[0]), " from tblGlCOAMain set identity_insert schemasnapshot.dbo.tblGlCOAMain off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						ModUtlGlobalFunctions.ShowErrorMessage(ex12.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlCOAMainSub";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlCOAMainSub') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGlCOAMainSub on insert into schemasnapshot.dbo.tblGlCOAMainSub (", dataRow[0]), ") select "), dataRow[0]), " from tblGlCOAMainSub set identity_insert schemasnapshot.dbo.tblGlCOAMainSub off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex13)
					{
						ProjectData.SetProjectError(ex13);
						Exception ex14 = ex13;
						ModUtlGlobalFunctions.ShowErrorMessage(ex14.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlCOAMainSubSub";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlCOAMainSubSub') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGlCOAMainSubSub on insert into schemasnapshot.dbo.tblGlCOAMainSubSub (", dataRow[0]), ") select "), dataRow[0]), " from tblGlCOAMainSubSub set identity_insert schemasnapshot.dbo.tblGlCOAMainSubSub off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex15)
					{
						ProjectData.SetProjectError(ex15);
						Exception ex16 = ex15;
						ModUtlGlobalFunctions.ShowErrorMessage(ex16.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlCOAMainSubSubDetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlCOAMainSubSubDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGlCOAMainSubSubDetail on insert into schemasnapshot.dbo.tblGlCOAMainSubSubDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblGlCOAMainSubSubDetail set identity_insert schemasnapshot.dbo.tblGlCOAMainSubSubDetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex17)
					{
						ProjectData.SetProjectError(ex17);
						Exception ex18 = ex17;
						ModUtlGlobalFunctions.ShowErrorMessage(ex18.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlDefFinancialYear";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlDefFinancialYear') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGlDefFinancialYear on insert into schemasnapshot.dbo.tblGlDefFinancialYear (", dataRow[0]), ") select "), dataRow[0]), " from tblGlDefFinancialYear set identity_insert schemasnapshot.dbo.tblGlDefFinancialYear off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex19)
					{
						ProjectData.SetProjectError(ex19);
						Exception ex20 = ex19;
						ModUtlGlobalFunctions.ShowErrorMessage(ex20.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlDefFinancialYearStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlDefFinancialYearStatus') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGlDefFinancialYearStatus on insert into schemasnapshot.dbo.tblGlDefFinancialYearStatus (", dataRow[0]), ") select "), dataRow[0]), " from tblGlDefFinancialYearStatus set identity_insert schemasnapshot.dbo.tblGlDefFinancialYearStatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex21)
					{
						ProjectData.SetProjectError(ex21);
						Exception ex22 = ex21;
						ModUtlGlobalFunctions.ShowErrorMessage(ex22.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlDefGLCostCenter";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlDefGLCostCenter') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGlDefGLCostCenter on insert into schemasnapshot.dbo.tblGlDefGLCostCenter (", dataRow[0]), ") select "), dataRow[0]), " from tblGlDefGLCostCenter set identity_insert schemasnapshot.dbo.tblGlDefGLCostCenter off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex23)
					{
						ProjectData.SetProjectError(ex23);
						Exception ex24 = ex23;
						ModUtlGlobalFunctions.ShowErrorMessage(ex24.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlDefGLNotes";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlDefGLNotes') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGlDefGLNotes on insert into schemasnapshot.dbo.tblGlDefGLNotes (", dataRow[0]), ") select "), dataRow[0]), " from tblGlDefGLNotes set identity_insert schemasnapshot.dbo.tblGlDefGLNotes off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex25)
					{
						ProjectData.SetProjectError(ex25);
						Exception ex26 = ex25;
						ModUtlGlobalFunctions.ShowErrorMessage(ex26.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlDefLocation";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlDefLocation') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGlDefLocation on insert into schemasnapshot.dbo.tblGlDefLocation (", dataRow[0]), ") select "), dataRow[0]), " from tblGlDefLocation set identity_insert schemasnapshot.dbo.tblGlDefLocation off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex27)
					{
						ProjectData.SetProjectError(ex27);
						Exception ex28 = ex27;
						ModUtlGlobalFunctions.ShowErrorMessage(ex28.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlDefVoucherType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlDefVoucherType') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGlDefVoucherType on insert into schemasnapshot.dbo.tblGlDefVoucherType (", dataRow[0]), ") select "), dataRow[0]), " from tblGlDefVoucherType set identity_insert schemasnapshot.dbo.tblGlDefVoucherType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex29)
					{
						ProjectData.SetProjectError(ex29);
						Exception ex30 = ex29;
						ModUtlGlobalFunctions.ShowErrorMessage(ex30.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLSecurityForm";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSecurityForm') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGLSecurityForm on insert into schemasnapshot.dbo.tblGLSecurityForm (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSecurityForm set identity_insert schemasnapshot.dbo.tblGLSecurityForm off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex31)
					{
						ProjectData.SetProjectError(ex31);
						Exception ex32 = ex31;
						ModUtlGlobalFunctions.ShowErrorMessage(ex32.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLSecurityGroup";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSecurityGroup') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGLSecurityGroup on insert into schemasnapshot.dbo.tblGLSecurityGroup (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSecurityGroup set identity_insert schemasnapshot.dbo.tblGLSecurityGroup off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex33)
					{
						ProjectData.SetProjectError(ex33);
						Exception ex34 = ex33;
						ModUtlGlobalFunctions.ShowErrorMessage(ex34.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLSecurityUser";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSecurityUser') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGLSecurityUser on insert into schemasnapshot.dbo.tblGLSecurityUser (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSecurityUser set identity_insert schemasnapshot.dbo.tblGLSecurityUser off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex35)
					{
						ProjectData.SetProjectError(ex35);
						Exception ex36 = ex35;
						ModUtlGlobalFunctions.ShowErrorMessage(ex36.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLSecurityUserLocation";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSecurityUserLocation') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGLSecurityUserLocation on insert into schemasnapshot.dbo.tblGLSecurityUserLocation (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSecurityUserLocation set identity_insert schemasnapshot.dbo.tblGLSecurityUserLocation off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex37)
					{
						ProjectData.SetProjectError(ex37);
						Exception ex38 = ex37;
						ModUtlGlobalFunctions.ShowErrorMessage(ex38.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSupplierClosingBalance";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSupplierClosingBalance') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSupplierClosingBalance on insert into schemasnapshot.dbo.tblSupplierClosingBalance (", dataRow[0]), ") select "), dataRow[0]), " from tblSupplierClosingBalance set identity_insert schemasnapshot.dbo.tblSupplierClosingBalance off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex39)
					{
						ProjectData.SetProjectError(ex39);
						Exception ex40 = ex39;
						ModUtlGlobalFunctions.ShowErrorMessage(ex40.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
			}
			catch (Exception ex41)
			{
				ProjectData.SetProjectError(ex41);
				Exception ex42 = ex41;
				ModUtlGlobalFunctions.ShowErrorMessage(ex42.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public object TransferModuleWiseData()
	{
		checked
		{
			try
			{
				frmPrgBar.PB.Value = 0;
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying Products";
				frmPrgBar.PB.Maximum++;
				DataRow dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProducts') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefProducts on insert into schemasnapshot.dbo.tblDefProducts (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProducts where 1=1 ")));
					if (dtpProductFrom.Checked)
					{
						strSQL.AppendLine("and Creation_Date >='" + dtpProductFrom.Value.Date.ToString("yyyy-MM-dd") + "'");
					}
					if (dtpProductTo.Checked)
					{
						strSQL.AppendLine("and Creation_Date <='" + dtpProductTo.Value.Date.ToString("yyyy-MM-dd") + "'");
					}
					strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblDefProducts off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblProductItem";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblProductItem') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblProductItem on insert into schemasnapshot.dbo.tblProductItem (", dataRow[0]), ") select "), dataRow[0]), " from tblProductItem where Product_id in(Select Product_id from schemasnapshot.dbo.tbldefProducts )")));
					strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblProductItem off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblDefProductPrice";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductPrice') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefProductPrice on insert into schemasnapshot.dbo.tblDefProductPrice (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductPrice where Product_Item_ID in(Select Product_Item_ID from schemasnapshot.dbo.tblProductItem) set identity_insert schemasnapshot.dbo.tblDefProductPrice off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblShopProductInventory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopProductInventory') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblShopProductInventory (", dataRow[0]), ") select "), dataRow[0]), " from tblShopProductInventory  where 1 = 1  ")));
					if (lstShops.SelectedIDs.Length > 0)
					{
						strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
					}
					strSQL.AppendLine(" and  product_item_id in(select product_item_id from schemasnapshot.dbo.tblProductItem)");
					strSQL.AppendLine(" ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				if (chkPurchase.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblsupplierinvoice";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsupplierinvoice') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblsupplierinvoice (", dataRow[0]), ") select "), dataRow[0]), " from tblsupplierinvoice  where 1 = 1  ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpPurchaseFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(invoice_date,11),102),102) >='" + dtpPurchaseFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpPurchaseTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(invoice_date,11),102),102) <='" + dtpPurchaseTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						strSQL.AppendLine("  ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex9)
						{
							ProjectData.SetProjectError(ex9);
							Exception ex10 = ex9;
							ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblProductionInventory\"";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblProductionInventory') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblProductionInventory (", dataRow[0]), ") select "), dataRow[0]), " from tblProductionInventory  where 1 = 1  ")));
						strSQL.AppendLine(" and Batch_no in (select batch_no from schemasnapshot.dbo.tblsupplierinvoice) and shop_id in (select shop_id from schemasnapshot.dbo.tblsupplierinvoice) and batch_type = 'Purchase'");
						strSQL.AppendLine("  ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex11)
						{
							ProjectData.SetProjectError(ex11);
							Exception ex12 = ex11;
							ModUtlGlobalFunctions.ShowErrorMessage(ex12.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					frmPrgBar.lblMain.Text = "Copying adjustmentmaster";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.adjustmentmaster') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.adjustmentmaster on insert into schemasnapshot.dbo.adjustmentmaster (", dataRow[0]), ") select "), dataRow[0]), " from adjustmentmaster set identity_insert schemasnapshot.dbo.adjustmentmaster off")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex13)
						{
							ProjectData.SetProjectError(ex13);
							Exception ex14 = ex13;
							ModUtlGlobalFunctions.ShowErrorMessage(ex14.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PB.Value++;
					frmPrgBar.lblMain.Text = "Copying adjustmentdetail";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.adjustmentdetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.adjustmentdetail on insert into schemasnapshot.dbo.adjustmentdetail (", dataRow[0]), ") select "), dataRow[0]), " from adjustmentdetail set identity_insert schemasnapshot.dbo.adjustmentdetail off")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex15)
						{
							ProjectData.SetProjectError(ex15);
							Exception ex16 = ex15;
							ModUtlGlobalFunctions.ShowErrorMessage(ex16.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PB.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblSerializedInventory\"\"";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSerializedInventory') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblSerializedInventory (", dataRow[0]), ") select "), dataRow[0]), " from tblSerializedInventory  where 1 = 1  ")));
						strSQL.AppendLine(" and BatchNo in (select batch_no from schemasnapshot.dbo.tblsupplierinvoice) and ShopID in (select shop_id from schemasnapshot.dbo.tblsupplierinvoice)");
						strSQL.AppendLine("  ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex17)
						{
							ProjectData.SetProjectError(ex17);
							Exception ex18 = ex17;
							ModUtlGlobalFunctions.ShowErrorMessage(ex18.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblSupplierAccounts";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSupplierAccounts') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblSupplierAccounts (", dataRow[0]), ") select "), dataRow[0]), " from tblSupplierAccounts  where 1 = 1  ")));
						strSQL.AppendLine(" and transaction_id in (select Invoice_ID from schemasnapshot.dbo.tblsupplierinvoice) and shop_id in (select shop_id from schemasnapshot.dbo.tblsupplierinvoice) and transaction_type = 'Purchase' ");
						strSQL.AppendLine("  ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex19)
						{
							ProjectData.SetProjectError(ex19);
							Exception ex20 = ex19;
							ModUtlGlobalFunctions.ShowErrorMessage(ex20.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblAccountTransaction";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblAccountTransactions') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblAccountTransactions (", dataRow[0]), ") select "), dataRow[0]), " from tblAccountTransactions where Credit_for in('Vendor Cash Purchase')  ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpPurchaseFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(transaction_date,11),102),102) >='" + dtpPurchaseFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpPurchaseTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(transaction_date,11),102),102) <='" + dtpPurchaseTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex21)
						{
							ProjectData.SetProjectError(ex21);
							Exception ex22 = ex21;
							ModUtlGlobalFunctions.ShowErrorMessage(ex22.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblGRNPosting";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGRNPosting') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert SchemaSnapShot.dbo.tblGRNPosting ON  insert into schemasnapshot.dbo.tblGRNPosting (", dataRow[0]), ") select "), dataRow[0]), " from tblGRNPosting set identity_insert SchemaSnapShot.dbo.tblGRNPosting Off ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex23)
						{
							ProjectData.SetProjectError(ex23);
							Exception ex24 = ex23;
							ModUtlGlobalFunctions.ShowErrorMessage(ex24.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				if (chkPurchaseOrders.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblPurchaseOrders";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPurchaseOrders') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblPurchaseOrders (", dataRow[0]), ") select "), dataRow[0]), " from tblPurchaseOrders  where 1 = 1  ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpPurchaseOrderFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(po_date,11),102),102) >='" + dtpPurchaseOrderFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpPurchaseOrderTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(po_date,11),102),102) <='" + dtpPurchaseOrderTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex25)
						{
							ProjectData.SetProjectError(ex25);
							Exception ex26 = ex25;
							ModUtlGlobalFunctions.ShowErrorMessage(ex26.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblPurchaseOrderDetail";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPurchaseOrderDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblPurchaseOrderDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblPurchaseOrderDetail  where 1 = 1  ")));
						strSQL.AppendLine(" and po_id in (select po_id from schemasnapshot.dbo.tblPurchaseOrders) and shop_id in (select shop_id from schemasnapshot.dbo.tblPurchaseOrders) ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex27)
						{
							ProjectData.SetProjectError(ex27);
							Exception ex28 = ex27;
							ModUtlGlobalFunctions.ShowErrorMessage(ex28.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblPOBudgetLimit";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPOBudgetLimit') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" set identity_insert schemasnapshot.dbo.tblPOBudgetLimit on insert into schemasnapshot.dbo.tblPOBudgetLimit (", dataRow[0]), ") select "), dataRow[0]), " from tblPOBudgetLimit set identity_insert schemasnapshot.dbo.tblPOBudgetLimit off ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex29)
						{
							ProjectData.SetProjectError(ex29);
							Exception ex30 = ex29;
							ModUtlGlobalFunctions.ShowErrorMessage(ex30.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				if (chkCustomerClaims.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblExchangeRequests";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblExchangeRequests') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblExchangeRequests (", dataRow[0]), ") select "), dataRow[0]), " from tblExchangeRequests  where 1 = 1  ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpClaimFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Issue_date,11),102),102) >='" + dtpClaimFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpClaimTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(issue_date,11),102),102) <='" + dtpClaimTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex31)
						{
							ProjectData.SetProjectError(ex31);
							Exception ex32 = ex31;
							ModUtlGlobalFunctions.ShowErrorMessage(ex32.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblExchangeRequestItems";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblExchangeRequestItems') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblExchangeRequestItems (", dataRow[0]), ") select "), dataRow[0]), " from tblExchangeRequestItems  where 1 = 1  ")));
						strSQL.AppendLine(" and erf_id in (select erf_id from schemasnapshot.dbo.tblExchangeRequests) and shop_id in (select shop_id from schemasnapshot.dbo.tblExchangeRequests) ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex33)
						{
							ProjectData.SetProjectError(ex33);
							Exception ex34 = ex33;
							ModUtlGlobalFunctions.ShowErrorMessage(ex34.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				if (chkSales.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblsales";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsales') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblsales (", dataRow[0]), ") select "), dataRow[0]), " from tblsales  where 1 = 1  ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpSalesFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(sale_date,11),102),102) >='" + dtpSalesFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpSalesTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(sale_date,11),102),102) <='" + dtpSalesTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex35)
						{
							ProjectData.SetProjectError(ex35);
							Exception ex36 = ex35;
							ModUtlGlobalFunctions.ShowErrorMessage(ex36.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					frmPrgBar.lblMain.Text = "Copying tblSalesHolding";
					frmPrgBar.lblStatus.Text = "Copying tblSalesHolding";
					frmPrgBar.PBMain.Maximum++;
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesHolding') ) a select @str ");
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSalesHolding on insert into schemasnapshot.dbo.tblSalesHolding (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesHolding where 1 = 1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpSalesFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(sale_date,11),102),102) >='" + dtpSalesFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpSalesTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(sale_date,11),102),102) <='" + dtpSalesTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						strSQL.AppendLine("set identity_insert schemasnapshot.dbo.tblSalesHolding off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex37)
						{
							ProjectData.SetProjectError(ex37);
							Exception ex38 = ex37;
							ModUtlGlobalFunctions.ShowErrorMessage(ex38.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblsaleslineitemsHolding";
					frmPrgBar.PBMain.Maximum++;
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsaleslineitemsHolding') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" set identity_insert schemasnapshot.dbo.tblsaleslineitemsHolding on  insert into schemasnapshot.dbo.tblsaleslineitemsHolding (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesLineItemsHolding where sale_id in (select Sale_id from schemasnapshot.dbo.tblsalesHolding) and shop_id in (select shop_id from schemasnapshot.dbo.tblsalesHolding) set identity_insert schemasnapshot.dbo.tblsaleslineitemsHolding off ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex39)
						{
							ProjectData.SetProjectError(ex39);
							Exception ex40 = ex39;
							ModUtlGlobalFunctions.ShowErrorMessage(ex40.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblsaleslineitems";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesLineItems') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblSalesLineItems (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesLineItems where sale_id in (select Sale_id from schemasnapshot.dbo.tblsales) and shop_id in (select shop_id from schemasnapshot.dbo.tblsales)  ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex41)
						{
							ProjectData.SetProjectError(ex41);
							Exception ex42 = ex41;
							ModUtlGlobalFunctions.ShowErrorMessage(ex42.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblOneLoadDetails";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblOneLoadDetails') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblOneLoadDetails (", dataRow[0]), ") select "), dataRow[0]), " from tblOneLoadDetails where sale_id in (select Sale_id from schemasnapshot.dbo.tblsales) and shop_id in (select shop_id from schemasnapshot.dbo.tblsales)  ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex43)
						{
							ProjectData.SetProjectError(ex43);
							Exception ex44 = ex43;
							ModUtlGlobalFunctions.ShowErrorMessage(ex44.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblcreditcardinfo";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblcreditcardinfo') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert SchemaSnapShot.dbo.tblcreditcardinfo ON  insert into schemasnapshot.dbo.tblcreditcardinfo (", dataRow[0]), ") select "), dataRow[0]), " from tblcreditcardinfo where sale_id in (select Sale_id from schemasnapshot.dbo.tblsales) and shop_id in (select shop_id from schemasnapshot.dbo.tblsales) set identity_insert SchemaSnapShot.dbo.tblcreditcardinfo Off ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex45)
						{
							ProjectData.SetProjectError(ex45);
							Exception ex46 = ex45;
							ModUtlGlobalFunctions.ShowErrorMessage(ex46.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblSalesCashTenders";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesCashTenders') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblSalesCashTenders (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesCashTenders where SaleId in (select Sale_id as [SaleId] from schemasnapshot.dbo.tblsales) and ShopId in (select distinct shop_id as [ShopId] from schemasnapshot.dbo.tblsales)  ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex47)
						{
							ProjectData.SetProjectError(ex47);
							Exception ex48 = ex47;
							ModUtlGlobalFunctions.ShowErrorMessage(ex48.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblSalesNPTill";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesNPTill') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSalesNPTill on insert into schemasnapshot.dbo.tblSalesNPTill (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesNPTill where 1=1  ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpSalesFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(sale_date,11),102),102) >='" + dtpSalesFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpSalesTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(sale_date,11),102),102) <='" + dtpSalesTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblSalesNPTill off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex49)
						{
							ProjectData.SetProjectError(ex49);
							Exception ex50 = ex49;
							ModUtlGlobalFunctions.ShowErrorMessage(ex50.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblSalesLineItemsNPTill";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesLineItemsNPTill') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSalesLineItemsNPTill on insert into schemasnapshot.dbo.tblSalesLineItemsNPTill (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesLineItemsNPTill where sale_id in (select Sale_id from schemasnapshot.dbo.tblSalesNPTill) and shop_id in (select shop_id from schemasnapshot.dbo.tblSalesNPTill)  ")));
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblSalesLineItemsNPTill off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex51)
						{
							ProjectData.SetProjectError(ex51);
							Exception ex52 = ex51;
							ModUtlGlobalFunctions.ShowErrorMessage(ex52.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying Sale Enteries from Accounting ";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblAccountTransactions') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblAccountTransactions (", dataRow[0]), ") select "), dataRow[0]), " from tblAccountTransactions where Credit_for in('Credit Sales', 'Cash Sales', 'Customer Sales') ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpSalesFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(transaction_date,11),102),102) >='" + dtpSalesFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpSalesTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(transaction_date,11),102),102) <='" + dtpSalesTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex53)
						{
							ProjectData.SetProjectError(ex53);
							Exception ex54 = ex53;
							ModUtlGlobalFunctions.ShowErrorMessage(ex54.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblMemberPointsRedeemed ";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberPointsRedeemed') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblMemberPointsRedeemed (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberPointsRedeemed where 1=1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and shop_id in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpSalesFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Redeemed_DateTime,11),102),102) >='" + dtpSalesFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpSalesTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Redeemed_DateTime,11),102),102) <='" + dtpSalesTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex55)
						{
							ProjectData.SetProjectError(ex55);
							Exception ex56 = ex55;
							ModUtlGlobalFunctions.ShowErrorMessage(ex56.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblMemberPointsEarnings ";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberPointsEarnings') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblMemberPointsEarnings (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberPointsEarnings where 1=1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and shop_id in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpSalesFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(earning_DateTime,11),102),102) >='" + dtpSalesFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpSalesTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(earning_DateTime,11),102),102) <='" + dtpSalesTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex57)
						{
							ProjectData.SetProjectError(ex57);
							Exception ex58 = ex57;
							ModUtlGlobalFunctions.ShowErrorMessage(ex58.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblSaleRFID";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSaleRFID') ) a select @str ");
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblSaleRFID on insert into schemasnapshot.dbo.tblSaleRFID (", dataRow[0]), ") select "), dataRow[0]), " from tblSaleRFID where SaleID in (select Sale_id from schemasnapshot.dbo.tblsales) and ShopID in (select shop_id from schemasnapshot.dbo.tblsales) set identity_insert schemasnapshot.dbo.tblSaleRFID off")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex59)
						{
							ProjectData.SetProjectError(ex59);
							Exception ex60 = ex59;
							ModUtlGlobalFunctions.ShowErrorMessage(ex60.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					frmPrgBar.lblStatus.Text = "Copying tblsalestemp";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsalestemp') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblsalestemp (", dataRow[0]), ") select "), dataRow[0]), " from tblsalestemp  where 1 = 1  ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpSalesFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(sale_date,11),102),102) >='" + dtpSalesFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpSalesTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(sale_date,11),102),102) <='" + dtpSalesTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex61)
						{
							ProjectData.SetProjectError(ex61);
							Exception ex62 = ex61;
							ModUtlGlobalFunctions.ShowErrorMessage(ex62.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblSalesLineItemsTemp";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesLineItemsTemp') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblSalesLineItemsTemp (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesLineItemsTemp where sale_id in (select Sale_id from schemasnapshot.dbo.tblsalestemp) and shop_id in (select shop_id from schemasnapshot.dbo.tblsalestemp)  ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex63)
						{
							ProjectData.SetProjectError(ex63);
							Exception ex64 = ex63;
							ModUtlGlobalFunctions.ShowErrorMessage(ex64.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					if (!chkDiscount.Checked)
					{
						chkDiscount.Checked = true;
						if (dtpSalesFrom.Checked)
						{
							dtpDiscountFrom.Checked = true;
							dtpDiscountFrom.Value = dtpSalesFrom.Value;
						}
						if (dtpSalesTo.Checked)
						{
							dtpDiscountTo.Checked = true;
							dtpDiscountTo.Value = dtpSalesTo.Value;
						}
					}
					frmPrgBar.PB.Value++;
					frmPrgBar.PBMain.Value++;
					frmPrgBar.lblMain.Text = "Copying tblSalespersonPayments";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalespersonPayments') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into schemasnapshot.dbo.tblSalespersonPayments (", dataRow[0]), ") select "), dataRow[0]), " from tblSalespersonPayments")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex65)
						{
							ProjectData.SetProjectError(ex65);
							Exception ex66 = ex65;
							ModUtlGlobalFunctions.ShowErrorMessage(ex66.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PB.Value++;
					frmPrgBar.lblStatus.Text = "Copying tblSalesRestaurant";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesRestaurant') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblSalesRestaurant (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesRestaurant  where 1 = 1  ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex67)
						{
							ProjectData.SetProjectError(ex67);
							Exception ex68 = ex67;
							ModUtlGlobalFunctions.ShowErrorMessage(ex68.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				if (chkDiscount.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblDefDiscounts ";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDiscounts') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefDiscounts on insert into schemasnapshot.dbo.tblDefDiscounts (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDiscounts where 1=1 ")));
						if ((dtpDiscountFrom.Checked && dtpDiscountTo.Checked) ? true : false)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(discount_start_date,11),102),102) between '" + dtpDiscountFrom.Value.ToString("yyyy-MM-dd") + "' and  '" + dtpDiscountTo.Value.ToString("yyyy-MM-dd") + "'");
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(discount_end_date,11),102),102) between '" + dtpDiscountFrom.Value.ToString("yyyy-MM-dd") + "' and  '" + dtpDiscountTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblDefDiscounts off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex69)
						{
							ProjectData.SetProjectError(ex69);
							Exception ex70 = ex69;
							ModUtlGlobalFunctions.ShowErrorMessage(ex70.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblDefDiscountProducts ";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDiscountProducts') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDefDiscountProducts on insert into schemasnapshot.dbo.tblDefDiscountProducts (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDiscountProducts where discount_id in (select discount_ID from schemasnapshot.dbo.tblDefDiscounts) ")));
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblDefDiscountProducts off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex71)
						{
							ProjectData.SetProjectError(ex71);
							Exception ex72 = ex71;
							ModUtlGlobalFunctions.ShowErrorMessage(ex72.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblDiscountTemplateMain ";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDiscountTemplateMain') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDiscountTemplateMain on insert into schemasnapshot.dbo.tblDiscountTemplateMain (", dataRow[0]), ") select "), dataRow[0]), " from tblDiscountTemplateMain where discount_id in (select discount_ID from schemasnapshot.dbo.tblDefDiscounts) ")));
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblDiscountTemplateMain off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex73)
						{
							ProjectData.SetProjectError(ex73);
							Exception ex74 = ex73;
							ModUtlGlobalFunctions.ShowErrorMessage(ex74.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblDiscountTemplateDetail ";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDiscountTemplateDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" set identity_insert schemasnapshot.dbo.tblDiscountTemplateDetail on  insert into schemasnapshot.dbo.tblDiscountTemplateDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblDiscountTemplateDetail where TEMPLATE_MAIN_ID in (select TEMPLATE_MAIN_ID from schemasnapshot.dbo.tblDiscountTemplateMain) ")));
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblDiscountTemplateDetail off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex75)
						{
							ProjectData.SetProjectError(ex75);
							Exception ex76 = ex75;
							ModUtlGlobalFunctions.ShowErrorMessage(ex76.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					frmPrgBar.lblStatus.Text = "Copying tbldefdiscountProductsTier";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefdiscountProductsTier') ) a select @str ");
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldefdiscountProductsTier on insert into schemasnapshot.dbo.tbldefdiscountProductsTier (", dataRow[0]), ") select "), dataRow[0]), " from tbldefdiscountProductsTier where discount_id in (select discount_ID from schemasnapshot.dbo.tblDefDiscounts)")));
						strSQL.AppendLine("set identity_insert schemasnapshot.dbo.tbldefdiscountProductsTier off");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex77)
						{
							ProjectData.SetProjectError(ex77);
							Exception ex78 = ex77;
							ModUtlGlobalFunctions.ShowErrorMessage(ex78.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				if (chkPurchaseReturn.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Purchase Return";
					frmPrgBar.lblStatus.Text = "Copying tblsuppPurchaseReturn";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsuppPurchaseReturn') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblsuppPurchaseReturn (", dataRow[0]), ") select "), dataRow[0]), " from tblsuppPurchaseReturn where 1=1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpPurchaseReturnFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(return_date,11),102),102) >='" + dtpPurchaseReturnFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpPurchaseReturnTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(return_date,11),102),102) <='" + dtpPurchaseReturnTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex79)
						{
							ProjectData.SetProjectError(ex79);
							Exception ex80 = ex79;
							ModUtlGlobalFunctions.ShowErrorMessage(ex80.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Purchase Return";
					frmPrgBar.lblStatus.Text = "Copying tblProductionInventory";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblProductionInventory') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblProductionInventory (", dataRow[0]), ") select "), dataRow[0]), " from tblProductionInventory where Batch_no in (select return_batchno from schemasnapshot.dbo.tblsuppPurchaseReturn) and shop_id in (select shop_id from schemasnapshot.dbo.tblsuppPurchaseReturn) and batch_type = 'Return' ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex81)
						{
							ProjectData.SetProjectError(ex81);
							Exception ex82 = ex81;
							ModUtlGlobalFunctions.ShowErrorMessage(ex82.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Purchase Return";
					frmPrgBar.lblStatus.Text = "Copying tblSupplierAccounts";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSupplierAccounts') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblSupplierAccounts (", dataRow[0]), ") select "), dataRow[0]), " from tblSupplierAccounts where transaction_id in (select return_ID from schemasnapshot.dbo.tblsuppPurchaseReturn) and shop_id in (select shop_id from schemasnapshot.dbo.tblsuppPurchaseReturn) and transaction_type = 'Return' ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex83)
						{
							ProjectData.SetProjectError(ex83);
							Exception ex84 = ex83;
							ModUtlGlobalFunctions.ShowErrorMessage(ex84.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				if (chkPhysicalAudit.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Physical Audit";
					frmPrgBar.lblStatus.Text = "Copying tblPhysicalInventoryChecks";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPhysicalInventoryChecks') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblPhysicalInventoryChecks (", dataRow[0]), ") select "), dataRow[0]), " from tblPhysicalInventoryChecks where 1 = 1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpAuditFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(check_date,11),102),102) >='" + dtpAuditFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpAuditTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(check_date,11),102),102) <='" + dtpAuditTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex85)
						{
							ProjectData.SetProjectError(ex85);
							Exception ex86 = ex85;
							ModUtlGlobalFunctions.ShowErrorMessage(ex86.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Physical Audit";
					frmPrgBar.lblStatus.Text = "Copying tblPhysicalInventoryItems";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPhysicalInventoryItems') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblPhysicalInventoryItems (", dataRow[0]), ") select "), dataRow[0]), " from tblPhysicalInventoryItems where pcheck_id in (select pcheck_id from schemasnapshot.dbo.tblPhysicalInventoryChecks) and shop_id in (select shop_id from schemasnapshot.dbo.tblPhysicalInventoryChecks) ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex87)
						{
							ProjectData.SetProjectError(ex87);
							Exception ex88 = ex87;
							ModUtlGlobalFunctions.ShowErrorMessage(ex88.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Copying tblAuditRFID";
					frmPrgBar.PB.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblAuditRFID') ) a select @str ");
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblAuditRFID on insert into schemasnapshot.dbo.tblAuditRFID (", dataRow[0]), ") select "), dataRow[0]), " from tblAuditRFID where AuditID in (select pcheck_id from schemasnapshot.dbo.tblPhysicalInventoryChecks) and ShopID in (select shop_id from schemasnapshot.dbo.tblPhysicalInventoryChecks) set identity_insert schemasnapshot.dbo.tblAuditRFID off")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex89)
						{
							ProjectData.SetProjectError(ex89);
							Exception ex90 = ex89;
							ModUtlGlobalFunctions.ShowErrorMessage(ex90.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Customer Order & Alteration";
				frmPrgBar.lblStatus.Text = "Copying tblShopOrderAlteration";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopOrderAlteration') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblShopOrderAlteration (", dataRow[0]), ") select "), dataRow[0]), " from tblShopOrderAlteration where 1=1 ")));
					if (lstShops.SelectedIDs.Length > 0)
					{
						strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
					}
					if (dtpCustomerOrderFrom.Checked)
					{
						strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Order_date,11),102),102) >='" + dtpCustomerOrderFrom.Value.ToString("yyyy-MM-dd") + "'");
					}
					if (dtpCustomerOrderTo.Checked)
					{
						strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Order_date,11),102),102) <='" + dtpCustomerOrderTo.Value.ToString("yyyy-MM-dd") + "'");
					}
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex91)
					{
						ProjectData.SetProjectError(ex91);
						Exception ex92 = ex91;
						ModUtlGlobalFunctions.ShowErrorMessage(ex92.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Customer Order & Alteration";
				frmPrgBar.lblStatus.Text = "Copying tblShopOrderDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopOrderDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblShopOrderDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblShopOrderDetail where order_altration_id in (select order_altration_id from schemasnapshot.dbo.tblShopOrderAlteration) and shop_id in (select shop_id from schemasnapshot.dbo.tblShopOrderAlteration) ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex93)
					{
						ProjectData.SetProjectError(ex93);
						Exception ex94 = ex93;
						ModUtlGlobalFunctions.ShowErrorMessage(ex94.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Customer Order & Alteration";
				frmPrgBar.lblStatus.Text = "Copying tblCustomFieldsDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCustomFieldsDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblCustomFieldsDetail on insert into schemasnapshot.dbo.tblCustomFieldsDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblCustomFieldsDetail where Order_ID in (select order_altration_id from schemasnapshot.dbo.tblShopOrderAlteration) and shop_id in (select shop_id from schemasnapshot.dbo.tblShopOrderAlteration)")));
					strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblCustomFieldsDetail off  ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex95)
					{
						ProjectData.SetProjectError(ex95);
						Exception ex96 = ex95;
						ModUtlGlobalFunctions.ShowErrorMessage(ex96.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Customer Order & Alteration";
				frmPrgBar.lblStatus.Text = "Copying Customer Order and Alteration Enteries from Accounting Transactions";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblAccountTransactions') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblAccountTransactions  (", dataRow[0]), ") select "), dataRow[0]), " from tblAccountTransactions where Credit_for in('Customer Alteration') ")));
					if (lstShops.SelectedIDs.Length > 0)
					{
						strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
					}
					if (dtpSalesFrom.Checked)
					{
						strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(transaction_date,11),102),102) >='" + dtpDiscountFrom.Value.ToString("yyyy-MM-dd") + "'");
					}
					if (dtpSalesTo.Checked)
					{
						strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(transaction_date,11),102),102) <='" + dtpDiscountTo.Value.ToString("yyyy-MM-dd") + "'");
					}
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex97)
					{
						ProjectData.SetProjectError(ex97);
						Exception ex98 = ex97;
						ModUtlGlobalFunctions.ShowErrorMessage(ex98.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrMaster";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrMaster') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblStrMaster on  insert into schemasnapshot.dbo.tblStrMaster  (", dataRow[0]), ") select "), dataRow[0]), " from tblStrMaster where 1 = 1 ")));
					if (lstShops.SelectedIDs.Length > 0)
					{
						strSQL.AppendLine(" and src_dest_shop_id in(" + lstShops.SelectedIDs + ")");
					}
					if (dtpStrFrom.Checked)
					{
						strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(str_date,11),102),102) >='" + dtpStrFrom.Value.ToString("yyyy-MM-dd") + "'");
					}
					if (dtpStrTo.Checked)
					{
						strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(str_date,11),102),102) <='" + dtpStrTo.Value.ToString("yyyy-MM-dd") + "'");
					}
					strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblStrMaster off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex99)
					{
						ProjectData.SetProjectError(ex99);
						Exception ex100 = ex99;
						ModUtlGlobalFunctions.ShowErrorMessage(ex100.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrMasterProductData";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrMasterProductData') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblStrMasterProductData on insert into schemasnapshot.dbo.tblStrMasterProductData  (", dataRow[0]), ") select "), dataRow[0]), " from tblStrMasterProductData where str_master_id in (select str_master_id from schemasnapshot.dbo.tblStrMaster) ")));
					strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblStrMasterProductData off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex101)
					{
						ProjectData.SetProjectError(ex101);
						Exception ex102 = ex101;
						ModUtlGlobalFunctions.ShowErrorMessage(ex102.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrMasterShopData";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrMasterShopData') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblStrMasterShopData on insert into schemasnapshot.dbo.tblStrMasterShopData  (", dataRow[0]), ") select "), dataRow[0]), " from tblStrMasterShopData where str_master_id in (select str_master_id from schemasnapshot.dbo.tblStrMaster) ")));
					strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblStrMasterShopData off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex103)
					{
						ProjectData.SetProjectError(ex103);
						Exception ex104 = ex103;
						ModUtlGlobalFunctions.ShowErrorMessage(ex104.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrMasterProductShopData";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrMasterProductShopData') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblStrMasterProductShopData on  insert into schemasnapshot.dbo.tblStrMasterProductShopData  (", dataRow[0]), ") select "), dataRow[0]), " from tblStrMasterProductShopData where str_productdata_id in (select str_productdata_id from schemasnapshot.dbo.tblStrMasterProductData) ")));
					strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblStrMasterProductShopData off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex105)
					{
						ProjectData.SetProjectError(ex105);
						Exception ex106 = ex105;
						ModUtlGlobalFunctions.ShowErrorMessage(ex106.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrs";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrs') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblStrs on  insert into schemasnapshot.dbo.tblStrs  (", dataRow[0]), ") select "), dataRow[0]), " from tblStrs where str_master_id in (select str_master_id from schemasnapshot.dbo.tblStrMaster) ")));
					strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblStrs off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex107)
					{
						ProjectData.SetProjectError(ex107);
						Exception ex108 = ex107;
						ModUtlGlobalFunctions.ShowErrorMessage(ex108.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrItems";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrItems') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblStrItems  (", dataRow[0]), ") select "), dataRow[0]), " from tblStrItems where str_id in (select str_id from schemasnapshot.dbo.tblStrs) ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex109)
					{
						ProjectData.SetProjectError(ex109);
						Exception ex110 = ex109;
						ModUtlGlobalFunctions.ShowErrorMessage(ex110.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrItemAdjustment";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrItemAdjustment') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblStrItemAdjustment on  insert into schemasnapshot.dbo.tblStrItemAdjustment(", dataRow[0]), ") select "), dataRow[0]), " from tblStrItemAdjustment where str_item_id in (select str_item_id from schemasnapshot.dbo.tblStrItems) ")));
					strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblStrItemAdjustment off  ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex111)
					{
						ProjectData.SetProjectError(ex111);
						Exception ex112 = ex111;
						ModUtlGlobalFunctions.ShowErrorMessage(ex112.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrChain";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrChain') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblStrChain on  insert into schemasnapshot.dbo.tblStrChain(", dataRow[0]), ") select "), dataRow[0]), " from tblStrChain where str_id in (select str_id from schemasnapshot.dbo.tblStrs) ")));
					strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblStrChain off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex113)
					{
						ProjectData.SetProjectError(ex113);
						Exception ex114 = ex113;
						ModUtlGlobalFunctions.ShowErrorMessage(ex114.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblProductsBlocked";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblProductsBlocked') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblProductsBlocked(", dataRow[0]), ") select "), dataRow[0]), " from tblProductsBlocked where Shop_ID in ("), lstShops.SelectedIDs), ")  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex115)
					{
						ProjectData.SetProjectError(ex115);
						Exception ex116 = ex115;
						ModUtlGlobalFunctions.ShowErrorMessage(ex116.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrRequest";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrRequest') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblStrRequest(", dataRow[0]), ") select "), dataRow[0]), " from tblStrRequest  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex117)
					{
						ProjectData.SetProjectError(ex117);
						Exception ex118 = ex117;
						ModUtlGlobalFunctions.ShowErrorMessage(ex118.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrRequestDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrRequestDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblStrRequestDetail on  insert into schemasnapshot.dbo.tblStrRequestDetail(", dataRow[0]), ") select "), dataRow[0]), " from tblStrRequestDetail  ")));
					strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblStrRequestDetail off   ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex119)
					{
						ProjectData.SetProjectError(ex119);
						Exception ex120 = ex119;
						ModUtlGlobalFunctions.ShowErrorMessage(ex120.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				if (chkShopClosing.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Shop Closing";
					frmPrgBar.lblStatus.Text = "Copying tblShopDailyReport";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblShopDailyReport') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblShopDailyReport  (", dataRow[0]), ") select "), dataRow[0]), " from tblShopDailyReport where 1 = 1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpShopClosingFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(SDR_date,11),102),102) >='" + dtpShopClosingFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpShopClosingTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(SDR_date,11),102),102) <='" + dtpShopClosingTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex121)
						{
							ProjectData.SetProjectError(ex121);
							Exception ex122 = ex121;
							ModUtlGlobalFunctions.ShowErrorMessage(ex122.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Shop Closing";
					frmPrgBar.lblStatus.Text = "Copying tblPosCashFlowReport";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblPosCashFlowReport') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblPosCashFlowReport  (", dataRow[0]), ") select "), dataRow[0]), " from tblPosCashFlowReport where 1 = 1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpShopClosingFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(SDR_date,11),102),102) >='" + dtpShopClosingFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpShopClosingTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(SDR_date,11),102),102) <='" + dtpShopClosingTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex123)
						{
							ProjectData.SetProjectError(ex123);
							Exception ex124 = ex123;
							ModUtlGlobalFunctions.ShowErrorMessage(ex124.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Shop Closing";
					frmPrgBar.lblStatus.Text = "Copying POS Closing Enteries from Accounting Transactions";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblAccountTransactions') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblAccountTransactions  (", dataRow[0]), ") select "), dataRow[0]), " from tblAccountTransactions where 1 = 1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpShopClosingFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(transaction_date,11),102),102) >='" + dtpShopClosingFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpShopClosingTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(transaction_date,11),102),102) <='" + dtpShopClosingTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex125)
						{
							ProjectData.SetProjectError(ex125);
							Exception ex126 = ex125;
							ModUtlGlobalFunctions.ShowErrorMessage(ex126.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Shop Closing";
					frmPrgBar.lblStatus.Text = "Copying tblDefShopOpenBalance";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblDefShopOpenBalance') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblDefShopOpenBalance  (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopOpenBalance where 1 = 1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex127)
						{
							ProjectData.SetProjectError(ex127);
							Exception ex128 = ex127;
							ModUtlGlobalFunctions.ShowErrorMessage(ex128.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Shop Closing";
					frmPrgBar.lblStatus.Text = "Copying tblPOSOpeningBalance";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblPOSOpeningBalance') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblPOSOpeningBalance  (", dataRow[0]), ") select "), dataRow[0]), " from tblPOSOpeningBalance where 1 = 1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex129)
						{
							ProjectData.SetProjectError(ex129);
							Exception ex130 = ex129;
							ModUtlGlobalFunctions.ShowErrorMessage(ex130.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Shop Closing";
					frmPrgBar.lblStatus.Text = "Copying tblShopCashmanagement";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblShopCashmanagement') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblShopCashmanagement  (", dataRow[0]), ") select "), dataRow[0]), " from tblShopCashmanagement where 1 = 1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and shopid in (" + lstShops.SelectedIDs + ") ");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex131)
						{
							ProjectData.SetProjectError(ex131);
							Exception ex132 = ex131;
							ModUtlGlobalFunctions.ShowErrorMessage(ex132.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Shop Closing";
					frmPrgBar.lblStatus.Text = "Copying tblPOSCashManagement";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblPOSCashManagement') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblPOSCashManagement  (", dataRow[0]), ") select "), dataRow[0]), " from tblPOSCashManagement where shopclosingid in (select Shopcashid from schemaSnapshot.dbo.tblShopCashmanagement) and shopID in (select distinct shopId from schemaSnapshot.dbo.tblShopCashmanagement) ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex133)
						{
							ProjectData.SetProjectError(ex133);
							Exception ex134 = ex133;
							ModUtlGlobalFunctions.ShowErrorMessage(ex134.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Shop Closing";
					frmPrgBar.lblStatus.Text = "Copying tblPOSCashManagementDetail";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblPOSCashManagementDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblPOSCashManagementDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblPOSCashManagementDetail where shopid in (select distinct shopid from  schemaSnapshot.dbo.tblPOSCashManagement) and shopclosingid in (select shopclosingid from schemaSnapshot.dbo.tblPOSCashManagement) and POSCashManagementID in (select POSCashManagementID from schemaSnapshot.dbo.tblPOSCashManagement) ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex135)
						{
							ProjectData.SetProjectError(ex135);
							Exception ex136 = ex135;
							ModUtlGlobalFunctions.ShowErrorMessage(ex136.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				if (chkAccountingTransaction.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Shpt Accounting Transactions";
					frmPrgBar.lblStatus.Text = "Copying tblAccountTransactions";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblAccountTransactions') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblAccountTransactions  (", dataRow[0]), ") select "), dataRow[0]), " from tblAccountTransactions where Credit_for = '' ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpAccountingFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(transaction_date,11),102),102) >='" + dtpAccountingFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpAccountingTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(transaction_date,11),102),102) <='" + dtpAccountingTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex137)
						{
							ProjectData.SetProjectError(ex137);
							Exception ex138 = ex137;
							ModUtlGlobalFunctions.ShowErrorMessage(ex138.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				if (chkAdvanceOrder.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Advance Order";
					frmPrgBar.lblStatus.Text = "Copying tblAdvanceOrder";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblAdvanceOrder') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblAdvanceOrder  (", dataRow[0]), ") select "), dataRow[0]), " from tblAdvanceOrder where 1 = 1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpAdvanceOrderFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(order_date,11),102),102) >='" + dtpAdvanceOrderFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpAdvanceOrderTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(order_date,11),102),102) <='" + dtpAdvanceOrderTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex139)
						{
							ProjectData.SetProjectError(ex139);
							Exception ex140 = ex139;
							ModUtlGlobalFunctions.ShowErrorMessage(ex140.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Advance Order";
					frmPrgBar.lblStatus.Text = "Copying tblAdvanceOrderDetail";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblAdvanceOrderDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblAdvanceOrderDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblAdvanceOrderDetail where order_id in (select order_id from schemasnapshot.dbo.tblAdvanceOrder) and shop_id in (select shop_id from schemasnapshot.dbo.tblAdvanceOrder) ")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex141)
						{
							ProjectData.SetProjectError(ex141);
							Exception ex142 = ex141;
							ModUtlGlobalFunctions.ShowErrorMessage(ex142.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Dispatch Order";
				frmPrgBar.lblStatus.Text = "Copying tblDispatchOrder";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblDispatchOrder') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblDispatchOrder  (", dataRow[0]), ") select "), dataRow[0]), " from tblDispatchOrder where 1 = 1 ")));
					if (lstShops.SelectedIDs.Length > 0)
					{
						strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
					}
					if (dtpDispatchFrom.Checked)
					{
						strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(dispatch_date,11),102),102) >='" + dtpDispatchFrom.Value.ToString("yyyy-MM-dd") + "'");
					}
					if (dtpDispatchTo.Checked)
					{
						strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(dispatch_date,11),102),102) <='" + dtpDispatchTo.Value.ToString("yyyy-MM-dd") + "'");
					}
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex143)
					{
						ProjectData.SetProjectError(ex143);
						Exception ex144 = ex143;
						ModUtlGlobalFunctions.ShowErrorMessage(ex144.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Dispatch Order";
				frmPrgBar.lblStatus.Text = "Copying tblDispatchOrderDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblDispatchOrderDetail') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblDispatchOrderDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblDispatchOrderDetail where dispatch_id in (select dispatch_id from schemasnapshot.dbo.tblDispatchOrder) and shop_id in (select shop_id from schemasnapshot.dbo.tblDispatchOrder) ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex145)
					{
						ProjectData.SetProjectError(ex145);
						Exception ex146 = ex145;
						ModUtlGlobalFunctions.ShowErrorMessage(ex146.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				if (chkGL.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying GL Voucher";
					frmPrgBar.lblStatus.Text = "Copying tblGLVoucher";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblGLVoucher') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGLVoucher on insert into schemasnapshot.dbo.tblGLVoucher  (", dataRow[0]), ") select "), dataRow[0]), " from tblGLVoucher where 1=1 ")));
						if (dtpVoucherDateFrom.Checked)
						{
							strSQL.AppendLine(" and Voucher_date >='" + dtpVoucherDateFrom.Value.Date.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpVoucherDateTo.Checked)
						{
							strSQL.AppendLine(" and Voucher_date <='" + dtpVoucherDateTo.Value.Date.ToString("yyyy-MM-dd") + "'");
						}
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblGLVoucher off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex147)
						{
							ProjectData.SetProjectError(ex147);
							Exception ex148 = ex147;
							ModUtlGlobalFunctions.ShowErrorMessage(ex148.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying GL Voucher";
					frmPrgBar.lblStatus.Text = "Copying tblGLVoucherDetail";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblGLVoucherDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGLVoucherDetail on insert into schemasnapshot.dbo.tblGLVoucherDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblGLVoucherDetail where voucher_id in (select Voucher_ID from schemasnapshot.dbo.tblGLVoucher) ")));
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblGLVoucherDetail off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex149)
						{
							ProjectData.SetProjectError(ex149);
							Exception ex150 = ex149;
							ModUtlGlobalFunctions.ShowErrorMessage(ex150.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					if (chkGLSQLLog.Checked)
					{
						Application.DoEvents();
						frmPrgBar.lblMain.Text = "Copying GL SQL LOG";
						frmPrgBar.lblStatus.Text = "Copying tblGLDMLLog";
						frmPrgBar.PB.Maximum++;
						frmPrgBar.PBMain.Maximum++;
						dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblGLDMLLog') ) a select @str ");
						if (dataRow != null)
						{
							strSQL = new StringBuilder();
							strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblGLDMLLog on insert into schemasnapshot.dbo.tblGLDMLLog  (", dataRow[0]), ") select "), dataRow[0]), " from tblGLDMLLog where 1=1 ")));
							if (dtpGLLogFrom.Checked)
							{
								strSQL.AppendLine(" and log_date >='" + dtpGLLogFrom.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00 '");
							}
							if (dtpGLLogDateTo.Checked)
							{
								strSQL.AppendLine(" and log_date <='" + dtpGLLogDateTo.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59 '");
							}
							strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblGLDMLLog off ");
							try
							{
								SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
							}
							catch (Exception ex151)
							{
								ProjectData.SetProjectError(ex151);
								Exception ex152 = ex151;
								ModUtlGlobalFunctions.ShowErrorMessage(ex152.Message);
								ProjectData.ClearProjectError();
							}
							frmPrgBar.PB.Value++;
						}
						frmPrgBar.PBMain.Value++;
					}
				}
				if (ChkDataLog.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Data log";
					frmPrgBar.lblStatus.Text = "Copying tblDataLog";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tbldatalog') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldatalog on insert into schemasnapshot.dbo.tbldatalog  (", dataRow[0]), ") select "), dataRow[0]), " from tbldatalog where 1=1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in( -1,0," + lstShops.SelectedIDs + ")");
						}
						if (DtpDataLogeFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Time_stamp,11),102),102) >='" + DtpDataLogeFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (DtpDataLogTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Time_stamp,11),102),102) <='" + DtpDataLogTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tbldatalog off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex153)
						{
							ProjectData.SetProjectError(ex153);
							Exception ex154 = ex153;
							ModUtlGlobalFunctions.ShowErrorMessage(ex154.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Data log";
					frmPrgBar.lblStatus.Text = "Copying tblDataLogShopWise";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblDataLogShopWise') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDataLogShopWise on insert into schemasnapshot.dbo.tblDataLogShopWise  (", dataRow[0]), ") select "), dataRow[0]), " from tblDataLogShopWise where 1=1 and dataID in ( Select Pk_id from  SchemaSnapShot.dbo.tblDatalog  )")));
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblDataLogShopWise off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex155)
						{
							ProjectData.SetProjectError(ex155);
							Exception ex156 = ex155;
							ModUtlGlobalFunctions.ShowErrorMessage(ex156.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Data log";
					frmPrgBar.lblStatus.Text = "Copying tbldatalogtemp";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tbldatalogtemp') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tbldatalogtemp on insert into schemasnapshot.dbo.tbldatalogtemp  (", dataRow[0]), ") select "), dataRow[0]), " from tbldatalogtemp where 1=1 ")));
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in( -1,0," + lstShops.SelectedIDs + ")");
						}
						if (DtpDataLogeFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Time_stamp,11),102),102) >='" + DtpDataLogeFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (DtpDataLogTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Time_stamp,11),102),102) <='" + DtpDataLogTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tbldatalogtemp off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex157)
						{
							ProjectData.SetProjectError(ex157);
							Exception ex158 = ex157;
							ModUtlGlobalFunctions.ShowErrorMessage(ex158.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Data log";
					frmPrgBar.lblStatus.Text = "Copying tblDataLogShopWiseTemp";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblDataLogShopWiseTemp') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert schemasnapshot.dbo.tblDataLogShopWiseTemp on insert into schemasnapshot.dbo.tblDataLogShopWiseTemp  (", dataRow[0]), ") select "), dataRow[0]), " from tblDataLogShopWiseTemp where 1=1 and dataID in ( Select Pk_id from  SchemaSnapShot.dbo.tbldatalogtemp  )")));
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblDataLogShopWise off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex159)
						{
							ProjectData.SetProjectError(ex159);
							Exception ex160 = ex159;
							ModUtlGlobalFunctions.ShowErrorMessage(ex160.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				if (chkSQLLog.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Data log";
					frmPrgBar.lblStatus.Text = "Copying tblsqlLog";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblsqlLog') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblsqllog on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblsqllog (", dataRow[0]), ") ")));
						if (Operators.CompareString(txtSQLLog.Text.Trim(), string.Empty, TextCompare: false) != 0)
						{
							strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("  select top(" + txtSQLLog.Text, ") "), dataRow[0]), " ")));
							strSQL.AppendLine("from tblsqllog where 1 = 1");
						}
						else
						{
							strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
							strSQL.AppendLine("from tblsqllog where 1 = 1");
						}
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						strSQL.AppendLine("order by pk_id desc");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblsqllog off");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex161)
						{
							ProjectData.SetProjectError(ex161);
							Exception ex162 = ex161;
							ModUtlGlobalFunctions.ShowErrorMessage(ex162.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				if (chkProduction.Checked)
				{
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Goods Transfer";
					frmPrgBar.lblStatus.Text = "Copying tblmmGoodsTransfer";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmGoodsTransfer') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmGoodsTransfer on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmGoodsTransfer (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine("from tblmmGoodsTransfer where 1 = 1");
						if (dtpPrdctnStart.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(TransferDate,11),102),102) >='" + dtpPrdctnStart.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpPrdcsnEnd.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(TransferDate,11),102),102) <='" + dtpPrdcsnEnd.Value.ToString("yyyy-MM-dd") + "'");
						}
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmGoodsTransfer off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex163)
						{
							ProjectData.SetProjectError(ex163);
							Exception ex164 = ex163;
							ModUtlGlobalFunctions.ShowErrorMessage(ex164.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Goods Transfer";
					frmPrgBar.lblStatus.Text = "Copying tblmmGoodsTransferDetail";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmGoodsTransferDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmGoodsTransferDetail on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmGoodsTransferDetail (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmGoodsTransferDetail where 1 = 1");
						strSQL.AppendLine(" and GTNId in (select GTNId from schemasnapshot.dbo.tblmmGoodsTransfer) ");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmGoodsTransfer off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex165)
						{
							ProjectData.SetProjectError(ex165);
							Exception ex166 = ex165;
							ModUtlGlobalFunctions.ShowErrorMessage(ex166.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Goods Transfer";
					frmPrgBar.lblStatus.Text = "Copying tblmmGoodsWastage";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmGoodsWastage') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmGoodsWastage on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmGoodsWastage (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmGoodsWastage where 1 = 1");
						strSQL.AppendLine(" and GTNId in (select GTNId from schemasnapshot.dbo.tblmmGoodsTransfer) ");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmGoodsWastage off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex167)
						{
							ProjectData.SetProjectError(ex167);
							Exception ex168 = ex167;
							ModUtlGlobalFunctions.ShowErrorMessage(ex168.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Goods Transfer";
					frmPrgBar.lblStatus.Text = "Copying tblmmMaterialIssueMaster";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmMaterialIssueMaster') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmMaterialIssueMaster on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmMaterialIssueMaster (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmMaterialIssueMaster where 1 = 1");
						if (dtpPrdctnStart.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(IssueDate,11),102),102) >='" + dtpPrdctnStart.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpPrdcsnEnd.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(IssueDate,11),102),102) <='" + dtpPrdcsnEnd.Value.ToString("yyyy-MM-dd") + "'");
						}
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmMaterialIssueMaster off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex169)
						{
							ProjectData.SetProjectError(ex169);
							Exception ex170 = ex169;
							ModUtlGlobalFunctions.ShowErrorMessage(ex170.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Goods Transfer";
					frmPrgBar.lblStatus.Text = "Copying tblmmMaterialIssueDetail";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmMaterialIssueDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmMaterialIssueDetail on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmMaterialIssueDetail (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmMaterialIssueDetail where 1 = 1");
						strSQL.AppendLine(" and MaterialIssueID in (select MaterialIssueID from schemasnapshot.dbo.tblmmMaterialIssueMaster) ");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmMaterialIssueDetail off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex171)
						{
							ProjectData.SetProjectError(ex171);
							Exception ex172 = ex171;
							ModUtlGlobalFunctions.ShowErrorMessage(ex172.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Goods Transfer";
					frmPrgBar.lblStatus.Text = "Copying tblmmReturnMaterial";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmReturnMaterial') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmReturnMaterial on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmReturnMaterial (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmReturnMaterial where 1 = 1");
						if (dtpPrdctnStart.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(ReturnDate,11),102),102) >='" + dtpPrdctnStart.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpPrdcsnEnd.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(ReturnDate,11),102),102) <='" + dtpPrdcsnEnd.Value.ToString("yyyy-MM-dd") + "'");
						}
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmReturnMaterial off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex173)
						{
							ProjectData.SetProjectError(ex173);
							Exception ex174 = ex173;
							ModUtlGlobalFunctions.ShowErrorMessage(ex174.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Goods Transfer";
					frmPrgBar.lblStatus.Text = "Copying tblmmMaterialReturnDetail";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmMaterialReturnDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmMaterialReturnDetail on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmMaterialReturnDetail (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmMaterialReturnDetail where 1 = 1");
						strSQL.AppendLine(" and ReturnID in (select ReturnID from schemasnapshot.dbo.tblmmReturnMaterial) ");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmMaterialReturnDetail off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex175)
						{
							ProjectData.SetProjectError(ex175);
							Exception ex176 = ex175;
							ModUtlGlobalFunctions.ShowErrorMessage(ex176.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Goods Transfer";
					frmPrgBar.lblStatus.Text = "Copying tblmmOperatorPayables";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmOperatorPayables') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmOperatorPayables on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmOperatorPayables (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmOperatorPayables where 1 = 1");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmOperatorPayables off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex177)
						{
							ProjectData.SetProjectError(ex177);
							Exception ex178 = ex177;
							ModUtlGlobalFunctions.ShowErrorMessage(ex178.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Goods Transfer";
					frmPrgBar.lblStatus.Text = "Copying tblmmOperatorPayablesDetail";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmOperatorPayablesDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmOperatorPayablesDetail on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmOperatorPayablesDetail (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmOperatorPayablesDetail where 1 = 1");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmOperatorPayablesDetail off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex179)
						{
							ProjectData.SetProjectError(ex179);
							Exception ex180 = ex179;
							ModUtlGlobalFunctions.ShowErrorMessage(ex180.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Work Order";
					frmPrgBar.lblStatus.Text = "Copying tblmmWorkOrderMaster";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmWorkOrderMaster') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmWorkOrderMaster on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmWorkOrderMaster (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmWorkOrderMaster where 1 = 1");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmWorkOrderMaster off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex181)
						{
							ProjectData.SetProjectError(ex181);
							Exception ex182 = ex181;
							ModUtlGlobalFunctions.ShowErrorMessage(ex182.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Work Order";
					frmPrgBar.lblStatus.Text = "Copying tblmmWOMaterialCost";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmWOMaterialCost') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmWOMaterialCost on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmWOMaterialCost (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmWOMaterialCost where 1 = 1");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmWOMaterialCost off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex183)
						{
							ProjectData.SetProjectError(ex183);
							Exception ex184 = ex183;
							ModUtlGlobalFunctions.ShowErrorMessage(ex184.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Work Order";
					frmPrgBar.lblStatus.Text = "Copying tblmmWoOperationCost";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmWoOperationCost') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmWoOperationCost on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmWoOperationCost (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmWoOperationCost where 1 = 1");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmWoOperationCost off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex185)
						{
							ProjectData.SetProjectError(ex185);
							Exception ex186 = ex185;
							ModUtlGlobalFunctions.ShowErrorMessage(ex186.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Work Order";
					frmPrgBar.lblStatus.Text = "Copying tblmmWOQtyDetail";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmWOQtyDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmWOQtyDetail on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmWOQtyDetail (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmWOQtyDetail where 1 = 1");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmWOQtyDetail off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex187)
						{
							ProjectData.SetProjectError(ex187);
							Exception ex188 = ex187;
							ModUtlGlobalFunctions.ShowErrorMessage(ex188.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Work Order";
					frmPrgBar.lblStatus.Text = "Copying tblmmWOSeqDetail";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmWOSeqDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmWOSeqDetail on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblmmWOSeqDetail (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblmmWOSeqDetail where 1 = 1");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblmmWOSeqDetail off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex189)
						{
							ProjectData.SetProjectError(ex189);
							Exception ex190 = ex189;
							ModUtlGlobalFunctions.ShowErrorMessage(ex190.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
				if (chkReq.Checked)
				{
					frmPrgBar.lblMain.Text = "Copying tblRequisitionRequestDetail";
					frmPrgBar.lblStatus.Text = "Copying tblRequisitionRequestDetail";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRequisitionRequestDetail') ) a select @str ");
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into schemasnapshot.dbo.tblRequisitionRequestDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblRequisitionRequestDetail")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex191)
						{
							ProjectData.SetProjectError(ex191);
							Exception ex192 = ex191;
							ModUtlGlobalFunctions.ShowErrorMessage(ex192.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					frmPrgBar.lblMain.Text = "Copying tblRequisitionRequest";
					frmPrgBar.lblStatus.Text = "Copying tblRequisitionRequest";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRequisitionRequest') ) a select @str ");
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into schemasnapshot.dbo.tblRequisitionRequest (", dataRow[0]), ") select "), dataRow[0]), " from tblRequisitionRequest")));
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex193)
						{
							ProjectData.SetProjectError(ex193);
							Exception ex194 = ex193;
							ModUtlGlobalFunctions.ShowErrorMessage(ex194.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Requisition";
					frmPrgBar.lblStatus.Text = "Copying tblCRequisition";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblCRequisition') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblCRequisition on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblCRequisition (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblCRequisition where 1 = 1 ");
						if (lstShops.SelectedIDs.Length > 0)
						{
							strSQL.AppendLine(" and Shop_ID in(" + lstShops.SelectedIDs + ")");
						}
						if (dtpReqFrom.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(CR_Date,11),102),102) >='" + dtpReqFrom.Value.ToString("yyyy-MM-dd") + "'");
						}
						if (dtpReqTo.Checked)
						{
							strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(CR_Date,11),102),102) <='" + dtpReqTo.Value.ToString("yyyy-MM-dd") + "'");
						}
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblCRequisition off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex195)
						{
							ProjectData.SetProjectError(ex195);
							Exception ex196 = ex195;
							ModUtlGlobalFunctions.ShowErrorMessage(ex196.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying Requisition";
					frmPrgBar.lblStatus.Text = "Copying tblCRequistionDetail";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblCRequistionDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblCRequistionDetail on");
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblCRequistionDetail (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblCRequistionDetail where 1 = 1 and  CR_id in (select CR_id from schemasnapshot.dbo.tblCrequisition)");
						strSQL.AppendLine(" set identity_insert schemasnapshot.dbo.tblCRequistionDetail off ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex197)
						{
							ProjectData.SetProjectError(ex197);
							Exception ex198 = ex197;
							ModUtlGlobalFunctions.ShowErrorMessage(ex198.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying tblTempPurchaseOrders";
					frmPrgBar.lblStatus.Text = "Copying tblTempPurchaseOrders";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblTempPurchaseOrders') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblTempPurchaseOrders (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblTempPurchaseOrders ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex199)
						{
							ProjectData.SetProjectError(ex199);
							Exception ex200 = ex199;
							ModUtlGlobalFunctions.ShowErrorMessage(ex200.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Copying tblTempPurchaseOrderDetail";
					frmPrgBar.lblStatus.Text = "Copying tblTempPurchaseOrderDetail";
					frmPrgBar.PB.Maximum++;
					frmPrgBar.PBMain.Maximum++;
					dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblTempPurchaseOrderDetail') ) a select @str ");
					if (dataRow != null)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into schemasnapshot.dbo.tblTempPurchaseOrderDetail (", dataRow[0]), ") ")));
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
						strSQL.AppendLine(" from tblTempPurchaseOrderDetail ");
						try
						{
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						}
						catch (Exception ex201)
						{
							ProjectData.SetProjectError(ex201);
							Exception ex202 = ex201;
							ModUtlGlobalFunctions.ShowErrorMessage(ex202.Message);
							ProjectData.ClearProjectError();
						}
						frmPrgBar.PB.Value++;
					}
					frmPrgBar.PBMain.Value++;
				}
			}
			catch (Exception ex203)
			{
				ProjectData.SetProjectError(ex203);
				Exception ex204 = ex203;
				ModUtlGlobalFunctions.ShowErrorMessage(ex204.Message);
				ProjectData.ClearProjectError();
			}
			object result = default(object);
			return result;
		}
	}

	public void CopyStoredProcedure()
	{
		checked
		{
			try
			{
				frmPrgBar.PB.Value++;
				frmPrgBar.PB.Value = 0;
				frmPrgBar.lblMain.Text = "Copying Stored Procedures";
				DataTable dataTable = new DALReports().GetDataTable("select  * from sys.procedures inner join sysobjects on sysobjects.id = sys.procedures.Object_ID where type_desc='SQL_STORED_PROCEDURE' order by sysobjects.name");
				frmPrgBar.PB.Maximum += dataTable.Rows.Count + 10;
				foreach (DataRow row in dataTable.Rows)
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (row[0].ToString().Contains("usp_Dsync"))
					{
						continue;
					}
					DataTable dataTable2 = new DALReports().GetDataTable(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("exec sp_helptext '", row[0]), "'")));
					foreach (DataRow row2 in dataTable2.Rows)
					{
						stringBuilder.Append(RuntimeHelpers.GetObjectValue(row2[0]));
					}
					try
					{
						Application.DoEvents();
						frmPrgBar.lblStatus.Text = Conversions.ToString(Operators.ConcatenateObject("Copying ", row[0]));
						SQLHelper.ExecuteNonQuery(bilder.ToString(), CommandType.Text, stringBuilder.ToString(), null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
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
	}

	public void CopyViews()
	{
		checked
		{
			try
			{
				frmPrgBar.PB.Value = 0;
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying Views";
				DataTable dataTable = new DAL.DALReports().GetDataTable("select  * from sys.views inner join sysobjects on sysobjects.id = sys.Views.Object_ID where category = 0  and is_ms_shipped = 0  and  sysobjects.name like 'V%' order by sysobjects.name");
				frmPrgBar.PB.Maximum += dataTable.Rows.Count + 10;
				DataTable dataTable2 = default(DataTable);
				foreach (DataRow row in dataTable.Rows)
				{
					string text = "";
					string text2 = "";
					string text3 = "";
					while (true)
					{
						text = "";
						text3 = Conversions.ToString(row[0]);
						text = " DECLARE @sql NVARCHAR(MAX)  ";
						text += " SELECT @sql = definition  ";
						text += " FROM  sys.sql_modules ";
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " WHERE [object_id] = OBJECT_ID('", Interaction.IIf(Operators.CompareString(text2, "", TextCompare: false) == 0, text3, text2)), "') "));
						text += " Select @sql ";
						if (Operators.CompareString(text2, "", TextCompare: false) == 0)
						{
							text3 = "";
						}
						text2 = "";
						try
						{
							dataTable2 = new DAL.DALReports().GetDataTable(text);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						try
						{
							Application.DoEvents();
							frmPrgBar.lblStatus.Text = Conversions.ToString(Operators.ConcatenateObject("Copying ", row[0]));
							SQLHelper.ExecuteNonQuery(bilder.ToString(), CommandType.Text, dataTable2.Rows[0][0].ToString(), null);
							if ((Operators.CompareString(text2, "", TextCompare: false) == 0) & (Operators.CompareString(text3, "", TextCompare: false) != 0))
							{
								continue;
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							if (ex4.Message.Contains("Invalid object name 'dbo.v"))
							{
								string[] array = ex4.Message.Split('\'');
								text2 = array[1].ToString().Trim().Substring(4);
								ProjectData.ClearProjectError();
								continue;
							}
							ProjectData.ClearProjectError();
						}
						break;
					}
					frmPrgBar.PB.Value++;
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
	}

	public void CopyFunctions()
	{
		checked
		{
			try
			{
				frmPrgBar.PB.Value = 0;
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying Functions";
				DataTable dataTable = new DAL.DALReports().GetDataTable("select * from sys.objects where type in ('FN','TF')");
				frmPrgBar.PB.Maximum += dataTable.Rows.Count + 10;
				foreach (DataRow row in dataTable.Rows)
				{
					DataTable dataTable2 = new DAL.DALReports().GetDataTable(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("exec sp_helptext '", row[0]), "'")));
					StringBuilder stringBuilder = new StringBuilder();
					foreach (DataRow row2 in dataTable2.Rows)
					{
						stringBuilder.Append(RuntimeHelpers.GetObjectValue(row2[0]));
					}
					try
					{
						Application.DoEvents();
						frmPrgBar.lblStatus.Text = Conversions.ToString(Operators.ConcatenateObject("Copying ", row[0]));
						SQLHelper.ExecuteNonQuery(bilder.ToString(), CommandType.Text, stringBuilder.ToString(), null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.PBMain.Value++;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnCreate_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (lstShops.SelectedIDs.Length == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select shop(s)");
					return;
				}
				frmPrgBar = (frmDualProgressBar)global::Utility.Utility.ShowDualProgressBar_Dynamic(Name, 2, "Initializing....");
				frmPrgBar.PBMain.Maximum = 21;
				frmPrgBar.lblMain.Text = "Creating database\"SchemaSnapshot\"";
				Application.DoEvents();
				frmPrgBar.PB.Maximum = GetTotalTablesCount();
				CreateDb();
				CreateDBSchema();
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Transfering Configuration Tables";
				AddCandelaConfigTableData();
				AddGLConfigTableData();
				TransferModuleWiseData();
				CopyStoredProcedure();
				CopyViews();
				CopyFunctions();
				Application.DoEvents();
				frmPrgBar.PBMain.Value++;
				frmPrgBar.Dispose();
				ModUtlGlobalFunctions.ShowInformationMessage("Schema has been generated successfully on SQL Server \"" + DestinationConnection.DataSource + "\" and the database name is \"SchemaSnapshot\"");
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
				try
				{
					DestinationConnection.Close();
					con.Close();
					frmPrgBar.Dispose();
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
			}
		}
	}

	private void chkProduction_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkProduction.Checked)
			{
				GroupBox1.Enabled = true;
				dtpPrdctnStart.Checked = true;
				dtpPrdcsnEnd.Checked = true;
			}
			else
			{
				GroupBox1.Enabled = false;
				dtpPrdctnStart.Checked = false;
				dtpPrdcsnEnd.Checked = false;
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

	private void chkReq_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkReq.Checked)
			{
				GroupBox2.Enabled = true;
				dtpReqFrom.Enabled = true;
				dtpReqTo.Enabled = true;
			}
			else
			{
				GroupBox2.Enabled = false;
				dtpReqFrom.Enabled = false;
				dtpReqTo.Enabled = false;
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
