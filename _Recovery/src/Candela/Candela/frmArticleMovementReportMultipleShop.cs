using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmArticleMovementReportMultipleShop : Form, IGeneral
{
	private enum GridCol
	{
		colProductID,
		colProductItemID,
		colProductNumber,
		colGroup,
		colCategory,
		colSubCategory,
		ColProductCode,
		ColProductName,
		ColSize,
		ColColor,
		colRetailPrice,
		colCostPrice,
		colOpeningStock,
		colOpeningAmount,
		colOpeningbAmount,
		colStockIn,
		colStockInAmount,
		colStockInbAmount,
		ColStockOut,
		colStockoutAmount,
		colStockoutbAmount,
		colSales,
		colSalesAmount,
		colSalesbAmount,
		colSalesReturn,
		colSalesReturnAmount,
		colSalesReturnbAmount,
		colNetSales,
		colNetSalesAmount,
		colNetSalesbAmount,
		colProductionIn,
		colProductionInAmount,
		colProductionInbAmount,
		colProductionOut,
		colProductionOutAmount,
		colProductionOutbAmount,
		colPhysical,
		colPhysicalAmount,
		colPhysicalbAmount,
		colPriceChange,
		colRateChange,
		colClosingBalance,
		colClosingAmount,
		colClosingbAmount,
		colInTrasitQty,
		colInTransitValue,
		colInTransitCost,
		colNetQty,
		colNetValue,
		colNetCost,
		colGender,
		colLifeType,
		colCalenderSeason,
		colCategoryNew,
		colSubCategoryNew,
		colValueAdditon,
		colPackagingCode,
		colAgeGroup,
		colProductGroup,
		colAcquireType,
		colManufactureType,
		colPurchaseType,
		colCostType,
		colLineItem
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("UitabControl")]
	private TabControl _UitabControl;

	[AccessedThroughProperty("tabCriteria")]
	private TabPage _tabCriteria;

	[AccessedThroughProperty("btnGenerateButton")]
	private Button _btnGenerateButton;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("UilstShop")]
	private uiListControl _UilstShop;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("dtToDate")]
	private DateTimePicker _dtToDate;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("dtFromDate")]
	private DateTimePicker _dtFromDate;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("uiReportCriteria")]
	private uiCtrlReportCriteria _uiReportCriteria;

	[AccessedThroughProperty("tabResult")]
	private TabPage _tabResult;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("grpView")]
	private GroupBox _grpView;

	[AccessedThroughProperty("optBothView")]
	private RadioButton _optBothView;

	[AccessedThroughProperty("optCost")]
	private RadioButton _optCost;

	[AccessedThroughProperty("optRetail")]
	private RadioButton _optRetail;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("optBoth")]
	private RadioButton _optBoth;

	[AccessedThroughProperty("optAmount")]
	private RadioButton _optAmount;

	[AccessedThroughProperty("optQuantity")]
	private RadioButton _optQuantity;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("optSummary")]
	private RadioButton _optSummary;

	[AccessedThroughProperty("optProductDetail")]
	private RadioButton _optProductDetail;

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

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnDeleteRowsEmpty")]
	private Button _btnDeleteRowsEmpty;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("optOld")]
	private RadioButton _optOld;

	[AccessedThroughProperty("optNew")]
	private RadioButton _optNew;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("btnGridFormat")]
	private Button _btnGridFormat;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("chkOptimize")]
	private CheckBox _chkOptimize;

	[AccessedThroughProperty("chkInTransit")]
	private CheckBox _chkInTransit;

	[AccessedThroughProperty("chkPurchaseWOTax")]
	private CheckBox _chkPurchaseWOTax;

	private NameValueCollection mobjControlList;

	private DataTable ObjResult;

	private bool blnReportGenerated;

	private int TopValues_Sorting;

	private Color Color_Sorting;

	private GridEXFormatStyle objFormatStyle;

	private int SelectedColumn;

	private string RowIndex;

	internal virtual TabControl UitabControl
	{
		[DebuggerNonUserCode]
		get
		{
			return _UitabControl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = UitabControl_Selecting;
			if (_UitabControl != null)
			{
				_UitabControl.Selecting -= value2;
			}
			_UitabControl = value;
			if (_UitabControl != null)
			{
				_UitabControl.Selecting += value2;
			}
		}
	}

	internal virtual TabPage tabCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabCriteria = value;
		}
	}

	internal virtual Button btnGenerateButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateButton_Click;
			if (_btnGenerateButton != null)
			{
				_btnGenerateButton.Click -= value2;
			}
			_btnGenerateButton = value;
			if (_btnGenerateButton != null)
			{
				_btnGenerateButton.Click += value2;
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

	internal virtual uiListControl UilstShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _UilstShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UilstShop = value;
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

	internal virtual DateTimePicker dtToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtToDate = value;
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

	internal virtual DateTimePicker dtFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtFromDate = value;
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

	internal virtual uiCtrlReportCriteria uiReportCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiReportCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uiReportCriteria = value;
		}
	}

	internal virtual TabPage tabResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabResult = value;
		}
	}

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
		}
	}

	internal virtual GroupBox grpView
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpView = value;
		}
	}

	internal virtual RadioButton optBothView
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBothView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optQuantity_CheckedChanged;
			if (_optBothView != null)
			{
				_optBothView.CheckedChanged -= value2;
			}
			_optBothView = value;
			if (_optBothView != null)
			{
				_optBothView.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optQuantity_CheckedChanged;
			if (_optCost != null)
			{
				_optCost.CheckedChanged -= value2;
			}
			_optCost = value;
			if (_optCost != null)
			{
				_optCost.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optRetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optQuantity_CheckedChanged;
			if (_optRetail != null)
			{
				_optRetail.CheckedChanged -= value2;
			}
			_optRetail = value;
			if (_optRetail != null)
			{
				_optRetail.CheckedChanged += value2;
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

	internal virtual GroupBox GroupBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox14 = value;
		}
	}

	internal virtual RadioButton optBoth
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBoth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optQuantity_CheckedChanged;
			if (_optBoth != null)
			{
				_optBoth.CheckedChanged -= value2;
			}
			_optBoth = value;
			if (_optBoth != null)
			{
				_optBoth.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optQuantity_CheckedChanged;
			if (_optAmount != null)
			{
				_optAmount.CheckedChanged -= value2;
			}
			_optAmount = value;
			if (_optAmount != null)
			{
				_optAmount.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optQuantity
	{
		[DebuggerNonUserCode]
		get
		{
			return _optQuantity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optQuantity_CheckedChanged;
			if (_optQuantity != null)
			{
				_optQuantity.CheckedChanged -= value2;
			}
			_optQuantity = value;
			if (_optQuantity != null)
			{
				_optQuantity.CheckedChanged += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar = value;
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

	internal virtual RadioButton optSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optSummary_CheckedChanged;
			if (_optSummary != null)
			{
				_optSummary.CheckedChanged -= value2;
			}
			_optSummary = value;
			if (_optSummary != null)
			{
				_optSummary.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optProductDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _optProductDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optProductDetail_CheckedChanged;
			if (_optProductDetail != null)
			{
				_optProductDetail.CheckedChanged -= value2;
			}
			_optProductDetail = value;
			if (_optProductDetail != null)
			{
				_optProductDetail.CheckedChanged += value2;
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

	internal virtual Button btnDeleteRowsEmpty
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeleteRowsEmpty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeleteRowsEmpty_Click;
			if (_btnDeleteRowsEmpty != null)
			{
				_btnDeleteRowsEmpty.Click -= value2;
			}
			_btnDeleteRowsEmpty = value;
			if (_btnDeleteRowsEmpty != null)
			{
				_btnDeleteRowsEmpty.Click += value2;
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
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual RadioButton optOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optOld = value;
		}
	}

	internal virtual RadioButton optNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _optNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optNew = value;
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

	internal virtual CheckBox chkInTransit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkInTransit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkInTransit = value;
		}
	}

	internal virtual CheckBox chkPurchaseWOTax
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchaseWOTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPurchaseWOTax = value;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmArticleMovementReportMultipleShop));
		this.UitabControl = new System.Windows.Forms.TabControl();
		this.tabCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateButton = new System.Windows.Forms.Button();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.optNew = new System.Windows.Forms.RadioButton();
		this.optOld = new System.Windows.Forms.RadioButton();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.dtToDate = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.chkPurchaseWOTax = new System.Windows.Forms.CheckBox();
		this.chkInTransit = new System.Windows.Forms.CheckBox();
		this.tabResult = new System.Windows.Forms.TabPage();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.btnGridFormat = new System.Windows.Forms.Button();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.btnDeleteRowsEmpty = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.optSummary = new System.Windows.Forms.RadioButton();
		this.optProductDetail = new System.Windows.Forms.RadioButton();
		this.grpView = new System.Windows.Forms.GroupBox();
		this.optBothView = new System.Windows.Forms.RadioButton();
		this.optCost = new System.Windows.Forms.RadioButton();
		this.optRetail = new System.Windows.Forms.RadioButton();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.optBoth = new System.Windows.Forms.RadioButton();
		this.optAmount = new System.Windows.Forms.RadioButton();
		this.optQuantity = new System.Windows.Forms.RadioButton();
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
		this.Label1 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.uiReportCriteria = new Candela.uiCtrlReportCriteria();
		this.UilstShop = new Candela.uiListControl();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.UitabControl.SuspendLayout();
		this.tabCriteria.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.tabResult.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpView.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox14.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.UitabControl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.UitabControl.Controls.Add(this.tabCriteria);
		this.UitabControl.Controls.Add(this.tabResult);
		System.Windows.Forms.TabControl uitabControl = this.UitabControl;
		System.Drawing.Point location = new System.Drawing.Point(13, 44);
		uitabControl.Location = location;
		System.Windows.Forms.TabControl uitabControl2 = this.UitabControl;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		uitabControl2.Margin = margin;
		this.UitabControl.Name = "UitabControl";
		System.Windows.Forms.TabControl uitabControl3 = this.UitabControl;
		location = new System.Drawing.Point(0, 0);
		uitabControl3.Padding = location;
		this.UitabControl.SelectedIndex = 0;
		System.Windows.Forms.TabControl uitabControl4 = this.UitabControl;
		System.Drawing.Size size = new System.Drawing.Size(1013, 512);
		uitabControl4.Size = size;
		this.UitabControl.TabIndex = 13;
		this.tabCriteria.Controls.Add(this.btnGenerateButton);
		this.tabCriteria.Controls.Add(this.GroupBox5);
		this.tabCriteria.Controls.Add(this.GroupBox7);
		this.tabCriteria.Controls.Add(this.GroupBox10);
		System.Windows.Forms.TabPage tabPage = this.tabCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		System.Windows.Forms.TabPage tabPage2 = this.tabCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPage2.Margin = margin;
		this.tabCriteria.Name = "tabCriteria";
		System.Windows.Forms.TabPage tabPage3 = this.tabCriteria;
		size = new System.Drawing.Size(1005, 486);
		tabPage3.Size = size;
		this.tabCriteria.TabIndex = 0;
		this.tabCriteria.Text = "Criteria";
		this.tabCriteria.UseVisualStyleBackColor = true;
		this.btnGenerateButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnGenerateButton;
		location = new System.Drawing.Point(777, 445);
		button.Location = location;
		this.btnGenerateButton.Name = "btnGenerateButton";
		System.Windows.Forms.Button button2 = this.btnGenerateButton;
		size = new System.Drawing.Size(222, 39);
		button2.Size = size;
		this.btnGenerateButton.TabIndex = 5;
		this.btnGenerateButton.Text = "Generate Report >>>>>>";
		this.btnGenerateButton.UseVisualStyleBackColor = true;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.chkProductGroup);
		this.GroupBox5.Controls.Add(this.UilstShop);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox5;
		location = new System.Drawing.Point(776, 6);
		groupBox.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox5;
		size = new System.Drawing.Size(233, 435);
		groupBox2.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.chkProductGroup.AutoSize = true;
		this.chkProductGroup.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(6, 410);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(131, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 12;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.GroupBox1);
		this.GroupBox7.Controls.Add(this.GroupBox9);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox7;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox7;
		size = new System.Drawing.Size(765, 64);
		groupBox4.Size = size;
		this.GroupBox7.TabIndex = 0;
		this.GroupBox7.TabStop = false;
		this.GroupBox1.Controls.Add(this.optNew);
		this.GroupBox1.Controls.Add(this.optOld);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(623, 14);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(135, 42);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Calculation Method";
		this.GroupBox1.Visible = false;
		this.optNew.AutoSize = true;
		this.optNew.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.optNew;
		location = new System.Drawing.Point(26, 19);
		radioButton.Location = location;
		this.optNew.Name = "optNew";
		System.Windows.Forms.RadioButton radioButton2 = this.optNew;
		size = new System.Drawing.Size(47, 17);
		radioButton2.Size = size;
		this.optNew.TabIndex = 1;
		this.optNew.TabStop = true;
		this.optNew.Text = "New";
		this.optNew.UseVisualStyleBackColor = true;
		this.optOld.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optOld;
		location = new System.Drawing.Point(79, 19);
		radioButton3.Location = location;
		this.optOld.Name = "optOld";
		System.Windows.Forms.RadioButton radioButton4 = this.optOld;
		size = new System.Drawing.Size(41, 17);
		radioButton4.Size = size;
		this.optOld.TabIndex = 1;
		this.optOld.Text = "Old";
		this.optOld.UseVisualStyleBackColor = true;
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.dtToDate);
		this.GroupBox9.Controls.Add(this.Label2);
		this.GroupBox9.Controls.Add(this.dtFromDate);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox9;
		location = new System.Drawing.Point(9, 9);
		groupBox7.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox9;
		size = new System.Drawing.Size(250, 43);
		groupBox8.Size = size;
		this.GroupBox9.TabIndex = 0;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Date Range";
		this.dtToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtToDate;
		location = new System.Drawing.Point(123, 17);
		dateTimePicker.Location = location;
		this.dtToDate.Name = "dtToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtToDate.TabIndex = 2;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtToDate;
		System.DateTime value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker3.Value = value;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(106, 16);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "_";
		this.dtFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker4.Location = location;
		this.dtFromDate.Name = "dtFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker5.Size = size;
		this.dtFromDate.TabIndex = 0;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtFromDate;
		value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker6.Value = value;
		this.GroupBox10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox10.Controls.Add(this.chkPurchaseWOTax);
		this.GroupBox10.Controls.Add(this.chkInTransit);
		this.GroupBox10.Controls.Add(this.uiReportCriteria);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox10;
		location = new System.Drawing.Point(5, 76);
		groupBox9.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox10;
		size = new System.Drawing.Size(767, 409);
		groupBox10.Size = size;
		this.GroupBox10.TabIndex = 2;
		this.GroupBox10.TabStop = false;
		this.chkPurchaseWOTax.AutoSize = true;
		this.chkPurchaseWOTax.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox3 = this.chkPurchaseWOTax;
		location = new System.Drawing.Point(555, 42);
		checkBox3.Location = location;
		this.chkPurchaseWOTax.Name = "chkPurchaseWOTax";
		System.Windows.Forms.CheckBox checkBox4 = this.chkPurchaseWOTax;
		size = new System.Drawing.Size(203, 17);
		checkBox4.Size = size;
		this.chkPurchaseWOTax.TabIndex = 14;
		this.chkPurchaseWOTax.Text = "Show Purcahase Cost W/O Tax";
		this.chkPurchaseWOTax.UseVisualStyleBackColor = true;
		this.chkInTransit.AutoSize = true;
		this.chkInTransit.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox5 = this.chkInTransit;
		location = new System.Drawing.Point(555, 19);
		checkBox5.Location = location;
		this.chkInTransit.Name = "chkInTransit";
		System.Windows.Forms.CheckBox checkBox6 = this.chkInTransit;
		size = new System.Drawing.Size(151, 17);
		checkBox6.Size = size;
		this.chkInTransit.TabIndex = 13;
		this.chkInTransit.Text = "Show In Transit Stock";
		this.chkInTransit.UseVisualStyleBackColor = true;
		this.tabResult.Controls.Add(this.GroupBox11);
		System.Windows.Forms.TabPage tabPage4 = this.tabResult;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabResult.Name = "tabResult";
		System.Windows.Forms.TabPage tabPage5 = this.tabResult;
		size = new System.Drawing.Size(1005, 486);
		tabPage5.Size = size;
		this.tabResult.TabIndex = 1;
		this.tabResult.Text = "Result";
		this.tabResult.UseVisualStyleBackColor = true;
		this.GroupBox11.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox11.Controls.Add(this.btnGridFormat);
		this.GroupBox11.Controls.Add(this.chkProductDetail);
		this.GroupBox11.Controls.Add(this.Button1);
		this.GroupBox11.Controls.Add(this.btnDeleteRowsEmpty);
		this.GroupBox11.Controls.Add(this.GroupBox3);
		this.GroupBox11.Controls.Add(this.grpView);
		this.GroupBox11.Controls.Add(this.grdAllRecords);
		this.GroupBox11.Controls.Add(this.GroupBox14);
		this.GroupBox11.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox11.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox11;
		location = new System.Drawing.Point(3, 3);
		groupBox11.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox11;
		size = new System.Drawing.Size(1011, 497);
		groupBox12.Size = size;
		this.GroupBox11.TabIndex = 0;
		this.GroupBox11.TabStop = false;
		this.btnGridFormat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnGridFormat;
		location = new System.Drawing.Point(727, 67);
		button3.Location = location;
		this.btnGridFormat.Name = "btnGridFormat";
		System.Windows.Forms.Button button4 = this.btnGridFormat;
		size = new System.Drawing.Size(107, 23);
		button4.Size = size;
		this.btnGridFormat.TabIndex = 10;
		this.btnGridFormat.Text = "Highlight Data";
		this.btnGridFormat.UseVisualStyleBackColor = true;
		this.chkProductDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.CheckBox checkBox7 = this.chkProductDetail;
		location = new System.Drawing.Point(874, 80);
		checkBox7.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox8 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 18);
		checkBox8.Size = size;
		this.chkProductDetail.TabIndex = 9;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.Button1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.Button1;
		location = new System.Drawing.Point(730, 440);
		button5.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button6 = this.Button1;
		size = new System.Drawing.Size(134, 35);
		button6.Size = size;
		this.Button1.TabIndex = 8;
		this.Button1.Text = "Hide Zero Cols";
		this.Button1.UseVisualStyleBackColor = true;
		this.btnDeleteRowsEmpty.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnDeleteRowsEmpty;
		location = new System.Drawing.Point(865, 440);
		button7.Location = location;
		this.btnDeleteRowsEmpty.Name = "btnDeleteRowsEmpty";
		System.Windows.Forms.Button button8 = this.btnDeleteRowsEmpty;
		size = new System.Drawing.Size(134, 35);
		button8.Size = size;
		this.btnDeleteRowsEmpty.TabIndex = 7;
		this.btnDeleteRowsEmpty.Text = "Delete Empty Rows";
		this.btnDeleteRowsEmpty.UseVisualStyleBackColor = true;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.optSummary);
		this.GroupBox3.Controls.Add(this.optProductDetail);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox3;
		location = new System.Drawing.Point(6, 53);
		groupBox13.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox3;
		size = new System.Drawing.Size(216, 45);
		groupBox14.Size = size;
		this.GroupBox3.TabIndex = 6;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Report Type";
		this.optSummary.AutoSize = true;
		this.optSummary.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton5 = this.optSummary;
		location = new System.Drawing.Point(126, 19);
		radioButton5.Location = location;
		this.optSummary.Name = "optSummary";
		System.Windows.Forms.RadioButton radioButton6 = this.optSummary;
		size = new System.Drawing.Size(81, 17);
		radioButton6.Size = size;
		this.optSummary.TabIndex = 1;
		this.optSummary.Text = "Summary";
		this.optSummary.UseVisualStyleBackColor = true;
		this.optProductDetail.AutoSize = true;
		this.optProductDetail.Checked = true;
		this.optProductDetail.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton7 = this.optProductDetail;
		location = new System.Drawing.Point(15, 19);
		radioButton7.Location = location;
		this.optProductDetail.Name = "optProductDetail";
		System.Windows.Forms.RadioButton radioButton8 = this.optProductDetail;
		size = new System.Drawing.Size(105, 17);
		radioButton8.Size = size;
		this.optProductDetail.TabIndex = 0;
		this.optProductDetail.TabStop = true;
		this.optProductDetail.Text = "Product Detail";
		this.optProductDetail.UseVisualStyleBackColor = true;
		this.grpView.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grpView.BackColor = System.Drawing.SystemColors.Control;
		this.grpView.Controls.Add(this.optBothView);
		this.grpView.Controls.Add(this.optCost);
		this.grpView.Controls.Add(this.optRetail);
		System.Windows.Forms.GroupBox groupBox15 = this.grpView;
		location = new System.Drawing.Point(483, 53);
		groupBox15.Location = location;
		this.grpView.Name = "grpView";
		System.Windows.Forms.GroupBox groupBox16 = this.grpView;
		size = new System.Drawing.Size(216, 45);
		groupBox16.Size = size;
		this.grpView.TabIndex = 3;
		this.grpView.TabStop = false;
		this.grpView.Text = "View Option";
		this.optBothView.AutoSize = true;
		this.optBothView.Checked = true;
		this.optBothView.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton9 = this.optBothView;
		location = new System.Drawing.Point(153, 19);
		radioButton9.Location = location;
		this.optBothView.Name = "optBothView";
		System.Windows.Forms.RadioButton radioButton10 = this.optBothView;
		size = new System.Drawing.Size(51, 17);
		radioButton10.Size = size;
		this.optBothView.TabIndex = 2;
		this.optBothView.TabStop = true;
		this.optBothView.Text = "Both";
		this.optBothView.UseVisualStyleBackColor = true;
		this.optCost.AutoSize = true;
		this.optCost.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton11 = this.optCost;
		location = new System.Drawing.Point(87, 19);
		radioButton11.Location = location;
		this.optCost.Name = "optCost";
		System.Windows.Forms.RadioButton radioButton12 = this.optCost;
		size = new System.Drawing.Size(51, 17);
		radioButton12.Size = size;
		this.optCost.TabIndex = 1;
		this.optCost.Text = "Cost";
		this.optCost.UseVisualStyleBackColor = true;
		this.optRetail.AutoSize = true;
		this.optRetail.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton13 = this.optRetail;
		location = new System.Drawing.Point(15, 19);
		radioButton13.Location = location;
		this.optRetail.Name = "optRetail";
		System.Windows.Forms.RadioButton radioButton14 = this.optRetail;
		size = new System.Drawing.Size(57, 17);
		radioButton14.Size = size;
		this.optRetail.TabIndex = 0;
		this.optRetail.Text = "Retail";
		this.optRetail.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.AlternatingColors = true;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Verdana", 8.25f);
		this.grdAllRecords.FrozenColumns = 11;
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 104);
		gridEX.Location = location;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX2.Margin = margin;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		size = new System.Drawing.Size(990, 330);
		gridEX3.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox14.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox14.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox14.Controls.Add(this.optBoth);
		this.GroupBox14.Controls.Add(this.optAmount);
		this.GroupBox14.Controls.Add(this.optQuantity);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox14;
		location = new System.Drawing.Point(228, 53);
		groupBox17.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox14;
		size = new System.Drawing.Size(251, 45);
		groupBox18.Size = size;
		this.GroupBox14.TabIndex = 0;
		this.GroupBox14.TabStop = false;
		this.GroupBox14.Text = "Report Detail";
		this.optBoth.AutoSize = true;
		this.optBoth.Checked = true;
		this.optBoth.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton15 = this.optBoth;
		location = new System.Drawing.Point(185, 19);
		radioButton15.Location = location;
		this.optBoth.Name = "optBoth";
		System.Windows.Forms.RadioButton radioButton16 = this.optBoth;
		size = new System.Drawing.Size(51, 17);
		radioButton16.Size = size;
		this.optBoth.TabIndex = 2;
		this.optBoth.TabStop = true;
		this.optBoth.Text = "Both";
		this.optBoth.UseVisualStyleBackColor = true;
		this.optAmount.AutoSize = true;
		this.optAmount.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton17 = this.optAmount;
		location = new System.Drawing.Point(102, 19);
		radioButton17.Location = location;
		this.optAmount.Name = "optAmount";
		System.Windows.Forms.RadioButton radioButton18 = this.optAmount;
		size = new System.Drawing.Size(69, 17);
		radioButton18.Size = size;
		this.optAmount.TabIndex = 1;
		this.optAmount.Text = "Amount";
		this.optAmount.UseVisualStyleBackColor = true;
		this.optQuantity.AutoSize = true;
		this.optQuantity.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton19 = this.optQuantity;
		location = new System.Drawing.Point(15, 19);
		radioButton19.Location = location;
		this.optQuantity.Name = "optQuantity";
		System.Windows.Forms.RadioButton radioButton20 = this.optQuantity;
		size = new System.Drawing.Size(73, 17);
		radioButton20.Size = size;
		this.optQuantity.TabIndex = 0;
		this.optQuantity.Text = "Quantity";
		this.optQuantity.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1026, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 14;
		this.chkOptimize.AutoSize = true;
		this.chkOptimize.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox9 = this.chkOptimize;
		location = new System.Drawing.Point(828, 17);
		checkBox9.Location = location;
		this.chkOptimize.Name = "chkOptimize";
		System.Windows.Forms.CheckBox checkBox10 = this.chkOptimize;
		size = new System.Drawing.Size(115, 17);
		checkBox10.Size = size;
		this.chkOptimize.TabIndex = 17;
		this.chkOptimize.Text = "Optimize Query";
		this.chkOptimize.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 16;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button11.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 7;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button13.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button15.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button16 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnDelete;
		location = new System.Drawing.Point(511, -1);
		button17.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button18 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnDelete.TabIndex = 14;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button19.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 9;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button21.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button22 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnUpdate.TabIndex = 13;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button23.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button24 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnLast.TabIndex = 10;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button25.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button26 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnSave.TabIndex = 12;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button27.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button28 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnNew.TabIndex = 11;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(9, 9);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(693, 24);
		label4.Size = size;
		this.Label1.TabIndex = 15;
		this.Label1.Text = "E - 17 Article Movement Report for Single Shop";
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.Label1);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 0);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1026, 41);
		panel5.Size = size;
		this.Panel2.TabIndex = 17;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = this.uiReportCriteria;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(791, 42);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = this.UilstShop;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(235, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 16;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.uiReportCriteria.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.uiReportCriteria.BackColor = System.Drawing.Color.Transparent;
		this.uiReportCriteria.EnableSizeAndColor = true;
		this.uiReportCriteria.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.uiReportCriteria.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj = this.uiReportCriteria;
		location = new System.Drawing.Point(6, 19);
		obj.Location = location;
		this.uiReportCriteria.Name = "uiReportCriteria";
		this.uiReportCriteria.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.uiReportCriteria;
		size = new System.Drawing.Size(752, 386);
		obj2.Size = size;
		this.uiReportCriteria.TabIndex = 0;
		this.uiReportCriteria.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.UilstShop.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UilstShop.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.UilstShop.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UilstShop.BackColor = System.Drawing.Color.Transparent;
		this.UilstShop.disableWhenChecked = false;
		this.UilstShop.FBREnabled = false;
		this.UilstShop.HeadingLabelName = null;
		this.UilstShop.HeadingText = "Shop Info";
		Candela.uiListControl uilstShop = this.UilstShop;
		location = new System.Drawing.Point(6, 8);
		uilstShop.Location = location;
		this.UilstShop.Name = "UilstShop";
		this.UilstShop.OnlyActiveShops = false;
		this.UilstShop.OnlyReplicatedShops = false;
		this.UilstShop.ShopOwnerID = null;
		this.UilstShop.ShowAddNewButton = false;
		this.UilstShop.ShowFilterButton = true;
		this.UilstShop.ShowInverse = true;
		this.UilstShop.ShowMagnifierButton = false;
		this.UilstShop.ShowNoCheck = false;
		this.UilstShop.ShowResetAllButton = false;
		this.UilstShop.ShowSelectall = true;
		Candela.uiListControl uilstShop2 = this.UilstShop;
		size = new System.Drawing.Size(217, 386);
		uilstShop2.Size = size;
		this.UilstShop.TabIndex = 0;
		this.UilstShop.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UiCtrlGridBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar obj3 = this.UiCtrlGridBar;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj4 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(998, 28);
		obj4.Size = size;
		this.UiCtrlGridBar.TabIndex = 1;
		this.UiCtrlGridBar.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.UitabControl);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmArticleMovementReportMultipleShop";
		this.Text = "E-17 Article Movement Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.UitabControl.ResumeLayout(false);
		this.tabCriteria.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.tabResult.ResumeLayout(false);
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.grpView.ResumeLayout(false);
		this.grpView.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox14.ResumeLayout(false);
		this.GroupBox14.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Near;
		grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Near;
		grdAllRecords.RootTable.GroupTotals = GroupTotals.Always;
		foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
		{
			column.FormatString = string.Empty;
			if (column.Index >= 10)
			{
				column.TextAlignment = TextAlignment.Far;
			}
			if (column.Index >= 12)
			{
				column.AggregateFunction = AggregateFunction.Sum;
			}
		}
		checked
		{
			grdAllRecords.RootTable.Columns[10].Width *= 2;
			grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString();
			grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString();
			grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
			grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString();
			grdAllRecords.RootTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString()].Caption = global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString();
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
				grdAllRecords.RootTable.Columns[50].Visible = false;
				grdAllRecords.RootTable.Columns[51].Visible = false;
				grdAllRecords.RootTable.Columns[52].Visible = false;
				grdAllRecords.RootTable.Columns[53].Visible = false;
				grdAllRecords.RootTable.Columns[54].Visible = false;
				grdAllRecords.RootTable.Columns[55].Visible = false;
				grdAllRecords.RootTable.Columns[56].Visible = false;
				grdAllRecords.RootTable.Columns[57].Visible = false;
				grdAllRecords.RootTable.Columns[58].Visible = false;
				grdAllRecords.RootTable.Columns[59].Visible = false;
				grdAllRecords.RootTable.Columns[60].Visible = false;
				grdAllRecords.RootTable.Columns[61].Visible = false;
				grdAllRecords.RootTable.Columns[62].Visible = false;
				grdAllRecords.RootTable.Columns[63].Visible = false;
				chkProductDetail_CheckedChanged(null, null);
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[24].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[25].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[26].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[27].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[27].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[28].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[29].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[29].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[30].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[30].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[31].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[31].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[32].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[32].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[33].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[33].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[34].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[34].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[35].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[35].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[36].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[36].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[37].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[37].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[38].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[38].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[39].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[39].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[40].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[40].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[42].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[42].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[41].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[41].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[43].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[43].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].Selectable = true;
			grdAllRecords.RootTable.Columns[9].Selectable = true;
			grdAllRecords.RootTable.Columns[7].Selectable = true;
			grdAllRecords.RootTable.Columns[8].Selectable = true;
			grdAllRecords.RootTable.Columns[10].Selectable = true;
			grdAllRecords.RootTable.Columns[11].Selectable = true;
			if (ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[31].Visible = true;
				grdAllRecords.RootTable.Columns[34].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[11].Visible = false;
				grdAllRecords.RootTable.Columns[31].Visible = false;
				grdAllRecords.RootTable.Columns[34].Visible = false;
			}
			if (Operators.CompareString(mobjControlList["HideVal"], null, TextCompare: false) != 0)
			{
				optQuantity.Checked = true;
				optAmount.Checked = false;
				optAmount.Enabled = false;
				optBoth.Checked = false;
				optBoth.Enabled = false;
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[11].Visible = false;
				optRetail.Checked = false;
				optRetail.Enabled = false;
				optCost.Checked = false;
				optCost.Enabled = false;
				optBothView.Checked = false;
				optBothView.Enabled = false;
			}
			grdAllRecords.RootTable.Columns["HS Code"].Visible = false;
			if (!chkInTransit.Checked)
			{
				grdAllRecords.RootTable.Columns[44].Visible = false;
				grdAllRecords.RootTable.Columns[45].Visible = false;
				grdAllRecords.RootTable.Columns[47].Visible = false;
				grdAllRecords.RootTable.Columns[48].Visible = false;
				grdAllRecords.RootTable.Columns[46].Visible = false;
				grdAllRecords.RootTable.Columns[49].Visible = false;
			}
			else
			{
				grdAllRecords.RootTable.Columns[44].Visible = true;
				grdAllRecords.RootTable.Columns[45].Visible = true;
				grdAllRecords.RootTable.Columns[47].Visible = true;
				grdAllRecords.RootTable.Columns[48].Visible = true;
				grdAllRecords.RootTable.Columns[46].Visible = true;
				grdAllRecords.RootTable.Columns[49].Visible = true;
			}
			grdAllRecords.RootTable.Columns[45].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[48].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[44].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[47].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[45].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[48].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[44].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[47].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[45].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[48].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[44].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[47].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[46].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[49].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[46].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[49].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[46].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[49].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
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
				UiCtrlGridBar.btnExport.Enabled = false;
				UiCtrlGridBar.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar.btnPrint.Enabled = false;
			}
			if (Screen.PrimaryScreen.Bounds.Width > 1024)
			{
				Button button;
				Point location;
				checked
				{
					Panel1.Width = (int)Math.Round((double)Screen.PrimaryScreen.Bounds.Width * 0.99);
					Panel panel = Panel1;
					location = new Point(3, ClientSize.Height - Panel1.Height);
					panel.Location = location;
					button = btnExit;
				}
				location = new Point(checked(Panel1.Width - btnExit.Width - 10), checked(Panel1.Height - btnExit.Height) / 2);
				button.Location = location;
				btnExit.Anchor = AnchorStyles.Right;
				GroupBox groupBox = GroupBox5;
				location = new Point(1100, 5);
				groupBox.Location = location;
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
			UilstShop.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			UilstShop.ConfigureControl();
			UilstShop.ShowMagnifierButton = true;
			UilstShop.ShowResetAllButton = true;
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
		if (uiReportCriteria.BasicLineItemIDs.Length <= 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
			return false;
		}
		if (UilstShop.ListItem.SelectedItems.Count <= 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
			return false;
		}
		if (DateTime.Compare(dtFromDate.Value.Date, dtToDate.Value.Date) > 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
			return false;
		}
		return true;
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
		chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
		chkOptimize.Checked = true;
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

	public frmArticleMovementReportMultipleShop()
	{
		base.KeyDown += frmArticleMovementReportMultipleShop_KeyDown;
		base.Load += frmArticleMovementReportMultipleShop_Load;
		base.Resize += frmArticleMovementReportMultipleShop_Resize;
		base.FormClosing += frmArticleMovementReportMultipleShop_FormClosing;
		__ENCAddToList(this);
		ObjResult = new DataTable();
		SelectedColumn = 0;
		RowIndex = "";
		InitializeComponent();
		FillCombos();
	}

	private void frmArticleMovementReportMultipleShop_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmArticleMovementReportMultipleShop_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls("Save");
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "E-17 Article Movement Report");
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

	private void frmArticleMovementReportMultipleShop_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			uiReportCriteria.ConfigureControl();
			dtToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtFromDate, 1))
			{
				dtFromDate.Value = dtToDate.Value.AddDays(-1.0);
			}
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.ConfigureControl();
			grdAllRecords.RootTable.Columns["Age Group"].Key = global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString();
			grdAllRecords.RootTable.Columns["Gender"].Key = global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString();
			grdAllRecords.RootTable.Columns["Life Type"].Key = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
			grdAllRecords.RootTable.Columns["Value Addition"].Key = global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString();
			grdAllRecords.RootTable.Columns["Packaging Code"].Key = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString();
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
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
				chkInTransit.Visible = false;
			}
			else
			{
				chkInTransit.Visible = true;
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

	private void frmArticleMovementReportMultipleShop_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateButton_Click(object sender, EventArgs e)
	{
		RowIndex = "";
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
		if (!IsValidate())
		{
			return;
		}
		blnReportGenerated = false;
		Cursor = Cursors.WaitCursor;
		optProductDetail.Checked = true;
		ShowResult();
		if (grdAllRecords.RowCount > 0)
		{
			UitabControl.SelectedTab = tabResult;
			UiCtrlGridBar.txtGridTitle.Text = "Article Movement Report for Dated ( " + Strings.Format(dtFromDate.Value.Date, Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat)) + " to " + Strings.Format(dtToDate.Value.Date, Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat)) + " )";
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[3].Visible = false;
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grpView.Visible = false;
				optRetail.Checked = true;
				grdAllRecords.RootTable.Columns[43].Visible = false;
				grdAllRecords.RootTable.Columns[29].Visible = false;
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[38].Visible = false;
				grdAllRecords.RootTable.Columns[32].Visible = false;
				grdAllRecords.RootTable.Columns[35].Visible = false;
				grdAllRecords.RootTable.Columns[23].Visible = false;
				grdAllRecords.RootTable.Columns[26].Visible = false;
				grdAllRecords.RootTable.Columns[17].Visible = false;
				grdAllRecords.RootTable.Columns[17].Visible = false;
				grdAllRecords.RootTable.Columns[20].Visible = false;
			}
		}
		else
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
		}
		Cursor = Cursors.Arrow;
	}

	private void InTrasit()
	{
		DataTable dataTable = (DataTable)grdAllRecords.DataSource;
		checked
		{
			try
			{
				if (dataTable.Rows.Count > 0)
				{
					DataColumn column = new DataColumn("InTransit Qty", typeof(double));
					DataColumn column2 = new DataColumn("Value", typeof(double));
					DataColumn column3 = new DataColumn("NetQty", typeof(double));
					DataColumn column4 = new DataColumn("NetValue", typeof(double));
					DataColumn column5 = new DataColumn("InTransitCost", typeof(double));
					DataColumn column6 = new DataColumn("NetCostValue", typeof(double));
					if (!dataTable.Columns.Contains("InTransit Qty"))
					{
						dataTable.Columns.Add(column);
					}
					if (!dataTable.Columns.Contains("Value"))
					{
						dataTable.Columns.Add(column2);
					}
					if (!dataTable.Columns.Contains("NetQty"))
					{
						dataTable.Columns.Add(column3);
					}
					if (!dataTable.Columns.Contains("NetValue"))
					{
						dataTable.Columns.Add(column4);
					}
					if (!dataTable.Columns.Contains("InTransitCost"))
					{
						dataTable.Columns.Add(column5);
					}
					if (!dataTable.Columns.Contains("NetCostValue"))
					{
						dataTable.Columns.Add(column6);
					}
					string text = "Select Product_item_id,  Product_code,Sizename,Colorname,sum(Qty) as Qty,sum(Value) as Value,sum([Cost Value]) as [Cost Value] from( ";
					text += "SELECT    tblStrItems.product_item_id, tblDefProducts.Product_number AS Product_code , tblDefSizes.field_code AS Sizename, ";
					text += " tblDefCombinitions.field_code AS Colorname, sum(CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR  ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END) AS Qty,";
					text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END ) * (ISNULL(tblStrItems.Product_price, 0))) AS [Value], ";
					text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END ) * (ISNULL(tblStrItems.cost_price, 0))) AS [Cost Value]";
					text += " FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN";
					text += " tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN";
					text += " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN";
					text += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
					text += " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN";
					text += " tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN";
					text += " tblDefShops ON tblStrs.receive_shop_id = tblDefShops.shop_id";
					text += " WHERE     (tblStrs.dispatch_status <> 'Awaited') ";
					text = text + "  AND (tblStrs.dispatch_date <=  '" + Strings.Format(dtToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59' ) ";
					text = text + " And (receive_date is null or receive_date > '" + Strings.Format(dtToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59') ";
					text = text + " AND (tblStrs.receive_shop_id IN (" + UilstShop.SelectedIDs + ")) AND";
					text += " (tblDefProductPrice.end_date IS NULL) AND \r\n";
					text = text + uiReportCriteria.WhereString + "\r\n";
					text += " GROUP BY  tblStrItems.product_item_id, tblDefProducts.Product_number, tblDefSizes.field_code, tblDefCombinitions.field_code,";
					text += " tblDefShops.sort_order, tblDefProducts.sort_order, tblDefSizes.sort_order,tblDefCombinitions.sort_order";
					text += " Union ";
					text += "SELECT    tblStrItems.product_item_id, tblDefProducts.Product_number AS Product_code , tblDefSizes.field_code AS Sizename, ";
					text += " tblDefCombinitions.field_code AS Colorname, sum(CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR  ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END - ISNULL(tblStrItems.receive_quantity, 0)) AS Qty,";
					text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END - ISNULL(tblStrItems.receive_quantity, 0)) * (ISNULL(tblStrItems.Product_price, 0))) AS [Value], ";
					text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END - ISNULL(tblStrItems.receive_quantity, 0)) * (ISNULL(tblStrItems.cost_price, 0))) AS [Cost Value]";
					text += " FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN";
					text += " tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN";
					text += " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN";
					text += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
					text += " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN";
					text += " tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN";
					text += " tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id";
					text += " WHERE     (tblStrs.dispatch_status <> 'Awaited') and (tblStrs.str_status <> 'Close') ";
					text += "     AND (tblStrs.str_status <> 'Open') ";
					text = text + "  AND (tblStrs.dispatch_date <=  '" + Strings.Format(dtToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59' ) ";
					text = text + " And (receive_date is null or receive_date > '" + Strings.Format(dtToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59') ";
					text = text + " AND (tblStrs.dispatch_shop_id IN (" + UilstShop.SelectedIDs + ")) AND";
					text += " (tblDefProductPrice.end_date IS NULL) AND \r\n";
					text = text + uiReportCriteria.WhereString + "\r\n";
					text += " GROUP BY tblStrItems.product_item_id, tblDefProducts.Product_number, tblDefSizes.field_code, tblDefCombinitions.field_code,";
					text += " tblDefProductPrice.product_price, tblDefShops.sort_order, tblDefProducts.sort_order, tblDefSizes.sort_order,tblDefCombinitions.sort_order";
					text += " ) as Intransit  group by  Product_item_id,  Product_code,Sizename,Colorname ORDER BY Product_item_id ";
					DataTable records = new AtsShopInventoryExceedingDal().GetRecords(text);
					if (dataTable.Constraints.Count == 0)
					{
						UniqueConstraint constraint = new UniqueConstraint("PKItemID", dataTable.Columns["Product_item_id"], isPrimaryKey: true);
						dataTable.Constraints.Add(constraint);
					}
					if (records != null && records.Rows.Count > 0)
					{
						foreach (DataRow row in records.Rows)
						{
							DataRow dataRow2 = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(row["product_item_id"]));
							if (dataRow2 != null)
							{
								dataRow2["InTransit Qty"] = RuntimeHelpers.GetObjectValue(row["Qty"]);
								dataRow2["Value"] = RuntimeHelpers.GetObjectValue(row["Value"]);
								dataRow2["InTransitCost"] = RuntimeHelpers.GetObjectValue(row["Cost Value"]);
								dataRow2["NetQty"] = Operators.AddObject(dataRow2["A"], dataRow2["InTransit Qty"]);
								dataRow2["NetValue"] = Operators.AddObject(dataRow2["B"], dataRow2["Value"]);
								dataRow2["NetCostValue"] = Operators.AddObject(dataRow2["C"], row["Cost Value"]);
							}
						}
					}
				}
				DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
				int num = dataTable2.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Conversion.Val(Operators.ConcatenateObject(dataTable2.Rows[num2]["InTransit Qty"], "")) == 0.0)
					{
						dataTable2.Rows[num2]["NetQty"] = dataTable2.Rows[num2]["A"].ToString();
					}
					if (Conversion.Val(Operators.ConcatenateObject(dataTable2.Rows[num2]["Value"], "")) == 0.0)
					{
						dataTable2.Rows[num2]["NetValue"] = dataTable2.Rows[num2]["B"].ToString();
					}
					if (Conversion.Val(Operators.ConcatenateObject(dataTable2.Rows[num2]["InTransit Qty"], "")) == 0.0)
					{
						dataTable2.Rows[num2]["NetCostValue"] = dataTable2.Rows[num2]["C"].ToString();
					}
					num2++;
				}
				grdAllRecords.DataSource = dataTable2;
				grdAllRecords.Refetch();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private string getProductInformation()
	{
		string text = uiReportCriteria.WhereString.Replace("AND tblDefProductPrice.end_date Is Null", "");
		text = text.Replace("tblDefProductPrice", "Price");
		string text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" SELECT tblProductItem.Product_Item_ID, tblDefProducts.Product_number,  IsNull ( tblDefProductGroups.field_name, 'None') AS PGroup, IsNull (tblDefCategory.field_name, 'None') AS Category, IsNull ( tblDefDefects.field_name, 'None' ) AS SubCat, ", Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "TRUE", TextCompare: false) == 0, "tblDefProducts.Product_number AS ProductCode", "case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS ProductCode")), ", tblDefProducts.item_name AS prodname, tblDefSizes.field_code, tblDefCombinitions.field_name AS combname, 0 AS quantity, 0 AS Amount, 0 AS bAmount, ISNULL(Price.product_price, 0) AS product_price, isnull(Production.Rate, 0) AS Avg_Cost_Price, ISNULL(OpeningPrice.OpPrice, 0) AS OpPrice "), " , isnull(tbldeflineitems.IsServiceLineItem,0) as ServiceLineItem FROM   tblProductItem INNER JOIN tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN "), " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "), " LEFT OUTER JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id  LEFT OUTER JOIN  tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                  tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id "), " LEFT OUTER JOIN (SELECT ROUND(ISNULL(SUM(transfer_quantity * Product_Unit_Price) / (CASE WHEN SUM(transfer_quantity) = 0 THEN 1 ELSE SUM(transfer_quantity) END), 0), 2) AS Rate, Product_Item_ID "), " FROM dbo.tblProductionInventory WHERE (transaction_date <= '"), Strings.Format(dtToDate.Value.Date, "yyyy-MM-dd")), " 23:59:59') GROUP BY Product_Item_ID) Production ON dbo.tblProductItem.Product_Item_ID = Production.Product_Item_ID "), " LEFT OUTER JOIN "), " ( Select tblDefProductPrice.product_item_id, tblDefProductPrice.product_price From tblDefProductPrice, "), " ( Select Max(start_date) start_date, Product_Item_ID From tblDefProductPrice WHERE "), " ( start_date <=  '"), Strings.Format(dtToDate.Value.Date, "yyyy-MM-dd")), " 23:59:59') "), "   Group By Product_Item_ID) Pricee Where Pricee.Product_Item_Id = tblDefProductPrice.Product_Item_ID And tblDefProductPrice.start_date = Pricee.start_date "), " ) AS Price ON dbo.tblProductItem.Product_Item_ID = Price.product_item_id "), " LEFT OUTER JOIN "), " ( Select tblDefProductPrice.product_item_id, tblDefProductPrice.product_price as OpPrice From tblDefProductPrice, "), " ( Select Max(start_date) start_date, Product_Item_ID From "), " tblDefProductPrice WHERE ( start_date <  '"), Strings.Format(dtFromDate.Value.Date, "yyyy-MM-dd")), " 00:00:00') "), " Group By Product_Item_ID ) Price "), " Where Price.Product_Item_Id = tblDefProductPrice.Product_Item_ID "), " AND tblDefProductPrice.start_date = price.start_date ) AS OpeningPrice  "), " ON dbo.tblProductItem.Product_Item_ID = OpeningPrice.product_item_id "), " WHERE 1 = 1 AND "), text), "  "), "  "));
		string text3 = "select distinct tblProductItem.product_item_id, case when (Isnull(Cost, 0) <> 0) then Isnull(Cost, 0) else tblproductitem.avg_cost_price end as Rate from (  select * from(   SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.WeightedAvgCost,0) as Cost   FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id  inner Join ((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,  dbo.tblProductionInventory.Product_Item_ID  FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id  Where tblProductionInventory.batch_type = 'Purchase' and tblSupplierInvoice.invoice_date <='" + Strings.Format(dtToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59'  GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and  latestinv.InvDate=DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblProductionInventory.batch_type <> 'Return' and tblSupplierInvoice.invoice_date <='" + Strings.Format(dtToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59'  GROUP BY dbo.tblProductionInventory.Product_Item_ID  , dbo.tblProductionInventory.WeightedAvgCost  ) as CostQuery ) as CalculatedCostPrice  right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id";
		string text4 = "  select distinct tblProductItem.product_item_id,    case when (Isnull(Cost, 0) <> 0) then Isnull(Cost, 0) else tblproductitem.avg_cost_price end as OpRate   from (  select * from(     SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,       dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.WeightedAvgCost,0) as Cost     FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON     dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No And dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id   inner Join ((   SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,  dbo.tblProductionInventory.Product_Item_ID    FROM dbo.tblSupplierInvoice INNER JOIN     dbo.tblProductionInventory ON     dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No And dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id   Where tblProductionInventory.batch_type = 'Purchase' and invoice_no <> 'ClosingInv'  and dbo.tblSupplierInvoice.invoice_date <'" + Strings.Format(dtFromDate.Value.Date, "yyyy-MM-dd") + " 00:00:00'   GROUP BY dbo.tblProductionInventory.Product_Item_ID   )) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and    latestinv.InvDate = DateAdd(ms, -DatePart(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)   Where tblProductionInventory.batch_type <> 'Return' and   dbo.tblSupplierInvoice.invoice_date < '" + Strings.Format(dtFromDate.Value.Date, "yyyy-MM-dd") + " 00:00:00'   GROUP BY dbo.tblProductionInventory.Product_Item_ID  , dbo.tblProductionInventory.WeightedAvgCost   ) as CostQuery ) as CalculatedCostPrice     right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  ";
		return "Select ProductInformation.*, CostPrice.Rate, OpCost.OpRate  From ( " + text2 + ") ProductInformation  left outer join (" + text3 + ") CostPrice on ProductInformation.Product_Item_ID = CostPrice.Product_Item_ID  left outer join (" + text4 + ") OpCost on ProductInformation.Product_Item_ID = OpCost.Product_Item_ID ";
	}

	private string funGetStockMovement(string strShopId, DateTime dtStartDate, DateTime dtEndDate)
	{
		string text = " SELECT dbo.tblShopProductInventory.Product_Item_ID, SUM(ISNULL(Phy.PhysicalQty, 0)) AS Phy,  SUM(ISNULL(Production.Production, 0)) AS Production, SUM(ISNULL(ProductionOut.Productionout, 0)) AS ProductionOut,  SUM(ISNULL(SI.STockIn, 0)) AS SI, SUM(ISNULL(SO.STockOut, 0)) AS SO, SUM(ISNULL(S.Sales, 0)) AS Sales, SUM(ISNULL(R.SaleReturns, 0)) AS Retn,  SUM(ISNULL(PHY.PhyAmt,0)) AS PhyAmt, SUM(ISNULL(Production.ProductionAmt, 0)) AS productionAmt, SUM(ISNULL(ProductionOut.ProductionOutAmt, 0))  AS productionOutAmt, SUM(ISNULL(SI.STockInAmt, 0)) AS SIAmt, SUM(ISNULL(SO.StockOutAmt, 0)) AS SOAmt, SUM(ISNULL(S.SalesAmt, 0)) AS SalesAmt,  SUM(ISNULL(R.ReturnAmt, 0)) AS ReturnAmt, SUM(ISNULL(PHY.PhybAmt,0)) AS PhyBAmt, SUM(ISNULL(Production.ProductionbAmt, 0)) AS ProductionBAmt, SUM(ISNULL(ProductionOut.ProductionOutbAmt, 0)) AS ProductionOutBAmt, SUM(ISNULL(SI.STockInbAmt, 0)) AS SIbAmt,  SUM(ISNULL(SO.StockOutbAmt, 0)) AS SObAmrt, SUM(ISNULL(S.SalesbAmt, 0)) AS SalesbAmt, SUM(ISNULL(R.returnbAmt, 0)) AS ReturnbAmt FROM tblShopProductInventory LEFT OUTER JOIN  (SELECT dbo.tblPhysicalInventoryItems.shop_id, tblPhysicalInventoryItems.Product_Item_ID, SUM(dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) AS PhysicalQty, SUM((dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) * dbo.tblPhysicalInventoryItems.Product_price) AS PhyAmt, SUM((dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) * dbo.tblPhysicalInventoryItems.cost_price ) AS PhybAmt  FROM dbo.tblPhysicalInventoryItems  INNER JOIN dbo.tblPhysicalInventoryChecks ON dbo.tblPhysicalInventoryItems.pcheck_id = dbo.tblPhysicalInventoryChecks.pcheck_id AND dbo.tblPhysicalInventoryItems.shop_id = dbo.tblPhysicalInventoryChecks.shop_id  WHERE (tblPhysicalInventoryChecks.check_date BETWEEN  '" + Strings.Format(dtStartDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtEndDate, "yyyy-MM-dd") + " 23:59:59') AND (dbo.tblPhysicalInventoryChecks.shop_id In (" + strShopId + ")) and ( tblPhysicalInventoryChecks.Status = 'Close')  GROUP BY tblPhysicalInventoryItems.Product_Item_ID, dbo.tblPhysicalInventoryItems.shop_id) PHY ON tblShopProductInventory.product_item_id = PHY.product_item_id AND tblShopProductInventory.shop_id = PHY.Shop_ID LEFT OUTER JOIN (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn ,   SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.product_price, 0)) AS STockInAmt,  SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.cost_price, 0)) As STockInbAmt FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_date BETWEEN '" + dtStartDate.ToString("yyyy-MM-dd") + " 00:00:00'  AND  '" + dtEndDate.ToString("yyyy-MM-dd") + " 00:00:00' ) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id In (" + strShopId + "))) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(dbo.tblStrItems.Net_Dispatch_qty), 0) AS StockOut  , (SUM(ISNULL(dbo.tblStrItems.Net_Dispatch_qty, 0) * ISNULL(dbo.tblStrItems.product_price, 0))) AS StockOutAmt, (SUM(ISNULL(dbo.tblStrItems.Net_Dispatch_qty, 0) * ISNULL(dbo.tblStrItems.cost_price, 0))) AS StockOutbAmt  FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id   WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN  '" + dtStartDate.ToString("yyyy-MM-dd") + " 00:00:00'  AND  '" + dtEndDate.ToString("yyyy-MM-dd") + " 00:00:00' ) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id In (" + strShopId + "))) SO  ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID  LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID, tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales ,SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price) AS SalesAmt ,SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost) AS SalesbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSales.sale_date BETWEEN  '" + dtStartDate.ToString("yyyy-MM-dd") + " 00:00:00' AND  '" + dtEndDate.ToString("yyyy-MM-dd") + " 23:59:59' and  (tblSalesLineItems.qty> 0)) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID  HAVING (tblSales.shop_id In (" + strShopId + "))) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns , SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price)*-1 AS ReturnAmt, SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost)   *-1  AS returnbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSales.sale_date  BETWEEN  '" + dtStartDate.ToString("yyyy-MM-dd") + " 00:00:00' AND '" + dtEndDate.ToString("yyyy-MM-dd") + " 23:59:59' AND (tblSalesLineItems.qty< 0)) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id In (" + strShopId + "))) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production , SUM(transfer_quantity * price) AS ProductionAmt , ";
		text = (chkPurchaseWOTax.Checked ? (text + " SUM(transfer_quantity * (product_unit_price - (sale_tax_amount/ case when (isnull(purchase_factor,0)=0) then 1 else purchase_factor end))) AS ProductionbAmt ") : (text + " SUM(transfer_quantity * Product_unit_price) AS ProductionbAmt  "));
		return text + " FROM tblProductionInventory WHERE (transfer_quantity > 0) and (transaction_date BETWEEN '" + dtStartDate.ToString("yyyy-MM-dd") + " 00:00:00' AND '" + dtEndDate.ToString("yyyy-MM-dd") + " 23:59:59' ) GROUP BY shop_id , Product_Item_ID HAVING (shop_id In (" + strShopId + "))) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID LEFT OUTER JOIN  (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Productionout , SUM(transfer_quantity * price) AS ProductionOutAmt , SUM((transfer_quantity / case when( Purchase_factor is null or Purchase_factor = 0)  then 1  else Purchase_factor end) * Product_unit_price) AS ProductionOutbAmt FROM  tblProductionInventory WHERE ( transfer_quantity < 0 ) and  (transaction_date BETWEEN  '" + dtStartDate.ToString("yyyy-MM-dd") + " 00:00:00'  AND  '" + dtEndDate.ToString("yyyy-MM-dd") + " 23:59:59' ) GROUP BY shop_id , Product_Item_ID HAVING (shop_id In (" + strShopId + "))) ProductionOut ON tblShopProductInventory.shop_id = ProductionOut.ShopID AND tblShopProductInventory.Product_Item_ID = ProductionOut.Product_Item_ID  WHERE tblShopProductInventory.shop_id In (" + strShopId + ")  Group By tblShopProductInventory.Product_Item_ID ";
	}

	private void ShowResult()
	{
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				btnExit.Enabled = false;
				DataSet dataSet = new DataSet();
				Application.DoEvents();
				Application.DoEvents();
				DataTable stockOpening = GetStockOpening();
				dataSet.Tables.Add(stockOpening);
				Application.DoEvents();
				string text = "";
				text = " SELECT TOP 100 PERCENT tblProductItem.Product_ID,  ProductActicle.Product_Item_ID,  ProductActicle.PGroup, ProductActicle.Category ProductCategory, ProductActicle.SubCat ProductSubCat,  ProductActicle.Product_number, ProductActicle.ProductCode, ProductActicle.prodname,  ProductActicle.field_code AS [Size], ProductActicle.combname,  ProductActicle.product_price, ProductActicle.Avg_Cost_Price , TransStock.SI, TransStock.SIAmt,  TransStock.SIbAmt, TransStock.SO, TransStock.SOAmt, TransStock.SObAmrt, TransStock.Sales, TransStock.SalesAmt, TransStock.SalesbAmt, TransStock.Retn, TransStock.ReturnAmt, TransStock.ReturnbAmt,  TransStock.Sales - TransStock.Retn AS NetS, TransStock.SalesAmt - TransStock.ReturnAmt AS NetSA, TransStock.SalesbAmt - TransStock.ReturnbAmt AS NetSBA, TransStock.Production, TransStock.productionAmt,  TransStock.ProductionBAmt, TransStock.ProductionOut, TransStock.productionOutAmt, TransStock.ProductionOutBAmt, TransStock.Phy , TransStock.PhyAmt, TransStock.PhyBAmt, convert(numeric(18,4) ,0.0) as ChangePrice, convert(numeric(18,4) ,0.0) as ChangeCost, convert(money,0) as A, convert(money,0) as B, convert(money,0) as C, convert(money,0) as OpeningAmt, convert(money,0) as OpeningBAmt, convert(money,0) as ClosingStock, ProductActicle.Rate as OPRate, ProductActicle.OpRate as OpRate1, ProductActicle.OpPrice as OpPrice  ,ProductActicle.ServiceLineItem FROM dbo.tblProductItem INNER JOIN ( " + getProductInformation() + ") ProductActicle ON dbo.tblProductItem.Product_Item_ID = ProductActicle.Product_Item_ID  LEFT OUTER JOIN  ( " + funGetStockMovement(UilstShop.SelectedIDs, dtFromDate.Value, dtToDate.Value) + ") TransStock ON dbo.tblProductItem.Product_Item_ID = TransStock.Product_Item_ID   ORDER BY ProductActicle.Product_Item_ID, ProductActicle.Product_number, ProductActicle.ProductCode, ProductActicle.field_code, ProductActicle.combname ";
				DALReports dALReports = new DALReports();
				Application.DoEvents();
				Application.DoEvents();
				if (chkOptimize.Checked)
				{
					text += " option (force order) ";
				}
				ObjResult = dALReports.GetDataTable(text);
				dataSet.Tables.Add(ObjResult);
				Application.DoEvents();
				DataRelation relation = new DataRelation("MyRelation", ObjResult.Columns["Product_Item_ID"], stockOpening.Columns["Product_Item_ID"], createConstraints: false);
				dataSet.Relations.Add(relation);
				int num = ObjResult.Rows.Count - 1;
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
					DataRow[] childRows = ObjResult.Rows[num2].GetChildRows("MyRelation");
					double num5;
					if (childRows.Length > 0)
					{
						num5 = 0.0;
						DataRow[] array = childRows;
						foreach (DataRow dataRow in array)
						{
							num5 = Conversions.ToDouble(Operators.AddObject(num5, dataRow["ClosingQty"]));
						}
					}
					else
					{
						num5 = 0.0;
					}
					Application.DoEvents();
					ObjResult.Rows[num2]["ClosingStock"] = num5;
					ObjResult.Rows[num2]["OpeningAmt"] = Operators.MultiplyObject(num5, ObjResult.Rows[num2]["OpPrice"]);
					ObjResult.Rows[num2]["OpeningBAmt"] = Operators.MultiplyObject(num5, ObjResult.Rows[num2]["OpRate1"]);
					Application.DoEvents();
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SI"])))
					{
						ObjResult.Rows[num2]["SI"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["Retn"])))
					{
						ObjResult.Rows[num2]["Retn"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["Production"])))
					{
						ObjResult.Rows[num2]["Production"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["Phy"])))
					{
						ObjResult.Rows[num2]["Phy"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SO"])))
					{
						ObjResult.Rows[num2]["SO"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["Sales"])))
					{
						ObjResult.Rows[num2]["Sales"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["ProductionOut"])))
					{
						ObjResult.Rows[num2]["ProductionOut"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["NetS"])))
					{
						ObjResult.Rows[num2]["NetS"] = 0;
					}
					Application.DoEvents();
					if (Operators.ConditionalCompareObjectEqual(ObjResult.Rows[num2]["ServiceLineItem"], false, TextCompare: false))
					{
						ObjResult.Rows[num2]["A"] = Operators.AddObject(Operators.SubtractObject(Operators.SubtractObject(Operators.SubtractObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(ObjResult.Rows[num2]["ClosingStock"], ObjResult.Rows[num2]["SI"]), ObjResult.Rows[num2]["Retn"]), ObjResult.Rows[num2]["Production"]), ObjResult.Rows[num2]["Phy"]), ObjResult.Rows[num2]["SO"]), ObjResult.Rows[num2]["Sales"]), ObjResult.Rows[num2]["ProductionOut"]);
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["OpeningAmt"])))
					{
						ObjResult.Rows[num2]["OpeningAmt"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SIAmt"])))
					{
						ObjResult.Rows[num2]["SIAmt"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["ReturnAmt"])))
					{
						ObjResult.Rows[num2]["ReturnAmt"] = 0;
					}
					Application.DoEvents();
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["productionAmt"])))
					{
						ObjResult.Rows[num2]["productionAmt"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["PhyAmt"])))
					{
						ObjResult.Rows[num2]["PhyAmt"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SOAmt"])))
					{
						ObjResult.Rows[num2]["SOAmt"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SalesAmt"])))
					{
						ObjResult.Rows[num2]["SalesAmt"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["productionOutAmt"])))
					{
						ObjResult.Rows[num2]["productionOutAmt"] = 0;
					}
					Application.DoEvents();
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["NetSA"])))
					{
						ObjResult.Rows[num2]["NetSA"] = 0;
					}
					Application.DoEvents();
					if (Operators.ConditionalCompareObjectEqual(ObjResult.Rows[num2]["ServiceLineItem"], false, TextCompare: false))
					{
						ObjResult.Rows[num2]["A"] = Operators.AddObject(Operators.SubtractObject(Operators.SubtractObject(Operators.SubtractObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(ObjResult.Rows[num2]["ClosingStock"], ObjResult.Rows[num2]["SI"]), ObjResult.Rows[num2]["Retn"]), ObjResult.Rows[num2]["Production"]), ObjResult.Rows[num2]["Phy"]), ObjResult.Rows[num2]["SO"]), ObjResult.Rows[num2]["Sales"]), ObjResult.Rows[num2]["ProductionOut"]);
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["OpeningBAmt"])))
						{
							ObjResult.Rows[num2]["OpeningBAmt"] = 0;
						}
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SIbAmt"])))
					{
						ObjResult.Rows[num2]["SIbAmt"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["ReturnbAmt"])))
					{
						ObjResult.Rows[num2]["ReturnbAmt"] = 0;
					}
					Application.DoEvents();
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["ProductionBAmt"])))
					{
						ObjResult.Rows[num2]["ProductionBAmt"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["PhyBAmt"])))
					{
						ObjResult.Rows[num2]["PhyBAmt"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SObAmrt"])))
					{
						ObjResult.Rows[num2]["SObAmrt"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SalesbAmt"])))
					{
						ObjResult.Rows[num2]["SalesbAmt"] = 0;
					}
					Application.DoEvents();
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["ProductionOutBAmt"])))
					{
						ObjResult.Rows[num2]["ProductionOutBAmt"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["NetSBA"])))
					{
						ObjResult.Rows[num2]["NetSBA"] = 0;
					}
					Application.DoEvents();
					double num6 = Conversions.ToDouble(Operators.AddObject(Operators.SubtractObject(Operators.SubtractObject(Operators.SubtractObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(ObjResult.Rows[num2]["OpeningAmt"], ObjResult.Rows[num2]["SIAmt"]), ObjResult.Rows[num2]["ReturnAmt"]), ObjResult.Rows[num2]["productionAmt"]), ObjResult.Rows[num2]["PhyAmt"]), ObjResult.Rows[num2]["SOAmt"]), ObjResult.Rows[num2]["SalesAmt"]), ObjResult.Rows[num2]["productionOutAmt"]));
					double num7 = Conversions.ToDouble(Operators.AddObject(Operators.SubtractObject(Operators.SubtractObject(Operators.SubtractObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(ObjResult.Rows[num2]["OpeningBAmt"], ObjResult.Rows[num2]["SIbAmt"]), ObjResult.Rows[num2]["ReturnbAmt"]), ObjResult.Rows[num2]["ProductionBAmt"]), ObjResult.Rows[num2]["PhyBAmt"]), ObjResult.Rows[num2]["SObAmrt"]), ObjResult.Rows[num2]["SalesbAmt"]), ObjResult.Rows[num2]["ProductionOutBAmt"]));
					if (Operators.ConditionalCompareObjectNotEqual(ObjResult.Rows[num2]["A"], 0, TextCompare: false))
					{
						ObjResult.Rows[num2]["B"] = Operators.MultiplyObject(ObjResult.Rows[num2]["A"], ObjResult.Rows[num2]["Product_Price"]);
						ObjResult.Rows[num2]["C"] = Operators.MultiplyObject(ObjResult.Rows[num2]["A"], ObjResult.Rows[num2]["OpRate"]);
					}
					else
					{
						ObjResult.Rows[num2]["B"] = 0;
						ObjResult.Rows[num2]["C"] = 0;
					}
					Application.DoEvents();
					ObjResult.Rows[num2]["ChangePrice"] = Operators.SubtractObject(ObjResult.Rows[num2]["B"], num6);
					ObjResult.Rows[num2]["ChangeCost"] = Operators.SubtractObject(ObjResult.Rows[num2]["C"], num7);
					num2++;
				}
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					ObjResult = ModUtlGlobalFunctions.MergeProductAttribute(ObjResult, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				Application.DoEvents();
				Application.DoEvents();
				grdAllRecords.DataSource = ObjResult;
				if (grdAllRecords.RowCount > 0)
				{
					UitabControl.SelectedTab = tabResult;
				}
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[13].Visible = true;
				grdAllRecords.RootTable.Columns[14].Visible = true;
				if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
				{
					grdAllRecords.RootTable.Columns[15].Visible = true;
					grdAllRecords.RootTable.Columns[16].Visible = true;
					grdAllRecords.RootTable.Columns[17].Visible = true;
					grdAllRecords.RootTable.Columns[18].Visible = true;
					grdAllRecords.RootTable.Columns[19].Visible = true;
					grdAllRecords.RootTable.Columns[20].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[15].Visible = false;
					grdAllRecords.RootTable.Columns[16].Visible = false;
					grdAllRecords.RootTable.Columns[17].Visible = false;
					grdAllRecords.RootTable.Columns[18].Visible = false;
					grdAllRecords.RootTable.Columns[19].Visible = false;
					grdAllRecords.RootTable.Columns[20].Visible = false;
				}
				grdAllRecords.RootTable.Columns[21].Visible = true;
				grdAllRecords.RootTable.Columns[22].Visible = true;
				grdAllRecords.RootTable.Columns[23].Visible = true;
				grdAllRecords.RootTable.Columns[24].Visible = true;
				grdAllRecords.RootTable.Columns[25].Visible = true;
				grdAllRecords.RootTable.Columns[26].Visible = true;
				grdAllRecords.RootTable.Columns[27].Visible = true;
				grdAllRecords.RootTable.Columns[28].Visible = true;
				grdAllRecords.RootTable.Columns[29].Visible = true;
				grdAllRecords.RootTable.Columns[30].Visible = true;
				grdAllRecords.RootTable.Columns[31].Visible = true;
				grdAllRecords.RootTable.Columns[32].Visible = true;
				grdAllRecords.RootTable.Columns[33].Visible = true;
				grdAllRecords.RootTable.Columns[34].Visible = true;
				grdAllRecords.RootTable.Columns[35].Visible = true;
				grdAllRecords.RootTable.Columns[36].Visible = true;
				grdAllRecords.RootTable.Columns[37].Visible = true;
				grdAllRecords.RootTable.Columns[38].Visible = true;
				grdAllRecords.RootTable.Columns[39].Visible = true;
				grdAllRecords.RootTable.Columns[40].Visible = true;
				grdAllRecords.RootTable.Columns[41].Visible = true;
				grdAllRecords.RootTable.Columns[42].Visible = true;
				grdAllRecords.RootTable.Columns[43].Visible = true;
				optQuantity_CheckedChanged(null, null);
				if (chkInTransit.Checked)
				{
					InTrasit();
				}
				ApplyGridSettings();
				ModUtlGlobalFunctions.EndProgressBar(this);
				btnExit.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.EndProgressBar(this);
				btnExit.Enabled = true;
				throw ex2;
			}
		}
	}

	private DataTable GetStockOpening()
	{
		string strSql = "Exec SP_Get_ItemClosingBalance_MultipleShops '" + Strings.Format(DateAndTime.DateAdd(DateInterval.Day, -1.0, dtFromDate.Value.Date), "yyyy-MM-dd 23:59:59") + "', '" + UilstShop.SelectedIDs + "'," + Conversions.ToString(UilstShop.ListItem.SelectedItems.Count) + ", 'ALL' ";
		DALReports dALReports = new DALReports();
		DataTable dataTable = new DataTable();
		return dALReports.GetDataTable(strSql);
	}

	private void grdAllRecords_LoadingRow(object sender, RowLoadEventArgs e)
	{
		if (e.Row.RowType != RowType.Record)
		{
			return;
		}
		try
		{
			string[] array = null;
			if (RowIndex.Length <= 0)
			{
				return;
			}
			array = RowIndex.Split(',');
			string[] array2 = array;
			foreach (string left in array2)
			{
				if (Operators.CompareString(left, e.Row.Cells[1].Text, TextCompare: false) == 0)
				{
					e.Row.Cells[SelectedColumn].FormatStyle = objFormatStyle;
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

	private void optSummary_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RecordCount == 0 || ((optSummary.Checked && ObjResult.Rows.Count <= 0) ? true : false))
		{
			return;
		}
		Cursor = Cursors.WaitCursor;
		DataTable dataTable = new DataTable();
		dataTable = ObjResult.Clone();
		string text = "";
		DataView defaultView = ObjResult.DefaultView;
		defaultView.Sort = "Product_number";
		checked
		{
			int num = defaultView.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				text = defaultView[num2]["Product_number"].ToString();
				DataRowView[] array = defaultView.FindRows(text);
				double num5 = 0.0;
				double num6 = 0.0;
				double num7 = 0.0;
				double num8 = 0.0;
				double num9 = 0.0;
				double num10 = 0.0;
				double num11 = 0.0;
				double num12 = 0.0;
				double num13 = 0.0;
				double num14 = 0.0;
				double num15 = 0.0;
				double num16 = 0.0;
				double num17 = 0.0;
				double num18 = 0.0;
				double num19 = 0.0;
				double num20 = 0.0;
				double num21 = 0.0;
				double num22 = 0.0;
				double num23 = 0.0;
				double num24 = 0.0;
				double num25 = 0.0;
				double num26 = 0.0;
				double num27 = 0.0;
				double num28 = 0.0;
				double num29 = 0.0;
				double num30 = 0.0;
				double num31 = 0.0;
				double num32 = 0.0;
				double num33 = 0.0;
				double num34 = 0.0;
				double num35 = 0.0;
				double num36 = 0.0;
				double num37 = 0.0;
				double num38 = 0.0;
				double num39 = 0.0;
				double num40 = 0.0;
				double num41 = 0.0;
				double num42 = 0.0;
				double num43 = 0.0;
				double num44 = 0.0;
				DataRowView[] array2 = array;
				foreach (DataRowView dataRowView in array2)
				{
					num5 = Conversions.ToDouble(Operators.AddObject(num5, dataRowView["ClosingStock"]));
					num6 = Conversions.ToDouble(Operators.AddObject(num6, dataRowView["OpeningAmt"]));
					num7 = Conversions.ToDouble(Operators.AddObject(num7, dataRowView["OpeningBAmt"]));
					num8 = Conversions.ToDouble(Operators.AddObject(num8, dataRowView["SI"]));
					num9 = Conversions.ToDouble(Operators.AddObject(num9, dataRowView["SIAmt"]));
					num10 = Conversions.ToDouble(Operators.AddObject(num10, dataRowView["SIbAmt"]));
					num11 = Conversions.ToDouble(Operators.AddObject(num11, dataRowView["SO"]));
					num12 = Conversions.ToDouble(Operators.AddObject(num12, dataRowView["SOAmt"]));
					num13 = Conversions.ToDouble(Operators.AddObject(num13, dataRowView["SObAmrt"]));
					num14 = Conversions.ToDouble(Operators.AddObject(num14, dataRowView["Sales"]));
					num15 = Conversions.ToDouble(Operators.AddObject(num15, dataRowView["SalesAmt"]));
					num16 = Conversions.ToDouble(Operators.AddObject(num16, dataRowView["SalesbAmt"]));
					num17 = Conversions.ToDouble(Operators.AddObject(num17, dataRowView["Retn"]));
					num18 = Conversions.ToDouble(Operators.AddObject(num18, dataRowView["ReturnAmt"]));
					num19 = Conversions.ToDouble(Operators.AddObject(num19, dataRowView["ReturnbAmt"]));
					num20 = Conversions.ToDouble(Operators.AddObject(num20, dataRowView["Production"]));
					num21 = Conversions.ToDouble(Operators.AddObject(num21, dataRowView["productionAmt"]));
					num22 = Conversions.ToDouble(Operators.AddObject(num22, dataRowView["ProductionBAmt"]));
					num23 = Conversions.ToDouble(Operators.AddObject(num23, dataRowView["ProductionOut"]));
					num24 = Conversions.ToDouble(Operators.AddObject(num24, dataRowView["productionOutAmt"]));
					num25 = Conversions.ToDouble(Operators.AddObject(num25, dataRowView["ProductionOutBAmt"]));
					num26 = Conversions.ToDouble(Operators.AddObject(num26, dataRowView["Phy"]));
					num27 = Conversions.ToDouble(Operators.AddObject(num27, dataRowView["PhyAmt"]));
					num28 = Conversions.ToDouble(Operators.AddObject(num28, dataRowView["PhyBAmt"]));
					num29 = Conversions.ToDouble(Operators.AddObject(num29, dataRowView["NetS"]));
					num30 = Conversions.ToDouble(Operators.AddObject(num30, dataRowView["NetSA"]));
					num31 = Conversions.ToDouble(Operators.AddObject(num31, dataRowView["NetSBA"]));
					num34 = Conversions.ToDouble(Operators.AddObject(num34, dataRowView["A"]));
					num35 = Conversions.ToDouble(Operators.AddObject(num35, dataRowView["B"]));
					num36 = Conversions.ToDouble(Operators.AddObject(num36, dataRowView["C"]));
					num37 = Conversions.ToDouble(dataRowView["product_price"]);
					num38 = Conversions.ToDouble(dataRowView["OpRate"]);
					if (dataTable.Columns.Contains("InTransit Qty"))
					{
						num39 += Conversion.Val(Operators.ConcatenateObject(dataRowView["InTransit Qty"], ""));
						num40 += Conversion.Val(Operators.ConcatenateObject(dataRowView["Value"], ""));
						num41 += Conversion.Val(Operators.ConcatenateObject(dataRowView["NetQty"], ""));
						num42 += Conversion.Val(Operators.ConcatenateObject(dataRowView["NetValue"], ""));
						num43 += Conversion.Val(Operators.ConcatenateObject(dataRowView["InTransitCost"], ""));
						num44 += Conversion.Val(Operators.ConcatenateObject(dataRowView["NetCostValue"], ""));
					}
				}
				DataRow dataRow = dataTable.NewRow();
				dataRow["Product_number"] = RuntimeHelpers.GetObjectValue(defaultView[num2]["Product_number"]);
				dataRow["ProductCode"] = defaultView[num2]["ProductCode"].ToString();
				dataRow["prodname"] = defaultView[num2]["prodname"].ToString();
				dataRow["PGroup"] = RuntimeHelpers.GetObjectValue(defaultView[num2]["PGroup"]);
				dataRow["ProductCategory"] = defaultView[num2]["ProductCategory"].ToString();
				dataRow["ProductSubCat"] = defaultView[num2]["ProductSubCat"].ToString();
				dataRow["ClosingStock"] = num5;
				dataRow["OpeningAmt"] = num6;
				dataRow["OpeningBAmt"] = num7;
				dataRow["SI"] = num8;
				dataRow["SIAmt"] = num9;
				dataRow["SIbAmt"] = num10;
				dataRow["SO"] = num11;
				dataRow["SOAmt"] = num12;
				dataRow["SObAmrt"] = num13;
				dataRow["Sales"] = num14;
				dataRow["SalesAmt"] = num15;
				dataRow["SalesbAmt"] = num16;
				dataRow["Retn"] = num17;
				dataRow["ReturnAmt"] = num18;
				dataRow["ReturnbAmt"] = num19;
				dataRow["Production"] = num20;
				dataRow["productionAmt"] = num21;
				dataRow["ProductionBAmt"] = num22;
				dataRow["ProductionOut"] = num23;
				dataRow["productionOutAmt"] = num24;
				dataRow["ProductionOutBAmt"] = num25;
				dataRow["Phy"] = num26;
				dataRow["PhyAmt"] = num27;
				dataRow["PhyBAmt"] = num28;
				dataRow["NetS"] = num29;
				dataRow["NetSA"] = num30;
				dataRow["NetSBA"] = num31;
				num32 = num6 + num9 + num18 + num21 - num27 - num12 - num15 + num24;
				num33 = num7 + num10 + num19 - num28 - num13 - num16 + num22;
				dataRow["A"] = num34;
				dataRow["B"] = num35;
				dataRow["C"] = num36;
				dataRow["product_price"] = num37;
				dataRow["OpRate"] = num38;
				dataRow["ChangePrice"] = num35 - num32;
				dataRow["ChangeCost"] = num36 - num33;
				dataRow["Product_ID"] = RuntimeHelpers.GetObjectValue(defaultView[num2]["Product_ID"]);
				if (dataTable.Columns.Contains("InTransit Qty"))
				{
					dataRow["InTransit Qty"] = num39;
					dataRow["Value"] = num40;
					dataRow["NetQty"] = num41;
					dataRow["NetValue"] = num42;
					dataRow["Product_item_ID"] = RuntimeHelpers.GetObjectValue(defaultView[num2]["Product_item_ID"]);
					dataRow["InTransitCost"] = num43;
					dataRow["NetCostValue"] = num44;
				}
				dataTable.Rows.Add(dataRow);
				num2 = num2 + array.Length - 1;
				num2++;
			}
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				dataTable = ModUtlGlobalFunctions.MergeProductBasedAttribute(dataTable, "Product_ID", ModUtlVariables.gstrSelectedAttribute);
			}
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RootTable.Columns[2].Visible = true;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = true;
			grdAllRecords.RootTable.Columns[4].Visible = true;
			grdAllRecords.RootTable.Columns[5].Visible = true;
			grdAllRecords.RootTable.Columns[3].Visible = true;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			if (grdAllRecords.RowCount > 0)
			{
				UitabControl.SelectedTab = tabResult;
				optQuantity_CheckedChanged(null, null);
			}
			ApplyGridSettings();
			chkProductDetail.Enabled = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			Cursor = Cursors.Arrow;
		}
	}

	private void optProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		if ((!optProductDetail.Checked || ObjResult.Rows.Count > 0) && 0 == 0)
		{
			Cursor = Cursors.WaitCursor;
			grdAllRecords.DataSource = ObjResult;
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = ObjResult;
			chkProductDetail.Enabled = true;
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[8].Visible = true;
			grdAllRecords.RootTable.Columns[9].Visible = true;
			grdAllRecords.RootTable.Columns[6].Visible = true;
			grdAllRecords.RootTable.Columns[7].Visible = true;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.RootTable.Columns[11].Visible = true;
			if (grdAllRecords.RowCount > 0)
			{
				UitabControl.SelectedTab = tabResult;
				optQuantity_CheckedChanged(null, null);
			}
			chkProductDetail_CheckedChanged(null, null);
			Cursor = Cursors.Arrow;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void uiddlSummaryColumns_SelectedIndexChanged(object sender, EventArgs e)
	{
		optSummary_CheckedChanged(null, null);
	}

	private void UitabControl_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if (Operators.CompareString(e.TabPage.Name, tabResult.Name, TextCompare: false) == 0 && grdAllRecords.RowCount <= 0)
		{
			e.Cancel = true;
		}
	}

	private void btnDeleteRowsEmpty_Click(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		int num = 0;
		dataTable = (DataTable)grdAllRecords.DataSource;
		dataTable2 = dataTable.Clone();
		checked
		{
			int num2 = dataTable.Rows.Count - 1;
			num = 0;
			while (true)
			{
				int num3 = num;
				int num4 = num2;
				if (num3 > num4)
				{
					break;
				}
				if (!chkInTransit.Checked)
				{
					if ((!Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["ClosingStock"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["SI"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["SO"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["Sales"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["Production"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["ProductionOut"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["Phy"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["A"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["Retn"], 0, TextCompare: false)) && 0 == 0)
					{
						dataTable2.Rows.Add(dataTable.Rows[num].ItemArray);
					}
				}
				else if ((!Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["ClosingStock"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["SI"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["SO"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["Sales"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["Production"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["ProductionOut"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["Phy"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["A"], 0, TextCompare: false) || !Operators.ConditionalCompareObjectEqual(dataTable.Rows[num]["Retn"], 0, TextCompare: false) || Operators.CompareString(dataTable.Rows[num]["InTransit Qty"].ToString(), "", TextCompare: false) != 0) && 0 == 0)
				{
					dataTable2.Rows.Add(dataTable.Rows[num].ItemArray);
				}
				num++;
			}
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable2;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		checked
		{
			if (Operators.CompareString(Button1.Text, "Hide Zero Cols", TextCompare: false) == 0)
			{
				int num = 0;
				int num2 = grdAllRecords.RootTable.Columns.Count - 1;
				num = 12;
				while (true)
				{
					int num3 = num;
					int num4 = num2;
					if (num3 > num4)
					{
						break;
					}
					if (Conversion.Val(grdAllRecords.GetTotalRow().Cells[num].Text) == 0.0)
					{
						grdAllRecords.RootTable.Columns[num].Visible = false;
					}
					num++;
				}
				Button1.Text = "Show Zero Cols";
			}
			else
			{
				optQuantity_CheckedChanged(null, null);
				Button1.Text = "Hide Zero Cols";
			}
		}
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				optNew.Checked = true;
				chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
				optBothView.Checked = true;
				optBoth.Checked = true;
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtFromDate, 30))
				{
					dtFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
				}
				dtToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
				chkProductGroup.Checked = false;
				return;
			}
			if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(tbl.Rows.Find("optNew")["Key_Values"])))
			{
				optNew.Checked = true;
			}
			if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(tbl.Rows.Find(optOld.Name)["Key_Values"])))
			{
				optOld.Checked = true;
			}
			if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(tbl.Rows.Find(optRetail.Name)["Key_Values"])))
			{
				optRetail.Checked = true;
			}
			if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(tbl.Rows.Find(optCost.Name)["Key_Values"])))
			{
				optCost.Checked = true;
			}
			if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(tbl.Rows.Find(optBothView.Name)["Key_Values"])))
			{
				optBothView.Checked = true;
			}
			if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(tbl.Rows.Find(optQuantity.Name)["Key_Values"])))
			{
				optQuantity.Checked = true;
			}
			if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(tbl.Rows.Find(optAmount.Name)["Key_Values"])))
			{
				optAmount.Checked = true;
			}
			if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(tbl.Rows.Find(optBoth.Name)["Key_Values"])))
			{
				optBoth.Checked = true;
			}
			if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(tbl.Rows.Find(chkProductGroup.Name)["Key_Values"])))
			{
				chkProductGroup.Checked = true;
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

	private void optQuantity_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RootTable == null)
			{
				return;
			}
			grdAllRecords.RootTable.Columns[11].Visible = optCost.Checked;
			if (optBothView.Checked)
			{
				grdAllRecords.RootTable.Columns[10].Visible = true;
				grdAllRecords.RootTable.Columns[11].Visible = true;
			}
			if (optBoth.Checked)
			{
				if (optBothView.Checked)
				{
					grdAllRecords.RootTable.Columns[12].Visible = true;
					grdAllRecords.RootTable.Columns[13].Visible = true;
					grdAllRecords.RootTable.Columns[14].Visible = true;
					if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
					{
						grdAllRecords.RootTable.Columns[15].Visible = true;
						grdAllRecords.RootTable.Columns[16].Visible = true;
						grdAllRecords.RootTable.Columns[17].Visible = true;
						grdAllRecords.RootTable.Columns[18].Visible = true;
						grdAllRecords.RootTable.Columns[19].Visible = true;
						grdAllRecords.RootTable.Columns[20].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[15].Visible = false;
						grdAllRecords.RootTable.Columns[16].Visible = false;
						grdAllRecords.RootTable.Columns[17].Visible = false;
						grdAllRecords.RootTable.Columns[18].Visible = false;
						grdAllRecords.RootTable.Columns[19].Visible = false;
						grdAllRecords.RootTable.Columns[20].Visible = false;
					}
					grdAllRecords.RootTable.Columns[21].Visible = true;
					grdAllRecords.RootTable.Columns[22].Visible = true;
					grdAllRecords.RootTable.Columns[23].Visible = true;
					grdAllRecords.RootTable.Columns[24].Visible = true;
					grdAllRecords.RootTable.Columns[25].Visible = true;
					grdAllRecords.RootTable.Columns[26].Visible = true;
					grdAllRecords.RootTable.Columns[27].Visible = true;
					grdAllRecords.RootTable.Columns[28].Visible = true;
					grdAllRecords.RootTable.Columns[29].Visible = true;
					grdAllRecords.RootTable.Columns[30].Visible = true;
					grdAllRecords.RootTable.Columns[31].Visible = true;
					grdAllRecords.RootTable.Columns[32].Visible = true;
					grdAllRecords.RootTable.Columns[33].Visible = true;
					grdAllRecords.RootTable.Columns[34].Visible = true;
					grdAllRecords.RootTable.Columns[35].Visible = true;
					grdAllRecords.RootTable.Columns[36].Visible = true;
					grdAllRecords.RootTable.Columns[37].Visible = true;
					grdAllRecords.RootTable.Columns[38].Visible = true;
					grdAllRecords.RootTable.Columns[39].Visible = true;
					grdAllRecords.RootTable.Columns[40].Visible = true;
					grdAllRecords.RootTable.Columns[41].Visible = true;
					grdAllRecords.RootTable.Columns[42].Visible = true;
					grdAllRecords.RootTable.Columns[43].Visible = true;
				}
				else if (optCost.Checked)
				{
					grdAllRecords.RootTable.Columns[12].Visible = true;
					grdAllRecords.RootTable.Columns[13].Visible = false;
					grdAllRecords.RootTable.Columns[14].Visible = true;
					if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
					{
						grdAllRecords.RootTable.Columns[15].Visible = true;
						grdAllRecords.RootTable.Columns[16].Visible = false;
						grdAllRecords.RootTable.Columns[17].Visible = true;
						grdAllRecords.RootTable.Columns[18].Visible = true;
						grdAllRecords.RootTable.Columns[19].Visible = false;
						grdAllRecords.RootTable.Columns[20].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[15].Visible = false;
						grdAllRecords.RootTable.Columns[16].Visible = false;
						grdAllRecords.RootTable.Columns[17].Visible = false;
						grdAllRecords.RootTable.Columns[18].Visible = false;
						grdAllRecords.RootTable.Columns[19].Visible = false;
						grdAllRecords.RootTable.Columns[20].Visible = false;
					}
					grdAllRecords.RootTable.Columns[21].Visible = true;
					grdAllRecords.RootTable.Columns[22].Visible = false;
					grdAllRecords.RootTable.Columns[23].Visible = true;
					grdAllRecords.RootTable.Columns[24].Visible = true;
					grdAllRecords.RootTable.Columns[25].Visible = false;
					grdAllRecords.RootTable.Columns[26].Visible = true;
					grdAllRecords.RootTable.Columns[27].Visible = true;
					grdAllRecords.RootTable.Columns[28].Visible = false;
					grdAllRecords.RootTable.Columns[29].Visible = true;
					grdAllRecords.RootTable.Columns[30].Visible = true;
					grdAllRecords.RootTable.Columns[31].Visible = false;
					grdAllRecords.RootTable.Columns[32].Visible = true;
					grdAllRecords.RootTable.Columns[33].Visible = true;
					grdAllRecords.RootTable.Columns[34].Visible = false;
					grdAllRecords.RootTable.Columns[35].Visible = true;
					grdAllRecords.RootTable.Columns[36].Visible = true;
					grdAllRecords.RootTable.Columns[37].Visible = false;
					grdAllRecords.RootTable.Columns[38].Visible = true;
					grdAllRecords.RootTable.Columns[39].Visible = false;
					grdAllRecords.RootTable.Columns[40].Visible = true;
					grdAllRecords.RootTable.Columns[41].Visible = true;
					grdAllRecords.RootTable.Columns[42].Visible = false;
					grdAllRecords.RootTable.Columns[43].Visible = true;
				}
				else if (optRetail.Checked)
				{
					grdAllRecords.RootTable.Columns[12].Visible = true;
					grdAllRecords.RootTable.Columns[13].Visible = true;
					grdAllRecords.RootTable.Columns[14].Visible = false;
					if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
					{
						grdAllRecords.RootTable.Columns[15].Visible = true;
						grdAllRecords.RootTable.Columns[16].Visible = true;
						grdAllRecords.RootTable.Columns[17].Visible = false;
						grdAllRecords.RootTable.Columns[18].Visible = true;
						grdAllRecords.RootTable.Columns[19].Visible = true;
						grdAllRecords.RootTable.Columns[20].Visible = false;
					}
					else
					{
						grdAllRecords.RootTable.Columns[15].Visible = false;
						grdAllRecords.RootTable.Columns[16].Visible = false;
						grdAllRecords.RootTable.Columns[17].Visible = false;
						grdAllRecords.RootTable.Columns[18].Visible = false;
						grdAllRecords.RootTable.Columns[19].Visible = false;
						grdAllRecords.RootTable.Columns[20].Visible = false;
					}
					grdAllRecords.RootTable.Columns[21].Visible = true;
					grdAllRecords.RootTable.Columns[22].Visible = true;
					grdAllRecords.RootTable.Columns[23].Visible = false;
					grdAllRecords.RootTable.Columns[24].Visible = true;
					grdAllRecords.RootTable.Columns[25].Visible = true;
					grdAllRecords.RootTable.Columns[26].Visible = false;
					grdAllRecords.RootTable.Columns[27].Visible = true;
					grdAllRecords.RootTable.Columns[28].Visible = true;
					grdAllRecords.RootTable.Columns[29].Visible = false;
					grdAllRecords.RootTable.Columns[30].Visible = true;
					grdAllRecords.RootTable.Columns[31].Visible = true;
					grdAllRecords.RootTable.Columns[32].Visible = false;
					grdAllRecords.RootTable.Columns[33].Visible = true;
					grdAllRecords.RootTable.Columns[34].Visible = true;
					grdAllRecords.RootTable.Columns[35].Visible = false;
					grdAllRecords.RootTable.Columns[36].Visible = true;
					grdAllRecords.RootTable.Columns[37].Visible = true;
					grdAllRecords.RootTable.Columns[38].Visible = false;
					grdAllRecords.RootTable.Columns[39].Visible = true;
					grdAllRecords.RootTable.Columns[40].Visible = false;
					grdAllRecords.RootTable.Columns[41].Visible = true;
					grdAllRecords.RootTable.Columns[42].Visible = true;
					grdAllRecords.RootTable.Columns[43].Visible = false;
				}
			}
			else if (optAmount.Checked)
			{
				if (optBothView.Checked)
				{
					grdAllRecords.RootTable.Columns[12].Visible = false;
					grdAllRecords.RootTable.Columns[13].Visible = true;
					grdAllRecords.RootTable.Columns[14].Visible = true;
					if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
					{
						grdAllRecords.RootTable.Columns[15].Visible = false;
						grdAllRecords.RootTable.Columns[16].Visible = true;
						grdAllRecords.RootTable.Columns[17].Visible = true;
						grdAllRecords.RootTable.Columns[18].Visible = false;
						grdAllRecords.RootTable.Columns[19].Visible = true;
						grdAllRecords.RootTable.Columns[20].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[15].Visible = false;
						grdAllRecords.RootTable.Columns[16].Visible = false;
						grdAllRecords.RootTable.Columns[17].Visible = false;
						grdAllRecords.RootTable.Columns[18].Visible = false;
						grdAllRecords.RootTable.Columns[19].Visible = false;
						grdAllRecords.RootTable.Columns[20].Visible = false;
					}
					grdAllRecords.RootTable.Columns[21].Visible = false;
					grdAllRecords.RootTable.Columns[22].Visible = true;
					grdAllRecords.RootTable.Columns[23].Visible = true;
					grdAllRecords.RootTable.Columns[24].Visible = false;
					grdAllRecords.RootTable.Columns[25].Visible = true;
					grdAllRecords.RootTable.Columns[26].Visible = true;
					grdAllRecords.RootTable.Columns[27].Visible = false;
					grdAllRecords.RootTable.Columns[28].Visible = true;
					grdAllRecords.RootTable.Columns[29].Visible = true;
					grdAllRecords.RootTable.Columns[30].Visible = false;
					grdAllRecords.RootTable.Columns[31].Visible = true;
					grdAllRecords.RootTable.Columns[32].Visible = true;
					grdAllRecords.RootTable.Columns[33].Visible = false;
					grdAllRecords.RootTable.Columns[34].Visible = true;
					grdAllRecords.RootTable.Columns[35].Visible = true;
					grdAllRecords.RootTable.Columns[36].Visible = false;
					grdAllRecords.RootTable.Columns[37].Visible = true;
					grdAllRecords.RootTable.Columns[38].Visible = true;
					grdAllRecords.RootTable.Columns[39].Visible = true;
					grdAllRecords.RootTable.Columns[40].Visible = true;
					grdAllRecords.RootTable.Columns[41].Visible = false;
					grdAllRecords.RootTable.Columns[42].Visible = true;
					grdAllRecords.RootTable.Columns[43].Visible = true;
				}
				else if (optCost.Checked)
				{
					grdAllRecords.RootTable.Columns[12].Visible = false;
					grdAllRecords.RootTable.Columns[13].Visible = false;
					grdAllRecords.RootTable.Columns[14].Visible = true;
					if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
					{
						grdAllRecords.RootTable.Columns[15].Visible = false;
						grdAllRecords.RootTable.Columns[16].Visible = false;
						grdAllRecords.RootTable.Columns[17].Visible = true;
						grdAllRecords.RootTable.Columns[18].Visible = false;
						grdAllRecords.RootTable.Columns[19].Visible = false;
						grdAllRecords.RootTable.Columns[20].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[15].Visible = false;
						grdAllRecords.RootTable.Columns[16].Visible = false;
						grdAllRecords.RootTable.Columns[17].Visible = false;
						grdAllRecords.RootTable.Columns[18].Visible = false;
						grdAllRecords.RootTable.Columns[19].Visible = false;
						grdAllRecords.RootTable.Columns[20].Visible = false;
					}
					grdAllRecords.RootTable.Columns[21].Visible = false;
					grdAllRecords.RootTable.Columns[22].Visible = false;
					grdAllRecords.RootTable.Columns[23].Visible = true;
					grdAllRecords.RootTable.Columns[24].Visible = false;
					grdAllRecords.RootTable.Columns[25].Visible = false;
					grdAllRecords.RootTable.Columns[26].Visible = true;
					grdAllRecords.RootTable.Columns[27].Visible = false;
					grdAllRecords.RootTable.Columns[28].Visible = false;
					grdAllRecords.RootTable.Columns[29].Visible = true;
					grdAllRecords.RootTable.Columns[30].Visible = false;
					grdAllRecords.RootTable.Columns[31].Visible = false;
					grdAllRecords.RootTable.Columns[32].Visible = true;
					grdAllRecords.RootTable.Columns[33].Visible = false;
					grdAllRecords.RootTable.Columns[34].Visible = false;
					grdAllRecords.RootTable.Columns[35].Visible = true;
					grdAllRecords.RootTable.Columns[36].Visible = false;
					grdAllRecords.RootTable.Columns[37].Visible = false;
					grdAllRecords.RootTable.Columns[38].Visible = true;
					grdAllRecords.RootTable.Columns[39].Visible = false;
					grdAllRecords.RootTable.Columns[40].Visible = true;
					grdAllRecords.RootTable.Columns[41].Visible = false;
					grdAllRecords.RootTable.Columns[42].Visible = false;
					grdAllRecords.RootTable.Columns[43].Visible = true;
				}
				else if (optRetail.Checked)
				{
					grdAllRecords.RootTable.Columns[12].Visible = false;
					grdAllRecords.RootTable.Columns[13].Visible = true;
					grdAllRecords.RootTable.Columns[14].Visible = false;
					if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
					{
						grdAllRecords.RootTable.Columns[15].Visible = false;
						grdAllRecords.RootTable.Columns[16].Visible = true;
						grdAllRecords.RootTable.Columns[17].Visible = false;
						grdAllRecords.RootTable.Columns[18].Visible = false;
						grdAllRecords.RootTable.Columns[19].Visible = true;
						grdAllRecords.RootTable.Columns[20].Visible = false;
					}
					else
					{
						grdAllRecords.RootTable.Columns[15].Visible = false;
						grdAllRecords.RootTable.Columns[16].Visible = false;
						grdAllRecords.RootTable.Columns[17].Visible = false;
						grdAllRecords.RootTable.Columns[18].Visible = false;
						grdAllRecords.RootTable.Columns[19].Visible = false;
						grdAllRecords.RootTable.Columns[20].Visible = false;
					}
					grdAllRecords.RootTable.Columns[21].Visible = false;
					grdAllRecords.RootTable.Columns[22].Visible = true;
					grdAllRecords.RootTable.Columns[23].Visible = false;
					grdAllRecords.RootTable.Columns[24].Visible = false;
					grdAllRecords.RootTable.Columns[25].Visible = true;
					grdAllRecords.RootTable.Columns[26].Visible = false;
					grdAllRecords.RootTable.Columns[27].Visible = false;
					grdAllRecords.RootTable.Columns[28].Visible = true;
					grdAllRecords.RootTable.Columns[29].Visible = false;
					grdAllRecords.RootTable.Columns[30].Visible = false;
					grdAllRecords.RootTable.Columns[31].Visible = true;
					grdAllRecords.RootTable.Columns[32].Visible = false;
					grdAllRecords.RootTable.Columns[33].Visible = false;
					grdAllRecords.RootTable.Columns[34].Visible = true;
					grdAllRecords.RootTable.Columns[35].Visible = false;
					grdAllRecords.RootTable.Columns[36].Visible = false;
					grdAllRecords.RootTable.Columns[37].Visible = true;
					grdAllRecords.RootTable.Columns[38].Visible = false;
					grdAllRecords.RootTable.Columns[39].Visible = true;
					grdAllRecords.RootTable.Columns[40].Visible = false;
					grdAllRecords.RootTable.Columns[41].Visible = false;
					grdAllRecords.RootTable.Columns[42].Visible = true;
					grdAllRecords.RootTable.Columns[43].Visible = false;
				}
			}
			else if (optQuantity.Checked)
			{
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[13].Visible = false;
				grdAllRecords.RootTable.Columns[14].Visible = false;
				if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
				{
					grdAllRecords.RootTable.Columns[15].Visible = true;
					grdAllRecords.RootTable.Columns[16].Visible = false;
					grdAllRecords.RootTable.Columns[17].Visible = false;
					grdAllRecords.RootTable.Columns[18].Visible = true;
					grdAllRecords.RootTable.Columns[19].Visible = false;
					grdAllRecords.RootTable.Columns[20].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[15].Visible = false;
					grdAllRecords.RootTable.Columns[16].Visible = false;
					grdAllRecords.RootTable.Columns[17].Visible = false;
					grdAllRecords.RootTable.Columns[18].Visible = false;
					grdAllRecords.RootTable.Columns[19].Visible = false;
					grdAllRecords.RootTable.Columns[20].Visible = false;
				}
				grdAllRecords.RootTable.Columns[21].Visible = true;
				grdAllRecords.RootTable.Columns[22].Visible = false;
				grdAllRecords.RootTable.Columns[23].Visible = false;
				grdAllRecords.RootTable.Columns[24].Visible = true;
				grdAllRecords.RootTable.Columns[25].Visible = false;
				grdAllRecords.RootTable.Columns[26].Visible = false;
				grdAllRecords.RootTable.Columns[27].Visible = true;
				grdAllRecords.RootTable.Columns[28].Visible = false;
				grdAllRecords.RootTable.Columns[29].Visible = false;
				grdAllRecords.RootTable.Columns[30].Visible = true;
				grdAllRecords.RootTable.Columns[31].Visible = false;
				grdAllRecords.RootTable.Columns[32].Visible = false;
				grdAllRecords.RootTable.Columns[33].Visible = true;
				grdAllRecords.RootTable.Columns[34].Visible = false;
				grdAllRecords.RootTable.Columns[35].Visible = false;
				grdAllRecords.RootTable.Columns[36].Visible = true;
				grdAllRecords.RootTable.Columns[37].Visible = false;
				grdAllRecords.RootTable.Columns[38].Visible = false;
				grdAllRecords.RootTable.Columns[39].Visible = false;
				grdAllRecords.RootTable.Columns[40].Visible = false;
				grdAllRecords.RootTable.Columns[41].Visible = true;
				grdAllRecords.RootTable.Columns[42].Visible = false;
				grdAllRecords.RootTable.Columns[43].Visible = false;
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
		grdAllRecords.RootTable.Columns[7].Visible = chkProductDetail.Checked;
		grdAllRecords.RootTable.Columns[7].Visible = chkProductDetail.Checked;
		if (grdAllRecords.RootTable != null)
		{
			grdAllRecords.RootTable.Columns[7].Visible = chkProductDetail.Checked;
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[2].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[6].Visible = true;
				grdAllRecords.RootTable.Columns[2].Visible = optSummary.Checked;
				grdAllRecords.RootTable.Columns[9].Visible = chkProductDetail.Checked;
				grdAllRecords.RootTable.Columns[8].Visible = chkProductDetail.Checked;
			}
		}
	}

	private void btnGridFormat_Click(object sender, EventArgs e)
	{
		checked
		{
			try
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
						RowIndex = RowIndex + "," + grdAllRecords.GetRow(num9).Cells[1].Text;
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
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			if (optSummary.Checked)
			{
				return;
			}
			int shopID = 0;
			if (UilstShop.ListItem.SelectedItems.Count == 1)
			{
				shopID = Conversions.ToInteger(UilstShop.SelectedIDs);
			}
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmProductPurchaseHistory.Name);
			if ((formSecurityControls["Purchase"] != null) | (formSecurityControls["Sale"] != null) | (formSecurityControls["ProductInfo"] != null))
			{
				ModUtlGlobalFunctions.ShowProgressBar("Sale and purchase history.");
				frmProductPurchaseHistory frmProductPurchaseHistory2 = new frmProductPurchaseHistory();
				frmProductPurchaseHistory2.ItemID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[1].Text);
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
