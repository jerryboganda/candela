using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMemberSaleWithPointDetailReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		CardNum,
		CustomerName,
		POS,
		ShopName,
		SaleDate,
		SaleTime,
		Invoice,
		Quantity,
		Sales,
		Discount,
		CustDiscount,
		MktDiscount,
		AdjDiscount,
		Cash,
		Card,
		Comments,
		EarnedPoints,
		PromoPoints,
		BonusPoints,
		earnedPointsValue,
		RedeemdPoints,
		RedeemdPointsValue,
		NetPoints,
		NetSales,
		TotalPoints,
		TotalValues,
		memberID,
		shopID,
		OnePointequal
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("txtInvoiceTo")]
	private TextBox _txtInvoiceTo;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chkCustomerDiscount")]
	private CheckBox _chkCustomerDiscount;

	[AccessedThroughProperty("chkComments")]
	private CheckBox _chkComments;

	[AccessedThroughProperty("chkDiscount")]
	private CheckBox _chkDiscount;

	[AccessedThroughProperty("chkAdjDiscount")]
	private CheckBox _chkAdjDiscount;

	[AccessedThroughProperty("chkMktDiscount")]
	private CheckBox _chkMktDiscount;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtInvoiceFrom")]
	private TextBox _txtInvoiceFrom;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbCustomerType")]
	private ComboBox _cmbCustomerType;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("cboPOS")]
	private ComboBox _cboPOS;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("optSalesReturn")]
	private RadioButton _optSalesReturn;

	[AccessedThroughProperty("optReturn")]
	private RadioButton _optReturn;

	[AccessedThroughProperty("optSales")]
	private RadioButton _optSales;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("txtCustomerCode")]
	private uiCtrlCustomerCode _txtCustomerCode;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("chkCashCard")]
	private CheckBox _chkCashCard;

	[AccessedThroughProperty("chkCustCredit")]
	private CheckBox _chkCustCredit;

	[AccessedThroughProperty("chkCreditCard")]
	private CheckBox _chkCreditCard;

	[AccessedThroughProperty("chkCash")]
	private CheckBox _chkCash;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("TabShopSalesReport")]
	private TabControl _TabShopSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("chkOptimize")]
	private CheckBox _chkOptimize;

	[AccessedThroughProperty("btnprint")]
	private Button _btnprint;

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

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	private NameValueCollection mobjControlList;

	private string strQry;

	private int intColCount;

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

	internal virtual DateTimePicker dtpToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDate = value;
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

	internal virtual DateTimePicker dtpFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromDate = value;
		}
	}

	internal virtual TextBox txtInvoiceTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceTo = value;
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

	internal virtual CheckBox chkCustomerDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCustomerDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkCustomerDiscount_CheckedChanged;
			if (_chkCustomerDiscount != null)
			{
				_chkCustomerDiscount.CheckedChanged -= value2;
			}
			_chkCustomerDiscount = value;
			if (_chkCustomerDiscount != null)
			{
				_chkCustomerDiscount.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkComments_CheckedChanged;
			if (_chkComments != null)
			{
				_chkComments.CheckedChanged -= value2;
			}
			_chkComments = value;
			if (_chkComments != null)
			{
				_chkComments.CheckedChanged += value2;
			}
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
			EventHandler value2 = chkDiscount_CheckedChanged;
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

	internal virtual CheckBox chkAdjDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAdjDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAdjDiscount_CheckedChanged;
			if (_chkAdjDiscount != null)
			{
				_chkAdjDiscount.CheckedChanged -= value2;
			}
			_chkAdjDiscount = value;
			if (_chkAdjDiscount != null)
			{
				_chkAdjDiscount.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkMktDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMktDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkMktDiscount_CheckedChanged;
			if (_chkMktDiscount != null)
			{
				_chkMktDiscount.CheckedChanged -= value2;
			}
			_chkMktDiscount = value;
			if (_chkMktDiscount != null)
			{
				_chkMktDiscount.CheckedChanged += value2;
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

	internal virtual TextBox txtInvoiceFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceFrom = value;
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

	internal virtual ComboBox cmbCustomerType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCustomerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCustomerType = value;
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
			_cboPOS = value;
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

	internal virtual RadioButton optSalesReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSalesReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSalesReturn = value;
		}
	}

	internal virtual RadioButton optReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _optReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optReturn = value;
		}
	}

	internal virtual RadioButton optSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSales = value;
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
			_txtCustomerCode = value;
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

	internal virtual CheckBox chkCashCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCashCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCashCard = value;
		}
	}

	internal virtual CheckBox chkCustCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCustCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCustCredit = value;
		}
	}

	internal virtual CheckBox chkCreditCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCreditCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCreditCard = value;
		}
	}

	internal virtual CheckBox chkCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCash = value;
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

	internal virtual TabControl TabShopSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShopSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabShopSalesReport = value;
		}
	}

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

	internal virtual Button btnGenerateReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click -= value2;
			}
			_btnGenerateReport = value;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click += value2;
			}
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
			RowLoadEventHandler value2 = grdAllRecords_LoadingRow;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LoadingRow -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LoadingRow += value2;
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

	internal virtual CheckBox chkOptimize
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOptimize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkOptimize = value;
		}
	}

	internal virtual Button btnprint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnprint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnprint = value;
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

	public frmMemberSaleWithPointDetailReport()
	{
		base.KeyDown += frmMemberSaleWithPointDetailReport_KeyDown;
		base.Load += frmMemberSaleWithPointDetailReport_Load;
		__ENCAddToList(this);
		strQry = string.Empty;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmMemberSaleWithPointDetailReport));
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.txtInvoiceTo = new System.Windows.Forms.TextBox();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.chkCustomerDiscount = new System.Windows.Forms.CheckBox();
		this.chkComments = new System.Windows.Forms.CheckBox();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.chkAdjDiscount = new System.Windows.Forms.CheckBox();
		this.chkMktDiscount = new System.Windows.Forms.CheckBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtInvoiceFrom = new System.Windows.Forms.TextBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbCustomerType = new System.Windows.Forms.ComboBox();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.cboPOS = new System.Windows.Forms.ComboBox();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.optSalesReturn = new System.Windows.Forms.RadioButton();
		this.optReturn = new System.Windows.Forms.RadioButton();
		this.optSales = new System.Windows.Forms.RadioButton();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.txtCustomerCode = new Candela.uiCtrlCustomerCode();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkCashCard = new System.Windows.Forms.CheckBox();
		this.chkCustCredit = new System.Windows.Forms.CheckBox();
		this.chkCreditCard = new System.Windows.Forms.CheckBox();
		this.chkCash = new System.Windows.Forms.CheckBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.TabShopSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.lstShopInfo = new Candela.uiListControl();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.chkOptimize = new System.Windows.Forms.CheckBox();
		this.btnprint = new System.Windows.Forms.Button();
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
		this.GroupBox4.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.TabShopSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		System.Drawing.Point location = new System.Drawing.Point(4, 17);
		groupBox.Location = location;
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(2);
		groupBox2.Margin = margin;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		margin = new System.Windows.Forms.Padding(2);
		groupBox3.Padding = margin;
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		System.Drawing.Size size = new System.Drawing.Size(290, 45);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(163, 17);
		dateTimePicker.Location = location;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		margin = new System.Windows.Forms.Padding(2);
		dateTimePicker2.Margin = margin;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		size = new System.Drawing.Size(123, 20);
		dateTimePicker3.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(143, 16);
		label.Location = location;
		System.Windows.Forms.Label label2 = this.Label1;
		margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Margin = margin;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label3 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label3.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		location = new System.Drawing.Point(4, 16);
		dateTimePicker4.Location = location;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFromDate;
		margin = new System.Windows.Forms.Padding(2);
		dateTimePicker5.Margin = margin;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFromDate;
		size = new System.Drawing.Size(120, 20);
		dateTimePicker6.Size = size;
		this.dtpFromDate.TabIndex = 0;
		System.Windows.Forms.TextBox textBox = this.txtInvoiceTo;
		location = new System.Drawing.Point(138, 16);
		textBox.Location = location;
		System.Windows.Forms.TextBox textBox2 = this.txtInvoiceTo;
		margin = new System.Windows.Forms.Padding(2);
		textBox2.Margin = margin;
		this.txtInvoiceTo.Name = "txtInvoiceTo";
		System.Windows.Forms.TextBox textBox3 = this.txtInvoiceTo;
		size = new System.Drawing.Size(118, 20);
		textBox3.Size = size;
		this.txtInvoiceTo.TabIndex = 1;
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		margin = new System.Windows.Forms.Padding(2);
		tabPgResult2.Margin = margin;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult3 = this.TabPgResult;
		size = new System.Drawing.Size(1012, 465);
		tabPgResult3.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.chkCustomerDiscount);
		this.GroupBox2.Controls.Add(this.chkComments);
		this.GroupBox2.Controls.Add(this.chkDiscount);
		this.GroupBox2.Controls.Add(this.chkAdjDiscount);
		this.GroupBox2.Controls.Add(this.chkMktDiscount);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(2, 2);
		groupBox5.Location = location;
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(2);
		groupBox6.Margin = margin;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(2);
		groupBox7.Padding = margin;
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(1008, 461);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(204, 24);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(803, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 14;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 60);
		gridEX.Location = location;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		margin = new System.Windows.Forms.Padding(2);
		gridEX2.Margin = margin;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		size = new System.Drawing.Size(1005, 397);
		gridEX3.Size = size;
		this.grdAllRecords.TabIndex = 13;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.CheckBox checkBox = this.chkCustomerDiscount;
		location = new System.Drawing.Point(74, 35);
		checkBox.Location = location;
		System.Windows.Forms.CheckBox checkBox2 = this.chkCustomerDiscount;
		margin = new System.Windows.Forms.Padding(2);
		checkBox2.Margin = margin;
		this.chkCustomerDiscount.Name = "chkCustomerDiscount";
		System.Windows.Forms.CheckBox checkBox3 = this.chkCustomerDiscount;
		size = new System.Drawing.Size(65, 18);
		checkBox3.Size = size;
		this.chkCustomerDiscount.TabIndex = 3;
		this.chkCustomerDiscount.Text = "Cust Dis";
		this.chkCustomerDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox4 = this.chkComments;
		location = new System.Drawing.Point(143, 12);
		checkBox4.Location = location;
		System.Windows.Forms.CheckBox checkBox5 = this.chkComments;
		margin = new System.Windows.Forms.Padding(2);
		checkBox5.Margin = margin;
		this.chkComments.Name = "chkComments";
		System.Windows.Forms.CheckBox checkBox6 = this.chkComments;
		size = new System.Drawing.Size(56, 15);
		checkBox6.Size = size;
		this.chkComments.TabIndex = 11;
		this.chkComments.Text = "Show Comments";
		this.chkComments.UseVisualStyleBackColor = true;
		this.chkComments.Visible = false;
		System.Windows.Forms.CheckBox checkBox7 = this.chkDiscount;
		location = new System.Drawing.Point(74, 13);
		checkBox7.Location = location;
		System.Windows.Forms.CheckBox checkBox8 = this.chkDiscount;
		margin = new System.Windows.Forms.Padding(2);
		checkBox8.Margin = margin;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox9 = this.chkDiscount;
		size = new System.Drawing.Size(50, 17);
		checkBox9.Size = size;
		this.chkDiscount.TabIndex = 2;
		this.chkDiscount.Text = "Dis";
		this.chkDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox10 = this.chkAdjDiscount;
		location = new System.Drawing.Point(4, 35);
		checkBox10.Location = location;
		System.Windows.Forms.CheckBox checkBox11 = this.chkAdjDiscount;
		margin = new System.Windows.Forms.Padding(2);
		checkBox11.Margin = margin;
		this.chkAdjDiscount.Name = "chkAdjDiscount";
		System.Windows.Forms.CheckBox checkBox12 = this.chkAdjDiscount;
		size = new System.Drawing.Size(64, 18);
		checkBox12.Size = size;
		this.chkAdjDiscount.TabIndex = 1;
		this.chkAdjDiscount.Text = "Adj Dis";
		this.chkAdjDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkMktDiscount;
		location = new System.Drawing.Point(4, 13);
		checkBox13.Location = location;
		System.Windows.Forms.CheckBox checkBox14 = this.chkMktDiscount;
		margin = new System.Windows.Forms.Padding(2);
		checkBox14.Margin = margin;
		this.chkMktDiscount.Name = "chkMktDiscount";
		System.Windows.Forms.CheckBox checkBox15 = this.chkMktDiscount;
		size = new System.Drawing.Size(62, 18);
		checkBox15.Size = size;
		this.chkMktDiscount.TabIndex = 0;
		this.chkMktDiscount.Text = "Mkt Dis";
		this.chkMktDiscount.UseVisualStyleBackColor = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label4 = this.Label3;
		location = new System.Drawing.Point(0, 2);
		label4.Location = location;
		System.Windows.Forms.Label label5 = this.Label3;
		margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Margin = margin;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(1016, 27);
		label6.Size = size;
		this.Label3.TabIndex = 9;
		this.Label3.Text = "Member Sales Report with Points";
		System.Windows.Forms.TextBox textBox4 = this.txtInvoiceFrom;
		location = new System.Drawing.Point(5, 16);
		textBox4.Location = location;
		System.Windows.Forms.TextBox textBox5 = this.txtInvoiceFrom;
		margin = new System.Windows.Forms.Padding(2);
		textBox5.Margin = margin;
		this.txtInvoiceFrom.Name = "txtInvoiceFrom";
		System.Windows.Forms.TextBox textBox6 = this.txtInvoiceFrom;
		size = new System.Drawing.Size(112, 20);
		textBox6.Size = size;
		this.txtInvoiceFrom.TabIndex = 0;
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(0, 1);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel2;
		margin = new System.Windows.Forms.Padding(2);
		panel2.Margin = margin;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel3 = this.Panel2;
		size = new System.Drawing.Size(1021, 29);
		panel3.Size = size;
		this.Panel2.TabIndex = 17;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(121, 16);
		label7.Location = location;
		System.Windows.Forms.Label label8 = this.Label2;
		margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label8.Margin = margin;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label9 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label9.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "_";
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox1);
		this.GroupBox3.Controls.Add(this.GroupBox10);
		this.GroupBox3.Controls.Add(this.GroupBox12);
		this.GroupBox3.Controls.Add(this.GroupBox9);
		this.GroupBox3.Controls.Add(this.GroupBox6);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(4, 5);
		groupBox9.Location = location;
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		margin = new System.Windows.Forms.Padding(2);
		groupBox10.Margin = margin;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		margin = new System.Windows.Forms.Padding(2);
		groupBox11.Padding = margin;
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(747, 454);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox1.Controls.Add(this.cmbCustomerType);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox1;
		location = new System.Drawing.Point(8, 129);
		groupBox13.Location = location;
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(2);
		groupBox14.Margin = margin;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(2);
		groupBox15.Padding = margin;
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox1;
		size = new System.Drawing.Size(286, 47);
		groupBox16.Size = size;
		this.GroupBox1.TabIndex = 6;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Card Type";
		this.cmbCustomerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCustomerType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCustomerType;
		location = new System.Drawing.Point(4, 18);
		comboBox.Location = location;
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCustomerType;
		margin = new System.Windows.Forms.Padding(2);
		comboBox2.Margin = margin;
		this.cmbCustomerType.Name = "cmbCustomerType";
		System.Windows.Forms.ComboBox comboBox3 = this.cmbCustomerType;
		size = new System.Drawing.Size(278, 21);
		comboBox3.Size = size;
		this.cmbCustomerType.TabIndex = 5;
		this.GroupBox10.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox10.Controls.Add(this.cboPOS);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox10;
		location = new System.Drawing.Point(9, 238);
		groupBox17.Location = location;
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox10;
		margin = new System.Windows.Forms.Padding(2);
		groupBox18.Margin = margin;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox10;
		margin = new System.Windows.Forms.Padding(2);
		groupBox19.Padding = margin;
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox10;
		size = new System.Drawing.Size(289, 35);
		groupBox20.Size = size;
		this.GroupBox10.TabIndex = 4;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "POS";
		this.GroupBox10.Visible = false;
		this.cboPOS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox4 = this.cboPOS;
		location = new System.Drawing.Point(5, 13);
		comboBox4.Location = location;
		System.Windows.Forms.ComboBox comboBox5 = this.cboPOS;
		margin = new System.Windows.Forms.Padding(2);
		comboBox5.Margin = margin;
		this.cboPOS.Name = "cboPOS";
		System.Windows.Forms.ComboBox comboBox6 = this.cboPOS;
		size = new System.Drawing.Size(276, 21);
		comboBox6.Size = size;
		this.cboPOS.TabIndex = 0;
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.optSalesReturn);
		this.GroupBox12.Controls.Add(this.optReturn);
		this.GroupBox12.Controls.Add(this.optSales);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox12;
		location = new System.Drawing.Point(9, 187);
		groupBox21.Location = location;
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox12;
		margin = new System.Windows.Forms.Padding(2);
		groupBox22.Margin = margin;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox12;
		margin = new System.Windows.Forms.Padding(2);
		groupBox23.Padding = margin;
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox12;
		size = new System.Drawing.Size(570, 31);
		groupBox24.Size = size;
		this.GroupBox12.TabIndex = 3;
		this.GroupBox12.TabStop = false;
		this.optSalesReturn.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.optSalesReturn;
		location = new System.Drawing.Point(4, 9);
		radioButton.Location = location;
		System.Windows.Forms.RadioButton radioButton2 = this.optSalesReturn;
		margin = new System.Windows.Forms.Padding(2);
		radioButton2.Margin = margin;
		this.optSalesReturn.Name = "optSalesReturn";
		System.Windows.Forms.RadioButton radioButton3 = this.optSalesReturn;
		size = new System.Drawing.Size(100, 20);
		radioButton3.Size = size;
		this.optSalesReturn.TabIndex = 0;
		this.optSalesReturn.TabStop = true;
		this.optSalesReturn.Text = "Sales &&  Return";
		this.optSalesReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton4 = this.optReturn;
		location = new System.Drawing.Point(200, 10);
		radioButton4.Location = location;
		System.Windows.Forms.RadioButton radioButton5 = this.optReturn;
		margin = new System.Windows.Forms.Padding(2);
		radioButton5.Margin = margin;
		this.optReturn.Name = "optReturn";
		System.Windows.Forms.RadioButton radioButton6 = this.optReturn;
		size = new System.Drawing.Size(100, 20);
		radioButton6.Size = size;
		this.optReturn.TabIndex = 2;
		this.optReturn.Text = "Returns Only";
		this.optReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optSales;
		location = new System.Drawing.Point(123, 10);
		radioButton7.Location = location;
		System.Windows.Forms.RadioButton radioButton8 = this.optSales;
		margin = new System.Windows.Forms.Padding(2);
		radioButton8.Margin = margin;
		this.optSales.Name = "optSales";
		System.Windows.Forms.RadioButton radioButton9 = this.optSales;
		size = new System.Drawing.Size(70, 20);
		radioButton9.Size = size;
		this.optSales.TabIndex = 1;
		this.optSales.Text = "Sales Only";
		this.optSales.UseVisualStyleBackColor = true;
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.txtCustomerCode);
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox9;
		location = new System.Drawing.Point(4, 70);
		groupBox25.Location = location;
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox9;
		margin = new System.Windows.Forms.Padding(2);
		groupBox26.Margin = margin;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox9;
		margin = new System.Windows.Forms.Padding(2);
		groupBox27.Padding = margin;
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox9;
		size = new System.Drawing.Size(290, 55);
		groupBox28.Size = size;
		this.GroupBox9.TabIndex = 2;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Customer No";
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
		this.txtCustomerCode.FilterByShopID = 0;
		this.txtCustomerCode.HaveEndDate = false;
		this.txtCustomerCode.HelpKeyPressed = false;
		this.txtCustomerCode.isCreditAllow = false;
		this.txtCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj2 = this.txtCustomerCode;
		location = new System.Drawing.Point(4, 21);
		obj2.Location = location;
		this.txtCustomerCode.Min_PointFor_Redemption = 0;
		this.txtCustomerCode.MobilePhone = null;
		this.txtCustomerCode.Name = "txtCustomerCode";
		card_Cash_Discount = (this.txtCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Pin_Code = null;
		this.txtCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.txtCustomerCode.SelectedCustomerShopID = 0;
		this.txtCustomerCode.ShowAddCustomer = false;
		this.txtCustomerCode.ShowOnlyCreditCustomers = false;
		this.txtCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj3 = this.txtCustomerCode;
		size = new System.Drawing.Size(282, 20);
		obj3.Size = size;
		this.txtCustomerCode.TabIndex = 0;
		this.txtCustomerCode.Tag = null;
		this.txtCustomerCode.ValidateByIds = false;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.chkCashCard);
		this.GroupBox6.Controls.Add(this.chkCustCredit);
		this.GroupBox6.Controls.Add(this.chkCreditCard);
		this.GroupBox6.Controls.Add(this.chkCash);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox6;
		location = new System.Drawing.Point(309, 70);
		groupBox29.Location = location;
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox6;
		margin = new System.Windows.Forms.Padding(2);
		groupBox30.Margin = margin;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox6;
		margin = new System.Windows.Forms.Padding(2);
		groupBox31.Padding = margin;
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox6;
		size = new System.Drawing.Size(270, 106);
		groupBox32.Size = size;
		this.GroupBox6.TabIndex = 3;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Sales Type";
		this.chkCashCard.Checked = true;
		this.chkCashCard.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox16 = this.chkCashCard;
		location = new System.Drawing.Point(4, 80);
		checkBox16.Location = location;
		System.Windows.Forms.CheckBox checkBox17 = this.chkCashCard;
		margin = new System.Windows.Forms.Padding(2);
		checkBox17.Margin = margin;
		this.chkCashCard.Name = "chkCashCard";
		System.Windows.Forms.CheckBox checkBox18 = this.chkCashCard;
		size = new System.Drawing.Size(84, 22);
		checkBox18.Size = size;
		this.chkCashCard.TabIndex = 3;
		this.chkCashCard.Text = "Cash && Card";
		this.chkCashCard.UseVisualStyleBackColor = true;
		this.chkCustCredit.Checked = true;
		this.chkCustCredit.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox19 = this.chkCustCredit;
		location = new System.Drawing.Point(4, 59);
		checkBox19.Location = location;
		System.Windows.Forms.CheckBox checkBox20 = this.chkCustCredit;
		margin = new System.Windows.Forms.Padding(2);
		checkBox20.Margin = margin;
		this.chkCustCredit.Name = "chkCustCredit";
		System.Windows.Forms.CheckBox checkBox21 = this.chkCustCredit;
		size = new System.Drawing.Size(85, 19);
		checkBox21.Size = size;
		this.chkCustCredit.TabIndex = 2;
		this.chkCustCredit.Text = "Cust. Credit";
		this.chkCustCredit.UseVisualStyleBackColor = true;
		this.chkCreditCard.Checked = true;
		this.chkCreditCard.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox22 = this.chkCreditCard;
		location = new System.Drawing.Point(4, 37);
		checkBox22.Location = location;
		System.Windows.Forms.CheckBox checkBox23 = this.chkCreditCard;
		margin = new System.Windows.Forms.Padding(2);
		checkBox23.Margin = margin;
		this.chkCreditCard.Name = "chkCreditCard";
		System.Windows.Forms.CheckBox checkBox24 = this.chkCreditCard;
		size = new System.Drawing.Size(82, 18);
		checkBox24.Size = size;
		this.chkCreditCard.TabIndex = 1;
		this.chkCreditCard.Text = "Credit Card";
		this.chkCreditCard.UseVisualStyleBackColor = true;
		this.chkCash.Checked = true;
		this.chkCash.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox25 = this.chkCash;
		location = new System.Drawing.Point(4, 15);
		checkBox25.Location = location;
		System.Windows.Forms.CheckBox checkBox26 = this.chkCash;
		margin = new System.Windows.Forms.Padding(2);
		checkBox26.Margin = margin;
		this.chkCash.Name = "chkCash";
		System.Windows.Forms.CheckBox checkBox27 = this.chkCash;
		size = new System.Drawing.Size(81, 18);
		checkBox27.Size = size;
		this.chkCash.TabIndex = 0;
		this.chkCash.Text = "Cash";
		this.chkCash.UseVisualStyleBackColor = true;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.txtInvoiceTo);
		this.GroupBox5.Controls.Add(this.txtInvoiceFrom);
		this.GroupBox5.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox33 = this.GroupBox5;
		location = new System.Drawing.Point(309, 17);
		groupBox33.Location = location;
		System.Windows.Forms.GroupBox groupBox34 = this.GroupBox5;
		margin = new System.Windows.Forms.Padding(2);
		groupBox34.Margin = margin;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox5;
		margin = new System.Windows.Forms.Padding(2);
		groupBox35.Padding = margin;
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox5;
		size = new System.Drawing.Size(270, 45);
		groupBox36.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Invoice Range";
		this.TabShopSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabShopSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabShopSalesReport = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 32);
		tabShopSalesReport.Location = location;
		System.Windows.Forms.TabControl tabShopSalesReport2 = this.TabShopSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabShopSalesReport2.Margin = margin;
		this.TabShopSalesReport.Name = "TabShopSalesReport";
		System.Windows.Forms.TabControl tabShopSalesReport3 = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabShopSalesReport3.Padding = location;
		this.TabShopSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopSalesReport4 = this.TabShopSalesReport;
		size = new System.Drawing.Size(1020, 491);
		tabShopSalesReport4.Size = size;
		this.TabShopSalesReport.TabIndex = 15;
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1012, 465);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.btnGenerateReport);
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox37 = this.grpShopInfo;
		location = new System.Drawing.Point(755, 1);
		groupBox37.Location = location;
		System.Windows.Forms.GroupBox groupBox38 = this.grpShopInfo;
		margin = new System.Windows.Forms.Padding(2);
		groupBox38.Margin = margin;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox39 = this.grpShopInfo;
		margin = new System.Windows.Forms.Padding(2);
		groupBox39.Padding = margin;
		System.Windows.Forms.GroupBox groupBox40 = this.grpShopInfo;
		size = new System.Drawing.Size(254, 466);
		groupBox40.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(5, 420);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		margin = new System.Windows.Forms.Padding(2);
		button2.Margin = margin;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button3 = this.btnGenerateReport;
		size = new System.Drawing.Size(235, 39);
		button3.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj4 = this.lstShopInfo;
		location = new System.Drawing.Point(4, 18);
		obj4.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj5 = this.lstShopInfo;
		size = new System.Drawing.Size(202, 397);
		obj5.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.Panel1.Controls.Add(this.chkOptimize);
		this.Panel1.Controls.Add(this.btnprint);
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
		System.Windows.Forms.Panel panel4 = this.Panel1;
		location = new System.Drawing.Point(0, 526);
		panel4.Location = location;
		System.Windows.Forms.Panel panel5 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel5.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel6 = this.Panel1;
		size = new System.Drawing.Size(1016, 50);
		panel6.Size = size;
		this.Panel1.TabIndex = 18;
		this.chkOptimize.AutoSize = true;
		this.chkOptimize.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox28 = this.chkOptimize;
		location = new System.Drawing.Point(780, 17);
		checkBox28.Location = location;
		this.chkOptimize.Name = "chkOptimize";
		System.Windows.Forms.CheckBox checkBox29 = this.chkOptimize;
		size = new System.Drawing.Size(115, 17);
		checkBox29.Size = size;
		this.chkOptimize.TabIndex = 18;
		this.chkOptimize.Text = "Optimize Query";
		this.chkOptimize.UseVisualStyleBackColor = true;
		this.chkOptimize.Visible = false;
		this.btnprint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button4 = this.btnprint;
		location = new System.Drawing.Point(911, 0);
		button4.Location = location;
		this.btnprint.Name = "btnprint";
		System.Windows.Forms.Button button5 = this.btnprint;
		size = new System.Drawing.Size(48, 48);
		button5.Size = size;
		this.btnprint.TabIndex = 10;
		this.btnprint.Tag = "HideText";
		this.btnprint.Text = " ";
		this.btnprint.UseVisualStyleBackColor = true;
		this.btnprint.Visible = false;
		System.Windows.Forms.Button button6 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button6.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button7 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button7.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button8 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button8.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button9 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button9.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button10 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button10.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button11 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button11.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button12 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button12.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button13 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button13.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button14 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button14.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button15 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button15.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button16 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button16.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button17 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button17.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button18 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button18.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button19 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button19.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button20 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button20.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button21 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button21.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button22 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button22.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button23 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button23.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button24 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button24.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button25 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button25.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 581);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.TabShopSalesReport);
		this.KeyPreview = true;
		margin = new System.Windows.Forms.Padding(2);
		this.Margin = margin;
		this.Name = "frmMemberSaleWithPointDetailReport";
		this.Text = "N01-Shop Sales Report With Points System";
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.TabShopSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (cboPOS.SelectedIndex > 0)
			{
				grdAllRecords.RootTable.Columns[2].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[2].Visible = false;
			}
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].FormatString = "hh:mm:ss tt";
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[24].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[20].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[23].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[21].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[22].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
			chkComments_CheckedChanged(null, null);
			chkDiscount_CheckedChanged(null, null);
			chkMktDiscount_CheckedChanged(null, null);
			chkAdjDiscount_CheckedChanged(null, null);
			chkCustomerDiscount_CheckedChanged(null, null);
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords.Enabled = true;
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
			cboPOS.ValueMember = "POS Code";
			cboPOS.DisplayMember = "POS";
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetComputerList.ToString()]).Copy();
			DataColumn dataColumn = new DataColumn("POS", typeof(string));
			dataColumn.Expression = "'(' + [POS Code] + ')  ' + [Computer Name]";
			dataTable.Columns.Add(dataColumn);
			cboPOS.DataSource = dataTable;
			lstShopInfo.ConfigureControl();
			DataTable all = new DiscountDAL().GetAll();
			DataColumn dataColumn2 = new DataColumn("Discounts", typeof(string));
			dataColumn2.Expression = "iif(isnull([Discount Code],'') = '' , [Discount Name],  '(' + [Discount Code] + ')  ' + [Discount Name])";
			all.Columns.Add(dataColumn2);
			DataRow dataRow = all.NewRow();
			dataRow["Discount Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			dataTable = null;
			dataTable = new DiscountDAL().FillMembershipType();
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2["Member Type ID"] = 0;
			dataRow2["Member Type Name"] = "--All--";
			dataTable.Rows.InsertAt(dataRow2, 0);
			dataTable.AcceptChanges();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "");
			cmbCustomerType.ValueMember = dataTable.Columns[0].ColumnName;
			cmbCustomerType.DisplayMember = dataTable.Columns[1].ColumnName;
			cmbCustomerType.DataSource = dataTable;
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
		bool result = default(bool);
		return result;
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

	public string FunAddReportCriteria()
	{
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
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void frmMemberSaleWithPointDetailReport_KeyDown(object sender, KeyEventArgs e)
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

	private void frmMemberSaleWithPointDetailReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmShopSalewithPointsSystem");
			FillCombos();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidPromoPointsDate"));
				return;
			}
			string text = "SELECT RIGHT('000' + tblDefShops.ShopMembershipcode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6)  + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Card #],tblMemberInfo.member_name AS [Customer Name],";
			if (cboPOS.SelectedIndex > 0)
			{
				text += "'[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name,";
			}
			text += " Shops.shop_name AS Shop, CONVERT(datetime, LEFT(tblSales.sale_date, 11))  AS Date, tblSales.sale_date AS Time, tblSales.sale_id AS Invoice, ISNULL(SUM(ISNULL(tblSalesLineItems.qty, 0)), 0) AS Quantity,  ISNULL(SUM(ISNULL(tblSalesLineItems.Unit_price * tblSalesLineItems.qty, 0)), 0) AS Sales,  ISNULL(SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)), 0) AS Discount,  ISNULL(SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)), 0) AS [Cust. Discount],  ISNULL(SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)), 0) AS [Mkt Discount],  ISNULL(SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)), 0) AS [Adj Discount], ISNULL(tblSales.Cash_amt, 0) AS [Cash Amt],  ISNULL(tblSales.Card_amt, 0) AS [Credit Card Amt], tblSales.adjustment_comments AS Comments,  CEILING(ISNULL(tblMemberPointsEarnings.earned_points, 0)) AS [Earned Points],PromoPoints.earned_points as [Promo Points],BonusPoints.earned_points as [Bonus Points], ISNULL(tblMemberPointsEarnings.earned_points_value, 0)  AS earned_points_value, CEILING(ISNULL(tblMemberPointsRedeemed.Redeemed_points, 0)) AS Redeemed_points,  ISNULL(tblMemberPointsRedeemed.Redeemed_points_value, 0) AS Redeemed_points_value,  CEILING(ISNULL(tblMemberPointsEarnings.earned_points, 0) - ISNULL(tblMemberPointsRedeemed.Redeemed_points, 0)) AS [Total Points],  ISNULL(tblMemberPointsEarnings.earned_points_value, 0) - ISNULL(tblMemberPointsRedeemed.Redeemed_points_value, 0) AS [Total Value],  tblMemberInfo.member_id, tblMemberInfo.shop_id, tblDefGroupPolicy.One_point_equal  FROM   tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN  tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN  tblDefShops ON tblSales.memberShopId = tblDefShops.shop_id INNER JOIN  tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON  tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN  tblMemberPointsEarnings ON tblSales.member_id = tblMemberPointsEarnings.Member_Id AND  tblSales.shop_id = tblMemberPointsEarnings.shop_id And tblSales.sale_id = tblMemberPointsEarnings.sale_id  Left Outer join  (select sale_id,member_id,shop_id,Earned_points from tblMemberPointsEarnings where points_type=1 ) as PromoPoints on  tblSales.member_id = PromoPoints.member_id And  tblSales.shop_id = PromoPoints.shop_id And tblSales.sale_id = PromoPoints.sale_id  Left Outer join  (select sale_id,member_id,shop_id,Earned_points from tblMemberPointsEarnings where points_type=2 ) as BonusPoints on  tblSales.member_id = BonusPoints.member_id And  tblSales.shop_id = BonusPoints.shop_id And tblSales.sale_id = BonusPoints.sale_id  LEFT OUTER JOIN  tblMemberPointsRedeemed ON tblSales.member_id = tblMemberPointsRedeemed.member_id AND  tblSales.shop_id = tblMemberPointsRedeemed.shop_id AND tblSales.sale_id = tblMemberPointsRedeemed.sale_id INNER JOIN  tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id Inner join tblDefShops Shops on shops.shop_id = tblSales.shop_id";
			if (cboPOS.SelectedIndex > 0)
			{
				text += "Inner Join  tblComputerList ON tblSales.pos_code = tblComputerList.POS_code";
			}
			text += " Where  1= 1 AND (tblMemberPointsEarnings.Points_Type IS NULL) ";
			if (cmbCustomerType.SelectedIndex > 0)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "AND tblDefMemberTypes.member_type_id  IN (", cmbCustomerType.SelectedValue), ")"));
			}
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
			{
				text = text + " AND tblsales.shop_id IN(" + lstShopInfo.SelectedIDs + ")";
			}
			Application.DoEvents();
			text += " AND tblDefProductPrice.End_date Is Null";
			Application.DoEvents();
			if (optSales.Checked)
			{
				text += " AND tblsaleslineitems.qty >= 0";
			}
			else if (optReturn.Checked)
			{
				text += " AND tblsaleslineitems.qty < 0";
			}
			Application.DoEvents();
			Application.DoEvents();
			if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) != 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) == 0))
			{
				text = ((text.Length != 0) ? (text + " And tblsales.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'") : (text + "tblsales.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'"));
			}
			else if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) == 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) != 0))
			{
				text = ((text.Length != 0) ? (text + " And tblsales.sale_id <='" + txtInvoiceTo.Text.Trim() + "'") : (text + "tblsales.sale_id <='" + txtInvoiceTo.Text.Trim() + "'"));
				Application.DoEvents();
			}
			else if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) != 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) != 0))
			{
				text = ((text.Length != 0) ? (text + " And tblsales.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'") : (text + "tblsales.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'"));
				Application.DoEvents();
				text = ((text.Length != 0) ? (text + " And tblsales.sale_id <='" + txtInvoiceTo.Text.Trim() + "'") : (text + "tblsales.sale_id <='" + txtInvoiceTo.Text.Trim() + "'"));
			}
			Application.DoEvents();
			if (cboPOS.SelectedIndex > 0)
			{
				text = ((text.Length != 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " And tblComputerList.POS_code ='", cboPOS.SelectedValue), "'")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "tblComputerList.POS_code ='", cboPOS.SelectedValue), "'")));
			}
			Application.DoEvents();
			if (Operators.CompareString(txtCustomerCode.txtCustomerCode.Text, string.Empty, TextCompare: false) != 0)
			{
				text = ((text.Length != 0) ? (text + " And tblsales.member_ID =" + Conversions.ToString(txtCustomerCode.CustomerID) + " and tblsales.MemberShopid =" + Conversions.ToString(txtCustomerCode.SelectedCustomerShopID) + "") : (text + "tblsales.member_ID =" + Conversions.ToString(txtCustomerCode.CustomerID) + " and tblsales.MemberShopid =" + Conversions.ToString(txtCustomerCode.SelectedCustomerShopID) + ""));
			}
			Application.DoEvents();
			if (!chkCash.Checked & !chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
			{
				text += " and (tblSales.isMixSale =1)  ";
			}
			else if (!chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
			{
				text += " and (tblSales.credit_card_id is Null) And (isCreditSale = 1) and (tblSales.isMixSale  =0 or tblSales.isMixSale is null)";
			}
			else if (!chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & chkCashCard.Checked)
			{
				text += " and  ((isCreditSale =1 ) Or (tblSales.isMixSale  =1))";
			}
			else if (!chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & !chkCashCard.Checked)
			{
				text += " and (tblSales.credit_card_id is Not Null) and (tblSales.isMixSale  =0 or tblSales.isMixSale is null)";
			}
			else if (!chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
			{
				text += " and ((tblSales.credit_card_id is Not Null)Or (tblSales.isMixSale  =1) )";
			}
			else if (!chkCash.Checked & chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
			{
				text += " and( (tblSales.credit_card_id is Not Null)Or (isCreditSale = 1) or (tblSales.isMixSale  =0 or tblSales.isMixSale is null))  ";
			}
			else if (!chkCash.Checked & chkCreditCard.Checked & chkCustCredit.Checked & chkCashCard.Checked)
			{
				text += " and ((tblSales.credit_card_id is Not Null)Or (isCreditSale = 1)Or (tblSales.isMixSale  =1)) ";
			}
			else if (chkCash.Checked & !chkCreditCard.Checked & !chkCustCredit.Checked & !chkCashCard.Checked)
			{
				text += " and ((tblSales.credit_card_id is Null) AND ((isCreditSale =0 )OR (isCreditSale Is Null )) and (tblSales.isMixSale  =0 or tblSales.isMixSale is null))  ";
			}
			else if (chkCash.Checked & !chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
			{
				text += " and ((tblSales.credit_card_id is Null) AND ((isCreditSale =0 )OR (isCreditSale Is Null )) or (tblSales.isMixSale  =1))  ";
			}
			else if (chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
			{
				text += " and (tblSales.credit_card_id is Null)  and (tblSales.isMixSale  =0 or tblSales.isMixSale is null)  ";
			}
			else if (chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & chkCashCard.Checked)
			{
				text += " and (tblSales.credit_card_id is Null or tblsales.ismixsale = 1) ";
			}
			else if (chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & !chkCashCard.Checked)
			{
				text += " and  (tblSales.isMixSale  =0 or tblSales.isMixSale is null) and ((isCreditSale =0 )OR (isCreditSale Is Null ))  ";
			}
			else if (chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
			{
				text += " and ((isCreditSale =0 )OR (isCreditSale Is Null )) ";
			}
			else if (chkCash.Checked & chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
			{
				text += " and (tblSales.isMixSale  =0 or tblSales.isMixSale is null ) ";
			}
			Application.DoEvents();
			text = text + " And  LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) <= '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "' And Left(CONVERT(VarChar, tblSales.Sale_date, 120), 10) >= '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "'";
			text += " GROUP BY tblDefShops.shop_name, tblSales.sale_date, tblSales.sale_id, tblsales.Cash_amt,tblSales.Card_amt, tblsales.sale_date  , adjustment_comments,tblMemberPointsEarnings .earned_points ,tblMemberPointsEarnings .earned_points_value ,tblMemberPointsRedeemed .Redeemed_points ,tblMemberPointsRedeemed .Redeemed_points_value ";
			text += ",tblMemberInfo.member_Name ";
			text += " , tblDefShops.ShopMembershipcode , tblMemberInfo.member_no , tblMemberInfo.card_duplicate_no ";
			if (cboPOS.SelectedIndex > 0)
			{
				text += "  ,'[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name ";
			}
			text += ",tblMemberInfo.member_id, tblMemberInfo.shop_id, tblDefGroupPolicy.One_point_equal,PromoPoints.earned_points,BonusPoints.earned_points,Shops.shop_name ";
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(text.ToString());
			DataColumn dataColumn = new DataColumn();
			DataColumn dataColumn2 = dataColumn;
			dataColumn2.DataType = Type.GetType("System.Decimal");
			dataColumn2.ColumnName = "NetSales";
			dataColumn2.Expression = "Sales-(Discount+[Cust. Discount]+[Mkt Discount]-[Adj Discount])";
			dataColumn2 = null;
			DataColumnCollection columns = dataTable.Columns;
			columns.Add(dataColumn);
			columns = null;
			dataTable.Columns.Add(new DataColumn("NetPoints", typeof(double)));
			dataTable.Columns["NetPoints"].Expression = " isnull([Earned Points],0) - isnull([Redeemed_Points],0) + isnull([Bonus Points],0) + isnull([Promo Points],0) ";
			grdAllRecords.DataSource = dataTable;
			ApplyGridSettings();
			if (dataTable.Rows.Count > 0)
			{
				intColCount = dataTable.Columns.Count;
				TabShopSalesReport.SelectedIndex = 1;
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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

	private void grdAllRecords_LoadingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.Record)
			{
				e.Row.BeginEdit();
				double num = Conversions.ToDouble(Operators.SubtractObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[8].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[8].Value)), Operators.SubtractObject(Operators.AddObject(Operators.AddObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[9].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[9].Value)), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[10].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[10].Value))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[11].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[11].Value))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[12].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[12].Value)))));
				e.Row.Cells[23].Value = num;
				e.Row.BeginEdit();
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

	private void chkComments_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkComments.Checked)
			{
				grdAllRecords.RootTable.Columns[15].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[15].Visible = false;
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

	private void chkDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDiscount.Checked)
			{
				grdAllRecords.RootTable.Columns[9].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[9].Visible = false;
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

	private void chkMktDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkMktDiscount.Checked)
			{
				grdAllRecords.RootTable.Columns[11].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[11].Visible = false;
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

	private void chkAdjDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkAdjDiscount.Checked)
			{
				grdAllRecords.RootTable.Columns[12].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[12].Visible = false;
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

	private void chkCustomerDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkCustomerDiscount.Checked)
			{
				grdAllRecords.RootTable.Columns[10].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[10].Visible = false;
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
