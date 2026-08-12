using System;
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
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class rptShopNonPaymentReport : Form, IGeneral
{
	private enum EnumGridDetail
	{
		Shop = 0,
		POS = 1,
		CustName = 2,
		CustAddress = 3,
		CustMobileNum = 4,
		SaleDate = 5,
		SaleTime = 6,
		Invoice = 7,
		ProductCode = 8,
		ProductName = 9,
		Size = 10,
		Colour = 11,
		Quantity = 12,
		Sales = 13,
		Discount = 14,
		CustDiscount = 15,
		MktDiscount = 16,
		AdjDiscount = 17,
		Cash = 18,
		Card = 19,
		NetSales = 20,
		PicName = 32,
		Pic = 33
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("chkCustomerDiscount")]
	private CheckBox _chkCustomerDiscount;

	[AccessedThroughProperty("chkDiscount")]
	private CheckBox _chkDiscount;

	[AccessedThroughProperty("chkAdjDiscount")]
	private CheckBox _chkAdjDiscount;

	[AccessedThroughProperty("chkMktDiscount")]
	private CheckBox _chkMktDiscount;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("cboPOS")]
	private ComboBox _cboPOS;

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

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("chkPic")]
	private CheckBox _chkPic;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("txtInvoiceTo")]
	private TextBox _txtInvoiceTo;

	[AccessedThroughProperty("txtInvoiceFrom")]
	private TextBox _txtInvoiceFrom;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("chkRountDiscount")]
	private CheckBox _chkRountDiscount;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("optSalesReturn")]
	private RadioButton _optSalesReturn;

	[AccessedThroughProperty("optReturn")]
	private RadioButton _optReturn;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("optSales")]
	private RadioButton _optSales;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("optSummaryReport")]
	private RadioButton _optSummaryReport;

	[AccessedThroughProperty("optDetailReport")]
	private RadioButton _optDetailReport;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TabShopSalesReport")]
	private TabControl _TabShopSalesReport;

	[AccessedThroughProperty("grprefresh")]
	private GroupBox _grprefresh;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtrefreshTime")]
	private TextBox _txtrefreshTime;

	[AccessedThroughProperty("chkAutorefresh")]
	private CheckBox _chkAutorefresh;

	[AccessedThroughProperty("RefreshTime")]
	private Timer _RefreshTime;

	[AccessedThroughProperty("btnStart")]
	private Button _btnStart;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string strQry;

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
			EventHandler value2 = chkProductDetail_CheckedChanged;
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
			EventHandler value2 = chkProductDetail_CheckedChanged;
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
			EventHandler value2 = chkProductDetail_CheckedChanged;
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
			EventHandler value2 = chkProductDetail_CheckedChanged;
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

	internal virtual CheckBox chkProductDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductDetail_CheckedChanged;
			if (_chkProductDetail != null)
			{
				_chkProductDetail.CheckedChanged -= value2;
			}
			_chkProductDetail = value;
			if (_chkProductDetail != null)
			{
				_chkProductDetail.CheckedChanged += value2;
			}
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
			RowActionEventHandler value3 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LoadingRow -= value2;
				_grdAllRecords.RowDoubleClick -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LoadingRow += value2;
				_grdAllRecords.RowDoubleClick += value3;
			}
		}
	}

	internal virtual uiCtrlReportCriteria ctrlProductSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _ctrlProductSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ctrlProductSelection = value;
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

	internal virtual CheckBox chkPic
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkPic_CheckedChanged;
			if (_chkPic != null)
			{
				_chkPic.CheckedChanged -= value2;
			}
			_chkPic = value;
			if (_chkPic != null)
			{
				_chkPic.CheckedChanged += value2;
			}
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

	internal virtual uiCtrlReportTemplate UiCtrlReportTemplate1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportTemplate1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlReportTemplate.SelectIndexChangeEventHandler obj = UiCtrlReportTemplate1_SelectIndexChange;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange -= obj;
			}
			_UiCtrlReportTemplate1 = value;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange += obj;
			}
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

	internal virtual CheckBox chkRountDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRountDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkRountDiscount = value;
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

	internal virtual CheckBox chkProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkProductGroup = value;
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

	internal virtual RadioButton optSummaryReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSummaryReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optSummaryReport_CheckedChanged;
			if (_optSummaryReport != null)
			{
				_optSummaryReport.CheckedChanged -= value2;
			}
			_optSummaryReport = value;
			if (_optSummaryReport != null)
			{
				_optSummaryReport.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optDetailReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDetailReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optDetailReport_CheckedChanged;
			if (_optDetailReport != null)
			{
				_optDetailReport.CheckedChanged -= value2;
			}
			_optDetailReport = value;
			if (_optDetailReport != null)
			{
				_optDetailReport.CheckedChanged += value2;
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

	internal virtual GroupBox grprefresh
	{
		[DebuggerNonUserCode]
		get
		{
			return _grprefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grprefresh = value;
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

	internal virtual TextBox txtrefreshTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtrefreshTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtrefreshTime = value;
		}
	}

	internal virtual CheckBox chkAutorefresh
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAutorefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAutorefresh = value;
		}
	}

	internal virtual Timer RefreshTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _RefreshTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RefreshTime_Tick;
			if (_RefreshTime != null)
			{
				_RefreshTime.Tick -= value2;
			}
			_RefreshTime = value;
			if (_RefreshTime != null)
			{
				_RefreshTime.Tick += value2;
			}
		}
	}

	internal virtual Button btnStart
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnStart_Click;
			if (_btnStart != null)
			{
				_btnStart.Click -= value2;
			}
			_btnStart = value;
			if (_btnStart != null)
			{
				_btnStart.Click += value2;
			}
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

	public rptShopNonPaymentReport()
	{
		base.KeyDown += frmDefCity_KeyDown;
		base.Load += rptShopNonPaymentReport_Load;
		base.Activated += rptShopNonPaymentReport_Activated;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.rptShopNonPaymentReport));
		this.chkCustomerDiscount = new System.Windows.Forms.CheckBox();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.chkAdjDiscount = new System.Windows.Forms.CheckBox();
		this.chkMktDiscount = new System.Windows.Forms.CheckBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.cboPOS = new System.Windows.Forms.ComboBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.txtCustomerCode = new Candela.uiCtrlCustomerCode();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkCashCard = new System.Windows.Forms.CheckBox();
		this.chkCustCredit = new System.Windows.Forms.CheckBox();
		this.chkCreditCard = new System.Windows.Forms.CheckBox();
		this.chkCash = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkPic = new System.Windows.Forms.CheckBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grprefresh = new System.Windows.Forms.GroupBox();
		this.btnStart = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtrefreshTime = new System.Windows.Forms.TextBox();
		this.chkAutorefresh = new System.Windows.Forms.CheckBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.txtInvoiceTo = new System.Windows.Forms.TextBox();
		this.txtInvoiceFrom = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.chkRountDiscount = new System.Windows.Forms.CheckBox();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.optSalesReturn = new System.Windows.Forms.RadioButton();
		this.optReturn = new System.Windows.Forms.RadioButton();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.optSales = new System.Windows.Forms.RadioButton();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.optSummaryReport = new System.Windows.Forms.RadioButton();
		this.optDetailReport = new System.Windows.Forms.RadioButton();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.TabShopSalesReport = new System.Windows.Forms.TabControl();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.RefreshTime = new System.Windows.Forms.Timer(this.components);
		this.Panel2 = new System.Windows.Forms.Panel();
		this.GroupBox10.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grprefresh.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.TabShopSalesReport.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.CheckBox checkBox = this.chkCustomerDiscount;
		System.Drawing.Point location = new System.Drawing.Point(285, 12);
		checkBox.Location = location;
		this.chkCustomerDiscount.Name = "chkCustomerDiscount";
		System.Windows.Forms.CheckBox checkBox2 = this.chkCustomerDiscount;
		System.Drawing.Size size = new System.Drawing.Size(87, 18);
		checkBox2.Size = size;
		this.chkCustomerDiscount.TabIndex = 3;
		this.chkCustomerDiscount.Text = "Cust Dis";
		this.chkCustomerDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkDiscount;
		location = new System.Drawing.Point(209, 12);
		checkBox3.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox4 = this.chkDiscount;
		size = new System.Drawing.Size(67, 18);
		checkBox4.Size = size;
		this.chkDiscount.TabIndex = 2;
		this.chkDiscount.Text = "Dis";
		this.chkDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkAdjDiscount;
		location = new System.Drawing.Point(113, 12);
		checkBox5.Location = location;
		this.chkAdjDiscount.Name = "chkAdjDiscount";
		System.Windows.Forms.CheckBox checkBox6 = this.chkAdjDiscount;
		size = new System.Drawing.Size(86, 18);
		checkBox6.Size = size;
		this.chkAdjDiscount.TabIndex = 1;
		this.chkAdjDiscount.Text = "Adj Dis";
		this.chkAdjDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkMktDiscount;
		location = new System.Drawing.Point(5, 12);
		checkBox7.Location = location;
		this.chkMktDiscount.Name = "chkMktDiscount";
		System.Windows.Forms.CheckBox checkBox8 = this.chkMktDiscount;
		size = new System.Drawing.Size(101, 17);
		checkBox8.Size = size;
		this.chkMktDiscount.TabIndex = 0;
		this.chkMktDiscount.Text = "Mkt Dis";
		this.chkMktDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkProductDetail;
		location = new System.Drawing.Point(876, 25);
		checkBox9.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox10 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 18);
		checkBox10.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.GroupBox10.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox10.Controls.Add(this.cboPOS);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox10;
		location = new System.Drawing.Point(500, 6);
		groupBox.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox10;
		size = new System.Drawing.Size(153, 43);
		groupBox2.Size = size;
		this.GroupBox10.TabIndex = 4;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "POS";
		this.cboPOS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboPOS;
		location = new System.Drawing.Point(6, 13);
		comboBox.Location = location;
		this.cboPOS.Name = "cboPOS";
		System.Windows.Forms.ComboBox comboBox2 = this.cboPOS;
		size = new System.Drawing.Size(141, 21);
		comboBox2.Size = size;
		this.cboPOS.TabIndex = 0;
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.txtCustomerCode);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox9;
		location = new System.Drawing.Point(499, 53);
		groupBox3.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox9;
		size = new System.Drawing.Size(93, 43);
		groupBox4.Size = size;
		this.GroupBox9.TabIndex = 2;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Customer No";
		this.GroupBox9.Visible = false;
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
		location = new System.Drawing.Point(6, 14);
		obj3.Location = location;
		this.txtCustomerCode.MAKCustomer_discount = 0.0;
		this.txtCustomerCode.Min_PointFor_Redemption = 0;
		this.txtCustomerCode.Mobile_Network = 0;
		this.txtCustomerCode.MobilePhone = null;
		this.txtCustomerCode.Name = "txtCustomerCode";
		this.txtCustomerCode.NTNNO = null;
		card_Cash_Discount = (this.txtCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Pin_Code = null;
		this.txtCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.txtCustomerCode.SelectedCustomerShopID = 0;
		this.txtCustomerCode.ShowAddCustomer = false;
		this.txtCustomerCode.ShowOnlyCreditCustomers = false;
		this.txtCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj4 = this.txtCustomerCode;
		size = new System.Drawing.Size(236, 20);
		obj4.Size = size;
		this.txtCustomerCode.TabIndex = 0;
		this.txtCustomerCode.Tag = null;
		this.txtCustomerCode.ValidateByIds = false;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.chkCashCard);
		this.GroupBox6.Controls.Add(this.chkCustCredit);
		this.GroupBox6.Controls.Add(this.chkCreditCard);
		this.GroupBox6.Controls.Add(this.chkCash);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox6;
		location = new System.Drawing.Point(8, 50);
		groupBox5.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox6;
		size = new System.Drawing.Size(483, 43);
		groupBox6.Size = size;
		this.GroupBox6.TabIndex = 3;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Sales Type";
		this.GroupBox6.Visible = false;
		this.chkCashCard.Checked = true;
		this.chkCashCard.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox11 = this.chkCashCard;
		location = new System.Drawing.Point(361, 16);
		checkBox11.Location = location;
		this.chkCashCard.Name = "chkCashCard";
		System.Windows.Forms.CheckBox checkBox12 = this.chkCashCard;
		size = new System.Drawing.Size(112, 17);
		checkBox12.Size = size;
		this.chkCashCard.TabIndex = 3;
		this.chkCashCard.Text = "Cash && Card";
		this.chkCashCard.UseVisualStyleBackColor = true;
		this.chkCustCredit.Checked = true;
		this.chkCustCredit.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox13 = this.chkCustCredit;
		location = new System.Drawing.Point(240, 16);
		checkBox13.Location = location;
		this.chkCustCredit.Name = "chkCustCredit";
		System.Windows.Forms.CheckBox checkBox14 = this.chkCustCredit;
		size = new System.Drawing.Size(113, 17);
		checkBox14.Size = size;
		this.chkCustCredit.TabIndex = 2;
		this.chkCustCredit.Text = "Cust. Credit";
		this.chkCustCredit.UseVisualStyleBackColor = true;
		this.chkCreditCard.Checked = true;
		this.chkCreditCard.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox15 = this.chkCreditCard;
		location = new System.Drawing.Point(122, 16);
		checkBox15.Location = location;
		this.chkCreditCard.Name = "chkCreditCard";
		System.Windows.Forms.CheckBox checkBox16 = this.chkCreditCard;
		size = new System.Drawing.Size(109, 17);
		checkBox16.Size = size;
		this.chkCreditCard.TabIndex = 1;
		this.chkCreditCard.Text = "Credit Card";
		this.chkCreditCard.UseVisualStyleBackColor = true;
		this.chkCash.Checked = true;
		this.chkCash.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox17 = this.chkCash;
		location = new System.Drawing.Point(5, 16);
		checkBox17.Location = location;
		this.chkCash.Name = "chkCash";
		System.Windows.Forms.CheckBox checkBox18 = this.chkCash;
		size = new System.Drawing.Size(108, 17);
		checkBox18.Size = size;
		this.chkCash.TabIndex = 0;
		this.chkCash.Text = "Cash";
		this.chkCash.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 66);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 421);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.chkPic);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(4, 114);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(767, 337);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.CheckBox checkBox19 = this.chkPic;
		location = new System.Drawing.Point(568, 20);
		checkBox19.Location = location;
		this.chkPic.Name = "chkPic";
		System.Windows.Forms.CheckBox checkBox20 = this.chkPic;
		size = new System.Drawing.Size(177, 18);
		checkBox20.Size = size;
		this.chkPic.TabIndex = 10;
		this.chkPic.Text = "Show Product Picture";
		this.chkPic.UseVisualStyleBackColor = true;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj5 = this.ctrlProductSelection;
		location = new System.Drawing.Point(5, 16);
		obj5.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj6 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 312);
		obj6.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 499);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grprefresh);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.GroupBox8);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(2, 0);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 493);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grprefresh.Controls.Add(this.btnStart);
		this.grprefresh.Controls.Add(this.Label4);
		this.grprefresh.Controls.Add(this.txtrefreshTime);
		this.grprefresh.Controls.Add(this.chkAutorefresh);
		System.Windows.Forms.GroupBox groupBox11 = this.grprefresh;
		location = new System.Drawing.Point(9, 10);
		groupBox11.Location = location;
		this.grprefresh.Name = "grprefresh";
		System.Windows.Forms.GroupBox groupBox12 = this.grprefresh;
		size = new System.Drawing.Size(350, 50);
		groupBox12.Size = size;
		this.grprefresh.TabIndex = 5;
		this.grprefresh.TabStop = false;
		this.grprefresh.Text = "Time to refresh";
		System.Windows.Forms.Button button = this.btnStart;
		location = new System.Drawing.Point(289, 13);
		button.Location = location;
		this.btnStart.Name = "btnStart";
		System.Windows.Forms.Button button2 = this.btnStart;
		size = new System.Drawing.Size(55, 28);
		button2.Size = size;
		this.btnStart.TabIndex = 3;
		this.btnStart.Text = "Strat";
		this.btnStart.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(114, 21);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(85, 13);
		label2.Size = size;
		this.Label4.TabIndex = 2;
		this.Label4.Text = "Refresh duration";
		System.Windows.Forms.TextBox textBox = this.txtrefreshTime;
		location = new System.Drawing.Point(205, 17);
		textBox.Location = location;
		this.txtrefreshTime.Name = "txtrefreshTime";
		System.Windows.Forms.TextBox textBox2 = this.txtrefreshTime;
		size = new System.Drawing.Size(77, 20);
		textBox2.Size = size;
		this.txtrefreshTime.TabIndex = 1;
		this.chkAutorefresh.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox21 = this.chkAutorefresh;
		location = new System.Drawing.Point(20, 19);
		checkBox21.Location = location;
		this.chkAutorefresh.Name = "chkAutorefresh";
		System.Windows.Forms.CheckBox checkBox22 = this.chkAutorefresh;
		size = new System.Drawing.Size(88, 17);
		checkBox22.Size = size;
		this.chkAutorefresh.TabIndex = 0;
		this.chkAutorefresh.Text = "Auto Refresh";
		this.chkAutorefresh.UseVisualStyleBackColor = true;
		this.GroupBox8.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox8.Controls.Add(this.chkCustomerDiscount);
		this.GroupBox8.Controls.Add(this.chkDiscount);
		this.GroupBox8.Controls.Add(this.chkAdjDiscount);
		this.GroupBox8.Controls.Add(this.chkMktDiscount);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox8;
		location = new System.Drawing.Point(365, 16);
		groupBox13.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox8;
		size = new System.Drawing.Size(25, 34);
		groupBox14.Size = size;
		this.GroupBox8.TabIndex = 0;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Options To View";
		this.GroupBox8.Visible = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(395, 16);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(475, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.txtInvoiceTo);
		this.GroupBox5.Controls.Add(this.txtInvoiceFrom);
		this.GroupBox5.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox5;
		location = new System.Drawing.Point(262, 6);
		groupBox15.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox5;
		size = new System.Drawing.Size(229, 43);
		groupBox16.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Invoice Range";
		System.Windows.Forms.TextBox textBox3 = this.txtInvoiceTo;
		location = new System.Drawing.Point(122, 13);
		textBox3.Location = location;
		this.txtInvoiceTo.Name = "txtInvoiceTo";
		System.Windows.Forms.TextBox textBox4 = this.txtInvoiceTo;
		size = new System.Drawing.Size(100, 20);
		textBox4.Size = size;
		this.txtInvoiceTo.TabIndex = 1;
		System.Windows.Forms.TextBox textBox5 = this.txtInvoiceFrom;
		location = new System.Drawing.Point(2, 13);
		textBox5.Location = location;
		this.txtInvoiceFrom.Name = "txtInvoiceFrom";
		System.Windows.Forms.TextBox textBox6 = this.txtInvoiceFrom;
		size = new System.Drawing.Size(100, 20);
		textBox6.Size = size;
		this.txtInvoiceFrom.TabIndex = 0;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(104, 13);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "_";
		System.Windows.Forms.Button button3 = this.btnDelete;
		location = new System.Drawing.Point(510, -3);
		button3.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button4 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnNext;
		location = new System.Drawing.Point(119, -3);
		button5.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button6 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnUpdate;
		location = new System.Drawing.Point(456, -3);
		button7.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button8 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnLast;
		location = new System.Drawing.Point(173, -3);
		button9.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button10 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(123, 14);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(5, 14);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(2, 3);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(448, 24);
		label6.Size = size;
		this.Label3.TabIndex = 13;
		this.Label3.Text = "J-03 Shop NP Invoices Report";
		System.Windows.Forms.Button button11 = this.btnSave;
		location = new System.Drawing.Point(402, -3);
		button11.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button12 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnNew;
		location = new System.Drawing.Point(348, -3);
		button13.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button14 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnExit;
		location = new System.Drawing.Point(964, -3);
		button15.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button16 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.chkRountDiscount);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox7;
		location = new System.Drawing.Point(600, 54);
		groupBox17.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox7;
		size = new System.Drawing.Size(92, 39);
		groupBox18.Size = size;
		this.GroupBox7.TabIndex = 5;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Visible = false;
		System.Windows.Forms.CheckBox checkBox23 = this.chkRountDiscount;
		location = new System.Drawing.Point(5, 12);
		checkBox23.Location = location;
		this.chkRountDiscount.Name = "chkRountDiscount";
		System.Windows.Forms.CheckBox checkBox24 = this.chkRountDiscount;
		size = new System.Drawing.Size(81, 17);
		checkBox24.Size = size;
		this.chkRountDiscount.TabIndex = 0;
		this.chkRountDiscount.Text = "Rnd Dis";
		this.chkRountDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnFirst;
		location = new System.Drawing.Point(11, -3);
		button17.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button18 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnCancel;
		location = new System.Drawing.Point(564, -3);
		button19.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button20 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnPrevious;
		location = new System.Drawing.Point(65, -3);
		button21.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button22 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(2, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 12;
		this.optSalesReturn.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.optSalesReturn;
		location = new System.Drawing.Point(5, 8);
		radioButton.Location = location;
		this.optSalesReturn.Name = "optSalesReturn";
		System.Windows.Forms.RadioButton radioButton2 = this.optSalesReturn;
		size = new System.Drawing.Size(118, 24);
		radioButton2.Size = size;
		this.optSalesReturn.TabIndex = 0;
		this.optSalesReturn.TabStop = true;
		this.optSalesReturn.Text = "Sales &&  Return";
		this.optSalesReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optReturn;
		location = new System.Drawing.Point(280, 8);
		radioButton3.Location = location;
		this.optReturn.Name = "optReturn";
		System.Windows.Forms.RadioButton radioButton4 = this.optReturn;
		size = new System.Drawing.Size(112, 24);
		radioButton4.Size = size;
		this.optReturn.TabIndex = 2;
		this.optReturn.Text = "Returns Only";
		this.optReturn.UseVisualStyleBackColor = true;
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.optSalesReturn);
		this.GroupBox12.Controls.Add(this.optReturn);
		this.GroupBox12.Controls.Add(this.optSales);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox12;
		location = new System.Drawing.Point(4, 453);
		groupBox19.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox12;
		size = new System.Drawing.Size(404, 38);
		groupBox20.Size = size;
		this.GroupBox12.TabIndex = 3;
		this.GroupBox12.TabStop = false;
		System.Windows.Forms.RadioButton radioButton5 = this.optSales;
		location = new System.Drawing.Point(146, 8);
		radioButton5.Location = location;
		this.optSales.Name = "optSales";
		System.Windows.Forms.RadioButton radioButton6 = this.optSales;
		size = new System.Drawing.Size(112, 24);
		radioButton6.Size = size;
		this.optSales.TabIndex = 1;
		this.optSales.Text = "Sales Only";
		this.optSales.UseVisualStyleBackColor = true;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox25 = this.chkProductGroup;
		location = new System.Drawing.Point(5, 422);
		checkBox25.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox26 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox26.Size = size;
		this.chkProductGroup.TabIndex = 13;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.chkProductGroup);
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox21 = this.grpShopInfo;
		location = new System.Drawing.Point(775, 3);
		groupBox21.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox22 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 448);
		groupBox22.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj7 = this.lstShopInfo;
		location = new System.Drawing.Point(5, 6);
		obj7.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 400);
		obj8.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.GroupBox13);
		this.TabPgCriteria.Controls.Add(this.GroupBox12);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 499);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnGenerateReport;
		location = new System.Drawing.Point(777, 453);
		button23.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button24 = this.btnGenerateReport;
		size = new System.Drawing.Size(235, 39);
		button24.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox13.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox13.Controls.Add(this.optSummaryReport);
		this.GroupBox13.Controls.Add(this.optDetailReport);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox13;
		location = new System.Drawing.Point(414, 453);
		groupBox23.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox13;
		size = new System.Drawing.Size(357, 38);
		groupBox24.Size = size;
		this.GroupBox13.TabIndex = 4;
		this.GroupBox13.TabStop = false;
		this.GroupBox13.Text = "View Option";
		System.Windows.Forms.RadioButton radioButton7 = this.optSummaryReport;
		location = new System.Drawing.Point(204, 8);
		radioButton7.Location = location;
		this.optSummaryReport.Name = "optSummaryReport";
		System.Windows.Forms.RadioButton radioButton8 = this.optSummaryReport;
		size = new System.Drawing.Size(128, 24);
		radioButton8.Size = size;
		this.optSummaryReport.TabIndex = 1;
		this.optSummaryReport.Text = "Summary Report";
		this.optSummaryReport.UseVisualStyleBackColor = true;
		this.optDetailReport.Checked = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optDetailReport;
		location = new System.Drawing.Point(25, 12);
		radioButton9.Location = location;
		this.optDetailReport.Name = "optDetailReport";
		System.Windows.Forms.RadioButton radioButton10 = this.optDetailReport;
		size = new System.Drawing.Size(136, 18);
		radioButton10.Size = size;
		this.optDetailReport.TabIndex = 0;
		this.optDetailReport.TabStop = true;
		this.optDetailReport.Text = "Detail Report";
		this.optDetailReport.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox7);
		this.GroupBox3.Controls.Add(this.GroupBox10);
		this.GroupBox3.Controls.Add(this.GroupBox9);
		this.GroupBox3.Controls.Add(this.GroupBox6);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox3;
		location = new System.Drawing.Point(4, 3);
		groupBox25.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox3;
		size = new System.Drawing.Size(767, 105);
		groupBox26.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox4;
		location = new System.Drawing.Point(8, 6);
		groupBox27.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox4;
		size = new System.Drawing.Size(248, 43);
		groupBox28.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(104, 13);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label8.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.TabShopSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabShopSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabShopSalesReport = this.TabShopSalesReport;
		location = new System.Drawing.Point(2, 33);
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
		size = new System.Drawing.Size(1028, 525);
		tabShopSalesReport4.Size = size;
		this.TabShopSalesReport.TabIndex = 10;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = this.ctrlProductSelection;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(782, 34);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = this.lstShopInfo;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(242, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 11;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(2, 2);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1024, 28);
		panel5.Size = size;
		this.Panel2.TabIndex = 14;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 609);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopSalesReport);
		this.KeyPreview = true;
		this.Name = "rptShopNonPaymentReport";
		this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
		this.Text = "J-03 Shop NP Invoices Report";
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.grprefresh.ResumeLayout(false);
		this.grprefresh.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.TabShopSalesReport.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[11].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[17].Visible = false;
				grdAllRecords.RootTable.Columns[19].Visible = false;
				grdAllRecords.RootTable.Columns[18].Visible = false;
				grdAllRecords.RootTable.Columns[5].Visible = true;
				grdAllRecords.RootTable.Columns[7].Visible = true;
				grdAllRecords.RootTable.Columns[6].AllowGroup = false;
				grdAllRecords.RootTable.Columns[6].AllowRemove = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[6].Visible = true;
				grdAllRecords.RootTable.Columns[6].AllowDrag = true;
				if (optSummaryReport.Checked)
				{
					grdAllRecords.RootTable.Columns[8].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[8].Visible = true;
				}
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[20].Visible = true;
				grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].Visible = true;
				grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns["Category"].Visible = false;
				grdAllRecords.RootTable.Columns["Sub Category"].Visible = false;
				grdAllRecords.RootTable.Columns["Product Group"].Visible = false;
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString()].Visible = false;
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString()].Visible = false;
				grdAllRecords.RootTable.Columns["Calender Season"].Visible = false;
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString()].Visible = false;
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString()].Visible = false;
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString()].Visible = false;
				grdAllRecords.RootTable.Columns["Acquire Type"].Visible = false;
				grdAllRecords.RootTable.Columns["Purchase Type"].Visible = false;
				grdAllRecords.RootTable.Columns["Manufacture Type"].Visible = false;
				grdAllRecords.RootTable.Columns["Cost Type"].Visible = false;
				grdAllRecords.RootTable.Columns["Line Item"].Visible = false;
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString();
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString();
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString();
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString();
				foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
				{
					if (optSummaryReport.Checked)
					{
						if (column.Index == 18)
						{
							column.Visible = true;
						}
						if (column.Index == 8)
						{
							column.Visible = false;
						}
					}
				}
				if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[0].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[7].Visible = true;
				}
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num = array.Length - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 <= num4)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num2].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup);
							grdAllRecords.RootTable.Columns[array[num2].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num2++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.RootTable.Groups.Clear();
				}
				grdAllRecords.RootTable.Columns[13].Width *= 2;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[6].FormatString = "hh:mm:ss tt";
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
		try
		{
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				return false;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
				return false;
			}
			if ((!chkCash.Checked && !chkCreditCard.Checked && !chkCustCredit.Checked && !chkCashCard.Checked) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				chkCash.Focus();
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
		try
		{
			chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
			if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsNothing(global::Utility.Utility.GetSystemConfigurationValue("isEnableSplitInvoice")) | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnableSplitInvoice"), "", TextCompare: false) == 0), 0, global::Utility.Utility.GetSystemConfigurationValue("isEnableSplitInvoice")))))
			{
				chkCashCard.Enabled = true;
			}
			else
			{
				chkCashCard.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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

	private void ShowResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!IsValidate())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			if ((chkProductGroup.Checked && chkProductGroup.Visible) ? true : false)
			{
				frmAttributeSelection frmAttributeSelection2 = new frmAttributeSelection();
				frmAttributeSelection2.ShowInTaskbar = false;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelection2, Name);
				frmAttributeSelection2.ShowDialog();
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = "";
			}
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			if (optDetailReport.Checked)
			{
				chkProductDetail.Enabled = true;
				Application.DoEvents();
				grdAllRecords.RootTable.Columns[9].Visible = true;
				grdAllRecords.RootTable.Columns[9].Bound = true;
				grdAllRecords.RootTable.Columns[9].DataMember = "Product Name";
				grdAllRecords.RootTable.Columns[8].Visible = true;
				grdAllRecords.RootTable.Columns[8].Bound = true;
				grdAllRecords.RootTable.Columns[8].DataMember = "Product Code";
				grdAllRecords.RootTable.Columns[10].Visible = true;
				grdAllRecords.RootTable.Columns[10].Bound = true;
				grdAllRecords.RootTable.Columns[10].DataMember = "Size";
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[11].Bound = true;
				grdAllRecords.RootTable.Columns[11].DataMember = "Colors";
				Application.DoEvents();
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					if (cboPOS.SelectedIndex > 0)
					{
						stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name Shop, tblSalesNPTill.Cust_name, tblSalesNPTill.cust_Address, tblSalesNPTill.mobilenumber , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name AS POS ,convert(datetime ,  left(tblSalesNPTill.sale_date , 11)) as Date, tblSalesNPTill.sale_date as Time, tblSalesNPTill.sale_id as Invoice, tblDefProducts.Product_number  AS [Product Code] ,");
					}
					else
					{
						stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name AS Shop, tblSalesNPTill.Cust_name, tblSalesNPTill.cust_Address, tblSalesNPTill.mobilenumber , convert(datetime ,  left(tblSalesNPTill.sale_date , 11)) as Date ,tblSalesNPTill.sale_date as Time, tblSalesNPTill.sale_id as Invoice , tblDefProducts.Product_number  AS [Product Code] , ");
					}
				}
				else if (cboPOS.SelectedIndex > 0)
				{
					stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name as Shop, tblSalesNPTill.Cust_name, tblSalesNPTill.cust_Address, tblSalesNPTill.mobilenumber , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name AS POS ,convert(datetime ,  left(tblSalesNPTill.sale_date , 11)) as Date,tblSalesNPTill.sale_date as Time, tblSalesNPTill.sale_id as Invoice, tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code AS [Product Code] , ");
				}
				else
				{
					stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name AS Shop, tblSalesNPTill.Cust_name, tblSalesNPTill.cust_Address, tblSalesNPTill.mobilenumber ,convert(datetime ,  left(tblSalesNPTill.sale_date , 11)) as Date,tblSalesNPTill.sale_date as Time, tblSalesNPTill.sale_id as Invoice, tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code AS [Product Code], ");
				}
				Application.DoEvents();
				stringBuilder.AppendLine(" tbldefproducts.item_name as [Product Name], tbldefsizes.field_name as Size, tbldefCombinitions.field_name as Colors,");
				stringBuilder.AppendLine(" isnull(tblSalesLineItemsNPTill.qty,0) as Quantity,isnull((tblSalesLineItemsNPTill.unit_price*tblSalesLineItemsNPTill.qty),0) as [Sales], ");
				stringBuilder.AppendLine(" isnull(tblSalesLineItemsNPTill.product_discount_amount,0)* isnull(tblSalesLineItemsNPTill.qty,0) as Discount, ");
				stringBuilder.AppendLine(" isnull(tblSalesLineItemsNPTill.mem_discount_amount,0)* isnull(tblSalesLineItemsNPTill.qty,0) as [Cust. Discount], isnull(product_mkt_Discount,0) as [Mkt Discount], isnull(product_adj_Discount,0) [Adj Discount],");
				stringBuilder.AppendLine("  tblSalesNPTill.Cash_amt AS [Cash Amt], tblDefProducts.Product_Pic");
				stringBuilder.AppendLine("   FROM         tblDefProducts INNER JOIN");
				stringBuilder.AppendLine("tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
				stringBuilder.AppendLine("tblSalesNPTill INNER JOIN");
				stringBuilder.AppendLine("tblSalesLineItemsNPTill ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id INNER JOIN");
				stringBuilder.AppendLine("tblDefShops ON tblSalesNPTill.shop_id = tblDefShops.shop_id INNER JOIN");
				stringBuilder.AppendLine("tblProductItem ON tblSalesLineItemsNPTill.Product_Item_ID = tblProductItem.Product_Item_ID ON ");
				stringBuilder.AppendLine("tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN");
				stringBuilder.AppendLine("tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
				stringBuilder.AppendLine("tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
				stringBuilder.AppendLine("tblDefCombinitions ON tblProductItem.combinition_id = tblDefCombinitions.combinition_id");
			}
			else if (optSummaryReport.Checked)
			{
				chkProductDetail.Checked = false;
				chkProductDetail.Enabled = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[9].Bound = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[8].Bound = false;
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[10].Bound = false;
				grdAllRecords.RootTable.Columns[11].Visible = false;
				grdAllRecords.RootTable.Columns[11].Bound = false;
				Application.DoEvents();
				if (cboPOS.SelectedIndex > 0)
				{
					stringBuilder.AppendLine("Select   tblDefShops.shop_name Shop , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name AS POS, tblSalesNPTill.Cust_name, tblSalesNPTill.cust_Address, tblSalesNPTill.mobilenumber ,convert(datetime ,  left(tblSalesNPTill.sale_date , 11)) as Date,tblSalesNPTill.sale_date as Time, tblSalesNPTill.sale_id as Invoice,");
				}
				else
				{
					stringBuilder.AppendLine("Select  tblDefShops.shop_name AS Shop, tblSalesNPTill.Cust_name, tblSalesNPTill.cust_Address, tblSalesNPTill.mobilenumber , convert(datetime ,  left(tblSalesNPTill.sale_date , 11)) as Date,tblSalesNPTill.sale_date as Time, tblSalesNPTill.sale_id as Invoice ,  ");
				}
				stringBuilder.AppendLine(" isnull(SUM(ISNULL(tblSalesLineItemsNPTill.qty, 0)), 0 ) AS Quantity, ");
				stringBuilder.AppendLine(" isnull(SUM(ISNULL(tblSalesLineItemsNPTill.Unit_price * tblSalesLineItemsNPTill.qty, 0)),0) AS Sales, isnull(SUM(ISNULL(tblSalesLineItemsNPTill.product_discount_amount, 0)");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItemsNPTill.qty, 0)),0) AS Discount, isnull(SUM(ISNULL(tblSalesLineItemsNPTill.mem_discount_amount, 0) * ISNULL(tblSalesLineItemsNPTill.qty, 0)),0 )");
				stringBuilder.AppendLine(" AS [Cust. Discount], isnull(SUM(ISNULL(tblSalesLineItemsNPTill.product_mkt_Discount, 0)),0) AS [Mkt Discount], ");
				stringBuilder.AppendLine("  isnull(SUM(ISNULL(tblSalesLineItemsNPTill.product_adj_Discount, 0)),0) AS [Adj Discount], isnull(tblSalesNPTill.Cash_amt,0) AS [Cash Amt]");
				stringBuilder.AppendLine("  FROM         tblDefProducts INNER JOIN");
				stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
				stringBuilder.AppendLine(" tblSalesNPTill INNER JOIN");
				stringBuilder.AppendLine(" tblSalesLineItemsNPTill ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefShops ON tblSalesNPTill.shop_id = tblDefShops.shop_id INNER JOIN");
				stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItemsNPTill.Product_Item_ID = tblProductItem.Product_Item_ID ON");
				stringBuilder.AppendLine(" tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id");
			}
			if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Enable_cust_selection_at_NP")))
			{
				grdAllRecords.RootTable.Columns[2].Visible = false;
				grdAllRecords.RootTable.Columns[3].Visible = false;
				grdAllRecords.RootTable.Columns[4].Visible = false;
			}
			if (cboPOS.SelectedIndex > 0)
			{
				stringBuilder.AppendLine("Inner Join  tblComputerList ON tblSalesNPTill.pos_code = tblComputerList.POS_code");
				grdAllRecords.RootTable.Columns[1].Bound = true;
				grdAllRecords.RootTable.Columns[1].DataMember = "POS";
				grdAllRecords.RootTable.Columns[1].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[1].Bound = false;
				grdAllRecords.RootTable.Columns[1].Visible = false;
			}
			stringBuilder.AppendLine(" Where  1= 1 ");
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblSalesNPTill.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" AND tblDefProductPrice.End_date Is Null");
			Application.DoEvents();
			if (optSales.Checked)
			{
				stringBuilder.AppendLine(" AND tblSalesLineItemsNPTill.qty >= 0");
			}
			else if (optReturn.Checked)
			{
				stringBuilder.AppendLine(" AND tblSalesLineItemsNPTill.qty < 0");
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString);
			Application.DoEvents();
			if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) != 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) == 0))
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine("tblSalesNPTill.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
				}
				else
				{
					stringBuilder.AppendLine(" And tblSalesNPTill.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
				}
			}
			else if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) == 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) != 0))
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine("tblSalesNPTill.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
				}
				else
				{
					stringBuilder.AppendLine(" And tblSalesNPTill.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
				}
				Application.DoEvents();
			}
			else if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) != 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) != 0))
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine("tblSalesNPTill.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
				}
				else
				{
					stringBuilder.AppendLine(" And tblSalesNPTill.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
				}
				Application.DoEvents();
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine("tblSalesNPTill.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
				}
				else
				{
					stringBuilder.AppendLine(" And tblSalesNPTill.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
				}
			}
			Application.DoEvents();
			if (cboPOS.SelectedIndex > 0)
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("tblComputerList.POS_code ='", cboPOS.SelectedValue), "'")));
				}
				else
				{
					stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" And tblComputerList.POS_code ='", cboPOS.SelectedValue), "'")));
				}
			}
			Application.DoEvents();
			if (Operators.CompareString(txtCustomerCode.txtCustomerCode.Text, string.Empty, TextCompare: false) != 0)
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine("tblSalesNPTill.member_ID =" + Conversions.ToString(txtCustomerCode.CustomerID) + " and tblSalesNPTill.MemberShopid =" + Conversions.ToString(txtCustomerCode.SelectedCustomerShopID) + "");
				}
				else
				{
					stringBuilder.AppendLine(" And tblSalesNPTill.member_ID =" + Conversions.ToString(txtCustomerCode.CustomerID) + " and tblSalesNPTill.MemberShopid =" + Conversions.ToString(txtCustomerCode.SelectedCustomerShopID) + "");
				}
			}
			Application.DoEvents();
			Application.DoEvents();
			if (stringBuilder.Length == 0)
			{
				stringBuilder.AppendLine(" Order By tbldefshops.shop_name,tblSalesNPTill.sale_Date, tblSalesNPTill.sale_id");
				if (optSummaryReport.Checked)
				{
					stringBuilder.AppendLine("GROUP BY tblDefShops.shop_name, tblSalesNPTill.sale_date, tblSalesNPTill.sale_id, tblSalesNPTill.Cash_amt,tblSalesNPTill.Card_amt, tblDefProducts.Product_Pic, tblSalesNPTill.sale_date, tblSalesNPTill.Cust_name, tblSalesNPTill.cust_Address, tblSalesNPTill.mobilenumber   ");
					if (cboPOS.SelectedIndex > 0)
					{
						stringBuilder.AppendLine(" , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name");
					}
				}
			}
			else
			{
				stringBuilder.AppendLine(" And  LEFT(CONVERT(varchar, tblSalesNPTill.sale_date, 120), 10) <= '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "' And Left(CONVERT(VarChar, tblSalesNPTill.Sale_date, 120), 10) >= '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "'");
				if (optSummaryReport.Checked)
				{
					stringBuilder.AppendLine("GROUP BY tblDefShops.shop_name, tblSalesNPTill.sale_date, tblSalesNPTill.sale_id, tblSalesNPTill.Cash_amt,tblSalesNPTill.Card_amt, tblSalesNPTill.sale_date, tblSalesNPTill.Cust_name, tblSalesNPTill.cust_Address, tblSalesNPTill.mobilenumber   ");
					if (cboPOS.SelectedIndex > 0)
					{
						stringBuilder.AppendLine(" , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name");
					}
				}
				stringBuilder.AppendLine(" Order By tbldefshops.shop_name,tblSalesNPTill.sale_Date, tblSalesNPTill.sale_id");
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			grdAllRecords.DataSource = null;
			if (optDetailReport.Checked)
			{
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				dataTable.Columns.Remove("Product_Item_ID");
			}
			Application.DoEvents();
			Application.DoEvents();
			if (chkPic.Checked & optDetailReport.Checked)
			{
				dataTable.Columns.Add(new DataColumn("Pic", typeof(Image)));
				string text = ModUtlVariables.gstrReportPath + "\\..";
				foreach (DataRow row in dataTable.Rows)
				{
					Application.DoEvents();
					if (Operators.CompareString(row["Product_Pic"].ToString(), string.Empty, TextCompare: false) != 0)
					{
						try
						{
							row["Pic"] = Image.FromFile(text + "\\Images\\Products\\" + row["Product_Pic"].ToString());
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
					}
				}
			}
			grdAllRecords.DataSource = dataTable;
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					TabShopSalesReport.SelectTab(TabPgResult);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings();
					Application.DoEvents();
					chkProductDetail_CheckedChanged(chkDiscount, null);
					Application.DoEvents();
					chkProductDetail_CheckedChanged(chkAdjDiscount, null);
					Application.DoEvents();
					chkProductDetail_CheckedChanged(chkMktDiscount, null);
					Application.DoEvents();
					chkProductDetail_CheckedChanged(chkCustomerDiscount, null);
					Application.DoEvents();
					chkProductDetail_CheckedChanged(chkProductDetail, null);
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("J-03 Shop NP Invoices Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex4;
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void rptShopNonPaymentReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			FillCombos();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.ConfigureControl();
			grdAllRecords.RootTable.Columns["Age Group"].Key = global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString();
			grdAllRecords.RootTable.Columns["Gender"].Key = global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString();
			grdAllRecords.RootTable.Columns["Life Type"].Key = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
			grdAllRecords.RootTable.Columns["Value Addition"].Key = global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString();
			grdAllRecords.RootTable.Columns["Packaging Code"].Key = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rptShopNonPaymentReport_Activated(object sender, EventArgs e)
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
	}

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.KeyCode == Keys.F2)
			{
				UiCtrlReportTemplate1.btnManageTemplate_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			ShowResult();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			string name = checkBox.Name;
			if (Operators.CompareString(name, chkProductDetail.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[9].Visible = checkBox.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[10].Visible = checkBox.Checked;
					grdAllRecords.RootTable.Columns[11].Visible = checkBox.Checked;
				}
				else
				{
					grdAllRecords.RootTable.Columns[10].Visible = false;
					grdAllRecords.RootTable.Columns[11].Visible = false;
				}
			}
			else if (Operators.CompareString(name, chkMktDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[16].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkAdjDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[17].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[14].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkCustomerDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[15].Visible = checkBox.Checked;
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
				double num = Conversions.ToDouble(Operators.SubtractObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[13].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[13].Value)), Operators.SubtractObject(Operators.AddObject(Operators.AddObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[14].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[14].Value)), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[15].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[15].Value))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[16].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[16].Value))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[17].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[17].Value)))));
				e.Row.Cells[20].Text = Conversions.ToString(num);
				e.Row.Cells[20].Text = Strings.FormatNumber(e.Row.Cells[20].Text, global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				if (ModUtlVariables.gstrSelectedAttribute.Length > 0)
				{
					string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					string[] array2 = array;
					foreach (string text in array2)
					{
						e.Row.Cells[text].Value = RuntimeHelpers.GetObjectValue(((DataRowView)e.Row.DataRow)[text]);
					}
				}
			}
			else if ((e.Row.RowType == RowType.TotalRow) | (e.Row.RowType == RowType.GroupFooter))
			{
				double num2 = Conversions.ToDouble(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.SubtractObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[13].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[13].Value)), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[14].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[14].Value))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[15].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[15].Value))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[16].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[16].Value))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[17].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[17].Value))));
				e.Row.Cells[20].Text = Conversions.ToString(num2);
				e.Row.Cells[20].Text = Strings.FormatNumber(e.Row.Cells[20].Text, global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				txtInvoiceFrom.Text = string.Empty;
				txtInvoiceTo.Text = string.Empty;
				cboPOS.SelectedIndex = 0;
				txtCustomerCode.txtCustomerCode.Text = string.Empty;
				chkMktDiscount.Checked = false;
				chkAdjDiscount.Checked = false;
				chkDiscount.Checked = false;
				chkCustomerDiscount.Checked = false;
				optSalesReturn.Checked = true;
				optDetailReport.Checked = true;
				chkRountDiscount.Checked = false;
				chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail")), true, false));
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
				chkPic.Checked = false;
			}
			else
			{
				txtInvoiceFrom.Text = Conversions.ToString(tbl.Rows.Find(txtInvoiceFrom.Name)["Key_Values"]);
				txtInvoiceTo.Text = Conversions.ToString(tbl.Rows.Find(txtInvoiceTo.Name)["Key_Values"]);
				txtCustomerCode.txtCustomerCode.Text = Conversions.ToString(tbl.Rows.Find(txtCustomerCode.Name)["Key_Values"]);
				chkCash.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkCash.Name)["Key_Values"]);
				chkCreditCard.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkCreditCard.Name)["Key_Values"]);
				chkCustCredit.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkCustCredit.Name)["Key_Values"]);
				chkCashCard.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkCashCard.Name)["Key_Values"]);
				cboPOS.SelectedValue = RuntimeHelpers.GetObjectValue(tbl.Rows.Find(cboPOS.Name)["Key_Values"]);
				chkRountDiscount.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkRountDiscount.Name)["Key_Values"]);
				optSalesReturn.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSalesReturn.Name)["Key_Values"]);
				optSales.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSales.Name)["Key_Values"]);
				optReturn.Checked = Conversions.ToBoolean(tbl.Rows.Find(optReturn.Name)["Key_Values"]);
				optDetailReport.Checked = Conversions.ToBoolean(tbl.Rows.Find(optDetailReport.Name)["Key_Values"]);
				optSummaryReport.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSummaryReport.Name)["Key_Values"]);
				chkMktDiscount.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkMktDiscount.Name)["Key_Values"]);
				chkAdjDiscount.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkAdjDiscount.Name)["Key_Values"]);
				chkDiscount.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkDiscount.Name)["Key_Values"]);
				chkCustomerDiscount.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkCustomerDiscount.Name)["Key_Values"]);
				chkProductDetail.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkProductDetail.Name)["Key_Values"]);
				chkPic.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkPic.Name)["Key_Values"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void optDetailReport_CheckedChanged(object sender, EventArgs e)
	{
		chkProductGroup.Visible = optDetailReport.Checked;
	}

	private void chkPic_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkPic.Checked & optDetailReport.Checked)
			{
				grdAllRecords.RootTable.Columns[33].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[33].Visible = false;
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

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			if (chkPic.Checked && grdAllRecords.RecordCount != 0)
			{
				frmImageViewer frmImageViewer2 = new frmImageViewer();
				frmImageViewer2.pbImage.BackgroundImageLayout = ImageLayout.Stretch;
				if (Operators.CompareString(grdAllRecords.GetRow().Cells[32].Text, string.Empty, TextCompare: false) != 0)
				{
					frmImageViewer2.pbImage.BackgroundImage = Image.FromFile(ModUtlVariables.gstrReportPath + "\\..\\Images\\Products\\" + grdAllRecords.GetRow().Cells[32].Text);
					frmImageViewer2.ShowDialog();
				}
			}
		}
		catch (FileNotFoundException ex)
		{
			ProjectData.SetProjectError(ex);
			FileNotFoundException ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void optSummaryReport_CheckedChanged(object sender, EventArgs e)
	{
		chkPic.Checked = false;
	}

	private void RefreshTime_Tick(object sender, EventArgs e)
	{
		ShowResult();
	}

	private void btnStart_Click(object sender, EventArgs e)
	{
		try
		{
			if (chkAutorefresh.Checked)
			{
				if (Operators.CompareString(txtrefreshTime.Text, "", TextCompare: false) != 0)
				{
					btnStart.Text = "End";
					RefreshTime.Enabled = true;
					RefreshTime.Start();
					RefreshTime.Interval = checked((int)Math.Round(Conversion.Val(txtrefreshTime.Text) * 60000.0));
				}
			}
			else if (!chkAutorefresh.Checked)
			{
				btnStart.Text = "Strat";
				RefreshTime.Stop();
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
