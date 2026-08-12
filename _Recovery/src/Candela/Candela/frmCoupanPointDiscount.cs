using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.HOWebService;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Neodynamic.SDK.Barcode;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCoupanPointDiscount : Form, IGeneral
{
	private enum EnumGridLineItem
	{
		LineItemID,
		LineItemName,
		Percentage
	}

	private enum EnumGridRecords
	{
		CouponCode,
		CouponNo,
		DiscountAmtLimit,
		ValidFrom,
		ValidTo,
		Status,
		Print,
		ID
	}

	private enum EnumTabPages
	{
		TabCoupons,
		TabRecords
	}

	private enum EnumGridSearch
	{
		id,
		CardNo,
		GiftCardShop,
		CardType,
		CardVal,
		CardGenDate,
		BatchNo,
		isFixedDeno,
		RefNo,
		IsActive,
		MemberName,
		PhoneMobile,
		totalRows
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("TabFilterReport")]
	private TabControl _TabFilterReport;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("CachedcrptStrCrossTab1")]
	private CachedcrptStrCrossTab _CachedcrptStrCrossTab1;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtvalue")]
	private TextBox _txtvalue;

	[AccessedThroughProperty("txtpoints")]
	private TextBox _txtpoints;

	[AccessedThroughProperty("btnGenerate")]
	private Button _btnGenerate;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("ValidFromDate")]
	private DateTimePicker _ValidFromDate;

	[AccessedThroughProperty("ValidToDate")]
	private DateTimePicker _ValidToDate;

	[AccessedThroughProperty("lblto")]
	private Label _lblto;

	[AccessedThroughProperty("lblfrom")]
	private Label _lblfrom;

	[AccessedThroughProperty("txtCustomerCode")]
	private uiCtrlCustomerCode _txtCustomerCode;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("txtAmount")]
	private TextBox _txtAmount;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cboCardType")]
	private ComboBox _cboCardType;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("dtpTDate")]
	private DateTimePicker _dtpTDate;

	[AccessedThroughProperty("dtpFDate")]
	private DateTimePicker _dtpFDate;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtSBatchNo")]
	private TextBox _txtSBatchNo;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("chkGenDate")]
	private CheckBox _chkGenDate;

	[AccessedThroughProperty("txtMobile")]
	private TextBox _txtMobile;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("txtVoucherNo")]
	private TextBox _txtVoucherNo;

	public static int gintAmountRound = 2;

	private NameValueCollection mobjControlList;

	private List<GiftCardGeneration> mobjModel;

	private DALReports objReportDal;

	private int intPkId;

	private int intGiftCardId;

	internal virtual TabPage TabPgCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCriteria = value;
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

	internal virtual TabControl TabFilterReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabFilterReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabFilterReport = value;
		}
	}

	internal virtual TabPage TabPgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgResult = value;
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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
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
			_btnNew = value;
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

	internal virtual CachedcrptStrCrossTab CachedcrptStrCrossTab1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CachedcrptStrCrossTab1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CachedcrptStrCrossTab1 = value;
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

	internal virtual TextBox txtvalue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtvalue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtvalue = value;
		}
	}

	internal virtual TextBox txtpoints
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtpoints;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtpoints = value;
		}
	}

	internal virtual Button btnGenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerate_Click;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click -= value2;
			}
			_btnGenerate = value;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click += value2;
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

	internal virtual DateTimePicker ValidFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _ValidFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ValidFromDate = value;
		}
	}

	internal virtual DateTimePicker ValidToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _ValidToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ValidToDate = value;
		}
	}

	internal virtual Label lblto
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblto = value;
		}
	}

	internal virtual Label lblfrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblfrom = value;
		}
	}

	internal virtual uiCtrlCustomerCode txtCustomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlCustomerCode.KeyDownEventHandler obj = txtCustomerCode_KeyDown;
			if (_txtCustomerCode != null)
			{
				_txtCustomerCode.KeyDown -= obj;
			}
			_txtCustomerCode = value;
			if (_txtCustomerCode != null)
			{
				_txtCustomerCode.KeyDown += obj;
			}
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
			EventHandler value2 = txtAmount_TextChanged;
			if (_txtAmount != null)
			{
				_txtAmount.TextChanged -= value2;
			}
			_txtAmount = value;
			if (_txtAmount != null)
			{
				_txtAmount.TextChanged += value2;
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
			_Label4 = value;
		}
	}

	internal virtual ComboBox cboCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboCardType = value;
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
			_GridEX1 = value;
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

	internal virtual DateTimePicker dtpTDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTDate = value;
		}
	}

	internal virtual DateTimePicker dtpFDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFDate = value;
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

	internal virtual TextBox txtSBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSBatchNo = value;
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

	internal virtual CheckBox chkGenDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGenDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkGenDate_CheckedChanged;
			if (_chkGenDate != null)
			{
				_chkGenDate.CheckedChanged -= value2;
			}
			_chkGenDate = value;
			if (_chkGenDate != null)
			{
				_chkGenDate.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtMobile
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMobile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMobile = value;
		}
	}

	internal virtual TextBox txtCustomerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerName = value;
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

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
			}
		}
	}

	internal virtual TextBox txtVoucherNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVoucherNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVoucherNo = value;
		}
	}

	public frmCoupanPointDiscount()
	{
		base.Load += frmCoupanPointDiscount_Load;
		base.KeyDown += frmCoupanPointDiscount_KeyDown;
		__ENCAddToList(this);
		objReportDal = new DALReports();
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
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.cboCardType = new System.Windows.Forms.ComboBox();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.ValidFromDate = new System.Windows.Forms.DateTimePicker();
		this.lblto = new System.Windows.Forms.Label();
		this.ValidToDate = new System.Windows.Forms.DateTimePicker();
		this.lblfrom = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.btnGenerate = new System.Windows.Forms.Button();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.txtAmount = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.txtvalue = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtpoints = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TabFilterReport = new System.Windows.Forms.TabControl();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.btnPrint = new System.Windows.Forms.Button();
		this.Label8 = new System.Windows.Forms.Label();
		this.btnSearch = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtMobile = new System.Windows.Forms.TextBox();
		this.txtVoucherNo = new System.Windows.Forms.TextBox();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.txtSBatchNo = new System.Windows.Forms.TextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkGenDate = new System.Windows.Forms.CheckBox();
		this.dtpTDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFDate = new System.Windows.Forms.DateTimePicker();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.CachedcrptStrCrossTab1 = new Candela.CachedcrptStrCrossTab();
		this.txtCustomerCode = new Candela.uiCtrlCustomerCode();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.GroupBox8.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.TabFilterReport.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		System.Drawing.Point location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		System.Drawing.Size size = new System.Drawing.Size(1015, 385);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Generate Cash Voucher";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.cboCardType);
		this.GroupBox3.Controls.Add(this.GridEX1);
		this.GroupBox3.Controls.Add(this.GroupBox8);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.btnGenerate);
		this.GroupBox3.Controls.Add(this.GroupBox9);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1007, 379);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.cboCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCardType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboCardType;
		location = new System.Drawing.Point(535, 55);
		comboBox.Location = location;
		this.cboCardType.Name = "cboCardType";
		System.Windows.Forms.ComboBox comboBox2 = this.cboCardType;
		size = new System.Drawing.Size(329, 21);
		comboBox2.Size = size;
		this.cboCardType.TabIndex = 35;
		this.cboCardType.Visible = false;
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.GridEX1;
		location = new System.Drawing.Point(27, 247);
		gridEX.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.GridEX1;
		size = new System.Drawing.Size(894, 77);
		gridEX2.Size = size;
		this.GridEX1.TabIndex = 7;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GridEX1.Visible = false;
		this.GroupBox8.Controls.Add(this.ValidFromDate);
		this.GroupBox8.Controls.Add(this.lblto);
		this.GroupBox8.Controls.Add(this.ValidToDate);
		this.GroupBox8.Controls.Add(this.lblfrom);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox8;
		location = new System.Drawing.Point(456, 103);
		groupBox3.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox8;
		size = new System.Drawing.Size(424, 54);
		groupBox4.Size = size;
		this.GroupBox8.TabIndex = 6;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Date Range";
		this.GroupBox8.Visible = false;
		this.ValidFromDate.Checked = false;
		this.ValidFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker validFromDate = this.ValidFromDate;
		location = new System.Drawing.Point(79, 16);
		validFromDate.Location = location;
		System.Windows.Forms.DateTimePicker validFromDate2 = this.ValidFromDate;
		margin = new System.Windows.Forms.Padding(2);
		validFromDate2.Margin = margin;
		this.ValidFromDate.Name = "ValidFromDate";
		System.Windows.Forms.DateTimePicker validFromDate3 = this.ValidFromDate;
		size = new System.Drawing.Size(140, 20);
		validFromDate3.Size = size;
		this.ValidFromDate.TabIndex = 0;
		this.lblto.AutoSize = true;
		System.Windows.Forms.Label label = this.lblto;
		location = new System.Drawing.Point(225, 22);
		label.Location = location;
		this.lblto.Name = "lblto";
		System.Windows.Forms.Label label2 = this.lblto;
		size = new System.Drawing.Size(20, 13);
		label2.Size = size;
		this.lblto.TabIndex = 2;
		this.lblto.Text = "To";
		this.ValidToDate.Checked = false;
		this.ValidToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker validToDate = this.ValidToDate;
		location = new System.Drawing.Point(268, 16);
		validToDate.Location = location;
		System.Windows.Forms.DateTimePicker validToDate2 = this.ValidToDate;
		margin = new System.Windows.Forms.Padding(2);
		validToDate2.Margin = margin;
		this.ValidToDate.Name = "ValidToDate";
		System.Windows.Forms.DateTimePicker validToDate3 = this.ValidToDate;
		size = new System.Drawing.Size(140, 20);
		validToDate3.Size = size;
		this.ValidToDate.TabIndex = 2;
		this.lblfrom.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblfrom;
		location = new System.Drawing.Point(13, 22);
		label3.Location = location;
		this.lblfrom.Name = "lblfrom";
		System.Windows.Forms.Label label4 = this.lblfrom;
		size = new System.Drawing.Size(30, 13);
		label4.Size = size;
		this.lblfrom.TabIndex = 0;
		this.lblfrom.Text = "From";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(473, 58);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(56, 13);
		label6.Size = size;
		this.Label5.TabIndex = 34;
		this.Label5.Text = "Card Type";
		this.Label5.Visible = false;
		System.Windows.Forms.Button button = this.btnGenerate;
		location = new System.Drawing.Point(292, 120);
		button.Location = location;
		this.btnGenerate.Name = "btnGenerate";
		System.Windows.Forms.Button button2 = this.btnGenerate;
		size = new System.Drawing.Size(122, 37);
		button2.Size = size;
		this.btnGenerate.TabIndex = 5;
		this.btnGenerate.Text = "Generate";
		this.btnGenerate.UseVisualStyleBackColor = true;
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.txtAmount);
		this.GroupBox9.Controls.Add(this.txtName);
		this.GroupBox9.Controls.Add(this.txtvalue);
		this.GroupBox9.Controls.Add(this.txtCustomerCode);
		this.GroupBox9.Controls.Add(this.Label3);
		this.GroupBox9.Controls.Add(this.Label4);
		this.GroupBox9.Controls.Add(this.Label1);
		this.GroupBox9.Controls.Add(this.txtpoints);
		this.GroupBox9.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox9;
		location = new System.Drawing.Point(6, 10);
		groupBox5.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox9;
		size = new System.Drawing.Size(419, 107);
		groupBox6.Size = size;
		this.GroupBox9.TabIndex = 3;
		this.GroupBox9.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtAmount;
		location = new System.Drawing.Point(79, 74);
		textBox.Location = location;
		this.txtAmount.MaxLength = 7;
		this.txtAmount.Name = "txtAmount";
		System.Windows.Forms.TextBox textBox2 = this.txtAmount;
		size = new System.Drawing.Size(329, 20);
		textBox2.Size = size;
		this.txtAmount.TabIndex = 5;
		this.txtAmount.Text = "0";
		this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtName.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtName;
		location = new System.Drawing.Point(225, 18);
		textBox3.Location = location;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox4 = this.txtName;
		size = new System.Drawing.Size(183, 20);
		textBox4.Size = size;
		this.txtName.TabIndex = 5;
		this.txtvalue.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtvalue;
		location = new System.Drawing.Point(268, 45);
		textBox5.Location = location;
		this.txtvalue.Name = "txtvalue";
		System.Windows.Forms.TextBox textBox6 = this.txtvalue;
		size = new System.Drawing.Size(140, 20);
		textBox6.Size = size;
		this.txtvalue.TabIndex = 5;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(6, 26);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(68, 13);
		label8.Size = size;
		this.Label3.TabIndex = 0;
		this.Label3.Text = "Customer No";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(6, 77);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(77, 13);
		label10.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = "Voucher Value";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(37, 52);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(36, 13);
		label12.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Points";
		this.txtpoints.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtpoints;
		location = new System.Drawing.Point(79, 45);
		textBox7.Location = location;
		this.txtpoints.Name = "txtpoints";
		System.Windows.Forms.TextBox textBox8 = this.txtpoints;
		size = new System.Drawing.Size(140, 20);
		textBox8.Size = size;
		this.txtpoints.TabIndex = 5;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(225, 52);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(37, 13);
		label14.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Value ";
		this.TabFilterReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabFilterReport.Controls.Add(this.TabPgCriteria);
		this.TabFilterReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabFilterReport = this.TabFilterReport;
		location = new System.Drawing.Point(3, 1);
		tabFilterReport.Location = location;
		System.Windows.Forms.TabControl tabFilterReport2 = this.TabFilterReport;
		margin = new System.Windows.Forms.Padding(0);
		tabFilterReport2.Margin = margin;
		this.TabFilterReport.Name = "TabFilterReport";
		System.Windows.Forms.TabControl tabFilterReport3 = this.TabFilterReport;
		location = new System.Drawing.Point(0, 0);
		tabFilterReport3.Padding = location;
		this.TabFilterReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabFilterReport4 = this.TabFilterReport;
		size = new System.Drawing.Size(1023, 411);
		tabFilterReport4.Size = size;
		this.TabFilterReport.TabIndex = 32;
		this.TabPgResult.Controls.Add(this.btnPrint);
		this.TabPgResult.Controls.Add(this.Label8);
		this.TabPgResult.Controls.Add(this.btnSearch);
		this.TabPgResult.Controls.Add(this.GroupBox6);
		this.TabPgResult.Controls.Add(this.txtSBatchNo);
		this.TabPgResult.Controls.Add(this.GroupBox1);
		this.TabPgResult.Controls.Add(this.grdAllRecords);
		this.TabPgResult.Controls.Add(this.UiCtrlGridBar2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1015, 385);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Record";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.btnPrint.Enabled = false;
		System.Windows.Forms.Button button3 = this.btnPrint;
		location = new System.Drawing.Point(525, 57);
		button3.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button4 = this.btnPrint;
		size = new System.Drawing.Size(89, 32);
		button4.Size = size;
		this.btnPrint.TabIndex = 38;
		this.btnPrint.Text = "Print";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.Label8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label8.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label15 = this.Label8;
		location = new System.Drawing.Point(316, 95);
		label15.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label16 = this.Label8;
		size = new System.Drawing.Size(674, 13);
		label16.Size = size;
		this.Label8.TabIndex = 37;
		this.Label8.Text = " Only 100 records will be displayed at a time, you can narrow down filter criteria if you are unable to find some record.";
		System.Windows.Forms.Button button5 = this.btnSearch;
		location = new System.Drawing.Point(525, 19);
		button5.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button6 = this.btnSearch;
		size = new System.Drawing.Size(89, 32);
		button6.Size = size;
		this.btnSearch.TabIndex = 15;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.Label7);
		this.GroupBox6.Controls.Add(this.Label6);
		this.GroupBox6.Controls.Add(this.txtMobile);
		this.GroupBox6.Controls.Add(this.txtVoucherNo);
		this.GroupBox6.Controls.Add(this.txtCustomerName);
		this.GroupBox6.Controls.Add(this.Label10);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox6;
		location = new System.Drawing.Point(11, 3);
		groupBox7.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox6;
		size = new System.Drawing.Size(255, 102);
		groupBox8.Size = size;
		this.GroupBox6.TabIndex = 14;
		this.GroupBox6.TabStop = false;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label7;
		location = new System.Drawing.Point(5, 72);
		label17.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label18 = this.Label7;
		size = new System.Drawing.Size(71, 13);
		label18.Size = size;
		this.Label7.TabIndex = 8;
		this.Label7.Text = "Customer No.";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label6;
		location = new System.Drawing.Point(5, 42);
		label19.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label20 = this.Label6;
		size = new System.Drawing.Size(82, 13);
		label20.Size = size;
		this.Label6.TabIndex = 8;
		this.Label6.Text = "Customer Name";
		System.Windows.Forms.TextBox textBox9 = this.txtMobile;
		location = new System.Drawing.Point(95, 65);
		textBox9.Location = location;
		this.txtMobile.MaxLength = 20;
		this.txtMobile.Name = "txtMobile";
		System.Windows.Forms.TextBox textBox10 = this.txtMobile;
		size = new System.Drawing.Size(154, 20);
		textBox10.Size = size;
		this.txtMobile.TabIndex = 1;
		System.Windows.Forms.TextBox textBox11 = this.txtVoucherNo;
		location = new System.Drawing.Point(95, 13);
		textBox11.Location = location;
		this.txtVoucherNo.MaxLength = 20;
		this.txtVoucherNo.Name = "txtVoucherNo";
		System.Windows.Forms.TextBox textBox12 = this.txtVoucherNo;
		size = new System.Drawing.Size(154, 20);
		textBox12.Size = size;
		this.txtVoucherNo.TabIndex = 1;
		System.Windows.Forms.TextBox textBox13 = this.txtCustomerName;
		location = new System.Drawing.Point(95, 39);
		textBox13.Location = location;
		this.txtCustomerName.MaxLength = 20;
		this.txtCustomerName.Name = "txtCustomerName";
		System.Windows.Forms.TextBox textBox14 = this.txtCustomerName;
		size = new System.Drawing.Size(154, 20);
		textBox14.Size = size;
		this.txtCustomerName.TabIndex = 1;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label10;
		location = new System.Drawing.Point(5, 16);
		label21.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label22 = this.Label10;
		size = new System.Drawing.Size(67, 13);
		label22.Size = size;
		this.Label10.TabIndex = 0;
		this.Label10.Text = "Voucher No.";
		System.Windows.Forms.TextBox textBox15 = this.txtSBatchNo;
		location = new System.Drawing.Point(766, 42);
		textBox15.Location = location;
		this.txtSBatchNo.MaxLength = 5;
		this.txtSBatchNo.Name = "txtSBatchNo";
		System.Windows.Forms.TextBox textBox16 = this.txtSBatchNo;
		size = new System.Drawing.Size(154, 20);
		textBox16.Size = size;
		this.txtSBatchNo.TabIndex = 1;
		this.txtSBatchNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtSBatchNo.Visible = false;
		this.GroupBox1.Controls.Add(this.chkGenDate);
		this.GroupBox1.Controls.Add(this.dtpTDate);
		this.GroupBox1.Controls.Add(this.dtpFDate);
		this.GroupBox1.Controls.Add(this.Label12);
		this.GroupBox1.Controls.Add(this.Label11);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(285, 13);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(234, 75);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 13;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "     Voucher Generation Date";
		this.chkGenDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkGenDate;
		location = new System.Drawing.Point(6, 0);
		checkBox.Location = location;
		this.chkGenDate.Name = "chkGenDate";
		System.Windows.Forms.CheckBox checkBox2 = this.chkGenDate;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkGenDate.TabIndex = 16;
		this.chkGenDate.UseVisualStyleBackColor = true;
		this.dtpTDate.Enabled = false;
		this.dtpTDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTDate;
		location = new System.Drawing.Point(72, 48);
		dateTimePicker.Location = location;
		this.dtpTDate.Name = "dtpTDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTDate;
		size = new System.Drawing.Size(156, 20);
		dateTimePicker2.Size = size;
		this.dtpTDate.TabIndex = 5;
		this.dtpFDate.Enabled = false;
		this.dtpFDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFDate;
		location = new System.Drawing.Point(72, 22);
		dateTimePicker3.Location = location;
		this.dtpFDate.Name = "dtpFDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFDate;
		size = new System.Drawing.Size(156, 20);
		dateTimePicker4.Size = size;
		this.dtpFDate.TabIndex = 4;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label12;
		location = new System.Drawing.Point(6, 52);
		label23.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label24 = this.Label12;
		size = new System.Drawing.Size(20, 13);
		label24.Size = size;
		this.Label12.TabIndex = 3;
		this.Label12.Text = "To";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label11;
		location = new System.Drawing.Point(6, 24);
		label25.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label26 = this.Label11;
		size = new System.Drawing.Size(30, 13);
		label26.Size = size;
		this.Label11.TabIndex = 1;
		this.Label11.Text = "From";
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		this.grdAllRecords.KeepRowSettings = true;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(8, 142);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.SettingsKey = "grdAllRecords1";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 237);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button7 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button7.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button8 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.btnNew.Visible = false;
		System.Windows.Forms.Button button9 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button9.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button10 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Visible = false;
		System.Windows.Forms.Button button11 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button11.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button12 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnLast.Visible = false;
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
		this.btnUpdate.Visible = false;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnNext.Visible = false;
		System.Windows.Forms.Button button17 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button17.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button18 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnDelete.Visible = false;
		System.Windows.Forms.Button button19 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button19.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button20 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnPrevious.Visible = false;
		System.Windows.Forms.Button button21 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button21.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button22 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		System.Windows.Forms.Button button23 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button23.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button24 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnFirst.Visible = false;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button25 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button25.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button26 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		location = new System.Drawing.Point(1, 409);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1021, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 33;
		this.txtCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.txtCustomerCode.Alternate_Card_No = null;
		this.txtCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj = this.txtCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.txtCustomerCode.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Card_Status = false;
		this.txtCustomerCode.CustomerAddress = null;
		this.txtCustomerCode.CustomerCreditLimit = 0L;
		this.txtCustomerCode.CustomerID = 0;
		this.txtCustomerCode.CustomerName = null;
		this.txtCustomerCode.CustomerTypeID = 0;
		this.txtCustomerCode.DiscountPercentage = 0.0;
		this.txtCustomerCode.EnableCustomerCardSecurity = false;
		this.txtCustomerCode.EnableSecurity = false;
		Candela.uiCtrlCustomerCode obj2 = this.txtCustomerCode;
		System.DateTime expiryDate = new System.DateTime(0L);
		obj2.ExpiryDate = expiryDate;
		this.txtCustomerCode.FilterByShopID = 0;
		this.txtCustomerCode.HaveEndDate = false;
		this.txtCustomerCode.HelpKeyPressed = false;
		this.txtCustomerCode.isCreditAllow = false;
		this.txtCustomerCode.IsHomeDelivery = false;
		this.txtCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj3 = this.txtCustomerCode;
		location = new System.Drawing.Point(79, 19);
		obj3.Location = location;
		this.txtCustomerCode.Min_PointFor_Redemption = 0;
		this.txtCustomerCode.Mobile_Network = 0;
		this.txtCustomerCode.MobilePhone = null;
		this.txtCustomerCode.Name = "txtCustomerCode";
		card_Cash_Discount = (this.txtCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Pin_Code = null;
		this.txtCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.txtCustomerCode.SelectedCustomerShopID = 0;
		this.txtCustomerCode.ShowAddCustomer = false;
		this.txtCustomerCode.ShowOnlyCreditCustomers = false;
		this.txtCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj4 = this.txtCustomerCode;
		size = new System.Drawing.Size(140, 20);
		obj4.Size = size;
		this.txtCustomerCode.TabIndex = 1;
		this.txtCustomerCode.Tag = null;
		this.txtCustomerCode.ValidateByIds = false;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(11, 111);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(996, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 5;
		this.UiCtrlGridBar2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 460);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabFilterReport);
		this.KeyPreview = true;
		this.Name = "frmCoupanPointDiscount";
		this.Text = " Generate Cash Voucher against Loyalty Points";
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.TabFilterReport.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.TabPgResult.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmCoupanPointDiscount_Load(object sender, EventArgs e)
	{
		try
		{
			Label8.Font = new Font(Label8.Font, FontStyle.Bold);
			DataTable dataTable = new DataTable();
			string strSql = "select isnull(id,0) as GiftCardId from tbldefCardType where name='Loyalty Gift Card' and code='lg'";
			dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				intGiftCardId = checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["GiftCardId"])));
			}
			else
			{
				intGiftCardId = 0;
			}
			chkGenDate.Checked = true;
			dtpTDate.Value = CBOCollectionDAL.GetServerDateTime();
			DateTimePicker dateTimePicker = dtpFDate;
			DateTime value = new DateTime(dtpFDate.Value.AddDays(-7.0).Year, dtpFDate.Value.AddDays(-7.0).Month, dtpFDate.Value.AddDays(-7.0).Day);
			dateTimePicker.Value = value;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMembershipSecurity"), "True", TextCompare: false) == 0, true, false), true, TextCompare: false))
			{
				txtCustomerCode.EnableSecurity = true;
			}
			else
			{
				txtCustomerCode.EnableSecurity = false;
			}
			txtCustomerCode.ApplyCustomerTypeSecurity = true;
			GetAllRecords();
			FillCombos();
			ReSetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCustomer_GetCustomer(uiCtrlCustomerCode sender)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlCustomerCode1_KeyDown(object sender, KeyEventArgs e)
	{
		if (!((e.KeyCode != Keys.Tab) & (e.KeyCode != Keys.Return) & (e.KeyCode != Keys.Add)))
		{
			txtCustomerCode.txtCustomerCode_Validating(RuntimeHelpers.GetObjectValue(sender), null);
			if (txtCustomerCode.CustomerID != 0)
			{
				txtAmount.Text = "0";
				FetchCustomerPointsFromServer();
			}
			else
			{
				ReSetControls();
			}
		}
	}

	public void FetchCustomerPointsFromServer(bool isShowError = false)
	{
		string empty = string.Empty;
		DataTable dataTable = new DataTable();
		try
		{
			empty = " SELECT     SUM(ISNULL(TBLPOINTSEARN.earned_points, 0)) - ISNULL(POINTRED.REDEEMED_POINTS, 0) AS POINTS_AVAILABLE,  (SUM(ISNULL(TBLPOINTSEARN.earned_points, 0)) - ISNULL(POINTRED.REDEEMED_POINTS, 0))*isnull(tblDefGroupPolicy.One_point_equal,0) AS VALUE_AVAILABLE,  TBLPOINTSEARN.Member_Id, tblDefGroupPolicy.One_point_equal  FROM         tblMemberPointsEarnings AS TBLPOINTSEARN INNER JOIN  tblMemberInfo ON TBLPOINTSEARN.Member_Id = tblMemberInfo.member_id AND   TBLPOINTSEARN.Member_Shop_Id = tblMemberInfo.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id INNER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id LEFT OUTER JOIN  (SELECT     SUM(ISNULL(Redeemed_points, 0)) AS REDEEMED_POINTS, SUM(ISNULL(Redeemed_points_value, 0)) AS REDEEMED_VAL, member_id,  Member_Shop_Id FROM          tblMemberPointsRedeemed AS TBLPOINTSREDEEM  GROUP BY member_id, Member_Shop_Id) AS POINTRED ON TBLPOINTSEARN.Member_Id = POINTRED.member_id AND  TBLPOINTSEARN.Member_Shop_Id = POINTRED.Member_Shop_Id  WHERE     (TBLPOINTSEARN.Member_Id = " + Conversions.ToString(txtCustomerCode.CustomerID) + ") AND (TBLPOINTSEARN.Member_Shop_Id = " + Conversions.ToString(txtCustomerCode.SelectedCustomerShopID) + " )  GROUP BY TBLPOINTSEARN.Member_Id, POINTRED.REDEEMED_POINTS, POINTRED.REDEEMED_VAL, tblDefGroupPolicy.One_point_equal";
			if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop | (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0))
			{
				dataTable = new DALReports().GetDataTable(empty);
			}
			else
			{
				Service service = new Service();
				dataTable = service.GetCustomerPoints(empty);
			}
			if (dataTable.Rows.Count <= 0)
			{
				txtpoints.Text = "0";
				txtvalue.Text = "0";
				return;
			}
			if (Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["POINTS_AVAILABLE"])) < 0)
			{
				txtpoints.Text = "0";
			}
			else
			{
				txtpoints.Text = Conversions.ToString(Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["POINTS_AVAILABLE"])));
			}
			if (decimal.Compare(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["VALUE_AVAILABLE"])), 0m) < 0)
			{
				txtvalue.Text = "0";
			}
			else
			{
				txtvalue.Text = Conversions.ToString(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["VALUE_AVAILABLE"])));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error While connecting to Server, either provided server connection is wrong or server/client or both are not connected with WAN", "Connection problem", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0)
			{
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[12].Visible = false;
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[3].Visible = false;
				grdAllRecords.RootTable.Columns[1].Width = 150;
				grdAllRecords.RootTable.Columns[2].Width = 150;
				grdAllRecords.RootTable.Columns[3].Width = 150;
				grdAllRecords.RootTable.Columns[4].Width = 100;
				grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', gintAmountRound)));
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].Width = 150;
				grdAllRecords.RootTable.Columns[6].Width = 60;
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].Width = 100;
				grdAllRecords.RootTable.Columns[8].Width = 250;
				grdAllRecords.RootTable.Columns[9].Width = 100;
				grdAllRecords.RootTable.Columns[9].EditType = EditType.CheckBox;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdSearch", grdAllRecords);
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
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
			}
			if (mobjControlList["btnGenerate"] == null)
			{
				btnGenerate.Enabled = false;
			}
			btnUpdate.Enabled = false;
			if (Mode == global::Utility.Utility.EnumDataMode.Edit && mobjControlList["btnUpdate"] != null)
			{
				btnUpdate.Enabled = true;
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
		DataTable cardType = new GiftCardGenerationDAL().GetCardType();
		DataRow dataRow = cardType.NewRow();
		dataRow["ID"] = 0;
		dataRow["Name"] = ModUtlVariables.gstrComboZeroIndexString;
		cardType.Rows.InsertAt(dataRow, 0);
		cboCardType.DisplayMember = "Name";
		cboCardType.ValueMember = "ID";
		cboCardType.DataSource = cardType;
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
			DataTable offlineTills = new RegisterNewClientDAL().GetOfflineTills(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			decimal d = decimal.Divide(Convert.ToDecimal(txtvalue.Text), Convert.ToDecimal(txtpoints.Text));
			d = decimal.Divide(Convert.ToDecimal(txtAmount.Text), d);
			int batch_No = ((!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop) ? new GiftCardGenerationDAL().GetBatchNo() : 0);
			mobjModel = new List<GiftCardGeneration>();
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)GridEX1.DataSource;
			if (dataTable == null || dataTable.Rows.Count <= 0)
			{
				return;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				GiftCardGeneration giftCardGeneration = new GiftCardGeneration();
				giftCardGeneration.Batch_No = batch_No;
				giftCardGeneration.CardNo = Conversions.ToInteger(row["CardNo."]);
				giftCardGeneration.MemberName = txtCustomerCode.CustomerName;
				giftCardGeneration.PhoneMobile = txtCustomerCode.txtCustomerCode.Text;
				giftCardGeneration.Shop_Id = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				giftCardGeneration.Curr_Loc = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				giftCardGeneration.Card_Type_id = Conversions.ToInteger(cboCardType.SelectedValue);
				giftCardGeneration.No_of_gift_card = 1;
				giftCardGeneration.is_Fixed_den = Conversions.ToBoolean(row["IsFixedDeno"]);
				giftCardGeneration.Amount = Conversions.ToDecimal(row["Amount"]);
				giftCardGeneration.Ref_no = "Generated By Loyalty Points";
				giftCardGeneration.created_by = ModUtlVariables.gObjUserInfo.UserID;
				giftCardGeneration.GiftCardNO = Conversions.ToString(row["GiftCardNO."]);
				giftCardGeneration.dtOfflinetill = offlineTills;
				Model.PointsRedemption pointsRedemption = new Model.PointsRedemption();
				pointsRedemption.Member_Id = txtCustomerCode.CustomerID;
				pointsRedemption.Member_Shop_Id = txtCustomerCode.SelectedCustomerShopID;
				pointsRedemption.Sale_Id = 0;
				pointsRedemption.RedeemedPoints = Convert.ToInt32(d);
				pointsRedemption.RedeemedValue = Convert.ToDecimal(txtAmount.Text);
				pointsRedemption.RedemptionDateTime = Conversions.ToDate(Strings.Format(DateAndTime.Now, "yyyy/MM/dd hh:m:ss tt"));
				pointsRedemption.Shop_Id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				giftCardGeneration.MemberPointsRedeemed = pointsRedemption;
				mobjModel.Add(giftCardGeneration);
			}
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
			string text = string.Empty;
			string text2 = string.Empty;
			if (chkGenDate.Checked)
			{
				text2 = " And Card_Gen_Date between '" + dtpFDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and  '" + dtpTDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSBatchNo.Text, string.Empty, TextCompare: false) != 0)
			{
				text2 = text2 + " and Batch_no=" + txtSBatchNo.Text + " ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtVoucherNo.Text, string.Empty, TextCompare: false) != 0)
			{
				if (txtVoucherNo.Text.Length < 3)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("voucher no must contain atleast 3 characters");
					return;
				}
				text = text + " and [Voucher No.] like '%" + txtVoucherNo.Text.ToString().Replace("'", "''") + "%' ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerName.Text, string.Empty, TextCompare: false) != 0)
			{
				if (txtCustomerName.Text.Length < 3)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Customer Name must contain atleast 3 characters");
					return;
				}
				text2 = text2 + " and MemberName like '%" + txtCustomerName.Text.Replace("'", "''") + "%' ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobile.Text, string.Empty, TextCompare: false) != 0)
			{
				text2 = text2 + " and [PhoneMobile] like '%" + txtMobile.Text.Replace("'", "''") + "%' ";
			}
			text2 = text2 + " and tbldefCards.Ref_no='Generated By Loyalty Points' and tbldefCards.Shop_id=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DataTable allForLoyaltyPoints = new GiftCardGenerationDAL().GetAllForLoyaltyPoints(text2, text);
			grdAllRecords.DataSource = allForLoyaltyPoints;
			if (allForLoyaltyPoints.Rows.Count > 0)
			{
				int num = Conversions.ToInteger(allForLoyaltyPoints.Rows[0]["totalRows"]);
				if (num > 100)
				{
					Label8.Text = " Only 100 records of " + num + " will be displayed at a time, you can narrow down filter criteria if you are unable to find some record.";
				}
				else
				{
					Label8.Text = " Only 100 records will be displayed at a time, you can narrow down filter criteria if you are unable to find some record.";
				}
			}
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings("Records");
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

	private void GenerateBulkInfo()
	{
		string text = "";
		string text2 = "";
		checked
		{
			try
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()], "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
				{
					text = filterDataFromDataTable[0][23].ToString();
				}
				DataTable cardType = new GiftCardGenerationDAL().GetCardType();
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(cardType, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ID=", cboCardType.SelectedValue), "")));
				if (filterDataFromDataTable2 != null && filterDataFromDataTable2.Count != 0)
				{
					text2 = filterDataFromDataTable2[0][2].ToString();
				}
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add(new DataColumn("SrNo.", typeof(int)));
				dataTable.Columns.Add(new DataColumn("BatchNo.", typeof(int)));
				dataTable.Columns.Add(new DataColumn("GiftCardNo.", typeof(string)));
				dataTable.Columns.Add(new DataColumn("CardNo.", typeof(int)));
				dataTable.Columns.Add(new DataColumn("CardType", typeof(string)));
				dataTable.Columns.Add(new DataColumn("CardTypeID", typeof(int)));
				dataTable.Columns.Add(new DataColumn("ShopName", typeof(string)));
				dataTable.Columns.Add(new DataColumn("ShopID", typeof(int)));
				dataTable.Columns.Add(new DataColumn("IsFixedDeno", typeof(bool)));
				dataTable.Columns.Add(new DataColumn("Amount", typeof(decimal)));
				dataTable.Columns.Add(new DataColumn("ReferenceNo.", typeof(string)));
				int num = (int)Math.Round(Conversion.Val(1) - 1.0);
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					int num5;
					try
					{
						if (ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
						{
							Service service = new Service();
							num5 = service.NextGiftCardNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
						}
						else
						{
							num5 = new GiftCardGenerationDAL().GetNextCardNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						throw ex2;
					}
					DataRow dataRow = dataTable.NewRow();
					dataRow["SrNo."] = num2 + 1;
					dataRow["BatchNo."] = 0;
					string text3 = Conversions.ToString(num5 + num2);
					text3 = text3.PadLeft(6, '0');
					dataRow["GiftCardNO."] = text + "-" + text3 + "-" + text2;
					dataRow["CardNo."] = num5 + num2;
					dataRow["CardType"] = cboCardType.Text;
					dataRow["CardTypeID"] = RuntimeHelpers.GetObjectValue(cboCardType.SelectedValue);
					dataRow["ShopName"] = ModUtlVariables.gObjUserInfo.ShopInfo.ShopName;
					dataRow["ShopID"] = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					dataRow["IsFixedDeno"] = true;
					dataRow["Amount"] = txtAmount.Text;
					dataRow["ReferenceNo."] = "Generated by Loyalty points";
					dataTable.Rows.Add(dataRow);
					num2++;
				}
				if (dataTable.Rows.Count > 0)
				{
					GridEX1.DataSource = dataTable;
					GridEX1.RetrieveStructure();
					ApplyGridSettings();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (txtCustomerCode.CustomerID == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
				txtCustomerCode.txtCustomerCode.Focus();
				return false;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtvalue.Text, "0", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtvalue.Text, "", TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowValidationMessage("No points are available to be redeemed");
				txtvalue.Focus();
				return false;
			}
			if (DateTime.Compare(ValidFromDate.Value.Date, ValidToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgToDateLessEqlFromDateDiscount"));
				ValidFromDate.Focus();
				return false;
			}
			if (decimal.Compare(Convert.ToDecimal(txtAmount.Text), 0m) <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDiscLimit"));
				txtAmount.Focus();
				return false;
			}
			if (decimal.Compare(Convert.ToDecimal(txtAmount.Text), Convert.ToDecimal(txtvalue.Text)) > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Discount Limit must not be greater than value");
				txtAmount.Focus();
				return false;
			}
			if (cboCardType.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgGftCardType"));
				cboCardType.Focus();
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
		try
		{
			txtCustomerCode.txtCustomerCode.Text = "";
			btnGenerate.Enabled = true;
			ValidFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			ValidToDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(1);
			txtCustomerCode.txtCustomerCode.Text = "";
			txtAmount.Text = Conversions.ToString(0);
			txtCustomerCode.txtCustomerCode.Text = "";
			txtpoints.Text = "";
			txtvalue.Text = "";
			GridEX1.DataSource = null;
			txtName.Text = "";
			cboCardType.SelectedValue = intGiftCardId;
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

	private void btnGenerate_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure you want to generate the voucher(s)?", MessageBoxDefaultButton.Button1);
			}
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			GenerateBulkInfo();
			FillModel();
			if (new GiftCardGenerationDAL().AddBulkCardInfo(mobjModel))
			{
				DataRow dataRow = new DALReports().ReturnDataRow("select isnull(ExpireAfterDays,0) From tbldefCardType where id=(select card_type_id from tbldefCards where id=" + mobjModel[0].ids.Split('_')[1] + ")");
				DateTime expirydate = DateTime.Now.AddDays(Conversions.ToDouble(dataRow[0]));
				DataTable tenderDtl = null;
				if (new GiftCardGenerationDAL().SaleGiftCard(Conversions.ToInteger(mobjModel[0].ids.Split('_')[1]), mobjModel[0].CardNo, Conversions.ToDecimal(txtAmount.Text), Convert.ToDecimal(txtAmount.Text), 0m, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.POSCode, tenderDtl, ModUtlVariables.gObjUserInfo.POSCode, Conversions.ToInteger(dataRow[0]), ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop))
				{
					GetAllRecords();
					FillModelForPrinting(expirydate);
				}
				ReSetControls();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (ex2.Message.Contains("IX_CouponMaster"))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateCoupon"));
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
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
			ProjectData.ClearProjectError();
		}
	}

	private void txtCustomerCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (!((e.KeyCode != Keys.Tab) & (e.KeyCode != Keys.Return) & (e.KeyCode != Keys.Add)))
		{
			txtCustomerCode.txtCustomerCode_Validating(RuntimeHelpers.GetObjectValue(sender), null);
			if (txtCustomerCode.CustomerID != 0)
			{
				FetchCustomerPointsFromServer();
				txtAmount.Text = "0";
				txtName.Text = txtCustomerCode.CustomerName;
			}
			else
			{
				txtCustomerCode.txtCustomerCode.Text = "";
				txtpoints.Text = "";
				txtvalue.Text = "";
				txtAmount.Text = "0";
				txtName.Text = "";
			}
		}
	}

	private void txtAmount_TextChanged(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric(txtAmount.Text))
		{
			txtAmount.Text = "0";
		}
	}

	public bool FillModelForPrinting(DateTime expirydate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		try
		{
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			DALReports dALReports = new DALReports();
			string strSql = " if exists (select * from sys.tables where name = 'tblRptCoupons') Delete from tblRptCoupons where PosCode = '" + ModUtlVariables.gObjUserInfo.POSCode + "' ";
			dALReports.ExecuteQuery(strSql);
			BarcodeProfessional barcodeProfessional = new BarcodeProfessional();
			barcodeProfessional.Symbology = Symbology.Code128;
			barcodeProfessional.Extended = true;
			barcodeProfessional.AddChecksum = false;
			barcodeProfessional.BarHeight = 0.4000000059604645;
			bool flag = true;
			barcodeProfessional.Code = mobjModel[0].GiftCardNO;
			barcodeProfessional.DisplayCode = false;
			byte[] barcodeImage = barcodeProfessional.GetBarcodeImage(ImageFormat.Png);
			SqlParameter[] commandParameters = new SqlParameter[1]
			{
				new SqlParameter("@binaryValue", SqlDbType.VarBinary)
				{
					Value = barcodeImage
				}
			};
			string commandText = " Insert Into tblRptCoupons(CouponNo,ValidFrom,ValidTo,IsSameDiscount,PosCode,barcode,Amount) Values('" + mobjModel[0].GiftCardNO + "','" + DateTime.Now.ToString("yyyy-MM-dd") + "','" + expirydate.ToString("yyyy-MM-dd") + "', '" + Conversions.ToString(flag) + "', '" + ModUtlVariables.gObjUserInfo.POSCode + "', (@binaryValue),'" + txtAmount.Text + "') ";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, commandParameters, ref RecrodAffected);
			sqlTransaction.Commit();
			PrintReport();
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
			sqlConnection.Close();
		}
		bool result = default(bool);
		return result;
	}

	public bool FillModelForPrintingUsingButton(DateTime expirydate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		try
		{
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			DALReports dALReports = new DALReports();
			string strSql = " if exists (select * from sys.tables where name = 'tblRptCoupons') Delete from tblRptCoupons where PosCode = '" + ModUtlVariables.gObjUserInfo.POSCode + "' ";
			dALReports.ExecuteQuery(strSql);
			BarcodeProfessional barcodeProfessional = new BarcodeProfessional();
			barcodeProfessional.Symbology = Symbology.Code128;
			barcodeProfessional.Extended = true;
			barcodeProfessional.AddChecksum = false;
			barcodeProfessional.BarHeight = 0.4000000059604645;
			bool flag = true;
			barcodeProfessional.Code = grdAllRecords.GetValue(1).ToString();
			barcodeProfessional.DisplayCode = false;
			byte[] barcodeImage = barcodeProfessional.GetBarcodeImage(ImageFormat.Png);
			SqlParameter[] commandParameters = new SqlParameter[1]
			{
				new SqlParameter("@binaryValue", SqlDbType.VarBinary)
				{
					Value = barcodeImage
				}
			};
			string commandText = " Insert Into tblRptCoupons(CouponNo,ValidFrom,ValidTo,IsSameDiscount,PosCode,barcode,Amount) Values('" + grdAllRecords.GetValue(1).ToString() + "','" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(5))).ToString("yyyy-MM-dd") + "','" + expirydate.ToString("yyyy-MM-dd") + "', '" + Conversions.ToString(flag) + "', '" + ModUtlVariables.gObjUserInfo.POSCode + "', (@binaryValue),'" + Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(4))), gintAmountRound)) + "') ";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, commandParameters, ref RecrodAffected);
			sqlTransaction.Commit();
			PrintReport();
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
			sqlConnection.Close();
		}
		bool result = default(bool);
		return result;
	}

	private void PrintReport()
	{
		try
		{
			FunAddReportPramaters();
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

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Customer Reports\\LoyaltygiftCard.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyTermsAndConditions", global::Utility.Utility.GetSystemConfigurationValue("Coupon_Terms_Conditions"));
			hashtable.Add("@PosCode", ModUtlVariables.gObjUserInfo.POSCode);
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
			throw ex2;
		}
	}

	private void frmCoupanPointDiscount_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				EventArgs e2 = new EventArgs();
				btnExit_Click(btnExit, e2);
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

	private void btnSearch_Click(object sender, EventArgs e)
	{
		if (chkGenDate.Checked && DateTime.Compare(dtpFDate.Value.Date, dtpTDate.Value.Date) > 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
		}
		else
		{
			GetAllRecords();
		}
	}

	private void chkGenDate_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkGenDate.Checked)
			{
				dtpFDate.Enabled = true;
				dtpTDate.Enabled = true;
			}
			else
			{
				dtpFDate.Enabled = false;
				dtpTDate.Enabled = false;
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
			btnPrint.Enabled = false;
			if (grdAllRecords.GetRow() != null && grdAllRecords.RowCount != 0)
			{
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					btnPrint.Enabled = true;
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

	private void btnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
			DataRow dataRow = new DALReports().ReturnDataRow("select isnull(ExpireAfterDays,0) From tbldefCardType where id=(select card_type_id from tbldefCards where id=" + Conversions.ToString(intPkId) + ")");
			DateTime expirydate = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(5))).AddDays(Conversions.ToDouble(dataRow[0]));
			FillModelForPrintingUsingButton(expirydate);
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
