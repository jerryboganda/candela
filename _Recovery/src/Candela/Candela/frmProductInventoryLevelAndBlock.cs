using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductInventoryLevelAndBlock : Form, IGeneral, IReportsInterface
{
	private enum EnumGrids
	{
		ShopList,
		Report
	}

	private enum EnumGridDetail
	{
		Shop,
		ProductCode,
		ProductInventoryId,
		ProductName,
		Colour,
		CombinitionID,
		Size,
		SizeId,
		Min,
		Opt,
		Max,
		ReorderPoint,
		ProductItemID,
		ShopID
	}

	private enum EnumSpreadSheet
	{
		Shop,
		ProductCode,
		ProductName,
		Colour,
		Min,
		Opt,
		Max,
		ReorderPoint
	}

	private enum EnumGridShop
	{
		ShopID,
		ShopName,
		Min,
		OPt,
		Max,
		ReorderPoint
	}

	private enum EnumExcelDetail
	{
		productCode,
		shop,
		Min,
		Opt,
		Max,
		ReorderPoint,
		ProductItemID,
		ShopID,
		ProductName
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

	[AccessedThroughProperty("cmbTemplate")]
	private ComboBox _cmbTemplate;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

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

	[AccessedThroughProperty("GrpLevelQty")]
	private GroupBox _GrpLevelQty;

	[AccessedThroughProperty("txtMaximum")]
	private TextBox _txtMaximum;

	[AccessedThroughProperty("lblMaximum")]
	private Label _lblMaximum;

	[AccessedThroughProperty("txtOptimal")]
	private TextBox _txtOptimal;

	[AccessedThroughProperty("lblOptimal")]
	private Label _lblOptimal;

	[AccessedThroughProperty("txtMinimum")]
	private TextBox _txtMinimum;

	[AccessedThroughProperty("lblMinimum")]
	private Label _lblMinimum;

	[AccessedThroughProperty("grdShops")]
	private GridEX _grdShops;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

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

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtProductTo")]
	private uiCtrlProductCode _txtProductTo;

	[AccessedThroughProperty("TxtReorderPoint")]
	private TextBox _TxtReorderPoint;

	[AccessedThroughProperty("lblreorderPoint")]
	private Label _lblreorderPoint;

	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	[AccessedThroughProperty("chkItemWithNoinvLevel")]
	private CheckBox _chkItemWithNoinvLevel;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnDefProducts")]
	private ToolStripMenuItem _btnDefProducts;

	[AccessedThroughProperty("btnInvLevelTemp")]
	private ToolStripMenuItem _btnInvLevelTemp;

	[AccessedThroughProperty("btnInventoryLevelReport")]
	private ToolStripMenuItem _btnInventoryLevelReport;

	[AccessedThroughProperty("cmbFilterType")]
	private ComboBox _cmbFilterType;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	private NameValueCollection mobjControlList;

	private List<ProductInventoryLevelAndBlock> mobjModels;

	private ProductInventoryLevelAndBlock ObjModel;

	private string strQry;

	private string strShopIDs;

	private bool BlnSpreadSheet;

	private bool BlnRecordLoaded;

	private bool ItemsWithNoReorder;

	private DataTable myData;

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
			EventHandler value2 = TabPgResult_Enter;
			if (_TabPgResult != null)
			{
				_TabPgResult.Enter -= value2;
			}
			_TabPgResult = value;
			if (_TabPgResult != null)
			{
				_TabPgResult.Enter += value2;
			}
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
			EventHandler value2 = TabPgCriteria_Enter;
			if (_TabPgCriteria != null)
			{
				_TabPgCriteria.Enter -= value2;
			}
			_TabPgCriteria = value;
			if (_TabPgCriteria != null)
			{
				_TabPgCriteria.Enter += value2;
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

	internal virtual ComboBox cmbTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbTemplate_SelectedIndexChanged;
			if (_cmbTemplate != null)
			{
				_cmbTemplate.SelectedIndexChanged -= value2;
			}
			_cmbTemplate = value;
			if (_cmbTemplate != null)
			{
				_cmbTemplate.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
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
			uiListControl.OnRefreshEventHandler obj = lstProduct_OnRefresh;
			uiListControl.MagnifireEventHandler obj2 = lstProduct_Magnifire;
			if (_lstProduct != null)
			{
				_lstProduct.OnRefresh -= obj;
				_lstProduct.Magnifire -= obj2;
			}
			_lstProduct = value;
			if (_lstProduct != null)
			{
				_lstProduct.OnRefresh += obj;
				_lstProduct.Magnifire += obj2;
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

	internal virtual GroupBox GrpLevelQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpLevelQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpLevelQty = value;
		}
	}

	internal virtual TextBox txtMaximum
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMaximum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMaximum = value;
		}
	}

	internal virtual Label lblMaximum
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMaximum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMaximum = value;
		}
	}

	internal virtual TextBox txtOptimal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOptimal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOptimal = value;
		}
	}

	internal virtual Label lblOptimal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOptimal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOptimal = value;
		}
	}

	internal virtual TextBox txtMinimum
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMinimum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMinimum = value;
		}
	}

	internal virtual Label lblMinimum
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMinimum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMinimum = value;
		}
	}

	internal virtual GridEX grdShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdShops_UpdatingCell;
			if (_grdShops != null)
			{
				_grdShops.UpdatingCell -= value2;
			}
			_grdShops = value;
			if (_grdShops != null)
			{
				_grdShops.UpdatingCell += value2;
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

	internal virtual uiCtrlProductCode txtProductTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtProductTo_GetProduct;
			if (_txtProductTo != null)
			{
				_txtProductTo.GetProduct -= obj;
			}
			_txtProductTo = value;
			if (_txtProductTo != null)
			{
				_txtProductTo.GetProduct += obj;
			}
		}
	}

	internal virtual TextBox TxtReorderPoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtReorderPoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtReorderPoint = value;
		}
	}

	internal virtual Label lblreorderPoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblreorderPoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblreorderPoint = value;
		}
	}

	internal virtual RadioButton RadioButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButton1_CheckedChanged_1;
			if (_RadioButton1 != null)
			{
				_RadioButton1.CheckedChanged -= value2;
			}
			_RadioButton1 = value;
			if (_RadioButton1 != null)
			{
				_RadioButton1.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkItemWithNoinvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkItemWithNoinvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkItemWithNoinvLevel = value;
		}
	}

	internal virtual ToolStrip ToolStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip1 = value;
		}
	}

	internal virtual ToolStripSplitButton btnReports
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReports;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnReports = value;
		}
	}

	internal virtual ToolStripMenuItem btnDefProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDefProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDefProducts_Click;
			if (_btnDefProducts != null)
			{
				_btnDefProducts.Click -= value2;
			}
			_btnDefProducts = value;
			if (_btnDefProducts != null)
			{
				_btnDefProducts.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnInvLevelTemp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInvLevelTemp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInvLevelTemp_Click;
			if (_btnInvLevelTemp != null)
			{
				_btnInvLevelTemp.Click -= value2;
			}
			_btnInvLevelTemp = value;
			if (_btnInvLevelTemp != null)
			{
				_btnInvLevelTemp.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnInventoryLevelReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInventoryLevelReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInventoryLevelReport_Click;
			if (_btnInventoryLevelReport != null)
			{
				_btnInventoryLevelReport.Click -= value2;
			}
			_btnInventoryLevelReport = value;
			if (_btnInventoryLevelReport != null)
			{
				_btnInventoryLevelReport.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbFilterType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbFilterType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbFilterType = value;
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

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	public frmProductInventoryLevelAndBlock()
	{
		base.Load += frmSalePersonWiseSalesReport_Load;
		base.Activated += frmSalePersonWiseSalesReport_Activated;
		base.Resize += frmSalePersonWiseSalesReport_Resize;
		base.KeyDown += frmDefCity_KeyDown;
		base.FormClosing += frmProductInventoryLevelAndBlock_FormClosing;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
		BlnRecordLoaded = false;
		ItemsWithNoReorder = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmProductInventoryLevelAndBlock));
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnDefProducts = new System.Windows.Forms.ToolStripMenuItem();
		this.btnInvLevelTemp = new System.Windows.Forms.ToolStripMenuItem();
		this.btnInventoryLevelReport = new System.Windows.Forms.ToolStripMenuItem();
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
		this.Button1 = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.cmbFilterType = new System.Windows.Forms.ComboBox();
		this.chkItemWithNoinvLevel = new System.Windows.Forms.CheckBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.btnHelp = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbTemplate = new System.Windows.Forms.ComboBox();
		this.lblCode = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GrpLevelQty = new System.Windows.Forms.GroupBox();
		this.lblreorderPoint = new System.Windows.Forms.Label();
		this.TxtReorderPoint = new System.Windows.Forms.TextBox();
		this.txtMaximum = new System.Windows.Forms.TextBox();
		this.lblMaximum = new System.Windows.Forms.Label();
		this.txtOptimal = new System.Windows.Forms.TextBox();
		this.lblOptimal = new System.Windows.Forms.Label();
		this.txtMinimum = new System.Windows.Forms.TextBox();
		this.lblMinimum = new System.Windows.Forms.Label();
		this.grdShops = new Janus.Windows.GridEX.GridEX();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.optMin = new System.Windows.Forms.RadioButton();
		this.RadioButton1 = new System.Windows.Forms.RadioButton();
		this.optAll = new System.Windows.Forms.RadioButton();
		this.optOpt = new System.Windows.Forms.RadioButton();
		this.optMax = new System.Windows.Forms.RadioButton();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.lstShopInfo = new Candela.uiListControl();
		this.txtProductTo = new Candela.uiCtrlProductCode();
		this.lstCombination = new Candela.uiListControl();
		this.lstSize = new Candela.uiListControl();
		this.lstProduct = new Candela.uiListControl();
		this.lstLineItems = new Candela.uiListControl();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GrpLevelQty.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShops).BeginInit();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.SuspendLayout();
		this.Label2.AccessibleDescription = "Title";
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(4, 5);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(225, 24);
		label2.Size = size;
		this.Label2.TabIndex = 12;
		this.Label2.Text = "Inventory Level Manual";
		this.Panel1.Controls.Add(this.ToolStrip1);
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
		size = new System.Drawing.Size(1026, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 11;
		this.ToolStrip1.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(657, 4);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 55;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.btnDefProducts, this.btnInvLevelTemp, this.btnInventoryLevelReport });
		this.btnReports.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Red;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnReports.ToolTipText = "Related Operations";
		this.btnDefProducts.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDefProducts.Name = "btnDefProducts";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnDefProducts;
		size = new System.Drawing.Size(289, 22);
		toolStripMenuItem.Size = size;
		this.btnDefProducts.Text = "Product Definition";
		this.btnInvLevelTemp.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnInvLevelTemp.Name = "btnInvLevelTemp";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnInvLevelTemp;
		size = new System.Drawing.Size(289, 22);
		toolStripMenuItem2.Size = size;
		this.btnInvLevelTemp.Text = "Inventory Level Template";
		this.btnInventoryLevelReport.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnInventoryLevelReport.Name = "btnInventoryLevelReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnInventoryLevelReport;
		size = new System.Drawing.Size(289, 22);
		toolStripMenuItem3.Size = size;
		this.btnInventoryLevelReport.Text = "D-06 Shop Based Inventory Levels Report";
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
		this.TabPgCriteria.Controls.Add(this.Button1);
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
		System.Windows.Forms.Button button21 = this.Button1;
		location = new System.Drawing.Point(776, 461);
		button21.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button22 = this.Button1;
		size = new System.Drawing.Size(112, 39);
		button22.Size = size;
		this.Button1.TabIndex = 6;
		this.Button1.Text = "Spread Sheet View";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnGenerateReport;
		location = new System.Drawing.Point(894, 461);
		button23.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button24 = this.btnGenerateReport;
		size = new System.Drawing.Size(119, 39);
		button24.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.GroupBox5);
		this.grpShopInfo.Controls.Add(this.chkItemWithNoinvLevel);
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
		this.GroupBox5.Controls.Add(this.cmbFilterType);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(6, 402);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(225, 48);
		groupBox4.Size = size;
		this.GroupBox5.TabIndex = 14;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Show Products";
		this.cmbFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbFilterType.FormattingEnabled = true;
		this.cmbFilterType.Items.AddRange(new object[2] { "All Products", "Show Active Products only" });
		System.Windows.Forms.ComboBox comboBox = this.cmbFilterType;
		location = new System.Drawing.Point(22, 18);
		comboBox.Location = location;
		this.cmbFilterType.Name = "cmbFilterType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbFilterType;
		size = new System.Drawing.Size(189, 21);
		comboBox2.Size = size;
		this.cmbFilterType.TabIndex = 13;
		this.cmbFilterType.Tag = "";
		this.chkItemWithNoinvLevel.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkItemWithNoinvLevel;
		location = new System.Drawing.Point(10, 371);
		checkBox.Location = location;
		this.chkItemWithNoinvLevel.Name = "chkItemWithNoinvLevel";
		System.Windows.Forms.CheckBox checkBox2 = this.chkItemWithNoinvLevel;
		size = new System.Drawing.Size(164, 17);
		checkBox2.Size = size;
		this.chkItemWithNoinvLevel.TabIndex = 8;
		this.chkItemWithNoinvLevel.Text = "Items with no Inventory Level";
		this.chkItemWithNoinvLevel.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.btnLoadFile);
		this.GroupBox3.Controls.Add(this.btnHelp);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		this.GroupBox3.Controls.Add(this.cmbTemplate);
		this.GroupBox3.Controls.Add(this.lblCode);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(765, 52);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.btnLoadFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnLoadFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this.btnLoadFile;
		location = new System.Drawing.Point(352, 16);
		button25.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button26 = this.btnLoadFile;
		size = new System.Drawing.Size(89, 30);
		button26.Size = size;
		this.btnLoadFile.TabIndex = 36;
		this.btnLoadFile.Tag = "HideText";
		this.btnLoadFile.Text = " Load File";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.btnHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button27 = this.btnHelp;
		location = new System.Drawing.Point(447, 20);
		button27.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button28 = this.btnHelp;
		size = new System.Drawing.Size(27, 23);
		button28.Size = size;
		this.btnHelp.TabIndex = 12;
		this.btnHelp.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.txtProductTo);
		this.GroupBox4.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(4, 8);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(282, 38);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 10;
		this.GroupBox4.TabStop = false;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(11, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(72, 13);
		label4.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Product Code";
		this.cmbTemplate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbTemplate.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbTemplate;
		location = new System.Drawing.Point(579, 19);
		comboBox3.Location = location;
		this.cmbTemplate.Name = "cmbTemplate";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbTemplate;
		size = new System.Drawing.Size(146, 21);
		comboBox4.Size = size;
		this.cmbTemplate.TabIndex = 9;
		System.Windows.Forms.Label label5 = this.lblCode;
		location = new System.Drawing.Point(481, 24);
		label5.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label6 = this.lblCode;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblCode.TabIndex = 8;
		this.lblCode.Text = "Existing Templates";
		this.GroupBox1.Controls.Add(this.lstCombination);
		this.GroupBox1.Controls.Add(this.lstSize);
		this.GroupBox1.Controls.Add(this.lstProduct);
		this.GroupBox1.Controls.Add(this.lstLineItems);
		this.GroupBox1.Controls.Add(this.GrpLevelQty);
		this.GroupBox1.Controls.Add(this.grdShops);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(5, 64);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(767, 436);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.GrpLevelQty.BackColor = System.Drawing.SystemColors.Control;
		this.GrpLevelQty.Controls.Add(this.lblreorderPoint);
		this.GrpLevelQty.Controls.Add(this.TxtReorderPoint);
		this.GrpLevelQty.Controls.Add(this.txtMaximum);
		this.GrpLevelQty.Controls.Add(this.lblMaximum);
		this.GrpLevelQty.Controls.Add(this.txtOptimal);
		this.GrpLevelQty.Controls.Add(this.lblOptimal);
		this.GrpLevelQty.Controls.Add(this.txtMinimum);
		this.GrpLevelQty.Controls.Add(this.lblMinimum);
		System.Windows.Forms.GroupBox grpLevelQty = this.GrpLevelQty;
		location = new System.Drawing.Point(6, 237);
		grpLevelQty.Location = location;
		this.GrpLevelQty.Name = "GrpLevelQty";
		System.Windows.Forms.GroupBox grpLevelQty2 = this.GrpLevelQty;
		size = new System.Drawing.Size(253, 193);
		grpLevelQty2.Size = size;
		this.GrpLevelQty.TabIndex = 6;
		this.GrpLevelQty.TabStop = false;
		this.GrpLevelQty.Text = "Inventory Level Quantities";
		System.Windows.Forms.Label label7 = this.lblreorderPoint;
		location = new System.Drawing.Point(6, 140);
		label7.Location = location;
		this.lblreorderPoint.Name = "lblreorderPoint";
		System.Windows.Forms.Label label8 = this.lblreorderPoint;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblreorderPoint.TabIndex = 15;
		this.lblreorderPoint.Text = "Reorder Point";
		System.Windows.Forms.TextBox txtReorderPoint = this.TxtReorderPoint;
		location = new System.Drawing.Point(112, 135);
		txtReorderPoint.Location = location;
		this.TxtReorderPoint.Name = "TxtReorderPoint";
		System.Windows.Forms.TextBox txtReorderPoint2 = this.TxtReorderPoint;
		size = new System.Drawing.Size(135, 20);
		txtReorderPoint2.Size = size;
		this.TxtReorderPoint.TabIndex = 14;
		System.Windows.Forms.TextBox textBox = this.txtMaximum;
		location = new System.Drawing.Point(112, 109);
		textBox.Location = location;
		this.txtMaximum.Name = "txtMaximum";
		System.Windows.Forms.TextBox textBox2 = this.txtMaximum;
		size = new System.Drawing.Size(135, 20);
		textBox2.Size = size;
		this.txtMaximum.TabIndex = 13;
		System.Windows.Forms.Label label9 = this.lblMaximum;
		location = new System.Drawing.Point(6, 112);
		label9.Location = location;
		this.lblMaximum.Name = "lblMaximum";
		System.Windows.Forms.Label label10 = this.lblMaximum;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.lblMaximum.TabIndex = 12;
		this.lblMaximum.Text = "Maximum:";
		System.Windows.Forms.TextBox textBox3 = this.txtOptimal;
		location = new System.Drawing.Point(112, 82);
		textBox3.Location = location;
		this.txtOptimal.Name = "txtOptimal";
		System.Windows.Forms.TextBox textBox4 = this.txtOptimal;
		size = new System.Drawing.Size(135, 20);
		textBox4.Size = size;
		this.txtOptimal.TabIndex = 11;
		System.Windows.Forms.Label label11 = this.lblOptimal;
		location = new System.Drawing.Point(6, 82);
		label11.Location = location;
		this.lblOptimal.Name = "lblOptimal";
		System.Windows.Forms.Label label12 = this.lblOptimal;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.lblOptimal.TabIndex = 10;
		this.lblOptimal.Text = "Optimal:";
		System.Windows.Forms.TextBox textBox5 = this.txtMinimum;
		location = new System.Drawing.Point(112, 56);
		textBox5.Location = location;
		this.txtMinimum.Name = "txtMinimum";
		System.Windows.Forms.TextBox textBox6 = this.txtMinimum;
		size = new System.Drawing.Size(135, 20);
		textBox6.Size = size;
		this.txtMinimum.TabIndex = 9;
		System.Windows.Forms.Label label13 = this.lblMinimum;
		location = new System.Drawing.Point(6, 54);
		label13.Location = location;
		this.lblMinimum.Name = "lblMinimum";
		System.Windows.Forms.Label label14 = this.lblMinimum;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblMinimum.TabIndex = 8;
		this.lblMinimum.Text = "Minimum:";
		this.grdShops.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdShops_DesignTimeLayout.LayoutString");
		this.grdShops.DesignTimeLayout = gridEXLayout;
		this.grdShops.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShops.EmptyRows = true;
		this.grdShops.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdShops.GroupByBoxVisible = false;
		this.grdShops.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdShops;
		location = new System.Drawing.Point(266, 237);
		gridEX.Location = location;
		this.grdShops.Name = "grdShops";
		this.grdShops.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdShops;
		size = new System.Drawing.Size(493, 193);
		gridEX2.Size = size;
		this.grdShops.TabIndex = 5;
		this.grdShops.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdShops.Tag = "NotSearchScreen";
		this.grdShops.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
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
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.Panel2);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox11.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 497);
		groupBox12.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.CheckBox checkBox3 = this.chkProductDetail;
		location = new System.Drawing.Point(914, 29);
		checkBox3.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox4 = this.chkProductDetail;
		size = new System.Drawing.Size(97, 18);
		checkBox4.Size = size;
		this.chkProductDetail.TabIndex = 5;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(999, 438);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel2.Controls.Add(this.optMin);
		this.Panel2.Controls.Add(this.RadioButton1);
		this.Panel2.Controls.Add(this.optAll);
		this.Panel2.Controls.Add(this.optOpt);
		this.Panel2.Controls.Add(this.optMax);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(670, 17);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(239, 30);
		panel5.Size = size;
		this.Panel2.TabIndex = 14;
		this.Panel2.Visible = false;
		this.optMin.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optMin;
		location = new System.Drawing.Point(4, 10);
		radioButton.Location = location;
		this.optMin.Name = "optMin";
		System.Windows.Forms.RadioButton radioButton2 = this.optMin;
		size = new System.Drawing.Size(42, 17);
		radioButton2.Size = size;
		this.optMin.TabIndex = 6;
		this.optMin.Text = "Min";
		this.optMin.UseVisualStyleBackColor = true;
		this.RadioButton1.AutoSize = true;
		this.RadioButton1.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.RadioButton1;
		location = new System.Drawing.Point(148, 10);
		radioButton3.Location = location;
		this.RadioButton1.Name = "RadioButton1";
		System.Windows.Forms.RadioButton radioButton4 = this.RadioButton1;
		size = new System.Drawing.Size(48, 17);
		radioButton4.Size = size;
		this.RadioButton1.TabIndex = 14;
		this.RadioButton1.TabStop = true;
		this.RadioButton1.Text = "ROP";
		this.RadioButton1.UseVisualStyleBackColor = true;
		this.optAll.AutoSize = true;
		this.optAll.Checked = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optAll;
		location = new System.Drawing.Point(201, 10);
		radioButton5.Location = location;
		this.optAll.Name = "optAll";
		System.Windows.Forms.RadioButton radioButton6 = this.optAll;
		size = new System.Drawing.Size(36, 17);
		radioButton6.Size = size;
		this.optAll.TabIndex = 13;
		this.optAll.TabStop = true;
		this.optAll.Text = "All";
		this.optAll.UseVisualStyleBackColor = true;
		this.optOpt.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optOpt;
		location = new System.Drawing.Point(51, 10);
		radioButton7.Location = location;
		this.optOpt.Name = "optOpt";
		System.Windows.Forms.RadioButton radioButton8 = this.optOpt;
		size = new System.Drawing.Size(42, 17);
		radioButton8.Size = size;
		this.optOpt.TabIndex = 7;
		this.optOpt.Text = "Opt";
		this.optOpt.UseVisualStyleBackColor = true;
		this.optMax.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optMax;
		location = new System.Drawing.Point(98, 10);
		radioButton9.Location = location;
		this.optMax.Name = "optMax";
		System.Windows.Forms.RadioButton radioButton10 = this.optMax;
		size = new System.Drawing.Size(45, 17);
		radioButton10.Size = size;
		this.optMax.TabIndex = 8;
		this.optMax.Text = "Max";
		this.optMax.UseVisualStyleBackColor = true;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.GridEX1;
		location = new System.Drawing.Point(232, 146);
		gridEX5.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.GridEX1;
		size = new System.Drawing.Size(547, 236);
		gridEX6.Size = size;
		this.GridEX1.TabIndex = 6;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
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
		this.lstShopInfo.OnlyActiveShops = true;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 356);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.txtProductTo.AllowHold = false;
		this.txtProductTo.AllowiWeightBarCodeScanning = false;
		this.txtProductTo.ApplyLineItemFilter = false;
		this.txtProductTo.BarcodeType = "";
		this.txtProductTo.batchNo = "";
		this.txtProductTo.ClearAfterSelection = false;
		this.txtProductTo.CombinitionCode = "";
		this.txtProductTo.CombinitionID = 0;
		this.txtProductTo.CombinitionName = "";
		this.txtProductTo.CompleteLengthWhenEmpty = true;
		this.txtProductTo.ConFactor = 1.0;
		this.txtProductTo.CostPrice = 0.0;
		this.txtProductTo.CustomerBarCodeEnabled = false;
		this.txtProductTo.EditMask = "";
		this.txtProductTo.EnableMissedSale = false;
		this.txtProductTo.EnableProductCodeSecurity = false;
		this.txtProductTo.FilterByLineItemCombo = null;
		this.txtProductTo.HSCode = "";
		this.txtProductTo.IsLoyaltyClubItem = false;
		this.txtProductTo.IsNestedBarcode = false;
		this.txtProductTo.IsNewRecord = true;
		this.txtProductTo.IsOneLoadLineItem = false;
		this.txtProductTo.IsWeightedBarcode = false;
		this.txtProductTo.KeepFocus = false;
		this.txtProductTo.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProductTo.LastSelectedLineItem = null;
		this.txtProductTo.LineItemID = 0;
		this.txtProductTo.LineItemName = "";
		Candela.uiCtrlProductCode obj3 = this.txtProductTo;
		location = new System.Drawing.Point(111, 12);
		obj3.Location = location;
		this.txtProductTo.Name = "txtProductTo";
		this.txtProductTo.NestedBarcodeID = 0L;
		this.txtProductTo.NestedBarcodePackQty = 0.0;
		this.txtProductTo.NewMode = true;
		this.txtProductTo.NotForDiscount = false;
		this.txtProductTo.Price = 0.0;
		this.txtProductTo.ProdControl = null;
		this.txtProductTo.ProductCode = "";
		this.txtProductTo.ProductCombinitionID = 0;
		this.txtProductTo.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProductTo.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProductTo.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProductTo.ProductID = 0;
		this.txtProductTo.ProductItemID = 0;
		this.txtProductTo.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProductTo.Remarks = "";
		this.txtProductTo.RFIDProduct = false;
		this.txtProductTo.RFIDScanned = true;
		this.txtProductTo.RFIDWhere = false;
		this.txtProductTo.RRP = 0.0;
		this.txtProductTo.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProductTo.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj4 = this.txtProductTo;
		size = new System.Drawing.Size(163, 20);
		obj4.Size = size;
		this.txtProductTo.SizeCode = "";
		this.txtProductTo.SizeID = 0;
		this.txtProductTo.SizeName = "";
		this.txtProductTo.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductTo.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtProductTo.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtProductTo.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductTo.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtProductTo.Stock = 0.0;
		this.txtProductTo.SupplierID = "";
		this.txtProductTo.TabIndex = 1;
		this.txtProductTo.Tag = "";
		this.txtProductTo.Tax_at_Retail_Price = false;
		this.txtProductTo.Unit = "";
		this.txtProductTo.UsingForSessions = false;
		this.txtProductTo.VAT = 0.0;
		this.txtProductTo.VatType = "";
		this.txtProductTo.VatValue = 0.0;
		this.txtProductTo.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.lstCombination.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCombination.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCombination.BackColor = System.Drawing.Color.Transparent;
		this.lstCombination.disableWhenChecked = false;
		this.lstCombination.FBREnabled = false;
		this.lstCombination.HeadingLabelName = null;
		this.lstCombination.HeadingText = "Combinations";
		Candela.uiListControl obj5 = this.lstCombination;
		location = new System.Drawing.Point(555, 11);
		obj5.Location = location;
		this.lstCombination.Name = "lstCombination";
		this.lstCombination.OnlyActiveShops = false;
		this.lstCombination.ShopOwnerID = null;
		this.lstCombination.ShowAddNewButton = false;
		this.lstCombination.ShowFilterButton = true;
		this.lstCombination.ShowInverse = true;
		this.lstCombination.ShowMagnifierButton = false;
		this.lstCombination.ShowNoCheck = false;
		this.lstCombination.ShowResetAllButton = false;
		this.lstCombination.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstCombination;
		size = new System.Drawing.Size(186, 220);
		obj6.Size = size;
		this.lstCombination.TabIndex = 10;
		this.lstCombination.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstSize.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSize.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSize.BackColor = System.Drawing.Color.Transparent;
		this.lstSize.disableWhenChecked = false;
		this.lstSize.FBREnabled = false;
		this.lstSize.HeadingLabelName = null;
		this.lstSize.HeadingText = "Size";
		Candela.uiListControl obj7 = this.lstSize;
		location = new System.Drawing.Point(371, 11);
		obj7.Location = location;
		this.lstSize.Name = "lstSize";
		this.lstSize.OnlyActiveShops = false;
		this.lstSize.ShopOwnerID = null;
		this.lstSize.ShowAddNewButton = false;
		this.lstSize.ShowFilterButton = true;
		this.lstSize.ShowInverse = true;
		this.lstSize.ShowMagnifierButton = false;
		this.lstSize.ShowNoCheck = false;
		this.lstSize.ShowResetAllButton = false;
		this.lstSize.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstSize;
		size = new System.Drawing.Size(178, 220);
		obj8.Size = size;
		this.lstSize.TabIndex = 9;
		this.lstSize.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstProduct.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProduct.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProduct.BackColor = System.Drawing.Color.Transparent;
		this.lstProduct.disableWhenChecked = false;
		this.lstProduct.FBREnabled = false;
		this.lstProduct.HeadingLabelName = null;
		this.lstProduct.HeadingText = "Product";
		Candela.uiListControl obj9 = this.lstProduct;
		location = new System.Drawing.Point(187, 11);
		obj9.Location = location;
		this.lstProduct.Name = "lstProduct";
		this.lstProduct.OnlyActiveShops = false;
		this.lstProduct.ShopOwnerID = null;
		this.lstProduct.ShowAddNewButton = false;
		this.lstProduct.ShowFilterButton = true;
		this.lstProduct.ShowInverse = true;
		this.lstProduct.ShowMagnifierButton = true;
		this.lstProduct.ShowNoCheck = false;
		this.lstProduct.ShowResetAllButton = true;
		this.lstProduct.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstProduct;
		size = new System.Drawing.Size(178, 220);
		obj10.Size = size;
		this.lstProduct.TabIndex = 8;
		this.lstProduct.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstLineItems.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItems.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItems.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItems.disableWhenChecked = false;
		this.lstLineItems.FBREnabled = false;
		this.lstLineItems.HeadingLabelName = null;
		this.lstLineItems.HeadingText = "Line Items";
		Candela.uiListControl obj11 = this.lstLineItems;
		location = new System.Drawing.Point(3, 11);
		obj11.Location = location;
		this.lstLineItems.Name = "lstLineItems";
		this.lstLineItems.OnlyActiveShops = false;
		this.lstLineItems.ShopOwnerID = null;
		this.lstLineItems.ShowAddNewButton = false;
		this.lstLineItems.ShowFilterButton = true;
		this.lstLineItems.ShowInverse = true;
		this.lstLineItems.ShowMagnifierButton = false;
		this.lstLineItems.ShowNoCheck = false;
		this.lstLineItems.ShowResetAllButton = false;
		this.lstLineItems.ShowSelectall = true;
		Candela.uiListControl obj12 = this.lstLineItems;
		size = new System.Drawing.Size(178, 220);
		obj12.Size = size;
		this.lstLineItems.TabIndex = 7;
		this.lstLineItems.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(659, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 604);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProductInventoryLevelAndBlock";
		this.Text = "Inventory Level Manual";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GrpLevelQty.ResumeLayout(false);
		this.GrpLevelQty.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShops).EndInit();
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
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
			if (cmbFilterType.Items.Count > 0)
			{
				cmbFilterType.SelectedIndex = 0;
			}
			lstShopInfo.ConfigureControl();
			DataTable all = new InventoryLevelTemplateDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow[0] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cmbTemplate.DisplayMember = "Template Name";
			cmbTemplate.DataSource = all;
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
		try
		{
			DataTable shops = new InventoryLevelTemplateDAL().GetShops(ModUtlVariables.gObjUserInfo, cmbTemplate.Text);
			grdShops.DataSource = shops;
			ApplyGridSettings();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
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
			switch (Condition)
			{
			case null:
			case "":
				try
				{
					grdShops.RootTable.Columns[0].FormatString = "";
					grdShops.RootTable.Columns[1].Width = 200;
					grdShops.RootTable.Columns[1].Width = 200;
					grdShops.RootTable.Columns[2].Width = 70;
					grdShops.RootTable.Columns[1].EditType = EditType.NoEdit;
					grdShops.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdShops.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdShops.RootTable.Columns[3].Width = 70;
					grdShops.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdShops.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdShops.RootTable.Columns[4].Width = 70;
					grdShops.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdShops.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdShops.RootTable.Columns[0].Visible = false;
					grdShops.RootTable.Columns[5].Width = 70;
					grdShops.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdShops.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdShops.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdShops.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
					grdShops.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
					grdShops.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
					grdShops.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
					grdShops.RootTable.GroupTotals = GroupTotals.Always;
					if (BlnSpreadSheet)
					{
						int num8 = grdShops.RootTable.Columns.Count - 1;
						int num9 = 4;
						while (true)
						{
							int num10 = num9;
							int num4 = num8;
							if (num10 > num4)
							{
								break;
							}
							grdShops.RootTable.Columns[num9].AggregateFunction = AggregateFunction.Sum;
							grdShops.RootTable.Columns[num9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
							grdShops.RootTable.Columns[num9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
							grdShops.RootTable.Columns[num9].TextAlignment = TextAlignment.Far;
							num9++;
						}
					}
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdShops", grdShops);
					break;
				}
				catch (Exception ex4)
				{
					ProjectData.SetProjectError(ex4);
					Exception ex5 = ex4;
					throw ex5;
				}
			case "Report":
				try
				{
					if (!BlnSpreadSheet)
					{
						grdAllRecords.RootTable.Columns[3].Visible = true;
						grdAllRecords.RootTable.Columns[6].Visible = false;
						grdAllRecords.RootTable.Columns[4].Visible = true;
						grdAllRecords.RootTable.Columns[5].Visible = false;
						grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[11].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						grdAllRecords.RootTable.Columns[7].Visible = false;
						grdAllRecords.RootTable.Columns[2].Visible = false;
						grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
						grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
						grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
						grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
						if (ItemsWithNoReorder)
						{
							grdAllRecords.RootTable.Columns[13].Visible = false;
							grdAllRecords.RootTable.Columns[6].Visible = true;
						}
						grdAllRecords.RootTable.Columns[12].Visible = false;
						grdAllRecords.RootTable.GroupTotals = GroupTotals.Always;
					}
					int num = grdAllRecords.RootTable.Columns.Count - 1;
					int num2 = 4;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						grdAllRecords.RootTable.Columns[num2].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[num2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[num2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[num2].TextAlignment = TextAlignment.Far;
						num2++;
					}
					grdAllRecords.RootTable.Groups.Clear();
					GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.Columns[0]);
					gridEXGroup2.GroupPrefix = string.Empty;
					grdAllRecords.RootTable.Groups.Add(gridEXGroup2);
					grdAllRecords.RootTable.Columns[0].HideWhenGrouped = InheritableBoolean.True;
					if (BlnSpreadSheet)
					{
						grdAllRecords.RootTable.Columns[6].Visible = true;
						int num5 = grdAllRecords.RootTable.Columns.Count - 1;
						int num6 = 4;
						while (true)
						{
							int num7 = num6;
							int num4 = num5;
							if (num7 > num4)
							{
								break;
							}
							grdAllRecords.RootTable.Columns[num6].AggregateFunction = AggregateFunction.Sum;
							grdAllRecords.RootTable.Columns[num6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
							grdAllRecords.RootTable.Columns[num6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
							grdAllRecords.RootTable.Columns[num6].TextAlignment = TextAlignment.Far;
							num6++;
						}
					}
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
					if (mobjControlList["btnUpdate"] == null)
					{
						btnUpdate.Enabled = false;
					}
					else
					{
						btnUpdate.Enabled = true;
					}
					btnSave.Enabled = false;
					break;
				}
				catch (Exception ex2)
				{
					ProjectData.SetProjectError(ex2);
					Exception ex3 = ex2;
					ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
					ProjectData.ClearProjectError();
					break;
				}
			case "Loaded from Excel":
			{
				Panel2.Visible = false;
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[2].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[8].Width = 200;
				grdAllRecords.RootTable.Columns[0].Width = 200;
				grdAllRecords.RootTable.Columns[8].Position = 1;
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[4].EditType = EditType.TextBox;
				grdAllRecords.RootTable.Columns[2].EditType = EditType.TextBox;
				grdAllRecords.RootTable.Columns[3].EditType = EditType.TextBox;
				grdAllRecords.RootTable.Columns[5].EditType = EditType.TextBox;
				grdAllRecords.RootTable.Columns[4].Caption = "Max";
				grdAllRecords.RootTable.Columns[2].Caption = "Min";
				grdAllRecords.RootTable.Columns[3].Caption = "Opt";
				grdAllRecords.RootTable.Columns[5].Caption = "ReOrder Point";
				grdAllRecords.RootTable.Columns[8].Caption = "Product Name";
				grdAllRecords.RootTable.Groups.Clear();
				GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[1]);
				gridEXGroup.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup);
				grdAllRecords.RootTable.Columns[1].HideWhenGrouped = InheritableBoolean.True;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
				break;
			}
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			if (!mDIParent.mnuInventoryMgmt.Visible)
			{
				btnInvLevelTemp.Visible = false;
			}
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ProjectData.ClearProjectError();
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				lstCombination.Visible = false;
				lstSize.Visible = false;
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
		try
		{
			txtMaximum.Text = Conversions.ToString(0);
			txtMinimum.Text = Conversions.ToString(0);
			txtOptimal.Text = Conversions.ToString(0);
			TxtReorderPoint.Text = Conversions.ToString(0);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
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
			if (lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstLineItems.ListItem.SelectedIndex = 0;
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
			if ((cmbTemplate.SelectedIndex == 0 && lstShopInfo.ListItem.SelectedItems.Count == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
				return false;
			}
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMinimum.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtMinimum.Text.Trim())) | (Conversion.Val(txtMinimum.Text.Trim()) > Conversion.Val(999999.999)))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
				txtMinimum.Focus();
				return false;
			}
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOptimal.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtOptimal.Text.Trim())) | (Conversion.Val(txtOptimal.Text.Trim()) > Conversion.Val(999999.999)))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
				txtOptimal.Focus();
				return false;
			}
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMaximum.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtMaximum.Text.Trim())) | (Conversion.Val(txtMaximum.Text.Trim()) > Conversion.Val(999999.999)))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
				txtMaximum.Focus();
				return false;
			}
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TxtReorderPoint.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(TxtReorderPoint.Text.Trim())) | (Conversion.Val(txtMaximum.Text.Trim()) > Conversion.Val(999999.999)))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
				TxtReorderPoint.Focus();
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
		checked
		{
			try
			{
				mobjModels = new List<ProductInventoryLevelAndBlock>();
				if (cmbTemplate.SelectedIndex > 0)
				{
					DataTable dataTable = (DataTable)grdShops.DataSource;
					if (dataTable == null || dataTable.Rows.Count == 0)
					{
						return;
					}
					{
						foreach (DataRow row in dataTable.Rows)
						{
							if ((Conversion.Val(RuntimeHelpers.GetObjectValue(row[2])) > 0.0) | (Conversion.Val(RuntimeHelpers.GetObjectValue(row[3])) > 0.0) | (Conversion.Val(RuntimeHelpers.GetObjectValue(row[4])) > 0.0) | (Conversion.Val(RuntimeHelpers.GetObjectValue(row[6])) > 0.0))
							{
								ObjModel = new ProductInventoryLevelAndBlock();
								ObjModel.strCombinations = lstCombination.SelectedIDs;
								ObjModel.strLineItems = lstLineItems.SelectedIDs;
								ObjModel.strProducts = lstProduct.SelectedIDs;
								ObjModel.ShopID = Conversions.ToInteger(row[0]);
								ObjModel.strSizes = lstSize.SelectedIDs;
								ObjModel.Reorderpoint = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[6])));
								ObjModel.Min = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(row[2])));
								ObjModel.Opt = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[3])));
								ObjModel.Max = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(row[4])));
								ObjModel.ActivityLog.ShopID = -1;
								ObjModel.ActivityLog.ScreenTitle = Label2.Text;
								ObjModel.ActivityLog.LogGroup = "Inventory Mgmt";
								ObjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								mobjModels.Add(ObjModel);
							}
						}
						return;
					}
				}
				string[] array = lstShopInfo.SelectedIDs.Split(',');
				foreach (string text in array)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
					{
						continue;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabCategoryWiseSalesReport.SelectedTab.Name, TabPgResult.Name, TextCompare: false) == 0)
					{
						DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
						dataTable2 = dataTable2.GetChanges();
						if (dataTable2 == null)
						{
							MessageBox.Show("Inventory level of any item has not been changed");
							break;
						}
						if (dataTable2.Rows.Count == 0)
						{
							break;
						}
						int num2 = dataTable2.Rows.Count - 1;
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							ObjModel = new ProductInventoryLevelAndBlock();
							ObjModel.CombinationID = Conversions.ToInteger(dataTable2.Rows[num3][5]);
							ObjModel.ProductInventoryId = Conversions.ToInteger(dataTable2.Rows[num3][2]);
							ObjModel.ProductName = Conversions.ToString(dataTable2.Rows[num3][3]);
							ObjModel.ShopName = Conversions.ToString(dataTable2.Rows[num3][0]);
							ObjModel.SizeID = Conversions.ToInteger(dataTable2.Rows[num3][7]);
							ObjModel.Reorderpoint = Conversions.ToInteger(dataTable2.Rows[num3][11]);
							ObjModel.Min = Conversions.ToString(dataTable2.Rows[num3][8]);
							ObjModel.Opt = Conversions.ToInteger(dataTable2.Rows[num3][9]);
							ObjModel.Max = Conversions.ToString(dataTable2.Rows[num3][10]);
							if (ItemsWithNoReorder)
							{
								ObjModel.ShopID = Conversions.ToInteger(dataTable2.Rows[num3][13]);
							}
							else
							{
								ObjModel.ShopID = Conversions.ToInteger(text);
							}
							ObjModel.Product_Item_id = Conversions.ToInteger(dataTable2.Rows[num3][12]);
							ObjModel.ActivityLog.ShopID = -1;
							ObjModel.ActivityLog.ScreenTitle = Label2.Text;
							ObjModel.ActivityLog.LogGroup = "Inventory Mgmt";
							ObjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
							mobjModels.Add(ObjModel);
							num3++;
						}
						if (ItemsWithNoReorder)
						{
							break;
						}
					}
					else
					{
						ObjModel = new ProductInventoryLevelAndBlock();
						ObjModel.strCombinations = lstCombination.SelectedIDs;
						ObjModel.strLineItems = lstLineItems.SelectedIDs;
						ObjModel.strProducts = lstProduct.SelectedIDs;
						ObjModel.strShops = lstShopInfo.SelectedIDs;
						ObjModel.ShopID = Conversions.ToInteger(text);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TxtReorderPoint.Text, "", TextCompare: false) != 0)
						{
							ObjModel.Reorderpoint = Conversions.ToInteger(TxtReorderPoint.Text);
						}
						else
						{
							ObjModel.Reorderpoint = 0;
						}
						ObjModel.strSizes = lstSize.SelectedIDs;
						ObjModel.Min = Conversions.ToString(Conversion.Val(txtMinimum.Text));
						ObjModel.Opt = (int)Math.Round(Conversion.Val(txtOptimal.Text));
						ObjModel.Max = Conversions.ToString(Conversion.Val(txtMaximum.Text));
						ObjModel.ActivityLog.ShopID = -1;
						ObjModel.ActivityLog.ScreenTitle = Label2.Text;
						ObjModel.ActivityLog.LogGroup = "Inventory Mgmt";
						ObjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						mobjModels.Add(ObjModel);
					}
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				throw ex3;
			}
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					ModUtlGlobalFunctions.ShowProgressBar("Saving...");
					FillModel();
					if (new ProductInventoryLevelAndBlockDAL().Add(mobjModels))
					{
						GetAllRecords();
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterSaving"));
						}
						ReSetControls();
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex3.Message, global::Utility.Utility.gstrMsgDuplicateName, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex3.Message, global::Utility.Utility.gstrMsgDuplicateCode, TextCompare: false) != 0)
				{
					throw ex3;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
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
		checked
		{
			try
			{
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				short num = (short)dataTable.Columns.Count;
				object columnName = dataTable.Columns[num - 1].ColumnName;
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(columnName, "Item_name", TextCompare: false))
				{
					if (new ProductInventoryLevelAndBlockDAL().Save(myData) && ModUtlVariables.gblnShowAfterUpdateMessages)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					}
				}
				else if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						FillModel();
						if (new ProductInventoryLevelAndBlockDAL().Update(mobjModels))
						{
							if (ItemsWithNoReorder)
							{
								ItemsWithNOInvLevel();
							}
							else
							{
								GetAllRecords();
							}
							if (ModUtlVariables.gblnShowAfterUpdateMessages)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
							}
							ReSetControls();
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["Line Item Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable2.Rows.RemoveAt(0);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable3.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable3.Rows.RemoveAt(0);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable4.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ShowResult()
	{
		BlnSpreadSheet = false;
		try
		{
			string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0) ? " tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code " : " tblDefProducts.Product_number ");
			string text2 = "SELECT     TOP 100 PERCENT '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name AS Shop,  " + text + " AS [Product Code],tblDefProductInvLevelNBlock.Product_inventory_ID , dbo.tblDefProducts.item_name AS [Product Name], ";
			text2 = text2 + "      tblDefCombinitions.field_name AS [Color Name],tblDefCombinitions.combinition_id AS [CombinitionID], tblDefSizes.field_name AS [Size Name],tblDefSizes.size_id AS [SizeID] ,   isnull(tblDefProductInvLevelNBlock.min_level,0) as Min, IsNull (opt_level,0) as Opt, isnull(tblDefProductInvLevelNBlock.max_level,0) as Max,  isnull(tblDefProductInvLevelNBlock.Reorder_point,0) as ReorderPoint, tblDefProductInvLevelNBlock.Product_Item_ID   FROM tblDefProductInvLevelNBlock INNER JOIN tblProductItem ON  tblDefProductInvLevelNBlock.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN   tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.Combinition_id INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  RIGHT OUTER JOIN tblDefShops ON  tblDefProductInvLevelNBlock.shop_id = tblDefShops.shop_id  where  tblProductItem.Product_ID IN (" + lstProduct.SelectedIDs + ") AND (tblDefProductInvLevelNBlock.shop_id IN (" + lstShopInfo.SelectedIDs + ")) ";
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cmbFilterType.SelectedItem, "All Products", TextCompare: false))))
			{
				text2 += " AND tblDefProducts.status=1 ";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: false) == 0)
			{
				text2 = text2 + " AND tblProductItem.Size_ID IN (" + lstSize.SelectedIDs + ") AND tblDefCombinitions.Combinition_ID IN (" + lstCombination.SelectedIDs + ")  ";
			}
			text2 += " ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name, tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code ";
			DataTable records = new ProductInventoryLevelAndBlockDAL().GetRecords(text2);
			grdAllRecords.DataSource = null;
			grdAllRecords.RetrieveStructure();
			grdAllRecords.RootTable = null;
			grdAllRecords.DataSource = records;
			grdAllRecords.RetrieveStructure();
			if (grdAllRecords.RecordCount > 0)
			{
				TabCategoryWiseSalesReport.SelectTab(TabPgResult);
				Cursor = Cursors.Default;
				ApplyGridSettings("Report");
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				Cursor = Cursors.Default;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private void ShowSpreadSheetResult()
	{
		BlnSpreadSheet = true;
		try
		{
			string text = " tblDefProducts.Product_number ";
			string text2 = "SELECT     TOP 100 PERCENT  " + text + " AS Product_Code,  dbo.tblDefProducts.item_name AS item_name, ";
			text2 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbFilterType.SelectedItem, "All Products", TextCompare: false)) ? (text2 + "     tblDefCombinitions.field_name AS ColorName,   tblDefSizes.field_code AS SizeName,      isnull(tblDefProductInvLevelNBlock.min_level,0) as Min, isnull(tblDefProductInvLevelNBlock.opt_level,0) as Opt, isnull(tblDefProductInvLevelNBlock.max_level,0) as Max, isnull(tblDefProductInvLevelNBlock.Reorder_Point,0) as ReorderPoint  ,tblDefShops.shop_id, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name AS Shop, tblDefShops.sort_order,       tblDefShops.shop_code, tblDefCombinitions.Combinition_ID FROM         tblDefProductInvLevelNBlock INNER JOIN tblProductItem ON tblDefProductInvLevelNBlock.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN   tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.Combinition_id INNER JOIN    tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id AND tblDefProducts.status=1 INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id RIGHT OUTER JOIN tblDefShops ON tblDefProductInvLevelNBlock.shop_id = tblDefShops.shop_id where  tblProductItem.Product_ID IN (" + lstProduct.SelectedIDs + ") AND tblProductItem.Size_ID IN (" + lstSize.SelectedIDs + ") AND tblDefCombinitions.Combinition_ID IN (" + lstCombination.SelectedIDs + ") AND (tblDefProductInvLevelNBlock.shop_id IN (" + lstShopInfo.SelectedIDs + ")) ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name, tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order, tblDefSizes.field_code desc") : (text2 + "     tblDefCombinitions.field_name AS ColorName,   tblDefSizes.field_code AS SizeName,      isnull(tblDefProductInvLevelNBlock.min_level,0) as Min, isnull(tblDefProductInvLevelNBlock.opt_level,0) as Opt, isnull(tblDefProductInvLevelNBlock.max_level,0) as Max, isnull(tblDefProductInvLevelNBlock.Reorder_Point,0) as ReorderPoint  ,tblDefShops.shop_id, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name AS Shop, tblDefShops.sort_order,       tblDefShops.shop_code, tblDefCombinitions.Combinition_ID FROM         tblDefProductInvLevelNBlock INNER JOIN tblProductItem ON tblDefProductInvLevelNBlock.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN   tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.Combinition_id INNER JOIN    tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id RIGHT OUTER JOIN tblDefShops ON tblDefProductInvLevelNBlock.shop_id = tblDefShops.shop_id where  tblProductItem.Product_ID IN (" + lstProduct.SelectedIDs + ") AND tblProductItem.Size_ID IN (" + lstSize.SelectedIDs + ") AND tblDefCombinitions.Combinition_ID IN (" + lstCombination.SelectedIDs + ") AND (tblDefProductInvLevelNBlock.shop_id IN (" + lstShopInfo.SelectedIDs + ")) ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name, tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order, tblDefSizes.field_code desc"));
			DataTable records = new ProductInventoryLevelAndBlockDAL().GetRecords(text2);
			DataTable dataSource = new ProductInventoryLevelAndBlockDAL().MakeSpreadSheet(records, Conversions.ToInteger(lstLineItems.ListItem.SelectedValue));
			grdAllRecords.DataSource = null;
			grdAllRecords.RootTable = null;
			grdAllRecords.RetrieveStructure();
			grdAllRecords.DataSource = dataSource;
			grdAllRecords.RetrieveStructure();
			BlnRecordLoaded = true;
			if (grdAllRecords.RecordCount > 0)
			{
				TabCategoryWiseSalesReport.SelectTab(TabPgResult);
				Cursor = Cursors.Default;
				ApplyGridSettings("Report");
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				Cursor = Cursors.Default;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private void frmProductInventoryLevelAndBlock_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmSalePersonWiseSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			Label2.AccessibleName = "Title";
			FillCombos();
			FillAllLists();
			SetConfigurationBaseSetting();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabCategoryWiseSalesReport.SelectedTab.Name, TabPgCriteria.Name, TextCompare: false) == 0)
			{
				btnUpdate.Enabled = false;
				btnSave.Enabled = true;
			}
			else
			{
				btnUpdate.Enabled = true;
				btnSave.Enabled = false;
			}
			FillCombos();
			GetAllRecords();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			lstLineItems.DeSelect();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSalePersonWiseSalesReport_Activated(object sender, EventArgs e)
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
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ObjModel = null;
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
			else if (e.Control & (e.KeyCode == Keys.S))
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
					btnUpdate.PerformClick();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.Escape))
			{
				if (btnCancel.Enabled)
				{
					ReSetControls();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Product Re-order Quantity");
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

	private void frmSalePersonWiseSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Generating...");
			Panel2.Visible = false;
			if (chkItemWithNoinvLevel.Checked)
			{
				ItemsWithNoReorder = true;
				ItemsWithNOInvLevel();
				grdAllRecords.AllowEdit = InheritableBoolean.True;
				return;
			}
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				ItemsWithNoReorder = false;
				ShowResult();
				chkProductDetail_CheckedChanged(chkProductDetail, null);
			}
			if (BlnSpreadSheet)
			{
				grdAllRecords.AllowEdit = InheritableBoolean.False;
			}
			else
			{
				grdAllRecords.AllowEdit = InheritableBoolean.True;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void btnRptPrint_Click(object sender, EventArgs e)
	{
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			uiListControl uiListControl2 = (uiListControl)sender;
			string name = uiListControl2.Name;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, lstShopInfo.Name, TextCompare: false) == 0)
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbTemplate_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbTemplate.SelectedIndex > 0)
			{
				lstShopInfo.ListItem.ClearSelected();
				lstShopInfo.Enabled = false;
				GrpLevelQty.Enabled = false;
				btnGenerateReport.Enabled = false;
				Button1.Enabled = false;
				grdShops.Enabled = true;
			}
			else
			{
				lstShopInfo.Enabled = true;
				GrpLevelQty.Enabled = true;
				btnGenerateReport.Enabled = true;
				Button1.Enabled = true;
				grdShops.Enabled = false;
			}
			GetAllRecords();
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
		checked
		{
			try
			{
				if (grdAllRecords.RecordCount <= 0)
				{
					return;
				}
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				short num = (short)dataTable.Columns.Count;
				object columnName = dataTable.Columns[num - 1].ColumnName;
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(columnName, "Item_name", TextCompare: false))
				{
					grdAllRecords.RootTable.Columns[8].Visible = chkProductDetail.Checked;
					return;
				}
				CheckBox checkBox = (CheckBox)sender;
				string name = checkBox.Name;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, chkProductDetail.Name, TextCompare: false) != 0)
				{
					return;
				}
				if (BlnSpreadSheet)
				{
					grdAllRecords.RootTable.Columns[2].Visible = checkBox.Checked;
					grdAllRecords.RootTable.Columns[3].Visible = checkBox.Checked;
					return;
				}
				grdAllRecords.RootTable.Columns[3].Visible = checkBox.Checked;
				grdAllRecords.RootTable.Columns[6].Visible = checkBox.Checked;
				grdAllRecords.RootTable.Columns[4].Visible = checkBox.Checked;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[6].Visible = false;
					grdAllRecords.RootTable.Columns[4].Visible = false;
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

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Generating...");
			BlnRecordLoaded = false;
			Panel2.Visible = true;
			optAll.Checked = true;
			if (IsValidate(global::Utility.Utility.EnumDataMode.ReadOnly))
			{
				ShowSpreadSheetResult();
				chkProductDetail_CheckedChanged(chkProductDetail, null);
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable2.Rows.RemoveAt(0);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable2.Rows.RemoveAt(0);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable3.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption.Substring(grdAllRecords.RootTable.Columns[num2].Caption.Length - 3), text, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "All", TextCompare: false) == 0))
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

	protected virtual void Finalize()
	{
	}

	private void grdShops_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if (e.Column.Index > 1 && Conversion.Val(RuntimeHelpers.GetObjectValue(e.Value)) > 999999.999)
		{
			e.Value = 0;
		}
	}

	private void lstProduct_Magnifire(object sender, EventArgs e)
	{
		try
		{
			if (lstLineItems.ListItem.SelectedItems.Count > 0)
			{
				Cursor = Cursors.WaitCursor;
				frmAttributeSelectionHelp frmAttributeSelectionHelp2 = new frmAttributeSelectionHelp(Conversions.ToString(lstLineItems.ListItem.SelectedValue));
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelectionHelp2, Conversions.ToString(40));
				Cursor = Cursors.Arrow;
				if (frmAttributeSelectionHelp2.ShowDialog() == DialogResult.OK)
				{
					string strSql = " SELECT DISTINCT '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name as Expression, tblDefProducts.product_id as [Product ID]" + frmAttributeSelectionHelp2.WhereClause + " ORDER BY '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name";
					lstProduct.ListItem.DisplayMember = "";
					lstProduct.ListItem.ValueMember = "";
					lstProduct.ListItem.DataSource = null;
					DataTable dataTable = new DALReports().GetDataTable(strSql);
					lstProduct.ListItem.DisplayMember = "Expression";
					lstProduct.ListItem.ValueMember = "product id";
					lstProduct.ListItem.DataSource = dataTable;
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			Cursor = Cursors.Arrow;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}

	private void lstProduct_OnRefresh(object sender, EventArgs e)
	{
		DataTable dataTable = null;
		string text = Conversions.ToString(Interaction.IIf(lstLineItems.SelectedIDs.Trim().Length > 0, lstLineItems.SelectedIDs, 0));
		dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
		string expression = "'[' + [" + dataTable.Columns[6].ColumnName + "] + ']  ' +[" + dataTable.Columns[7].ColumnName + "]";
		dataTable.Columns.Add("Expression", typeof(string), expression);
		lstProduct.ListItem.DisplayMember = dataTable.Columns["Expression"].ColumnName;
		lstProduct.ListItem.ValueMember = dataTable.Columns[2].ColumnName;
		lstProduct.ListItem.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[line item id] in (" + text + ")");
	}

	private void txtProductTo_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			lstLineItems.SelectItemsByIDs(Conversions.ToString(sender.LineItemID));
			lstProduct.SelectItemsByIDs(Conversions.ToString(sender.ProductID));
			if (sender.SizeID == 0)
			{
				lstSize.SelectAll();
			}
			else
			{
				lstSize.SelectItemsByIDs(Conversions.ToString(sender.SizeID));
			}
			if (sender.CombinitionID == 0)
			{
				lstCombination.SelectAll();
			}
			else
			{
				lstCombination.SelectItemsByIDs(Conversions.ToString(sender.CombinitionID));
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private void TabPgCriteria_Enter(object sender, EventArgs e)
	{
		if (mobjControlList["btnSave"] == null)
		{
			btnSave.Enabled = false;
			return;
		}
		btnUpdate.Enabled = false;
		btnSave.Enabled = true;
	}

	private void TabPgResult_Enter(object sender, EventArgs e)
	{
		if (mobjControlList["btnUpdate"] == null)
		{
			btnUpdate.Enabled = false;
		}
		else
		{
			btnUpdate.Enabled = true;
		}
		btnSave.Enabled = false;
		if (BlnSpreadSheet)
		{
			grdAllRecords.AllowEdit = InheritableBoolean.False;
		}
	}

	private void RadioButton1_CheckedChanged_1(object sender, EventArgs e)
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
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption.Substring(grdAllRecords.RootTable.Columns[num2].Caption.Length - 3), text, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "All", TextCompare: false) == 0))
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

	public void ItemsWithNOInvLevel()
	{
		try
		{
			BlnSpreadSheet = false;
			DataTable dataTable = new DataTable();
			string right = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0) ? " tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code " : " tblDefProducts.Product_number ");
			string[] array = lstShopInfo.SelectedIDs.Split(',');
			foreach (string text in array)
			{
				DataRow dataRow = new DALReports().ReturnDataRow("Select shop_code,shop_name,Shop_id from tbldefshops where shop_id=" + text + "");
				string strSql = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbFilterType.SelectedItem, "All Products", TextCompare: false)) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     TOP (100) PERCENT '[ ", dataRow[0]), " ] "), dataRow[1]), "',"), " "), right), " AS [Product Code], "), " 0 as product_inventory_id, tblDefProducts.item_name AS [Product Name], tblDefCombinitions.field_name AS [Color Name], "), " tblDefCombinitions.combinition_id AS CombinitionID, tblDefSizes.field_name AS [Size Name], tblDefSizes.size_id AS SizeID, "), " 0 AS Min, 0 AS Opt, 0 AS Max, 0 AS ReorderPoint,tblProductItem.Product_item_id,"), dataRow[2]), " FROM "), " tblProductItem INNER JOIN "), " tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN "), " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id AND tblDefProducts.status=1 INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id "), " WHERE     (tblProductItem.Product_ID IN ("), lstProduct.SelectedIDs), "))  and (tblProductItem.Product_item_id not in( "), " Select tblDefProductInvLevelNBlock.Product_item_id "), " FROM         tblDefProductInvLevelNBlock INNER JOIN "), " tblProductItem ON tblDefProductInvLevelNBlock.Product_Item_ID = tblProductItem.Product_Item_ID  "), " INNER JOIN "), " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id "), " RIGHT OUTER JOIN "), " tblDefShops ON tblDefProductInvLevelNBlock.shop_id = tblDefShops.shop_id "), " WHERE     (tblDefProducts.line_item_id in ("), lstLineItems.SelectedIDs), ")) AND "), " (tblDefProductInvLevelNBlock.shop_id IN ("), text), ")) )) ")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     TOP (100) PERCENT '[ ", dataRow[0]), " ] "), dataRow[1]), "',"), " "), right), " AS [Product Code], "), " 0 as product_inventory_id, tblDefProducts.item_name AS [Product Name], tblDefCombinitions.field_name AS [Color Name], "), " tblDefCombinitions.combinition_id AS CombinitionID, tblDefSizes.field_name AS [Size Name], tblDefSizes.size_id AS SizeID, "), " 0 AS Min, 0 AS Opt, 0 AS Max, 0 AS ReorderPoint,tblProductItem.Product_item_id,"), dataRow[2]), " FROM "), " tblProductItem INNER JOIN "), " tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN "), " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id "), " WHERE     (tblProductItem.Product_ID IN ("), lstProduct.SelectedIDs), "))  and (tblProductItem.Product_item_id not in( "), " Select tblDefProductInvLevelNBlock.Product_item_id "), " FROM         tblDefProductInvLevelNBlock INNER JOIN "), " tblProductItem ON tblDefProductInvLevelNBlock.Product_Item_ID = tblProductItem.Product_Item_ID  "), " INNER JOIN "), " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id "), " RIGHT OUTER JOIN "), " tblDefShops ON tblDefProductInvLevelNBlock.shop_id = tblDefShops.shop_id "), " WHERE     (tblDefProducts.line_item_id in ("), lstLineItems.SelectedIDs), ")) AND  "), " (tblDefProductInvLevelNBlock.shop_id IN ("), text), ")) )) ")));
				DataTable dataTable2 = new DALReports().GetDataTable(strSql);
				dataTable.Merge(dataTable2, preserveChanges: false);
			}
			grdAllRecords.DataSource = null;
			grdAllRecords.RetrieveStructure();
			grdAllRecords.RootTable = null;
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			if (grdAllRecords.RecordCount > 0)
			{
				TabCategoryWiseSalesReport.SelectTab(TabPgResult);
				Cursor = Cursors.Default;
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				Cursor = Cursors.Default;
			}
			ApplyGridSettings("Report");
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnDefProducts_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmDefProduct);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnInvLevelTemp_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmInventoryLevelTemplate);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnInventoryLevelReport_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmAtsShopInventoryExceeding);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	public void ProductsNotFound(string strActivity)
	{
		try
		{
			string path = Application.StartupPath + "\\InvalidProductsAndShops.txt";
			if (File.Exists(path))
			{
				FileStream fileStream = new FileStream(path, FileMode.Append, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(fileStream);
				streamWriter.WriteLine(strActivity);
				streamWriter.Flush();
				streamWriter.Close();
				fileStream.Close();
			}
			else
			{
				File.Create(path).Dispose();
				FileStream fileStream2 = new FileStream(path, FileMode.Append, FileAccess.Write);
				StreamWriter streamWriter2 = new StreamWriter(fileStream2);
				streamWriter2.WriteLine(strActivity);
				streamWriter2.Flush();
				streamWriter2.Close();
				fileStream2.Close();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			MessageBox.Show(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		try
		{
			OpenFileDialog1.FileName = "";
			OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx";
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				proReadExcelFile();
				BlnSpreadSheet = false;
				grdAllRecords.AllowEdit = InheritableBoolean.True;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowInformationMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void proReadExcelFile(string Condition = "Mobile")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		checked
		{
			OleDbConnection oleDbConnection = default(OleDbConnection);
			try
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				long num = 0L;
				num = 0L;
				Cursor = Cursors.WaitCursor;
				grdAllRecords.DataSource = null;
				myData = new DataTable();
				Application.DoEvents();
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
				{
					OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1);
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0))
				{
					return;
				}
				empty2 = OpenFileDialog1.FileName;
				empty = ((!File.Exists(empty2 + ".xlsx")) ? ("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\""));
				oleDbConnection = new OleDbConnection(empty);
				oleDbConnection.Open();
				DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
				string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT *  FROM [" + text + "]", oleDbConnection);
				oleDbDataAdapter.Fill(myData);
				myData.AcceptChanges();
				Application.DoEvents();
				myData = myData.DefaultView.ToTable(true);
				myData.AcceptChanges();
				myData.Columns.Add("product_item_id", typeof(int));
				myData.Columns.Add("shop_id", typeof(int));
				myData.Columns.Add("Item_name", typeof(string));
				myData = (from DataRow row in myData.Rows
					where !row.ItemArray.All([SpecialName] (object obj) => obj is DBNull)
					select row).CopyToDataTable();
				myData.AcceptChanges();
				sqlConnection.Open();
				StringBuilder stringBuilder = new StringBuilder();
				string text2 = "";
				foreach (DataRow row in myData.Rows)
				{
					if (!Convert.IsDBNull(RuntimeHelpers.GetObjectValue(row[1])))
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: false) == 0)
						{
							text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("'", row[1]), "'"));
						}
						else if (!text2.Contains(Conversions.ToString(row[1])))
						{
							text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + ",'", row[1]), "'"));
						}
					}
				}
				stringBuilder = new StringBuilder();
				stringBuilder.Append("Select shop_id,shop_code from tblDefShops where Shop_code in (" + text2 + ") ");
				DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
				bool flag = false;
				string path = Application.StartupPath + "\\InvalidProductsAndShops.txt";
				if (File.Exists(path))
				{
					File.WriteAllText(path, "");
				}
				bool flag2 = true;
				DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				try
				{
					dataTable2.PrimaryKey = new DataColumn[1] { dataTable2.Columns["Product Code"] };
				}
				catch (Exception ex2)
				{
					ProjectData.SetProjectError(ex2);
					Exception ex3 = ex2;
					flag2 = false;
					ProjectData.ClearProjectError();
				}
				foreach (DataRow row2 in myData.Rows)
				{
					if (Convert.IsDBNull(RuntimeHelpers.GetObjectValue(row2[0])) | Convert.IsDBNull(RuntimeHelpers.GetObjectValue(row2[1])))
					{
						continue;
					}
					DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("shop_code= '", row2[1]), "'")));
					if (array.Length > 0)
					{
						row2["shop_id"] = RuntimeHelpers.GetObjectValue(array[0]["shop_id"]);
						stringBuilder = new StringBuilder();
						object objectValue = RuntimeHelpers.GetObjectValue(row2[0]);
						if (flag2)
						{
							DataRow dataRow3 = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(objectValue));
							if (dataRow3 != null)
							{
								row2["product_item_id"] = RuntimeHelpers.GetObjectValue(dataRow3["Product Item ID"]);
								row2["Item_name"] = RuntimeHelpers.GetObjectValue(dataRow3["Product Name"]);
							}
							else
							{
								ProductsNotFound(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Invalid Product Code '", objectValue), "'")));
								flag = true;
							}
						}
						else
						{
							DataRow[] array2 = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product Code] = '", objectValue), "'")));
							if (array2.Length > 0)
							{
								row2["product_item_id"] = RuntimeHelpers.GetObjectValue(array2[0]["Product Item ID"]);
								row2["Item_name"] = RuntimeHelpers.GetObjectValue(array2[0]["Product Name"]);
							}
							else
							{
								ProductsNotFound(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Invalid Product Code '", objectValue), "'")));
								flag = true;
							}
						}
						int num2 = 2;
						num2 = 2;
						int num3;
						int num4;
						do
						{
							if (Convert.IsDBNull(RuntimeHelpers.GetObjectValue(row2[num2])))
							{
								row2[num2] = 0;
							}
							num2++;
							num3 = num2;
							num4 = 5;
						}
						while (num3 <= num4);
					}
					else
					{
						ProductsNotFound(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Invalid Shop Code '", row2[1]), "'")));
						flag = true;
					}
				}
				myData = myData.Select("shop_id <> 0 and  product_item_id <> 0").CopyToDataTable();
				myData.Columns[2].ColumnName = "min_level";
				myData.Columns[3].ColumnName = "opt_level";
				myData.Columns[4].ColumnName = "max_level";
				myData.Columns[5].ColumnName = "ReOrder_Point";
				myData.AcceptChanges();
				object instance = (from row in myData.AsEnumerable()
					group row by new
					{
						ProductId = row.Field<int>("product_item_id"),
						ShopId = row.Field<int>("shop_id")
					} into @group
					select @group.First()).CopyToDataTable();
				myData = (DataTable)NewLateBinding.LateGet(instance, null, "Copy", new object[0], null, null, null);
				if (myData.Rows.Count <= 0 || !new ProductInventoryLevelAndBlockDAL().Save(myData))
				{
					return;
				}
				if (ModUtlVariables.gblnShowAfterUpdateMessages)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterSaving"));
				}
				if (flag)
				{
					string startupPath = Application.StartupPath;
					if (File.Exists(path))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Inventory levels of some products are not saved. Kindly see the 'InvalidProductsAndShops.txt' file at  " + startupPath);
					}
				}
				grdAllRecords.DataSource = null;
				grdAllRecords.DataSource = myData;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings("Loaded from Excel");
				TabCategoryWiseSalesReport.SelectTab(TabPgResult);
			}
			catch (Exception ex4)
			{
				ProjectData.SetProjectError(ex4);
				Exception ex5 = ex4;
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar(this);
				oleDbConnection.Close();
				sqlConnection.Close();
			}
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Following is the sequence of columns for loader file");
		stringBuilder.AppendLine("");
		stringBuilder.AppendLine("1.Product Code   2.Shop Code   3.Min   4.Opt   5.Max   6.ReOrder  ");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 150), 175);
		Help.ShowPopup(button, caption, location);
	}
}
