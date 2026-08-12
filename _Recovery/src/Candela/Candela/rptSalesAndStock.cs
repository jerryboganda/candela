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
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class rptSalesAndStock : Form, IGeneral
{
	private enum EnumGridDetail
	{
		Shop,
		SalesPerson,
		SaleDate,
		Invoice,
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
		NetSales
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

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

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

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

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbViewOption")]
	private ComboBox _cmbViewOption;

	[AccessedThroughProperty("chkClosing")]
	private CheckBox _chkClosing;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("chkClosingValue")]
	private CheckBox _chkClosingValue;

	[AccessedThroughProperty("chkClosingQty")]
	private CheckBox _chkClosingQty;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("chkSalesValue")]
	private CheckBox _chkSalesValue;

	[AccessedThroughProperty("chkSalesQty")]
	private CheckBox _chkSalesQty;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("chkPrdDetail")]
	private CheckBox _chkPrdDetail;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("cmbView")]
	private ComboBox _cmbView;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnSummary")]
	private Button _btnSummary;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("txtValueWidth")]
	private TextBox _txtValueWidth;

	[AccessedThroughProperty("txtQtyWidth")]
	private TextBox _txtQtyWidth;

	[AccessedThroughProperty("lblValueWidth")]
	private Label _lblValueWidth;

	[AccessedThroughProperty("lblQtyWidth")]
	private Label _lblQtyWidth;

	[AccessedThroughProperty("chkIncludeInTransit")]
	private CheckBox _chkIncludeInTransit;

	[AccessedThroughProperty("btnGridFormat")]
	private Button _btnGridFormat;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("btnShowShopName")]
	private Button _btnShowShopName;

	[AccessedThroughProperty("rdoCost")]
	private RadioButton _rdoCost;

	[AccessedThroughProperty("rdoRetail")]
	private RadioButton _rdoRetail;

	[AccessedThroughProperty("chkShowAssemblyQty")]
	private CheckBox _chkShowAssemblyQty;

	[AccessedThroughProperty("grpHeaderHeight")]
	private GroupBox _grpHeaderHeight;

	[AccessedThroughProperty("btnResetHeight")]
	private Button _btnResetHeight;

	[AccessedThroughProperty("BtnSetHeight")]
	private Button _BtnSetHeight;

	[AccessedThroughProperty("txtHeaderHeight")]
	private TextBox _txtHeaderHeight;

	[AccessedThroughProperty("chkOptimize")]
	private CheckBox _chkOptimize;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private string strSalePersonIDs;

	private bool blnReportType;

	private int intColCount;

	private int intFirst;

	private bool blnSummary;

	private int TopValues_Sorting;

	private Color Color_Sorting;

	private GridEXFormatStyle objFormatStyle;

	private int SelectedColumn;

	private string RowIndex;

	private bool chkShopName;

	private bool chkSummary;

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
			EventHandler value2 = grdAllRecords_DoubleClick;
			ColumnActionEventHandler value3 = grdAllRecords_CellEditCanceled;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick -= value2;
				_grdAllRecords.CellEditCanceled -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick += value2;
				_grdAllRecords.CellEditCanceled += value3;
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
			_TabCategoryWiseSalesReport = value;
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

	internal virtual ComboBox cmbViewOption
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbViewOption;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbViewOption = value;
		}
	}

	internal virtual CheckBox chkClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkClosing_CheckedChanged;
			if (_chkClosing != null)
			{
				_chkClosing.CheckedChanged -= value2;
			}
			_chkClosing = value;
			if (_chkClosing != null)
			{
				_chkClosing.CheckedChanged += value2;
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

	internal virtual CheckBox chkClosingValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkClosingValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkClosingQty_CheckedChanged;
			if (_chkClosingValue != null)
			{
				_chkClosingValue.CheckedChanged -= value2;
			}
			_chkClosingValue = value;
			if (_chkClosingValue != null)
			{
				_chkClosingValue.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkClosingQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkClosingQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkClosingQty_CheckedChanged;
			if (_chkClosingQty != null)
			{
				_chkClosingQty.CheckedChanged -= value2;
			}
			_chkClosingQty = value;
			if (_chkClosingQty != null)
			{
				_chkClosingQty.CheckedChanged += value2;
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

	internal virtual CheckBox chkSalesValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSalesValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSalesQty_CheckedChanged;
			if (_chkSalesValue != null)
			{
				_chkSalesValue.CheckedChanged -= value2;
			}
			_chkSalesValue = value;
			if (_chkSalesValue != null)
			{
				_chkSalesValue.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkSalesQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSalesQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSalesQty_CheckedChanged;
			if (_chkSalesQty != null)
			{
				_chkSalesQty.CheckedChanged -= value2;
			}
			_chkSalesQty = value;
			if (_chkSalesQty != null)
			{
				_chkSalesQty.CheckedChanged += value2;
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

	internal virtual CheckBox chkPrdDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrdDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkPrdDetail_CheckedChanged;
			if (_chkPrdDetail != null)
			{
				_chkPrdDetail.CheckedChanged -= value2;
			}
			_chkPrdDetail = value;
			if (_chkPrdDetail != null)
			{
				_chkPrdDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button1 = value;
		}
	}

	internal virtual ComboBox cmbView
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbView = value;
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

	internal virtual Button btnSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSummary_Click;
			if (_btnSummary != null)
			{
				_btnSummary.Click -= value2;
			}
			_btnSummary = value;
			if (_btnSummary != null)
			{
				_btnSummary.Click += value2;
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

	internal virtual TextBox txtValueWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtValueWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtValueWidth_Validated;
			EventHandler value3 = txtValueWidth_TextChanged;
			if (_txtValueWidth != null)
			{
				_txtValueWidth.Validated -= value2;
				_txtValueWidth.TextChanged -= value3;
			}
			_txtValueWidth = value;
			if (_txtValueWidth != null)
			{
				_txtValueWidth.Validated += value2;
				_txtValueWidth.TextChanged += value3;
			}
		}
	}

	internal virtual TextBox txtQtyWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQtyWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtQtyWidth_Validated;
			EventHandler value3 = txtQtyWidth_TextChanged;
			if (_txtQtyWidth != null)
			{
				_txtQtyWidth.Validated -= value2;
				_txtQtyWidth.TextChanged -= value3;
			}
			_txtQtyWidth = value;
			if (_txtQtyWidth != null)
			{
				_txtQtyWidth.Validated += value2;
				_txtQtyWidth.TextChanged += value3;
			}
		}
	}

	internal virtual Label lblValueWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblValueWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblValueWidth = value;
		}
	}

	internal virtual Label lblQtyWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblQtyWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblQtyWidth = value;
		}
	}

	internal virtual CheckBox chkIncludeInTransit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIncludeInTransit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIncludeInTransit = value;
		}
	}

	internal virtual Button btnGridFormat
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGridFormat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGridFormat_Click;
			if (_btnGridFormat != null)
			{
				_btnGridFormat.Click -= value2;
			}
			_btnGridFormat = value;
			if (_btnGridFormat != null)
			{
				_btnGridFormat.Click += value2;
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

	internal virtual Button btnShowShopName
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowShopName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowShopName_Click;
			if (_btnShowShopName != null)
			{
				_btnShowShopName.Click -= value2;
			}
			_btnShowShopName = value;
			if (_btnShowShopName != null)
			{
				_btnShowShopName.Click += value2;
			}
		}
	}

	internal virtual RadioButton rdoCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoCost = value;
		}
	}

	internal virtual RadioButton rdoRetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoRetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoRetail = value;
		}
	}

	internal virtual CheckBox chkShowAssemblyQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowAssemblyQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowAssemblyQty = value;
		}
	}

	internal virtual GroupBox grpHeaderHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpHeaderHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpHeaderHeight = value;
		}
	}

	internal virtual Button btnResetHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnResetHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnResetHeight_Click;
			if (_btnResetHeight != null)
			{
				_btnResetHeight.Click -= value2;
			}
			_btnResetHeight = value;
			if (_btnResetHeight != null)
			{
				_btnResetHeight.Click += value2;
			}
		}
	}

	internal virtual Button BtnSetHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnSetHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnSetHeight_Click;
			if (_BtnSetHeight != null)
			{
				_BtnSetHeight.Click -= value2;
			}
			_BtnSetHeight = value;
			if (_BtnSetHeight != null)
			{
				_BtnSetHeight.Click += value2;
			}
		}
	}

	internal virtual TextBox txtHeaderHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHeaderHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtHeaderHeight_TextChanged;
			if (_txtHeaderHeight != null)
			{
				_txtHeaderHeight.TextChanged -= value2;
			}
			_txtHeaderHeight = value;
			if (_txtHeaderHeight != null)
			{
				_txtHeaderHeight.TextChanged += value2;
			}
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

	public rptSalesAndStock()
	{
		base.Activated += rptSalesAndStock_Activated;
		base.Load += rptSalesAndStock_Load;
		base.KeyDown += rptSalesAndStock_Keydown;
		base.Resize += rptSalesAndStock_Resize;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
		strSalePersonIDs = string.Empty;
		intFirst = 0;
		blnSummary = false;
		SelectedColumn = 0;
		RowIndex = "";
		chkShopName = false;
		chkSummary = false;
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
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnSummary = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.rdoCost = new System.Windows.Forms.RadioButton();
		this.rdoRetail = new System.Windows.Forms.RadioButton();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkShowAssemblyQty = new System.Windows.Forms.CheckBox();
		this.chkIncludeInTransit = new System.Windows.Forms.CheckBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbView = new System.Windows.Forms.ComboBox();
		this.chkClosing = new System.Windows.Forms.CheckBox();
		this.cmbViewOption = new System.Windows.Forms.ComboBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grpHeaderHeight = new System.Windows.Forms.GroupBox();
		this.btnResetHeight = new System.Windows.Forms.Button();
		this.BtnSetHeight = new System.Windows.Forms.Button();
		this.txtHeaderHeight = new System.Windows.Forms.TextBox();
		this.btnShowShopName = new System.Windows.Forms.Button();
		this.btnGridFormat = new System.Windows.Forms.Button();
		this.lblValueWidth = new System.Windows.Forms.Label();
		this.lblQtyWidth = new System.Windows.Forms.Label();
		this.txtValueWidth = new System.Windows.Forms.TextBox();
		this.txtQtyWidth = new System.Windows.Forms.TextBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.chkPrdDetail = new System.Windows.Forms.CheckBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkClosingValue = new System.Windows.Forms.CheckBox();
		this.chkClosingQty = new System.Windows.Forms.CheckBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkSalesValue = new System.Windows.Forms.CheckBox();
		this.chkSalesQty = new System.Windows.Forms.CheckBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.chkOptimize = new System.Windows.Forms.CheckBox();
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
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpHeaderHeight.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout.LayoutString = "<GridEXLayoutData><FormatStyles Collection=\"true\" ElementName=\"Style\"><Style0 ID=\"FS\"><ForeColor>Red</ForeColor><Key>FS</Key></Style0></FormatStyles></GridEXLayoutData>";
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		System.Drawing.Point location = new System.Drawing.Point(5, 96);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		System.Drawing.Size size = new System.Drawing.Size(999, 395);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 9;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPgCriteria.Controls.Add(this.btnSummary);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 503);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.btnSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnSummary;
		location = new System.Drawing.Point(776, 452);
		button.Location = location;
		this.btnSummary.Name = "btnSummary";
		System.Windows.Forms.Button button2 = this.btnSummary;
		size = new System.Drawing.Size(232, 29);
		button2.Size = size;
		this.btnSummary.TabIndex = 13;
		this.btnSummary.Text = "Summary >>>>";
		this.btnSummary.UseVisualStyleBackColor = true;
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 422);
		button3.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button4 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 29);
		button4.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.chkProductGroup);
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 410);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(6, 382);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 10;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 8);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 358);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.rdoCost);
		this.GroupBox3.Controls.Add(this.rdoRetail);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(767, 64);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.rdoCost.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoCost;
		location = new System.Drawing.Point(604, 25);
		radioButton.Location = location;
		this.rdoCost.Name = "rdoCost";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoCost;
		size = new System.Drawing.Size(59, 17);
		radioButton2.Size = size;
		this.rdoCost.TabIndex = 2;
		this.rdoCost.Text = "At Cost";
		this.rdoCost.UseVisualStyleBackColor = true;
		this.rdoRetail.AutoSize = true;
		this.rdoRetail.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoRetail;
		location = new System.Drawing.Point(462, 25);
		radioButton3.Location = location;
		this.rdoRetail.Name = "rdoRetail";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoRetail;
		size = new System.Drawing.Size(65, 17);
		radioButton4.Size = size;
		this.rdoRetail.TabIndex = 1;
		this.rdoRetail.TabStop = true;
		this.rdoRetail.Text = "At Retail";
		this.rdoRetail.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(248, 43);
		groupBox6.Size = size;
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
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		System.DateTime value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker3.Value = value;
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
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker4.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker5.Size = size;
		this.dtpFromDate.TabIndex = 0;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFromDate;
		value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker6.Value = value;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.chkShowAssemblyQty);
		this.GroupBox1.Controls.Add(this.chkIncludeInTransit);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.cmbView);
		this.GroupBox1.Controls.Add(this.chkClosing);
		this.GroupBox1.Controls.Add(this.cmbViewOption);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(5, 64);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(767, 436);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.chkShowAssemblyQty.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkShowAssemblyQty;
		location = new System.Drawing.Point(604, 399);
		checkBox3.Location = location;
		this.chkShowAssemblyQty.Name = "chkShowAssemblyQty";
		System.Windows.Forms.CheckBox checkBox4 = this.chkShowAssemblyQty;
		size = new System.Drawing.Size(142, 17);
		checkBox4.Size = size;
		this.chkShowAssemblyQty.TabIndex = 14;
		this.chkShowAssemblyQty.Text = "Show Assembly Quantity";
		this.chkShowAssemblyQty.UseVisualStyleBackColor = true;
		this.chkIncludeInTransit.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkIncludeInTransit;
		location = new System.Drawing.Point(604, 378);
		checkBox5.Location = location;
		this.chkIncludeInTransit.Name = "chkIncludeInTransit";
		System.Windows.Forms.CheckBox checkBox6 = this.chkIncludeInTransit;
		size = new System.Drawing.Size(105, 17);
		checkBox6.Size = size;
		this.chkIncludeInTransit.TabIndex = 13;
		this.chkIncludeInTransit.Text = "Include InTransit";
		this.chkIncludeInTransit.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(130, 371);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(30, 13);
		label4.Size = size;
		this.Label4.TabIndex = 12;
		this.Label4.Text = "View";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(354, 370);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(45, 13);
		label6.Size = size;
		this.Label3.TabIndex = 11;
		this.Label3.Text = "Sum On";
		this.cmbView.AccessibleDescription = "Text";
		this.cmbView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbView.FormattingEnabled = true;
		this.cmbView.Items.AddRange(new object[3] { "Complete Data", "Delete Empty Rows", "Show Empty Rows" });
		System.Windows.Forms.ComboBox comboBox = this.cmbView;
		location = new System.Drawing.Point(199, 366);
		comboBox.Location = location;
		this.cmbView.Name = "cmbView";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbView;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.cmbView.TabIndex = 10;
		this.chkClosing.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkClosing;
		location = new System.Drawing.Point(604, 355);
		checkBox7.Location = location;
		this.chkClosing.Name = "chkClosing";
		System.Windows.Forms.CheckBox checkBox8 = this.chkClosing;
		size = new System.Drawing.Size(84, 17);
		checkBox8.Size = size;
		this.chkClosing.TabIndex = 9;
		this.chkClosing.Text = "Show Stock";
		this.chkClosing.UseVisualStyleBackColor = true;
		this.cmbViewOption.AccessibleDescription = "Text";
		this.cmbViewOption.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbViewOption.FormattingEnabled = true;
		this.cmbViewOption.Items.AddRange(new object[2] { "Don't Sum", "Product No." });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbViewOption;
		location = new System.Drawing.Point(418, 368);
		comboBox3.Location = location;
		this.cmbViewOption.Name = "cmbViewOption";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbViewOption;
		size = new System.Drawing.Size(121, 21);
		comboBox4.Size = size;
		this.cmbViewOption.TabIndex = 7;
		this.ctrlProductSelection.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = false;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 329);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grpHeaderHeight);
		this.GroupBox2.Controls.Add(this.btnShowShopName);
		this.GroupBox2.Controls.Add(this.btnGridFormat);
		this.GroupBox2.Controls.Add(this.lblValueWidth);
		this.GroupBox2.Controls.Add(this.lblQtyWidth);
		this.GroupBox2.Controls.Add(this.txtValueWidth);
		this.GroupBox2.Controls.Add(this.txtQtyWidth);
		this.GroupBox2.Controls.Add(this.Button1);
		this.GroupBox2.Controls.Add(this.GroupBox7);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.GroupBox8);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 497);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grpHeaderHeight.Controls.Add(this.btnResetHeight);
		this.grpHeaderHeight.Controls.Add(this.BtnSetHeight);
		this.grpHeaderHeight.Controls.Add(this.txtHeaderHeight);
		System.Windows.Forms.GroupBox groupBox11 = this.grpHeaderHeight;
		location = new System.Drawing.Point(467, 13);
		groupBox11.Location = location;
		this.grpHeaderHeight.Name = "grpHeaderHeight";
		System.Windows.Forms.GroupBox groupBox12 = this.grpHeaderHeight;
		size = new System.Drawing.Size(142, 45);
		groupBox12.Size = size;
		this.grpHeaderHeight.TabIndex = 19;
		this.grpHeaderHeight.TabStop = false;
		this.grpHeaderHeight.Text = "Set Header Height";
		System.Windows.Forms.Button button5 = this.btnResetHeight;
		location = new System.Drawing.Point(93, 19);
		button5.Location = location;
		this.btnResetHeight.Name = "btnResetHeight";
		System.Windows.Forms.Button button6 = this.btnResetHeight;
		size = new System.Drawing.Size(43, 20);
		button6.Size = size;
		this.btnResetHeight.TabIndex = 2;
		this.btnResetHeight.Text = "Reset";
		this.btnResetHeight.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button btnSetHeight = this.BtnSetHeight;
		location = new System.Drawing.Point(48, 19);
		btnSetHeight.Location = location;
		this.BtnSetHeight.Name = "BtnSetHeight";
		System.Windows.Forms.Button btnSetHeight2 = this.BtnSetHeight;
		size = new System.Drawing.Size(41, 20);
		btnSetHeight2.Size = size;
		this.BtnSetHeight.TabIndex = 1;
		this.BtnSetHeight.Text = "Set";
		this.BtnSetHeight.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtHeaderHeight;
		location = new System.Drawing.Point(6, 19);
		textBox.Location = location;
		this.txtHeaderHeight.MaxLength = 1;
		this.txtHeaderHeight.Name = "txtHeaderHeight";
		System.Windows.Forms.TextBox textBox2 = this.txtHeaderHeight;
		size = new System.Drawing.Size(36, 20);
		textBox2.Size = size;
		this.txtHeaderHeight.TabIndex = 0;
		this.btnShowShopName.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnShowShopName;
		location = new System.Drawing.Point(898, 34);
		button7.Location = location;
		this.btnShowShopName.Name = "btnShowShopName";
		System.Windows.Forms.Button button8 = this.btnShowShopName;
		size = new System.Drawing.Size(105, 23);
		button8.Size = size;
		this.btnShowShopName.TabIndex = 17;
		this.btnShowShopName.Text = "Show Shop Name";
		this.btnShowShopName.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnGridFormat;
		location = new System.Drawing.Point(777, 33);
		button9.Location = location;
		this.btnGridFormat.Name = "btnGridFormat";
		System.Windows.Forms.Button button10 = this.btnGridFormat;
		size = new System.Drawing.Size(115, 23);
		button10.Size = size;
		this.btnGridFormat.TabIndex = 16;
		this.btnGridFormat.Text = "Highlight Data";
		this.btnGridFormat.UseVisualStyleBackColor = true;
		this.lblValueWidth.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblValueWidth;
		location = new System.Drawing.Point(697, 13);
		label7.Location = location;
		this.lblValueWidth.Name = "lblValueWidth";
		System.Windows.Forms.Label label8 = this.lblValueWidth;
		size = new System.Drawing.Size(45, 13);
		label8.Size = size;
		this.lblValueWidth.TabIndex = 15;
		this.lblValueWidth.Text = "Sum On";
		this.lblQtyWidth.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblQtyWidth;
		location = new System.Drawing.Point(620, 13);
		label9.Location = location;
		this.lblQtyWidth.Name = "lblQtyWidth";
		System.Windows.Forms.Label label10 = this.lblQtyWidth;
		size = new System.Drawing.Size(45, 13);
		label10.Size = size;
		this.lblQtyWidth.TabIndex = 14;
		this.lblQtyWidth.Text = "Sum On";
		System.Windows.Forms.TextBox textBox3 = this.txtValueWidth;
		location = new System.Drawing.Point(700, 32);
		textBox3.Location = location;
		this.txtValueWidth.Name = "txtValueWidth";
		System.Windows.Forms.TextBox textBox4 = this.txtValueWidth;
		size = new System.Drawing.Size(71, 20);
		textBox4.Size = size;
		this.txtValueWidth.TabIndex = 13;
		System.Windows.Forms.TextBox textBox5 = this.txtQtyWidth;
		location = new System.Drawing.Point(623, 32);
		textBox5.Location = location;
		this.txtQtyWidth.Name = "txtQtyWidth";
		System.Windows.Forms.TextBox textBox6 = this.txtQtyWidth;
		size = new System.Drawing.Size(71, 20);
		textBox6.Size = size;
		this.txtQtyWidth.TabIndex = 12;
		System.Windows.Forms.Button button11 = this.Button1;
		location = new System.Drawing.Point(853, 19);
		button11.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button12 = this.Button1;
		size = new System.Drawing.Size(75, 23);
		button12.Size = size;
		this.Button1.TabIndex = 11;
		this.Button1.Text = "Button1";
		this.Button1.UseVisualStyleBackColor = true;
		this.Button1.Visible = false;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.chkPrdDetail);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox7;
		location = new System.Drawing.Point(340, 13);
		groupBox13.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox7;
		size = new System.Drawing.Size(117, 45);
		groupBox14.Size = size;
		this.GroupBox7.TabIndex = 10;
		this.GroupBox7.TabStop = false;
		this.chkPrdDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkPrdDetail;
		location = new System.Drawing.Point(18, 20);
		checkBox9.Location = location;
		this.chkPrdDetail.Name = "chkPrdDetail";
		System.Windows.Forms.CheckBox checkBox10 = this.chkPrdDetail;
		size = new System.Drawing.Size(93, 17);
		checkBox10.Size = size;
		this.chkPrdDetail.TabIndex = 0;
		this.chkPrdDetail.Text = "Product Detail";
		this.chkPrdDetail.UseVisualStyleBackColor = true;
		this.GroupBox8.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox8.Controls.Add(this.GroupBox6);
		this.GroupBox8.Controls.Add(this.GroupBox5);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox8;
		location = new System.Drawing.Point(6, 13);
		groupBox15.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox8;
		size = new System.Drawing.Size(318, 67);
		groupBox16.Size = size;
		this.GroupBox8.TabIndex = 0;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Options To View";
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.chkClosingValue);
		this.GroupBox6.Controls.Add(this.chkClosingQty);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox6;
		location = new System.Drawing.Point(164, 19);
		groupBox17.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox6;
		size = new System.Drawing.Size(149, 45);
		groupBox18.Size = size;
		this.GroupBox6.TabIndex = 3;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Closing";
		this.chkClosingValue.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkClosingValue;
		location = new System.Drawing.Point(88, 19);
		checkBox11.Location = location;
		this.chkClosingValue.Name = "chkClosingValue";
		System.Windows.Forms.CheckBox checkBox12 = this.chkClosingValue;
		size = new System.Drawing.Size(53, 17);
		checkBox12.Size = size;
		this.chkClosingValue.TabIndex = 1;
		this.chkClosingValue.Text = "Value";
		this.chkClosingValue.UseVisualStyleBackColor = true;
		this.chkClosingQty.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkClosingQty;
		location = new System.Drawing.Point(9, 20);
		checkBox13.Location = location;
		this.chkClosingQty.Name = "chkClosingQty";
		System.Windows.Forms.CheckBox checkBox14 = this.chkClosingQty;
		size = new System.Drawing.Size(65, 17);
		checkBox14.Size = size;
		this.chkClosingQty.TabIndex = 0;
		this.chkClosingQty.Text = "Quantity";
		this.chkClosingQty.UseVisualStyleBackColor = true;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.chkSalesValue);
		this.GroupBox5.Controls.Add(this.chkSalesQty);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox5;
		location = new System.Drawing.Point(6, 19);
		groupBox19.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox5;
		size = new System.Drawing.Size(152, 45);
		groupBox20.Size = size;
		this.GroupBox5.TabIndex = 2;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Sales";
		this.chkSalesValue.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkSalesValue;
		location = new System.Drawing.Point(89, 19);
		checkBox15.Location = location;
		this.chkSalesValue.Name = "chkSalesValue";
		System.Windows.Forms.CheckBox checkBox16 = this.chkSalesValue;
		size = new System.Drawing.Size(53, 17);
		checkBox16.Size = size;
		this.chkSalesValue.TabIndex = 1;
		this.chkSalesValue.Text = "Value";
		this.chkSalesValue.UseVisualStyleBackColor = true;
		this.chkSalesQty.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkSalesQty;
		location = new System.Drawing.Point(7, 20);
		checkBox17.Location = location;
		this.chkSalesQty.Name = "chkSalesQty";
		System.Windows.Forms.CheckBox checkBox18 = this.chkSalesQty;
		size = new System.Drawing.Size(65, 17);
		checkBox18.Size = size;
		this.chkSalesQty.TabIndex = 0;
		this.chkSalesQty.Text = "Quantity";
		this.chkSalesQty.UseVisualStyleBackColor = true;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(340, 62);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(665, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.Panel1.Controls.Add(this.chkOptimize);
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 557);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 14;
		this.chkOptimize.AutoSize = true;
		this.chkOptimize.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox19 = this.chkOptimize;
		location = new System.Drawing.Point(826, 17);
		checkBox19.Location = location;
		this.chkOptimize.Name = "chkOptimize";
		System.Windows.Forms.CheckBox checkBox20 = this.chkOptimize;
		size = new System.Drawing.Size(115, 17);
		checkBox20.Size = size;
		this.chkOptimize.TabIndex = 19;
		this.chkOptimize.Text = "Optimize Query";
		this.chkOptimize.UseVisualStyleBackColor = true;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button13 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button13.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button14 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button15.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button16 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button17.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button18 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button21 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button21.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button22 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button23.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button24 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button25.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button26 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button27.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button28 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button29.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button30 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button31.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button32 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabCategoryWiseSalesReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(-3, 27);
		tabCategoryWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport2 = this.TabCategoryWiseSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabCategoryWiseSalesReport2.Margin = margin;
		this.TabCategoryWiseSalesReport.Name = "TabCategoryWiseSalesReport";
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport3 = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport3.Padding = location;
		this.TabCategoryWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport4 = this.TabCategoryWiseSalesReport;
		size = new System.Drawing.Size(1028, 529);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 13;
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
		this.Label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(3, 0);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(480, 24);
		label12.Size = size;
		this.Label2.TabIndex = 15;
		this.Label2.Text = "C-22 Sales And Stock Report";
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1025, 24);
		panel5.Size = size;
		this.Panel2.TabIndex = 16;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(783, 29);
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
		size = new System.Drawing.Size(237, 21);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 13;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.Name = "rptSalesAndStock";
		this.Text = "C-22 Sales And Stock Report";
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpHeaderHeight.ResumeLayout(false);
		this.grpHeaderHeight.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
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
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			lstShopInfo.ConfigureControl();
			ModUtlGlobalFunctions.proEnableShops(lstShopInfo);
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
				grdAllRecords.RootTable.HeaderLines = 2;
				int num = ((!chkClosing.Checked) ? 3 : 5);
				int num2 = ((Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0) ? 5 : ((Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Product No.", TextCompare: false) != 0) ? 1 : 2));
				if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns["Price"].FormatString = "n";
				}
				int num3 = num2;
				int num4 = intColCount - 1;
				int num5 = num3;
				while (true)
				{
					int num6 = num5;
					int num7 = num4;
					if (num6 > num7)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num5].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[num5].TextAlignment = TextAlignment.Far;
					num5++;
				}
				if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[5].Visible = false;
				}
				else if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Product No.", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[2].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[1].Visible = false;
				}
				int num8 = num2;
				int num9 = intColCount - 1;
				num5 = num8;
				while (true)
				{
					int num10 = num5;
					int num7 = num9;
					if (num10 > num7)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num5].TotalFormatString = "";
					num5++;
				}
				if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0) & (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0))
				{
					grdAllRecords.RootTable.Columns[1].Visible = chkPrdDetail.Checked;
				}
				if (chkClosing.Checked)
				{
					int num11 = 4;
				}
				else
				{
					int num11 = 2;
				}
				int num12 = num2 + 1;
				int num13 = intColCount - num;
				num5 = num12;
				while (true)
				{
					int num14 = num5;
					int num7 = num13;
					if (num14 > num7)
					{
						break;
					}
					if (!chkClosing.Checked)
					{
						grdAllRecords.RootTable.Columns[num5].CellStyle.BackColor = Color.DarkGray;
						num5++;
						grdAllRecords.RootTable.Columns[num5].CellStyle.BackColor = Color.DarkGray;
						num5 += 2;
					}
					else if (mobjControlList["Show_Only_Stock"] != null)
					{
						grdAllRecords.RootTable.Columns[num5].CellStyle.BackColor = Color.DarkGray;
						num5++;
						grdAllRecords.RootTable.Columns[num5].CellStyle.BackColor = Color.DarkGray;
						num5 += 2;
					}
					else
					{
						grdAllRecords.RootTable.Columns[num5].CellStyle.BackColor = Color.DarkGray;
						num5++;
						grdAllRecords.RootTable.Columns[num5].CellStyle.BackColor = Color.DarkGray;
						num5++;
						grdAllRecords.RootTable.Columns[num5].CellStyle.BackColor = Color.DarkGray;
						num5++;
						grdAllRecords.RootTable.Columns[num5].CellStyle.BackColor = Color.DarkGray;
						num5 += 4;
					}
					num5++;
				}
				grdAllRecords.AllowDelete = InheritableBoolean.True;
				if (grdAllRecords.RecordCount > 0)
				{
					grdAllRecords.Row = 0;
				}
				if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0)
				{
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[2].Visible = false;
						grdAllRecords.RootTable.Columns[3].Visible = false;
					}
					else
					{
						grdAllRecords.RootTable.Columns[1].Visible = chkPrdDetail.Checked;
						grdAllRecords.RootTable.Columns[2].Visible = chkPrdDetail.Checked;
						grdAllRecords.RootTable.Columns[3].Visible = chkPrdDetail.Checked;
					}
				}
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num15 = array.Length - 1;
					int num16 = 0;
					while (true)
					{
						int num17 = num16;
						int num7 = num15;
						if (num17 <= num7)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num16].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup);
							grdAllRecords.RootTable.Columns[array[num16].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num16++;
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
				if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0)
				{
					num2 = 6;
				}
				else
				{
					num2 = 2;
				}
				num2 = grdAllRecords.RootTable.Columns["Product_Item_ID"].Index + 1;
				if (blnSummary)
				{
					grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
					grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
					grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
					grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
					grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
					grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
					grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
					grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
					grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				}
				else
				{
					if (grdAllRecords.RootTable.Columns.Count >= intColCount)
					{
						int num18 = num2 + 1;
						int num19 = intColCount - 1;
						num5 = num18;
						while (true)
						{
							int num20 = num5;
							int num7 = num19;
							if (num20 > num7)
							{
								break;
							}
							grdAllRecords.RootTable.Columns[num5].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
							grdAllRecords.RootTable.Columns[num5].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "-###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
							num5 += 2;
						}
					}
					if (grdAllRecords.RootTable.Columns.Count >= intColCount)
					{
						int num21 = num2;
						int num22 = intColCount - 1;
						num5 = num21;
						while (true)
						{
							int num23 = num5;
							int num7 = num22;
							if (num23 > num7)
							{
								break;
							}
							grdAllRecords.RootTable.Columns[num5].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "-###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
							grdAllRecords.RootTable.Columns[num5].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "-###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
							num5 += 2;
						}
					}
					if (grdAllRecords.RootTable.Columns.Count >= intColCount && Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns["Price"].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
					}
				}
				grdAllRecords.RootTable.Columns["Product_item_id"].FormatString = "";
				if (mobjControlList["Show_only_stock"] == null)
				{
					grdAllRecords.RootTable.Columns["Total Sales Value"].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns["Total Sales Qty"].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns["Total Sales Value"].CellStyle.BackColor = Color.YellowGreen;
					grdAllRecords.RootTable.Columns["Total Sales Qty"].CellStyle.BackColor = Color.YellowGreen;
				}
				if (chkClosing.Checked)
				{
					grdAllRecords.RootTable.Columns["Total Stock Value"].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns["Total Stock Qty"].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns["Total Stock Value"].CellStyle.BackColor = Color.Yellow;
					grdAllRecords.RootTable.Columns["Total Stock Qty"].CellStyle.BackColor = Color.Yellow;
				}
				grdAllRecords.RootTable.Columns["Price"].Caption = "R Price";
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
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
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"), "1", TextCompare: false) == 0)
			{
				grpShopInfo.Visible = false;
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
			else
			{
				grpShopInfo.Visible = true;
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) != 0)
			{
				cmbViewOption.Items.Add("Size");
				cmbViewOption.Items.Add("Color");
			}
			cmbViewOption.SelectedIndex = 0;
			cmbView.SelectedIndex = 0;
			rdoRetail.Checked = true;
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				rdoCost.Enabled = false;
				rdoRetail.Checked = true;
			}
			chkOptimize.Checked = true;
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
			if (mobjControlList["chkShowAssemblyQty"] == null)
			{
				chkShowAssemblyQty.Visible = false;
			}
			else
			{
				chkShowAssemblyQty.Visible = true;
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
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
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

	private DataTable CreateShops()
	{
		DataTable dataTable = new DataTable();
		if (dataTable.Columns.Count <= 0)
		{
			DataColumn column = new DataColumn("ShopID", typeof(int));
			dataTable.Columns.Add(column);
			DataColumn column2 = new DataColumn("ShopCode", typeof(string));
			dataTable.Columns.Add(column2);
			DataColumn column3 = new DataColumn("ShopName", typeof(string));
			dataTable.Columns.Add(column3);
		}
		UniqueConstraint constraint = new UniqueConstraint("ShopCode", dataTable.Columns["ShopCode"], isPrimaryKey: true);
		dataTable.Constraints.Add(constraint);
		foreach (object selectedItem in lstShopInfo.ListItem.SelectedItems)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
			DataRow dataRow = dataTable.NewRow();
			DataRowView dataRowView = (DataRowView)objectValue;
			dataRow["ShopID"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop ID"]);
			dataRow["ShopName"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop"]);
			dataRow["ShopCode"] = RuntimeHelpers.GetObjectValue(dataRowView[0]);
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private void ShowResult()
	{
		checked
		{
			try
			{
				RowIndex = "";
				blnSummary = false;
				StringBuilder stringBuilder = new StringBuilder();
				string text = "";
				DALReports dALReports = new DALReports();
				if (!IsValidate())
				{
					return;
				}
				Cursor = Cursors.WaitCursor;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				txtQtyWidth.Text = "";
				txtValueWidth.Text = "";
				if (mobjControlList["Show_Only_Stock"] == null)
				{
					chkSalesQty.Checked = true;
					chkSalesValue.Checked = true;
				}
				chkClosingQty.Checked = chkClosing.Checked;
				chkClosingValue.Checked = chkClosing.Checked;
				chkClosingQty.Enabled = chkClosing.Checked;
				chkClosingValue.Enabled = chkClosing.Checked;
				if (chkProductGroup.Checked)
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
				Application.DoEvents();
				Application.DoEvents();
				text = ((!((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0) | (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Product No.", TextCompare: false) == 0))) ? "Select case when isassortmentenabled=1 then Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else Product_number end AS Code, " : "SELECT  Product_number AS Code, ");
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				bool flag = true;
				flag = (chkShowAssemblyQty.Checked ? true : false);
				text = (flag ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(text + "  item_name [Item Name], tblDefCombinitions.field_code Comb,  tblDefSizes.field_code [Size], ", " SUM(ISNULL(SalesQty, 0)) AS Sales,  SUM(ISNULL(SalesAmount, 0) - "), Interaction.IIf(rdoCost.Checked, 0, "(ISNULL(Discount,0) + ISNULL(Mem_Discount,0) + ISNULL(mark_discount,0) - ISNULL(adjustment_amount,0))")), ") as SaleValue, tblDefProductPrice.product_price Price, Shop_code as shop_name, Shop_ID, tblProductItem.Product_Item_ID   "), " FROM  dbo.tblDefProducts INNER JOIN   dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN  "), " dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  "), " dbo.tblDefLineItems ON dbo.tblDefProducts.line_item_id = dbo.tblDefLineItems.line_item_id INNER JOIN  "), " dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN "), " dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id "), " left outer JOIN  (SELECT tblDefShops.Shop_ID, '[' + tblDefShops.shop_code + ']   ' + tblDefShops.Shop_Name as Shop_Name,tblDefShops.shop_code, dbo.tblSalesLineItems.Product_Item_ID, Isnull(Asmbly.Quantity,1) * ISNULL(dbo.tblSalesLineItems.qty, 0) AS SalesQty,  "), " dbo.tblSalesLineItems.qty * "), Interaction.IIf(rdoRetail.Checked, "dbo.tblSalesLineItems.Unit_price", "tblsaleslineitems.avg_Cost")), " AS SalesAmount, ISNULL(dbo.tblSalesLineItems.product_discount_amount, 0)  "), " * ISNULL(dbo.tblSalesLineItems.qty, 0) AS Discount,   "), " case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0) AS Mem_Discount, ISNULL(dbo.tblSalesLineItems.product_mkt_Discount, 0) AS mark_discount,  "), " ISNULL(dbo.tblSalesLineItems.product_adj_Discount, 0) AS adjustment_amount "), " FROM          dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND  "), " dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id inner join tbldefshops on tblsales.shop_id = tbldefshops.shop_id "), " left outer join (select Product_item_id_Assembly, sum(Quantity) as Quantity from tbldefproductassembly group by Product_item_id_Assembly) Asmbly on Asmbly.Product_item_id_Assembly = tblSalesLineItems.Product_Item_ID "), " WHERE     (dbo.tblSales.sale_date between '"), dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00")), "' AND '"), dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59")), "') "), " "), Interaction.IIf(Operators.CompareString(lstShopInfo.SelectedIDs, "", TextCompare: false) == 0, "", "  AND tblSales.shop_id IN (" + lstShopInfo.SelectedIDs + ") ")), " ) S ON   "), " dbo.tblProductItem.Product_Item_ID = S.Product_Item_ID ")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(text + "  item_name [Item Name], tblDefCombinitions.field_code Comb,  tblDefSizes.field_code [Size], ", " SUM(ISNULL(SalesQty, 0)) AS Sales,  SUM(ISNULL(SalesAmount, 0) - "), Interaction.IIf(rdoCost.Checked, 0, "(ISNULL(Discount,0) + ISNULL(Mem_Discount,0) + ISNULL(mark_discount,0) - ISNULL(adjustment_amount,0))")), ") as SaleValue, tblDefProductPrice.product_price Price, Shop_code as shop_name, Shop_ID, tblProductItem.Product_Item_ID  "), " FROM  dbo.tblDefProducts INNER JOIN   dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN  "), " dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  "), " dbo.tblDefLineItems ON dbo.tblDefProducts.line_item_id = dbo.tblDefLineItems.line_item_id INNER JOIN  "), " dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN "), " dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id "), " left outer JOIN   (SELECT tblDefShops.Shop_ID, '[' + tblDefShops.shop_code + ']   ' + tblDefShops.Shop_Name as Shop_Name,tblDefShops.shop_code, dbo.tblSalesLineItems.Product_Item_ID, ISNULL(dbo.tblSalesLineItems.qty, 0) AS SalesQty,  "), " dbo.tblSalesLineItems.qty * "), Interaction.IIf(rdoRetail.Checked, "dbo.tblSalesLineItems.Unit_price", "tblsaleslineitems.avg_Cost")), " AS SalesAmount, ISNULL(dbo.tblSalesLineItems.product_discount_amount, 0)  "), " * ISNULL(dbo.tblSalesLineItems.qty, 0) AS Discount,   "), " case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0) AS Mem_Discount, ISNULL(dbo.tblSalesLineItems.product_mkt_Discount, 0) AS mark_discount,  "), " ISNULL(dbo.tblSalesLineItems.product_adj_Discount, 0) AS adjustment_amount "), " FROM          dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND  "), " dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id inner join tbldefshops on tblsales.shop_id = tbldefshops.shop_id "), " WHERE     (dbo.tblSales.sale_date between '"), dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00")), "' AND '"), dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59")), "') "), " "), Interaction.IIf(Operators.CompareString(lstShopInfo.SelectedIDs, "", TextCompare: false) == 0, "", "  AND tblSales.shop_id IN (" + lstShopInfo.SelectedIDs + ") ")), " )  S ON   "), " dbo.tblProductItem.Product_Item_ID = S.Product_Item_ID ")));
				Application.DoEvents();
				text += $"Where {ctrlProductSelection.WhereString} ";
				text += " and tblDefProductPrice.End_DAte is null ";
				text += " GROUP BY Product_number, item_name, tblDefSizes.field_code, tblDefCombinitions.field_code, tblDefProductPrice.product_price, Shop_code, shop_id, tblProductItem.Product_Item_ID ,isassortmentenabled";
				Application.DoEvents();
				if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Color", TextCompare: false) == 0)
				{
					text += " order by tblDefCombinitions.field_code, tblProductItem.Product_Item_ID, Shop_ID";
				}
				else if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0)
				{
					text += " order by tblProductItem.Product_Item_ID, Shop_ID";
				}
				else if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Product No.", TextCompare: false) == 0)
				{
					text += " order by Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code, tblProductItem.Product_Item_ID, Shop_ID";
				}
				else if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Size", TextCompare: false) == 0)
				{
					text += " order by tblDefSizes.field_code, tblProductItem.Product_Item_ID, Shop_ID";
				}
				if (dataTable.Rows.Count > 0)
				{
					dataTable.Rows.Clear();
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				if (chkOptimize.Checked)
				{
					text += " option (force order) ";
				}
				dataTable = dALReports.GetDataTable(text);
				MyProject.Forms.MDIParent1.mdiProgressBar.Minimum = 0;
				text = "";
				DataSet dataSet = new DataSet();
				dataSet.Tables.Add(dataTable);
				DataTable dataTable3 = new DataTable();
				if (dataTable.Rows.Count > 0)
				{
					Application.DoEvents();
					if (chkClosing.Checked)
					{
						string text2 = "";
						if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Color", TextCompare: false) == 0)
						{
							text2 = "Color";
						}
						else if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0)
						{
							text2 = "All";
						}
						else if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Product No.", TextCompare: false) == 0)
						{
							text2 = "Product";
						}
						else if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Size", TextCompare: false) == 0)
						{
							text2 = "Size";
						}
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Exec SP_Get_ItemClosingBalance_MultipleShops '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd"), " 23:59:59', '"), lstShopInfo.SelectedIDs), "',"), Conversions.ToString(lstShopInfo.ListItem.SelectedItems.Count)), ", '"), text2), "', '"), Interaction.IIf(rdoCost.Checked, "True", "False")), "'"));
						if (dataTable3.Rows.Count > 0)
						{
							dataTable3.Rows.Clear();
						}
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						dataTable3 = dALReports.GetDataTable(text);
						if (chkIncludeInTransit.Checked)
						{
							dataTable3 = Include_InTransit(dataTable3);
						}
						dataSet.Tables.Add(dataTable3);
						DataRelation relation = new DataRelation("MyRelation", dataTable.Columns["Product_Item_ID"], dataTable3.Columns["Product_Item_ID"], createConstraints: false);
						dataSet.Relations.Add(relation);
					}
					int num = lstShopInfo.ListItem.SelectedItems.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						Application.DoEvents();
						if (mobjControlList["Show_only_Stock"] == null)
						{
							DataColumn dataColumn = new DataColumn();
							dataColumn.DataType = typeof(double);
							DataColumn dataColumn2 = new DataColumn();
							dataColumn2.DataType = typeof(double);
							Application.DoEvents();
							if (!dataTable.Columns.Contains(((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-Qty"))
							{
								dataColumn.ColumnName = ((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-Qty";
								dataTable.Columns.Add(dataColumn);
							}
							Application.DoEvents();
							if (!dataTable.Columns.Contains(((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-Val"))
							{
								dataColumn2.ColumnName = ((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-Val";
								dataTable.Columns.Add(dataColumn2);
							}
						}
						if (chkClosing.Checked)
						{
							Application.DoEvents();
							DataColumn dataColumn3 = new DataColumn();
							dataColumn3.DataType = typeof(double);
							DataColumn dataColumn4 = new DataColumn();
							dataColumn4.DataType = typeof(double);
							if (!dataTable.Columns.Contains(((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-ST Qty"))
							{
								Application.DoEvents();
								dataColumn3.ColumnName = ((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-ST Qty";
								dataTable.Columns.Add(dataColumn3);
							}
							if (!dataTable.Columns.Contains(((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-ST Val"))
							{
								Application.DoEvents();
								dataColumn4.ColumnName = ((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-ST Val";
								dataTable.Columns.Add(dataColumn4);
							}
						}
						num2++;
					}
					string text3 = "";
					string left = "";
					string left2 = "";
					string left3 = "";
					string left4 = "";
					DataColumn dataColumn5 = new DataColumn();
					DataColumn dataColumn6 = new DataColumn();
					DataColumn dataColumn7 = new DataColumn();
					DataColumn dataColumn8 = new DataColumn();
					if (mobjControlList["Show_Only_Stock"] == null)
					{
						dataColumn5.DataType = typeof(double);
						dataColumn6.DataType = typeof(double);
					}
					dataColumn7.DataType = typeof(double);
					dataColumn8.DataType = typeof(double);
					if (mobjControlList["Show_Only_Stock"] == null)
					{
						dataColumn5.ColumnName = "Total Sales Value";
						dataColumn6.ColumnName = "Total Sales Qty";
					}
					Application.DoEvents();
					if (mobjControlList["Show_Only_Stock"] == null)
					{
						if (!dataTable.Columns.Contains("Total Sales Qty"))
						{
							dataTable.Columns.Add(dataColumn6);
						}
						Application.DoEvents();
						if (!dataTable.Columns.Contains("Total Sales Value"))
						{
							dataTable.Columns.Add(dataColumn5);
						}
					}
					if (chkClosing.Checked)
					{
						Application.DoEvents();
						dataColumn7.ColumnName = "Total Stock Value";
						dataColumn8.ColumnName = "Total Stock Qty";
						if (!dataTable.Columns.Contains("Total Stock Qty"))
						{
							dataTable.Columns.Add(dataColumn8);
						}
						if (!dataTable.Columns.Contains("Total Stock Value"))
						{
							dataTable.Columns.Add(dataColumn7);
						}
					}
					DataTable dataTable4 = new DataTable();
					int num5 = ((mobjControlList["Show_only_Stock"] != null) ? 3 : ((!chkClosing.Checked) ? 3 : 5));
					int num6 = ((Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) != 0) ? (dataTable.Columns.IndexOf("Product_Item_ID") + 1) : (dataTable.Columns.IndexOf("Product_Item_ID") + 1));
					frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable.Rows.Count, "Processing Grid for " + Conversions.ToString(dataTable.Rows.Count) + " Records");
					int num7 = dataTable.Rows.Count - 1;
					num2 = 0;
					double num9 = default(double);
					double num10 = default(double);
					double num11 = default(double);
					double num12 = default(double);
					while (true)
					{
						int num8 = num2;
						int num4 = num7;
						if (num8 > num4)
						{
							break;
						}
						Application.DoEvents();
						Application.DoEvents();
						frmProgressBar_Dynamic2.PB.Value++;
						frmProgressBar_Dynamic2.lblStatus.Text = "Processing  " + Conversions.ToString(num2 + 1) + " Records of " + Conversions.ToString(dataTable.Rows.Count);
						if ((Operators.CompareString(left, dataTable.Rows[num2]["Code"].ToString(), TextCompare: false) == 0) & (Operators.CompareString(left2, dataTable.Rows[num2]["Comb"].ToString(), TextCompare: false) == 0) & (Operators.CompareString(left3, dataTable.Rows[num2]["Size"].ToString(), TextCompare: false) == 0))
						{
							if (Operators.CompareString(left4, dataTable.Rows[num2]["Shop_Name"].ToString(), TextCompare: false) != 0)
							{
								num9 = 0.0;
								num10 = 0.0;
							}
						}
						else
						{
							Application.DoEvents();
							text3 = Conversions.ToString(num2);
							left = dataTable.Rows[num2]["Code"].ToString();
							left2 = dataTable.Rows[num2]["Comb"].ToString();
							left3 = dataTable.Rows[num2]["Size"].ToString();
							left4 = dataTable.Rows[num2]["Shop_Name"].ToString();
							num11 = 0.0;
							num12 = 0.0;
							num9 = 0.0;
							num10 = 0.0;
						}
						int num13 = dataTable.Columns.Count - num5;
						int num14 = num6;
						while (true)
						{
							int num15 = num14;
							num4 = num13;
							if (num15 > num4)
							{
								break;
							}
							Application.DoEvents();
							if (Operators.CompareString(dataTable.Rows[num2]["Shop_Name"].ToString(), Strings.Mid(dataTable.Columns[num14].ColumnName, 1, Strings.Len(dataTable.Columns[num14].ColumnName) - 4), TextCompare: false) == 0)
							{
								Application.DoEvents();
								if (mobjControlList["Show_only_Stock"] == null)
								{
									if (Operators.CompareString(Strings.Right(dataTable.Columns[num14].ColumnName, 3), "Qty", TextCompare: false) == 0)
									{
										dataTable.Rows[Conversions.ToInteger(text3)][num14] = dataTable.Rows[num2]["Sales"].ToString();
										num12 += Conversions.ToDouble(dataTable.Rows[num2]["Sales"].ToString());
									}
									else if (Operators.CompareString(Strings.Right(dataTable.Columns[num14].ColumnName, 3), "Val", TextCompare: false) == 0)
									{
										dataTable.Rows[Conversions.ToInteger(text3)][num14] = dataTable.Rows[num2]["SaleValue"].ToString();
										num11 += Conversions.ToDouble(dataTable.Rows[num2]["SaleValue"].ToString());
									}
								}
							}
							if (chkClosing.Checked && ((Operators.CompareString(Strings.Right(dataTable.Columns[num14].ColumnName, 6), "ST Qty", TextCompare: false) == 0) | (Operators.CompareString(Strings.Right(dataTable.Columns[num14].ColumnName, 6), "ST Val", TextCompare: false) == 0)))
							{
								Application.DoEvents();
								DataRow[] array = dataTable3.Select(Conversions.ToString(Operators.ConcatenateObject("Product_Item_ID =", dataTable.Rows[num2]["Product_Item_ID"])));
								if (array.Length != 0)
								{
									DataRow[] array2 = array;
									foreach (DataRow dataRow in array2)
									{
										Application.DoEvents();
										if (Operators.CompareString(dataRow["Shop_Name"].ToString(), Strings.Mid(dataTable.Columns[num14].ColumnName, 1, Strings.Len(dataTable.Columns[num14].ColumnName) - 7), TextCompare: false) == 0)
										{
											if (Operators.CompareString(Strings.Right(dataTable.Columns[num14].ColumnName, 6), "ST Qty", TextCompare: false) == 0)
											{
												dataTable.Rows[Conversions.ToInteger(text3)][num14] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])));
												num10 = Conversions.ToDouble(Operators.AddObject(num10, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"]))));
											}
											else if (Operators.CompareString(Strings.Right(dataTable.Columns[num14].ColumnName, 6), "ST Val", TextCompare: false) == 0)
											{
												dataTable.Rows[Conversions.ToInteger(text3)][num14] = RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoCost.Checked, RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingCostValue"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingCostValue"]))), RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingValue"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingValue"])))));
												num9 = Conversions.ToDouble(Operators.AddObject(num9, Interaction.IIf(rdoCost.Checked, RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingCostValue"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingCostValue"]))), RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingValue"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingValue"]))))));
											}
										}
									}
								}
							}
							num14++;
						}
						Application.DoEvents();
						if (mobjControlList["Show_Only_Stock"] == null)
						{
							dataTable.Rows[(int)Math.Round(Conversion.Val(text3 + ""))]["Total Sales Value"] = num11;
							dataTable.Rows[(int)Math.Round(Conversion.Val(text3 + ""))]["Total Sales Qty"] = num12;
						}
						Application.DoEvents();
						if (chkClosing.Checked)
						{
							dataTable.Rows[(int)Math.Round(Conversion.Val(text3 + ""))]["Total Stock Value"] = num9;
							dataTable.Rows[(int)Math.Round(Conversion.Val(text3 + ""))]["Total Stock Qty"] = num10;
						}
						num2++;
					}
					frmProgressBar_Dynamic2.lblStatus.Text = "Grid Filing completed";
					frmProgressBar_Dynamic2.Dispose();
					Application.DoEvents();
					Application.DoEvents();
					dataTable.Columns.Remove("Shop_ID");
					dataTable.Columns.Remove("Sales");
					dataTable.Columns.Remove("SaleValue");
					dataTable.Columns.Remove("Shop_Name");
					Application.DoEvents();
					if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) != 0)
					{
						dataTable.Columns.Remove("Price");
					}
					Application.DoEvents();
					if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Color", TextCompare: false) == 0)
					{
						Application.DoEvents();
						dataTable.Columns.Remove("Code");
						dataTable.Columns.Remove("Size");
						dataTable.Columns.Remove("Item Name");
					}
					else if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Size", TextCompare: false) == 0)
					{
						Application.DoEvents();
						dataTable.Columns.Remove("Code");
						dataTable.Columns.Remove("Comb");
						dataTable.Columns.Remove("Item Name");
					}
					else if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Product No.", TextCompare: false) == 0)
					{
						Application.DoEvents();
						dataTable.Columns.Remove("Size");
						dataTable.Columns.Remove("Comb");
					}
					double num16 = 0.0;
					double num17 = 0.0;
					DataTable dataTable5 = new DataTable();
					dataTable5 = dataTable.Clone();
					blnReportType = false;
					DataTable dataTable6 = new DataTable();
					dataTable6 = dataTable.Copy();
					Application.DoEvents();
					if (chkIncludeInTransit.Checked)
					{
					}
					if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0)
					{
						dataTable5 = SumOn(dataTable6, "All");
					}
					else if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Color", TextCompare: false) == 0)
					{
						dataTable5 = SumOn(dataTable6, "Comb");
					}
					else if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Size", TextCompare: false) == 0)
					{
						dataTable5 = SumOn(dataTable6, "Size");
					}
					else if (Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Product No.", TextCompare: false) == 0)
					{
						dataTable5 = SumOn(dataTable6, "Code");
					}
					Application.DoEvents();
					if (cmbView.SelectedIndex == 1)
					{
						dataTable5 = ReportViewOption(dataTable5, 0);
					}
					else if (cmbView.SelectedIndex == 2)
					{
						dataTable5 = ReportViewOption(dataTable5, 1);
					}
					grdAllRecords.DataSource = null;
					intColCount = dataTable5.Columns.Count;
					if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
					{
						Application.DoEvents();
						dataTable5 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable5, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
					}
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					grdAllRecords.DataSource = dataTable5;
					grdAllRecords.RetrieveStructure();
					if (dataTable != null)
					{
						if (dataTable.Rows.Count > 0)
						{
							TabCategoryWiseSalesReport.SelectTab(TabPgResult);
							Cursor = Cursors.Default;
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							ApplyGridSettings();
							UiCtrlGridBar1.txtGridTitle.Text = string.Format("Sales and stock Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
						}
						else
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
							Cursor = Cursors.Default;
						}
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					Cursor = Cursors.Default;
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

	private DataTable Include_InTransit(DataTable objDT)
	{
		string text = "";
		text = "Select Product_item_id, product_id,  Product_number, sum(Qty) as InTran_Qty, sum(Value) as InTrans_Value, shop_code, Shop_ID, Size, Comb from( ";
		text += "SELECT    tblStrItems.product_item_id, tblDefProducts.Product_number , tblDefSizes.field_code AS Size, ";
		text += " tblDefCombinitions.field_code AS Comb, sum(CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR  ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END) AS Qty,";
		text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END ) * ";
		text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " ", Interaction.IIf(rdoRetail.Checked, "(ISNULL(tblStrItems.Product_price, 0))", "(ISNULL(tblStrItems.cost_price, 0))")), "  ) AS [Value], "));
		text += " tblStrs.receive_shop_id as shop_id, tblDefShops.Shop_Code,tblDefProducts.product_id FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN";
		text += " tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN";
		text += " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN";
		text += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
		text += " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN";
		text += " tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN";
		text += " tblDefShops ON tblStrs.receive_shop_id = tblDefShops.shop_id";
		text += " WHERE     (tblStrs.dispatch_status <> 'Awaited') ";
		text = text + "  AND (tblStrs.dispatch_date <=  '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + "' ) ";
		text = text + " And (receive_date is null or receive_date > '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + "' ) ";
		text = text + " AND (tblStrs.receive_shop_id IN (" + lstShopInfo.SelectedIDs + ")) AND";
		text += " (tblDefProductPrice.end_date IS NULL)  ";
		text += " GROUP BY  tblStrItems.product_item_id, tblDefProducts.Product_number, tblDefSizes.field_code, tblDefCombinitions.field_code,";
		text += " tblDefShops.Shop_Code,tblStrs.receive_shop_id,tblDefProducts.product_id";
		text += " Union ";
		text += "SELECT    tblStrItems.product_item_id, tblDefProducts.Product_number , tblDefSizes.field_code AS Size, ";
		text += " tblDefCombinitions.field_code AS Comb, sum(CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR  ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END - ISNULL(tblStrItems.receive_quantity, 0)) AS Qty,";
		text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END - ISNULL(tblStrItems.receive_quantity, 0)) * ";
		text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " ", Interaction.IIf(rdoRetail.Checked, "(ISNULL(tblStrItems.Product_price, 0))", "(ISNULL(tblStrItems.cost_price, 0))")), "  ) AS [Value], "));
		text += " tblStrs.receive_shop_id as shop_id, tblDefShops.Shop_Code,tblDefProducts.product_id ";
		text += " FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN";
		text += " tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN";
		text += " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN";
		text += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
		text += " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN";
		text += " tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN";
		text += " tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id";
		text += " WHERE     (tblStrs.dispatch_status <> 'Awaited') and (tblStrs.str_status <> 'Close') ";
		text += "     AND (tblStrs.str_status <> 'Open') ";
		text = text + "  AND (tblStrs.dispatch_date <=  '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + "' ) ";
		text = text + " And (receive_date is null or receive_date > '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + "' ) ";
		text = text + " AND (tblStrs.dispatch_shop_id IN (" + lstShopInfo.SelectedIDs + ")) AND";
		text += " (tblDefProductPrice.end_date IS NULL) ";
		text += " GROUP BY tblStrItems.product_item_id, tblDefProducts.Product_number, tblDefSizes.field_code, tblDefCombinitions.field_code,";
		text += " tblDefShops.Shop_Code,tblStrs.receive_shop_id,tblDefProducts.product_id";
		text += " ) as Intransit  group by  Product_item_id, product_id, Product_number,Size,Comb, shop_code, Shop_ID ORDER BY Product_item_id ";
		DataTable dataTable = new DALReports().GetDataTable(text);
		DataColumn[] columns = new DataColumn[2]
		{
			objDT.Columns["Product_Item_ID"],
			objDT.Columns["ShopID"]
		};
		objDT.Constraints.Add("PK", columns, primaryKey: true);
		checked
		{
			if (dataTable.Rows.Count > 0)
			{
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
					string[] keys = new string[2]
					{
						Conversions.ToString(dataTable.Rows[num2]["Product_Item_ID"]),
						Conversions.ToString(dataTable.Rows[num2]["Shop_ID"])
					};
					DataRow dataRow = objDT.Rows.Find(keys);
					if (dataRow == null)
					{
						DataRow dataRow2 = objDT.NewRow();
						dataRow2["Comb"] = dataTable.Rows[num2]["comb"].ToString();
						dataRow2["size"] = dataTable.Rows[num2]["size"].ToString();
						dataRow2["Product_id"] = dataTable.Rows[num2]["Product_id"].ToString();
						dataRow2["Product_item_id"] = dataTable.Rows[num2]["Product_item_id"].ToString();
						dataRow2["Product_number"] = dataTable.Rows[num2]["Product_number"].ToString();
						dataRow2["ClosingQty"] = dataTable.Rows[num2]["InTran_Qty"].ToString();
						dataRow2["ClosingValue"] = dataTable.Rows[num2]["InTrans_Value"].ToString();
						dataRow2["ShopID"] = dataTable.Rows[num2]["Shop_ID"].ToString();
						dataRow2["Shop_Name"] = dataTable.Rows[num2]["shop_code"].ToString();
						objDT.Rows.Add(dataRow2);
					}
					else
					{
						double num5 = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])) ? 0.0 : ((Operators.CompareString(dataRow["ClosingQty"].ToString(), "", TextCompare: false) != 0) ? Conversions.ToDouble(dataRow["ClosingQty"]) : 0.0)));
						double num6 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["InTran_Qty"])) ? 0.0 : ((Operators.CompareString(dataTable.Rows[num2]["InTran_Qty"].ToString(), "", TextCompare: false) != 0) ? Conversions.ToDouble(dataTable.Rows[num2]["InTran_Qty"]) : 0.0));
						double num7 = (rdoRetail.Checked ? ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingValue"])) ? 0.0 : ((Operators.CompareString(dataRow["ClosingValue"].ToString(), "", TextCompare: false) != 0) ? Conversions.ToDouble(dataRow["ClosingValue"]) : 0.0))) : ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingCostValue"])) ? 0.0 : ((Operators.CompareString(dataRow["ClosingcostValue"].ToString(), "", TextCompare: false) != 0) ? Conversions.ToDouble(dataRow["ClosingCostValue"]) : 0.0))));
						double num8 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["InTrans_Value"])) ? 0.0 : ((Operators.CompareString(dataTable.Rows[num2]["InTrans_Value"].ToString(), "", TextCompare: false) != 0) ? Conversions.ToDouble(dataTable.Rows[num2]["InTrans_Value"]) : 0.0));
						dataRow["ClosingQty"] = num5 + num6;
						if (rdoCost.Checked)
						{
							dataRow["ClosingCostValue"] = num7 + num8;
						}
						else
						{
							dataRow["ClosingValue"] = num7 + num8;
						}
					}
					num2++;
				}
			}
			objDT.AcceptChanges();
			return objDT;
		}
	}

	private DataTable SumOn(DataTable objDt, string ViewOption)
	{
		DataTable dataTable = new DataTable();
		string left = "";
		string value = "";
		dataTable = objDt.Clone();
		MDIParent1 mDIParent = default(MDIParent1);
		foreach (Form openForm in Application.OpenForms)
		{
			if (Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
			{
				mDIParent = (MDIParent1)openForm;
			}
		}
		if (Operators.CompareString(ViewOption, "All", TextCompare: false) == 0)
		{
			ViewOption = "Product_Item_ID";
		}
		checked
		{
			if (Operators.CompareString(ViewOption, "All", TextCompare: false) != 0)
			{
				Application.DoEvents();
				mDIParent.mdiProgressBar.Minimum = 0;
				mDIParent.mdiProgressBar.Maximum = objDt.Rows.Count - 1;
				mDIParent.mdiProgressBar.Style = ProgressBarStyle.Blocks;
				mDIParent.mdilblStatus.Text = "Sum on " + ViewOption;
				Application.DoEvents();
				int num = objDt.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(left, Conversions.ToString(objDt.Rows[num2][ViewOption]), TextCompare: false) != 0)
					{
						DataRow dataRow = dataTable.NewRow();
						dataTable.Rows.Add(objDt.Rows[num2].ItemArray);
						left = Conversions.ToString(objDt.Rows[num2][ViewOption]);
						value = ((num2 != 0) ? Conversions.ToString(Conversions.ToDouble(value) + 1.0) : Conversions.ToString(num2));
					}
					else
					{
						int num5 = objDt.Columns.IndexOf("Product_Item_ID") + 1;
						int num6 = objDt.Columns.Count - 1;
						int num7 = num5;
						while (true)
						{
							int num8 = num7;
							num4 = num6;
							if (num8 > num4)
							{
								break;
							}
							dataTable.Rows[Conversions.ToInteger(value)][num7] = Operators.AddObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[Conversions.ToInteger(value)][num7])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[Conversions.ToInteger(value)][num7])), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(objDt.Rows[num2][num7])), 0, RuntimeHelpers.GetObjectValue(objDt.Rows[num2][num7])));
							num7++;
						}
						left = Conversions.ToString(objDt.Rows[num2][ViewOption]);
					}
					mDIParent.mdiProgressBar.Value = num2;
					num2++;
				}
			}
			else
			{
				dataTable = objDt.Copy();
			}
			mDIParent.mdiProgressBar.Value = 0;
			return dataTable;
		}
	}

	private DataTable ReportViewOption(DataTable objDt, int intShow)
	{
		string text = "";
		DataTable dataTable = new DataTable();
		dataTable = objDt.Clone();
		MDIParent1 mDIParent = default(MDIParent1);
		foreach (Form openForm in Application.OpenForms)
		{
			if (Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
			{
				mDIParent = (MDIParent1)openForm;
			}
		}
		checked
		{
			int num = ((!chkClosing.Checked) ? (objDt.Columns.Count - 2) : (objDt.Columns.Count - 4));
			int num2 = ((Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) != 0) ? (objDt.Columns.IndexOf("Product_Item_ID") + 1) : (objDt.Columns.IndexOf("Product_Item_ID") + 1));
			bool flag = false;
			int num3 = objDt.Rows.Count - 1;
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				Application.DoEvents();
				mDIParent.mdiProgressBar.Minimum = 0;
				mDIParent.mdiProgressBar.Maximum = objDt.Rows.Count - 1;
				mDIParent.mdiProgressBar.Style = ProgressBarStyle.Blocks;
				mDIParent.mdilblStatus.Text = Conversions.ToString(Interaction.IIf(intShow == 0, "Deleting empty rows", "Show Empty Rows"));
				Application.DoEvents();
				if (chkClosing.Checked)
				{
					if (intShow == 0)
					{
						int num7 = num;
						int num8 = num2;
						while (true)
						{
							int num9 = num8;
							num6 = num7;
							if (num9 > num6)
							{
								break;
							}
							if (Conversion.Val(Operators.ConcatenateObject(objDt.Rows[num4][num8], "")) != 0.0)
							{
								flag = true;
								break;
							}
							flag = false;
							num8++;
						}
						if (flag)
						{
							DataRow dataRow = dataTable.NewRow();
							dataTable.Rows.Add(objDt.Rows[num4].ItemArray);
						}
					}
					else
					{
						int num10 = num;
						int num11 = num2;
						while (true)
						{
							int num12 = num11;
							num6 = num10;
							if (num12 > num6)
							{
								break;
							}
							if (Conversion.Val(Operators.ConcatenateObject(objDt.Rows[num4][num11], "")) != 0.0)
							{
								flag = true;
								break;
							}
							flag = false;
							num11++;
						}
						if (!flag)
						{
							DataRow dataRow = dataTable.NewRow();
							dataTable.Rows.Add(objDt.Rows[num4].ItemArray);
						}
					}
				}
				else if (intShow == 0)
				{
					int num13 = num;
					int num14 = num2;
					while (true)
					{
						int num15 = num14;
						num6 = num13;
						if (num15 > num6)
						{
							break;
						}
						if (Conversion.Val(Operators.ConcatenateObject(objDt.Rows[num4][num14], "")) != 0.0)
						{
							flag = true;
							break;
						}
						flag = false;
						num14++;
					}
					if (flag)
					{
						DataRow dataRow = dataTable.NewRow();
						dataTable.Rows.Add(objDt.Rows[num4].ItemArray);
					}
				}
				else
				{
					int num16 = num;
					int num17 = num2;
					while (true)
					{
						int num18 = num17;
						num6 = num16;
						if (num18 > num6)
						{
							break;
						}
						if (Conversion.Val(Operators.ConcatenateObject(objDt.Rows[num4][num17], "")) != 0.0)
						{
							flag = true;
							break;
						}
						flag = false;
						num17++;
					}
					if (!flag)
					{
						DataRow dataRow = dataTable.NewRow();
						dataTable.Rows.Add(objDt.Rows[num4].ItemArray);
					}
				}
				mDIParent.mdiProgressBar.Value = num4;
				num4++;
			}
			mDIParent.mdiProgressBar.Value = 0;
			return dataTable;
		}
	}

	private void rptSalesAndStock_Activated(object sender, EventArgs e)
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

	private void rptSalesAndStock_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			FillCombos();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date.AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstShopInfo;
			UiCtrlReportTemplate1.StartDateTimePicker = dtpFromDate;
			UiCtrlReportTemplate1.EndDateTimePicker = dtpToDate;
			UiCtrlReportTemplate1.Control = ctrlProductSelection;
			UiCtrlReportTemplate1.ConfigureControl();
			KeyPreview = true;
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				chkPrdDetail.Checked = true;
			}
			else
			{
				chkPrdDetail.Checked = false;
			}
			chkIncludeInTransit.Enabled = chkClosing.Checked;
			if (mobjControlList["Show_Only_stock"] != null)
			{
				chkClosing.Checked = true;
				chkSalesQty.Checked = false;
				chkSalesValue.Checked = false;
				chkSalesQty.Enabled = false;
				chkSalesValue.Enabled = false;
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void rptSalesAndStock_Keydown(object sender, KeyEventArgs e)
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

	private void rptSalesAndStock_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			txtHeaderHeight.Text = "";
			chkSummary = false;
			chkShopName = false;
			ShowResult();
			btnShowShopName.Enabled = true;
			btnShowShopName.Visible = true;
			if (mobjControlList["Show_only_stock"] == null)
			{
				chkSalesQty.Enabled = true;
				chkSalesValue.Enabled = true;
			}
			if (mobjControlList["HideVal"] != null)
			{
				if (mobjControlList["Show_only_stock"] == null)
				{
					grdAllRecords.RootTable.Columns["Total Sales Value"].Visible = false;
					chkSalesValue.Checked = false;
					chkSalesQty.Checked = true;
					chkSalesValue.Enabled = false;
				}
				if (chkClosing.Checked)
				{
					chkClosingValue.Checked = false;
					chkClosingValue.Enabled = false;
					grdAllRecords.RootTable.Columns["Total Stock Value"].Visible = false;
				}
			}
			txtQtyWidth.Enabled = true;
			txtValueWidth.Enabled = true;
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
			if (Operators.CompareString(name, lstShopInfo.Name, TextCompare: false) == 0)
			{
				if (uiListControl2.ListItem.SelectedItems.Count < uiListControl2.ListItem.Items.Count)
				{
					strShopIDs = e.IDs;
				}
				else
				{
					strShopIDs = string.Empty;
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

	private void optQty_CheckedChanged(object sender, EventArgs e)
	{
		if (blnReportType)
		{
			return;
		}
		CheckBox checkBox = (CheckBox)sender;
		if (grdAllRecords.RecordCount > 0)
		{
			string name = checkBox.Name;
			if (Operators.CompareString(name, chkSalesQty.Name, TextCompare: false) != 0 && Operators.CompareString(name, chkSalesValue.Name, TextCompare: false) != 0)
			{
			}
		}
	}

	private void chkPrdDetail_CheckedChanged(object sender, EventArgs e)
	{
		if (blnReportType)
		{
			return;
		}
		if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			if (grdAllRecords.RecordCount > 0 && Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[1].Visible = chkPrdDetail.Checked;
				grdAllRecords.RootTable.Columns[2].Visible = false;
				grdAllRecords.RootTable.Columns[3].Visible = false;
			}
		}
		else if (grdAllRecords.RecordCount > 0 && Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0)
		{
			grdAllRecords.RootTable.Columns[1].Visible = chkPrdDetail.Checked;
			grdAllRecords.RootTable.Columns[2].Visible = chkPrdDetail.Checked;
			grdAllRecords.RootTable.Columns[3].Visible = chkPrdDetail.Checked;
		}
	}

	private void chkSalesQty_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (!blnReportType)
			{
				CheckBox checkBox = (CheckBox)sender;
				int num = ((!chkClosing.Checked) ? 3 : 5);
				int num2 = ((Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0) ? 6 : ((Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Product No.", TextCompare: false) != 0) ? 2 : 3));
				if (grdAllRecords.RecordCount <= 0)
				{
					return;
				}
				string name = checkBox.Name;
				if (Operators.CompareString(name, chkSalesQty.Name, TextCompare: false) == 0)
				{
					int num3 = num2;
					int num4 = grdAllRecords.RootTable.Columns.Count - num;
					int num5 = Conversions.ToInteger(Interaction.IIf(chkClosing.Checked, 4, 2));
					int num6 = num3;
					while (true)
					{
						int num7 = (num5 >> 31) ^ num6;
						int num8 = (num5 >> 31) ^ num4;
						if (num7 <= num8)
						{
							grdAllRecords.RootTable.Columns[num6].Visible = chkSalesQty.Checked;
							num6 += num5;
							continue;
						}
						break;
					}
				}
				else
				{
					if (Operators.CompareString(name, chkSalesValue.Name, TextCompare: false) != 0)
					{
						return;
					}
					num2++;
					int num9 = num2;
					int num10 = grdAllRecords.RootTable.Columns.Count - num;
					int num11 = Conversions.ToInteger(Interaction.IIf(chkClosing.Checked, 4, 2));
					int num6 = num9;
					while (true)
					{
						int num12 = (num11 >> 31) ^ num6;
						int num8 = (num11 >> 31) ^ num10;
						if (num12 <= num8)
						{
							grdAllRecords.RootTable.Columns[num6].Visible = chkSalesValue.Checked;
							num6 += num11;
							continue;
						}
						break;
					}
				}
				return;
			}
			CheckBox checkBox2 = (CheckBox)sender;
			if (grdAllRecords.RecordCount > 0)
			{
				string name2 = checkBox2.Name;
				if (Operators.CompareString(name2, chkSalesQty.Name, TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns["Sales"].Visible = chkSalesQty.Checked;
					grdAllRecords.RootTable.Columns["Return"].Visible = chkSalesQty.Checked;
					grdAllRecords.RootTable.Columns["NetSales"].Visible = chkSalesQty.Checked;
				}
				else if (Operators.CompareString(name2, chkSalesValue.Name, TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns["Sales Value"].Visible = chkSalesValue.Checked;
					grdAllRecords.RootTable.Columns["Return Value"].Visible = chkSalesValue.Checked;
					grdAllRecords.RootTable.Columns["NetSales Value"].Visible = chkSalesValue.Checked;
				}
			}
		}
	}

	private void chkClosingQty_CheckedChanged(object sender, EventArgs e)
	{
		if (!chkClosing.Checked)
		{
			return;
		}
		checked
		{
			if (!blnReportType)
			{
				CheckBox checkBox = (CheckBox)sender;
				int num = ((!chkClosing.Checked) ? 3 : ((mobjControlList["Show_only_stock"] == null) ? 5 : 3));
				int num2 = ((Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) == 0) ? ((mobjControlList["Show_only_stock"] == null) ? 8 : 6) : ((Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Product No.", TextCompare: false) == 0) ? ((mobjControlList["Show_only_stock"] == null) ? 5 : 3) : ((mobjControlList["Show_only_stock"] == null) ? 4 : 2)));
				if (grdAllRecords.RecordCount <= 0)
				{
					return;
				}
				string name = checkBox.Name;
				if (Operators.CompareString(name, chkClosingQty.Name, TextCompare: false) == 0)
				{
					int num5;
					if (mobjControlList["Show_only_stock"] != null)
					{
						int num3 = num2;
						int num4 = grdAllRecords.RootTable.Columns.Count - num;
						num5 = num3;
						while (true)
						{
							int num6 = num5;
							int num7 = num4;
							if (num6 <= num7)
							{
								grdAllRecords.RootTable.Columns[num5].Visible = chkClosingQty.Checked;
								num5 += 2;
								continue;
							}
							break;
						}
						return;
					}
					int num8 = num2;
					int num9 = grdAllRecords.RootTable.Columns.Count - num;
					int num10 = Conversions.ToInteger(Interaction.IIf(chkClosing.Checked, 4, 2));
					num5 = num8;
					while (true)
					{
						int num11 = (num10 >> 31) ^ num5;
						int num7 = (num10 >> 31) ^ num9;
						if (num11 <= num7)
						{
							grdAllRecords.RootTable.Columns[num5].Visible = chkClosingQty.Checked;
							num5 += num10;
							continue;
						}
						break;
					}
				}
				else
				{
					if (Operators.CompareString(name, chkClosingValue.Name, TextCompare: false) != 0)
					{
						return;
					}
					num2++;
					int num5;
					if (mobjControlList["Show_only_stock"] != null)
					{
						int num12 = num2;
						int num13 = grdAllRecords.RootTable.Columns.Count - num;
						num5 = num12;
						while (true)
						{
							int num14 = num5;
							int num7 = num13;
							if (num14 <= num7)
							{
								grdAllRecords.RootTable.Columns[num5].Visible = chkClosingValue.Checked;
								num5 += 2;
								continue;
							}
							break;
						}
						return;
					}
					int num15 = num2;
					int num16 = grdAllRecords.RootTable.Columns.Count - num;
					int num17 = Conversions.ToInteger(Interaction.IIf(chkClosing.Checked, 4, 2));
					num5 = num15;
					while (true)
					{
						int num18 = (num17 >> 31) ^ num5;
						int num7 = (num17 >> 31) ^ num16;
						if (num18 <= num7)
						{
							grdAllRecords.RootTable.Columns[num5].Visible = chkClosingValue.Checked;
							num5 += num17;
							continue;
						}
						break;
					}
				}
				return;
			}
			CheckBox checkBox2 = (CheckBox)sender;
			if (grdAllRecords.RecordCount > 0)
			{
				string name2 = checkBox2.Name;
				if (Operators.CompareString(name2, chkClosingQty.Name, TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns["Inventory"].Visible = chkClosingQty.Checked;
				}
				else if (Operators.CompareString(name2, chkClosingValue.Name, TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns["Inventory Value"].Visible = chkClosingValue.Checked;
				}
			}
		}
	}

	private void btnSummary_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				txtHeaderHeight.Text = "";
				chkSummary = true;
				blnSummary = true;
				btnShowShopName.Enabled = false;
				btnShowShopName.Visible = false;
				chkSalesQty.Enabled = true;
				chkSalesQty.Checked = true;
				chkSalesValue.Enabled = true;
				chkSalesValue.Checked = true;
				chkClosingQty.Enabled = true;
				chkClosingQty.Checked = true;
				chkClosingValue.Enabled = true;
				chkClosingValue.Checked = true;
				string text = "Where 1=1";
				if (!IsValidate())
				{
					return;
				}
				text += $" AND {ctrlProductSelection.WhereString} ";
				Application.DoEvents();
				Application.DoEvents();
				strQry = "SELECT STUFF((SELECT ', ' + convert(nvarchar(500),PI.[Product_Item_ID]) FROM   dbo.tblProductItem PI INNER JOIN   dbo.tblDefProducts ON PI.Product_ID = tblDefProducts.product_id    INNER JOIN dbo.tblDefProductPrice ON PI.Product_Item_ID = dbo.tblDefProductPrice.product_item_id   " + text + "  FOR XML PATH('')),1,1,'') ";
				DataTable dataTable = new DALReports().GetDataTable(strQry);
				if (dataTable.Rows.Count <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					Cursor = Cursors.Default;
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				Application.DoEvents();
				string text2 = default(string);
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					text2 = dataTable.Rows[0][0].ToString();
				}
				DataTable dataTable2 = new DataTable();
				if (chkClosing.Checked)
				{
					strQry = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Exec SP_Get_ItemClosingBalance_MultipleShops '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd"), " 23:59:59', '"), lstShopInfo.SelectedIDs), "',"), Conversions.ToString(lstShopInfo.ListItem.SelectedItems.Count)), ", 'All', '"), Interaction.IIf(rdoCost.Checked, "True", "False")), "'"));
					DataTable dataTable3 = new DALReports().GetDataTable(strQry);
					dataTable3.TableName = "objInv";
					DataColumn[] columns = new DataColumn[2]
					{
						dataTable3.Columns["Product_Item_ID"],
						dataTable3.Columns["ShopID"]
					};
					dataTable3.Constraints.Add("PK", columns, primaryKey: true);
					DataView defaultView = dataTable3.DefaultView;
					Application.DoEvents();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable3, "[Product_Item_ID] in (" + text2 + ")");
					dataTable2 = filterDataFromDataTable.ToTable();
					if (chkIncludeInTransit.Checked)
					{
						dataTable2 = Include_InTransit(dataTable2);
					}
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
				}
				DataTable dataTable4 = CreateShops();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				bool flag = true;
				if (!chkShowAssemblyQty.Checked || 1 == 0)
				{
					strQry = "select shopid, shop, sum(sales) as Sales, sum(salereturns) as SalesReturns,sum(SalesReturnsVal)*-1 as SalesReturnsVal,sum(SalesVal) as SalesVal from  (SELECT     dbo.tblSales.shop_id AS ShopID, '(' + dbo.tblDefShops.shop_code + ')   ' + dbo.tblDefShops.shop_name AS Shop,    dbo.tblSalesLineItems.Product_Item_ID, NULL AS sales, SUM(dbo.tblSalesLineItems.qty) * - 1 AS SaleReturns , sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))) as SalesReturnsVal ,0 as SalesVal  FROM         dbo.tblProductItem INNER JOIN dbo.tblDefProductPrice ON   dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN   dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN  dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND   dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id ON   dbo.tblProductItem.Product_Item_ID = dbo.tblSalesLineItems.Product_Item_ID INNER JOIN  dbo.tblDefShops ON dbo.tblSales.shop_id = dbo.tblDefShops.shop_id  " + text + " and (tblSales.sale_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd 00:00:00") + "'  AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd 23:59:59") + "') AND (tblSalesLineItems.is_return_item <> 0)  GROUP BY dbo.tblSales.shop_id, dbo.tblSalesLineItems.Product_Item_ID, dbo.tblDefShops.shop_code, dbo.tblDefShops.shop_name  HAVING      (tblSales.shop_id IN (" + lstShopInfo.SelectedIDs + "))";
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					strQry += "Union ";
					strQry = strQry + "  SELECT     tblSales.shop_id AS ShopID,'(' + dbo.tblDefShops.shop_code + ')   ' + dbo.tblDefShops.shop_name AS Shop,  tblSalesLineItems.Product_Item_ID, SUM(tblSalesLineItems.qty) AS Sales, null as saleReturns, 0 as SalesReturnsVal,  SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price - (ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0) + CASE WHEN (ISNULL(tblSalesLineItems.CustomerDiscount, 0) = 0) THEN ISNULL(tblSalesLineItems.mem_discount_amount, 0) ELSE ISNULL(tblSalesLineItems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))) as SalesVal   FROM         dbo.tblProductItem INNER JOIN   dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN  dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN  dbo.tblSales INNER JOIN  dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id ON   dbo.tblProductItem.Product_Item_ID = dbo.tblSalesLineItems.Product_Item_ID INNER JOIN  dbo.tblDefShops ON dbo.tblSales.shop_id = dbo.tblDefShops.shop_id   " + text + "   and  (tblSales.sale_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd 00:00:00") + "' AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd 23:59:59") + "') AND                      (tblSalesLineItems.is_return_item = 0)  GROUP BY dbo.tblSales.shop_id, dbo.tblSalesLineItems.Product_Item_ID, dbo.tblDefShops.shop_code, dbo.tblDefShops.shop_name   HAVING      (tblSales.shop_id IN (" + lstShopInfo.SelectedIDs + "))) a group by shopid, shop";
				}
				else
				{
					strQry = "select shopid, shop, sum(sales) as Sales, sum(salereturns) as SalesReturns,sum(SalesReturnsVal)*-1 as SalesReturnsVal,sum(SalesVal) as SalesVal from  (SELECT     dbo.tblSales.shop_id AS ShopID, '(' + dbo.tblDefShops.shop_code + ')   ' + dbo.tblDefShops.shop_name AS Shop,    dbo.tblSalesLineItems.Product_Item_ID, NULL AS sales, SUM(Isnull(Asmbly.Quantity,1) * dbo.tblSalesLineItems.qty) * - 1 AS SaleReturns , sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))) as SalesReturnsVal ,0 as SalesVal  FROM         dbo.tblProductItem INNER JOIN dbo.tblDefProductPrice ON   dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN   dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN  dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND   dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id ON   dbo.tblProductItem.Product_Item_ID = dbo.tblSalesLineItems.Product_Item_ID INNER JOIN  dbo.tblDefShops ON dbo.tblSales.shop_id = dbo.tblDefShops.shop_id  left outer join (select Product_item_id_Assembly, sum(Quantity) as Quantity from tbldefproductassembly group by Product_item_id_Assembly) Asmbly on Asmbly.Product_item_id_Assembly = tblSalesLineItems.Product_Item_ID  " + text + " and (tblSales.sale_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd 00:00:00") + "'  AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd 23:59:59") + "') AND (tblSalesLineItems.is_return_item <> 0)  GROUP BY dbo.tblSales.shop_id, dbo.tblSalesLineItems.Product_Item_ID, dbo.tblDefShops.shop_code, dbo.tblDefShops.shop_name  HAVING      (tblSales.shop_id IN (" + lstShopInfo.SelectedIDs + "))";
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					strQry += "Union ";
					strQry = strQry + "  SELECT     tblSales.shop_id AS ShopID,'(' + dbo.tblDefShops.shop_code + ')   ' + dbo.tblDefShops.shop_name AS Shop,  tblSalesLineItems.Product_Item_ID, SUM(Isnull(Asmbly.Quantity,1) * tblSalesLineItems.qty) AS Sales, null as saleReturns, 0 as SalesReturnsVal,  SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price - (ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0) + CASE WHEN (ISNULL(tblSalesLineItems.CustomerDiscount, 0) = 0) THEN ISNULL(tblSalesLineItems.mem_discount_amount, 0) ELSE ISNULL(tblSalesLineItems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))) as SalesVal   FROM         dbo.tblProductItem INNER JOIN   dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN  dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN  dbo.tblSales INNER JOIN  dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id ON   dbo.tblProductItem.Product_Item_ID = dbo.tblSalesLineItems.Product_Item_ID INNER JOIN  dbo.tblDefShops ON dbo.tblSales.shop_id = dbo.tblDefShops.shop_id  left outer join (select Product_item_id_Assembly, sum(Quantity) as Quantity from tbldefproductassembly group by Product_item_id_Assembly) Asmbly on Asmbly.Product_item_id_Assembly = tblSalesLineItems.Product_Item_ID   " + text + "   and  (tblSales.sale_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd 00:00:00") + "' AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd 23:59:59") + "') AND                      (tblSalesLineItems.is_return_item = 0)  GROUP BY dbo.tblSales.shop_id, dbo.tblSalesLineItems.Product_Item_ID, dbo.tblDefShops.shop_code, dbo.tblDefShops.shop_name   HAVING      (tblSales.shop_id IN (" + lstShopInfo.SelectedIDs + "))) a group by shopid, shop";
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable5 = new DALReports().GetDataTable(strQry);
				if (dataTable5.Rows.Count > 0)
				{
					UniqueConstraint constraint = new UniqueConstraint("ShopID", dataTable5.Columns["ShopID"], isPrimaryKey: true);
					dataTable5.Constraints.Add(constraint);
				}
				DataColumn column = new DataColumn("Sales", typeof(double));
				dataTable4.Columns.Add(column);
				DataColumn column2 = new DataColumn("Sales Value", typeof(double));
				dataTable4.Columns.Add(column2);
				DataColumn column3 = new DataColumn("Return", typeof(double));
				dataTable4.Columns.Add(column3);
				DataColumn column4 = new DataColumn("Return Value", typeof(double));
				dataTable4.Columns.Add(column4);
				DataColumn column5 = new DataColumn("NetSales", typeof(double));
				dataTable4.Columns.Add(column5);
				DataColumn column6 = new DataColumn("NetSales Value", typeof(double));
				dataTable4.Columns.Add(column6);
				DataColumn column7 = new DataColumn("Inventory", typeof(double));
				dataTable4.Columns.Add(column7);
				DataColumn column8 = new DataColumn("Inventory Value", typeof(double));
				dataTable4.Columns.Add(column8);
				int num = dataTable4.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Application.DoEvents();
					if (dataTable5.Rows.Count > 0 && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable5.Rows[0]["ShopID"])))
					{
						DataRow dataRow = dataTable5.Rows.Find(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num2]["ShopID"]));
						if (dataRow != null)
						{
							Application.DoEvents();
							dataTable4.Rows[num2]["Sales"] = RuntimeHelpers.GetObjectValue(dataRow["Sales"]);
							dataTable4.Rows[num2]["Return"] = RuntimeHelpers.GetObjectValue(dataRow["SalesReturns"]);
							dataTable4.Rows[num2]["NetSales"] = Conversion.Val(Operators.ConcatenateObject(dataRow["Sales"], "")) - Conversion.Val(Operators.ConcatenateObject(dataRow["SalesReturns"], ""));
							DataRow dataRow2 = dataTable4.Rows[num2];
							Type typeFromHandle = typeof(Math);
							object[] array = new object[3];
							object[] array2 = array;
							DataRow dataRow3 = dataRow;
							DataRow dataRow4 = dataRow3;
							string columnName = "SalesReturnsVal";
							array2[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
							array[1] = global::Utility.Utility.gintAmountRound;
							array[2] = MidpointRounding.AwayFromZero;
							object[] array3 = array;
							object[] arguments = array3;
							bool[] array4 = new bool[3] { true, true, false };
							object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
							if (array4[0])
							{
								dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
							}
							if (array4[1])
							{
								global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
							}
							dataRow2["Return Value"] = RuntimeHelpers.GetObjectValue(obj);
							DataRow dataRow5 = dataTable4.Rows[num2];
							Type typeFromHandle2 = typeof(Math);
							array3 = new object[3];
							object[] array5 = array3;
							dataRow3 = dataRow;
							DataRow dataRow6 = dataRow3;
							columnName = "SalesVal";
							array5[0] = RuntimeHelpers.GetObjectValue(dataRow6[columnName]);
							array3[1] = global::Utility.Utility.gintAmountRound;
							array3[2] = MidpointRounding.AwayFromZero;
							array = array3;
							object[] arguments2 = array;
							array4 = new bool[3] { true, true, false };
							object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
							if (array4[0])
							{
								dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
							}
							if (array4[1])
							{
								global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
							}
							dataRow5["Sales Value"] = RuntimeHelpers.GetObjectValue(obj2);
							dataTable4.Rows[num2]["NetSales Value"] = Math.Round(Conversion.Val(Operators.ConcatenateObject(dataRow["SalesVal"], "")) - Conversion.Val(Operators.ConcatenateObject(dataRow["SalesReturnsVal"], "")), global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero);
						}
					}
					Application.DoEvents();
					if (chkClosing.Checked)
					{
						double num5 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Compute("Sum( " + dataTable2.Columns["ClosingQty"].ToString() + ")", Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("ShopID=", dataTable4.Rows[num2]["ShopID"]), ""))))), 0, RuntimeHelpers.GetObjectValue(dataTable2.Compute("Sum( " + dataTable2.Columns["ClosingQty"].ToString() + ")", Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("ShopID=", dataTable4.Rows[num2]["ShopID"]), ""))))));
						dataTable4.Rows[num2]["Inventory"] = num5;
						double value = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Compute(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Sum( ", Interaction.IIf(rdoCost.Checked, dataTable2.Columns["ClosingCostValue"].ToString(), dataTable2.Columns["ClosingValue"].ToString())), ")")), Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("ShopID=", dataTable4.Rows[num2]["ShopID"]), ""))))), 0, RuntimeHelpers.GetObjectValue(dataTable2.Compute(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Sum( ", Interaction.IIf(rdoCost.Checked, dataTable2.Columns["ClosingCostValue"].ToString(), dataTable2.Columns["ClosingValue"].ToString())), ")")), Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("ShopID=", dataTable4.Rows[num2]["ShopID"]), ""))))));
						dataTable4.Rows[num2]["Inventory Value"] = Math.Round(value, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero);
					}
					num2++;
				}
				blnReportType = true;
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				grdAllRecords.DataSource = dataTable4;
				grdAllRecords.RetrieveStructure();
				TabCategoryWiseSalesReport.SelectTab(TabPgResult);
				Cursor = Cursors.Default;
				grdAllRecords.RootTable.Columns["ShopID"].Visible = false;
				grdAllRecords.RootTable.Columns["ShopCode"].Visible = false;
				grdAllRecords.RootTable.Columns["ShopName"].Caption = "Shop";
				grdAllRecords.RootTable.Columns["NetSales"].Caption = "Net Sales";
				if (!chkClosing.Checked)
				{
					chkClosingQty.Checked = false;
					chkClosingQty.Enabled = false;
					chkClosingValue.Checked = false;
					chkClosingValue.Enabled = false;
					grdAllRecords.RootTable.Columns["Inventory"].Visible = false;
					grdAllRecords.RootTable.Columns["Inventory Value"].Visible = false;
				}
				ApplyGridSettingsSummary();
				if (mobjControlList["Show_only_stock"] == null)
				{
					chkSalesQty.Checked = true;
					chkSalesQty.Enabled = true;
					chkSalesValue.Enabled = true;
					chkSalesValue.Checked = true;
				}
				else
				{
					chkSalesQty.Checked = false;
					chkSalesQty.Enabled = false;
					chkSalesValue.Checked = false;
					chkSalesValue.Enabled = false;
				}
				if (mobjControlList["HideVal"] != null)
				{
					if (mobjControlList["Show_only_stock"] == null)
					{
						chkSalesValue.Checked = false;
						chkSalesQty.Checked = true;
						chkSalesValue.Enabled = false;
					}
					if (chkClosing.Checked)
					{
						chkClosingValue.Checked = false;
						chkClosingValue.Enabled = false;
					}
				}
				chkPrdDetail.Enabled = false;
				ModUtlGlobalFunctions.EndProgressBar(this);
				txtQtyWidth.Enabled = false;
				txtValueWidth.Enabled = false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				cmbView.SelectedText = string.Empty;
				cmbViewOption.SelectedText = string.Empty;
				chkClosing.Checked = false;
				chkClosingQty.Checked = false;
				chkClosingValue.Checked = false;
				chkSalesQty.Checked = false;
				chkSalesValue.Checked = false;
				chkPrdDetail.Checked = false;
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date.AddMonths(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			}
			else
			{
				cmbView.Text = Conversions.ToString(tbl.Rows.Find(cmbView.Name)["Key_Values"]);
				cmbViewOption.Text = Conversions.ToString(tbl.Rows.Find(cmbViewOption.Name)["Key_Values"]);
				chkClosing.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkClosing.Name)["Key_Values"]);
				chkClosingQty.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkClosingQty.Name)["Key_Values"]);
				chkClosingValue.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkClosingValue.Name)["Key_Values"]);
				chkSalesQty.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkSalesQty.Name)["Key_Values"]);
				chkSalesValue.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkSalesValue.Name)["Key_Values"]);
				chkPrdDetail.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkPrdDetail.Name)["Key_Values"]);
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

	private void txtQtyWidth_TextChanged(object sender, EventArgs e)
	{
	}

	private void txtQtyWidth_Validated(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount == 0 || grdAllRecords.RootTable.Columns["Product_Item_ID"] == null || !(Conversion.Val(txtQtyWidth.Text) > 0.0))
		{
			return;
		}
		checked
		{
			int num = ((Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) != 0) ? (grdAllRecords.RootTable.Columns["Product_Item_ID"].Index + 1) : (grdAllRecords.RootTable.Columns["Product_Item_ID"].Index + 1));
			if (grdAllRecords.RootTable.Columns.Count < intColCount)
			{
				return;
			}
			int num2 = intColCount - 1;
			int num3 = num;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 <= num5)
				{
					grdAllRecords.RootTable.Columns[num3].Width = (int)Math.Round(Conversion.Val(txtQtyWidth.Text));
					num3 += 2;
					continue;
				}
				break;
			}
		}
	}

	private void txtValueWidth_TextChanged(object sender, EventArgs e)
	{
	}

	private void txtValueWidth_Validated(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount == 0 || grdAllRecords.RootTable.Columns["Product_Item_ID"] == null || !(Conversion.Val(txtValueWidth.Text) > 0.0))
		{
			return;
		}
		checked
		{
			int num = ((Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) != 0) ? (grdAllRecords.RootTable.Columns["Product_Item_ID"].Index + 1) : (grdAllRecords.RootTable.Columns["Product_Item_ID"].Index + 1));
			if (!(Conversion.Val(txtValueWidth.Text) > 0.0) || grdAllRecords.RootTable.Columns.Count < intColCount)
			{
				return;
			}
			int num2 = num + 1;
			int num3 = intColCount - 1;
			int num4 = num2;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 <= num6)
				{
					grdAllRecords.RootTable.Columns[num4].Width = (int)Math.Round(Conversion.Val(txtValueWidth.Text));
					num4 += 2;
					continue;
				}
				break;
			}
		}
	}

	private void chkClosing_CheckedChanged(object sender, EventArgs e)
	{
		chkIncludeInTransit.Enabled = chkClosing.Checked;
	}

	private void btnGridFormat_Click(object sender, EventArgs e)
	{
		frmGridFormating frmGridFormating2 = new frmGridFormating();
		frmGridFormating2.ShowDialog();
		if (!frmGridFormating2.ApplyFormat || grdAllRecords.Col < 0)
		{
			return;
		}
		SelectedColumn = grdAllRecords.Col;
		GridEXSortKey gridEXSortKey = new GridEXSortKey();
		gridEXSortKey.Column = grdAllRecords.RootTable.Columns[grdAllRecords.Col];
		if (frmGridFormating2.optTop.Checked)
		{
			gridEXSortKey.SortOrder = Janus.Windows.GridEX.SortOrder.Descending;
		}
		else
		{
			gridEXSortKey.SortOrder = Janus.Windows.GridEX.SortOrder.Ascending;
		}
		checked
		{
			GridEXSortKey[] array = new GridEXSortKey[grdAllRecords.RootTable.SortKeys.Count - 1 + 1];
			GridEXGroup[] array2 = new GridEXGroup[grdAllRecords.RootTable.Groups.Count - 1 + 1];
			int num = grdAllRecords.RootTable.SortKeys.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				array[num2] = grdAllRecords.RootTable.SortKeys[num2];
				num2++;
			}
			int num5 = grdAllRecords.RootTable.Groups.Count - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				array2[num6] = grdAllRecords.RootTable.Groups[num6];
				num6++;
			}
			grdAllRecords.RootTable.Groups.Clear();
			grdAllRecords.RootTable.SortKeys.Clear();
			grdAllRecords.RootTable.SortKeys.Add(gridEXSortKey);
			TopValues_Sorting = frmGridFormating2.TopValues;
			Color_Sorting = frmGridFormating2.GridColor;
			objFormatStyle = new GridEXFormatStyle();
			objFormatStyle.BackColor = Color_Sorting;
			if (grdAllRecords.RowCount < TopValues_Sorting)
			{
				TopValues_Sorting = grdAllRecords.RowCount;
			}
			RowIndex = "";
			int num8 = TopValues_Sorting - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num4 = num8;
				if (num10 > num4)
				{
					break;
				}
				if (grdAllRecords.GetRow(num9).RowType == RowType.Record)
				{
					RowIndex = Conversions.ToString(grdAllRecords.GetRow(num9).Cells[0].Value);
					GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns[0], ConditionOperator.Equal, RowIndex);
					gridEXFormatCondition.FormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
					gridEXFormatCondition.FormatStyle.BackColor = Color_Sorting;
					grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
				}
				num9++;
			}
			RowIndex = Strings.Mid(RowIndex, 2, Strings.Len(RowIndex));
			grdAllRecords.Refetch();
			TopValues_Sorting = 0;
			grdAllRecords.RootTable.SortKeys.Remove(gridEXSortKey);
			grdAllRecords.RootTable.SortKeys.AddRange(array);
			grdAllRecords.RootTable.Groups.AddRange(array2);
		}
	}

	private void btnShowShopName_Click(object sender, EventArgs e)
	{
		chkShopName = true;
		if (grdAllRecords.RecordCount == 0 || grdAllRecords.RootTable.Columns.Count <= 0)
		{
			return;
		}
		DataTable dataTable = (DataTable)grdAllRecords.DataSource;
		int num = ((mobjControlList["Show_only_stock"] != null) ? 3 : ((!chkClosing.Checked) ? 3 : 5));
		checked
		{
			int num2 = ((Operators.CompareString(cmbViewOption.SelectedItem.ToString(), "Don't Sum", TextCompare: false) != 0) ? (dataTable.Columns.IndexOf("Product_Item_ID") + 1) : (dataTable.Columns.IndexOf("Product_Item_ID") + 1));
			DataTable all = new ShopDAL().GetAll();
			DataColumn[] columns = new DataColumn[1] { all.Columns["Shop Code"] };
			all.Constraints.Add("PK", columns, primaryKey: true);
			int num3 = grdAllRecords.RootTable.Columns.Count - num;
			int num4 = num2;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				string text = Strings.Mid(grdAllRecords.RootTable.Columns[num4].Caption, 1, Strings.InStr(grdAllRecords.RootTable.Columns[num4].Caption, "-"));
				if (text.Length != 0)
				{
					text = Strings.Mid(text, 1, text.Length - 1);
					DataRow dataRow = all.Rows.Find(text);
					if (dataRow != null)
					{
						string text2 = dataRow["Shop Name"].ToString();
						if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num4].Caption, 4), "-Qty", TextCompare: false) == 0)
						{
							text2 += "-Qty";
						}
						else if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num4].Caption, 4), "-Val", TextCompare: false) == 0)
						{
							text2 += "-Val";
						}
						else if (Operators.CompareString(Strings.Right(dataTable.Columns[num4].ColumnName, 7), "-ST Qty", TextCompare: false) == 0)
						{
							text2 += "-ST Qty";
						}
						else if (Operators.CompareString(Strings.Right(dataTable.Columns[num4].ColumnName, 7), "-ST Val", TextCompare: false) == 0)
						{
							text2 += "-ST Val";
						}
						grdAllRecords.RootTable.Columns[num4].Caption = text2;
					}
				}
				num4++;
			}
		}
	}

	private void grdAllRecords_CellEditCanceled(object sender, ColumnActionEventArgs e)
	{
	}

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		if (((grdAllRecords.GetRow().RowType == RowType.TotalRow) | (grdAllRecords.GetRow().RowType == RowType.FilterRow)) || chkSummary)
		{
			return;
		}
		int col = grdAllRecords.Col;
		int shopID = 0;
		DALReports dALReports = new DALReports();
		int index = grdAllRecords.RootTable.Columns["Product_item_id"].Index;
		int num = (((mobjControlList["Show_only_stock"] == null || !chkClosing.Checked) && 0 == 0) ? (((mobjControlList["Show_only_stock"] == null || chkClosing.Checked) && 0 == 0) ? grdAllRecords.RootTable.Columns["Total Sales Qty"].Index : grdAllRecords.RootTable.Columns["Price"].Index) : grdAllRecords.RootTable.Columns["Total Stock Qty"].Index);
		if ((grdAllRecords.Col > index) & (grdAllRecords.Col < num))
		{
			string[] array = grdAllRecords.RootTable.Columns[grdAllRecords.Col].Caption.ToString().Split('-');
			string text = array[0];
			DataRow dataRow = ((!chkShopName) ? dALReports.ReturnDataRow("select shop_id from tbldefshops where shop_code='" + text + "'") : dALReports.ReturnDataRow("select shop_id from tbldefshops where shop_name='" + text + "'"));
			shopID = Conversions.ToInteger(dataRow[0]);
		}
		NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmProductPurchaseHistory.Name);
		if ((formSecurityControls["Purchase"] != null) | (formSecurityControls["Sale"] != null) | (formSecurityControls["ProductInfo"] != null))
		{
			ModUtlGlobalFunctions.ShowProgressBar("Sale and Purchase history.");
			frmProductPurchaseHistory frmProductPurchaseHistory2 = new frmProductPurchaseHistory();
			frmProductPurchaseHistory2.ItemID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[grdAllRecords.RootTable.Columns["Product_item_id"].Index].Text);
			frmProductPurchaseHistory2.ShopID = shopID;
			frmProductPurchaseHistory2.CustomerID = 0;
			frmProductPurchaseHistory2.Condition = true;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmProductPurchaseHistory2, frmProductPurchaseHistory2.Name);
			frmProductPurchaseHistory2.tabProductHistory.SelectedTab = frmProductPurchaseHistory2.tabpgSales;
			if (formSecurityControls["Purchase"] == null)
			{
				frmProductPurchaseHistory2.tabProductHistory.TabPages.Remove(frmProductPurchaseHistory2.tabpgPurchase);
			}
			if (formSecurityControls["Sale"] == null)
			{
				frmProductPurchaseHistory2.tabProductHistory.TabPages.Remove(frmProductPurchaseHistory2.tabpgSales);
			}
			if (formSecurityControls["ProductInfo"] == null)
			{
				frmProductPurchaseHistory2.tabProductHistory.TabPages.Remove(frmProductPurchaseHistory2.tabpgProduct);
			}
			ModUtlGlobalFunctions.EndProgressBar();
			frmProductPurchaseHistory2.ShowDialog();
		}
	}

	private void BtnSetHeight_Click(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.RootTable.HeaderLines = Convert.ToInt16(txtHeaderHeight.Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtHeaderHeight_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtHeaderHeight.Text))
			{
				txtHeaderHeight.Text = "";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnResetHeight_Click(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.RootTable.HeaderLines = 2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyGridSettingsSummary(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.HeaderLines = 2;
				int num = grdAllRecords.RootTable.Columns.Count - 1;
				int num2 = 3;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num2].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[num2].TextAlignment = TextAlignment.Far;
					num2++;
				}
				if (grdAllRecords.RecordCount > 0)
				{
					grdAllRecords.Row = 0;
				}
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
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
				else
				{
					grdAllRecords.RootTable.Groups.Clear();
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
				grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
				grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
				grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
				grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
				grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
				grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
				grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
				grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
				grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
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
