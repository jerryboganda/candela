using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmGrdRptBinCard : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		SrNo,
		ToDate,
		TransactionType,
		Activity,
		RefNo,
		Comments,
		Qty,
		RetailPrice,
		CostPrice,
		RetailVal,
		CostVal,
		Tr_Type,
		Balance
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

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

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lstCombination")]
	private uiListControl _lstCombination;

	[AccessedThroughProperty("lstSize")]
	private uiListControl _lstSize;

	[AccessedThroughProperty("lstProduct")]
	private uiListControl _lstProduct;

	[AccessedThroughProperty("lstLineItems")]
	private uiListControl _lstLineItems;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[AccessedThroughProperty("optMax")]
	private RadioButton _optMax;

	[AccessedThroughProperty("optOpt")]
	private RadioButton _optOpt;

	[AccessedThroughProperty("optMin")]
	private RadioButton _optMin;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("chkApplyDate")]
	private CheckBox _chkApplyDate;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("lblProductCode")]
	private Label _lblProductCode;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private bool BlnSpreadSheet;

	private int strProductItemID;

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

	internal virtual GridEX GridEX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX1 = value;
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

	internal virtual uiListControl lstCombination
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCombination;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstCombination = value;
		}
	}

	internal virtual uiListControl lstSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSize = value;
		}
	}

	internal virtual uiListControl lstProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstProduct_SelectedIndexChaned;
			if (_lstProduct != null)
			{
				_lstProduct.SelectedIndexChaned -= obj;
			}
			_lstProduct = value;
			if (_lstProduct != null)
			{
				_lstProduct.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstLineItems_SelectedIndexChaned;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChaned -= obj;
			}
			_lstLineItems = value;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChaned += obj;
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

	internal virtual RadioButton optAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButton1_CheckedChanged;
			if (_optAll != null)
			{
				_optAll.CheckedChanged -= value2;
			}
			_optAll = value;
			if (_optAll != null)
			{
				_optAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optMax
	{
		[DebuggerNonUserCode]
		get
		{
			return _optMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButton1_CheckedChanged;
			if (_optMax != null)
			{
				_optMax.CheckedChanged -= value2;
			}
			_optMax = value;
			if (_optMax != null)
			{
				_optMax.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optOpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButton1_CheckedChanged;
			if (_optOpt != null)
			{
				_optOpt.CheckedChanged -= value2;
			}
			_optOpt = value;
			if (_optOpt != null)
			{
				_optOpt.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _optMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButton1_CheckedChanged;
			if (_optMin != null)
			{
				_optMin.CheckedChanged -= value2;
			}
			_optMin = value;
			if (_optMin != null)
			{
				_optMin.CheckedChanged += value2;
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

	internal virtual CheckBox chkApplyDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkApplyDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkApplyDate_CheckedChanged;
			if (_chkApplyDate != null)
			{
				_chkApplyDate.CheckedChanged -= value2;
			}
			_chkApplyDate = value;
			if (_chkApplyDate != null)
			{
				_chkApplyDate.CheckedChanged += value2;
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

	internal virtual uiCtrlProductCode UiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct -= obj;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct += obj;
			}
		}
	}

	internal virtual Label lblProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCode = value;
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	public frmGrdRptBinCard()
	{
		base.KeyDown += frmDefCity_KeyDown;
		base.Load += frmSalePersonWiseSalesReport_Load;
		base.Activated += frmSalePersonWiseSalesReport_Activated;
		base.Resize += frmSalePersonWiseSalesReport_Resize;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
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
		this.Label2 = new System.Windows.Forms.Label();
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
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.lblProductCode = new System.Windows.Forms.Label();
		this.chkApplyDate = new System.Windows.Forms.CheckBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.optMin = new System.Windows.Forms.RadioButton();
		this.optAll = new System.Windows.Forms.RadioButton();
		this.optOpt = new System.Windows.Forms.RadioButton();
		this.optMax = new System.Windows.Forms.RadioButton();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.lstShopInfo = new Candela.uiListControl();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.lstCombination = new Candela.uiListControl();
		this.lstSize = new Candela.uiListControl();
		this.lstProduct = new Candela.uiListControl();
		this.lstLineItems = new Candela.uiListControl();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(4, 2);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(415, 24);
		label2.Size = size;
		this.Label2.TabIndex = 12;
		this.Label2.Text = "B-11 Bin Card Report";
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
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 11;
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
		this.TabCategoryWiseSalesReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 29);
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
		this.TabCategoryWiseSalesReport.TabIndex = 10;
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
		size = new System.Drawing.Size(1020, 503);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 461);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(237, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 450);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.UiCtrlProductCode1);
		this.GroupBox3.Controls.Add(this.lblProductCode);
		this.GroupBox3.Controls.Add(this.chkApplyDate);
		this.GroupBox3.Controls.Add(this.dtpToDate);
		this.GroupBox3.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(765, 52);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Label label3 = this.lblProductCode;
		location = new System.Drawing.Point(14, 22);
		label3.Location = location;
		this.lblProductCode.Name = "lblProductCode";
		System.Windows.Forms.Label label4 = this.lblProductCode;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblProductCode.TabIndex = 33;
		this.lblProductCode.Text = "Select Product";
		this.chkApplyDate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkApplyDate.AutoSize = true;
		this.chkApplyDate.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkApplyDate;
		location = new System.Drawing.Point(470, 22);
		checkBox.Location = location;
		this.chkApplyDate.Name = "chkApplyDate";
		System.Windows.Forms.CheckBox checkBox2 = this.chkApplyDate;
		size = new System.Drawing.Size(49, 17);
		checkBox2.Size = size;
		this.chkApplyDate.TabIndex = 13;
		this.chkApplyDate.Text = "Date";
		this.chkApplyDate.UseVisualStyleBackColor = true;
		this.dtpToDate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(645, 19);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(115, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 11;
		this.dtpFromDate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(525, 19);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(115, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 10;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.lstCombination);
		this.GroupBox1.Controls.Add(this.lstSize);
		this.GroupBox1.Controls.Add(this.lstProduct);
		this.GroupBox1.Controls.Add(this.lstLineItems);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(5, 64);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(767, 436);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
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
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.Panel2);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 497);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.chkProductDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.CheckBox checkBox3 = this.chkProductDetail;
		location = new System.Drawing.Point(895, 25);
		checkBox3.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox4 = this.chkProductDetail;
		size = new System.Drawing.Size(100, 18);
		checkBox4.Size = size;
		this.chkProductDetail.TabIndex = 5;
		this.chkProductDetail.Text = "Show Value";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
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
		size = new System.Drawing.Size(999, 438);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.optMin);
		this.Panel2.Controls.Add(this.optAll);
		this.Panel2.Controls.Add(this.optOpt);
		this.Panel2.Controls.Add(this.optMax);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(706, 15);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(200, 30);
		panel5.Size = size;
		this.Panel2.TabIndex = 14;
		this.Panel2.Visible = false;
		this.optMin.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optMin;
		location = new System.Drawing.Point(3, 10);
		radioButton.Location = location;
		this.optMin.Name = "optMin";
		System.Windows.Forms.RadioButton radioButton2 = this.optMin;
		size = new System.Drawing.Size(42, 17);
		radioButton2.Size = size;
		this.optMin.TabIndex = 6;
		this.optMin.Text = "Min";
		this.optMin.UseVisualStyleBackColor = true;
		this.optAll.AutoSize = true;
		this.optAll.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optAll;
		location = new System.Drawing.Point(147, 10);
		radioButton3.Location = location;
		this.optAll.Name = "optAll";
		System.Windows.Forms.RadioButton radioButton4 = this.optAll;
		size = new System.Drawing.Size(36, 17);
		radioButton4.Size = size;
		this.optAll.TabIndex = 13;
		this.optAll.TabStop = true;
		this.optAll.Text = "All";
		this.optAll.UseVisualStyleBackColor = true;
		this.optOpt.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optOpt;
		location = new System.Drawing.Point(51, 10);
		radioButton5.Location = location;
		this.optOpt.Name = "optOpt";
		System.Windows.Forms.RadioButton radioButton6 = this.optOpt;
		size = new System.Drawing.Size(42, 17);
		radioButton6.Size = size;
		this.optOpt.TabIndex = 7;
		this.optOpt.Text = "Opt";
		this.optOpt.UseVisualStyleBackColor = true;
		this.optMax.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optMax;
		location = new System.Drawing.Point(99, 10);
		radioButton7.Location = location;
		this.optMax.Name = "optMax";
		System.Windows.Forms.RadioButton radioButton8 = this.optMax;
		size = new System.Drawing.Size(45, 17);
		radioButton8.Size = size;
		this.optMax.TabIndex = 8;
		this.optMax.Text = "Max";
		this.optMax.UseVisualStyleBackColor = true;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.GridEX1;
		location = new System.Drawing.Point(232, 146);
		gridEX3.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.GridEX1;
		size = new System.Drawing.Size(547, 236);
		gridEX4.Size = size;
		this.GridEX1.TabIndex = 6;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel3.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel6 = this.Panel3;
		location = new System.Drawing.Point(1, 1);
		panel6.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel7 = this.Panel3;
		size = new System.Drawing.Size(1027, 28);
		panel7.Size = size;
		this.Panel3.TabIndex = 15;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = null;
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
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = null;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(236, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 14;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 8);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.OnlyReplicatedShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 436);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = true;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = "";
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.HSCode = "";
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(97, 19);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.NotForDiscount = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.RFIDProduct = false;
		this.UiCtrlProductCode1.RFIDScanned = true;
		this.UiCtrlProductCode1.RFIDWhere = false;
		this.UiCtrlProductCode1.RRP = 0.0;
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(163, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 34;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode1.Unit = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.lstCombination.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCombination.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstCombination.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCombination.BackColor = System.Drawing.Color.Transparent;
		this.lstCombination.disableWhenChecked = false;
		this.lstCombination.FBREnabled = false;
		this.lstCombination.HeadingLabelName = null;
		this.lstCombination.HeadingText = "Combinations";
		Candela.uiListControl obj3 = this.lstCombination;
		location = new System.Drawing.Point(555, 11);
		obj3.Location = location;
		this.lstCombination.Name = "lstCombination";
		this.lstCombination.OnlyActiveShops = false;
		this.lstCombination.OnlyReplicatedShops = false;
		this.lstCombination.ShopOwnerID = null;
		this.lstCombination.ShowAddNewButton = false;
		this.lstCombination.ShowFilterButton = true;
		this.lstCombination.ShowInverse = true;
		this.lstCombination.ShowMagnifierButton = false;
		this.lstCombination.ShowNoCheck = false;
		this.lstCombination.ShowResetAllButton = false;
		this.lstCombination.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstCombination;
		size = new System.Drawing.Size(186, 419);
		obj4.Size = size;
		this.lstCombination.TabIndex = 10;
		this.lstCombination.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstSize.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstSize.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSize.BackColor = System.Drawing.Color.Transparent;
		this.lstSize.disableWhenChecked = false;
		this.lstSize.FBREnabled = false;
		this.lstSize.HeadingLabelName = null;
		this.lstSize.HeadingText = "Size";
		Candela.uiListControl obj5 = this.lstSize;
		location = new System.Drawing.Point(371, 11);
		obj5.Location = location;
		this.lstSize.Name = "lstSize";
		this.lstSize.OnlyActiveShops = false;
		this.lstSize.OnlyReplicatedShops = false;
		this.lstSize.ShopOwnerID = null;
		this.lstSize.ShowAddNewButton = false;
		this.lstSize.ShowFilterButton = true;
		this.lstSize.ShowInverse = true;
		this.lstSize.ShowMagnifierButton = false;
		this.lstSize.ShowNoCheck = false;
		this.lstSize.ShowResetAllButton = false;
		this.lstSize.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstSize;
		size = new System.Drawing.Size(178, 419);
		obj6.Size = size;
		this.lstSize.TabIndex = 9;
		this.lstSize.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstProduct.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstProduct.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProduct.BackColor = System.Drawing.Color.Transparent;
		this.lstProduct.disableWhenChecked = false;
		this.lstProduct.FBREnabled = false;
		this.lstProduct.HeadingLabelName = null;
		this.lstProduct.HeadingText = "Product";
		Candela.uiListControl obj7 = this.lstProduct;
		location = new System.Drawing.Point(187, 11);
		obj7.Location = location;
		this.lstProduct.Name = "lstProduct";
		this.lstProduct.OnlyActiveShops = false;
		this.lstProduct.OnlyReplicatedShops = false;
		this.lstProduct.ShopOwnerID = null;
		this.lstProduct.ShowAddNewButton = false;
		this.lstProduct.ShowFilterButton = true;
		this.lstProduct.ShowInverse = true;
		this.lstProduct.ShowMagnifierButton = false;
		this.lstProduct.ShowNoCheck = false;
		this.lstProduct.ShowResetAllButton = false;
		this.lstProduct.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstProduct;
		size = new System.Drawing.Size(178, 419);
		obj8.Size = size;
		this.lstProduct.TabIndex = 8;
		this.lstProduct.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstLineItems.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItems.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstLineItems.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItems.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItems.disableWhenChecked = false;
		this.lstLineItems.FBREnabled = false;
		this.lstLineItems.HeadingLabelName = null;
		this.lstLineItems.HeadingText = "Line Items";
		Candela.uiListControl obj9 = this.lstLineItems;
		location = new System.Drawing.Point(3, 11);
		obj9.Location = location;
		this.lstLineItems.Name = "lstLineItems";
		this.lstLineItems.OnlyActiveShops = false;
		this.lstLineItems.OnlyReplicatedShops = false;
		this.lstLineItems.ShopOwnerID = null;
		this.lstLineItems.ShowAddNewButton = false;
		this.lstLineItems.ShowFilterButton = true;
		this.lstLineItems.ShowInverse = true;
		this.lstLineItems.ShowMagnifierButton = false;
		this.lstLineItems.ShowNoCheck = false;
		this.lstLineItems.ShowResetAllButton = false;
		this.lstLineItems.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstLineItems;
		size = new System.Drawing.Size(178, 419);
		obj10.Size = size;
		this.lstLineItems.TabIndex = 7;
		this.lstLineItems.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(694, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmGrdRptBinCard";
		this.Text = "B-11 Bin Card Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.Panel3.ResumeLayout(false);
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
			lstShopInfo.ListItem.DataSource = null;
			lstShopInfo.ListItem.DisplayMember = "Shop";
			lstShopInfo.ListItem.ValueMember = "Shop ID";
			lstShopInfo.ListItem.DataSource = new AtsInventorySnapshotDal().GetShops(ModUtlVariables.gObjUserInfo);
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
		try
		{
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = true;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[3].Caption = "Activity";
			grdAllRecords.RootTable.Columns[10].Caption = "Cost Val";
			grdAllRecords.RootTable.Columns[6].Caption = "Qty";
			grdAllRecords.RootTable.Columns[5].Caption = "Comments";
			grdAllRecords.RootTable.Columns[4].Caption = "Ref No";
			grdAllRecords.RootTable.Columns[9].Caption = "Retail Val";
			grdAllRecords.RootTable.Columns[1].Caption = "Date";
			grdAllRecords.RootTable.Columns[11].Caption = "Tr Type";
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Near;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Near;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.TotalRow = InheritableBoolean.False;
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			if (Screen.PrimaryScreen.Bounds.Width > 1024)
			{
				grdAllRecords.RootTable.Columns[5].Width = 330;
				grdAllRecords.RootTable.Columns[0].Width = 50;
				grdAllRecords.RootTable.Columns[4].Width = 70;
				grdAllRecords.RootTable.Columns[6].Width = 50;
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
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
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				lstCombination.Visible = false;
				lstSize.Visible = false;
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
				UiCtrlReportTemplate1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
				GroupBox groupBox = grpShopInfo;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstLineItems.ListItem.Focus();
				return false;
			}
			if (lstProduct.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstProduct.ListItem.Focus();
				return false;
			}
			if (lstSize.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstSize.ListItem.Focus();
				return false;
			}
			if (lstCombination.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstCombination.ListItem.Focus();
				return false;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
				return false;
			}
			string sql = "SELECT tblProductItem.product_item_id AS product_item_id FROM tblProductItem  WHERE (tblProductItem.product_id IN (" + lstProduct.SelectedIDs + ")) AND (tblProductItem.size_id IN (" + lstSize.SelectedIDs + ")) AND (tblProductItem.Combinition_ID IN (" + lstCombination.SelectedIDs + ")) order by tblProductItem.product_item_id";
			DataTable records = new ProductInventoryLevelAndBlockDAL().GetRecords(sql);
			if (records.Rows.Count > 0)
			{
				strProductItemID = Conversions.ToInteger(records.Rows[0][0].ToString());
				return true;
			}
			strProductItemID = 0;
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
			return false;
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
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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

	private void FillAllLists()
	{
		try
		{
			DataTable dataTable = null;
			DataTable dataTable2 = null;
			DataTable dataTable3 = null;
			DataTable dataTable4 = null;
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
			dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			dataTable3 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()]).Copy();
			dataTable4 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString()]).Copy();
			string expression = "'[' + [" + dataTable.Columns[6].ColumnName + "] + ']  ' +[" + dataTable.Columns[7].ColumnName + "]";
			dataTable.Columns.Add("Expression", typeof(string), expression);
			if (Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["Line Item Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable2.Rows.RemoveAt(0);
			}
			if (Operators.ConditionalCompareObjectEqual(dataTable3.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable3.Rows.RemoveAt(0);
			}
			if (Operators.ConditionalCompareObjectEqual(dataTable4.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable4.Rows.RemoveAt(0);
			}
			lstProduct.ListItem.DisplayMember = dataTable.Columns["Expression"].ColumnName;
			lstProduct.ListItem.ValueMember = dataTable.Columns[2].ColumnName;
			lstLineItems.ListItem.DisplayMember = dataTable2.Columns["Line Item Name"].ColumnName;
			lstLineItems.ListItem.ValueMember = dataTable2.Columns["Line Item ID"].ColumnName;
			lstSize.ListItem.DisplayMember = dataTable3.Columns[3].ColumnName;
			lstSize.ListItem.ValueMember = dataTable3.Columns[0].ColumnName;
			lstCombination.ListItem.DisplayMember = dataTable4.Columns[2].ColumnName;
			lstCombination.ListItem.ValueMember = dataTable4.Columns[0].ColumnName;
			lstProduct.ListItem.DataSource = dataTable;
			lstLineItems.ListItem.DataSource = dataTable2;
			lstSize.ListItem.DataSource = dataTable3;
			lstCombination.ListItem.DataSource = dataTable4;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ShowResult()
	{
		ModUtlGlobalFunctions.ShowProgressBar("", this);
		BlnSpreadSheet = false;
		checked
		{
			try
			{
				Application.DoEvents();
				Application.DoEvents();
				string text;
				DateTime dateTime;
				string text2;
				if (chkApplyDate.Checked)
				{
					text = dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00";
					dateTime = Conversions.ToDate(dtpFromDate.Value.Date.AddDays(-1.0).ToString("yyyy-MM-dd") + " 00:00:00");
					text2 = dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59";
				}
				else
				{
					Application.DoEvents();
					text = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE")).ToString("yyyy-MM-dd") + " 00:00:00";
					dateTime = Conversions.ToDate(Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE")).AddDays(-1.0).ToString("yyyy-MM-dd") + " 00:00:00");
					text2 = CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd") + " 23:59:59";
				}
				Application.DoEvents();
				string text3 = " SELECT     '' as SrNo, transaction_date as T_Date, batch_type as [Transaction Type], ' [ ' + tbldefsuppliers.field_name + ' ] ' + ' [ ' + rtrim(tblSupplierInvoice.invoice_no) + ' ] ' AS Activity";
				text3 += " , tblProductionInventory.Batch_No as RefNo, tblSupplierInvoice.GRN_Comment as Comments, transfer_quantity as Qty,ISNULL(price, 0) As [Retail Price],ISNULL(Product_Unit_Price, 0) AS [Cost Price] , ISNULL(transfer_quantity, 0) * ISNULL(price, 0) AS RetailVal, ISNULL(transfer_quantity, 0) * ISNULL(Product_Unit_Price, 0) AS CostVal , '1' As Tr_Type, 0.0 as Balance  ";
				text3 += "    From tblProductionInventory  ";
				text3 += " INNER JOIN tblSupplierInvoice ON tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no INNER JOIN tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id ";
				text3 = text3 + " where tblProductionInventory.product_item_id = " + Conversions.ToString(strProductItemID) + "    and tblProductionInventory.transaction_date BETWEEN CONVERT(DATETIME, '" + text + "', 102) AND CONVERT(DATETIME, '" + text2 + "', 102) and transfer_quantity > 0 and tblProductionInventory.shop_id = " + lstShopInfo.SelectedIDs + "";
				text3 += "\r\n union all\r\n";
				Application.DoEvents();
				text3 += "    SELECT    '' as SrNo,  transaction_date as T_Date, 'Purchase Return' as [Transaction Type], ' [ ' + tbldefsuppliers.field_name + ' ] ' + ' [ ' + tblSuppPurchaseReturn.return_no + ' ] ' AS Activity ";
				text3 += " , tblProductionInventory.Batch_No as RefNo, tblSuppPurchaseReturn.comments as Comments, transfer_quantity as Qty,ISNULL(price, 0) As [Retail Price],ISNULL(Product_Unit_Price, 0) / case when( Purchase_factor is null or Purchase_factor = 0)  then 1  else Purchase_factor end AS [Cost Price], ISNULL(transfer_quantity, 0) * ISNULL(price, 0) AS RetailVal, (ISNULL(transfer_quantity, 0)  / case when( Purchase_factor is null or Purchase_factor = 0)  then 1  else Purchase_factor end) * ISNULL(Product_Unit_Price, 0) AS CostVal , '6' As Tr_Type, 0.0 as Balance  ";
				text3 += "    From tblProductionInventory ";
				text3 += " INNER JOIN tblSuppPurchaseReturn ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id AND tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno INNER JOIN tblDefSuppliers ON tblSuppPurchaseReturn.supplier_id = tblDefSuppliers.supplier_id ";
				text3 = text3 + " where tblProductionInventory.product_item_id = " + Conversions.ToString(strProductItemID) + "    and tblProductionInventory.transaction_date BETWEEN CONVERT(DATETIME, '" + text + "', 102) AND CONVERT(DATETIME, '" + text2 + "', 102) and transfer_quantity < 0 and (tblProductionInventory.shop_id = " + lstShopInfo.SelectedIDs + ") ";
				Application.DoEvents();
				text3 += "\r\n union all\r\n";
				text3 += " SELECT   '' as SrNo,  tblSales.sale_date  AS T_Date, 'Sales' as [Transaction Type], '' AS Activity, tblSales.sale_id AS RefNo, tblSales.adjustment_comments as Comments, tblSalesLineItems.qty,tblSalesLineItems.Unit_price  As [Retail Price], tblSalesLineItems.avg_Cost AS [Cost Price]     ,";
				text3 += "              tblSalesLineItems.qty * tblSalesLineItems.Unit_price AS RetailVal, tblSalesLineItems.qty * tblSalesLineItems.avg_Cost AS CostVal,";
				text3 += "              '4' AS Tr_Type, 0.0 as Balance   FROM         tblSales INNER JOIN";
				text3 += "               tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id";
				text3 = text3 + " Where (tblSalesLineItems.Qty > 0) and  tblSalesLineItems.product_item_id = " + Conversions.ToString(strProductItemID) + "    and tblSales.sale_date BETWEEN CONVERT(DATETIME, '" + text + "', 102) AND CONVERT(DATETIME, '" + text2 + "', 102) and (tblSalesLineItems.shop_id = " + lstShopInfo.SelectedIDs + ")";
				Application.DoEvents();
				text3 += "\r\n union all\r\n";
				text3 += " SELECT   '' as SrNo,   tblSales.sale_date AS T_Date, 'Sales Return' as [Transaction Type], '' AS Activity, tblSales.sale_id AS RefNo, tblSales.adjustment_comments as Comments, abs(tblSalesLineItems.qty) as qty,tblSalesLineItems.Unit_price  As [Retail price]      , tblSalesLineItems.avg_Cost AS [Cost Price]  ,";
				text3 += "              tblSalesLineItems.qty * tblSalesLineItems.Unit_price AS RetailVal, tblSalesLineItems.qty * tblSalesLineItems.avg_Cost AS CostVal,";
				text3 += "              '3' AS Tr_Type, 0.0 as Balance   FROM         tblSales INNER JOIN";
				text3 += "               tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id";
				text3 = text3 + " Where (tblSalesLineItems.Qty < 0) and  tblSalesLineItems.product_item_id = " + Conversions.ToString(strProductItemID) + "    and tblSales.sale_date BETWEEN CONVERT(DATETIME, '" + text + "', 102) AND CONVERT(DATETIME, '" + text2 + "', 102)and (tblSalesLineItems.shop_id = " + lstShopInfo.SelectedIDs + ")";
				Application.DoEvents();
				text3 += "\r\n union all\r\n";
				text3 += "  SELECT   '' as SrNo,   tblPhysicalInventoryChecks.check_date as T_Date, 'Physical Wastage' as [Transaction Type],'' AS Activity, tblPhysicalInventoryChecks.pcheck_id AS RefNo, tblPhysicalInventoryItems.comments as Comments, (dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) AS Qty,isnull(product_price,0)  As [Retail Price],isnull( tblPhysicalInventoryItems.cost_price,0) AS[Cost Price] , (dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) * isnull(product_price,0) AS RetailVal, (dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) * isnull( tblPhysicalInventoryItems.cost_price,0) AS CostVal , '7' As Tr_Type, 0.0 as Balance   ";
				text3 += " FROM         tblPhysicalInventoryChecks INNER JOIN tblPhysicalInventoryItems ON tblPhysicalInventoryChecks.pcheck_id = tblPhysicalInventoryItems.pcheck_id AND         tblPhysicalInventoryChecks.shop_id = tblPhysicalInventoryItems.shop_id ";
				text3 = text3 + " WHERE     tblPhysicalInventoryChecks.check_date BETWEEN CONVERT(DATETIME, '" + text + "', 102) AND CONVERT(DATETIME, '" + text2 + "', 102) AND (tblPhysicalInventoryItems.product_item_id = " + Conversions.ToString(strProductItemID) + ") AND (dbo.tblPhysicalInventoryChecks.status = 'Close')  and (tblPhysicalInventoryChecks.shop_id = " + lstShopInfo.SelectedIDs + ") and (dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) <> 0";
				text3 += "\r\n union all\r\n";
				Application.DoEvents();
				text3 += " SELECT     '' AS SrNo, isnull(tblStrs.receive_time, tblStrs.receive_date) AS T_Date, 'STR-IN' as [Transaction Type], tblDefShops.shop_name  AS Activity, tblStrs.str_number AS Refno, tblStrs.comments as Comments, ISNULL(tblStrItems.receive_quantity, 0) AS Qty, ";
				text3 += " ISNULL(tblStrItems.product_price, 0) AS [Retail Price], ISNULL(tblStrItems.cost_price, 0) AS [Cost Price], ISNULL(tblStrItems.receive_quantity, 0) ";
				text3 += " * ISNULL(tblStrItems.product_price, 0) AS RetialVal, ISNULL(tblStrItems.receive_quantity, 0) * ISNULL(tblStrItems.cost_price, 0) AS CostVal, '2' AS Tr_Type, ";
				text3 += " 0.0 AS Balance";
				text3 += " FROM         tblStrItems INNER JOIN";
				text3 += "   tblStrs ON tblStrItems.str_id = tblStrs.str_id AND tblStrItems.Receive_Shop_ID = tblStrs.receive_shop_id LEFT OUTER JOIN";
				text3 += " tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id";
				text3 = text3 + " WHERE     tblStrs.receive_date  BETWEEN CONVERT(DATETIME, '" + text + "', 102) AND CONVERT(DATETIME, '" + text2 + "', 102) AND (tblStrItems.product_item_id = " + Conversions.ToString(strProductItemID) + ")   and (tblStrs.receive_shop_id = " + lstShopInfo.SelectedIDs + ") AND (tblStrs.receive_status = 'Received')";
				Application.DoEvents();
				Application.DoEvents();
				text3 += "\r\n union all\r\n";
				text3 += " SELECT     '' AS SrNo, isnull(tblStrs.dispatch_time, tblStrs.dispatch_date) AS T_Date, 'STR-Out' as [Transaction Type], tblDefShops.shop_name AS Activity, tblStrs.str_number AS Refno, tblStrs.comments as Comments, ISNULL(tblStrItems.Net_Dispatch_qty, 0) AS Qty, ";
				text3 += " ISNULL(tblStrItems.product_price, 0) AS [Retail Price], ISNULL(tblStrItems.cost_price, 0) AS [Cost Price], ISNULL(tblStrItems.Net_Dispatch_qty, 0) ";
				text3 += " * ISNULL(tblStrItems.product_price, 0) AS RetialVal, ISNULL(tblStrItems.dispatch_quantity, 0) * ISNULL(tblStrItems.cost_price, 0) AS CostVal, '5' AS Tr_Type, ";
				text3 += " 0.0 AS Balance";
				text3 += " FROM         tblStrs INNER JOIN";
				text3 += "   tblStrItems ON tblStrs.str_id = tblStrItems.str_id LEFT OUTER JOIN";
				text3 += " tblDefShops ON tblStrs.receive_shop_id = tblDefShops.shop_id LEFT OUTER JOIN";
				text3 += " tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND ";
				text3 += " tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID And tblStrItems.str_id = tblStrItemAdjustment.str_Id";
				text3 = text3 + " WHERE  tblStrs.dispatch_date  BETWEEN CONVERT(DATETIME, '" + text + "', 102) AND CONVERT(DATETIME, '" + text2 + "', 102) AND (tblStrItems.product_item_id = " + Conversions.ToString(strProductItemID) + ")   and (tblStrs.dispatch_shop_id = " + lstShopInfo.SelectedIDs + ") and(    (tblStrs.dispatch_status = 'Dispatched') OR (tblStrs.dispatch_status = 'Inventory Update') OR (tblStrs.dispatch_status = 'Inventory Adjusted')) and ISNULL(tblStrItems.net_dispatch_qty, 0)<>0 ";
				text3 += " ORDER BY T_Date, Tr_Type ";
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable = new DALReports().GetDataTable(text3);
				grdAllRecords.DataSource = null;
				Application.DoEvents();
				Application.DoEvents();
				DataTable records = new AtsInventorySnapshotDal().GetRecords(Conversions.ToDate(Conversions.ToString(dateTime) + " 11:59:59 PM"), Conversions.ToInteger(lstShopInfo.SelectedIDs), " tblProductItem.Product_Item_ID=" + Conversions.ToString(strProductItemID) + "  AND tblDefProductPrice.end_date Is Null ");
				int num = 0;
				Application.DoEvents();
				if (records.Rows.Count > 0)
				{
					num = Conversions.ToInteger(records.Rows[0]["ClosingStock"]);
					UiCtrlGridBar1.txtGridTitle.Text = string.Format(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Bin Card Report: ", records.Rows[0]["product_code"]), " "), records.Rows[0]["item_name"])));
				}
				if ((Conversion.Val(num) == 0.0) & (dataTable.Rows.Count == 0))
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					Cursor = Cursors.Default;
					return;
				}
				Application.DoEvents();
				DataRow dataRow = dataTable.NewRow();
				dataRow[3] = "Opening Balance";
				dataRow[12] = 0;
				dataRow[10] = 0;
				dataRow[6] = num;
				dataRow[9] = 0;
				dataRow[0] = 1;
				dataRow[1] = text;
				dataRow[11] = 0;
				dataTable.Rows.InsertAt(dataRow, 0);
				double num2 = 0.0;
				int num3 = dataTable.Rows.Count - 1;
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
					dataTable.Rows[num4][0] = num4 + 1;
					object obj = dataTable.Rows[num4][2];
					num2 = ((!((Operators.CompareString(obj.ToString(), "Purchase Return", TextCompare: false) == 0) | (Operators.CompareString(obj.ToString(), "Sales", TextCompare: false) == 0))) ? ((!((Operators.CompareString(obj.ToString(), "Physical Wastage", TextCompare: false) == 0) | obj.ToString().Contains("STR-Out"))) ? (num2 + Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num4][6]))) : (num2 - Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num4][6])))) : (num2 - Math.Abs(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num4][6])))));
					obj = null;
					dataTable.Rows[num4][12] = num2;
					num4++;
				}
				grdAllRecords.DataSource = dataTable;
				Application.DoEvents();
				Application.DoEvents();
				grdAllRecords.RetrieveStructure();
				if (grdAllRecords.RecordCount > 0)
				{
					TabCategoryWiseSalesReport.SelectTab(TabPgResult);
					Cursor = Cursors.Default;
					Application.DoEvents();
					ApplyGridSettings();
					ModUtlGlobalFunctions.EndProgressBar(this);
				}
				else
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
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
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private void frmSalePersonWiseSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			FillAllLists();
			SetConfigurationBaseSetting();
			lstShopInfo.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstProduct.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstLineItems.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstCombination.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstSize.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstLineItems.ShowSelectall = false;
			lstSize.ShowSelectall = false;
			lstCombination.ShowSelectall = false;
			lstProduct.ShowSelectall = false;
			lstShopInfo.ShowSelectall = false;
			lstLineItems.ShowInverse = false;
			lstSize.ShowInverse = false;
			lstCombination.ShowInverse = false;
			lstProduct.ShowInverse = false;
			lstShopInfo.ShowInverse = false;
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ConfigureControl();
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstShopInfo;
			UiCtrlReportTemplate1.ConfigureControl();
			GetAllRecords();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			chkApplyDate_CheckedChanged(this, null);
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
		try
		{
			Button button = (Button)sender;
			if (Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
		finally
		{
		}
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

	private void frmSalePersonWiseSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpFromDate.Value, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
			}
			Panel2.Visible = false;
			if (IsValidate(global::Utility.Utility.EnumDataMode.ReadOnly))
			{
				ShowResult();
				chkProductDetail_CheckedChanged(chkProductDetail, null);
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

	private void btnRptPrint_Click(object sender, EventArgs e)
	{
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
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
			GridEXRow row = e.Row;
			if (row.RowType == RowType.Record)
			{
				row.RowStyle = new GridEXFormatStyle();
				if (Operators.CompareString(row.Cells[2].Value.ToString(), "Sales", TextCompare: false) == 0)
				{
					row.RowStyle.BackColor = Color.Aqua;
				}
				else if (Operators.CompareString(row.Cells[2].Value.ToString(), "Purchase", TextCompare: false) == 0)
				{
					row.RowStyle.BackColor = Color.Bisque;
				}
				else if (row.Cells[2].Value.ToString().Contains("STR-IN"))
				{
					row.RowStyle.BackColor = Color.LightGreen;
				}
				else if (row.Cells[2].Value.ToString().Contains("STR-Out"))
				{
					row.RowStyle.BackColor = Color.AliceBlue;
				}
				else if (Operators.CompareString(row.Cells[2].Value.ToString(), "Sales Return", TextCompare: false) == 0)
				{
					row.RowStyle.BackColor = Color.Silver;
				}
				else if (Operators.ConditionalCompareObjectEqual(row.Cells[3].Value, "Opening Balance", TextCompare: false))
				{
					row.RowStyle.BackColor = Color.Pink;
				}
				else
				{
					row.RowStyle.BackColor = Color.White;
				}
			}
			row = null;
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
			if (grdAllRecords.RecordCount <= 0)
			{
				return;
			}
			CheckBox checkBox = (CheckBox)sender;
			string name = checkBox.Name;
			if (Operators.CompareString(name, chkProductDetail.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[9].Visible = checkBox.Checked;
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[10].Visible = false;
					grdAllRecords.RootTable.Columns[8].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[10].Visible = checkBox.Checked;
					grdAllRecords.RootTable.Columns[8].Visible = checkBox.Checked;
				}
				grdAllRecords.RootTable.Columns[7].Visible = checkBox.Checked;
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

	private void lstLineItems_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			DataTable dataTable = null;
			DataTable dataTable2 = null;
			DataTable dataTable3 = null;
			string text = Conversions.ToString(Interaction.IIf(lstLineItems.SelectedIDs.Trim().Length > 0, lstLineItems.SelectedIDs, 0));
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
			dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()]).Copy();
			dataTable3 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString()]).Copy();
			string expression = "'[' + [" + dataTable.Columns[6].ColumnName + "] + ']  ' +[" + dataTable.Columns[7].ColumnName + "]";
			dataTable.Columns.Add("Expression", typeof(string), expression);
			if (Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable2.Rows.RemoveAt(0);
			}
			if (Operators.ConditionalCompareObjectEqual(dataTable3.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable3.Rows.RemoveAt(0);
			}
			lstProduct.ListItem.DisplayMember = dataTable.Columns["Expression"].ColumnName;
			lstProduct.ListItem.ValueMember = dataTable.Columns[2].ColumnName;
			lstSize.ListItem.DisplayMember = dataTable2.Columns[3].ColumnName;
			lstSize.ListItem.ValueMember = dataTable2.Columns[0].ColumnName;
			lstCombination.ListItem.DisplayMember = dataTable3.Columns[2].ColumnName;
			lstCombination.ListItem.ValueMember = dataTable3.Columns[0].ColumnName;
			lstProduct.ListItem.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[line item id] in (" + text + ")");
			lstSize.ListItem.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[line item id] in (" + text + ")");
			lstCombination.ListItem.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(dataTable3, "[line item id] in (" + text + ")");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstProduct_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			if (Operators.CompareString(lstProduct.SelectedIDs, "", TextCompare: false) != 0)
			{
				DataTable dataTable = null;
				string text = Conversions.ToString(Interaction.IIf(lstLineItems.SelectedIDs.Trim().Length > 0, lstLineItems.SelectedIDs, 0));
				DALReports dALReports = new DALReports();
				dataTable = dALReports.GetDataTable(" SELECT     combinition_id AS [Combinition ID], line_item_id AS [Line Item ID], field_name AS [Combinition Name], field_code AS [Combinition Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM tblDefCombinitions  where combinition_id in(select distinct(combinition_id) from tblProductItem where Product_ID IN (" + lstProduct.SelectedIDs + " ) ) ORDER BY Case when (sort_order is null) then 999999999 else sort_order end, [Combinition Name]").Copy();
				lstCombination.ListItem.DisplayMember = dataTable.Columns[2].ColumnName;
				lstCombination.ListItem.ValueMember = dataTable.Columns[0].ColumnName;
				lstCombination.ListItem.DataSource = dataTable;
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

	private void RadioButton1_CheckedChanged(object sender, EventArgs e)
	{
		string text = ((RadioButton)sender).Text;
		if (!BlnSpreadSheet)
		{
			return;
		}
		checked
		{
			int num = grdAllRecords.RootTable.Columns.Count - 1;
			int num2 = 4;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					if ((Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption.Substring(grdAllRecords.RootTable.Columns[num2].Caption.Length - 3), text, TextCompare: false) == 0) | (Operators.CompareString(text, "All", TextCompare: false) == 0))
					{
						grdAllRecords.RootTable.Columns[num2].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				chkApplyDate.Checked = false;
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 365))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddYears(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime();
				lstLineItems.DeSelect();
				lstLineItems.ListItem.SelectedIndex = 0;
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
			else
			{
				chkApplyDate.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkApplyDate.Name)["Key_Values"]);
				lstLineItems.SelectItemsByIDs(Conversions.ToString(tbl.Rows.Find(lstLineItems.Name)["Key_Values"]));
				lstProduct.SelectItemsByIDs(Conversions.ToString(tbl.Rows.Find(lstProduct.Name)["Key_Values"]));
				lstCombination.SelectItemsByIDs(Conversions.ToString(tbl.Rows.Find(lstCombination.Name)["Key_Values"]));
				lstSize.SelectItemsByIDs(Conversions.ToString(tbl.Rows.Find(lstSize.Name)["Key_Values"]));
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

	private void chkApplyDate_CheckedChanged(object sender, EventArgs e)
	{
		dtpFromDate.Enabled = chkApplyDate.Checked;
		dtpToDate.Enabled = chkApplyDate.Checked;
	}

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			lstLineItems.DeSelect();
			lstProduct.DeSelect();
			lstSize.DeSelect();
			lstCombination.DeSelect();
			lstLineItems.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstProduct.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstSize.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstCombination.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstLineItems.ListItem.SelectedValue = UiCtrlProductCode1.LineItemID;
			lstProduct.ListItem.SelectedValue = UiCtrlProductCode1.ProductID;
			lstSize.ListItem.SelectedValue = UiCtrlProductCode1.SizeID;
			lstCombination.ListItem.SelectedValue = UiCtrlProductCode1.CombinitionID;
			Cursor = Cursors.Arrow;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}
}
