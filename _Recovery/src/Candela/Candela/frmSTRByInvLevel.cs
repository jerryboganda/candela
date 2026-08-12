using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1TrueDBGrid;
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSTRByInvLevel : Form, IGeneral
{
	public enum GridCols
	{
		Product_Item_ID,
		Product_Code,
		Product_Name,
		Size,
		Color,
		shop_ID,
		Shop,
		Shop_Code,
		First,
		Second,
		Third
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabSTRInvLevel")]
	private TabControl _TabSTRInvLevel;

	[AccessedThroughProperty("TabPgSelection")]
	private TabPage _TabPgSelection;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cboSourceShopInvLevel")]
	private ComboBox _cboSourceShopInvLevel;

	[AccessedThroughProperty("UiCtrlProductCode")]
	private uiCtrlProductCode _UiCtrlProductCode;

	[AccessedThroughProperty("lstLineItems")]
	private uiListControl _lstLineItems;

	[AccessedThroughProperty("cboSourceShop")]
	private ComboBox _cboSourceShop;

	[AccessedThroughProperty("lblPayment")]
	private Label _lblPayment;

	[AccessedThroughProperty("lstCodes")]
	private uiListControl _lstCodes;

	[AccessedThroughProperty("lstDestinationShops")]
	private uiListControl _lstDestinationShops;

	[AccessedThroughProperty("lstCombinitions")]
	private uiListControl _lstCombinitions;

	[AccessedThroughProperty("grpProductCode")]
	private GroupBox _grpProductCode;

	[AccessedThroughProperty("lstSizes")]
	private uiListControl _lstSizes;

	[AccessedThroughProperty("TabPgInvLevel")]
	private TabPage _TabPgInvLevel;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnStep")]
	private Button _btnStep;

	[AccessedThroughProperty("chkIncludeSourceQty")]
	private CheckBox _chkIncludeSourceQty;

	[AccessedThroughProperty("chkAtLeastOne")]
	private CheckBox _chkAtLeastOne;

	[AccessedThroughProperty("grd")]
	private C1TrueDBGrid _grd;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cboShopPriority")]
	private ComboBox _cboShopPriority;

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

	[AccessedThroughProperty("btnSetInvLevel")]
	private Button _btnSetInvLevel;

	[AccessedThroughProperty("btnInvLevelByShop")]
	private Button _btnInvLevelByShop;

	[AccessedThroughProperty("btnInvLevel")]
	private Button _btnInvLevel;

	[AccessedThroughProperty("grpInvLevel")]
	private GroupBox _grpInvLevel;

	[AccessedThroughProperty("optOpt_First")]
	private RadioButton _optOpt_First;

	[AccessedThroughProperty("optMin_First")]
	private RadioButton _optMin_First;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("optClear_Third")]
	private RadioButton _optClear_Third;

	[AccessedThroughProperty("optMax_Third")]
	private RadioButton _optMax_Third;

	[AccessedThroughProperty("optOpt_Third")]
	private RadioButton _optOpt_Third;

	[AccessedThroughProperty("optMin_Third")]
	private RadioButton _optMin_Third;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("optClear_Second")]
	private RadioButton _optClear_Second;

	[AccessedThroughProperty("optMax_Second")]
	private RadioButton _optMax_Second;

	[AccessedThroughProperty("optOpt_Second")]
	private RadioButton _optOpt_Second;

	[AccessedThroughProperty("optMin_Second")]
	private RadioButton _optMin_Second;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("optClear_First")]
	private RadioButton _optClear_First;

	[AccessedThroughProperty("optMax_First")]
	private RadioButton _optMax_First;

	[AccessedThroughProperty("btnCancelInvLevel")]
	private Button _btnCancelInvLevel;

	[AccessedThroughProperty("btnApply")]
	private Button _btnApply;

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("chkShowPrdDetail")]
	private CheckBox _chkShowPrdDetail;

	[AccessedThroughProperty("grpInvLevelByShop")]
	private GroupBox _grpInvLevelByShop;

	[AccessedThroughProperty("btnCancelShop")]
	private Button _btnCancelShop;

	[AccessedThroughProperty("btnApplyShop")]
	private Button _btnApplyShop;

	[AccessedThroughProperty("grdShopInv")]
	private C1TrueDBGrid _grdShopInv;

	[AccessedThroughProperty("chkEnforce")]
	private CheckBox _chkEnforce;

	private DataTable dtShop;

	private DataTable dtProductHelp;

	private STROneToOne objModel;

	private DataTable dtSourceShop;

	private NameValueCollection mobjControlList;

	internal virtual TabControl TabSTRInvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSTRInvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSTRInvLevel = value;
		}
	}

	internal virtual TabPage TabPgSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSelection = value;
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

	internal virtual ComboBox cboSourceShopInvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSourceShopInvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboSourceShopInvLevel_SelectedIndexChanged;
			if (_cboSourceShopInvLevel != null)
			{
				_cboSourceShopInvLevel.SelectedIndexChanged -= value2;
			}
			_cboSourceShopInvLevel = value;
			if (_cboSourceShopInvLevel != null)
			{
				_cboSourceShopInvLevel.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual uiCtrlProductCode UiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode_GetProduct;
			if (_UiCtrlProductCode != null)
			{
				_UiCtrlProductCode.GetProduct -= obj;
			}
			_UiCtrlProductCode = value;
			if (_UiCtrlProductCode != null)
			{
				_UiCtrlProductCode.GetProduct += obj;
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

	internal virtual ComboBox cboSourceShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSourceShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboDestinationShop_DropDownClosed;
			KeyEventHandler value3 = cboSourceShop_KeyUp;
			if (_cboSourceShop != null)
			{
				_cboSourceShop.DropDownClosed -= value2;
				_cboSourceShop.KeyUp -= value3;
			}
			_cboSourceShop = value;
			if (_cboSourceShop != null)
			{
				_cboSourceShop.DropDownClosed += value2;
				_cboSourceShop.KeyUp += value3;
			}
		}
	}

	internal virtual Label lblPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPayment = value;
		}
	}

	internal virtual uiListControl lstCodes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.OnRefreshEventHandler obj = lstCodes_OnRefresh;
			uiListControl.MagnifireEventHandler obj2 = lstCodes_Magnifire;
			if (_lstCodes != null)
			{
				_lstCodes.OnRefresh -= obj;
				_lstCodes.Magnifire -= obj2;
			}
			_lstCodes = value;
			if (_lstCodes != null)
			{
				_lstCodes.OnRefresh += obj;
				_lstCodes.Magnifire += obj2;
			}
		}
	}

	internal virtual uiListControl lstDestinationShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDestinationShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDestinationShops = value;
		}
	}

	internal virtual uiListControl lstCombinitions
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCombinitions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstCombinitions = value;
		}
	}

	internal virtual GroupBox grpProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProductCode = value;
		}
	}

	internal virtual uiListControl lstSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSizes = value;
		}
	}

	internal virtual TabPage TabPgInvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgInvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgInvLevel = value;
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

	internal virtual Button btnStep
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnStep_Click;
			if (_btnStep != null)
			{
				_btnStep.Click -= value2;
			}
			_btnStep = value;
			if (_btnStep != null)
			{
				_btnStep.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkIncludeSourceQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIncludeSourceQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIncludeSourceQty = value;
		}
	}

	internal virtual CheckBox chkAtLeastOne
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAtLeastOne;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAtLeastOne = value;
		}
	}

	internal virtual C1TrueDBGrid grd
	{
		[DebuggerNonUserCode]
		get
		{
			return _grd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grd = value;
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

	internal virtual ComboBox cboShopPriority
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShopPriority;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboShopPriority_SelectedIndexChanged;
			if (_cboShopPriority != null)
			{
				_cboShopPriority.SelectedIndexChanged -= value2;
			}
			_cboShopPriority = value;
			if (_cboShopPriority != null)
			{
				_cboShopPriority.SelectedIndexChanged += value2;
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

	internal virtual Button btnSetInvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSetInvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSetInvLevel_Click;
			if (_btnSetInvLevel != null)
			{
				_btnSetInvLevel.Click -= value2;
			}
			_btnSetInvLevel = value;
			if (_btnSetInvLevel != null)
			{
				_btnSetInvLevel.Click += value2;
			}
		}
	}

	internal virtual Button btnInvLevelByShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInvLevelByShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInvLevelByShop_Click;
			if (_btnInvLevelByShop != null)
			{
				_btnInvLevelByShop.Click -= value2;
			}
			_btnInvLevelByShop = value;
			if (_btnInvLevelByShop != null)
			{
				_btnInvLevelByShop.Click += value2;
			}
		}
	}

	internal virtual Button btnInvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInvLevel_Click;
			if (_btnInvLevel != null)
			{
				_btnInvLevel.Click -= value2;
			}
			_btnInvLevel = value;
			if (_btnInvLevel != null)
			{
				_btnInvLevel.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpInvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpInvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpInvLevel = value;
		}
	}

	internal virtual RadioButton optOpt_First
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOpt_First;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optOpt_First = value;
		}
	}

	internal virtual RadioButton optMin_First
	{
		[DebuggerNonUserCode]
		get
		{
			return _optMin_First;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optMin_First = value;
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

	internal virtual RadioButton optClear_Third
	{
		[DebuggerNonUserCode]
		get
		{
			return _optClear_Third;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optClear_Third = value;
		}
	}

	internal virtual RadioButton optMax_Third
	{
		[DebuggerNonUserCode]
		get
		{
			return _optMax_Third;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optMax_Third = value;
		}
	}

	internal virtual RadioButton optOpt_Third
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOpt_Third;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optOpt_Third = value;
		}
	}

	internal virtual RadioButton optMin_Third
	{
		[DebuggerNonUserCode]
		get
		{
			return _optMin_Third;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optMin_Third = value;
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

	internal virtual RadioButton optClear_Second
	{
		[DebuggerNonUserCode]
		get
		{
			return _optClear_Second;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optClear_Second = value;
		}
	}

	internal virtual RadioButton optMax_Second
	{
		[DebuggerNonUserCode]
		get
		{
			return _optMax_Second;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optMax_Second = value;
		}
	}

	internal virtual RadioButton optOpt_Second
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOpt_Second;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optOpt_Second = value;
		}
	}

	internal virtual RadioButton optMin_Second
	{
		[DebuggerNonUserCode]
		get
		{
			return _optMin_Second;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optMin_Second = value;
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

	internal virtual RadioButton optClear_First
	{
		[DebuggerNonUserCode]
		get
		{
			return _optClear_First;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optClear_First = value;
		}
	}

	internal virtual RadioButton optMax_First
	{
		[DebuggerNonUserCode]
		get
		{
			return _optMax_First;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optMax_First = value;
		}
	}

	internal virtual Button btnCancelInvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelInvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelInvLevel_Click;
			if (_btnCancelInvLevel != null)
			{
				_btnCancelInvLevel.Click -= value2;
			}
			_btnCancelInvLevel = value;
			if (_btnCancelInvLevel != null)
			{
				_btnCancelInvLevel.Click += value2;
			}
		}
	}

	internal virtual Button btnApply
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnApply;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnApply_Click;
			if (_btnApply != null)
			{
				_btnApply.Click -= value2;
			}
			_btnApply = value;
			if (_btnApply != null)
			{
				_btnApply.Click += value2;
			}
		}
	}

	internal virtual Panel Panel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel5 = value;
		}
	}

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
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

	internal virtual CheckBox chkShowPrdDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowPrdDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowPrdDetail_CheckedChanged;
			if (_chkShowPrdDetail != null)
			{
				_chkShowPrdDetail.CheckedChanged -= value2;
			}
			_chkShowPrdDetail = value;
			if (_chkShowPrdDetail != null)
			{
				_chkShowPrdDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpInvLevelByShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpInvLevelByShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpInvLevelByShop = value;
		}
	}

	internal virtual Button btnCancelShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelShop_Click;
			if (_btnCancelShop != null)
			{
				_btnCancelShop.Click -= value2;
			}
			_btnCancelShop = value;
			if (_btnCancelShop != null)
			{
				_btnCancelShop.Click += value2;
			}
		}
	}

	internal virtual Button btnApplyShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnApplyShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnApplyShop_Click;
			if (_btnApplyShop != null)
			{
				_btnApplyShop.Click -= value2;
			}
			_btnApplyShop = value;
			if (_btnApplyShop != null)
			{
				_btnApplyShop.Click += value2;
			}
		}
	}

	internal virtual C1TrueDBGrid grdShopInv
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShopInv;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdShopInv = value;
		}
	}

	internal virtual CheckBox chkEnforce
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnforce;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkEnforce = value;
		}
	}

	public frmSTRByInvLevel()
	{
		base.Load += frmSTRByInvLevel_Load;
		base.Resize += frmSTRByInvLevel_Resize;
		base.Activated += frmSTRByInvLevel_Activated;
		base.FormClosing += frmSTRByInvLevel_FormClosing;
		base.KeyDown += frmSTRByInvLevel_KeyDown;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSTRByInvLevel));
		this.TabSTRInvLevel = new System.Windows.Forms.TabControl();
		this.TabPgSelection = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnSetInvLevel = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
		this.cboShopPriority = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cboSourceShopInvLevel = new System.Windows.Forms.ComboBox();
		this.UiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.lstLineItems = new Candela.uiListControl();
		this.cboSourceShop = new System.Windows.Forms.ComboBox();
		this.lblPayment = new System.Windows.Forms.Label();
		this.lstCodes = new Candela.uiListControl();
		this.lstDestinationShops = new Candela.uiListControl();
		this.lstCombinitions = new Candela.uiListControl();
		this.grpProductCode = new System.Windows.Forms.GroupBox();
		this.lstSizes = new Candela.uiListControl();
		this.TabPgInvLevel = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkEnforce = new System.Windows.Forms.CheckBox();
		this.grpInvLevelByShop = new System.Windows.Forms.GroupBox();
		this.btnCancelShop = new System.Windows.Forms.Button();
		this.btnApplyShop = new System.Windows.Forms.Button();
		this.grdShopInv = new C1.Win.C1TrueDBGrid.C1TrueDBGrid();
		this.chkShowPrdDetail = new System.Windows.Forms.CheckBox();
		this.chkAtLeastOne = new System.Windows.Forms.CheckBox();
		this.grpInvLevel = new System.Windows.Forms.GroupBox();
		this.Panel5 = new System.Windows.Forms.Panel();
		this.optMin_First = new System.Windows.Forms.RadioButton();
		this.optOpt_First = new System.Windows.Forms.RadioButton();
		this.optMax_First = new System.Windows.Forms.RadioButton();
		this.optClear_First = new System.Windows.Forms.RadioButton();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.optMin_Second = new System.Windows.Forms.RadioButton();
		this.optOpt_Second = new System.Windows.Forms.RadioButton();
		this.optMax_Second = new System.Windows.Forms.RadioButton();
		this.optClear_Second = new System.Windows.Forms.RadioButton();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.optOpt_Third = new System.Windows.Forms.RadioButton();
		this.optMin_Third = new System.Windows.Forms.RadioButton();
		this.optMax_Third = new System.Windows.Forms.RadioButton();
		this.optClear_Third = new System.Windows.Forms.RadioButton();
		this.btnCancelInvLevel = new System.Windows.Forms.Button();
		this.btnApply = new System.Windows.Forms.Button();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnInvLevelByShop = new System.Windows.Forms.Button();
		this.btnInvLevel = new System.Windows.Forms.Button();
		this.grd = new C1.Win.C1TrueDBGrid.C1TrueDBGrid();
		this.chkIncludeSourceQty = new System.Windows.Forms.CheckBox();
		this.btnStep = new System.Windows.Forms.Button();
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
		this.TabSTRInvLevel.SuspendLayout();
		this.TabPgSelection.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.TabPgInvLevel.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpInvLevelByShop.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShopInv).BeginInit();
		this.grpInvLevel.SuspendLayout();
		this.Panel5.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.Panel3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grd).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabSTRInvLevel.Controls.Add(this.TabPgSelection);
		this.TabSTRInvLevel.Controls.Add(this.TabPgInvLevel);
		System.Windows.Forms.TabControl tabSTRInvLevel = this.TabSTRInvLevel;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabSTRInvLevel.Location = location;
		System.Windows.Forms.TabControl tabSTRInvLevel2 = this.TabSTRInvLevel;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSTRInvLevel2.Margin = margin;
		this.TabSTRInvLevel.Name = "TabSTRInvLevel";
		System.Windows.Forms.TabControl tabSTRInvLevel3 = this.TabSTRInvLevel;
		location = new System.Drawing.Point(0, 0);
		tabSTRInvLevel3.Padding = location;
		this.TabSTRInvLevel.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSTRInvLevel4 = this.TabSTRInvLevel;
		System.Drawing.Size size = new System.Drawing.Size(1028, 557);
		tabSTRInvLevel4.Size = size;
		this.TabSTRInvLevel.TabIndex = 3;
		this.TabPgSelection.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSelection = this.TabPgSelection;
		location = new System.Drawing.Point(4, 22);
		tabPgSelection.Location = location;
		System.Windows.Forms.TabPage tabPgSelection2 = this.TabPgSelection;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSelection2.Margin = margin;
		this.TabPgSelection.Name = "TabPgSelection";
		this.TabPgSelection.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.TabPage tabPgSelection3 = this.TabPgSelection;
		size = new System.Drawing.Size(1020, 531);
		tabPgSelection3.Size = size;
		this.TabPgSelection.TabIndex = 0;
		this.TabPgSelection.Text = "STR by Shop Inventory Level";
		this.TabPgSelection.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.btnSetInvLevel);
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(997, 527);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 34;
		this.GroupBox1.TabStop = false;
		this.btnSetInvLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnSetInvLevel;
		location = new System.Drawing.Point(780, 502);
		button.Location = location;
		this.btnSetInvLevel.Name = "btnSetInvLevel";
		System.Windows.Forms.Button button2 = this.btnSetInvLevel;
		size = new System.Drawing.Size(211, 23);
		button2.Size = size;
		this.btnSetInvLevel.TabIndex = 9;
		this.btnSetInvLevel.Text = "Set Inventory Level  >>>";
		this.btnSetInvLevel.UseVisualStyleBackColor = true;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.Label2);
		this.Panel2.Controls.Add(this.cboShopPriority);
		this.Panel2.Controls.Add(this.Label1);
		this.Panel2.Controls.Add(this.cboSourceShopInvLevel);
		this.Panel2.Controls.Add(this.UiCtrlProductCode);
		this.Panel2.Controls.Add(this.lstLineItems);
		this.Panel2.Controls.Add(this.cboSourceShop);
		this.Panel2.Controls.Add(this.lblPayment);
		this.Panel2.Controls.Add(this.lstCodes);
		this.Panel2.Controls.Add(this.lstDestinationShops);
		this.Panel2.Controls.Add(this.lstCombinitions);
		this.Panel2.Controls.Add(this.grpProductCode);
		this.Panel2.Controls.Add(this.lstSizes);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(6, 10);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(985, 490);
		panel2.Size = size;
		this.Panel2.TabIndex = 0;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(13, 309);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(132, 15);
		label2.Size = size;
		this.Label2.TabIndex = 46;
		this.Label2.Text = "Shop Priority";
		this.cboShopPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboShopPriority.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboShopPriority;
		location = new System.Drawing.Point(202, 303);
		comboBox.Location = location;
		this.cboShopPriority.Name = "cboShopPriority";
		System.Windows.Forms.ComboBox comboBox2 = this.cboShopPriority;
		size = new System.Drawing.Size(149, 21);
		comboBox2.Size = size;
		this.cboShopPriority.TabIndex = 6;
		this.cboShopPriority.Tag = "IsRequired";
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(13, 344);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(168, 15);
		label4.Size = size;
		this.Label1.TabIndex = 44;
		this.Label1.Text = "Source Shop Inv. Level";
		this.cboSourceShopInvLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSourceShopInvLevel.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboSourceShopInvLevel;
		location = new System.Drawing.Point(202, 341);
		comboBox3.Location = location;
		this.cboSourceShopInvLevel.Name = "cboSourceShopInvLevel";
		System.Windows.Forms.ComboBox comboBox4 = this.cboSourceShopInvLevel;
		size = new System.Drawing.Size(149, 21);
		comboBox4.Size = size;
		this.cboSourceShopInvLevel.TabIndex = 7;
		this.cboSourceShopInvLevel.Tag = "IsRequired";
		this.UiCtrlProductCode.AllowHold = false;
		this.UiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode.ApplyLineItemFilter = false;
		this.UiCtrlProductCode.BarcodeType = "";
		this.UiCtrlProductCode.batchNo = "";
		this.UiCtrlProductCode.ClearAfterSelection = true;
		this.UiCtrlProductCode.CombinitionCode = "";
		this.UiCtrlProductCode.CombinitionID = 0;
		this.UiCtrlProductCode.CombinitionName = "";
		this.UiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode.ConFactor = 0.0;
		this.UiCtrlProductCode.CostPrice = 0.0;
		this.UiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode.EditMask = "";
		this.UiCtrlProductCode.FilterByLineItemCombo = null;
		this.UiCtrlProductCode.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode.IsNestedBarcode = false;
		this.UiCtrlProductCode.IsNewRecord = false;
		this.UiCtrlProductCode.IsOneLoadLineItem = false;
		this.UiCtrlProductCode.IsWeightedBarcode = false;
		this.UiCtrlProductCode.KeepFocus = true;
		this.UiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.LastSelectedLineItem = null;
		this.UiCtrlProductCode.LineItemID = 0;
		this.UiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.UiCtrlProductCode;
		location = new System.Drawing.Point(462, 21);
		obj.Location = location;
		this.UiCtrlProductCode.Name = "UiCtrlProductCode";
		this.UiCtrlProductCode.NestedBarcodeID = 0L;
		this.UiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode.NewMode = false;
		this.UiCtrlProductCode.Price = 0.0;
		this.UiCtrlProductCode.ProdControl = null;
		this.UiCtrlProductCode.ProductCode = "";
		this.UiCtrlProductCode.ProductCombinitionID = 0;
		this.UiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.ProductID = 0;
		this.UiCtrlProductCode.ProductItemID = 0;
		this.UiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.UiCtrlProductCode;
		size = new System.Drawing.Size(201, 20);
		obj2.Size = size;
		this.UiCtrlProductCode.SizeCode = "";
		this.UiCtrlProductCode.SizeID = 0;
		this.UiCtrlProductCode.SizeName = "";
		this.UiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.Stock = 0.0;
		this.UiCtrlProductCode.SupplierID = "";
		this.UiCtrlProductCode.TabIndex = 2;
		this.UiCtrlProductCode.Tag = "";
		this.UiCtrlProductCode.UsingForSessions = false;
		this.UiCtrlProductCode.VAT = 0.0;
		this.UiCtrlProductCode.VatType = "";
		this.UiCtrlProductCode.VatValue = 0.0;
		this.UiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.lstLineItems.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItems.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItems.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItems.disableWhenChecked = false;
		this.lstLineItems.HeadingLabelName = "lblCodes";
		this.lstLineItems.HeadingText = "Line Item";
		Candela.uiListControl obj3 = this.lstLineItems;
		location = new System.Drawing.Point(3, 8);
		obj3.Location = location;
		this.lstLineItems.Name = "lstLineItems";
		this.lstLineItems.ShopOwnerID = null;
		this.lstLineItems.ShowAddNewButton = false;
		this.lstLineItems.ShowFilterButton = true;
		this.lstLineItems.ShowInverse = true;
		this.lstLineItems.ShowMagnifierButton = false;
		this.lstLineItems.ShowNoCheck = false;
		this.lstLineItems.ShowResetAllButton = false;
		this.lstLineItems.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstLineItems;
		size = new System.Drawing.Size(182, 243);
		obj4.Size = size;
		this.lstLineItems.TabIndex = 0;
		this.lstLineItems.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.cboSourceShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSourceShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboSourceShop;
		location = new System.Drawing.Point(202, 272);
		comboBox5.Location = location;
		this.cboSourceShop.Name = "cboSourceShop";
		System.Windows.Forms.ComboBox comboBox6 = this.cboSourceShop;
		size = new System.Drawing.Size(149, 21);
		comboBox6.Size = size;
		this.cboSourceShop.TabIndex = 5;
		this.cboSourceShop.Tag = "IsRequired";
		this.lblPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblPayment;
		location = new System.Drawing.Point(13, 275);
		label5.Location = location;
		this.lblPayment.Name = "lblPayment";
		System.Windows.Forms.Label label6 = this.lblPayment;
		size = new System.Drawing.Size(132, 15);
		label6.Size = size;
		this.lblPayment.TabIndex = 21;
		this.lblPayment.Text = "Source Shop";
		this.lstCodes.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCodes.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCodes.BackColor = System.Drawing.Color.Transparent;
		this.lstCodes.disableWhenChecked = false;
		this.lstCodes.HeadingLabelName = "lblCodes";
		this.lstCodes.HeadingText = "Codes";
		Candela.uiListControl obj5 = this.lstCodes;
		location = new System.Drawing.Point(242, 3);
		obj5.Location = location;
		this.lstCodes.Name = "lstCodes";
		this.lstCodes.ShopOwnerID = null;
		this.lstCodes.ShowAddNewButton = false;
		this.lstCodes.ShowFilterButton = true;
		this.lstCodes.ShowInverse = true;
		this.lstCodes.ShowMagnifierButton = true;
		this.lstCodes.ShowNoCheck = false;
		this.lstCodes.ShowResetAllButton = true;
		this.lstCodes.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstCodes;
		size = new System.Drawing.Size(182, 263);
		obj6.Size = size;
		this.lstCodes.TabIndex = 1;
		this.lstCodes.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstDestinationShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDestinationShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDestinationShops.BackColor = System.Drawing.Color.Transparent;
		this.lstDestinationShops.disableWhenChecked = false;
		this.lstDestinationShops.HeadingLabelName = "lblShops";
		this.lstDestinationShops.HeadingText = "Destination Shops";
		Candela.uiListControl obj7 = this.lstDestinationShops;
		location = new System.Drawing.Point(462, 257);
		obj7.Location = location;
		this.lstDestinationShops.Name = "lstDestinationShops";
		this.lstDestinationShops.ShopOwnerID = null;
		this.lstDestinationShops.ShowAddNewButton = false;
		this.lstDestinationShops.ShowFilterButton = true;
		this.lstDestinationShops.ShowInverse = true;
		this.lstDestinationShops.ShowMagnifierButton = false;
		this.lstDestinationShops.ShowNoCheck = false;
		this.lstDestinationShops.ShowResetAllButton = false;
		this.lstDestinationShops.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstDestinationShops;
		size = new System.Drawing.Size(214, 221);
		obj8.Size = size;
		this.lstDestinationShops.TabIndex = 8;
		this.lstDestinationShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCombinitions.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCombinitions.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCombinitions.BackColor = System.Drawing.Color.Transparent;
		this.lstCombinitions.disableWhenChecked = false;
		this.lstCombinitions.HeadingLabelName = "lblCombinations";
		this.lstCombinitions.HeadingText = "Combinations";
		Candela.uiListControl obj9 = this.lstCombinitions;
		location = new System.Drawing.Point(690, 8);
		obj9.Location = location;
		this.lstCombinitions.Name = "lstCombinitions";
		this.lstCombinitions.ShopOwnerID = null;
		this.lstCombinitions.ShowAddNewButton = false;
		this.lstCombinitions.ShowFilterButton = true;
		this.lstCombinitions.ShowInverse = true;
		this.lstCombinitions.ShowMagnifierButton = false;
		this.lstCombinitions.ShowNoCheck = false;
		this.lstCombinitions.ShowResetAllButton = false;
		this.lstCombinitions.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstCombinitions;
		size = new System.Drawing.Size(193, 249);
		obj10.Size = size;
		this.lstCombinitions.TabIndex = 4;
		this.lstCombinitions.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.grpProductCode.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpProductCode;
		location = new System.Drawing.Point(453, 8);
		groupBox3.Location = location;
		this.grpProductCode.Name = "grpProductCode";
		System.Windows.Forms.GroupBox groupBox4 = this.grpProductCode;
		size = new System.Drawing.Size(214, 39);
		groupBox4.Size = size;
		this.grpProductCode.TabIndex = 3;
		this.grpProductCode.TabStop = false;
		this.grpProductCode.Text = "Select Product";
		this.lstSizes.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSizes.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSizes.BackColor = System.Drawing.Color.Transparent;
		this.lstSizes.disableWhenChecked = false;
		this.lstSizes.HeadingLabelName = "lblSizes";
		this.lstSizes.HeadingText = "Sizes";
		Candela.uiListControl obj11 = this.lstSizes;
		location = new System.Drawing.Point(462, 47);
		obj11.Location = location;
		this.lstSizes.Name = "lstSizes";
		this.lstSizes.ShopOwnerID = null;
		this.lstSizes.ShowAddNewButton = false;
		this.lstSizes.ShowFilterButton = true;
		this.lstSizes.ShowInverse = true;
		this.lstSizes.ShowMagnifierButton = false;
		this.lstSizes.ShowNoCheck = false;
		this.lstSizes.ShowResetAllButton = false;
		this.lstSizes.ShowSelectall = true;
		Candela.uiListControl obj12 = this.lstSizes;
		size = new System.Drawing.Size(205, 204);
		obj12.Size = size;
		this.lstSizes.TabIndex = 3;
		this.lstSizes.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.TabPgInvLevel.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgInvLevel = this.TabPgInvLevel;
		location = new System.Drawing.Point(4, 22);
		tabPgInvLevel.Location = location;
		this.TabPgInvLevel.Name = "TabPgInvLevel";
		System.Windows.Forms.TabPage tabPgInvLevel2 = this.TabPgInvLevel;
		size = new System.Drawing.Size(1020, 531);
		tabPgInvLevel2.Size = size;
		this.TabPgInvLevel.TabIndex = 1;
		this.TabPgInvLevel.Text = "Inventory Level Selection";
		this.TabPgInvLevel.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.chkEnforce);
		this.GroupBox2.Controls.Add(this.grpInvLevelByShop);
		this.GroupBox2.Controls.Add(this.chkShowPrdDetail);
		this.GroupBox2.Controls.Add(this.chkAtLeastOne);
		this.GroupBox2.Controls.Add(this.grpInvLevel);
		this.GroupBox2.Controls.Add(this.btnInvLevelByShop);
		this.GroupBox2.Controls.Add(this.btnInvLevel);
		this.GroupBox2.Controls.Add(this.grd);
		this.GroupBox2.Controls.Add(this.chkIncludeSourceQty);
		this.GroupBox2.Controls.Add(this.btnStep);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(5, 3);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 529);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.chkEnforce.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkEnforce;
		location = new System.Drawing.Point(353, 13);
		checkBox.Location = location;
		this.chkEnforce.Name = "chkEnforce";
		System.Windows.Forms.CheckBox checkBox2 = this.chkEnforce;
		size = new System.Drawing.Size(239, 24);
		checkBox2.Size = size;
		this.chkEnforce.TabIndex = 45;
		this.chkEnforce.Text = "Enforce Re-Order Point";
		this.chkEnforce.UseVisualStyleBackColor = true;
		this.grpInvLevelByShop.Controls.Add(this.btnCancelShop);
		this.grpInvLevelByShop.Controls.Add(this.btnApplyShop);
		this.grpInvLevelByShop.Controls.Add(this.grdShopInv);
		System.Windows.Forms.GroupBox groupBox7 = this.grpInvLevelByShop;
		location = new System.Drawing.Point(558, 58);
		groupBox7.Location = location;
		this.grpInvLevelByShop.Name = "grpInvLevelByShop";
		System.Windows.Forms.GroupBox groupBox8 = this.grpInvLevelByShop;
		size = new System.Drawing.Size(344, 409);
		groupBox8.Size = size;
		this.grpInvLevelByShop.TabIndex = 44;
		this.grpInvLevelByShop.TabStop = false;
		this.grpInvLevelByShop.Text = "Direct Setting of Inventory Levels by Shop";
		this.grpInvLevelByShop.Visible = false;
		System.Windows.Forms.Button button3 = this.btnCancelShop;
		location = new System.Drawing.Point(253, 380);
		button3.Location = location;
		this.btnCancelShop.Name = "btnCancelShop";
		System.Windows.Forms.Button button4 = this.btnCancelShop;
		size = new System.Drawing.Size(79, 23);
		button4.Size = size;
		this.btnCancelShop.TabIndex = 43;
		this.btnCancelShop.Text = "Cancel";
		this.btnCancelShop.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnApplyShop;
		location = new System.Drawing.Point(18, 380);
		button5.Location = location;
		this.btnApplyShop.Name = "btnApplyShop";
		System.Windows.Forms.Button button6 = this.btnApplyShop;
		size = new System.Drawing.Size(79, 23);
		button6.Size = size;
		this.btnApplyShop.TabIndex = 42;
		this.btnApplyShop.Text = "Apply";
		this.btnApplyShop.UseVisualStyleBackColor = true;
		this.grdShopInv.GroupByCaption = "Drag a column header here to group by that column";
		this.grdShopInv.Images.Add((System.Drawing.Image)resources.GetObject("grdShopInv.Images"));
		C1.Win.C1TrueDBGrid.C1TrueDBGrid c1TrueDBGrid = this.grdShopInv;
		location = new System.Drawing.Point(18, 19);
		c1TrueDBGrid.Location = location;
		this.grdShopInv.Name = "grdShopInv";
		C1.Win.C1TrueDBGrid.PrintPreviewWinSettings previewInfo = this.grdShopInv.PreviewInfo;
		location = new System.Drawing.Point(0, 0);
		previewInfo.Location = location;
		C1.Win.C1TrueDBGrid.PrintPreviewWinSettings previewInfo2 = this.grdShopInv.PreviewInfo;
		size = new System.Drawing.Size(0, 0);
		previewInfo2.Size = size;
		this.grdShopInv.PreviewInfo.ZoomFactor = 75.0;
		this.grdShopInv.PrintInfo.PageSettings = (System.Drawing.Printing.PageSettings)resources.GetObject("grdShopInv.PrintInfo.PageSettings");
		C1.Win.C1TrueDBGrid.C1TrueDBGrid c1TrueDBGrid2 = this.grdShopInv;
		size = new System.Drawing.Size(314, 355);
		c1TrueDBGrid2.Size = size;
		this.grdShopInv.TabIndex = 40;
		this.grdShopInv.Text = "C1TrueDBGrid1";
		this.grdShopInv.PropBag = resources.GetString("grdShopInv.PropBag");
		this.chkShowPrdDetail.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkShowPrdDetail;
		location = new System.Drawing.Point(5, 13);
		checkBox3.Location = location;
		this.chkShowPrdDetail.Name = "chkShowPrdDetail";
		System.Windows.Forms.CheckBox checkBox4 = this.chkShowPrdDetail;
		size = new System.Drawing.Size(140, 24);
		checkBox4.Size = size;
		this.chkShowPrdDetail.TabIndex = 10;
		this.chkShowPrdDetail.Text = "Show Product Detail";
		this.chkShowPrdDetail.UseVisualStyleBackColor = true;
		this.chkAtLeastOne.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkAtLeastOne;
		location = new System.Drawing.Point(675, 13);
		checkBox5.Location = location;
		this.chkAtLeastOne.Name = "chkAtLeastOne";
		System.Windows.Forms.CheckBox checkBox6 = this.chkAtLeastOne;
		size = new System.Drawing.Size(239, 24);
		checkBox6.Size = size;
		this.chkAtLeastOne.TabIndex = 10;
		this.chkAtLeastOne.Text = "Atleast One for Each Shop";
		this.chkAtLeastOne.UseVisualStyleBackColor = true;
		this.grpInvLevel.Controls.Add(this.Panel5);
		this.grpInvLevel.Controls.Add(this.Panel4);
		this.grpInvLevel.Controls.Add(this.Panel3);
		this.grpInvLevel.Controls.Add(this.btnCancelInvLevel);
		this.grpInvLevel.Controls.Add(this.btnApply);
		this.grpInvLevel.Controls.Add(this.Label5);
		this.grpInvLevel.Controls.Add(this.Label4);
		this.grpInvLevel.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox9 = this.grpInvLevel;
		location = new System.Drawing.Point(86, 125);
		groupBox9.Location = location;
		this.grpInvLevel.Name = "grpInvLevel";
		System.Windows.Forms.GroupBox groupBox10 = this.grpInvLevel;
		size = new System.Drawing.Size(368, 197);
		groupBox10.Size = size;
		this.grpInvLevel.TabIndex = 42;
		this.grpInvLevel.TabStop = false;
		this.grpInvLevel.Text = "Direct Setting of Inventory Levels";
		this.grpInvLevel.Visible = false;
		this.Panel5.Controls.Add(this.optMin_First);
		this.Panel5.Controls.Add(this.optOpt_First);
		this.Panel5.Controls.Add(this.optMax_First);
		this.Panel5.Controls.Add(this.optClear_First);
		System.Windows.Forms.Panel panel3 = this.Panel5;
		location = new System.Drawing.Point(26, 32);
		panel3.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel4 = this.Panel5;
		size = new System.Drawing.Size(308, 25);
		panel4.Size = size;
		this.Panel5.TabIndex = 45;
		this.optMin_First.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optMin_First;
		location = new System.Drawing.Point(15, 3);
		radioButton.Location = location;
		this.optMin_First.Name = "optMin_First";
		System.Windows.Forms.RadioButton radioButton2 = this.optMin_First;
		size = new System.Drawing.Size(42, 17);
		radioButton2.Size = size;
		this.optMin_First.TabIndex = 1;
		this.optMin_First.TabStop = true;
		this.optMin_First.Text = "Min";
		this.optMin_First.UseVisualStyleBackColor = true;
		this.optOpt_First.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optOpt_First;
		location = new System.Drawing.Point(110, 3);
		radioButton3.Location = location;
		this.optOpt_First.Name = "optOpt_First";
		System.Windows.Forms.RadioButton radioButton4 = this.optOpt_First;
		size = new System.Drawing.Size(42, 17);
		radioButton4.Size = size;
		this.optOpt_First.TabIndex = 2;
		this.optOpt_First.TabStop = true;
		this.optOpt_First.Text = "Opt";
		this.optOpt_First.UseVisualStyleBackColor = true;
		this.optMax_First.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optMax_First;
		location = new System.Drawing.Point(187, 3);
		radioButton5.Location = location;
		this.optMax_First.Name = "optMax_First";
		System.Windows.Forms.RadioButton radioButton6 = this.optMax_First;
		size = new System.Drawing.Size(45, 17);
		radioButton6.Size = size;
		this.optMax_First.TabIndex = 3;
		this.optMax_First.TabStop = true;
		this.optMax_First.Text = "Max";
		this.optMax_First.UseVisualStyleBackColor = true;
		this.optClear_First.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optClear_First;
		location = new System.Drawing.Point(251, 3);
		radioButton7.Location = location;
		this.optClear_First.Name = "optClear_First";
		System.Windows.Forms.RadioButton radioButton8 = this.optClear_First;
		size = new System.Drawing.Size(49, 17);
		radioButton8.Size = size;
		this.optClear_First.TabIndex = 4;
		this.optClear_First.TabStop = true;
		this.optClear_First.Text = "Clear";
		this.optClear_First.UseVisualStyleBackColor = true;
		this.Panel4.Controls.Add(this.optMin_Second);
		this.Panel4.Controls.Add(this.optOpt_Second);
		this.Panel4.Controls.Add(this.optMax_Second);
		this.Panel4.Controls.Add(this.optClear_Second);
		System.Windows.Forms.Panel panel5 = this.Panel4;
		location = new System.Drawing.Point(26, 79);
		panel5.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel6 = this.Panel4;
		size = new System.Drawing.Size(308, 23);
		panel6.Size = size;
		this.Panel4.TabIndex = 44;
		this.optMin_Second.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optMin_Second;
		location = new System.Drawing.Point(15, 3);
		radioButton9.Location = location;
		this.optMin_Second.Name = "optMin_Second";
		System.Windows.Forms.RadioButton radioButton10 = this.optMin_Second;
		size = new System.Drawing.Size(42, 17);
		radioButton10.Size = size;
		this.optMin_Second.TabIndex = 6;
		this.optMin_Second.TabStop = true;
		this.optMin_Second.Text = "Min";
		this.optMin_Second.UseVisualStyleBackColor = true;
		this.optOpt_Second.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optOpt_Second;
		location = new System.Drawing.Point(110, 3);
		radioButton11.Location = location;
		this.optOpt_Second.Name = "optOpt_Second";
		System.Windows.Forms.RadioButton radioButton12 = this.optOpt_Second;
		size = new System.Drawing.Size(42, 17);
		radioButton12.Size = size;
		this.optOpt_Second.TabIndex = 7;
		this.optOpt_Second.TabStop = true;
		this.optOpt_Second.Text = "Opt";
		this.optOpt_Second.UseVisualStyleBackColor = true;
		this.optMax_Second.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.optMax_Second;
		location = new System.Drawing.Point(187, 3);
		radioButton13.Location = location;
		this.optMax_Second.Name = "optMax_Second";
		System.Windows.Forms.RadioButton radioButton14 = this.optMax_Second;
		size = new System.Drawing.Size(45, 17);
		radioButton14.Size = size;
		this.optMax_Second.TabIndex = 8;
		this.optMax_Second.TabStop = true;
		this.optMax_Second.Text = "Max";
		this.optMax_Second.UseVisualStyleBackColor = true;
		this.optClear_Second.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton15 = this.optClear_Second;
		location = new System.Drawing.Point(251, 3);
		radioButton15.Location = location;
		this.optClear_Second.Name = "optClear_Second";
		System.Windows.Forms.RadioButton radioButton16 = this.optClear_Second;
		size = new System.Drawing.Size(49, 17);
		radioButton16.Size = size;
		this.optClear_Second.TabIndex = 9;
		this.optClear_Second.TabStop = true;
		this.optClear_Second.Text = "Clear";
		this.optClear_Second.UseVisualStyleBackColor = true;
		this.Panel3.Controls.Add(this.optOpt_Third);
		this.Panel3.Controls.Add(this.optMin_Third);
		this.Panel3.Controls.Add(this.optMax_Third);
		this.Panel3.Controls.Add(this.optClear_Third);
		System.Windows.Forms.Panel panel7 = this.Panel3;
		location = new System.Drawing.Point(26, 127);
		panel7.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel8 = this.Panel3;
		size = new System.Drawing.Size(308, 24);
		panel8.Size = size;
		this.Panel3.TabIndex = 43;
		this.optOpt_Third.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton17 = this.optOpt_Third;
		location = new System.Drawing.Point(110, 3);
		radioButton17.Location = location;
		this.optOpt_Third.Name = "optOpt_Third";
		System.Windows.Forms.RadioButton radioButton18 = this.optOpt_Third;
		size = new System.Drawing.Size(42, 17);
		radioButton18.Size = size;
		this.optOpt_Third.TabIndex = 12;
		this.optOpt_Third.TabStop = true;
		this.optOpt_Third.Text = "Opt";
		this.optOpt_Third.UseVisualStyleBackColor = true;
		this.optMin_Third.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton19 = this.optMin_Third;
		location = new System.Drawing.Point(15, 3);
		radioButton19.Location = location;
		this.optMin_Third.Name = "optMin_Third";
		System.Windows.Forms.RadioButton radioButton20 = this.optMin_Third;
		size = new System.Drawing.Size(42, 17);
		radioButton20.Size = size;
		this.optMin_Third.TabIndex = 11;
		this.optMin_Third.TabStop = true;
		this.optMin_Third.Text = "Min";
		this.optMin_Third.UseVisualStyleBackColor = true;
		this.optMax_Third.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton21 = this.optMax_Third;
		location = new System.Drawing.Point(187, 3);
		radioButton21.Location = location;
		this.optMax_Third.Name = "optMax_Third";
		System.Windows.Forms.RadioButton radioButton22 = this.optMax_Third;
		size = new System.Drawing.Size(45, 17);
		radioButton22.Size = size;
		this.optMax_Third.TabIndex = 13;
		this.optMax_Third.TabStop = true;
		this.optMax_Third.Text = "Max";
		this.optMax_Third.UseVisualStyleBackColor = true;
		this.optClear_Third.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton23 = this.optClear_Third;
		location = new System.Drawing.Point(251, 3);
		radioButton23.Location = location;
		this.optClear_Third.Name = "optClear_Third";
		System.Windows.Forms.RadioButton radioButton24 = this.optClear_Third;
		size = new System.Drawing.Size(49, 17);
		radioButton24.Size = size;
		this.optClear_Third.TabIndex = 14;
		this.optClear_Third.TabStop = true;
		this.optClear_Third.Text = "Clear";
		this.optClear_Third.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnCancelInvLevel;
		location = new System.Drawing.Point(247, 168);
		button7.Location = location;
		this.btnCancelInvLevel.Name = "btnCancelInvLevel";
		System.Windows.Forms.Button button8 = this.btnCancelInvLevel;
		size = new System.Drawing.Size(79, 23);
		button8.Size = size;
		this.btnCancelInvLevel.TabIndex = 42;
		this.btnCancelInvLevel.Text = "Cancel";
		this.btnCancelInvLevel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnApply;
		location = new System.Drawing.Point(26, 168);
		button9.Location = location;
		this.btnApply.Name = "btnApply";
		System.Windows.Forms.Button button10 = this.btnApply;
		size = new System.Drawing.Size(79, 23);
		button10.Size = size;
		this.btnApply.TabIndex = 41;
		this.btnApply.Text = "Apply";
		this.btnApply.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(23, 111);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(22, 13);
		label8.Size = size;
		this.Label5.TabIndex = 10;
		this.Label5.Text = "3rd";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(23, 63);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(25, 13);
		label10.Size = size;
		this.Label4.TabIndex = 5;
		this.Label4.Text = "2nd";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(23, 16);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(18, 13);
		label12.Size = size;
		this.Label3.TabIndex = 0;
		this.Label3.Text = "Ist";
		System.Windows.Forms.Button button11 = this.btnInvLevelByShop;
		location = new System.Drawing.Point(623, 500);
		button11.Location = location;
		this.btnInvLevelByShop.Name = "btnInvLevelByShop";
		System.Windows.Forms.Button button12 = this.btnInvLevelByShop;
		size = new System.Drawing.Size(145, 23);
		button12.Size = size;
		this.btnInvLevelByShop.TabIndex = 15;
		this.btnInvLevelByShop.Text = "Set Inv Level by Shop";
		this.btnInvLevelByShop.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnInvLevel;
		location = new System.Drawing.Point(503, 500);
		button13.Location = location;
		this.btnInvLevel.Name = "btnInvLevel";
		System.Windows.Forms.Button button14 = this.btnInvLevel;
		size = new System.Drawing.Size(114, 23);
		button14.Size = size;
		this.btnInvLevel.TabIndex = 14;
		this.btnInvLevel.Text = "Set Inv Level";
		this.btnInvLevel.UseVisualStyleBackColor = true;
		this.grd.GroupByCaption = "Drag a column header here to group by that column";
		this.grd.Images.Add((System.Drawing.Image)resources.GetObject("grd.Images"));
		C1.Win.C1TrueDBGrid.C1TrueDBGrid c1TrueDBGrid3 = this.grd;
		location = new System.Drawing.Point(6, 43);
		c1TrueDBGrid3.Location = location;
		this.grd.Name = "grd";
		C1.Win.C1TrueDBGrid.PrintPreviewWinSettings previewInfo3 = this.grd.PreviewInfo;
		location = new System.Drawing.Point(0, 0);
		previewInfo3.Location = location;
		C1.Win.C1TrueDBGrid.PrintPreviewWinSettings previewInfo4 = this.grd.PreviewInfo;
		size = new System.Drawing.Size(0, 0);
		previewInfo4.Size = size;
		this.grd.PreviewInfo.ZoomFactor = 75.0;
		this.grd.PrintInfo.PageSettings = (System.Drawing.Printing.PageSettings)resources.GetObject("grd.PrintInfo.PageSettings");
		C1.Win.C1TrueDBGrid.C1TrueDBGrid c1TrueDBGrid4 = this.grd;
		size = new System.Drawing.Size(908, 450);
		c1TrueDBGrid4.Size = size;
		this.grd.TabIndex = 12;
		this.grd.Text = "C1TrueDBGrid1";
		this.grd.PropBag = resources.GetString("grd.PropBag");
		this.chkIncludeSourceQty.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox7 = this.chkIncludeSourceQty;
		location = new System.Drawing.Point(5, 499);
		checkBox7.Location = location;
		this.chkIncludeSourceQty.Name = "chkIncludeSourceQty";
		System.Windows.Forms.CheckBox checkBox8 = this.chkIncludeSourceQty;
		size = new System.Drawing.Size(239, 24);
		checkBox8.Size = size;
		this.chkIncludeSourceQty.TabIndex = 13;
		this.chkIncludeSourceQty.Text = "Include Source Order Quantity";
		this.chkIncludeSourceQty.UseVisualStyleBackColor = true;
		this.btnStep.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.btnStep;
		location = new System.Drawing.Point(804, 500);
		button15.Location = location;
		this.btnStep.Name = "btnStep";
		System.Windows.Forms.Button button16 = this.btnStep;
		size = new System.Drawing.Size(110, 23);
		button16.Size = size;
		this.btnStep.TabIndex = 16;
		this.btnStep.Text = "Move to Step 2";
		this.btnStep.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Panel panel9 = this.Panel1;
		location = new System.Drawing.Point(0, 556);
		panel9.Location = location;
		System.Windows.Forms.Panel panel10 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel10.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel11 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel11.Size = size;
		this.Panel1.TabIndex = 4;
		System.Windows.Forms.Button button17 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button17.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button18 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button19.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button20 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button21.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button22 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button23.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button24 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button25.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button26 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button27.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button28 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button29.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button30 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnUpdate.TabIndex = 4;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button31.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button32 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button33.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button34 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button35.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button36 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 606);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabSTRInvLevel);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Name = "frmSTRByInvLevel";
		this.Text = "STR By Shp Inventory Level";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabSTRInvLevel.ResumeLayout(false);
		this.TabPgSelection.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.TabPgInvLevel.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.grpInvLevelByShop.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdShopInv).EndInit();
		this.grpInvLevel.ResumeLayout(false);
		this.grpInvLevel.PerformLayout();
		this.Panel5.ResumeLayout(false);
		this.Panel5.PerformLayout();
		this.Panel4.ResumeLayout(false);
		this.Panel4.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grd).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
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
			string text = "";
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			dataTable.Columns.Add("Name", typeof(string), "'(' + [Product Code] + ')   ' + [Line Item Name]");
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Line Item Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			DataView defaultView = dataTable.DefaultView;
			defaultView.Sort = "[Sort Order], Name";
			lstLineItems.ListItem.DisplayMember = dataTable.Columns["Name"].ColumnName;
			lstLineItems.ListItem.ValueMember = dataTable.Columns["Line Item ID"].ColumnName;
			lstLineItems.ListItem.DataSource = defaultView;
			if (lstLineItems.ListItem.Items.Count > 0)
			{
				lstLineItems.ListItem.SelectedIndex = 0;
			}
			else
			{
				MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgNoLineItemDefined"));
				Close();
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, "closing_date is null ");
				cboSourceShop.DataSource = filterDataFromDataTable;
				cboSourceShop.DisplayMember = "Shop";
				cboSourceShop.ValueMember = "Shop ID";
				lstDestinationShops.ListItem.DataSource = null;
				lstDestinationShops.ListItem.DisplayMember = "Shop";
				lstDestinationShops.ListItem.ValueMember = "Shop ID";
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				lstDestinationShops.ListItem.DataSource = dataTable;
				lstDestinationShops.ListItem.SelectedIndex = -1;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and closing_date is null ");
				cboSourceShop.DataSource = filterDataFromDataTable2;
				cboSourceShop.DisplayMember = "Shop";
				cboSourceShop.ValueMember = "Shop ID";
				lstDestinationShops.ListItem.DataSource = null;
				lstDestinationShops.ListItem.DisplayMember = "Shop";
				lstDestinationShops.ListItem.ValueMember = "Shop ID";
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				lstDestinationShops.ListItem.DataSource = dataTable;
				lstDestinationShops.ListItem.SelectedIndex = -1;
			}
			cboSourceShopInvLevel.Items.Add("Send All");
			cboSourceShopInvLevel.Items.Add("Keep Min");
			cboSourceShopInvLevel.Items.Add("Keep Opt");
			cboSourceShopInvLevel.Items.Add("Keep Max");
			cboSourceShopInvLevel.SelectedIndex = 0;
			STROneToManyDAL sTROneToManyDAL = new STROneToManyDAL();
			DataTable dataTable2 = new DataTable();
			dataTable2 = sTROneToManyDAL.GetAll();
			DataRow dataRow = dataTable2.NewRow();
			dataRow["template_name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable2.Rows.InsertAt(dataRow, 0);
			cboShopPriority.DataSource = dataTable2;
			cboShopPriority.DisplayMember = "template_name";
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

	public void FillModel(string Condition = "")
	{
		objModel = new STROneToOne();
		objModel.FromShopID = Conversions.ToInteger(cboSourceShop.SelectedValue);
		objModel.Product_Item_ID = UiCtrlProductCode.ProductItemID;
		objModel.Inc_SourceQty = false;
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
		if (lstCodes.ListItem.SelectedIndex == -1)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductCodeValidation"));
			lstCodes.Focus();
			return false;
		}
		if (lstSizes.ListItem.SelectedIndex == -1)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductSizeValidation"));
			lstSizes.Focus();
			return false;
		}
		if ((lstCodes.ListItem.SelectedIndex > 0) & (lstCombinitions.ListItem.SelectedIndex == -1))
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductCombValidation"));
			lstCombinitions.Focus();
			return false;
		}
		if (cboSourceShop.SelectedIndex <= 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSourceShopValidation"));
			cboSourceShop.Focus();
			return false;
		}
		if (lstDestinationShops.ListItem.SelectedIndex == -1)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDestShopValidation"));
			lstDestinationShops.Focus();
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
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		btnFirst.Enabled = false;
		btnPrevious.Enabled = false;
		btnNext.Enabled = false;
		btnLast.Enabled = false;
		btnSave.Enabled = false;
		btnDelete.Enabled = false;
		btnUpdate.Enabled = false;
		btnNew.Enabled = false;
		btnCancel.Enabled = false;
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

	private void FillShopInvLevel()
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("Shop_ID", typeof(int));
		dataTable.Columns.Add("Shop", typeof(string));
		dataTable.Columns.Add("First", typeof(string));
		dataTable.Columns.Add("Second", typeof(string));
		dataTable.Columns.Add("Third", typeof(string));
		checked
		{
			int num = lstDestinationShops.ListItem.SelectedItems.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataRowView dataRowView = (DataRowView)lstDestinationShops.ListItem.SelectedItems[num2];
				DataRow dataRow = dataTable.NewRow();
				dataRow["Shop_ID"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop ID"]);
				dataRow["Shop"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop"]);
				dataRow["First"] = "";
				dataRow["Second"] = "";
				dataRow["Third"] = "";
				dataTable.Rows.Add(dataRow);
				num2++;
			}
			UniqueConstraint constraint = new UniqueConstraint("ShopID", dataTable.Columns["Shop_ID"], isPrimaryKey: true);
			dataTable.Constraints.Add(constraint);
			grdShopInv.DataSource = dataTable;
			GridFormating_ForShopLevel();
		}
	}

	private void GridFormating_ForShopLevel()
	{
		grdShopInv.Splits[0].DisplayColumns[0].Visible = false;
		grdShopInv.RowHeight = 60;
		grdShopInv.Splits[0].DisplayColumns[1].Merge = ColumnMergeEnum.Restricted;
		grdShopInv.Splits[0].DisplayColumns[2].Width = 50;
		grdShopInv.Splits[0].DisplayColumns[3].Width = 50;
		grdShopInv.Splits[0].DisplayColumns[4].Width = 50;
		grdShopInv.Columns[2].ValueItems.Presentation = PresentationEnum.RadioButton;
		grdShopInv.Columns[2].ValueItems.Translate = true;
		grdShopInv.Columns[2].ValueItems.Validate = true;
		grdShopInv.Columns[2].ValueItems.Values.Clear();
		grdShopInv.Columns[2].ValueItems.Values.Add(new ValueItem("Min", "Min"));
		grdShopInv.Columns[2].ValueItems.Values.Add(new ValueItem("Opt", "Opt"));
		grdShopInv.Columns[2].ValueItems.Values.Add(new ValueItem("Max", "Max"));
		grdShopInv.Columns[2].ValueItems.Values.Add(new ValueItem("Clear", "Clear"));
		grdShopInv.Columns[3].ValueItems.Presentation = PresentationEnum.RadioButton;
		grdShopInv.Columns[3].ValueItems.Translate = true;
		grdShopInv.Columns[3].ValueItems.Validate = true;
		grdShopInv.Columns[3].ValueItems.Values.Clear();
		grdShopInv.Columns[3].ValueItems.Values.Add(new ValueItem("Min", "Min"));
		grdShopInv.Columns[3].ValueItems.Values.Add(new ValueItem("Opt", "Opt"));
		grdShopInv.Columns[3].ValueItems.Values.Add(new ValueItem("Max", "Max"));
		grdShopInv.Columns[3].ValueItems.Values.Add(new ValueItem("Clear", "Clear"));
		grdShopInv.Columns[4].ValueItems.Presentation = PresentationEnum.RadioButton;
		grdShopInv.Columns[4].ValueItems.Translate = true;
		grdShopInv.Columns[4].ValueItems.Validate = true;
		grdShopInv.Columns[4].ValueItems.Values.Clear();
		grdShopInv.Columns[4].ValueItems.Values.Add(new ValueItem("Min", "Min"));
		grdShopInv.Columns[4].ValueItems.Values.Add(new ValueItem("Opt", "Opt"));
		grdShopInv.Columns[4].ValueItems.Values.Add(new ValueItem("Max", "Max"));
		grdShopInv.Columns[4].ValueItems.Values.Add(new ValueItem("Clear", "Clear"));
	}

	private void ShowHideSizeColor()
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			lstSizes.SelectAll();
			lstCombinitions.SelectAll();
			lstSizes.Visible = false;
			lstCombinitions.Visible = false;
		}
		else
		{
			lstSizes.Visible = true;
			lstCombinitions.Visible = true;
		}
	}

	private DataTable Validate_SelectionCriteria()
	{
		string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0) ? "SELECT '' as [Sr No], tblDefProducts.Product_Pic, case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end as PrdCode, tblDefProducts.Item_Name as PrdName, tblProductItem.Product_Item_ID as PrdItemID, tblProductItem.Combinition_ID as ColorID, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code AS ColorCode, tblDefCombinitions.field_name AS ColorName,  tblProductItem.Size_ID as SizeID " : "SELECT '' as [Sr No], tblDefProducts.Product_Pic, tblDefProducts.Product_number PrdCode, tblDefProducts.Item_Name as PrdName, tblProductItem.Product_Item_ID as PrdItemID, tblProductItem.Combinition_ID as ColorID, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code AS ColorCode, tblDefCombinitions.field_name AS ColorName,  tblProductItem.Size_ID as SizeID ");
		text = text + " FROM tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID  ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id   INNER JOIN tblDefProductPrice ON        tblDefProductPrice.product_item_id = tblProductItem.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE tblProductItem.Product_ID IN ( " + lstCodes.SelectedIDs + " )  And (tblDefProducts.Status <> 0) And (tblDefProductPrice.end_date Is Null) AND tblProductItem.Size_ID IN (" + lstSizes.SelectedIDs + ")  AND tblProductItem.Combinition_ID IN (" + lstCombinitions.SelectedIDs + ")  ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order, tblDefSizes.field_name";
		DataTable dataTable = new DALReports().GetDataTable(text);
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
					dataTable.Rows[num2][0] = num2 + 1;
					num2++;
				}
			}
			return dataTable;
		}
	}

	private DataTable CreateSourceShop()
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
		foreach (object selectedItem in lstDestinationShops.ListItem.SelectedItems)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
			DataRow dataRow = dataTable.NewRow();
			DataRowView dataRowView = (DataRowView)objectValue;
			dataRow["ShopID"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop ID"]);
			dataRow["ShopName"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop"]);
			dataRow["ShopCode"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop Code"]);
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private DataTable Merge_STRQty(DataTable dtSrcShop, DataTable dtDestShop)
	{
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = typeof(double);
		if (!dtProductHelp.Columns.Contains("Source Qty"))
		{
			dataColumn.ColumnName = "Source Qty";
			dtProductHelp.Columns.Add(dataColumn);
		}
		dtSourceShop = CreateSourceShop();
		checked
		{
			int num = dtSourceShop.Rows.Count - 1;
			int num2 = 0;
			int num4;
			while (true)
			{
				int num3 = num2;
				num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(int);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(double);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(double);
				if (!dtProductHelp.Columns.Contains(dtSourceShop.Rows[num2]["ShopCode"].ToString()))
				{
					dataColumn3.ColumnName = dtSourceShop.Rows[num2]["ShopCode"].ToString();
					dtProductHelp.Columns.Add(dataColumn3);
				}
				if (!dtProductHelp.Columns.Contains(dtSourceShop.Rows[num2]["ShopCode"].ToString() + "-Prev Bal"))
				{
					dataColumn4.ColumnName = dtSourceShop.Rows[num2]["ShopCode"].ToString() + "-Prev Bal";
					dtProductHelp.Columns.Add(dataColumn4);
				}
				num2++;
			}
			DataColumn dataColumn5 = new DataColumn();
			DataColumn dataColumn6 = new DataColumn();
			dataColumn5.DataType = typeof(double);
			dataColumn6.DataType = typeof(double);
			dataColumn5.ColumnName = "Total Order Qty";
			dataColumn6.ColumnName = "Src.Bal Qty";
			if (!dtProductHelp.Columns.Contains("Total Order Qty"))
			{
				dtProductHelp.Columns.Add(dataColumn5);
			}
			if (!dtProductHelp.Columns.Contains("Src.Bal Qty"))
			{
				dtProductHelp.Columns.Add(dataColumn6);
			}
			STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
			int num5 = dtProductHelp.Rows.Count - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				DataRow dataRow = dtSrcShop.Rows.Find(RuntimeHelpers.GetObjectValue(dtProductHelp.Rows[num6]["PrdItemID"]));
				if (dataRow != null)
				{
					dtProductHelp.Rows[num6]["Source Qty"] = RuntimeHelpers.GetObjectValue(dataRow["Source Qty"]);
				}
				num6++;
			}
			if (chkAtLeastOne.Checked)
			{
				int num8 = dtProductHelp.Rows.Count - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					int num11 = dtProductHelp.Columns.Count - 3;
					int num12 = 12;
					while (true)
					{
						int num13 = num12;
						num4 = num11;
						if (num13 > num4)
						{
							break;
						}
						DataRow dataRow2 = dtSrcShop.Rows.Find(RuntimeHelpers.GetObjectValue(dtProductHelp.Rows[num9]["PrdItemID"]));
						if (dataRow2 != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2["Source Qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow2["InvLevelQty"], ""))), 0, TextCompare: false))
						{
							DataRow dataRow3 = dtSourceShop.Rows.Find(dtProductHelp.Columns[num12].Caption);
							string[] keys = new string[2]
							{
								Conversions.ToString(dtProductHelp.Rows[num9]["PrdItemID"]),
								Conversions.ToString(dataRow3["ShopID"])
							};
							DataRow dataRow4 = dtDestShop.Rows.Find(keys);
							if (dataRow4 != null && Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow4["Current Qty"], "")) <= 0.0)
							{
								dtProductHelp.Rows[num9][num12] = 1;
								dataRow2["Source qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2["Source qty"], 1);
							}
						}
						num12 += 2;
					}
					num9++;
				}
			}
			int num14 = 0;
			double num21 = default(double);
			int num24;
			do
			{
				int num15 = dtProductHelp.Rows.Count - 1;
				int num16 = 0;
				while (true)
				{
					int num17 = num16;
					num4 = num15;
					if (num17 > num4)
					{
						break;
					}
					int num18 = dtProductHelp.Columns.Count - 3;
					int num19 = 12;
					while (true)
					{
						int num20 = num19;
						num4 = num18;
						if (num20 > num4)
						{
							break;
						}
						DataRow dataRow5 = dtSrcShop.Rows.Find(RuntimeHelpers.GetObjectValue(dtProductHelp.Rows[num16]["PrdItemID"]));
						if (dataRow5 != null)
						{
							DataRow dataRow6 = dtSourceShop.Rows.Find(dtProductHelp.Columns[num19].Caption);
							string[] keys2 = new string[2]
							{
								Conversions.ToString(dtProductHelp.Rows[num16]["PrdItemID"]),
								Conversions.ToString(dataRow6["ShopID"])
							};
							DataRow dataRow7 = dtDestShop.Rows.Find(keys2);
							if (dataRow7 != null && Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["IsBlocked"], "")) != 1.0)
							{
								switch (num14)
								{
								case 0:
									if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow7["First"])) && Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataRow7["First"], "Clear", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataRow7["First"], "", TextCompare: false))))
									{
										switch (Conversions.ToString(dataRow7["First"]))
										{
										case "Min":
											num21 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Min"], ""));
											break;
										case "Opt":
											num21 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Opt"], ""));
											break;
										case "Max":
											num21 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Max"], ""));
											break;
										}
										double num22 = num21 - Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dtProductHelp.Rows[num16][num19], ""));
										if (chkEnforce.Checked & (Conversion.Val(dataRow7["ReOrder Point"].ToString() + "") != 0.0))
										{
											if (Conversion.Val(dataRow7["Current Qty"].ToString() + "") < Conversion.Val(dataRow7["ReOrder Point"].ToString() + "") && Conversion.Val(dataRow7["Current Qty"].ToString() + "") < num22 && num22 > 0.0)
											{
												double num23 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), num22 - Conversion.Val(dataRow7["Current Qty"].ToString() + ""), TextCompare: false)) ? Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), 0)) : (num22 - Conversion.Val(dataRow7["Current Qty"].ToString() + "")));
												dtProductHelp.Rows[num16][num19] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dtProductHelp.Rows[num16][num19], "")) + num23;
												dataRow5["Source qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], num23);
											}
										}
										else if (Conversion.Val(dataRow7["Current Qty"].ToString() + "") < num22 && num22 > 0.0)
										{
											double num23 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), num22 - Conversion.Val(dataRow7["Current Qty"].ToString() + ""), TextCompare: false)) ? Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), 0)) : (num22 - Conversion.Val(dataRow7["Current Qty"].ToString() + "")));
											dtProductHelp.Rows[num16][num19] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dtProductHelp.Rows[num16][num19], "")) + num23;
											dataRow5["Source qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], num23);
										}
									}
									dtProductHelp.Rows[num16][num19 + 1] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Current Qty"], ""));
									break;
								case 1:
									if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow7["Second"])) && Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataRow7["Second"], "Clear", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow7["Second"].ToString(), "", TextCompare: false) != 0)))
									{
										switch (Conversions.ToString(dataRow7["Second"]))
										{
										case "Min":
											num21 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Min"], ""));
											break;
										case "Opt":
											num21 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Opt"], ""));
											break;
										case "Max":
											num21 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Max"], ""));
											break;
										}
										double num22 = num21 - Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dtProductHelp.Rows[num16][num19], ""));
										if (chkEnforce.Checked & (Conversion.Val(dataRow7["ReOrder Point"].ToString() + "") != 0.0))
										{
											if (Conversion.Val(dataRow7["Current Qty"].ToString() + "") < Conversion.Val(dataRow7["ReOrder Point"].ToString() + "") && Conversion.Val(dataRow7["Current Qty"].ToString() + "") < num22 && num22 > 0.0)
											{
												double num23 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), num22 - Conversion.Val(dataRow7["Current Qty"].ToString() + ""), TextCompare: false)) ? Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), 0)) : (num22 - Conversion.Val(dataRow7["Current Qty"].ToString() + "")));
												dtProductHelp.Rows[num16][num19] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dtProductHelp.Rows[num16][num19], "")) + num23;
												dataRow5["Source qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], num23);
											}
										}
										else if (Conversion.Val(dataRow7["Current Qty"].ToString() + "") < num22 && num22 > 0.0)
										{
											double num23 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), num22 - Conversion.Val(dataRow7["Current Qty"].ToString() + ""), TextCompare: false)) ? Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), 0)) : (num22 - Conversion.Val(dataRow7["Current Qty"].ToString() + "")));
											dtProductHelp.Rows[num16][num19] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dtProductHelp.Rows[num16][num19], "")) + num23;
											dataRow5["Source qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], num23);
										}
									}
									dtProductHelp.Rows[num16][num19 + 1] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Current Qty"], ""));
									break;
								case 2:
									if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow7["Third"])) && Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataRow7["Third"], "Clear", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataRow7["Third"], "", TextCompare: false))))
									{
										switch (Conversions.ToString(dataRow7["Third"]))
										{
										case "Min":
											num21 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Min"], ""));
											break;
										case "Opt":
											num21 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Opt"], ""));
											break;
										case "Max":
											num21 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Max"], ""));
											break;
										}
										double num22 = num21 - Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dtProductHelp.Rows[num16][num19], ""));
										if (chkEnforce.Checked & (Conversion.Val(dataRow7["ReOrder Point"].ToString() + "") != 0.0))
										{
											if (Conversion.Val(dataRow7["Current Qty"].ToString() + "") < Conversion.Val(dataRow7["ReOrder Point"].ToString() + "") && Conversion.Val(dataRow7["Current Qty"].ToString() + "") < num22 && num22 > 0.0)
											{
												double num23 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), num22 - Conversion.Val(dataRow7["Current Qty"].ToString() + ""), TextCompare: false)) ? Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), 0)) : (num22 - Conversion.Val(dataRow7["Current Qty"].ToString() + "")));
												dtProductHelp.Rows[num16][num19] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dtProductHelp.Rows[num16][num19], "")) + num23;
												dataRow5["Source qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], num23);
											}
										}
										else if (Conversion.Val(dataRow7["Current Qty"].ToString() + "") < num22 && num22 > 0.0)
										{
											double num23 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), num22 - Conversion.Val(dataRow7["Current Qty"].ToString() + ""), TextCompare: false)) ? Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow5["InvLevelQty"], ""))), 0)) : (num22 - Conversion.Val(dataRow7["Current Qty"].ToString() + "")));
											dtProductHelp.Rows[num16][num19] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dtProductHelp.Rows[num16][num19], "")) + num23;
											dataRow5["Source qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow5["Source qty"], num23);
										}
									}
									dtProductHelp.Rows[num16][num19 + 1] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Current Qty"], ""));
									break;
								}
							}
						}
						num19 += 2;
					}
					num16++;
				}
				num14++;
				num24 = num14;
				num4 = 2;
			}
			while (num24 <= num4);
			return dtProductHelp;
		}
	}

	private bool FillProductsAndShops()
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstDestinationShops.SelectedIDs, "", TextCompare: false) == 0)
		{
			MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
			return false;
		}
		string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0) ? "SELECT  tblProductItem.Product_Item_ID, case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], tblDefProducts.Item_Name as [Product Name],tblDefSizes.Field_Name as Size, tblDefCombinitions.field_name as Color, null as shop_id, '' as Shop, '' as Shop_Code, '' as [First], '' as [Second], '' as [Third]   " : "SELECT  tblProductItem.Product_Item_ID, tblDefProducts.Product_number AS [Product Code], tblDefProducts.Item_Name as [Product Name],tblDefSizes.Field_Name as Size, tblDefCombinitions.field_name as Color, null as shop_id, '' as Shop, '' as Shop_Code, '' as [First], '' as [Second], '' as [Third]   ");
		text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text + " FROM tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID  ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id   INNER JOIN tblDefProductPrice ON        tblDefProductPrice.product_item_id = tblProductItem.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ", " WHERE tblProductItem.Product_ID IN ( "), lstCodes.SelectedIDs), " ) "), " And (tblDefProducts.Status <> 0) And (tblDefProductPrice.end_date Is Null) AND tblProductItem.Size_ID IN ("), lstSizes.SelectedIDs), ") "), " "), Interaction.IIf(Strings.Len(lstCombinitions.SelectedIDs) > 0, " AND tblProductItem.Combinition_ID IN (" + lstCombinitions.SelectedIDs + ")", " And 1=1")), "  "), " ORDER BY tblProductItem.Product_Item_ID,tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order, tblDefSizes.field_name"));
		DataTable dataTable = new DALReports().GetDataTable(text);
		if (dataTable.Rows.Count == 0)
		{
			MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgSTRSizeValidation"));
			return false;
		}
		Application.DoEvents();
		DataTable dataTable2 = new DataTable();
		Application.DoEvents();
		Application.DoEvents();
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable.Rows.Count, "Inventory Level STR");
		Application.DoEvents();
		Application.DoEvents();
		dataTable2 = dataTable.Clone();
		checked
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
				frmProgressBar_Dynamic2.PB.Value = num2;
				int num5 = lstDestinationShops.ListItem.SelectedItems.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					DataRowView dataRowView = (DataRowView)lstDestinationShops.ListItem.SelectedItems[num6];
					DataRow dataRow = dataTable2.NewRow();
					dataRow["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Product_Item_ID"]);
					dataRow["Product Code"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Product Code"]);
					dataRow["Size"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Size"]);
					dataRow["Color"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Color"]);
					dataRow["Shop_ID"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop ID"]);
					dataRow["Shop_Code"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop Code"]);
					dataRow["Shop"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop"]);
					dataRow["Product Name"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Product name"]);
					dataTable2.Rows.Add(dataRow);
					num6++;
				}
				num2++;
			}
			string sort = dataTable2.Columns["Product_Item_Id"].ToString();
			dataTable2.DefaultView.Sort = sort;
			grd.DataSource = dataTable2;
			GridFormating();
			TabSTRInvLevel.SelectTab(TabPgInvLevel);
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.Dispose();
			bool result = default(bool);
			return result;
		}
	}

	private void GridFormating()
	{
		grd.Splits[0].DisplayColumns[0].Visible = false;
		grd.Splits[0].DisplayColumns[5].Visible = false;
		grd.Splits[0].DisplayColumns[3].Visible = false;
		grd.Splits[0].DisplayColumns[4].Visible = false;
		grd.Splits[0].DisplayColumns[2].Visible = false;
		grd.Splits[0].DisplayColumns[7].Visible = false;
		grd.RowHeight = 20;
		grd.Splits[0].DisplayColumns[1].Merge = ColumnMergeEnum.Restricted;
		grd.Splits[0].DisplayColumns[8].Width = 180;
		grd.Splits[0].DisplayColumns[9].Width = 180;
		grd.Splits[0].DisplayColumns[10].Width = 180;
		grd.Splits[0].AlternatingRowStyle = true;
		grd.Splits[0].EvenRowStyle.BackColor = Color.AliceBlue;
		grd.Columns[8].ValueItems.Presentation = PresentationEnum.RadioButton;
		grd.Columns[8].ValueItems.Translate = true;
		grd.Columns[8].ValueItems.Validate = true;
		grd.Columns[8].ValueItems.Values.Clear();
		grd.Columns[8].ValueItems.Values.Add(new ValueItem("Min", "Min"));
		grd.Columns[8].ValueItems.Values.Add(new ValueItem("Opt", "Opt"));
		grd.Columns[8].ValueItems.Values.Add(new ValueItem("Max", "Max"));
		grd.Columns[8].ValueItems.Values.Add(new ValueItem("Clear", "Clear"));
		grd.Columns[9].ValueItems.Presentation = PresentationEnum.RadioButton;
		grd.Columns[9].ValueItems.Translate = true;
		grd.Columns[9].ValueItems.Validate = true;
		grd.Columns[9].ValueItems.Values.Clear();
		grd.Columns[9].ValueItems.Values.Add(new ValueItem("Min", "Min"));
		grd.Columns[9].ValueItems.Values.Add(new ValueItem("Opt", "Opt"));
		grd.Columns[9].ValueItems.Values.Add(new ValueItem("Max", "Max"));
		grd.Columns[9].ValueItems.Values.Add(new ValueItem("Clear", "Clear"));
		grd.Columns[10].ValueItems.Presentation = PresentationEnum.RadioButton;
		grd.Columns[10].ValueItems.Translate = true;
		grd.Columns[10].ValueItems.Validate = true;
		grd.Columns[10].ValueItems.Values.Clear();
		grd.Columns[10].ValueItems.Values.Add(new ValueItem("Min", "Min"));
		grd.Columns[10].ValueItems.Values.Add(new ValueItem("Opt", "Opt"));
		grd.Columns[10].ValueItems.Values.Add(new ValueItem("Max", "Max"));
		grd.Columns[10].ValueItems.Values.Add(new ValueItem("Clear", "Clear"));
	}

	private DataTable FillSourceShop()
	{
		STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
		DataTable dataTable = new DataTable();
		objModel = new STROneToOne();
		objModel.FromShopID = Conversions.ToInteger(cboSourceShop.SelectedValue);
		objModel.Inc_SourceQty = Conversions.ToBoolean(Interaction.IIf(chkIncludeSourceQty.Checked, 1, 0));
		checked
		{
			int num = dtProductHelp.Rows.Count - 1;
			int num2 = 0;
			string text = default(string);
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				text = text + "," + dtProductHelp.Rows[num2][4].ToString();
				num2++;
			}
			objModel.Product_Item_IDs = Strings.Mid(text, 2, Strings.Len(text));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboSourceShopInvLevel.SelectedItem.ToString(), "Keep Min", TextCompare: false) == 0)
			{
				objModel.InvLevel_ColName = "Min_Level";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboSourceShopInvLevel.SelectedItem.ToString(), "Keep Opt", TextCompare: false) == 0)
			{
				objModel.InvLevel_ColName = "Opt_Level";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboSourceShopInvLevel.SelectedItem.ToString(), "Keep Max", TextCompare: false) == 0)
			{
				objModel.InvLevel_ColName = "Max_Level";
			}
			else
			{
				objModel.InvLevel_ColName = "0";
			}
			dataTable = ((!chkIncludeSourceQty.Checked) ? sTROneToOneDAL.GetShopProductQtyCrnt_invLevel(objModel) : sTROneToOneDAL.ShopOrderedQty_InvLevel(objModel));
			UniqueConstraint constraint = new UniqueConstraint("SKUID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
			dataTable.Constraints.Add(constraint);
			return dataTable;
		}
	}

	private DataTable FillDestinationShops()
	{
		DataTable dataTable = (DataTable)grd.DataSource;
		objModel = new STROneToOne();
		string strSql = "Select Product_Item_ID, sum(CurrentQty) as CurrentQty , Shop_ID from( SELECT     Inv.Product_Item_ID, Inv.shop_id, ISNULL(Inv.quantity, 0)  AS  CurrentQty  FROM tblShopProductInventory AS Inv WHERE     (Inv.shop_id IN (" + lstDestinationShops.SelectedIDs + "))  UNION All SELECT   tblStrItems.Product_Item_ID,   tblStrs.receive_shop_id shop_ID, SUM(tblStrItems.dispatch_quantity) AS  CurrentQty  FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN   tblProductItem AS tblProductItem_1 ON tblStrItems.Product_Item_ID = tblProductItem_1.Product_Item_ID  WHERE      (tblStrs.str_status = 'Open') AND (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') AND  (tblProductItem_1.Size_ID IN (" + lstSizes.SelectedIDs + ")) AND (tblProductItem_1.Combinition_id IN (" + lstCombinitions.SelectedIDs + ")) AND (tblProductItem_1.Product_ID IN (" + lstCodes.SelectedIDs + ")) AND  (tblStrs.receive_shop_id IN (" + lstDestinationShops.SelectedIDs + ")) GROUP BY tblStrs.receive_shop_id, tblStrItems.Product_Item_ID) a  group by product_item_id, shop_id order by product_item_id, shop_id  ";
		DataTable dataTable2 = new DALReports().GetDataTable(strSql);
		DataColumn[] columns = new DataColumn[2]
		{
			dataTable2.Columns["Product_Item_ID"],
			dataTable2.Columns["Shop_ID"]
		};
		dataTable2.Constraints.Add("PK", columns, primaryKey: true);
		strSql = "Select Product_Item_ID, Shop_ID from tblProductsBlocked where Shop_ID in (" + lstDestinationShops.SelectedIDs + ") order by product_item_id, shop_id ";
		DataTable dataTable3 = new DALReports().GetDataTable(strSql);
		DataColumn[] columns2 = new DataColumn[2]
		{
			dataTable3.Columns["Product_Item_ID"],
			dataTable3.Columns["Shop_ID"]
		};
		dataTable3.Constraints.Add("PKBlk", columns2, primaryKey: true);
		strSql = "SELECT tblDefProductInvLevelNBlock.Product_Item_ID, tblDefProductInvLevelNBlock.shop_id, tblDefProductInvLevelNBlock.min_level,  tblDefProductInvLevelNBlock.opt_level, tblDefProductInvLevelNBlock.max_level, ISNULL(tblDefProductInvLevelNBlock.ReOrder_Point,0) ReOrder_Point  FROM tblDefProductInvLevelNBlock  INNER JOIN tblProductItem ON tblDefProductInvLevelNBlock.Product_Item_ID = tblProductItem.Product_Item_ID  WHERE tblProductItem.Size_ID IN (" + lstSizes.SelectedIDs + ") AND tblProductItem.Combinition_ID  IS  NOT NULL AND  tblProductItem.Product_ID IN (" + lstCodes.SelectedIDs + ") AND tblDefProductInvLevelNBlock.shop_id IN (" + lstDestinationShops.SelectedIDs + ")";
		DataTable dataTable4 = new DALReports().GetDataTable(strSql);
		DataColumn[] columns3 = new DataColumn[2]
		{
			dataTable4.Columns["Product_Item_ID"],
			dataTable4.Columns["Shop_ID"]
		};
		dataTable4.Constraints.Add("PKLevel", columns3, primaryKey: true);
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = typeof(double);
		dataColumn.ColumnName = "Current Qty";
		DataColumn dataColumn2 = new DataColumn();
		dataColumn2.DataType = typeof(int);
		dataColumn2.ColumnName = "IsBlocked";
		DataColumn dataColumn3 = new DataColumn();
		dataColumn3.DataType = typeof(int);
		dataColumn3.ColumnName = "Min";
		DataColumn dataColumn4 = new DataColumn();
		dataColumn4.DataType = typeof(int);
		dataColumn4.ColumnName = "Opt";
		DataColumn dataColumn5 = new DataColumn();
		dataColumn5.DataType = typeof(int);
		dataColumn5.ColumnName = "Max";
		DataColumn dataColumn6 = new DataColumn();
		dataColumn6.DataType = typeof(int);
		dataColumn6.ColumnName = "Str Qty";
		DataColumn dataColumn7 = new DataColumn();
		dataColumn7.DataType = typeof(int);
		dataColumn7.ColumnName = "ReOrder Point";
		if (!dataTable.Columns.Contains("Current Qty"))
		{
			dataTable.Columns.Add(dataColumn);
		}
		if (!dataTable.Columns.Contains("IsBlocked"))
		{
			dataTable.Columns.Add(dataColumn2);
		}
		if (!dataTable.Columns.Contains("Min"))
		{
			dataTable.Columns.Add(dataColumn3);
		}
		if (!dataTable.Columns.Contains("Opt"))
		{
			dataTable.Columns.Add(dataColumn4);
		}
		if (!dataTable.Columns.Contains("Max"))
		{
			dataTable.Columns.Add(dataColumn5);
		}
		if (!dataTable.Columns.Contains("Str Qty"))
		{
			dataTable.Columns.Add(dataColumn6);
		}
		if (!dataTable.Columns.Contains("ReOrder Point"))
		{
			dataTable.Columns.Add(dataColumn7);
		}
		Application.DoEvents();
		Application.DoEvents();
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable.Rows.Count, "Filling Destination Shops");
		checked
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
				frmProgressBar_Dynamic2.PB.Value = num2;
				string[] keys = new string[2]
				{
					Conversions.ToString(dataTable.Rows[num2]["Product_Item_ID"]),
					Conversions.ToString(dataTable.Rows[num2]["Shop_ID"])
				};
				DataRow dataRow = dataTable2.Rows.Find(keys);
				if (dataRow != null)
				{
					dataTable.Rows[num2]["Current Qty"] = RuntimeHelpers.GetObjectValue(dataRow["CurrentQty"]);
				}
				string[] keys2 = new string[2]
				{
					Conversions.ToString(dataTable.Rows[num2]["Product_Item_ID"]),
					Conversions.ToString(dataTable.Rows[num2]["Shop_ID"])
				};
				DataRow dataRow2 = dataTable3.Rows.Find(keys2);
				if (dataRow2 == null)
				{
					string[] keys3 = new string[2]
					{
						Conversions.ToString(dataTable.Rows[num2]["Product_Item_ID"]),
						Conversions.ToString(dataTable.Rows[num2]["Shop_ID"])
					};
					DataRow dataRow3 = dataTable4.Rows.Find(keys3);
					if (dataRow3 != null)
					{
						dataTable.Rows[num2]["Min"] = RuntimeHelpers.GetObjectValue(dataRow3["min_level"]);
						dataTable.Rows[num2]["opt"] = RuntimeHelpers.GetObjectValue(dataRow3["opt_level"]);
						dataTable.Rows[num2]["max"] = RuntimeHelpers.GetObjectValue(dataRow3["max_level"]);
						dataTable.Rows[num2]["ReOrder Point"] = RuntimeHelpers.GetObjectValue(dataRow3["ReOrder_Point"]);
					}
				}
				num2++;
			}
			Application.DoEvents();
			frmProgressBar_Dynamic2.Dispose();
			Application.DoEvents();
			DataColumn[] columns4 = new DataColumn[2]
			{
				dataTable.Columns["Product_Item_ID"],
				dataTable.Columns["Shop_ID"]
			};
			if (!dataTable.Constraints.Contains("PKShop"))
			{
				dataTable.Constraints.Add("PKShop", columns4, primaryKey: true);
			}
			return dataTable;
		}
	}

	private void frmSTRByInvLevel_Activated(object sender, EventArgs e)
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

	private void frmSTRByInvLevel_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmSTRByInvLevel_KeyDown(object sender, KeyEventArgs e)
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
					ReSetControls();
				}
			}
			else
			{
				if (e.Control & (e.KeyCode == Keys.E))
				{
					return;
				}
				if (e.Control & (e.KeyCode == Keys.X))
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "STR by Inventory level");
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
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSTRByInvLevel_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			UiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			FillCombos();
			ShowHideSizeColor();
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			KeyPreview = true;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstLineItems_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT DISTINCT '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name as [Product_number], tblDefProducts.product_id FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id  WHERE (tblDefProducts.status <> 0 and tblDefLineItems.line_item_id in (", Interaction.IIf(Strings.Len(lstLineItems.SelectedIDs) > 0, lstLineItems.SelectedIDs, 0)), "))"), " ORDER BY '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name"));
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			lstCodes.ListItem.DisplayMember = "Product_number";
			lstCodes.ListItem.ValueMember = "product_id";
			lstCodes.ListItem.DataSource = dataTable;
			strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     '(' + tblDefLineItems.product_code + ')   ' + '(' + tblDefSizes.field_code + ')   ' + tblDefSizes.field_name AS Sizes, tblDefSizes.size_id FROM         tblDefSizes INNER JOIN                       tblDefLineItems ON tblDefSizes.line_item_id = tblDefLineItems.line_item_id WHERE     (tblDefLineItems.line_item_id IN (", Interaction.IIf(Strings.Len(lstLineItems.SelectedIDs) > 0, lstLineItems.SelectedIDs, 0)), ")) ORDER BY tblDefLineItems.sort_order, tblDefLineItems.field_name, tblDefSizes.sort_order, tblDefSizes.field_name"));
			dataTable = new DALReports().GetDataTable(strSql);
			lstSizes.ListItem.DisplayMember = "Sizes";
			lstSizes.ListItem.ValueMember = "size_id";
			lstSizes.ListItem.DataSource = dataTable;
			strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select '(' + tblDefLineItems.product_code + ')   ' + '(' + tblDefCombinitions.field_code + ')   ' + tblDefCombinitions.field_name AS field_name, tblDefCombinitions.combinition_id FROM         tblDefCombinitions INNER JOIN tblDefLineItems ON tblDefCombinitions.line_item_id = tblDefLineItems.line_item_id where (tblDefCombinitions.line_item_id in (", Interaction.IIf(Strings.Len(lstLineItems.SelectedIDs) > 0, lstLineItems.SelectedIDs, 0)), ")) ORDER BY tblDefLineItems.sort_order, tblDefCombinitions.sort_order, tblDefCombinitions.field_name"));
			dataTable = new DALReports().GetDataTable(strSql);
			lstCombinitions.ListItem.DataSource = null;
			lstCombinitions.ListItem.DisplayMember = "field_name";
			lstCombinitions.ListItem.ValueMember = "combinition_id";
			lstCombinitions.ListItem.DataSource = dataTable;
			ShowHideSizeColor();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSTRByInvLevel_Resize(object sender, EventArgs e)
	{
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
		}
	}

	private void cboDestinationShop_DropDownClosed(object sender, EventArgs e)
	{
		STROneToManyDAL sTROneToManyDAL = new STROneToManyDAL();
		if (cboShopPriority.SelectedIndex > 0)
		{
			DataTable dataTable = new DataTable();
			dataTable = sTROneToManyDAL.GetShop_ShopPriority(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType, ModUtlVariables.gObjUserInfo.UserID, Conversions.ToInteger(cboSourceShop.SelectedValue), cboShopPriority.Text);
			lstDestinationShops.ListItem.DataSource = dataTable;
			lstDestinationShops.ListItem.DisplayMember = "Shop";
			lstDestinationShops.ListItem.ValueMember = "Shop ID";
		}
		else
		{
			dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dtShop.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dtShop.Rows.RemoveAt(0);
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Closing_Date] is null and [Shop ID] not in (", cboSourceShop.SelectedValue), ")")));
			lstDestinationShops.ListItem.DataSource = filterDataFromDataTable;
			lstDestinationShops.ListItem.DisplayMember = "Shop";
			lstDestinationShops.ListItem.ValueMember = "Shop ID";
		}
		lstDestinationShops.ListItem.SelectedIndex = -1;
	}

	private void lstCodes_Magnifire(object sender, EventArgs e)
	{
		try
		{
			if (lstLineItems.ListItem.SelectedItems.Count > 0)
			{
				frmAttributeSelectionHelp frmAttributeSelectionHelp2 = new frmAttributeSelectionHelp(lstLineItems.SelectedIDs);
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelectionHelp2, Conversions.ToString(40));
				if (frmAttributeSelectionHelp2.ShowDialog() == DialogResult.OK)
				{
					string strSql = " SELECT DISTINCT '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name as [Product_number], tblDefProducts.product_id" + frmAttributeSelectionHelp2.WhereClause + " ORDER BY '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name";
					DataTable dataTable = new DALReports().GetDataTable(strSql);
					lstCodes.ListItem.DisplayMember = "Product_number";
					lstCodes.ListItem.ValueMember = "product_id";
					lstCodes.ListItem.DataSource = dataTable;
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

	private void lstCodes_OnRefresh(object sender, EventArgs e)
	{
		try
		{
			string strSql = " SELECT DISTINCT '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name as [Product_number], tblDefProducts.product_id FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id  WHERE (tblDefProducts.status <> 0 and tblDefLineItems.line_item_id in (" + lstLineItems.SelectedIDs + ")) ORDER BY '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			lstCodes.ListItem.DisplayMember = "Product_number";
			lstCodes.ListItem.ValueMember = "product_id";
			lstCodes.ListItem.DataSource = dataTable;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			lstCodes.ListItem.SelectionMode = SelectionMode.One;
			lstCodes.ListItem.SelectedValue = sender.ProductID;
			lstCodes.ListItem.SelectionMode = SelectionMode.MultiExtended;
			lstSizes.ListItem.SelectionMode = SelectionMode.One;
			lstSizes.ListItem.SelectedValue = sender.SizeID;
			lstSizes.ListItem.SelectionMode = SelectionMode.MultiExtended;
			lstCombinitions.ListItem.SelectionMode = SelectionMode.One;
			lstCombinitions.ListItem.SelectedValue = sender.CombinitionID;
			lstCombinitions.ListItem.SelectionMode = SelectionMode.MultiExtended;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnStep_Click(object sender, EventArgs e)
	{
		if (!IsValidate())
		{
			return;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			lstSizes.SelectAll();
			lstCombinitions.SelectAll();
		}
		dtProductHelp = Validate_SelectionCriteria();
		if (dtProductHelp.Rows.Count <= 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRRecNotExisitValidation"));
			return;
		}
		STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
		FillModel();
		DataTable dtSrcShop = FillSourceShop();
		DataTable dtDestShop = FillDestinationShops();
		DataTable dataTable = Merge_STRQty(dtSrcShop, dtDestShop);
		Shop shop = new Shop();
		DataRowView dataRowView = (DataRowView)cboSourceShop.SelectedItem;
		shop.ShopID = Conversions.ToInteger(dataRowView["Shop ID"].ToString());
		shop.ShopName = dataRowView["Shop"].ToString();
		shop.ShopCode = dataRowView["Shop Code"].ToString();
		shop.IncludeSourceQty = false;
		shop.STRMode = "OneToMany";
		MDIParent1 mdiParent = default(MDIParent1);
		foreach (Form openForm in Application.OpenForms)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
			{
				mdiParent = (MDIParent1)openForm;
			}
		}
		foreach (Form openForm2 in Application.OpenForms)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm2.Name, MyProject.Forms.frmSTRBeforeGeneration.Name, TextCompare: false) == 0)
			{
				openForm2.BringToFront();
				return;
			}
		}
		frmSTRBeforeGeneration frmSTRBeforeGeneration2 = new frmSTRBeforeGeneration(dtProductHelp, dtSourceShop, shop);
		ModUtlGlobalFunctions.ApplyStyleSheet(frmSTRBeforeGeneration2, "frmSTRBeforeGeneration");
		frmSTRBeforeGeneration2.ControlBox = true;
		frmSTRBeforeGeneration2.FormBorderStyle = FormBorderStyle.Sizable;
		frmSTRBeforeGeneration2.MaximizeBox = true;
		frmSTRBeforeGeneration2.WindowState = FormWindowState.Maximized;
		frmSTRBeforeGeneration2.MdiParent = mdiParent;
		frmSTRBeforeGeneration2.Load -= frmSTRBeforeGeneration2.frmSTRBeforeGeneration_Load;
		frmSTRBeforeGeneration2.Show();
		Application.DoEvents();
		frmSTRBeforeGeneration2.Load += frmSTRBeforeGeneration2.frmSTRBeforeGeneration_Load;
		frmSTRBeforeGeneration2.frmSTRBeforeGeneration_Load(null, null);
	}

	private void cboSourceShopInvLevel_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void cboShopPriority_SelectedIndexChanged(object sender, EventArgs e)
	{
		cboDestinationShop_DropDownClosed(RuntimeHelpers.GetObjectValue(sender), e);
	}

	private void btnSetInvLevel_Click(object sender, EventArgs e)
	{
		if (IsValidate())
		{
			FillProductsAndShops();
		}
	}

	private void btnInvLevel_Click(object sender, EventArgs e)
	{
		grpInvLevel.Visible = true;
	}

	private void btnCancelInvLevel_Click(object sender, EventArgs e)
	{
		grpInvLevel.Visible = false;
	}

	private void btnApply_Click(object sender, EventArgs e)
	{
		string value = (optMin_First.Checked ? "Min" : (optOpt_First.Checked ? "Opt" : ((!optMax_First.Checked) ? "Clear" : "Max")));
		string value2 = (optMin_Second.Checked ? "Min" : (optOpt_Second.Checked ? "Opt" : ((!optMax_Second.Checked) ? "Clear" : "Max")));
		string value3 = (optMin_Third.Checked ? "Min" : (optOpt_Third.Checked ? "Opt" : ((!optMax_Third.Checked) ? "Clear" : "Max")));
		DataTable dataTable = (DataTable)grd.DataSource;
		checked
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
				dataTable.Rows[num2][8] = value;
				dataTable.Rows[num2][9] = value2;
				dataTable.Rows[num2][10] = value3;
				num2++;
			}
			grd.DataSource = dataTable;
			grd.Row = 0;
			grpInvLevel.Visible = false;
		}
	}

	private void chkShowPrdDetail_CheckedChanged(object sender, EventArgs e)
	{
		if (grd.RowCount > 0)
		{
			grd.Splits[0].DisplayColumns[3].Visible = chkShowPrdDetail.Checked;
			grd.Splits[0].DisplayColumns[4].Visible = chkShowPrdDetail.Checked;
			grd.Splits[0].DisplayColumns[2].Visible = chkShowPrdDetail.Checked;
		}
	}

	private void btnInvLevelByShop_Click(object sender, EventArgs e)
	{
		grpInvLevelByShop.Visible = true;
		FillShopInvLevel();
	}

	private void btnCancelShop_Click(object sender, EventArgs e)
	{
		grpInvLevelByShop.Visible = false;
	}

	private void btnApplyShop_Click(object sender, EventArgs e)
	{
		checked
		{
			int num = grd.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				int num5 = grdShopInv.RowCount - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grd.Columns[5].CellValue(num2), grdShopInv.Columns[0].CellValue(num6), TextCompare: false))
					{
						grd.Row = num2;
						grd.Columns[8].Value = RuntimeHelpers.GetObjectValue(grdShopInv.Columns[2].CellValue(num6));
						grd.Columns[9].Value = RuntimeHelpers.GetObjectValue(grdShopInv.Columns[3].CellValue(num6));
						grd.Columns[10].Value = RuntimeHelpers.GetObjectValue(grdShopInv.Columns[4].CellValue(num6));
					}
					num6++;
				}
				num2++;
			}
			grd.Row = 0;
			grpInvLevelByShop.Visible = false;
		}
	}

	private void cboSourceShop_KeyUp(object sender, KeyEventArgs e)
	{
		STROneToManyDAL sTROneToManyDAL = new STROneToManyDAL();
		if (e.KeyCode != Keys.Down)
		{
			return;
		}
		if (cboShopPriority.SelectedIndex > 0)
		{
			DataTable dataTable = new DataTable();
			dataTable = sTROneToManyDAL.GetShop_ShopPriority(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType, ModUtlVariables.gObjUserInfo.UserID, Conversions.ToInteger(cboSourceShop.SelectedValue), cboShopPriority.Text);
			lstDestinationShops.ListItem.DataSource = dataTable;
			lstDestinationShops.ListItem.DisplayMember = "Shop";
			lstDestinationShops.ListItem.ValueMember = "Shop ID";
		}
		else
		{
			dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dtShop.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dtShop.Rows.RemoveAt(0);
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Closing_Date] is null and [Shop ID] not in (", cboSourceShop.SelectedValue), ")")));
			lstDestinationShops.ListItem.DataSource = filterDataFromDataTable;
			lstDestinationShops.ListItem.DisplayMember = "Shop";
			lstDestinationShops.ListItem.ValueMember = "Shop ID";
		}
		lstDestinationShops.ListItem.SelectedIndex = -1;
	}
}
