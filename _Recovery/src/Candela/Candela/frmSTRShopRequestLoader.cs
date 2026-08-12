using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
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
public class frmSTRShopRequestLoader : Form
{
	private enum EnumShopSTR
	{
		Request_From_Shop,
		strID,
		FromShop,
		ToShop,
		IsDispatch,
		IsReceive,
		Str_Date,
		src_Shop_ID,
		Des_Shop_ID,
		str_Shop_ID,
		To_Shop_Code,
		Total_qty,
		HO_STR_Status,
		STR_Req_No
	}

	private enum EnumShopSTRRecords
	{
		srNo,
		product_pic,
		product_code,
		Product_name,
		product_item_id,
		size_code,
		size_name,
		size_id,
		color_id,
		Color_code,
		Color_name,
		source_qty,
		Shop_Qty,
		Shop_prev_Bal,
		Total_order_qty,
		Src_Bal_Qty,
		STR_ID,
		STR_Shop_ID,
		STR_QTY,
		From_Shop_ID,
		To_Shop_ID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCustomerPayment")]
	private TabControl _TabCustomerPayment;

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

	[AccessedThroughProperty("ChkCloseSTRRequest")]
	private CheckBox _ChkCloseSTRRequest;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("lblFromShop")]
	private Label _lblFromShop;

