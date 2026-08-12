using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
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
public class rptShopSalesAssemlyReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridRecords
	{
		prd_item_id,
		Shop,
		POS,
		Sale_Date,
		Time,
		Invoice,
		Type,
		Prd_code,
		Prd_name,
		Qty,
		Child_prdcts,
		Color,
		Size,
		Child_Qty,
		Total_Qty,
		Sales,
		Disc,
		Cust_disc,
		Mkt_disc,
		Adj_Disc,
		Net_Sales,
		Price_Per_Prd,
		Old_price,
		Actual_unit_Price,
		Unit_price_in_Assembly,
		Total_Childs_price
	}

	private enum EnumGridAssemblyProducts
	{
		MainItemCode,
		MainItemName,
		SoldIn,
		Qty,
		RetailPrice,
		RetailValue
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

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

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("optOrderAlteration")]
	private RadioButton _optOrderAlteration;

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

	[AccessedThroughProperty("grpTimeRange")]
	private GroupBox _grpTimeRange;

	[AccessedThroughProperty("chkTimeRange")]
	private CheckBox _chkTimeRange;

	[AccessedThroughProperty("dtpToTime")]
	private DateTimePicker _dtpToTime;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpFromTime")]
	private DateTimePicker _dtpFromTime;

	[AccessedThroughProperty("grpDiscount")]
	private GroupBox _grpDiscount;

	[AccessedThroughProperty("cmbDiscount")]
	private ComboBox _cmbDiscount;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("cboPOS")]
	private ComboBox _cboPOS;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("txtCustomerCode")]
	private uiCtrlCustomerCode _txtCustomerCode;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chkCustomerDiscount")]
	private CheckBox _chkCustomerDiscount;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("chkDiscount")]
	private CheckBox _chkDiscount;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("chkAdjDiscount")]
	private CheckBox _chkAdjDiscount;

	[AccessedThroughProperty("chkMktDiscount")]
	private CheckBox _chkMktDiscount;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("chkDateTime")]
	private CheckBox _chkDateTime;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("rdoLevelBoth")]
	private RadioButton _rdoLevelBoth;

	[AccessedThroughProperty("rdoLevel2")]
	private RadioButton _rdoLevel2;

	[AccessedThroughProperty("rdoLevel1")]
	private RadioButton _rdoLevel1;

	private NameValueCollection mobjControlList;

	private string strQry;

	private DataTable AssemblyProductsSalesTable;

	private string Main_Item_Code;

	private string Main_Item_name;

	private List<double> Recipe;

	private double RecipeTotal;

	private int ParentCount;

	private DataTable SalesTable;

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
			EventHandler value2 = chkTimeRange_CheckedChanged;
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

	private Label Label3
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
			EventHandler value2 = chkDateTime_CheckedChanged;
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

	internal virtual RadioButton rdoLevelBoth
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoLevelBoth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoLevelBoth = value;
		}
	}

	internal virtual RadioButton rdoLevel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoLevel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoLevel2 = value;
		}
	}

	internal virtual RadioButton rdoLevel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoLevel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoLevel1 = value;
		}
	}

	public rptShopSalesAssemlyReport()
	{
		base.KeyDown += rptShopSalesAssemlyReport_KeyDown;
		base.Load += rptShopSalesAssemlyReport_Load;
		__ENCAddToList(this);
		strQry = string.Empty;
		AssemblyProductsSalesTable = new DataTable();
		Recipe = new List<double>();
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
		this.Label3 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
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
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.optOrderAlteration = new System.Windows.Forms.RadioButton();
		this.optSalesReturn = new System.Windows.Forms.RadioButton();
		this.optReturn = new System.Windows.Forms.RadioButton();
		this.optSales = new System.Windows.Forms.RadioButton();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.rdoLevelBoth = new System.Windows.Forms.RadioButton();
		this.rdoLevel2 = new System.Windows.Forms.RadioButton();
		this.rdoLevel1 = new System.Windows.Forms.RadioButton();
		this.grpTimeRange = new System.Windows.Forms.GroupBox();
		this.chkTimeRange = new System.Windows.Forms.CheckBox();
		this.dtpToTime = new System.Windows.Forms.DateTimePicker();
		this.Label4 = new System.Windows.Forms.Label();
		this.dtpFromTime = new System.Windows.Forms.DateTimePicker();
		this.grpDiscount = new System.Windows.Forms.GroupBox();
		this.cmbDiscount = new System.Windows.Forms.ComboBox();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.cboPOS = new System.Windows.Forms.ComboBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.txtCustomerCode = new Candela.uiCtrlCustomerCode();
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
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkCustomerDiscount = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.chkAdjDiscount = new System.Windows.Forms.CheckBox();
		this.chkMktDiscount = new System.Windows.Forms.CheckBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.Panel2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabShopSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.grpTimeRange.SuspendLayout();
		this.grpDiscount.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label3;
		System.Drawing.Point location = new System.Drawing.Point(0, 3);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		System.Drawing.Size size = new System.Drawing.Size(558, 24);
		label2.Size = size;
		this.Label3.TabIndex = 9;
		this.Label3.Text = "C-17 Assembly Products Sales Report";
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(-2, 1);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(1027, 31);
		panel2.Size = size;
		this.Panel2.TabIndex = 13;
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
		location = new System.Drawing.Point(-3, 556);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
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
		this.btnFirst.Enabled = false;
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
		this.btnPrevious.Enabled = false;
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
		this.btnNext.Enabled = false;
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
		this.btnLast.Enabled = false;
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
		location = new System.Drawing.Point(-3, 33);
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
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.optOrderAlteration);
		this.GroupBox12.Controls.Add(this.optSalesReturn);
		this.GroupBox12.Controls.Add(this.optReturn);
		this.GroupBox12.Controls.Add(this.optSales);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox12;
		location = new System.Drawing.Point(5, 456);
		groupBox.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox12;
		size = new System.Drawing.Size(767, 38);
		groupBox2.Size = size;
		this.GroupBox12.TabIndex = 3;
		this.GroupBox12.TabStop = false;
		System.Windows.Forms.RadioButton radioButton = this.optOrderAlteration;
		location = new System.Drawing.Point(340, 11);
		radioButton.Location = location;
		this.optOrderAlteration.Name = "optOrderAlteration";
		System.Windows.Forms.RadioButton radioButton2 = this.optOrderAlteration;
		size = new System.Drawing.Size(182, 24);
		radioButton2.Size = size;
		this.optOrderAlteration.TabIndex = 3;
		this.optOrderAlteration.Text = "Customer Order && Alteration Only";
		this.optOrderAlteration.UseVisualStyleBackColor = true;
		this.optOrderAlteration.Visible = false;
		this.optSalesReturn.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optSalesReturn;
		location = new System.Drawing.Point(6, 11);
		radioButton3.Location = location;
		this.optSalesReturn.Name = "optSalesReturn";
		System.Windows.Forms.RadioButton radioButton4 = this.optSalesReturn;
		size = new System.Drawing.Size(100, 24);
		radioButton4.Size = size;
		this.optSalesReturn.TabIndex = 0;
		this.optSalesReturn.TabStop = true;
		this.optSalesReturn.Text = "Sales &&  Return";
		this.optSalesReturn.UseVisualStyleBackColor = true;
		this.optSalesReturn.Visible = false;
		System.Windows.Forms.RadioButton radioButton5 = this.optReturn;
		location = new System.Drawing.Point(230, 11);
		radioButton5.Location = location;
		this.optReturn.Name = "optReturn";
		System.Windows.Forms.RadioButton radioButton6 = this.optReturn;
		size = new System.Drawing.Size(95, 24);
		radioButton6.Size = size;
		this.optReturn.TabIndex = 2;
		this.optReturn.Text = "Returns Only";
		this.optReturn.UseVisualStyleBackColor = true;
		this.optReturn.Visible = false;
		System.Windows.Forms.RadioButton radioButton7 = this.optSales;
		location = new System.Drawing.Point(121, 11);
		radioButton7.Location = location;
		this.optSales.Name = "optSales";
		System.Windows.Forms.RadioButton radioButton8 = this.optSales;
		size = new System.Drawing.Size(94, 24);
		radioButton8.Size = size;
		this.optSales.TabIndex = 1;
		this.optSales.Text = "Sales Only";
		this.optSales.UseVisualStyleBackColor = true;
		this.optSales.Visible = false;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox3 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox3.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox4 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 448);
		groupBox4.Size = size;
		this.grpShopInfo.TabIndex = 1;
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
		size = new System.Drawing.Size(225, 433);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox6);
		this.GroupBox3.Controls.Add(this.grpTimeRange);
		this.GroupBox3.Controls.Add(this.grpDiscount);
		this.GroupBox3.Controls.Add(this.GroupBox10);
		this.GroupBox3.Controls.Add(this.GroupBox9);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(767, 105);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox6.Controls.Add(this.rdoLevelBoth);
		this.GroupBox6.Controls.Add(this.rdoLevel2);
		this.GroupBox6.Controls.Add(this.rdoLevel1);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox6;
		location = new System.Drawing.Point(396, 58);
		groupBox7.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox6;
		size = new System.Drawing.Size(291, 42);
		groupBox8.Size = size;
		this.GroupBox6.TabIndex = 7;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Assembly Consumption Level";
		this.GroupBox6.Visible = false;
		this.rdoLevelBoth.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdoLevelBoth;
		location = new System.Drawing.Point(208, 15);
		radioButton9.Location = location;
		this.rdoLevelBoth.Name = "rdoLevelBoth";
		System.Windows.Forms.RadioButton radioButton10 = this.rdoLevelBoth;
		size = new System.Drawing.Size(47, 17);
		radioButton10.Size = size;
		this.rdoLevelBoth.TabIndex = 2;
		this.rdoLevelBoth.TabStop = true;
		this.rdoLevelBoth.Text = "Both";
		this.rdoLevelBoth.UseVisualStyleBackColor = true;
		this.rdoLevel2.AutoSize = true;
		this.rdoLevel2.Checked = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rdoLevel2;
		location = new System.Drawing.Point(112, 16);
		radioButton11.Location = location;
		this.rdoLevel2.Name = "rdoLevel2";
		System.Windows.Forms.RadioButton radioButton12 = this.rdoLevel2;
		size = new System.Drawing.Size(31, 17);
		radioButton12.Size = size;
		this.rdoLevel2.TabIndex = 1;
		this.rdoLevel2.TabStop = true;
		this.rdoLevel2.Text = "2";
		this.rdoLevel2.UseVisualStyleBackColor = true;
		this.rdoLevel1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.rdoLevel1;
		location = new System.Drawing.Point(24, 17);
		radioButton13.Location = location;
		this.rdoLevel1.Name = "rdoLevel1";
		System.Windows.Forms.RadioButton radioButton14 = this.rdoLevel1;
		size = new System.Drawing.Size(31, 17);
		radioButton14.Size = size;
		this.rdoLevel1.TabIndex = 0;
		this.rdoLevel1.TabStop = true;
		this.rdoLevel1.Text = "1";
		this.rdoLevel1.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.CheckBox checkBox = this.chkTimeRange;
		location = new System.Drawing.Point(73, -2);
		checkBox.Location = location;
		this.chkTimeRange.Name = "chkTimeRange";
		System.Windows.Forms.CheckBox checkBox2 = this.chkTimeRange;
		size = new System.Drawing.Size(19, 18);
		checkBox2.Size = size;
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
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(100, 16);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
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
		this.grpDiscount.BackColor = System.Drawing.SystemColors.Control;
		this.grpDiscount.Controls.Add(this.cmbDiscount);
		System.Windows.Forms.GroupBox groupBox11 = this.grpDiscount;
		location = new System.Drawing.Point(376, 9);
		groupBox11.Location = location;
		this.grpDiscount.Name = "grpDiscount";
		System.Windows.Forms.GroupBox groupBox12 = this.grpDiscount;
		size = new System.Drawing.Size(146, 43);
		groupBox12.Size = size;
		this.grpDiscount.TabIndex = 4;
		this.grpDiscount.TabStop = false;
		this.grpDiscount.Text = "Discount Type";
		this.grpDiscount.Visible = false;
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
		this.GroupBox10.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox10.Controls.Add(this.cboPOS);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox10;
		location = new System.Drawing.Point(230, 58);
		groupBox13.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox10;
		size = new System.Drawing.Size(160, 43);
		groupBox14.Size = size;
		this.GroupBox10.TabIndex = 4;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "POS";
		this.GroupBox10.Visible = false;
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
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox9;
		location = new System.Drawing.Point(528, 9);
		groupBox15.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox9;
		size = new System.Drawing.Size(159, 43);
		groupBox16.Size = size;
		this.GroupBox9.TabIndex = 2;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Customer No";
		this.GroupBox9.Visible = false;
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
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.txtInvoiceTo);
		this.GroupBox5.Controls.Add(this.txtInvoiceFrom);
		this.GroupBox5.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox5;
		location = new System.Drawing.Point(230, 9);
		groupBox17.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox5;
		size = new System.Drawing.Size(140, 43);
		groupBox18.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Invoice Range";
		this.GroupBox5.Visible = false;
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
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(63, 16);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "_";
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.chkDateTime);
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox19.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox4;
		size = new System.Drawing.Size(215, 43);
		groupBox20.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date With Time";
		this.chkDateTime.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkDateTime;
		location = new System.Drawing.Point(94, 0);
		checkBox3.Location = location;
		this.chkDateTime.Name = "chkDateTime";
		System.Windows.Forms.CheckBox checkBox4 = this.chkDateTime;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chkDateTime.TabIndex = 7;
		this.chkDateTime.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(100, 16);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label8.Size = size;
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
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox1;
		location = new System.Drawing.Point(5, 117);
		groupBox21.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox1;
		size = new System.Drawing.Size(767, 337);
		groupBox22.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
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
		this.GroupBox2.Controls.Add(this.chkCustomerDiscount);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.chkDiscount);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.chkAdjDiscount);
		this.GroupBox2.Controls.Add(this.chkMktDiscount);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox2;
		location = new System.Drawing.Point(3, 2);
		groupBox23.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 493);
		groupBox24.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.CheckBox checkBox5 = this.chkCustomerDiscount;
		location = new System.Drawing.Point(570, -1);
		checkBox5.Location = location;
		this.chkCustomerDiscount.Name = "chkCustomerDiscount";
		System.Windows.Forms.CheckBox checkBox6 = this.chkCustomerDiscount;
		size = new System.Drawing.Size(65, 18);
		checkBox6.Size = size;
		this.chkCustomerDiscount.TabIndex = 3;
		this.chkCustomerDiscount.Text = "Cust Dis";
		this.chkCustomerDiscount.UseVisualStyleBackColor = true;
		this.chkCustomerDiscount.Visible = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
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
		size = new System.Drawing.Size(999, 408);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.CheckBox checkBox7 = this.chkDiscount;
		location = new System.Drawing.Point(523, -2);
		checkBox7.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox8 = this.chkDiscount;
		size = new System.Drawing.Size(41, 18);
		checkBox8.Size = size;
		this.chkDiscount.TabIndex = 2;
		this.chkDiscount.Text = "Dis";
		this.chkDiscount.UseVisualStyleBackColor = true;
		this.chkDiscount.Visible = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 11);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(897, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		System.Windows.Forms.CheckBox checkBox9 = this.chkAdjDiscount;
		location = new System.Drawing.Point(641, -1);
		checkBox9.Location = location;
		this.chkAdjDiscount.Name = "chkAdjDiscount";
		System.Windows.Forms.CheckBox checkBox10 = this.chkAdjDiscount;
		size = new System.Drawing.Size(63, 18);
		checkBox10.Size = size;
		this.chkAdjDiscount.TabIndex = 1;
		this.chkAdjDiscount.Text = "Adj Dis";
		this.chkAdjDiscount.UseVisualStyleBackColor = true;
		this.chkAdjDiscount.Visible = false;
		System.Windows.Forms.CheckBox checkBox11 = this.chkMktDiscount;
		location = new System.Drawing.Point(454, -2);
		checkBox11.Location = location;
		this.chkMktDiscount.Name = "chkMktDiscount";
		System.Windows.Forms.CheckBox checkBox12 = this.chkMktDiscount;
		size = new System.Drawing.Size(63, 17);
		checkBox12.Size = size;
		this.chkMktDiscount.TabIndex = 0;
		this.chkMktDiscount.Text = "Mkt Dis";
		this.chkMktDiscount.UseVisualStyleBackColor = true;
		this.chkMktDiscount.Visible = false;
		this.chkProductDetail.Checked = true;
		this.chkProductDetail.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox13 = this.chkProductDetail;
		location = new System.Drawing.Point(909, 17);
		checkBox13.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox14 = this.chkProductDetail;
		size = new System.Drawing.Size(93, 18);
		checkBox14.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.chkProductDetail.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopSalesReport);
		this.KeyPreview = true;
		this.Name = "rptShopSalesAssemlyReport";
		this.Tag = "rptShopSalesAssemlyReport";
		this.Text = "C-17 Assembly Products Sales Report";
		this.Panel2.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.TabShopSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.grpTimeRange.ResumeLayout(false);
		this.grpTimeRange.PerformLayout();
		this.grpDiscount.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.GroupByBoxVisible = false;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[2].Width = 250;
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.GroupTotals = GroupTotals.Never;
			if (grdAllRecords.RootTable.Groups.Count == 0)
			{
				GridEXColumn column = grdAllRecords.RootTable.Columns[1];
				GridEXGroup gridEXGroup = new GridEXGroup(column, Janus.Windows.GridEX.SortOrder.Ascending);
				grdAllRecords.RootTable.Groups.Add(gridEXGroup);
				grdAllRecords.RootTable.Columns[1].HideWhenGrouped = InheritableBoolean.True;
			}
			GridEXGroupHeaderTotal gridEXGroupHeaderTotal = new GridEXGroupHeaderTotal();
			gridEXGroupHeaderTotal.AggregateFunction = AggregateFunction.Sum;
			gridEXGroupHeaderTotal.Column = grdAllRecords.RootTable.Columns[3];
			gridEXGroupHeaderTotal.FormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			gridEXGroupHeaderTotal.TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			gridEXGroupHeaderTotal.FormatStyle.TextAlignment = TextAlignment.Far;
			gridEXGroupHeaderTotal.ColumnAlign = grdAllRecords.RootTable.Columns[3];
			gridEXGroupHeaderTotal.TotalPrefix = "";
			gridEXGroupHeaderTotal.TotalSuffix = "";
			grdAllRecords.RootTable.GroupHeaderTotals.Add(gridEXGroupHeaderTotal);
			GridEXGroupHeaderTotal gridEXGroupHeaderTotal2 = new GridEXGroupHeaderTotal();
			gridEXGroupHeaderTotal2.AggregateFunction = AggregateFunction.Sum;
			gridEXGroupHeaderTotal2.Column = grdAllRecords.RootTable.Columns[5];
			gridEXGroupHeaderTotal2.FormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			gridEXGroupHeaderTotal2.TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			gridEXGroupHeaderTotal2.FormatStyle.TextAlignment = TextAlignment.Far;
			gridEXGroupHeaderTotal2.ColumnAlign = grdAllRecords.RootTable.Columns[5];
			gridEXGroupHeaderTotal2.TotalPrefix = "";
			gridEXGroupHeaderTotal2.TotalSuffix = "";
			grdAllRecords.RootTable.GroupHeaderTotals.Add(gridEXGroupHeaderTotal2);
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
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
			DataView defaultView = all.DefaultView;
			defaultView.RowFilter = "[Charge To] = 'Product' or [Discount Name] = '" + ModUtlVariables.gstrComboZeroIndexString + "'";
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

	private void rptShopSalesAssemlyReport_KeyDown(object sender, KeyEventArgs e)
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

	private void rptShopSalesAssemlyReport_Load(object sender, EventArgs e)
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
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			ctrlProductSelection.lstLineItems.ListItem.SelectedIndex = 0;
			chkTimeRange.Checked = false;
			dtpFromTime.Value = CBOCollectionDAL.GetServerDateTime().AddHours(-1.0);
			dtpFromTime.Enabled = false;
			dtpToTime.Enabled = false;
			UiCtrlGridBar1.txtGridTitle.Text = "C-17 Assembly Products Sales Report";
			DataColumn dataColumn = new DataColumn("Main Item Code");
			dataColumn.DataType = typeof(decimal);
			AssemblyProductsSalesTable.Columns.Add(dataColumn);
			DataColumn dataColumn2 = new DataColumn("Product Consumed");
			dataColumn2.DataType = typeof(string);
			AssemblyProductsSalesTable.Columns.Add(dataColumn2);
			DataColumn dataColumn3 = new DataColumn("Sold In");
			dataColumn3.DataType = typeof(string);
			AssemblyProductsSalesTable.Columns.Add(dataColumn3);
			DataColumn dataColumn4 = new DataColumn("Qty");
			dataColumn4.DataType = typeof(double);
			AssemblyProductsSalesTable.Columns.Add(dataColumn4);
			DataColumn dataColumn5 = new DataColumn("Retail Price");
			dataColumn5.DataType = typeof(double);
			AssemblyProductsSalesTable.Columns.Add(dataColumn5);
			DataColumn dataColumn6 = new DataColumn("Retail Value");
			dataColumn6.DataType = typeof(double);
			AssemblyProductsSalesTable.Columns.Add(dataColumn6);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				ShowResult();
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

	public void ShowResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" Select distinct tblProductItem.product_item_id as [Item Code],tblDefProducts.item_name as [Item Name] ,tblDefProductPrice.product_price from tblDefProducts inner join ");
			stringBuilder.AppendLine(" tblProductItem on tblDefProducts.Product_id= tblProductItem.Product_id ");
			stringBuilder.AppendLine(" inner join  tblDefProductAssembly on tblDefProductAssembly.product_item_id_part = tblProductItem.product_item_id ");
			stringBuilder.AppendLine(" left join tblDefProductPrice on tblDefProductPrice.Product_Item_ID=tblDefProductAssembly.Product_Item_ID_Part ");
			stringBuilder.AppendLine(" where tblProductItem.product_item_id in (Select distinct product_item_id_part from tblDefProductAssembly) ");
			stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString.Replace("AND tblDefProductPrice.end_date Is Null", "") + "");
			stringBuilder.AppendLine("and tblDefProductAssembly.assemblyconsumptionlevel = 2   and tblDefProductPrice.end_date is null");
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			AssemblyProductsSalesTable.Clear();
			if (dataTable.Rows.Count > 0)
			{
				FindSales();
			}
			foreach (DataRow row in dataTable.Rows)
			{
				ParentCount = 0;
				RecipeTotal = 1.0;
				Main_Item_Code = Conversions.ToString(row["Item Code"]);
				Main_Item_name = Conversions.ToString(row["Item Name"]);
				StringBuilder stringBuilder2 = new StringBuilder();
				DataRow[] array = SalesTable.Select("Product_Item_Id= " + Main_Item_Code + "");
				if (array.Length == 1)
				{
					DataRow dataRow2 = (DataRow)array.GetValue(0);
					DataRow dataRow3 = AssemblyProductsSalesTable.NewRow();
					dataRow3["Main Item Code"] = Main_Item_Code;
					dataRow3["Product Consumed"] = Main_Item_name;
					dataRow3["Sold In"] = RuntimeHelpers.GetObjectValue(row["Item Name"]);
					dataRow3["Qty"] = RuntimeHelpers.GetObjectValue(dataRow2["Qty"]);
					dataRow3["Retail Price"] = RuntimeHelpers.GetObjectValue(row["product_price"]);
					dataRow3["Retail Value"] = Operators.MultiplyObject(row["product_price"], dataRow3["Qty"]);
					AssemblyProductsSalesTable.Rows.Add(dataRow3);
				}
				CheckParentProduct(row);
			}
			DataTable dataSource = FinalAssemblyDataTable();
			grdAllRecords.DataSource = dataSource;
			grdAllRecords.RetrieveStructure(retrieveChildTables: true);
			if (AssemblyProductsSalesTable != null)
			{
				if (AssemblyProductsSalesTable.Rows.Count > 0)
				{
					TabShopSalesReport.SelectTab(TabPgResult);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings();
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
			throw ex2;
		}
	}

	private DataTable FinalAssemblyDataTable()
	{
		checked
		{
			try
			{
				DataTable dataTable = AssemblyProductsSalesTable.Clone();
				int num = AssemblyProductsSalesTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					bool flag = false;
					int num5 = dataTable.Rows.Count - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if ((Operators.CompareString(AssemblyProductsSalesTable.Rows[num2][0].ToString(), dataTable.Rows[num6][0].ToString(), TextCompare: false) == 0 && Operators.CompareString(AssemblyProductsSalesTable.Rows[num2][1].ToString(), dataTable.Rows[num6][1].ToString(), TextCompare: false) == 0 && Operators.CompareString(AssemblyProductsSalesTable.Rows[num2][2].ToString(), dataTable.Rows[num6][2].ToString(), TextCompare: false) == 0) ? true : false)
						{
							dataTable.Rows[num6][3] = Convert.ToDouble(dataTable.Rows[num6][3].ToString()) + Convert.ToDouble(AssemblyProductsSalesTable.Rows[num2][3].ToString());
							flag = true;
							break;
						}
						num6++;
					}
					if (!flag)
					{
						dataTable.ImportRow(AssemblyProductsSalesTable.Rows[num2]);
					}
					num2++;
				}
				return dataTable;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void CheckParentProduct(DataRow Dr)
	{
		checked
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" Select tblDefProductAssembly.Product_Item_ID_Assembly, tblDefProducts.item_name, tblDefProductAssembly.Quantity,tblDefProductPrice.product_price from tblDefProductAssembly ");
				stringBuilder.AppendLine(" inner join tblProductItem on tblDefProductAssembly.Product_Item_ID_Assembly= tblProductItem.Product_item_id ");
				stringBuilder.AppendLine(" left join tblDefProductPrice on tblDefProductPrice.Product_Item_ID=tblDefProductAssembly.Product_Item_ID_Part ");
				stringBuilder.AppendLine(" inner join tblDefProducts on tblDefProducts.Product_Id=tblProductItem.Product_Id where ");
				stringBuilder.AppendLine(" tblDefProductAssembly.Product_Item_ID_Part= " + Dr[0].ToString());
				stringBuilder.AppendLine("and tblDefProductAssembly.assemblyconsumptionlevel = 2   and tblDefProductPrice.end_date is null");
				DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				if (dataTable.Rows.Count > 0)
				{
					ParentCount++;
				}
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = dataTable.Rows[num2];
					Recipe.Insert(ParentCount - 1, Conversions.ToDouble(dataRow["Quantity"]));
					DataRow[] array = SalesTable.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_Item_Id= ", dataRow["Product_Item_ID_Assembly"]), "")));
					if (array.Length == 1)
					{
						RecipeTotal = 1.0;
						DataRow dataRow2 = (DataRow)array.GetValue(0);
						int num5 = ParentCount - 1;
						int num6 = 0;
						while (true)
						{
							int num7 = num6;
							num4 = num5;
							if (num7 > num4)
							{
								break;
							}
							RecipeTotal *= Recipe[num6];
							num6++;
						}
						DataRow dataRow3 = AssemblyProductsSalesTable.NewRow();
						dataRow3["Main Item Code"] = Main_Item_Code;
						dataRow3["Product Consumed"] = Main_Item_name;
						dataRow3["Sold In"] = RuntimeHelpers.GetObjectValue(dataRow["item_name"]);
						dataRow3["Qty"] = Operators.MultiplyObject(RecipeTotal, dataRow2["Qty"]);
						dataRow3["Retail Price"] = RuntimeHelpers.GetObjectValue(dataRow["product_price"]);
						dataRow3["Retail Value"] = Operators.MultiplyObject(dataRow["product_price"], dataRow3["Qty"]);
						AssemblyProductsSalesTable.Rows.Add(dataRow3);
					}
					CheckParentProduct(dataRow);
					num2++;
				}
				if ((ParentCount > 1) & (dataTable.Rows.Count > 0))
				{
					ParentCount--;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private object FindSales()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" select Sum(tblsaleslineitems.qty) As Qty, tblsaleslineitems.Product_Item_Id");
			stringBuilder.AppendLine(" from tblsales inner join tblsaleslineitems ");
			stringBuilder.AppendLine(" on  tblsales.sale_id=tblsaleslineitems.sale_id and tblsales.shop_id = tblsaleslineitems.shop_id ");
			stringBuilder.AppendLine(" where tblsaleslineitems.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
			if (chkDateTime.Checked)
			{
				stringBuilder.AppendLine("And (tblSales.sale_date BETWEEN '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " " + dtpFromTime.Value.ToString("HH:mm:ss") + "' AND '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " " + dtpToTime.Value.ToString("HH:mm:ss") + "' )");
			}
			else if (chkTimeRange.Checked)
			{
				stringBuilder.AppendLine(" and DATEADD(D, 0, DATEDIFF(D, 0, tblsales.sale_date)) between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "'");
				stringBuilder.AppendLine(" and dateadd(day, -DATEDIFF(day,0,tblsales.sale_date),tblsales.sale_date) between '" + dtpFromTime.Value.ToString("HH:mm:ss") + "' AND '" + dtpToTime.Value.ToString("HH:mm:ss") + "' ");
			}
			else
			{
				stringBuilder.AppendLine(" And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' And '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
			}
			stringBuilder.AppendLine(" group by tblsaleslineitems.Product_Item_Id  ");
			SalesTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			object result = default(object);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void chkAdjDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount != 0)
			{
				if (chkAdjDiscount.Checked)
				{
					grdAllRecords.RootTable.Columns[19].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[19].Visible = false;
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

	private void chkCustomerDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount != 0)
			{
				if (chkCustomerDiscount.Checked)
				{
					grdAllRecords.RootTable.Columns[17].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[17].Visible = false;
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

	private void chkDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount != 0)
			{
				if (chkDiscount.Checked)
				{
					grdAllRecords.RootTable.Columns[16].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[16].Visible = false;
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

	private void chkMktDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount != 0)
			{
				if (chkMktDiscount.Checked)
				{
					grdAllRecords.RootTable.Columns[18].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[18].Visible = false;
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount != 0)
			{
				grdAllRecords.RootTable.Columns[10].Visible = chkProductDetail.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[12].Visible = chkProductDetail.Checked;
					grdAllRecords.RootTable.Columns[11].Visible = chkProductDetail.Checked;
				}
				else
				{
					grdAllRecords.RootTable.Columns[12].Visible = false;
					grdAllRecords.RootTable.Columns[11].Visible = false;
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

	private void chkTimeRange_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			dtpFromTime.Enabled = chkTimeRange.Checked;
			dtpToTime.Enabled = chkTimeRange.Checked;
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

	private void chkDateTime_CheckedChanged(object sender, EventArgs e)
	{
		try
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
				CheckBox checkBox = chkDateTime;
				Point location2 = new Point(110, 0);
				checkBox.Location = location2;
				CheckBox checkBox2 = chkTimeRange;
				location2 = new Point(100, -2);
				checkBox2.Location = location2;
			}
			else
			{
				DateTimePicker dateTimePicker = dtpToDate;
				Point location2 = new Point(116, 17);
				dateTimePicker.Location = location2;
				DateTimePicker dateTimePicker2 = dtpFromTime;
				location2 = new Point(6, 17);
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
				CheckBox checkBox3 = chkDateTime;
				location2 = new Point(95, 0);
				checkBox3.Location = location2;
				CheckBox checkBox4 = chkTimeRange;
				location2 = new Point(73, -2);
				checkBox4.Location = location2;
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
