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
public class frmShopSalewithPointsSystem : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		Customer = 0,
		Shop = 1,
		POS = 2,
		SaleDate = 3,
		SaleTime = 4,
		Invoice = 5,
		ProductCode = 6,
		ProductName = 7,
		Size = 8,
		Colour = 9,
		Quantity = 10,
		Sales = 11,
		Discount = 12,
		CustDiscount = 13,
		MktDiscount = 14,
		AdjDiscount = 15,
		Cash = 16,
		Card = 17,
		NetSales = 18,
		PicName = 32,
		Pic = 33,
		Comments = 35,
		BatchNo = 36,
		TechnicalDetail = 37,
		EarnedPoints = 38,
		EarnedPointsValue = 39,
		RedeemdPoints = 40,
		RedeemdPointsValue = 41,
		TotalPoints = 42,
		TotalValues = 43,
		CustomerNo = 44
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("chkBatchNo")]
	private CheckBox _chkBatchNo;

	[AccessedThroughProperty("chkCustomerDiscount")]
	private CheckBox _chkCustomerDiscount;

	[AccessedThroughProperty("TabShopSalesReport")]
	private TabControl _TabShopSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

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

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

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

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("txtInvoiceTo")]
	private TextBox _txtInvoiceTo;

	[AccessedThroughProperty("txtInvoiceFrom")]
	private TextBox _txtInvoiceFrom;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chkComments")]
	private CheckBox _chkComments;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("chkDiscount")]
	private CheckBox _chkDiscount;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("chkAdjDiscount")]
	private CheckBox _chkAdjDiscount;

	[AccessedThroughProperty("chkMktDiscount")]
	private CheckBox _chkMktDiscount;

	[AccessedThroughProperty("btnprint")]
	private Button _btnprint;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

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

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("cmbCustomerType")]
	private ComboBox _cmbCustomerType;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	private NameValueCollection mobjControlList;

	private string strQry;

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
			_chkBatchNo = value;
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
			_UiCtrlReportTemplate1 = value;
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

	public frmShopSalewithPointsSystem()
	{
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
		base.Resize += frmShopSalesReport_Resize;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmShopSalewithPointsSystem));
		this.chkBatchNo = new System.Windows.Forms.CheckBox();
		this.chkCustomerDiscount = new System.Windows.Forms.CheckBox();
		this.TabShopSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.lstShopInfo = new Candela.uiListControl();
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
		this.txtInvoiceTo = new System.Windows.Forms.TextBox();
		this.txtInvoiceFrom = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkComments = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.chkAdjDiscount = new System.Windows.Forms.CheckBox();
		this.chkMktDiscount = new System.Windows.Forms.CheckBox();
		this.btnprint = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.TabShopSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.CheckBox checkBox = this.chkBatchNo;
		System.Drawing.Point location = new System.Drawing.Point(320, 11);
		checkBox.Location = location;
		this.chkBatchNo.Name = "chkBatchNo";
		System.Windows.Forms.CheckBox checkBox2 = this.chkBatchNo;
		System.Drawing.Size size = new System.Drawing.Size(78, 18);
		checkBox2.Size = size;
		this.chkBatchNo.TabIndex = 12;
		this.chkBatchNo.Text = "Batch No";
		this.chkBatchNo.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkCustomerDiscount;
		location = new System.Drawing.Point(98, 29);
		checkBox3.Location = location;
		this.chkCustomerDiscount.Name = "chkCustomerDiscount";
		System.Windows.Forms.CheckBox checkBox4 = this.chkCustomerDiscount;
		size = new System.Drawing.Size(87, 18);
		checkBox4.Size = size;
		this.chkCustomerDiscount.TabIndex = 3;
		this.chkCustomerDiscount.Text = "Cust Dis";
		this.chkCustomerDiscount.UseVisualStyleBackColor = true;
		this.TabShopSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabShopSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabShopSalesReport = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 33);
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
		size = new System.Drawing.Size(1028, 525);
		tabShopSalesReport4.Size = size;
		this.TabShopSalesReport.TabIndex = 11;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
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
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.chkProductGroup);
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 448);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkProductGroup;
		location = new System.Drawing.Point(6, 425);
		checkBox5.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox6 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox6.Size = size;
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
		this.GroupBox3.Controls.Add(this.GroupBox1);
		this.GroupBox3.Controls.Add(this.GroupBox10);
		this.GroupBox3.Controls.Add(this.GroupBox12);
		this.GroupBox3.Controls.Add(this.GroupBox9);
		this.GroupBox3.Controls.Add(this.GroupBox6);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(767, 489);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox1.Controls.Add(this.cmbCustomerType);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(11, 101);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(213, 50);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 6;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Card Type";
		this.cmbCustomerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCustomerType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCustomerType;
		location = new System.Drawing.Point(6, 19);
		comboBox.Location = location;
		this.cmbCustomerType.Name = "cmbCustomerType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCustomerType;
		size = new System.Drawing.Size(199, 21);
		comboBox2.Size = size;
		this.cmbCustomerType.TabIndex = 5;
		this.GroupBox10.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox10.Controls.Add(this.cboPOS);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox10;
		location = new System.Drawing.Point(11, 149);
		groupBox7.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox10;
		size = new System.Drawing.Size(213, 43);
		groupBox8.Size = size;
		this.GroupBox10.TabIndex = 4;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "POS";
		this.cboPOS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboPOS;
		location = new System.Drawing.Point(7, 16);
		comboBox3.Location = location;
		this.cboPOS.Name = "cboPOS";
		System.Windows.Forms.ComboBox comboBox4 = this.cboPOS;
		size = new System.Drawing.Size(198, 21);
		comboBox4.Size = size;
		this.cboPOS.TabIndex = 0;
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.optSalesReturn);
		this.GroupBox12.Controls.Add(this.optReturn);
		this.GroupBox12.Controls.Add(this.optSales);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox12;
		location = new System.Drawing.Point(9, 191);
		groupBox9.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox12;
		size = new System.Drawing.Size(374, 38);
		groupBox10.Size = size;
		this.GroupBox12.TabIndex = 3;
		this.GroupBox12.TabStop = false;
		this.optSalesReturn.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.optSalesReturn;
		location = new System.Drawing.Point(6, 11);
		radioButton.Location = location;
		this.optSalesReturn.Name = "optSalesReturn";
		System.Windows.Forms.RadioButton radioButton2 = this.optSalesReturn;
		size = new System.Drawing.Size(100, 24);
		radioButton2.Size = size;
		this.optSalesReturn.TabIndex = 0;
		this.optSalesReturn.TabStop = true;
		this.optSalesReturn.Text = "Sales &&  Return";
		this.optSalesReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optReturn;
		location = new System.Drawing.Point(230, 11);
		radioButton3.Location = location;
		this.optReturn.Name = "optReturn";
		System.Windows.Forms.RadioButton radioButton4 = this.optReturn;
		size = new System.Drawing.Size(95, 24);
		radioButton4.Size = size;
		this.optReturn.TabIndex = 2;
		this.optReturn.Text = "Returns Only";
		this.optReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optSales;
		location = new System.Drawing.Point(121, 11);
		radioButton5.Location = location;
		this.optSales.Name = "optSales";
		System.Windows.Forms.RadioButton radioButton6 = this.optSales;
		size = new System.Drawing.Size(94, 24);
		radioButton6.Size = size;
		this.optSales.TabIndex = 1;
		this.optSales.Text = "Sales Only";
		this.optSales.UseVisualStyleBackColor = true;
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.txtCustomerCode);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox9;
		location = new System.Drawing.Point(9, 58);
		groupBox11.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox9;
		size = new System.Drawing.Size(215, 43);
		groupBox12.Size = size;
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
		this.txtCustomerCode.EnableSecurity = false;
		this.txtCustomerCode.FilterByShopID = 0;
		this.txtCustomerCode.HaveEndDate = false;
		this.txtCustomerCode.HelpKeyPressed = false;
		this.txtCustomerCode.isCreditAllow = false;
		this.txtCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj4 = this.txtCustomerCode;
		location = new System.Drawing.Point(6, 17);
		obj4.Location = location;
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
		Candela.uiCtrlCustomerCode obj5 = this.txtCustomerCode;
		size = new System.Drawing.Size(201, 20);
		obj5.Size = size;
		this.txtCustomerCode.TabIndex = 0;
		this.txtCustomerCode.Tag = null;
		this.txtCustomerCode.ValidateByIds = false;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.chkCashCard);
		this.GroupBox6.Controls.Add(this.chkCustCredit);
		this.GroupBox6.Controls.Add(this.chkCreditCard);
		this.GroupBox6.Controls.Add(this.chkCash);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox6;
		location = new System.Drawing.Point(231, 58);
		groupBox13.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox6;
		size = new System.Drawing.Size(152, 133);
		groupBox14.Size = size;
		this.GroupBox6.TabIndex = 3;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Sales Type";
		this.chkCashCard.Checked = true;
		this.chkCashCard.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox7 = this.chkCashCard;
		location = new System.Drawing.Point(6, 80);
		checkBox7.Location = location;
		this.chkCashCard.Name = "chkCashCard";
		System.Windows.Forms.CheckBox checkBox8 = this.chkCashCard;
		size = new System.Drawing.Size(112, 17);
		checkBox8.Size = size;
		this.chkCashCard.TabIndex = 3;
		this.chkCashCard.Text = "Cash && Card";
		this.chkCashCard.UseVisualStyleBackColor = true;
		this.chkCustCredit.Checked = true;
		this.chkCustCredit.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox9 = this.chkCustCredit;
		location = new System.Drawing.Point(6, 59);
		checkBox9.Location = location;
		this.chkCustCredit.Name = "chkCustCredit";
		System.Windows.Forms.CheckBox checkBox10 = this.chkCustCredit;
		size = new System.Drawing.Size(113, 17);
		checkBox10.Size = size;
		this.chkCustCredit.TabIndex = 2;
		this.chkCustCredit.Text = "Cust. Credit";
		this.chkCustCredit.UseVisualStyleBackColor = true;
		this.chkCreditCard.Checked = true;
		this.chkCreditCard.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox11 = this.chkCreditCard;
		location = new System.Drawing.Point(6, 39);
		checkBox11.Location = location;
		this.chkCreditCard.Name = "chkCreditCard";
		System.Windows.Forms.CheckBox checkBox12 = this.chkCreditCard;
		size = new System.Drawing.Size(109, 17);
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
		size = new System.Drawing.Size(108, 17);
		checkBox14.Size = size;
		this.chkCash.TabIndex = 0;
		this.chkCash.Text = "Cash";
		this.chkCash.UseVisualStyleBackColor = true;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.txtInvoiceTo);
		this.GroupBox5.Controls.Add(this.txtInvoiceFrom);
		this.GroupBox5.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox5;
		location = new System.Drawing.Point(230, 9);
		groupBox15.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox5;
		size = new System.Drawing.Size(153, 43);
		groupBox16.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Invoice Range";
		System.Windows.Forms.TextBox textBox = this.txtInvoiceTo;
		location = new System.Drawing.Point(83, 16);
		textBox.Location = location;
		this.txtInvoiceTo.Name = "txtInvoiceTo";
		System.Windows.Forms.TextBox textBox2 = this.txtInvoiceTo;
		size = new System.Drawing.Size(57, 20);
		textBox2.Size = size;
		this.txtInvoiceTo.TabIndex = 1;
		System.Windows.Forms.TextBox textBox3 = this.txtInvoiceFrom;
		location = new System.Drawing.Point(7, 16);
		textBox3.Location = location;
		this.txtInvoiceFrom.Name = "txtInvoiceFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtInvoiceFrom;
		size = new System.Drawing.Size(57, 20);
		textBox4.Size = size;
		this.txtInvoiceFrom.TabIndex = 0;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(67, 16);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "_";
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox17.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox4;
		size = new System.Drawing.Size(215, 43);
		groupBox18.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(116, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(100, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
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
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox19.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 493);
		groupBox20.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.CheckBox checkBox15 = this.chkComments;
		location = new System.Drawing.Point(191, 11);
		checkBox15.Location = location;
		this.chkComments.Name = "chkComments";
		System.Windows.Forms.CheckBox checkBox16 = this.chkComments;
		size = new System.Drawing.Size(119, 18);
		checkBox16.Size = size;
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
		System.Windows.Forms.CheckBox checkBox17 = this.chkDiscount;
		location = new System.Drawing.Point(98, 12);
		checkBox17.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox18 = this.chkDiscount;
		size = new System.Drawing.Size(67, 18);
		checkBox18.Size = size;
		this.chkDiscount.TabIndex = 2;
		this.chkDiscount.Text = "Dis";
		this.chkDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkProductDetail;
		location = new System.Drawing.Point(191, 29);
		checkBox19.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox20 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 18);
		checkBox20.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(404, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(601, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		System.Windows.Forms.CheckBox checkBox21 = this.chkAdjDiscount;
		location = new System.Drawing.Point(6, 29);
		checkBox21.Location = location;
		this.chkAdjDiscount.Name = "chkAdjDiscount";
		System.Windows.Forms.CheckBox checkBox22 = this.chkAdjDiscount;
		size = new System.Drawing.Size(86, 18);
		checkBox22.Size = size;
		this.chkAdjDiscount.TabIndex = 1;
		this.chkAdjDiscount.Text = "Adj Dis";
		this.chkAdjDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox23 = this.chkMktDiscount;
		location = new System.Drawing.Point(6, 12);
		checkBox23.Location = location;
		this.chkMktDiscount.Name = "chkMktDiscount";
		System.Windows.Forms.CheckBox checkBox24 = this.chkMktDiscount;
		size = new System.Drawing.Size(83, 17);
		checkBox24.Size = size;
		this.chkMktDiscount.TabIndex = 0;
		this.chkMktDiscount.Text = "Mkt Dis";
		this.chkMktDiscount.UseVisualStyleBackColor = true;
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
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(0, 3);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(451, 24);
		label6.Size = size;
		this.Label3.TabIndex = 9;
		this.Label3.Text = "Member Sales Report with Points";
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
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 13;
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
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 0);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(488, 31);
		panel5.Size = size;
		this.Panel2.TabIndex = 14;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 608);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.TabShopSalesReport);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Panel2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmShopSalewithPointsSystem";
		this.Text = "C 11 - Shop Sale Report with Points System";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabShopSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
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
				grdAllRecords.RootTable.Columns[38].FormatString = string.Empty;
				grdAllRecords.RootTable.Columns[36].Visible = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[13].Visible = false;
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[12].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[17].Visible = false;
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[5].Visible = true;
				grdAllRecords.RootTable.Columns[4].AllowGroup = false;
				grdAllRecords.RootTable.Columns[4].AllowRemove = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[4].Visible = true;
				grdAllRecords.RootTable.Columns[4].AllowDrag = true;
				grdAllRecords.RootTable.Columns[44].Visible = true;
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[10].Visible = true;
				grdAllRecords.RootTable.Columns[18].Visible = true;
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[37].Visible = true;
				grdAllRecords.RootTable.Columns["Category"].Visible = false;
				grdAllRecords.RootTable.Columns["Sub Category"].Visible = false;
				grdAllRecords.RootTable.Columns["Product Group"].Visible = false;
				grdAllRecords.RootTable.Columns["Age Group"].Visible = false;
				grdAllRecords.RootTable.Columns["Packaging Code"].Visible = false;
				grdAllRecords.RootTable.Columns["Calender Season"].Visible = false;
				grdAllRecords.RootTable.Columns["Gender"].Visible = false;
				grdAllRecords.RootTable.Columns["Value Addition"].Visible = false;
				grdAllRecords.RootTable.Columns["Life Type"].Visible = false;
				grdAllRecords.RootTable.Columns["Acquire Type"].Visible = false;
				grdAllRecords.RootTable.Columns["Purchase Type"].Visible = false;
				grdAllRecords.RootTable.Columns["Manufacture Type"].Visible = false;
				grdAllRecords.RootTable.Columns["Cost Type"].Visible = false;
				grdAllRecords.RootTable.Columns["Line Item"].Visible = false;
				foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
				{
					if (column.Index == 17)
					{
						column.Visible = true;
					}
					if (column.Index == 16)
					{
						column.Visible = true;
					}
					if (column.Index == 6)
					{
						column.Visible = false;
					}
				}
				if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[1].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[5].Visible = true;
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
				grdAllRecords.RootTable.Columns[42].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[43].AggregateFunction = AggregateFunction.Sum;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[4].FormatString = "hh:mm:ss tt";
				grdAllRecords.RootTable.Columns[44].FormatString = "";
				grdAllRecords.RootTable.Columns[44].Position = 1;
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
			chkProductDetail.Checked = false;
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
			chkProductDetail.Checked = false;
			chkProductDetail.Enabled = false;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[7].Bound = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[6].Bound = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[8].Bound = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[9].Bound = false;
			Application.DoEvents();
			stringBuilder.AppendLine("select [Customer Name],  ");
			if (cboPOS.SelectedIndex > 0)
			{
				stringBuilder.AppendLine("POS,");
			}
			stringBuilder.AppendLine("Shop,Date,Time,Invoice,Quantity,Sales,Discount,[Cust. Discount],[Mkt Discount],[Adj Discount],[Cash Amt],[Credit Card Amt],[Comments],[earned_points],[earned_points_value],[Redeemed_points],[Redeemed_points_value],ceiling(isnull([earned_points],0)-isnull([Redeemed_points],0)) as [Total points] ,ceiling(isnull([earned_points],0)-isnull([Redeemed_points],0)) * isnull(One_Point_equal,0) As [Total Value] , [Customer No]  from (select * from( ");
			stringBuilder.AppendLine("Select tblMemberInfo.member_Name as [Customer Name],");
			if (cboPOS.SelectedIndex > 0)
			{
				stringBuilder.AppendLine("Shops.shop_name Shop , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name AS POS ,convert(datetime ,  left(tblsales.sale_date , 11)) as Date,tblsales.sale_date as Time, tblsales.sale_id as Invoice,");
			}
			else
			{
				stringBuilder.AppendLine("Shops.shop_name AS Shop , convert(datetime ,  left(tblsales.sale_date , 11)) as Date,tblsales.sale_date as Time, tblsales.sale_id as Invoice ,  ");
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_In_Reports").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				stringBuilder.AppendLine(" convert(decimal(10,3), isnull(SUM(ISNULL(tblSalesLineItems.qty, 0)/case (isnull(pur_con_factor,0)) When 0  then 1  else pur_con_factor end),0)) AS Quantity, ");
			}
			else
			{
				stringBuilder.AppendLine(" isnull(SUM(ISNULL(tblSalesLineItems.qty, 0)), 0 ) AS Quantity,");
			}
			stringBuilder.AppendLine(" isnull(SUM(ISNULL(tblSalesLineItems.Unit_price * tblSalesLineItems.qty, 0)),0) AS Sales, isnull(SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)");
			stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)),0) AS Discount, isnull(SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)),0 )");
			stringBuilder.AppendLine(" AS [Cust. Discount], isnull(SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)),0) AS [Mkt Discount], ");
			stringBuilder.AppendLine("  isnull(SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)),0) AS [Adj Discount], isnull(tblSales.Cash_amt,0) AS [Cash Amt], isnull(tblSales.Card_amt,0) AS [Credit Card Amt] , adjustment_comments as Comments");
			stringBuilder.AppendLine(" , ceiling(ISNULL(tblMemberPointsEarnings .earned_points,0)) earned_points,ISNULL (tblMemberPointsEarnings .earned_points_value ,0) earned_points_value, ceiling(ISNULL (tblMemberPointsRedeemed .Redeemed_points ,0)) Redeemed_points,ISNULL (tblMemberPointsRedeemed .Redeemed_points_value  ,0) Redeemed_points_value,ceiling(ISNULL (tblMemberPointsEarnings .earned_points,0)-ISNULL (tblMemberPointsRedeemed .Redeemed_points ,0)) [Total Points],ISNULL (tblMemberPointsEarnings .earned_points_value ,0)-ISNULL (tblMemberPointsRedeemed .Redeemed_points_value  ,0)  [Total Value] , tblMemberInfo.member_id, tblMemberInfo.shop_id,tblDefGroupPolicy.One_point_equal ");
			stringBuilder.AppendLine(" , RIGHT('000' + tblDefShops.ShopMembershipcode, 3) + '-' + right(replicate('0',6) + convert(nvarchar(6),tblmemberinfo.member_no),6)  + '-'+ ");
			stringBuilder.AppendLine(" CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20),tblMemberInfo.card_duplicate_no) ");
			stringBuilder.AppendLine(" ELSE CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) END as [Customer No]   ");
			stringBuilder.AppendLine("  FROM         tblDefProducts INNER JOIN");
			stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
			stringBuilder.AppendLine(" tblSales INNER JOIN");
			stringBuilder.AppendLine(" tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN");
			stringBuilder.AppendLine(" tblDefShops ON tblSales.memberShopId = tblDefShops.shop_id INNER JOIN");
			stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON");
			stringBuilder.AppendLine(" tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN");
			stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
			stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
			stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN");
			stringBuilder.AppendLine(" tblMemberPointsEarnings ON tblSales .member_id = tblMemberPointsEarnings .member_id and tblSales .shop_id = tblMemberPointsEarnings .shop_id and tblSales .sale_id = tblMemberPointsEarnings .sale_id LEFT OUTER JOIN ");
			stringBuilder.AppendLine(" tblMemberPointsRedeemed ON tblSales .member_id = tblMemberPointsRedeemed .member_id and tblSales .shop_id = tblMemberPointsRedeemed .shop_id and tblSales .sale_id = tblMemberPointsRedeemed .sale_id INNER JOIN ");
			stringBuilder.AppendLine(" tblMemberInfo ON tblSales .member_id = tblMemberInfo .member_id and tblSales.MemberShopID = tblMemberInfo .shop_id  INNER JOIN ");
			stringBuilder.AppendLine(" tblDefMemberTypes ON tblMemberInfo .member_type_id = tblDefMemberTypes .member_type_id left outer  JOIN tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id");
			stringBuilder.AppendLine("INNER JOIN tblDefShops AS Shops ON Shops.shop_id = tblSales.shop_id");
			if (cboPOS.SelectedIndex > 0)
			{
				stringBuilder.AppendLine("Inner Join  tblComputerList ON tblSales.pos_code = tblComputerList.POS_code");
				grdAllRecords.RootTable.Columns[2].Bound = true;
				grdAllRecords.RootTable.Columns[2].DataMember = "POS";
				grdAllRecords.RootTable.Columns[2].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[2].Bound = false;
				grdAllRecords.RootTable.Columns[2].Visible = false;
			}
			stringBuilder.AppendLine(" Where  1= 1 ");
			if (cmbCustomerType.SelectedIndex > 0)
			{
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("AND tblDefMemberTypes.member_type_id  IN (", cmbCustomerType.SelectedValue), ")")));
			}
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
			Application.DoEvents();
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
				stringBuilder.AppendLine(" and( (tblSales.credit_card_id is Not Null)Or (isCreditSale = 1) or (tblSales.isMixSale  =0 or tblSales.isMixSale is null))  ");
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
			Application.DoEvents();
			if (stringBuilder.Length == 0)
			{
				stringBuilder.AppendLine(" Order By tbldefshops.shop_name,tblsales.sale_Date, tblsales.sale_id");
				stringBuilder.AppendLine("GROUP BY tblDefShops.shop_name, tblSales.sale_date, tblSales.sale_id, tblsales.Cash_amt,tblSales.Card_amt, tblDefProducts.Product_Pic, tblsales.sale_date , adjustment_comments,tblMemberPointsEarnings .earned_points ,tblMemberPointsEarnings .earned_points_value ,tblMemberPointsRedeemed .Redeemed_points ,tblMemberPointsRedeemed .Redeemed_points_value ");
				stringBuilder.AppendLine(",tblMemberInfo.member_Name,Shops.shop_name");
				stringBuilder.AppendLine(" , tblDefShops.ShopMembershipcode , tblMemberInfo.member_no , tblMemberInfo.card_duplicate_no ");
				if (cboPOS.SelectedIndex > 0)
				{
					stringBuilder.AppendLine(" , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name");
				}
			}
			else
			{
				stringBuilder.AppendLine(" And  LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) <= '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "' And Left(CONVERT(VarChar, tblSales.Sale_date, 120), 10) >= '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "'");
				stringBuilder.AppendLine("GROUP BY tblDefShops.shop_name, tblSales.sale_date, tblSales.sale_id, tblsales.Cash_amt,tblSales.Card_amt, tblsales.sale_date  , adjustment_comments,tblMemberPointsEarnings .earned_points ,tblMemberPointsEarnings .earned_points_value ,tblMemberPointsRedeemed .Redeemed_points ,tblMemberPointsRedeemed .Redeemed_points_value ");
				stringBuilder.AppendLine(",tblMemberInfo.member_Name ,Shops.shop_name");
				stringBuilder.AppendLine(" , tblDefShops.ShopMembershipcode , tblMemberInfo.member_no , tblMemberInfo.card_duplicate_no ");
				if (cboPOS.SelectedIndex > 0)
				{
					stringBuilder.AppendLine(" , '[  ' + tblComputerList.POS_code + '  ]    ' + tblComputerList.computer_name");
				}
				stringBuilder.AppendLine(",tblMemberInfo.member_id, tblMemberInfo.shop_id, tblDefGroupPolicy.One_point_equal) as a Left join ");
				stringBuilder.AppendLine(" (select member_id as id,member_shop_id,isnull(earned_points,0) as [Opening Balance] from tblmemberpointsearnings where sale_id=0 ) as b  ");
				stringBuilder.AppendLine("on a.member_id=b.id And a.shop_id=b.member_shop_id) as c ");
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			grdAllRecords.DataSource = null;
			Application.DoEvents();
			Application.DoEvents();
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
					Application.DoEvents();
					chkComments_CheckedChanged(chkComments, null);
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Shop Sales Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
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
			FillCombos();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			btnprint.Visible = false;
			chkProductGroup.Visible = false;
			chkProductDetail.Visible = false;
			chkBatchNo.Visible = false;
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

	private void frmShopSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			ShowResult();
			btnprint.Visible = false;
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
				grdAllRecords.RootTable.Columns[7].Visible = checkBox.Checked;
				grdAllRecords.RootTable.Columns[37].Visible = checkBox.Checked;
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
				grdAllRecords.RootTable.Columns[14].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkAdjDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[15].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[12].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkCustomerDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[13].Visible = checkBox.Checked;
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
				e.Row.Cells[13].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[13].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[14].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[14].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[15].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[15].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[12].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[12].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				double num = Conversions.ToDouble(Operators.SubtractObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[11].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[11].Value)), Operators.SubtractObject(Operators.AddObject(Operators.AddObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[12].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[12].Value)), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[13].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[13].Value))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[14].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[14].Value))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[15].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[15].Value)))));
				e.Row.Cells[18].Value = num;
				e.Row.Cells[11].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[11].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[18].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[18].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[10].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[10].Value), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[37].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[37].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[39].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[39].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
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
				e.Row.Cells[13].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[13].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[14].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[14].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[15].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[15].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[12].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[12].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[11].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[11].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[18].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[18].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[11].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[11].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[18].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[18].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[10].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[10].Value), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[37].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[37].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[39].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(e.Row.Cells[39].Value), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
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
				chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail")), true, false));
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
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
				optSalesReturn.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSalesReturn.Name)["Key_Values"]);
				optSales.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSales.Name)["Key_Values"]);
				optReturn.Checked = Conversions.ToBoolean(tbl.Rows.Find(optReturn.Name)["Key_Values"]);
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
			ProjectData.ClearProjectError();
		}
	}

	private void chkPic_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.RootTable.Columns[33].Visible = false;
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

	private void chkComments_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.RootTable.Columns[36].Visible = chkComments.Checked;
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
