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
using System.Text;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMasterSTROneToOne : Form, IGeneral
{
	public enum GridCols
	{
		SR_No,
		Product_Pic,
		PrdCode,
		PrdName,
		PrdItemID,
		SizeCode,
		SizeName,
		SizeID,
		ColorID,
		ColorCode,
		ColorName,
		ArticleRate,
		SourceQty,
		ShopCodeQty,
		ShopCodePrevBal,
		TotalOrderQty,
		SrcBalQty,
		NetAmount
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCustomerPayment")]
	private TabControl _TabCustomerPayment;

	[AccessedThroughProperty("TabPgCustomerPayment")]
	private TabPage _TabPgCustomerPayment;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblPaymentAmt")]
	private Label _lblPaymentAmt;

	[AccessedThroughProperty("lblPayment")]
	private Label _lblPayment;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("cboSTRMode")]
	private ComboBox _cboSTRMode;

	[AccessedThroughProperty("cboIssuedBy")]
	private ComboBox _cboIssuedBy;

	[AccessedThroughProperty("cboToShop")]
	private ComboBox _cboToShop;

	[AccessedThroughProperty("cboFromShop")]
	private ComboBox _cboFromShop;

	[AccessedThroughProperty("cboLineItem")]
	private ComboBox _cboLineItem;

	[AccessedThroughProperty("chkIncludeSourceQty")]
	private CheckBox _chkIncludeSourceQty;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtProductQty")]
	private TextBox _txtProductQty;

	[AccessedThroughProperty("chkHoldPrd")]
	private CheckBox _chkHoldPrd;

	[AccessedThroughProperty("chkEnablePrdQty")]
	private CheckBox _chkEnablePrdQty;

	[AccessedThroughProperty("btnStep")]
	private Button _btnStep;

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

	[AccessedThroughProperty("btnLoadFromFile")]
	private Button _btnLoadFromFile;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("dlgSTRFile")]
	private OpenFileDialog _dlgSTRFile;

	[AccessedThroughProperty("btnGRNLoader")]
	private Button _btnGRNLoader;

	[AccessedThroughProperty("timerForHolding")]
	private Timer _timerForHolding;

	[AccessedThroughProperty("btnShopSTRRequest")]
	private Button _btnShopSTRRequest;

	[AccessedThroughProperty("grpHolding")]
	private GroupBox _grpHolding;

	[AccessedThroughProperty("btnHIRetrieve")]
	private Button _btnHIRetrieve;

	[AccessedThroughProperty("btnHold")]
	private Button _btnHold;

	[AccessedThroughProperty("LnkPrintStrs")]
	private LinkLabel _LnkPrintStrs;

	[AccessedThroughProperty("btnQuickLoader")]
	private Button _btnQuickLoader;

	private DataTable dtShop;

	private DataTable dtProductHelp;

	private STROneToOne objModel;

	private NameValueCollection mobjControlList;

	private StringBuilder strProdNotFound;

	private string varBatchNo;

	private int time;

	private bool temp;

	private string TempFileMaster;

	private string TempFileDetail;

	private string CurrentFile;

	private string FilePath;

	private DataTable dtSTRRequest;

	private int Str_Req_ID;

	private int Str_req_Shp_id;

	internal virtual TabControl TabCustomerPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCustomerPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCustomerPayment = value;
		}
	}

	internal virtual TabPage TabPgCustomerPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCustomerPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCustomerPayment = value;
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
			UpdatingCellEventHandler value2 = grdAllRecords_UpdatingCell;
			EventHandler value3 = grdAllRecords_RowCountChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell -= value2;
				_grdAllRecords.RowCountChanged -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell += value2;
				_grdAllRecords.RowCountChanged += value3;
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

	internal virtual Label lblPaymentAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPaymentAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPaymentAmt = value;
		}
	}

	internal virtual Label lblPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPayment = value;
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
			EventHandler value2 = lblName_Click;
			if (_lblName != null)
			{
				_lblName.Click -= value2;
			}
			_lblName = value;
			if (_lblName != null)
			{
				_lblName.Click += value2;
			}
		}
	}

	internal virtual ComboBox cboSTRMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSTRMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSTRMode = value;
		}
	}

	internal virtual ComboBox cboIssuedBy
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboIssuedBy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboIssuedBy = value;
		}
	}

	internal virtual ComboBox cboToShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboToShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboToShop_SelectedIndexChanged;
			if (_cboToShop != null)
			{
				_cboToShop.SelectedIndexChanged -= value2;
			}
			_cboToShop = value;
			if (_cboToShop != null)
			{
				_cboToShop.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ComboBox cboFromShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboFromShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboFromShop_Validated;
			EventHandler value3 = cboFromShop_SelectedIndexChanged;
			KeyEventHandler value4 = cboFromShop_KeyUp;
			KeyEventHandler value5 = cboFromShop_KeyDown;
			EventHandler value6 = cboFromShop_DropDownClosed;
			if (_cboFromShop != null)
			{
				_cboFromShop.Validated -= value2;
				_cboFromShop.SelectedIndexChanged -= value3;
				_cboFromShop.KeyUp -= value4;
				_cboFromShop.KeyDown -= value5;
				_cboFromShop.DropDownClosed -= value6;
			}
			_cboFromShop = value;
			if (_cboFromShop != null)
			{
				_cboFromShop.Validated += value2;
				_cboFromShop.SelectedIndexChanged += value3;
				_cboFromShop.KeyUp += value4;
				_cboFromShop.KeyDown += value5;
				_cboFromShop.DropDownClosed += value6;
			}
		}
	}

	internal virtual ComboBox cboLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboLineItem_SelectedIndexChanged;
			if (_cboLineItem != null)
			{
				_cboLineItem.SelectedIndexChanged -= value2;
			}
			_cboLineItem = value;
			if (_cboLineItem != null)
			{
				_cboLineItem.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkIncludeSourceQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIncludeSourceQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIncludeSourceQty_CheckedChanged;
			if (_chkIncludeSourceQty != null)
			{
				_chkIncludeSourceQty.CheckedChanged -= value2;
			}
			_chkIncludeSourceQty = value;
			if (_chkIncludeSourceQty != null)
			{
				_chkIncludeSourceQty.CheckedChanged += value2;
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

	internal virtual TextBox txtProductQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtProductQty_KeyDown;
			EventHandler value3 = txtProductQty_TextChanged;
			if (_txtProductQty != null)
			{
				_txtProductQty.KeyDown -= value2;
				_txtProductQty.TextChanged -= value3;
			}
			_txtProductQty = value;
			if (_txtProductQty != null)
			{
				_txtProductQty.KeyDown += value2;
				_txtProductQty.TextChanged += value3;
			}
		}
	}

	internal virtual CheckBox chkHoldPrd
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldPrd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldPrd_CheckedChanged;
			if (_chkHoldPrd != null)
			{
				_chkHoldPrd.CheckedChanged -= value2;
			}
			_chkHoldPrd = value;
			if (_chkHoldPrd != null)
			{
				_chkHoldPrd.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkEnablePrdQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnablePrdQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkEnablePrdQty_CheckedChanged;
			if (_chkEnablePrdQty != null)
			{
				_chkEnablePrdQty.CheckedChanged -= value2;
			}
			_chkEnablePrdQty = value;
			if (_chkEnablePrdQty != null)
			{
				_chkEnablePrdQty.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnStep
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnStep_Click;
			if (_btnStep != null)
			{
				_btnStep.Click -= value2;
			}
			_btnStep = value;
			if (_btnStep != null)
			{
				_btnStep.Click += value2;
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

	internal virtual Button btnLoadFromFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFromFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFromFile_Click;
			if (_btnLoadFromFile != null)
			{
				_btnLoadFromFile.Click -= value2;
			}
			_btnLoadFromFile = value;
			if (_btnLoadFromFile != null)
			{
				_btnLoadFromFile.Click += value2;
			}
		}
	}

	internal virtual uiCtrlProductCode uiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = uiCtrlProductCode_GetProduct;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct -= obj;
			}
			_uiCtrlProductCode = value;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual OpenFileDialog dlgSTRFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _dlgSTRFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dlgSTRFile = value;
		}
	}

	internal virtual Button btnGRNLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGRNLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGRNLoader_Click;
			if (_btnGRNLoader != null)
			{
				_btnGRNLoader.Click -= value2;
			}
			_btnGRNLoader = value;
			if (_btnGRNLoader != null)
			{
				_btnGRNLoader.Click += value2;
			}
		}
	}

	internal virtual Timer timerForHolding
	{
		[DebuggerNonUserCode]
		get
		{
			return _timerForHolding;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = timerForHolding_Tick;
			EventHandler value3 = timerForHolding_Disposed;
			if (_timerForHolding != null)
			{
				_timerForHolding.Tick -= value2;
				_timerForHolding.Disposed -= value3;
			}
			_timerForHolding = value;
			if (_timerForHolding != null)
			{
				_timerForHolding.Tick += value2;
				_timerForHolding.Disposed += value3;
			}
		}
	}

	internal virtual Button btnShopSTRRequest
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShopSTRRequest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShopSTRRequest_Click;
			if (_btnShopSTRRequest != null)
			{
				_btnShopSTRRequest.Click -= value2;
			}
			_btnShopSTRRequest = value;
			if (_btnShopSTRRequest != null)
			{
				_btnShopSTRRequest.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpHolding
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpHolding;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpHolding = value;
		}
	}

	internal virtual Button btnHIRetrieve
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHIRetrieve;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHIRetrieve_Click;
			if (_btnHIRetrieve != null)
			{
				_btnHIRetrieve.Click -= value2;
			}
			_btnHIRetrieve = value;
			if (_btnHIRetrieve != null)
			{
				_btnHIRetrieve.Click += value2;
			}
		}
	}

	internal virtual Button btnHold
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHold_Click;
			if (_btnHold != null)
			{
				_btnHold.Click -= value2;
			}
			_btnHold = value;
			if (_btnHold != null)
			{
				_btnHold.Click += value2;
			}
		}
	}

	internal virtual LinkLabel LnkPrintStrs
	{
		[DebuggerNonUserCode]
		get
		{
			return _LnkPrintStrs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LnkPrintStrs_LinkClicked;
			if (_LnkPrintStrs != null)
			{
				_LnkPrintStrs.LinkClicked -= value2;
			}
			_LnkPrintStrs = value;
			if (_LnkPrintStrs != null)
			{
				_LnkPrintStrs.LinkClicked += value2;
			}
		}
	}

	internal virtual Button btnQuickLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnQuickLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnQuickLoader_Click;
			if (_btnQuickLoader != null)
			{
				_btnQuickLoader.Click -= value2;
			}
			_btnQuickLoader = value;
			if (_btnQuickLoader != null)
			{
				_btnQuickLoader.Click += value2;
			}
		}
	}

	public frmMasterSTROneToOne()
	{
		base.Activated += frmMasterSTROneToOne_Activated;
		base.KeyDown += frmMasterSTROneToOne_KeyDown;
		base.Load += frmMasterSTROneToOne_Load;
		base.Resize += frmMasterSTROneToOne_Resize;
		base.FormClosed += frmMasterSTROneToOne_FormClosed;
		base.Shown += frmMasterSTROneToOne_Shown;
		base.FormClosing += frmMasterSTROneToOne_FormClosing;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
		strProdNotFound = new StringBuilder();
		varBatchNo = "";
		time = 0;
		temp = false;
		CurrentFile = "";
		FilePath = Application.StartupPath + "\\SystemXML\\" + global::Utility.Utility.EnumProjectForms.frmStrMasterOneToOne.ToString() + "\\";
		Str_Req_ID = 0;
		Str_req_Shp_id = 0;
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
		this.TabCustomerPayment = new System.Windows.Forms.TabControl();
		this.TabPgCustomerPayment = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.LnkPrintStrs = new System.Windows.Forms.LinkLabel();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.btnStep = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtProductQty = new System.Windows.Forms.TextBox();
		this.chkHoldPrd = new System.Windows.Forms.CheckBox();
		this.chkEnablePrdQty = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnQuickLoader = new System.Windows.Forms.Button();
		this.btnShopSTRRequest = new System.Windows.Forms.Button();
		this.btnGRNLoader = new System.Windows.Forms.Button();
		this.btnLoadFromFile = new System.Windows.Forms.Button();
		this.chkIncludeSourceQty = new System.Windows.Forms.CheckBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.cboSTRMode = new System.Windows.Forms.ComboBox();
		this.cboIssuedBy = new System.Windows.Forms.ComboBox();
		this.cboToShop = new System.Windows.Forms.ComboBox();
		this.cboFromShop = new System.Windows.Forms.ComboBox();
		this.cboLineItem = new System.Windows.Forms.ComboBox();
		this.lblPaymentAmt = new System.Windows.Forms.Label();
		this.lblPayment = new System.Windows.Forms.Label();
		this.lblName = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.grpHolding = new System.Windows.Forms.GroupBox();
		this.btnHIRetrieve = new System.Windows.Forms.Button();
		this.btnHold = new System.Windows.Forms.Button();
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
		this.dlgSTRFile = new System.Windows.Forms.OpenFileDialog();
		this.timerForHolding = new System.Windows.Forms.Timer(this.components);
		this.TabCustomerPayment.SuspendLayout();
		this.TabPgCustomerPayment.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.grpHolding.SuspendLayout();
		this.SuspendLayout();
		this.TabCustomerPayment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabCustomerPayment.Controls.Add(this.TabPgCustomerPayment);
		System.Windows.Forms.TabControl tabCustomerPayment = this.TabCustomerPayment;
		System.Drawing.Point location = new System.Drawing.Point(0, 9);
		tabCustomerPayment.Location = location;
		System.Windows.Forms.TabControl tabCustomerPayment2 = this.TabCustomerPayment;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCustomerPayment2.Margin = margin;
		this.TabCustomerPayment.Name = "TabCustomerPayment";
		System.Windows.Forms.TabControl tabCustomerPayment3 = this.TabCustomerPayment;
		location = new System.Drawing.Point(0, 0);
		tabCustomerPayment3.Padding = location;
		this.TabCustomerPayment.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCustomerPayment4 = this.TabCustomerPayment;
		System.Drawing.Size size = new System.Drawing.Size(1028, 544);
		tabCustomerPayment4.Size = size;
		this.TabCustomerPayment.TabIndex = 1;
		this.TabPgCustomerPayment.Controls.Add(this.GroupBox2);
		this.TabPgCustomerPayment.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCustomerPayment = this.TabPgCustomerPayment;
		location = new System.Drawing.Point(4, 22);
		tabPgCustomerPayment.Location = location;
		System.Windows.Forms.TabPage tabPgCustomerPayment2 = this.TabPgCustomerPayment;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCustomerPayment2.Margin = margin;
		this.TabPgCustomerPayment.Name = "TabPgCustomerPayment";
		System.Windows.Forms.TabPage tabPgCustomerPayment3 = this.TabPgCustomerPayment;
		size = new System.Drawing.Size(1020, 518);
		tabPgCustomerPayment3.Size = size;
		this.TabPgCustomerPayment.TabIndex = 0;
		this.TabPgCustomerPayment.Text = "Single Source - Single Destination";
		this.TabPgCustomerPayment.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.LnkPrintStrs);
		this.GroupBox2.Controls.Add(this.uiCtrlProductCode);
		this.GroupBox2.Controls.Add(this.btnStep);
		this.GroupBox2.Controls.Add(this.Label4);
		this.GroupBox2.Controls.Add(this.Label3);
		this.GroupBox2.Controls.Add(this.txtProductQty);
		this.GroupBox2.Controls.Add(this.chkHoldPrd);
		this.GroupBox2.Controls.Add(this.chkEnablePrdQty);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 77);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1006, 419);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.LnkPrintStrs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.LnkPrintStrs.AutoSize = true;
		System.Windows.Forms.LinkLabel lnkPrintStrs = this.LnkPrintStrs;
		location = new System.Drawing.Point(904, 16);
		lnkPrintStrs.Location = location;
		this.LnkPrintStrs.Name = "LnkPrintStrs";
		System.Windows.Forms.LinkLabel lnkPrintStrs2 = this.LnkPrintStrs;
		size = new System.Drawing.Size(58, 13);
		lnkPrintStrs2.Size = size;
		this.LnkPrintStrs.TabIndex = 33;
		this.LnkPrintStrs.TabStop = true;
		this.LnkPrintStrs.Text = "Print STRs";
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.BackColor = System.Drawing.Color.White;
		this.uiCtrlProductCode.BarcodeType = "";
		this.uiCtrlProductCode.batchNo = "";
		this.uiCtrlProductCode.ClearAfterSelection = true;
		this.uiCtrlProductCode.CombinitionCode = "";
		this.uiCtrlProductCode.CombinitionID = 0;
		this.uiCtrlProductCode.CombinitionName = "";
		this.uiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.uiCtrlProductCode.ConFactor = 1.0;
		this.uiCtrlProductCode.CostPrice = 0.0;
		this.uiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode.EditMask = null;
		this.uiCtrlProductCode.EnableMissedSale = false;
		this.uiCtrlProductCode.EnableProductCodeSecurity = false;
		this.uiCtrlProductCode.FilterByLineItemCombo = null;
		this.uiCtrlProductCode.HSCode = "";
		this.uiCtrlProductCode.IsLoyaltyClubItem = false;
		this.uiCtrlProductCode.IsNestedBarcode = false;
		this.uiCtrlProductCode.IsNewRecord = false;
		this.uiCtrlProductCode.IsOneLoadLineItem = false;
		this.uiCtrlProductCode.IsWeightedBarcode = false;
		this.uiCtrlProductCode.KeepFocus = true;
		this.uiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.LastSelectedLineItem = null;
		this.uiCtrlProductCode.LineItemID = 0;
		this.uiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.uiCtrlProductCode;
		location = new System.Drawing.Point(127, 37);
		obj.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NestedBarcodeID = 0L;
		this.uiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.NotForDiscount = false;
		this.uiCtrlProductCode.Price = 0.0;
		this.uiCtrlProductCode.ProdControl = null;
		this.uiCtrlProductCode.ProductCode = "";
		this.uiCtrlProductCode.ProductCombinitionID = 0;
		this.uiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductID = 0;
		this.uiCtrlProductCode.ProductItemID = 0;
		this.uiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Remarks = "";
		this.uiCtrlProductCode.RFIDProduct = false;
		this.uiCtrlProductCode.RFIDScanned = true;
		this.uiCtrlProductCode.RFIDWhere = false;
		this.uiCtrlProductCode.RRP = 0.0;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(148, 20);
		obj2.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.F4;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 3;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.Tax_at_Retail_Price = false;
		this.uiCtrlProductCode.Unit = "";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.btnStep.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnStep.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnStep;
		location = new System.Drawing.Point(887, 390);
		button.Location = location;
		this.btnStep.Name = "btnStep";
		System.Windows.Forms.Button button2 = this.btnStep;
		size = new System.Drawing.Size(110, 23);
		button2.Size = size;
		this.btnStep.TabIndex = 4;
		this.btnStep.Text = "Move to Step 2";
		this.btnStep.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(128, 16);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(77, 15);
		label2.Size = size;
		this.Label4.TabIndex = 32;
		this.Label4.Text = "Product Code";
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(21, 16);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(77, 15);
		label4.Size = size;
		this.Label3.TabIndex = 31;
		this.Label3.Text = "Product Qty";
		System.Windows.Forms.TextBox textBox = this.txtProductQty;
		location = new System.Drawing.Point(21, 37);
		textBox.Location = location;
		this.txtProductQty.Name = "txtProductQty";
		System.Windows.Forms.TextBox textBox2 = this.txtProductQty;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.txtProductQty.TabIndex = 2;
		this.chkHoldPrd.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkHoldPrd.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkHoldPrd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.chkHoldPrd.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.CheckBox checkBox = this.chkHoldPrd;
		location = new System.Drawing.Point(730, 11);
		checkBox.Location = location;
		this.chkHoldPrd.Name = "chkHoldPrd";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHoldPrd;
		size = new System.Drawing.Size(149, 24);
		checkBox2.Size = size;
		this.chkHoldPrd.TabIndex = 1;
		this.chkHoldPrd.Text = "Hold Product Help";
		this.chkHoldPrd.UseVisualStyleBackColor = true;
		this.chkEnablePrdQty.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkEnablePrdQty.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkEnablePrdQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.chkEnablePrdQty.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.CheckBox checkBox3 = this.chkEnablePrdQty;
		location = new System.Drawing.Point(566, 11);
		checkBox3.Location = location;
		this.chkEnablePrdQty.Name = "chkEnablePrdQty";
		System.Windows.Forms.CheckBox checkBox4 = this.chkEnablePrdQty;
		size = new System.Drawing.Size(149, 24);
		checkBox4.Size = size;
		this.chkEnablePrdQty.TabIndex = 0;
		this.chkEnablePrdQty.Text = "Enable Product Qty";
		this.chkEnablePrdQty.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 94);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 290);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 10;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 63);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(993, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 9;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnQuickLoader);
		this.GroupBox1.Controls.Add(this.btnShopSTRRequest);
		this.GroupBox1.Controls.Add(this.btnGRNLoader);
		this.GroupBox1.Controls.Add(this.btnLoadFromFile);
		this.GroupBox1.Controls.Add(this.chkIncludeSourceQty);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.cboSTRMode);
		this.GroupBox1.Controls.Add(this.cboIssuedBy);
		this.GroupBox1.Controls.Add(this.cboToShop);
		this.GroupBox1.Controls.Add(this.cboFromShop);
		this.GroupBox1.Controls.Add(this.cboLineItem);
		this.GroupBox1.Controls.Add(this.lblPaymentAmt);
		this.GroupBox1.Controls.Add(this.lblPayment);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1003, 71);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.btnQuickLoader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnQuickLoader;
		location = new System.Drawing.Point(854, 42);
		button3.Location = location;
		this.btnQuickLoader.Name = "btnQuickLoader";
		System.Windows.Forms.Button button4 = this.btnQuickLoader;
		size = new System.Drawing.Size(143, 23);
		button4.Size = size;
		this.btnQuickLoader.TabIndex = 27;
		this.btnQuickLoader.Text = "Quick Loader";
		this.btnQuickLoader.UseVisualStyleBackColor = true;
		this.btnShopSTRRequest.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnShopSTRRequest;
		location = new System.Drawing.Point(854, 16);
		button5.Location = location;
		this.btnShopSTRRequest.Name = "btnShopSTRRequest";
		System.Windows.Forms.Button button6 = this.btnShopSTRRequest;
		size = new System.Drawing.Size(143, 23);
		button6.Size = size;
		this.btnShopSTRRequest.TabIndex = 26;
		this.btnShopSTRRequest.Text = "Load Shops STR Request";
		this.btnShopSTRRequest.UseVisualStyleBackColor = true;
		this.btnGRNLoader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnGRNLoader;
		location = new System.Drawing.Point(709, 42);
		button7.Location = location;
		this.btnGRNLoader.Name = "btnGRNLoader";
		System.Windows.Forms.Button button8 = this.btnGRNLoader;
		size = new System.Drawing.Size(143, 23);
		button8.Size = size;
		this.btnGRNLoader.TabIndex = 5;
		this.btnGRNLoader.Text = "Load Data From GRN";
		this.btnGRNLoader.UseVisualStyleBackColor = true;
		this.btnLoadFromFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button9 = this.btnLoadFromFile;
		location = new System.Drawing.Point(709, 15);
		button9.Location = location;
		this.btnLoadFromFile.Name = "btnLoadFromFile";
		System.Windows.Forms.Button button10 = this.btnLoadFromFile;
		size = new System.Drawing.Size(143, 23);
		button10.Size = size;
		this.btnLoadFromFile.TabIndex = 4;
		this.btnLoadFromFile.Text = "Load Data From File";
		this.btnLoadFromFile.UseVisualStyleBackColor = true;
		this.chkIncludeSourceQty.Anchor = System.Windows.Forms.AnchorStyles.Top;
		this.chkIncludeSourceQty.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkIncludeSourceQty.Checked = true;
		this.chkIncludeSourceQty.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox5 = this.chkIncludeSourceQty;
		location = new System.Drawing.Point(449, 41);
		checkBox5.Location = location;
		this.chkIncludeSourceQty.Name = "chkIncludeSourceQty";
		System.Windows.Forms.CheckBox checkBox6 = this.chkIncludeSourceQty;
		size = new System.Drawing.Size(239, 24);
		checkBox6.Size = size;
		this.chkIncludeSourceQty.TabIndex = 3;
		this.chkIncludeSourceQty.Text = "Include Source Order Quantity";
		this.chkIncludeSourceQty.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(473, 45);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(77, 15);
		label6.Size = size;
		this.Label2.TabIndex = 25;
		this.Label2.Text = "STR Mode";
		this.Label2.Visible = false;
		this.Label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(449, 18);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(77, 15);
		label8.Size = size;
		this.Label1.TabIndex = 24;
		this.Label1.Text = "Issued By";
		this.cboSTRMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSTRMode.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSTRMode;
		location = new System.Drawing.Point(540, 39);
		comboBox.Location = location;
		this.cboSTRMode.Name = "cboSTRMode";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSTRMode;
		size = new System.Drawing.Size(149, 21);
		comboBox2.Size = size;
		this.cboSTRMode.TabIndex = 23;
		this.cboSTRMode.Tag = "IsRequired";
		this.cboSTRMode.Visible = false;
		this.cboIssuedBy.Anchor = System.Windows.Forms.AnchorStyles.Top;
		this.cboIssuedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboIssuedBy.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboIssuedBy;
		location = new System.Drawing.Point(539, 15);
		comboBox3.Location = location;
		this.cboIssuedBy.Name = "cboIssuedBy";
		System.Windows.Forms.ComboBox comboBox4 = this.cboIssuedBy;
		size = new System.Drawing.Size(149, 21);
		comboBox4.Size = size;
		this.cboIssuedBy.TabIndex = 2;
		this.cboIssuedBy.Tag = "IsRequired";
		this.cboToShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboToShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboToShop;
		location = new System.Drawing.Point(88, 44);
		comboBox5.Location = location;
		this.cboToShop.Name = "cboToShop";
		System.Windows.Forms.ComboBox comboBox6 = this.cboToShop;
		size = new System.Drawing.Size(241, 21);
		comboBox6.Size = size;
		this.cboToShop.TabIndex = 1;
		this.cboToShop.Tag = "IsRequired";
		this.cboFromShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboFromShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboFromShop;
		location = new System.Drawing.Point(88, 19);
		comboBox7.Location = location;
		this.cboFromShop.Name = "cboFromShop";
		System.Windows.Forms.ComboBox comboBox8 = this.cboFromShop;
		size = new System.Drawing.Size(241, 21);
		comboBox8.Size = size;
		this.cboFromShop.TabIndex = 0;
		this.cboFromShop.Tag = "IsRequired";
		this.cboLineItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cboLineItem;
		location = new System.Drawing.Point(362, 12);
		comboBox9.Location = location;
		this.cboLineItem.Name = "cboLineItem";
		System.Windows.Forms.ComboBox comboBox10 = this.cboLineItem;
		size = new System.Drawing.Size(79, 21);
		comboBox10.Size = size;
		this.cboLineItem.TabIndex = 0;
		this.cboLineItem.Tag = "IsRequired";
		this.cboLineItem.Visible = false;
		System.Windows.Forms.Label label9 = this.lblPaymentAmt;
		location = new System.Drawing.Point(9, 47);
		label9.Location = location;
		this.lblPaymentAmt.Name = "lblPaymentAmt";
		System.Windows.Forms.Label label10 = this.lblPaymentAmt;
		size = new System.Drawing.Size(77, 15);
		label10.Size = size;
		this.lblPaymentAmt.TabIndex = 4;
		this.lblPaymentAmt.Text = "To Shop";
		System.Windows.Forms.Label label11 = this.lblPayment;
		location = new System.Drawing.Point(9, 21);
		label11.Location = location;
		this.lblPayment.Name = "lblPayment";
		System.Windows.Forms.Label label12 = this.lblPayment;
		size = new System.Drawing.Size(77, 15);
		label12.Size = size;
		this.lblPayment.TabIndex = 2;
		this.lblPayment.Text = "From Shop";
		System.Windows.Forms.Label label13 = this.lblName;
		location = new System.Drawing.Point(359, 42);
		label13.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label14 = this.lblName;
		size = new System.Drawing.Size(77, 15);
		label14.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Line Item";
		this.lblName.Visible = false;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.grpHolding);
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
		location = new System.Drawing.Point(0, 553);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 64);
		panel3.Size = size;
		this.Panel1.TabIndex = 2;
		this.grpHolding.Anchor = System.Windows.Forms.AnchorStyles.Top;
		this.grpHolding.Controls.Add(this.btnHIRetrieve);
		this.grpHolding.Controls.Add(this.btnHold);
		this.grpHolding.Enabled = false;
		this.grpHolding.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.grpHolding;
		location = new System.Drawing.Point(623, 1);
		groupBox5.Location = location;
		this.grpHolding.Name = "grpHolding";
		System.Windows.Forms.GroupBox groupBox6 = this.grpHolding;
		size = new System.Drawing.Size(130, 48);
		groupBox6.Size = size;
		this.grpHolding.TabIndex = 21;
		this.grpHolding.TabStop = false;
		this.grpHolding.Text = "STR Hold";
		System.Windows.Forms.Button button11 = this.btnHIRetrieve;
		location = new System.Drawing.Point(64, 15);
		button11.Location = location;
		this.btnHIRetrieve.Name = "btnHIRetrieve";
		System.Windows.Forms.Button button12 = this.btnHIRetrieve;
		size = new System.Drawing.Size(60, 29);
		button12.Size = size;
		this.btnHIRetrieve.TabIndex = 25;
		this.btnHIRetrieve.Tag = "";
		this.btnHIRetrieve.Text = "Retrieve";
		this.btnHIRetrieve.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnHold;
		location = new System.Drawing.Point(6, 15);
		button13.Location = location;
		this.btnHold.Name = "btnHold";
		System.Windows.Forms.Button button14 = this.btnHold;
		size = new System.Drawing.Size(58, 29);
		button14.Size = size;
		this.btnHold.TabIndex = 20;
		this.btnHold.Tag = "";
		this.btnHold.Text = "Hold";
		this.btnHold.UseVisualStyleBackColor = true;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button15 = this.btnExit;
		location = new System.Drawing.Point(971, 3);
		button15.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button16 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnExit.TabIndex = 17;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button17.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button18 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button19 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button19.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button20 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button21.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button22 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button23 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button23.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button24 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button25.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button26 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button27 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button27.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button28 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button29.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button30 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button31 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button31.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button32 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnSave.TabIndex = 1;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button33 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button33.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button34 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.timerForHolding.Interval = 1000;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 626);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCustomerPayment);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmMasterSTROneToOne";
		this.Text = "STR Single Source - Single Destination";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCustomerPayment.ResumeLayout(false);
		this.TabPgCustomerPayment.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.grpHolding.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		if (grdAllRecords.RecordCount <= 0)
		{
			return;
		}
		grdAllRecords.AllowEdit = InheritableBoolean.True;
		grdAllRecords.AllowDelete = InheritableBoolean.True;
		checked
		{
			int num = grdAllRecords.RootTable.Columns.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (num2 != 13)
				{
					grdAllRecords.RootTable.Columns[num2].EditType = EditType.NoEdit;
				}
				num2++;
			}
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[2].Caption = "Product Code";
			grdAllRecords.RootTable.Columns[3].Caption = "Product Name";
			grdAllRecords.RootTable.Columns[12].Caption = "Src. Qty";
			grdAllRecords.RootTable.Columns[13].Caption = "STR Qty";
			grdAllRecords.RootTable.Columns[14].Caption = "Dest. Qty";
			grdAllRecords.RootTable.Columns[6].Caption = "Size";
			grdAllRecords.RootTable.Columns[10].Caption = "Color";
			int num5 = Screen.PrimaryScreen.Bounds.Width;
			int num6 = Screen.PrimaryScreen.Bounds.Height;
			if (num5 > 1024)
			{
				grdAllRecords.RootTable.Columns[3].Width = 200;
			}
			grdAllRecords.RootTable.Columns["PrdItemID"].Visible = false;
			grdAllRecords.RootTable.Columns["ColorID"].Visible = false;
			grdAllRecords.RootTable.Columns["ColorCode"].Visible = false;
			grdAllRecords.RootTable.Columns["SizeID"].Visible = false;
			grdAllRecords.RootTable.Columns["SizeCode"].Visible = false;
			grdAllRecords.RootTable.Columns["Total Order Qty"].Visible = false;
			grdAllRecords.RootTable.Columns["Src.Bal Qty"].Visible = false;
			grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[10].Visible = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Production_Module"), "f").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[17].Visible = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(new ProductionConfigurationDAL().GetProductionConfigurationValue("ShowRetailPriceOnSTR"), "False", TextCompare: false) == 0, 0, 1));
				grdAllRecords.RootTable.Columns[11].Visible = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(new ProductionConfigurationDAL().GetProductionConfigurationValue("ShowRetailPriceOnSTR"), "False", TextCompare: false) == 0, 0, 1));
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
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar1.btnExport.Enabled = false;
			}
			if (mobjControlList["grpHolding"] == null)
			{
				grpHolding.Enabled = false;
			}
			else
			{
				grpHolding.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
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
		try
		{
			cboLineItem.DataSource = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()];
			cboLineItem.DisplayMember = "Line Item Name";
			cboLineItem.ValueMember = "Line Item ID";
			SecurityUserDAL securityUserDAL = new SecurityUserDAL();
			cboIssuedBy.DataSource = securityUserDAL.GetActiveUser();
			cboIssuedBy.DisplayMember = "User_name";
			cboIssuedBy.ValueMember = "User_ID";
			if (cboIssuedBy.Items.Count > 0)
			{
				cboIssuedBy.SelectedValue = ModUtlVariables.gObjUserInfo.UserID;
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, "closing_date is null ");
				cboFromShop.DataSource = filterDataFromDataTable;
				cboFromShop.DisplayMember = "Shop";
				cboFromShop.ValueMember = "Shop ID";
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, "closing_date is null ");
				cboToShop.DataSource = filterDataFromDataTable2;
				cboToShop.DisplayMember = "Shop";
				cboToShop.ValueMember = "Shop ID";
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and closing_date is null ");
				cboFromShop.DataSource = filterDataFromDataTable3;
				cboFromShop.DisplayMember = "Shop";
				cboFromShop.ValueMember = "Shop ID";
				cboToShop.DataSource = filterDataFromDataTable3;
				cboToShop.DisplayMember = "Shop";
				cboToShop.ValueMember = "Shop ID";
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
		objModel = new STROneToOne();
		objModel.FromShopID = Conversions.ToInteger(cboFromShop.SelectedValue);
		objModel.ToShopID = Conversions.ToInteger(cboToShop.SelectedValue);
		objModel.Product_Item_ID = uiCtrlProductCode.ProductItemID;
		objModel.Inc_SourceQty = chkIncludeSourceQty.Checked;
		dtProductHelp.AcceptChanges();
		checked
		{
			int num = dtProductHelp.Rows.Count - 1;
			int num2 = 0;
			string text = default(string);
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				text = text + "," + dtProductHelp.Rows[num2][0].ToString();
				num2++;
			}
			objModel.Product_Item_IDs = Strings.Mid(text, 2, Strings.Len(text));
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
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(cboFromShop.SelectedValue, 0, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSourceShopValidation"));
			cboFromShop.Focus();
			return false;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(cboToShop.SelectedValue, 0, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDestShopValidation"));
			cboToShop.Focus();
			return false;
		}
		if (grdAllRecords.RowCount <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoProductSelected"));
			uiCtrlProductCode.Focus();
			return false;
		}
		return true;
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
			txtProductQty.Text = "";
			txtProductQty.Enabled = false;
			txtProductQty.Enabled = false;
			chkEnablePrdQty.Checked = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				grpHolding.Visible = false;
			}
			else
			{
				CheckFileNumberForButtonDisable();
			}
			chkIncludeSourceQty.Checked = true;
			grdAllRecords.DataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
		btnFirst.Enabled = false;
		btnPrevious.Enabled = false;
		btnNext.Enabled = false;
		btnLast.Enabled = false;
		btnSave.Enabled = false;
		btnDelete.Enabled = false;
		btnUpdate.Enabled = false;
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

	private DataTable GetProductHelp()
	{
		STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
		if (dtProductHelp == null)
		{
			dtProductHelp = new DataTable();
		}
		DataRowView dataRowView = (DataRowView)cboToShop.SelectedItem;
		if (dtProductHelp.Columns.Count <= 0)
		{
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(int);
			if (!dtProductHelp.Columns.Contains("Sr No"))
			{
				dataColumn.ColumnName = "Sr No";
				dtProductHelp.Columns.Add(dataColumn);
			}
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = typeof(string);
			if (!dtProductHelp.Columns.Contains("Product_Pic"))
			{
				dataColumn2.ColumnName = "Product_Pic";
				dtProductHelp.Columns.Add(dataColumn2);
			}
			DataColumn column = new DataColumn("PrdCode", typeof(string));
			dtProductHelp.Columns.Add(column);
			DataColumn column2 = new DataColumn("PrdName", typeof(string));
			dtProductHelp.Columns.Add(column2);
			DataColumn column3 = new DataColumn("PrdItemID", typeof(int));
			dtProductHelp.Columns.Add(column3);
			DataColumn column4 = new DataColumn("SizeCode", typeof(string));
			dtProductHelp.Columns.Add(column4);
			DataColumn column5 = new DataColumn("SizeName", typeof(string));
			dtProductHelp.Columns.Add(column5);
			DataColumn column6 = new DataColumn("SizeID", typeof(int));
			dtProductHelp.Columns.Add(column6);
			DataColumn column7 = new DataColumn("ColorID", typeof(int));
			dtProductHelp.Columns.Add(column7);
			DataColumn column8 = new DataColumn("ColorCode", typeof(string));
			dtProductHelp.Columns.Add(column8);
			DataColumn column9 = new DataColumn("ColorName", typeof(string));
			dtProductHelp.Columns.Add(column9);
			if (!dtProductHelp.Columns.Contains("ProductPrice"))
			{
				dtProductHelp.Columns.Add("ProductPrice", typeof(double));
				dtProductHelp.Columns["ProductPrice"].Caption = "Article Rate";
			}
			DataColumn column10 = new DataColumn("Source Qty", typeof(double));
			dtProductHelp.Columns.Add(column10);
			DataColumn dataColumn3 = new DataColumn(dataRowView[0].ToString(), typeof(double));
			dtProductHelp.Columns.Add(dataColumn3);
			DataColumn column11 = new DataColumn(dataRowView[0].ToString() + "-Prev Bal", typeof(double));
			dtProductHelp.Columns.Add(column11);
			DataColumn dataColumn4 = new DataColumn();
			DataColumn dataColumn5 = new DataColumn();
			dataColumn4.DataType = typeof(double);
			dataColumn5.DataType = typeof(double);
			dataColumn4.ColumnName = "Total Order Qty";
			dataColumn5.ColumnName = "Src.Bal Qty";
			if (!dtProductHelp.Columns.Contains("Total Order Qty"))
			{
				dtProductHelp.Columns.Add(dataColumn4);
			}
			if (!dtProductHelp.Columns.Contains("Src.Bal Qty"))
			{
				dtProductHelp.Columns.Add(dataColumn5);
			}
			if (!dtProductHelp.Columns.Contains("NetAmount"))
			{
				dtProductHelp.Columns.Add("NetAmount", typeof(double), "isnull([ProductPrice],0) * isnull([" + dataColumn3.ColumnName + "],0)");
				dtProductHelp.Columns["NetAmount"].Caption = "Net Amount";
			}
			UniqueConstraint constraint = new UniqueConstraint("PrdItemID", dtProductHelp.Columns["PrdItemID"], isPrimaryKey: true);
			dtProductHelp.Constraints.Add(constraint);
		}
		DataRow dataRow = dtProductHelp.Rows.Find(uiCtrlProductCode.ProductItemID);
		int count = dtProductHelp.Rows.Count;
		FillModel();
		double value = ((!chkIncludeSourceQty.Checked) ? sTROneToOneDAL.GetShopProductQtyCrnt(objModel) : sTROneToOneDAL.SingleShopOrderedQty(objModel));
		double shopProductQtyInProcess = sTROneToOneDAL.GetShopProductQtyInProcess(objModel);
		value = Math.Round(value, global::Utility.Utility.gintQtyRound);
		shopProductQtyInProcess = Math.Round(shopProductQtyInProcess, global::Utility.Utility.gintQtyRound);
		int row;
		if (dataRow != null)
		{
			dataRow[dataRowView[0].ToString()] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow[dataRowView[0].ToString()], Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProductQty.Text, "", TextCompare: false) == 0, 1, txtProductQty.Text))));
			dataRow["Source Qty"] = value;
			dataRow[dataRowView[0].ToString() + "-Prev Bal"] = shopProductQtyInProcess;
			dataRow["Total Order Qty"] = RuntimeHelpers.GetObjectValue(dataRow[dataRowView[0].ToString()]);
			dataRow["Src.Bal Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(value, dataRow[dataRowView[0].ToString()]);
			row = dtProductHelp.Rows.IndexOf(dataRow);
		}
		else
		{
			DataRow dataRow2 = dtProductHelp.NewRow();
			dataRow2["Sr No"] = Conversion.Val(Conversions.ToString(dtProductHelp.Rows.Count) + "") + Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProductQty.Text, "", TextCompare: false) == 0, 1, txtProductQty.Text)));
			dataRow2["Product_Pic"] = "";
			dataRow2["PrdName"] = uiCtrlProductCode.ProductName;
			dataRow2["PrdItemID"] = uiCtrlProductCode.ProductItemID;
			dataRow2["PrdCode"] = uiCtrlProductCode.ProductCode;
			dataRow2["ColorID"] = uiCtrlProductCode.CombinitionID;
			dataRow2["ColorCode"] = uiCtrlProductCode.CombinitionCode;
			dataRow2["ColorName"] = uiCtrlProductCode.CombinitionName;
			dataRow2["SizeCode"] = uiCtrlProductCode.SizeCode;
			dataRow2["SizeName"] = uiCtrlProductCode.SizeName;
			dataRow2["SizeID"] = uiCtrlProductCode.SizeID;
			dataRow2["ProductPrice"] = uiCtrlProductCode.Price;
			dataRow2["Source Qty"] = value;
			dataRow2[dataRowView[0].ToString()] = Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProductQty.Text, "", TextCompare: false) == 0, 1, txtProductQty.Text)));
			dataRow2[dataRowView[0].ToString() + "-Prev Bal"] = shopProductQtyInProcess;
			dataRow2["Total Order Qty"] = RuntimeHelpers.GetObjectValue(dataRow2[dataRowView[0].ToString()]);
			dataRow2["Src.Bal Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(value, dataRow2[dataRowView[0].ToString()]);
			dtProductHelp.Rows.InsertAt(dataRow2, 0);
			row = dtProductHelp.Rows.IndexOf(dataRow2);
		}
		grdAllRecords.DataSource = null;
		grdAllRecords.DataSource = dtProductHelp;
		try
		{
			grdAllRecords.Row = row;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		grdAllRecords.RetrieveStructure();
		ApplyGridSettings();
		DataTable result = default(DataTable);
		return result;
	}

	private DataTable CreateDestinationShop()
	{
		DataTable dataTable = new DataTable();
		if (dataTable.Columns.Count <= 0)
		{
			DataColumn column = new DataColumn("ShopID", typeof(int));
			dataTable.Columns.Add(column);
			DataColumn column2 = new DataColumn("ShopCode", typeof(string));
			dataTable.Columns.Add(column2);
			DataColumn column3 = new DataColumn("ShopName", typeof(string));
			dataTable.Columns.Add(column3);
		}
		UniqueConstraint constraint = new UniqueConstraint("ShopCode", dataTable.Columns["ShopCode"], isPrimaryKey: true);
		dataTable.Constraints.Add(constraint);
		DataRow dataRow = dataTable.NewRow();
		dataRow["ShopID"] = RuntimeHelpers.GetObjectValue(cboToShop.SelectedValue);
		dataRow["ShopName"] = cboToShop.SelectedItem.ToString();
		DataRowView dataRowView = (DataRowView)cboToShop.SelectedItem;
		dataRow["ShopCode"] = RuntimeHelpers.GetObjectValue(dataRowView[0]);
		dataTable.Rows.Add(dataRow);
		return dataTable;
	}

	private DataTable GetProduct_ForLoader(DataView objDV, double Qty)
	{
		STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
		if (dtProductHelp == null)
		{
			dtProductHelp = new DataTable();
		}
		DataRowView dataRowView = (DataRowView)cboToShop.SelectedItem;
		if (dtProductHelp.Columns.Count <= 0)
		{
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(int);
			if (!dtProductHelp.Columns.Contains("Sr No"))
			{
				dataColumn.ColumnName = "Sr No";
				dtProductHelp.Columns.Add(dataColumn);
			}
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = typeof(string);
			if (!dtProductHelp.Columns.Contains("Product_Pic"))
			{
				dataColumn2.ColumnName = "Product_Pic";
				dtProductHelp.Columns.Add(dataColumn2);
			}
			DataColumn column = new DataColumn("PrdCode", typeof(string));
			dtProductHelp.Columns.Add(column);
			DataColumn column2 = new DataColumn("PrdName", typeof(string));
			dtProductHelp.Columns.Add(column2);
			DataColumn column3 = new DataColumn("PrdItemID", typeof(int));
			dtProductHelp.Columns.Add(column3);
			DataColumn column4 = new DataColumn("SizeCode", typeof(string));
			dtProductHelp.Columns.Add(column4);
			DataColumn column5 = new DataColumn("SizeName", typeof(string));
			dtProductHelp.Columns.Add(column5);
			DataColumn column6 = new DataColumn("SizeID", typeof(int));
			dtProductHelp.Columns.Add(column6);
			DataColumn column7 = new DataColumn("ColorID", typeof(int));
			dtProductHelp.Columns.Add(column7);
			DataColumn column8 = new DataColumn("ColorCode", typeof(string));
			dtProductHelp.Columns.Add(column8);
			DataColumn column9 = new DataColumn("ColorName", typeof(string));
			dtProductHelp.Columns.Add(column9);
			if (!dtProductHelp.Columns.Contains("ProductPrice"))
			{
				dtProductHelp.Columns.Add("ProductPrice", typeof(double));
				dtProductHelp.Columns["ProductPrice"].Caption = "Article Rate";
			}
			DataColumn column10 = new DataColumn("Source Qty", typeof(double));
			dtProductHelp.Columns.Add(column10);
			DataColumn dataColumn3 = new DataColumn(dataRowView[0].ToString(), typeof(double));
			dtProductHelp.Columns.Add(dataColumn3);
			DataColumn column11 = new DataColumn(dataRowView[0].ToString() + "-Prev Bal", typeof(double));
			dtProductHelp.Columns.Add(column11);
			DataColumn dataColumn4 = new DataColumn();
			DataColumn dataColumn5 = new DataColumn();
			dataColumn4.DataType = typeof(double);
			dataColumn5.DataType = typeof(double);
			dataColumn4.ColumnName = "Total Order Qty";
			dataColumn5.ColumnName = "Src.Bal Qty";
			if (!dtProductHelp.Columns.Contains("Total Order Qty"))
			{
				dtProductHelp.Columns.Add(dataColumn4);
			}
			if (!dtProductHelp.Columns.Contains("Src.Bal Qty"))
			{
				dtProductHelp.Columns.Add(dataColumn5);
			}
			if (!dtProductHelp.Columns.Contains("NetAmount"))
			{
				dtProductHelp.Columns.Add("NetAmount", typeof(double), "isnull([ProductPrice],0) * isnull([" + dataColumn3.ColumnName + "],0)");
				dtProductHelp.Columns["NetAmount"].Caption = "Net Amount";
			}
			UniqueConstraint constraint = new UniqueConstraint("PrdItemID", dtProductHelp.Columns["PrdItemID"], isPrimaryKey: true);
			dtProductHelp.Constraints.Add(constraint);
		}
		DataRow dataRow = dtProductHelp.Rows.Find(objDV[0]["Product Item ID"].ToString());
		int count = dtProductHelp.Rows.Count;
		objModel = new STROneToOne();
		objModel.FromShopID = Conversions.ToInteger(cboFromShop.SelectedValue);
		objModel.ToShopID = Conversions.ToInteger(cboToShop.SelectedValue);
		objModel.Product_Item_ID = Conversions.ToInteger(objDV[0]["Product Item ID"]);
		double num = ((!chkIncludeSourceQty.Checked) ? sTROneToOneDAL.GetShopProductQtyCrnt(objModel) : sTROneToOneDAL.SingleShopOrderedQty(objModel));
		double shopProductQtyInProcess = sTROneToOneDAL.GetShopProductQtyInProcess(objModel);
		if (dataRow != null)
		{
			dataRow[dataRowView[0].ToString()] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow[dataRowView[0].ToString()], Qty);
			dataRow["Source Qty"] = num;
			dataRow[dataRowView[0].ToString() + "-Prev Bal"] = shopProductQtyInProcess;
			dataRow["Total Order Qty"] = RuntimeHelpers.GetObjectValue(dataRow[dataRowView[0].ToString()]);
			dataRow["Src.Bal Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num, dataRow[dataRowView[0].ToString()]);
		}
		else
		{
			DataRow dataRow2 = dtProductHelp.NewRow();
			dataRow2["Sr No"] = Conversion.Val(Conversions.ToString(dtProductHelp.Rows.Count) + "") + 1.0;
			dataRow2["Product_Pic"] = "";
			dataRow2["PrdName"] = objDV[0]["Product Name"].ToString();
			dataRow2["PrdItemID"] = RuntimeHelpers.GetObjectValue(objDV[0]["Product Item ID"]);
			dataRow2["PrdCode"] = objDV[0]["Product Code"].ToString();
			dataRow2["ColorID"] = RuntimeHelpers.GetObjectValue(objDV[0]["Combinition ID"]);
			dataRow2["ColorCode"] = objDV[0]["Combinition"].ToString();
			dataRow2["ColorName"] = objDV[0]["Combinition Name"].ToString();
			dataRow2["SizeCode"] = objDV[0]["Size"].ToString();
			dataRow2["SizeName"] = objDV[0]["Size Name"].ToString();
			dataRow2["SizeID"] = RuntimeHelpers.GetObjectValue(objDV[0]["Size ID"]);
			dataRow2["ProductPrice"] = RuntimeHelpers.GetObjectValue(objDV[0]["Price"]);
			dataRow2["Source Qty"] = num;
			dataRow2[dataRowView[0].ToString()] = Qty;
			dataRow2[dataRowView[0].ToString() + "-Prev Bal"] = shopProductQtyInProcess;
			dataRow2["Total Order Qty"] = RuntimeHelpers.GetObjectValue(dataRow2[dataRowView[0].ToString()]);
			dataRow2["Src.Bal Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num, dataRow2[dataRowView[0].ToString()]);
			dtProductHelp.Rows.Add(dataRow2);
		}
		DataTable result = default(DataTable);
		return result;
	}

	private void ClearGrid()
	{
		dtProductHelp = null;
		grdAllRecords.DataSource = null;
	}

	private DataTable GetProduct_ForGRNLoader(DataTable objDT)
	{
		STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
		DataView defaultView = default(DataView);
		if (objDT.Rows.Count > 0)
		{
			DataRowView dataRowView = (DataRowView)cboToShop.SelectedItem;
			objDT.Columns.Add("ProductPrice", typeof(double));
			objDT.Columns["ProductPrice"].Caption = "Article Rate";
			objDT.Columns["ProductPrice"].SetOrdinal(objDT.Columns.IndexOf("Source Qty"));
			objDT.Columns.Add("NetAmount", typeof(double), "isnull([ProductPrice],0) * isnull([" + dataRowView["Shop Code"].ToString() + "],0)");
			objDT.Columns["NetAmount"].Caption = "Net Amount";
			defaultView = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy().DefaultView;
		}
		checked
		{
			int num = objDT.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				defaultView.RowFilter = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product Item ID] = ", objDT.Rows[num2]["PrdItemID"]));
				if (defaultView.Count > 0)
				{
					objDT.Rows[num2]["ProductPrice"] = RuntimeHelpers.GetObjectValue(defaultView[0]["Price"]);
				}
				else
				{
					objDT.Rows[num2]["ProductPrice"] = 0;
				}
				objDT.Rows[num2]["sr No"] = num2 + 1;
				objModel = new STROneToOne();
				objModel.FromShopID = Conversions.ToInteger(cboFromShop.SelectedValue);
				objModel.ToShopID = Conversions.ToInteger(cboToShop.SelectedValue);
				objModel.Product_Item_ID = Conversions.ToInteger(objDT.Rows[num2]["PrdItemID"]);
				double num5 = ((!chkIncludeSourceQty.Checked) ? sTROneToOneDAL.GetShopProductQtyCrnt(objModel) : sTROneToOneDAL.SingleShopOrderedQty(objModel));
				double shopProductQtyInProcess = sTROneToOneDAL.GetShopProductQtyInProcess(objModel);
				objDT.Rows[num2]["Source Qty"] = num5;
				objDT.Rows[num2][14] = shopProductQtyInProcess;
				objDT.Rows[num2]["Src.Bal Qty"] = num5 - shopProductQtyInProcess;
				num2++;
			}
			if (dtProductHelp == null)
			{
				dtProductHelp = new DataTable();
			}
			if (objDT.Rows.Count != 0)
			{
				dtProductHelp = objDT;
				UniqueConstraint constraint = new UniqueConstraint("PrdItemID", dtProductHelp.Columns["PrdItemID"], isPrimaryKey: true);
				dtProductHelp.Constraints.Add(constraint);
			}
			return dtProductHelp;
		}
	}

	private DataTable GetProduct_ForSTRShopRequest(DataTable objDT)
	{
		STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
		DataRowView dataRowView = (DataRowView)cboToShop.SelectedItem;
		objDT.Columns.Add("ProductPrice", typeof(double));
		objDT.Columns["ProductPrice"].Caption = "Article Rate";
		objDT.Columns["ProductPrice"].SetOrdinal(objDT.Columns.IndexOf("Source Qty"));
		objDT.Columns.Add("NetAmount", typeof(double), "isnull([ProductPrice],0) * isnull([" + dataRowView["Shop Code"].ToString() + "],0)");
		objDT.Columns["NetAmount"].Caption = "Net Amount";
		DataView defaultView = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy().DefaultView;
		checked
		{
			int num = objDT.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				defaultView.RowFilter = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product Item ID] = ", objDT.Rows[num2]["PrdItemID"]));
				if (defaultView.Count > 0)
				{
					objDT.Rows[num2]["ProductPrice"] = RuntimeHelpers.GetObjectValue(defaultView[0]["Price"]);
				}
				else
				{
					objDT.Rows[num2]["ProductPrice"] = 0;
				}
				objDT.Rows[num2]["sr No"] = num2 + 1;
				objModel = new STROneToOne();
				objModel.FromShopID = Conversions.ToInteger(objDT.Rows[num2]["From Shop ID"]);
				objModel.ToShopID = Conversions.ToInteger(objDT.Rows[num2]["To Shop ID"]);
				objModel.Product_Item_ID = Conversions.ToInteger(objDT.Rows[num2]["PrdItemID"]);
				double num5 = ((!chkIncludeSourceQty.Checked) ? sTROneToOneDAL.GetShopProductQtyCrnt(objModel) : sTROneToOneDAL.SingleShopOrderedQty(objModel));
				double shopProductQtyInProcess = sTROneToOneDAL.GetShopProductQtyInProcess(objModel);
				objDT.Rows[num2]["Source Qty"] = num5;
				objDT.Rows[num2][14] = shopProductQtyInProcess;
				objDT.Rows[num2]["Src.Bal Qty"] = num5 - shopProductQtyInProcess;
				num2++;
			}
			dtSTRRequest = objDT;
			if (dtProductHelp == null)
			{
				dtProductHelp = new DataTable();
			}
			if (objDT.Rows.Count != 0)
			{
				dtProductHelp = objDT;
				UniqueConstraint constraint = new UniqueConstraint("PrdItemID", dtProductHelp.Columns["PrdItemID"], isPrimaryKey: true);
				dtProductHelp.Constraints.Add(constraint);
			}
			return dtProductHelp;
		}
	}

	private void frmMasterSTROneToOne_Activated(object sender, EventArgs e)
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

	private void frmMasterSTROneToOne_KeyDown(object sender, KeyEventArgs e)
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
					DeleteFiles();
					ClearGrid();
					ReSetControls();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				DeleteFiles();
				ReSetControls();
				ClearGrid();
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.KeyCode == Keys.F9)
			{
				if (grdAllRecords.RowCount > 0)
				{
					grdAllRecords.Focus();
					grdAllRecords.Col = 13;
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "STR Single Shop to Single Destination");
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

	private void frmMasterSTROneToOne_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			uiCtrlProductCode.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
			FillCombos();
			ClearGrid();
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			txtProductQty.Enabled = chkEnablePrdQty.Checked;
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			cboFromShop.Focus();
			TempFileMaster = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "TempFileMaster.xml";
			TempFileDetail = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "TempFileDetail.xml";
			CheckFileNumberForButtonDisable();
			int.TryParse(global::Utility.Utility.GetSystemConfigurationValue("TimeStampForAutoSave"), out time);
			KeyPreview = true;
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product");
			CheckBox checkBox = chkHoldPrd;
			bool result = checkBox.Checked;
			bool.TryParse(systemConfigurationValue, out result);
			checkBox.Checked = result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboFromShop_DropDownClosed(object sender, EventArgs e)
	{
		int num = Conversions.ToInteger(cboFromShop.SelectedValue);
		int num2 = Conversions.ToInteger(cboToShop.SelectedValue);
		dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Closing_Date] is null and [Shop ID] not in (", cboFromShop.SelectedValue), ")")));
		cboToShop.DataSource = filterDataFromDataTable;
		cboToShop.DisplayMember = "Shop";
		cboToShop.ValueMember = "Shop ID";
		if ((num == num2) & (cboToShop.Items.Count > 1))
		{
			cboToShop.SelectedIndex = 1;
		}
		else
		{
			cboToShop.SelectedValue = num2;
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				DeleteFiles();
				ReSetControls();
				ClearGrid();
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
				DeleteFiles();
				ReSetControls();
				ClearGrid();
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
		}
	}

	private void chkEnablePrdQty_CheckedChanged(object sender, EventArgs e)
	{
		txtProductQty.Enabled = chkEnablePrdQty.Checked;
		if (chkEnablePrdQty.Checked)
		{
			txtProductQty.Focus();
		}
	}

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		Str_Req_ID = 0;
		Str_req_Shp_id = 0;
		if (cboFromShop.SelectedIndex <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSourceShopValidation"));
			cboFromShop.Focus();
			return;
		}
		if (cboToShop.SelectedIndex <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDestShopValidation"));
			cboToShop.Focus();
			return;
		}
		if (sender.WhichKeyPressed == sender.SKUHelpKeyWithPackQty)
		{
			if (sender.Qty <= 0.0)
			{
				txtProductQty.Text = Conversions.ToString(1);
			}
			else
			{
				txtProductQty.Text = Conversions.ToString(sender.Qty);
			}
		}
		GetProductHelp();
		txtProductQty.Text = Conversions.ToString(1);
		if (chkEnablePrdQty.Checked)
		{
			uiCtrlProductCode.Text = uiCtrlProductCode.txtProductCode.Text;
			txtProductQty.Focus();
			txtProductQty.Text = Conversions.ToString(1);
		}
	}

	private void btnStep_Click(object sender, EventArgs e)
	{
		if (!IsValidate())
		{
			return;
		}
		STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
		FillModel();
		DataTable dataTable = CreateDestinationShop();
		Shop shop = new Shop();
		DataRowView dataRowView = (DataRowView)cboFromShop.SelectedItem;
		shop.ShopID = Conversions.ToInteger(dataRowView["Shop ID"].ToString());
		shop.ShopName = dataRowView["Shop"].ToString();
		shop.ShopCode = dataRowView["Shop Code"].ToString();
		shop.IncludeSourceQty = Conversions.ToBoolean(Interaction.IIf(chkIncludeSourceQty.Checked, "True", "False"));
		shop.STRMode = "OneToOne";
		shop.Comments = varBatchNo;
		MDIParent1 mdiParent = default(MDIParent1);
		foreach (Form openForm in Application.OpenForms)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
			{
				mdiParent = (MDIParent1)openForm;
			}
		}
		foreach (Form openForm2 in Application.OpenForms)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm2.Name, MyProject.Forms.frmSTRBeforeGeneration.Name, TextCompare: false) == 0)
			{
				openForm2.BringToFront();
				return;
			}
		}
		dtProductHelp.Columns.RemoveAt(17);
		dtProductHelp.Columns.RemoveAt(11);
		frmSTRBeforeGeneration frmSTRBeforeGeneration2 = new frmSTRBeforeGeneration(dtProductHelp, dataTable, shop, Str_Req_ID, Str_req_Shp_id);
		ModUtlGlobalFunctions.ApplyStyleSheet(frmSTRBeforeGeneration2, "frmSTRBeforeGeneration");
		frmSTRBeforeGeneration2.ControlBox = true;
		frmSTRBeforeGeneration2.FormBorderStyle = FormBorderStyle.Sizable;
		frmSTRBeforeGeneration2.MaximizeBox = true;
		frmSTRBeforeGeneration2.WindowState = FormWindowState.Maximized;
		frmSTRBeforeGeneration2.MdiParent = mdiParent;
		frmSTRBeforeGeneration2.Show();
		ReSetControls();
		DeleteFiles();
		ClearGrid();
	}

	private void cboLineItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		ClearGrid();
	}

	private void cboFromShop_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void cboFromShop_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Down)
		{
			int num = Conversions.ToInteger(cboFromShop.SelectedValue);
			int num2 = Conversions.ToInteger(cboToShop.SelectedValue);
			dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Closing_Date] is null and [Shop ID] not in (", cboFromShop.SelectedValue), ")")));
			cboToShop.DataSource = filterDataFromDataTable;
			cboToShop.DisplayMember = "Shop";
			cboToShop.ValueMember = "Shop ID";
			if (num == num2)
			{
				cboToShop.SelectedIndex = 1;
			}
			else
			{
				cboToShop.SelectedValue = num2;
			}
		}
	}

	private void cboFromShop_SelectedIndexChanged(object sender, EventArgs e)
	{
		ClearGrid();
	}

	private void cboToShop_SelectedIndexChanged(object sender, EventArgs e)
	{
		ClearGrid();
	}

	private void chkIncludeSourceQty_CheckedChanged(object sender, EventArgs e)
	{
		ClearGrid();
	}

	private void frmMasterSTROneToOne_Resize(object sender, EventArgs e)
	{
	}

	private void chkHoldPrd_CheckedChanged(object sender, EventArgs e)
	{
		uiCtrlProductCode.AllowHold = chkHoldPrd.Checked;
	}

	private void txtProductQty_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			uiCtrlProductCode.Focus();
		}
	}

	private void btnLoadFromFile_Click(object sender, EventArgs e)
	{
		Str_Req_ID = 0;
		Str_req_Shp_id = 0;
		ClearGrid();
		if (cboFromShop.SelectedIndex <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSourceShopValidation"));
			return;
		}
		if (cboToShop.SelectedIndex <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDestShopValidation"));
			return;
		}
		dlgSTRFile.Filter = "Text (*.txt)|*.txt";
		dlgSTRFile.FilterIndex = 0;
		dlgSTRFile.ShowDialog();
		string fileName = dlgSTRFile.FileName;
		int num = 0;
		if (strProdNotFound == null)
		{
			strProdNotFound = new StringBuilder();
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(fileName, "", TextCompare: false) == 0)
		{
			return;
		}
		StreamReader streamReader = File.OpenText(fileName);
		string[] array = null;
		string[] array2 = null;
		DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
		ModUtlGlobalFunctions.ShowProgressBar("Loading STR Data", this);
		checked
		{
			while (streamReader.Peek() != -1)
			{
				string text = streamReader.ReadLine().Trim();
				if (Strings.Len(text.ToString()) <= 0)
				{
					continue;
				}
				array = text.Split(',');
				int num2 = array.Length - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Information.UBound(array) == 1)
					{
						if (!Versioned.IsNumeric(array[1]))
						{
							break;
						}
						if (num3 == 0 && Conversions.ToDouble(array[1]) > 0.0)
						{
							DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Product code] = '" + Strings.Replace(array[0].ToString(), "'", "''") + "'  ");
							if (filterDataFromDataTable.Count > 0)
							{
								GetProduct_ForLoader(filterDataFromDataTable, Conversions.ToDouble(array[1]));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsCutomerOldBarcodeEnabled"), "True", TextCompare: false) == 0)
							{
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU code] = '" + Strings.Replace(array[0].ToString(), "'", "''") + "'  ");
								if (filterDataFromDataTable.Count == 0)
								{
									filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU code 2] = '" + Strings.Replace(array[0].ToString(), "'", "''") + "'  ");
								}
								if (filterDataFromDataTable.Count == 0)
								{
									filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU code 3] = '" + Strings.Replace(array[0].ToString(), "'", "''") + "'  ");
								}
								if (filterDataFromDataTable.Count == 0)
								{
									filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU code 4] = '" + Strings.Replace(array[0].ToString(), "'", "''") + "'  ");
								}
								if (filterDataFromDataTable.Count == 0)
								{
									filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU code 5] = '" + Strings.Replace(array[0].ToString(), "'", "''") + "'  ");
								}
								if (filterDataFromDataTable.Count > 0)
								{
									GetProduct_ForLoader(filterDataFromDataTable, Conversions.ToDouble(array[1]));
								}
								else
								{
									strProdNotFound.AppendLine(array[0].ToString());
								}
							}
							else
							{
								strProdNotFound.AppendLine(array[0].ToString());
							}
						}
					}
					else
					{
						strProdNotFound.AppendLine(array[0].ToString());
					}
					num3++;
				}
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strProdNotFound.ToString(), "", TextCompare: false) != 0)
			{
				StreamWriter streamWriter;
				if (!File.Exists(Application.StartupPath + "\\STRReadMe.txt"))
				{
					streamWriter = new StreamWriter(Application.StartupPath + "\\STRReadMe.txt");
				}
				else
				{
					streamWriter = new StreamWriter(Application.StartupPath + "\\STRReadMe.txt");
					streamWriter.Write("");
				}
				streamWriter.Write(strProdNotFound.ToString());
				streamWriter.AutoFlush = true;
				strProdNotFound = null;
				streamWriter.Close();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductNotFoundSTR") + " " + Application.StartupPath);
			}
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dtProductHelp;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
	}

	private void txtProductQty_TextChanged(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric(txtProductQty.Text.Trim()))
		{
			txtProductQty.Text = "";
		}
	}

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if (e.Column.Index == 12)
		{
			if (Conversion.Val(e.Value.ToString()) <= 0.0)
			{
				e.Value = 1;
			}
			ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true);
		}
	}

	private void cboFromShop_Validated(object sender, EventArgs e)
	{
	}

	private void btnGRNLoader_Click(object sender, EventArgs e)
	{
		Str_Req_ID = 0;
		Str_req_Shp_id = 0;
		ClearGrid();
		if (cboFromShop.SelectedIndex <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSourceShopValidation"));
			return;
		}
		if (cboToShop.SelectedIndex <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDestShopValidation"));
			return;
		}
		foreach (Form openForm in Application.OpenForms)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
			{
				MDIParent1 mDIParent = (MDIParent1)openForm;
			}
		}
		foreach (Form openForm2 in Application.OpenForms)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm2.Name, MyProject.Forms.frmSTRLoaderByGRN.Name, TextCompare: false) == 0)
			{
				openForm2.BringToFront();
				return;
			}
		}
		DataRowView dataRowView = (DataRowView)cboToShop.SelectedItem;
		frmSTRLoaderByGRN frmSTRLoaderByGRN2 = new frmSTRLoaderByGRN(RuntimeHelpers.GetObjectValue(cboFromShop.SelectedValue), dataRowView["Shop Code"].ToString());
		ModUtlGlobalFunctions.ApplyStyleSheet(frmSTRLoaderByGRN2, "frmSTRLoaderByGRN");
		DataTable dataTable = new DataTable();
		if (frmSTRLoaderByGRN2.ShowDialog() == DialogResult.OK)
		{
			dataTable = (DataTable)frmSTRLoaderByGRN2.Tag;
		}
		if (dataTable != null)
		{
			if (dataTable.Columns.Contains("Batch No"))
			{
				varBatchNo = Conversions.ToString(dataTable.Rows[0]["Batch No"]);
				dataTable.Columns.Remove("Batch No");
			}
			DataTable product_ForGRNLoader = GetProduct_ForGRNLoader(dataTable);
			grdAllRecords.DataSource = product_ForGRNLoader;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		else
		{
			grdAllRecords.DataSource = null;
		}
	}

	private void frmMasterSTROneToOne_FormClosed(object sender, FormClosedEventArgs e)
	{
		timerForHolding.Stop();
		timerForHolding.Enabled = false;
	}

	private void timerForHolding_Disposed(object sender, EventArgs e)
	{
		timerForHolding.Enabled = false;
	}

	private void timerForHolding_Tick(object sender, EventArgs e)
	{
		if ((grdAllRecords.RecordCount == 0) & (cboFromShop.SelectedIndex == 0) & (cboToShop.SelectedIndex == 0) & (cboIssuedBy.SelectedIndex == 0))
		{
			timerForHolding.Stop();
			timerForHolding.Enabled = false;
		}
		else if ((grdAllRecords.RecordCount != 0) & (cboFromShop.SelectedIndex != 0) & (cboToShop.SelectedIndex != 0) & (cboIssuedBy.SelectedIndex != 0))
		{
			if (!Directory.Exists(FilePath))
			{
				Directory.CreateDirectory(FilePath);
			}
			MakeXMLFile(TempFileMaster, TempFileDetail);
			temp = true;
		}
	}

	private void grdAllRecords_RowCountChanged(object sender, EventArgs e)
	{
		try
		{
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) != 0) & (time != 0)) && !timerForHolding.Enabled)
			{
				timerForHolding.Enabled = true;
				timerForHolding.Interval = checked(1000 * time);
				timerForHolding.Start();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmMasterSTROneToOne_Shown(object sender, EventArgs e)
	{
		try
		{
			if (((time != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) != 0)) && File.Exists(FilePath + TempFileMaster))
			{
				int num = (int)MessageBox.Show("There is an unsaved record. Do you want to reload it?", "Candela", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (num == 6)
				{
					loadXMLfiles(TempFileMaster, TempFileDetail);
					File.Delete(FilePath + TempFileDetail);
					File.Delete(FilePath + TempFileMaster);
				}
				else
				{
					File.Delete(FilePath + TempFileDetail);
					File.Delete(FilePath + TempFileMaster);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void DeleteFiles(string file1 = "")
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(file1, "", TextCompare: false) != 0)
		{
			CurrentFile = file1;
		}
		else
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0) & !temp)
			{
				return;
			}
			if (temp & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0))
			{
				File.Delete(FilePath + TempFileMaster);
				File.Delete(FilePath + TempFileDetail);
			}
			else if (temp)
			{
				File.Delete(FilePath + TempFileMaster);
				File.Delete(FilePath + TempFileDetail);
			}
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) != 0)
		{
			File.Delete(FilePath + CurrentFile);
			string[] array = CurrentFile.Split('-');
			File.Delete(FilePath + "D-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-STR1To1-" + array[3]);
		}
		CurrentFile = "";
	}

	public void MakeXMLFile(string MasterFile, string DetailFile)
	{
		DataSet dataSet = new DataSet("dataset");
		DataTable dataTable = new DataTable("Datatable");
		dataTable.Columns.Add("column_name");
		dataTable.Columns.Add("column_value");
		DataRow dataRow = dataTable.NewRow();
		dataRow[0] = cboFromShop.Name;
		dataRow[1] = cboFromShop.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = cboToShop.Name;
		dataRow[1] = cboToShop.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = cboLineItem.Name;
		dataRow[1] = cboLineItem.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = cboIssuedBy.Name;
		dataRow[1] = cboIssuedBy.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = chkIncludeSourceQty.Name;
		dataRow[1] = chkIncludeSourceQty.Checked;
		dataTable.Rows.Add(dataRow);
		dataSet.Tables.Add(dataTable);
		if (Directory.Exists(FilePath))
		{
			dataSet.WriteXml(FilePath + MasterFile);
		}
		else
		{
			Directory.CreateDirectory(FilePath);
			dataSet.WriteXml(FilePath + MasterFile);
		}
		try
		{
			DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
			if (dataTable2.Rows.Count != 0)
			{
				dataTable2.TableName = "Datatable";
				dataTable2.WriteXml(FilePath + DetailFile, XmlWriteMode.WriteSchema);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void loadXMLfiles(string MasterFile, string DetailFile)
	{
		DataSet dataSet = new DataSet();
		dataSet.ReadXml(FilePath + MasterFile);
		DataTable dataTable = dataSet.Tables[0];
		cboFromShop.Text = dataTable.Rows[0][1].ToString();
		cboToShop.Text = dataTable.Rows[1][1].ToString();
		cboLineItem.Text = dataTable.Rows[2][1].ToString();
		cboIssuedBy.Text = dataTable.Rows[3][1].ToString();
		chkIncludeSourceQty.Checked = Conversions.ToBoolean(dataTable.Rows[4][1].ToString());
		DataSet dataSet2 = new DataSet();
		if (!File.Exists(FilePath + DetailFile))
		{
			return;
		}
		dataSet2.ReadXml(FilePath + DetailFile);
		try
		{
			DataTable dataSource = dataSet2.Tables[0];
			grdAllRecords.DataSource = dataSource;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			dtProductHelp = dataSource;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	private void btnShopSTRRequest_Click(object sender, EventArgs e)
	{
		try
		{
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					MDIParent1 mDIParent = (MDIParent1)openForm;
				}
			}
			FillCombos();
			frmSTRShopRequestLoader frmSTRShopRequestLoader2 = new frmSTRShopRequestLoader();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmSTRShopRequestLoader2, "frmSTRShopRequestLoader");
			DataTable dataTable = default(DataTable);
			if (frmSTRShopRequestLoader2.ShowDialog() == DialogResult.OK)
			{
				dataTable = (DataTable)frmSTRShopRequestLoader2.Tag;
			}
			if (dataTable == null)
			{
				return;
			}
			cboFromShop_DropDownClosed(null, null);
			cboFromShop.SelectedValue = RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["From Shop ID"]);
			cboToShop.SelectedValue = RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["To Shop ID"]);
			string text = ((cboFromShop.SelectedValue != null) ? frmSTRShopRequestLoader2.lblToShop.Text : frmSTRShopRequestLoader2.lblFromShop.Text);
			if ((cboFromShop.SelectedValue == null) | (cboToShop.SelectedValue == null))
			{
				DialogResult dialogResult = MessageBox.Show("You don't have the rights to perform the operations at '" + text + "', therefore this record cannot be loaded.", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (dialogResult == DialogResult.OK)
				{
					btnShopSTRRequest_Click(RuntimeHelpers.GetObjectValue(sender), e);
				}
				return;
			}
			DataTable product_ForSTRShopRequest = GetProduct_ForSTRShopRequest(dataTable);
			Str_Req_ID = Conversions.ToInteger(dataTable.Rows[0]["STR_ID"]);
			Str_req_Shp_id = Conversions.ToInteger(dataTable.Rows[0]["STR_Shop_ID"]);
			product_ForSTRShopRequest.Columns.Remove("STR_ID");
			product_ForSTRShopRequest.Columns.Remove("STR_Shop_ID");
			product_ForSTRShopRequest.Columns.Remove("STR Qty");
			product_ForSTRShopRequest.Columns.Remove("From Shop ID");
			product_ForSTRShopRequest.Columns.Remove("To Shop ID");
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = product_ForSTRShopRequest;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (dtProductHelp == null)
			{
				dtProductHelp = new DataTable();
				dtProductHelp = product_ForSTRShopRequest;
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

	private void btnHold_Click(object sender, EventArgs e)
	{
		if ((cboFromShop.SelectedIndex == 0) | (cboToShop.SelectedIndex == 0))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please select a shop first.");
			return;
		}
		if (grdAllRecords.RecordCount == 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please load at least one record in the grid.");
			return;
		}
		int maxNoOfXML = ModUtlGlobalFunctions.GetMaxNoOfXML(FilePath, Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0)
		{
			CurrentFile = "M-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-STR1To1-" + Conversions.ToString(checked(maxNoOfXML + 1)) + ".xml";
		}
		string[] array = CurrentFile.Split('-');
		try
		{
			MakeXMLFile(CurrentFile, "D-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-STR1To1-" + array[3]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, TempFileMaster, TextCompare: false) != 0)
			{
				object right = CurrentFile.Replace(".xml", "");
				MessageBox.Show(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Your STR has been saved as ", right), ". ")), "STR Master One To One", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (File.Exists(FilePath + TempFileMaster))
				{
					File.Delete(FilePath + TempFileMaster);
					File.Delete(FilePath + TempFileDetail);
				}
			}
			CurrentFile = "";
			ReSetControls();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Console.WriteLine(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnHIRetrieve_Click(object sender, EventArgs e)
	{
		try
		{
			frmSearchXMLFile frmSearchXMLFile2 = new frmSearchXMLFile();
			frmSearchXMLFile2.enumForms = global::Utility.Utility.EnumProjectForms.frmStrMasterOneToOne;
			frmSearchXMLFile2.FormText = Text;
			if (frmSearchXMLFile2.ShowDialog() == DialogResult.OK)
			{
				string[] array = (string[])NewLateBinding.LateGet(frmSearchXMLFile2.Tag, null, "Split", new object[1] { "-" }, null, null, null);
				CurrentFile = Conversions.ToString(frmSearchXMLFile2.Tag);
				loadXMLfiles(Conversions.ToString(frmSearchXMLFile2.Tag), "D-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-STR1To1-" + array[3]);
				timerForHolding.Enabled = false;
				frmSearchXMLFile2.Close();
			}
			else
			{
				frmSearchXMLFile2.Close();
			}
			CheckFileNumberForButtonDisable();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void CheckFileNumberForButtonDisable()
	{
		int noOFFiles = ModUtlGlobalFunctions.GETNoOFFiles(FilePath, Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
		if (noOFFiles == 0)
		{
			btnHIRetrieve.Enabled = false;
		}
		else
		{
			btnHIRetrieve.Enabled = true;
		}
		if (grpHolding.Text.Contains("["))
		{
			string[] array = grpHolding.Text.Split('[');
			grpHolding.Text = array[0] + "[" + Conversions.ToString(noOFFiles) + "]";
		}
		else
		{
			grpHolding.Text = grpHolding.Text + "[" + Conversions.ToString(noOFFiles) + "]";
		}
	}

	private void frmMasterSTROneToOne_FormClosing(object sender, FormClosingEventArgs e)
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

	private void LnkPrintStrs_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			bool flag = false;
			MDIParent1 mdiParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.frmPrintStrs.Name, TextCompare: false) == 0)
				{
					flag = true;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mdiParent = (MDIParent1)openForm;
				}
			}
			if (flag)
			{
				MyProject.Forms.frmPrintStrs.Close();
			}
			ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmPrintStrs, MyProject.Forms.frmPrintStrs.Name);
			MyProject.Forms.frmPrintStrs.ControlBox = true;
			MyProject.Forms.frmPrintStrs.FormBorderStyle = FormBorderStyle.Sizable;
			MyProject.Forms.frmPrintStrs.MaximizeBox = true;
			MyProject.Forms.frmPrintStrs.WindowState = FormWindowState.Maximized;
			MyProject.Forms.frmPrintStrs.MdiParent = mdiParent;
			MyProject.Forms.frmPrintStrs.Show();
			MyProject.Forms.frmPrintStrs.BringToFront();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lblName_Click(object sender, EventArgs e)
	{
	}

	private void btnQuickLoader_Click(object sender, EventArgs e)
	{
		try
		{
			Str_Req_ID = 0;
			Str_req_Shp_id = 0;
			ClearGrid();
			if (cboFromShop.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSourceShopValidation"));
				return;
			}
			if (cboToShop.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDestShopValidation"));
				return;
			}
			dlgSTRFile.Filter = "Text (*.txt)|*.txt";
			dlgSTRFile.FilterIndex = 0;
			dlgSTRFile.ShowDialog();
			string fileName = dlgSTRFile.FileName;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(fileName, "", TextCompare: false) == 0)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			dataTable.Columns.Add("ProductCode", typeof(string));
			dataTable.Columns.Add("Qty", typeof(decimal));
			ModUtlGlobalFunctions.ShowProgressBar("Loading STR Data", this);
			string path = fileName;
			Dictionary<string, double> dictionary = new Dictionary<string, double>();
			string[] array = File.ReadAllLines(path);
			try
			{
				string[] array2 = array;
				foreach (string text in array2)
				{
					string[] array3 = text.Split(',');
					string text2 = array3[0].Trim();
					try
					{
						double num = double.Parse(array3[1].Trim());
						if (dictionary.ContainsKey(text2))
						{
							Dictionary<string, double> dictionary2 = dictionary;
							string key = text2;
							dictionary2[key] += num;
						}
						else
						{
							dictionary[text2] = num;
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
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			foreach (KeyValuePair<string, double> item in dictionary)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["ProductCode"] = item.Key;
				dataRow["Qty"] = item.Value;
				dataTable.Rows.Add(dataRow);
			}
			using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
			{
				sqlConnection.Open();
				using SqlCommand sqlCommand = new SqlCommand("sp_FileLoader", sqlConnection);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = new SqlParameter();
				SqlParameter sqlParameter2 = new SqlParameter();
				SqlParameter sqlParameter3 = new SqlParameter();
				sqlParameter.ParameterName = "@MyData";
				sqlParameter.SqlDbType = SqlDbType.Structured;
				sqlParameter.TypeName = "dbo.LoaderType";
				sqlParameter.Value = dataTable;
				sqlCommand.Parameters.Add(sqlParameter);
				sqlParameter2.ParameterName = "@SourceShopID";
				sqlParameter2.SqlDbType = SqlDbType.Int;
				sqlParameter2.Value = RuntimeHelpers.GetObjectValue(cboFromShop.SelectedValue);
				sqlCommand.Parameters.Add(sqlParameter2);
				sqlParameter3.ParameterName = "@DestinationShopID";
				sqlParameter3.SqlDbType = SqlDbType.Int;
				sqlParameter3.Value = RuntimeHelpers.GetObjectValue(cboToShop.SelectedValue);
				sqlCommand.Parameters.Add(sqlParameter3);
				using SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable2);
			}
			if (dataTable2 != null)
			{
				DataRowView dataRowView = (DataRowView)cboToShop.SelectedItem;
				dataTable2.Columns["Qty"].ColumnName = dataRowView[0].ToString();
				dataTable2.Columns["Prev Bal"].ColumnName = dataRowView[0].ToString() + "-Prev Bal";
				grdAllRecords.DataSource = null;
				dtProductHelp = dataTable2;
				grdAllRecords.DataSource = dtProductHelp;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No Record Found");
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}
}
