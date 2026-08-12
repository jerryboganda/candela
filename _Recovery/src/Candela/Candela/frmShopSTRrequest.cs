using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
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
public class frmShopSTRrequest : Form, IGeneral
{
	private enum EnumShopSTRRequest
	{
		STRID,
		STRShopID,
		PrdctCode,
		Product_name,
		Size,
		COlor,
		ShopQty,
		STRQty,
		STRQty_inPacks,
		conv_Factor,
		PrdItemID,
		FromShopID,
		ToShopID
	}

	private enum EnumShopSTR
	{
		strID,
		FromShop,
		ToShop,
		IsDispatch,
		IsReceive,
		Shop_STR_Status,
		Str_Date,
		src_Shop_ID,
		Des_Shop_ID,
		str_Shop_ID,
		Str_Shop_Code,
		STR_No,
		Comments,
		IsAutoSTR
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabSTRRequest")]
	private TabControl _TabSTRRequest;

	[AccessedThroughProperty("TabPgSTRrequest")]
	private TabPage _TabPgSTRrequest;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rdoReceive")]
	private RadioButton _rdoReceive;

	[AccessedThroughProperty("rdoDispatch")]
	private RadioButton _rdoDispatch;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("ddlshop")]
	private ComboBox _ddlshop;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[AccessedThroughProperty("ChkCloseSTRRequest")]
	private CheckBox _ChkCloseSTRRequest;

