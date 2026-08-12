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
public class rptCouponSalesReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		Shop = 0,
		POS = 1,
		SaleDate = 2,
		SaleTime = 3,
		Invoice = 4,
		CouponNo = 5,
		Customer_name = 6,
		ProductCode = 7,
		ProductName = 8,
		Size = 9,
		Colour = 10,
		RetailPrice = 11,
		Quantity = 12,
		Sales = 13,
		CouponAmt = 14,
		CouponDiscount = 15,
		Discount = 16,
		CustDiscount = 17,
		MktDiscount = 18,
		AdjDiscount = 19,
		Cash = 20,
		Card = 21,
		NetSales = 22,
		PicName = 37,
		Pic = 38,
		Comments = 40,
		BatchNo = 41,
		MOP = 42,
		TechnicalDetail = 43,
		Day = 44,
		Cost = 45,
		GrossMargin = 46,
		CreditSale = 47,
		GrossSale = 48,
		Tax = 49,
		ConversionFactor = 50,
		OfflineSale = 51
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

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

	[AccessedThroughProperty("TabShopSalesReport")]
	private TabControl _TabShopSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtBatchNo")]
	private TextBox _txtBatchNo;

	[AccessedThroughProperty("lblBatchNO")]
	private Label _lblBatchNO;

	[AccessedThroughProperty("chkPic")]
	private CheckBox _chkPic;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("ChkOfflineTill")]
	private CheckBox _ChkOfflineTill;

	[AccessedThroughProperty("chkBatchNo")]
	private CheckBox _chkBatchNo;

	[AccessedThroughProperty("chkCustomerDiscount")]
	private CheckBox _chkCustomerDiscount;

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

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grpDiscount")]
	private GroupBox _grpDiscount;

	[AccessedThroughProperty("cmbDiscount")]
	private ComboBox _cmbDiscount;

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

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("txtCouponNo")]
	private TextBox _txtCouponNo;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtCouponCode")]
	private TextBox _txtCouponCode;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	private NameValueCollection mobjControlList;

	private string strQry;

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
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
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

	internal virtual TextBox txtCouponNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCouponNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCouponNo = value;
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

	internal virtual TextBox txtCouponCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCouponCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCouponCode = value;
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

	public rptCouponSalesReport()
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.rptCouponSalesReport));
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.lstShopInfo = new Candela.uiListControl();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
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
		this.TabShopSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.txtCouponNo = new System.Windows.Forms.TextBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.txtCouponCode = new System.Windows.Forms.TextBox();
		this.grpDiscount = new System.Windows.Forms.GroupBox();
		this.cmbDiscount = new System.Windows.Forms.ComboBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.txtInvoiceTo = new System.Windows.Forms.TextBox();
		this.txtInvoiceFrom = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtBatchNo = new System.Windows.Forms.TextBox();
		this.lblBatchNO = new System.Windows.Forms.Label();
		this.chkPic = new System.Windows.Forms.CheckBox();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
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
		this.Panel2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabShopSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.grpDiscount.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.Panel2.Controls.Add(this.UiCtrlReportTemplate1);
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel = this.Panel2;
		System.Drawing.Point location = new System.Drawing.Point(1, 1);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		System.Drawing.Size size = new System.Drawing.Size(1027, 31);
		panel2.Size = size;
		this.Panel2.TabIndex = 13;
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
		location = new System.Drawing.Point(781, 6);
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
		this.UiCtrlReportTemplate1.TabIndex = 10;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 8);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 312);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(116, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj3 = this.lstShopInfo;
		location = new System.Drawing.Point(6, 9);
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
		size = new System.Drawing.Size(225, 400);
		obj4.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 1;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(0, 3);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(558, 24);
		label2.Size = size;
		this.Label3.TabIndex = 9;
		this.Label3.Text = "C-21 Coupon Sales Report";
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
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(0, 556);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 12;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabShopSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabShopSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabShopSalesReport = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 33);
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
		this.TabShopSalesReport.TabIndex = 11;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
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
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(778, 456);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(235, 39);
		button22.Size = size;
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
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox7);
		this.GroupBox3.Controls.Add(this.GroupBox6);
		this.GroupBox3.Controls.Add(this.grpDiscount);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(767, 122);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.txtCouponNo);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox7;
		location = new System.Drawing.Point(230, 62);
		groupBox5.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox7;
		size = new System.Drawing.Size(215, 43);
		groupBox6.Size = size;
		this.GroupBox7.TabIndex = 7;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Coupon No.";
		System.Windows.Forms.TextBox textBox = this.txtCouponNo;
		location = new System.Drawing.Point(6, 17);
		textBox.Location = location;
		this.txtCouponNo.Name = "txtCouponNo";
		System.Windows.Forms.TextBox textBox2 = this.txtCouponNo;
		size = new System.Drawing.Size(201, 20);
		textBox2.Size = size;
		this.txtCouponNo.TabIndex = 6;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.txtCouponCode);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox6;
		location = new System.Drawing.Point(9, 62);
		groupBox7.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox6;
		size = new System.Drawing.Size(215, 43);
		groupBox8.Size = size;
		this.GroupBox6.TabIndex = 5;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Coupon Code";
		System.Windows.Forms.TextBox textBox3 = this.txtCouponCode;
		location = new System.Drawing.Point(6, 17);
		textBox3.Location = location;
		this.txtCouponCode.Name = "txtCouponCode";
		System.Windows.Forms.TextBox textBox4 = this.txtCouponCode;
		size = new System.Drawing.Size(201, 20);
		textBox4.Size = size;
		this.txtCouponCode.TabIndex = 6;
		this.grpDiscount.BackColor = System.Drawing.SystemColors.Control;
		this.grpDiscount.Controls.Add(this.cmbDiscount);
		System.Windows.Forms.GroupBox groupBox9 = this.grpDiscount;
		location = new System.Drawing.Point(454, 9);
		groupBox9.Location = location;
		this.grpDiscount.Name = "grpDiscount";
		System.Windows.Forms.GroupBox groupBox10 = this.grpDiscount;
		size = new System.Drawing.Size(146, 43);
		groupBox10.Size = size;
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
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.txtInvoiceTo);
		this.GroupBox5.Controls.Add(this.txtInvoiceFrom);
		this.GroupBox5.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox5;
		location = new System.Drawing.Point(230, 9);
		groupBox11.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox5;
		size = new System.Drawing.Size(218, 43);
		groupBox12.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Invoice Range";
		System.Windows.Forms.TextBox textBox5 = this.txtInvoiceTo;
		location = new System.Drawing.Point(115, 16);
		textBox5.Location = location;
		this.txtInvoiceTo.Name = "txtInvoiceTo";
		System.Windows.Forms.TextBox textBox6 = this.txtInvoiceTo;
		size = new System.Drawing.Size(95, 20);
		textBox6.Size = size;
		this.txtInvoiceTo.TabIndex = 1;
		System.Windows.Forms.TextBox textBox7 = this.txtInvoiceFrom;
		location = new System.Drawing.Point(9, 17);
		textBox7.Location = location;
		this.txtInvoiceFrom.Name = "txtInvoiceFrom";
		System.Windows.Forms.TextBox textBox8 = this.txtInvoiceFrom;
		size = new System.Drawing.Size(87, 20);
		textBox8.Size = size;
		this.txtInvoiceFrom.TabIndex = 0;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(96, 19);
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
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox13.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox4;
		size = new System.Drawing.Size(215, 43);
		groupBox14.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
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
		this.GroupBox1.Controls.Add(this.txtBatchNo);
		this.GroupBox1.Controls.Add(this.lblBatchNO);
		this.GroupBox1.Controls.Add(this.chkPic);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox1;
		location = new System.Drawing.Point(5, 126);
		groupBox15.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox1;
		size = new System.Drawing.Size(767, 369);
		groupBox16.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.TextBox textBox9 = this.txtBatchNo;
		location = new System.Drawing.Point(472, 32);
		textBox9.Location = location;
		this.txtBatchNo.Name = "txtBatchNo";
		System.Windows.Forms.TextBox textBox10 = this.txtBatchNo;
		size = new System.Drawing.Size(106, 20);
		textBox10.Size = size;
		this.txtBatchNo.TabIndex = 3;
		this.lblBatchNO.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblBatchNO;
		location = new System.Drawing.Point(470, 16);
		label7.Location = location;
		this.lblBatchNO.Name = "lblBatchNO";
		System.Windows.Forms.Label label8 = this.lblBatchNO;
		size = new System.Drawing.Size(55, 13);
		label8.Size = size;
		this.lblBatchNO.TabIndex = 11;
		this.lblBatchNO.Text = "Batch No.";
		System.Windows.Forms.CheckBox checkBox3 = this.chkPic;
		location = new System.Drawing.Point(584, 32);
		checkBox3.Location = location;
		this.chkPic.Name = "chkPic";
		System.Windows.Forms.CheckBox checkBox4 = this.chkPic;
		size = new System.Drawing.Size(177, 18);
		checkBox4.Size = size;
		this.chkPic.TabIndex = 10;
		this.chkPic.Text = "Show Product Picture";
		this.chkPic.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox17.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 493);
		groupBox18.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.CheckBox chkOfflineTill = this.ChkOfflineTill;
		location = new System.Drawing.Point(332, 29);
		chkOfflineTill.Location = location;
		this.ChkOfflineTill.Name = "ChkOfflineTill";
		System.Windows.Forms.CheckBox chkOfflineTill2 = this.ChkOfflineTill;
		size = new System.Drawing.Size(135, 18);
		chkOfflineTill2.Size = size;
		this.ChkOfflineTill.TabIndex = 13;
		this.ChkOfflineTill.Text = "Show offline Till";
		this.ChkOfflineTill.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkBatchNo;
		location = new System.Drawing.Point(332, 11);
		checkBox5.Location = location;
		this.chkBatchNo.Name = "chkBatchNo";
		System.Windows.Forms.CheckBox checkBox6 = this.chkBatchNo;
		size = new System.Drawing.Size(135, 18);
		checkBox6.Size = size;
		this.chkBatchNo.TabIndex = 12;
		this.chkBatchNo.Text = "Batch No.";
		this.chkBatchNo.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkCustomerDiscount;
		location = new System.Drawing.Point(98, 29);
		checkBox7.Location = location;
		this.chkCustomerDiscount.Name = "chkCustomerDiscount";
		System.Windows.Forms.CheckBox checkBox8 = this.chkCustomerDiscount;
		size = new System.Drawing.Size(87, 18);
		checkBox8.Size = size;
		this.chkCustomerDiscount.TabIndex = 3;
		this.chkCustomerDiscount.Text = "Cust Dis";
		this.chkCustomerDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkComments;
		location = new System.Drawing.Point(191, 11);
		checkBox9.Location = location;
		this.chkComments.Name = "chkComments";
		System.Windows.Forms.CheckBox checkBox10 = this.chkComments;
		size = new System.Drawing.Size(135, 18);
		checkBox10.Size = size;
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
		System.Windows.Forms.CheckBox checkBox11 = this.chkDiscount;
		location = new System.Drawing.Point(98, 12);
		checkBox11.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox12 = this.chkDiscount;
		size = new System.Drawing.Size(67, 18);
		checkBox12.Size = size;
		this.chkDiscount.TabIndex = 2;
		this.chkDiscount.Text = "Dis";
		this.chkDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkProductDetail;
		location = new System.Drawing.Point(191, 29);
		checkBox13.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox14 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 18);
		checkBox14.Size = size;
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
		System.Windows.Forms.CheckBox checkBox15 = this.chkAdjDiscount;
		location = new System.Drawing.Point(6, 29);
		checkBox15.Location = location;
		this.chkAdjDiscount.Name = "chkAdjDiscount";
		System.Windows.Forms.CheckBox checkBox16 = this.chkAdjDiscount;
		size = new System.Drawing.Size(86, 18);
		checkBox16.Size = size;
		this.chkAdjDiscount.TabIndex = 1;
		this.chkAdjDiscount.Text = "Adj Dis";
		this.chkAdjDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkMktDiscount;
		location = new System.Drawing.Point(6, 12);
		checkBox17.Location = location;
		this.chkMktDiscount.Name = "chkMktDiscount";
		System.Windows.Forms.CheckBox checkBox18 = this.chkMktDiscount;
		size = new System.Drawing.Size(83, 17);
		checkBox18.Size = size;
		this.chkMktDiscount.TabIndex = 0;
		this.chkMktDiscount.Text = "Mkt Dis";
		this.chkMktDiscount.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopSalesReport);
		this.KeyPreview = true;
		this.Name = "rptCouponSalesReport";
		this.Text = "C-21 Coupon Sales Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel2.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.TabShopSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.grpDiscount.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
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

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FunAddReportPramaters()
	{
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			lstShopInfo.ConfigureControl();
			DataTable all = new DiscountDAL().GetAll();
			DataColumn dataColumn = new DataColumn("Discounts", typeof(string));
			dataColumn.Expression = "iif(isnull([Discount Code],'') = '' , [Discount Name],  '(' + [Discount Code] + ')  ' + [Discount Name])";
			all.Columns.Add(dataColumn);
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
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[44].Position = 4;
				grdAllRecords.RootTable.Columns[43].Position = 11;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[17].Visible = false;
				grdAllRecords.RootTable.Columns[18].Visible = false;
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[19].Visible = false;
				grdAllRecords.RootTable.Columns[21].Visible = false;
				grdAllRecords.RootTable.Columns[20].Visible = false;
				grdAllRecords.RootTable.Columns[2].Visible = true;
				grdAllRecords.RootTable.Columns[4].Visible = true;
				grdAllRecords.RootTable.Columns[3].AllowGroup = false;
				grdAllRecords.RootTable.Columns[3].AllowRemove = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[3].AllowDrag = true;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[45].Visible = true;
					grdAllRecords.RootTable.Columns[46].Visible = true;
					grdAllRecords.RootTable.Columns[45].Position = grdAllRecords.RootTable.Columns[22].Position + 1;
					grdAllRecords.RootTable.Columns[46].Position = grdAllRecords.RootTable.Columns[22].Position + 2;
					grdAllRecords.RootTable.Columns[49].Position = grdAllRecords.RootTable.Columns[22].Position - 1;
					grdAllRecords.RootTable.Columns[48].Position = grdAllRecords.RootTable.Columns[22].Position - 2;
					grdAllRecords.RootTable.Columns[47].Position = grdAllRecords.RootTable.Columns[22].Position - 3;
				}
				else
				{
					grdAllRecords.RootTable.Columns[45].Visible = false;
					grdAllRecords.RootTable.Columns[46].Visible = false;
				}
				grdAllRecords.RootTable.Columns[7].Visible = true;
				grdAllRecords.RootTable.Columns[6].Visible = true;
				grdAllRecords.RootTable.Columns[47].Visible = false;
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[22].Visible = true;
				grdAllRecords.RootTable.Columns[13].Visible = true;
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
				grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.None;
				grdAllRecords.RootTable.Columns[47].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[47].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[47].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[49].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[49].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[49].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[48].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[48].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[48].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[22].HeaderAlignment = TextAlignment.Far;
				if (mobjControlList["ViewTechDetail"] == null)
				{
					grdAllRecords.RootTable.Columns[43].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[43].Visible = true;
				}
				grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[16].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[17].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[18].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[19].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[15].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[14].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[15].FilterEditType = FilterEditType.TextBox;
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
			chkProductDetail.Enabled = true;
			chkBatchNo.Enabled = true;
			Application.DoEvents();
			grdAllRecords.RootTable.Columns[8].Visible = true;
			grdAllRecords.RootTable.Columns[8].Bound = true;
			grdAllRecords.RootTable.Columns[8].DataMember = "Product Name";
			grdAllRecords.RootTable.Columns[7].Visible = true;
			grdAllRecords.RootTable.Columns[7].Bound = true;
			grdAllRecords.RootTable.Columns[7].DataMember = "Product Code";
			grdAllRecords.RootTable.Columns[9].Visible = true;
			grdAllRecords.RootTable.Columns[9].Bound = true;
			grdAllRecords.RootTable.Columns[9].DataMember = "Size";
			grdAllRecords.RootTable.Columns[10].Visible = true;
			grdAllRecords.RootTable.Columns[10].Bound = true;
			grdAllRecords.RootTable.Columns[10].DataMember = "Colors";
			grdAllRecords.RootTable.Columns[6].Visible = true;
			grdAllRecords.RootTable.Columns[6].Bound = true;
			grdAllRecords.RootTable.Columns[6].DataMember = "Customer Name";
			Application.DoEvents();
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name AS Shop , convert(datetime ,  left(tblsales.sale_date , 11)) as Date ,tblsales.sale_date as Time, tblsales.sale_id as Invoice,tblsales.cust_name as [Customer Name] , tblDefProducts.Product_number  AS [Product Code] , ");
			}
			else
			{
				stringBuilder.AppendLine("Select tblproductItem.Product_Item_ID ,  tblDefShops.shop_name AS Shop ,convert(datetime ,  left(tblsales.sale_date , 11)) as Date,tblsales.sale_date as Time, tblsales.sale_id as Invoice,tblsales.cust_name as [Customer Name],case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], ");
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
			stringBuilder.AppendLine(" isnull(tblsaleslineitems.product_discount_amount,0)* isnull(tblsaleslineitems.qty,0) as Discount, ");
			stringBuilder.AppendLine(" case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0) as [Cust. Discount], isnull(product_mkt_Discount,0) as [Mkt Discount], isnull(product_adj_Discount,0) [Adj Discount],");
			stringBuilder.AppendLine("  tblSales.Cash_amt AS [Cash Amt], tblSales.Card_amt as [Credit Card Amt] , tblDefProducts.Product_Pic, adjustment_comments as Comments");
			stringBuilder.AppendLine(" ,tblsaleslineitems.Product_Batch_No as [Batch No.],");
			grdAllRecords.RootTable.Columns[42].Visible = true;
			stringBuilder.AppendLine("(CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' ");
			stringBuilder.AppendLine("when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS [MOP], tblDefProducts.Technical_details AS [Technical Details], datename(dw,tblsales.sale_date) as [Day], ");
			stringBuilder.AppendLine(" (ISNULL(tblSalesLineItems.qty,0) * ISNULL(tblSalesLineItems.avg_Cost,0)) AS [Cost], ");
			stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0)=0 then ");
			stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)");
			stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
			stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  ");
			stringBuilder.AppendLine("Else");
			stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)   ");
			stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
			stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  ");
			stringBuilder.AppendLine("End as [Gross Margin], ");
			stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0)=0 then ");
			stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
			stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
			stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) + (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) ");
			stringBuilder.AppendLine("Else ");
			stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
			stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
			stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))   End as [Gross Sale] ");
			stringBuilder.AppendLine(", isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ) as Tax  ");
			stringBuilder.AppendLine(", (CASE when (isnull(tblsales.OfflineTillSaleID,0) = 0) then 'False' Else 'True' END) as [Offline Sale] ");
			stringBuilder.AppendLine(", tblCouponDtl.CouponNo as [Coupon No.], tblCouponMaster.Disc_Amt_Limit as CouponAmount,  isnull(tblSalesLineItems.CouponDisc,0) as [CouponDiscount]");
			stringBuilder.AppendLine(", isnull(tblSales.ShowTagPrice,0) as ShowTagPrice");
			stringBuilder.AppendLine("   FROM         tblDefProducts INNER JOIN");
			stringBuilder.AppendLine("tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
			stringBuilder.AppendLine("tblSales INNER JOIN");
			stringBuilder.AppendLine("tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN");
			stringBuilder.AppendLine("tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN");
			stringBuilder.AppendLine("tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON ");
			stringBuilder.AppendLine("tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN");
			stringBuilder.AppendLine("tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
			stringBuilder.AppendLine("tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
			stringBuilder.AppendLine("tblDefCombinitions ON tblProductItem.combinition_id = tblDefCombinitions.combinition_id");
			stringBuilder.AppendLine(" Left outer join tblmemberinfo on tblsales.member_id=tblmemberinfo.member_id and tblsales.membershopid=tblmemberinfo.shop_id ");
			stringBuilder.AppendLine(" Inner Join tblCouponDtl on tblCouponDtl.CouponNo = tblSales.CouponNo ");
			stringBuilder.AppendLine(" Inner Join tblCouponMaster on tblCouponMaster.CouponID = tblCouponDtl.CouponID ");
			grdAllRecords.RootTable.Columns[1].Bound = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			stringBuilder.AppendLine(" Where  1= 1 ");
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblsales.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" AND tblDefProductPrice.End_date Is Null");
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
			if (Operators.CompareString(txtCouponCode.Text, string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" and tblCouponMaster.CouponCode = '" + txtCouponCode.Text + "'");
			}
			if (Operators.CompareString(txtCouponNo.Text, string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" and tblCouponDtl.CouponNo = '" + txtCouponNo.Text + "'");
			}
			if (Operators.CompareString(txtBatchNo.Text.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" and tblSalesLineItems.Product_Batch_No = '" + txtBatchNo.Text.Trim() + "'");
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' ");
			stringBuilder.AppendLine(" Order By tbldefshops.shop_name,tblsales.sale_Date, tblsales.sale_id");
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			grdAllRecords.DataSource = null;
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
			}
			dataTable.Columns.Remove("Product_Item_ID");
			Application.DoEvents();
			Application.DoEvents();
			if (chkPic.Checked)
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
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Coupon Sales Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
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

	private void rptShopSalesReport_FormClosing(object sender, FormClosingEventArgs e)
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
				if (mobjControlList["ViewTechDetail"] != null)
				{
					grdAllRecords.RootTable.Columns[43].Visible = checkBox.Checked;
				}
				else
				{
					grdAllRecords.RootTable.Columns[43].Visible = false;
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[9].Visible = checkBox.Checked;
					grdAllRecords.RootTable.Columns[10].Visible = checkBox.Checked;
				}
				else
				{
					grdAllRecords.RootTable.Columns[9].Visible = false;
					grdAllRecords.RootTable.Columns[10].Visible = false;
				}
			}
			else if (Operators.CompareString(name, chkMktDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[18].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkAdjDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[19].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[16].Visible = checkBox.Checked;
			}
			else if (Operators.CompareString(name, chkCustomerDiscount.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[17].Visible = checkBox.Checked;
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

	private void chkPic_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkPic.Checked)
			{
				grdAllRecords.RootTable.Columns[38].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[38].Visible = false;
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
				if (Operators.CompareString(grdAllRecords.GetRow().Cells[37].Text, string.Empty, TextCompare: false) != 0)
				{
					frmImageViewer2.ImageSource = Image.FromFile(ModUtlVariables.gstrReportPath + "\\..\\Images\\Products\\" + grdAllRecords.GetRow().Cells[37].Text);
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

	private void chkComments_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.RootTable.Columns[40].Visible = chkComments.Checked;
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
			grdAllRecords.RootTable.Columns[41].Visible = chkBatchNo.Checked;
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
				defaultView.RowFilter = "ControlName = 'txtBatchNo'";
				if (defaultView.Count != 0)
				{
					txtBatchNo.Visible = Conversions.ToBoolean(Operators.NotObject(defaultView[0][2]));
					lblBatchNO.Visible = Conversions.ToBoolean(Operators.NotObject(defaultView[0][2]));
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}
}
