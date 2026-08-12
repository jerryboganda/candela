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
public class frmAtsShopInventoryExceeding : Form, IGeneral
{
	private enum EnumGridDetail
	{
		ProductCode,
		ProductName,
		Size,
		Colour,
		Quantity,
		Min,
		Opt,
		Max,
		Diff,
		Shop,
		Cost_Value,
		Retail_value
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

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

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("chkIntransit")]
	private CheckBox _chkIntransit;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("OptMin")]
	private RadioButton _OptMin;

	[AccessedThroughProperty("optMax")]
	private RadioButton _optMax;

	[AccessedThroughProperty("OptOpt")]
	private RadioButton _OptOpt;

	[AccessedThroughProperty("cmbOperator")]
	private ComboBox _cmbOperator;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("chkSum")]
	private CheckBox _chkSum;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("chkRetailValue")]
	private CheckBox _chkRetailValue;

	[AccessedThroughProperty("chkCostValue")]
	private CheckBox _chkCostValue;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("grdAllRecordsSizeWise")]
	private GridEX _grdAllRecordsSizeWise;

	[AccessedThroughProperty("btnSpreadSheetView")]
	private Button _btnSpreadSheetView;

	[AccessedThroughProperty("UiCtrlGridBarSpreadSheet")]
	private uiCtrlGridBar _UiCtrlGridBarSpreadSheet;

	[AccessedThroughProperty("btnDeleteRowsEmpty")]
	private Button _btnDeleteRowsEmpty;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private bool AllowRowLoad;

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

	internal virtual CheckBox chkIntransit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIntransit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIntransit = value;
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

	internal virtual RadioButton OptMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OptMin = value;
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
			_optMax = value;
		}
	}

	internal virtual RadioButton OptOpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptOpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OptOpt = value;
		}
	}

	internal virtual ComboBox cmbOperator
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbOperator;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbOperator = value;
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

	internal virtual CheckBox chkSum
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSum = value;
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

	internal virtual CheckBox chkRetailValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRetailValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkRetailValue_CheckedChanged;
			if (_chkRetailValue != null)
			{
				_chkRetailValue.CheckedChanged -= value2;
			}
			_chkRetailValue = value;
			if (_chkRetailValue != null)
			{
				_chkRetailValue.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkCostValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCostValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkCostValue_CheckedChanged;
			if (_chkCostValue != null)
			{
				_chkCostValue.CheckedChanged -= value2;
			}
			_chkCostValue = value;
			if (_chkCostValue != null)
			{
				_chkCostValue.CheckedChanged += value2;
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

	internal virtual GridEX grdAllRecordsSizeWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecordsSizeWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecordsSizeWise = value;
		}
	}

	internal virtual Button btnSpreadSheetView
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSpreadSheetView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnSpreadSheetView != null)
			{
				_btnSpreadSheetView.Click -= value2;
			}
			_btnSpreadSheetView = value;
			if (_btnSpreadSheetView != null)
			{
				_btnSpreadSheetView.Click += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBarSpreadSheet
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBarSpreadSheet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBarSpreadSheet = value;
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

	public frmAtsShopInventoryExceeding()
	{
		base.Load += frmSalePersonWiseSalesReport_Load;
		base.KeyDown += frmDefCity_KeyDown;
		base.Activated += frmSalePersonWiseSalesReport_Activated;
		base.Resize += frmSalePersonWiseSalesReport_Resize;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
		AllowRowLoad = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmAtsShopInventoryExceeding));
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnDeleteRowsEmpty = new System.Windows.Forms.Button();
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
		this.btnSpreadSheetView = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.OptMin = new System.Windows.Forms.RadioButton();
		this.optMax = new System.Windows.Forms.RadioButton();
		this.OptOpt = new System.Windows.Forms.RadioButton();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.chkSum = new System.Windows.Forms.CheckBox();
		this.chkIntransit = new System.Windows.Forms.CheckBox();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.cmbOperator = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBarSpreadSheet = new Candela.uiCtrlGridBar();
		this.grdAllRecordsSizeWise = new Janus.Windows.GridEX.GridEX();
		this.chkRetailValue = new System.Windows.Forms.CheckBox();
		this.chkCostValue = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Label2 = new System.Windows.Forms.Label();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Panel1.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsSizeWise).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.btnDeleteRowsEmpty);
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
		System.Drawing.Point location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 11;
		this.btnDeleteRowsEmpty.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.Button button = this.btnDeleteRowsEmpty;
		location = new System.Drawing.Point(814, 2);
		button.Location = location;
		this.btnDeleteRowsEmpty.Name = "btnDeleteRowsEmpty";
		System.Windows.Forms.Button button2 = this.btnDeleteRowsEmpty;
		size = new System.Drawing.Size(134, 30);
		button2.Size = size;
		this.btnDeleteRowsEmpty.TabIndex = 10;
		this.btnDeleteRowsEmpty.Text = "Delete Empty Rows";
		this.btnDeleteRowsEmpty.UseVisualStyleBackColor = true;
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
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 40);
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
		size = new System.Drawing.Size(1028, 518);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 10;
		this.TabPgCriteria.Controls.Add(this.btnSpreadSheetView);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.GroupBox13);
		this.TabPgCriteria.Controls.Add(this.GroupBox12);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 492);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSpreadSheetView;
		location = new System.Drawing.Point(776, 404);
		button23.Location = location;
		this.btnSpreadSheetView.Name = "btnSpreadSheetView";
		System.Windows.Forms.Button button24 = this.btnSpreadSheetView;
		size = new System.Drawing.Size(233, 39);
		button24.Size = size;
		this.btnSpreadSheetView.TabIndex = 6;
		this.btnSpreadSheetView.Text = "Spread Sheet View";
		this.btnSpreadSheetView.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.OptMin);
		this.GroupBox3.Controls.Add(this.optMax);
		this.GroupBox3.Controls.Add(this.OptOpt);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(244, 451);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(225, 38);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 4;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Inv Level";
		this.OptMin.Checked = true;
		System.Windows.Forms.RadioButton optMin = this.OptMin;
		location = new System.Drawing.Point(9, 11);
		optMin.Location = location;
		this.OptMin.Name = "OptMin";
		System.Windows.Forms.RadioButton optMin2 = this.OptMin;
		size = new System.Drawing.Size(50, 24);
		optMin2.Size = size;
		this.OptMin.TabIndex = 0;
		this.OptMin.TabStop = true;
		this.OptMin.Text = "Min";
		this.OptMin.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton = this.optMax;
		location = new System.Drawing.Point(123, 11);
		radioButton.Location = location;
		this.optMax.Name = "optMax";
		System.Windows.Forms.RadioButton radioButton2 = this.optMax;
		size = new System.Drawing.Size(53, 24);
		radioButton2.Size = size;
		this.optMax.TabIndex = 2;
		this.optMax.Text = "Max";
		this.optMax.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton optOpt = this.OptOpt;
		location = new System.Drawing.Point(62, 11);
		optOpt.Location = location;
		this.OptOpt.Name = "OptOpt";
		System.Windows.Forms.RadioButton optOpt2 = this.OptOpt;
		size = new System.Drawing.Size(50, 24);
		optOpt2.Size = size;
		this.OptOpt.TabIndex = 1;
		this.OptOpt.Text = "Opt";
		this.OptOpt.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 451);
		button25.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button26 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button26.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox13.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox13.Controls.Add(this.chkSum);
		this.GroupBox13.Controls.Add(this.chkIntransit);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox13;
		location = new System.Drawing.Point(482, 451);
		groupBox3.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox13;
		size = new System.Drawing.Size(290, 38);
		groupBox4.Size = size;
		this.GroupBox13.TabIndex = 4;
		this.GroupBox13.TabStop = false;
		this.GroupBox13.Text = "View Option";
		this.chkSum.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkSum;
		location = new System.Drawing.Point(163, 15);
		checkBox.Location = location;
		this.chkSum.Name = "chkSum";
		System.Windows.Forms.CheckBox checkBox2 = this.chkSum;
		size = new System.Drawing.Size(102, 17);
		checkBox2.Size = size;
		this.chkSum.TabIndex = 2;
		this.chkSum.Text = "Sum on Product";
		this.chkSum.UseVisualStyleBackColor = true;
		this.chkIntransit.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkIntransit;
		location = new System.Drawing.Point(22, 15);
		checkBox3.Location = location;
		this.chkIntransit.Name = "chkIntransit";
		System.Windows.Forms.CheckBox checkBox4 = this.chkIntransit;
		size = new System.Drawing.Size(108, 17);
		checkBox4.Size = size;
		this.chkIntransit.TabIndex = 1;
		this.chkIntransit.Text = "Include In Transit";
		this.chkIntransit.UseVisualStyleBackColor = true;
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.cmbOperator);
		this.GroupBox12.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox12;
		location = new System.Drawing.Point(5, 451);
		groupBox5.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox12;
		size = new System.Drawing.Size(226, 38);
		groupBox6.Size = size;
		this.GroupBox12.TabIndex = 3;
		this.GroupBox12.TabStop = false;
		this.GroupBox12.Text = "Operator";
		this.cmbOperator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbOperator.FormattingEnabled = true;
		this.cmbOperator.Items.AddRange(new object[7] { "--- Select ---", "=", "<", ">", "<=", ">=", "<>" });
		System.Windows.Forms.ComboBox comboBox = this.cmbOperator;
		location = new System.Drawing.Point(80, 13);
		comboBox.Location = location;
		this.cmbOperator.Name = "cmbOperator";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbOperator;
		size = new System.Drawing.Size(103, 21);
		comboBox2.Size = size;
		this.cmbOperator.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(10, 19);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(53, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Shop Inv.";
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.chkProductGroup);
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox7 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 3);
		groupBox7.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox8 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 395);
		groupBox8.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.chkProductGroup.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkProductGroup;
		location = new System.Drawing.Point(6, 372);
		checkBox5.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox6 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox6.Size = size;
		this.chkProductGroup.TabIndex = 14;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(2, 19);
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
		size = new System.Drawing.Size(225, 344);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(5, 3);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(767, 442);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 417);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 492);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBarSpreadSheet);
		this.GroupBox2.Controls.Add(this.grdAllRecordsSizeWise);
		this.GroupBox2.Controls.Add(this.chkRetailValue);
		this.GroupBox2.Controls.Add(this.chkCostValue);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox11.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 486);
		groupBox12.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBarSpreadSheet = this.UiCtrlGridBarSpreadSheet;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBarSpreadSheet.Location = location;
		this.UiCtrlGridBarSpreadSheet.MyGrid = this.grdAllRecordsSizeWise;
		this.UiCtrlGridBarSpreadSheet.Name = "UiCtrlGridBarSpreadSheet";
		Candela.uiCtrlGridBar uiCtrlGridBarSpreadSheet2 = this.UiCtrlGridBarSpreadSheet;
		size = new System.Drawing.Size(600, 28);
		uiCtrlGridBarSpreadSheet2.Size = size;
		this.UiCtrlGridBarSpreadSheet.TabIndex = 24;
		this.UiCtrlGridBarSpreadSheet.TabStop = false;
		this.grdAllRecordsSizeWise.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecordsSizeWise.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecordsSizeWise.EmptyRows = true;
		this.grdAllRecordsSizeWise.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecordsSizeWise.GroupByBoxVisible = false;
		this.grdAllRecordsSizeWise.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecordsSizeWise;
		location = new System.Drawing.Point(6, 53);
		gridEX.Location = location;
		this.grdAllRecordsSizeWise.Name = "grdAllRecordsSizeWise";
		this.grdAllRecordsSizeWise.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecordsSizeWise;
		size = new System.Drawing.Size(999, 427);
		gridEX2.Size = size;
		this.grdAllRecordsSizeWise.TabIndex = 23;
		this.grdAllRecordsSizeWise.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecordsSizeWise.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.chkRetailValue.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkRetailValue;
		location = new System.Drawing.Point(775, 28);
		checkBox7.Location = location;
		this.chkRetailValue.Name = "chkRetailValue";
		System.Windows.Forms.CheckBox checkBox8 = this.chkRetailValue;
		size = new System.Drawing.Size(83, 17);
		checkBox8.Size = size;
		this.chkRetailValue.TabIndex = 20;
		this.chkRetailValue.Text = "Retail Value";
		this.chkRetailValue.UseVisualStyleBackColor = true;
		this.chkCostValue.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkCostValue;
		location = new System.Drawing.Point(682, 28);
		checkBox9.Location = location;
		this.chkCostValue.Name = "chkCostValue";
		System.Windows.Forms.CheckBox checkBox10 = this.chkCostValue;
		size = new System.Drawing.Size(77, 17);
		checkBox10.Size = size;
		this.chkCostValue.TabIndex = 11;
		this.chkCostValue.Text = "Cost Value";
		this.chkCostValue.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(6, 53);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 427);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.CheckBox checkBox11 = this.chkProductDetail;
		location = new System.Drawing.Point(877, 28);
		checkBox11.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox12 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 18);
		checkBox12.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(600, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(6, 5);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(573, 24);
		label4.Size = size;
		this.Label2.TabIndex = 18;
		this.Label2.Text = "D-06 Shop based order point report";
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = null;
		this.UiCtrlReportTemplate1.Form = null;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(782, 41);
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
		size = new System.Drawing.Size(240, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = null;
		this.UiCtrlReportTemplate1.TabIndex = 1;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 1);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1028, 36);
		panel5.Size = size;
		this.Panel2.TabIndex = 19;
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
		this.Name = "frmAtsShopInventoryExceeding";
		this.Text = "D-06 Shop based order point report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox13.PerformLayout();
		this.GroupBox12.ResumeLayout(false);
		this.GroupBox12.PerformLayout();
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsSizeWise).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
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
			lstShopInfo.ListItem.DataSource = null;
			lstShopInfo.ListItem.DisplayMember = "Shop";
			lstShopInfo.ListItem.ValueMember = "Shop ID";
			lstShopInfo.ListItem.DataSource = new AtsShopInventoryExceedingDal().GetShops(ModUtlVariables.gObjUserInfo);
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

	public void ApplyGridSettingsforSpreadView()
	{
		checked
		{
			try
			{
				grdAllRecordsSizeWise.RootTable.Columns[2].Caption = "Color";
				grdAllRecordsSizeWise.RootTable.Columns[0].EditType = EditType.NoEdit;
				grdAllRecordsSizeWise.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdAllRecordsSizeWise.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdAllRecordsSizeWise.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
				grdAllRecordsSizeWise.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				grdAllRecordsSizeWise.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				int num = grdAllRecordsSizeWise.RootTable.Columns.Count - 1;
				int num2 = 3;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdAllRecordsSizeWise.RootTable.Columns[num2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecordsSizeWise.RootTable.Columns[num2].HeaderAlignment = TextAlignment.Far;
					grdAllRecordsSizeWise.RootTable.Columns[num2].TextAlignment = TextAlignment.Far;
					grdAllRecordsSizeWise.RootTable.Columns[num2].EditType = EditType.NoEdit;
					grdAllRecordsSizeWise.RootTable.Columns[num2].FilterEditType = FilterEditType.TextBox;
					grdAllRecordsSizeWise.RootTable.Columns[num2].AggregateFunction = AggregateFunction.Sum;
					grdAllRecordsSizeWise.RootTable.Columns[num2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					num2++;
				}
				grdAllRecordsSizeWise.RootTable.Groups.Clear();
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecordsSizeWise.RootTable.Groups.Clear();
					string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num5 = array.Length - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 <= num4)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecordsSizeWise.RootTable.Columns[array[num6].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecordsSizeWise.RootTable.Groups.Add(gridEXGroup);
							grdAllRecordsSizeWise.RootTable.Columns[array[num6].ToString()].HideWhenGrouped = InheritableBoolean.True;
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

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[2].Visible = false;
				grdAllRecords.RootTable.Columns[3].Visible = false;
				if (!chkCostValue.Checked)
				{
					grdAllRecords.RootTable.Columns[11].Visible = false;
				}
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
				grdAllRecords.RootTable.Columns["Supplier"].Visible = false;
				grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[10].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Groups.Clear();
				AllowRowLoad = true;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					chkCostValue.Checked = true;
					chkCostValue.Enabled = true;
					grdAllRecords.RootTable.Columns[10].Visible = true;
				}
				else
				{
					chkCostValue.Checked = false;
					chkCostValue.Enabled = false;
					grdAllRecords.RootTable.Columns[10].Visible = false;
				}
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
				}
				GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.Columns[9]);
				gridEXGroup2.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup2);
				grdAllRecords.RootTable.Columns[9].HideWhenGrouped = InheritableBoolean.True;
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
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				return false;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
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

	private void ShowResultSizeWise()
	{
		try
		{
			grdAllRecordsSizeWise.Visible = true;
			UiCtrlGridBarSpreadSheet.Visible = true;
			chkCostValue.Visible = false;
			chkRetailValue.Visible = false;
			chkProductDetail.Visible = false;
			Application.DoEvents();
			string text = (optMax.Checked ? "Max_Level" : ((!OptOpt.Checked) ? "Min_Level" : "Opt_Level"));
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
			string sql = " SELECT distinct tblDefSizes.field_code as SizeCode ,  tblDefSizes.field_name as SizeName  FROM         tblProductItem  Inner join tblDefProducts On tblDefProducts.product_id = tblProductItem.Product_ID  Inner join tblDefLineItems on tblDefLineItems.line_item_id = tblDefProducts.line_item_id  INNER JOIN tblDefSizes ON tblProductItem.Size_id = tblDefSizes.Size_id  Inner Join tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id  WHERE  tblDefProducts.line_item_id IN ( " + ctrlProductSelection.BasicLineItemIDs + " ) order by tblDefSizes.field_code ";
			DataTable records = new AtsShopInventoryExceedingDal().GetRecords(sql);
			string text2 = "";
			string text3 = "";
			string text4 = "";
			foreach (DataRow row in records.Rows)
			{
				if (Operators.CompareString(text2, "", TextCompare: false) == 0)
				{
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("[", row["SizeCode"]), "]"));
					text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Sum([", row["SizeCode"]), "]) As ["), row["SizeCode"]), "] "));
					text4 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Sum(isnull([", row["SizeCode"]), "],0)) "));
				}
				else
				{
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text2 + ",[", row["SizeCode"]), "]"));
					text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text3 + ",Sum([", row["SizeCode"]), "]) As ["), row["SizeCode"]), "]"));
					text4 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text4 + " + Sum(isnull([", row["SizeCode"]), "],0)) "));
				}
			}
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			sql = "";
			sql = " Select Product_Code,item_name,ColorName, " + text3 + " ," + text4 + " As Total,Max(Product_Item_ID) As Product_Item_ID from ( ";
			Application.DoEvents();
			sql += "SELECT     TOP 100 PERCENT   tblDefProducts.Product_number  AS Product_Code,  dbo.tblDefProducts.item_name AS item_name, ";
			sql += "dbo.tblDefSizes.field_name AS sizename,tblDefSizes.field_code As SizeCode, dbo.tblDefCombinitions.field_code AS Colorname,  ";
			Application.DoEvents();
			sql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(sql + " isnull(tblShopProductInventory.quantity,0) ", Interaction.IIf(chkIntransit.Checked, " + ISNULL(strData.IntransQty, 0)", "")), " AS ClosingSTock, sum(tblDefProductInvLevelNBlock.min_level) Min,  "), "sum(tblDefProductInvLevelNBlock.opt_level) Opt, sum(tblDefProductInvLevelNBlock.max_level) Max, sum(ISNULL(tblShopProductInventory.quantity, 0)) "));
			if (chkIntransit.Checked)
			{
				sql += " + sum(ISNULL(strData.IntransQty, 0)) ";
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			sql = sql + " - sum(tblDefProductInvLevelNBlock." + text + ") AS Diff, (Convert(Decimal, (sum(ISNULL(tblShopProductInventory.quantity, 0)) ";
			if (chkIntransit.Checked)
			{
				sql += " + sum(ISNULL(strData.IntransQty, 0)) ";
			}
			sql = sql + " - sum(tblDefProductInvLevelNBlock." + text + ")) * (tblProductItem.Avg_cost_Price))) as Cost_Value, ";
			sql += "(Convert(Decimal, (sum(ISNULL(tblShopProductInventory.quantity, 0))";
			if (chkIntransit.Checked)
			{
				sql += " + sum(ISNULL(strData.IntransQty, 0)) ";
			}
			sql = sql + " -  sum(tblDefProductInvLevelNBlock." + text + "))* (tblDefProductPrice.Product_Price))) As Retail_Value,dbo.tblProductItem.Product_Item_ID FROM         (select Product_Item_ID,sum(min_level) as min_level,sum(opt_Level) as opt_level, sum(max_level) as max_level from tblDefProductInvLevelNBlock where shop_id IN (" + lstShopInfo.SelectedIDs + ") group by Product_Item_ID ) tblDefProductInvLevelNBlock Left Outer JOIN (SELECT     product_item_id, SUM(Quantity) AS Quantity FROM tblShopProductInventory  where shop_id IN (" + lstShopInfo.SelectedIDs + ") group by Product_Item_ID) tblShopProductInventory ON   tblDefProductInvLevelNBlock.Product_Item_ID = tblShopProductInventory.Product_Item_ID INNER JOIN dbo.tblProductItem ON tblDefProductInvLevelNBlock.Product_Item_ID = dbo.tblProductItem.Product_Item_ID INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN dbo.tblDefCombinitions ON  dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.Combinition_id LEFT OUTER JOIN (SELECT     TOP 100 PERCENT dbo.tblStrItems.Product_Item_ID, SUM(dbo.tblStrItems.dispatch_quantity)                              AS IntransQty       FROM          dbo.tblStrs INNER JOIN                              dbo.tblStrItems ON dbo.tblStrs.str_id = dbo.tblStrItems.str_id INNER JOIN                              dbo.tblProductItem ON dbo.tblStrItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID INNER JOIN                              dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN                              dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                              dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id       WHERE      (dbo.tblStrs.str_status <> 'Close') AND (dbo.tblStrs.dispatch_status = 'Dispatched')                               AND (dbo.tblStrs.receive_status = 'Awaited') AND (dbo.tblStrs.receive_shop_id IN (" + lstShopInfo.SelectedIDs + ")) and  " + ctrlProductSelection.WhereString + "       GROUP BY dbo.tblStrItems.Product_Item_ID       ORDER BY dbo.tblStrItems.Product_Item_ID) strData ON  dbo.tblProductItem.Product_Item_ID = strData.Product_Item_ID inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id WHERE      " + ctrlProductSelection.WhereString + " ";
			if (cmbOperator.SelectedIndex > 0)
			{
				sql = sql + "and tblShopProductInventory.quantity " + cmbOperator.Text + "tblDefProductInvLevelNBlock." + text + " ";
			}
			sql += " GROUP BY Product_number, dbo.tblDefProducts.item_name,dbo.tblProductItem.Product_Item_ID,  ";
			sql += " dbo.tblDefSizes.field_name,tblDefSizes.field_code, dbo.tblDefCombinitions.field_name, dbo.tblDefCombinitions.field_code, ";
			Application.DoEvents();
			sql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(sql + "tblDefProductPrice.Product_Price ,isnull(tblShopProductInventory.quantity,0)", Interaction.IIf(chkIntransit.Checked, " + ISNULL(strData.IntransQty, 0)", "")), ", "), "ISNULL(tblShopProductInventory.quantity, 0) "));
			if (chkIntransit.Checked)
			{
				sql += " + ISNULL(strData.IntransQty, 0) ";
			}
			Application.DoEvents();
			sql = sql + "  - tblDefProductInvLevelNBlock." + text + ",   dbo.tblDefProducts.sort_order, dbo.tblDefProducts.Product_number, tblProductItem.Avg_cost_Price , tbldeflineitems.isassortmentenabled ";
			sql = sql + " ) tbl PIVOT ( Sum(Diff) FOR sizecode IN (" + text2 + ") ) AS Tab2 group by Product_Code,item_name,ColorName ORDER BY Tab2.Product_Code,ColorName";
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new AtsShopInventoryExceedingDal().GetRecords(sql);
			grdAllRecords.DataSource = null;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			grdAllRecords.DataSource = null;
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				Application.DoEvents();
				dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
			}
			dataTable.Columns.Remove("Product_Item_ID");
			grdAllRecordsSizeWise.DataSource = dataTable;
			grdAllRecordsSizeWise.RetrieveStructure();
			if (grdAllRecordsSizeWise.RecordCount > 0)
			{
				TabCategoryWiseSalesReport.SelectTab(TabPgResult);
				Cursor = Cursors.Default;
				Application.DoEvents();
				ApplyGridSettingsforSpreadView();
				Application.DoEvents();
				UiCtrlGridBar1.txtGridTitle.Text = "Shop Based Order Point Report";
				if (lstShopInfo.ListItem.SelectedItems.Count > 1)
				{
					string[] array = lstShopInfo.SelectedItems.Split(',');
					UiCtrlGridBarSpreadSheet.txtGridTitle.Text = array[0];
				}
				else
				{
					UiCtrlGridBarSpreadSheet.txtGridTitle.Text = lstShopInfo.SelectedItems;
				}
				btnDeleteRowsEmpty.Visible = true;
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
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
	}

	private void ShowResult()
	{
		try
		{
			grdAllRecordsSizeWise.Visible = false;
			UiCtrlGridBarSpreadSheet.Visible = false;
			chkCostValue.Visible = true;
			chkRetailValue.Visible = true;
			chkProductDetail.Visible = true;
			Application.DoEvents();
			string text = (optMax.Checked ? "Max_Level" : ((!OptOpt.Checked) ? "Min_Level" : "Opt_Level"));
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
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			string text2 = ((!(chkSum.Checked | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) == 0))) ? " case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end " : " tblDefProducts.Product_number ");
			Application.DoEvents();
			string text3 = "SELECT     TOP 100 PERCENT  " + text2 + " AS Product_Code,  dbo.tblDefProducts.item_name AS item_name, ";
			if (!chkSum.Checked)
			{
				text3 += "dbo.tblDefSizes.field_name AS sizename, dbo.tblDefCombinitions.field_name AS Colorname,  ";
			}
			Application.DoEvents();
			text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text3 + " isnull(tblShopProductInventory.quantity,0) ", Interaction.IIf(chkIntransit.Checked, " + ISNULL(strData.IntransQty, 0)", "")), " AS ClosingSTock, sum(tblDefProductInvLevelNBlock.min_level) Min,  "), "sum(tblDefProductInvLevelNBlock.opt_level) Opt, sum(tblDefProductInvLevelNBlock.max_level) Max, sum(ISNULL(tblShopProductInventory.quantity, 0)) "));
			if (chkIntransit.Checked)
			{
				text3 += " + sum(ISNULL(strData.IntransQty, 0)) ";
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			text3 = text3 + " - sum(tblDefProductInvLevelNBlock." + text + ") AS Diff, (Convert(Decimal, (sum(ISNULL(tblShopProductInventory.quantity, 0)) ";
			if (chkIntransit.Checked)
			{
				text3 += " + sum(ISNULL(strData.IntransQty, 0)) ";
			}
			text3 = text3 + " - sum(tblDefProductInvLevelNBlock." + text + ")) * (tblProductItem.Avg_cost_Price))) as Cost_Value, ";
			text3 += "(Convert(Decimal, (sum(ISNULL(tblShopProductInventory.quantity, 0))";
			if (chkIntransit.Checked)
			{
				text3 += " + sum(ISNULL(strData.IntransQty, 0)) ";
			}
			text3 = text3 + " -  sum(tblDefProductInvLevelNBlock." + text + "))* (tblDefProductPrice.Product_Price))) As Retail_Value,dbo.tblProductItem.Product_Item_ID FROM         (select Product_Item_ID,sum(min_level) as min_level,sum(opt_Level) as opt_level, sum(max_level) as max_level from tblDefProductInvLevelNBlock where shop_id IN (" + lstShopInfo.SelectedIDs + ") group by Product_Item_ID ) tblDefProductInvLevelNBlock Left Outer JOIN (SELECT     product_item_id, SUM(Quantity) AS Quantity FROM tblShopProductInventory  where shop_id IN (" + lstShopInfo.SelectedIDs + ") group by Product_Item_ID) tblShopProductInventory ON   tblDefProductInvLevelNBlock.Product_Item_ID = tblShopProductInventory.Product_Item_ID INNER JOIN dbo.tblProductItem ON tblDefProductInvLevelNBlock.Product_Item_ID = dbo.tblProductItem.Product_Item_ID INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN dbo.tblDefCombinitions ON  dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.Combinition_id LEFT OUTER JOIN (SELECT     TOP 100 PERCENT dbo.tblStrItems.Product_Item_ID, SUM(dbo.tblStrItems.dispatch_quantity)                              AS IntransQty       FROM          dbo.tblStrs INNER JOIN                              dbo.tblStrItems ON dbo.tblStrs.str_id = dbo.tblStrItems.str_id INNER JOIN                              dbo.tblProductItem ON dbo.tblStrItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID INNER JOIN                              dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN                              dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                              dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id       WHERE      (dbo.tblStrs.str_status <> 'Close') AND (dbo.tblStrs.dispatch_status = 'Dispatched')                               AND (dbo.tblStrs.receive_status = 'Awaited') AND (dbo.tblStrs.receive_shop_id IN (" + lstShopInfo.SelectedIDs + ")) and  " + ctrlProductSelection.WhereString + "       GROUP BY dbo.tblStrItems.Product_Item_ID       ORDER BY dbo.tblStrItems.Product_Item_ID) strData ON  dbo.tblProductItem.Product_Item_ID = strData.Product_Item_ID inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id WHERE      " + ctrlProductSelection.WhereString + " ";
			if (cmbOperator.SelectedIndex > 0)
			{
				text3 = text3 + "and tblShopProductInventory.quantity " + cmbOperator.Text + "tblDefProductInvLevelNBlock." + text + " ";
			}
			text3 = text3 + " GROUP BY " + text2 + ", dbo.tblDefProducts.item_name,dbo.tblProductItem.Product_Item_ID,  ";
			if (!chkSum.Checked)
			{
				text3 += " dbo.tblDefSizes.field_name, dbo.tblDefCombinitions.field_name, dbo.tblDefCombinitions.field_code, ";
			}
			Application.DoEvents();
			text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text3 + "tblDefProductPrice.Product_Price ,isnull(tblShopProductInventory.quantity,0)", Interaction.IIf(chkIntransit.Checked, " + ISNULL(strData.IntransQty, 0)", "")), ", "), "ISNULL(tblShopProductInventory.quantity, 0) "));
			if (chkIntransit.Checked)
			{
				text3 += " + ISNULL(strData.IntransQty, 0) ";
			}
			Application.DoEvents();
			text3 = text3 + "  - tblDefProductInvLevelNBlock." + text + ",   dbo.tblDefProducts.sort_order, dbo.tblDefProducts.Product_number, tblProductItem.Avg_cost_Price , tbldeflineitems.isassortmentenabled ";
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new AtsShopInventoryExceedingDal().GetRecords(text3);
			grdAllRecords.DataSource = null;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			grdAllRecords.DataSource = null;
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				Application.DoEvents();
				dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
			}
			dataTable.Columns.Remove("Product_Item_ID");
			grdAllRecords.DataSource = dataTable;
			if (grdAllRecords.RecordCount > 0)
			{
				TabCategoryWiseSalesReport.SelectTab(TabPgResult);
				Cursor = Cursors.Default;
				Application.DoEvents();
				ApplyGridSettings();
				Application.DoEvents();
				chkProductDetail_CheckedChanged(chkProductDetail, null);
				UiCtrlGridBar1.txtGridTitle.Text = "Shop Based Order Point Report";
				btnDeleteRowsEmpty.Visible = false;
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
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
	}

	private void frmSalePersonWiseSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			cmbOperator.SelectedIndex = 0;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ConfigureControl();
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			cmbOperator.AccessibleDescription = "Text";
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstShopInfo;
			UiCtrlReportTemplate1.Control = ctrlProductSelection;
			UiCtrlReportTemplate1.ConfigureControl();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords.RootTable.Columns["Age Group"].Key = global::Utility.Utility.GetSystemConfigurationValue("Age Group").ToString();
			grdAllRecords.RootTable.Columns["Gender"].Key = global::Utility.Utility.GetSystemConfigurationValue("Product Gender").ToString();
			grdAllRecords.RootTable.Columns["Life Type"].Key = global::Utility.Utility.GetSystemConfigurationValue("Life Type").ToString();
			grdAllRecords.RootTable.Columns["Value Addition"].Key = global::Utility.Utility.GetSystemConfigurationValue("Value Addition").ToString();
			grdAllRecords.RootTable.Columns["Packaging Code"].Key = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type").ToString();
			btnDeleteRowsEmpty.Visible = false;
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			string name = checkBox.Name;
			if (Operators.CompareString(name, chkProductDetail.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[1].Visible = checkBox.Checked;
				grdAllRecords.RootTable.Columns[2].Visible = checkBox.Checked;
				grdAllRecords.RootTable.Columns[3].Visible = checkBox.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[2].Visible = false;
					grdAllRecords.RootTable.Columns[3].Visible = false;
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				cmbOperator.SelectedIndex = 0;
				OptMin.Checked = true;
				chkIntransit.Checked = false;
				chkSum.Checked = false;
				chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail")), true, false));
			}
			else
			{
				cmbOperator.Text = Conversions.ToString(tbl.Rows.Find(cmbOperator.Name)["Key_Values"]);
				OptMin.Checked = Conversions.ToBoolean(tbl.Rows.Find(OptMin.Name)["Key_Values"]);
				OptOpt.Checked = Conversions.ToBoolean(tbl.Rows.Find(OptOpt.Name)["Key_Values"]);
				optMax.Checked = Conversions.ToBoolean(tbl.Rows.Find(optMax.Name)["Key_Values"]);
				chkIntransit.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkIntransit.Name)["Key_Values"]);
				chkSum.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkSum.Name)["Key_Values"]);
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

	private void chkCostValue_CheckedChanged(object sender, EventArgs e)
	{
		if (!chkCostValue.Checked)
		{
			grdAllRecords.RootTable.Columns[10].Visible = false;
		}
		else
		{
			grdAllRecords.RootTable.Columns[10].Visible = true;
		}
	}

	private void chkRetailValue_CheckedChanged(object sender, EventArgs e)
	{
		if (chkRetailValue.Checked)
		{
			grdAllRecords.RootTable.Columns[11].Visible = true;
		}
		else
		{
			grdAllRecords.RootTable.Columns[11].Visible = false;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (IsValidate())
		{
			ShowResultSizeWise();
		}
	}

	private void btnDeleteRowsEmpty_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = (DataTable)grdAllRecordsSizeWise.DataSource;
			dataTable = dataTable.Select("Total <> 0").CopyToDataTable();
			grdAllRecordsSizeWise.DataSource = dataTable;
			grdAllRecordsSizeWise.RetrieveStructure();
			ApplyGridSettingsforSpreadView();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabCategoryWiseSalesReport_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(TabCategoryWiseSalesReport.SelectedTab.Name, "TabPgCriteria", TextCompare: false) == 0)
			{
				btnDeleteRowsEmpty.Visible = false;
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