	[AccessedThroughProperty("lblToShop")]
	private Label _lblToShop;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("rdoReceive")]
	private RadioButton _rdoReceive;

	[AccessedThroughProperty("rdoDispatch")]
	private RadioButton _rdoDispatch;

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

	[AccessedThroughProperty("btnSearchStr")]
	private Button _btnSearchStr;

	[AccessedThroughProperty("GroupBox16")]
	private GroupBox _GroupBox16;

	[AccessedThroughProperty("rdoSearchAll")]
	private RadioButton _rdoSearchAll;

	[AccessedThroughProperty("rdoOpenSearch")]
	private RadioButton _rdoOpenSearch;

	[AccessedThroughProperty("rdoCloseSearch")]
	private RadioButton _rdoCloseSearch;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("rdoAllSearch")]
	private RadioButton _rdoAllSearch;

	[AccessedThroughProperty("rdoReceiveSearch")]
	private RadioButton _rdoReceiveSearch;

	[AccessedThroughProperty("rdoDispatchSearch")]
	private RadioButton _rdoDispatchSearch;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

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

	[AccessedThroughProperty("btnLoad")]
	private Button _btnLoad;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("txtSTRReqNo")]
	private TextBox _txtSTRReqNo;

	private DataTable dt;

	private DataTable dtProducts;

	private ShopSTRrequest mobjmodel;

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
			EventHandler value2 = TabCustomerPayment_SelectedIndexChanged;
			if (_TabCustomerPayment != null)
			{
				_TabCustomerPayment.SelectedIndexChanged -= value2;
			}
			_TabCustomerPayment = value;
			if (_TabCustomerPayment != null)
			{
				_TabCustomerPayment.SelectedIndexChanged += value2;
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
			_ChkCloseSTRRequest = value;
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
			_lblTo = value;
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
			_rdoReceive = value;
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
			_rdoDispatch = value;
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
			RowActionEventHandler value2 = GrdSTRSearch_RowDoubleClick;
			if (_GrdSTRSearch != null)
			{
				_GrdSTRSearch.RowDoubleClick -= value2;
			}
			_GrdSTRSearch = value;
			if (_GrdSTRSearch != null)
			{
				_GrdSTRSearch.RowDoubleClick += value2;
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

	internal virtual GroupBox grpShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopInfo = value;
		}
	}

	internal virtual uiListControl lstShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShopInfo = value;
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

	internal virtual Button btnLoad
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoad_Click;
			if (_btnLoad != null)
			{
				_btnLoad.Click -= value2;
			}
			_btnLoad = value;
			if (_btnLoad != null)
			{
				_btnLoad.Click += value2;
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

	internal virtual TextBox txtSTRReqNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSTRReqNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSTRReqNo = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSTRShopRequestLoader()
	{
		base.KeyDown += frmSTRShopRequestLoader_KeyDown;
		base.Load += frmSTRShopRequestLoader_Load;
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
		this.TabCustomerPayment = new System.Windows.Forms.TabControl();
		this.TabPgSTRrequest = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnLoad = new System.Windows.Forms.Button();
		this.ChkCloseSTRRequest = new System.Windows.Forms.CheckBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.lblFromShop = new System.Windows.Forms.Label();
		this.lblToShop = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.lblTo = new System.Windows.Forms.Label();
		this.lblFrom = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.rdoReceive = new System.Windows.Forms.RadioButton();
		this.rdoDispatch = new System.Windows.Forms.RadioButton();
		this.TabPgRecords = new System.Windows.Forms.TabPage();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox18 = new System.Windows.Forms.GroupBox();
		this.GrdSTRSearch = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtSTRReqNo = new System.Windows.Forms.TextBox();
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
		this.TabCustomerPayment.SuspendLayout();
		this.TabPgSTRrequest.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPgRecords.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox18.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdSTRSearch).BeginInit();
		this.GroupBox13.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox16.SuspendLayout();
		this.GroupBox15.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabCustomerPayment.Controls.Add(this.TabPgSTRrequest);
		this.TabCustomerPayment.Controls.Add(this.TabPgRecords);
		System.Windows.Forms.TabControl tabCustomerPayment = this.TabCustomerPayment;
		System.Drawing.Point location = new System.Drawing.Point(4, -2);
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
		System.Drawing.Size size = new System.Drawing.Size(727, 481);
		tabCustomerPayment4.Size = size;
		this.TabCustomerPayment.TabIndex = 4;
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
		size = new System.Drawing.Size(719, 455);
		tabPgSTRrequest3.Size = size;
		this.TabPgSTRrequest.TabIndex = 0;
		this.TabPgSTRrequest.Text = "STR Request";
		this.TabPgSTRrequest.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(6, 133);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(707, 322);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(4, 39);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(697, 277);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 6;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(0, 8);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(701, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 5;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.btnLoad);
		this.GroupBox1.Controls.Add(this.ChkCloseSTRRequest);
		this.GroupBox1.Controls.Add(this.GroupBox6);
		this.GroupBox1.Controls.Add(this.GroupBox5);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(707, 121);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button = this.btnLoad;
		location = new System.Drawing.Point(276, 80);
		button.Location = location;
		this.btnLoad.Name = "btnLoad";
		System.Windows.Forms.Button button2 = this.btnLoad;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnLoad.TabIndex = 9;
		this.btnLoad.Text = "Load";
		this.btnLoad.UseVisualStyleBackColor = true;
		this.ChkCloseSTRRequest.AutoSize = true;
		System.Windows.Forms.CheckBox chkCloseSTRRequest = this.ChkCloseSTRRequest;
		location = new System.Drawing.Point(149, 80);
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
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox6;
		location = new System.Drawing.Point(149, 8);
		groupBox5.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox6;
		size = new System.Drawing.Size(413, 46);
		groupBox6.Size = size;
		this.GroupBox6.TabIndex = 7;
		this.GroupBox6.TabStop = false;
		this.lblFromShop.AutoSize = true;
		System.Windows.Forms.Label label = this.lblFromShop;
		location = new System.Drawing.Point(45, 22);
		label.Location = location;
		this.lblFromShop.Name = "lblFromShop";
		System.Windows.Forms.Label label2 = this.lblFromShop;
		size = new System.Drawing.Size(0, 13);
		label2.Size = size;
		this.lblFromShop.TabIndex = 10;
		this.lblToShop.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblToShop;
		location = new System.Drawing.Point(180, 22);
		label3.Location = location;
		this.lblToShop.Name = "lblToShop";
		System.Windows.Forms.Label label4 = this.lblToShop;
		size = new System.Drawing.Size(0, 13);
		label4.Size = size;
		this.lblToShop.TabIndex = 9;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(45, 22);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(0, 13);
		label6.Size = size;
		this.Label3.TabIndex = 8;
		this.lblTo.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblTo;
		location = new System.Drawing.Point(154, 21);
		label7.Location = location;
		this.lblTo.Name = "lblTo";
		System.Windows.Forms.Label label8 = this.lblTo;
		size = new System.Drawing.Size(20, 13);
		label8.Size = size;
		this.lblTo.TabIndex = 7;
		this.lblTo.Text = "To";
		this.lblFrom.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblFrom;
		location = new System.Drawing.Point(9, 22);
		label9.Location = location;
		this.lblFrom.Name = "lblFrom";
		System.Windows.Forms.Label label10 = this.lblFrom;
		size = new System.Drawing.Size(30, 13);
		label10.Size = size;
		this.lblFrom.TabIndex = 5;
		this.lblFrom.Text = "From";
		this.GroupBox5.Controls.Add(this.DateTimePicker1);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(6, 60);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(135, 46);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 4;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "STR Date";
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.DateTimePicker1;
		location = new System.Drawing.Point(5, 20);
		dateTimePicker.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.DateTimePicker1;
		size = new System.Drawing.Size(124, 20);
		dateTimePicker2.Size = size;
		this.DateTimePicker1.TabIndex = 0;
		this.GroupBox3.Controls.Add(this.rdoReceive);
		this.GroupBox3.Controls.Add(this.rdoDispatch);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(7, 8);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(136, 46);
		groupBox10.Size = size;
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
		this.TabPgRecords.Controls.Add(this.grpShopInfo);
		this.TabPgRecords.Controls.Add(this.GroupBox18);
		this.TabPgRecords.Controls.Add(this.GroupBox13);
		System.Windows.Forms.TabPage tabPgRecords = this.TabPgRecords;
		location = new System.Drawing.Point(4, 22);
		tabPgRecords.Location = location;
		this.TabPgRecords.Name = "TabPgRecords";
		System.Windows.Forms.TabPage tabPgRecords2 = this.TabPgRecords;
		size = new System.Drawing.Size(719, 455);
		tabPgRecords2.Size = size;
		this.TabPgRecords.TabIndex = 1;
		this.TabPgRecords.Text = "Records";
		this.TabPgRecords.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox11 = this.grpShopInfo;
		location = new System.Drawing.Point(494, 130);
		groupBox11.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox12 = this.grpShopInfo;
		size = new System.Drawing.Size(221, 331);
		groupBox12.Size = size;
		this.grpShopInfo.TabIndex = 3;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 9);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = true;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(209, 313);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox18.Controls.Add(this.GrdSTRSearch);
		this.GroupBox18.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox18.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox18;
		location = new System.Drawing.Point(3, 130);
		groupBox13.Location = location;
		this.GroupBox18.Name = "GroupBox18";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox18;
		size = new System.Drawing.Size(485, 331);
		groupBox14.Size = size;
		this.GroupBox18.TabIndex = 2;
		this.GroupBox18.TabStop = false;
		this.GrdSTRSearch.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GrdSTRSearch.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GrdSTRSearch.EmptyRows = true;
		this.GrdSTRSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GrdSTRSearch.GroupByBoxVisible = false;
		this.GrdSTRSearch.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX grdSTRSearch = this.GrdSTRSearch;
		location = new System.Drawing.Point(0, 45);
		grdSTRSearch.Location = location;
		this.GrdSTRSearch.Name = "GrdSTRSearch";
		this.GrdSTRSearch.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX grdSTRSearch2 = this.GrdSTRSearch;
		size = new System.Drawing.Size(474, 277);
		grdSTRSearch2.Size = size;
		this.GrdSTRSearch.TabIndex = 6;
		this.GrdSTRSearch.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GrdSTRSearch.Tag = "NotSearchScreen";
		this.GrdSTRSearch.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(1, 14);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.GrdSTRSearch;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(473, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 5;
		this.UiCtrlGridBar2.TabStop = false;
		this.GroupBox13.Controls.Add(this.GroupBox4);
		this.GroupBox13.Controls.Add(this.btnSearchStr);
		this.GroupBox13.Controls.Add(this.GroupBox16);
		this.GroupBox13.Controls.Add(this.GroupBox15);
		this.GroupBox13.Controls.Add(this.GroupBox17);
		this.GroupBox13.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox13;
		location = new System.Drawing.Point(3, 3);
		groupBox15.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox13;
		size = new System.Drawing.Size(712, 121);
		groupBox16.Size = size;
		this.GroupBox13.TabIndex = 1;
		this.GroupBox13.TabStop = false;
		this.GroupBox4.Controls.Add(this.txtSTRReqNo);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox4;
		location = new System.Drawing.Point(306, 61);
		groupBox17.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox4;
		size = new System.Drawing.Size(119, 55);
		groupBox18.Size = size;
		this.GroupBox4.TabIndex = 8;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "STR req no";
		System.Windows.Forms.TextBox textBox = this.txtSTRReqNo;
		location = new System.Drawing.Point(7, 21);
		textBox.Location = location;
		this.txtSTRReqNo.MaxLength = 9;
		this.txtSTRReqNo.Name = "txtSTRReqNo";
		System.Windows.Forms.TextBox textBox2 = this.txtSTRReqNo;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.txtSTRReqNo.TabIndex = 0;
		System.Windows.Forms.Button button3 = this.btnSearchStr;
		location = new System.Drawing.Point(431, 81);
		button3.Location = location;
		this.btnSearchStr.Name = "btnSearchStr";
		System.Windows.Forms.Button button4 = this.btnSearchStr;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnSearchStr.TabIndex = 7;
		this.btnSearchStr.Text = "Search";
		this.btnSearchStr.UseVisualStyleBackColor = true;
		this.GroupBox16.Controls.Add(this.rdoSearchAll);
		this.GroupBox16.Controls.Add(this.rdoOpenSearch);
		this.GroupBox16.Controls.Add(this.rdoCloseSearch);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox16;
		location = new System.Drawing.Point(200, 8);
		groupBox19.Location = location;
		this.GroupBox16.Name = "GroupBox16";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox16;
		size = new System.Drawing.Size(184, 43);
		groupBox20.Size = size;
		this.GroupBox16.TabIndex = 6;
		this.GroupBox16.TabStop = false;
		this.GroupBox16.Text = "STR Status";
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
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox15;
		location = new System.Drawing.Point(6, 60);
		groupBox21.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox15;
		size = new System.Drawing.Size(297, 55);
		groupBox22.Size = size;
		this.GroupBox15.TabIndex = 5;
		this.GroupBox15.TabStop = false;
		this.GroupBox15.Text = "STR Date";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(152, 24);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(23, 13);
		label12.Size = size;
		this.Label5.TabIndex = 5;
		this.Label5.Text = "To:";
		this.dtpTo.Checked = false;
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpTo;
		location = new System.Drawing.Point(177, 20);
		dateTimePicker3.Location = location;
		this.dtpTo.Name = "dtpTo";
		this.dtpTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpTo;
		size = new System.Drawing.Size(107, 20);
		dateTimePicker4.Size = size;
		this.dtpTo.TabIndex = 6;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(4, 24);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(39, 13);
		label14.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = "Frome:";
		this.dtpFrom.Checked = false;
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFrom;
		location = new System.Drawing.Point(46, 20);
		dateTimePicker5.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		this.dtpFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFrom;
		size = new System.Drawing.Size(101, 20);
		dateTimePicker6.Size = size;
		this.dtpFrom.TabIndex = 4;
		this.GroupBox17.Controls.Add(this.rdoAllSearch);
		this.GroupBox17.Controls.Add(this.rdoReceiveSearch);
		this.GroupBox17.Controls.Add(this.rdoDispatchSearch);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox17;
		location = new System.Drawing.Point(7, 8);
		groupBox23.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox17;
		size = new System.Drawing.Size(187, 46);
		groupBox24.Size = size;
		this.GroupBox17.TabIndex = 2;
		this.GroupBox17.TabStop = false;
		this.GroupBox17.Text = "STR Type";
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
		location = new System.Drawing.Point(4, 479);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(723, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(671, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(46, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 17;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 1;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(740, 538);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCustomerPayment);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSTRShopRequestLoader";
		this.ShowInTaskbar = false;
		this.Text = "STR Loader By Shop Request";
		this.TabCustomerPayment.ResumeLayout(false);
		this.TabPgSTRrequest.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPgRecords.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox18.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GrdSTRSearch).EndInit();
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox16.ResumeLayout(false);
		this.GroupBox16.PerformLayout();
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox15.PerformLayout();
		this.GroupBox17.ResumeLayout(false);
		this.GroupBox17.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmSTRShopRequestLoader_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmSTRShopRequestLoader_Load(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
			FillCombos();
			ResetControls();
			btnSearchStr_Click(null, null);
			try
			{
				Icon = Icon.FromHandle(((Bitmap)Image.FromFile("images\\Candela2.ico")).GetHicon());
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

	private void GetAllRecords(string StrCondition = "")
	{
		try
		{
			DataTable allRecords = new ShopSTRrequestDAL().GetAllRecords(StrCondition);
			GrdSTRSearch.DataSource = allRecords;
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

	private void GrdSTRSearch_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			TabCustomerPayment.SelectedIndex = 0;
			lblFromShop.Text = GrdSTRSearch.GetValue(2).ToString();
			lblToShop.Text = GrdSTRSearch.GetValue(3).ToString();
			rdoDispatch.Checked = Conversions.ToBoolean(GrdSTRSearch.GetValue(4));
			rdoReceive.Checked = Conversions.ToBoolean(GrdSTRSearch.GetValue(5));
			ChkCloseSTRRequest.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(GrdSTRSearch.GetValue(12), "Open", TextCompare: false), "False", "True"));
			DateTimePicker1.Value = Conversions.ToDate(GrdSTRSearch.GetValue(6));
			dtProducts = new ShopSTRrequestDAL().GetDetailProducts(Conversions.ToInteger(GrdSTRSearch.GetValue(1)), Conversions.ToInteger(GrdSTRSearch.GetValue(9)), GrdSTRSearch.GetValue(10).ToString());
			grdAllRecords.DataSource = dtProducts;
			grdAllRecords.RetrieveStructure();
			ApplyProductsGridSettings();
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
			GrdSTRSearch.RootTable.Columns[1].FormatString = "";
			GrdSTRSearch.RootTable.Columns[1].Visible = false;
			GrdSTRSearch.RootTable.Columns[4].Visible = false;
			GrdSTRSearch.RootTable.Columns[5].Visible = false;
			GrdSTRSearch.RootTable.Columns[7].FormatString = "";
			GrdSTRSearch.RootTable.Columns[7].Visible = false;
			GrdSTRSearch.RootTable.Columns[8].FormatString = "";
			GrdSTRSearch.RootTable.Columns[8].Visible = false;
			GrdSTRSearch.RootTable.Columns[9].FormatString = "";
			GrdSTRSearch.RootTable.Columns[9].Visible = false;
			GrdSTRSearch.RootTable.Columns[10].Visible = false;
			GrdSTRSearch.RootTable.Columns[3].Caption = "Receive Shop";
			GrdSTRSearch.RootTable.Columns[6].FormatString = global::Utility.Utility.GetSystemConfigurationValue("DisplayDateFormat").ToString();
			GrdSTRSearch.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			GrdSTRSearch.RootTable.Columns[6].Caption = "STR Req Date";
			GrdSTRSearch.RootTable.Columns[12].EditType = EditType.TextBox;
			GrdSTRSearch.RootTable.Columns[13].Caption = "STR Req No";
			GrdSTRSearch.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			GrdSTRSearch.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			GrdSTRSearch.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyProductsGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[8].FormatString = "";
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[15].Visible = false;
			grdAllRecords.RootTable.Columns[16].FormatString = "";
			grdAllRecords.RootTable.Columns[16].Visible = false;
			grdAllRecords.RootTable.Columns[17].FormatString = "";
			grdAllRecords.RootTable.Columns[17].Visible = false;
			grdAllRecords.RootTable.Columns[20].FormatString = "";
			grdAllRecords.RootTable.Columns[20].Visible = false;
			grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[19].FormatString = "";
			grdAllRecords.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[19].Visible = false;
			grdAllRecords.RootTable.Columns[2].Caption = "Product Code";
			grdAllRecords.RootTable.Columns[3].Caption = "Product Name";
			grdAllRecords.RootTable.Columns[6].Caption = "Size";
			grdAllRecords.RootTable.Columns[10].Caption = "Color";
			grdAllRecords.RootTable.Columns[9].Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoad_Click(object sender, EventArgs e)
	{
		try
		{
			Tag = dtProducts;
			DialogResult = DialogResult.OK;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillCombos()
	{
		try
		{
			lstShopInfo.ConfigureControl();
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
			if (txtSTRReqNo.Text.Length > 0 && !Versioned.IsNumeric(txtSTRReqNo.Text))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
				txtSTRReqNo.Text = string.Empty;
				txtSTRReqNo.Focus();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstShopInfo.SelectedIDs, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return;
			}
			string empty = string.Empty;
			empty = " And tblSTRrequest.Str_shop_ID in (" + lstShopInfo.SelectedIDs + ")";
			if (rdoDispatchSearch.Checked)
			{
				empty += " And tblSTRrequest.IsDispatch=1";
			}
			else if (rdoReceiveSearch.Checked)
			{
				empty += " And tblSTRrequest.isReceive=1";
			}
			if (rdoCloseSearch.Checked)
			{
				empty += " And tblSTRrequest.HO_STR_Status=1";
			}
			else if (rdoOpenSearch.Checked)
			{
				empty += " And (tblSTRrequest.HO_STR_Status=0 or tblSTRrequest.HO_STR_Status is null) ";
			}
			if (dtpFrom.Checked)
			{
				empty = empty + " AND convert(datetime,dbo.tblstrRequest.Str_Date ,106) >= (Convert(Datetime,'" + Strings.Format(dtpFrom.Value, "dd-MMM-yyyy") + "',106)) ";
			}
			if (dtpTo.Checked)
			{
				empty = empty + " AND convert(datetime,dbo.tblstrRequest.Str_Date ,106) <= (Convert(Datetime,'" + Strings.Format(dtpTo.Value, "dd-MMM-yyyy") + "',106)) ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSTRReqNo.Text, string.Empty, TextCompare: false) != 0)
			{
				empty = empty + " And tblstrRequest.str_no=" + txtSTRReqNo.Text + " ";
			}
			GetAllRecords(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public object ResetControls()
	{
		try
		{
			rdoDispatch.Enabled = false;
			rdoReceive.Enabled = false;
			DateTimePicker1.Enabled = false;
			btnNew.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			btnSave.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnLast.Enabled = false;
			btnFirst.Enabled = false;
			rdoAllSearch.Checked = true;
			rdoOpenSearch.Checked = true;
			lstShopInfo.SelectAll();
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

	private void TabCustomerPayment_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabCustomerPayment.SelectedIndex == 0)
			{
				btnUpdate.Enabled = true;
			}
			else
			{
				btnUpdate.Enabled = false;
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

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0)
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes && new ShopSTRrequestDAL().UpdateHOStatus(Conversions.ToBoolean(Interaction.IIf(ChkCloseSTRRequest.Checked, "True", "False")), Conversions.ToInteger(grdAllRecords.GetValue(16)), Conversions.ToInteger(grdAllRecords.GetValue(17))))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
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

	private void FillModel()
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
