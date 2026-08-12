using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class rptShopSalesReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		Shop = 0,
		POS = 1,
		SaleDate = 2,
		SaleTime = 3,
		Invoice = 4,
		Customer_name = 5,
		ProductCode = 6,
		ProductName = 7,
		Size = 8,
		Colour = 9,
		RetailPrice = 10,
		Quantity = 11,
		Sales = 12,
		Discount = 13,
		CustDiscount = 14,
		MktDiscount = 15,
		AdjDiscount = 16,
		Cash = 17,
		Card = 18,
		gftCardAmt = 19,
		NetSales = 20,
		PicName = 35,
		Pic = 36,
		Comments = 38,
		BatchNo = 39,
		MOP = 40,
		TechnicalDetail = 41,
		Day = 42,
		Cost = 43,
		GrossMargin = 44,
		CreditSale = 45,
		GrossSale = 46,
		Tax = 47,
		TaxCode = 48,
		TaxCategory = 49,
		ConversionFactor = 50,
		OfflineSale = 51,
		IsDiscounted = 52,
		SecondaryCost = 53,
		ReturnReason = 54,
		AdditionalComments = 55,
		DiscountName = 56,
		ReturnNo = 57,
		CustomerOrderNo = 58,
		IsVoided = 59,
		AdjustmentReason = 60,
		MobileNumber = 61,
		RestaurantType = 62
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabShopSalesReport")]
	private TabControl _TabShopSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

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

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("txtInvoiceTo")]
	private TextBox _txtInvoiceTo;

	[AccessedThroughProperty("txtInvoiceFrom")]
	private TextBox _txtInvoiceFrom;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("chkCashCard")]
	private CheckBox _chkCashCard;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("chkCustCredit")]
	private CheckBox _chkCustCredit;

	[AccessedThroughProperty("chkCreditCard")]
	private CheckBox _chkCreditCard;

	[AccessedThroughProperty("chkCash")]
	private CheckBox _chkCash;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("txtCustomerCode")]
	private uiCtrlCustomerCode _txtCustomerCode;

	[AccessedThroughProperty("cboPOS")]
	private ComboBox _cboPOS;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("optSalesReturn")]
	private RadioButton _optSalesReturn;

	[AccessedThroughProperty("optReturn")]
	private RadioButton _optReturn;

	[AccessedThroughProperty("optSales")]
	private RadioButton _optSales;

	[AccessedThroughProperty("optSummaryReport")]
	private RadioButton _optSummaryReport;

	[AccessedThroughProperty("optDetailReport")]
	private RadioButton _optDetailReport;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("chkCustomerDiscount")]
	private CheckBox _chkCustomerDiscount;

	[AccessedThroughProperty("chkDiscount")]
	private CheckBox _chkDiscount;

	[AccessedThroughProperty("chkAdjDiscount")]
	private CheckBox _chkAdjDiscount;

	[AccessedThroughProperty("chkMktDiscount")]
	private CheckBox _chkMktDiscount;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("chkRountDiscount")]
	private CheckBox _chkRountDiscount;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("chkPic")]
	private CheckBox _chkPic;

	[AccessedThroughProperty("btnprint1")]
	private Button _btnprint1;

	[AccessedThroughProperty("grpDiscount")]
	private GroupBox _grpDiscount;

	[AccessedThroughProperty("cmbDiscount")]
	private ComboBox _cmbDiscount;

	[AccessedThroughProperty("chkComments")]
	private CheckBox _chkComments;

	[AccessedThroughProperty("optOrderAlteration")]
	private RadioButton _optOrderAlteration;

	[AccessedThroughProperty("chkBatchNo")]
	private CheckBox _chkBatchNo;

	[AccessedThroughProperty("txtBatchNo")]
	private TextBox _txtBatchNo;

	[AccessedThroughProperty("lblBatchNO")]
	private Label _lblBatchNO;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("grpTimeRange")]
	private GroupBox _grpTimeRange;

	[AccessedThroughProperty("dtpToTime")]
	private DateTimePicker _dtpToTime;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpFromTime")]
	private DateTimePicker _dtpFromTime;

	[AccessedThroughProperty("chkTimeRange")]
	private CheckBox _chkTimeRange;

	[AccessedThroughProperty("grpPOS")]
	private GroupBox _grpPOS;

	[AccessedThroughProperty("chkOptimize")]
	private CheckBox _chkOptimize;

	[AccessedThroughProperty("chkDateTime")]
	private CheckBox _chkDateTime;

	[AccessedThroughProperty("ChkOfflineTill")]
	private CheckBox _ChkOfflineTill;

	[AccessedThroughProperty("chkGroupDisPrds")]
	private CheckBox _chkGroupDisPrds;

	[AccessedThroughProperty("ChkReturnReason")]
	private CheckBox _ChkReturnReason;

	[AccessedThroughProperty("GrpRestaurantType")]
	private GroupBox _GrpRestaurantType;

	[AccessedThroughProperty("cmbRestaurantType")]
	private ComboBox _cmbRestaurantType;

	[AccessedThroughProperty("chkCurrency")]
	private CheckBox _chkCurrency;

	[AccessedThroughProperty("btnprint2")]
	private Button _btnprint2;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("ToolTip2")]
	private ToolTip _ToolTip2;

	private NameValueCollection mobjControlList;

	private string strQry;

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
			EventHandler value2 = TabShopSalesReport_SelectedIndexChanged;
			if (_TabShopSalesReport != null)
			{
				_TabShopSalesReport.SelectedIndexChanged -= value2;
			}
			_TabShopSalesReport = value;
			if (_TabShopSalesReport != null)
			{
				_TabShopSalesReport.SelectedIndexChanged += value2;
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
			RowLoadEventHandler value2 = grdAllRecords_FormattingRow;
			RowActionEventHandler value3 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.FormattingRow -= value2;
				_grdAllRecords.RowDoubleClick -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.FormattingRow += value2;
				_grdAllRecords.RowDoubleClick += value3;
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

	internal virtual Button btnprint1
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnprint1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnprint_Click;
			if (_btnprint1 != null)
			{
				_btnprint1.Click -= value2;
			}
			_btnprint1 = value;
			if (_btnprint1 != null)
			{
				_btnprint1.Click += value2;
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

	internal virtual ComboBox cmbDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDiscount = value;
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

	internal virtual RadioButton optOrderAlteration
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOrderAlteration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optOrderAlteration = value;
		}
	}

	internal virtual CheckBox chkBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkBatchNo_CheckedChanged;
			if (_chkBatchNo != null)
			{
				_chkBatchNo.CheckedChanged -= value2;
			}
			_chkBatchNo = value;
			if (_chkBatchNo != null)
			{
				_chkBatchNo.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBatchNo = value;
		}
	}

	internal virtual Label lblBatchNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBatchNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBatchNO = value;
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

	internal virtual GroupBox grpTimeRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpTimeRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpTimeRange = value;
		}
	}

	internal virtual DateTimePicker dtpToTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToTime = value;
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

	internal virtual DateTimePicker dtpFromTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromTime = value;
		}
	}

	internal virtual CheckBox chkTimeRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTimeRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductDetail_CheckedChanged;
			if (_chkTimeRange != null)
			{
				_chkTimeRange.CheckedChanged -= value2;
			}
			_chkTimeRange = value;
			if (_chkTimeRange != null)
			{
				_chkTimeRange.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPOS = value;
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

	internal virtual CheckBox chkDateTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDateTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductDetail_CheckedChanged;
			if (_chkDateTime != null)
			{
				_chkDateTime.CheckedChanged -= value2;
			}
			_chkDateTime = value;
			if (_chkDateTime != null)
			{
				_chkDateTime.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox ChkOfflineTill
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkOfflineTill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkOfflineTill_CheckedChanged;
			if (_ChkOfflineTill != null)
			{
				_ChkOfflineTill.CheckedChanged -= value2;
			}
			_ChkOfflineTill = value;
			if (_ChkOfflineTill != null)
			{
				_ChkOfflineTill.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkGroupDisPrds
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGroupDisPrds;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkGroupDisPrds_CheckedChanged;
			if (_chkGroupDisPrds != null)
			{
				_chkGroupDisPrds.CheckedChanged -= value2;
			}
			_chkGroupDisPrds = value;
			if (_chkGroupDisPrds != null)
			{
				_chkGroupDisPrds.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox ChkReturnReason
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkReturnReason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkReturnReason_CheckedChanged;
			if (_ChkReturnReason != null)
			{
				_ChkReturnReason.CheckedChanged -= value2;
			}
			_ChkReturnReason = value;
			if (_ChkReturnReason != null)
			{
				_ChkReturnReason.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox GrpRestaurantType
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpRestaurantType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpRestaurantType = value;
		}
	}

	internal virtual ComboBox cmbRestaurantType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbRestaurantType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbRestaurantType = value;
		}
	}

	internal virtual CheckBox chkCurrency
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCurrency;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCurrency = value;
		}
	}

	internal virtual Button btnprint2
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnprint2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnprint2_Click;
			if (_btnprint2 != null)
			{
				_btnprint2.Click -= value2;
			}
			_btnprint2 = value;
			if (_btnprint2 != null)
			{
				_btnprint2.Click += value2;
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

	internal virtual ToolTip ToolTip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip2 = value;
		}
	}

	public rptShopSalesReport()
	{
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
		base.Resize += frmShopSalesReport_Resize;
		base.FormClosing += rptShopSalesReport_FormClosing;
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
		this.components = new System.ComponentModel.Container();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.rptShopSalesReport));
		this.TabShopSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.optSummaryReport = new System.Windows.Forms.RadioButton();
		this.optDetailReport = new System.Windows.Forms.RadioButton();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.optOrderAlteration = new System.Windows.Forms.RadioButton();
		this.optSalesReturn = new System.Windows.Forms.RadioButton();
		this.optReturn = new System.Windows.Forms.RadioButton();
		this.optSales = new System.Windows.Forms.RadioButton();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GrpRestaurantType = new System.Windows.Forms.GroupBox();
		this.cmbRestaurantType = new System.Windows.Forms.ComboBox();
		this.grpTimeRange = new System.Windows.Forms.GroupBox();
		this.chkTimeRange = new System.Windows.Forms.CheckBox();
		this.dtpToTime = new System.Windows.Forms.DateTimePicker();
		this.Label4 = new System.Windows.Forms.Label();
		this.dtpFromTime = new System.Windows.Forms.DateTimePicker();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.chkRountDiscount = new System.Windows.Forms.CheckBox();
		this.grpDiscount = new System.Windows.Forms.GroupBox();
		this.cmbDiscount = new System.Windows.Forms.ComboBox();
		this.grpPOS = new System.Windows.Forms.GroupBox();
		this.cboPOS = new System.Windows.Forms.ComboBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.txtCustomerCode = new Candela.uiCtrlCustomerCode();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkCashCard = new System.Windows.Forms.CheckBox();
		this.chkCustCredit = new System.Windows.Forms.CheckBox();
		this.chkCreditCard = new System.Windows.Forms.CheckBox();
		this.chkCash = new System.Windows.Forms.CheckBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.txtInvoiceTo = new System.Windows.Forms.TextBox();
		this.txtInvoiceFrom = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.chkDateTime = new System.Windows.Forms.CheckBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkCurrency = new System.Windows.Forms.CheckBox();
		this.txtBatchNo = new System.Windows.Forms.TextBox();
		this.lblBatchNO = new System.Windows.Forms.Label();
		this.chkPic = new System.Windows.Forms.CheckBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.ChkReturnReason = new System.Windows.Forms.CheckBox();
		this.chkGroupDisPrds = new System.Windows.Forms.CheckBox();
		this.ChkOfflineTill = new System.Windows.Forms.CheckBox();
		this.chkBatchNo = new System.Windows.Forms.CheckBox();
		this.chkCustomerDiscount = new System.Windows.Forms.CheckBox();
		this.chkComments = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.chkAdjDiscount = new System.Windows.Forms.CheckBox();
		this.chkMktDiscount = new System.Windows.Forms.CheckBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnprint2 = new System.Windows.Forms.Button();
		this.chkOptimize = new System.Windows.Forms.CheckBox();
		this.btnprint1 = new System.Windows.Forms.Button();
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
		this.Label3 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.ToolTip2 = new System.Windows.Forms.ToolTip(this.components);
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.TabShopSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GrpRestaurantType.SuspendLayout();
		this.grpTimeRange.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.grpDiscount.SuspendLayout();
		this.grpPOS.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.TabShopSalesReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabShopSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabShopSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabShopSalesReport = this.TabShopSalesReport;
		System.Drawing.Point location = new System.Drawing.Point(0, 33);
		tabShopSalesReport.Location = location;
		System.Windows.Forms.TabControl tabShopSalesReport2 = this.TabShopSalesReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabShopSalesReport2.Margin = margin;
		this.TabShopSalesReport.Name = "TabShopSalesReport";
		System.Windows.Forms.TabControl tabShopSalesReport3 = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabShopSalesReport3.Padding = location;
		this.TabShopSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopSalesReport4 = this.TabShopSalesReport;
		System.Drawing.Size size = new System.Drawing.Size(1028, 525);
		tabShopSalesReport4.Size = size;
		this.TabShopSalesReport.TabIndex = 0;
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
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(778, 456);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(235, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox13.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox13.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox13.Controls.Add(this.optSummaryReport);
		this.GroupBox13.Controls.Add(this.optDetailReport);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox13;
		location = new System.Drawing.Point(538, 456);
		groupBox.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox13;
		size = new System.Drawing.Size(234, 38);
		groupBox2.Size = size;
		this.GroupBox13.TabIndex = 4;
		this.GroupBox13.TabStop = false;
		this.GroupBox13.Text = "View Option";
		System.Windows.Forms.RadioButton radioButton = this.optSummaryReport;
		location = new System.Drawing.Point(116, 11);
		radioButton.Location = location;
		this.optSummaryReport.Name = "optSummaryReport";
		System.Windows.Forms.RadioButton radioButton2 = this.optSummaryReport;
		size = new System.Drawing.Size(113, 24);
		radioButton2.Size = size;
		this.optSummaryReport.TabIndex = 1;
		this.optSummaryReport.Text = "Summary Report";
		this.optSummaryReport.UseVisualStyleBackColor = true;
		this.optDetailReport.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optDetailReport;
		location = new System.Drawing.Point(6, 14);
		radioButton3.Location = location;
		this.optDetailReport.Name = "optDetailReport";
		System.Windows.Forms.RadioButton radioButton4 = this.optDetailReport;
		size = new System.Drawing.Size(104, 18);
		radioButton4.Size = size;
		this.optDetailReport.TabIndex = 0;
		this.optDetailReport.TabStop = true;
		this.optDetailReport.Text = "Detail Report";
		this.optDetailReport.UseVisualStyleBackColor = true;
		this.GroupBox12.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.optOrderAlteration);
		this.GroupBox12.Controls.Add(this.optSalesReturn);
		this.GroupBox12.Controls.Add(this.optReturn);
		this.GroupBox12.Controls.Add(this.optSales);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox12;
		location = new System.Drawing.Point(5, 456);
		groupBox3.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox12;
		size = new System.Drawing.Size(529, 38);
		groupBox4.Size = size;
		this.GroupBox12.TabIndex = 3;
		this.GroupBox12.TabStop = false;
		System.Windows.Forms.RadioButton radioButton5 = this.optOrderAlteration;
		location = new System.Drawing.Point(340, 11);
		radioButton5.Location = location;
		this.optOrderAlteration.Name = "optOrderAlteration";
		System.Windows.Forms.RadioButton radioButton6 = this.optOrderAlteration;
		size = new System.Drawing.Size(182, 24);
		radioButton6.Size = size;
		this.optOrderAlteration.TabIndex = 3;
		this.optOrderAlteration.Text = "Customer Order && Alteration Only";
		this.optOrderAlteration.UseVisualStyleBackColor = true;
		this.optSalesReturn.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optSalesReturn;
		location = new System.Drawing.Point(6, 11);
		radioButton7.Location = location;
		this.optSalesReturn.Name = "optSalesReturn";
		System.Windows.Forms.RadioButton radioButton8 = this.optSalesReturn;
		size = new System.Drawing.Size(100, 24);
		radioButton8.Size = size;
		this.optSalesReturn.TabIndex = 0;
		this.optSalesReturn.TabStop = true;
		this.optSalesReturn.Text = "Sales &&  Return";
		this.optSalesReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optReturn;
		location = new System.Drawing.Point(230, 11);
		radioButton9.Location = location;
		this.optReturn.Name = "optReturn";
		System.Windows.Forms.RadioButton radioButton10 = this.optReturn;
		size = new System.Drawing.Size(95, 24);
		radioButton10.Size = size;
		this.optReturn.TabIndex = 2;
		this.optReturn.Text = "Returns Only";
		this.optReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optSales;
		location = new System.Drawing.Point(121, 11);
		radioButton11.Location = location;
		this.optSales.Name = "optSales";
		System.Windows.Forms.RadioButton radioButton12 = this.optSales;
		size = new System.Drawing.Size(94, 24);
		radioButton12.Size = size;
		this.optSales.TabIndex = 1;
		this.optSales.Text = "Sales Only";
		this.optSales.UseVisualStyleBackColor = true;
		this.grpShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.chkProductGroup);
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox5 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox5.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox6 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 448);
		groupBox6.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.chkProductGroup.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(6, 425);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 13;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 9);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.OnlyReplicatedShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 400);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GrpRestaurantType);
		this.GroupBox3.Controls.Add(this.grpTimeRange);
		this.GroupBox3.Controls.Add(this.GroupBox7);
		this.GroupBox3.Controls.Add(this.grpDiscount);
		this.GroupBox3.Controls.Add(this.grpPOS);
		this.GroupBox3.Controls.Add(this.GroupBox9);
		this.GroupBox3.Controls.Add(this.GroupBox6);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(767, 105);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GrpRestaurantType.BackColor = System.Drawing.SystemColors.Control;
		this.GrpRestaurantType.Controls.Add(this.cmbRestaurantType);
		System.Windows.Forms.GroupBox grpRestaurantType = this.GrpRestaurantType;
		location = new System.Drawing.Point(635, 9);
		grpRestaurantType.Location = location;
		this.GrpRestaurantType.Name = "GrpRestaurantType";
		System.Windows.Forms.GroupBox grpRestaurantType2 = this.GrpRestaurantType;
		size = new System.Drawing.Size(129, 43);
		grpRestaurantType2.Size = size;
		this.GrpRestaurantType.TabIndex = 5;
		this.GrpRestaurantType.TabStop = false;
		this.GrpRestaurantType.Text = "Restaurant Type";
		this.GrpRestaurantType.Visible = false;
		this.cmbRestaurantType.AccessibleDescription = "Text";
		this.cmbRestaurantType.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmbRestaurantType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbRestaurantType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbRestaurantType;
		location = new System.Drawing.Point(7, 16);
		comboBox.Location = location;
		this.cmbRestaurantType.Name = "cmbRestaurantType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbRestaurantType;
		size = new System.Drawing.Size(114, 21);
		comboBox2.Size = size;
		this.cmbRestaurantType.TabIndex = 0;
		this.grpTimeRange.BackColor = System.Drawing.SystemColors.Control;
		this.grpTimeRange.Controls.Add(this.chkTimeRange);
		this.grpTimeRange.Controls.Add(this.dtpToTime);
		this.grpTimeRange.Controls.Add(this.Label4);
		this.grpTimeRange.Controls.Add(this.dtpFromTime);
		System.Windows.Forms.GroupBox groupBox9 = this.grpTimeRange;
		location = new System.Drawing.Point(0, 53);
		groupBox9.Location = location;
		this.grpTimeRange.Name = "grpTimeRange";
		System.Windows.Forms.GroupBox groupBox10 = this.grpTimeRange;
		size = new System.Drawing.Size(239, 43);
		groupBox10.Size = size;
		this.grpTimeRange.TabIndex = 6;
		this.grpTimeRange.TabStop = false;
		this.grpTimeRange.Text = "Time Range";
		System.Windows.Forms.CheckBox checkBox3 = this.chkTimeRange;
		location = new System.Drawing.Point(73, -2);
		checkBox3.Location = location;
		this.chkTimeRange.Name = "chkTimeRange";
		System.Windows.Forms.CheckBox checkBox4 = this.chkTimeRange;
		size = new System.Drawing.Size(19, 18);
		checkBox4.Size = size;
		this.chkTimeRange.TabIndex = 3;
		this.chkTimeRange.UseVisualStyleBackColor = true;
		this.dtpToTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToTime;
		location = new System.Drawing.Point(127, 17);
		dateTimePicker.Location = location;
		this.dtpToTime.Name = "dtpToTime";
		this.dtpToTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToTime;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker2.Size = size;
		this.dtpToTime.TabIndex = 2;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(113, 16);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label4.TabIndex = 1;
		this.Label4.Text = "_";
		this.dtpFromTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromTime;
		location = new System.Drawing.Point(5, 17);
		dateTimePicker3.Location = location;
		this.dtpFromTime.Name = "dtpFromTime";
		this.dtpFromTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromTime;
		size = new System.Drawing.Size(107, 20);
		dateTimePicker4.Size = size;
		this.dtpFromTime.TabIndex = 0;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.chkRountDiscount);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox7;
		location = new System.Drawing.Point(691, 53);
		groupBox11.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox7;
		size = new System.Drawing.Size(72, 43);
		groupBox12.Size = size;
		this.GroupBox7.TabIndex = 5;
		this.GroupBox7.TabStop = false;
		System.Windows.Forms.CheckBox checkBox5 = this.chkRountDiscount;
		location = new System.Drawing.Point(6, 15);
		checkBox5.Location = location;
		this.chkRountDiscount.Name = "chkRountDiscount";
		System.Windows.Forms.CheckBox checkBox6 = this.chkRountDiscount;
		size = new System.Drawing.Size(64, 18);
		checkBox6.Size = size;
		this.chkRountDiscount.TabIndex = 0;
		this.chkRountDiscount.Text = "Rnd Dis";
		this.chkRountDiscount.UseVisualStyleBackColor = true;
		this.grpDiscount.BackColor = System.Drawing.SystemColors.Control;
		this.grpDiscount.Controls.Add(this.cmbDiscount);
		System.Windows.Forms.GroupBox groupBox13 = this.grpDiscount;
		location = new System.Drawing.Point(383, 9);
		groupBox13.Location = location;
		this.grpDiscount.Name = "grpDiscount";
		System.Windows.Forms.GroupBox groupBox14 = this.grpDiscount;
		size = new System.Drawing.Size(100, 43);
		groupBox14.Size = size;
		this.grpDiscount.TabIndex = 4;
		this.grpDiscount.TabStop = false;
		this.grpDiscount.Text = "Discount Type";
		this.cmbDiscount.AccessibleDescription = "Text";
		this.cmbDiscount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmbDiscount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDiscount.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbDiscount;
		location = new System.Drawing.Point(7, 16);
		comboBox3.Location = location;
		this.cmbDiscount.Name = "cmbDiscount";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbDiscount;
		size = new System.Drawing.Size(89, 21);
		comboBox4.Size = size;
		this.cmbDiscount.TabIndex = 0;
		this.grpPOS.BackColor = System.Drawing.SystemColors.Control;
		this.grpPOS.Controls.Add(this.cboPOS);
		System.Windows.Forms.GroupBox groupBox15 = this.grpPOS;
		location = new System.Drawing.Point(582, 53);
		groupBox15.Location = location;
		this.grpPOS.Name = "grpPOS";
		System.Windows.Forms.GroupBox groupBox16 = this.grpPOS;
		size = new System.Drawing.Size(104, 43);
		groupBox16.Size = size;
		this.grpPOS.TabIndex = 4;
		this.grpPOS.TabStop = false;
		this.grpPOS.Text = "POS";
		this.cboPOS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboPOS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboPOS;
		location = new System.Drawing.Point(4, 16);
		comboBox5.Location = location;
		this.cboPOS.Name = "cboPOS";
		System.Windows.Forms.ComboBox comboBox6 = this.cboPOS;
		size = new System.Drawing.Size(96, 21);
		comboBox6.Size = size;
		this.cboPOS.TabIndex = 0;
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.txtCustomerCode);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox9;
		location = new System.Drawing.Point(485, 9);
		groupBox17.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox9;
		size = new System.Drawing.Size(148, 43);
		groupBox18.Size = size;
		this.GroupBox9.TabIndex = 2;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Customer No";
		this.txtCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.txtCustomerCode.Alternate_Card_No = null;
		this.txtCustomerCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj3 = this.txtCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj3.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.txtCustomerCode.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Card_Status = false;
		this.txtCustomerCode.CustomerAddress = null;
		this.txtCustomerCode.CustomerCreditLimit = 0L;
		this.txtCustomerCode.customerEmailAddress = null;
		this.txtCustomerCode.CustomerID = 0;
		this.txtCustomerCode.CustomerName = null;
		this.txtCustomerCode.CustomerTypeID = 0;
		this.txtCustomerCode.DiscountPercentage = 0.0;
		this.txtCustomerCode.EnableCustomerCardSecurity = false;
		this.txtCustomerCode.EnableSecurity = false;
		Candela.uiCtrlCustomerCode obj4 = this.txtCustomerCode;
		System.DateTime expiryDate = new System.DateTime(0L);
		obj4.ExpiryDate = expiryDate;
		this.txtCustomerCode.FilterByShopID = 0;
		this.txtCustomerCode.HaveEndDate = false;
		this.txtCustomerCode.HelpKeyPressed = false;
		this.txtCustomerCode.isCreditAllow = false;
		this.txtCustomerCode.IsHomeDelivery = false;
		this.txtCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj5 = this.txtCustomerCode;
		location = new System.Drawing.Point(8, 17);
		obj5.Location = location;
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
		Candela.uiCtrlCustomerCode obj6 = this.txtCustomerCode;
		size = new System.Drawing.Size(134, 20);
		obj6.Size = size;
		this.txtCustomerCode.TabIndex = 0;
		this.txtCustomerCode.Tag = null;
		this.txtCustomerCode.ValidateByIds = false;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.chkCashCard);
		this.GroupBox6.Controls.Add(this.chkCustCredit);
		this.GroupBox6.Controls.Add(this.chkCreditCard);
		this.GroupBox6.Controls.Add(this.chkCash);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox6;
		location = new System.Drawing.Point(240, 53);
		groupBox19.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox6;
		size = new System.Drawing.Size(338, 43);
		groupBox20.Size = size;
		this.GroupBox6.TabIndex = 3;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Sales Type";
		this.chkCashCard.Checked = true;
		this.chkCashCard.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox7 = this.chkCashCard;
		location = new System.Drawing.Point(245, 19);
		checkBox7.Location = location;
		this.chkCashCard.Name = "chkCashCard";
		System.Windows.Forms.CheckBox checkBox8 = this.chkCashCard;
		size = new System.Drawing.Size(84, 18);
		checkBox8.Size = size;
		this.chkCashCard.TabIndex = 3;
		this.chkCashCard.Text = "Cash && Card";
		this.chkCashCard.UseVisualStyleBackColor = true;
		this.chkCustCredit.Checked = true;
		this.chkCustCredit.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox9 = this.chkCustCredit;
		location = new System.Drawing.Point(162, 19);
		checkBox9.Location = location;
		this.chkCustCredit.Name = "chkCustCredit";
		System.Windows.Forms.CheckBox checkBox10 = this.chkCustCredit;
		size = new System.Drawing.Size(82, 18);
		checkBox10.Size = size;
		this.chkCustCredit.TabIndex = 2;
		this.chkCustCredit.Text = "Cust. Credit";
		this.chkCustCredit.UseVisualStyleBackColor = true;
		this.chkCreditCard.Checked = true;
		this.chkCreditCard.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox11 = this.chkCreditCard;
		location = new System.Drawing.Point(75, 20);
		checkBox11.Location = location;
		this.chkCreditCard.Name = "chkCreditCard";
		System.Windows.Forms.CheckBox checkBox12 = this.chkCreditCard;
		size = new System.Drawing.Size(78, 17);
		checkBox12.Size = size;
		this.chkCreditCard.TabIndex = 1;
		this.chkCreditCard.Text = "Credit Card";
		this.chkCreditCard.UseVisualStyleBackColor = true;
		this.chkCash.Checked = true;
		this.chkCash.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox13 = this.chkCash;
		location = new System.Drawing.Point(6, 19);
		checkBox13.Location = location;
		this.chkCash.Name = "chkCash";
		System.Windows.Forms.CheckBox checkBox14 = this.chkCash;
		size = new System.Drawing.Size(64, 18);
		checkBox14.Size = size;
		this.chkCash.TabIndex = 0;
		this.chkCash.Text = "Cash";
		this.chkCash.UseVisualStyleBackColor = true;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.txtInvoiceTo);
		this.GroupBox5.Controls.Add(this.txtInvoiceFrom);
		this.GroupBox5.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox5;
		location = new System.Drawing.Point(240, 9);
		groupBox21.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox5;
		size = new System.Drawing.Size(140, 43);
		groupBox22.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Invoice Range";
		this.txtInvoiceTo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.TextBox textBox = this.txtInvoiceTo;
		location = new System.Drawing.Point(79, 16);
		textBox.Location = location;
		this.txtInvoiceTo.Name = "txtInvoiceTo";
		System.Windows.Forms.TextBox textBox2 = this.txtInvoiceTo;
		size = new System.Drawing.Size(57, 20);
		textBox2.Size = size;
		this.txtInvoiceTo.TabIndex = 1;
		System.Windows.Forms.TextBox textBox3 = this.txtInvoiceFrom;
		location = new System.Drawing.Point(3, 16);
		textBox3.Location = location;
		this.txtInvoiceFrom.Name = "txtInvoiceFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtInvoiceFrom;
		size = new System.Drawing.Size(57, 20);
		textBox4.Size = size;
		this.txtInvoiceFrom.TabIndex = 0;
		this.Label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(63, 16);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "_";
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.chkDateTime);
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox4;
		location = new System.Drawing.Point(2, 9);
		groupBox23.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox4;
		size = new System.Drawing.Size(237, 43);
		groupBox24.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date With Time";
		this.chkDateTime.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkDateTime;
		location = new System.Drawing.Point(95, 0);
		checkBox15.Location = location;
		this.chkDateTime.Name = "chkDateTime";
		System.Windows.Forms.CheckBox checkBox16 = this.chkDateTime;
		size = new System.Drawing.Size(15, 14);
		checkBox16.Size = size;
		this.chkDateTime.TabIndex = 0;
		this.chkDateTime.UseVisualStyleBackColor = true;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpToDate;
		location = new System.Drawing.Point(125, 17);
		dateTimePicker5.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpToDate;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker6.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(112, 16);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpFromDate;
		location = new System.Drawing.Point(3, 17);
		dateTimePicker7.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpFromDate;
		size = new System.Drawing.Size(107, 20);
		dateTimePicker8.Size = size;
		this.dtpFromDate.TabIndex = 1;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.chkCurrency);
		this.GroupBox1.Controls.Add(this.txtBatchNo);
		this.GroupBox1.Controls.Add(this.lblBatchNO);
		this.GroupBox1.Controls.Add(this.chkPic);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox1;
		location = new System.Drawing.Point(5, 117);
		groupBox25.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox1;
		size = new System.Drawing.Size(767, 337);
		groupBox26.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.chkCurrency.Cursor = System.Windows.Forms.Cursors.Default;
		System.Windows.Forms.CheckBox checkBox17 = this.chkCurrency;
		location = new System.Drawing.Point(586, 19);
		checkBox17.Location = location;
		this.chkCurrency.Name = "chkCurrency";
		System.Windows.Forms.CheckBox checkBox18 = this.chkCurrency;
		size = new System.Drawing.Size(100, 17);
		checkBox18.Size = size;
		this.chkCurrency.TabIndex = 13;
		this.chkCurrency.Text = "Show Currency";
		this.chkCurrency.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtBatchNo;
		location = new System.Drawing.Point(472, 39);
		textBox5.Location = location;
		this.txtBatchNo.Name = "txtBatchNo";
		System.Windows.Forms.TextBox textBox6 = this.txtBatchNo;
		size = new System.Drawing.Size(106, 20);
		textBox6.Size = size;
		this.txtBatchNo.TabIndex = 3;
		this.lblBatchNO.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblBatchNO;
		location = new System.Drawing.Point(470, 23);
		label7.Location = location;
		this.lblBatchNO.Name = "lblBatchNO";
		System.Windows.Forms.Label label8 = this.lblBatchNO;
		size = new System.Drawing.Size(52, 13);
		label8.Size = size;
		this.lblBatchNO.TabIndex = 11;
		this.lblBatchNO.Text = "Batch No";
		System.Windows.Forms.CheckBox checkBox19 = this.chkPic;
		location = new System.Drawing.Point(584, 42);
		checkBox19.Location = location;
		this.chkPic.Name = "chkPic";
		System.Windows.Forms.CheckBox checkBox20 = this.chkPic;
		size = new System.Drawing.Size(177, 18);
		checkBox20.Size = size;
		this.chkPic.TabIndex = 10;
		this.chkPic.Text = "Show Product Picture";
		this.chkPic.UseVisualStyleBackColor = true;
		this.ctrlProductSelection.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj7 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj7.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj8 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 312);
		obj8.Size = size;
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
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.ChkReturnReason);
		this.GroupBox2.Controls.Add(this.chkGroupDisPrds);
		this.GroupBox2.Controls.Add(this.ChkOfflineTill);
		this.GroupBox2.Controls.Add(this.chkBatchNo);
		this.GroupBox2.Controls.Add(this.chkCustomerDiscount);
		this.GroupBox2.Controls.Add(this.chkComments);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.chkDiscount);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.chkAdjDiscount);
		this.GroupBox2.Controls.Add(this.chkMktDiscount);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox27.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 493);
		groupBox28.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.CheckBox chkReturnReason = this.ChkReturnReason;
		location = new System.Drawing.Point(359, 29);
		chkReturnReason.Location = location;
		this.ChkReturnReason.Name = "ChkReturnReason";
		System.Windows.Forms.CheckBox chkReturnReason2 = this.ChkReturnReason;
		size = new System.Drawing.Size(165, 18);
		chkReturnReason2.Size = size;
		this.ChkReturnReason.TabIndex = 15;
		this.ChkReturnReason.Text = "Show Return Reason";
		this.ChkReturnReason.UseVisualStyleBackColor = true;
		this.ChkReturnReason.Visible = false;
		System.Windows.Forms.CheckBox checkBox21 = this.chkGroupDisPrds;
		location = new System.Drawing.Point(359, 11);
		checkBox21.Location = location;
		this.chkGroupDisPrds.Name = "chkGroupDisPrds";
		System.Windows.Forms.CheckBox checkBox22 = this.chkGroupDisPrds;
		size = new System.Drawing.Size(165, 18);
		checkBox22.Size = size;
		this.chkGroupDisPrds.TabIndex = 14;
		this.chkGroupDisPrds.Text = "Group Discounted Products";
		this.chkGroupDisPrds.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox chkOfflineTill = this.ChkOfflineTill;
		location = new System.Drawing.Point(257, 29);
		chkOfflineTill.Location = location;
		this.ChkOfflineTill.Name = "ChkOfflineTill";
		System.Windows.Forms.CheckBox chkOfflineTill2 = this.ChkOfflineTill;
		size = new System.Drawing.Size(135, 18);
		chkOfflineTill2.Size = size;
		this.ChkOfflineTill.TabIndex = 13;
		this.ChkOfflineTill.Text = "Show offline Till";
		this.ChkOfflineTill.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox23 = this.chkBatchNo;
		location = new System.Drawing.Point(257, 11);
		checkBox23.Location = location;
		this.chkBatchNo.Name = "chkBatchNo";
		System.Windows.Forms.CheckBox checkBox24 = this.chkBatchNo;
		size = new System.Drawing.Size(135, 18);
		checkBox24.Size = size;
		this.chkBatchNo.TabIndex = 12;
		this.chkBatchNo.Text = "Batch No";
		this.chkBatchNo.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox25 = this.chkCustomerDiscount;
		location = new System.Drawing.Point(72, 29);
		checkBox25.Location = location;
		this.chkCustomerDiscount.Name = "chkCustomerDiscount";
		System.Windows.Forms.CheckBox checkBox26 = this.chkCustomerDiscount;
		size = new System.Drawing.Size(73, 18);
		checkBox26.Size = size;
		this.chkCustomerDiscount.TabIndex = 3;
		this.chkCustomerDiscount.Text = "Cust Dis";
		this.chkCustomerDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox27 = this.chkComments;
		location = new System.Drawing.Point(146, 11);
		checkBox27.Location = location;
		this.chkComments.Name = "chkComments";
		System.Windows.Forms.CheckBox checkBox28 = this.chkComments;
		size = new System.Drawing.Size(107, 18);
		checkBox28.Size = size;
		this.chkComments.TabIndex = 11;
		this.chkComments.Text = "Show Comments";
		this.chkComments.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(9, 53);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 437);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.CheckBox checkBox29 = this.chkDiscount;
		location = new System.Drawing.Point(72, 12);
		checkBox29.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox30 = this.chkDiscount;
		size = new System.Drawing.Size(49, 18);
		checkBox30.Size = size;
		this.chkDiscount.TabIndex = 2;
		this.chkDiscount.Text = "Dis";
		this.chkDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox31 = this.chkProductDetail;
		location = new System.Drawing.Point(146, 29);
		checkBox31.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox32 = this.chkProductDetail;
		size = new System.Drawing.Size(94, 18);
		checkBox32.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(530, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(475, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		System.Windows.Forms.CheckBox checkBox33 = this.chkAdjDiscount;
		location = new System.Drawing.Point(6, 29);
		checkBox33.Location = location;
		this.chkAdjDiscount.Name = "chkAdjDiscount";
		System.Windows.Forms.CheckBox checkBox34 = this.chkAdjDiscount;
		size = new System.Drawing.Size(62, 18);
		checkBox34.Size = size;
		this.chkAdjDiscount.TabIndex = 1;
		this.chkAdjDiscount.Text = "Adj Dis";
		this.chkAdjDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox35 = this.chkMktDiscount;
		location = new System.Drawing.Point(6, 12);
		checkBox35.Location = location;
		this.chkMktDiscount.Name = "chkMktDiscount";
		System.Windows.Forms.CheckBox checkBox36 = this.chkMktDiscount;
		size = new System.Drawing.Size(62, 17);
		checkBox36.Size = size;
		this.chkMktDiscount.TabIndex = 0;
		this.chkMktDiscount.Text = "Mkt Dis";
		this.chkMktDiscount.UseVisualStyleBackColor = true;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.btnprint2);
		this.Panel1.Controls.Add(this.chkOptimize);
		this.Panel1.Controls.Add(this.btnprint1);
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
		this.Panel1.TabIndex = 6;
		this.btnprint2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnprint2.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button3 = this.btnprint2;
		location = new System.Drawing.Point(845, 1);
		button3.Location = location;
		this.btnprint2.Name = "btnprint2";
		System.Windows.Forms.Button button4 = this.btnprint2;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnprint2.TabIndex = 19;
		this.btnprint2.Tag = "HideText";
		this.btnprint2.Text = " ";
		this.ToolTip1.SetToolTip(this.btnprint2, "Product Wise Summary Report");
		this.btnprint2.UseVisualStyleBackColor = true;
		this.chkOptimize.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.chkOptimize.AutoSize = true;
		this.chkOptimize.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox37 = this.chkOptimize;
		location = new System.Drawing.Point(719, 17);
		checkBox37.Location = location;
		this.chkOptimize.Name = "chkOptimize";
		System.Windows.Forms.CheckBox checkBox38 = this.chkOptimize;
		size = new System.Drawing.Size(115, 17);
		checkBox38.Size = size;
		this.chkOptimize.TabIndex = 18;
		this.chkOptimize.Text = "Optimize Query";
		this.chkOptimize.UseVisualStyleBackColor = true;
		this.btnprint1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnprint1.Image = Candela.My.Resources.Resources.Print;
		System.Windows.Forms.Button button5 = this.btnprint1;
		location = new System.Drawing.Point(911, 0);
		button5.Location = location;
		this.btnprint1.Name = "btnprint1";
		System.Windows.Forms.Button button6 = this.btnprint1;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnprint1.TabIndex = 10;
		this.btnprint1.Tag = "HideText";
		this.btnprint1.Text = " ";
		this.ToolTip2.SetToolTip(this.btnprint1, "Product Wise Detail Report");
		this.btnprint1.UseVisualStyleBackColor = true;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(0, 3);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(558, 24);
		label10.Size = size;
		this.Label3.TabIndex = 9;
		this.Label3.Text = "C-11 Shop Sales Report";
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(1, 1);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1027, 31);
		panel5.Size = size;
		this.Panel2.TabIndex = 10;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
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
		location = new System.Drawing.Point(780, 34);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
		uiCtrlReportTemplate3.Padding = margin;
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = this.lstShopInfo;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate4 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(242, 22);
		uiCtrlReportTemplate4.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 2;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "rptShopSalesReport";
		this.Text = "C-11 Shop Sales Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabShopSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GrpRestaurantType.ResumeLayout(false);
		this.grpTimeRange.ResumeLayout(false);
		this.grpTimeRange.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.grpDiscount.ResumeLayout(false);
		this.grpPOS.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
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
		if (optDetailReport.Checked)
		{
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Sales Reports\\rptShopSaleReport.rdlc");
			hashtable.Add("DataTable", dataTable);
			global::Utility.Utility.gReportDataTable = dataTable;
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"), "", TextCompare: false) == 0)
			{
				hashtable.Add("strCompanyName", " ");
			}
			else
			{
				hashtable.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Company_Address"), "", TextCompare: false) == 0)
			{
				hashtable.Add("StrCompanyAddress", " ");
			}
			else
			{
				hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			}
			hashtable.Add("FromDate", Strings.Format(dtpFromDate.Value, "dd/MM/yyyy"));
			hashtable.Add("ToDate", Strings.Format(dtpToDate.Value, "dd/MM/yyyy"));
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("IsPriceIncludesVat", global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"));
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
			reportViewerFor.InvoiceType = "ShopSaleReport";
			reportViewerFor.ShowDialog();
			reportViewerFor.HideDetail = false;
			reportViewerFor.Dispose();
		}
		else
		{
			DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
			Hashtable hashtable2 = new Hashtable();
			hashtable2.Add("ReportPath", "\\Sales Reports\\rptShopSaleReportSummary.rdlc");
			hashtable2.Add("DataTable", dataTable2);
			global::Utility.Utility.gReportDataTable = dataTable2;
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"), "", TextCompare: false) == 0)
			{
				hashtable2.Add("strCompanyName", " ");
			}
			else
			{
				hashtable2.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Company_Address"), "", TextCompare: false) == 0)
			{
				hashtable2.Add("StrCompanyAddress", " ");
			}
			else
			{
				hashtable2.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			}
			hashtable2.Add("FromDate", Strings.Format(dtpFromDate.Value, "dd/MM/yyyy"));
			hashtable2.Add("ToDate", Strings.Format(dtpToDate.Value, "dd/MM/yyyy"));
			hashtable2.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable2.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable2.Add("IsPriceIncludesVat", global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"));
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable2.Add("PrintRights", "False");
			}
			else
			{
				hashtable2.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable2.Add("ExportRights", "False");
			}
			else
			{
				hashtable2.Add("ExportRights", "True");
			}
			ReportViewerFor2005 reportViewerFor2 = new ReportViewerFor2005();
			reportViewerFor2.Print = false;
			reportViewerFor2.paramlist = hashtable2;
			reportViewerFor2.InvoiceType = "ShopSaleReportSummary";
			reportViewerFor2.ShowDialog();
			reportViewerFor2.HideDetail = false;
			reportViewerFor2.Dispose();
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	public void FunAddProductWiseReportPramaters()
	{
		DataTable dataTable = (DataTable)grdAllRecords.DataSource;
		object obj = from _0024VB_0024It in dataTable.AsEnumerable().GroupBy([SpecialName] (DataRow row) => row.Field<string>("Product Code"), [SpecialName] (DataRow row) => row, [SpecialName] (string ProductCode, IEnumerable<DataRow> _0024VB_0024Group) => new
			{
				ProductCode = ProductCode,
				Group = _0024VB_0024Group
			})
			select new VB_AnonymousType_2<string, string, DateTime, DateTime, decimal, string, string, string, string, string, string, decimal, decimal, decimal, decimal, decimal, decimal, decimal, decimal, decimal, string, string, string, string, string, string, decimal, decimal, decimal, decimal, string, string, string, string, bool, decimal, string, string, string, int, string, string, string, decimal>(_0024VB_0024It.Group.First().Field<string>("Shop"), _0024VB_0024It.Group.First().Field<string>("POS"), _0024VB_0024It.Group.First().Field<DateTime>("Date"), _0024VB_0024It.Group.First().Field<DateTime>("Time"), _0024VB_0024It.Group.First().Field<decimal>("Invoice"), _0024VB_0024It.Group.First().Field<string>("Customer Name"), _0024VB_0024It.Group.First().Field<string>("Mobile Number"), _0024VB_0024It.ProductCode, _0024VB_0024It.Group.First().Field<string>("Product Name"), _0024VB_0024It.Group.First().Field<string>("Size"), _0024VB_0024It.Group.First().Field<string>("Colors"), _0024VB_0024It.Group.First().Field<decimal>("Retail Price"), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Quantity"])) ? 0m : Conversions.ToDecimal(dataRow["Quantity"])), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Sales"])) ? 0m : Conversions.ToDecimal(dataRow["Sales"])), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Discount"])) ? 0m : Conversions.ToDecimal(dataRow["Discount"])), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Cust. Discount"])) ? 0m : Conversions.ToDecimal(dataRow["Cust. Discount"])), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Mkt Discount"])) ? 0m : Conversions.ToDecimal(dataRow["Mkt Discount"])), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Adj Discount"])) ? 0m : Conversions.ToDecimal(dataRow["Adj Discount"])), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Cash Amt"])) ? 0m : Conversions.ToDecimal(dataRow["Cash Amt"])), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Credit Card Amt"])) ? 0m : Conversions.ToDecimal(dataRow["Credit Card Amt"])), _0024VB_0024It.Group.First().Field<string>("Product_Pic"), _0024VB_0024It.Group.First().Field<string>("Comments"), _0024VB_0024It.Group.First().Field<string>("Batch No"), _0024VB_0024It.Group.First().Field<string>("MOP"), _0024VB_0024It.Group.First().Field<string>("Technical Details"), _0024VB_0024It.Group.First().Field<string>("Day"), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Cost"])) ? 0m : Conversions.ToDecimal(dataRow["Cost"])), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Gross Margin"])) ? 0m : Conversions.ToDecimal(dataRow["Gross Margin"])), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Gross Sale"])) ? 0m : Conversions.ToDecimal(dataRow["Gross Sale"])), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Tax"])) ? 0m : Conversions.ToDecimal(dataRow["Tax"])), _0024VB_0024It.Group.First().Field<string>("TaxCode"), _0024VB_0024It.Group.First().Field<string>("TaxCategory"), _0024VB_0024It.Group.First().Field<string>("Offline Sale"), _0024VB_0024It.Group.First().Field<string>("Is Discounted"), _0024VB_0024It.Group.First().Field<bool>("ShowTagPrice"), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Secondary Cost"])) ? 0m : Conversions.ToDecimal(dataRow["Secondary Cost"])), _0024VB_0024It.Group.First().Field<string>("Additional_Comments"), _0024VB_0024It.Group.First().Field<string>("Return Reason"), _0024VB_0024It.Group.First().Field<string>("DiscountName"), _0024VB_0024It.Group.First().Field<int>("ReturnNo"), _0024VB_0024It.Group.First().IsNull("external_ref_id") ? null : _0024VB_0024It.Group.First().Field<string>("external_ref_id"), _0024VB_0024It.Group.First().Field<string>("Is Voided"), _0024VB_0024It.Group.First().Field<string>("AdjustmentReason"), _0024VB_0024It.Group.Sum([SpecialName] (DataRow dataRow) => Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["NetSales"])) ? 0m : Conversions.ToDecimal(dataRow["NetSales"])));
		DataTable dataTable2 = new DataTable();
		dataTable2.Columns.Add("Shop", typeof(string));
		dataTable2.Columns.Add("POS", typeof(string));
		dataTable2.Columns.Add("Date", typeof(DateTime));
		dataTable2.Columns.Add("Time", typeof(DateTime));
		dataTable2.Columns.Add("Invoice", typeof(decimal));
		dataTable2.Columns.Add("Customer Name", typeof(string));
		dataTable2.Columns.Add("Mobile Number", typeof(string));
		dataTable2.Columns.Add("Product Code", typeof(string));
		dataTable2.Columns.Add("Product Name", typeof(string));
		dataTable2.Columns.Add("Size", typeof(string));
		dataTable2.Columns.Add("Colors", typeof(string));
		dataTable2.Columns.Add("Retail Price", typeof(decimal));
		dataTable2.Columns.Add("Quantity", typeof(decimal));
		dataTable2.Columns.Add("Sales", typeof(decimal));
		dataTable2.Columns.Add("Discount", typeof(decimal));
		dataTable2.Columns.Add("Cust. Discount", typeof(decimal));
		dataTable2.Columns.Add("Mkt Discount", typeof(decimal));
		dataTable2.Columns.Add("Adj Discount", typeof(decimal));
		dataTable2.Columns.Add("Cash Amt", typeof(decimal));
		dataTable2.Columns.Add("Credit Card Amt", typeof(decimal));
		dataTable2.Columns.Add("Product_Pic", typeof(string));
		dataTable2.Columns.Add("Comments", typeof(string));
		dataTable2.Columns.Add("Batch No", typeof(string));
		dataTable2.Columns.Add("MOP", typeof(string));
		dataTable2.Columns.Add("Technical Details", typeof(string));
		dataTable2.Columns.Add("Day", typeof(string));
		dataTable2.Columns.Add("Cost", typeof(decimal));
		dataTable2.Columns.Add("Gross Margin", typeof(decimal));
		dataTable2.Columns.Add("Gross Sale", typeof(decimal));
		dataTable2.Columns.Add("Tax", typeof(decimal));
		dataTable2.Columns.Add("TaxCode", typeof(string));
		dataTable2.Columns.Add("TaxCategory", typeof(string));
		dataTable2.Columns.Add("Offline Sale", typeof(string));
		dataTable2.Columns.Add("Is Discounted", typeof(string));
		dataTable2.Columns.Add("ShowTagPrice", typeof(bool));
		dataTable2.Columns.Add("Secondary Cost", typeof(decimal));
		dataTable2.Columns.Add("Additional_Comments", typeof(string));
		dataTable2.Columns.Add("Return Reason", typeof(string));
		dataTable2.Columns.Add("DiscountName", typeof(string));
		dataTable2.Columns.Add("ReturnNo", typeof(int));
		dataTable2.Columns.Add("external_ref_id", typeof(string));
		dataTable2.Columns.Add("Is Voided", typeof(string));
		dataTable2.Columns.Add("AdjustmentReason", typeof(string));
		dataTable2.Columns.Add("NetSales", typeof(decimal));
		foreach (object item in (IEnumerable)obj)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(item);
			dataTable2.Rows.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Shop", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "POS", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Date", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Time", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Invoice", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "CustomerName", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "MobileNumber", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "ProductCode", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "ProductName", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Size", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Colors", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "RetailPrice", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Quantity", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Sales", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Discount", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "CustDiscount", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "MktDiscount", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "AdjDiscount", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "CashAmt", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "CreditCardAmt", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "ProductPic", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Comments", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "BatchNo", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "MOP", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "TechnicalDetails", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Day", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Cost", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "GrossMargin", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "GrossSale", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Tax", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "TaxCode", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "TaxCategory", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "OfflineSale", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "IsDiscounted", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "ShowTagPrice", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "SecondaryCost", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "AdditionalComments", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "ReturnReason", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "DiscountName", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "ReturnNo", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "ExternalRefId", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "IsVoided", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "AdjustmentReason", new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "NetSales", new object[0], null, null, null)));
		}
		Hashtable hashtable = new Hashtable();
		hashtable.Add("ReportPath", "\\Sales Reports\\rptProductWiseSaleSummaryReport.rdlc");
		hashtable.Add("DataTable", dataTable2);
		global::Utility.Utility.gReportDataTable = dataTable;
		if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"), "", TextCompare: false) == 0)
		{
			hashtable.Add("strCompanyName", " ");
		}
		else
		{
			hashtable.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
		}
		if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Company_Address"), "", TextCompare: false) == 0)
		{
			hashtable.Add("StrCompanyAddress", " ");
		}
		else
		{
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
		}
		hashtable.Add("FromDate", Strings.Format(dtpFromDate.Value, "dd/MM/yyyy"));
		hashtable.Add("ToDate", Strings.Format(dtpToDate.Value, "dd/MM/yyyy"));
		hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
		hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
		hashtable.Add("IsPriceIncludesVat", global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"));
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
		reportViewerFor.InvoiceType = "ShopSaleReportProductWise";
		reportViewerFor.ShowDialog();
		reportViewerFor.HideDetail = false;
		reportViewerFor.Dispose();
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
			dataRow["Discount Name"] = "All";
			all.Rows.InsertAt(dataRow, 0);
			DataRow dataRow2 = all.NewRow();
			dataRow2["Discount Name"] = "Manual Discount";
			all.Rows.InsertAt(dataRow2, 1);
			DataRow dataRow3 = all.NewRow();
			dataRow3["Discount Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow3, 0);
			DataView defaultView = all.DefaultView;
			defaultView.RowFilter = "[Charge To] = 'Product' or [Discount Name] = '" + ModUtlVariables.gstrComboZeroIndexString + "' or [Discount Name] = 'All' or [Discount Name] = 'Manual Discount'";
			cmbDiscount.ValueMember = "[Discount ID]";
			cmbDiscount.DisplayMember = "Discounts";
			cmbDiscount.DataSource = defaultView.ToTable();
			if (ModUtlVariables.gblnRestaurant_Sales)
			{
				GrpRestaurantType.Visible = true;
				DataTable dataTable2 = new DataTable();
				DataColumn column = new DataColumn("Type", typeof(string));
				dataTable2.Columns.Add(column);
				DataRow dataRow4 = dataTable2.NewRow();
				dataRow4["Type"] = ModUtlVariables.gstrComboZeroIndexString;
				dataTable2.Rows.InsertAt(dataRow4, 0);
				DataRow dataRow5 = dataTable2.NewRow();
				dataRow5["Type"] = "Fine Dining";
				dataTable2.Rows.Add(dataRow5);
				DataRow dataRow6 = dataTable2.NewRow();
				dataRow6["Type"] = "Take Away";
				dataTable2.Rows.Add(dataRow6);
				DataRow dataRow7 = dataTable2.NewRow();
				dataRow7["Type"] = "Quick Serve";
				dataTable2.Rows.Add(dataRow7);
				DataRow dataRow8 = dataTable2.NewRow();
				dataRow8["Type"] = "Home Delivery";
				dataTable2.Rows.Add(dataRow8);
				cmbRestaurantType.ValueMember = "Type";
				cmbRestaurantType.DisplayMember = "Type";
				cmbRestaurantType.DataSource = dataTable2;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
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
				grdAllRecords.RootTable.Columns[58].FormatString = "";
				grdAllRecords.RootTable.Columns[58].Visible = true;
				grdAllRecords.RootTable.Columns[58].Caption = "Customer Order No";
				grdAllRecords.RootTable.Columns[58].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[55].Visible = true;
				grdAllRecords.RootTable.Columns[55].Width = 120;
				grdAllRecords.RootTable.Columns[56].Visible = true;
				grdAllRecords.RootTable.Columns[56].Caption = "Discount Name";
				grdAllRecords.RootTable.Columns[57].Caption = "Return No.";
				grdAllRecords.RootTable.Columns[57].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[42].Position = 4;
				grdAllRecords.RootTable.Columns[41].Position = grdAllRecords.RootTable.Columns[9].Position + 1;
				grdAllRecords.RootTable.Columns[61].Position = grdAllRecords.RootTable.Columns[5].Position + 1;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowAdjustmentReason").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[60].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[60].Visible = false;
				}
				if (ModUtlVariables.gblnRestaurant_Sales)
				{
					grdAllRecords.RootTable.Columns[62].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[62].Visible = false;
				}
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[13].Visible = false;
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[18].Visible = false;
				grdAllRecords.RootTable.Columns[17].Visible = false;
				grdAllRecords.RootTable.Columns[2].Visible = true;
				grdAllRecords.RootTable.Columns[4].Visible = true;
				grdAllRecords.RootTable.Columns[3].AllowGroup = false;
				grdAllRecords.RootTable.Columns[3].AllowRemove = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[3].AllowDrag = true;
				grdAllRecords.RootTable.Columns[48].Position = grdAllRecords.RootTable.Columns[20].Position + 1;
				grdAllRecords.RootTable.Columns[49].Position = grdAllRecords.RootTable.Columns[48].Position + 1;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[43].Visible = true;
					grdAllRecords.RootTable.Columns[44].Visible = true;
					grdAllRecords.RootTable.Columns[43].Position = grdAllRecords.RootTable.Columns[20].Position + 3;
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost)
					{
						grdAllRecords.RootTable.Columns[53].Visible = true;
						grdAllRecords.RootTable.Columns[53].Position = grdAllRecords.RootTable.Columns[20].Position + 4;
						grdAllRecords.RootTable.Columns[44].Position = grdAllRecords.RootTable.Columns[20].Position + 5;
						grdAllRecords.RootTable.Columns[53].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[53].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[53].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					}
					else
					{
						grdAllRecords.RootTable.Columns[53].Visible = false;
						grdAllRecords.RootTable.Columns[44].Position = grdAllRecords.RootTable.Columns[20].Position + 4;
					}
					grdAllRecords.RootTable.Columns[47].Position = grdAllRecords.RootTable.Columns[20].Position - 1;
					grdAllRecords.RootTable.Columns[46].Position = grdAllRecords.RootTable.Columns[20].Position - 2;
					grdAllRecords.RootTable.Columns[45].Position = grdAllRecords.RootTable.Columns[20].Position - 3;
					grdAllRecords.RootTable.Columns[43].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[43].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[44].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[44].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				}
				else
				{
					grdAllRecords.RootTable.Columns[43].Visible = false;
					grdAllRecords.RootTable.Columns[44].Visible = false;
					grdAllRecords.RootTable.Columns[53].Position = grdAllRecords.RootTable.Columns[20].Position + 3;
					grdAllRecords.RootTable.Columns[47].Position = grdAllRecords.RootTable.Columns[20].Position - 1;
					grdAllRecords.RootTable.Columns[46].Position = grdAllRecords.RootTable.Columns[20].Position - 2;
					grdAllRecords.RootTable.Columns[45].Position = grdAllRecords.RootTable.Columns[20].Position - 3;
				}
				if (optSummaryReport.Checked)
				{
					grdAllRecords.RootTable.Columns[56].Visible = false;
					grdAllRecords.RootTable.Columns[6].Visible = false;
					grdAllRecords.RootTable.Columns[45].Visible = true;
					grdAllRecords.RootTable.Columns[10].Visible = false;
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Activate_Gift_Card").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[19].Visible = true;
						grdAllRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
						grdAllRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					}
					else
					{
						grdAllRecords.RootTable.Columns[19].Visible = false;
					}
					grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				}
				else
				{
					grdAllRecords.RootTable.Columns[6].Visible = true;
					grdAllRecords.RootTable.Columns[5].Visible = true;
					grdAllRecords.RootTable.Columns[45].Visible = false;
					grdAllRecords.RootTable.Columns[10].Visible = true;
					grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[19].Visible = false;
				}
				if (chkCurrency.Checked)
				{
					grdAllRecords.RootTable.Columns["Currency"].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns["Currency"].Visible = false;
				}
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[20].Visible = true;
				grdAllRecords.RootTable.Columns[12].Visible = true;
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
				grdAllRecords.RootTable.Columns["HS Code"].Visible = false;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_Credit_Card_Details").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					DataTable dataTable = new DALReports().GetDataTable("select field_code from tbldefcreditcards");
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						foreach (DataRow row in dataTable.Rows)
						{
							GridEXColumnCollection columns = grdAllRecords.RootTable.Columns;
							object[] array = new object[1];
							DataRow dataRow2 = row;
							int columnIndex = 0;
							array[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnIndex]);
							object[] array2 = array;
							bool[] array3 = new bool[1] { true };
							object value = NewLateBinding.LateGet(columns, null, "Contains", array2, null, null, array3);
							if (array3[0])
							{
								dataRow2[columnIndex] = RuntimeHelpers.GetObjectValue(array2[0]);
							}
							if (Conversions.ToBoolean(value))
							{
								GridEXColumnCollection columns2 = grdAllRecords.RootTable.Columns;
								object[] array4 = new object[1];
								object[] array5 = array4;
								DataRow dataRow3 = row;
								int columnIndex2 = 0;
								array5[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnIndex2]);
								object[] array6 = array4;
								object[] arguments = array6;
								bool[] array7 = new bool[1] { true };
								NewLateBinding.LateCall(columns2, null, "Remove", arguments, null, null, array7, IgnoreReturn: true);
								if (array7[0])
								{
									dataRow3[columnIndex2] = RuntimeHelpers.GetObjectValue(array6[0]);
								}
							}
						}
					}
					if (optSummaryReport.Checked)
					{
						int num = grdAllRecords.RootTable.Columns[45].Position;
						grdAllRecords.RootTable.Columns[18].Visible = false;
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							foreach (DataRow row2 in dataTable.Rows)
							{
								num++;
								grdAllRecords.RootTable.Columns.Add(Conversions.ToString(row2[0]), ColumnType.Text);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(grdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(row2[0]) }, null, null, null), null, "position", new object[1] { num }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(grdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(row2[0]) }, null, null, null), null, "AggregateFunction", new object[1] { AggregateFunction.Sum }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(grdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(row2[0]) }, null, null, null), null, "FormatString", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))) }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(grdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(row2[0]) }, null, null, null), null, "TotalFormatString", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))) }, null, null, OptimisticSet: false, RValueBase: true);
								decimal num2 = new decimal(Conversion.Val(RuntimeHelpers.GetObjectValue(grdAllRecords.GetTotal((GridEXColumn)NewLateBinding.LateGet(grdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(row2[0]) }, null, null, null), AggregateFunction.Sum))));
								if (decimal.Compare(num2, 0m) == 0)
								{
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(grdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(row2[0]) }, null, null, null), null, "visible", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								}
							}
						}
					}
				}
				foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
				{
					if (optSummaryReport.Checked)
					{
						if (column.Index == 18)
						{
							column.Visible = true;
						}
						if (column.Index == 17)
						{
							column.Visible = true;
						}
						if (column.Index == 6)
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
					grdAllRecords.RootTable.Columns[4].Visible = true;
				}
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array8 = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num3 = array8.Length - 1;
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 <= num6)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array8[num4].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup);
							grdAllRecords.RootTable.Columns[array8[num4].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num4++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.RootTable.Groups.Clear();
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[3].FormatString = "hh:mm:ss tt";
				if (optSummaryReport.Checked)
				{
					grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Count;
				}
				else
				{
					grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.None;
				}
				grdAllRecords.RootTable.Columns[45].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[45].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[45].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[47].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[47].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[47].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[46].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[46].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[46].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[20].HeaderAlignment = TextAlignment.Far;
				if (mobjControlList["ViewTechDetail"] == null)
				{
					grdAllRecords.RootTable.Columns[41].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[41].Visible = true;
				}
				grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[15].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[16].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
				int position = grdAllRecords.RootTable.Columns[46].Position;
				int position2 = grdAllRecords.RootTable.Columns[20].Position;
				grdAllRecords.RootTable.Columns[46].Position = position2;
				grdAllRecords.RootTable.Columns[20].Position = position;
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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
			chkOptimize.Checked = true;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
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
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				chkCash.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return false;
			}
			if (chkTimeRange.Checked && DateTime.Compare(dtpFromTime.Value, dtpToTime.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromTime.Focus();
				return false;
			}
			return true;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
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
		checked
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
					chkBatchNo.Enabled = true;
					Application.DoEvents();
					grdAllRecords.RootTable.Columns[7].Visible = true;
					grdAllRecords.RootTable.Columns[7].Bound = true;
					grdAllRecords.RootTable.Columns[7].DataMember = "Product Name";
					grdAllRecords.RootTable.Columns[6].Visible = true;
					grdAllRecords.RootTable.Columns[6].Bound = true;
					grdAllRecords.RootTable.Columns[6].DataMember = "Product Code";
					grdAllRecords.RootTable.Columns[8].Visible = true;
					grdAllRecords.RootTable.Columns[8].Bound = true;
					grdAllRecords.RootTable.Columns[8].DataMember = "Size";
					grdAllRecords.RootTable.Columns[9].Visible = true;
					grdAllRecords.RootTable.Columns[9].Bound = true;
					grdAllRecords.RootTable.Columns[9].DataMember = "Colors";
					grdAllRecords.RootTable.Columns[5].Visible = true;
					grdAllRecords.RootTable.Columns[5].Bound = true;
					grdAllRecords.RootTable.Columns[5].DataMember = "Customer Name";
					grdAllRecords.RootTable.Columns[61].Visible = true;
					grdAllRecords.RootTable.Columns[61].Bound = true;
					grdAllRecords.RootTable.Columns[61].DataMember = "Mobile Number";
					grdAllRecords.RootTable.Columns[49].Visible = true;
					grdAllRecords.RootTable.Columns[49].Caption = "Tax Category";
					grdAllRecords.RootTable.Columns[48].Visible = true;
					grdAllRecords.RootTable.Columns[48].Caption = "Tax Code";
					chkGroupDisPrds.Enabled = true;
					grdAllRecords.RootTable.Columns[52].Visible = true;
					Application.DoEvents();
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						if (cboPOS.SelectedIndex > 0)
						{
							stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name Shop , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name AS POS ,convert(datetime ,  left(tblsales.sale_date , 11)) as Date, tblsales.sale_date as Time, tblsales.sale_id as Invoice,tblsales.cust_name as [Customer Name],case when tblSales.MobileNumber='' then tblMemberInfo.phone_Mobile else tblSales.MobileNumber end as [Mobile Number], tblDefProducts.Product_number  AS [Product Code] ,");
						}
						else
						{
							stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name AS Shop , tblsales.pos_code AS POS , convert(datetime ,  left(tblsales.sale_date , 11)) as Date ,tblsales.sale_date as Time, tblsales.sale_id as Invoice,tblsales.cust_name as [Customer Name],case when tblSales.MobileNumber='' then tblMemberInfo.phone_Mobile else tblSales.MobileNumber end as [Mobile Number] , tblDefProducts.Product_number  AS [Product Code] , ");
						}
					}
					else if (cboPOS.SelectedIndex > 0)
					{
						stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name as Shop , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name AS POS ,convert(datetime ,  left(tblsales.sale_date , 11)) as Date,tblsales.sale_date as Time, tblsales.sale_id as Invoice,tblsales.cust_name as [Customer Name],case when tblSales.MobileNumber='' then tblMemberInfo.phone_Mobile else tblSales.MobileNumber end as [Mobile Number],case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code] , ");
					}
					else
					{
						stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name AS Shop , tblsales.pos_code AS POS ,convert(datetime ,  left(tblsales.sale_date , 11)) as Date,tblsales.sale_date as Time, tblsales.sale_id as Invoice,tblsales.cust_name as [Customer Name],case when tblSales.MobileNumber='' then tblMemberInfo.phone_Mobile else tblSales.MobileNumber end as [Mobile Number],case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], ");
					}
					Application.DoEvents();
					stringBuilder.AppendLine(" tbldefproducts.item_name as [Product Name], tbldefsizes.field_name as Size, tbldefCombinitions.field_name as Colors,");
					stringBuilder.AppendLine(" isnull(tblsaleslineitems.Unit_price,0) AS [Retail Price], ");
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_In_Reports").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(" convert(decimal(10,3), isnull(tblsaleslineitems.qty,0)/case (isnull(pur_con_factor,0)) When 0  then 1  else pur_con_factor end) AS Quantity, ");
					}
					else
					{
						stringBuilder.AppendLine(" isnull(tblsaleslineitems.qty,0) as Quantity,");
					}
					stringBuilder.AppendLine(" isnull((tblsaleslineitems.unit_price*tblsaleslineitems.qty),0) as [Sales], ");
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
						stringBuilder.AppendLine(" case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then Round(isnull(tblsaleslineitems.mem_discount_amount,0)* isnull(tblsaleslineitems.qty,0) ,0)  else Round(isnull(tblsaleslineitems.CustomerDiscount,0) * isnull(tblsaleslineitems.qty,0), 0)  end as [Cust. Discount] , Round(isnull(product_mkt_Discount,0),0) as [Mkt Discount], Round(isnull(product_adj_Discount,0),0) [Adj Discount],");
					}
					else
					{
						stringBuilder.AppendLine(" case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0) as [Cust. Discount], isnull(product_mkt_Discount,0) as [Mkt Discount], isnull(product_adj_Discount,0) [Adj Discount],");
					}
					stringBuilder.AppendLine("  tblSales.Cash_amt AS [Cash Amt], tblSales.Card_amt as [Credit Card Amt] , tblDefProducts.Product_Pic, adjustment_comments as Comments");
					stringBuilder.AppendLine(" ,tblsaleslineitems.Product_Batch_No as [Batch No],");
					grdAllRecords.RootTable.Columns[40].Visible = true;
					stringBuilder.AppendLine("(CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' ");
					stringBuilder.AppendLine("when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS [MOP], tblDefProducts.Technical_details AS [Technical Details], datename(dw,tblsales.sale_date) as [Day], ");
					stringBuilder.AppendLine(" (ISNULL(tblSalesLineItems.qty,0) * ISNULL(tblSalesLineItems.avg_Cost,0)) AS [Cost], ");
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost)
					{
						stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0)=0 then ");
						stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)");
						stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
						stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * isnull(tblDefProducts.number_of_pieces,0.0))  ");
						stringBuilder.AppendLine("Else");
						stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)   ");
						stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
						stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * isnull(tblDefProducts.number_of_pieces,0.0))  ");
						stringBuilder.AppendLine("End as [Gross Margin], ");
					}
					else
					{
						stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0)=0 then ");
						stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)");
						stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
						stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  ");
						stringBuilder.AppendLine("Else");
						stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)   ");
						stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
						stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  ");
						stringBuilder.AppendLine("End as [Gross Margin], ");
					}
					stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0)=0 then ");
					stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
					stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
					stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) + (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) ");
					stringBuilder.AppendLine("Else ");
					stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
					stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
					stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))   End as [Gross Sale] ");
					stringBuilder.AppendLine(", isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ) as Tax  ");
					stringBuilder.AppendLine(",tbldefTaxCodes.Code as TaxCode,tbldefTaxCodes.Name as TaxCategory ");
					stringBuilder.AppendLine(", (CASE when (isnull(tblsales.OfflineTillSaleID,0) = 0) then 'False' Else 'True' END) as [Offline Sale] ");
					stringBuilder.AppendLine(", (CASE when (isnull(tblSalesLineItems.product_discount_amount,0) = 0) then 'Non Discounted' Else 'Discounted' END) as [Is Discounted] ");
					stringBuilder.AppendLine(", isnull(tblSales.ShowTagPrice,0) as ShowTagPrice");
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost)
					{
						stringBuilder.AppendLine(", (ISNULL(tblSalesLineItems.qty,0) * isnull(tblDefProducts.number_of_pieces,0.0)) as [Secondary Cost],tblSales.Additional_Comments");
					}
					else
					{
						stringBuilder.AppendLine(", 0 as [Secondary Cost],tblSales.Additional_Comments");
					}
					stringBuilder.AppendLine(", ISNULL(TblDefReturnReasons.ReasonDescription,'') as [Return Reason]");
					stringBuilder.AppendLine(",  ISNULL( tblDefDiscounts.DisCount_Name,'') AS [DiscountName]");
					stringBuilder.AppendLine(",  ISNULL( tblSales.SaleReturningNo  ,'') AS [ReturnNo],SUBSTRING(external_ref_id, CHARINDEX('-', external_ref_id) + 1,100) As external_ref_id ");
					stringBuilder.AppendLine(", case when isnull(tblsales.isvoided,0) = 0 then 'Not Voided' else 'Voided' end as 'Is Voided',isnull(TblDefAdjustmentReason.ReasonDescription,'') AdjustmentReason");
					if (chkCurrency.Checked)
					{
						stringBuilder.AppendLine(", isnull(tblDefCurrency.Currency,'') as Currency");
					}
					if (ModUtlVariables.gblnRestaurant_Sales)
					{
						stringBuilder.AppendLine(", isnull(tblSalesRestaurant.Mode, '') as [RestaurantType] ");
					}
					stringBuilder.AppendLine("   FROM         tblDefProducts INNER JOIN");
					stringBuilder.AppendLine("tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
					stringBuilder.AppendLine("tblSales INNER JOIN");
					stringBuilder.AppendLine("tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id ");
					stringBuilder.AppendLine("LEFT OUTER JOIN tblDefDiscounts on tblSalesLineItems.discount_ID=tblDefDiscounts.discount_ID INNER JOIN");
					stringBuilder.AppendLine("tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN");
					stringBuilder.AppendLine("tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON ");
					stringBuilder.AppendLine("tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN");
					stringBuilder.AppendLine("tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
					stringBuilder.AppendLine("tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
					stringBuilder.AppendLine("tblDefCombinitions ON tblProductItem.combinition_id = tblDefCombinitions.combinition_id");
					stringBuilder.AppendLine(" Left Outer Join TblDefReturnReasons ON tblSalesLineItems.ReasonID = TblDefReturnReasons.ReasonID");
					stringBuilder.AppendLine("left join TblDefAdjustmentReason ON tblSales.AdjustmentReasonId=TblDefAdjustmentReason.ReasonId");
					stringBuilder.AppendLine(" Left outer join tblmemberinfo on tblsales.member_id=tblmemberinfo.member_id and tblsales.membershopid=tblmemberinfo.shop_id ");
					stringBuilder.AppendLine(" Left outer join tblDefTaxCodes on tblSalesLineItems.TaxCodeID = tblDefTaxCodes.ID ");
					if (chkCurrency.Checked)
					{
						stringBuilder.AppendLine(" left outer JOIN tbldefcurrency on tblsales.Currency_id = tblDefCurrency.Currency_id ");
					}
					if (ModUtlVariables.gblnRestaurant_Sales)
					{
						stringBuilder.AppendLine(" Left Outer join  tblSalesRestaurant on tblSalesRestaurant.sale_id = tblSales.sale_id and tblSalesRestaurant.shop_id = tblSales.shop_id and tblSalesRestaurant.Pk_id = 1");
					}
				}
				else if (optSummaryReport.Checked)
				{
					chkProductDetail.Checked = false;
					chkProductDetail.Enabled = false;
					chkBatchNo.Checked = false;
					chkBatchNo.Enabled = false;
					grdAllRecords.RootTable.Columns[7].Visible = false;
					grdAllRecords.RootTable.Columns[7].Bound = false;
					grdAllRecords.RootTable.Columns[6].Visible = false;
					grdAllRecords.RootTable.Columns[6].Bound = false;
					grdAllRecords.RootTable.Columns[8].Visible = false;
					grdAllRecords.RootTable.Columns[8].Bound = false;
					grdAllRecords.RootTable.Columns[9].Visible = false;
					grdAllRecords.RootTable.Columns[9].Bound = false;
					grdAllRecords.RootTable.Columns[40].Visible = false;
					grdAllRecords.RootTable.Columns[5].Visible = true;
					grdAllRecords.RootTable.Columns[5].Bound = true;
					grdAllRecords.RootTable.Columns[5].DataMember = "Customer Name";
					grdAllRecords.RootTable.Columns[61].Visible = true;
					grdAllRecords.RootTable.Columns[61].Bound = true;
					grdAllRecords.RootTable.Columns[61].DataMember = "Mobile Number";
					chkGroupDisPrds.Checked = false;
					chkGroupDisPrds.Enabled = false;
					grdAllRecords.RootTable.Columns[52].Visible = false;
					grdAllRecords.RootTable.Columns[49].Visible = false;
					grdAllRecords.RootTable.Columns[48].Visible = false;
					Application.DoEvents();
					if (cboPOS.SelectedIndex > 0)
					{
						stringBuilder.AppendLine("Select   tblDefShops.shop_name Shop , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name AS POS ,convert(datetime ,  left(tblsales.sale_date , 11)) as Date,tblsales.sale_date as Time, tblsales.sale_id as Invoice,tblsales.cust_name as [Customer Name],");
					}
					else
					{
						stringBuilder.AppendLine("Select  tblDefShops.shop_name AS Shop ,tblsales.pos_code AS POS, convert(datetime ,  left(tblsales.sale_date , 11)) as Date,tblsales.sale_date as Time, tblsales.sale_id as Invoice ,tblsales.cust_name as [Customer Name] ,case when tblSales.MobileNumber='' then tblMemberInfo.phone_Mobile else tblSales.MobileNumber end as [Mobile Number], ");
					}
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_In_Reports").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(" convert(decimal(10,3), isnull(SUM(ISNULL(tblSalesLineItems.qty, 0)/case (isnull(pur_con_factor,0)) When 0  then 1  else pur_con_factor end),0)) AS Quantity, ");
					}
					else
					{
						stringBuilder.AppendLine(" isnull(SUM(ISNULL(tblSalesLineItems.qty, 0)), 0 ) AS Quantity,");
					}
					stringBuilder.AppendLine(" isnull(SUM(ISNULL(tblSalesLineItems.Unit_price * tblSalesLineItems.qty, 0)),0) AS Sales, ");
					stringBuilder.AppendLine(" SUM(ISNULL(tblSalesLineItems.qty,0) * ISNULL(tblSalesLineItems.avg_Cost,0)) AS [Cost], ");
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost)
					{
						stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0) = 0 then ");
						stringBuilder.AppendLine(" SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
						stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
						stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * ISNULL(tblDefProducts.number_of_pieces,0)) Else ");
						stringBuilder.AppendLine(" SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   ");
						stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
						stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * ISNULL(tblDefProducts.number_of_pieces,0)) End AS [Gross Margin], ");
					}
					else
					{
						stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0) = 0 then ");
						stringBuilder.AppendLine(" SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
						stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
						stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) Else ");
						stringBuilder.AppendLine(" SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   ");
						stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
						stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) End AS [Gross Margin], ");
					}
					if (chkRountDiscount.Checked)
					{
						stringBuilder.AppendLine(" Round(isnull(SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)),0) , 0) AS Discount, Round(isnull(SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)),0 ) ,0) ");
						stringBuilder.AppendLine(" AS [Cust. Discount], Round(isnull(SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)),0) ,0) AS [Mkt Discount], ");
						stringBuilder.AppendLine("  Round(isnull(SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)),0) ,0) AS [Adj Discount], isnull(tblSales.Cash_amt,0) AS [Cash Amt],isnull(tblSales.Gift_Card_Amt,0) as 'Gift_Card_Amt', isnull(tblSales.Card_amt,0) AS [Credit Card Amt] , adjustment_comments as Comments");
					}
					else
					{
						stringBuilder.AppendLine(" isnull(SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)),0) AS Discount, isnull(SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)),0 )");
						stringBuilder.AppendLine(" AS [Cust. Discount], isnull(SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)),0) AS [Mkt Discount], ");
						stringBuilder.AppendLine("  isnull(SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)),0) AS [Adj Discount], isnull(tblSales.Cash_amt,0) AS [Cash Amt],isnull(tblSales.Gift_Card_Amt,0) as 'Gift_Card_Amt', isnull(tblSales.Card_amt,0) AS [Credit Card Amt] , adjustment_comments as Comments");
					}
					stringBuilder.AppendLine(" , isnull(tblsales.CreditAmount,0) as [Credit Sale],  ");
					stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0) = 0 then ");
					stringBuilder.AppendLine(" sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
					stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
					stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) + (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))) ");
					stringBuilder.AppendLine("else sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
					stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
					stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)))  End as [Gross Sale]");
					stringBuilder.AppendLine(",  sum(isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) as Tax ,datename(dw,tblsales.sale_date) as [Day] ");
					grdAllRecords.RootTable.Columns[40].Visible = true;
					stringBuilder.AppendLine(",(CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' ");
					stringBuilder.AppendLine("when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS [MOP] ");
					stringBuilder.AppendLine(" , (CASE when (isnull(tblsales.OfflineTillSaleID,0) = 0) then 'False' Else 'True' END) as [Offline Sale] ");
					stringBuilder.AppendLine(", isnull(tblSales.ShowTagPrice,0) as ShowTagPrice");
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost)
					{
						stringBuilder.AppendLine(", SUM(ISNULL(tblSalesLineItems.qty,0) * ISNULL(tblDefProducts.number_of_pieces,0)) AS [Secondary Cost] ");
					}
					else
					{
						stringBuilder.AppendLine(", 0 AS [Secondary Cost] ");
					}
					stringBuilder.AppendLine(" ,tblsales.shop_id,tblSales.Additional_Comments ");
					stringBuilder.AppendLine(" ,'' AS DiscountName,  ISNULL( tblSales.SaleReturningNo ,'') AS [ReturnNo],SUBSTRING(external_ref_id, CHARINDEX('-', external_ref_id) + 1,10) As external_ref_id ,case when isnull(tblsales.isvoided,0) = 0 then 'Not Voided' else 'Voided' end as 'Is Voided',isnull(TblDefAdjustmentReason.ReasonDescription,'') AdjustmentReason ");
					if (chkCurrency.Checked)
					{
						stringBuilder.AppendLine(" ,isnull(tblDefCurrency.Currency,'') as Currency");
					}
					if (ModUtlVariables.gblnRestaurant_Sales)
					{
						stringBuilder.AppendLine(", isnull(tblSalesRestaurant.Mode, '') as [RestaurantType] ");
					}
					stringBuilder.AppendLine("  FROM  tblDefProducts INNER JOIN ");
					stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
					stringBuilder.AppendLine(" tblSales INNER JOIN");
					stringBuilder.AppendLine(" tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN");
					stringBuilder.AppendLine(" tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN");
					stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON");
					stringBuilder.AppendLine(" tblDefProducts.product_id = tblProductItem.Product_ID ");
					stringBuilder.AppendLine("LEFT OUTER JOIN tblDefDiscounts on tblSalesLineItems.discount_ID=tblDefDiscounts.discount_ID Inner Join tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
					stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
					stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id");
					stringBuilder.AppendLine("left join TblDefAdjustmentReason ON tblSales.AdjustmentReasonId=TblDefAdjustmentReason.ReasonId");
					stringBuilder.AppendLine(" left outer join tblmemberinfo on tblsales.member_id=tblmemberinfo.member_id and tblsales.membershopid=tblmemberinfo.shop_id ");
					if (chkCurrency.Checked)
					{
						stringBuilder.AppendLine(" left outer JOIN tbldefcurrency on tblsales.Currency_id = tblDefCurrency.Currency_id ");
					}
					if (ModUtlVariables.gblnRestaurant_Sales)
					{
						stringBuilder.AppendLine(" Left Outer join  tblSalesRestaurant on tblSalesRestaurant.sale_id = tblSales.sale_id and tblSalesRestaurant.shop_id = tblSales.shop_id and tblSalesRestaurant.Pk_id = 1");
					}
				}
				if (cboPOS.SelectedIndex > 0)
				{
					stringBuilder.AppendLine("Inner Join  tblComputerList ON tblSales.pos_code = tblComputerList.POS_code");
					grdAllRecords.RootTable.Columns[1].Bound = true;
					grdAllRecords.RootTable.Columns[1].DataMember = "POS";
					grdAllRecords.RootTable.Columns[1].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[1].Bound = true;
					grdAllRecords.RootTable.Columns[1].DataMember = "POS";
					grdAllRecords.RootTable.Columns[1].Visible = true;
				}
				stringBuilder.AppendLine(" Where  1= 1 ");
				if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine(" AND tblsales.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
				}
				Application.DoEvents();
				stringBuilder.AppendLine(" AND tblDefProductPrice.End_date Is Null");
				Application.DoEvents();
				if (optSales.Checked)
				{
					stringBuilder.AppendLine(" AND tblsaleslineitems.qty >= 0");
				}
				else if (optReturn.Checked)
				{
					stringBuilder.AppendLine(" AND tblsaleslineitems.qty < 0");
				}
				else if (optOrderAlteration.Checked)
				{
					stringBuilder.AppendLine(" And tblSales.External_ref_type in( 'Order','Alteration', 'AdvanceOrder', 'Layway') ");
				}
				Application.DoEvents();
				stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString);
				Application.DoEvents();
				if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) != 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) == 0))
				{
					if (stringBuilder.Length == 0)
					{
						stringBuilder.AppendLine("tblsales.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
					}
					else
					{
						stringBuilder.AppendLine(" And tblsales.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
					}
				}
				else if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) == 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) != 0))
				{
					if (stringBuilder.Length == 0)
					{
						stringBuilder.AppendLine("tblsales.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
					}
					else
					{
						stringBuilder.AppendLine(" And tblsales.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
					}
					Application.DoEvents();
				}
				else if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) != 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) != 0))
				{
					if (stringBuilder.Length == 0)
					{
						stringBuilder.AppendLine("tblsales.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
					}
					else
					{
						stringBuilder.AppendLine(" And tblsales.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
					}
					Application.DoEvents();
					if (stringBuilder.Length == 0)
					{
						stringBuilder.AppendLine("tblsales.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
					}
					else
					{
						stringBuilder.AppendLine(" And tblsales.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
					}
				}
				Application.DoEvents();
				if (cboPOS.SelectedIndex > 0)
				{
					if (stringBuilder.Length == 0)
					{
						stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("tblComputerList.POS_code ='", cboPOS.SelectedValue), "' and tblcomputerlist.computer_name = '"), ((DataRowView)cboPOS.SelectedItem)["Computer Name"]), "'")));
					}
					else
					{
						stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" And tblComputerList.POS_code ='", cboPOS.SelectedValue), "' and tblcomputerlist.computer_name = '"), ((DataRowView)cboPOS.SelectedItem)["Computer Name"]), "'")));
					}
				}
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
				if (cmbDiscount.SelectedIndex > 0)
				{
					if (Operators.CompareString(cmbDiscount.Text, "All", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(" and tblsaleslineitems.Discount_ID > 0 ");
					}
					else if (Operators.CompareString(cmbDiscount.Text, "Manual Discount", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(" and tblsaleslineitems.product_discount_amount <> 0 and isnull(tblsaleslineitems.Discount_ID, 0) = 0 ");
					}
					else
					{
						stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(" and tblsaleslineitems.Discount_ID = ", ((DataRowView)cmbDiscount.SelectedValue)[0])));
					}
				}
				if (Operators.CompareString(txtBatchNo.Text.Trim(), string.Empty, TextCompare: false) != 0)
				{
					stringBuilder.AppendLine(" and tblSalesLineItems.Product_Batch_No = '" + txtBatchNo.Text.Trim() + "'");
				}
				Application.DoEvents();
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine(" Order By tbldefshops.shop_name,tblsales.sale_Date, tblsales.sale_id");
					if (optSummaryReport.Checked)
					{
						stringBuilder.AppendLine("GROUP BY tblDefShops.shop_name, tblSales.sale_date, tblSales.sale_id, tblsales.Cash_amt,tblSales.Card_amt, tblDefProducts.Product_Pic, tblsales.sale_date , adjustment_comments ");
						if (cboPOS.SelectedIndex > 0)
						{
							stringBuilder.AppendLine(" , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name");
						}
						stringBuilder.AppendLine(" ,isnull(tblsales.CreditAmount,0), isnull(tblsales.vat,0), tblSales.showtagprice");
						stringBuilder.AppendLine(" ,tblSales.SaleReturningNo ");
						stringBuilder.AppendLine(" ,tblsales.isvoided");
					}
				}
				else
				{
					if (chkDateTime.Checked)
					{
						stringBuilder.AppendLine("And (tblSales.sale_date BETWEEN '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " " + dtpFromTime.Value.ToString("HH:mm:ss") + "' AND '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " " + dtpToTime.Value.ToString("HH:mm:ss") + "' )");
					}
					else if (chkTimeRange.Checked)
					{
						stringBuilder.AppendLine(" and DATEADD(D, 0, DATEDIFF(D, 0, tblsales.sale_date)) between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "'");
						stringBuilder.AppendLine("  and dateadd(day, -DATEDIFF(day,0,tblsales.sale_date),tblsales.sale_date) between '" + dtpFromTime.Value.ToString("HH:mm:ss") + "' AND '" + dtpToTime.Value.ToString("HH:mm:ss") + "' ");
					}
					else
					{
						try
						{
							decimal value = Convert.ToDecimal(global::Utility.Utility.GetSystemConfigurationValue("BusinessHour"));
							if (decimal.Compare(value, 0m) > 0)
							{
								DateTime dateTime = new DateTime(dtpFromDate.Value.Year, dtpFromDate.Value.Month, dtpFromDate.Value.Day, 0, 0, 0);
								DateTime dateTime2 = new DateTime(dtpToDate.Value.Year, dtpToDate.Value.Month, dtpToDate.Value.Day, 23, 59, 59);
								dateTime = dateTime.AddHours(Convert.ToDouble(value));
								dateTime2 = dateTime2.AddHours(Convert.ToDouble(value));
								stringBuilder.AppendLine(" And  tblSales.sale_date between '" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dateTime2.ToString("yyyy-MM-dd HH:mm:ss") + "' ");
							}
							else
							{
								stringBuilder.AppendLine(" And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' ");
							}
						}
						catch (Exception ex2)
						{
							ProjectData.SetProjectError(ex2);
							Exception ex3 = ex2;
							stringBuilder.AppendLine(" And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' ");
							ProjectData.ClearProjectError();
						}
					}
					if ((ModUtlVariables.gblnRestaurant_Sales && Operators.ConditionalCompareObjectNotEqual(cmbRestaurantType.SelectedValue, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false)) ? true : false)
					{
						stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" and tblSalesRestaurant.Mode='", cmbRestaurantType.SelectedValue), "'")));
					}
					if (optSummaryReport.Checked)
					{
						stringBuilder.AppendLine("GROUP BY tblDefShops.shop_name,tblSales.sale_date, tblSales.sale_id, tblsales.Cash_amt,tblSales.Card_amt,tblsales.gift_card_amt, tblsales.sale_date  , adjustment_comments ");
						stringBuilder.AppendLine(" ,tblSales.isMixSale,tblSales.credit_card_id,tblSales.isCreditSale,tblSales.Additional_Comments");
						stringBuilder.AppendLine(" ,tblSales.OfflineTillSaleID ");
						stringBuilder.AppendLine(" ,tblsales.MobileNumber,tblMemberInfo.phone_Mobile ");
						stringBuilder.AppendLine(" ,tblSales.SaleReturningNo ");
						stringBuilder.AppendLine(" ,tblsales.isvoided,external_ref_id");
						if (chkCurrency.Checked)
						{
							stringBuilder.AppendLine(" ,tblDefCurrency.Currency ");
						}
						if (cboPOS.SelectedIndex > 0)
						{
							stringBuilder.AppendLine(" , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name");
						}
						else
						{
							stringBuilder.AppendLine(" ,tblsales.POS_CODE");
						}
						stringBuilder.AppendLine(" ,isnull(tblsales.CreditAmount,0),tblsales.cust_name, tblSales.showtagprice");
						stringBuilder.AppendLine(" ,tblsales.shop_id ");
						stringBuilder.AppendLine(" ,isnull(TblDefAdjustmentReason.ReasonDescription,'')");
						if (ModUtlVariables.gblnRestaurant_Sales)
						{
							stringBuilder.AppendLine(" ,tblSalesRestaurant.Mode ");
						}
					}
					stringBuilder.AppendLine(" Order By tbldefshops.shop_name,tblsales.sale_Date, tblsales.sale_id");
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				if (chkOptimize.Checked)
				{
					stringBuilder.AppendLine(" option (force order) ");
				}
				DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				if (optSummaryReport.Checked && Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_Credit_Card_Details").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					DataTable dataTable2 = new DALReports().GetDataTable("select field_Code from tbldefcreditcards");
					foreach (DataRow row in dataTable2.Rows)
					{
						dataTable.Columns.Add(new DataColumn(Conversions.ToString(row[0]), typeof(decimal)));
					}
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.AppendLine("SELECT    distinct tblSales.sale_id, tblSales.shop_id, tblDefCreditCards.field_Code, tblSalesCashTenders.TenderAmount FROM         tblSalesCashTenders INNER JOIN tblSales ON tblSales.sale_id = tblSalesCashTenders.SaleID AND tblSales.shop_id = tblSalesCashTenders.ShopID INNER JOIN tblDefCreditCards ON tblDefCreditCards.credit_card_id = tblSalesCashTenders.TenderID INNER JOIN tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND tblSales.sale_id = tblSalesLineItems.sale_id ");
					if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
					{
						stringBuilder2.AppendLine(" AND tblsales.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
					}
					if (optSales.Checked)
					{
						stringBuilder2.AppendLine(" AND tblsaleslineitems.qty >= 0");
					}
					else if (optReturn.Checked)
					{
						stringBuilder2.AppendLine(" AND tblsaleslineitems.qty < 0");
					}
					else if (optOrderAlteration.Checked)
					{
						stringBuilder2.AppendLine(" And tblSales.External_ref_type in( 'Order','Alteration', 'AdvanceOrder', 'Layway') ");
					}
					Application.DoEvents();
					if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) != 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) == 0))
					{
						if (stringBuilder2.Length == 0)
						{
							stringBuilder2.AppendLine("tblsales.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
						}
						else
						{
							stringBuilder2.AppendLine(" And tblsales.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
						}
					}
					else if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) == 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) != 0))
					{
						if (stringBuilder2.Length == 0)
						{
							stringBuilder2.AppendLine("tblsales.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
						}
						else
						{
							stringBuilder2.AppendLine(" And tblsales.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
						}
						Application.DoEvents();
					}
					else if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) != 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) != 0))
					{
						if (stringBuilder2.Length == 0)
						{
							stringBuilder2.AppendLine("tblsales.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
						}
						else
						{
							stringBuilder2.AppendLine(" And tblsales.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
						}
						Application.DoEvents();
						if (stringBuilder2.Length == 0)
						{
							stringBuilder2.AppendLine("tblsales.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
						}
						else
						{
							stringBuilder2.AppendLine(" And tblsales.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
						}
					}
					if (Operators.CompareString(txtCustomerCode.txtCustomerCode.Text, string.Empty, TextCompare: false) != 0)
					{
						if (stringBuilder2.Length == 0)
						{
							stringBuilder2.AppendLine("tblsales.member_ID =" + Conversions.ToString(txtCustomerCode.CustomerID) + " and tblsales.MemberShopid =" + Conversions.ToString(txtCustomerCode.SelectedCustomerShopID) + "");
						}
						else
						{
							stringBuilder2.AppendLine(" And tblsales.member_ID =" + Conversions.ToString(txtCustomerCode.CustomerID) + " and tblsales.MemberShopid =" + Conversions.ToString(txtCustomerCode.SelectedCustomerShopID) + "");
						}
					}
					if (!chkCash.Checked & !chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and (tblSales.isMixSale =1)  ");
					}
					else if (!chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and (tblSales.credit_card_id is Null) And (isCreditSale = 1) and (tblSales.isMixSale  =0 or tblSales.isMixSale is null)");
					}
					else if (!chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and  ((isCreditSale =1 ) Or (tblSales.isMixSale  =1))");
					}
					else if (!chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & !chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and (tblSales.credit_card_id is Not Null) and (tblSales.isMixSale  =0 or tblSales.isMixSale is null)");
					}
					else if (!chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and ((tblSales.credit_card_id is Not Null)Or (tblSales.isMixSale  =1) )");
					}
					else if (!chkCash.Checked & chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and( ((tblSales.credit_card_id is Not Null)Or (isCreditSale = 1)) and (tblSales.isMixSale  =0 or tblSales.isMixSale is null))  ");
					}
					else if (!chkCash.Checked & chkCreditCard.Checked & chkCustCredit.Checked & chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and ((tblSales.credit_card_id is Not Null)Or (isCreditSale = 1)Or (tblSales.isMixSale  =1)) ");
					}
					else if (chkCash.Checked & !chkCreditCard.Checked & !chkCustCredit.Checked & !chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and ((tblSales.credit_card_id is Null) AND ((isCreditSale =0 )OR (isCreditSale Is Null )) and (tblSales.isMixSale  =0 or tblSales.isMixSale is null))  ");
					}
					else if (chkCash.Checked & !chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and ((tblSales.credit_card_id is Null) AND ((isCreditSale =0 )OR (isCreditSale Is Null )) or (tblSales.isMixSale  =1))  ");
					}
					else if (chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and (tblSales.credit_card_id is Null)  and (tblSales.isMixSale  =0 or tblSales.isMixSale is null)  ");
					}
					else if (chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and (tblSales.credit_card_id is Null or tblsales.ismixsale = 1) ");
					}
					else if (chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & !chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and  (tblSales.isMixSale  =0 or tblSales.isMixSale is null) and ((isCreditSale =0 )OR (isCreditSale Is Null ))  ");
					}
					else if (chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and ((isCreditSale =0 )OR (isCreditSale Is Null )) ");
					}
					else if (chkCash.Checked & chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
					{
						stringBuilder2.AppendLine(" and (tblSales.isMixSale  =0 or tblSales.isMixSale is null ) ");
					}
					if (cmbDiscount.SelectedIndex > 0)
					{
						if (Operators.CompareString(cmbDiscount.Text, "All", TextCompare: false) == 0)
						{
							stringBuilder2.AppendLine(" and tblsaleslineitems.Discount_ID > 0 ");
						}
						else if (Operators.CompareString(cmbDiscount.Text, "Manual Discount", TextCompare: false) == 0)
						{
							stringBuilder2.AppendLine(" and tblsaleslineitems.product_discount_amount <> 0 and isnull(tblsaleslineitems.Discount_ID, 0) = 0 ");
						}
						else
						{
							stringBuilder2.AppendLine(Conversions.ToString(Operators.ConcatenateObject(" and tblsaleslineitems.Discount_ID = ", ((DataRowView)cmbDiscount.SelectedValue)[0])));
						}
					}
					if (Operators.CompareString(txtBatchNo.Text.Trim(), string.Empty, TextCompare: false) != 0)
					{
						stringBuilder2.AppendLine(" and tblSalesLineItems.Product_Batch_No = '" + txtBatchNo.Text.Trim() + "'");
					}
					if (chkDateTime.Checked)
					{
						stringBuilder2.AppendLine("And (tblSales.sale_date BETWEEN '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " " + dtpFromTime.Value.ToString("HH:mm:ss") + "' AND '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " " + dtpToTime.Value.ToString("HH:mm:ss") + "' )");
					}
					else if (chkTimeRange.Checked)
					{
						stringBuilder2.AppendLine(" and DATEADD(D, 0, DATEDIFF(D, 0, tblsales.sale_date)) between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "'");
						stringBuilder2.AppendLine("  and dateadd(day, -DATEDIFF(day,0,tblsales.sale_date),tblsales.sale_date) between '" + dtpFromTime.Value.ToString("HH:mm:ss") + "' AND '" + dtpToTime.Value.ToString("HH:mm:ss") + "' ");
					}
					else
					{
						try
						{
							decimal value2 = Convert.ToDecimal(global::Utility.Utility.GetSystemConfigurationValue("BusinessHour"));
							if (decimal.Compare(value2, 0m) > 0)
							{
								DateTime dateTime3 = new DateTime(dtpFromDate.Value.Year, dtpFromDate.Value.Month, dtpFromDate.Value.Day, 0, 0, 0);
								DateTime dateTime4 = new DateTime(dtpToDate.Value.Year, dtpToDate.Value.Month, dtpToDate.Value.Day, 23, 59, 59);
								dateTime3 = dateTime3.AddHours(Convert.ToDouble(value2));
								dateTime4 = dateTime4.AddHours(Convert.ToDouble(value2));
								stringBuilder2.AppendLine(" And  tblSales.sale_date between '" + dateTime3.ToString("yyyy-MM-dd HH:mm:ss") + "' and '" + dateTime4.ToString("yyyy-MM-dd HH:mm:ss") + "' ");
							}
							else
							{
								stringBuilder2.AppendLine(" And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' ");
							}
						}
						catch (Exception ex4)
						{
							ProjectData.SetProjectError(ex4);
							Exception ex5 = ex4;
							stringBuilder2.AppendLine(" And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' ");
							ProjectData.ClearProjectError();
						}
					}
					DataTable dataTable3 = new DALReports().GetDataTable(stringBuilder2.ToString());
					int num = dataTable3.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						DataRow[] array = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Invoice=", dataTable3.Rows[num2]["sale_id"]), " and shop_id="), dataTable3.Rows[num2]["Shop_id"]), "")));
						if (array != null && array.Length > 0)
						{
							int index = array[0].Table.Rows.IndexOf(array[0]);
							NewLateBinding.LateSet(dataTable.Rows[index], null, "Item", new object[2]
							{
								RuntimeHelpers.GetObjectValue(dataTable3.Rows[num2][2]),
								RuntimeHelpers.GetObjectValue(dataTable3.Rows[num2][3])
							}, null, null);
						}
						num2++;
					}
				}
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
					foreach (DataRow row2 in dataTable.Rows)
					{
						Application.DoEvents();
						if (Operators.CompareString(row2["Product_Pic"].ToString(), string.Empty, TextCompare: false) != 0)
						{
							try
							{
								row2["Pic"] = Image.FromFile(text + "\\Images\\Products\\" + row2["Product_Pic"].ToString());
							}
							catch (Exception ex6)
							{
								ProjectData.SetProjectError(ex6);
								Exception ex7 = ex6;
								ProjectData.ClearProjectError();
							}
						}
					}
				}
				dataTable.Columns.Add(new DataColumn("NetSales", typeof(double)));
				dataTable.Columns["NetSales"].Expression = "iif(showtagprice= 'True', (isnull([Sales],0) - (isnull([Discount],0) + isnull([Cust. Discount],0) + isnull([MKT Discount],0) - isnull([Adj Discount],0)) ) - isnull(Tax,0) ,isnull([Sales],0) - (isnull([Discount],0) + isnull([Cust. Discount],0) + isnull([MKT Discount],0) - isnull([Adj Discount],0)))";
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
						Application.DoEvents();
						chkComments_CheckedChanged(chkComments, null);
						Application.DoEvents();
						chkBatchNo_CheckedChanged(chkBatchNo, null);
						UiCtrlGridBar1.txtGridTitle.Text = string.Format("Shop Sales Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					}
				}
				if (optDetailReport.Checked)
				{
					chkGroupDisPrds_CheckedChanged(null, null);
				}
			}
			catch (Exception ex8)
			{
				ProjectData.SetProjectError(ex8);
				Exception ex9 = ex8;
				ModUtlGlobalFunctions.EndProgressBar(this);
				throw ex9;
			}
			finally
			{
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private void rptShopSalesReport_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopSalesReport_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Screen.PrimaryScreen.Bounds.Width > 1024)
				{
					object left = (double)TabPgCriteria.Width / 5.0;
					left = Operators.SubtractObject(left, 30);
					grpDiscount.Width = Conversions.ToInteger(left);
					GroupBox9.Width = Conversions.ToInteger(left);
					GrpRestaurantType.Width = Conversions.ToInteger(left);
					GroupBox groupBox = GroupBox4;
					Point location = new Point(1, 9);
					groupBox.Location = location;
					GroupBox groupBox2 = GroupBox5;
					location = new Point(GroupBox4.Right + 1, 9);
					groupBox2.Location = location;
					GroupBox groupBox3 = grpDiscount;
					location = new Point(GroupBox5.Right + 1, 9);
					groupBox3.Location = location;
					GroupBox groupBox4 = GroupBox9;
					location = new Point(grpDiscount.Right + 1, 9);
					groupBox4.Location = location;
					GroupBox grpRestaurantType = GrpRestaurantType;
					location = new Point(GroupBox9.Right + 1, 9);
					grpRestaurantType.Location = location;
				}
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
				if ((Operators.CompareString(Label3.Text, "C-11 Shop Sales Report", TextCompare: false) == 0) | (Operators.CompareString(Label3.Text, "C-11  Shop Sales Report(For Receipt Printer)", TextCompare: false) == 0))
				{
					btnprint1.Visible = false;
					btnprint2.Visible = false;
				}
				chkTimeRange.Checked = false;
				dtpFromTime.Value = CBOCollectionDAL.GetServerDateTime().AddHours(-1.0);
				dtpFromTime.Enabled = false;
				dtpToTime.Enabled = false;
				grdAllRecords.RootTable.Columns["Age Group"].Key = global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString();
				grdAllRecords.RootTable.Columns["Gender"].Key = global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString();
				grdAllRecords.RootTable.Columns["Life Type"].Key = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
				grdAllRecords.RootTable.Columns["Value Addition"].Key = global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString();
				grdAllRecords.RootTable.Columns["Packaging Code"].Key = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString();
				ApplyScreenCustomization();
				ChkOfflineTill.Visible = CheckOfflineTillConfigured();
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString()].BoundMode = ColumnBoundMode.Bound;
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString()].DataMember = global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString();
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString()].BoundMode = ColumnBoundMode.Bound;
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString()].DataMember = global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString();
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString()].BoundMode = ColumnBoundMode.Bound;
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString()].DataMember = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString();
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString()].BoundMode = ColumnBoundMode.Bound;
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString()].DataMember = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString()].BoundMode = ColumnBoundMode.Bound;
				grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString()].DataMember = global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString();
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private bool CheckOfflineTillConfigured()
	{
		try
		{
			if (global::Utility.Utility.gblnIsOfflineTill)
			{
				return false;
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				string text = "select count(computer_id) from tblcomputerlist where isofflinetill=1";
				DataRow dataRow = new DAL.DALReports().ReturnDataRow(text.ToString());
				if (dataRow != null)
				{
					if (Operators.ConditionalCompareObjectEqual(dataRow[0], 0, TextCompare: false))
					{
						return false;
					}
					return true;
				}
				return false;
			}
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				string text2 = "Select count(computer_id) from tblcomputerlist where shop_id= " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ";
				DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(text2.ToString());
				if (dataRow2 != null)
				{
					if (Operators.ConditionalCompareObjectEqual(dataRow2[0], 0, TextCompare: false))
					{
						return false;
					}
					return true;
				}
				return false;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
		bool result = default(bool);
		return result;
	}

	private void frmShopSalesReport_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "C-11 Shop Sales Report");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
					return;
				}
				catch (Exception ex2)
				{
					ProjectData.SetProjectError(ex2);
					Exception ex3 = ex2;
					ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			ShowResult();
			if ((grdAllRecords.RecordCount > 0) & optDetailReport.Checked)
			{
				btnprint1.Visible = true;
				btnprint2.Visible = true;
			}
			else
			{
				btnprint1.Visible = false;
				btnprint2.Visible = false;
			}
			if (optDetailReport.Checked)
			{
				if (optSalesReturn.Checked | optReturn.Checked)
				{
					ChkReturnReason.Visible = true;
					grdAllRecords.RootTable.Columns[54].Visible = false;
				}
				else
				{
					ChkReturnReason.Visible = false;
					grdAllRecords.RootTable.Columns[54].Visible = false;
				}
			}
			else
			{
				ChkReturnReason.Visible = false;
				grdAllRecords.RootTable.Columns[54].Visible = false;
			}
			ChkReturnReason.Checked = false;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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
				grdAllRecords.RootTable.Columns[7].Visible = checkBox.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[8].Visible = checkBox.Checked;
					grdAllRecords.RootTable.Columns[9].Visible = checkBox.Checked;
				}
				else
				{
					grdAllRecords.RootTable.Columns[8].Visible = false;
					grdAllRecords.RootTable.Columns[9].Visible = false;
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
			else if (Operators.CompareString(name, chkTimeRange.Name, TextCompare: false) == 0)
			{
				dtpFromTime.Enabled = checkBox.Checked;
				dtpToTime.Enabled = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkDateTime.Name, TextCompare: false) == 0)
			{
				if (chkDateTime.Checked)
				{
					Point location = dtpToDate.Location;
					dtpToDate.Location = dtpFromTime.Location;
					dtpFromTime.Location = location;
					dtpToDate.Visible = true;
					dtpFromTime.Visible = true;
					dtpFromTime.Enabled = true;
					dtpToTime.Enabled = true;
					chkTimeRange.Visible = false;
					GroupBox4.Controls.Add(dtpFromTime);
					grpTimeRange.Controls.Add(dtpToDate);
					GroupBox4.Text = "From Date and Time";
					grpTimeRange.Text = "To Date and Time";
					CheckBox checkBox2 = chkDateTime;
					Point location2 = new Point(110, 0);
					checkBox2.Location = location2;
					CheckBox checkBox3 = chkTimeRange;
					location2 = new Point(100, -2);
					checkBox3.Location = location2;
					chkTimeRange.Checked = false;
					dtpFromTime.Enabled = true;
					dtpToTime.Enabled = true;
				}
				else
				{
					DateTimePicker dateTimePicker = dtpToDate;
					Point location2 = new Point(125, 17);
					dateTimePicker.Location = location2;
					DateTimePicker dateTimePicker2 = dtpFromTime;
					location2 = new Point(5, 17);
					dateTimePicker2.Location = location2;
					dtpToDate.Visible = true;
					dtpFromTime.Visible = true;
					dtpFromTime.Enabled = false;
					dtpToTime.Enabled = false;
					chkTimeRange.Visible = true;
					GroupBox4.Controls.Add(dtpToDate);
					grpTimeRange.Controls.Add(dtpFromTime);
					GroupBox4.Text = "Date with Time";
					grpTimeRange.Text = "Time Range";
					CheckBox checkBox4 = chkDateTime;
					location2 = new Point(95, 0);
					checkBox4.Location = location2;
					CheckBox checkBox5 = chkTimeRange;
					location2 = new Point(73, -2);
					checkBox5.Location = location2;
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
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
				grdAllRecords.RootTable.Columns[36].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[36].Visible = false;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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
				if (Operators.CompareString(grdAllRecords.GetRow().Cells[35].Text, string.Empty, TextCompare: false) != 0)
				{
					frmImageViewer2.ImageSource = Image.FromFile(ModUtlVariables.gstrReportPath + "\\..\\Images\\Products\\" + grdAllRecords.GetRow().Cells[35].Text);
					frmImageViewer2.ShowDialog();
				}
			}
		}
		catch (FileNotFoundException ex2)
		{
			ProjectData.SetProjectError(ex2);
			FileNotFoundException ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private void btnprint_Click(object sender, EventArgs e)
	{
		try
		{
			FunAddReportPramaters();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private void optSummaryReport_CheckedChanged(object sender, EventArgs e)
	{
		chkPic.Checked = false;
	}

	private void chkComments_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.RootTable.Columns[38].Visible = chkComments.Checked;
			grdAllRecords.RootTable.Columns[55].Visible = chkComments.Checked;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkBatchNo_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.RootTable.Columns[39].Visible = chkBatchNo.Checked;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyScreenCustomization()
	{
		try
		{
			string strSql = "SELECT     tblSecurityForm.Form_Name_New, tblDefScreenCustomization.ControlName,  tblDefScreenCustomization.Hidden FROM         tblSecurityForm INNER JOIN  tblDefScreenCustomization ON tblSecurityForm.FORM_ID = tblDefScreenCustomization.FormID  WHERE tblSecurityForm.FORM_NAME_new='" + Name + "'  AND tblDefScreenCustomization.Hidden=1";
			DataView defaultView = new DAL.DALReports().GetDataTable(strSql).DefaultView;
			if (defaultView.Count != 0)
			{
				defaultView.RowFilter = "ControlName = 'grpDiscount'";
				if (defaultView.Count != 0)
				{
					grpDiscount.Visible = Conversions.ToBoolean(Operators.NotObject(defaultView[0][2]));
				}
				defaultView.RowFilter = "ControlName = 'grpTimeRange'";
				if (defaultView.Count != 0)
				{
					grpTimeRange.Visible = Conversions.ToBoolean(Operators.NotObject(defaultView[0][2]));
				}
				defaultView.RowFilter = "ControlName = 'grpPOS'";
				if (defaultView.Count != 0)
				{
					grpPOS.Visible = Conversions.ToBoolean(Operators.NotObject(defaultView[0][2]));
				}
				defaultView.RowFilter = "ControlName = 'txtBatchNo'";
				if (defaultView.Count != 0)
				{
					txtBatchNo.Visible = Conversions.ToBoolean(Operators.NotObject(defaultView[0][2]));
					lblBatchNO.Visible = Conversions.ToBoolean(Operators.NotObject(defaultView[0][2]));
				}
				defaultView.RowFilter = "ControlName = 'optOrderAlteration'";
				if (defaultView.Count != 0)
				{
					optOrderAlteration.Visible = Conversions.ToBoolean(Operators.NotObject(defaultView[0][2]));
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ChkOfflineTill_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (ChkOfflineTill.Checked)
			{
				grdAllRecords.RootTable.Columns[51].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[51].Visible = false;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkGroupDisPrds_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (chkGroupDisPrds.Checked)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array;
					if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
					{
						string text = ModUtlVariables.gstrSelectedAttribute + ",Invoice,Is Discounted";
						array = text.Split(',');
					}
					else
					{
						grdAllRecords.RootTable.Groups.Clear();
						array = "Invoice,Is Discounted".Split(',');
					}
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
				else if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num5 = array.Length - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 <= num4)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num6].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup);
							grdAllRecords.RootTable.Columns[array[num6].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num6++;
							continue;
						}
						break;
					}
				}
				else if (sender != null)
				{
					grdAllRecords.RootTable.Groups.Clear();
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void ChkReturnReason_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (ChkReturnReason.Checked)
			{
				grdAllRecords.RootTable.Columns[54].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[54].Visible = false;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_FormattingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void btnprint2_Click(object sender, EventArgs e)
	{
		try
		{
			FunAddProductWiseReportPramaters();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabShopSalesReport_SelectedIndexChanged(object sender, EventArgs e)
	{
		TabControl tabControl = (TabControl)sender;
		if (Operators.CompareString(tabControl.SelectedTab.Text, "Criteria", TextCompare: false) == 0)
		{
			btnprint1.Visible = false;
			btnprint2.Visible = false;
		}
		else if ((grdAllRecords.RecordCount > 0) & optDetailReport.Checked)
		{
			btnprint1.Visible = true;
			btnprint2.Visible = true;
		}
		else
		{
			btnprint1.Visible = false;
			btnprint2.Visible = false;
		}
	}
}