	[AccessedThroughProperty("lblToShop")]
	private Label _lblToShop;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("lblFromShop")]
	private Label _lblFromShop;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("RadioButton2")]
	private RadioButton _RadioButton2;

	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	[AccessedThroughProperty("rdoAll")]
	private RadioButton _rdoAll;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("cmbSearchShop")]
	private ComboBox _cmbSearchShop;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DateTimePicker2")]
	private DateTimePicker _DateTimePicker2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("rdoClose")]
	private RadioButton _rdoClose;

	[AccessedThroughProperty("rdoOpen")]
	private RadioButton _rdoOpen;

	[AccessedThroughProperty("rdoAllStatus")]
	private RadioButton _rdoAllStatus;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("chkHoldProducts")]
	private CheckBox _chkHoldProducts;

	[AccessedThroughProperty("TabPgRecords")]
	private TabPage _TabPgRecords;

	[AccessedThroughProperty("GroupBox18")]
	private GroupBox _GroupBox18;

	[AccessedThroughProperty("GrdSTRSearch")]
	private GridEX _GrdSTRSearch;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("rdoReceiveSearch")]
	private RadioButton _rdoReceiveSearch;

	[AccessedThroughProperty("rdoDispatchSearch")]
	private RadioButton _rdoDispatchSearch;

	[AccessedThroughProperty("rdoAllSearch")]
	private RadioButton _rdoAllSearch;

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

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("GroupBox16")]
	private GroupBox _GroupBox16;

	[AccessedThroughProperty("rdoSearchAll")]
	private RadioButton _rdoSearchAll;

	[AccessedThroughProperty("rdoOpenSearch")]
	private RadioButton _rdoOpenSearch;

	[AccessedThroughProperty("rdoCloseSearch")]
	private RadioButton _rdoCloseSearch;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("btnSearchStr")]
	private Button _btnSearchStr;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("ddlShopRecords")]
	private ComboBox _ddlShopRecords;

	[AccessedThroughProperty("txtStrReq")]
	private TextBox _txtStrReq;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("chkShowPackQty")]
	private CheckBox _chkShowPackQty;

	[AccessedThroughProperty("GroupBox19")]
	private GroupBox _GroupBox19;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("chkGenerateAutoSTR")]
	private CheckBox _chkGenerateAutoSTR;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("btnLoadProducts")]
	private Button _btnLoadProducts;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("grpSearchLoader")]
	private GroupBox _grpSearchLoader;

	[AccessedThroughProperty("btnCancelSearch")]
	private Button _btnCancelSearch;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("btnStrRequestReport")]
	private ToolStripSplitButton _btnStrRequestReport;

	[AccessedThroughProperty("btn3InchReport")]
	private ToolStripMenuItem _btn3InchReport;

	private NameValueCollection mobjControlList;

	private DataTable dtProductHelp;

	private ShopSTRrequest mobjmodel;

	private string ProductQTy;

	private global::Utility.Utility.EnumDataMode SecurityMode;

	internal virtual TabControl TabSTRRequest
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSTRRequest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabCustomerPayment_SelectedIndexChanged;
			if (_TabSTRRequest != null)
			{
				_TabSTRRequest.SelectedIndexChanged -= value2;
			}
			_TabSTRRequest = value;
			if (_TabSTRRequest != null)
			{
				_TabSTRRequest.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgSTRrequest
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSTRrequest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSTRrequest = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_CellUpdated;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated += value2;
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

	internal virtual RadioButton rdoReceive
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoReceive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDispatch_CheckedChanged;
			if (_rdoReceive != null)
			{
				_rdoReceive.CheckedChanged -= value2;
			}
			_rdoReceive = value;
			if (_rdoReceive != null)
			{
				_rdoReceive.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoDispatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDispatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDispatch_CheckedChanged;
			if (_rdoDispatch != null)
			{
				_rdoDispatch.CheckedChanged -= value2;
			}
			_rdoDispatch = value;
			if (_rdoDispatch != null)
			{
				_rdoDispatch.CheckedChanged += value2;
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
			_GroupBox5 = value;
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

	internal virtual ComboBox ddlshop
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlshop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlshop_SelectedIndexChanged;
			if (_ddlshop != null)
			{
				_ddlshop.SelectedIndexChanged -= value2;
			}
			_ddlshop = value;
			if (_ddlshop != null)
			{
				_ddlshop.SelectedIndexChanged += value2;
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

	internal virtual Label lblFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFrom = value;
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

	internal virtual Label lblTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Label2_Click;
			if (_lblTo != null)
			{
				_lblTo.Click -= value2;
			}
			_lblTo = value;
			if (_lblTo != null)
			{
				_lblTo.Click += value2;
			}
		}
	}

	internal virtual CheckBox ChkCloseSTRRequest
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkCloseSTRRequest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkCloseSTRRequest_CheckedChanged;
			if (_ChkCloseSTRRequest != null)
			{
				_ChkCloseSTRRequest.CheckedChanged -= value2;
			}
			_ChkCloseSTRRequest = value;
			if (_ChkCloseSTRRequest != null)
			{
				_ChkCloseSTRRequest.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblToShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblToShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblToShop = value;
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

	internal virtual Label lblFromShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFromShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFromShop = value;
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

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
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

	internal virtual RadioButton rdoAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoAll = value;
		}
	}

	internal virtual GroupBox GroupBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox10 = value;
		}
	}

	internal virtual ComboBox cmbSearchShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSearchShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSearchShop = value;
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
			_DateTimePicker1 = value;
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
			_DateTimePicker2 = value;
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

	internal virtual GroupBox GroupBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox9 = value;
		}
	}

	internal virtual RadioButton rdoClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoClose = value;
		}
	}

	internal virtual RadioButton rdoOpen
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoOpen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoOpen = value;
		}
	}

	internal virtual RadioButton rdoAllStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoAllStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoAllStatus = value;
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
			_btnSearch = value;
		}
	}

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
		}
	}

	internal virtual CheckBox chkHoldProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldProducts_CheckedChanged;
			if (_chkHoldProducts != null)
			{
				_chkHoldProducts.CheckedChanged -= value2;
			}
			_chkHoldProducts = value;
			if (_chkHoldProducts != null)
			{
				_chkHoldProducts.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgRecords = value;
		}
	}

	internal virtual GroupBox GroupBox18
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox18 = value;
		}
	}

	internal virtual GridEX GrdSTRSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdSTRSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GrdSTRSearch_DoubleClick;
			if (_GrdSTRSearch != null)
			{
				_GrdSTRSearch.DoubleClick -= value2;
			}
			_GrdSTRSearch = value;
			if (_GrdSTRSearch != null)
			{
				_GrdSTRSearch.DoubleClick += value2;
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
			_UiCtrlGridBar2 = value;
		}
	}

	internal virtual GroupBox GroupBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox13 = value;
		}
	}

	internal virtual GroupBox GroupBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox17 = value;
		}
	}

	internal virtual RadioButton rdoReceiveSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoReceiveSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoReceiveSearch = value;
		}
	}

	internal virtual RadioButton rdoDispatchSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDispatchSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoDispatchSearch = value;
		}
	}

	internal virtual RadioButton rdoAllSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoAllSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoAllSearch = value;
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
			EventHandler value2 = btnExit_Click1;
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

	internal virtual GroupBox GroupBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox15 = value;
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
			_dtpFrom = value;
		}
	}

	internal virtual GroupBox GroupBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox16 = value;
		}
	}

	internal virtual RadioButton rdoSearchAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoSearchAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoSearchAll = value;
		}
	}

	internal virtual RadioButton rdoOpenSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoOpenSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoOpenSearch = value;
		}
	}

	internal virtual RadioButton rdoCloseSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCloseSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoCloseSearch = value;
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
			_dtpTo = value;
		}
	}

	internal virtual Button btnSearchStr
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchStr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchStr_Click;
			if (_btnSearchStr != null)
			{
				_btnSearchStr.Click -= value2;
			}
			_btnSearchStr = value;
			if (_btnSearchStr != null)
			{
				_btnSearchStr.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox14 = value;
		}
	}

	internal virtual ComboBox ddlShopRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShopRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShopRecords = value;
		}
	}

	internal virtual TextBox txtStrReq
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtStrReq;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtStrReq = value;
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

	internal virtual CheckBox chkShowPackQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowPackQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowPackQty_CheckedChanged;
			if (_chkShowPackQty != null)
			{
				_chkShowPackQty.CheckedChanged -= value2;
			}
			_chkShowPackQty = value;
			if (_chkShowPackQty != null)
			{
				_chkShowPackQty.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox19
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox19 = value;
		}
	}

	internal virtual TextBox txtComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtComments = value;
		}
	}

	internal virtual CheckBox chkGenerateAutoSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGenerateAutoSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkGenerateAutoSTR = value;
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	internal virtual Button btnLoadProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadProducts_Click;
			if (_btnLoadProducts != null)
			{
				_btnLoadProducts.Click -= value2;
			}
			_btnLoadProducts = value;
			if (_btnLoadProducts != null)
			{
				_btnLoadProducts.Click += value2;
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

	internal virtual GroupBox grpSearchLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearchLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearchLoader = value;
		}
	}

	internal virtual Button btnCancelSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelSearch_Click;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click -= value2;
			}
			_btnCancelSearch = value;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click += value2;
			}
		}
	}

	internal virtual Button btnExecute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExecute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExecute_Click;
			if (_btnExecute != null)
			{
				_btnExecute.Click -= value2;
			}
			_btnExecute = value;
			if (_btnExecute != null)
			{
				_btnExecute.Click += value2;
			}
		}
	}

	internal virtual uiCtrlReportCriteria UiCtrlReportCriteria1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportCriteria1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportCriteria1 = value;
		}
	}

	internal virtual Button btnCriteriaLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCriteriaLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCriteriaLoader_Click;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click -= value2;
			}
			_btnCriteriaLoader = value;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click += value2;
			}
		}
	}

	internal virtual ToolStrip ToolStrip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip2 = value;
		}
	}

	internal virtual ToolStripSplitButton btnStrRequestReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStrRequestReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnStrRequestReport_Click;
			if (_btnStrRequestReport != null)
			{
				_btnStrRequestReport.ButtonClick -= value2;
			}
			_btnStrRequestReport = value;
			if (_btnStrRequestReport != null)
			{
				_btnStrRequestReport.ButtonClick += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btn3InchReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn3InchReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn3InchReport_Click;
			if (_btn3InchReport != null)
			{
				_btn3InchReport.Click -= value2;
			}
			_btn3InchReport = value;
			if (_btn3InchReport != null)
			{
				_btn3InchReport.Click += value2;
			}
		}
	}

	public frmShopSTRrequest()
	{
		base.KeyDown += frmShopSTRrequest_KeyDown;
		base.Load += frmShopSTRrequest_Load;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
		ProductQTy = string.Empty;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmShopSTRrequest));
		this.TabSTRRequest = new System.Windows.Forms.TabControl();
		this.TabPgSTRrequest = new System.Windows.Forms.TabPage();
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecute = new System.Windows.Forms.Button();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.btnStrRequestReport = new System.Windows.Forms.ToolStripSplitButton();
		this.btn3InchReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.chkGenerateAutoSTR = new System.Windows.Forms.CheckBox();
		this.GroupBox19 = new System.Windows.Forms.GroupBox();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.chkShowPackQty = new System.Windows.Forms.CheckBox();
		this.txtStrReq = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.chkHoldProducts = new System.Windows.Forms.CheckBox();
		this.ChkCloseSTRRequest = new System.Windows.Forms.CheckBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.lblFromShop = new System.Windows.Forms.Label();
		this.lblToShop = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.lblTo = new System.Windows.Forms.Label();
		this.lblFrom = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.ddlshop = new System.Windows.Forms.ComboBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.rdoReceive = new System.Windows.Forms.RadioButton();
		this.rdoDispatch = new System.Windows.Forms.RadioButton();
		this.TabPgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox18 = new System.Windows.Forms.GroupBox();
		this.GrdSTRSearch = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.ddlShopRecords = new System.Windows.Forms.ComboBox();
		this.btnSearchStr = new System.Windows.Forms.Button();
		this.GroupBox16 = new System.Windows.Forms.GroupBox();
		this.rdoSearchAll = new System.Windows.Forms.RadioButton();
		this.rdoOpenSearch = new System.Windows.Forms.RadioButton();
		this.rdoCloseSearch = new System.Windows.Forms.RadioButton();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.Label4 = new System.Windows.Forms.Label();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.rdoAllSearch = new System.Windows.Forms.RadioButton();
		this.rdoReceiveSearch = new System.Windows.Forms.RadioButton();
		this.rdoDispatchSearch = new System.Windows.Forms.RadioButton();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.RadioButton2 = new System.Windows.Forms.RadioButton();
		this.RadioButton1 = new System.Windows.Forms.RadioButton();
		this.rdoAll = new System.Windows.Forms.RadioButton();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.cmbSearchShop = new System.Windows.Forms.ComboBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.DateTimePicker2 = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.rdoClose = new System.Windows.Forms.RadioButton();
		this.rdoOpen = new System.Windows.Forms.RadioButton();
		this.rdoAllStatus = new System.Windows.Forms.RadioButton();
		this.btnSearch = new System.Windows.Forms.Button();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnLoadProducts = new System.Windows.Forms.Button();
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
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.TabSTRRequest.SuspendLayout();
		this.TabPgSTRrequest.SuspendLayout();
		this.grpSearchLoader.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.GroupBox19.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPgRecords.SuspendLayout();
		this.GroupBox18.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdSTRSearch).BeginInit();
		this.GroupBox13.SuspendLayout();
		this.GroupBox14.SuspendLayout();
		this.GroupBox16.SuspendLayout();
		this.GroupBox15.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabSTRRequest.Controls.Add(this.TabPgSTRrequest);
		this.TabSTRRequest.Controls.Add(this.TabPgRecords);
		System.Windows.Forms.TabControl tabSTRRequest = this.TabSTRRequest;
		System.Drawing.Point location = new System.Drawing.Point(-1, 1);
		tabSTRRequest.Location = location;
		System.Windows.Forms.TabControl tabSTRRequest2 = this.TabSTRRequest;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSTRRequest2.Margin = margin;
		this.TabSTRRequest.Name = "TabSTRRequest";
		System.Windows.Forms.TabControl tabSTRRequest3 = this.TabSTRRequest;
		location = new System.Drawing.Point(0, 0);
		tabSTRRequest3.Padding = location;
		this.TabSTRRequest.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSTRRequest4 = this.TabSTRRequest;
		System.Drawing.Size size = new System.Drawing.Size(1028, 550);
		tabSTRRequest4.Size = size;
		this.TabSTRRequest.TabIndex = 3;
		this.TabPgSTRrequest.Controls.Add(this.grpSearchLoader);
		this.TabPgSTRrequest.Controls.Add(this.GroupBox2);
		this.TabPgSTRrequest.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSTRrequest = this.TabPgSTRrequest;
		location = new System.Drawing.Point(4, 22);
		tabPgSTRrequest.Location = location;
		System.Windows.Forms.TabPage tabPgSTRrequest2 = this.TabPgSTRrequest;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSTRrequest2.Margin = margin;
		this.TabPgSTRrequest.Name = "TabPgSTRrequest";
		System.Windows.Forms.TabPage tabPgSTRrequest3 = this.TabPgSTRrequest;
		size = new System.Drawing.Size(1020, 524);
		tabPgSTRrequest3.Size = size;
		this.TabPgSTRrequest.TabIndex = 0;
		this.TabPgSTRrequest.Text = "STR Request";
		this.TabPgSTRrequest.UseVisualStyleBackColor = true;
		this.grpSearchLoader.Controls.Add(this.btnCancelSearch);
		this.grpSearchLoader.Controls.Add(this.btnExecute);
		this.grpSearchLoader.Controls.Add(this.UiCtrlReportCriteria1);
		System.Windows.Forms.GroupBox groupBox = this.grpSearchLoader;
		location = new System.Drawing.Point(131, 127);
		groupBox.Location = location;
		this.grpSearchLoader.Name = "grpSearchLoader";
		System.Windows.Forms.GroupBox groupBox2 = this.grpSearchLoader;
		size = new System.Drawing.Size(759, 349);
		groupBox2.Size = size;
		this.grpSearchLoader.TabIndex = 23;
		this.grpSearchLoader.TabStop = false;
		this.grpSearchLoader.Visible = false;
		System.Windows.Forms.Button button = this.btnCancelSearch;
		location = new System.Drawing.Point(709, 15);
		button.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button2 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnExecute;
		location = new System.Drawing.Point(474, 15);
		button3.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button4 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExecute.TabIndex = 9;
		this.btnExecute.Tag = "HideText";
		this.btnExecute.Text = " ";
		this.btnExecute.UseVisualStyleBackColor = true;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		this.UiCtrlReportCriteria1.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(3, 16);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		this.UiCtrlReportCriteria1.SelectedProduct = "";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(753, 330);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(9, 188);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1002, 329);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 44);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 289);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 6;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 5;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.ToolStrip2);
		this.GroupBox1.Controls.Add(this.btnCriteriaLoader);
		this.GroupBox1.Controls.Add(this.chkGenerateAutoSTR);
		this.GroupBox1.Controls.Add(this.GroupBox19);
		this.GroupBox1.Controls.Add(this.chkShowPackQty);
		this.GroupBox1.Controls.Add(this.txtStrReq);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.chkHoldProducts);
		this.GroupBox1.Controls.Add(this.ChkCloseSTRRequest);
		this.GroupBox1.Controls.Add(this.GroupBox6);
		this.GroupBox1.Controls.Add(this.GroupBox5);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(1002, 179);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnStrRequestReport });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(929, 122);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 54;
		this.ToolStrip2.Text = "ToolStrip2";
		this.btnStrRequestReport.AutoSize = false;
		this.btnStrRequestReport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnStrRequestReport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btn3InchReport });
		this.btnStrRequestReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnStrRequestReport.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnStrRequestReport.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnStrRequestReport.Name = "btnStrRequestReport";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnStrRequestReport;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.btnStrRequestReport.Text = "ToolStripSplitButton1";
		this.btnStrRequestReport.ToolTipText = "Linear Report";
		this.btn3InchReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btn3InchReport.Name = "btn3InchReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btn3InchReport;
		size = new System.Drawing.Size(180, 22);
		toolStripMenuItem.Size = size;
		this.btn3InchReport.Text = "3 Inch Report";
		this.btn3InchReport.ToolTipText = "3 Inch Report";
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button5 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(914, 75);
		button5.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button6 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(36, 30);
		button6.Size = size;
		this.btnCriteriaLoader.TabIndex = 21;
		this.btnCriteriaLoader.Tag = "HideText";
		this.ToolTip1.SetToolTip(this.btnCriteriaLoader, "Criteria Loader");
		this.btnCriteriaLoader.UseVisualStyleBackColor = true;
		this.chkGenerateAutoSTR.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkGenerateAutoSTR;
		location = new System.Drawing.Point(523, 83);
		checkBox.Location = location;
		this.chkGenerateAutoSTR.Name = "chkGenerateAutoSTR";
		System.Windows.Forms.CheckBox checkBox2 = this.chkGenerateAutoSTR;
		size = new System.Drawing.Size(120, 17);
		checkBox2.Size = size;
		this.chkGenerateAutoSTR.TabIndex = 14;
		this.chkGenerateAutoSTR.Text = "Generate Auto STR";
		this.chkGenerateAutoSTR.UseVisualStyleBackColor = true;
		this.GroupBox19.Controls.Add(this.txtComments);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox19;
		location = new System.Drawing.Point(7, 107);
		groupBox7.Location = location;
		this.GroupBox19.Name = "GroupBox19";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox19;
		size = new System.Drawing.Size(510, 69);
		groupBox8.Size = size;
		this.GroupBox19.TabIndex = 13;
		this.GroupBox19.TabStop = false;
		this.GroupBox19.Text = "Comments";
		System.Windows.Forms.TextBox textBox = this.txtComments;
		location = new System.Drawing.Point(8, 15);
		textBox.Location = location;
		this.txtComments.MaxLength = 450;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox2 = this.txtComments;
		size = new System.Drawing.Size(497, 49);
		textBox2.Size = size;
		this.txtComments.TabIndex = 0;
		this.chkShowPackQty.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkShowPackQty;
		location = new System.Drawing.Point(649, 83);
		checkBox3.Location = location;
		this.chkShowPackQty.Name = "chkShowPackQty";
		System.Windows.Forms.CheckBox checkBox4 = this.chkShowPackQty;
		size = new System.Drawing.Size(81, 17);
		checkBox4.Size = size;
		this.chkShowPackQty.TabIndex = 12;
		this.chkShowPackQty.Text = "Show Pack";
		this.chkShowPackQty.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtStrReq;
		location = new System.Drawing.Point(828, 81);
		textBox3.Location = location;
		this.txtStrReq.Name = "txtStrReq";
		this.txtStrReq.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtStrReq;
		size = new System.Drawing.Size(75, 20);
		textBox4.Size = size;
		this.txtStrReq.TabIndex = 11;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(739, 85);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(85, 13);
		label2.Size = size;
		this.Label6.TabIndex = 10;
		this.Label6.Text = "STR Request #:";
		this.chkHoldProducts.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkHoldProducts;
		location = new System.Drawing.Point(282, 83);
		checkBox5.Location = location;
		this.chkHoldProducts.Name = "chkHoldProducts";
		System.Windows.Forms.CheckBox checkBox6 = this.chkHoldProducts;
		size = new System.Drawing.Size(113, 17);
		checkBox6.Size = size;
		this.chkHoldProducts.TabIndex = 9;
		this.chkHoldProducts.Text = "Hold Product Help";
		this.chkHoldProducts.UseVisualStyleBackColor = true;
		this.ChkCloseSTRRequest.AutoSize = true;
		System.Windows.Forms.CheckBox chkCloseSTRRequest = this.ChkCloseSTRRequest;
		location = new System.Drawing.Point(397, 83);
		chkCloseSTRRequest.Location = location;
		this.ChkCloseSTRRequest.Name = "ChkCloseSTRRequest";
		System.Windows.Forms.CheckBox chkCloseSTRRequest2 = this.ChkCloseSTRRequest;
		size = new System.Drawing.Size(120, 17);
		chkCloseSTRRequest2.Size = size;
		this.ChkCloseSTRRequest.TabIndex = 8;
		this.ChkCloseSTRRequest.Text = "Close STR Request";
		this.ChkCloseSTRRequest.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.lblFromShop);
		this.GroupBox6.Controls.Add(this.lblToShop);
		this.GroupBox6.Controls.Add(this.Label3);
		this.GroupBox6.Controls.Add(this.lblTo);
		this.GroupBox6.Controls.Add(this.lblFrom);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox6;
		location = new System.Drawing.Point(282, 8);
		groupBox9.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox6;
		size = new System.Drawing.Size(426, 46);
		groupBox10.Size = size;
		this.GroupBox6.TabIndex = 7;
		this.GroupBox6.TabStop = false;
		this.lblFromShop.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblFromShop;
		location = new System.Drawing.Point(45, 22);
		label3.Location = location;
		this.lblFromShop.Name = "lblFromShop";
		System.Windows.Forms.Label label4 = this.lblFromShop;
		size = new System.Drawing.Size(30, 13);
		label4.Size = size;
		this.lblFromShop.TabIndex = 10;
		this.lblFromShop.Text = "From";
		this.lblToShop.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblToShop;
		location = new System.Drawing.Point(180, 22);
		label5.Location = location;
		this.lblToShop.Name = "lblToShop";
		System.Windows.Forms.Label label6 = this.lblToShop;
		size = new System.Drawing.Size(20, 13);
		label6.Size = size;
		this.lblToShop.TabIndex = 0;
		this.lblToShop.Text = "To";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(45, 22);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(0, 13);
		label8.Size = size;
		this.Label3.TabIndex = 8;
		this.lblTo.AutoSize = true;
		this.lblTo.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label9 = this.lblTo;
		location = new System.Drawing.Point(154, 21);
		label9.Location = location;
		this.lblTo.Name = "lblTo";
		System.Windows.Forms.Label label10 = this.lblTo;
		size = new System.Drawing.Size(20, 13);
		label10.Size = size;
		this.lblTo.TabIndex = 7;
		this.lblTo.Text = "To";
		this.lblFrom.AutoSize = true;
		this.lblFrom.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label11 = this.lblFrom;
		location = new System.Drawing.Point(9, 22);
		label11.Location = location;
		this.lblFrom.Name = "lblFrom";
		System.Windows.Forms.Label label12 = this.lblFrom;
		size = new System.Drawing.Size(30, 13);
		label12.Size = size;
		this.lblFrom.TabIndex = 5;
		this.lblFrom.Text = "From";
		this.GroupBox5.Controls.Add(this.uiCtrlProductCode);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox5;
		location = new System.Drawing.Point(6, 60);
		groupBox11.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox5;
		size = new System.Drawing.Size(270, 46);
		groupBox12.Size = size;
		this.GroupBox5.TabIndex = 4;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Product";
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
		location = new System.Drawing.Point(10, 20);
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
		size = new System.Drawing.Size(255, 20);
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
		this.uiCtrlProductCode.TabIndex = 2;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.Tax_at_Retail_Price = false;
		this.uiCtrlProductCode.Unit = "";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.GroupBox4.Controls.Add(this.ddlshop);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox4;
		location = new System.Drawing.Point(148, 8);
		groupBox13.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox4;
		size = new System.Drawing.Size(128, 46);
		groupBox14.Size = size;
		this.GroupBox4.TabIndex = 3;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Shop";
		this.ddlshop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlshop;
		location = new System.Drawing.Point(4, 18);
		comboBox.Location = location;
		this.ddlshop.Name = "ddlshop";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlshop;
		size = new System.Drawing.Size(119, 21);
		comboBox2.Size = size;
		this.ddlshop.TabIndex = 1;
		this.GroupBox3.Controls.Add(this.rdoReceive);
		this.GroupBox3.Controls.Add(this.rdoDispatch);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox3;
		location = new System.Drawing.Point(7, 8);
		groupBox15.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox3;
		size = new System.Drawing.Size(136, 46);
		groupBox16.Size = size;
		this.GroupBox3.TabIndex = 2;
		this.GroupBox3.TabStop = false;
		this.rdoReceive.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoReceive;
		location = new System.Drawing.Point(69, 16);
		radioButton.Location = location;
		this.rdoReceive.Name = "rdoReceive";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoReceive;
		size = new System.Drawing.Size(65, 17);
		radioButton2.Size = size;
		this.rdoReceive.TabIndex = 1;
		this.rdoReceive.Text = "Receive";
		this.rdoReceive.UseVisualStyleBackColor = true;
		this.rdoDispatch.AutoSize = true;
		this.rdoDispatch.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoDispatch;
		location = new System.Drawing.Point(4, 16);
		radioButton3.Location = location;
		this.rdoDispatch.Name = "rdoDispatch";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoDispatch;
		size = new System.Drawing.Size(67, 17);
		radioButton4.Size = size;
		this.rdoDispatch.TabIndex = 0;
		this.rdoDispatch.TabStop = true;
		this.rdoDispatch.Text = "Dispatch";
		this.rdoDispatch.UseVisualStyleBackColor = true;
		this.TabPgRecords.Controls.Add(this.GroupBox18);
		this.TabPgRecords.Controls.Add(this.GroupBox13);
		System.Windows.Forms.TabPage tabPgRecords = this.TabPgRecords;
		location = new System.Drawing.Point(4, 22);
		tabPgRecords.Location = location;
		this.TabPgRecords.Name = "TabPgRecords";
		System.Windows.Forms.TabPage tabPgRecords2 = this.TabPgRecords;
		size = new System.Drawing.Size(1020, 524);
		tabPgRecords2.Size = size;
		this.TabPgRecords.TabIndex = 1;
		this.TabPgRecords.Text = "Records";
		this.TabPgRecords.UseVisualStyleBackColor = true;
		this.GroupBox18.Controls.Add(this.GrdSTRSearch);
		this.GroupBox18.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox18.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox18;
		location = new System.Drawing.Point(3, 128);
		groupBox17.Location = location;
		this.GroupBox18.Name = "GroupBox18";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox18;
		size = new System.Drawing.Size(1010, 386);
		groupBox18.Size = size;
		this.GroupBox18.TabIndex = 2;
		this.GroupBox18.TabStop = false;
		this.GrdSTRSearch.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GrdSTRSearch.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GrdSTRSearch.EmptyRows = true;
		this.GrdSTRSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GrdSTRSearch.GroupByBoxVisible = false;
		this.GrdSTRSearch.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX grdSTRSearch = this.GrdSTRSearch;
		location = new System.Drawing.Point(3, 44);
		grdSTRSearch.Location = location;
		this.GrdSTRSearch.Name = "GrdSTRSearch";
		this.GrdSTRSearch.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX grdSTRSearch2 = this.GrdSTRSearch;
		size = new System.Drawing.Size(1001, 336);
		grdSTRSearch2.Size = size;
		this.GrdSTRSearch.TabIndex = 6;
		this.GrdSTRSearch.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GrdSTRSearch.Tag = "NotSearchScreen";
		this.GrdSTRSearch.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 13);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.GrdSTRSearch;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 5;
		this.UiCtrlGridBar2.TabStop = false;
		this.GroupBox13.Controls.Add(this.GroupBox14);
		this.GroupBox13.Controls.Add(this.btnSearchStr);
		this.GroupBox13.Controls.Add(this.GroupBox16);
		this.GroupBox13.Controls.Add(this.GroupBox15);
		this.GroupBox13.Controls.Add(this.GroupBox17);
		this.GroupBox13.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox13;
		location = new System.Drawing.Point(3, 3);
		groupBox19.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox13;
		size = new System.Drawing.Size(1010, 121);
		groupBox20.Size = size;
		this.GroupBox13.TabIndex = 1;
		this.GroupBox13.TabStop = false;
		this.GroupBox14.Controls.Add(this.ddlShopRecords);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox14;
		location = new System.Drawing.Point(390, 8);
		groupBox21.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox14;
		size = new System.Drawing.Size(128, 46);
		groupBox22.Size = size;
		this.GroupBox14.TabIndex = 8;
		this.GroupBox14.TabStop = false;
		this.GroupBox14.Text = "Shop";
		this.ddlShopRecords.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlShopRecords;
		location = new System.Drawing.Point(4, 18);
		comboBox3.Location = location;
		this.ddlShopRecords.Name = "ddlShopRecords";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlShopRecords;
		size = new System.Drawing.Size(119, 21);
		comboBox4.Size = size;
		this.ddlShopRecords.TabIndex = 0;
		System.Windows.Forms.Button button7 = this.btnSearchStr;
		location = new System.Drawing.Point(309, 79);
		button7.Location = location;
		this.btnSearchStr.Name = "btnSearchStr";
		System.Windows.Forms.Button button8 = this.btnSearchStr;
		size = new System.Drawing.Size(75, 23);
		button8.Size = size;
		this.btnSearchStr.TabIndex = 7;
		this.btnSearchStr.Text = "Search";
		this.btnSearchStr.UseVisualStyleBackColor = true;
		this.GroupBox16.Controls.Add(this.rdoSearchAll);
		this.GroupBox16.Controls.Add(this.rdoOpenSearch);
		this.GroupBox16.Controls.Add(this.rdoCloseSearch);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox16;
		location = new System.Drawing.Point(200, 8);
		groupBox23.Location = location;
		this.GroupBox16.Name = "GroupBox16";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox16;
		size = new System.Drawing.Size(184, 43);
		groupBox24.Size = size;
		this.GroupBox16.TabIndex = 6;
		this.GroupBox16.TabStop = false;
		this.GroupBox16.Text = "STR Request Status";
		this.rdoSearchAll.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdoSearchAll;
		location = new System.Drawing.Point(132, 17);
		radioButton5.Location = location;
		this.rdoSearchAll.Name = "rdoSearchAll";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoSearchAll;
		size = new System.Drawing.Size(36, 17);
		radioButton6.Size = size;
		this.rdoSearchAll.TabIndex = 2;
		this.rdoSearchAll.Text = "All";
		this.rdoSearchAll.UseVisualStyleBackColor = true;
		this.rdoOpenSearch.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoOpenSearch;
		location = new System.Drawing.Point(69, 16);
		radioButton7.Location = location;
		this.rdoOpenSearch.Name = "rdoOpenSearch";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoOpenSearch;
		size = new System.Drawing.Size(51, 17);
		radioButton8.Size = size;
		this.rdoOpenSearch.TabIndex = 1;
		this.rdoOpenSearch.Text = "Open";
		this.rdoOpenSearch.UseVisualStyleBackColor = true;
		this.rdoCloseSearch.AutoSize = true;
		this.rdoCloseSearch.Checked = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdoCloseSearch;
		location = new System.Drawing.Point(4, 16);
		radioButton9.Location = location;
		this.rdoCloseSearch.Name = "rdoCloseSearch";
		System.Windows.Forms.RadioButton radioButton10 = this.rdoCloseSearch;
		size = new System.Drawing.Size(51, 17);
		radioButton10.Size = size;
		this.rdoCloseSearch.TabIndex = 0;
		this.rdoCloseSearch.TabStop = true;
		this.rdoCloseSearch.Text = "Close";
		this.rdoCloseSearch.UseVisualStyleBackColor = true;
		this.GroupBox15.Controls.Add(this.Label5);
		this.GroupBox15.Controls.Add(this.dtpTo);
		this.GroupBox15.Controls.Add(this.Label4);
		this.GroupBox15.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox15;
		location = new System.Drawing.Point(6, 60);
		groupBox25.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox15;
		size = new System.Drawing.Size(297, 55);
		groupBox26.Size = size;
		this.GroupBox15.TabIndex = 5;
		this.GroupBox15.TabStop = false;
		this.GroupBox15.Text = "STR  Request Date";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label5;
		location = new System.Drawing.Point(152, 24);
		label13.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label14 = this.Label5;
		size = new System.Drawing.Size(23, 13);
		label14.Size = size;
		this.Label5.TabIndex = 5;
		this.Label5.Text = "To:";
		this.dtpTo.Checked = false;
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTo;
		location = new System.Drawing.Point(177, 20);
		dateTimePicker.Location = location;
		this.dtpTo.Name = "dtpTo";
		this.dtpTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTo;
		size = new System.Drawing.Size(107, 20);
		dateTimePicker2.Size = size;
		this.dtpTo.TabIndex = 6;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(4, 24);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(39, 13);
		label16.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = "Frome:";
		this.dtpFrom.Checked = false;
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFrom;
		location = new System.Drawing.Point(42, 20);
		dateTimePicker3.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		this.dtpFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFrom;
		size = new System.Drawing.Size(107, 20);
		dateTimePicker4.Size = size;
		this.dtpFrom.TabIndex = 4;
		this.GroupBox17.Controls.Add(this.rdoAllSearch);
		this.GroupBox17.Controls.Add(this.rdoReceiveSearch);
		this.GroupBox17.Controls.Add(this.rdoDispatchSearch);
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox17;
		location = new System.Drawing.Point(7, 8);
		groupBox27.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox17;
		size = new System.Drawing.Size(187, 46);
		groupBox28.Size = size;
		this.GroupBox17.TabIndex = 2;
		this.GroupBox17.TabStop = false;
		this.GroupBox17.Text = "STR Request Type";
		this.rdoAllSearch.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rdoAllSearch;
		location = new System.Drawing.Point(132, 17);
		radioButton11.Location = location;
		this.rdoAllSearch.Name = "rdoAllSearch";
		System.Windows.Forms.RadioButton radioButton12 = this.rdoAllSearch;
		size = new System.Drawing.Size(36, 17);
		radioButton12.Size = size;
		this.rdoAllSearch.TabIndex = 2;
		this.rdoAllSearch.Text = "All";
		this.rdoAllSearch.UseVisualStyleBackColor = true;
		this.rdoReceiveSearch.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.rdoReceiveSearch;
		location = new System.Drawing.Point(69, 16);
		radioButton13.Location = location;
		this.rdoReceiveSearch.Name = "rdoReceiveSearch";
		System.Windows.Forms.RadioButton radioButton14 = this.rdoReceiveSearch;
		size = new System.Drawing.Size(65, 17);
		radioButton14.Size = size;
		this.rdoReceiveSearch.TabIndex = 1;
		this.rdoReceiveSearch.Text = "Receive";
		this.rdoReceiveSearch.UseVisualStyleBackColor = true;
		this.rdoDispatchSearch.AutoSize = true;
		this.rdoDispatchSearch.Checked = true;
		System.Windows.Forms.RadioButton radioButton15 = this.rdoDispatchSearch;
		location = new System.Drawing.Point(4, 16);
		radioButton15.Location = location;
		this.rdoDispatchSearch.Name = "rdoDispatchSearch";
		System.Windows.Forms.RadioButton radioButton16 = this.rdoDispatchSearch;
		size = new System.Drawing.Size(67, 17);
		radioButton16.Size = size;
		this.rdoDispatchSearch.TabIndex = 0;
		this.rdoDispatchSearch.TabStop = true;
		this.rdoDispatchSearch.Text = "Dispatch";
		this.rdoDispatchSearch.UseVisualStyleBackColor = true;
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox7;
		location = new System.Drawing.Point(6, 6);
		groupBox29.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox7;
		size = new System.Drawing.Size(1002, 121);
		groupBox30.Size = size;
		this.GroupBox7.TabIndex = 1;
		this.GroupBox7.TabStop = false;
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox11;
		location = new System.Drawing.Point(7, 8);
		groupBox31.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox11;
		size = new System.Drawing.Size(180, 46);
		groupBox32.Size = size;
		this.GroupBox11.TabIndex = 2;
		this.GroupBox11.TabStop = false;
		this.RadioButton2.AutoSize = true;
		this.RadioButton2.Checked = true;
		System.Windows.Forms.RadioButton radioButton17 = this.RadioButton2;
		location = new System.Drawing.Point(4, 16);
		radioButton17.Location = location;
		this.RadioButton2.Name = "RadioButton2";
		System.Windows.Forms.RadioButton radioButton18 = this.RadioButton2;
		size = new System.Drawing.Size(67, 17);
		radioButton18.Size = size;
		this.RadioButton2.TabIndex = 0;
		this.RadioButton2.TabStop = true;
		this.RadioButton2.Text = "Dispatch";
		this.RadioButton2.UseVisualStyleBackColor = true;
		this.RadioButton1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton19 = this.RadioButton1;
		location = new System.Drawing.Point(69, 16);
		radioButton19.Location = location;
		this.RadioButton1.Name = "RadioButton1";
		System.Windows.Forms.RadioButton radioButton20 = this.RadioButton1;
		size = new System.Drawing.Size(65, 17);
		radioButton20.Size = size;
		this.RadioButton1.TabIndex = 1;
		this.RadioButton1.Text = "Receive";
		this.RadioButton1.UseVisualStyleBackColor = true;
		this.rdoAll.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton21 = this.rdoAll;
		location = new System.Drawing.Point(136, 16);
		radioButton21.Location = location;
		this.rdoAll.Name = "rdoAll";
		System.Windows.Forms.RadioButton radioButton22 = this.rdoAll;
		size = new System.Drawing.Size(36, 17);
		radioButton22.Size = size;
		this.rdoAll.TabIndex = 2;
		this.rdoAll.Text = "All";
		this.rdoAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.GroupBox groupBox33 = this.GroupBox10;
		location = new System.Drawing.Point(191, 8);
		groupBox33.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox34 = this.GroupBox10;
		size = new System.Drawing.Size(128, 46);
		groupBox34.Size = size;
		this.GroupBox10.TabIndex = 3;
		this.GroupBox10.TabStop = false;
		this.cmbSearchShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbSearchShop;
		location = new System.Drawing.Point(4, 18);
		comboBox5.Location = location;
		this.cmbSearchShop.Name = "cmbSearchShop";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbSearchShop;
		size = new System.Drawing.Size(119, 21);
		comboBox6.Size = size;
		this.cmbSearchShop.TabIndex = 0;
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox8;
		location = new System.Drawing.Point(7, 60);
		groupBox35.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox8;
		size = new System.Drawing.Size(312, 46);
		groupBox36.Size = size;
		this.GroupBox8.TabIndex = 4;
		this.GroupBox8.TabStop = false;
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.DateTimePicker1;
		location = new System.Drawing.Point(39, 16);
		dateTimePicker5.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.DateTimePicker1;
		size = new System.Drawing.Size(97, 20);
		dateTimePicker6.Size = size;
		this.DateTimePicker1.TabIndex = 5;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label1;
		location = new System.Drawing.Point(6, 19);
		label17.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label18 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label18.Size = size;
		this.Label1.TabIndex = 6;
		this.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.DateTimePicker2;
		location = new System.Drawing.Point(175, 16);
		dateTimePicker7.Location = location;
		this.DateTimePicker2.Name = "DateTimePicker2";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.DateTimePicker2;
		size = new System.Drawing.Size(97, 20);
		dateTimePicker8.Size = size;
		this.DateTimePicker2.TabIndex = 7;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label2;
		location = new System.Drawing.Point(149, 20);
		label19.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label20 = this.Label2;
		size = new System.Drawing.Size(20, 13);
		label20.Size = size;
		this.Label2.TabIndex = 8;
		System.Windows.Forms.GroupBox groupBox37 = this.GroupBox9;
		location = new System.Drawing.Point(325, 8);
		groupBox37.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox38 = this.GroupBox9;
		size = new System.Drawing.Size(180, 46);
		groupBox38.Size = size;
		this.GroupBox9.TabIndex = 5;
		this.GroupBox9.TabStop = false;
		this.rdoClose.AutoSize = true;
		this.rdoClose.Checked = true;
		System.Windows.Forms.RadioButton radioButton23 = this.rdoClose;
		location = new System.Drawing.Point(4, 16);
		radioButton23.Location = location;
		this.rdoClose.Name = "rdoClose";
		System.Windows.Forms.RadioButton radioButton24 = this.rdoClose;
		size = new System.Drawing.Size(51, 17);
		radioButton24.Size = size;
		this.rdoClose.TabIndex = 0;
		this.rdoClose.TabStop = true;
		this.rdoClose.Text = "Close";
		this.rdoClose.UseVisualStyleBackColor = true;
		this.rdoOpen.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton25 = this.rdoOpen;
		location = new System.Drawing.Point(69, 16);
		radioButton25.Location = location;
		this.rdoOpen.Name = "rdoOpen";
		System.Windows.Forms.RadioButton radioButton26 = this.rdoOpen;
		size = new System.Drawing.Size(51, 17);
		radioButton26.Size = size;
		this.rdoOpen.TabIndex = 1;
		this.rdoOpen.Text = "Open";
		this.rdoOpen.UseVisualStyleBackColor = true;
		this.rdoAllStatus.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton27 = this.rdoAllStatus;
		location = new System.Drawing.Point(136, 16);
		radioButton27.Location = location;
		this.rdoAllStatus.Name = "rdoAllStatus";
		System.Windows.Forms.RadioButton radioButton28 = this.rdoAllStatus;
		size = new System.Drawing.Size(36, 17);
		radioButton28.Size = size;
		this.rdoAllStatus.TabIndex = 2;
		this.rdoAllStatus.Text = "All";
		this.rdoAllStatus.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnSearch;
		location = new System.Drawing.Point(329, 77);
		button9.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button10 = this.btnSearch;
		size = new System.Drawing.Size(75, 23);
		button10.Size = size;
		this.btnSearch.TabIndex = 6;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox12.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox39 = this.GroupBox12;
		location = new System.Drawing.Point(6, 133);
		groupBox39.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox40 = this.GroupBox12;
		size = new System.Drawing.Size(1002, 444);
		groupBox40.Size = size;
		this.GroupBox12.TabIndex = 7;
		this.GroupBox12.TabStop = false;
		this.Panel1.Controls.Add(this.btnLoadProducts);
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
		location = new System.Drawing.Point(3, 551);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
		this.btnLoadProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button11 = this.btnLoadProducts;
		location = new System.Drawing.Point(870, 0);
		button11.Location = location;
		this.btnLoadProducts.Name = "btnLoadProducts";
		System.Windows.Forms.Button button12 = this.btnLoadProducts;
		size = new System.Drawing.Size(89, 48);
		button12.Size = size;
		this.btnLoadProducts.TabIndex = 11;
		this.btnLoadProducts.Tag = "HideText";
		this.btnLoadProducts.Text = " Load Products";
		this.btnLoadProducts.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button13.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button14 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button15.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button16 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button17.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button18 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button19.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button20 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button21.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button22 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button23.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button24 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button25.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button26 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnUpdate.TabIndex = 4;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button27.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button28 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button29.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button30 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button31.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button32 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Excel Files|*.xls|(*.xlsx)|*.xlsx";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 666);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabSTRRequest);
		this.KeyPreview = true;
		this.Name = "frmShopSTRrequest";
		this.Text = "STR Request";
		this.TabSTRRequest.ResumeLayout(false);
		this.TabPgSTRrequest.ResumeLayout(false);
		this.grpSearchLoader.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.GroupBox19.ResumeLayout(false);
		this.GroupBox19.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPgRecords.ResumeLayout(false);
		this.GroupBox18.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GrdSTRSearch).EndInit();
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox14.ResumeLayout(false);
		this.GroupBox16.ResumeLayout(false);
		this.GroupBox16.PerformLayout();
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox15.PerformLayout();
		this.GroupBox17.ResumeLayout(false);
		this.GroupBox17.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].Caption = "STR Request Qty";
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].Caption = "STR Request Pack Qty";
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[9].Caption = "Conv. Factor";
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[2].Caption = "Product Code";
			grdAllRecords.RootTable.Columns[3].Caption = "Product Name";
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].FormatString = "";
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[11].FormatString = "";
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[12].FormatString = "";
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].Caption = "Shop Qty";
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.AllowEdit = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Update", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[7].CellStyle.BackColor = Color.Transparent;
				grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[8].CellStyle.BackColor = Color.Transparent;
			}
			else
			{
				grdAllRecords.RootTable.Columns[7].EditType = EditType.TextBox;
				grdAllRecords.RootTable.Columns[7].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[8].EditType = EditType.TextBox;
				grdAllRecords.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			}
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			if (mobjControlList["ShowCurrentStock"] == null)
			{
				grdAllRecords.RootTable.Columns[6].Visible = false;
			}
			else
			{
				grdAllRecords.RootTable.Columns[6].Visible = true;
			}
			if (chkShowPackQty.Checked)
			{
				grdAllRecords.RootTable.Columns[8].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[8].Visible = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[4].Visible = false;
				grdAllRecords.RootTable.Columns[5].Visible = false;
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			SecurityMode = Mode;
			if (Mode == global::Utility.Utility.EnumDataMode.Edit)
			{
				btnUpdate.Enabled = true;
				btnStrRequestReport.Enabled = true;
				btnSave.Enabled = false;
				rdoDispatch.Enabled = false;
				rdoReceive.Enabled = false;
				ddlshop.Enabled = false;
				uiCtrlProductCode.Enabled = false;
				btnNext.Enabled = true;
				btnPrevious.Enabled = true;
				btnLast.Enabled = true;
				btnFirst.Enabled = true;
				btnLoadProducts.Enabled = false;
			}
			else
			{
				btnStrRequestReport.Enabled = false;
				rdoDispatch.Enabled = true;
				rdoReceive.Enabled = true;
				ddlshop.Enabled = true;
				uiCtrlProductCode.Enabled = true;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				btnNext.Enabled = false;
				btnPrevious.Enabled = false;
				btnLast.Enabled = false;
				btnFirst.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnLoadProducts.Enabled = true;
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
			if ((mobjControlList["GenerateSTRforDisp"] == null && mobjControlList["GenerateSTRforDisRec"] == null) ? true : false)
			{
				chkGenerateAutoSTR.Enabled = false;
			}
			else if ((mobjControlList["GenerateSTRforDisp"] != null && mobjControlList["GenerateSTRforDisRec"] != null) ? true : false)
			{
				chkGenerateAutoSTR.Enabled = true;
			}
			else if ((mobjControlList["GenerateSTRforDisp"] != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblFromShop.Text, ModUtlVariables.gObjUserInfo.ShopInfo.ShopName, TextCompare: false) != 0) ? true : false)
			{
				chkGenerateAutoSTR.Enabled = false;
			}
			else
			{
				chkGenerateAutoSTR.Enabled = true;
			}
			if (Mode == global::Utility.Utility.EnumDataMode.Edit)
			{
				chkGenerateAutoSTR.Enabled = false;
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
			DataTable shopsList = new ShopSTRrequestDAL().GetShopsList(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
			DataRow dataRow = shopsList.NewRow();
			dataRow["Shop ID"] = 0;
			dataRow["Shop Name"] = ModUtlVariables.gstrComboZeroIndexString;
			shopsList.Rows.InsertAt(dataRow, 0);
			ddlshop.DisplayMember = "Shop Name";
			ddlshop.ValueMember = "Shop ID";
			ddlshop.DataSource = shopsList;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				ddlShopRecords.DisplayMember = "Shop";
				ddlShopRecords.ValueMember = "Shop ID";
				ddlShopRecords.DataSource = filterDataFromDataTable;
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

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjmodel = new ShopSTRrequest();
			ShopSTRrequest shopSTRrequest = mobjmodel;
			shopSTRrequest.Str_Shop_ID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			if (rdoDispatch.Checked)
			{
				shopSTRrequest.FromShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				shopSTRrequest.toShopID = Conversions.ToInteger(ddlshop.SelectedValue);
			}
			else if (rdoReceive.Checked)
			{
				shopSTRrequest.FromShopID = Conversions.ToInteger(ddlshop.SelectedValue);
				shopSTRrequest.toShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1)
			{
				if (ChkCloseSTRRequest.Checked)
				{
					shopSTRrequest.Shop_STR_Status = Conversions.ToBoolean("True");
				}
				else
				{
					shopSTRrequest.Shop_STR_Status = Conversions.ToBoolean("False");
				}
			}
			else if (ChkCloseSTRRequest.Checked)
			{
				shopSTRrequest.HO_STR_Status = Conversions.ToBoolean("True");
			}
			else
			{
				shopSTRrequest.HO_STR_Status = Conversions.ToBoolean("False");
			}
			shopSTRrequest.STR_Date = DateTime.Now;
			shopSTRrequest.is_Dispatch = Conversions.ToBoolean(Interaction.IIf(rdoDispatch.Checked, "true", "False"));
			shopSTRrequest.is_receive = Conversions.ToBoolean(Interaction.IIf(rdoReceive.Checked, "true", "False"));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, string.Empty, TextCompare: false) == 0)
			{
				shopSTRrequest.Product_Item_id = uiCtrlProductCode.ProductItemID;
			}
			else
			{
				shopSTRrequest.Product_Item_id = checked((int)Convert.ToInt64(Condition));
			}
			shopSTRrequest.STr_Req_NO = Conversions.ToInteger(txtStrReq.Text);
			shopSTRrequest = null;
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
			DataTable all = new ShopSTRrequestDAL().GetAll();
			GrdSTRSearch.DataSource = all;
			GrdSTRSearch.RetrieveStructure();
			ApplyRecordGridSettings();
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
		if (ddlshop.SelectedIndex == 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectShop"));
			ddlshop.Focus();
			return false;
		}
		if (grdAllRecords.RowCount == 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectProduct"));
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
			btnStrRequestReport.Enabled = false;
			ddlshop.SelectedIndex = 0;
			ddlshop.Focus();
			ddlShopRecords.SelectedIndex = 0;
			lblFromShop.Text = string.Empty;
			lblToShop.Text = string.Empty;
			grdAllRecords.DataSource = null;
			dtProductHelp = null;
			rdoAllSearch.Checked = true;
			rdoOpenSearch.Checked = true;
			ChkCloseSTRRequest.Checked = false;
			txtStrReq.Text = Conversions.ToString(new ShopSTRrequestDAL().GetMaxStrReqNo());
			txtComments.Text = string.Empty;
			chkGenerateAutoSTR.Checked = false;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			btnCriteriaLoader.Enabled = true;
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
		try
		{
			if (IsValidate())
			{
				mobjmodel.STr_Req_Comments = funFilterReserveText(txtComments.Text);
				mobjmodel.AutoStr = Conversions.ToBoolean(Interaction.IIf(chkGenerateAutoSTR.Checked, "True", "False"));
				grdAllRecords.UpdateData();
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				dataTable.AcceptChanges();
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new ShopSTRrequestDAL().Add(dataTable, mobjmodel))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRRequestGenerated"));
					ReSetControls();
					btnSearchStr_Click(null, null);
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

	private void frmShopSTRrequest_KeyDown(object sender, KeyEventArgs e)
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
					btnUpdate_Click(null, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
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

	private void frmShopSTRrequest_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			btnStrRequestReport.Enabled = false;
			KeyPreview = true;
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			GetAllRecords();
			ReSetControls();
			btnSearchStr_Click(null, null);
			bool result = false;
			ActiveControl = ddlshop;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			chkHoldProducts.Checked = result;
			UiCtrlGridBar2.txtGridTitle.Text = "STR Request";
			UiCtrlGridBar1.txtGridTitle.Text = "STR Request";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
			{
				chkShowPackQty.Checked = true;
			}
			else
			{
				chkShowPackQty.Checked = false;
			}
			try
			{
				btnCriteriaLoader.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
				btnCriteriaLoader.ImageKey = "OpenPopUP";
				btnExecute.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
				btnExecute.ImageKey = "Eexecute";
				btnCancelSearch.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
				btnCancelSearch.ImageKey = "Exit";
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

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		if (ddlshop.SelectedIndex > 0)
		{
			if (sender.WhichKeyPressed == sender.SKUHelpKeyWithPackQty)
			{
				if (sender.Qty <= 0.0)
				{
					ProductQTy = Conversions.ToString(1);
				}
				else
				{
					ProductQTy = Conversions.ToString(sender.Qty);
				}
			}
			GetProductHelp();
			ProductQTy = Conversions.ToString(1);
		}
		else
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectShop"));
			ddlshop.Focus();
		}
	}

	private DataTable GetProductHelp()
	{
		ShopSTRrequestDAL shopSTRrequestDAL = new ShopSTRrequestDAL();
		if (dtProductHelp == null)
		{
			dtProductHelp = (DataTable)Interaction.IIf(grdAllRecords.DataSource == null, new DataTable(), (DataTable)grdAllRecords.DataSource);
		}
		DataRowView dataRowView = (DataRowView)ddlshop.SelectedItem;
		if (dtProductHelp.Columns.Count <= 0)
		{
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(int);
			if (!dtProductHelp.Columns.Contains("STR ID"))
			{
				dataColumn.ColumnName = "STR ID";
				dtProductHelp.Columns.Add(dataColumn);
			}
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = typeof(string);
			if (!dtProductHelp.Columns.Contains("STR_Shop_ID"))
			{
				dataColumn2.ColumnName = "STR_Shop_ID";
				dtProductHelp.Columns.Add(dataColumn2);
			}
			DataColumn column = new DataColumn("PrdCode", typeof(string));
			dtProductHelp.Columns.Add(column);
			DataColumn column2 = new DataColumn("PrdName", typeof(string));
			dtProductHelp.Columns.Add(column2);
			DataColumn column3 = new DataColumn("SizeName", typeof(string));
			dtProductHelp.Columns.Add(column3);
			DataColumn column4 = new DataColumn("ColorName", typeof(string));
			dtProductHelp.Columns.Add(column4);
			DataColumn column5 = new DataColumn("Shop Qty", typeof(double));
			dtProductHelp.Columns.Add(column5);
			DataColumn column6 = new DataColumn("STR Qty", typeof(double));
			dtProductHelp.Columns.Add(column6);
			DataColumn column7 = new DataColumn("STR Pack Qty", typeof(double));
			dtProductHelp.Columns.Add(column7);
			DataColumn column8 = new DataColumn("Conv. Factor", typeof(double));
			dtProductHelp.Columns.Add(column8);
			DataColumn column9 = new DataColumn("PrdItemID", typeof(int));
			dtProductHelp.Columns.Add(column9);
			DataColumn column10 = new DataColumn("From Shop ID", typeof(double));
			dtProductHelp.Columns.Add(column10);
			DataColumn column11 = new DataColumn("To Shop ID", typeof(double));
			dtProductHelp.Columns.Add(column11);
			UniqueConstraint constraint = new UniqueConstraint("PrdItemID", dtProductHelp.Columns["PrdItemID"], isPrimaryKey: true);
			dtProductHelp.Constraints.Add(constraint);
		}
		if (dtProductHelp.Constraints.Count == 0)
		{
			UniqueConstraint constraint2 = new UniqueConstraint("PrdItemID", dtProductHelp.Columns["PrdItemID"], isPrimaryKey: true);
			dtProductHelp.Constraints.Add(constraint2);
		}
		DataRow dataRow = dtProductHelp.Rows.Find(uiCtrlProductCode.ProductItemID);
		int count = dtProductHelp.Rows.Count;
		FillModel();
		double shopProductQty = shopSTRrequestDAL.GetShopProductQty(mobjmodel);
		shopProductQty = Math.Round(shopProductQty, global::Utility.Utility.gintQtyRound);
		if (dataRow != null)
		{
			dataRow["STR Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow["STR Qty"], Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ProductQTy, "", TextCompare: false) == 0, 1, ProductQTy))));
			dataRow["Shop Qty"] = shopProductQty;
			dataRow["STR Pack Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow["STR Qty"], uiCtrlProductCode.ConFactor);
			dataRow["Conv. Factor"] = uiCtrlProductCode.ConFactor;
		}
		else
		{
			DataRow dataRow2 = dtProductHelp.NewRow();
			dataRow2["PrdName"] = uiCtrlProductCode.ProductName;
			dataRow2["PrdItemID"] = uiCtrlProductCode.ProductItemID;
			dataRow2["PrdCode"] = uiCtrlProductCode.ProductCode;
			dataRow2["ColorName"] = uiCtrlProductCode.CombinitionName;
			dataRow2["SizeName"] = uiCtrlProductCode.SizeName;
			dataRow2["Shop Qty"] = shopProductQty;
			dataRow2["STR Qty"] = Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ProductQTy, string.Empty, TextCompare: false) == 0, 1, ProductQTy)));
			dataRow2["STR Pack Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2["STR Qty"], uiCtrlProductCode.ConFactor);
			dataRow2["Conv. Factor"] = uiCtrlProductCode.ConFactor;
			dtProductHelp.Rows.InsertAt(dataRow2, 0);
		}
		grdAllRecords.DataSource = null;
		grdAllRecords.DataSource = dtProductHelp;
		grdAllRecords.RetrieveStructure();
		ApplyGridSettings();
		DataTable result = default(DataTable);
		return result;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				if (TabSTRRequest.SelectedIndex == 1)
				{
					TabSTRRequest.SelectedIndex = 0;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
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

	private void TextBox2_TextChanged(object sender, EventArgs e)
	{
	}

	private void Label2_Click(object sender, EventArgs e)
	{
	}

	private void ddlshop_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (ddlshop.SelectedIndex > 0)
			{
				if (rdoDispatch.Checked)
				{
					lblFromShop.Text = ModUtlVariables.gObjUserInfo.ShopInfo.ShopName.ToString();
					lblToShop.Text = ddlshop.Text;
				}
				else if (rdoReceive.Checked)
				{
					lblFromShop.Text = ddlshop.Text;
					lblToShop.Text = ModUtlVariables.gObjUserInfo.ShopInfo.ShopName;
				}
			}
			ActiveControl = uiCtrlProductCode.txtProductCode;
			if ((mobjControlList["GenerateSTRforDisp"] == null && mobjControlList["GenerateSTRforDisRec"] == null) ? true : false)
			{
				chkGenerateAutoSTR.Enabled = false;
			}
			else if ((mobjControlList["GenerateSTRforDisp"] != null && mobjControlList["GenerateSTRforDisRec"] != null) ? true : false)
			{
				chkGenerateAutoSTR.Enabled = true;
			}
			else if ((mobjControlList["GenerateSTRforDisp"] != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lblFromShop.Text, ModUtlVariables.gObjUserInfo.ShopInfo.ShopName, TextCompare: false) != 0) ? true : false)
			{
				chkGenerateAutoSTR.Enabled = false;
			}
			else
			{
				chkGenerateAutoSTR.Enabled = true;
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

	private void rdoDispatch_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (ddlshop.SelectedIndex > 0)
			{
				ReSetControls();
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

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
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

	private void chkHoldProducts_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			uiCtrlProductCode.AllowHold = chkHoldProducts.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ChkCloseSTRRequest_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void GrdSTRSearch_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			TabSTRRequest.SelectedIndex = 0;
			lblFromShop.Text = GrdSTRSearch.GetValue(1).ToString();
			lblToShop.Text = GrdSTRSearch.GetValue(2).ToString();
			rdoDispatch.Checked = Conversions.ToBoolean(GrdSTRSearch.GetValue(3));
			rdoReceive.Checked = Conversions.ToBoolean(GrdSTRSearch.GetValue(4));
			if (rdoDispatch.Checked)
			{
				ddlshop.SelectedValue = GrdSTRSearch.GetValue(8).ToString();
			}
			else
			{
				ddlshop.SelectedValue = GrdSTRSearch.GetValue(7).ToString();
			}
			ChkCloseSTRRequest.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(GrdSTRSearch.GetValue(5), "Open", TextCompare: false), "False", "True"));
			txtStrReq.Text = Conversions.ToString(GrdSTRSearch.GetValue(11));
			txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdSTRSearch.GetValue(12))), "", RuntimeHelpers.GetObjectValue(GrdSTRSearch.GetValue(12))));
			chkGenerateAutoSTR.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdSTRSearch.GetValue(13))), false, RuntimeHelpers.GetObjectValue(GrdSTRSearch.GetValue(13))));
			DataTable products = new ShopSTRrequestDAL().GetProducts(Conversions.ToInteger(GrdSTRSearch.GetValue(0)), Conversions.ToInteger(GrdSTRSearch.GetValue(9)));
			grdAllRecords.DataSource = products;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings("Update");
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			btnCriteriaLoader.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyRecordGridSettings(string Condition = "")
	{
		try
		{
			GrdSTRSearch.RootTable.Columns[0].FormatString = "";
			GrdSTRSearch.RootTable.Columns[0].Visible = false;
			GrdSTRSearch.RootTable.Columns[7].FormatString = "";
			GrdSTRSearch.RootTable.Columns[7].Visible = false;
			GrdSTRSearch.RootTable.Columns[8].FormatString = "";
			GrdSTRSearch.RootTable.Columns[8].Visible = false;
			GrdSTRSearch.RootTable.Columns[7].FormatString = "";
			GrdSTRSearch.RootTable.Columns[7].Visible = false;
			GrdSTRSearch.RootTable.Columns[9].FormatString = "";
			GrdSTRSearch.RootTable.Columns[9].Visible = false;
			GrdSTRSearch.RootTable.Columns[9].Visible = false;
			GrdSTRSearch.RootTable.Columns[10].Visible = false;
			GrdSTRSearch.RootTable.Columns[6].FormatString = global::Utility.Utility.GetSystemConfigurationValue("DisplayDateFormat").ToString();
			GrdSTRSearch.RootTable.Columns[1].Caption = "Dispatch Shop";
			GrdSTRSearch.RootTable.Columns[2].Caption = "Receive Shop";
			GrdSTRSearch.RootTable.Columns[3].Visible = false;
			GrdSTRSearch.RootTable.Columns[4].Visible = false;
			GrdSTRSearch.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			GrdSTRSearch.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			GrdSTRSearch.RootTable.Columns[6].Caption = "STR Request Date";
			GrdSTRSearch.RootTable.Columns[11].Caption = "STR Request No";
			GrdSTRSearch.RootTable.Columns[13].Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearchStr_Click(object sender, EventArgs e)
	{
		try
		{
			string text = string.Empty;
			if (!rdoAllSearch.Checked)
			{
				if (rdoDispatchSearch.Checked)
				{
					text += "And dbo.tblstrRequest.isdispatch=1";
				}
				else if (rdoReceiveSearch.Checked)
				{
					text += "And dbo.tblstrRequest.isreceive=1";
				}
			}
			if (!rdoSearchAll.Checked)
			{
				if (rdoCloseSearch.Checked)
				{
					text += "And dbo.tblstrRequest.shop_STR_Status=1";
				}
				else if (rdoOpenSearch.Checked)
				{
					text += "And dbo.tblstrRequest.shop_STR_Status=0";
				}
			}
			text = text + "AND dbo.tblstrRequest.str_shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
			if (dtpFrom.Checked)
			{
				text = text + "AND dbo.tblstrRequest.Str_Date >='" + dtpFrom.Value.ToString("yyyy-MM-dd") + "'";
			}
			if (dtpTo.Checked)
			{
				text = text + "AND dbo.tblstrRequest.Str_Date <='" + dtpTo.Value.ToString("yyyy-MM-dd") + "'";
			}
			DataTable all = new ShopSTRrequestDAL().GetAll(text);
			GrdSTRSearch.DataSource = all;
			GrdSTRSearch.RetrieveStructure();
			ApplyRecordGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes && new ShopSTRrequestDAL().UpdateShopStatus(Conversions.ToBoolean(Interaction.IIf(ChkCloseSTRRequest.Checked, "True", "False")), Conversions.ToInteger(grdAllRecords.GetValue(0)), Conversions.ToInteger(grdAllRecords.GetValue(1))))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
				btnSearchStr_Click(null, null);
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

	private void TabCustomerPayment_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabSTRRequest.SelectedIndex == 0)
			{
				btnSave.Enabled = true;
				btnUpdate.Enabled = true;
				if ((grdAllRecords.RowCount > 0) & (SecurityMode == global::Utility.Utility.EnumDataMode.Edit))
				{
					btnSave.Enabled = false;
					btnUpdate.Enabled = true;
				}
				else
				{
					btnSave.Enabled = true;
					btnUpdate.Enabled = false;
				}
			}
			else
			{
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
			}
			if (SecurityMode == global::Utility.Utility.EnumDataMode.Edit)
			{
				btnFirst.Enabled = true;
				btnLast.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
			}
			else
			{
				btnFirst.Enabled = false;
				btnLast.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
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

	private void btnExit_Click1(object sender, EventArgs e)
	{
		Close();
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		if (GrdSTRSearch.RowCount == 0)
		{
			return;
		}
		Button button = (Button)sender;
		checked
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
			{
				GrdSTRSearch.Row = 0;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
			{
				if (GrdSTRSearch.Row > 0)
				{
					GrdSTRSearch.Row -= 1;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
			{
				if (GrdSTRSearch.Row < GrdSTRSearch.RowCount - 1)
				{
					GrdSTRSearch.Row += 1;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
			{
				GrdSTRSearch.Row = GrdSTRSearch.RowCount - 1;
			}
			showdetail();
		}
	}

	public void showdetail()
	{
		lblFromShop.Text = GrdSTRSearch.GetValue(1).ToString();
		lblToShop.Text = GrdSTRSearch.GetValue(2).ToString();
		rdoDispatch.Checked = Conversions.ToBoolean(GrdSTRSearch.GetValue(3));
		rdoReceive.Checked = Conversions.ToBoolean(GrdSTRSearch.GetValue(4));
		if (rdoDispatch.Checked)
		{
			ddlshop.SelectedValue = GrdSTRSearch.GetValue(8).ToString();
		}
		else
		{
			ddlshop.SelectedValue = GrdSTRSearch.GetValue(7).ToString();
		}
		ChkCloseSTRRequest.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(GrdSTRSearch.GetValue(5), "Open", TextCompare: false), "False", "True"));
		DataTable products = new ShopSTRrequestDAL().GetProducts(Conversions.ToInteger(GrdSTRSearch.GetValue(0)), Conversions.ToInteger(GrdSTRSearch.GetValue(9)));
		grdAllRecords.DataSource = products;
		grdAllRecords.RetrieveStructure();
		ApplyGridSettings();
	}

	private void grdAllRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 7)
			{
				grdAllRecords.SetValue(7, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
				{
					RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(7)),
					global::Utility.Utility.gintQtyRound
				}, null, null, null)));
				grdAllRecords.SetValue(8, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdAllRecords.GetValue(7), grdAllRecords.GetValue(9)));
			}
			else if (e.Column.Index == 8)
			{
				grdAllRecords.SetValue(8, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
				{
					RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(8)),
					global::Utility.Utility.gintQtyRound
				}, null, null, null)));
				grdAllRecords.SetValue(7, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdAllRecords.GetValue(8), grdAllRecords.GetValue(9)));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void chkShowPackQty_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0)
			{
				if (chkShowPackQty.Checked)
				{
					grdAllRecords.RootTable.Columns[8].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[8].Visible = false;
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

	private string funFilterReserveText(string Txt)
	{
		string text = "";
		text = Strings.Replace(Txt.ToString(), "'", "''");
		if (text == null)
		{
			text = "";
		}
		return text;
	}

	private object PopulateGrid(DataView dvIsExist, DataView objDV, DataRow dr, DataRow drGrid, DataTable dtGridData, string Type)
	{
		if (dvIsExist.Count > 0)
		{
			dvIsExist[0][7] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dvIsExist[0][7], dr[1]);
			dvIsExist[0][8] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dvIsExist[0][7], objDV[0]["ConFactor"]);
		}
		else
		{
			drGrid = dtGridData.NewRow();
			FillModel(Conversions.ToString(objDV[0]["Product item id"]));
			ShopSTRrequestDAL shopSTRrequestDAL = new ShopSTRrequestDAL();
			double shopProductQty = shopSTRrequestDAL.GetShopProductQty(mobjmodel);
			shopProductQty = Math.Round(shopProductQty, global::Utility.Utility.gintQtyRound);
			drGrid[0] = DBNull.Value;
			drGrid[1] = DBNull.Value;
			drGrid[2] = RuntimeHelpers.GetObjectValue(objDV[0]["Product Code"]);
			drGrid[3] = RuntimeHelpers.GetObjectValue(objDV[0]["Product Name"]);
			drGrid[4] = RuntimeHelpers.GetObjectValue(objDV[0]["Size Name"]);
			drGrid[5] = RuntimeHelpers.GetObjectValue(objDV[0]["Combinition Name"]);
			drGrid[6] = shopProductQty;
			drGrid[7] = RuntimeHelpers.GetObjectValue(dr[1]);
			drGrid[8] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(drGrid[7], objDV[0]["ConFactor"]);
			drGrid[9] = RuntimeHelpers.GetObjectValue(objDV[0]["ConFactor"]);
			drGrid[10] = RuntimeHelpers.GetObjectValue(objDV[0]["Product item id"]);
			drGrid[11] = DBNull.Value;
			drGrid[12] = DBNull.Value;
			dtGridData.Rows.Add(drGrid);
		}
		object result = default(object);
		return result;
	}

	public void GetTextFileData()
	{
		checked
		{
			try
			{
				DataTable dataTable = (DataTable)Interaction.IIf(grdAllRecords.DataSource == null, new DataTable(), (DataTable)grdAllRecords.DataSource);
				if (dataTable.Columns.Count == 0)
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(int);
					dataColumn.ColumnName = "STR ID";
					dataTable.Columns.Add(dataColumn);
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(string);
					dataColumn2.ColumnName = "STR_Shop_ID";
					dataTable.Columns.Add(dataColumn2);
					DataColumn column = new DataColumn("PrdCode", typeof(string));
					dataTable.Columns.Add(column);
					DataColumn column2 = new DataColumn("PrdName", typeof(string));
					dataTable.Columns.Add(column2);
					DataColumn column3 = new DataColumn("SizeName", typeof(string));
					dataTable.Columns.Add(column3);
					DataColumn column4 = new DataColumn("ColorName", typeof(string));
					dataTable.Columns.Add(column4);
					DataColumn column5 = new DataColumn("Shop Qty", typeof(double));
					dataTable.Columns.Add(column5);
					DataColumn column6 = new DataColumn("STR Qty", typeof(double));
					dataTable.Columns.Add(column6);
					DataColumn column7 = new DataColumn("STR Pack Qty", typeof(double));
					dataTable.Columns.Add(column7);
					DataColumn column8 = new DataColumn("Conv. Factor", typeof(double));
					dataTable.Columns.Add(column8);
					DataColumn column9 = new DataColumn("PrdItemID", typeof(int));
					dataTable.Columns.Add(column9);
					DataColumn column10 = new DataColumn("From Shop ID", typeof(double));
					dataTable.Columns.Add(column10);
					DataColumn column11 = new DataColumn("To Shop ID", typeof(double));
					dataTable.Columns.Add(column11);
					UniqueConstraint constraint = new UniqueConstraint("PrdItemID", dataTable.Columns["PrdItemID"], isPrimaryKey: true);
					dataTable.Constraints.Add(constraint);
				}
				StringBuilder stringBuilder = new StringBuilder();
				Cursor = Cursors.WaitCursor;
				DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName);
				if (dataSet == null)
				{
					return;
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()];
				DataTable dataTable2 = dataSet.Tables["MyDataTable"];
				DataRow drGrid = default(DataRow);
				foreach (DataRow row in dataTable2.Rows)
				{
					if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(row[1])))
					{
						continue;
					}
					int num = 0;
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Product code]='" + row[0].ToString().Trim() + "'");
					if (filterDataFromDataTable.Count > 0)
					{
						DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[PrdCode]='" + row[0].ToString().Trim() + "'");
						PopulateGrid(filterDataFromDataTable2, filterDataFromDataTable, row, drGrid, dataTable, "ProductCode");
						num++;
					}
					else
					{
						int num2 = 1;
						int num3;
						int num4;
						do
						{
							filterDataFromDataTable = ((num2 != 1) ? global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU Code " + num2 + "]='" + row[0].ToString().Trim() + "'") : global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU Code]='" + row[0].ToString().Trim() + "'"));
							if (filterDataFromDataTable.Count > 0)
							{
								DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[PrdItemID]='" + filterDataFromDataTable[0].Row.ItemArray[1].ToString().Trim() + "'");
								PopulateGrid(filterDataFromDataTable2, filterDataFromDataTable, row, drGrid, dataTable, "AlternateCode");
								num++;
								break;
							}
							num2++;
							num3 = num2;
							num4 = 5;
						}
						while (num3 <= num4);
					}
					if (num < 1)
					{
						stringBuilder.AppendLine(row[0].ToString() + "   Invalid product code.");
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\STR_Request_Products.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\STR_Request_Products.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\STR_Request_Products.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
					MessageBox.Show("Some products are not loaded.You san see log of products in " + Application.StartupPath + " \\STR_Request_Products.txt");
				}
				grdAllRecords.DataSource = null;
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
			finally
			{
				Cursor = Cursors.Arrow;
			}
		}
	}

	private void btnLoadProducts_Click(object sender, EventArgs e)
	{
		try
		{
			if (ddlshop.SelectedIndex > 0)
			{
				OpenFileDialog1.FileName = "";
				OpenFileDialog1.Filter = "Text files (*.txt)|*.txt|All files|*.*";
				try
				{
					ModUtlGlobalFunctions.ShowProgressBar("Loading....");
					if (OpenFileDialog1.ShowDialog() == DialogResult.OK && OpenFileDialog1.FileName.Contains(".txt"))
					{
						GetTextFileData();
						dtProductHelp = null;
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
				finally
				{
					ModUtlGlobalFunctions.EndProgressBar();
				}
			}
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectShop"));
			ddlshop.Focus();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddSTRRequestReportParameters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			string value = lblFromShop.Text;
			string value2 = lblToShop.Text;
			string value3 = Conversions.ToString(grdAllRecords.GetValue(0));
			string value4 = Conversions.ToString(Interaction.IIf(rdoReceive.Checked, "Closed", "Open"));
			hashtable.Add("ReportPath", "\\Movement Reports\\crptStrRequestReport.rpt");
			hashtable.Add("@STRID", value3);
			hashtable.Add("@ShopID", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			hashtable.Add("FromShop", value);
			hashtable.Add("ToShop", value2);
			hashtable.Add("Status", value4);
			hashtable.Add("Rounding_Factor", global::Utility.Utility.gintQtyRound);
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnStrRequestReport_Click(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Record is not found");
			return;
		}
		FunAddSTRRequestReportParameters();
		rptViewer rptViewer2 = new rptViewer();
		rptViewer2 = new rptViewer();
		rptViewer2.Text = Text;
		rptViewer2.Show();
	}

	private void btnCriteriaLoader_Click(object sender, EventArgs e)
	{
		try
		{
			if (ddlshop.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectShop"));
				ddlshop.Focus();
				return;
			}
			UiCtrlReportCriteria1.ConfigureControl();
			UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			grpSearchLoader.Visible = true;
			dtProductHelp = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExecute_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
			Application.DoEvents();
			if (UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			}
			object waitCursor = Cursors.WaitCursor;
			string strSql = "SELECT     tblDefProductPrice.product_item_id AS [Product Item ID]   FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  Where " + UiCtrlReportCriteria1.WhereString + " and tblDefProducts.status = 1 ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No data found");
				return;
			}
			DataTable dataSource = FillGridAgainstCritiera(dataTable);
			grdAllRecords.DataSource = dataSource;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			UiCtrlGridBar1.txtGridTitle.Text = "";
			waitCursor = Cursors.Arrow;
			FillModel();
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

	private void btnCancelSearch_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private DataTable FillGridAgainstCritiera(DataTable dt)
	{
		try
		{
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DataTable dataTable = new DataTable();
			DataSet dataSet = new DataSet();
			DataTable dataTable2 = new DataTable();
			dataTable = new ShopSTRrequestDAL().GetProductInformation(Group: true);
			DataTable dataTable3 = dt.Copy();
			dataSet.Tables.Add(dataTable3);
			dataSet.Tables.Add(dataTable);
			dataTable2 = dataTable.Clone();
			DataRelation relation = dataSet.Relations.Add("Relation", dataTable3.Columns["Product Item ID"], dataTable.Columns["PrdItemID"], createConstraints: false);
			foreach (DataRow row2 in dataSet.Tables[0].Rows)
			{
				if (true)
				{
					DataRow[] childRows = row2.GetChildRows(relation);
					foreach (DataRow row in childRows)
					{
						dataTable2.ImportRow(row);
					}
				}
			}
			dataSet.Relations.Remove("Relation");
			DataTable storeInventory = new PurchaseOrderDAL().GetStoreInventory(shopID);
			storeInventory?.Constraints.Add("StoreInv", storeInventory.Columns["Product_Item_ID"], primaryKey: true);
			foreach (DataRow row3 in dataTable2.Rows)
			{
				if (storeInventory != null)
				{
					DataRow dataRow3 = storeInventory.Rows.Find(RuntimeHelpers.GetObjectValue(row3["PrdItemID"]));
					if (dataRow3 != null)
					{
						row3["Shop Qty"] = RuntimeHelpers.GetObjectValue(dataRow3[0]);
					}
				}
			}
			return dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btn3InchReport_Click(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Record is not found");
			return;
		}
		try
		{
			Hashtable hashtable = new Hashtable();
			string value = lblFromShop.Text;
			string value2 = lblToShop.Text;
			string value3 = Conversions.ToString(grdAllRecords.GetValue(0));
			string value4 = Conversions.ToString(Interaction.IIf(rdoReceive.Checked, "Closed", "Open"));
			hashtable.Add("ReportPath", "\\strRequestReport3inch.rdlc");
			hashtable.Add("STRID", value3);
			hashtable.Add("ShopID", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			hashtable.Add("FromShop", value);
			hashtable.Add("ToShop", value2);
			hashtable.Add("Status", value4);
			hashtable.Add("Rounding_Factor", global::Utility.Utility.gintQtyRound);
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
			ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
			reportViewerFor.paramlist = hashtable;
			reportViewerFor.InvoiceType = "strRequestReport3inch";
			reportViewerFor.ShowDialog();
			reportViewerFor.HideDetail = false;
			reportViewerFor.Dispose();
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
