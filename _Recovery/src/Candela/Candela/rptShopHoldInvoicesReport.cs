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
using Utility;

namespace Candela;

[DesignerGenerated]
public class rptShopHoldInvoicesReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		Shop = 0,
		POS = 1,
		SaleDate = 2,
		SaleTime = 3,
		Invoice = 4,
		ProductCode = 5,
		ProductName = 6,
		Size = 7,
		Colour = 8,
		Quantity = 9,
		Sales = 10,
		Discount = 11,
		CustDiscount = 12,
		MktDiscount = 13,
		AdjDiscount = 14,
		Cash = 15,
		Card = 16,
		NetSales = 17,
		PicName = 32,
		Pic = 33,
		Comments = 35,
		BatchNo = 36,
		MOP = 37,
		TechnicalDetail = 38,
		Day = 39,
		Cost = 40,
		GrossMargin = 41,
		CreditSale = 42,
		GrossSale = 43,
		Tax = 44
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

	[AccessedThroughProperty("btnprint")]
	private Button _btnprint;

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
			RowActionEventHandler value2 = grdAllRecords_RowDoubleClick;
			RowLoadEventHandler value3 = grdAllRecords_LoadingRow;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
				_grdAllRecords.LoadingRow -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
				_grdAllRecords.LoadingRow += value3;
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
			EventHandler value2 = btnprint_Click;
			if (_btnprint != null)
			{
				_btnprint.Click -= value2;
			}
			_btnprint = value;
			if (_btnprint != null)
			{
				_btnprint.Click += value2;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.rptShopHoldInvoicesReport));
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
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtBatchNo = new System.Windows.Forms.TextBox();
		this.lblBatchNO = new System.Windows.Forms.Label();
		this.chkPic = new System.Windows.Forms.CheckBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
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
		this.Label3 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.TabShopSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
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
		this.optSummaryReport.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.optSummaryReport;
		location = new System.Drawing.Point(116, 11);
		radioButton.Location = location;
		this.optSummaryReport.Name = "optSummaryReport";
		System.Windows.Forms.RadioButton radioButton2 = this.optSummaryReport;
		size = new System.Drawing.Size(113, 24);
		radioButton2.Size = size;
		this.optSummaryReport.TabIndex = 1;
		this.optSummaryReport.TabStop = true;
		this.optSummaryReport.Text = "Summary Report";
		this.optSummaryReport.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optDetailReport;
		location = new System.Drawing.Point(6, 14);
		radioButton3.Location = location;
		this.optDetailReport.Name = "optDetailReport";
		System.Windows.Forms.RadioButton radioButton4 = this.optDetailReport;
		size = new System.Drawing.Size(104, 18);
		radioButton4.Size = size;
		this.optDetailReport.TabIndex = 0;
		this.optDetailReport.Text = "Detail Report";
		this.optDetailReport.UseVisualStyleBackColor = true;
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
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 9);
		obj.Location = location;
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
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 400);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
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
		this.grpTimeRange.BackColor = System.Drawing.SystemColors.Control;
		this.grpTimeRange.Controls.Add(this.chkTimeRange);
		this.grpTimeRange.Controls.Add(this.dtpToTime);
		this.grpTimeRange.Controls.Add(this.Label4);
		this.grpTimeRange.Controls.Add(this.dtpFromTime);
		System.Windows.Forms.GroupBox groupBox9 = this.grpTimeRange;
		location = new System.Drawing.Point(9, 53);
		groupBox9.Location = location;
		this.grpTimeRange.Name = "grpTimeRange";
		System.Windows.Forms.GroupBox groupBox10 = this.grpTimeRange;
		size = new System.Drawing.Size(215, 43);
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
		location = new System.Drawing.Point(116, 17);
		dateTimePicker.Location = location;
		this.dtpToTime.Name = "dtpToTime";
		this.dtpToTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToTime;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker2.Size = size;
		this.dtpToTime.TabIndex = 2;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(100, 16);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label4.TabIndex = 1;
		this.Label4.Text = "_";
		this.dtpFromTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromTime;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromTime.Name = "dtpFromTime";
		this.dtpFromTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromTime;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker4.Size = size;
		this.dtpFromTime.TabIndex = 0;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.chkRountDiscount);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox7;
		location = new System.Drawing.Point(692, 9);
		groupBox11.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox7;
		size = new System.Drawing.Size(72, 43);
		groupBox12.Size = size;
		this.GroupBox7.TabIndex = 5;
		this.GroupBox7.TabStop = false;
		System.Windows.Forms.CheckBox checkBox5 = this.chkRountDiscount;
		location = new System.Drawing.Point(5, 15);
		checkBox5.Location = location;
		this.chkRountDiscount.Name = "chkRountDiscount";
		System.Windows.Forms.CheckBox checkBox6 = this.chkRountDiscount;
		size = new System.Drawing.Size(65, 18);
		checkBox6.Size = size;
		this.chkRountDiscount.TabIndex = 0;
		this.chkRountDiscount.Text = "Rnd Dis";
		this.chkRountDiscount.UseVisualStyleBackColor = true;
		this.grpDiscount.BackColor = System.Drawing.SystemColors.Control;
		this.grpDiscount.Controls.Add(this.cmbDiscount);
		System.Windows.Forms.GroupBox groupBox13 = this.grpDiscount;
		location = new System.Drawing.Point(376, 9);
		groupBox13.Location = location;
		this.grpDiscount.Name = "grpDiscount";
		System.Windows.Forms.GroupBox groupBox14 = this.grpDiscount;
		size = new System.Drawing.Size(146, 43);
		groupBox14.Size = size;
		this.grpDiscount.TabIndex = 4;
		this.grpDiscount.TabStop = false;
		this.grpDiscount.Text = "Discount Type";
		this.cmbDiscount.AccessibleDescription = "Text";
		this.cmbDiscount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDiscount.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbDiscount;
		location = new System.Drawing.Point(7, 16);
		comboBox.Location = location;
		this.cmbDiscount.Name = "cmbDiscount";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDiscount;
		size = new System.Drawing.Size(129, 21);
		comboBox2.Size = size;
		this.cmbDiscount.TabIndex = 0;
		this.grpPOS.BackColor = System.Drawing.SystemColors.Control;
		this.grpPOS.Controls.Add(this.cboPOS);
		System.Windows.Forms.GroupBox groupBox15 = this.grpPOS;
		location = new System.Drawing.Point(602, 53);
		groupBox15.Location = location;
		this.grpPOS.Name = "grpPOS";
		System.Windows.Forms.GroupBox groupBox16 = this.grpPOS;
		size = new System.Drawing.Size(160, 43);
		groupBox16.Size = size;
		this.grpPOS.TabIndex = 4;
		this.grpPOS.TabStop = false;
		this.grpPOS.Text = "POS";
		this.cboPOS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboPOS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboPOS;
		location = new System.Drawing.Point(7, 16);
		comboBox3.Location = location;
		this.cboPOS.Name = "cboPOS";
		System.Windows.Forms.ComboBox comboBox4 = this.cboPOS;
		size = new System.Drawing.Size(147, 21);
		comboBox4.Size = size;
		this.cboPOS.TabIndex = 0;
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.txtCustomerCode);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox9;
		location = new System.Drawing.Point(528, 9);
		groupBox17.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox9;
		size = new System.Drawing.Size(159, 43);
		groupBox18.Size = size;
		this.GroupBox9.TabIndex = 2;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Customer No";
		this.txtCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.txtCustomerCode.Alternate_Card_No = null;
		this.txtCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj3 = this.txtCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj3.Card_Cash_Discount = card_Cash_Discount;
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
		this.txtCustomerCode.NTNNO = null;
		card_Cash_Discount = (this.txtCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Pin_Code = null;
		this.txtCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.txtCustomerCode.SelectedCustomerShopID = 0;
		this.txtCustomerCode.ShowAddCustomer = false;
		this.txtCustomerCode.ShowOnlyCreditCustomers = false;
		this.txtCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj6 = this.txtCustomerCode;
		size = new System.Drawing.Size(144, 20);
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
		location = new System.Drawing.Point(230, 53);
		groupBox19.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox6;
		size = new System.Drawing.Size(366, 43);
		groupBox20.Size = size;
		this.GroupBox6.TabIndex = 3;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Sales Type";
		this.chkCashCard.Checked = true;
		this.chkCashCard.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox7 = this.chkCashCard;
		location = new System.Drawing.Point(272, 19);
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
		location = new System.Drawing.Point(174, 19);
		checkBox9.Location = location;
		this.chkCustCredit.Name = "chkCustCredit";
		System.Windows.Forms.CheckBox checkBox10 = this.chkCustCredit;
		size = new System.Drawing.Size(84, 18);
		checkBox10.Size = size;
		this.chkCustCredit.TabIndex = 2;
		this.chkCustCredit.Text = "Cust. Credit";
		this.chkCustCredit.UseVisualStyleBackColor = true;
		this.chkCreditCard.Checked = true;
		this.chkCreditCard.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox11 = this.chkCreditCard;
		location = new System.Drawing.Point(77, 20);
		checkBox11.Location = location;
		this.chkCreditCard.Name = "chkCreditCard";
		System.Windows.Forms.CheckBox checkBox12 = this.chkCreditCard;
		size = new System.Drawing.Size(85, 17);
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
		size = new System.Drawing.Size(52, 18);
		checkBox14.Size = size;
		this.chkCash.TabIndex = 0;
		this.chkCash.Text = "Cash";
		this.chkCash.UseVisualStyleBackColor = true;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.txtInvoiceTo);
		this.GroupBox5.Controls.Add(this.txtInvoiceFrom);
		this.GroupBox5.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox5;
		location = new System.Drawing.Point(230, 9);
		groupBox21.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox5;
		size = new System.Drawing.Size(140, 43);
		groupBox22.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Invoice Range";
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
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox23.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox4;
		size = new System.Drawing.Size(215, 43);
		groupBox24.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpToDate;
		location = new System.Drawing.Point(116, 17);
		dateTimePicker5.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpToDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker6.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(100, 16);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker7.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpFromDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker8.Size = size;
		this.dtpFromDate.TabIndex = 0;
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
		System.Windows.Forms.CheckBox checkBox15 = this.chkPic;
		location = new System.Drawing.Point(584, 39);
		checkBox15.Location = location;
		this.chkPic.Name = "chkPic";
		System.Windows.Forms.CheckBox checkBox16 = this.chkPic;
		size = new System.Drawing.Size(177, 18);
		checkBox16.Size = size;
		this.chkPic.TabIndex = 10;
		this.chkPic.Text = "Show Product Picture";
		this.chkPic.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.CheckBox checkBox17 = this.chkBatchNo;
		location = new System.Drawing.Point(332, 11);
		checkBox17.Location = location;
		this.chkBatchNo.Name = "chkBatchNo";
		System.Windows.Forms.CheckBox checkBox18 = this.chkBatchNo;
		size = new System.Drawing.Size(135, 18);
		checkBox18.Size = size;
		this.chkBatchNo.TabIndex = 12;
		this.chkBatchNo.Text = "Batch No";
		this.chkBatchNo.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkCustomerDiscount;
		location = new System.Drawing.Point(98, 29);
		checkBox19.Location = location;
		this.chkCustomerDiscount.Name = "chkCustomerDiscount";
		System.Windows.Forms.CheckBox checkBox20 = this.chkCustomerDiscount;
		size = new System.Drawing.Size(87, 18);
		checkBox20.Size = size;
		this.chkCustomerDiscount.TabIndex = 3;
		this.chkCustomerDiscount.Text = "Cust Dis";
		this.chkCustomerDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox21 = this.chkComments;
		location = new System.Drawing.Point(191, 11);
		checkBox21.Location = location;
		this.chkComments.Name = "chkComments";
		System.Windows.Forms.CheckBox checkBox22 = this.chkComments;
		size = new System.Drawing.Size(135, 18);
		checkBox22.Size = size;
		this.chkComments.TabIndex = 11;
		this.chkComments.Text = "Show Comments";
		this.chkComments.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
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
		size = new System.Drawing.Size(999, 437);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.CheckBox checkBox23 = this.chkDiscount;
		location = new System.Drawing.Point(98, 12);
		checkBox23.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox24 = this.chkDiscount;
		size = new System.Drawing.Size(67, 18);
		checkBox24.Size = size;
		this.chkDiscount.TabIndex = 2;
		this.chkDiscount.Text = "Dis";
		this.chkDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox25 = this.chkProductDetail;
		location = new System.Drawing.Point(191, 29);
		checkBox25.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox26 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 18);
		checkBox26.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.CheckBox checkBox27 = this.chkAdjDiscount;
		location = new System.Drawing.Point(6, 29);
		checkBox27.Location = location;
		this.chkAdjDiscount.Name = "chkAdjDiscount";
		System.Windows.Forms.CheckBox checkBox28 = this.chkAdjDiscount;
		size = new System.Drawing.Size(86, 18);
		checkBox28.Size = size;
		this.chkAdjDiscount.TabIndex = 1;
		this.chkAdjDiscount.Text = "Adj Dis";
		this.chkAdjDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox29 = this.chkMktDiscount;
		location = new System.Drawing.Point(6, 12);
		checkBox29.Location = location;
		this.chkMktDiscount.Name = "chkMktDiscount";
		System.Windows.Forms.CheckBox checkBox30 = this.chkMktDiscount;
		size = new System.Drawing.Size(83, 17);
		checkBox30.Size = size;
		this.chkMktDiscount.TabIndex = 0;
		this.chkMktDiscount.Text = "Mkt Dis";
		this.chkMktDiscount.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 6;
		this.btnprint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button3 = this.btnprint;
		location = new System.Drawing.Point(911, 0);
		button3.Location = location;
		this.btnprint.Name = "btnprint";
		System.Windows.Forms.Button button4 = this.btnprint;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnprint.TabIndex = 10;
		this.btnprint.Tag = "HideText";
		this.btnprint.Text = " ";
		this.btnprint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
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
		this.btnSave.TabIndex = 5;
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
		this.Label3.Text = "B-07 Sale Invoices Holding Report";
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
		this.Controls.Add(this.TabShopSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "rptShopHoldInvoicesReport";
		this.Text = "B-07 Sale Invoices Holding Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabShopSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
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
		DataTable dataTable = (DataTable)grdAllRecords.DataSource;
		Hashtable hashtable = new Hashtable();
		hashtable.Add("ReportPath", "\\Sales Reports\\rptShopSaleReport.rpt");
		hashtable.Add("DataTable", dataTable);
		global::Utility.Utility.gReportDataTable = dataTable;
		hashtable.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
		hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
		hashtable.Add("FromDate", Strings.Format(dtpFromDate.Value, "dd/MM/yyyy"));
		hashtable.Add("ToDate", Strings.Format(dtpToDate.Value, "dd/MM/yyyy"));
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

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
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
			dataRow2["Discount Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow2, 0);
			DataView defaultView = all.DefaultView;
			defaultView.RowFilter = "[Charge To] = 'Product' or [Discount Name] = '" + ModUtlVariables.gstrComboZeroIndexString + "' or [Discount Name] = 'All'";
			cmbDiscount.ValueMember = "[Discount ID]";
			cmbDiscount.DisplayMember = "Discounts";
			cmbDiscount.DataSource = defaultView.ToTable();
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
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[39].Position = 4;
				grdAllRecords.RootTable.Columns[38].Position = 9;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[40].Visible = false;
				grdAllRecords.RootTable.Columns[41].Visible = false;
				grdAllRecords.RootTable.Columns[44].Visible = false;
				grdAllRecords.RootTable.Columns[43].Visible = false;
				grdAllRecords.RootTable.Columns[42].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[39].Visible = false;
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[35].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[12].Visible = false;
				grdAllRecords.RootTable.Columns[13].Visible = false;
				grdAllRecords.RootTable.Columns[11].Visible = false;
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[2].Visible = true;
				grdAllRecords.RootTable.Columns[4].Visible = true;
				grdAllRecords.RootTable.Columns[3].AllowGroup = false;
				grdAllRecords.RootTable.Columns[3].AllowRemove = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[3].AllowDrag = true;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[40].Position = grdAllRecords.RootTable.Columns[17].Position + 1;
					grdAllRecords.RootTable.Columns[41].Position = grdAllRecords.RootTable.Columns[17].Position + 2;
					grdAllRecords.RootTable.Columns[44].Position = grdAllRecords.RootTable.Columns[17].Position - 1;
					grdAllRecords.RootTable.Columns[43].Position = grdAllRecords.RootTable.Columns[17].Position - 2;
					grdAllRecords.RootTable.Columns[42].Position = grdAllRecords.RootTable.Columns[17].Position - 3;
				}
				else
				{
					grdAllRecords.RootTable.Columns[40].Visible = false;
					grdAllRecords.RootTable.Columns[41].Visible = false;
				}
				if (optSummaryReport.Checked)
				{
					grdAllRecords.RootTable.Columns[5].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[5].Visible = true;
					grdAllRecords.RootTable.Columns[42].Visible = false;
				}
				grdAllRecords.RootTable.Columns[9].Visible = true;
				grdAllRecords.RootTable.Columns[17].Visible = true;
				grdAllRecords.RootTable.Columns[10].Visible = true;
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
						if (column.Index == 16)
						{
							column.Visible = false;
						}
						if (column.Index == 15)
						{
							column.Visible = false;
						}
						if (column.Index == 5)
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
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[3].FormatString = "hh:mm:ss tt";
				grdAllRecords.RootTable.Columns[42].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[42].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[42].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[44].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[44].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[44].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[43].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[43].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[43].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[17].HeaderAlignment = TextAlignment.Far;
				if (mobjControlList["ViewTechDetail"] == null)
				{
					grdAllRecords.RootTable.Columns[38].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[38].Visible = true;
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
			btnprint.Visible = false;
			optOrderAlteration.Visible = false;
			grpDiscount.Visible = false;
			GroupBox5.Visible = false;
			chkPic.Visible = false;
			txtBatchNo.Visible = false;
			lblBatchNO.Visible = false;
			GroupBox7.Visible = false;
			GroupBox13.Visible = false;
			GroupBox9.Visible = false;
			GroupBox6.Visible = false;
			chkProductGroup.Visible = false;
			optSummaryReport.Checked = true;
			optDetailReport.Checked = false;
			chkBatchNo.Visible = false;
			chkProductDetail.Visible = false;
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
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			if (optDetailReport.Checked)
			{
				chkProductDetail.Enabled = true;
				Application.DoEvents();
				grdAllRecords.RootTable.Columns[6].Visible = true;
				grdAllRecords.RootTable.Columns[6].Bound = true;
				grdAllRecords.RootTable.Columns[6].DataMember = "Product Name";
				grdAllRecords.RootTable.Columns[5].Visible = true;
				grdAllRecords.RootTable.Columns[5].Bound = true;
				grdAllRecords.RootTable.Columns[5].DataMember = "Product Code";
				grdAllRecords.RootTable.Columns[7].Visible = true;
				grdAllRecords.RootTable.Columns[7].Bound = true;
				grdAllRecords.RootTable.Columns[7].DataMember = "Size";
				grdAllRecords.RootTable.Columns[8].Visible = true;
				grdAllRecords.RootTable.Columns[8].Bound = true;
				grdAllRecords.RootTable.Columns[8].DataMember = "Colors";
				Application.DoEvents();
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					if (cboPOS.SelectedIndex > 0)
					{
						stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name Shop , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name AS POS ,convert(datetime ,  left(tblsalesholding.sale_date , 11)) as Date, tblsalesholding.sale_date as Time, tblsalesholding.sale_id as Invoice, tblDefProducts.Product_number  AS [Product Code] ,");
					}
					else
					{
						stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name AS Shop , convert(datetime ,  left(tblsalesholding.sale_date , 11)) as Date ,tblsalesholding.sale_date as Time, tblsalesholding.sale_id as Invoice , tblDefProducts.Product_number  AS [Product Code] , ");
					}
				}
				else if (cboPOS.SelectedIndex > 0)
				{
					stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name as Shop , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name AS POS ,convert(datetime ,  left(tblsalesholding.sale_date , 11)) as Date,tblsalesholding.sale_date as Time, tblsalesholding.sale_id as Invoice,case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code] , ");
				}
				else
				{
					stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name AS Shop ,convert(datetime ,  left(tblsalesholding.sale_date , 11)) as Date,tblsalesholding.sale_date as Time, tblsalesholding.sale_id as Invoice,case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], ");
				}
				Application.DoEvents();
				stringBuilder.AppendLine(" tbldefproducts.item_name as [Product Name], tbldefsizes.field_name as Size, tbldefCombinitions.field_name as Colors,");
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_In_Reports").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" convert(decimal(10,3), isnull(tblsaleslineitemsholding.qty,0)/case (isnull(pur_con_factor,0)) When 0  then 1  else pur_con_factor end) AS Quantity, ");
				}
				else
				{
					stringBuilder.AppendLine(" isnull(tblsaleslineitemsholding.qty,0) as Quantity,");
				}
				stringBuilder.AppendLine(" isnull((tblsaleslineitemsholding.unit_price*tblsaleslineitemsholding.qty),0) as [Sales], ");
				stringBuilder.AppendLine(" isnull(tblsaleslineitemsholding.product_discount_amount,0)* isnull(tblsaleslineitemsholding.qty,0) as Discount, ");
				stringBuilder.AppendLine(" isnull(tblsaleslineitemsholding.mem_discount_amount,0)* isnull(tblsaleslineitemsholding.qty,0) as [Cust. Discount],");
				stringBuilder.AppendLine("  tblsalesholding.Cash_amt AS [Cash Amt], tblsalesholding.Card_amt as [Credit Card Amt] , tblDefProducts.Product_Pic, adjustment_comments as Comments");
				stringBuilder.AppendLine(" ,tblsaleslineitemsholding.Product_Batch_No as [Batch No],");
				grdAllRecords.RootTable.Columns[37].Visible = true;
				stringBuilder.AppendLine("(CASE When tblsalesholding.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblsalesholding.credit_card_id, 0) > 0 THEN 'Credit Card' ");
				stringBuilder.AppendLine("when isnull(tblsalesholding.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS [MOP], tblDefProducts.Technical_details AS [Technical Details], datename(dw,tblsalesholding.sale_date) as [Day], ");
				stringBuilder.AppendLine(" (ISNULL(tblsaleslineitemsholding.qty,0) * ISNULL(tblsaleslineitemsholding.avg_Cost,0)) AS [Cost], ");
				stringBuilder.AppendLine(" (tblSalesLineItemsholding.qty * tblSalesLineItemsholding.Unit_price) - ((ISNULL(tblSalesLineItemsholding.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItemsholding.qty, 0)) + (ISNULL(tblSalesLineItemsholding.mem_discount_amount, 0) * ISNULL(tblSalesLineItemsholding.qty, 0)) ");
				stringBuilder.AppendLine("  ) - (tblSalesLineItemsholding.qty * tblSalesLineItemsholding.avg_Cost) AS [Gross Margin] ");
				stringBuilder.AppendLine(", (tblsaleslineitemsholding.qty * tblsaleslineitemsholding.Unit_price) - ((ISNULL(tblsaleslineitemsholding.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblsaleslineitemsholding.qty, 0)) + (ISNULL(tblsaleslineitemsholding.mem_discount_amount, 0) * ISNULL(tblsaleslineitemsholding.qty, 0)) ");
				stringBuilder.AppendLine("   + (isnull(tblsaleslineitemsholding.vatchargedperunit,0)  *  (tblsaleslineitemsholding.qty / case isnull(tblsaleslineitemsholding.pro_weight,0) when 0 then 1 else tblsaleslineitemsholding.pro_weight end ))) as [Gross Sale]");
				stringBuilder.AppendLine(", isnull(tblsaleslineitemsholding.vatchargedperunit,0)  *  (tblsaleslineitemsholding.qty / case isnull(tblsaleslineitemsholding.pro_weight,0) when 0 then 1 else tblsaleslineitemsholding.pro_weight end ) as Tax  ");
				stringBuilder.AppendLine("   FROM         tblDefProducts INNER JOIN");
				stringBuilder.AppendLine("tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
				stringBuilder.AppendLine("tblSalesholding INNER JOIN");
				stringBuilder.AppendLine("tblSalesLineItemsholding ON tblsalesholding.sale_id = tblsaleslineitemsholding.sale_id AND tblsalesholding.shop_id = tblsaleslineitemsholding.shop_id INNER JOIN");
				stringBuilder.AppendLine("tblDefShops ON tblsalesholding.shop_id = tblDefShops.shop_id INNER JOIN");
				stringBuilder.AppendLine("tblProductItem ON tblsaleslineitemsholding.Product_Item_ID = tblProductItem.Product_Item_ID ON ");
				stringBuilder.AppendLine("tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN");
				stringBuilder.AppendLine("tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
				stringBuilder.AppendLine("tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
				stringBuilder.AppendLine("tblDefCombinitions ON tblProductItem.combinition_id = tblDefCombinitions.combinition_id");
			}
			else if (optSummaryReport.Checked)
			{
				chkProductDetail.Checked = false;
				chkProductDetail.Enabled = false;
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[6].Bound = false;
				grdAllRecords.RootTable.Columns[5].Visible = false;
				grdAllRecords.RootTable.Columns[5].Bound = false;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[7].Bound = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[8].Bound = false;
				grdAllRecords.RootTable.Columns[37].Visible = false;
				Application.DoEvents();
				if (cboPOS.SelectedIndex > 0)
				{
					stringBuilder.AppendLine("Select   tblDefShops.shop_name Shop , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name AS POS ,convert(datetime ,  left(tblsalesholding.sale_date , 11)) as Date,tblsalesholding.sale_date as Time, tblsalesholding.sale_id as Invoice,");
				}
				else
				{
					stringBuilder.AppendLine("Select  tblDefShops.shop_name AS Shop , convert(datetime ,  left(tblsalesholding.sale_date , 11)) as Date,tblsalesholding.sale_date as Time, tblsalesholding.sale_id as Invoice ,  ");
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_In_Reports").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" convert(decimal(10,3), isnull(SUM(ISNULL(tblsaleslineitemsholding.qty, 0)/case (isnull(pur_con_factor,0)) When 0  then 1  else pur_con_factor end),0)) AS Quantity, ");
				}
				else
				{
					stringBuilder.AppendLine(" isnull(SUM(ISNULL(tblsaleslineitemsholding.qty, 0)), 0 ) AS Quantity,");
				}
				stringBuilder.AppendLine(" isnull(SUM(ISNULL(tblsaleslineitemsholding.Unit_price * tblsaleslineitemsholding.qty, 0)),0) AS Sales, ");
				stringBuilder.AppendLine(" SUM(ISNULL(tblsaleslineitemsholding.qty,0) * ISNULL(tblsaleslineitemsholding.avg_Cost,0)) AS [Cost], ");
				stringBuilder.AppendLine(" SUM(tblSalesLineItemsholding.qty * tblSalesLineItemsholding.Unit_price) - (SUM(ISNULL(tblSalesLineItemsholding.product_discount_amount, 0) ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItemsholding.qty, 0)) + SUM(ISNULL(tblSalesLineItemsholding.mem_discount_amount, 0) * ISNULL(tblSalesLineItemsholding.qty, 0)) ");
				stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesholding.mark_Discount, 0)) - SUM(ISNULL(tblSalesholding.adjustment_amount, 0))) - SUM(tblSalesLineItemsholding.qty * tblSalesLineItemsholding.avg_Cost) AS [Gross Margin], ");
				stringBuilder.AppendLine(" isnull(SUM(ISNULL(tblsaleslineitemsholding.product_discount_amount, 0) * ISNULL(tblsaleslineitemsholding.qty, 0)),0) AS Discount, isnull(SUM(ISNULL(tblsaleslineitemsholding.mem_discount_amount, 0) * ISNULL(tblsaleslineitemsholding.qty, 0)),0 )");
				stringBuilder.AppendLine(" AS [Cust. Discount], ISNULL(tblsalesholding.mark_discount, 0) AS [Mkt Discount], ");
				stringBuilder.AppendLine("  ISNULL(tblsalesholding.adjustment_amount, 0) AS [Adj Discount], isnull(tblsalesholding.Cash_amt,0) AS [Cash Amt], isnull(tblsalesholding.Card_amt,0) AS [Credit Card Amt] , adjustment_comments as Comments");
				stringBuilder.AppendLine(" , isnull(tblsalesholding.CreditAmount,0) as [Credit Sale]  ");
				stringBuilder.AppendLine(", sum((tblsaleslineitemsholding.qty * tblsaleslineitemsholding.Unit_price) - ((ISNULL(tblsaleslineitemsholding.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblsaleslineitemsholding.qty, 0)) + (ISNULL(tblsaleslineitemsholding.mem_discount_amount, 0) * ISNULL(tblsaleslineitemsholding.qty, 0)) ");
				stringBuilder.AppendLine(" + ISNULL(tblsalesholding.mark_discount, 0) - ISNULL(tblsalesholding.adjustment_amount, 0)) + (isnull(tblsaleslineitemsholding.vatchargedperunit,0)  *  (tblsaleslineitemsholding.qty / case isnull(tblsaleslineitemsholding.pro_weight,0) when 0 then 1 else tblsaleslineitemsholding.pro_weight end ))) as [Gross Sale]");
				stringBuilder.AppendLine(",  sum(isnull(tblsaleslineitemsholding.vatchargedperunit,0)  *  (tblsaleslineitemsholding.qty / case isnull(tblsaleslineitemsholding.pro_weight,0) when 0 then 1 else tblsaleslineitemsholding.pro_weight end )) as Tax ");
				stringBuilder.AppendLine("  FROM         tblDefProducts INNER JOIN");
				stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
				stringBuilder.AppendLine(" tblsalesholding INNER JOIN");
				stringBuilder.AppendLine(" tblsaleslineitemsholding ON tblsalesholding.sale_id = tblsaleslineitemsholding.sale_id AND tblsalesholding.shop_id = tblsaleslineitemsholding.shop_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefShops ON tblsalesholding.shop_id = tblDefShops.shop_id INNER JOIN");
				stringBuilder.AppendLine(" tblProductItem ON tblsaleslineitemsholding.Product_Item_ID = tblProductItem.Product_Item_ID ON");
				stringBuilder.AppendLine(" tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id");
			}
			if (cboPOS.SelectedIndex > 0)
			{
				stringBuilder.AppendLine("Inner Join  tblComputerList ON tblsalesholding.pos_code = tblComputerList.POS_code");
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
				stringBuilder.AppendLine(" AND tblsalesholding.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" AND tblDefProductPrice.End_date Is Null");
			Application.DoEvents();
			if (optSales.Checked)
			{
				stringBuilder.AppendLine(" AND tblsaleslineitemsholding.qty >= 0");
			}
			else if (optReturn.Checked)
			{
				stringBuilder.AppendLine(" AND tblsaleslineitemsholding.qty < 0");
			}
			else if (optOrderAlteration.Checked)
			{
				stringBuilder.AppendLine(" And (tblsalesholding.External_ref_type = 'Order' or tblsalesholding.External_ref_type = 'Alteration') ");
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString);
			Application.DoEvents();
			if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) != 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) == 0))
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine("tblsalesholding.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
				}
				else
				{
					stringBuilder.AppendLine(" And tblsalesholding.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
				}
			}
			else if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) == 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) != 0))
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine("tblsalesholding.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
				}
				else
				{
					stringBuilder.AppendLine(" And tblsalesholding.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
				}
				Application.DoEvents();
			}
			else if ((Operators.CompareString(txtInvoiceFrom.Text.Trim(), "", TextCompare: false) != 0) & (Operators.CompareString(txtInvoiceTo.Text.Trim(), "", TextCompare: false) != 0))
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine("tblsalesholding.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
				}
				else
				{
					stringBuilder.AppendLine(" And tblsalesholding.sale_id >='" + txtInvoiceFrom.Text.Trim() + "'");
				}
				Application.DoEvents();
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine("tblsalesholding.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
				}
				else
				{
					stringBuilder.AppendLine(" And tblsalesholding.sale_id <='" + txtInvoiceTo.Text.Trim() + "'");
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
					stringBuilder.AppendLine("tblsalesholding.member_ID =" + Conversions.ToString(txtCustomerCode.CustomerID) + " and tblsalesholding.MemberShopid =" + Conversions.ToString(txtCustomerCode.SelectedCustomerShopID) + "");
				}
				else
				{
					stringBuilder.AppendLine(" And tblsalesholding.member_ID =" + Conversions.ToString(txtCustomerCode.CustomerID) + " and tblsalesholding.MemberShopid =" + Conversions.ToString(txtCustomerCode.SelectedCustomerShopID) + "");
				}
			}
			Application.DoEvents();
			if (!chkCash.Checked & !chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and (tblsalesholding.isMixSale =1)  ");
			}
			else if (!chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and (tblsalesholding.credit_card_id is Null) And (isCreditSale = 1) and (tblsalesholding.isMixSale  =0 or tblsalesholding.isMixSale is null)");
			}
			else if (!chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and  ((isCreditSale =1 ) Or (tblsalesholding.isMixSale  =1))");
			}
			else if (!chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and (tblsalesholding.credit_card_id is Not Null) and (tblsalesholding.isMixSale  =0 or tblsalesholding.isMixSale is null)");
			}
			else if (!chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and ((tblsalesholding.credit_card_id is Not Null)Or (tblsalesholding.isMixSale  =1) )");
			}
			else if (!chkCash.Checked & chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and( (tblsalesholding.credit_card_id is Not Null)Or (isCreditSale = 1) or (tblsalesholding.isMixSale  =0 or tblsalesholding.isMixSale is null))  ");
			}
			else if (!chkCash.Checked & chkCreditCard.Checked & chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and ((tblsalesholding.credit_card_id is Not Null)Or (isCreditSale = 1)Or (tblsalesholding.isMixSale  =1)) ");
			}
			else if (chkCash.Checked & !chkCreditCard.Checked & !chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and ((tblsalesholding.credit_card_id is Null) AND ((isCreditSale =0 )OR (isCreditSale Is Null )) and (tblsalesholding.isMixSale  =0 or tblsalesholding.isMixSale is null))  ");
			}
			else if (chkCash.Checked & !chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and ((tblsalesholding.credit_card_id is Null) AND ((isCreditSale =0 )OR (isCreditSale Is Null )) or (tblsalesholding.isMixSale  =1))  ");
			}
			else if (chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and (tblsalesholding.credit_card_id is Null)  and (tblsalesholding.isMixSale  =0 or tblsalesholding.isMixSale is null)  ");
			}
			else if (chkCash.Checked & !chkCreditCard.Checked & chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and (tblsalesholding.credit_card_id is Null or tblsalesholding.ismixsale = 1) ");
			}
			else if (chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and  (tblsalesholding.isMixSale  =0 or tblsalesholding.isMixSale is null) and ((isCreditSale =0 )OR (isCreditSale Is Null ))  ");
			}
			else if (chkCash.Checked & chkCreditCard.Checked & !chkCustCredit.Checked & chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and ((isCreditSale =0 )OR (isCreditSale Is Null )) ");
			}
			else if (chkCash.Checked & chkCreditCard.Checked & chkCustCredit.Checked & !chkCashCard.Checked)
			{
				stringBuilder.AppendLine(" and (tblsalesholding.isMixSale  =0 or tblsalesholding.isMixSale is null ) ");
			}
			if (cmbDiscount.SelectedIndex > 0)
			{
				if (Operators.CompareString(cmbDiscount.Text, "All", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" and tblsaleslineitemsholding.Discount_ID > 0 ");
				}
				else
				{
					stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(" and tblsaleslineitemsholding.Discount_ID = ", ((DataRowView)cmbDiscount.SelectedValue)[0])));
				}
			}
			if (Operators.CompareString(txtBatchNo.Text.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" and tblsaleslineitemsholding.Product_Batch_No = '" + txtBatchNo.Text.Trim() + "'");
			}
			Application.DoEvents();
			if (stringBuilder.Length == 0)
			{
				stringBuilder.AppendLine(" Order By tbldefshops.shop_name,tblsalesholding.sale_Date, tblsalesholding.sale_id");
				if (optSummaryReport.Checked)
				{
					stringBuilder.AppendLine("GROUP BY tblSalesholding.adjustment_amount, tblDefShops.shop_name, tblsalesholding.sale_date, tblsalesholding.sale_id, tblsalesholding.Cash_amt,tblsalesholding.Card_amt, tblDefProducts.Product_Pic, tblsalesholding.sale_date , adjustment_comments ");
					if (cboPOS.SelectedIndex > 0)
					{
						stringBuilder.AppendLine(" , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name");
					}
					stringBuilder.AppendLine(" ,isnull(tblsalesholding.CreditAmount,0), isnull(tblsalesholding.vat,0)");
				}
			}
			else
			{
				if (chkTimeRange.Checked)
				{
					stringBuilder.AppendLine(" And (CONVERT(datetime, CONVERT(VARCHAR(10), tblsalesholding.sale_date, 105), 105) BETWEEN '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "')");
					stringBuilder.AppendLine(" And  (CONVERT(VARCHAR(10), tblsalesholding.sale_date, 108) BETWEEN '" + dtpFromTime.Value.ToString("HH:mm:ss") + "' AND '" + dtpToTime.Value.ToString("HH:mm:ss") + "') ");
				}
				else
				{
					stringBuilder.AppendLine(" And  LEFT(CONVERT(varchar, tblsalesholding.sale_date, 120), 10) <= '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "' And Left(CONVERT(VarChar, tblsalesholding.Sale_date, 120), 10) >= '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "'");
				}
				if (optSummaryReport.Checked)
				{
					stringBuilder.AppendLine("GROUP BY tblsalesholding.mark_discount,tblSalesholding.adjustment_amount,tblDefShops.shop_name, tblsalesholding.sale_date, tblsalesholding.sale_id, tblsalesholding.Cash_amt,tblsalesholding.Card_amt, tblsalesholding.sale_date  , adjustment_comments ");
					if (cboPOS.SelectedIndex > 0)
					{
						stringBuilder.AppendLine(" , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name");
					}
					stringBuilder.AppendLine(" ,isnull(tblsalesholding.CreditAmount,0)");
				}
				stringBuilder.AppendLine(" Order By tbldefshops.shop_name,tblsalesholding.sale_Date, tblsalesholding.sale_id");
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
					Application.DoEvents();
					chkComments_CheckedChanged(chkComments, null);
					Application.DoEvents();
					chkBatchNo_CheckedChanged(chkBatchNo, null);
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Sale Invoices Holding Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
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

	private void frmShopSalesReport_Load(object sender, EventArgs e)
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
			if ((Operators.CompareString(Label3.Text, "C-11 Shop Sales Report", TextCompare: false) == 0) | (Operators.CompareString(Label3.Text, "C-11  Shop Sales Report(For Receipt Printer)", TextCompare: false) == 0))
			{
				btnprint.Visible = false;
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
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopSalesReport_Activated(object sender, EventArgs e)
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
			if ((grdAllRecords.RecordCount > 0) & (Operators.CompareString(Label3.Text, "C-11  Shop Sales Report(For Receipt Printer)", TextCompare: false) == 0) & optDetailReport.Checked)
			{
				btnprint.Visible = true;
			}
			else
			{
				btnprint.Visible = false;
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
				grdAllRecords.RootTable.Columns[6].Visible = checkBox.Checked;
				if (mobjControlList["ViewTechDetail"] != null)
				{
					grdAllRecords.RootTable.Columns[38].Visible = checkBox.Checked;
				}
				else
				{
					grdAllRecords.RootTable.Columns[38].Visible = false;
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[7].Visible = checkBox.Checked;
					grdAllRecords.RootTable.Columns[8].Visible = checkBox.Checked;
				}
				else
				{
					grdAllRecords.RootTable.Columns[7].Visible = false;
					grdAllRecords.RootTable.Columns[8].Visible = false;
				}
			}
			else if (Operators.CompareString(name, chkMktDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[13].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkAdjDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[14].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[11].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkCustomerDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[12].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkTimeRange.Name, TextCompare: false) == 0)
			{
				dtpFromTime.Enabled = checkBox.Checked;
				dtpToTime.Enabled = checkBox.Checked;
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
				if (chkRountDiscount.Checked)
				{
					GridEXCell gridEXCell = e.Row.Cells[12];
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					object[] array2 = array;
					GridEXCell gridEXCell2 = e.Row.Cells[12];
					array2[0] = RuntimeHelpers.GetObjectValue(gridEXCell2.Value);
					array[1] = MidpointRounding.ToEven;
					object[] array3 = array;
					object[] arguments = array3;
					bool[] array4 = new bool[2] { true, false };
					object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
					if (array4[0])
					{
						gridEXCell2.Value = RuntimeHelpers.GetObjectValue(array3[0]);
					}
					gridEXCell.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(obj), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					GridEXCell gridEXCell3 = e.Row.Cells[13];
					Type typeFromHandle2 = typeof(Math);
					array3 = new object[2];
					object[] array5 = array3;
					gridEXCell2 = e.Row.Cells[13];
					array5[0] = RuntimeHelpers.GetObjectValue(gridEXCell2.Value);
					array3[1] = MidpointRounding.ToEven;
					array = array3;
					object[] arguments2 = array;
					array4 = new bool[2] { true, false };
					object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
					if (array4[0])
					{
						gridEXCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
					}
					gridEXCell3.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(obj2), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					GridEXCell gridEXCell4 = e.Row.Cells[14];
					Type typeFromHandle3 = typeof(Math);
					array3 = new object[2];
					object[] array6 = array3;
					gridEXCell2 = e.Row.Cells[14];
					array6[0] = RuntimeHelpers.GetObjectValue(gridEXCell2.Value);
					array3[1] = MidpointRounding.ToEven;
					array = array3;
					object[] arguments3 = array;
					array4 = new bool[2] { true, false };
					object obj3 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array4);
					if (array4[0])
					{
						gridEXCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
					}
					gridEXCell4.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(obj3), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					GridEXCell gridEXCell5 = e.Row.Cells[11];
					Type typeFromHandle4 = typeof(Math);
					array3 = new object[2];
					object[] array7 = array3;
					gridEXCell2 = e.Row.Cells[11];
					array7[0] = RuntimeHelpers.GetObjectValue(gridEXCell2.Value);
					array3[1] = MidpointRounding.ToEven;
					array = array3;
					object[] arguments4 = array;
					array4 = new bool[2] { true, false };
					object obj4 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments4, null, null, array4);
					if (array4[0])
					{
						gridEXCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
					}
					gridEXCell5.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(obj4), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				}
				else
				{
					e.Row.Cells[12].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[12].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					e.Row.Cells[13].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[13].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					e.Row.Cells[14].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[14].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					e.Row.Cells[11].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[11].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				}
				double num = Conversions.ToDouble(Operators.SubtractObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[10].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[10].Value)), Operators.SubtractObject(Operators.AddObject(Operators.AddObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[11].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[11].Value)), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[12].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[12].Value))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[13].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[13].Value))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[14].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[14].Value)))));
				e.Row.Cells[17].Value = num;
				e.Row.Cells[10].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[10].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[17].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[17].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[9].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[9].Value), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				if (ModUtlVariables.gstrSelectedAttribute.Length > 0)
				{
					string[] array8 = ModUtlVariables.gstrSelectedAttribute.Split(',');
					string[] array9 = array8;
					foreach (string text in array9)
					{
						e.Row.Cells[text].Value = RuntimeHelpers.GetObjectValue(((DataRowView)e.Row.DataRow)[text]);
					}
				}
			}
			else
			{
				if (!((e.Row.RowType == RowType.TotalRow) | (e.Row.RowType == RowType.GroupFooter)))
				{
					return;
				}
				if (chkRountDiscount.Checked)
				{
					GridEXCell gridEXCell6 = e.Row.Cells[12];
					Type typeFromHandle5 = typeof(Math);
					object[] array3 = new object[2];
					object[] array10 = array3;
					GridEXCell gridEXCell2 = e.Row.Cells[12];
					array10[0] = RuntimeHelpers.GetObjectValue(gridEXCell2.Value);
					array3[1] = MidpointRounding.ToEven;
					object[] array = array3;
					object[] arguments5 = array;
					bool[] array4 = new bool[2] { true, false };
					object obj5 = NewLateBinding.LateGet(null, typeFromHandle5, "Round", arguments5, null, null, array4);
					if (array4[0])
					{
						gridEXCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
					}
					gridEXCell6.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(obj5), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					GridEXCell gridEXCell7 = e.Row.Cells[13];
					Type typeFromHandle6 = typeof(Math);
					array3 = new object[2];
					object[] array11 = array3;
					gridEXCell2 = e.Row.Cells[13];
					array11[0] = RuntimeHelpers.GetObjectValue(gridEXCell2.Value);
					array3[1] = MidpointRounding.ToEven;
					array = array3;
					object[] arguments6 = array;
					array4 = new bool[2] { true, false };
					object obj6 = NewLateBinding.LateGet(null, typeFromHandle6, "Round", arguments6, null, null, array4);
					if (array4[0])
					{
						gridEXCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
					}
					gridEXCell7.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(obj6), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					GridEXCell gridEXCell8 = e.Row.Cells[14];
					Type typeFromHandle7 = typeof(Math);
					array3 = new object[2];
					object[] array12 = array3;
					gridEXCell2 = e.Row.Cells[14];
					array12[0] = RuntimeHelpers.GetObjectValue(gridEXCell2.Value);
					array3[1] = MidpointRounding.ToEven;
					array = array3;
					object[] arguments7 = array;
					array4 = new bool[2] { true, false };
					object obj7 = NewLateBinding.LateGet(null, typeFromHandle7, "Round", arguments7, null, null, array4);
					if (array4[0])
					{
						gridEXCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
					}
					gridEXCell8.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(obj7), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					GridEXCell gridEXCell9 = e.Row.Cells[11];
					Type typeFromHandle8 = typeof(Math);
					array3 = new object[2];
					object[] array13 = array3;
					gridEXCell2 = e.Row.Cells[11];
					array13[0] = RuntimeHelpers.GetObjectValue(gridEXCell2.Value);
					array3[1] = MidpointRounding.ToEven;
					array = array3;
					object[] arguments8 = array;
					array4 = new bool[2] { true, false };
					object obj8 = NewLateBinding.LateGet(null, typeFromHandle8, "Round", arguments8, null, null, array4);
					if (array4[0])
					{
						gridEXCell2.Value = RuntimeHelpers.GetObjectValue(array[0]);
					}
					gridEXCell9.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(obj8), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				}
				else
				{
					e.Row.Cells[12].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[12].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					e.Row.Cells[13].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[13].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					e.Row.Cells[14].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[14].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					e.Row.Cells[11].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[11].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					e.Row.Cells[10].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[10].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					e.Row.Cells[17].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[17].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				}
				e.Row.Cells[10].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[10].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[17].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[17].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[9].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[9].Value), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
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
				optDetailReport.Checked = false;
				optSummaryReport.Checked = true;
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
				if (Operators.CompareString(grdAllRecords.GetRow().Cells[32].Text, string.Empty, TextCompare: false) != 0)
				{
					frmImageViewer2.ImageSource = Image.FromFile(ModUtlVariables.gstrReportPath + "\\..\\Images\\Products\\" + grdAllRecords.GetRow().Cells[32].Text);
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

	private void btnprint_Click(object sender, EventArgs e)
	{
		try
		{
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Label3.Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			grdAllRecords.RootTable.Columns[35].Visible = chkComments.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkBatchNo_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.RootTable.Columns[36].Visible = chkBatchNo.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public rptShopHoldInvoicesReport()
	{
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
		base.KeyDown += frmDefCity_KeyDown;
		__ENCAddToList(this);
		strQry = string.Empty;
		InitializeComponent();
	}
}
