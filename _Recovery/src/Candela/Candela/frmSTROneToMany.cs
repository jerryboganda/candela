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
public class frmSTROneToMany : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCustomerPayment")]
	private TabControl _TabCustomerPayment;

	[AccessedThroughProperty("TabPgCustomerPayment")]
	private TabPage _TabPgCustomerPayment;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnStep")]
	private Button _btnStep;

	[AccessedThroughProperty("grdShops")]
	private GridEX _grdShops;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cboSourceShop")]
	private ComboBox _cboSourceShop;

	[AccessedThroughProperty("cboTemplate")]
	private ComboBox _cboTemplate;

	[AccessedThroughProperty("lblPayment")]
	private Label _lblPayment;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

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

	[AccessedThroughProperty("lstDestShops")]
	private uiListControl _lstDestShops;

	[AccessedThroughProperty("lstCodes")]
	private uiListControl _lstCodes;

	[AccessedThroughProperty("lstCombinitions")]
	private uiListControl _lstCombinitions;

	[AccessedThroughProperty("lstSizes")]
	private uiListControl _lstSizes;

	[AccessedThroughProperty("lstLineItems")]
	private uiListControl _lstLineItems;

	[AccessedThroughProperty("btnUpdateGrid")]
	private Button _btnUpdateGrid;

	[AccessedThroughProperty("btnResetShops")]
	private Button _btnResetShops;

	[AccessedThroughProperty("chkIncludeSourceQty")]
	private CheckBox _chkIncludeSourceQty;

	[AccessedThroughProperty("cboShopPriority")]
	private ComboBox _cboShopPriority;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("grdLoader")]
	private GridEX _grdLoader;

	[AccessedThroughProperty("btnLoader")]
	private Button _btnLoader;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("grdShop")]
	private GridEX _grdShop;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("chkGRN")]
	private CheckBox _chkGRN;

	[AccessedThroughProperty("grpGrn")]
	private GroupBox _grpGrn;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("btnCancelGRN")]
	private Button _btnCancelGRN;

	[AccessedThroughProperty("btnOkGRN")]
	private Button _btnOkGRN;

	[AccessedThroughProperty("lblPurchaseInvNo")]
	private Label _lblPurchaseInvNo;

	[AccessedThroughProperty("cboShop")]
	private ComboBox _cboShop;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cboGRN")]
	private ComboBox _cboGRN;

	private DataTable dtShop;

	private DataTable dtDestShop;

	private DataTable dtProductHelp;

	private STROneToOne objModel;

	private NameValueCollection mobjControlList;

	internal virtual TabControl TabCustomerPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCustomerPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCustomerPayment = value;
		}
	}

	internal virtual TabPage TabPgCustomerPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCustomerPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCustomerPayment = value;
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
			_grdShops = value;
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

	internal virtual uiCtrlProductCode uiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode_GetProduct;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct -= obj;
			}
			_uiCtrlProductCode = value;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct += obj;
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
			EventHandler value2 = cboSourceShop_SelectedIndexChanged;
			KeyEventHandler value3 = cboSourceShop_KeyUp;
			KeyEventHandler value4 = cboSourceShop_KeyDown;
			EventHandler value5 = cboSourceShop_DropDownClosed;
			if (_cboSourceShop != null)
			{
				_cboSourceShop.SelectedIndexChanged -= value2;
				_cboSourceShop.KeyUp -= value3;
				_cboSourceShop.KeyDown -= value4;
				_cboSourceShop.DropDownClosed -= value5;
			}
			_cboSourceShop = value;
			if (_cboSourceShop != null)
			{
				_cboSourceShop.SelectedIndexChanged += value2;
				_cboSourceShop.KeyUp += value3;
				_cboSourceShop.KeyDown += value4;
				_cboSourceShop.DropDownClosed += value5;
			}
		}
	}

	internal virtual ComboBox cboTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboTemplate_SelectedIndexChanged;
			if (_cboTemplate != null)
			{
				_cboTemplate.SelectedIndexChanged -= value2;
			}
			_cboTemplate = value;
			if (_cboTemplate != null)
			{
				_cboTemplate.SelectedIndexChanged += value2;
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

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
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

	internal virtual uiListControl lstDestShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDestShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDestShops = value;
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
			uiListControl.MagnifireEventHandler obj = lstCodes_Magnifire;
			uiListControl.OnRefreshEventHandler obj2 = lstCodes_OnRefresh;
			if (_lstCodes != null)
			{
				_lstCodes.Magnifire -= obj;
				_lstCodes.OnRefresh -= obj2;
			}
			_lstCodes = value;
			if (_lstCodes != null)
			{
				_lstCodes.Magnifire += obj;
				_lstCodes.OnRefresh += obj2;
			}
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
			EventHandler value2 = lstLineItems_Load;
			uiListControl.SelectionChange obj = lstLineItems_SelectedIndexChaned;
			if (_lstLineItems != null)
			{
				_lstLineItems.Load -= value2;
				_lstLineItems.SelectedIndexChaned -= obj;
			}
			_lstLineItems = value;
			if (_lstLineItems != null)
			{
				_lstLineItems.Load += value2;
				_lstLineItems.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual Button btnUpdateGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateGrid_Click;
			if (_btnUpdateGrid != null)
			{
				_btnUpdateGrid.Click -= value2;
			}
			_btnUpdateGrid = value;
			if (_btnUpdateGrid != null)
			{
				_btnUpdateGrid.Click += value2;
			}
		}
	}

	internal virtual Button btnResetShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnResetShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnResetShops_Click;
			if (_btnResetShops != null)
			{
				_btnResetShops.Click -= value2;
			}
			_btnResetShops = value;
			if (_btnResetShops != null)
			{
				_btnResetShops.Click += value2;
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

	internal virtual GridEX grdLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdLoader = value;
		}
	}

	internal virtual Button btnLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoader_Click;
			if (_btnLoader != null)
			{
				_btnLoader.Click -= value2;
			}
			_btnLoader = value;
			if (_btnLoader != null)
			{
				_btnLoader.Click += value2;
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

	internal virtual GridEX grdShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdShop = value;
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

	internal virtual CheckBox chkGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkGRN_CheckedChanged;
			if (_chkGRN != null)
			{
				_chkGRN.CheckedChanged -= value2;
			}
			_chkGRN = value;
			if (_chkGRN != null)
			{
				_chkGRN.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpGrn
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpGrn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpGrn = value;
		}
	}

	internal virtual ComboBox cboSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboSupplier_SelectedIndexChanged;
			if (_cboSupplier != null)
			{
				_cboSupplier.SelectedIndexChanged -= value2;
			}
			_cboSupplier = value;
			if (_cboSupplier != null)
			{
				_cboSupplier.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSupplier = value;
		}
	}

	internal virtual Button btnCancelGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelGRN_Click;
			if (_btnCancelGRN != null)
			{
				_btnCancelGRN.Click -= value2;
			}
			_btnCancelGRN = value;
			if (_btnCancelGRN != null)
			{
				_btnCancelGRN.Click += value2;
			}
		}
	}

	internal virtual Button btnOkGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOkGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOkGRN_Click;
			if (_btnOkGRN != null)
			{
				_btnOkGRN.Click -= value2;
			}
			_btnOkGRN = value;
			if (_btnOkGRN != null)
			{
				_btnOkGRN.Click += value2;
			}
		}
	}

	internal virtual Label lblPurchaseInvNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPurchaseInvNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPurchaseInvNo = value;
		}
	}

	internal virtual ComboBox cboShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboShop = value;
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

	internal virtual ComboBox cboGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboGRN = value;
		}
	}

	public frmSTROneToMany()
	{
		base.Activated += frmSTROneToMany_Activated;
		base.FormClosing += frmSTROneToMany_FormClosing;
		base.KeyDown += frmSTROneToMany_KeyDown;
		base.Load += frmSTROneToMany_Load;
		base.Resize += frmSTROneToMany_Resize;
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
		this.TabCustomerPayment = new System.Windows.Forms.TabControl();
		this.TabPgCustomerPayment = new System.Windows.Forms.TabPage();
		this.chkIncludeSourceQty = new System.Windows.Forms.CheckBox();
		this.btnStep = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnResetShops = new System.Windows.Forms.Button();
		this.grdShop = new Janus.Windows.GridEX.GridEX();
		this.grdLoader = new Janus.Windows.GridEX.GridEX();
		this.btnUpdateGrid = new System.Windows.Forms.Button();
		this.grdShops = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpGrn = new System.Windows.Forms.GroupBox();
		this.cboGRN = new System.Windows.Forms.ComboBox();
		this.cboShop = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnCancelGRN = new System.Windows.Forms.Button();
		this.btnOkGRN = new System.Windows.Forms.Button();
		this.lblPurchaseInvNo = new System.Windows.Forms.Label();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.chkGRN = new System.Windows.Forms.CheckBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.btnLoader = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.cboShopPriority = new System.Windows.Forms.ComboBox();
		this.lstLineItems = new Candela.uiListControl();
		this.lstCombinitions = new Candela.uiListControl();
		this.lstSizes = new Candela.uiListControl();
		this.lstCodes = new Candela.uiListControl();
		this.lstDestShops = new Candela.uiListControl();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.Label4 = new System.Windows.Forms.Label();
		this.cboSourceShop = new System.Windows.Forms.ComboBox();
		this.cboTemplate = new System.Windows.Forms.ComboBox();
		this.lblPayment = new System.Windows.Forms.Label();
		this.lblName = new System.Windows.Forms.Label();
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
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.TabCustomerPayment.SuspendLayout();
		this.TabPgCustomerPayment.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShop).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdLoader).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdShops).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpGrn.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabCustomerPayment.Controls.Add(this.TabPgCustomerPayment);
		System.Windows.Forms.TabControl tabCustomerPayment = this.TabCustomerPayment;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabCustomerPayment.Location = location;
		System.Windows.Forms.TabControl tabCustomerPayment2 = this.TabCustomerPayment;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCustomerPayment2.Margin = margin;
		this.TabCustomerPayment.Name = "TabCustomerPayment";
		System.Windows.Forms.TabControl tabCustomerPayment3 = this.TabCustomerPayment;
		location = new System.Drawing.Point(0, 0);
		tabCustomerPayment3.Padding = location;
		this.TabCustomerPayment.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCustomerPayment4 = this.TabCustomerPayment;
		System.Drawing.Size size = new System.Drawing.Size(1028, 552);
		tabCustomerPayment4.Size = size;
		this.TabCustomerPayment.TabIndex = 2;
		this.TabPgCustomerPayment.Controls.Add(this.chkIncludeSourceQty);
		this.TabPgCustomerPayment.Controls.Add(this.btnStep);
		this.TabPgCustomerPayment.Controls.Add(this.GroupBox2);
		this.TabPgCustomerPayment.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCustomerPayment = this.TabPgCustomerPayment;
		location = new System.Drawing.Point(4, 22);
		tabPgCustomerPayment.Location = location;
		System.Windows.Forms.TabPage tabPgCustomerPayment2 = this.TabPgCustomerPayment;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCustomerPayment2.Margin = margin;
		this.TabPgCustomerPayment.Name = "TabPgCustomerPayment";
		System.Windows.Forms.TabPage tabPgCustomerPayment3 = this.TabPgCustomerPayment;
		size = new System.Drawing.Size(1020, 526);
		tabPgCustomerPayment3.Size = size;
		this.TabPgCustomerPayment.TabIndex = 0;
		this.TabPgCustomerPayment.Text = "Single Source - Multiple Destination";
		this.TabPgCustomerPayment.UseVisualStyleBackColor = true;
		this.chkIncludeSourceQty.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkIncludeSourceQty.Checked = true;
		this.chkIncludeSourceQty.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkIncludeSourceQty;
		location = new System.Drawing.Point(15, 498);
		checkBox.Location = location;
		this.chkIncludeSourceQty.Name = "chkIncludeSourceQty";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIncludeSourceQty;
		size = new System.Drawing.Size(239, 24);
		checkBox2.Size = size;
		this.chkIncludeSourceQty.TabIndex = 11;
		this.chkIncludeSourceQty.Text = "Include Source Order Quantity";
		this.chkIncludeSourceQty.UseVisualStyleBackColor = true;
		this.btnStep.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnStep;
		location = new System.Drawing.Point(878, 498);
		button.Location = location;
		this.btnStep.Name = "btnStep";
		System.Windows.Forms.Button button2 = this.btnStep;
		size = new System.Drawing.Size(110, 23);
		button2.Size = size;
		this.btnStep.TabIndex = 12;
		this.btnStep.Text = "Move to Step 2";
		this.btnStep.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnResetShops);
		this.GroupBox2.Controls.Add(this.grdShop);
		this.GroupBox2.Controls.Add(this.grdLoader);
		this.GroupBox2.Controls.Add(this.btnUpdateGrid);
		this.GroupBox2.Controls.Add(this.grdShops);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 291);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1001, 189);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button3 = this.btnResetShops;
		location = new System.Drawing.Point(107, 12);
		button3.Location = location;
		this.btnResetShops.Name = "btnResetShops";
		System.Windows.Forms.Button button4 = this.btnResetShops;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnResetShops.TabIndex = 9;
		this.btnResetShops.Tag = "Reset Shop grid According to Selected Shop(s)";
		this.btnResetShops.Text = "Reset Shop grid According to Selected Shop(s)";
		this.btnResetShops.UseVisualStyleBackColor = true;
		this.grdShop.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdShop.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShop.EmptyRows = true;
		this.grdShop.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdShop.GroupByBoxVisible = false;
		this.grdShop.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdShop;
		location = new System.Drawing.Point(240, 19);
		gridEX.Location = location;
		this.grdShop.Name = "grdShop";
		this.grdShop.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdShop;
		size = new System.Drawing.Size(535, 144);
		gridEX2.Size = size;
		this.grdShop.TabIndex = 48;
		this.grdShop.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdShop.Tag = "NotSearchScreen";
		this.grdShop.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdShop.Visible = false;
		this.grdLoader.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdLoader.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdLoader.EmptyRows = true;
		this.grdLoader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdLoader.GroupByBoxVisible = false;
		this.grdLoader.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdLoader;
		location = new System.Drawing.Point(663, -17);
		gridEX3.Location = location;
		this.grdLoader.Name = "grdLoader";
		this.grdLoader.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdLoader;
		size = new System.Drawing.Size(286, 126);
		gridEX4.Size = size;
		this.grdLoader.TabIndex = 12;
		this.grdLoader.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdLoader.Tag = "NotSearchScreen";
		this.grdLoader.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdLoader.Visible = false;
		System.Windows.Forms.Button button5 = this.btnUpdateGrid;
		location = new System.Drawing.Point(26, 12);
		button5.Location = location;
		this.btnUpdateGrid.Name = "btnUpdateGrid";
		System.Windows.Forms.Button button6 = this.btnUpdateGrid;
		size = new System.Drawing.Size(75, 23);
		button6.Size = size;
		this.btnUpdateGrid.TabIndex = 9;
		this.btnUpdateGrid.Tag = "Update Shop grid According to Selected Shop(s)";
		this.btnUpdateGrid.Text = "Update Shop grid According to Selected Shop(s)";
		this.btnUpdateGrid.UseVisualStyleBackColor = true;
		this.grdShops.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdShops.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShops.EmptyRows = true;
		this.grdShops.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdShops.GroupByBoxVisible = false;
		this.grdShops.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdShops;
		location = new System.Drawing.Point(3, 35);
		gridEX5.Location = location;
		this.grdShops.Name = "grdShops";
		this.grdShops.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdShops;
		size = new System.Drawing.Size(986, 150);
		gridEX6.Size = size;
		this.grdShops.TabIndex = 10;
		this.grdShops.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdShops.Tag = "NotSearchScreen";
		this.grdShops.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.grpGrn);
		this.GroupBox1.Controls.Add(this.chkGRN);
		this.GroupBox1.Controls.Add(this.btnHelp);
		this.GroupBox1.Controls.Add(this.Button1);
		this.GroupBox1.Controls.Add(this.btnLoader);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.cboShopPriority);
		this.GroupBox1.Controls.Add(this.lstLineItems);
		this.GroupBox1.Controls.Add(this.lstCombinitions);
		this.GroupBox1.Controls.Add(this.lstSizes);
		this.GroupBox1.Controls.Add(this.lstCodes);
		this.GroupBox1.Controls.Add(this.lstDestShops);
		this.GroupBox1.Controls.Add(this.uiCtrlProductCode);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.cboSourceShop);
		this.GroupBox1.Controls.Add(this.cboTemplate);
		this.GroupBox1.Controls.Add(this.lblPayment);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1003, 291);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.grpGrn.Controls.Add(this.cboGRN);
		this.grpGrn.Controls.Add(this.cboShop);
		this.grpGrn.Controls.Add(this.Label1);
		this.grpGrn.Controls.Add(this.btnCancelGRN);
		this.grpGrn.Controls.Add(this.btnOkGRN);
		this.grpGrn.Controls.Add(this.lblPurchaseInvNo);
		this.grpGrn.Controls.Add(this.cboSupplier);
		this.grpGrn.Controls.Add(this.lblSupplier);
		System.Windows.Forms.GroupBox groupBox5 = this.grpGrn;
		location = new System.Drawing.Point(370, 59);
		groupBox5.Location = location;
		this.grpGrn.Name = "grpGrn";
		System.Windows.Forms.GroupBox groupBox6 = this.grpGrn;
		size = new System.Drawing.Size(410, 135);
		groupBox6.Size = size;
		this.grpGrn.TabIndex = 51;
		this.grpGrn.TabStop = false;
		this.grpGrn.Text = "Select GRN";
		this.cboGRN.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboGRN.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboGRN.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboGRN;
		location = new System.Drawing.Point(128, 69);
		comboBox.Location = location;
		this.cboGRN.Name = "cboGRN";
		System.Windows.Forms.ComboBox comboBox2 = this.cboGRN;
		size = new System.Drawing.Size(212, 21);
		comboBox2.Size = size;
		this.cboGRN.TabIndex = 53;
		this.cboShop.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboShop.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboShop;
		location = new System.Drawing.Point(128, 15);
		comboBox3.Location = location;
		this.cboShop.Name = "cboShop";
		System.Windows.Forms.ComboBox comboBox4 = this.cboShop;
		size = new System.Drawing.Size(212, 21);
		comboBox4.Size = size;
		this.cboShop.TabIndex = 52;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(62, 17);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(57, 19);
		label2.Size = size;
		this.Label1.TabIndex = 51;
		this.Label1.Text = "Shop:";
		System.Windows.Forms.Button button7 = this.btnCancelGRN;
		location = new System.Drawing.Point(207, 95);
		button7.Location = location;
		this.btnCancelGRN.Name = "btnCancelGRN";
		System.Windows.Forms.Button button8 = this.btnCancelGRN;
		size = new System.Drawing.Size(75, 23);
		button8.Size = size;
		this.btnCancelGRN.TabIndex = 50;
		this.btnCancelGRN.Text = "Cancel";
		this.btnCancelGRN.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnOkGRN;
		location = new System.Drawing.Point(126, 95);
		button9.Location = location;
		this.btnOkGRN.Name = "btnOkGRN";
		System.Windows.Forms.Button button10 = this.btnOkGRN;
		size = new System.Drawing.Size(75, 23);
		button10.Size = size;
		this.btnOkGRN.TabIndex = 49;
		this.btnOkGRN.Text = "Ok";
		this.btnOkGRN.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label3 = this.lblPurchaseInvNo;
		location = new System.Drawing.Point(67, 71);
		label3.Location = location;
		this.lblPurchaseInvNo.Name = "lblPurchaseInvNo";
		System.Windows.Forms.Label label4 = this.lblPurchaseInvNo;
		size = new System.Drawing.Size(57, 19);
		label4.Size = size;
		this.lblPurchaseInvNo.TabIndex = 22;
		this.lblPurchaseInvNo.Text = "GRN No:";
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboSupplier;
		location = new System.Drawing.Point(128, 43);
		comboBox5.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox6 = this.cboSupplier;
		size = new System.Drawing.Size(212, 21);
		comboBox6.Size = size;
		this.cboSupplier.TabIndex = 20;
		System.Windows.Forms.Label label5 = this.lblSupplier;
		location = new System.Drawing.Point(62, 44);
		label5.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label6 = this.lblSupplier;
		size = new System.Drawing.Size(52, 15);
		label6.Size = size;
		this.lblSupplier.TabIndex = 21;
		this.lblSupplier.Text = "Supplier";
		this.chkGRN.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkGRN;
		location = new System.Drawing.Point(340, 12);
		checkBox3.Location = location;
		this.chkGRN.Name = "chkGRN";
		System.Windows.Forms.CheckBox checkBox4 = this.chkGRN;
		size = new System.Drawing.Size(159, 17);
		checkBox4.Size = size;
		this.chkGRN.TabIndex = 50;
		this.chkGRN.Text = "Generate STR against GRN";
		this.chkGRN.UseVisualStyleBackColor = true;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button11 = this.btnHelp;
		location = new System.Drawing.Point(357, 261);
		button11.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button12 = this.btnHelp;
		size = new System.Drawing.Size(27, 23);
		button12.Size = size;
		this.btnHelp.TabIndex = 49;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.Button1;
		location = new System.Drawing.Point(390, 262);
		button13.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button14 = this.Button1;
		size = new System.Drawing.Size(75, 23);
		button14.Size = size;
		this.Button1.TabIndex = 48;
		this.Button1.Text = "Refresh";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLoader;
		location = new System.Drawing.Point(251, 262);
		button15.Location = location;
		this.btnLoader.Name = "btnLoader";
		System.Windows.Forms.Button button16 = this.btnLoader;
		size = new System.Drawing.Size(111, 23);
		button16.Size = size;
		this.btnLoader.TabIndex = 11;
		this.btnLoader.Tag = "";
		this.btnLoader.Text = "Load File >>>>";
		this.btnLoader.UseVisualStyleBackColor = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(9, 101);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(132, 15);
		label8.Size = size;
		this.Label2.TabIndex = 47;
		this.Label2.Text = "Shop Priority";
		this.cboShopPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboShopPriority.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboShopPriority;
		location = new System.Drawing.Point(6, 119);
		comboBox7.Location = location;
		this.cboShopPriority.Name = "cboShopPriority";
		System.Windows.Forms.ComboBox comboBox8 = this.cboShopPriority;
		size = new System.Drawing.Size(149, 21);
		comboBox8.Size = size;
		this.cboShopPriority.TabIndex = 33;
		this.cboShopPriority.Tag = "IsRequired";
		this.lstLineItems.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItems.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItems.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItems.disableWhenChecked = false;
		this.lstLineItems.FBREnabled = false;
		this.lstLineItems.HeadingLabelName = "lblCodes";
		this.lstLineItems.HeadingText = "Line Item";
		Candela.uiListControl obj = this.lstLineItems;
		location = new System.Drawing.Point(240, 85);
		obj.Location = location;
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
		Candela.uiListControl obj2 = this.lstLineItems;
		size = new System.Drawing.Size(182, 171);
		obj2.Size = size;
		this.lstLineItems.TabIndex = 4;
		this.lstLineItems.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCombinitions.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCombinitions.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCombinitions.BackColor = System.Drawing.Color.Transparent;
		this.lstCombinitions.disableWhenChecked = false;
		this.lstCombinitions.FBREnabled = false;
		this.lstCombinitions.HeadingLabelName = "lblCombinations";
		this.lstCombinitions.HeadingText = "Combinations";
		Candela.uiListControl obj3 = this.lstCombinitions;
		location = new System.Drawing.Point(786, 44);
		obj3.Location = location;
		this.lstCombinitions.Name = "lstCombinitions";
		this.lstCombinitions.OnlyActiveShops = false;
		this.lstCombinitions.OnlyReplicatedShops = false;
		this.lstCombinitions.ShopOwnerID = null;
		this.lstCombinitions.ShowAddNewButton = false;
		this.lstCombinitions.ShowFilterButton = true;
		this.lstCombinitions.ShowInverse = true;
		this.lstCombinitions.ShowMagnifierButton = false;
		this.lstCombinitions.ShowNoCheck = false;
		this.lstCombinitions.ShowResetAllButton = false;
		this.lstCombinitions.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstCombinitions;
		size = new System.Drawing.Size(193, 212);
		obj4.Size = size;
		this.lstCombinitions.TabIndex = 7;
		this.lstCombinitions.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstSizes.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSizes.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSizes.BackColor = System.Drawing.Color.Transparent;
		this.lstSizes.disableWhenChecked = false;
		this.lstSizes.FBREnabled = false;
		this.lstSizes.HeadingLabelName = "lblSizes";
		this.lstSizes.HeadingText = "Sizes";
		Candela.uiListControl obj5 = this.lstSizes;
		location = new System.Drawing.Point(624, 44);
		obj5.Location = location;
		this.lstSizes.Name = "lstSizes";
		this.lstSizes.OnlyActiveShops = false;
		this.lstSizes.OnlyReplicatedShops = false;
		this.lstSizes.ShopOwnerID = null;
		this.lstSizes.ShowAddNewButton = false;
		this.lstSizes.ShowFilterButton = true;
		this.lstSizes.ShowInverse = true;
		this.lstSizes.ShowMagnifierButton = false;
		this.lstSizes.ShowNoCheck = false;
		this.lstSizes.ShowResetAllButton = false;
		this.lstSizes.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstSizes;
		size = new System.Drawing.Size(156, 212);
		obj6.Size = size;
		this.lstSizes.TabIndex = 6;
		this.lstSizes.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCodes.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCodes.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCodes.BackColor = System.Drawing.Color.Transparent;
		this.lstCodes.disableWhenChecked = false;
		this.lstCodes.FBREnabled = false;
		this.lstCodes.HeadingLabelName = "lblCodes";
		this.lstCodes.HeadingText = "Codes";
		Candela.uiListControl obj7 = this.lstCodes;
		location = new System.Drawing.Point(428, 40);
		obj7.Location = location;
		this.lstCodes.Name = "lstCodes";
		this.lstCodes.OnlyActiveShops = false;
		this.lstCodes.OnlyReplicatedShops = false;
		this.lstCodes.ShopOwnerID = null;
		this.lstCodes.ShowAddNewButton = false;
		this.lstCodes.ShowFilterButton = true;
		this.lstCodes.ShowInverse = true;
		this.lstCodes.ShowMagnifierButton = true;
		this.lstCodes.ShowNoCheck = false;
		this.lstCodes.ShowResetAllButton = true;
		this.lstCodes.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstCodes;
		size = new System.Drawing.Size(182, 216);
		obj8.Size = size;
		this.lstCodes.TabIndex = 5;
		this.lstCodes.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstDestShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDestShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDestShops.BackColor = System.Drawing.Color.Transparent;
		this.lstDestShops.disableWhenChecked = false;
		this.lstDestShops.FBREnabled = false;
		this.lstDestShops.HeadingLabelName = "s";
		this.lstDestShops.HeadingText = "Destination Shops";
		Candela.uiListControl obj9 = this.lstDestShops;
		location = new System.Drawing.Point(3, 143);
		obj9.Location = location;
		this.lstDestShops.Name = "lstDestShops";
		this.lstDestShops.OnlyActiveShops = false;
		this.lstDestShops.OnlyReplicatedShops = false;
		this.lstDestShops.ShopOwnerID = null;
		this.lstDestShops.ShowAddNewButton = false;
		this.lstDestShops.ShowFilterButton = true;
		this.lstDestShops.ShowInverse = true;
		this.lstDestShops.ShowMagnifierButton = false;
		this.lstDestShops.ShowNoCheck = false;
		this.lstDestShops.ShowResetAllButton = false;
		this.lstDestShops.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstDestShops;
		size = new System.Drawing.Size(214, 131);
		obj10.Size = size;
		this.lstDestShops.TabIndex = 2;
		this.lstDestShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.BackColor = System.Drawing.Color.White;
		this.uiCtrlProductCode.BarcodeType = "";
		this.uiCtrlProductCode.batchNo = "";
		this.uiCtrlProductCode.ClearAfterSelection = true;
		this.uiCtrlProductCode.CombinitionCode = "";
		this.uiCtrlProductCode.CombinitionID = 0;
		this.uiCtrlProductCode.CombinitionName = "";
		this.uiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.uiCtrlProductCode.ConFactor = 1.0;
		this.uiCtrlProductCode.CostPrice = 0.0;
		this.uiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode.EditMask = null;
		this.uiCtrlProductCode.EnableMissedSale = false;
		this.uiCtrlProductCode.EnableProductCodeSecurity = false;
		this.uiCtrlProductCode.FilterByLineItemCombo = null;
		this.uiCtrlProductCode.HSCode = "";
		this.uiCtrlProductCode.IsLoyaltyClubItem = false;
		this.uiCtrlProductCode.IsNestedBarcode = false;
		this.uiCtrlProductCode.IsNewRecord = false;
		this.uiCtrlProductCode.IsOneLoadLineItem = false;
		this.uiCtrlProductCode.IsWeightedBarcode = false;
		this.uiCtrlProductCode.KeepFocus = true;
		this.uiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.LastSelectedLineItem = null;
		this.uiCtrlProductCode.LineItemID = 0;
		this.uiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj11 = this.uiCtrlProductCode;
		location = new System.Drawing.Point(245, 59);
		obj11.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NestedBarcodeID = 0L;
		this.uiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.NotForDiscount = false;
		this.uiCtrlProductCode.Price = 0.0;
		this.uiCtrlProductCode.ProdControl = null;
		this.uiCtrlProductCode.ProductCode = "";
		this.uiCtrlProductCode.ProductCombinitionID = 0;
		this.uiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductID = 0;
		this.uiCtrlProductCode.ProductItemID = 0;
		this.uiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Remarks = "";
		this.uiCtrlProductCode.RFIDProduct = false;
		this.uiCtrlProductCode.RFIDScanned = true;
		this.uiCtrlProductCode.RFIDWhere = false;
		this.uiCtrlProductCode.RRP = 0.0;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj12 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(148, 20);
		obj12.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 3;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.Tax_at_Retail_Price = false;
		this.uiCtrlProductCode.Unit = "";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(249, 40);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(77, 15);
		label10.Size = size;
		this.Label4.TabIndex = 32;
		this.Label4.Text = "Products Code";
		this.cboSourceShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSourceShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cboSourceShop;
		location = new System.Drawing.Point(6, 75);
		comboBox9.Location = location;
		this.cboSourceShop.Name = "cboSourceShop";
		System.Windows.Forms.ComboBox comboBox10 = this.cboSourceShop;
		size = new System.Drawing.Size(149, 21);
		comboBox10.Size = size;
		this.cboSourceShop.TabIndex = 1;
		this.cboSourceShop.Tag = "IsRequired";
		this.cboTemplate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboTemplate.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox11 = this.cboTemplate;
		location = new System.Drawing.Point(6, 33);
		comboBox11.Location = location;
		this.cboTemplate.Name = "cboTemplate";
		System.Windows.Forms.ComboBox comboBox12 = this.cboTemplate;
		size = new System.Drawing.Size(149, 21);
		comboBox12.Size = size;
		this.cboTemplate.TabIndex = 0;
		this.cboTemplate.Tag = "IsRequired";
		System.Windows.Forms.Label label11 = this.lblPayment;
		location = new System.Drawing.Point(9, 57);
		label11.Location = location;
		this.lblPayment.Name = "lblPayment";
		System.Windows.Forms.Label label12 = this.lblPayment;
		size = new System.Drawing.Size(77, 15);
		label12.Size = size;
		this.lblPayment.TabIndex = 2;
		this.lblPayment.Text = "Source Shop";
		System.Windows.Forms.Label label13 = this.lblName;
		location = new System.Drawing.Point(9, 15);
		label13.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label14 = this.lblName;
		size = new System.Drawing.Size(98, 15);
		label14.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Existing Template";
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
		this.Panel1.TabIndex = 3;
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
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 630);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCustomerPayment);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.MaximizeBox = false;
		this.Name = "frmSTROneToMany";
		this.Text = "Single Source - Multiple Destination";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCustomerPayment.ResumeLayout(false);
		this.TabPgCustomerPayment.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdShop).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdLoader).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdShops).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpGrn.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdShops.AllowEdit = InheritableBoolean.True;
		grdShops.RootTable.Columns[0].EditType = EditType.NoEdit;
		checked
		{
			int num = grdShops.RootTable.Columns.Count - 2;
			int num2 = 2;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				grdShops.RootTable.Columns[num2].Visible = false;
				if (num2 != grdShops.RootTable.Columns.Count - 1)
				{
					grdShops.RootTable.Columns[num2 + 1].Width = 40;
					grdShops.RootTable.Columns[num2 + 1].AggregateFunction = AggregateFunction.Sum;
				}
				grdShops.RootTable.Columns[num2 + 1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				num2 += 2;
			}
			if (grdShops.RootTable.Columns.Count == 3)
			{
				grdShops.RootTable.Columns[1].Visible = false;
			}
			else
			{
				grdShops.RootTable.Columns["Total"].AggregateFunction = AggregateFunction.Sum;
				grdShops.RootTable.Columns["Total"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdShops.RootTable.Columns["Total"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdShops.RootTable.Columns["Total"].TextAlignment = TextAlignment.Far;
				grdShops.RootTable.Columns["Total"].EditType = EditType.NoEdit;
			}
			grdShops.RootTable.Columns[0].Caption = "Shop";
			grdShops.RootTable.Columns[1].Visible = false;
			grdShops.RootTable.Columns[0].Width = 200;
			if (lstLineItems.ListItem.SelectedItems.Count < 2)
			{
				string text = string.Empty;
				if (grdShops.RootTable.Columns.Count > 3)
				{
					int num5 = grdShops.RootTable.Columns.Count - 2;
					int num6 = 2;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if (num6 != grdShops.RootTable.Columns.Count - 2)
						{
							text = ((text.Length != 0) ? (text + " + isnull([" + grdShops.RootTable.Columns[num6 + 1].Key + "],0)") : ("isnull([" + grdShops.RootTable.Columns[num6 + 1].Key + "],0)"));
							grdShops.RootTable.Columns[num6 + 1].AggregateFunction = AggregateFunction.Sum;
							grdShops.RootTable.Columns[num6 + 1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
							grdShops.RootTable.Columns[num6 + 1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
							grdShops.RootTable.Columns[num6 + 1].TextAlignment = TextAlignment.Far;
							grdShops.RootTable.Columns["Total"].EditType = EditType.NoEdit;
						}
						num6 += 2;
					}
				}
				((DataTable)grdShops.DataSource).Columns["Total"].Expression = text;
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdShops", grdShops);
		}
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
				lstDestShops.ListItem.DataSource = null;
				lstDestShops.ListItem.DisplayMember = "Shop";
				lstDestShops.ListItem.ValueMember = "Shop ID";
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				lstDestShops.ListItem.DataSource = dataTable;
				lstDestShops.ListItem.SelectedIndex = -1;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and closing_date is null ");
				cboSourceShop.DataSource = filterDataFromDataTable2;
				cboSourceShop.DisplayMember = "Shop";
				cboSourceShop.ValueMember = "Shop ID";
				lstDestShops.ListItem.DataSource = null;
				lstDestShops.ListItem.DisplayMember = "Shop";
				lstDestShops.ListItem.ValueMember = "Shop ID";
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				lstDestShops.ListItem.DataSource = dataTable;
				lstDestShops.ListItem.SelectedIndex = -1;
			}
			STROneToManyDAL sTROneToManyDAL = new STROneToManyDAL();
			DataTable dataTable2 = new DataTable();
			dataTable2 = sTROneToManyDAL.GetAll();
			DataRow dataRow = dataTable2.NewRow();
			dataRow["template_name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable2.Rows.InsertAt(dataRow, 0);
			cboShopPriority.DataSource = dataTable2;
			cboShopPriority.DisplayMember = "template_name";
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
		objModel = new STROneToOne();
		objModel.FromShopID = Conversions.ToInteger(cboSourceShop.SelectedValue);
		objModel.Product_Item_ID = uiCtrlProductCode.ProductItemID;
		objModel.Inc_SourceQty = chkIncludeSourceQty.Checked;
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboGRN.SelectedValue, 0, TextCompare: false))
		{
			objModel.PO_ID = Conversions.ToInteger(cboGRN.SelectedValue);
			objModel.GRN_BatchNo = Conversions.ToInteger(cboGRN.Text);
			try
			{
				DataRow dataRow = ((DataTable)cboGRN.DataSource).Rows[cboGRN.SelectedIndex];
				objModel.MRPOID = Conversions.ToInteger(dataRow[2]);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowInformationMessage("Error while fetching Master RPO");
				ProjectData.ClearProjectError();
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		if (cboSourceShop.SelectedIndex <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSourceShopValidation"));
			cboSourceShop.Focus();
			return false;
		}
		if (lstDestShops.ListItem.SelectedIndex == -1)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDestShopValidation"));
			lstDestShops.Focus();
			return false;
		}
		if (grdShop.RowCount <= 0)
		{
			if (lstCodes.ListItem.SelectedIndex == -1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductCodeValidation"));
				lstCodes.Focus();
				return false;
			}
			if (lstSizes.ListItem.SelectedIndex == -1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductSizeValidation"));
				lstSizes.Focus();
				return false;
			}
			if ((lstCodes.ListItem.SelectedIndex > 0) & (lstCombinitions.ListItem.SelectedIndex == -1))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductCombValidation"));
				lstCombinitions.Focus();
				return false;
			}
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
		lstLineItems.Enabled = true;
		lstLineItems.ListItem.SelectedIndex = 0;
		if (cboTemplate.Items.Count > 0)
		{
			cboTemplate.SelectedIndex = 0;
		}
		chkGRN.Checked = false;
		grpGrn.Visible = false;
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

	private DataTable GetGridShops()
	{
		string selectCommandText = ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) ? ("SELECT  c.shop_name  ,  c.shop_id , c.shop_code  FROM tblSecurityGroup a INNER JOIN TblSecurityUser b ON a.GROUP_ID = b.GROUP_ID INNER JOIN tblDefShops c ON b.Shop_id = c.shop_id INNER JOIN tblDefShopGroups d ON c.shop_group_id = d.shop_group_id INNER JOIN tblDefShopGroups tblDefShopGroups1 ON c.shop_group_id = tblDefShopGroups1.shop_group_id WHERE (b.User_id = '" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "') order by  c.sort_order, c.shop_Name") : ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) ? "SELECT a.shop_name  , a.shop_id  , a.shop_code  FROM  tblDefShops a , tblDefShopGroups b  WHERE a.shop_group_id = b.shop_group_id  Order by  a.sort_order, a.shop_Name" : ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 2) ? "SELECT  a.shop_name, a.shop_id, a.shop_code   FROM tblDefShops a INNER JOIN tblDefShopGroups ON a.shop_group_id = tblDefShopGroups.shop_group_id ORDER BY a.sort_order, a.Shop_Name" : ("SELECT  tblDefShops.shop_name,  tblDefShops.shop_id,  tblDefShops.shop_code   FROM         tblDefShops  INNER JOIN                      tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN                      tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id INNER JOIN                      tblSecurityGroup ON tblSecurityGroupShops.Group_Id = tblSecurityGroup.GROUP_ID WHERE     (tblSecurityGroup.GROUP_ID =                          (SELECT     TblSecurityUser.group_id                            From TblSecurityUser                            WHERE      User_id = '" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "')) ORDER BY tblDefShops.sort_order,  tblDefShops.shop_name"))));
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
		DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString());
		sqlDataAdapter.Fill(dataTable);
		return dataTable;
	}

	private void FillShopGrid(int LineItem_Count)
	{
		dtDestShop = new DataTable();
		checked
		{
			if (LineItem_Count == 1)
			{
				dtDestShop = GetGridShops();
				string strSql = "select field_name, size_id,field_code from tblDefSizes where line_item_id  = " + Conversions.ToString(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(lstLineItems.ListItem.SelectedValue, ""))) + "  Order by sort_order, field_name asc";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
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
					DataColumn column = new DataColumn(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("C-", dataTable.Rows[num2]["Field_Code"])), typeof(int));
					DataColumn column2 = new DataColumn(Conversions.ToString(dataTable.Rows[num2]["Size_ID"]), typeof(int));
					dtDestShop.Columns.Add(column);
					dtDestShop.Columns.Add(column2);
					num2++;
				}
				DataColumn column3 = new DataColumn("Total", typeof(double));
				dtDestShop.Columns.Add(column3);
			}
			else
			{
				dtDestShop = GetGridShops();
				DataColumn column4 = new DataColumn("Total", typeof(double));
				dtDestShop.Columns.Add(column4);
			}
			UniqueConstraint constraint = new UniqueConstraint("Shop_ID", dtDestShop.Columns["Shop_ID"], isPrimaryKey: true);
			dtDestShop.Constraints.Add(constraint);
			grdShops.DataSource = null;
			grdShops.ClearStructure();
			grdShops.DataSource = dtDestShop;
			grdShops.RetrieveStructure();
			ApplyGridSettings();
		}
	}

	private void DisplaySTRTemplate()
	{
		checked
		{
			try
			{
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT m.field_name, m.line_item_id, m.comments, d.shop_id, d.size_id, convert(int,d.quantity) as Quantity, sizes.field_code as Size  FROM tblDefStrTemplate m Inner join tblDefStrTemplateDetails d on m.str_template_id = d.str_template_id  Inner join tbldefShops shops on d.shop_id = shops.shop_id inner join tbldefSizes Sizes On  d.size_id = sizes.size_id   Where m.str_template_id ='", cboTemplate.SelectedValue), "'"), " order by shops.sort_order, shops.shop_name asc , sizes.sort_order, sizes.field_name asc"));
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						DataRow dataRow = dtDestShop.Rows.Find(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Shop_ID"]));
						if (dataRow != null)
						{
							dataRow[dtDestShop.Columns.IndexOf(dataTable.Rows[num2]["size_id"].ToString()) - 1] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["quantity"]);
						}
						num2++;
						continue;
					}
					break;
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

	private DataTable Validate_SelectionCriteria()
	{
		string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0) ? "SELECT '' as [Sr No], tblDefProducts.Product_Pic, case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end as PrdCode, tblDefProducts.Item_Name as PrdName, tblProductItem.Product_Item_ID as PrdItemID, tblProductItem.Combinition_ID as ColorID, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code AS ColorCode, tblDefCombinitions.field_name AS ColorName,  tblProductItem.Size_ID as SizeID " : "SELECT '' as [Sr No], tblDefProducts.Product_Pic, tblDefProducts.Product_number PrdCode, tblDefProducts.Item_Name as PrdName, tblProductItem.Product_Item_ID as PrdItemID, tblProductItem.Combinition_ID as ColorID, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code AS ColorCode, tblDefCombinitions.field_name AS ColorName,  tblProductItem.Size_ID as SizeID ");
		text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text + " FROM tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID  ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id   INNER JOIN tblDefProductPrice ON        tblDefProductPrice.product_item_id = tblProductItem.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ", " WHERE tblProductItem.Product_ID IN ( "), lstCodes.SelectedIDs), " ) "), " And (tblDefProducts.Status <> 0) And (tblDefProductPrice.end_date Is Null) AND tblProductItem.Size_ID IN ("), lstSizes.SelectedIDs), ") "), " "), Interaction.IIf(Strings.Len(lstCombinitions.SelectedIDs) > 0, " AND tblProductItem.Combinition_ID IN (" + lstCombinitions.SelectedIDs + ")", " And 1=1")), "   "), " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order, tblDefSizes.field_name "));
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

	private DataTable CreateDestinationShop()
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
		foreach (object selectedItem in lstDestShops.ListItem.SelectedItems)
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

	private DataTable Merge_STRQty(DataTable dtDestShopCount)
	{
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = typeof(double);
		if (!dtProductHelp.Columns.Contains("Source Qty"))
		{
			dataColumn.ColumnName = "Source Qty";
			dtProductHelp.Columns.Add(dataColumn);
		}
		checked
		{
			int num = dtDestShopCount.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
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
				if (!dtProductHelp.Columns.Contains(dtDestShopCount.Rows[num2]["ShopCode"].ToString()))
				{
					dataColumn3.ColumnName = dtDestShopCount.Rows[num2]["ShopCode"].ToString();
					dtProductHelp.Columns.Add(dataColumn3);
				}
				if (!dtProductHelp.Columns.Contains(dtDestShopCount.Rows[num2]["ShopCode"].ToString() + "-Prev Bal"))
				{
					dataColumn4.ColumnName = dtDestShopCount.Rows[num2]["ShopCode"].ToString() + "-Prev Bal";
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
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dtProductHelp.Rows.Count, "Moving to step 2");
			Application.DoEvents();
			Application.DoEvents();
			STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
			int num5 = dtProductHelp.Rows.Count - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Value = num6;
				Application.DoEvents();
				STROneToOne sTROneToOne = new STROneToOne();
				sTROneToOne.FromShopID = Conversions.ToInteger(cboSourceShop.SelectedValue);
				sTROneToOne.Product_Item_ID = Conversions.ToInteger(dtProductHelp.Rows[num6]["PrdItemID"]);
				sTROneToOne.Inc_SourceQty = chkIncludeSourceQty.Checked;
				dtProductHelp.Rows[num6]["Source Qty"] = sTROneToOneDAL.SingleShopOrderedQty(sTROneToOne);
				double num8 = ((!chkIncludeSourceQty.Checked) ? sTROneToOneDAL.GetShopProductQtyCrnt(sTROneToOne) : sTROneToOneDAL.SingleShopOrderedQty(sTROneToOne));
				dtProductHelp.Rows[num6]["Source Qty"] = num8;
				int num9 = dtProductHelp.Columns.Count - 3;
				int num10 = 12;
				while (true)
				{
					int num11 = num10;
					num4 = num9;
					if (num11 > num4)
					{
						break;
					}
					DataRow dataRow = dtDestShopCount.Rows.Find(dtProductHelp.Columns[num10].Caption);
					if (dataRow != null)
					{
						int toShopID = Conversions.ToInteger(dataRow["ShopID"]);
						sTROneToOne.ToShopID = toShopID;
						double shopProductQtyCrnt = sTROneToOneDAL.GetShopProductQtyCrnt(sTROneToOne, "D");
						dtProductHelp.Rows[num6][num10 + 1] = sTROneToOneDAL.GetShopProductQtyInProcess(sTROneToOne);
					}
					num10 += 2;
				}
				num6++;
			}
			frmProgressBar_Dynamic2.Dispose();
			return dtProductHelp;
		}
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

	private void lstLineItems_Load(object sender, EventArgs e)
	{
	}

	private void lstLineItems_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		if (lstLineItems.ListItem.SelectedItems.Count == 1)
		{
			string strSql = "select field_name , STR_Template_id from tblDefSTRTemplate where line_item_id in (" + lstLineItems.SelectedIDs + ")";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			DataRow dataRow = dataTable.NewRow();
			dataRow["STR_Template_id"] = 0;
			dataRow["field_name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			cboTemplate.DataSource = dataTable;
			cboTemplate.DisplayMember = "field_name";
			cboTemplate.ValueMember = "STR_Template_id";
		}
		else
		{
			cboTemplate.DataSource = null;
		}
		FillShopGrid(lstLineItems.ListItem.SelectedItems.Count);
		try
		{
			string strSql2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT DISTINCT '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name as [Product_number], tblDefProducts.product_id FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id  WHERE (tblDefProducts.status <> 0 and tblDefLineItems.line_item_id in (", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstLineItems.SelectedIDs, "", TextCompare: false) == 0, 0, lstLineItems.SelectedIDs)), "))"), " ORDER BY '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name"));
			DataTable dataTable2 = new DALReports().GetDataTable(strSql2);
			lstCodes.ListItem.DisplayMember = "Product_number";
			lstCodes.ListItem.ValueMember = "product_id";
			lstCodes.ListItem.DataSource = dataTable2;
			strSql2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     '(' + tblDefLineItems.product_code + ')   ' + '(' + tblDefSizes.field_code + ')   ' + tblDefSizes.field_name AS Sizes, tblDefSizes.size_id FROM         tblDefSizes INNER JOIN                       tblDefLineItems ON tblDefSizes.line_item_id = tblDefLineItems.line_item_id WHERE     (tblDefLineItems.line_item_id IN (", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstLineItems.SelectedIDs, "", TextCompare: false) == 0, 0, lstLineItems.SelectedIDs)), ")) ORDER BY tblDefLineItems.sort_order, tblDefLineItems.field_name, tblDefSizes.sort_order, tblDefSizes.field_name"));
			dataTable2 = new DALReports().GetDataTable(strSql2);
			lstSizes.ListItem.DisplayMember = "Sizes";
			lstSizes.ListItem.ValueMember = "size_id";
			lstSizes.ListItem.DataSource = dataTable2;
			strSql2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select '(' + tblDefLineItems.product_code + ')   ' + '(' + tblDefCombinitions.field_code + ')   ' + tblDefCombinitions.field_name AS field_name, tblDefCombinitions.combinition_id FROM         tblDefCombinitions INNER JOIN tblDefLineItems ON tblDefCombinitions.line_item_id = tblDefLineItems.line_item_id where (tblDefCombinitions.line_item_id in (", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstLineItems.SelectedIDs, "", TextCompare: false) == 0, 0, lstLineItems.SelectedIDs)), ")) ORDER BY tblDefLineItems.sort_order, tblDefCombinitions.sort_order, tblDefCombinitions.field_name"));
			dataTable2 = new DALReports().GetDataTable(strSql2);
			lstCombinitions.ListItem.DataSource = null;
			lstCombinitions.ListItem.DisplayMember = "field_name";
			lstCombinitions.ListItem.ValueMember = "combinition_id";
			lstCombinitions.ListItem.DataSource = dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSTROneToMany_Activated(object sender, EventArgs e)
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

	private void frmSTROneToMany_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmSTROneToMany_KeyDown(object sender, KeyEventArgs e)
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "STR Single Shop to Multiple Destination");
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSTROneToMany_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ShowHideSizeColor();
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "2", TextCompare: false) == 0)
			{
				lstDestShops.btnSelectAll.Visible = false;
				lstDestShops.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			}
			else
			{
				lstDestShops.btnSelectAll.Visible = true;
				lstDestShops.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			KeyPreview = true;
			chkGRN.Checked = false;
			grpGrn.Visible = false;
			string commandText = "SELECT count(*) FROM tblMRPO";
			if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)) == 0)
			{
				chkGRN.Visible = false;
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

	private void frmSTROneToMany_Resize(object sender, EventArgs e)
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

	private void cboSourceShop_DropDownClosed(object sender, EventArgs e)
	{
		STROneToManyDAL sTROneToManyDAL = new STROneToManyDAL();
		if (cboShopPriority.SelectedIndex > 0)
		{
			DataTable dataTable = new DataTable();
			dataTable = GetShop_ShopPriority(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType, ModUtlVariables.gObjUserInfo.UserID, Conversions.ToInteger(cboSourceShop.SelectedValue), cboShopPriority.Text);
			lstDestShops.ListItem.DataSource = dataTable;
			lstDestShops.ListItem.DisplayMember = "Shop";
			lstDestShops.ListItem.ValueMember = "Shop ID";
		}
		else
		{
			dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dtShop.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dtShop.Rows.RemoveAt(0);
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Closing_Date] is null and  [Shop ID] not in (", cboSourceShop.SelectedValue), ")")));
			lstDestShops.ListItem.DataSource = filterDataFromDataTable;
			lstDestShops.ListItem.DisplayMember = "Shop";
			lstDestShops.ListItem.ValueMember = "Shop ID";
		}
		lstDestShops.ListItem.SelectedIndex = -1;
	}

	private void cboSourceShop_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void cboSourceShop_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Down)
		{
			dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dtShop.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dtShop.Rows.RemoveAt(0);
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Closing_Date] is null and [Shop ID] not in (", cboSourceShop.SelectedValue), ")")));
			lstDestShops.ListItem.DataSource = filterDataFromDataTable;
			lstDestShops.ListItem.DisplayMember = "Shop";
			lstDestShops.ListItem.ValueMember = "Shop ID";
			lstDestShops.ListItem.SelectedIndex = -1;
		}
	}

	private void cboSourceShop_SelectedIndexChanged(object sender, EventArgs e)
	{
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboTemplate_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cboTemplate.SelectedIndex > 0)
		{
			DisplaySTRTemplate();
			lstLineItems.Enabled = false;
			ApplyGridSettings();
		}
		else
		{
			FillShopGrid(1);
			lstLineItems.Enabled = true;
		}
	}

	private void btnUpdateGrid_Click(object sender, EventArgs e)
	{
		if (Strings.Len(lstDestShops.SelectedIDs) == 0)
		{
			MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgSelectDistinationShop"));
			return;
		}
		string[] array = lstDestShops.SelectedIDs.Split(',');
		DataTable dataTable = dtDestShop.Clone();
		FillShopGrid(Strings.Len(lstLineItems.SelectedIDs));
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i = checked(i + 1))
		{
			int num = Conversions.ToInteger(array2[i]);
			DataRow dataRow = dtDestShop.Rows.Find(num);
			if (dataRow != null)
			{
				dataTable.ImportRow(dataRow);
			}
		}
		dtDestShop = dataTable;
		grdShops.DataSource = dtDestShop;
		grdShops.RetrieveStructure();
		ApplyGridSettings();
	}

	private void btnResetShops_Click(object sender, EventArgs e)
	{
		FillShopGrid(Strings.Len(lstLineItems.SelectedIDs));
		if (cboTemplate.SelectedIndex > 0)
		{
			DisplaySTRTemplate();
		}
	}

	private void btnStep_Click(object sender, EventArgs e)
	{
		if (grdShop.RowCount > 0)
		{
			if (!IsValidate())
			{
				return;
			}
			dtProductHelp = (DataTable)grdLoader.DataSource;
			FillModel();
			DataTable dtDestShopCount = CreateDestinationShop();
			DataTable dataTable = Merge_STRQty_FromLoader(dtDestShopCount);
			Shop shop = new Shop();
			DataRowView dataRowView = (DataRowView)cboSourceShop.SelectedItem;
			if (grdLoader.RowCount != grdShop.RowCount)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Complete file is not loaded. Maybe some products are not defined. Please verify your file manually");
			}
			shop.ShopID = Conversions.ToInteger(dataRowView["Shop ID"].ToString());
			shop.ShopName = dataRowView["Shop"].ToString();
			shop.ShopCode = dataRowView["Shop Code"].ToString();
			shop.IncludeSourceQty = Conversions.ToBoolean(Interaction.IIf(chkIncludeSourceQty.Checked, "True", "False"));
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
			frmSTRBeforeGeneration frmSTRBeforeGeneration2 = new frmSTRBeforeGeneration(dtProductHelp, dtDestShopCount, shop, 0, 0, 0, 0, "", objModel);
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
		else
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
			DataTable dtDestShopCount2 = CreateDestinationShop();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable2 = Merge_STRQty(dtDestShopCount2);
			Shop shop2 = new Shop();
			DataRowView dataRowView2 = (DataRowView)cboSourceShop.SelectedItem;
			shop2.ShopID = Conversions.ToInteger(dataRowView2["Shop ID"].ToString());
			shop2.ShopName = dataRowView2["Shop"].ToString();
			shop2.ShopCode = dataRowView2["Shop Code"].ToString();
			shop2.IncludeSourceQty = Conversions.ToBoolean(Interaction.IIf(chkIncludeSourceQty.Checked, "True", "False"));
			shop2.STRMode = "OneToMany";
			MDIParent1 mdiParent2 = default(MDIParent1);
			foreach (Form openForm3 in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm3.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mdiParent2 = (MDIParent1)openForm3;
				}
			}
			foreach (Form openForm4 in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm4.Name, MyProject.Forms.frmSTRBeforeGeneration.Name, TextCompare: false) == 0)
				{
					openForm4.BringToFront();
					return;
				}
			}
			frmSTRBeforeGeneration frmSTRBeforeGeneration3 = new frmSTRBeforeGeneration(dtProductHelp, dtDestShopCount2, shop2);
			ModUtlGlobalFunctions.ApplyStyleSheet(frmSTRBeforeGeneration3, "frmSTRBeforeGeneration");
			frmSTRBeforeGeneration3.ControlBox = true;
			frmSTRBeforeGeneration3.FormBorderStyle = FormBorderStyle.Sizable;
			frmSTRBeforeGeneration3.MaximizeBox = true;
			frmSTRBeforeGeneration3.WindowState = FormWindowState.Maximized;
			frmSTRBeforeGeneration3.MdiParent = mdiParent2;
			frmSTRBeforeGeneration3.Load -= frmSTRBeforeGeneration3.frmSTRBeforeGeneration_Load;
			frmSTRBeforeGeneration3.Show();
			Application.DoEvents();
			frmSTRBeforeGeneration3.Load += frmSTRBeforeGeneration3.frmSTRBeforeGeneration_Load;
			frmSTRBeforeGeneration3.frmSTRBeforeGeneration_Load(null, null);
		}
	}

	private void UiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			lstCodes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstCodes.ListItem.SelectedValue = sender.ProductID;
			lstCodes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
			lstSizes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstSizes.ListItem.SelectedValue = sender.SizeID;
			lstSizes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
			lstCombinitions.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstCombinitions.ListItem.SelectedValue = sender.CombinitionID;
			lstCombinitions.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboShopPriority_SelectedIndexChanged(object sender, EventArgs e)
	{
		cboSourceShop_DropDownClosed(RuntimeHelpers.GetObjectValue(sender), e);
	}

	private DataTable GetShop_ShopPriority(int UserType, int UserID, int DestinationShopID, string PriorityTemplate)
	{
		try
		{
			string selectCommandText = (((UserType == 1) | (UserType == 2)) ? ("SELECT tblDefShops.Shop_Code [Shop Code],  tbldefShops.shop_name as [Shop Name], '['+ tbldefShops.shop_code +']   '+ tbldefShops.shop_name as Shop, tblDefShops.shop_id as [shop id] FROM tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN tblDefShopPriorityTemplate ON tblDefShops.shop_id = tblDefShopPriorityTemplate.shop_id WHERE (tblDefShopPriorityTemplate.template_name = '" + PriorityTemplate + "') AND tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')   and tblDefShops.Shop_ID <> " + Conversions.ToString(DestinationShopID) + " ORDER BY tblDefShopPriorityTemplate.shop_priority, tblDefShops.shop_code") : ((UserType != 3) ? ("SELECT tblDefShops.Shop_Code [Shop Code], tbldefShops.shop_name as [Shop Name], '['+ tbldefShops.shop_code +']   '+ tbldefShops.shop_name  as Shop, tblDefShops.shop_id as [shop id] FROM tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN tblDefShopPriorityTemplate ON tblDefShops.shop_id = tblDefShopPriorityTemplate.shop_id WHERE (tblDefShopPriorityTemplate.template_name = '" + PriorityTemplate + "') AND tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')   and tblDefShops.Shop_ID <> " + Conversions.ToString(DestinationShopID) + " ORDER BY tblDefShopPriorityTemplate.shop_priority, tblDefShops.shop_code") : ("   SELECT   tblDefShops.Shop_Code [Shop Code],  tbldefShops.shop_name as [Shop Name], '['+ tbldefShops.shop_code +']   '+ tbldefShops.shop_name AS Shop, tblDefShops.shop_id as  [shop id]   FROM         tblDefShops INNER JOIN   tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN   tblDefShopPriorityTemplate ON tblDefShops.shop_id = tblDefShopPriorityTemplate.shop_id INNER JOIN   tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id   WHERE     (tblDefShopPriorityTemplate.template_name = 'ahsan') AND (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) AND                       (tblDefShops.shop_id <> '" + Conversions.ToString(DestinationShopID) + "') AND (tblSecurityGroupShops.Group_Id =                           (SELECT     TblSecurityUser.group_id                             From TblSecurityUser                             WHERE      User_id = '" + Conversions.ToString(UserID) + "'))  ORDER BY tblDefShopPriorityTemplate.shop_priority, tblDefShops.shop_code")));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	private void btnLoader_Click(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboSourceShop.SelectedValue, 0, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please select source shop first");
			return;
		}
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|Text Files|*.txt";
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar("Loading....");
				DataTable dataTable = default(DataTable);
				if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
				{
					dataTable = ((!OpenFileDialog1.FileName.Contains(".txt")) ? proReadExcelFile() : GetTextFileData());
				}
				if (dataTable != null)
				{
					int num = dataTable.Columns.Count - 1;
					int num2 = 1;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[num2].Caption, Strings.Mid(cboSourceShop.Text, 2, Strings.InStr(cboSourceShop.Text, "]") - 2), TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Source shop should not included in file");
							return;
						}
						int num5 = lstDestShops.ListItem.Items.Count - 1;
						int num6 = 0;
						while (true)
						{
							int num7 = num6;
							num4 = num5;
							if (num7 > num4)
							{
								break;
							}
							DataRowView dataRowView = (DataRowView)lstDestShops.ListItem.Items[num6];
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[num2].Caption.ToString().Trim().ToUpper(), dataRowView[0].ToString().ToUpper(), TextCompare: false) == 0)
							{
								lstDestShops.ListItem.SetSelected(num6, value: true);
							}
							num6++;
						}
						num2++;
					}
					int num8 = dataTable.Rows.Count - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						int num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						DataRow dataRow = dataTable.Rows[num9];
						dataRow[0] = dataRow[0].ToString().Replace("\r", "").Replace("\n", "");
						num9++;
					}
					string text = "";
					int num11 = dataTable.Rows.Count - 1;
					int num12 = 0;
					while (true)
					{
						int num13 = num12;
						int num4 = num11;
						if (num13 > num4)
						{
							break;
						}
						string text2 = dataTable.Rows[num12][0].ToString();
						if (!text2.Contains("-"))
						{
							text2 += "-999-999";
						}
						text = text + "'" + Strings.Trim(text2.Replace("\r", "").Replace("\n", "")) + "',";
						num12++;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text.ToString(), "", TextCompare: false) != 0)
					{
						text = Strings.Mid(text, 1, Strings.Len(text) - 1);
					}
					dtProductHelp = Validate_SelectionCriteria_Loader(text, dataTable);
					grdLoader.DataSource = dtProductHelp;
					grdLoader.RetrieveStructure();
					ApplyGridSettings_Product();
					grdShop.DataSource = dataTable;
					grdShop.RetrieveStructure();
				}
				grdShop.Location = grdShops.Location;
				grdShop.Height = grdShops.Height;
				grdShop.Width = grdShops.Width;
				grdShop.Visible = true;
				ResetProductControls(0);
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
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
	}

	private void ResetProductControls(int mode)
	{
		uiCtrlProductCode.Enabled = mode != 0;
		lstLineItems.Enabled = mode != 0;
		lstCodes.Enabled = mode != 0;
		lstSizes.Enabled = mode != 0;
		lstCombinitions.Enabled = mode != 0;
	}

	private DataTable proReadExcelFile()
	{
		OleDbConnection oleDbConnection = default(OleDbConnection);
		DataTable result = default(DataTable);
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			long num = 0L;
			num = 0L;
			Cursor = Cursors.WaitCursor;
			if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
			{
				OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, checked(Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1));
			}
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0)))
			{
				empty2 = OpenFileDialog1.FileName;
				empty = (File.Exists(empty2 + ".xlsx") ? ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\"") : ((!((IntPtr.Size == 8) & File.Exists(empty2 + ".xls"))) ? ("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1;\"")));
				oleDbConnection = new OleDbConnection(empty);
				oleDbConnection.Open();
				DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
				string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
				DataTable dataTable = new DataTable("Product");
				oleDbDataAdapter.Fill(dataTable);
				result = dataTable;
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			grdLoader.ClearStructure();
			ModUtlGlobalFunctions.EndProgressBar();
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			oleDbConnection.Close();
		}
		return result;
	}

	private DataTable GetTextFileData()
	{
		DataTable result = default(DataTable);
		try
		{
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName, IsHeaderRequired: true);
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables["MyDataTable"];
				result = dataTable;
				return result;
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
			Cursor = Cursors.Arrow;
		}
		return result;
	}

	private DataTable Merge_STRQty_FromLoader(DataTable dtDestShopCount)
	{
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = typeof(double);
		if (!dtProductHelp.Columns.Contains("Source Qty"))
		{
			dataColumn.ColumnName = "Source Qty";
			dtProductHelp.Columns.Add(dataColumn);
		}
		checked
		{
			int num = dtDestShopCount.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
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
				if (!dtProductHelp.Columns.Contains(dtDestShopCount.Rows[num2]["ShopCode"].ToString()))
				{
					dataColumn3.ColumnName = dtDestShopCount.Rows[num2]["ShopCode"].ToString();
					dtProductHelp.Columns.Add(dataColumn3);
				}
				if (!dtProductHelp.Columns.Contains(dtDestShopCount.Rows[num2]["ShopCode"].ToString() + "-Prev Bal"))
				{
					dataColumn4.ColumnName = dtDestShopCount.Rows[num2]["ShopCode"].ToString() + "-Prev Bal";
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
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dtProductHelp.Rows.Count, "Moving to step 2");
			Application.DoEvents();
			Application.DoEvents();
			STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
			DataTable dataTable = (DataTable)grdShop.DataSource;
			UniqueConstraint constraint = new UniqueConstraint("Code", dataTable.Columns[0], isPrimaryKey: true);
			if (dataTable.Constraints.Count == 0)
			{
				dataTable.Constraints.Add(constraint);
			}
			int num5 = dtProductHelp.Rows.Count - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Value = num6;
				Application.DoEvents();
				STROneToOne sTROneToOne = new STROneToOne();
				sTROneToOne.FromShopID = Conversions.ToInteger(cboSourceShop.SelectedValue);
				sTROneToOne.Product_Item_ID = Conversions.ToInteger(dtProductHelp.Rows[num6]["PrdItemID"]);
				sTROneToOne.Inc_SourceQty = chkIncludeSourceQty.Checked;
				dtProductHelp.Rows[num6]["Source Qty"] = sTROneToOneDAL.SingleShopOrderedQty(sTROneToOne);
				double num8 = ((!chkIncludeSourceQty.Checked) ? sTROneToOneDAL.GetShopProductQtyCrnt(sTROneToOne) : sTROneToOneDAL.SingleShopOrderedQty(sTROneToOne));
				dtProductHelp.Rows[num6]["Source Qty"] = num8;
				int num9 = dtProductHelp.Columns.Count - 3;
				int num10 = 12;
				while (true)
				{
					int num11 = num10;
					num4 = num9;
					if (num11 > num4)
					{
						break;
					}
					DataRow dataRow = dtDestShopCount.Rows.Find(dtProductHelp.Columns[num10].Caption.ToString().Trim());
					if (dataRow != null)
					{
						int toShopID = Conversions.ToInteger(dataRow["ShopID"]);
						sTROneToOne.ToShopID = toShopID;
						double shopProductQtyCrnt = sTROneToOneDAL.GetShopProductQtyCrnt(sTROneToOne, "D");
						dtProductHelp.Rows[num6][num10 + 1] = sTROneToOneDAL.GetShopProductQtyInProcess(sTROneToOne);
					}
					int num12 = dataTable.Columns.Count - 1;
					int num13 = 1;
					while (true)
					{
						int num14 = num13;
						num4 = num12;
						if (num14 > num4)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[num13].Caption.ToString().Trim().ToUpper(), dtProductHelp.Columns[num10].Caption.ToString().Trim().ToUpper(), TextCompare: false) == 0)
						{
							DataRow dataRow2 = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(dtProductHelp.Rows[num6]["PrdCode"]));
							if (dataRow2 != null)
							{
								dtProductHelp.Rows[num6][num10] = RuntimeHelpers.GetObjectValue(dataRow2[num13]);
							}
						}
						num13++;
					}
					num10 += 2;
				}
				num6++;
			}
			frmProgressBar_Dynamic2.Dispose();
			return dtProductHelp;
		}
	}

	private DataTable Validate_SelectionCriteria_Loader(string PCode, DataTable dtFile)
	{
		string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0) ? "SELECT '' as [Sr No], tblDefProducts.Product_Pic, case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end as PrdCode, tblDefProducts.Item_Name as PrdName, tblProductItem.Product_Item_ID as PrdItemID, tblProductItem.Combinition_ID as ColorID, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code AS ColorCode, tblDefCombinitions.field_name AS ColorName,  tblProductItem.Size_ID as SizeID " : "SELECT '' as [Sr No], tblDefProducts.Product_Pic, tblDefProducts.Product_number PrdCode, tblDefProducts.Item_Name as PrdName, tblProductItem.Product_Item_ID as PrdItemID, tblProductItem.Combinition_ID as ColorID, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code AS ColorCode, tblDefCombinitions.field_name AS ColorName,  tblProductItem.Size_ID as SizeID ");
		text = text + " FROM tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID  ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id   INNER JOIN tblDefProductPrice ON        tblDefProductPrice.product_item_id = tblProductItem.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  IN ( " + PCode + " ) AND (tblDefProductPrice.end_date IS NULL)  ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order, tblDefSizes.field_name ";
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

	private void ApplyGridSettings_Product(string Condition = "")
	{
		grdLoader.RootTable.Columns[0].EditType = EditType.NoEdit;
		grdLoader.RootTable.Columns[1].Visible = false;
		grdLoader.RootTable.Columns[4].Visible = false;
		grdLoader.RootTable.Columns[5].Visible = false;
		grdLoader.RootTable.Columns[6].Visible = false;
		grdLoader.RootTable.Columns[2].Caption = "Code";
		grdLoader.RootTable.Columns[3].Caption = "Name";
	}

	private DataTable CreateDestinationShop_Loader()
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
		checked
		{
			int num = grdShop.RootTable.Columns.Count - 1;
			int num2 = 1;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataRow dataRow = dataTable.NewRow();
				num2++;
			}
			foreach (object selectedItem in lstDestShops.ListItem.SelectedItems)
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
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		ResetProductControls(1);
		checked
		{
			int num = lstDestShops.ListItem.Items.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataRowView dataRowView = (DataRowView)lstDestShops.ListItem.Items[num2];
				lstDestShops.ListItem.SetSelected(num2, value: false);
				num2++;
			}
			grdShop.DataSource = null;
			grdShop.Visible = false;
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Following is the sequence of columns for loader file: \r\n\r\nProduct Code, Shop Code 1, Shop Code 2, Shop Code N \r\n\r\nP1, 4, 66, 33\r\nP2, 34, 42, 73\r\n \r\nNote: Under shop code columns, enter the quantity which is supposed to be received at mentioned shop");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 165), 395);
		Help.ShowPopup(button, caption, location);
	}

	private void btnCancelGRN_Click(object sender, EventArgs e)
	{
		grpGrn.Visible = false;
		chkGRN.Checked = false;
		ResetProductControls(1);
		checked
		{
			int num = lstDestShops.ListItem.Items.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataRowView dataRowView = (DataRowView)lstDestShops.ListItem.Items[num2];
				lstDestShops.ListItem.SetSelected(num2, value: false);
				num2++;
			}
			grdShop.DataSource = null;
			grdShop.Visible = false;
		}
	}

	private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			DataTable gRN_WithMRPO = new STROneToManyDAL().GetGRN_WithMRPO(Conversions.ToInteger(cboSupplier.SelectedValue), Conversions.ToInteger(cboShop.SelectedValue), "HO");
			DataRow dataRow = gRN_WithMRPO.NewRow();
			dataRow["po_id"] = 0;
			dataRow["batch_no"] = ModUtlVariables.gstrComboZeroIndexString;
			gRN_WithMRPO.Rows.InsertAt(dataRow, 0);
			cboGRN.DisplayMember = "batch_no";
			cboGRN.ValueMember = "po_id";
			cboGRN.DataSource = gRN_WithMRPO;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkGRN_CheckedChanged(object sender, EventArgs e)
	{
		if (chkGRN.Checked)
		{
			grpGrn.Visible = true;
			DataTable all = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cboSupplier.DisplayMember = "Supplier Name";
			cboSupplier.ValueMember = "Supplier ID";
			cboSupplier.DataSource = all;
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "closing_date is null ");
			cboShop.DataSource = filterDataFromDataTable;
			cboShop.DisplayMember = "Shop";
			cboShop.ValueMember = "Shop ID";
		}
		else
		{
			grpGrn.Visible = false;
		}
	}

	private void btnOkGRN_Click(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboShop.SelectedValue, 0, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please select shop");
			cboShop.Focus();
			return;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboSupplier.SelectedValue, 0, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please select supplier");
			cboSupplier.Focus();
			return;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboGRN.SelectedValue, 0, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please select GRN");
			cboSupplier.Focus();
			return;
		}
		cboSourceShop.SelectedValue = RuntimeHelpers.GetObjectValue(cboShop.SelectedValue);
		checked
		{
			try
			{
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select distinct rpd.shop_id from tblPurchaseOrders po inner join  tblMRPO MR on MR.MRPOID = po.MRPOID  inner join tblRPO RPO on RPO.MRPOID = mr.MRPOID inner join tblRPODetail RPD on rpd.RPOID = rpo.RPOID and rpd.shop_id = rpo.RPOShopID  where po_id = ", cboGRN.SelectedValue), " and po.shop_id = "), cboShop.SelectedValue), " and UserType = 'HO'  "));
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				if (dataTable != null)
				{
					if (dataTable.Rows.Count == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("No record exists against selected PO");
						return;
					}
					int num = lstDestShops.ListItem.Items.Count - 1;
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
						DataRowView dataRowView = (DataRowView)lstDestShops.ListItem.Items[num2];
						DataRow[] array = dataTable.Select("Shop_id = " + dataRowView[3].ToString() + "");
						if (array.Length > 0)
						{
							lstDestShops.ListItem.SetSelected(num2, value: true);
							text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + "," + array[0][0].ToString()) : array[0][0].ToString());
						}
						num2++;
					}
					FillGrids_ForPO(text);
				}
				grpGrn.Visible = false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message.ToString());
				ProjectData.ClearProjectError();
			}
		}
	}

	private void FillGrids_ForPO(string ShopIds)
	{
		string strSql = "select STUFF(( SELECT DISTINCT ', ' + QUOTENAME(shop_code) from tbldefshops where shop_id in (" + ShopIds + ") FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '')";
		DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
		DataRow dataRow2;
		try
		{
			dataRow2 = ((DataTable)cboGRN.DataSource).Rows[cboGRN.SelectedIndex];
			if (dataRow2 == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Error while fetching Master RPO");
				return;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage("Error while fetching Master RPO");
			ProjectData.ClearProjectError();
			return;
		}
		if (dataRow == null)
		{
			return;
		}
		strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select product_item_id, PrdCode,  ", dataRow[0]), " "), " FROM (select RPD.product_item_id, case when l.isassortmentenabled=1 then pd.Product_number + '-' + s.field_code + '-' + c.field_code else pd.Product_number "), " end as PrdCode ,  (case when isnull(rpd.final_qty,0) = 0 then (case when isnull(rpd.shop_qty,0) =0  then  "), " ((rpd.po_qty - (isnull(Dispatched.AlreadyDispatched,0) / case when (pd.pur_con_factor = 0 or pd.pur_con_factor is null) then 1  "), " else pd.pur_con_factor end ))) else ((rpd.shop_qty - (isnull(Dispatched.AlreadyDispatched,0) / case when (pd.pur_con_factor = 0 or pd.pur_con_factor is null) then 1  "), " else pd.pur_con_factor end ) )) end) else ((rpd.final_qty - (isnull(Dispatched.AlreadyDispatched,0) / case when (pd.pur_con_factor = 0 or pd.pur_con_factor is null) then 1 "), " else pd.pur_con_factor end ) )) end * case when (pd.pur_con_factor = 0 or pd.pur_con_factor is null) then 1 else pd.pur_con_factor end) as qty, "), " sh.shop_code "), " from tblPurchaseOrders po inner join  tblMRPO MR on MR.MRPOID = po.MRPOID  "), " inner join tblRPO RPO on RPO.MRPOID = mr.MRPOID inner join tblRPODetail RPD on rpd.RPOID = rpo.RPOID and rpd.shop_id = rpo.RPOShopID "), " inner join tbldefshops sh on sh.shop_id = rpd.shop_id "), " inner join tblProductItem p on p.Product_Item_ID = rpd.Product_item_id inner join tbldefproducts pd on pd.product_id = p.Product_ID "), " inner join tblDefSizes s on s.size_id = p.Size_ID inner join tblDefCombinitions c on c.combinition_id = p.Combinition_id "), " inner join tblDefLineItems l on l.line_item_id = pd.line_item_id "), " left outer join ( select s.receive_shop_id, si.Product_Item_ID, sum(si.str_quantity) as AlreadyDispatched "), " from tblstrs s inner join tblStrItems si on s.str_id = si.str_id where s.mrpoid = "), dataRow2[2]), " group by s.receive_shop_id, si.Product_Item_ID "), " ) Dispatched on Dispatched.Product_Item_ID = RPD.product_item_id and dispatched.receive_shop_id = rpd.shop_id "), " where po_id = "), cboGRN.SelectedValue), " and po.shop_id = "), cboShop.SelectedValue), " and UserType = 'HO' "), "     ) AS Source  PIVOT (SUM(qty) FOR shop_code IN ("), dataRow[0]), ") ) AS PivotTable;"));
		DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
		checked
		{
			if (dataTable != null)
			{
				dataTable.Columns.Add("TotalQty", typeof(double));
				dataTable.Columns.Add("DistributedQty", typeof(double));
				dataTable.Columns.Add("Percentage", typeof(double));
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
					double num5 = 0.0;
					int num6 = dataTable.Columns.Count - 4;
					int num7 = 2;
					while (true)
					{
						int num8 = num7;
						num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						num5 += Conversion.Val(dataTable.Rows[num2][num7].ToString() + "");
						num7++;
					}
					dataTable.Rows[num2]["TotalQty"] = num5;
					num2++;
				}
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select isnull(sum(quantity),0) as quantity, product_item_id from tblShopProductInventory where shop_id = ", cboSourceShop.SelectedValue), " group by product_item_id"));
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql);
				if (dataTable2 != null)
				{
					int num9 = dataTable.Rows.Count - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						int num4 = num9;
						if (num11 > num4)
						{
							break;
						}
						DataRow[] array = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("product_item_id = ", dataTable.Rows[num10]["Product_item_id"])));
						DataRow[] array2 = array;
						foreach (DataRow dataRow3 in array2)
						{
							if (dataRow3 != null)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(dataRow3["quantity"], dataTable.Rows[num10]["TotalQty"], TextCompare: false))
								{
									dataTable.Rows[num10]["DistributedQty"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num10]["TotalQty"]);
									dataTable.Rows[num10]["Percentage"] = "100";
								}
								else
								{
									dataTable.Rows[num10]["DistributedQty"] = RuntimeHelpers.GetObjectValue(dataRow3["quantity"]);
									dataTable.Rows[num10]["Percentage"] = Conversion.Val(dataRow3["quantity"].ToString() + "") / Conversion.Val(dataTable.Rows[num10]["TotalQty"].ToString() + "") * 100.0;
								}
							}
						}
						num10++;
					}
				}
				int num12 = dataTable.Rows.Count - 1;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					int num4 = num12;
					if (num14 > num4)
					{
						break;
					}
					int num15 = dataTable.Columns.Count - 4;
					int num16 = 2;
					while (true)
					{
						int num17 = num16;
						num4 = num15;
						if (num17 > num4)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num13]["Percentage"].ToString(), "100", TextCompare: false) != 0)
						{
							dataTable.Rows[num13][num16] = Math.Floor(Conversion.Val(dataTable.Rows[num13][num16].ToString() + "") * Conversion.Val(dataTable.Rows[num13]["Percentage"].ToString() + "") / 100.0);
						}
						num16++;
					}
					num13++;
				}
				dataTable.Columns.Remove("Product_item_id");
				dataTable.Columns.Remove("DistributedQty");
				dataTable.Columns.Remove("Percentage");
				dataTable.Columns.Remove("TotalQty");
				grdShop.DataSource = dataTable;
				grdShop.RetrieveStructure();
				int num18 = grdShop.RootTable.Columns.Count - 1;
				int num19 = 1;
				while (true)
				{
					int num20 = num19;
					int num4 = num18;
					if (num20 > num4)
					{
						break;
					}
					grdShop.RootTable.Columns[num19].AggregateFunction = AggregateFunction.Sum;
					grdShop.RootTable.Columns[num19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdShop.RootTable.Columns[num19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdShop.RootTable.Columns[num19].TextAlignment = TextAlignment.Far;
					grdShop.RootTable.Columns[num19].EditType = EditType.NoEdit;
					num19++;
				}
			}
			strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select distinct '' as [Sr No], pd.Product_Pic, case when l.isassortmentenabled=1 then pd.Product_number + '-' + s.field_code + '-' + c.field_code  else pd.Product_number end as PrdCode , pd.Item_Name as PrdName, p.Product_Item_ID as PrdItemID,  p.Combinition_ID as ColorID, s.field_code AS SizeCode, s.field_name AS SizeName, c.field_code AS ColorCode, c.field_name AS ColorName,    p.Size_ID as SizeID from tblPurchaseOrders po inner join  tblMRPO MR on MR.MRPOID = po.MRPOID   inner join tblRPO RPO on RPO.MRPOID = mr.MRPOID inner join tblRPODetail RPD on rpd.RPOID = rpo.RPOID and rpd.shop_id = rpo.RPOShopID  inner join tbldefshops sh on sh.shop_id = rpd.shop_id  inner join tblProductItem p on p.Product_Item_ID = rpd.Product_item_id inner join tbldefproducts pd on pd.product_id = p.Product_ID  inner join tblDefSizes s on s.size_id = p.Size_ID inner join tblDefCombinitions c on c.combinition_id = p.Combinition_id  inner join tblDefLineItems l on l.line_item_id = pd.line_item_id  where po_id = ", cboGRN.SelectedValue), " and po.shop_id = "), cboShop.SelectedValue), " and UserType = 'HO'"));
			DataTable dataTable3 = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable3 != null)
			{
				if (dataTable3.Rows.Count > 0)
				{
					int num21 = dataTable3.Rows.Count - 1;
					int num22 = 0;
					while (true)
					{
						int num23 = num22;
						int num4 = num21;
						if (num23 > num4)
						{
							break;
						}
						dataTable3.Rows[num22][0] = num22 + 1;
						num22++;
					}
				}
				grdLoader.DataSource = dataTable3;
				grdLoader.RetrieveStructure();
				ApplyGridSettings_Product();
			}
			grdShop.Location = grdShops.Location;
			grdShop.Height = grdShops.Height;
			grdShop.Width = grdShops.Width;
			grdShop.Visible = true;
			ResetProductControls(0);
		}
	}
}
