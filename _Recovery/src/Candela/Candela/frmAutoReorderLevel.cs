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
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAutoReorderLevel : Form, IGeneral
{
	private enum EnumgrdAllRecord
	{
		Product_Code,
		Product_Name,
		Quantity,
		product_item_id,
		Min_Level,
		Opt_Level,
		Max_Level,
		line_item_id,
		product_inventory_id,
		daily_Sales,
		Suggested_min_level,
		Suggested_opt_level,
		Suggested_max_level,
		percentageDiffMin,
		sd_dailySale,
		sd_min,
		sd_opt,
		sd_max,
		sd_Per
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("grpDestinationShopInfo")]
	private GroupBox _grpDestinationShopInfo;

	[AccessedThroughProperty("lstDesnShopInfo")]
	private uiListControl _lstDesnShopInfo;

	[AccessedThroughProperty("grpSourceShopInfo")]
	private GroupBox _grpSourceShopInfo;

	[AccessedThroughProperty("lstSourceShopInfo")]
	private uiListControl _lstSourceShopInfo;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnRptPrint")]
	private Button _btnRptPrint;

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

	[AccessedThroughProperty("grp_noofdays")]
	private GroupBox _grp_noofdays;

	[AccessedThroughProperty("txt_Minimum")]
	private TextBox _txt_Minimum;

	[AccessedThroughProperty("lbl_minimum")]
	private Label _lbl_minimum;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("txt_Maximum")]
	private TextBox _txt_Maximum;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txt_Optimal")]
	private TextBox _txt_Optimal;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("btn_Generate")]
	private Button _btn_Generate;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("chk_Maximum")]
	private CheckBox _chk_Maximum;

	[AccessedThroughProperty("chk_Optimal")]
	private CheckBox _chk_Optimal;

	[AccessedThroughProperty("btn_Round")]
	private Button _btn_Round;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("optAllItems")]
	private RadioButton _optAllItems;

	[AccessedThroughProperty("optOnlySoldItems")]
	private RadioButton _optOnlySoldItems;

	[AccessedThroughProperty("btnFindOutliers")]
	private Button _btnFindOutliers;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("lblSDVal")]
	private Label _lblSDVal;

	[AccessedThroughProperty("lblSD")]
	private Label _lblSD;

	[AccessedThroughProperty("txtSD")]
	private TextBox _txtSD;

	[AccessedThroughProperty("btnCopy")]
	private Button _btnCopy;

	[AccessedThroughProperty("chkOptimizeSave")]
	private CheckBox _chkOptimizeSave;

	[AccessedThroughProperty("tabPgAutoReorderMultiple")]
	private TabPage _tabPgAutoReorderMultiple;

	[AccessedThroughProperty("btnSaveReorder")]
	private Button _btnSaveReorder;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("optall")]
	private RadioButton _optall;

	[AccessedThroughProperty("optsold")]
	private RadioButton _optsold;

	[AccessedThroughProperty("uiCtrlProdSelection")]
	private uiCtrlReportCriteria _uiCtrlProdSelection;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("txtmax")]
	private TextBox _txtmax;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtopt")]
	private TextBox _txtopt;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtmin")]
	private TextBox _txtmin;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("lstShop")]
	private uiListControl _lstShop;

	[AccessedThroughProperty("btnCoppyToMax")]
	private Button _btnCoppyToMax;

	[AccessedThroughProperty("chkActualDays")]
	private CheckBox _chkActualDays;

	[AccessedThroughProperty("chkActualDaysMultiple")]
	private CheckBox _chkActualDaysMultiple;

	[AccessedThroughProperty("btnRefresh")]
	private Button _btnRefresh;

	[AccessedThroughProperty("btnRefreshM")]
	private Button _btnRefreshM;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	private NameValueCollection mobjControlList;

	private List<ProductInventoryLevelAndBlock> mobjModels;

	private ProductInventoryLevelAndBlock ObjModel;

	private DefProductInventoryLevelLog ObjModelLog;

	private string sqlStatement;

	private DataTable dtValidData;

	private string CopyMinToMax;

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabControl1_Selecting;
			EventHandler value3 = TabControl1_SelectedIndexChanged;
			if (_TabControl1 != null)
			{
				_TabControl1.Selecting -= value2;
				_TabControl1.SelectedIndexChanged -= value3;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.Selecting += value2;
				_TabControl1.SelectedIndexChanged += value3;
			}
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual GroupBox grpDestinationShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDestinationShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDestinationShopInfo = value;
		}
	}

	internal virtual uiListControl lstDesnShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDesnShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDesnShopInfo = value;
		}
	}

	internal virtual GroupBox grpSourceShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSourceShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSourceShopInfo = value;
		}
	}

	internal virtual uiListControl lstSourceShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSourceShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstSourceShopInfo_SelectedIndexChaned;
			if (_lstSourceShopInfo != null)
			{
				_lstSourceShopInfo.SelectedIndexChaned -= obj;
			}
			_lstSourceShopInfo = value;
			if (_lstSourceShopInfo != null)
			{
				_lstSourceShopInfo.SelectedIndexChaned += obj;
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

	internal virtual Button btnRptPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRptPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnRptPrint = value;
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
			_btnNew = value;
		}
	}

	internal virtual GroupBox grp_noofdays
	{
		[DebuggerNonUserCode]
		get
		{
			return _grp_noofdays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grp_noofdays = value;
		}
	}

	internal virtual TextBox txt_Minimum
	{
		[DebuggerNonUserCode]
		get
		{
			return _txt_Minimum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txt_Minimum_KeyPress;
			if (_txt_Minimum != null)
			{
				_txt_Minimum.KeyPress -= value2;
			}
			_txt_Minimum = value;
			if (_txt_Minimum != null)
			{
				_txt_Minimum.KeyPress += value2;
			}
		}
	}

	internal virtual Label lbl_minimum
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl_minimum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbl_minimum = value;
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

	internal virtual TextBox txt_Maximum
	{
		[DebuggerNonUserCode]
		get
		{
			return _txt_Maximum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txt_Maximum_KeyPress;
			if (_txt_Maximum != null)
			{
				_txt_Maximum.KeyPress -= value2;
			}
			_txt_Maximum = value;
			if (_txt_Maximum != null)
			{
				_txt_Maximum.KeyPress += value2;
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

	internal virtual TextBox txt_Optimal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txt_Optimal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txt_Optimal_KeyPress;
			if (_txt_Optimal != null)
			{
				_txt_Optimal.KeyPress -= value2;
			}
			_txt_Optimal = value;
			if (_txt_Optimal != null)
			{
				_txt_Optimal.KeyPress += value2;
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

	internal virtual Button btn_Generate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_Generate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_Generate_Click;
			if (_btn_Generate != null)
			{
				_btn_Generate.Click -= value2;
			}
			_btn_Generate = value;
			if (_btn_Generate != null)
			{
				_btn_Generate.Click += value2;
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

	internal virtual CheckBox chk_Maximum
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk_Maximum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chk_Maximum_CheckedChanged;
			if (_chk_Maximum != null)
			{
				_chk_Maximum.CheckedChanged -= value2;
			}
			_chk_Maximum = value;
			if (_chk_Maximum != null)
			{
				_chk_Maximum.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chk_Optimal
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk_Optimal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chk_Optimal_CheckedChanged;
			if (_chk_Optimal != null)
			{
				_chk_Optimal.CheckedChanged -= value2;
			}
			_chk_Optimal = value;
			if (_chk_Optimal != null)
			{
				_chk_Optimal.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btn_Round
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_Round;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_Round_Click;
			if (_btn_Round != null)
			{
				_btn_Round.Click -= value2;
			}
			_btn_Round = value;
			if (_btn_Round != null)
			{
				_btn_Round.Click += value2;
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

	internal virtual RadioButton optAllItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAllItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAllItems = value;
		}
	}

	internal virtual RadioButton optOnlySoldItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOnlySoldItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optOnlySoldItems = value;
		}
	}

	internal virtual Button btnFindOutliers
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFindOutliers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFindOutliers_Click;
			if (_btnFindOutliers != null)
			{
				_btnFindOutliers.Click -= value2;
			}
			_btnFindOutliers = value;
			if (_btnFindOutliers != null)
			{
				_btnFindOutliers.Click += value2;
			}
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

	internal virtual Label lblSDVal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSDVal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSDVal = value;
		}
	}

	internal virtual Label lblSD
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSD = value;
		}
	}

	internal virtual TextBox txtSD
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSD = value;
		}
	}

	internal virtual Button btnCopy
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCopy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCopy_Click;
			if (_btnCopy != null)
			{
				_btnCopy.Click -= value2;
			}
			_btnCopy = value;
			if (_btnCopy != null)
			{
				_btnCopy.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkOptimizeSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOptimizeSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkOptimizeSave_CheckedChanged;
			if (_chkOptimizeSave != null)
			{
				_chkOptimizeSave.CheckedChanged -= value2;
			}
			_chkOptimizeSave = value;
			if (_chkOptimizeSave != null)
			{
				_chkOptimizeSave.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabPage tabPgAutoReorderMultiple
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabPgAutoReorderMultiple;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabPgAutoReorderMultiple = value;
		}
	}

	internal virtual Button btnSaveReorder
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaveReorder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSaveReorder_Click;
			if (_btnSaveReorder != null)
			{
				_btnSaveReorder.Click -= value2;
			}
			_btnSaveReorder = value;
			if (_btnSaveReorder != null)
			{
				_btnSaveReorder.Click += value2;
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

	internal virtual RadioButton optall
	{
		[DebuggerNonUserCode]
		get
		{
			return _optall;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optall = value;
		}
	}

	internal virtual RadioButton optsold
	{
		[DebuggerNonUserCode]
		get
		{
			return _optsold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optsold = value;
		}
	}

	internal virtual uiCtrlReportCriteria uiCtrlProdSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProdSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uiCtrlProdSelection = value;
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

	internal virtual TextBox txtmax
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtmax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtmax = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual TextBox txtopt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtopt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtopt = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual TextBox txtmin
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtmin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtmin = value;
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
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

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTo = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFrom = value;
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

	internal virtual uiListControl lstShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShop = value;
		}
	}

	internal virtual Button btnCoppyToMax
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCoppyToMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCoppyToMax_Click;
			if (_btnCoppyToMax != null)
			{
				_btnCoppyToMax.Click -= value2;
			}
			_btnCoppyToMax = value;
			if (_btnCoppyToMax != null)
			{
				_btnCoppyToMax.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkActualDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkActualDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkActualDays_CheckedChanged;
			if (_chkActualDays != null)
			{
				_chkActualDays.CheckedChanged -= value2;
			}
			_chkActualDays = value;
			if (_chkActualDays != null)
			{
				_chkActualDays.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkActualDaysMultiple
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkActualDaysMultiple;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkActualDaysMultiple_CheckedChanged;
			if (_chkActualDaysMultiple != null)
			{
				_chkActualDaysMultiple.CheckedChanged -= value2;
			}
			_chkActualDaysMultiple = value;
			if (_chkActualDaysMultiple != null)
			{
				_chkActualDaysMultiple.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnRefresh
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefresh_Click;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click -= value2;
			}
			_btnRefresh = value;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click += value2;
			}
		}
	}

	internal virtual Button btnRefreshM
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefreshM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefreshM_Click;
			if (_btnRefreshM != null)
			{
				_btnRefreshM.Click -= value2;
			}
			_btnRefreshM = value;
			if (_btnRefreshM != null)
			{
				_btnRefreshM.Click += value2;
			}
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

	public frmAutoReorderLevel()
	{
		base.FormClosing += frmAutoReorderLevel_FormClosing;
		base.InputLanguageChanging += frmAutoReorderLevel_InputLanguageChanging;
		base.KeyDown += frmAutoReorderLevel_KeyDown;
		base.Load += frmAutoReorderLevel_Load;
		base.LocationChanged += frmAutoReorderLevel_LocationChanged;
		base.Resize += frmAutoReorderLevel_Resize;
		__ENCAddToList(this);
		mobjModels = new List<ProductInventoryLevelAndBlock>();
		ObjModel = new ProductInventoryLevelAndBlock();
		ObjModelLog = new DefProductInventoryLevelLog();
		CopyMinToMax = "No";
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
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.chkActualDays = new System.Windows.Forms.CheckBox();
		this.btnRefresh = new System.Windows.Forms.Button();
		this.btn_Generate = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.optAllItems = new System.Windows.Forms.RadioButton();
		this.optOnlySoldItems = new System.Windows.Forms.RadioButton();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.grp_noofdays = new System.Windows.Forms.GroupBox();
		this.txt_Maximum = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txt_Optimal = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txt_Minimum = new System.Windows.Forms.TextBox();
		this.lbl_minimum = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.grpDestinationShopInfo = new System.Windows.Forms.GroupBox();
		this.lstDesnShopInfo = new Candela.uiListControl();
		this.grpSourceShopInfo = new System.Windows.Forms.GroupBox();
		this.lstSourceShopInfo = new Candela.uiListControl();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnCoppyToMax = new System.Windows.Forms.Button();
		this.btnCopy = new System.Windows.Forms.Button();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.chk_Maximum = new System.Windows.Forms.CheckBox();
		this.chk_Optimal = new System.Windows.Forms.CheckBox();
		this.btn_Round = new System.Windows.Forms.Button();
		this.lblSDVal = new System.Windows.Forms.Label();
		this.lblSD = new System.Windows.Forms.Label();
		this.txtSD = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.tabPgAutoReorderMultiple = new System.Windows.Forms.TabPage();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.chkActualDaysMultiple = new System.Windows.Forms.CheckBox();
		this.btnRefreshM = new System.Windows.Forms.Button();
		this.btnSaveReorder = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.optall = new System.Windows.Forms.RadioButton();
		this.optsold = new System.Windows.Forms.RadioButton();
		this.uiCtrlProdSelection = new Candela.uiCtrlReportCriteria();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.txtmax = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtopt = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtmin = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.Label8 = new System.Windows.Forms.Label();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.lstShop = new Candela.uiListControl();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.chkOptimizeSave = new System.Windows.Forms.CheckBox();
		this.btnFindOutliers = new System.Windows.Forms.Button();
		this.btnRptPrint = new System.Windows.Forms.Button();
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
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.grp_noofdays.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.grpDestinationShopInfo.SuspendLayout();
		this.grpSourceShopInfo.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.tabPgAutoReorderMultiple.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		this.TabControl1.Controls.Add(this.tabPgAutoReorderMultiple);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl3 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(1028, 561);
		tabControl3.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TabPage1.Controls.Add(this.GroupBox12);
		this.TabPage1.Controls.Add(this.btn_Generate);
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.grp_noofdays);
		this.TabPage1.Controls.Add(this.GroupBox4);
		this.TabPage1.Controls.Add(this.grpDestinationShopInfo);
		this.TabPage1.Controls.Add(this.grpSourceShopInfo);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 535);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Auto Re-order Level ";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.chkActualDays);
		this.GroupBox12.Controls.Add(this.btnRefresh);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox12;
		location = new System.Drawing.Point(549, 32);
		groupBox.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox12;
		size = new System.Drawing.Size(217, 43);
		groupBox2.Size = size;
		this.GroupBox12.TabIndex = 11;
		this.GroupBox12.TabStop = false;
		this.chkActualDays.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkActualDays;
		location = new System.Drawing.Point(6, 17);
		checkBox.Location = location;
		this.chkActualDays.Name = "chkActualDays";
		System.Windows.Forms.CheckBox checkBox2 = this.chkActualDays;
		size = new System.Drawing.Size(83, 17);
		checkBox2.Size = size;
		this.chkActualDays.TabIndex = 9;
		this.chkActualDays.Text = "Actual Days";
		this.chkActualDays.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnRefresh;
		location = new System.Drawing.Point(95, 14);
		button.Location = location;
		this.btnRefresh.Name = "btnRefresh";
		System.Windows.Forms.Button button2 = this.btnRefresh;
		size = new System.Drawing.Size(94, 23);
		button2.Size = size;
		this.btnRefresh.TabIndex = 10;
		this.btnRefresh.Text = "Refresh Data";
		this.btnRefresh.UseVisualStyleBackColor = true;
		this.btnRefresh.Visible = false;
		System.Windows.Forms.Button button3 = this.btn_Generate;
		location = new System.Drawing.Point(778, 481);
		button3.Location = location;
		this.btn_Generate.Name = "btn_Generate";
		System.Windows.Forms.Button button4 = this.btn_Generate;
		size = new System.Drawing.Size(239, 48);
		button4.Size = size;
		this.btn_Generate.TabIndex = 8;
		this.btn_Generate.Text = "Generate";
		this.btn_Generate.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.GroupBox5);
		this.GroupBox2.Controls.Add(this.ctrlProductSelection);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(0, 81);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(767, 448);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 7;
		this.GroupBox2.TabStop = false;
		this.GroupBox5.Controls.Add(this.optAllItems);
		this.GroupBox5.Controls.Add(this.optOnlySoldItems);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(460, 13);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(284, 32);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.optAllItems.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optAllItems;
		location = new System.Drawing.Point(176, 10);
		radioButton.Location = location;
		this.optAllItems.Name = "optAllItems";
		System.Windows.Forms.RadioButton radioButton2 = this.optAllItems;
		size = new System.Drawing.Size(64, 17);
		radioButton2.Size = size;
		this.optAllItems.TabIndex = 1;
		this.optAllItems.TabStop = true;
		this.optAllItems.Text = "All Items";
		this.optAllItems.UseVisualStyleBackColor = true;
		this.optOnlySoldItems.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optOnlySoldItems;
		location = new System.Drawing.Point(19, 10);
		radioButton3.Location = location;
		this.optOnlySoldItems.Name = "optOnlySoldItems";
		System.Windows.Forms.RadioButton radioButton4 = this.optOnlySoldItems;
		size = new System.Drawing.Size(98, 17);
		radioButton4.Size = size;
		this.optOnlySoldItems.TabIndex = 0;
		this.optOnlySoldItems.TabStop = true;
		this.optOnlySoldItems.Text = "Only Sold Items";
		this.optOnlySoldItems.UseVisualStyleBackColor = true;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 418);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.grp_noofdays.BackColor = System.Drawing.SystemColors.Control;
		this.grp_noofdays.Controls.Add(this.txt_Maximum);
		this.grp_noofdays.Controls.Add(this.Label3);
		this.grp_noofdays.Controls.Add(this.txt_Optimal);
		this.grp_noofdays.Controls.Add(this.Label2);
		this.grp_noofdays.Controls.Add(this.txt_Minimum);
		this.grp_noofdays.Controls.Add(this.lbl_minimum);
		System.Windows.Forms.GroupBox groupBox7 = this.grp_noofdays;
		location = new System.Drawing.Point(253, 32);
		groupBox7.Location = location;
		this.grp_noofdays.Name = "grp_noofdays";
		System.Windows.Forms.GroupBox groupBox8 = this.grp_noofdays;
		size = new System.Drawing.Size(291, 43);
		groupBox8.Size = size;
		this.grp_noofdays.TabIndex = 5;
		this.grp_noofdays.TabStop = false;
		this.grp_noofdays.Text = "No. of Days";
		System.Windows.Forms.TextBox textBox = this.txt_Maximum;
		location = new System.Drawing.Point(242, 16);
		textBox.Location = location;
		this.txt_Maximum.MaxLength = 3;
		this.txt_Maximum.Name = "txt_Maximum";
		System.Windows.Forms.TextBox textBox2 = this.txt_Maximum;
		size = new System.Drawing.Size(33, 20);
		textBox2.Size = size;
		this.txt_Maximum.TabIndex = 5;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(185, 21);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(51, 13);
		label2.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "Maximum";
		System.Windows.Forms.TextBox textBox3 = this.txt_Optimal;
		location = new System.Drawing.Point(146, 17);
		textBox3.Location = location;
		this.txt_Optimal.MaxLength = 3;
		this.txt_Optimal.Name = "txt_Optimal";
		System.Windows.Forms.TextBox textBox4 = this.txt_Optimal;
		size = new System.Drawing.Size(33, 20);
		textBox4.Size = size;
		this.txt_Optimal.TabIndex = 3;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(98, 21);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(42, 13);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Optimal";
		System.Windows.Forms.TextBox textBox5 = this.txt_Minimum;
		location = new System.Drawing.Point(58, 17);
		textBox5.Location = location;
		this.txt_Minimum.MaxLength = 3;
		this.txt_Minimum.Name = "txt_Minimum";
		System.Windows.Forms.TextBox textBox6 = this.txt_Minimum;
		size = new System.Drawing.Size(33, 20);
		textBox6.Size = size;
		this.txt_Minimum.TabIndex = 1;
		this.lbl_minimum.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lbl_minimum;
		location = new System.Drawing.Point(6, 21);
		label5.Location = location;
		this.lbl_minimum.Name = "lbl_minimum";
		System.Windows.Forms.Label label6 = this.lbl_minimum;
		size = new System.Drawing.Size(48, 13);
		label6.Size = size;
		this.lbl_minimum.TabIndex = 0;
		this.lbl_minimum.Text = "Minimum";
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(3, 32);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(248, 43);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 4;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(136, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(94, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(117, 16);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label8.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(17, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.grpDestinationShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpDestinationShopInfo.Controls.Add(this.lstDesnShopInfo);
		System.Windows.Forms.GroupBox groupBox11 = this.grpDestinationShopInfo;
		location = new System.Drawing.Point(778, 247);
		groupBox11.Location = location;
		this.grpDestinationShopInfo.Name = "grpDestinationShopInfo";
		System.Windows.Forms.GroupBox groupBox12 = this.grpDestinationShopInfo;
		size = new System.Drawing.Size(237, 228);
		groupBox12.Size = size;
		this.grpDestinationShopInfo.TabIndex = 3;
		this.grpDestinationShopInfo.TabStop = false;
		this.lstDesnShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDesnShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDesnShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstDesnShopInfo.disableWhenChecked = false;
		this.lstDesnShopInfo.HeadingLabelName = null;
		this.lstDesnShopInfo.HeadingText = "Destination Shop Info";
		Candela.uiListControl obj3 = this.lstDesnShopInfo;
		location = new System.Drawing.Point(6, 8);
		obj3.Location = location;
		this.lstDesnShopInfo.Name = "lstDesnShopInfo";
		this.lstDesnShopInfo.OnlyActiveShops = true;
		this.lstDesnShopInfo.ShopOwnerID = null;
		this.lstDesnShopInfo.ShowAddNewButton = false;
		this.lstDesnShopInfo.ShowFilterButton = true;
		this.lstDesnShopInfo.ShowInverse = false;
		this.lstDesnShopInfo.ShowMagnifierButton = true;
		this.lstDesnShopInfo.ShowNoCheck = false;
		this.lstDesnShopInfo.ShowResetAllButton = false;
		this.lstDesnShopInfo.ShowSelectall = false;
		Candela.uiListControl obj4 = this.lstDesnShopInfo;
		size = new System.Drawing.Size(225, 240);
		obj4.Size = size;
		this.lstDesnShopInfo.TabIndex = 0;
		this.lstDesnShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.grpSourceShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpSourceShopInfo.Controls.Add(this.lstSourceShopInfo);
		System.Windows.Forms.GroupBox groupBox13 = this.grpSourceShopInfo;
		location = new System.Drawing.Point(778, 6);
		groupBox13.Location = location;
		this.grpSourceShopInfo.Name = "grpSourceShopInfo";
		System.Windows.Forms.GroupBox groupBox14 = this.grpSourceShopInfo;
		size = new System.Drawing.Size(237, 235);
		groupBox14.Size = size;
		this.grpSourceShopInfo.TabIndex = 2;
		this.grpSourceShopInfo.TabStop = false;
		this.lstSourceShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSourceShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSourceShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstSourceShopInfo.disableWhenChecked = false;
		this.lstSourceShopInfo.HeadingLabelName = null;
		this.lstSourceShopInfo.HeadingText = "Source Shop Info";
		Candela.uiListControl obj5 = this.lstSourceShopInfo;
		location = new System.Drawing.Point(6, 8);
		obj5.Location = location;
		this.lstSourceShopInfo.Name = "lstSourceShopInfo";
		this.lstSourceShopInfo.OnlyActiveShops = true;
		this.lstSourceShopInfo.ShopOwnerID = null;
		this.lstSourceShopInfo.ShowAddNewButton = false;
		this.lstSourceShopInfo.ShowFilterButton = true;
		this.lstSourceShopInfo.ShowInverse = true;
		this.lstSourceShopInfo.ShowMagnifierButton = false;
		this.lstSourceShopInfo.ShowNoCheck = false;
		this.lstSourceShopInfo.ShowResetAllButton = false;
		this.lstSourceShopInfo.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstSourceShopInfo;
		size = new System.Drawing.Size(225, 240);
		obj6.Size = size;
		this.lstSourceShopInfo.TabIndex = 0;
		this.lstSourceShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.TabPage2.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		margin = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = margin;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(1020, 535);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Result";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.btnCoppyToMax);
		this.GroupBox3.Controls.Add(this.btnCopy);
		this.GroupBox3.Controls.Add(this.GroupBox8);
		this.GroupBox3.Controls.Add(this.btn_Round);
		this.GroupBox3.Controls.Add(this.lblSDVal);
		this.GroupBox3.Controls.Add(this.lblSD);
		this.GroupBox3.Controls.Add(this.txtSD);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.grdAllRecords);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox3;
		location = new System.Drawing.Point(3, 6);
		groupBox15.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 523);
		groupBox16.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button5 = this.btnCoppyToMax;
		location = new System.Drawing.Point(516, 12);
		button5.Location = location;
		this.btnCoppyToMax.Name = "btnCoppyToMax";
		System.Windows.Forms.Button button6 = this.btnCoppyToMax;
		size = new System.Drawing.Size(156, 23);
		button6.Size = size;
		this.btnCoppyToMax.TabIndex = 13;
		this.btnCoppyToMax.Text = "Copy New Min. to New Max";
		this.btnCoppyToMax.UseVisualStyleBackColor = true;
		this.btnCoppyToMax.Visible = false;
		System.Windows.Forms.Button button7 = this.btnCopy;
		location = new System.Drawing.Point(354, 12);
		button7.Location = location;
		this.btnCopy.Name = "btnCopy";
		System.Windows.Forms.Button button8 = this.btnCopy;
		size = new System.Drawing.Size(156, 23);
		button8.Size = size;
		this.btnCopy.TabIndex = 12;
		this.btnCopy.Text = "Copy New Min. to New Opt.";
		this.btnCopy.UseVisualStyleBackColor = true;
		this.btnCopy.Visible = false;
		this.GroupBox8.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox8.Controls.Add(this.chk_Maximum);
		this.GroupBox8.Controls.Add(this.chk_Optimal);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox8;
		location = new System.Drawing.Point(811, 4);
		groupBox17.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox8;
		size = new System.Drawing.Size(188, 34);
		groupBox18.Size = size;
		this.GroupBox8.TabIndex = 0;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Display Option";
		this.chk_Maximum.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chk_Maximum;
		location = new System.Drawing.Point(98, 14);
		checkBox3.Location = location;
		this.chk_Maximum.Name = "chk_Maximum";
		System.Windows.Forms.CheckBox checkBox4 = this.chk_Maximum;
		size = new System.Drawing.Size(70, 17);
		checkBox4.Size = size;
		this.chk_Maximum.TabIndex = 0;
		this.chk_Maximum.Text = "Maximum";
		this.chk_Maximum.UseVisualStyleBackColor = true;
		this.chk_Optimal.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chk_Optimal;
		location = new System.Drawing.Point(19, 14);
		checkBox5.Location = location;
		this.chk_Optimal.Name = "chk_Optimal";
		System.Windows.Forms.CheckBox checkBox6 = this.chk_Optimal;
		size = new System.Drawing.Size(61, 17);
		checkBox6.Size = size;
		this.chk_Optimal.TabIndex = 0;
		this.chk_Optimal.Text = "Optimal";
		this.chk_Optimal.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btn_Round;
		location = new System.Drawing.Point(730, 12);
		button9.Location = location;
		this.btn_Round.Name = "btn_Round";
		System.Windows.Forms.Button button10 = this.btn_Round;
		size = new System.Drawing.Size(75, 23);
		button10.Size = size;
		this.btn_Round.TabIndex = 0;
		this.btn_Round.Text = "Rounding";
		this.btn_Round.UseVisualStyleBackColor = true;
		this.lblSDVal.AutoSize = true;
		this.lblSDVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.lblSDVal;
		location = new System.Drawing.Point(276, 13);
		label9.Location = location;
		this.lblSDVal.Name = "lblSDVal";
		System.Windows.Forms.Label label10 = this.lblSDVal;
		size = new System.Drawing.Size(60, 13);
		label10.Size = size;
		this.lblSDVal.TabIndex = 11;
		this.lblSDVal.Text = "SD Value";
		this.lblSDVal.Visible = false;
		this.lblSD.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblSD;
		location = new System.Drawing.Point(221, 13);
		label11.Location = location;
		this.lblSD.Name = "lblSD";
		System.Windows.Forms.Label label12 = this.lblSD;
		size = new System.Drawing.Size(55, 13);
		label12.Size = size;
		this.lblSD.TabIndex = 10;
		this.lblSD.Text = "SD Value:";
		this.lblSD.Visible = false;
		System.Windows.Forms.TextBox textBox7 = this.txtSD;
		location = new System.Drawing.Point(110, 10);
		textBox7.Location = location;
		this.txtSD.Name = "txtSD";
		System.Windows.Forms.TextBox textBox8 = this.txtSD;
		size = new System.Drawing.Size(105, 20);
		textBox8.Size = size;
		this.txtSD.TabIndex = 9;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(6, 13);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(98, 13);
		label14.Size = size;
		this.Label4.TabIndex = 8;
		this.Label4.Text = "Standard Deviation";
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 78);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 444);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 44);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1001, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.tabPgAutoReorderMultiple.Controls.Add(this.GroupBox10);
		this.tabPgAutoReorderMultiple.Controls.Add(this.btnSaveReorder);
		this.tabPgAutoReorderMultiple.Controls.Add(this.GroupBox1);
		this.tabPgAutoReorderMultiple.Controls.Add(this.GroupBox7);
		this.tabPgAutoReorderMultiple.Controls.Add(this.GroupBox9);
		this.tabPgAutoReorderMultiple.Controls.Add(this.GroupBox11);
		System.Windows.Forms.TabPage tabPage7 = this.tabPgAutoReorderMultiple;
		location = new System.Drawing.Point(4, 22);
		tabPage7.Location = location;
		this.tabPgAutoReorderMultiple.Name = "tabPgAutoReorderMultiple";
		System.Windows.Forms.TabPage tabPage8 = this.tabPgAutoReorderMultiple;
		margin = new System.Windows.Forms.Padding(3);
		tabPage8.Padding = margin;
		System.Windows.Forms.TabPage tabPage9 = this.tabPgAutoReorderMultiple;
		size = new System.Drawing.Size(1020, 535);
		tabPage9.Size = size;
		this.tabPgAutoReorderMultiple.TabIndex = 2;
		this.tabPgAutoReorderMultiple.Text = "Auto Re-order Level for Multiple Shops";
		this.tabPgAutoReorderMultiple.UseVisualStyleBackColor = true;
		this.GroupBox10.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox10.Controls.Add(this.chkActualDaysMultiple);
		this.GroupBox10.Controls.Add(this.btnRefreshM);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox10;
		location = new System.Drawing.Point(553, 32);
		groupBox19.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox10;
		size = new System.Drawing.Size(200, 43);
		groupBox20.Size = size;
		this.GroupBox10.TabIndex = 17;
		this.GroupBox10.TabStop = false;
		this.chkActualDaysMultiple.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkActualDaysMultiple;
		location = new System.Drawing.Point(8, 17);
		checkBox7.Location = location;
		this.chkActualDaysMultiple.Name = "chkActualDaysMultiple";
		System.Windows.Forms.CheckBox checkBox8 = this.chkActualDaysMultiple;
		size = new System.Drawing.Size(83, 17);
		checkBox8.Size = size;
		this.chkActualDaysMultiple.TabIndex = 15;
		this.chkActualDaysMultiple.Text = "Actual Days";
		this.chkActualDaysMultiple.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnRefreshM;
		location = new System.Drawing.Point(97, 14);
		button11.Location = location;
		this.btnRefreshM.Name = "btnRefreshM";
		System.Windows.Forms.Button button12 = this.btnRefreshM;
		size = new System.Drawing.Size(94, 23);
		button12.Size = size;
		this.btnRefreshM.TabIndex = 16;
		this.btnRefreshM.Text = "Refresh Data";
		this.btnRefreshM.UseVisualStyleBackColor = true;
		this.btnRefreshM.Visible = false;
		System.Windows.Forms.Button button13 = this.btnSaveReorder;
		location = new System.Drawing.Point(780, 481);
		button13.Location = location;
		this.btnSaveReorder.Name = "btnSaveReorder";
		System.Windows.Forms.Button button14 = this.btnSaveReorder;
		size = new System.Drawing.Size(239, 48);
		button14.Size = size;
		this.btnSaveReorder.TabIndex = 14;
		this.btnSaveReorder.Text = "Save Reorder Level";
		this.btnSaveReorder.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox6);
		this.GroupBox1.Controls.Add(this.uiCtrlProdSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox1;
		location = new System.Drawing.Point(2, 81);
		groupBox21.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox1;
		size = new System.Drawing.Size(767, 448);
		groupBox22.Size = size;
		this.GroupBox1.TabIndex = 13;
		this.GroupBox1.TabStop = false;
		this.GroupBox6.Controls.Add(this.optall);
		this.GroupBox6.Controls.Add(this.optsold);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox6;
		location = new System.Drawing.Point(460, 13);
		groupBox23.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox6;
		size = new System.Drawing.Size(284, 32);
		groupBox24.Size = size;
		this.GroupBox6.TabIndex = 1;
		this.GroupBox6.TabStop = false;
		this.optall.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optall;
		location = new System.Drawing.Point(176, 10);
		radioButton5.Location = location;
		this.optall.Name = "optall";
		System.Windows.Forms.RadioButton radioButton6 = this.optall;
		size = new System.Drawing.Size(64, 17);
		radioButton6.Size = size;
		this.optall.TabIndex = 1;
		this.optall.TabStop = true;
		this.optall.Text = "All Items";
		this.optall.UseVisualStyleBackColor = true;
		this.optsold.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optsold;
		location = new System.Drawing.Point(19, 10);
		radioButton7.Location = location;
		this.optsold.Name = "optsold";
		System.Windows.Forms.RadioButton radioButton8 = this.optsold;
		size = new System.Drawing.Size(98, 17);
		radioButton8.Size = size;
		this.optsold.TabIndex = 0;
		this.optsold.TabStop = true;
		this.optsold.Text = "Only Sold Items";
		this.optsold.UseVisualStyleBackColor = true;
		this.uiCtrlProdSelection.BackColor = System.Drawing.Color.Transparent;
		this.uiCtrlProdSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj7 = this.uiCtrlProdSelection;
		location = new System.Drawing.Point(6, 19);
		obj7.Location = location;
		this.uiCtrlProdSelection.Name = "uiCtrlProdSelection";
		Candela.uiCtrlReportCriteria obj8 = this.uiCtrlProdSelection;
		size = new System.Drawing.Size(752, 418);
		obj8.Size = size;
		this.uiCtrlProdSelection.TabIndex = 0;
		this.uiCtrlProdSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.txtmax);
		this.GroupBox7.Controls.Add(this.Label5);
		this.GroupBox7.Controls.Add(this.txtopt);
		this.GroupBox7.Controls.Add(this.Label6);
		this.GroupBox7.Controls.Add(this.txtmin);
		this.GroupBox7.Controls.Add(this.Label7);
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox7;
		location = new System.Drawing.Point(255, 32);
		groupBox25.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox7;
		size = new System.Drawing.Size(291, 43);
		groupBox26.Size = size;
		this.GroupBox7.TabIndex = 12;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "No. of Days";
		System.Windows.Forms.TextBox textBox9 = this.txtmax;
		location = new System.Drawing.Point(242, 16);
		textBox9.Location = location;
		this.txtmax.MaxLength = 3;
		this.txtmax.Name = "txtmax";
		System.Windows.Forms.TextBox textBox10 = this.txtmax;
		size = new System.Drawing.Size(33, 20);
		textBox10.Size = size;
		this.txtmax.TabIndex = 5;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label5;
		location = new System.Drawing.Point(185, 21);
		label15.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label16 = this.Label5;
		size = new System.Drawing.Size(51, 13);
		label16.Size = size;
		this.Label5.TabIndex = 4;
		this.Label5.Text = "Maximum";
		System.Windows.Forms.TextBox textBox11 = this.txtopt;
		location = new System.Drawing.Point(146, 17);
		textBox11.Location = location;
		this.txtopt.MaxLength = 3;
		this.txtopt.Name = "txtopt";
		System.Windows.Forms.TextBox textBox12 = this.txtopt;
		size = new System.Drawing.Size(33, 20);
		textBox12.Size = size;
		this.txtopt.TabIndex = 3;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label6;
		location = new System.Drawing.Point(98, 21);
		label17.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label18 = this.Label6;
		size = new System.Drawing.Size(42, 13);
		label18.Size = size;
		this.Label6.TabIndex = 2;
		this.Label6.Text = "Optimal";
		System.Windows.Forms.TextBox textBox13 = this.txtmin;
		location = new System.Drawing.Point(58, 17);
		textBox13.Location = location;
		this.txtmin.MaxLength = 3;
		this.txtmin.Name = "txtmin";
		System.Windows.Forms.TextBox textBox14 = this.txtmin;
		size = new System.Drawing.Size(33, 20);
		textBox14.Size = size;
		this.txtmin.TabIndex = 1;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label7;
		location = new System.Drawing.Point(6, 21);
		label19.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label20 = this.Label7;
		size = new System.Drawing.Size(48, 13);
		label20.Size = size;
		this.Label7.TabIndex = 0;
		this.Label7.Text = "Minimum";
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.dtpTo);
		this.GroupBox9.Controls.Add(this.Label8);
		this.GroupBox9.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox9;
		location = new System.Drawing.Point(5, 32);
		groupBox27.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox9;
		size = new System.Drawing.Size(248, 43);
		groupBox28.Size = size;
		this.GroupBox9.TabIndex = 11;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Date Range";
		this.dtpTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpTo;
		location = new System.Drawing.Point(136, 17);
		dateTimePicker5.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpTo;
		size = new System.Drawing.Size(94, 20);
		dateTimePicker6.Size = size;
		this.dtpTo.TabIndex = 2;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label8;
		location = new System.Drawing.Point(117, 16);
		label21.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label22 = this.Label8;
		size = new System.Drawing.Size(13, 13);
		label22.Size = size;
		this.Label8.TabIndex = 1;
		this.Label8.Text = "_";
		this.dtpFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpFrom;
		location = new System.Drawing.Point(17, 17);
		dateTimePicker7.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpFrom;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker8.Size = size;
		this.dtpFrom.TabIndex = 0;
		this.GroupBox11.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox11.Controls.Add(this.lstShop);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox11;
		location = new System.Drawing.Point(780, 6);
		groupBox29.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox11;
		size = new System.Drawing.Size(237, 469);
		groupBox30.Size = size;
		this.GroupBox11.TabIndex = 9;
		this.GroupBox11.TabStop = false;
		this.lstShop.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShop.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShop.BackColor = System.Drawing.Color.Transparent;
		this.lstShop.disableWhenChecked = false;
		this.lstShop.HeadingLabelName = null;
		this.lstShop.HeadingText = "Shop Info";
		Candela.uiListControl obj9 = this.lstShop;
		location = new System.Drawing.Point(6, 8);
		obj9.Location = location;
		this.lstShop.Name = "lstShop";
		this.lstShop.OnlyActiveShops = true;
		this.lstShop.ShopOwnerID = null;
		this.lstShop.ShowAddNewButton = false;
		this.lstShop.ShowFilterButton = true;
		this.lstShop.ShowInverse = true;
		this.lstShop.ShowMagnifierButton = false;
		this.lstShop.ShowNoCheck = false;
		this.lstShop.ShowResetAllButton = false;
		this.lstShop.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstShop;
		size = new System.Drawing.Size(225, 455);
		obj10.Size = size;
		this.lstShop.TabIndex = 0;
		this.lstShop.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.Panel1.Controls.Add(this.chkOptimizeSave);
		this.Panel1.Controls.Add(this.btnFindOutliers);
		this.Panel1.Controls.Add(this.btnRptPrint);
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
		location = new System.Drawing.Point(0, 561);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 12;
		this.chkOptimizeSave.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkOptimizeSave;
		location = new System.Drawing.Point(644, 17);
		checkBox9.Location = location;
		this.chkOptimizeSave.Name = "chkOptimizeSave";
		System.Windows.Forms.CheckBox checkBox10 = this.chkOptimizeSave;
		size = new System.Drawing.Size(74, 17);
		checkBox10.Size = size;
		this.chkOptimizeSave.TabIndex = 11;
		this.chkOptimizeSave.Text = "Fast Save";
		this.chkOptimizeSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnFindOutliers;
		location = new System.Drawing.Point(798, 0);
		button15.Location = location;
		this.btnFindOutliers.Name = "btnFindOutliers";
		System.Windows.Forms.Button button16 = this.btnFindOutliers;
		size = new System.Drawing.Size(104, 48);
		button16.Size = size;
		this.btnFindOutliers.TabIndex = 1;
		this.btnFindOutliers.Text = "Find Outliers";
		this.btnFindOutliers.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnRptPrint;
		location = new System.Drawing.Point(911, 1);
		button17.Location = location;
		this.btnRptPrint.Name = "btnRptPrint";
		System.Windows.Forms.Button button18 = this.btnRptPrint;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnRptPrint.TabIndex = 10;
		this.btnRptPrint.Tag = "HideText";
		this.btnRptPrint.Text = " ";
		this.btnRptPrint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button19.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button20 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button21.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button22 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button23.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button24 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button25.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button26 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button27.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button28 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button29.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button30 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button31.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button32 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button33.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button34 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button35.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button36 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button37.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button38 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		size = new System.Drawing.Size(1030, 741);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAutoReorderLevel";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.GroupBox12.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.grp_noofdays.ResumeLayout(false);
		this.grp_noofdays.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.grpDestinationShopInfo.ResumeLayout(false);
		this.grpSourceShopInfo.ResumeLayout(false);
		this.TabPage2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.tabPgAutoReorderMultiple.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.GroupBox11.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
	}

	public object SetbuttonConfiguration(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		object result = default(object);
		return result;
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[0].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			if (mobjControlList["BlockMinLevel"] != null)
			{
				grdAllRecords.RootTable.Columns[10].FilterEditType = FilterEditType.NoEdit;
				grdAllRecords.RootTable.Columns[10].EditType = EditType.NoEdit;
				btnCopy.Visible = true;
				btnCoppyToMax.Visible = true;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "SD", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			}
			grdAllRecords.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].CellStyle.BackColor = Color.Aquamarine;
			grdAllRecords.RootTable.Columns[6].CellStyle.BackColor = Color.Aquamarine;
			grdAllRecords.RootTable.Columns[5].CellStyle.BackColor = Color.Aquamarine;
			grdAllRecords.RootTable.Columns[10].CellStyle.BackColor = Color.Aqua;
			grdAllRecords.RootTable.Columns[11].CellStyle.BackColor = Color.Aqua;
			grdAllRecords.RootTable.Columns[12].CellStyle.BackColor = Color.Aqua;
			grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnSave.Enabled = true;
				btnExit.Enabled = true;
				btnCancel.Enabled = false;
				btnDelete.Enabled = false;
				btnFirst.Enabled = false;
				btnLast.Enabled = false;
				btnNew.Enabled = false;
				btnNext.Enabled = false;
				btnPrevious.Enabled = false;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			if (mobjControlList["BlockMinLevel"] != null)
			{
				txt_Minimum.Text = Conversions.ToString(0);
				txt_Minimum.Enabled = false;
				txtmin.Text = Conversions.ToString(0);
				txtmin.Enabled = false;
			}
			else
			{
				txt_Minimum.Enabled = true;
				txtmin.Enabled = true;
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
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		checked
		{
			try
			{
				mobjModels = new List<ProductInventoryLevelAndBlock>();
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				GridEXRow[] rows = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					ObjModel = new ProductInventoryLevelAndBlock();
					ObjModel.Opt = (int)Math.Round(Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(gridEXRow.Cells[11].Value, ""))));
					ObjModel.Max = Conversions.ToString(Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(gridEXRow.Cells[12].Value, ""))));
					ObjModel.Min = Conversions.ToString(Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(gridEXRow.Cells[10].Value, ""))));
					ObjModel.Reorderpoint = 0;
					ObjModel.LineItem = Conversions.ToString(Conversion.Val(gridEXRow.Cells[7].Value.ToString()));
					ObjModel.ProductInventoryId = (int)Math.Round(Conversion.Val(gridEXRow.Cells[8].Value.ToString()));
					ObjModel.DesnShopID = Conversions.ToInteger(lstDesnShopInfo.SelectedIDs);
					ObjModel.Product_Item_id = (int)Math.Round(Conversion.Val(gridEXRow.Cells[3].Value.ToString()));
					mobjModels.Add(ObjModel);
				}
				ObjModelLog.SqlStatement = sqlStatement;
				ObjModelLog.FromDate = Conversions.ToDate(dtpFromDate.Value.ToString("yyyy-MM-dd"));
				ObjModelLog.ToDate = Conversions.ToDate(dtpToDate.Value.ToString("yyyy-MM-dd"));
				ObjModelLog.SourceShopInfo = lstSourceShopInfo.SelectedItems;
				ObjModelLog.DestinationShopInfo = lstDesnShopInfo.SelectedItems;
				ObjModelLog.NoOfDays = txt_Minimum.Text + " ," + txt_Optimal.Text + " ," + txt_Maximum.Text;
				ObjModelLog.FilterType = Conversions.ToString(Interaction.IIf(optOnlySoldItems.Checked, "Only Sold Items", "All Items"));
				ObjModelLog.CopyMinToMax = CopyMinToMax;
				ObjModelLog.UserId = ModUtlVariables.gObjUserInfo.UserID;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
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

	public void ReSetControls(string Condition = "")
	{
		btnFindOutliers.Visible = false;
		CopyMinToMax = "No";
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "Save"))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					FillModel();
					if (chkOptimizeSave.Checked)
					{
						DataTable dt = (DataTable)grdAllRecords.DataSource;
						if (new ProductInventoryLevelAndBlockDAL().AddReorderNew(mobjModels, dt))
						{
							new ProductInventoryLevelAndBlockDAL().AddProdInvLevelLog(ObjModelLog);
							if (ModUtlVariables.gblnShowAfterUpdateMessages)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterSaving"));
							}
							bool flag;
							try
							{
								flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ExportInvLevelGrid"));
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								flag = false;
								ProjectData.ClearProjectError();
							}
							try
							{
								if (flag)
								{
									ModUtlGlobalFunctions.ExportToCSV(Strings.Format(dtpFromDate.Value.Date, "dd-MM-yyyy"), "InvLevelGridSave", grdAllRecords);
								}
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								ProjectData.ClearProjectError();
							}
							ReSetControls();
						}
					}
					else if (new ProductInventoryLevelAndBlockDAL().AddReorder(mobjModels))
					{
						new ProductInventoryLevelAndBlockDAL().AddProdInvLevelLog(ObjModelLog);
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterSaving"));
						}
						bool flag2;
						try
						{
							flag2 = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ExportInvLevelGrid"));
						}
						catch (Exception ex5)
						{
							ProjectData.SetProjectError(ex5);
							Exception ex6 = ex5;
							flag2 = false;
							ProjectData.ClearProjectError();
						}
						try
						{
							if (flag2)
							{
								ModUtlGlobalFunctions.ExportToCSV(Strings.Format(dtpFromDate.Value.Date, "dd-MM-yyyy"), "InvLevelGridSave", grdAllRecords);
							}
						}
						catch (Exception ex7)
						{
							ProjectData.SetProjectError(ex7);
							Exception ex8 = ex7;
							ProjectData.ClearProjectError();
						}
						ReSetControls();
					}
				}
			}
		}
		catch (Exception ex9)
		{
			ProjectData.SetProjectError(ex9);
			Exception ex10 = ex9;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex10.Message, global::Utility.Utility.gstrMsgDuplicateName, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex10.Message, global::Utility.Utility.gstrMsgDuplicateCode, TextCompare: false) != 0)
				{
					throw ex10;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
			}
			ProjectData.ClearProjectError();
		}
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
		btnFirst.Enabled = false;
		btnLast.Enabled = false;
		btnPrevious.Enabled = false;
		btnNext.Enabled = false;
		btnRptPrint.Visible = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) >= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrDateRangechk"));
				dtpFromDate.Focus();
				return false;
			}
			if (mobjControlList["BlockMinLevel"] == null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txt_Minimum.Text, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMinimumValueRequired"));
				txt_Minimum.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txt_Optimal.Text, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrOptimalValueRequired"));
				txt_Optimal.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txt_Maximum.Text, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMaximumValueRequired"));
				txt_Maximum.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedIDs, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrSelectLineItem"));
				ctrlProductSelection.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstSourceShopInfo.SelectedIDs, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstSourceShopInfo.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Save", TextCompare: false) == 0 && grdAllRecords.RowCount == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("There is no record in grid to be saved");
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

	private void frmAutoReorderLevel_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmAutoReorderLevel_InputLanguageChanging(object sender, InputLanguageChangingEventArgs e)
	{
		e.Cancel = true;
	}

	private void frmAutoReorderLevel_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Auto Reorder Inventory");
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
			ProjectData.ClearProjectError();
		}
	}

	private void frmAutoReorderLevel_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			ctrlProductSelection.ConfigureControl();
			lstDesnShopInfo.ShowMagnifierButton = true;
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
				TabControl1.TabPages.Remove(tabPgAutoReorderMultiple);
			}
			if (ctrlProductSelection.lstLineItems.ListItem.Items.Count > 0)
			{
				DataTable dataSource = ((DataView)ctrlProductSelection.lstLineItems.ListItem.DataSource).ToTable("LineItems").Copy();
				ctrlProductSelection.lstLineItems.ListItem.DataSource = dataSource;
			}
			ctrlProductSelection.Focus();
			lstSourceShopInfo.ConfigureControl();
			lstDesnShopInfo.ConfigureControl();
			lstDesnShopInfo.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstSourceShopInfo_SelectedIndexChaned(null, null);
			dtpFromDate.Value = dtpFromDate.Value.AddDays(-7.0);
			ReSetControls();
			optAllItems.Checked = true;
			AutoReorderMultipletabSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmAutoReorderLevel_LocationChanged(object sender, EventArgs e)
	{
	}

	private void frmAutoReorderLevel_Resize(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Maximized;
	}

	private void btn_Generate_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				ShowResultWithoutRound();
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void ShowResult()
	{
		try
		{
			int num = int.Parse(dtpToDate.Value.Subtract(dtpFromDate.Value).Days.ToString());
			num = checked(num + 1);
			ModUtlGlobalFunctions.ShowProgressBar("Retrieving Data", this);
			Application.DoEvents();
			lblSDVal.Visible = false;
			lblSD.Visible = false;
			lblSDVal.Text = "";
			string text = default(string);
			if (chkActualDays.Checked)
			{
				ModUtlGlobalFunctions.ShowProgressBar("Executing stock for each day", this);
				text = "exec spBuildDaysForInvLevel '" + dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00") + "', '" + dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59") + "'," + lstDesnShopInfo.SelectedIDs + " ";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			if (optOnlySoldItems.Checked)
			{
				text = "SELECT     tblDefProducts.Product_code, tblDefProducts.item_name as Product_Name, SUM(tblSalesLineItems.qty) AS Sale_Qty, tblDefProductPrice.product_item_id,  tdpiln.min_level as Min, tdpiln.opt_level as Opt, tdpiln.max_level As Max, tblDefProducts.line_item_id, ISNULL(tdpiln.product_inventory_id, 0) AS product_inventory_id, ";
				text = (chkActualDays.Checked ? (text + " (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) AS Daily_Sale,") : (text + " (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") AS Daily_Sale,"));
				text = ((mobjControlList["BlockMinLevel"] != null) ? (text + " isnull(tdpiln.min_level,0) as New_Min ") : (chkActualDays.Checked ? (text + " CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Minimum.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Minimum.Text + " ) END AS New_Min ") : (text + " CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Minimum.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Minimum.Text + " ) END AS New_Min ")));
				if (mobjControlList["BlockMinLevel"] != null)
				{
					if (!chkActualDays.Checked)
					{
						text = text + " ,Case when (CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " ) END < ";
						text += " isnull(tdpiln.min_level,0)) then  ";
						text += " isnull(tdpiln.min_level,0)  ";
						text = text + " Else CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " ) END  End as New_Opt ,";
						text = text + " Case when (CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " ) END < ";
						text += " isnull(tdpiln.min_level,0)) then  ";
						text += " isnull(tdpiln.min_level,0)  ";
						text = text + " Else CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " ) END  End as New_Max ";
					}
					else
					{
						text = text + " ,Case when (CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " ) END < ";
						text += " isnull(tdpiln.min_level,0)) then  ";
						text += " isnull(tdpiln.min_level,0)  ";
						text = text + " Else CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " ) END  End as New_Opt ,";
						text = text + " Case when (CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " ) END < ";
						text += " isnull(tdpiln.min_level,0)) then  ";
						text += " isnull(tdpiln.min_level,0)  ";
						text = text + " Else CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " ) END  End as New_Max ";
					}
				}
				else if (!chkActualDays.Checked)
				{
					text = text + " ,CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " ) END AS New_Opt, ";
					text = text + " CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " ) END AS New_Max ";
				}
				else
				{
					text = text + " ,CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " ) END AS New_Opt, ";
					text = text + " CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " )) < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " ) END AS New_Max ";
				}
				text = text + "  FROM         tblSalesLineItems LEFT OUTER JOIN  tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN  tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON   tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID LEFT OUTER JOIN  (SELECT * FROM tblDefProductInvLevelNBlock WHERE shop_id IN(" + lstDesnShopInfo.SelectedIDs + ")) AS tdpiln ON tdpiln.Product_Item_ID = tblProductItem.Product_Item_ID ";
				if (chkActualDays.Checked)
				{
					text += " Inner join (Select Product_item_id, DaysCount from TempInvLevelDaysCount) sDays on sDays.Product_item_id = tblSalesLineItems.Product_item_id ";
				}
				text = text + "  WHERE (tblSales.shop_id IN (" + lstSourceShopInfo.SelectedIDs + ")) AND (Convert(DateTime, Convert(varchar, Left(tblSales.sale_date, 11), 102), 102) BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "')";
			}
			if (optAllItems.Checked)
			{
				text = "Select CASE WHEN tbldeflineitems.isassortmentenabled = 1 THEN tblDefProducts.Product_Code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE tblDefProducts.Product_Code  END AS [Product Code], tblDefProducts.item_name AS Product_Name, isnull(sum(Sale.Sale_Qty),0) as Sale_Qty, tblProductItem.product_item_id,  isnull(sum(Sale.Min),0) as Min, isnull(sum(Sale.Opt),0) as Opt, isnull(sum(Sale.Max),0) as Max, tblDefProducts.line_item_id, ISNULL(Sale.product_inventory_id, 0) AS product_inventory_id,  isnull(sum(Sale.Daily_Sale),0) as Daily_Sale, isnull(sum(Sale.New_Min),0) as New_Min, isnull(sum(Sale.New_Opt),0) as New_Opt, isnull(sum(Sale.New_Max),0) as New_Max from tblproductitem Left outer join  (SELECT     SUM(tblSalesLineItems.qty) AS Sale_Qty, tdpiln.min_level AS Min, tdpiln.opt_level AS Opt, tdpiln.max_level AS Max, ISNULL(tdpiln.product_inventory_id, 0)  ";
				text = (chkActualDays.Checked ? (text + " AS product_inventory_id, SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) AS Daily_Sale, ") : (text + " AS product_inventory_id, SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " AS Daily_Sale, "));
				text = ((mobjControlList["BlockMinLevel"] != null) ? (text + " tdpiln.min_level as New_Min ") : (chkActualDays.Checked ? (text + " CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Minimum.Text + " ))   < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Minimum.Text + " ) END AS New_Min ") : (text + " CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Minimum.Text + " ))   < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Minimum.Text + " ) END AS New_Min ")));
				if (mobjControlList["BlockMinLevel"] != null)
				{
					if (!chkActualDays.Checked)
					{
						text = text + " ,case when (CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " ))  < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " ) END  < ";
						text += " isnull(tdpiln.min_level,0)) then ";
						text += " isnull(tdpiln.min_level,0) else ";
						text = text + " CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " ))  < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " ) End END AS New_Opt, ";
						text = text + " case when (CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Maximum.Text + " ))  < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Maximum.Text + " ) END  < ";
						text += " isnull(tdpiln.min_level,0)) then ";
						text += " isnull(tdpiln.min_level,0) else ";
						text = text + " CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Maximum.Text + " ))  < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Maximum.Text + " ) End END AS New_Max, ";
					}
					else
					{
						text = text + " ,case when (CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " ))  < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " ) END  < ";
						text += " isnull(tdpiln.min_level,0)) then ";
						text += " isnull(tdpiln.min_level,0) else ";
						text = text + " CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " ))  < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " ) End END AS New_Opt, ";
						text = text + " case when (CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Maximum.Text + " ))  < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Maximum.Text + " ) END  < ";
						text += " isnull(tdpiln.min_level,0)) then ";
						text += " isnull(tdpiln.min_level,0) else ";
						text = text + " CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Maximum.Text + " ))  < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Maximum.Text + " ) End END AS New_Max, ";
					}
				}
				else if (!chkActualDays.Checked)
				{
					text = text + " ,CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " ))  < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " ) END AS New_Opt,  ";
					text = text + " CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " ))  < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " ) END AS New_Max, ";
				}
				else
				{
					text = text + " ,CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " ))  < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " ) END AS New_Opt,  ";
					text = text + " CASE WHEN (Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " ))  < 0 THEN 0 ELSE Ceiling((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " ) END AS New_Max, ";
				}
				text = text + " tblProductItem.Product_Item_ID, tblSales.shop_id  FROM tblSalesLineItems LEFT OUTER JOIN tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN  tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID LEFT OUTER JOIN  (SELECT     product_inventory_id, shop_id, min_level, opt_level, max_level, block_status, block_date, block_comments, Product_Item_ID, ReOrder_Point  FROM  tblDefProductInvLevelNBlock WHERE      (shop_id IN (" + lstDesnShopInfo.SelectedIDs + "))) AS tdpiln ON tdpiln.Product_Item_ID = tblProductItem.Product_Item_ID  ";
				if (chkActualDays.Checked)
				{
					text += " Inner join (Select Product_item_id, DaysCount from TempInvLevelDaysCount) sDays on sDays.Product_item_id = tblSalesLineItems.Product_item_id ";
				}
				text = text + " WHERE (tblSales.shop_id IN (" + lstSourceShopInfo.SelectedIDs + ")) AND (CONVERT(DateTime, CONVERT(varchar, LEFT(tblSales.sale_date, 11), 102), 102) BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "')  GROUP BY tdpiln.min_level, tdpiln.opt_level, tdpiln.max_level,   tdpiln.product_inventory_id, tblProductItem.Product_Item_ID, tblSales.shop_id)  Sale on  tblProductItem.Product_Item_id= Sale.Product_item_id  INNER JOIN tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id  INNER JOIN tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID  INNER JOIN tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id  where (tblDefProductPrice.end_date IS NULL) ";
			}
			if (ctrlProductSelection.lstLineItems.SelectedIDs.Trim().Length > 0)
			{
				text += " And ";
			}
			text += ctrlProductSelection.WhereString;
			if (optOnlySoldItems.Checked)
			{
				text += "   GROUP BY tblDefProducts.Product_code,tblDefProductPrice.product_item_id, tblDefProducts.item_name, tdpiln.min_level, tdpiln.opt_level, tdpiln.max_level, tblDefProducts.line_item_id,  tblProductItem.Product_ID, tblProductItem.Combinition_id, tblProductItem.Size_ID, tdpiln.product_inventory_id";
			}
			else if (optAllItems.Checked)
			{
				text += " group by tbldeflineitems.isassortmentenabled, tblDefProducts.Product_Code , tblDefSizes.field_code , tblDefCombinitions.field_code ,tblDefProducts.item_name,tblProductItem.Product_Item_ID,sale.product_inventory_id,tblDefProducts.line_item_id ";
			}
			DataTable dataTable = new DAL.DALReports().GetDataTable(text.ToString());
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record not found");
				btnFindOutliers.Visible = false;
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar(this);
				return;
			}
			btnFindOutliers.Visible = true;
			sqlStatement = text;
			dataTable.Columns.Add("%ageDiff (Min)", Type.GetType("System.Double"));
			dataTable.Columns["%ageDiff (Min)"].Expression = "(New_Min/IIf(Min=0,1,Min))*100";
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ModUtlGlobalFunctions.EndProgressBar(this);
			TabControl1.SelectedTab = TabPage2;
			ApplyGridSettings();
			chk_Maximum.Checked = true;
			chk_Optimal.Checked = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ShowResultWithoutRound()
	{
		try
		{
			int num = int.Parse(dtpToDate.Value.Subtract(dtpFromDate.Value).Days.ToString());
			num = checked(num + 1);
			ModUtlGlobalFunctions.ShowProgressBar("Retrieving Data", this);
			Application.DoEvents();
			lblSDVal.Visible = false;
			lblSD.Visible = false;
			lblSDVal.Text = "";
			string text = default(string);
			if (chkActualDays.Checked)
			{
				ModUtlGlobalFunctions.ShowProgressBar("Executing stock for each day", this);
				text = "exec spBuildDaysForInvLevel '" + dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00") + "', '" + dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59") + "'," + lstDesnShopInfo.SelectedIDs + " ";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			if (optOnlySoldItems.Checked)
			{
				text = "SELECT     case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_Code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_Code end AS [Product Code], tblDefProducts.item_name as Product_Name, SUM(tblSalesLineItems.qty) AS Sale_Qty, tblDefProductPrice.product_item_id,  tdpiln.min_level as Min, tdpiln.opt_level as Opt, tdpiln.max_level As Max, tblDefProducts.line_item_id, ISNULL(tdpiln.product_inventory_id, 0) AS product_inventory_id, ";
				text = (chkActualDays.Checked ? (text + " (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) AS Daily_Sale,") : (text + " (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") AS Daily_Sale,"));
				text = ((mobjControlList["BlockMinLevel"] != null) ? (text + " isnull(tdpiln.min_level ,0) as New_Min ") : (chkActualDays.Checked ? (text + " CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))  * " + txt_Minimum.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txt_Minimum.Text + " ) END AS New_Min ") : (text + " CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txt_Minimum.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txt_Minimum.Text + " ) END AS New_Min ")));
				if (mobjControlList["BlockMinLevel"] != null)
				{
					if (!chkActualDays.Checked)
					{
						text = text + " ,Case when (CASE WHEN (((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " )) < 0 THEN 0 ELSE ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " ) END < ";
						text += " isnull(tdpiln.min_level,0)) then  ";
						text += " isnull(tdpiln.min_level,0)  ";
						text = text + " Else CASE WHEN (((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " )) < 0 THEN 0 ELSE ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " ) END  End as New_Opt ,";
						text = text + " Case when (CASE WHEN (((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " )) < 0 THEN 0 ELSE ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " ) END < ";
						text += " isnull(tdpiln.min_level,0)) then  ";
						text += " isnull(tdpiln.min_level,0)  ";
						text = text + " Else CASE WHEN (((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " )) < 0 THEN 0 ELSE ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " ) END  End as New_Max ";
					}
					else
					{
						text = text + " ,Case when (CASE WHEN (((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " )) < 0 THEN 0 ELSE ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " ) END < ";
						text += " isnull(tdpiln.min_level,0)) then  ";
						text += " isnull(tdpiln.min_level,0)  ";
						text = text + " Else CASE WHEN (((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " )) < 0 THEN 0 ELSE ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " ) END  End as New_Opt ,";
						text = text + " Case when (CASE WHEN (((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " )) < 0 THEN 0 ELSE ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " ) END < ";
						text += " isnull(tdpiln.min_level,0)) then  ";
						text += " isnull(tdpiln.min_level,0)  ";
						text = text + " Else CASE WHEN (((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " )) < 0 THEN 0 ELSE ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " ) END  End as New_Max ";
					}
				}
				else if (!chkActualDays.Checked)
				{
					text = text + " ,CASE WHEN (((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " )) < 0 THEN 0 ELSE ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " ) * " + txt_Optimal.Text + " ) END AS New_Opt, ";
					text = text + " CASE WHEN (((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " )) < 0 THEN 0 ELSE ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") * " + txt_Maximum.Text + " ) END AS New_Max ";
				}
				else
				{
					text = text + " ,CASE WHEN (((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " )) * " + txt_Optimal.Text + " ))) < 0 THEN 0 ELSE ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + " ))) * " + txt_Optimal.Text + " ) END AS New_Opt, ";
					text = text + " CASE WHEN (((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txt_Maximum.Text + " ))) < 0 THEN 0 ELSE ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) * " + txt_Maximum.Text + " ) END AS New_Max ";
				}
				text = text + "   FROM         tblSalesLineItems LEFT OUTER JOIN  tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN  tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON   tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID LEFT OUTER JOIN  (SELECT * FROM tblDefProductInvLevelNBlock WHERE shop_id IN(" + lstDesnShopInfo.SelectedIDs + ")) AS tdpiln ON tdpiln.Product_Item_ID = tblProductItem.Product_Item_ID  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id inner join tbldefsizes on tbldefsizes.size_id=tblproductitem.size_ID inner join tbldefcombinitions on tbldefcombinitions.combinition_id=tblproductitem.combinition_id ";
				if (chkActualDays.Checked)
				{
					text += " Inner join (Select Product_item_id, DaysCount from TempInvLevelDaysCount) sDays on sDays.Product_item_id = tblSalesLineItems.Product_item_id ";
				}
				text = text + "  WHERE (tblSales.shop_id IN (" + lstSourceShopInfo.SelectedIDs + ")) AND (Convert(DateTime, Convert(varchar, Left(tblSales.sale_date, 11), 102), 102) BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "')";
			}
			if (optAllItems.Checked)
			{
				text = "Select CASE WHEN tbldeflineitems.isassortmentenabled = 1 THEN tblDefProducts.Product_Code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE tblDefProducts.Product_Code  END AS [Product Code], tblDefProducts.item_name AS Product_Name, isnull(sum(Sale.Sale_Qty),0) as Sale_Qty, tblProductItem.product_item_id,  isnull(sum(tdpiln.Min),0) as Min, isnull(sum(tdpiln.Opt),0) as Opt, isnull(sum(tdpiln.Max),0) as Max, tblDefProducts.line_item_id, ISNULL(tdpiln.product_inventory_id, 0) AS product_inventory_id,  isnull(sum(Sale.Daily_Sale),0) as Daily_Sale, ";
				text = ((mobjControlList["BlockMinLevel"] != null) ? (text + " isnull(sum(tdpiln.min),0) as New_Min, ") : (text + " isnull(sum(Sale.New_Min),0) as New_Min, "));
				if (mobjControlList["BlockMinLevel"] != null)
				{
					if (!chkActualDays.Checked)
					{
						text += " case when (CASE WHEN (SUM(isnull(Sale.New_Opt,0)))  < 0 THEN 0 ELSE SUM(isnull(Sale.New_Opt,0))  END  < ";
						text += " isnull(sum(tdpiln.min),0)) then ";
						text += " isnull(sum(tdpiln.min),0) else ";
						text += " CASE WHEN (SUM(isnull(Sale.New_Opt,0)) )  < 0 THEN 0 ELSE SUM(isnull(Sale.New_Opt,0))  END End AS New_Opt, ";
						text += " case when (CASE WHEN (SUM(isnull(Sale.New_Max,0)) )  < 0 THEN 0 ELSE SUM(isnull(Sale.New_Max,0))  END  < ";
						text += " isnull(sum(tdpiln.min),0)) then ";
						text += " isnull(sum(tdpiln.min),0) else ";
						text += " CASE WHEN (SUM(isnull(Sale.New_Max,0)) )  < 0 THEN 0 ELSE SUM(isnull(Sale.New_Max,0))  END End AS New_Max ";
					}
					else
					{
						text += " case when (CASE WHEN SUM(isnull(Sale.New_Opt,0) )  < 0 THEN 0 ELSE SUM(isnull(Sale.New_Opt,0)) END  < ";
						text += " isnull(sum(tdpiln.min),0)) then ";
						text += " isnull(sum(tdpiln.min),0) else ";
						text += " CASE WHEN SUM(isnull(Sale.New_Opt,0) )  < 0 THEN 0 ELSE SUM(isnull(Sale.New_Opt,0) ) END End AS New_Opt, ";
						text += " case when (CASE WHEN SUM(isnull(Sale.New_Max,0) )  < 0 THEN 0 ELSE SUM(isnull(Sale.New_Max,0)  ) END  < ";
						text += " isnull(sum(tdpiln.min),0)) then ";
						text += " isnull(sum(tdpiln.min),0) else ";
						text += " CASE WHEN SUM(isnull(Sale.New_Max,0) )  < 0 THEN 0 ELSE SUM(isnull(Sale.New_Max,0)  ) END End AS New_Max ";
					}
				}
				else
				{
					text += " sum(Sale.New_Opt) AS New_Opt,  ";
					text += " sum(Sale.New_Max) AS New_Max ";
				}
				if (!chkActualDays.Checked)
				{
					text = text + "  from tblProductItem Left outer join  (SELECT     SUM(tblSalesLineItems.qty) AS Sale_Qty,    SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " AS Daily_Sale, ";
					text = text + " CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txt_Minimum.Text + "))   < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txt_Minimum.Text + ") END AS New_Min, ";
					text = text + " CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txt_Optimal.Text + "))   < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txt_Optimal.Text + ") END AS New_Opt, CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txt_Maximum.Text + "))   < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txt_Maximum.Text + ") END AS New_Max, tblProductItem.Product_Item_ID, tblSales.shop_id  FROM tblSalesLineItems inner JOIN tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN  tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID   WHERE (tblSales.shop_id IN (" + lstSourceShopInfo.SelectedIDs + ")) AND (CONVERT(DateTime, CONVERT(varchar, LEFT(tblSales.sale_date, 11), 102), 102) BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "')  GROUP BY tblProductItem.Product_Item_ID, tblSales.shop_id)  Sale on  tblProductItem.Product_Item_id= Sale.Product_item_id  LEFT OUTER JOIN  (SELECT     product_inventory_id, shop_id, min_level as Min, opt_level as Opt, max_level as Max, block_status, block_date, block_comments, Product_Item_ID, ReOrder_Point  FROM  tblDefProductInvLevelNBlock WHERE      (shop_id IN (" + lstDesnShopInfo.SelectedIDs + "))) AS tdpiln ON tdpiln.Product_Item_ID = tblProductItem.Product_Item_ID  INNER JOIN tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id  INNER JOIN tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID  INNER JOIN tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id  where (tblDefProductPrice.end_date IS NULL) ";
				}
				else
				{
					text = text + "  from tblProductItem Left outer join  (SELECT     SUM(tblSalesLineItems.qty) AS Sale_Qty,    SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) AS Daily_Sale, ";
					text = text + " CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txt_Minimum.Text + "))   < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txt_Minimum.Text + ") END AS New_Min, ";
					text = text + " CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount," + Conversions.ToString(num) + ")) * " + txt_Optimal.Text + "))   < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txt_Optimal.Text + ") END AS New_Opt, CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount,  " + Conversions.ToString(num) + ")) * " + txt_Maximum.Text + "))   < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txt_Maximum.Text + ") END AS New_Max, tblProductItem.Product_Item_ID, tblSales.shop_id  FROM tblSalesLineItems inner JOIN tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN  tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID   Inner join (Select Product_item_id, DaysCount from TempInvLevelDaysCount) sDays on sDays.Product_item_id = tblSalesLineItems.Product_item_id  WHERE (tblSales.shop_id IN (" + lstSourceShopInfo.SelectedIDs + ")) AND (CONVERT(DateTime, CONVERT(varchar, LEFT(tblSales.sale_date, 11), 102), 102) BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "')  GROUP BY tblProductItem.Product_Item_ID, tblSales.shop_id)  Sale on  tblProductItem.Product_Item_id= Sale.Product_item_id  LEFT OUTER JOIN  (SELECT     product_inventory_id, shop_id, min_level as Min, opt_level as Opt, max_level as Max, block_status, block_date, block_comments, Product_Item_ID, ReOrder_Point  FROM  tblDefProductInvLevelNBlock WHERE      (shop_id IN (" + lstDesnShopInfo.SelectedIDs + "))) AS tdpiln ON tdpiln.Product_Item_ID = tblProductItem.Product_Item_ID  INNER JOIN tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id  INNER JOIN tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID  INNER JOIN tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id  Inner join (Select Product_item_id, DaysCount from TempInvLevelDaysCount) ActualDays on ActualDays.Product_item_id = tblProductItem.Product_item_id  where  (tblDefProductPrice.end_date IS NULL) ";
				}
			}
			if (ctrlProductSelection.lstLineItems.SelectedIDs.Trim().Length > 0)
			{
				text += " And ";
			}
			text += ctrlProductSelection.WhereString;
			if (optOnlySoldItems.Checked)
			{
				text += "   GROUP BY tblDefProducts.Product_code,tblDefProductPrice.product_item_id, tblDefProducts.item_name, tdpiln.min_level, tdpiln.opt_level, tdpiln.max_level, tblDefProducts.line_item_id,  tblProductItem.Product_ID, tblProductItem.Combinition_id, tblProductItem.Size_ID, tdpiln.product_inventory_id,tbldeflineitems.IsAssortmentEnabled,tbldefsizes.field_code,tbldefcombinitions.field_code ";
			}
			else if (optAllItems.Checked)
			{
				text += " group by tbldeflineitems.isassortmentenabled, tblDefProducts.Product_Code , tblDefSizes.field_code , tblDefCombinitions.field_code ,tblDefProducts.item_name,tblProductItem.Product_Item_ID,tdpiln.product_inventory_id,tblDefProducts.line_item_id ";
			}
			DataTable dataTable = new DAL.DALReports().GetDataTable(text.ToString());
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record not found");
				btnFindOutliers.Visible = false;
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar(this);
				return;
			}
			btnFindOutliers.Visible = true;
			sqlStatement = text;
			dataTable.Columns.Add("%ageDiff (Min)", Type.GetType("System.Double"));
			dataTable.Columns["%ageDiff (Min)"].Expression = "(New_Min/IIf(Min=0,1,Min))*100";
			dtValidData = dataTable;
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ModUtlGlobalFunctions.EndProgressBar(this);
			TabControl1.SelectedTab = TabPage2;
			ApplyGridSettings();
			chk_Maximum.Checked = true;
			chk_Optimal.Checked = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ShowResultStandardDeviation()
	{
		try
		{
			int num = int.Parse(dtpToDate.Value.Subtract(dtpFromDate.Value).Days.ToString());
			num = checked(num + 1);
			ModUtlGlobalFunctions.ShowProgressBar("Retrieving Data", this);
			Application.DoEvents();
			btnFindOutliers.Visible = true;
			int num2 = Conversions.ToInteger(txtSD.Text);
			string text = " SELECT    isnull(AVG(tblSalesLineItems.qty) + " + Conversions.ToString(num2) + " * STDEV(tblSalesLineItems.qty),0) as SDVal,   SUM(tblSalesLineItems.qty) AS SD_Sale_Qty, tblDefProductPrice.product_item_id,(SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") AS SD_Daily_Sale,";
			text = ((mobjControlList["BlockMinLevel"] != null) ? (text + " 0 as SD_New_Min, ") : (text + " CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txt_Minimum.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txt_Minimum.Text + " ) END AS SD_New_Min, "));
			text = text + " CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txt_Optimal.Text + ")) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txt_Optimal.Text + " ) END AS SD_New_Opt,  CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txt_Maximum.Text + ")) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txt_Maximum.Text + " ) END AS SD_New_Max FROM         tblSalesLineItems LEFT OUTER JOIN  tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id  INNER JOIN  tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID  INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON   tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID    inner join ( select (AVG(qty) + 1 * STDEV(qty)) as sdval, Product_Item_ID FROM tblSalesLineItems inner join tblSales on  tblSalesLineItems.shop_id = tblSales.shop_id And tblSalesLineItems.sale_id = tblSales.sale_id  where tblsales.shop_id IN(" + lstSourceShopInfo.SelectedIDs + ")  and (Convert(DateTime, Convert(varchar, Left(tblSales.sale_date, 11), 102), 102) BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "') group by Product_Item_ID   ) as b on b.Product_Item_ID = tblSalesLineItems.Product_Item_ID WHERE (tblSales.shop_id IN (" + lstSourceShopInfo.SelectedIDs + ")) and " + ctrlProductSelection.WhereString + " and (Convert(DateTime, Convert(varchar, Left(tblSales.sale_date, 11), 102), 102) BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "') AND tblDefProductPrice.end_date Is Null and qty < b.sdval        GROUP BY  tblDefProductPrice.product_item_id";
			DataTable dataTable = new DAL.DALReports().GetDataTable(text.ToString());
			DataTable dataTable2 = new DataTable();
			dataTable2 = (DataTable)grdAllRecords.DataSource;
			if (!dataTable2.Columns.Contains("SD_Daily_Sale"))
			{
				dataTable2.Columns.Add("SD_Daily_Sale", typeof(double));
			}
			if (!dataTable2.Columns.Contains("SD_New_Min"))
			{
				dataTable2.Columns.Add("SD_New_Min", typeof(double));
			}
			if (!dataTable2.Columns.Contains("SD_New_Opt"))
			{
				dataTable2.Columns.Add("SD_New_Opt", typeof(double));
			}
			if (!dataTable2.Columns.Contains("SD_New_Max"))
			{
				dataTable2.Columns.Add("SD_New_Max", typeof(double));
			}
			if (!dataTable2.Columns.Contains("Percentage_Change"))
			{
				dataTable2.Columns.Add("Percentage_Change", typeof(double));
			}
			if (!dataTable2.Constraints.Contains("Product_item_id"))
			{
				dataTable2.Constraints.Add("Product_item_id", dataTable2.Columns["Product_item_id"], primaryKey: true);
			}
			foreach (DataRow row in dataTable.Rows)
			{
				DataRow dataRow2 = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(row["Product_Item_ID"]));
				if (dataRow2 != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow2["Daily_Sale"], row["SD_Daily_sale"], TextCompare: false))
				{
					dataRow2["SD_Daily_Sale"] = RuntimeHelpers.GetObjectValue(row["SD_Daily_Sale"]);
					dataRow2["SD_New_Min"] = RuntimeHelpers.GetObjectValue(row["SD_New_Min"]);
					dataRow2["SD_New_Opt"] = RuntimeHelpers.GetObjectValue(row["SD_New_Opt"]);
					dataRow2["SD_New_Max"] = RuntimeHelpers.GetObjectValue(row["SD_New_Max"]);
					double num3 = Conversions.ToDouble(dataRow2["SD_Daily_Sale"]);
					double num4 = Conversions.ToDouble(dataRow2["Daily_Sale"]);
					if ((num3 != 0.0) & (num4 != 0.0))
					{
						dataRow2["Percentage_Change"] = (100.0 - num3 / num4 * 100.0).ToString();
					}
					else
					{
						dataRow2["Percentage_Change"] = 0;
					}
				}
			}
			grdAllRecords.DataSource = dataTable2;
			grdAllRecords.RetrieveStructure();
			ModUtlGlobalFunctions.EndProgressBar(this);
			TabControl1.SelectedTab = TabPage2;
			ApplyGridSettings("SD");
			chk_Maximum.Checked = true;
			chk_Optimal.Checked = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Save();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btn_Round_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.GetRows().Length != 0 && IsValidate())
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

	private void txt_Minimum_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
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

	private void txt_Maximum_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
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

	private void txt_Optimal_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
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

	private void chk_Optimal_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.GetRows().Length == 0)
			{
				return;
			}
			if (!chk_Optimal.Checked)
			{
				grdAllRecords.RootTable.Columns[5].Visible = false;
				grdAllRecords.RootTable.Columns[11].Visible = false;
				if (chk_Maximum.Checked)
				{
					grdAllRecords.RootTable.Columns[12].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[12].Visible = false;
				}
			}
			if (chk_Optimal.Checked)
			{
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[5].Visible = true;
				if (chk_Maximum.Checked)
				{
					grdAllRecords.RootTable.Columns[12].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[12].Visible = false;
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

	private void chk_Maximum_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.GetRows().Length == 0)
			{
				return;
			}
			if (!chk_Maximum.Checked)
			{
				grdAllRecords.RootTable.Columns[12].Visible = false;
				grdAllRecords.RootTable.Columns[6].Visible = false;
				if (chk_Optimal.Checked)
				{
					grdAllRecords.RootTable.Columns[11].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[11].Visible = false;
				}
			}
			if (chk_Maximum.Checked)
			{
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[6].Visible = true;
				if (chk_Optimal.Checked)
				{
					grdAllRecords.RootTable.Columns[11].Visible = true;
				}
				else
				{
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

	private void TabControl1_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			if (e.TabPageIndex == 1)
			{
				if (grdAllRecords.GetRows().Length != 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
				btnFindOutliers.Visible = true;
			}
			else if (e.TabPageIndex == 0)
			{
				btnFindOutliers.Visible = false;
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else if (e.TabPageIndex == 2)
			{
				btnFindOutliers.Visible = true;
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

	private void lstSourceShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnCopy_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount <= 0 || grdAllRecords.RootTable.Columns[10].EditType != EditType.NoEdit)
			{
				return;
			}
			grdAllRecords.UpdateData();
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row[11], row[10], TextCompare: false))
				{
					row[11] = RuntimeHelpers.GetObjectValue(row[10]);
				}
			}
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnFindOutliers_Click(object sender, EventArgs e)
	{
		if (Conversion.Val(txtSD.Text + "") == 0.0)
		{
			MessageBox.Show("Please Enter Standard Deviation Value");
			txtSD.Focus();
		}
		else if (!Versioned.IsNumeric(txtSD.Text.Trim()))
		{
			txtSD.Text = "";
			MessageBox.Show("Please Enter Numeric Value");
			txtSD.Focus();
		}
		else
		{
			ShowResultStandardDeviation();
		}
	}

	private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabControl1.SelectedIndex == 1)
			{
				btnFindOutliers.Visible = true;
				btnSave.Enabled = true;
				chkOptimizeSave.Visible = false;
			}
			else if ((TabControl1.SelectedIndex == 0) | (TabControl1.SelectedIndex == 2))
			{
				btnFindOutliers.Visible = false;
				btnSave.Enabled = false;
				chkOptimizeSave.Visible = false;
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

	private void chkOptimizeSave_CheckedChanged(object sender, EventArgs e)
	{
		if (chkOptimizeSave.Checked)
		{
			MessageBox.Show("Please verify data once it save");
		}
	}

	private void AutoReorderMultipletabSettings()
	{
		try
		{
			uiCtrlProdSelection.ConfigureControl();
			lstShop.ShowMagnifierButton = true;
			if (uiCtrlProdSelection.lstLineItems.ListItem.Items.Count > 0)
			{
				DataTable dataSource = ((DataView)uiCtrlProdSelection.lstLineItems.ListItem.DataSource).ToTable("LineItems").Copy();
				uiCtrlProdSelection.lstLineItems.ListItem.DataSource = dataSource;
			}
			uiCtrlProdSelection.Focus();
			lstShop.ConfigureControl();
			lstShop.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
			dtpFrom.Value = dtpFrom.Value.AddDays(-7.0);
			optall.Checked = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnSaveReorder_Click(object sender, EventArgs e)
	{
		try
		{
			SaveAutoReorderMultiple();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object SaveAutoReorderMultiple()
	{
		checked
		{
			try
			{
				if (IsValidateAutoReorderMultiple(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						string[] array = lstShop.SelectedIDs.Split(',');
						int num = array.Length - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							int num5 = Convert.ToInt32(array[num2]);
							DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
							DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Shop ID] = " + Conversions.ToString(num5));
							frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmAutoReorderLevel", num2, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Saving Reorder Level for Shop '", filterDataFromDataTable.ToTable().Rows[0][1]), "'")));
							if (ShowResultAutoReorderMultiple(num5) && new ProductInventoryLevelAndBlockDAL().AddReorderNew(mobjModels, dtValidData))
							{
								new ProductInventoryLevelAndBlockDAL().AddProdInvLevelLog(ObjModelLog);
							}
							Application.DoEvents();
							frmProgressBar_Dynamic2.Dispose();
							num2++;
						}
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterSaving"));
						}
						ReSetControls();
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, global::Utility.Utility.gstrMsgDuplicateName, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, global::Utility.Utility.gstrMsgDuplicateCode, TextCompare: false) != 0)
					{
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
			object result = default(object);
			return result;
		}
	}

	public bool IsValidateAutoReorderMultiple(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (DateTime.Compare(dtpFrom.Value.Date, dtpTo.Value.Date) >= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrDateRangechk"));
				dtpFrom.Focus();
				return false;
			}
			if (mobjControlList["BlockMinLevel"] == null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtmin.Text, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMinimumValueRequired"));
				txtmin.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtopt.Text, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrOptimalValueRequired"));
				txtopt.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtmax.Text, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMaximumValueRequired"));
				txtmax.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(uiCtrlProdSelection.lstLineItems.SelectedIDs, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrSelectLineItem"));
				ctrlProductSelection.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstShop.SelectedIDs, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShop.Focus();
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

	private bool ShowResultAutoReorderMultiple(int shopID)
	{
		try
		{
			int num = int.Parse(dtpTo.Value.Subtract(dtpFrom.Value).Days.ToString());
			num = checked(num + 1);
			string text = default(string);
			if (chkActualDaysMultiple.Checked)
			{
				ModUtlGlobalFunctions.ShowProgressBar("Executing stock for each day", this);
				text = "exec spBuildDaysForInvLevel '" + dtpFrom.Value.ToString("yyyy-MM-dd 00:00:00") + "', '" + dtpTo.Value.ToString("yyyy-MM-dd 23:59:59") + "'," + Conversions.ToString(shopID) + " ";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			if (optsold.Checked)
			{
				text = "SELECT     case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_Code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_Code end AS [Product Code], tblDefProducts.item_name as Product_Name, SUM(tblSalesLineItems.qty) AS Sale_Qty, tblDefProductPrice.product_item_id,  tdpiln.min_level as Min, tdpiln.opt_level as Opt, tdpiln.max_level As Max, tblDefProducts.line_item_id, ISNULL(tdpiln.product_inventory_id, 0) AS product_inventory_id, ";
				text = (chkActualDaysMultiple.Checked ? (text + " (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))) AS Daily_Sale,") : (text + " (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + ") AS Daily_Sale,"));
				text = ((mobjControlList["BlockMinLevel"] != null) ? (text + " isnull(tdpiln.min_level ,0) as New_Min ") : (chkActualDaysMultiple.Checked ? (text + " CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))  * " + txtmin.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtmin.Text + " ) END AS New_Min ") : (text + " CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtmin.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtmin.Text + " ) END AS New_Min ")));
				if (mobjControlList["BlockMinLevel"] != null)
				{
					if (!chkActualDaysMultiple.Checked)
					{
						text = text + " ,Case when (CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtopt.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtopt.Text + " ) END < ";
						text += " isnull(tdpiln.min_level ,0))  then  ";
						text += " isnull(tdpiln.min_level ,0)  ";
						text = text + " Else CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtopt.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtopt.Text + " ) END  End as New_Opt ,";
						text = text + " Case when (CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtmax.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtmax.Text + " ) END < ";
						text += " isnull(tdpiln.min_level ,0))  then  ";
						text += " isnull(tdpiln.min_level ,0)  ";
						text = text + " Else CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtmax.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtmax.Text + " ) END  End as New_Max ";
					}
					else
					{
						text = text + " ,Case when (CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))  * " + txtopt.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtopt.Text + " ) END < ";
						text += " isnull(tdpiln.min_level ,0))  then  ";
						text += " isnull(tdpiln.min_level ,0)  ";
						text = text + " Else CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))  * " + txtopt.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))  * " + txtopt.Text + " ) END  End as New_Opt ,";
						text = text + " Case when (CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))  * " + txtmax.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))  * " + txtmax.Text + " ) END < ";
						text += " isnull(tdpiln.min_level ,0))  then  ";
						text += " isnull(tdpiln.min_level ,0)  ";
						text = text + " Else CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))  * " + txtmax.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))  * " + txtmax.Text + " ) END  End as New_Max ";
					}
				}
				else if (!chkActualDaysMultiple.Checked)
				{
					text = text + " ,CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtopt.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + "  * " + txtopt.Text + " ) END AS New_Opt, ";
					text = text + " CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txtmax.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txtmax.Text + " ) END AS New_Max ";
				}
				else
				{
					text = text + " ,CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))  * " + txtopt.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + "))  * " + txtopt.Text + " ) END AS New_Opt, ";
					text = text + " CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txtmax.Text + " )) < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txtmax.Text + " ) END AS New_Max ";
				}
				text = text + " FROM         tblSalesLineItems LEFT OUTER JOIN  tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN  tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON   tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID LEFT OUTER JOIN  (SELECT * FROM tblDefProductInvLevelNBlock WHERE shop_id = " + Conversions.ToString(shopID) + ") AS tdpiln ON tdpiln.Product_Item_ID = tblProductItem.Product_Item_ID  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id inner join tbldefsizes on tbldefsizes.size_id=tblproductitem.size_ID inner join tbldefcombinitions on tbldefcombinitions.combinition_id=tblproductitem.combinition_id ";
				if (chkActualDaysMultiple.Checked)
				{
					text += " Inner join (Select Product_item_id, DaysCount from TempInvLevelDaysCount) sDays on sDays.Product_item_id = tblSalesLineItems.Product_item_id ";
				}
				text = text + "  WHERE (tblSales.shop_id = " + Conversions.ToString(shopID) + ") AND (Convert(DateTime, Convert(varchar, Left(tblSales.sale_date, 11), 102), 102) BETWEEN '" + dtpFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpTo.Value.ToString("yyyy-MM-dd") + "')";
			}
			if (optall.Checked)
			{
				text = "Select CASE WHEN tbldeflineitems.isassortmentenabled = 1 THEN tblDefProducts.Product_Code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE tblDefProducts.Product_Code  END AS [Product Code], tblDefProducts.item_name AS Product_Name, isnull(Sale.Sale_Qty,0) as Sale_Qty, tblProductItem.product_item_id,  isnull(Sale.Min,0) as Min, isnull(Sale.Opt,0) as Opt, isnull(Sale.Max,0) as Max, tblDefProducts.line_item_id, ISNULL(Sale.product_inventory_id, 0) AS product_inventory_id,  isnull(Sale.Daily_Sale,0) as Daily_Sale, ";
				text = ((mobjControlList["BlockMinLevel"] != null) ? (text + "isnull(tdpiln.min_level,0) as New_Min, ") : (text + " isnull(Sale.New_Min,0) as New_Min,  "));
				if (mobjControlList["BlockMinLevel"] != null)
				{
					text += " case when (isnull(Sale.New_Opt,0) < isnull(tdpiln.min_level,0)) then isnull(tdpiln.min_level,0) else isnull(Sale.New_Opt,0) End as New_Opt,  ";
					text += " case when (isnull(Sale.New_Max,0) < isnull(tdpiln.min_level,0)) then isnull(tdpiln.min_level,0) else isnull(Sale.New_Max,0) End as New_Max  ";
				}
				else
				{
					text += "isnull(Sale.New_Opt,0) as New_Opt, isnull(Sale.New_Max,0) as New_Max ";
				}
				text += " from tblProductitem Left outer join  (SELECT     SUM(tblSalesLineItems.qty) AS Sale_Qty, tdpiln.min_level AS Min, tdpiln.opt_level AS Opt, tdpiln.max_level AS Max, ISNULL(tdpiln.product_inventory_id, 0)  ";
				text = (chkActualDaysMultiple.Checked ? (text + " AS product_inventory_id, SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) AS Daily_Sale, ") : (text + " AS product_inventory_id, SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " AS Daily_Sale, "));
				text = (chkActualDaysMultiple.Checked ? (text + " CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txtmin.Text + "))   < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txtmin.Text + ") END AS New_Min, ") : (text + " CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txtmin.Text + "))   < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txtmin.Text + ") END AS New_Min, "));
				text = (chkActualDaysMultiple.Checked ? (text + " CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txtopt.Text + "))   < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txtopt.Text + ") END AS New_Opt, CASE WHEN ((SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txtmax.Text + "))   < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty / isnull(sDays.DaysCount, " + Conversions.ToString(num) + ")) * " + txtmax.Text + ") END AS New_Max, tblProductItem.Product_Item_ID, tblSales.shop_id ") : (text + " CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txtopt.Text + "))   < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txtopt.Text + ") END AS New_Opt, CASE WHEN ((SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txtmax.Text + "))   < 0 THEN 0 ELSE (SUM(tblSalesLineItems.qty) / " + Conversions.ToString(num) + " * " + txtmax.Text + ") END AS New_Max, tblProductItem.Product_Item_ID, tblSales.shop_id "));
				text = text + " FROM tblSalesLineItems LEFT OUTER JOIN tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN  tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID LEFT OUTER JOIN  (SELECT     product_inventory_id, shop_id, min_level, opt_level, max_level, block_status, block_date, block_comments, Product_Item_ID, ReOrder_Point  FROM  tblDefProductInvLevelNBlock WHERE      (shop_id = " + Conversions.ToString(shopID) + ")) AS tdpiln ON tdpiln.Product_Item_ID = tblProductItem.Product_Item_ID  ";
				if (chkActualDaysMultiple.Checked)
				{
					text += " Inner join (Select Product_item_id, DaysCount from TempInvLevelDaysCount) sDays on sDays.Product_item_id = tblSalesLineItems.Product_item_id ";
				}
				text = text + " WHERE (tblSales.shop_id = " + Conversions.ToString(shopID) + ") AND (CONVERT(DateTime, CONVERT(varchar, LEFT(tblSales.sale_date, 11), 102), 102) BETWEEN '" + dtpFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpTo.Value.ToString("yyyy-MM-dd") + "')  GROUP BY tdpiln.min_level, tdpiln.opt_level, tdpiln.max_level,   tdpiln.product_inventory_id, tblProductItem.Product_Item_ID, tblSales.shop_id)  Sale on  tblProductItem.Product_Item_id= Sale.Product_item_id  INNER JOIN tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id  INNER JOIN tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID  INNER JOIN tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id  LEFT OUTER JOIN (SELECT     product_inventory_id, shop_id, min_level, opt_level, max_level, block_status, block_date, block_comments, Product_Item_ID, ReOrder_Point  FROM          tblDefProductInvLevelNBlock  WHERE      (shop_id = " + Conversions.ToString(shopID) + ")) AS tdpiln ON tdpiln.Product_Item_ID = tblProductItem.Product_Item_ID  where (tblDefProductPrice.end_date IS NULL) ";
			}
			if (uiCtrlProdSelection.lstLineItems.SelectedIDs.Trim().Length > 0)
			{
				text += " And ";
			}
			text += uiCtrlProdSelection.WhereString;
			if (optsold.Checked)
			{
				text += "   GROUP BY tblDefProducts.Product_code,tblDefProductPrice.product_item_id, tblDefProducts.item_name, tdpiln.min_level, tdpiln.opt_level, tdpiln.max_level, tblDefProducts.line_item_id,  tblProductItem.Product_ID, tblProductItem.Combinition_id, tblProductItem.Size_ID, tdpiln.product_inventory_id,tbldeflineitems.IsAssortmentEnabled,tbldefsizes.field_code,tbldefcombinitions.field_code ";
			}
			DataTable dataTable = new DAL.DALReports().GetDataTable(text.ToString());
			if (dataTable.Rows.Count == 0)
			{
				btnFindOutliers.Visible = false;
				return false;
			}
			btnFindOutliers.Visible = true;
			sqlStatement = text;
			dataTable.Columns.Add("%ageDiff (Min)", Type.GetType("System.Double"));
			dataTable.Columns["%ageDiff (Min)"].Expression = "(New_Min/IIf(Min=0,1,Min))*100";
			dtValidData = dataTable;
			FillModelMultiple(dataTable, shopID);
			bool flag;
			try
			{
				flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ExportInvLevelGrid"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				flag = false;
				ProjectData.ClearProjectError();
			}
			try
			{
				if (flag)
				{
					ModUtlGlobalFunctions.ExportDataTableToCSV(Strings.Format(dtpFromDate.Value.Date, "dd-MM-yyyy") + "-" + Conversions.ToString(shopID), "InvLevelGridSaveMultiple", dataTable);
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			return true;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
	}

	public void FillModelMultiple(DataTable data, int shopID)
	{
		try
		{
			mobjModels = new List<ProductInventoryLevelAndBlock>();
			foreach (DataRow row in data.Rows)
			{
				ObjModel = new ProductInventoryLevelAndBlock();
				ProductInventoryLevelAndBlock objModel = ObjModel;
				Type typeFromHandle = typeof(Math);
				object[] array = new object[1];
				object[] array2 = array;
				DataRow dataRow2 = row;
				DataRow dataRow3 = dataRow2;
				EnumgrdAllRecord columnIndex = EnumgrdAllRecord.Suggested_opt_level;
				array2[0] = RuntimeHelpers.GetObjectValue(dataRow3[(int)columnIndex]);
				object[] array3 = array;
				object[] arguments = array3;
				bool[] array4 = new bool[1] { true };
				object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
				if (array4[0])
				{
					dataRow2[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array3[0]);
				}
				objModel.Opt = Conversions.ToInteger(value);
				ProductInventoryLevelAndBlock objModel2 = ObjModel;
				Type typeFromHandle2 = typeof(Math);
				array3 = new object[1];
				object[] array5 = array3;
				dataRow2 = row;
				DataRow dataRow4 = dataRow2;
				columnIndex = EnumgrdAllRecord.Suggested_max_level;
				array5[0] = RuntimeHelpers.GetObjectValue(dataRow4[(int)columnIndex]);
				array = array3;
				object[] arguments2 = array;
				array4 = new bool[1] { true };
				object obj = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
				if (array4[0])
				{
					dataRow2[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array[0]);
				}
				objModel2.Max = Conversions.ToString(obj);
				ProductInventoryLevelAndBlock objModel3 = ObjModel;
				Type typeFromHandle3 = typeof(Math);
				array3 = new object[1];
				object[] array6 = array3;
				dataRow2 = row;
				DataRow dataRow5 = dataRow2;
				columnIndex = EnumgrdAllRecord.Suggested_min_level;
				array6[0] = RuntimeHelpers.GetObjectValue(dataRow5[(int)columnIndex]);
				array = array3;
				object[] arguments3 = array;
				array4 = new bool[1] { true };
				object obj2 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array4);
				if (array4[0])
				{
					dataRow2[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array[0]);
				}
				objModel3.Min = Conversions.ToString(obj2);
				ObjModel.Reorderpoint = 0;
				ObjModel.LineItem = Conversions.ToString(Conversion.Val(row[7].ToString()));
				checked
				{
					ObjModel.ProductInventoryId = (int)Math.Round(Conversion.Val(row[8].ToString()));
					ObjModel.DesnShopID = shopID;
					ObjModel.Product_Item_id = (int)Math.Round(Conversion.Val(row[3].ToString()));
					mobjModels.Add(ObjModel);
				}
			}
			ObjModelLog.SqlStatement = sqlStatement;
			ObjModelLog.FromDate = Conversions.ToDate(dtpFrom.Value.ToString("yyyy-MM-dd"));
			ObjModelLog.ToDate = Conversions.ToDate(dtpTo.Value.ToString("yyyy-MM-dd"));
			ObjModelLog.SourceShopInfo = Conversions.ToString(shopID);
			ObjModelLog.DestinationShopInfo = Conversions.ToString(shopID);
			ObjModelLog.NoOfDays = txtmin.Text + " ," + txtopt.Text + " ," + txtmax.Text;
			ObjModelLog.FilterType = Conversions.ToString(Interaction.IIf(optsold.Checked, "Only Sold Items", "All Items"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnCoppyToMax_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount <= 0 || grdAllRecords.RootTable.Columns[10].EditType != EditType.NoEdit)
			{
				return;
			}
			grdAllRecords.UpdateData();
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row[12], row[10], TextCompare: false))
				{
					row[12] = RuntimeHelpers.GetObjectValue(row[10]);
				}
			}
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			CopyMinToMax = "Yes";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkActualDays_CheckedChanged(object sender, EventArgs e)
	{
		if (chkActualDays.Checked)
		{
			btnRefresh.Visible = true;
		}
		else
		{
			btnRefresh.Visible = false;
		}
	}

	private void btnRefresh_Click(object sender, EventArgs e)
	{
		DialogResult dialogResult = DialogResult.Yes;
		dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("System will recalculate all the inventory by refreshing data and it will take some time. Do you want to continue?", MessageBoxDefaultButton.Button1);
		if (dialogResult != DialogResult.Yes)
		{
			return;
		}
		string text = "if exists (select * from sysobjects o where o.xtype in ('U') and o.id = object_ID(N'TempStockInvLevel') ) ";
		text += " Begin ";
		text += " Drop table TempStockInvLevel ";
		text += " End ";
		try
		{
			int num = 0 - (SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null) ? 1 : 0);
			if (num <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Data has been refreshed successfully.");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage("There is some problem while refreshing data.");
			ProjectData.ClearProjectError();
		}
	}

	private void chkActualDaysMultiple_CheckedChanged(object sender, EventArgs e)
	{
		if (chkActualDaysMultiple.Checked)
		{
			btnRefreshM.Visible = true;
		}
		else
		{
			btnRefreshM.Visible = false;
		}
	}

	private void btnRefreshM_Click(object sender, EventArgs e)
	{
		DialogResult dialogResult = DialogResult.Yes;
		dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("System will recalculate all the inventory by refreshing data and it will take some time. Do you want to continue?", MessageBoxDefaultButton.Button1);
		if (dialogResult != DialogResult.Yes)
		{
			return;
		}
		string text = "if exists (select * from sysobjects o where o.xtype in ('U') and o.id = object_ID(N'TempStockInvLevel') ) ";
		text += " Begin ";
		text += " Drop table TempStockInvLevel ";
		text += " End ";
		try
		{
			int num = 0 - (SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null) ? 1 : 0);
			if (num <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Data has been refreshed successfully.");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage("There is some problem while refreshing data.");
			ProjectData.ClearProjectError();
		}
	}
}
