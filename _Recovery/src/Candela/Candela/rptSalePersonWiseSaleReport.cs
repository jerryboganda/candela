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
public class rptSalePersonWiseSaleReport : Form, IGeneral
{
	private enum EnumGridDetail
	{
		Shop,
		SalesPerson,
		SalesPersonCode,
		SaleDate,
		SaleTime,
		Invoice,
		member_name,
		ProductCode,
		ProductName,
		Size,
		Colour,
		Quantity,
		Sales,
		Discount,
		CustDiscount,
		MktDiscount,
		AdjDiscount,
		GrossSale,
		Tax,
		NetSales,
		GrossMargin,
		MOP,
		SPCommission,
		Nationality,
		Comments,
		NetSalesAmount,
		NetMargin,
		Year,
		WeekNo,
		CityName,
		OrderTypeCode,
		BuyingpurposeCode,
		MemberShipCode,
		DOB,
		Email,
		PhoneMobile,
		Address,
		Salutation
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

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

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("optSalesReturn")]
	private RadioButton _optSalesReturn;

	[AccessedThroughProperty("optReturn")]
	private RadioButton _optReturn;

	[AccessedThroughProperty("optSales")]
	private RadioButton _optSales;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("chkRountDiscount")]
	private CheckBox _chkRountDiscount;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("txtCustomerCode")]
	private uiCtrlCustomerCode _txtCustomerCode;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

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

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("lstSalePersonInfo")]
	private uiListControl _lstSalePersonInfo;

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

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("rdbSummarywithVAT")]
	private RadioButton _rdbSummarywithVAT;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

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

	private NameValueCollection mobjControlList;

	private string strQry;

	internal virtual TabControl TabCategoryWiseSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCategoryWiseSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabCategoryWiseSalesReport_SelectedIndexChanged;
			if (_TabCategoryWiseSalesReport != null)
			{
				_TabCategoryWiseSalesReport.SelectedIndexChanged -= value2;
			}
			_TabCategoryWiseSalesReport = value;
			if (_TabCategoryWiseSalesReport != null)
			{
				_TabCategoryWiseSalesReport.SelectedIndexChanged += value2;
			}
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
			_optSummaryReport = value;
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
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned -= obj;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned += obj;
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
			EventHandler value2 = dtpFromDate_ValueChanged;
			if (_dtpFromDate != null)
			{
				_dtpFromDate.ValueChanged -= value2;
			}
			_dtpFromDate = value;
			if (_dtpFromDate != null)
			{
				_dtpFromDate.ValueChanged += value2;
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

	internal virtual uiListControl lstSalePersonInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSalePersonInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			if (_lstSalePersonInfo != null)
			{
				_lstSalePersonInfo.SelectedIndexChaned -= obj;
			}
			_lstSalePersonInfo = value;
			if (_lstSalePersonInfo != null)
			{
				_lstSalePersonInfo.SelectedIndexChaned += obj;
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

	internal virtual RadioButton rdbSummarywithVAT
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbSummarywithVAT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbSummarywithVAT = value;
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

	public rptSalePersonWiseSaleReport()
	{
		base.FormClosing += rptSalePersonWiseSaleReport_FormClosing;
		base.Load += frmSalePersonWiseSalesReport_Load;
		base.Activated += frmSalePersonWiseSalesReport_Activated;
		base.Resize += frmSalePersonWiseSalesReport_Resize;
		base.KeyDown += frmDefCity_KeyDown;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.rptSalePersonWiseSaleReport));
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.lstSalePersonInfo = new Candela.uiListControl();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.rdbSummarywithVAT = new System.Windows.Forms.RadioButton();
		this.optSummaryReport = new System.Windows.Forms.RadioButton();
		this.optDetailReport = new System.Windows.Forms.RadioButton();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.optSalesReturn = new System.Windows.Forms.RadioButton();
		this.optReturn = new System.Windows.Forms.RadioButton();
		this.optSales = new System.Windows.Forms.RadioButton();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.chkRountDiscount = new System.Windows.Forms.CheckBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.txtCustomerCode = new Candela.uiCtrlCustomerCode();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkCashCard = new System.Windows.Forms.CheckBox();
		this.chkCustCredit = new System.Windows.Forms.CheckBox();
		this.chkCreditCard = new System.Windows.Forms.CheckBox();
		this.chkCash = new System.Windows.Forms.CheckBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.chkCustomerDiscount = new System.Windows.Forms.CheckBox();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.chkAdjDiscount = new System.Windows.Forms.CheckBox();
		this.chkMktDiscount = new System.Windows.Forms.CheckBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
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
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox8.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		System.Drawing.Point location = new System.Drawing.Point(0, 29);
		tabCategoryWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport2 = this.TabCategoryWiseSalesReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCategoryWiseSalesReport2.Margin = margin;
		this.TabCategoryWiseSalesReport.Name = "TabCategoryWiseSalesReport";
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport3 = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport3.Padding = location;
		this.TabCategoryWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport4 = this.TabCategoryWiseSalesReport;
		System.Drawing.Size size = new System.Drawing.Size(1028, 529);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 1;
		this.TabPgCriteria.Controls.Add(this.GroupBox5);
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
		size = new System.Drawing.Size(1020, 503);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.chkProductGroup);
		this.GroupBox5.Controls.Add(this.lstSalePersonInfo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox5;
		location = new System.Drawing.Point(777, 214);
		groupBox.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox5;
		size = new System.Drawing.Size(237, 242);
		groupBox2.Size = size;
		this.GroupBox5.TabIndex = 2;
		this.GroupBox5.TabStop = false;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(6, 222);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 14;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.lstSalePersonInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSalePersonInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSalePersonInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstSalePersonInfo.disableWhenChecked = false;
		this.lstSalePersonInfo.HeadingLabelName = null;
		this.lstSalePersonInfo.HeadingText = "Sales Person Info";
		Candela.uiListControl obj = this.lstSalePersonInfo;
		location = new System.Drawing.Point(5, 9);
		obj.Location = location;
		this.lstSalePersonInfo.Name = "lstSalePersonInfo";
		this.lstSalePersonInfo.OnlyActiveShops = false;
		this.lstSalePersonInfo.ShopOwnerID = null;
		this.lstSalePersonInfo.ShowAddNewButton = false;
		this.lstSalePersonInfo.ShowFilterButton = true;
		this.lstSalePersonInfo.ShowInverse = true;
		this.lstSalePersonInfo.ShowMagnifierButton = false;
		this.lstSalePersonInfo.ShowNoCheck = false;
		this.lstSalePersonInfo.ShowResetAllButton = false;
		this.lstSalePersonInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstSalePersonInfo;
		size = new System.Drawing.Size(225, 207);
		obj2.Size = size;
		this.lstSalePersonInfo.TabIndex = 1;
		this.lstSalePersonInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 461);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox13.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox13.Controls.Add(this.rdbSummarywithVAT);
		this.GroupBox13.Controls.Add(this.optSummaryReport);
		this.GroupBox13.Controls.Add(this.optDetailReport);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox13;
		location = new System.Drawing.Point(396, 462);
		groupBox3.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox13;
		size = new System.Drawing.Size(380, 38);
		groupBox4.Size = size;
		this.GroupBox13.TabIndex = 4;
		this.GroupBox13.TabStop = false;
		this.GroupBox13.Text = "View Option";
		System.Windows.Forms.RadioButton radioButton = this.rdbSummarywithVAT;
		location = new System.Drawing.Point(201, 11);
		radioButton.Location = location;
		this.rdbSummarywithVAT.Name = "rdbSummarywithVAT";
		System.Windows.Forms.RadioButton radioButton2 = this.rdbSummarywithVAT;
		size = new System.Drawing.Size(155, 24);
		radioButton2.Size = size;
		this.rdbSummarywithVAT.TabIndex = 2;
		this.rdbSummarywithVAT.Text = "Invoice Wise Summary";
		this.rdbSummarywithVAT.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optSummaryReport;
		location = new System.Drawing.Point(89, 11);
		radioButton3.Location = location;
		this.optSummaryReport.Name = "optSummaryReport";
		System.Windows.Forms.RadioButton radioButton4 = this.optSummaryReport;
		size = new System.Drawing.Size(90, 24);
		radioButton4.Size = size;
		this.optSummaryReport.TabIndex = 1;
		this.optSummaryReport.Text = "Summary";
		this.optSummaryReport.UseVisualStyleBackColor = true;
		this.optDetailReport.Checked = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optDetailReport;
		location = new System.Drawing.Point(9, 15);
		radioButton5.Location = location;
		this.optDetailReport.Name = "optDetailReport";
		System.Windows.Forms.RadioButton radioButton6 = this.optDetailReport;
		size = new System.Drawing.Size(66, 18);
		radioButton6.Size = size;
		this.optDetailReport.TabIndex = 0;
		this.optDetailReport.TabStop = true;
		this.optDetailReport.Text = "Detail";
		this.optDetailReport.UseVisualStyleBackColor = true;
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.optSalesReturn);
		this.GroupBox12.Controls.Add(this.optReturn);
		this.GroupBox12.Controls.Add(this.optSales);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox12;
		location = new System.Drawing.Point(5, 462);
		groupBox5.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox12;
		size = new System.Drawing.Size(388, 38);
		groupBox6.Size = size;
		this.GroupBox12.TabIndex = 3;
		this.GroupBox12.TabStop = false;
		this.optSalesReturn.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optSalesReturn;
		location = new System.Drawing.Point(6, 11);
		radioButton7.Location = location;
		this.optSalesReturn.Name = "optSalesReturn";
		System.Windows.Forms.RadioButton radioButton8 = this.optSalesReturn;
		size = new System.Drawing.Size(118, 24);
		radioButton8.Size = size;
		this.optSalesReturn.TabIndex = 0;
		this.optSalesReturn.TabStop = true;
		this.optSalesReturn.Text = "Sales &&  Return";
		this.optSalesReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optReturn;
		location = new System.Drawing.Point(281, 11);
		radioButton9.Location = location;
		this.optReturn.Name = "optReturn";
		System.Windows.Forms.RadioButton radioButton10 = this.optReturn;
		size = new System.Drawing.Size(112, 24);
		radioButton10.Size = size;
		this.optReturn.TabIndex = 2;
		this.optReturn.Text = "Returns Only";
		this.optReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optSales;
		location = new System.Drawing.Point(147, 11);
		radioButton11.Location = location;
		this.optSales.Name = "optSales";
		System.Windows.Forms.RadioButton radioButton12 = this.optSales;
		size = new System.Drawing.Size(112, 24);
		radioButton12.Size = size;
		this.optSales.TabIndex = 1;
		this.optSales.Text = "Sales Only";
		this.optSales.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox7 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox7.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox8 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 205);
		groupBox8.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj3 = this.lstShopInfo;
		location = new System.Drawing.Point(6, 8);
		obj3.Location = location;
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
		Candela.uiListControl obj4 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 194);
		obj4.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox7);
		this.GroupBox3.Controls.Add(this.GroupBox9);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(765, 64);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.chkRountDiscount);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox7;
		location = new System.Drawing.Point(528, 13);
		groupBox11.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox7;
		size = new System.Drawing.Size(92, 39);
		groupBox12.Size = size;
		this.GroupBox7.TabIndex = 5;
		this.GroupBox7.TabStop = false;
		System.Windows.Forms.CheckBox checkBox3 = this.chkRountDiscount;
		location = new System.Drawing.Point(5, 16);
		checkBox3.Location = location;
		this.chkRountDiscount.Name = "chkRountDiscount";
		System.Windows.Forms.CheckBox checkBox4 = this.chkRountDiscount;
		size = new System.Drawing.Size(81, 17);
		checkBox4.Size = size;
		this.chkRountDiscount.TabIndex = 0;
		this.chkRountDiscount.Text = "Rnd Dis";
		this.chkRountDiscount.UseVisualStyleBackColor = true;
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.txtCustomerCode);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox9;
		location = new System.Drawing.Point(263, 9);
		groupBox13.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox9;
		size = new System.Drawing.Size(259, 43);
		groupBox14.Size = size;
		this.GroupBox9.TabIndex = 2;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Customer No";
		this.txtCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.txtCustomerCode.Alternate_Card_No = null;
		this.txtCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj5 = this.txtCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj5.Card_Cash_Discount = card_Cash_Discount;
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
		Candela.uiCtrlCustomerCode obj6 = this.txtCustomerCode;
		System.DateTime expiryDate = new System.DateTime(0L);
		obj6.ExpiryDate = expiryDate;
		this.txtCustomerCode.FilterByShopID = 0;
		this.txtCustomerCode.HaveEndDate = false;
		this.txtCustomerCode.HelpKeyPressed = false;
		this.txtCustomerCode.isCreditAllow = false;
		this.txtCustomerCode.IsHomeDelivery = false;
		this.txtCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj7 = this.txtCustomerCode;
		location = new System.Drawing.Point(7, 17);
		obj7.Location = location;
		this.txtCustomerCode.MAKCustomer_discount = 0.0;
		this.txtCustomerCode.Min_PointFor_Redemption = 0;
		this.txtCustomerCode.Mobile_Network = 0;
		this.txtCustomerCode.MobilePhone = null;
		this.txtCustomerCode.Name = "txtCustomerCode";
		this.txtCustomerCode.NICNO = null;
		this.txtCustomerCode.NTNNO = null;
		card_Cash_Discount = (this.txtCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Pin_Code = null;
		this.txtCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.txtCustomerCode.SelectedCustomerShopID = 0;
		this.txtCustomerCode.ShowAddCustomer = false;
		this.txtCustomerCode.ShowOnlyCreditCustomers = false;
		this.txtCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj8 = this.txtCustomerCode;
		size = new System.Drawing.Size(246, 20);
		obj8.Size = size;
		this.txtCustomerCode.TabIndex = 0;
		this.txtCustomerCode.Tag = null;
		this.txtCustomerCode.ValidateByIds = false;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox15.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox4;
		size = new System.Drawing.Size(248, 43);
		groupBox16.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(105, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.GroupBox1.Controls.Add(this.GroupBox6);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox1;
		location = new System.Drawing.Point(5, 76);
		groupBox17.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox1;
		size = new System.Drawing.Size(767, 380);
		groupBox18.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.chkCashCard);
		this.GroupBox6.Controls.Add(this.chkCustCredit);
		this.GroupBox6.Controls.Add(this.chkCreditCard);
		this.GroupBox6.Controls.Add(this.chkCash);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox6;
		location = new System.Drawing.Point(15, 13);
		groupBox19.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox6;
		size = new System.Drawing.Size(417, 43);
		groupBox20.Size = size;
		this.GroupBox6.TabIndex = 4;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Sales Type";
		this.chkCashCard.Checked = true;
		this.chkCashCard.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox5 = this.chkCashCard;
		location = new System.Drawing.Point(272, 19);
		checkBox5.Location = location;
		this.chkCashCard.Name = "chkCashCard";
		System.Windows.Forms.CheckBox checkBox6 = this.chkCashCard;
		size = new System.Drawing.Size(84, 18);
		checkBox6.Size = size;
		this.chkCashCard.TabIndex = 3;
		this.chkCashCard.Text = "Cash && Card";
		this.chkCashCard.UseVisualStyleBackColor = true;
		this.chkCustCredit.Checked = true;
		this.chkCustCredit.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox7 = this.chkCustCredit;
		location = new System.Drawing.Point(174, 19);
		checkBox7.Location = location;
		this.chkCustCredit.Name = "chkCustCredit";
		System.Windows.Forms.CheckBox checkBox8 = this.chkCustCredit;
		size = new System.Drawing.Size(84, 18);
		checkBox8.Size = size;
		this.chkCustCredit.TabIndex = 2;
		this.chkCustCredit.Text = "Cust. Credit";
		this.chkCustCredit.UseVisualStyleBackColor = true;
		this.chkCreditCard.Checked = true;
		this.chkCreditCard.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox9 = this.chkCreditCard;
		location = new System.Drawing.Point(77, 20);
		checkBox9.Location = location;
		this.chkCreditCard.Name = "chkCreditCard";
		System.Windows.Forms.CheckBox checkBox10 = this.chkCreditCard;
		size = new System.Drawing.Size(85, 17);
		checkBox10.Size = size;
		this.chkCreditCard.TabIndex = 1;
		this.chkCreditCard.Text = "Credit Card";
		this.chkCreditCard.UseVisualStyleBackColor = true;
		this.chkCash.Checked = true;
		this.chkCash.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox11 = this.chkCash;
		location = new System.Drawing.Point(6, 19);
		checkBox11.Location = location;
		this.chkCash.Name = "chkCash";
		System.Windows.Forms.CheckBox checkBox12 = this.chkCash;
		size = new System.Drawing.Size(52, 18);
		checkBox12.Size = size;
		this.chkCash.TabIndex = 0;
		this.chkCash.Text = "Cash";
		this.chkCash.UseVisualStyleBackColor = true;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj9 = this.ctrlProductSelection;
		location = new System.Drawing.Point(7, 62);
		obj9.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj10 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 329);
		obj10.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 503);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.GroupBox8);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox21.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 529);
		groupBox22.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 53);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 447);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox8.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox8.Controls.Add(this.chkCustomerDiscount);
		this.GroupBox8.Controls.Add(this.chkDiscount);
		this.GroupBox8.Controls.Add(this.chkAdjDiscount);
		this.GroupBox8.Controls.Add(this.chkMktDiscount);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox8;
		location = new System.Drawing.Point(6, 13);
		groupBox23.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox8;
		size = new System.Drawing.Size(379, 34);
		groupBox24.Size = size;
		this.GroupBox8.TabIndex = 0;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Options To View";
		System.Windows.Forms.CheckBox checkBox13 = this.chkCustomerDiscount;
		location = new System.Drawing.Point(286, 15);
		checkBox13.Location = location;
		this.chkCustomerDiscount.Name = "chkCustomerDiscount";
		System.Windows.Forms.CheckBox checkBox14 = this.chkCustomerDiscount;
		size = new System.Drawing.Size(87, 18);
		checkBox14.Size = size;
		this.chkCustomerDiscount.TabIndex = 3;
		this.chkCustomerDiscount.Text = "Cust Dis";
		this.chkCustomerDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkDiscount;
		location = new System.Drawing.Point(210, 15);
		checkBox15.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox16 = this.chkDiscount;
		size = new System.Drawing.Size(67, 18);
		checkBox16.Size = size;
		this.chkDiscount.TabIndex = 2;
		this.chkDiscount.Text = "Dis";
		this.chkDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkAdjDiscount;
		location = new System.Drawing.Point(114, 15);
		checkBox17.Location = location;
		this.chkAdjDiscount.Name = "chkAdjDiscount";
		System.Windows.Forms.CheckBox checkBox18 = this.chkAdjDiscount;
		size = new System.Drawing.Size(86, 18);
		checkBox18.Size = size;
		this.chkAdjDiscount.TabIndex = 1;
		this.chkAdjDiscount.Text = "Adj Dis";
		this.chkAdjDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkMktDiscount;
		location = new System.Drawing.Point(6, 15);
		checkBox19.Location = location;
		this.chkMktDiscount.Name = "chkMktDiscount";
		System.Windows.Forms.CheckBox checkBox20 = this.chkMktDiscount;
		size = new System.Drawing.Size(101, 17);
		checkBox20.Size = size;
		this.chkMktDiscount.TabIndex = 0;
		this.chkMktDiscount.Text = "Mkt Dis";
		this.chkMktDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox21 = this.chkProductDetail;
		location = new System.Drawing.Point(877, 28);
		checkBox21.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox22 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 18);
		checkBox22.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(391, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(480, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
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
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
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
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(4, 5);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(554, 24);
		label4.Size = size;
		this.Label2.TabIndex = 9;
		this.Label2.Text = "C-12 Sales Person Wise Sales Report";
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(1, 2);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1027, 27);
		panel5.Size = size;
		this.Panel2.TabIndex = 10;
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
		location = new System.Drawing.Point(786, 30);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = this.lstSalePersonInfo;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = this.lstShopInfo;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(235, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 2;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "rptSalePersonWiseSaleReport";
		this.Text = "C-12 Sale Person Wise Sale Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox8.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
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

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				if (rdbSummarywithVAT.Checked)
				{
					GridEXGroup gridEXGroup = new GridEXGroup();
					gridEXGroup.Column = grdAllRecords.RootTable.Columns[1];
					gridEXGroup.AllowRemove = false;
					if (grdAllRecords.RootTable.Groups.Count == 0)
					{
						grdAllRecords.RootTable.Groups.Add(gridEXGroup);
					}
				}
				else if (grdAllRecords.RootTable.Groups.Count > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[13].Visible = false;
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[25].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[26].AggregateFunction = AggregateFunction.Sum;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IH_OrderType").ToLower(), "false", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[28].Visible = false;
					grdAllRecords.RootTable.Columns[27].Visible = false;
					grdAllRecords.RootTable.Columns[30].Visible = false;
					grdAllRecords.RootTable.Columns[29].Visible = false;
					grdAllRecords.RootTable.Columns[31].Visible = false;
					grdAllRecords.RootTable.Columns[34].Visible = false;
					grdAllRecords.RootTable.Columns[33].Visible = false;
					grdAllRecords.RootTable.Columns[36].Visible = false;
					grdAllRecords.RootTable.Columns[35].Visible = false;
					grdAllRecords.RootTable.Columns[32].Visible = false;
					grdAllRecords.RootTable.Columns[30].Caption = "Order Type";
					grdAllRecords.RootTable.Columns[31].Caption = "Buying Purpose";
				}
				grdAllRecords.RootTable.Columns[4].AllowGroup = false;
				grdAllRecords.RootTable.Columns[4].AllowRemove = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[4].AllowDrag = true;
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[4].FormatString = "hh:mm:ss tt";
				if (grdAllRecords.RootTable.Columns["Line Item"] != null)
				{
					grdAllRecords.RootTable.Columns["Line Item"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Category"] != null)
				{
					grdAllRecords.RootTable.Columns["Category"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Sub Category"] != null)
				{
					grdAllRecords.RootTable.Columns["Sub Category"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Product Group"] != null)
				{
					grdAllRecords.RootTable.Columns["Product Group"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Group"] != null)
				{
					grdAllRecords.RootTable.Columns["Group"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Not in Use"] != null)
				{
					grdAllRecords.RootTable.Columns["Not in Use"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Calender Season"] != null)
				{
					grdAllRecords.RootTable.Columns["Calender Season"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Product Gender"] != null)
				{
					grdAllRecords.RootTable.Columns["Product Gender"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Brand"] != null)
				{
					grdAllRecords.RootTable.Columns["Brand"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Acquire Type"] != null)
				{
					grdAllRecords.RootTable.Columns["Acquire Type"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Purchase Type"] != null)
				{
					grdAllRecords.RootTable.Columns["Purchase Type"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Manufacture Type"] != null)
				{
					grdAllRecords.RootTable.Columns["Manufacture Type"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Cost Type"] != null)
				{
					grdAllRecords.RootTable.Columns["Cost Type"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Supplier"] != null)
				{
					grdAllRecords.RootTable.Columns["Supplier"].Visible = false;
				}
				if (grdAllRecords.RootTable.Columns["Conversion Factor"] != null)
				{
					grdAllRecords.RootTable.Columns["Conversion Factor"].Visible = false;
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
							if (grdAllRecords.RootTable.Columns[array[num2].ToString()] == null)
							{
								grdAllRecords.RootTable.Columns.Add(array[num2].ToString());
								grdAllRecords.RootTable.Columns[array[num2].ToString()].Visible = false;
							}
							GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num2].ToString()]);
							gridEXGroup2.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup2);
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
				grdAllRecords.RootTable.Columns[18].Visible = true;
				grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[25].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[26].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[19].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[25].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[25].HeaderAlignment = TextAlignment.Far;
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[26].Visible = false;
				}
				grdAllRecords.RootTable.Columns[26].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[26].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].Bound = true;
				grdAllRecords.RootTable.Columns[19].DataMember = "NetSales";
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[20].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[20].Visible = true;
					grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
				}
				grdAllRecords.RootTable.Columns[17].Position = 19;
				grdAllRecords.RootTable.Columns[19].Position = 17;
				grdAllRecords.RootTable.Columns[23].Visible = true;
				grdAllRecords.RootTable.Columns[25].Caption = "Net Sales";
				grdAllRecords.RootTable.Columns[26].Caption = "Net Margin";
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

	public void SetConfigurationBaseSetting()
	{
		try
		{
			chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				grpShopInfo.Visible = false;
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
			else
			{
				grpShopInfo.Visible = true;
				lstShopInfo.ListItem.SelectedIndex = 0;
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

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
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
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSalesType"));
				chkCash.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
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

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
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

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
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
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			if (optDetailReport.Checked)
			{
				grdAllRecords.RootTable.Columns[7].Visible = true;
				grdAllRecords.RootTable.Columns[7].Bound = true;
				grdAllRecords.RootTable.Columns[9].Visible = true;
				grdAllRecords.RootTable.Columns[9].Bound = true;
				grdAllRecords.RootTable.Columns[10].Visible = true;
				grdAllRecords.RootTable.Columns[10].Bound = true;
				grdAllRecords.RootTable.Columns[7].Visible = true;
				grdAllRecords.RootTable.Columns[7].Bound = true;
				grdAllRecords.RootTable.Columns[8].Visible = true;
				grdAllRecords.RootTable.Columns[8].Bound = true;
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[3].Bound = true;
				grdAllRecords.RootTable.Columns[4].Visible = true;
				grdAllRecords.RootTable.Columns[4].Bound = true;
				grdAllRecords.RootTable.Columns[5].Visible = true;
				grdAllRecords.RootTable.Columns[5].Bound = true;
				grdAllRecords.RootTable.Columns[21].Visible = true;
				grdAllRecords.RootTable.Columns[21].Bound = true;
				grdAllRecords.RootTable.Columns[6].Visible = true;
				grdAllRecords.RootTable.Columns[6].Bound = true;
				grdAllRecords.RootTable.Columns[24].Visible = true;
				grdAllRecords.RootTable.Columns[24].Bound = true;
				Application.DoEvents();
				chkProductDetail.Checked = true;
				chkProductDetail.Enabled = true;
				Application.DoEvents();
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine("select tblDefShops.shop_name as Shop,  isnull(tblDefShopEmployees.field_name, '--None--') AS [Sales Person] , isnull(tblDefShopEmployees.field_code, '--None--') AS [Sales Person Code], convert(datetime , left(tblsales.sale_date , 11)) as Date ,tblsales.sale_date as Time, tblsales.sale_id as Invoice ,tblsales.cust_name as [Customer Name], tblDefProducts.Product_number AS [Product Code],");
				}
				else
				{
					stringBuilder.AppendLine("select tblDefShops.shop_name as Shop, isnull(tblDefShopEmployees.field_name, '--None--') AS [Sales Person] , isnull(tblDefShopEmployees.field_code, '--None--') AS [Sales Person Code], convert(datetime ,  left(tblsales.sale_date , 11)) as Date ,tblsales.sale_date as Time ,tblsales.sale_id as Invoice,tblsales.cust_name as [Customer Name] ,Case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], ");
				}
				Application.DoEvents();
				stringBuilder.AppendLine("tbldefproducts.item_name as [Product Name], tbldefsizes.field_name as Size, tbldefcombinitions.field_name as Colour,tblProductItem.Product_Item_ID,");
				stringBuilder.AppendLine(" isnull(tblsaleslineitems.qty,0) as Quantity, isnull((tblsaleslineitems.unit_price*tblsaleslineitems.qty),0) as Sales, ");
				stringBuilder.AppendLine("(CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' ");
				stringBuilder.AppendLine("when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS [MOP], ");
				if (chkRountDiscount.Checked)
				{
					stringBuilder.AppendLine(" Round(isnull(tblsaleslineitems.product_discount_amount,0)* isnull(tblsaleslineitems.qty,0),0) as Discount, ");
				}
				else
				{
					stringBuilder.AppendLine(" isnull(tblsaleslineitems.product_discount_amount,0)* isnull(tblsaleslineitems.qty,0) as Discount, ");
				}
				if (chkRountDiscount.Checked)
				{
					stringBuilder.AppendLine(" case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then Round(isnull(tblsaleslineitems.mem_discount_amount,0)* isnull(tblsaleslineitems.qty,0) ,0)  else Round(isnull(tblsaleslineitems.CustomerDiscount,0) * isnull(tblsaleslineitems.qty,0), 0)  end as [Member Discount] , Round(isnull(tblSalesLineItems.product_mkt_Discount,0),0) as [Mkt Discount], Round(isnull(tblSalesLineItems.product_adj_Discount,0),0) [Adj Discount] ");
				}
				else
				{
					stringBuilder.AppendLine(" case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0) as [Member Discount], isnull(tblSalesLineItems.product_mkt_Discount,0) as [Mkt Discount], isnull(tblSalesLineItems.product_adj_Discount,0) as [Adj Discount] ");
				}
				stringBuilder.AppendLine(" , case when isnull(tblSales.showtagprice,0)=0 then ");
				stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) + (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) ");
				stringBuilder.AppendLine("Else ");
				stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))   End as [Gross Sales] ");
				stringBuilder.AppendLine(", isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ) as Tax  ");
				stringBuilder.AppendLine(" ,case when isnull(tblSales.showtagprice,0)=0 then ");
				stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  ");
				stringBuilder.AppendLine("Else");
				stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)   ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  ");
				stringBuilder.AppendLine("End as [Gross Margin], isnull(tblSales.showtagprice,0) showtagprice ");
				stringBuilder.AppendLine(" , tblSalesLineItems.SPCommValue as SPCommission ");
				stringBuilder.AppendLine(" , tblsales.Nationality ");
				stringBuilder.AppendLine(" , adjustment_comments as Comments ");
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IH_OrderType").ToLower(), "true", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" ,  year(tblsales.sale_date) as year, DATEPART(iso_WEEK,tblsales.sale_date) as [Week No] ,  tblsales.CityName [City Name], tblDefOrderType.Order_Type_code [Order Type Code],tblDefBuyingpurpose.Buying_purpose_code [Buying purpose Code]");
					stringBuilder.AppendLine(" ,sm.ShopMembershipcode + '-' + CASE WHEN len(tblMemberInfo.member_no)    = 1 THEN '00000' + CONVERT(varchar(20),    tblMemberInfo.member_no)     WHEN Len(tblMemberInfo.member_no)    = 2 THEN '0000' + CONVERT(varchar(20),    tblMemberInfo.member_no)     WHEN Len(tblMemberInfo.member_no)    = 3 THEN '000' + CONVERT(varchar(20),    tblMemberInfo.member_no)     WHEN Len(tblMemberInfo.member_no)    = 4 THEN '00' + CONVERT(varchar(20),    tblMemberInfo.member_no)       WHEN Len(tblMemberInfo.member_no)     = 5 THEN '0' + CONVERT(varchar(20),    tblMemberInfo.member_no)  ELSE CONVERT(varchar(20),    tblMemberInfo.member_no)    END + '-'+  CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20),tblMemberInfo.card_duplicate_no)     ELSE CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) END as [Member Ship Code]");
					stringBuilder.AppendLine(" ,tblmemberinfo.member_dob DOB, case when  tblmemberinfo.email = null or tblmemberinfo.email  = '' then  tblsales.email else tblmemberinfo.email end Email,  case when  tblmemberinfo.phone_Mobile = null or tblmemberinfo.phone_Mobile  = '' then tblsales.MobileNumber else tblmemberinfo.phone_Mobile end [Phone Mobile],tblmemberinfo.Cust_Address Address, tblmemberinfo.customertitle Salutation");
				}
				Application.DoEvents();
				stringBuilder.AppendLine("From tblsales");
				stringBuilder.AppendLine("INNER JOIN tblsaleslineitems ON ");
				stringBuilder.AppendLine("tblsales.sale_id = tblsaleslineitems.sale_id");
				stringBuilder.AppendLine("and tblsales.shop_id = tblsaleslineitems.shop_id");
				stringBuilder.AppendLine("INNER JOIN tblDefShops ON");
				stringBuilder.AppendLine("tbldefshops.shop_id = tblsales.shop_id");
				stringBuilder.AppendLine("INNER JOIN tblproductitem on");
				Application.DoEvents();
				stringBuilder.AppendLine("tblproductitem.product_item_id = tblsaleslineitems.product_item_id");
				stringBuilder.AppendLine("INNER JOIN tbldefsizes ON");
				stringBuilder.AppendLine("tbldefsizes.size_id = tblproductitem.size_id");
				stringBuilder.AppendLine("INNER JOIN tbldefproducts on");
				stringBuilder.AppendLine("tblDefProducts.Product_ID = tblproductitem.Product_ID");
				stringBuilder.AppendLine("INNER JOIN tbldefCombinitions ON");
				stringBuilder.AppendLine("tbldefcombinitions.combinition_ID = tblproductitem.combinition_ID");
				stringBuilder.AppendLine("INNER JOIN tbldeflineitems on");
				stringBuilder.AppendLine("tbldeflineitems.line_item_id = tblDefProducts.line_item_id INNER JOIN      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id");
				if (lstShopInfo.ListItem.Items.Count == lstShopInfo.SelectedIDs.Split(',').Length)
				{
					stringBuilder.AppendLine("LEFT OUTER JOIN      tblDefShopEmployees ON  tblsaleslineitems.employee_id = tblDefShopEmployees.shop_employee_id");
				}
				else
				{
					stringBuilder.AppendLine("LEFT OUTER JOIN      tblDefShopEmployees ON tblsaleslineitems.shop_id = tblDefShopEmployees.shop_id AND tblsaleslineitems.employee_id = tblDefShopEmployees.shop_employee_id");
				}
				stringBuilder.AppendLine(" Left outer join tblmemberinfo on tblsales.member_id=tblmemberinfo.member_id and tblsales.membershopID=tblmemberinfo.shop_id ");
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IH_OrderType").ToLower(), "true", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" left outer join tblDefOrderType  on tblSales.OrderTypeID = tblDefOrderType.Order_Type_id");
					stringBuilder.AppendLine(" left outer join tblDefBuyingpurpose  on tblSales.buyingpurposeid = tblDefBuyingpurpose.Buying_purpose_id");
					stringBuilder.AppendLine(" left outer join tblDefShops sm ON tblMemberInfo.shop_id = sm.shop_id and tblsales.memberShopId = sm.shop_id");
				}
			}
			else if (optSummaryReport.Checked)
			{
				Application.DoEvents();
				chkProductDetail.Checked = false;
				chkProductDetail.Enabled = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[8].Bound = false;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[7].Bound = false;
				grdAllRecords.RootTable.Columns[3].Visible = false;
				grdAllRecords.RootTable.Columns[3].Bound = false;
				grdAllRecords.RootTable.Columns[4].Visible = false;
				grdAllRecords.RootTable.Columns[4].Bound = false;
				grdAllRecords.RootTable.Columns[5].Visible = false;
				grdAllRecords.RootTable.Columns[5].Bound = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[9].Bound = false;
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[10].Bound = false;
				grdAllRecords.RootTable.Columns[21].Visible = false;
				grdAllRecords.RootTable.Columns[21].Bound = false;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IH_OrderType").ToLower(), "false", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[6].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[6].Visible = false;
				}
				grdAllRecords.RootTable.Columns[6].Bound = false;
				grdAllRecords.RootTable.Columns[24].Visible = false;
				grdAllRecords.RootTable.Columns[24].Bound = false;
				stringBuilder.AppendLine("select tblDefShops.shop_name as Shop,  isnull(tblDefShopEmployees.field_name, '--None--') AS [Sales Person] ,isnull(tblDefShopEmployees.field_code, '--None--') AS [Sales Person Code],");
				Application.DoEvents();
				stringBuilder.AppendLine(" sum(isnull(tblsaleslineitems.qty,0)) as Quantity, sum(isnull((tblsaleslineitems.unit_price*tblsaleslineitems.qty),0)) as Sales, ");
				if (chkRountDiscount.Checked)
				{
					stringBuilder.AppendLine("  Round(isnull(SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)),0) , 0) AS Discount,  ");
				}
				else
				{
					stringBuilder.AppendLine(" isnull(SUM(isnull(tblsaleslineitems.product_discount_amount,0)* isnull(tblsaleslineitems.qty,0)),0) as Discount,  ");
				}
				if (chkRountDiscount.Checked)
				{
					stringBuilder.AppendLine(" Round(sum(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)),0 ) as [Member Discount],");
					stringBuilder.AppendLine(" Round(isnull(SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)),0) ,0) AS [Mkt Discount], ");
					stringBuilder.AppendLine(" Round(isnull(SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)),0) ,0) AS [Adj Discount] ");
				}
				else
				{
					stringBuilder.AppendLine(" sum(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) as [Member Discount],");
					stringBuilder.AppendLine(" isnull(sum(isnull(tblSalesLineItems.product_mkt_Discount,0)),0) as [Mkt Discount], ");
					stringBuilder.AppendLine(" isnull(sum(isnull(tblSalesLineItems.product_adj_Discount,0)),0) as [Adj Discount] ");
				}
				stringBuilder.AppendLine(" , case when isnull(tblSales.showtagprice,0) = 0 then ");
				stringBuilder.AppendLine(" sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) + (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))) ");
				stringBuilder.AppendLine("else sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)))  End as [Gross Sales]");
				stringBuilder.AppendLine(" , sum(isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) as Tax");
				stringBuilder.AppendLine(", case when isnull(tblSales.showtagprice,0) = 0 then ");
				stringBuilder.AppendLine(" SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) Else ");
				stringBuilder.AppendLine(" SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) End AS [Gross Margin],isnull(tblSales.showtagprice,0) showtagprice ");
				Application.DoEvents();
				stringBuilder.AppendLine(" , sum(tblSalesLineItems.SPCommValue) as SPCommission");
				stringBuilder.AppendLine(" , isnull(tblsales.Nationality,'') as Nationality ");
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IH_OrderType").ToLower(), "true", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(",  year(tblsales.sale_date) as year, DATEPART(iso_WEEK,tblsales.sale_date) as [Week No] ,  tblsales.CityName [City Name], tblDefOrderType.Order_Type_code [Order Type Code],tblDefBuyingpurpose.Buying_purpose_code [Buying purpose Code]");
					stringBuilder.AppendLine(" ,sm.ShopMembershipcode + '-' + CASE WHEN len(tblMemberInfo.member_no)    = 1 THEN '00000' + CONVERT(varchar(20),    tblMemberInfo.member_no)     WHEN Len(tblMemberInfo.member_no)    = 2 THEN '0000' + CONVERT(varchar(20),    tblMemberInfo.member_no)     WHEN Len(tblMemberInfo.member_no)    = 3 THEN '000' + CONVERT(varchar(20),    tblMemberInfo.member_no)     WHEN Len(tblMemberInfo.member_no)    = 4 THEN '00' + CONVERT(varchar(20),    tblMemberInfo.member_no)       WHEN Len(tblMemberInfo.member_no)     = 5 THEN '0' + CONVERT(varchar(20),    tblMemberInfo.member_no)  ELSE CONVERT(varchar(20),    tblMemberInfo.member_no)    END + '-'+  CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20),tblMemberInfo.card_duplicate_no)     ELSE CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) END as [Member Ship Code]");
					stringBuilder.AppendLine(" ,tblmemberinfo.member_dob DOB,case when  tblmemberinfo.email = null or tblmemberinfo.email  = '' then  tblsales.email else tblmemberinfo.email end Email,  case when  tblmemberinfo.phone_Mobile = null or tblmemberinfo.phone_Mobile  = '' then tblsales.MobileNumber else tblmemberinfo.phone_Mobile end [Phone Mobile],tblmemberinfo.Cust_Address Address, tblmemberinfo.customertitle Salutation");
				}
				stringBuilder.AppendLine("From tblsales");
				stringBuilder.AppendLine("INNER JOIN tblsaleslineitems ON ");
				stringBuilder.AppendLine("tblsales.sale_id = tblsaleslineitems.sale_id");
				stringBuilder.AppendLine("and tblsales.shop_id = tblsaleslineitems.shop_id");
				stringBuilder.AppendLine("INNER JOIN tblDefShops ON");
				stringBuilder.AppendLine("tbldefshops.shop_id = tblsales.shop_id");
				Application.DoEvents();
				stringBuilder.AppendLine("INNER JOIN tblproductitem on");
				stringBuilder.AppendLine("tblproductitem.product_item_id = tblsaleslineitems.product_item_id");
				stringBuilder.AppendLine("INNER JOIN tbldefsizes ON");
				stringBuilder.AppendLine("tbldefsizes.size_id = tblproductitem.size_id");
				stringBuilder.AppendLine("INNER JOIN tbldefproducts on");
				Application.DoEvents();
				stringBuilder.AppendLine("tblDefProducts.Product_ID = tblproductitem.Product_ID");
				stringBuilder.AppendLine("INNER JOIN tbldefcombinitions ON");
				stringBuilder.AppendLine("tbldefcombinitions.combinition_ID = tblproductitem.combinition_ID");
				stringBuilder.AppendLine("INNER JOIN tbldeflineitems on");
				stringBuilder.AppendLine("tbldeflineitems.line_item_id = tblDefProducts.line_item_id INNER JOIN      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id");
				if (lstShopInfo.ListItem.Items.Count == lstShopInfo.SelectedIDs.Split(',').Length)
				{
					stringBuilder.AppendLine("LEFT OUTER JOIN    tblDefShopEmployees ON  tblsaleslineitems.employee_id = tblDefShopEmployees.shop_employee_id");
				}
				else
				{
					stringBuilder.AppendLine("LEFT OUTER JOIN    tblDefShopEmployees ON tblsaleslineitems.shop_id = tblDefShopEmployees.shop_id AND tblsaleslineitems.employee_id = tblDefShopEmployees.shop_employee_id");
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IH_OrderType").ToLower(), "true", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" Left outer join tblmemberinfo on tblsales.member_id=tblmemberinfo.member_id and tblsales.membershopID=tblmemberinfo.shop_id ");
					stringBuilder.AppendLine(" left outer join tblDefOrderType  on tblSales.OrderTypeID = tblDefOrderType.Order_Type_id");
					stringBuilder.AppendLine(" left outer join tblDefBuyingpurpose  on tblSales.buyingpurposeid = tblDefBuyingpurpose.Buying_purpose_id");
					stringBuilder.AppendLine(" left outer join tblDefShops sm ON tblMemberInfo.shop_id = sm.shop_id  and tblsales.memberShopId = sm.shop_id");
				}
			}
			else if (rdbSummarywithVAT.Checked)
			{
				chkProductDetail.Checked = false;
				chkProductDetail.Enabled = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[8].Bound = false;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[7].Bound = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[9].Bound = false;
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[10].Bound = false;
				grdAllRecords.RootTable.Columns[5].Visible = true;
				grdAllRecords.RootTable.Columns[5].Bound = true;
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[3].Bound = true;
				grdAllRecords.RootTable.Columns[4].Visible = true;
				grdAllRecords.RootTable.Columns[4].Bound = true;
				grdAllRecords.RootTable.Columns[6].Visible = true;
				grdAllRecords.RootTable.Columns[6].Bound = true;
				grdAllRecords.RootTable.Columns[21].Visible = true;
				grdAllRecords.RootTable.Columns[21].Bound = true;
				grdAllRecords.RootTable.Columns[24].Visible = true;
				grdAllRecords.RootTable.Columns[24].Bound = true;
				stringBuilder.AppendLine("select tblDefShops.shop_name as Shop,  isnull(tblDefShopEmployees.field_name, '--None--') AS [Sales Person] ,isnull(tblDefShopEmployees.field_code, '--None--') AS [Sales Person Code], tblSales.sale_date as [Date] ,tblsales.sale_date as Time, tblSales.sale_id as [Invoice], tblsales.cust_name as [Customer Name],");
				stringBuilder.AppendLine("(CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' ");
				stringBuilder.AppendLine("when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS [MOP], ");
				stringBuilder.AppendLine(" sum(isnull(tblsaleslineitems.qty,0)) as Quantity, sum(isnull((tblsaleslineitems.taged_price*tblsaleslineitems.qty),0)) as [Sales], ");
				if (chkRountDiscount.Checked)
				{
					stringBuilder.AppendLine(" Round(SUM(isnull(tblsaleslineitems.product_discount_amount,0)* isnull(tblsaleslineitems.qty,0)),0) as Discount, ");
				}
				else
				{
					stringBuilder.AppendLine(" isnull(SUM(isnull(tblsaleslineitems.product_discount_amount,0)* isnull(tblsaleslineitems.qty,0)),0) as Discount,  ");
				}
				if (chkRountDiscount.Checked)
				{
					stringBuilder.AppendLine(" Round(sum(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)),0) as [Member Discount],");
					stringBuilder.AppendLine(" Round(isnull(sum(isnull(tblSalesLineItems.product_mkt_Discount,0)),0),0) as [Mkt Discount], ");
					stringBuilder.AppendLine(" Round(isnull(sum(isnull(tblSalesLineItems.product_adj_Discount,0)),0),0) as [Adj Discount] ");
				}
				else
				{
					stringBuilder.AppendLine(" sum(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) as [Member Discount],");
					stringBuilder.AppendLine(" isnull(sum(isnull(tblSalesLineItems.product_mkt_Discount,0)),0) as [Mkt Discount], ");
					stringBuilder.AppendLine(" isnull(sum(isnull(tblSalesLineItems.product_adj_Discount,0)),0) as [Adj Discount] ");
				}
				stringBuilder.AppendLine(" , case when isnull(tblSales.showtagprice,0) = 0 then ");
				stringBuilder.AppendLine(" sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) + (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))) ");
				stringBuilder.AppendLine("else sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)))  End as [Gross Sales]");
				stringBuilder.AppendLine(" , sum(isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) as Tax");
				stringBuilder.AppendLine(", case when isnull(tblSales.showtagprice,0) = 0 then ");
				stringBuilder.AppendLine(" SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) Else ");
				stringBuilder.AppendLine(" SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) End AS [Gross Margin],isnull(tblSales.showtagprice,0) showtagprice ");
				stringBuilder.AppendLine(" , sum(tblSalesLineItems.SPCommValue) as SPCommission");
				stringBuilder.AppendLine(" , isnull(tblsales.Nationality,'') as Nationality ");
				stringBuilder.AppendLine(" , adjustment_comments as Comments ");
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IH_OrderType").ToLower(), "true", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(",  year(tblsales.sale_date) as year, DATEPART(iso_WEEK,tblsales.sale_date) as [Week No] ,  tblsales.CityName [City Name], tblDefOrderType.Order_Type_code [Order Type Code],tblDefBuyingpurpose.Buying_purpose_code [Buying purpose Code]");
					stringBuilder.AppendLine(" ,sm.ShopMembershipcode + '-' + CASE WHEN len(tblMemberInfo.member_no)    = 1 THEN '00000' + CONVERT(varchar(20),    tblMemberInfo.member_no)     WHEN Len(tblMemberInfo.member_no)    = 2 THEN '0000' + CONVERT(varchar(20),    tblMemberInfo.member_no)     WHEN Len(tblMemberInfo.member_no)    = 3 THEN '000' + CONVERT(varchar(20),    tblMemberInfo.member_no)     WHEN Len(tblMemberInfo.member_no)    = 4 THEN '00' + CONVERT(varchar(20),    tblMemberInfo.member_no)       WHEN Len(tblMemberInfo.member_no)     = 5 THEN '0' + CONVERT(varchar(20),    tblMemberInfo.member_no)  ELSE CONVERT(varchar(20),    tblMemberInfo.member_no)    END + '-'+  CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20),tblMemberInfo.card_duplicate_no)     ELSE CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) END as [Member Ship Code]");
					stringBuilder.AppendLine(" ,tblmemberinfo.member_dob DOB,case when  tblmemberinfo.email = null or tblmemberinfo.email  = '' then  tblsales.email else tblmemberinfo.email end Email,  case when  tblmemberinfo.phone_Mobile = null or tblmemberinfo.phone_Mobile  = '' then tblsales.MobileNumber else tblmemberinfo.phone_Mobile end [Phone Mobile],tblmemberinfo.Cust_Address Address , tblmemberinfo.customertitle Salutation");
				}
				stringBuilder.AppendLine("From tblsales");
				stringBuilder.AppendLine("INNER JOIN tblsaleslineitems ON ");
				stringBuilder.AppendLine("tblsales.sale_id = tblsaleslineitems.sale_id");
				stringBuilder.AppendLine("and tblsales.shop_id = tblsaleslineitems.shop_id");
				stringBuilder.AppendLine("INNER JOIN tblDefShops ON");
				stringBuilder.AppendLine("tbldefshops.shop_id = tblsales.shop_id");
				stringBuilder.AppendLine("INNER JOIN tblproductitem on");
				stringBuilder.AppendLine("tblproductitem.product_item_id = tblsaleslineitems.product_item_id");
				stringBuilder.AppendLine("INNER JOIN tbldefsizes ON");
				stringBuilder.AppendLine("tbldefsizes.size_id = tblproductitem.size_id");
				stringBuilder.AppendLine("INNER JOIN tbldefproducts on");
				stringBuilder.AppendLine("tblDefProducts.Product_ID = tblproductitem.Product_ID");
				stringBuilder.AppendLine("INNER JOIN tbldefcombinitions ON");
				stringBuilder.AppendLine("tbldefcombinitions.combinition_ID = tblproductitem.combinition_ID");
				stringBuilder.AppendLine("INNER JOIN tbldeflineitems on");
				stringBuilder.AppendLine("tbldeflineitems.line_item_id = tblDefProducts.line_item_id INNER JOIN      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id");
				if (lstShopInfo.ListItem.Items.Count == lstShopInfo.SelectedIDs.Split(',').Length)
				{
					stringBuilder.AppendLine("LEFT OUTER JOIN      tblDefShopEmployees ON tblsaleslineitems.employee_id = tblDefShopEmployees.shop_employee_id");
				}
				else
				{
					stringBuilder.AppendLine("LEFT OUTER JOIN      tblDefShopEmployees ON tblsaleslineitems.shop_id = tblDefShopEmployees.shop_id AND tblsaleslineitems.employee_id = tblDefShopEmployees.shop_employee_id");
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IH_OrderType").ToLower(), "true", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" Left outer join tblmemberinfo on tblsales.member_id=tblmemberinfo.member_id and tblsales.membershopID=tblmemberinfo.shop_id ");
					stringBuilder.AppendLine(" left outer join tblDefOrderType  on tblSales.OrderTypeID = tblDefOrderType.Order_Type_id");
					stringBuilder.AppendLine(" left outer join tblDefBuyingpurpose  on tblSales.buyingpurposeid = tblDefBuyingpurpose.Buying_purpose_id");
					stringBuilder.AppendLine(" left outer join tblDefShops sm ON tblMemberInfo.shop_id = sm.shop_id and tblsales.memberShopId = sm.shop_id ");
				}
			}
			stringBuilder.AppendLine(" Where 1=1 ");
			if (Operators.CompareString(lstShopInfo.SelectedIDs, string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblsales.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
			}
			stringBuilder.AppendLine(" AND tblDefProductPrice.End_date Is Null");
			if (Operators.CompareString(lstSalePersonInfo.SelectedIDs, string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblsaleslineitems.employee_id IN ( " + lstSalePersonInfo.SelectedIDs + " )");
			}
			if (optSales.Checked)
			{
				stringBuilder.AppendLine(" AND tblsaleslineitems.qty >= 0");
			}
			else if (optReturn.Checked)
			{
				stringBuilder.AppendLine(" AND tblsaleslineitems.qty < 0");
			}
			if (!chkCash.Checked & !chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and (tblSales.isMixSale =1)  ");
			}
			else if (!chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and (tblSales.credit_card_id is Null) And (isCreditSale = 1) and (tblSales.isMixSale  =0 or tblSales.isMixSale is null)");
			}
			else if (!chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and  ((isCreditSale =1 ) Or (tblSales.isMixSale  =1))");
			}
			else if (!chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and (tblSales.credit_card_id is Not Null) and (tblSales.isMixSale  =0 or tblSales.isMixSale is null)");
			}
			else if (!chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and ((tblSales.credit_card_id is Not Null)Or (tblSales.isMixSale  =1) )");
			}
			else if (!chkCash.Checked & chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and( ((tblSales.credit_card_id is Not Null)Or (isCreditSale = 1)) and (tblSales.isMixSale  =0 or tblSales.isMixSale is null))  ");
			}
			else if (!chkCash.Checked & chkCreditCard.Checked & chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and ((tblSales.credit_card_id is Not Null)Or (isCreditSale = 1)Or (tblSales.isMixSale  =1)) ");
			}
			else if (chkCash.Checked & !chkCreditCard.Checked & !chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and ((tblSales.credit_card_id is Null) AND ((isCreditSale =0 )OR (isCreditSale Is Null )) and (tblSales.isMixSale  =0 or tblSales.isMixSale is null))  ");
			}
			else if (chkCash.Checked & !chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and ((tblSales.credit_card_id is Null) AND ((isCreditSale =0 )OR (isCreditSale Is Null )) or (tblSales.isMixSale  =1))  ");
			}
			else if (chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and (tblSales.credit_card_id is Null)  and (tblSales.isMixSale  =0 or tblSales.isMixSale is null)  ");
			}
			else if (chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and (tblSales.credit_card_id is Null or tblsales.ismixsale = 1) ");
			}
			else if (chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and  (tblSales.isMixSale  =0 or tblSales.isMixSale is null) and ((isCreditSale =0 )OR (isCreditSale Is Null ))  ");
			}
			else if (chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and ((isCreditSale =0 )OR (isCreditSale Is Null )) ");
			}
			else if (chkCash.Checked & chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and (tblSales.isMixSale  =0 or tblSales.isMixSale is null ) ");
			}
			stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString);
			Application.DoEvents();
			if (Operators.CompareString(txtCustomerCode.txtCustomerCode.Text, string.Empty, TextCompare: false) != 0)
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine("tblsales.member_ID =" + Conversions.ToString(txtCustomerCode.CustomerID) + " and tblsales.MemberShopid =" + Conversions.ToString(txtCustomerCode.SelectedCustomerShopID) + "");
				}
				else
				{
					stringBuilder.AppendLine(" And tblsales.member_ID =" + Conversions.ToString(txtCustomerCode.CustomerID) + " and tblsales.MemberShopid =" + Conversions.ToString(txtCustomerCode.SelectedCustomerShopID) + "");
				}
			}
			Application.DoEvents();
			if (stringBuilder.Length == 0)
			{
				if (optSummaryReport.Checked)
				{
					stringBuilder.AppendLine("group by tblDefShops.shop_name, tblDefShopEmployees.field_name,tblDefShopEmployees.field_code, tblSales.showtagprice");
					stringBuilder.AppendLine(" Order by tbldefshops.shop_name,tblDefShopEmployees.field_name ");
				}
				else if (rdbSummarywithVAT.Checked)
				{
					stringBuilder.AppendLine("group by tblDefShops.shop_name, tblDefShopEmployees.field_name,tblDefShopEmployees.field_code,tblSales.sale_id,tblSales.sale_date, tblSales.isMixSale, tblSales.credit_card_id, tblsales.isCreditSale, tblsales.cust_name, tblSales.showtagprice");
					stringBuilder.AppendLine(" Order by tbldefshops.shop_name,tblDefShopEmployees.field_name,tblSales.sale_id ,tblSales.sale_date ");
				}
				else
				{
					stringBuilder.AppendLine(" Order by tbldefshops.shop_name,tblDefShopEmployees.field_name ,tblsales.sale_id,LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10)");
				}
			}
			else
			{
				try
				{
					decimal num = Convert.ToDecimal(global::Utility.Utility.GetSystemConfigurationValue("BusinessHour"));
					if (decimal.Compare(num, 0m) > 0)
					{
						DateTime dateTime = new DateTime(dtpFromDate.Value.Year, dtpFromDate.Value.Month, dtpFromDate.Value.Day, 0, 0, 0);
						DateTime dateTime2 = new DateTime(dtpToDate.Value.Year, dtpToDate.Value.Month, dtpToDate.Value.Day, 23, 59, 59);
						dateTime = dateTime.AddHours(Convert.ToDouble(num));
						dateTime2 = dateTime2.AddHours(Convert.ToDouble(num));
						stringBuilder.AppendLine(" And  tblSales.sale_date between '" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dateTime2.ToString("yyyy-MM-dd HH:mm:ss") + "' ");
					}
					else
					{
						stringBuilder.AppendLine(" And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					stringBuilder.AppendLine(" And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
					ProjectData.ClearProjectError();
				}
				if (optSummaryReport.Checked)
				{
					stringBuilder.AppendLine("group by tblDefShops.shop_name, tblDefShopEmployees.field_name,tblDefShopEmployees.field_code, tblSales.showtagprice");
					stringBuilder.AppendLine(", isnull(tblSales.Nationality,'') ");
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IH_OrderType").ToLower(), "true", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(",tblsales.sale_date, tblsales.CityName, tblDefOrderType.Order_Type_code,tblDefBuyingpurpose.Buying_purpose_code");
						stringBuilder.AppendLine(", tblmemberinfo.member_dob,tblmemberinfo.email ,tblmemberinfo.phone_Mobile,tblmemberinfo.Cust_Address,sm.ShopMembershipcode,tblMemberInfo.member_no,tblMemberInfo.card_duplicate_no, tblmemberinfo.customertitle,tblsales.Email,tblsales.MobileNumber ");
					}
					stringBuilder.AppendLine(" Order by tbldefshops.shop_name,tblDefShopEmployees.field_name ");
				}
				else if (rdbSummarywithVAT.Checked)
				{
					stringBuilder.AppendLine("group by tblDefShops.shop_name, tblDefShopEmployees.field_name,tblDefShopEmployees.field_code,tblSales.sale_id,tblSales.sale_date, tblSales.isMixSale, tblSales.credit_card_id, tblsales.isCreditSale, tblsales.cust_name, tblSales.showtagprice");
					stringBuilder.AppendLine(", isnull(tblSales.Nationality,'') ");
					stringBuilder.AppendLine(" , adjustment_comments ");
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IH_OrderType").ToLower(), "true", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(",tblsales.sale_date, tblsales.CityName, tblDefOrderType.Order_Type_code,tblDefBuyingpurpose.Buying_purpose_code");
						stringBuilder.AppendLine(", tblmemberinfo.member_dob,tblmemberinfo.email ,tblmemberinfo.phone_Mobile,tblmemberinfo.Cust_Address,sm.ShopMembershipcode,tblMemberInfo.member_no,tblMemberInfo.card_duplicate_no, tblmemberinfo.customertitle,tblsales.Email,tblsales.MobileNumber ");
					}
					stringBuilder.AppendLine(" Order by tbldefshops.shop_name,tblDefShopEmployees.field_name ");
				}
				else
				{
					stringBuilder.AppendLine(" Order by tbldefshops.shop_name,tblDefShopEmployees.field_name ,tblsales.sale_id,LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10)");
				}
			}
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
			Application.DoEvents();
			dataTable.Columns.Add(new DataColumn("NetSales", typeof(double)));
			dataTable.Columns["NetSales"].Expression = "iif(showtagprice= 'True', (isnull([Sales],0) - (isnull([Discount],0) + isnull([Member Discount],0) + isnull([MKT Discount],0) - isnull([Adj Discount],0)) ) - isnull(Tax,0) ,isnull([Sales],0) - (isnull([Discount],0) + isnull([Member Discount],0) + isnull([MKT Discount],0) - isnull([Adj Discount],0)))";
			dataTable.Columns.Add(new DataColumn("NetSalesAmount", typeof(double)));
			dataTable.Columns["NetSalesAmount"].Expression = "isnull([NetSales],0)-isnull(SPCommission,0)";
			dataTable.Columns.Add(new DataColumn("NetMargin", typeof(double)));
			dataTable.Columns["NetMargin"].Expression = "isnull([Gross Margin],0)-isnull(SPCommission,0)";
			grdAllRecords.DataSource = dataTable;
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					TabCategoryWiseSalesReport.SelectTab(TabPgResult);
					Cursor = Cursors.Default;
					Application.DoEvents();
					ApplyGridSettings();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					chkProductDetail_CheckedChanged(chkDiscount, null);
					chkProductDetail_CheckedChanged(chkAdjDiscount, null);
					chkProductDetail_CheckedChanged(chkMktDiscount, null);
					chkProductDetail_CheckedChanged(chkCustomerDiscount, null);
					chkProductDetail_CheckedChanged(chkProductDetail, null);
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Sales Person Performace Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
					ModUtlGlobalFunctions.EndProgressBar(this);
				}
				else
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					Cursor = Cursors.Default;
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
		}
	}

	private void rptSalePersonWiseSaleReport_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmSalePersonWiseSalesReport_Load(object sender, EventArgs e)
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
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSalePersonWiseSalesReport_Activated(object sender, EventArgs e)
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

	private void optDetailReport_CheckedChanged(object sender, EventArgs e)
	{
		chkProductGroup.Visible = optDetailReport.Checked;
		chkProductGroup.Checked = false;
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "C-12 Sales person wise sale report");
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

	private void frmSalePersonWiseSalesReport_Resize(object sender, EventArgs e)
	{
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

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			uiListControl uiListControl2 = (uiListControl)sender;
			string name = uiListControl2.Name;
			if (Operators.CompareString(name, lstShopInfo.Name, TextCompare: false) != 0)
			{
				return;
			}
			if (Operators.CompareString(e.IDs, string.Empty, TextCompare: false) == 0)
			{
				lstSalePersonInfo.ListItem.DataSource = null;
				return;
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString()]).Copy(), "[Shop ID] IN ( " + e.IDs + " ) AND  [Is Sales Person] = '1' AND [End Date] IS NULL");
			if (filterDataFromDataTable != null)
			{
				if (filterDataFromDataTable.Count != 0)
				{
					if (Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["Shop Employee Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
					{
						filterDataFromDataTable.Table.Rows.RemoveAt(0);
					}
					lstSalePersonInfo.ListItem.DataSource = null;
					lstSalePersonInfo.ListItem.DisplayMember = "Shop Employee Name";
					lstSalePersonInfo.ListItem.ValueMember = "Shop Employee ID";
					lstSalePersonInfo.ListItem.DataSource = filterDataFromDataTable;
					if (lstSalePersonInfo.ListItem.Items.Count > 0)
					{
						lstSalePersonInfo.ListItem.SelectedIndex = 0;
					}
				}
				else
				{
					lstSalePersonInfo.ListItem.DataSource = null;
				}
			}
			else
			{
				lstSalePersonInfo.ListItem.DataSource = null;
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			string name = checkBox.Name;
			if (Operators.CompareString(name, chkProductDetail.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[8].Visible = checkBox.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[9].Visible = checkBox.Checked;
					grdAllRecords.RootTable.Columns[10].Visible = checkBox.Checked;
				}
			}
			else if (Operators.CompareString(name, chkMktDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[15].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkAdjDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[16].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[13].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkCustomerDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[14].Visible = checkBox.Checked;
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
			}
			else
			{
				txtCustomerCode.txtCustomerCode.Text = Conversions.ToString(tbl.Rows.Find(txtCustomerCode.Name)["Key_Values"]);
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

	private void dtpFromDate_ValueChanged(object sender, EventArgs e)
	{
	}

	private void TabCategoryWiseSalesReport_SelectedIndexChanged(object sender, EventArgs e)
	{
	}
}
