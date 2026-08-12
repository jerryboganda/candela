using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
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
public class frmPOMatrix : Form, IGeneral
{
	private enum EnumResultsGrid
	{
		ProductItemID,
		ProductCode,
		ProductName,
		ProductSize,
		Combinition,
		Factor,
		Unit,
		ST,
		OtherCode,
		ProductPrice,
		RetailPrice,
		CombinitionCode,
		Vendor
	}

	private enum EnumGridAll
	{
		PoID,
		Shop,
		PODate,
		PONumber,
		PoRefNo,
		SupplierID,
		VendorName,
		Delivery,
		OrderQty,
		OrderValue,
		POInvLevel,
		POStatusID,
		POStatus,
		ChangePOStatus,
		ShopID,
		DestinationAddress,
		UserType
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPOMatrix")]
	private TabControl _TabPOMatrix;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("TabpgResult")]
	private TabPage _TabpgResult;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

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

	[AccessedThroughProperty("lstLineItems")]
	private ListBox _lstLineItems;

	[AccessedThroughProperty("UiCtrlGridBarResults")]
	private uiCtrlGridBar _UiCtrlGridBarResults;

	[AccessedThroughProperty("lstShops")]
	private uiListControl _lstShops;

	[AccessedThroughProperty("lstCodes")]
	private uiListControl _lstCodes;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("cmbVendors")]
	private ComboBox _cmbVendors;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("btnMoveNext")]
	private Button _btnMoveNext;

	[AccessedThroughProperty("TabPgTransactions")]
	private TabPage _TabPgTransactions;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("dtpIssueDate")]
	private DateTimePicker _dtpIssueDate;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("dtpDeliveryDate")]
	private DateTimePicker _dtpDeliveryDate;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("txtRefNo")]
	private TextBox _txtRefNo;

	[AccessedThroughProperty("grpAddProduct")]
	private GroupBox _grpAddProduct;

	[AccessedThroughProperty("txtProduct")]
	private uiCtrlProductCode _txtProduct;

	[AccessedThroughProperty("chkShowProductDetail")]
	private CheckBox _chkShowProductDetail;

	[AccessedThroughProperty("txtPoNo")]
	private TextBox _txtPoNo;

	[AccessedThroughProperty("grpPONo")]
	private GroupBox _grpPONo;

	[AccessedThroughProperty("grpPrintOption")]
	private GroupBox _grpPrintOption;

	[AccessedThroughProperty("chkShowProductPrice")]
	private CheckBox _chkShowProductPrice;

	[AccessedThroughProperty("chkShowProductPicture")]
	private CheckBox _chkShowProductPicture;

	[AccessedThroughProperty("grdResults")]
	private GridEX _grdResults;

	[AccessedThroughProperty("grpAllDates")]
	private GroupBox _grpAllDates;

	[AccessedThroughProperty("dtpFirst")]
	private DateTimePicker _dtpFirst;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("dtpEnd")]
	private DateTimePicker _dtpEnd;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("GroupBox16")]
	private GroupBox _GroupBox16;

	[AccessedThroughProperty("cmbSupplier")]
	private ComboBox _cmbSupplier;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("chkViewAll")]
	private CheckBox _chkViewAll;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("grdAll")]
	private GridEX _grdAll;

	[AccessedThroughProperty("UiCtrlGridBarAll")]
	private uiCtrlGridBar _UiCtrlGridBarAll;

	[AccessedThroughProperty("cmbLineItems")]
	private ComboBox _cmbLineItems;

	[AccessedThroughProperty("btnHideShow")]
	private Button _btnHideShow;

	[AccessedThroughProperty("UiCtrlAddSupplier1")]
	private uiCtrlAddSupplier _UiCtrlAddSupplier1;

	[AccessedThroughProperty("UiCtrlScreenLock1")]
	private uiCtrlScreenLock _UiCtrlScreenLock1;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("grpHolding")]
	private GroupBox _grpHolding;

	[AccessedThroughProperty("btnHIRetrieve")]
	private Button _btnHIRetrieve;

	[AccessedThroughProperty("btnHold")]
	private Button _btnHold;

	[AccessedThroughProperty("timerForHolding")]
	private Timer _timerForHolding;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("btnCheckSizes")]
	private Button _btnCheckSizes;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnPrintCRR")]
	private ToolStripMenuItem _btnPrintCRR;

	[AccessedThroughProperty("btnPrintPOmatrixFixed")]
	private ToolStripMenuItem _btnPrintPOmatrixFixed;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnDefProducts")]
	private ToolStripMenuItem _btnDefProducts;

	[AccessedThroughProperty("btnGRN")]
	private ToolStripMenuItem _btnGRN;

	[AccessedThroughProperty("btnGRNMatarix")]
	private ToolStripMenuItem _btnGRNMatarix;

	[AccessedThroughProperty("btnSupplier")]
	private ToolStripMenuItem _btnSupplier;

	[AccessedThroughProperty("btnPO")]
	private ToolStripMenuItem _btnPO;

	[AccessedThroughProperty("btnUser")]
	private ToolStripMenuItem _btnUser;

	[AccessedThroughProperty("btnGroupRights")]
	private ToolStripMenuItem _btnGroupRights;

	[AccessedThroughProperty("chkAllDates")]
	private CheckBox _chkAllDates;

	private NameValueCollection mobjControlList;

	private List<PurchaseOrder> mobjModels;

	private PurchaseOrder mobjModel;

	private bool EditablePOM;

	private bool ChangePOMStatus;

	private global::Utility.Utility.EnumDataMode LastMode;

	private bool DatalogEntery;

	private string CurrentFile;

	private string FilePath;

	private int time;

	private bool temp;

	private string TempFileMaster;

	private string TempFileDetail;

	private SMSConfigurationDAL objdall;

	internal virtual TabControl TabPOMatrix
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPOMatrix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabPOMatrix_Selecting;
			if (_TabPOMatrix != null)
			{
				_TabPOMatrix.Selecting -= value2;
			}
			_TabPOMatrix = value;
			if (_TabPOMatrix != null)
			{
				_TabPOMatrix.Selecting += value2;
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

	internal virtual TabPage TabpgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgResult = value;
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
			EventHandler value2 = GroupBox6_Enter;
			if (_GroupBox6 != null)
			{
				_GroupBox6.Enter -= value2;
			}
			_GroupBox6 = value;
			if (_GroupBox6 != null)
			{
				_GroupBox6.Enter += value2;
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

	internal virtual ListBox lstLineItems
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
			EventHandler value2 = lstLineItems_SelectedIndexChanged;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChanged -= value2;
			}
			_lstLineItems = value;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBarResults
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBarResults;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBarResults = value;
		}
	}

	internal virtual uiListControl lstShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShops = value;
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

	internal virtual ComboBox cmbVendors
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbVendors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = cmbVendors_Validating;
			KeyEventHandler value3 = cmbVendors_KeyDown;
			if (_cmbVendors != null)
			{
				_cmbVendors.Validating -= value2;
				_cmbVendors.KeyDown -= value3;
			}
			_cmbVendors = value;
			if (_cmbVendors != null)
			{
				_cmbVendors.Validating += value2;
				_cmbVendors.KeyDown += value3;
			}
		}
	}

	internal virtual TextBox txtAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAddress = value;
		}
	}

	internal virtual Button btnMoveNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMoveNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMoveNext_Click;
			if (_btnMoveNext != null)
			{
				_btnMoveNext.Click -= value2;
			}
			_btnMoveNext = value;
			if (_btnMoveNext != null)
			{
				_btnMoveNext.Click += value2;
			}
		}
	}

	internal virtual TabPage TabPgTransactions
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgTransactions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgTransactions = value;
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

	internal virtual DateTimePicker dtpIssueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpIssueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpIssueDate = value;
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

	internal virtual DateTimePicker dtpDeliveryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDeliveryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDeliveryDate = value;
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

	internal virtual TextBox txtRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRefNo = value;
		}
	}

	internal virtual GroupBox grpAddProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAddProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAddProduct = value;
		}
	}

	internal virtual uiCtrlProductCode txtProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			if (_txtProduct != null)
			{
				_txtProduct.GetProduct -= obj;
			}
			_txtProduct = value;
			if (_txtProduct != null)
			{
				_txtProduct.GetProduct += obj;
			}
		}
	}

	internal virtual CheckBox chkShowProductDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowProductDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowProductDetail_CheckedChanged;
			if (_chkShowProductDetail != null)
			{
				_chkShowProductDetail.CheckedChanged -= value2;
			}
			_chkShowProductDetail = value;
			if (_chkShowProductDetail != null)
			{
				_chkShowProductDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtPoNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPoNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPoNo = value;
		}
	}

	internal virtual GroupBox grpPONo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPONo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPONo = value;
		}
	}

	internal virtual GroupBox grpPrintOption
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPrintOption;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPrintOption = value;
		}
	}

	internal virtual CheckBox chkShowProductPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowProductPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowProductPrice = value;
		}
	}

	internal virtual CheckBox chkShowProductPicture
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowProductPicture;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowProductPicture = value;
		}
	}

	internal virtual GridEX grdResults
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdResults;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdResults_UpdatingCell;
			RowLoadEventHandler value3 = grdAll_LoadingRow;
			EventHandler value4 = grdResults_RowCountChanged;
			ColumnActionEventHandler value5 = grdResults_ColumnButtonClick;
			RowActionEventHandler value6 = grdDtlRecords_RowDoubleClick;
			if (_grdResults != null)
			{
				_grdResults.UpdatingCell -= value2;
				_grdResults.LoadingRow -= value3;
				_grdResults.RowCountChanged -= value4;
				_grdResults.ColumnButtonClick -= value5;
				_grdResults.RowDoubleClick -= value6;
			}
			_grdResults = value;
			if (_grdResults != null)
			{
				_grdResults.UpdatingCell += value2;
				_grdResults.LoadingRow += value3;
				_grdResults.RowCountChanged += value4;
				_grdResults.ColumnButtonClick += value5;
				_grdResults.RowDoubleClick += value6;
			}
		}
	}

	internal virtual GroupBox grpAllDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAllDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAllDates = value;
		}
	}

	internal virtual DateTimePicker dtpFirst
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpFirst_ValueChanged;
			if (_dtpFirst != null)
			{
				_dtpFirst.ValueChanged -= value2;
			}
			_dtpFirst = value;
			if (_dtpFirst != null)
			{
				_dtpFirst.ValueChanged += value2;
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

	internal virtual DateTimePicker dtpEnd
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpFirst_ValueChanged;
			if (_dtpEnd != null)
			{
				_dtpEnd.ValueChanged -= value2;
			}
			_dtpEnd = value;
			if (_dtpEnd != null)
			{
				_dtpEnd.ValueChanged += value2;
			}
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

	internal virtual GroupBox GroupBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox15 = value;
		}
	}

	internal virtual GroupBox GroupBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox16 = value;
		}
	}

	internal virtual ComboBox cmbSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbSupplier_KeyDown;
			EventHandler value3 = cmbSupplier_SelectedIndexChanged;
			if (_cmbSupplier != null)
			{
				_cmbSupplier.KeyDown -= value2;
				_cmbSupplier.SelectedIndexChanged -= value3;
			}
			_cmbSupplier = value;
			if (_cmbSupplier != null)
			{
				_cmbSupplier.KeyDown += value2;
				_cmbSupplier.SelectedIndexChanged += value3;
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

	internal virtual CheckBox chkViewAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkViewAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkViewAll_CheckedChanged;
			if (_chkViewAll != null)
			{
				_chkViewAll.CheckedChanged -= value2;
			}
			_chkViewAll = value;
			if (_chkViewAll != null)
			{
				_chkViewAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox17 = value;
		}
	}

	internal virtual GridEX grdAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdAll_ColumnButtonClick;
			EventHandler value3 = grdAll_SelectionChanged;
			RowActionEventHandler value4 = grdAll_RowDoubleClick;
			if (_grdAll != null)
			{
				_grdAll.ColumnButtonClick -= value2;
				_grdAll.SelectionChanged -= value3;
				_grdAll.RowDoubleClick -= value4;
			}
			_grdAll = value;
			if (_grdAll != null)
			{
				_grdAll.ColumnButtonClick += value2;
				_grdAll.SelectionChanged += value3;
				_grdAll.RowDoubleClick += value4;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBarAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBarAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBarAll = value;
		}
	}

	internal virtual ComboBox cmbLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLineItems = value;
		}
	}

	internal virtual Button btnHideShow
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHideShow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHideShow_Click;
			if (_btnHideShow != null)
			{
				_btnHideShow.Click -= value2;
			}
			_btnHideShow = value;
			if (_btnHideShow != null)
			{
				_btnHideShow.Click += value2;
			}
		}
	}

	internal virtual uiCtrlAddSupplier UiCtrlAddSupplier1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlAddSupplier1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler obj = UiCtrlAddSupplier1_SupplierAdded;
			if (_UiCtrlAddSupplier1 != null)
			{
				_UiCtrlAddSupplier1.SupplierAdded -= obj;
			}
			_UiCtrlAddSupplier1 = value;
			if (_UiCtrlAddSupplier1 != null)
			{
				_UiCtrlAddSupplier1.SupplierAdded += obj;
			}
		}
	}

	internal virtual uiCtrlScreenLock UiCtrlScreenLock1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlScreenLock1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlScreenLock.OnLogin obj = UiCtrlScreenLock1_GetLogIn;
			if (_UiCtrlScreenLock1 != null)
			{
				_UiCtrlScreenLock1.GetLogIn -= obj;
			}
			_UiCtrlScreenLock1 = value;
			if (_UiCtrlScreenLock1 != null)
			{
				_UiCtrlScreenLock1.GetLogIn += obj;
			}
		}
	}

	internal virtual CheckBox chkHoldProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldProduct_CheckedChanged;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged -= value2;
			}
			_chkHoldProduct = value;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpHolding
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpHolding;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpHolding = value;
		}
	}

	internal virtual Button btnHIRetrieve
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHIRetrieve;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHIRetrieve_Click;
			if (_btnHIRetrieve != null)
			{
				_btnHIRetrieve.Click -= value2;
			}
			_btnHIRetrieve = value;
			if (_btnHIRetrieve != null)
			{
				_btnHIRetrieve.Click += value2;
			}
		}
	}

	internal virtual Button btnHold
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHold_Click;
			if (_btnHold != null)
			{
				_btnHold.Click -= value2;
			}
			_btnHold = value;
			if (_btnHold != null)
			{
				_btnHold.Click += value2;
			}
		}
	}

	internal virtual Timer timerForHolding
	{
		[DebuggerNonUserCode]
		get
		{
			return _timerForHolding;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = timerForHolding_Tick;
			EventHandler value3 = timerForHolding_Disposed;
			if (_timerForHolding != null)
			{
				_timerForHolding.Tick -= value2;
				_timerForHolding.Disposed -= value3;
			}
			_timerForHolding = value;
			if (_timerForHolding != null)
			{
				_timerForHolding.Tick += value2;
				_timerForHolding.Disposed += value3;
			}
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	internal virtual Button btnCheckSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCheckSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCheckSizes_Click;
			if (_btnCheckSizes != null)
			{
				_btnCheckSizes.Click -= value2;
			}
			_btnCheckSizes = value;
			if (_btnCheckSizes != null)
			{
				_btnCheckSizes.Click += value2;
			}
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
			EventHandler value2 = btnReports_ButtonClick;
			if (_btnReports != null)
			{
				_btnReports.ButtonClick -= value2;
			}
			_btnReports = value;
			if (_btnReports != null)
			{
				_btnReports.ButtonClick += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnPrintCRR
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintCRR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintCR_Click;
			if (_btnPrintCRR != null)
			{
				_btnPrintCRR.Click -= value2;
			}
			_btnPrintCRR = value;
			if (_btnPrintCRR != null)
			{
				_btnPrintCRR.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnPrintPOmatrixFixed
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintPOmatrixFixed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintCR_Click;
			if (_btnPrintPOmatrixFixed != null)
			{
				_btnPrintPOmatrixFixed.Click -= value2;
			}
			_btnPrintPOmatrixFixed = value;
			if (_btnPrintPOmatrixFixed != null)
			{
				_btnPrintPOmatrixFixed.Click += value2;
			}
		}
	}

	internal virtual ToolStrip ToolStrip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip2 = value;
		}
	}

	internal virtual ToolStripSplitButton ToolStripSplitButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSplitButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSplitButton1 = value;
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

	internal virtual ToolStripMenuItem btnGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGRN_Click;
			if (_btnGRN != null)
			{
				_btnGRN.Click -= value2;
			}
			_btnGRN = value;
			if (_btnGRN != null)
			{
				_btnGRN.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnGRNMatarix
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGRNMatarix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGRNMatarix_Click;
			if (_btnGRNMatarix != null)
			{
				_btnGRNMatarix.Click -= value2;
			}
			_btnGRNMatarix = value;
			if (_btnGRNMatarix != null)
			{
				_btnGRNMatarix.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSupplier_Click;
			if (_btnSupplier != null)
			{
				_btnSupplier.Click -= value2;
			}
			_btnSupplier = value;
			if (_btnSupplier != null)
			{
				_btnSupplier.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPO_Click;
			if (_btnPO != null)
			{
				_btnPO.Click -= value2;
			}
			_btnPO = value;
			if (_btnPO != null)
			{
				_btnPO.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUser_Click;
			if (_btnUser != null)
			{
				_btnUser.Click -= value2;
			}
			_btnUser = value;
			if (_btnUser != null)
			{
				_btnUser.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnGroupRights
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGroupRights;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGroupRights_Click;
			if (_btnGroupRights != null)
			{
				_btnGroupRights.Click -= value2;
			}
			_btnGroupRights = value;
			if (_btnGroupRights != null)
			{
				_btnGroupRights.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkAllDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAllDates_CheckedChanged;
			EventHandler value3 = chkAllDates_CheckedChanged;
			if (_chkAllDates != null)
			{
				_chkAllDates.CheckStateChanged -= value2;
				_chkAllDates.CheckedChanged -= value3;
			}
			_chkAllDates = value;
			if (_chkAllDates != null)
			{
				_chkAllDates.CheckStateChanged += value2;
				_chkAllDates.CheckedChanged += value3;
			}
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
		this.components = new System.ComponentModel.Container();
		this.TabPOMatrix = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.cmbLineItems = new System.Windows.Forms.ComboBox();
		this.btnMoveNext = new System.Windows.Forms.Button();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.lstShops = new Candela.uiListControl();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lstCodes = new Candela.uiListControl();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.UiCtrlAddSupplier1 = new Candela.uiCtrlAddSupplier();
		this.cmbVendors = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lstLineItems = new System.Windows.Forms.ListBox();
		this.TabpgResult = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.btnCheckSizes = new System.Windows.Forms.Button();
		this.grpPONo = new System.Windows.Forms.GroupBox();
		this.txtPoNo = new System.Windows.Forms.TextBox();
		this.grpAddProduct = new System.Windows.Forms.GroupBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.txtProduct = new Candela.uiCtrlProductCode();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.txtRefNo = new System.Windows.Forms.TextBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.dtpIssueDate = new System.Windows.Forms.DateTimePicker();
		this.grpPrintOption = new System.Windows.Forms.GroupBox();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnPrintCRR = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPrintPOmatrixFixed = new System.Windows.Forms.ToolStripMenuItem();
		this.chkShowProductPrice = new System.Windows.Forms.CheckBox();
		this.chkShowProductPicture = new System.Windows.Forms.CheckBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.btnHideShow = new System.Windows.Forms.Button();
		this.grdResults = new Janus.Windows.GridEX.GridEX();
		this.chkShowProductDetail = new System.Windows.Forms.CheckBox();
		this.UiCtrlGridBarResults = new Candela.uiCtrlGridBar();
		this.TabPgTransactions = new System.Windows.Forms.TabPage();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.grdAll = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBarAll = new Candela.uiCtrlGridBar();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.chkViewAll = new System.Windows.Forms.CheckBox();
		this.GroupBox16 = new System.Windows.Forms.GroupBox();
		this.cmbSupplier = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.grpAllDates = new System.Windows.Forms.GroupBox();
		this.chkAllDates = new System.Windows.Forms.CheckBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpEnd = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFirst = new System.Windows.Forms.DateTimePicker();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnSupplier = new System.Windows.Forms.ToolStripMenuItem();
		this.btnDefProducts = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGRN = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGRNMatarix = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPO = new System.Windows.Forms.ToolStripMenuItem();
		this.btnUser = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGroupRights = new System.Windows.Forms.ToolStripMenuItem();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.grpHolding = new System.Windows.Forms.GroupBox();
		this.btnHIRetrieve = new System.Windows.Forms.Button();
		this.btnHold = new System.Windows.Forms.Button();
		this.UiCtrlScreenLock1 = new Candela.uiCtrlScreenLock();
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
		this.timerForHolding = new System.Windows.Forms.Timer(this.components);
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.TabPOMatrix.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabpgResult.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.grpPONo.SuspendLayout();
		this.grpAddProduct.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.grpPrintOption.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdResults).BeginInit();
		this.TabPgTransactions.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAll).BeginInit();
		this.GroupBox15.SuspendLayout();
		this.GroupBox16.SuspendLayout();
		this.grpAllDates.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.grpHolding.SuspendLayout();
		this.SuspendLayout();
		this.TabPOMatrix.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabPOMatrix.Controls.Add(this.TabPgCriteria);
		this.TabPOMatrix.Controls.Add(this.TabpgResult);
		this.TabPOMatrix.Controls.Add(this.TabPgTransactions);
		System.Windows.Forms.TabControl tabPOMatrix = this.TabPOMatrix;
		System.Drawing.Point location = new System.Drawing.Point(3, 0);
		tabPOMatrix.Location = location;
		System.Windows.Forms.TabControl tabPOMatrix2 = this.TabPOMatrix;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPOMatrix2.Margin = margin;
		this.TabPOMatrix.Name = "TabPOMatrix";
		System.Windows.Forms.TabControl tabPOMatrix3 = this.TabPOMatrix;
		location = new System.Drawing.Point(0, 0);
		tabPOMatrix3.Padding = location;
		this.TabPOMatrix.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPOMatrix4 = this.TabPOMatrix;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabPOMatrix4.Size = size;
		this.TabPOMatrix.TabIndex = 0;
		this.TabPgCriteria.Controls.Add(this.cmbLineItems);
		this.TabPgCriteria.Controls.Add(this.btnMoveNext);
		this.TabPgCriteria.Controls.Add(this.GroupBox5);
		this.TabPgCriteria.Controls.Add(this.GroupBox2);
		this.TabPgCriteria.Controls.Add(this.GroupBox4);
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
		size = new System.Drawing.Size(1020, 530);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.cmbLineItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbLineItems.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbLineItems;
		location = new System.Drawing.Point(945, 482);
		comboBox.Location = location;
		this.cmbLineItems.Name = "cmbLineItems";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbLineItems;
		size = new System.Drawing.Size(64, 21);
		comboBox2.Size = size;
		this.cmbLineItems.TabIndex = 1;
		this.cmbLineItems.Visible = false;
		this.btnMoveNext.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.Button button = this.btnMoveNext;
		location = new System.Drawing.Point(658, 482);
		button.Location = location;
		this.btnMoveNext.Name = "btnMoveNext";
		System.Windows.Forms.Button button2 = this.btnMoveNext;
		size = new System.Drawing.Size(154, 41);
		button2.Size = size;
		this.btnMoveNext.TabIndex = 5;
		this.btnMoveNext.Tag = "";
		this.btnMoveNext.Text = "Move Next >>>>";
		this.btnMoveNext.UseVisualStyleBackColor = true;
		this.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox5.Controls.Add(this.lstShops);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox5;
		location = new System.Drawing.Point(658, 3);
		groupBox.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox5;
		size = new System.Drawing.Size(358, 449);
		groupBox2.Size = size;
		this.GroupBox5.TabIndex = 2;
		this.GroupBox5.TabStop = false;
		this.lstShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShops.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lstShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShops.BackColor = System.Drawing.Color.Transparent;
		this.lstShops.disableWhenChecked = false;
		this.lstShops.FBREnabled = false;
		this.lstShops.HeadingLabelName = null;
		this.lstShops.HeadingText = "Shops Info";
		Candela.uiListControl obj = this.lstShops;
		location = new System.Drawing.Point(8, 13);
		obj.Location = location;
		Candela.uiListControl obj2 = this.lstShops;
		margin = new System.Windows.Forms.Padding(4);
		obj2.Margin = margin;
		this.lstShops.Name = "lstShops";
		this.lstShops.OnlyActiveShops = false;
		this.lstShops.OnlyReplicatedShops = false;
		this.lstShops.ShopOwnerID = null;
		this.lstShops.ShowAddNewButton = false;
		this.lstShops.ShowFilterButton = true;
		this.lstShops.ShowInverse = true;
		this.lstShops.ShowMagnifierButton = false;
		this.lstShops.ShowNoCheck = false;
		this.lstShops.ShowResetAllButton = false;
		this.lstShops.ShowSelectall = true;
		Candela.uiListControl obj3 = this.lstShops;
		size = new System.Drawing.Size(343, 430);
		obj3.Size = size;
		this.lstShops.TabIndex = 0;
		this.lstShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox2.Controls.Add(this.lstCodes);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(279, 3);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(373, 449);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.lstCodes.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCodes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lstCodes.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCodes.BackColor = System.Drawing.Color.Transparent;
		this.lstCodes.disableWhenChecked = false;
		this.lstCodes.FBREnabled = false;
		this.lstCodes.HeadingLabelName = null;
		this.lstCodes.HeadingText = "Products Info";
		Candela.uiListControl obj4 = this.lstCodes;
		location = new System.Drawing.Point(6, 13);
		obj4.Location = location;
		Candela.uiListControl obj5 = this.lstCodes;
		margin = new System.Windows.Forms.Padding(4);
		obj5.Margin = margin;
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
		Candela.uiListControl obj6 = this.lstCodes;
		size = new System.Drawing.Size(360, 426);
		obj6.Size = size;
		this.lstCodes.TabIndex = 0;
		this.lstCodes.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.txtAddress);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(279, 458);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(373, 65);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 4;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Destination Address";
		System.Windows.Forms.TextBox textBox = this.txtAddress;
		location = new System.Drawing.Point(9, 18);
		textBox.Location = location;
		this.txtAddress.MaxLength = 100;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox2 = this.txtAddress;
		size = new System.Drawing.Size(357, 41);
		textBox2.Size = size;
		this.txtAddress.TabIndex = 0;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.UiCtrlAddSupplier1);
		this.GroupBox3.Controls.Add(this.cmbVendors);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(8, 458);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(265, 65);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 3;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Vendors Option";
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier2 = this.UiCtrlAddSupplier1;
		location = new System.Drawing.Point(235, 29);
		uiCtrlAddSupplier2.Location = location;
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier3 = this.UiCtrlAddSupplier1;
		margin = new System.Windows.Forms.Padding(4);
		uiCtrlAddSupplier3.Margin = margin;
		this.UiCtrlAddSupplier1.Name = "UiCtrlAddSupplier1";
		Candela.uiCtrlAddSupplier uiCtrlAddSupplier4 = this.UiCtrlAddSupplier1;
		size = new System.Drawing.Size(20, 20);
		uiCtrlAddSupplier4.Size = size;
		this.UiCtrlAddSupplier1.SupplierCombo = this.cmbVendors;
		this.UiCtrlAddSupplier1.TabIndex = 21;
		this.cmbVendors.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbVendors.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cmbVendors.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbVendors;
		location = new System.Drawing.Point(6, 29);
		comboBox3.Location = location;
		this.cmbVendors.Name = "cmbVendors";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbVendors;
		size = new System.Drawing.Size(224, 21);
		comboBox4.Size = size;
		this.cmbVendors.TabIndex = 0;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox1.Controls.Add(this.lstLineItems);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(8, 3);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(265, 449);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Line Items";
		this.lstLineItems.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lstLineItems.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.lstLineItems;
		location = new System.Drawing.Point(6, 17);
		listBox.Location = location;
		this.lstLineItems.Name = "lstLineItems";
		System.Windows.Forms.ListBox listBox2 = this.lstLineItems;
		size = new System.Drawing.Size(250, 420);
		listBox2.Size = size;
		this.lstLineItems.TabIndex = 0;
		this.TabpgResult.Controls.Add(this.GroupBox6);
		this.TabpgResult.Controls.Add(this.GroupBox7);
		System.Windows.Forms.TabPage tabpgResult = this.TabpgResult;
		location = new System.Drawing.Point(4, 22);
		tabpgResult.Location = location;
		this.TabpgResult.Name = "TabpgResult";
		System.Windows.Forms.TabPage tabpgResult2 = this.TabpgResult;
		margin = new System.Windows.Forms.Padding(3);
		tabpgResult2.Padding = margin;
		System.Windows.Forms.TabPage tabpgResult3 = this.TabpgResult;
		size = new System.Drawing.Size(1020, 530);
		tabpgResult3.Size = size;
		this.TabpgResult.TabIndex = 1;
		this.TabpgResult.Text = "Results";
		this.TabpgResult.UseVisualStyleBackColor = true;
		this.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox6.Controls.Add(this.btnCheckSizes);
		this.GroupBox6.Controls.Add(this.grpPONo);
		this.GroupBox6.Controls.Add(this.grpAddProduct);
		this.GroupBox6.Controls.Add(this.GroupBox10);
		this.GroupBox6.Controls.Add(this.GroupBox9);
		this.GroupBox6.Controls.Add(this.GroupBox8);
		this.GroupBox6.Controls.Add(this.grpPrintOption);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox6;
		location = new System.Drawing.Point(7, 6);
		groupBox11.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox6;
		size = new System.Drawing.Size(1006, 110);
		groupBox12.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Purchase Order";
		System.Windows.Forms.Button button3 = this.btnCheckSizes;
		location = new System.Drawing.Point(837, 76);
		button3.Location = location;
		this.btnCheckSizes.Name = "btnCheckSizes";
		System.Windows.Forms.Button button4 = this.btnCheckSizes;
		size = new System.Drawing.Size(127, 23);
		button4.Size = size;
		this.btnCheckSizes.TabIndex = 5;
		this.btnCheckSizes.Text = "Check Available Sizes";
		this.btnCheckSizes.UseVisualStyleBackColor = true;
		this.grpPONo.Controls.Add(this.txtPoNo);
		System.Windows.Forms.GroupBox groupBox13 = this.grpPONo;
		location = new System.Drawing.Point(482, 19);
		groupBox13.Location = location;
		this.grpPONo.Name = "grpPONo";
		System.Windows.Forms.GroupBox groupBox14 = this.grpPONo;
		size = new System.Drawing.Size(117, 80);
		groupBox14.Size = size;
		this.grpPONo.TabIndex = 4;
		this.grpPONo.TabStop = false;
		this.grpPONo.Text = "PO No.";
		this.grpPONo.Visible = false;
		this.txtPoNo.Enabled = false;
		this.txtPoNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtPoNo;
		location = new System.Drawing.Point(8, 22);
		textBox3.Location = location;
		this.txtPoNo.Multiline = true;
		this.txtPoNo.Name = "txtPoNo";
		this.txtPoNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtPoNo;
		size = new System.Drawing.Size(100, 42);
		textBox4.Size = size;
		this.txtPoNo.TabIndex = 5;
		this.txtPoNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.grpAddProduct.Controls.Add(this.chkHoldProduct);
		this.grpAddProduct.Controls.Add(this.txtProduct);
		System.Windows.Forms.GroupBox groupBox15 = this.grpAddProduct;
		location = new System.Drawing.Point(6, 65);
		groupBox15.Location = location;
		this.grpAddProduct.Name = "grpAddProduct";
		System.Windows.Forms.GroupBox groupBox16 = this.grpAddProduct;
		size = new System.Drawing.Size(264, 41);
		groupBox16.Size = size;
		this.grpAddProduct.TabIndex = 2;
		this.grpAddProduct.TabStop = false;
		this.grpAddProduct.Text = "Add Product";
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHoldProduct;
		location = new System.Drawing.Point(210, 18);
		checkBox.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHoldProduct;
		size = new System.Drawing.Size(48, 17);
		checkBox2.Size = size;
		this.chkHoldProduct.TabIndex = 5;
		this.chkHoldProduct.Text = "Hold";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		this.txtProduct.AllowHold = false;
		this.txtProduct.AllowiWeightBarCodeScanning = false;
		this.txtProduct.ApplyLineItemFilter = false;
		this.txtProduct.BarcodeType = "";
		this.txtProduct.batchNo = "";
		this.txtProduct.ClearAfterSelection = true;
		this.txtProduct.CombinitionCode = "";
		this.txtProduct.CombinitionID = 0;
		this.txtProduct.CombinitionName = "";
		this.txtProduct.CompleteLengthWhenEmpty = true;
		this.txtProduct.ConFactor = 1.0;
		this.txtProduct.CostPrice = 0.0;
		this.txtProduct.CustomerBarCodeEnabled = false;
		this.txtProduct.EditMask = "";
		this.txtProduct.EnableMissedSale = false;
		this.txtProduct.EnableProductCodeSecurity = false;
		this.txtProduct.FilterByLineItemCombo = this.cmbLineItems;
		this.txtProduct.HSCode = "";
		this.txtProduct.IsLoyaltyClubItem = false;
		this.txtProduct.IsNestedBarcode = false;
		this.txtProduct.IsNewRecord = false;
		this.txtProduct.IsOneLoadLineItem = false;
		this.txtProduct.IsWeightedBarcode = false;
		this.txtProduct.KeepFocus = true;
		this.txtProduct.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProduct.LastSelectedLineItem = null;
		this.txtProduct.LineItemID = 0;
		this.txtProduct.LineItemName = "";
		Candela.uiCtrlProductCode obj7 = this.txtProduct;
		location = new System.Drawing.Point(7, 16);
		obj7.Location = location;
		this.txtProduct.Name = "txtProduct";
		this.txtProduct.NestedBarcodeID = 0L;
		this.txtProduct.NestedBarcodePackQty = 0.0;
		this.txtProduct.NewMode = false;
		this.txtProduct.NotForDiscount = false;
		this.txtProduct.Price = 0.0;
		this.txtProduct.ProdControl = null;
		this.txtProduct.ProductCode = "";
		this.txtProduct.ProductCombinitionID = 0;
		this.txtProduct.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtProduct.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProduct.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProduct.ProductID = 0;
		this.txtProduct.ProductItemID = 0;
		this.txtProduct.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProduct.Remarks = "";
		this.txtProduct.RFIDProduct = false;
		this.txtProduct.RFIDScanned = true;
		this.txtProduct.RFIDWhere = false;
		this.txtProduct.RRP = 0.0;
		this.txtProduct.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProduct.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj8 = this.txtProduct;
		size = new System.Drawing.Size(183, 20);
		obj8.Size = size;
		this.txtProduct.SizeCode = "";
		this.txtProduct.SizeID = 0;
		this.txtProduct.SizeName = "";
		this.txtProduct.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProduct.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtProduct.Stock = 0.0;
		this.txtProduct.SupplierID = "";
		this.txtProduct.TabIndex = 0;
		this.txtProduct.Tag = "";
		this.txtProduct.Tax_at_Retail_Price = false;
		this.txtProduct.Unit = "";
		this.txtProduct.UsingForSessions = false;
		this.txtProduct.VAT = 0.0;
		this.txtProduct.VatType = "";
		this.txtProduct.VatValue = 0.0;
		this.txtProduct.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.GroupBox10.Controls.Add(this.txtRefNo);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox10;
		location = new System.Drawing.Point(276, 65);
		groupBox17.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox10;
		size = new System.Drawing.Size(200, 41);
		groupBox18.Size = size;
		this.GroupBox10.TabIndex = 3;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "Ref. No";
		System.Windows.Forms.TextBox textBox5 = this.txtRefNo;
		location = new System.Drawing.Point(7, 14);
		textBox5.Location = location;
		this.txtRefNo.MaxLength = 50;
		this.txtRefNo.Name = "txtRefNo";
		System.Windows.Forms.TextBox textBox6 = this.txtRefNo;
		size = new System.Drawing.Size(187, 20);
		textBox6.Size = size;
		this.txtRefNo.TabIndex = 0;
		this.GroupBox9.Controls.Add(this.dtpDeliveryDate);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox9;
		location = new System.Drawing.Point(276, 18);
		groupBox19.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox9;
		size = new System.Drawing.Size(200, 41);
		groupBox20.Size = size;
		this.GroupBox9.TabIndex = 1;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Delivery Date";
		this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDeliveryDate;
		location = new System.Drawing.Point(37, 15);
		dateTimePicker.Location = location;
		this.dtpDeliveryDate.Name = "dtpDeliveryDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDeliveryDate;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker2.Size = size;
		this.dtpDeliveryDate.TabIndex = 0;
		this.GroupBox8.Controls.Add(this.dtpIssueDate);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox8;
		location = new System.Drawing.Point(6, 18);
		groupBox21.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox8;
		size = new System.Drawing.Size(264, 41);
		groupBox22.Size = size;
		this.GroupBox8.TabIndex = 0;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "IssueDate";
		this.dtpIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpIssueDate;
		location = new System.Drawing.Point(36, 15);
		dateTimePicker3.Location = location;
		this.dtpIssueDate.Name = "dtpIssueDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpIssueDate;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker4.Size = size;
		this.dtpIssueDate.TabIndex = 0;
		this.grpPrintOption.Controls.Add(this.ToolStrip1);
		this.grpPrintOption.Controls.Add(this.chkShowProductPrice);
		this.grpPrintOption.Controls.Add(this.chkShowProductPicture);
		System.Windows.Forms.GroupBox groupBox23 = this.grpPrintOption;
		location = new System.Drawing.Point(605, 19);
		groupBox23.Location = location;
		this.grpPrintOption.Name = "grpPrintOption";
		System.Windows.Forms.GroupBox groupBox24 = this.grpPrintOption;
		size = new System.Drawing.Size(218, 80);
		groupBox24.Size = size;
		this.grpPrintOption.TabIndex = 4;
		this.grpPrintOption.TabStop = false;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		size = new System.Drawing.Size(20, 20);
		toolStrip.ImageScalingSize = size;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		location = new System.Drawing.Point(142, 21);
		toolStrip2.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip3 = this.ToolStrip1;
		size = new System.Drawing.Size(63, 39);
		toolStrip3.Size = size;
		this.ToolStrip1.TabIndex = 55;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.btnPrintCRR, this.btnPrintPOmatrixFixed });
		this.btnReports.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(60, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Tag = "btnPrintCR";
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnReports.ToolTipText = "PO Matrix Report";
		this.btnPrintCRR.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrintCRR.Name = "btnPrintCRR";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnPrintCRR;
		size = new System.Drawing.Size(195, 22);
		toolStripMenuItem.Size = size;
		this.btnPrintCRR.Text = "PO Matrix Report";
		this.btnPrintCRR.Visible = false;
		this.btnPrintPOmatrixFixed.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrintPOmatrixFixed.Name = "btnPrintPOmatrixFixed";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnPrintPOmatrixFixed;
		size = new System.Drawing.Size(195, 22);
		toolStripMenuItem2.Size = size;
		this.btnPrintPOmatrixFixed.Text = "Product Images Report";
		this.chkShowProductPrice.AutoSize = true;
		this.chkShowProductPrice.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.CheckBox checkBox3 = this.chkShowProductPrice;
		location = new System.Drawing.Point(12, 47);
		checkBox3.Location = location;
		this.chkShowProductPrice.Name = "chkShowProductPrice";
		System.Windows.Forms.CheckBox checkBox4 = this.chkShowProductPrice;
		size = new System.Drawing.Size(120, 17);
		checkBox4.Size = size;
		this.chkShowProductPrice.TabIndex = 1;
		this.chkShowProductPrice.Text = "Show Product Price";
		this.chkShowProductPrice.UseVisualStyleBackColor = true;
		this.chkShowProductPicture.AutoSize = true;
		this.chkShowProductPicture.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.CheckBox checkBox5 = this.chkShowProductPicture;
		location = new System.Drawing.Point(12, 24);
		checkBox5.Location = location;
		this.chkShowProductPicture.Name = "chkShowProductPicture";
		System.Windows.Forms.CheckBox checkBox6 = this.chkShowProductPicture;
		size = new System.Drawing.Size(129, 17);
		checkBox6.Size = size;
		this.chkShowProductPicture.TabIndex = 0;
		this.chkShowProductPicture.Text = "Show Product Picture";
		this.chkShowProductPicture.UseVisualStyleBackColor = true;
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.btnHideShow);
		this.GroupBox7.Controls.Add(this.grdResults);
		this.GroupBox7.Controls.Add(this.chkShowProductDetail);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBarResults);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox7;
		location = new System.Drawing.Point(8, 122);
		groupBox25.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox7;
		size = new System.Drawing.Size(1006, 407);
		groupBox26.Size = size;
		this.GroupBox7.TabIndex = 1;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Purchase Order Detail";
		this.btnHideShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnHideShow;
		location = new System.Drawing.Point(6, 19);
		button5.Location = location;
		this.btnHideShow.Name = "btnHideShow";
		System.Windows.Forms.Button button6 = this.btnHideShow;
		size = new System.Drawing.Size(75, 25);
		button6.Size = size;
		this.btnHideShow.TabIndex = 0;
		this.btnHideShow.Text = "Hide 0";
		this.btnHideShow.UseVisualStyleBackColor = true;
		this.grdResults.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdResults.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdResults.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdResults.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.grdResults.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdResults.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdResults;
		location = new System.Drawing.Point(6, 50);
		gridEX.Location = location;
		this.grdResults.Name = "grdResults";
		this.grdResults.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdResults;
		size = new System.Drawing.Size(993, 351);
		gridEX2.Size = size;
		this.grdResults.TabIndex = 2;
		this.grdResults.UpdateMode = Janus.Windows.GridEX.UpdateMode.CellUpdate;
		this.chkShowProductDetail.AutoSize = true;
		this.chkShowProductDetail.Checked = true;
		this.chkShowProductDetail.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox7 = this.chkShowProductDetail;
		location = new System.Drawing.Point(153, -1);
		checkBox7.Location = location;
		this.chkShowProductDetail.Name = "chkShowProductDetail";
		System.Windows.Forms.CheckBox checkBox8 = this.chkShowProductDetail;
		size = new System.Drawing.Size(123, 17);
		checkBox8.Size = size;
		this.chkShowProductDetail.TabIndex = 1;
		this.chkShowProductDetail.Text = "Show Product Detail";
		this.chkShowProductDetail.UseVisualStyleBackColor = true;
		this.UiCtrlGridBarResults.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBarResults = this.UiCtrlGridBarResults;
		location = new System.Drawing.Point(80, 19);
		uiCtrlGridBarResults.Location = location;
		this.UiCtrlGridBarResults.MyGrid = this.grdResults;
		this.UiCtrlGridBarResults.Name = "UiCtrlGridBarResults";
		Candela.uiCtrlGridBar uiCtrlGridBarResults2 = this.UiCtrlGridBarResults;
		size = new System.Drawing.Size(920, 25);
		uiCtrlGridBarResults2.Size = size;
		this.UiCtrlGridBarResults.TabIndex = 1;
		this.TabPgTransactions.Controls.Add(this.GroupBox17);
		this.TabPgTransactions.Controls.Add(this.GroupBox15);
		System.Windows.Forms.TabPage tabPgTransactions = this.TabPgTransactions;
		location = new System.Drawing.Point(4, 22);
		tabPgTransactions.Location = location;
		this.TabPgTransactions.Name = "TabPgTransactions";
		System.Windows.Forms.TabPage tabPgTransactions2 = this.TabPgTransactions;
		size = new System.Drawing.Size(1020, 530);
		tabPgTransactions2.Size = size;
		this.TabPgTransactions.TabIndex = 2;
		this.TabPgTransactions.Text = "Records";
		this.TabPgTransactions.UseVisualStyleBackColor = true;
		this.GroupBox17.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox17.Controls.Add(this.grdAll);
		this.GroupBox17.Controls.Add(this.UiCtrlGridBarAll);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox17;
		location = new System.Drawing.Point(5, 105);
		groupBox27.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox17;
		size = new System.Drawing.Size(1006, 422);
		groupBox28.Size = size;
		this.GroupBox17.TabIndex = 1;
		this.GroupBox17.TabStop = false;
		this.grdAll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAll.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.grdAll.GroupByBoxVisible = false;
		this.grdAll.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAll;
		location = new System.Drawing.Point(6, 50);
		gridEX3.Location = location;
		this.grdAll.Name = "grdAll";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAll;
		size = new System.Drawing.Size(993, 366);
		gridEX4.Size = size;
		this.grdAll.TabIndex = 1;
		this.UiCtrlGridBarAll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBarAll = this.UiCtrlGridBarAll;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBarAll.Location = location;
		this.UiCtrlGridBarAll.MyGrid = this.grdAll;
		this.UiCtrlGridBarAll.Name = "UiCtrlGridBarAll";
		Candela.uiCtrlGridBar uiCtrlGridBarAll2 = this.UiCtrlGridBarAll;
		size = new System.Drawing.Size(995, 25);
		uiCtrlGridBarAll2.Size = size;
		this.UiCtrlGridBarAll.TabIndex = 0;
		this.GroupBox15.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox15.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox15.Controls.Add(this.chkViewAll);
		this.GroupBox15.Controls.Add(this.GroupBox16);
		this.GroupBox15.Controls.Add(this.grpAllDates);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox15;
		location = new System.Drawing.Point(5, 7);
		groupBox29.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox15;
		size = new System.Drawing.Size(1011, 92);
		groupBox30.Size = size;
		this.GroupBox15.TabIndex = 0;
		this.GroupBox15.TabStop = false;
		this.chkViewAll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkViewAll.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkViewAll;
		location = new System.Drawing.Point(939, 66);
		checkBox9.Location = location;
		this.chkViewAll.Name = "chkViewAll";
		System.Windows.Forms.CheckBox checkBox10 = this.chkViewAll;
		size = new System.Drawing.Size(63, 17);
		checkBox10.Size = size;
		this.chkViewAll.TabIndex = 2;
		this.chkViewAll.Text = "View All";
		this.chkViewAll.UseVisualStyleBackColor = true;
		this.GroupBox16.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox16.Controls.Add(this.cmbSupplier);
		this.GroupBox16.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox16;
		location = new System.Drawing.Point(277, 11);
		groupBox31.Location = location;
		this.GroupBox16.Name = "GroupBox16";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox16;
		size = new System.Drawing.Size(265, 72);
		groupBox32.Size = size;
		this.GroupBox16.TabIndex = 1;
		this.GroupBox16.TabStop = false;
		this.cmbSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cmbSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbSupplier;
		location = new System.Drawing.Point(9, 35);
		comboBox5.Location = location;
		this.cmbSupplier.Name = "cmbSupplier";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbSupplier;
		size = new System.Drawing.Size(250, 21);
		comboBox6.Size = size;
		this.cmbSupplier.TabIndex = 1;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(6, 16);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(76, 13);
		label2.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = "Supplier Name";
		this.grpAllDates.BackColor = System.Drawing.SystemColors.Control;
		this.grpAllDates.Controls.Add(this.chkAllDates);
		this.grpAllDates.Controls.Add(this.Label3);
		this.grpAllDates.Controls.Add(this.Label2);
		this.grpAllDates.Controls.Add(this.dtpEnd);
		this.grpAllDates.Controls.Add(this.Label1);
		this.grpAllDates.Controls.Add(this.dtpFirst);
		System.Windows.Forms.GroupBox groupBox33 = this.grpAllDates;
		location = new System.Drawing.Point(6, 11);
		groupBox33.Location = location;
		this.grpAllDates.Name = "grpAllDates";
		System.Windows.Forms.GroupBox groupBox34 = this.grpAllDates;
		size = new System.Drawing.Size(265, 72);
		groupBox34.Size = size;
		this.grpAllDates.TabIndex = 0;
		this.grpAllDates.TabStop = false;
		this.chkAllDates.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkAllDates;
		location = new System.Drawing.Point(6, 0);
		checkBox11.Location = location;
		this.chkAllDates.Name = "chkAllDates";
		System.Windows.Forms.CheckBox checkBox12 = this.chkAllDates;
		size = new System.Drawing.Size(68, 17);
		checkBox12.Size = size;
		this.chkAllDates.TabIndex = 5;
		this.chkAllDates.Text = "All Dates";
		this.chkAllDates.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(124, 34);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "_";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(146, 18);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label6.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "End Date";
		this.dtpEnd.CustomFormat = "dd/MMM/yyyy";
		this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpEnd;
		location = new System.Drawing.Point(143, 36);
		dateTimePicker5.Location = location;
		this.dtpEnd.Name = "dtpEnd";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpEnd;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker6.Size = size;
		this.dtpEnd.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(9, 18);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(52, 13);
		label8.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "First Date";
		this.dtpFirst.CustomFormat = "dd/MMM/yyyy";
		this.dtpFirst.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpFirst;
		location = new System.Drawing.Point(6, 36);
		dateTimePicker7.Location = location;
		this.dtpFirst.Name = "dtpFirst";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpFirst;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker8.Size = size;
		this.dtpFirst.TabIndex = 2;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip4 = this.ToolStrip2;
		location = new System.Drawing.Point(765, 6);
		toolStrip4.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip5 = this.ToolStrip2;
		size = new System.Drawing.Size(61, 39);
		toolStrip5.Size = size;
		this.ToolStrip2.TabIndex = 55;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[7] { this.btnSupplier, this.btnDefProducts, this.btnGRN, this.btnGRNMatarix, this.btnPO, this.btnUser, this.btnGroupRights });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton2 = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton2.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnSupplier.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSupplier.Name = "btnSupplier";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnSupplier;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem3.Size = size;
		this.btnSupplier.Text = "Suppliers";
		this.btnDefProducts.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDefProducts.Name = "btnDefProducts";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnDefProducts;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem4.Size = size;
		this.btnDefProducts.Text = "Product Definition";
		this.btnGRN.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGRN.Name = "btnGRN";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnGRN;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem5.Size = size;
		this.btnGRN.Text = "GRN";
		this.btnGRNMatarix.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGRNMatarix.Name = "btnGRNMatarix";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.btnGRNMatarix;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem6.Size = size;
		this.btnGRNMatarix.Text = "GRN Matrix";
		this.btnPO.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnPO.Name = "btnPO";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7 = this.btnPO;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem7.Size = size;
		this.btnPO.Text = "PO";
		this.btnUser.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnUser.Name = "btnUser";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8 = this.btnUser;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem8.Size = size;
		this.btnUser.Text = "Security Users";
		this.btnGroupRights.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGroupRights.Name = "btnGroupRights";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9 = this.btnGroupRights;
		size = new System.Drawing.Size(171, 22);
		toolStripMenuItem9.Size = size;
		this.btnGroupRights.Text = "Group Rights";
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.ToolStrip2);
		this.Panel1.Controls.Add(this.grpHolding);
		this.Panel1.Controls.Add(this.UiCtrlScreenLock1);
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
		size = new System.Drawing.Size(1027, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
		this.grpHolding.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grpHolding.Controls.Add(this.btnHIRetrieve);
		this.grpHolding.Controls.Add(this.btnHold);
		this.grpHolding.Enabled = false;
		this.grpHolding.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox35 = this.grpHolding;
		location = new System.Drawing.Point(622, 1);
		groupBox35.Location = location;
		this.grpHolding.Name = "grpHolding";
		System.Windows.Forms.GroupBox groupBox36 = this.grpHolding;
		size = new System.Drawing.Size(130, 48);
		groupBox36.Size = size;
		this.grpHolding.TabIndex = 45;
		this.grpHolding.TabStop = false;
		this.grpHolding.Text = "PO Matrix Hold";
		System.Windows.Forms.Button button7 = this.btnHIRetrieve;
		location = new System.Drawing.Point(64, 15);
		button7.Location = location;
		this.btnHIRetrieve.Name = "btnHIRetrieve";
		System.Windows.Forms.Button button8 = this.btnHIRetrieve;
		size = new System.Drawing.Size(60, 29);
		button8.Size = size;
		this.btnHIRetrieve.TabIndex = 25;
		this.btnHIRetrieve.Tag = "";
		this.btnHIRetrieve.Text = "Retrieve";
		this.ToolTip1.SetToolTip(this.btnHIRetrieve, "PO Matrix Retrieve");
		this.btnHIRetrieve.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnHold;
		location = new System.Drawing.Point(6, 15);
		button9.Location = location;
		this.btnHold.Name = "btnHold";
		System.Windows.Forms.Button button10 = this.btnHold;
		size = new System.Drawing.Size(58, 29);
		button10.Size = size;
		this.btnHold.TabIndex = 20;
		this.btnHold.Tag = "";
		this.btnHold.Text = "Hold";
		this.ToolTip1.SetToolTip(this.btnHold, "PO Matrix Hold");
		this.btnHold.UseVisualStyleBackColor = true;
		this.UiCtrlScreenLock1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlScreenLock1.FormName = Candela.uiCtrlScreenLock.EnumFormName.Sales;
		Candela.uiCtrlScreenLock uiCtrlScreenLock2 = this.UiCtrlScreenLock1;
		location = new System.Drawing.Point(905, 2);
		uiCtrlScreenLock2.Location = location;
		Candela.uiCtrlScreenLock uiCtrlScreenLock3 = this.UiCtrlScreenLock1;
		margin = new System.Windows.Forms.Padding(4);
		uiCtrlScreenLock3.Margin = margin;
		this.UiCtrlScreenLock1.Name = "UiCtrlScreenLock1";
		Candela.uiCtrlScreenLock uiCtrlScreenLock4 = this.UiCtrlScreenLock1;
		size = new System.Drawing.Size(54, 44);
		uiCtrlScreenLock4.Size = size;
		this.UiCtrlScreenLock1.TabIndex = 44;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button11 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button11.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button12 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button13.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button14 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button15.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button16 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button17.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button18 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button19.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button20 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button21.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button22 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button23.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button24 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button25 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button25.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button26 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button27.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button28 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button29.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button30 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.timerForHolding.Interval = 1000;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1026, 606);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPOMatrix);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		this.KeyPreview = true;
		this.Name = "frmPOMatrix";
		this.Text = "Purchase Order Matrix";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabPOMatrix.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.TabpgResult.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.grpPONo.ResumeLayout(false);
		this.grpPONo.PerformLayout();
		this.grpAddProduct.ResumeLayout(false);
		this.grpAddProduct.PerformLayout();
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.grpPrintOption.ResumeLayout(false);
		this.grpPrintOption.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdResults).EndInit();
		this.TabPgTransactions.ResumeLayout(false);
		this.GroupBox17.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAll).EndInit();
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox15.PerformLayout();
		this.GroupBox16.ResumeLayout(false);
		this.GroupBox16.PerformLayout();
		this.grpAllDates.ResumeLayout(false);
		this.grpAllDates.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.grpHolding.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, grdResults.Name, TextCompare: false) == 0)
				{
					foreach (GridEXColumn column in grdResults.RootTable.Columns)
					{
						if (column.Index == 0)
						{
							column.EditType = EditType.NoEdit;
							column.Visible = false;
							column.FormatString = string.Empty;
						}
						else if (column.Index == 3)
						{
							column.Selectable = false;
							column.EditType = EditType.NoEdit;
							column.Visible = false;
							column.FormatString = string.Empty;
						}
						else if (column.Index == 5)
						{
							column.Selectable = false;
							column.EditType = EditType.NoEdit;
							column.Visible = false;
							column.FormatString = string.Empty;
						}
						else if (column.Index == 7)
						{
							column.Selectable = false;
							column.EditType = EditType.NoEdit;
							column.Visible = false;
							column.Caption = "PT";
							column.FormatString = string.Empty;
						}
						else if (column.Index == 8)
						{
							column.Selectable = false;
							column.EditType = EditType.NoEdit;
							column.Visible = false;
							column.FormatString = string.Empty;
						}
						else if (column.Index == 6)
						{
							column.Selectable = false;
							column.EditType = EditType.NoEdit;
							column.Visible = false;
							column.FormatString = string.Empty;
						}
						else if (column.Index == 1)
						{
							column.Selectable = false;
							column.EditType = EditType.NoEdit;
							column.FormatString = string.Empty;
						}
						else if (column.Index == 2)
						{
							column.Selectable = false;
							column.EditType = EditType.NoEdit;
							column.FormatString = string.Empty;
						}
						else if (column.Index == 4)
						{
							column.Selectable = false;
							column.EditType = EditType.NoEdit;
							column.FormatString = string.Empty;
						}
						else if (column.Index == 12)
						{
							column.Selectable = false;
							column.EditType = EditType.NoEdit;
							column.FormatString = string.Empty;
						}
						else if (column.Index == 11)
						{
							column.Visible = false;
							column.EditType = EditType.NoEdit;
							column.FormatString = string.Empty;
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "Total", TextCompare: false) == 0)
						{
							column.EditType = EditType.NoEdit;
							column.Selectable = false;
						}
						else if (column.Index == 9)
						{
							column.EditType = EditType.NoEdit;
							column.Visible = false;
							column.FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						}
						else if (column.Index == 10)
						{
							column.CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
							column.FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
							column.Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
						}
						if (column.Index >= Enum.GetValues(typeof(EnumResultsGrid)).Length)
						{
							if (column.Index < grdResults.RootTable.Columns.Count - 2)
							{
								column.Selectable = true;
								column.CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
							}
							column.AggregateFunction = AggregateFunction.Sum;
							column.TextAlignment = TextAlignment.Far;
							column.FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						}
					}
					if (EditablePOM)
					{
						grdResults.RootTable.Columns[10].Selectable = true;
					}
					else
					{
						grdResults.RootTable.Columns[10].Selectable = false;
					}
					grdResults.RootTable.Columns[grdResults.RootTable.Columns.Count - 1].ButtonStyle = ButtonStyle.ButtonCell;
					grdResults.RootTable.Columns[grdResults.RootTable.Columns.Count - 1].Visible = true;
					grdResults.RootTable.Columns[grdResults.RootTable.Columns.Count - 1].ButtonText = "Delete";
					grdResults.RootTable.Columns[grdResults.RootTable.Columns.Count - 1].AggregateFunction = AggregateFunction.None;
					grdResults.RootTable.Columns[10].MaxLength = 8;
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdResults.Name, grdResults);
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, grdAll.Name, TextCompare: false) != 0)
					{
						return;
					}
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAll", grdAll);
					foreach (GridEXColumn column2 in grdAll.RootTable.Columns)
					{
						column2.FormatString = string.Empty;
						column2.EditType = EditType.NoEdit;
					}
					grdAll.RootTable.Columns[0].Visible = false;
					grdAll.RootTable.Columns[4].Visible = false;
					grdAll.RootTable.Columns[5].Visible = false;
					grdAll.RootTable.Columns[10].Visible = false;
					grdAll.RootTable.Columns[14].Visible = false;
					grdAll.RootTable.Columns[15].Visible = false;
					grdAll.RootTable.Columns[11].Visible = false;
					if (ChangePOMStatus)
					{
						grdAll.RootTable.Columns[13].Visible = true;
					}
					else
					{
						grdAll.RootTable.Columns[13].Visible = false;
					}
					grdAll.RootTable.Columns[13].ButtonStyle = ButtonStyle.ButtonCell;
					grdAll.RootTable.Columns[13].Caption = string.Empty;
					grdAll.RootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
					grdAll.RootTable.Columns[7].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
					grdAll.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
					grdAll.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
					grdAll.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAll.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAll.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAll.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						grdAll.RootTable.Columns[9].Visible = true;
					}
					else
					{
						grdAll.RootTable.Columns[9].Visible = false;
					}
					grdAll.RootTable.Columns[16].Position = 13;
					bool flag = default(bool);
					try
					{
						flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					if (!flag)
					{
						grdAll.RootTable.Columns[16].Visible = false;
					}
					else
					{
						grdAll.RootTable.Columns[16].Visible = true;
					}
					string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
					{
						grdAll.RootTable.Columns[16].Visible = false;
					}
					grdAll.RootTable.Columns[6].Width = 170;
					grdAll.RootTable.Columns[1].Width = 170;
					grdAll.RootTable.Columns[2].Width = 170;
					grdAll.Enabled = true;
					grdAll.Focus();
					grdAll.Row = 0;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	private void CheckFileNumberForButtonDisable()
	{
		int noOFFiles = ModUtlGlobalFunctions.GETNoOFFiles(FilePath, Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
		if (noOFFiles == 0)
		{
			btnHIRetrieve.Enabled = false;
		}
		else
		{
			btnHIRetrieve.Enabled = true;
		}
		if (grpHolding.Text.Contains("["))
		{
			string[] array = grpHolding.Text.Split('[');
			grpHolding.Text = array[0] + "[" + Conversions.ToString(noOFFiles) + "]";
		}
		else
		{
			grpHolding.Text = grpHolding.Text + "[" + Conversions.ToString(noOFFiles) + "]";
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			LastMode = Mode;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				btnHold.Enabled = false;
				btnHIRetrieve.Enabled = false;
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
				btnHold.Enabled = true;
				btnHIRetrieve.Enabled = true;
				CheckFileNumberForButtonDisable();
				grpPrintOption.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
				TabPOMatrix.SelectedTab = TabPgCriteria;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				grpPrintOption.Enabled = true;
				btnHold.Enabled = false;
				btnHIRetrieve.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					btnUpdate.Enabled = true;
					btnCancel.Enabled = false;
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				if (mobjControlList["btnPrint"] == null)
				{
					UiCtrlGridBarAll.btnPrint.Enabled = false;
				}
				else
				{
					UiCtrlGridBarAll.btnPrint.Enabled = true;
				}
				if (mobjControlList["btnExport"] == null)
				{
					UiCtrlGridBarAll.btnExport.Enabled = false;
				}
				else
				{
					UiCtrlGridBarAll.btnExport.Enabled = true;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				grpPrintOption.Enabled = true;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBarResults.btnExport.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBarResults.btnPrint.Enabled = false;
				btnPrintCRR.Enabled = false;
			}
			if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				UiCtrlAddSupplier1.Enabled = false;
			}
			if (mobjControlList["grpHolding"] == null)
			{
				grpHolding.Enabled = false;
			}
			else
			{
				grpHolding.Enabled = true;
			}
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && !global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				UiCtrlAddSupplier1.Enabled = true;
			}
			if (mobjControlList["Disable Date"] != null)
			{
				dtpIssueDate.Enabled = false;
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
		try
		{
			if (IsValidate())
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new PurchaseOrderDAL().Deleted(mobjModel))
				{
					try
					{
						objdall.SendSMS("SMS-POM-003;SMS-POM-006", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName.Contains("Select"), "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?Quantity?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdResults.GetTotal(grdResults.RootTable.Columns["Total"], AggregateFunction.Sum)))), ";?PurchaseOrder?="), mobjModel.po_id.ToString()), ";?SupplierName?="), cmbVendors.Text), ";?PONo?="), mobjModel.po_no), "")), mobjModel.supplier_id);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					GetAllRecords();
					grdAll_SelectionChanged(null, null);
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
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
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			dataTable.Columns.Add("Name", typeof(string), "'(' + [Product Code] + ')   ' + [Line Item Name]");
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Line Item Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			DataView defaultView = dataTable.DefaultView;
			defaultView.Sort = "[Sort Order], Name";
			lstLineItems.DisplayMember = dataTable.Columns["Name"].ColumnName;
			lstLineItems.ValueMember = dataTable.Columns["Line Item ID"].ColumnName;
			lstLineItems.DataSource = defaultView;
			if (lstLineItems.Items.Count > 0)
			{
				lstLineItems.SelectedIndex = 0;
			}
			lstLineItems.HorizontalScrollbar = true;
			cmbLineItems.DisplayMember = dataTable.Columns["Name"].ColumnName;
			cmbLineItems.ValueMember = dataTable.Columns["Line Item ID"].ColumnName;
			cmbLineItems.DataSource = defaultView;
			lstShops.ListItem.DataSource = null;
			lstShops.ListItem.DisplayMember = "Shop";
			lstShops.ListItem.ValueMember = "Shop ID";
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstShops.ListItem.DataSource = dataTable;
			lstShops.ListItem.HorizontalScrollbar = true;
			DataTable all = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cmbVendors.DisplayMember = "Supplier Name";
			cmbVendors.ValueMember = "Supplier ID";
			cmbVendors.DataSource = all;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in all.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
				}
			}
			cmbVendors.AutoCompleteCustomSource = autoCompleteStringCollection;
			cmbSupplier.DisplayMember = "Supplier Name";
			cmbSupplier.ValueMember = "Supplier ID";
			cmbSupplier.DataSource = all.Copy();
			cmbSupplier.AutoCompleteCustomSource = autoCompleteStringCollection;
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
		try
		{
			string[] array = lstShops.SelectedIDs.Split(',');
			mobjModels = new List<PurchaseOrder>();
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			string[] array2 = array;
			foreach (string value in array2)
			{
				PurchaseOrder purchaseOrder = new PurchaseOrder();
				PurchaseOrder purchaseOrder2 = purchaseOrder;
				purchaseOrder2.po_date = Conversions.ToDate(Conversions.ToString(dtpIssueDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
				purchaseOrder2.po_inv_level = "Min";
				purchaseOrder2.supplier_id = Conversions.ToInteger(cmbVendors.SelectedValue);
				purchaseOrder2.status = 1;
				purchaseOrder2.po_type = "PurchaseSS";
				purchaseOrder2.Delivery_Date = dtpDeliveryDate.Value.Date;
				purchaseOrder2.Destination_address = txtAddress.Text.Trim();
				purchaseOrder2.po_ref_no = txtRefNo.Text;
				purchaseOrder2.comments = string.Empty;
				purchaseOrder2.shop_id = Conversions.ToInteger(value);
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					purchaseOrder2.ExchanageRate = ModUtlVariables.ExchangeRate;
				}
				purchaseOrder2.ActivityLog.ShopID = Conversions.ToInteger(value);
				purchaseOrder2.ActivityLog.ScreenTitle = Text;
				purchaseOrder2.ActivityLog.LogGroup = "Purchase";
				purchaseOrder2.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				purchaseOrder2.UserType = Conversions.ToString(Interaction.IIf(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3, "Shop", "HO"));
				GridEXRow[] rows = grdResults.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					if (!(Conversion.Val(gridEXRow.Cells["Total"].Value.ToString()) > 0.0))
					{
						continue;
					}
					foreach (GridEXCell item in (IEnumerable)gridEXRow.Cells)
					{
						if (!((item.Column.Index < Enum.GetValues(typeof(EnumResultsGrid)).Length) | (item.Column.Index == checked(gridEXRow.Cells.Count - 2))) && Conversion.Val(item.Value.ToString()) > 0.0)
						{
							string strSql = "SELECT     tblProductItem.product_item_id       FROM         tblDefProducts INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  INNER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id WHERE     (tblDefProducts.Product_number ='" + gridEXRow.Cells[1].Value.ToString().Split('-')[0] + "')  AND tblDefCombinitions.field_code = '" + gridEXRow.Cells[11].Value.ToString() + "' and (tblDefSizes.field_Code = '" + item.Column.Caption + "')";
							int product_item_id = Conversions.ToInteger(new DALReports().ReturnDataRow(strSql)[0]);
							purchaseOrder2.PODetail = new PurchaseOrderDetail();
							purchaseOrder2.PODetail.product_item_id = product_item_id;
							purchaseOrder2.PODetail.po_qty = Conversion.Val(item.Value.ToString());
							purchaseOrder2.PODetail.Comments = "";
							purchaseOrder2.PODetail.Purchase_Unit = gridEXRow.Cells[6].Text.ToString();
							purchaseOrder2.PODetail.Purchase_factor = Conversion.Val(gridEXRow.Cells[5].Value.ToString());
							purchaseOrder2.PODetail.SaleTax = 0.0;
							purchaseOrder2.PODetail.Net_Unit_Rate = 0.0;
							purchaseOrder2.PODetail.Product_Retail_Price = Conversion.Val(gridEXRow.Cells[9].Text.ToString());
							purchaseOrder2.PODetail.Supplier_Article_code = gridEXRow.Cells[8].Value.ToString();
							purchaseOrder2.PODetail.shop_id = purchaseOrder2.shop_id;
							if (global::Utility.Utility.gblnMultiCurrencyON)
							{
								purchaseOrder2.PODetail.ExchangeRate = ModUtlVariables.ExchangeRate;
							}
							purchaseOrder2.PODetail.Product_Unit_Price = Conversion.Val(gridEXRow.Cells[10].Value.ToString());
							purchaseOrder2.PurchaseOrderDetail.Add(purchaseOrder2.PODetail);
						}
					}
				}
				purchaseOrder2 = null;
				mobjModels.Add(purchaseOrder);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			string text = "SELECT   tblPurchaseOrders.po_id AS po_id, '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name As Shop ,  tblPurchaseOrders.po_date as [PO Date], tblPurchaseOrders.po_no AS [PO Number], tblPurchaseOrders.po_ref_no, tblPurchaseOrders.supplier_id, tblDefSuppliers.field_name AS [Vendor Name], tblPurchaseOrders.Delivery_Date as [Delivery], SUM(tblPurchaseOrderDetail.po_qty) AS [Order Qty], SUM(tblPurchaseOrderDetail.po_qty * tblPurchaseOrderDetail.Product_Unit_Price) AS [Order Value], tblPurchaseOrders.po_inv_level, tblPurchaseOrders.status  , cbotableCollection." + global::Utility.Utility.gstrSystemLanguage + " as [PO Status],  ' Change PO Status ' AS ChangePOStatus, tblPurchaseOrders.Shop_ID, tblPurchaseOrders.Destination_Address,";
			text = (DatalogEntery ? (text + " tblPurchaseOrders.UserType [User Type]") : (text + " '' as [User Type]"));
			text = ((!DatalogEntery) ? (text + " FROM tblPurchaseOrders INNER JOIN tblDefSuppliers ON tblPurchaseOrders.supplier_id = tblDefSuppliers.supplier_id INNER JOIN tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id  INNER JOIN     tblDefShops ON tblPurchaseOrders.shop_id = tblDefShops.shop_id inner join cbotablecollection on  cbotablecollection.cboID = tblPurchaseOrders.status   Where  (tblPurchaseOrders.po_type ='PurchaseSS' or tblPurchaseOrders.po_type ='" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "')  and cbotablecollection.cbotableName = 'cboPOStatus' ") : (text + " FROM tblPurchaseOrders INNER JOIN tblDefSuppliers ON tblPurchaseOrders.supplier_id = tblDefSuppliers.supplier_id INNER JOIN tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id  and tblPurchaseOrders.Shop_id = tblPurchaseOrderDetail.shop_id and tblPurchaseOrders.UserType = tblPurchaseOrderDetail.userType INNER JOIN     tblDefShops ON tblPurchaseOrders.shop_id = tblDefShops.shop_id inner join cbotablecollection on  cbotablecollection.cboID = tblPurchaseOrders.status   Where  (tblPurchaseOrders.po_type ='PurchaseSS' or tblPurchaseOrders.po_type ='" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' ) and cbotablecollection.cbotableName = 'cboPOStatus' "));
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				text = text + " and tblPurchaseOrders.shop_id= " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			}
			if (!chkViewAll.Checked)
			{
				if (!chkAllDates.Checked)
				{
					text = text + " and convert(datetime, convert( varchar ,  left(tblPurchaseOrders.po_date,11) , 102),102) >='" + dtpFirst.Value.ToString("yyyy-MM-dd") + "' and convert(datetime, convert( varchar ,  left(tblPurchaseOrders.po_date,11) , 102),102)<='" + dtpEnd.Value.ToString("yyyy-MM-dd") + "'";
				}
				if (cmbSupplier.SelectedIndex != 0)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and tblPurchaseOrders.supplier_id='", cmbSupplier.SelectedValue), "'"));
				}
			}
			text = text + " GROUP BY tblPurchaseOrders.po_id, tblPurchaseOrders.po_date, tblPurchaseOrders.po_no, tblPurchaseOrders.po_ref_no, tblPurchaseOrders.supplier_id, tblDefSuppliers.field_name , tblPurchaseOrders.Delivery_Date, tblPurchaseOrders.po_inv_level, tblPurchaseOrders.Status ,   '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name, tblPurchaseOrders.Shop_ID, tblPurchaseOrders.Destination_Address,  cbotableCollection." + global::Utility.Utility.gstrSystemLanguage;
			if (DatalogEntery)
			{
				text += " , tblPurchaseOrders.UserType";
			}
			text += " ORDER BY  tblPurchaseOrders.po_id Desc ";
			DataTable dataTable = new DALReports().GetDataTable(text);
			grdAll.DataSource = null;
			grdAll.ClearStructure();
			grdAll.DataSource = dataTable;
			grdAll.RetrieveStructure();
			ApplyGridSettings(grdAll.Name);
			if (grdAll.RowCount > 0)
			{
				btnCancel.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = true;
				btnNew.Enabled = true;
				btnDelete.Enabled = true;
			}
			else
			{
				btnCancel.Enabled = true;
				btnSave.Enabled = true;
				btnUpdate.Enabled = false;
				btnNew.Enabled = false;
				btnDelete.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, btnMoveNext.Name, TextCompare: false) == 0)
			{
				if (lstLineItems.SelectedItems.Count == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
					lstLineItems.Focus();
					return false;
				}
				if (lstCodes.ListItem.SelectedItems.Count == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductCodeValidation"));
					lstCodes.Focus();
					return false;
				}
				if (lstShops.ListItem.SelectedItems.Count == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
					lstShops.Focus();
					return false;
				}
				if (cmbVendors.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgVendorValidation"));
					cmbVendors.Focus();
					return false;
				}
			}
			else if ((Mode == global::Utility.Utility.EnumDataMode.Edit) | (Mode == global::Utility.Utility.EnumDataMode.New))
			{
				if (grdResults.RowCount == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoValidRecInGridValidation"));
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(grdResults.GetTotal(grdResults.RootTable.Columns["Total"], AggregateFunction.Sum), 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgItemwithOrderQty"));
					return false;
				}
				if (DateTime.Compare(dtpIssueDate.Value.Date, dtpDeliveryDate.Value) > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeliveryDtMustGrtThenOrdDt"));
					dtpDeliveryDate.Focus();
					return false;
				}
				switch (Mode)
				{
				case global::Utility.Utility.EnumDataMode.New:
				{
					FillModel();
					PurchaseOrderDAL purchaseOrderDAL2 = new PurchaseOrderDAL();
					purchaseOrderDAL2.IsValidateForSave(mobjModels[0]);
					if (ZeroRate() && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductZeroPrice"), MessageBoxDefaultButton.Button1) == DialogResult.No)
					{
						return false;
					}
					if (CheckZeroQty() && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOProductZeroQty"), MessageBoxDefaultButton.Button1) == DialogResult.No)
					{
						return false;
					}
					if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && new SupplierDAL().CheckDeactiveSupplier(mobjModels[0].supplier_id))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeactiveSupplierPOMatrix"));
						return false;
					}
					break;
				}
				case global::Utility.Utility.EnumDataMode.Edit:
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAll.GetRow().Cells[11].Value, 2, TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgUpdatePOValidation"));
						return false;
					}
					FillModelforUpdate();
					PurchaseOrderDAL purchaseOrderDAL = new PurchaseOrderDAL();
					purchaseOrderDAL.isValidateForUpdate(mobjModel);
					if (ZeroRate() && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductZeroPrice"), MessageBoxDefaultButton.Button1) == DialogResult.No)
					{
						return false;
					}
					if (CheckZeroQty() && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOProductZeroQty"), MessageBoxDefaultButton.Button1) == DialogResult.No)
					{
						return false;
					}
					break;
				}
				}
			}
			else if (Mode == global::Utility.Utility.EnumDataMode.Disabled)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAll.GetRow().Cells[11].Value, 2, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgUpdatePOValidation"));
					return false;
				}
				FillModelforUpdate();
				PurchaseOrderDAL purchaseOrderDAL3 = new PurchaseOrderDAL();
				purchaseOrderDAL3.IsValidateForDelete(mobjModel);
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
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				grpHolding.Visible = false;
			}
			else
			{
				CheckFileNumberForButtonDisable();
			}
			cmbVendors.SelectedIndex = 0;
			txtPoNo.Text = string.Empty;
			txtRefNo.Text = string.Empty;
			dtpDeliveryDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpIssueDate.Value = CBOCollectionDAL.GetServerDateTime();
			grpPONo.Visible = false;
			grpAddProduct.Enabled = true;
			lstLineItems.Focus();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			grdResults.DataSource = null;
			grdAll.SelectionChanged += grdAll_SelectionChanged;
			cmbSupplier.SelectedIndexChanged += cmbSupplier_SelectedIndexChanged;
			dtpFirst.ValueChanged += dtpFirst_ValueChanged;
			chkViewAll.CheckedChanged += chkViewAll_CheckedChanged;
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			chkHoldProduct.Checked = result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new PurchaseOrderDAL().Add(mobjModels))
				{
					try
					{
						objdall.SendSMS("SMS-POM-001;SMS-POM-004", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName.Contains("Select"), "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?Quantity?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdResults.GetTotal(grdResults.RootTable.Columns["Total"], AggregateFunction.Sum)))), ";?PurchaseOrder?="), mobjModels[0].po_id.ToString()), ";?SupplierName?="), cmbVendors.Text), ";?PONo?="), mobjModels[0].po_no.ToString()), "")), Conversions.ToInteger(mobjModels[0].supplier_id.ToString()));
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					GetAllRecords();
					grdAll_SelectionChanged(null, null);
					DeleteFiles();
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) != 0)
			{
				txtRefNo.Focus();
				throw ex4;
			}
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			txtRefNo.Focus();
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
			if (!mDIParent.mnuSecurityToolStrip.Visible)
			{
				btnUser.Visible = false;
				btnGroupRights.Visible = false;
			}
			if (!mDIParent.mnuConfiguration.Visible)
			{
				btnDefProducts.Visible = false;
				btnSupplier.Visible = false;
			}
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("product_code_only");
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "True", TextCompare: false) == 0))
			{
				btnGRNMatarix.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new PurchaseOrderDAL().UpdatePoMtrix(mobjModel))
				{
					try
					{
						objdall.SendSMS("SMS-POM-002;SMS-POM-005", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName.Contains("Select"), "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?Quantity?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdResults.GetTotal(grdResults.RootTable.Columns["Total"], AggregateFunction.Sum)))), ";?PurchaseOrder?="), mobjModel.po_id.ToString()), ";?SupplierName?="), cmbVendors.Text), ";?PONo?="), mobjModel.po_no), "")), mobjModel.supplier_id);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					if (ModUtlVariables.gblnShowAfterUpdateMessages)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					}
					GetAllRecords();
					grdAll_SelectionChanged(null, null);
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmPOMatrix_Activated(object sender, EventArgs e)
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

	private void frmPOMatrix_Load(object sender, EventArgs e)
	{
		try
		{
			chkAllDates.Text = "All Dates";
			UiCtrlScreenLock1.Visible = false;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			TempFileMaster = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "TempFileMaster.xml";
			TempFileDetail = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "TempFileDetail.xml";
			EditablePOM = Conversions.ToBoolean(Interaction.IIf(mobjControlList["EditableRatePOM"] == null, false, true));
			ChangePOMStatus = Conversions.ToBoolean(Interaction.IIf(mobjControlList["chkPOStatus"] == null, false, true));
			SetButtonImages();
			grdAll.SelectionChanged -= grdAll_SelectionChanged;
			cmbSupplier.SelectedIndexChanged -= cmbSupplier_SelectedIndexChanged;
			chkAllDates.CheckedChanged -= chkAllDates_CheckedChanged;
			dtpFirst.ValueChanged -= dtpFirst_ValueChanged;
			chkViewAll.CheckedChanged -= chkViewAll_CheckedChanged;
			FillCombos();
			int.TryParse(global::Utility.Utility.GetSystemConfigurationValue("TimeStampForAutoSave"), out time);
			GetAllRecords();
			dtpFirst.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			dtpEnd.Value = CBOCollectionDAL.GetServerDateTime();
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstLineItems_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (lstLineItems.SelectedValue != null)
			{
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT DISTINCT '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name as [Product_number], tblDefProducts.product_id FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id  WHERE (tblDefProducts.status <> 0 and tblDefLineItems.line_item_id in (", lstLineItems.SelectedValue), "))"), " ORDER BY '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name"));
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				lstCodes.ListItem.DisplayMember = "Product_number";
				lstCodes.ListItem.ValueMember = "product_id";
				lstCodes.ListItem.DataSource = dataTable;
				lstCodes.ListItem.HorizontalScrollbar = true;
				txtProduct.WhereCriteria = $"[Line Item ID] in ({RuntimeHelpers.GetObjectValue(lstLineItems.SelectedValue)})";
				ComboBox comboBox = new ComboBox();
				comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
				comboBox.Visible = false;
				DataTable dataTable2 = new DataTable();
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(decimal);
				dataColumn.ColumnName = "Line Item ID";
				dataTable2.Columns.Add(dataColumn);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(string);
				dataColumn2.ColumnName = "Line Item Name";
				dataTable2.Columns.Add(dataColumn2);
				DataRow dataRow = dataTable2.NewRow();
				dataRow["Line Item ID"] = RuntimeHelpers.GetObjectValue(lstLineItems.SelectedValue);
				dataRow["Line Item Name"] = lstLineItems.Text;
				dataTable2.Rows.InsertAt(dataRow, 0);
				cmbLineItems.DisplayMember = "Line Item Name";
				cmbLineItems.ValueMember = "Line Item ID";
				cmbLineItems.DataSource = dataTable2;
				txtProduct.FilterByLineItemCombo = cmbLineItems;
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
				if (grdAll.RecordCount == 0 || grdAll.GetRow().RowType != RowType.Record)
				{
					return;
				}
				Update1();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				if (grdAll.RecordCount == 0 || grdAll.GetRow().RowType != RowType.Record)
				{
					return;
				}
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				if (grdAll.RecordCount > 0)
				{
					grdAll_SelectionChanged(RuntimeHelpers.GetObjectValue(sender), e);
					TabPOMatrix.SelectedTab = TabPgTransactions;
				}
				else if (grdAll.RecordCount == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					TabPOMatrix.SelectedTab = TabPgCriteria;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			CurrentFile = "";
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

	private void lstCodes_Magnifire(object sender, EventArgs e)
	{
		try
		{
			if (lstLineItems.SelectedItems.Count > 0)
			{
				frmAttributeSelectionHelp frmAttributeSelectionHelp2 = new frmAttributeSelectionHelp(Conversions.ToString(lstLineItems.SelectedValue));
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
			lstLineItems_SelectedIndexChanged(RuntimeHelpers.GetObjectValue(sender), e);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnMoveNext_Click(object sender, EventArgs e)
	{
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				if (!IsValidate(global::Utility.Utility.EnumDataMode.Disabled, btnMoveNext.Name.ToString()))
				{
					return;
				}
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT size_id, field_Code as size, line_item_id  From tblDefSizes  Where (line_item_id in (", lstLineItems.SelectedValue), ")) "), " Order By tblDefSizes.sort_order,  tblDefSizes.field_code asc"));
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable == null)
				{
					return;
				}
				strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT  tblProductItem.Product_Item_ID,tblDefProducts.Product_number AS [Product Code],   tblDefProducts.item_name AS [Product Name], tblDefSizes.field_Code as ProductSize, tblDefCombinitions.field_Name + '  [ ' + tblDefCombinitions.field_code + ' ]' AS Color,tblDefProducts.Pur_Con_factor as Factor, cboDiscountTypes.field_name as Unit, (tblDefProducts.Sale_Tax / 100) AS ST, isnUll(tblDefProducts.Other_Code,0) as Other_Code, tblDefProductPrice.product_price as [ProductPrice] , Convert(numeric(9," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),round(0.00," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")) as [Rate]  , tblDefCombinitions.field_code as [CombinationCode],  '" + Strings.Replace(cmbVendors.Text, "'", "''") + "' as [Vendor Name]   FROM  tblDefProducts  Left Outer JOIN    cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN   tblProductItem ON     tblDefProducts.product_id = tblProductItem.Product_ID   INNER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id       INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  inner join  tblDefCombinitions on tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID  WHERE  (tblproductitem.Product_ID IN (" + lstCodes.SelectedIDs + ")) And (tblDefProductPrice.end_date Is Null)  Order By  tblDefProducts.Product_number desc,tblDefCombinitions.field_Name + '  [ ' + tblDefCombinitions.field_code + ' ]' desc ,  tblDefSizes.field_code desc") : ("SELECT  tblProductItem.Product_Item_ID,tblDefProducts.Product_number AS [Product Code],   tblDefProducts.item_name AS [Product Name], tblDefSizes.field_Code as ProductSize, tblDefCombinitions.field_Name + '  [ ' + tblDefCombinitions.field_code + ' ]' AS Color,tblDefProducts.Pur_Con_factor as Factor, cboDiscountTypes.field_name as Unit, (tblDefProducts.Sale_Tax / 100) AS ST, isnUll(tblDefProducts.Other_Code,0) as Other_Code, tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as [ProductPrice] , Convert(numeric(9," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),round(0.00," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")) as [Rate]  , tblDefCombinitions.field_code as [CombinationCode],  '" + Strings.Replace(cmbVendors.Text, "'", "''") + "' as [Vendor Name]   FROM  tblDefProducts  Left Outer JOIN    cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN   tblProductItem ON     tblDefProducts.product_id = tblProductItem.Product_ID   INNER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id       INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  inner join  tblDefCombinitions on tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID  WHERE  (tblproductitem.Product_ID IN (" + lstCodes.SelectedIDs + ")) And (tblDefProductPrice.end_date Is Null)  Order By  tblDefProducts.Product_number desc,tblDefCombinitions.field_Name + '  [ ' + tblDefCombinitions.field_code + ' ]' desc ,  tblDefSizes.field_code desc"));
				DataTable dataTable2 = new DALReports().GetDataTable(strSql);
				if (dataTable2 == null)
				{
					return;
				}
				DataTable dataTable3 = dataTable2.Clone();
				DataColumn[] columns = new DataColumn[2]
				{
					dataTable3.Columns["Product Code"],
					dataTable3.Columns["CombinationCode"]
				};
				dataTable3.Constraints.Add("PKs", columns, primaryKey: true);
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable2.Rows.Count, "Loading Records.....");
				foreach (DataRow row in dataTable2.Rows)
				{
					string[] array = new string[2];
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					array[0] = Conversions.ToString(row[1]);
					array[1] = Conversions.ToString(row[11]);
					if (dataTable3.Rows.Find(array) == null)
					{
						DataRow dataRow2 = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT TOP 1 Convert(numeric(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound), "),round(Product_Unit_Price,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), ")) as Product_Unit_Price   FROM         tblPurchaseOrderDetail WHERE     (Product_Item_ID = "), row[0]), ")  ORDER BY po_detail_id DESC")));
						if (dataRow2 != null)
						{
							row[10] = RuntimeHelpers.GetObjectValue(dataRow2[0]);
						}
						else
						{
							dataRow2 = ((!global::Utility.Utility.gblnMultiCurrencyON) ? new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT Convert(numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound), "), round (case when (Pur_Con_factor is null or Pur_Con_Factor = 0) then isNull(Avg_Cost_Price, 0) else  isNull(Avg_Cost_Price, 0) * Pur_Con_Factor  end ,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), ")) as Avg_Cost_Price FROM tblProductItem inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID WHERE (Product_Item_ID = "), row[0]), ")"))) : new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT Convert(numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound), "), round (case when (Pur_Con_factor is null or Pur_Con_Factor = 0) then isNull(Avg_Cost_Price, 0) * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), " else  isNull(Avg_Cost_Price, 0) * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), " * Pur_Con_Factor  end ,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), ")) as Avg_Cost_Price FROM tblProductItem inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID WHERE (Product_Item_ID = "), row[0]), ")"))));
							row[10] = RuntimeHelpers.GetObjectValue(dataRow2[0]);
						}
						dataTable3.ImportRow(row);
					}
				}
				foreach (DataRow row2 in dataTable.Rows)
				{
					DataColumn dataColumn = new DataColumn(Conversions.ToString(row2["Size"]), typeof(double));
					if (!dataTable3.Columns.Contains(dataColumn.ColumnName))
					{
						dataTable3.Columns.Add(dataColumn);
					}
				}
				dataTable3.Columns.Add("Total", typeof(double));
				dataTable3.Columns.Add("Delete", typeof(string));
				frmProgressBar_Dynamic2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
				grdResults.DataSource = dataTable3;
				grdResults.RetrieveStructure();
				TabPOMatrix.Selecting -= TabPOMatrix_Selecting;
				TabPOMatrix.SelectedTab = TabpgResult;
				TabPOMatrix.Selecting += TabPOMatrix_Selecting;
				ApplyGridSettings(grdResults.Name);
				grdResults.AllowDelete = InheritableBoolean.True;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				frmProgressBar_Dynamic2.Dispose();
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAll_LoadingRow(object sender, RowLoadEventArgs e)
	{
		checked
		{
			try
			{
				if (e.Row.RowType != RowType.TotalRow)
				{
					return;
				}
				int num = Enum.GetNames(typeof(EnumResultsGrid)).Length;
				int num2 = e.Row.Cells.Count - 1;
				int num3 = num;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 <= num5)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Row.Cells[num3].Text, string.Empty, TextCompare: false) != 0)
						{
							e.Row.Cells[num3].Text = Strings.FormatNumber(e.Row.Cells[num3].Text, global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
						}
						num3++;
						continue;
					}
					break;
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

	private void grdResults_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (e.Column.Index >= Enum.GetValues(typeof(EnumResultsGrid)).Length)
			{
				if (((uint)((!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)) || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString().Trim(), string.Empty, TextCompare: false) == 0) ? 1 : 0) | ((e.Value.ToString().Length > 6) ? 1u : 0u) | ((Conversion.Val(e.Value.ToString()) < 0.0) ? 1u : 0u)) != 0)
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
				else
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.Value);
				}
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" SELECT     tblDefSizes.field_code       FROM         tblDefProducts INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  INNER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id WHERE     (tblDefProducts.Product_number ='" + e.Column.GridEX.GetRow().Cells[1].Value.ToString(), "') AND (tblDefProducts.line_item_id IN ("), lstLineItems.SelectedValue), ")) AND (tblDefCombinitions.field_Name + ' [ ' +tblDefCombinitions.field_code + ' ]' = '"), e.Column.GridEX.GetRow().Cells[4].Value.ToString().Replace("  ", " ").Trim()), "') AND (tblDefProductPrice.end_date is Null ) And "), " (tblDefSizes.field_Code = '"), e.Column.Caption), "') "));
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				if (dataRow == null)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSizeorPriceValidation"));
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
				checked
				{
					if (e.Column.Index <= grdResults.RootTable.Columns.Count - 2)
					{
						e.Column.GridEX.CurrentColumn = grdResults.RootTable.Columns[e.Column.Index + 1];
					}
					else
					{
						grdResults.Row++;
					}
					grdResults.GetRow().Cells["Total"].Value = 0;
					int length = Enum.GetValues(typeof(EnumResultsGrid)).Length;
					int num = grdResults.RootTable.Columns.Count - 2;
					int num2 = length;
					double num5 = default(double);
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						num5 = ((num2 != e.Column.Index) ? (num5 + Conversion.Val(grdResults.GetRow().Cells[num2].Value.ToString())) : (num5 + Conversion.Val(e.Value.ToString())));
						num2++;
					}
					grdResults.GetRow().Cells["Total"].Value = num5;
				}
			}
			else if (e.Column.Index == 9 && ((uint)((!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)) || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString().Trim(), string.Empty, TextCompare: false) == 0) ? 1 : 0) | ((e.Value.ToString().Length > 9) ? 1u : 0u) | ((Conversion.Val(e.Value.ToString()) < 0.0) ? 1u : 0u)) != 0)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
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

	private void chkShowProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdResults.RecordCount != 0)
			{
				grdResults.RootTable.Columns[2].Visible = chkShowProductDetail.Checked;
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

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			DataTable dataTable = (DataTable)grdResults.DataSource;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(sender.LineItemID, lstLineItems.SelectedValue, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("SelectedLineItemValidation"));
				return;
			}
			string[] keys = new string[2]
			{
				sender.ProductCode.Split('-')[0],
				sender.CombinitionCode
			};
			DataRow dataRow = dataTable.Rows.Find(keys);
			if (dataRow != null)
			{
				dataRow[sender.SizeCode] = Conversion.Val(dataRow[sender.SizeCode].ToString()) + 1.0;
				dataRow["Total"] = Conversion.Val(dataRow["Total"].ToString()) + 1.0;
				grdResults.Refetch();
				return;
			}
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2[0] = sender.ProductItemID;
			dataRow2[1] = sender.ProductCode.Split('-')[0];
			dataRow2[2] = sender.ProductName;
			dataRow2[4] = sender.CombinitionName + " [ " + sender.CombinitionCode + " ] ";
			dataRow2[11] = sender.CombinitionCode;
			dataRow2[9] = sender.Price;
			DataRow dataRow3 = new DALReports().ReturnDataRow("SELECT TOP 1 Convert(numeric(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), round(Product_Unit_Price," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")) as Product_Unit_Price FROM tblPurchaseOrderDetail WHERE (Product_Item_ID = " + Conversions.ToString(sender.ProductItemID) + ")  ORDER BY po_detail_id DESC");
			if (dataRow3 != null)
			{
				dataRow2[10] = RuntimeHelpers.GetObjectValue(dataRow3[0]);
			}
			else
			{
				dataRow3 = new DALReports().ReturnDataRow("SELECT Convert(numeric(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), round(Avg_Cost_Price ," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")) as Avg_Cost_Price FROM tblProductItem WHERE (Product_Item_ID = " + Conversions.ToString(sender.ProductItemID) + ")  ");
				dataRow2[10] = RuntimeHelpers.GetObjectValue(dataRow3[0]);
			}
			dataRow2[sender.SizeCode] = 1;
			dataRow2[8] = sender.OtherCode;
			try
			{
				dataRow2[12] = dataTable.Rows[0][12].ToString();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			dataRow2["Total"] = 1;
			dataTable.Rows.Add(dataRow2);
			grdResults.Refetch();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbSupplier_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
	{
		GetAllRecords();
	}

	private void chkViewAll_CheckedChanged(object sender, EventArgs e)
	{
		grpAllDates.Enabled = !chkViewAll.Checked;
		GroupBox16.Enabled = !chkViewAll.Checked;
		GetAllRecords();
	}

	private void dtpFirst_ValueChanged(object sender, EventArgs e)
	{
		GetAllRecords();
	}

	private void grdAll_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 13)
			{
				PurchaseOrderDAL purchaseOrderDAL = new PurchaseOrderDAL();
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversions.ToDouble(e.Column.GridEX.GetRow().Cells[11].Text) == 1.0, 2, 1));
				purchaseOrderDAL.ChangePOStatus(Conversions.ToInteger(e.Column.GridEX.GetRow().Cells[0].Value), Conversions.ToString(objectValue), Conversions.ToInteger(e.Column.GridEX.GetRow().Cells[14].Value), grdAll.GetRow().Cells[16].Text.ToString());
				GetAllRecords();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOStatusChanged"));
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

	private void btnHideShow_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnHideShow.Text, "Hide 0", TextCompare: false) == 0)
				{
					int length = Enum.GetValues(typeof(EnumResultsGrid)).Length;
					int num = grdResults.RootTable.Columns.Count - 2;
					int num2 = length;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdResults.GetTotal(grdResults.RootTable.Columns[num2], AggregateFunction.Sum), 0, TextCompare: false))
						{
							grdResults.RootTable.Columns[num2].Visible = false;
						}
						num2++;
					}
					btnHideShow.Text = "Show 0";
					return;
				}
				int length2 = Enum.GetValues(typeof(EnumResultsGrid)).Length;
				int num5 = grdResults.RootTable.Columns.Count - 2;
				int num6 = length2;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					grdResults.RootTable.Columns[num6].Visible = true;
					num6++;
				}
				btnHideShow.Text = "Hide 0";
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

	private void FillModelforUpdate()
	{
		try
		{
			mobjModel = new PurchaseOrder();
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			PurchaseOrder purchaseOrder = mobjModel;
			purchaseOrder.po_no = Conversions.ToInteger(txtPoNo.Text);
			purchaseOrder.po_id = Conversions.ToInteger(grdAll.GetRow().Cells[0].Value);
			purchaseOrder.po_date = Conversions.ToDate(Conversions.ToString(dtpIssueDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
			purchaseOrder.supplier_id = Conversions.ToInteger(grdAll.GetRow().Cells[5].Value);
			purchaseOrder.status = Conversions.ToInteger(grdAll.GetRow().Cells[11].Value);
			purchaseOrder.Delivery_Date = dtpDeliveryDate.Value.Date;
			purchaseOrder.Destination_address = Conversions.ToString(grdAll.GetRow().Cells[15].Value);
			purchaseOrder.po_ref_no = txtRefNo.Text;
			purchaseOrder.comments = string.Empty;
			purchaseOrder.shop_id = Conversions.ToInteger(grdAll.GetRow().Cells[14].Value);
			purchaseOrder.ActivityLog.ShopID = purchaseOrder.shop_id;
			purchaseOrder.ActivityLog.ScreenTitle = Text;
			purchaseOrder.ActivityLog.LogGroup = "Purchase";
			purchaseOrder.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			purchaseOrder.UserType = Conversions.ToString(Interaction.IIf(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3, "Shop", "HO"));
			GridEXRow[] rows = grdResults.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (!(Conversion.Val(gridEXRow.Cells["Total"].Value.ToString()) > 0.0))
				{
					continue;
				}
				foreach (GridEXCell item in (IEnumerable)gridEXRow.Cells)
				{
					if (!((item.Column.Index < Enum.GetValues(typeof(EnumResultsGrid)).Length) | (item.Column.Index == checked(gridEXRow.Cells.Count - 2))) && Conversion.Val(item.Value.ToString()) > 0.0)
					{
						string strSql = "SELECT     tblProductItem.product_item_id       FROM         tblDefProducts INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  INNER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id WHERE     (tblDefProducts.Product_number ='" + gridEXRow.Cells[1].Value.ToString().Split('-')[0] + "')  AND tblDefCombinitions.field_code = '" + gridEXRow.Cells[11].Value.ToString() + "' and (tblDefSizes.field_Code = '" + item.Column.Caption + "')";
						int product_item_id = Conversions.ToInteger(new DALReports().ReturnDataRow(strSql)[0]);
						purchaseOrder.PODetail = new PurchaseOrderDetail();
						purchaseOrder.PODetail.product_item_id = product_item_id;
						purchaseOrder.PODetail.po_qty = Conversion.Val(item.Value.ToString());
						purchaseOrder.PODetail.Comments = "";
						purchaseOrder.PODetail.Product_Unit_Price = Conversion.Val(gridEXRow.Cells[10].Value.ToString());
						purchaseOrder.PODetail.Purchase_Unit = gridEXRow.Cells[6].Text.ToString();
						purchaseOrder.PODetail.Purchase_factor = Conversion.Val(gridEXRow.Cells[5].Value.ToString());
						purchaseOrder.PODetail.SaleTax = 0.0;
						purchaseOrder.PODetail.Net_Unit_Rate = 0.0;
						purchaseOrder.PODetail.Product_Retail_Price = Conversion.Val(gridEXRow.Cells[9].Text.ToString());
						purchaseOrder.PODetail.Supplier_Article_code = gridEXRow.Cells[8].Value.ToString();
						purchaseOrder.PODetail.shop_id = purchaseOrder.shop_id;
						purchaseOrder.PurchaseOrderDetail.Add(purchaseOrder.PODetail);
					}
				}
			}
			purchaseOrder = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAll_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAll.RecordCount == 0)
			{
				grdResults.DataSource = null;
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			else if (grdAll.GetRow().RowType == RowType.Record)
			{
				ShowRecord();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void TabPOMatrix_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			if ((btnNew.Enabled && e.TabPage == TabPgCriteria) ? true : false)
			{
				e.Cancel = true;
			}
			else if ((!btnNew.Enabled && e.TabPage == TabpgResult) ? true : false)
			{
				e.Cancel = true;
			}
			if ((btnUpdate.Enabled && e.TabPage == TabpgResult) ? true : false)
			{
				ShowRecord();
				if (grdResults.RowCount == 0)
				{
					TabPOMatrix.SelectedTab = TabPgTransactions;
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOCantOpen"));
				}
			}
			if (e.TabPage == TabPgTransactions)
			{
				if (btnCancel.Enabled & btnSave.Enabled & (grdAll.RowCount > 0))
				{
					btnCancel.Enabled = false;
					btnSave.Enabled = false;
					btnUpdate.Enabled = true;
					btnNew.Enabled = true;
					btnDelete.Enabled = true;
					grdAll.SelectionChanged += grdAll_SelectionChanged;
					grdAll_SelectionChanged(null, null);
				}
				grdAll.SelectionChanged -= grdAll_SelectionChanged;
			}
			else
			{
				grdAll.SelectionChanged += grdAll_SelectionChanged;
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

	private void ShowRecord()
	{
		checked
		{
			try
			{
				string strSql = ((!DatalogEntery) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT product_item_id,tblPurchaseOrderDetail.Product_Unit_Price, po_qty, tblPurchaseOrders.supplier_id,tblPurchaseOrders.po_inv_level as Level,tblPurchaseOrderDetail.SaleTax,tblPurchaseOrderDetail.Net_Unit_Rate, tblDefSuppliers.field_name as VendorName, tblPurchaseOrderDetail.Shop_ID From tblPurchaseOrders, tblPurchaseOrderDetail, tblDefSuppliers WHERE (tblPurchaseOrders.po_id = ", grdAll.GetRow().Cells[0].Value), ")"), " and tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id "), " and tblPurchaseOrders.supplier_id = tblDefSuppliers.supplier_id order by product_item_id")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT product_item_id,tblPurchaseOrderDetail.Product_Unit_Price, po_qty, tblPurchaseOrders.supplier_id,tblPurchaseOrders.po_inv_level as Level,tblPurchaseOrderDetail.SaleTax,tblPurchaseOrderDetail.Net_Unit_Rate, tblDefSuppliers.field_name as VendorName, tblPurchaseOrderDetail.Shop_ID From tblPurchaseOrders, tblPurchaseOrderDetail, tblDefSuppliers WHERE (tblPurchaseOrders.po_id = ", grdAll.GetRow().Cells[0].Value), "and tblPurchaseOrders.shop_id = "), grdAll.GetRow().Cells[14].Value), " and tblPurchaseOrders.Usertype = '"), grdAll.GetRow().Cells[16].Value), "')"), " and tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id  and tblPurchaseOrders.shop_id = tblPurchaseOrderDetail.shop_id and tblPurchaseOrders.UserType = tblPurchaseOrderDetail.UserType "), " and tblPurchaseOrders.supplier_id = tblDefSuppliers.supplier_id order by product_item_id")));
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				dataTable.Constraints.Add("ID", dataTable.Columns[0], primaryKey: true);
				string text = string.Empty;
				foreach (DataRow row in dataTable.Rows)
				{
					text = ((text.Length != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ",", row[0])) : Conversions.ToString(row[0]));
				}
				if (text.Length == 0)
				{
					return;
				}
				strSql = "SELECT  tblProductItem.Product_Item_ID,tblDefProducts.Product_number AS [Product Code], tblDefProducts.item_name AS [Product Name], tblDefSizes.field_Code  AS ProductSize, tblDefCombinitions.field_Name + '  [ ' +tblDefCombinitions.field_code + ' ]' AS Color,tblDefProducts.Pur_Con_factor as Factor , '' as Unit , 0 as ST , tblDefProducts.Other_Code, Isnull(tblDefProductPrice.product_price,0) as [Unit Rate] ,  0.00 as [Rate], tblDefCombinitions.field_code as [CombinationCode],  '" + Strings.Replace(Conversions.ToString(dataTable.Rows[0]["VendorName"]), "'", "''") + "' as [Vendor Name]    FROM        tblDefProducts  inner Join  tblProductItem on tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id LEFT OUTER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id inner join  tblDefCombinitions on tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID   WHERE (tblProductItem.Product_Item_ID IN (" + text + ")) AND (tblDefProductPrice.end_date IS NULL)  Order By  tblDefProducts.Product_number desc,tblDefCombinitions.field_Name + '  [ ' +tblDefCombinitions.field_code + ' ]' desc ,  tblDefSizes.field_code desc";
				DataTable dataTable2 = new DALReports().GetDataTable(strSql);
				if (dataTable2.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductSelectionValidation"));
					return;
				}
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT   tblDefProducts.line_item_id  FROM         tblDefProducts INNER JOIN    tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id   WHERE     (tblDefProducts.Product_number = '", dataTable2.Rows[0]["Product Code"]), "')"));
				DataRow dataRow2 = new DALReports().ReturnDataRow(strSql);
				lstLineItems.SelectedValue = RuntimeHelpers.GetObjectValue(dataRow2[0]);
				if (lstLineItems.SelectedValue == null)
				{
					grdResults.ClearStructure();
					return;
				}
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT size_id, field_Code as size, line_item_id  From tblDefSizes  Where (line_item_id in (", lstLineItems.SelectedValue), ")) "), " Order By tblDefSizes.sort_order,  tblDefSizes.field_code asc"));
				DataTable dataTable3 = new DALReports().GetDataTable(strSql);
				if (dataTable3.Rows.Count == 0)
				{
					return;
				}
				DataTable dataTable4 = dataTable2.Clone();
				dataTable4.ImportRow(dataTable2.Rows[0]);
				DataColumn[] columns = new DataColumn[2]
				{
					dataTable4.Columns["Product Code"],
					dataTable4.Columns["CombinationCode"]
				};
				dataTable4.Constraints.Add("PKs", columns, primaryKey: true);
				foreach (DataRow row2 in dataTable2.Rows)
				{
					string[] array = new string[2];
					array[0] = Conversions.ToString(row2[2]);
					array[0] = Conversions.ToString(row2[1]);
					array[1] = Conversions.ToString(row2[11]);
					if (dataTable4.Rows.Find(array) == null)
					{
						DataRow dataRow4 = dataTable4.NewRow();
						dataTable4.ImportRow(row2);
					}
				}
				foreach (DataRow row3 in dataTable3.Rows)
				{
					DataColumn dataColumn = new DataColumn(Conversions.ToString(row3["Size"]), typeof(double));
					if (!dataTable4.Columns.Contains(dataColumn.ColumnName))
					{
						dataTable4.Columns.Add(dataColumn);
					}
				}
				dataTable4.Columns.Add("Total", typeof(double));
				dataTable4.Columns.Add("Delete", typeof(string));
				string text2 = string.Empty;
				foreach (DataRow row4 in dataTable4.Rows)
				{
					text2 = ((text2.Length != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + ",", row4[0])) : Conversions.ToString(row4[0]));
				}
				foreach (DataRow row5 in dataTable4.Rows)
				{
					double num = 0.0;
					int length = Enum.GetValues(typeof(EnumResultsGrid)).Length;
					int num2 = dataTable4.Columns.Count - 2;
					int num3 = length;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     dbo.tblProductItem.Product_Item_ID FROM         dbo.tblDefProducts INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id  WHERE     (dbo.tblDefProducts.line_item_id = ", lstLineItems.SelectedValue), ") AND (dbo.tblDefProducts.Product_Code = N'"), row5[1]), "') AND (dbo.tblDefSizes.field_code = N'"), dataTable4.Columns[num3].ColumnName), "') AND  "), "                   (dbo.tblDefCombinitions.field_code = N'"), row5[11]), "')"));
						DataRow dataRow8 = new DALReports().ReturnDataRow(strSql);
						if (dataRow8 != null)
						{
							int num6 = Conversions.ToInteger(dataRow8[0]);
							DataRow dataRow9 = dataTable.Rows.Find(num6);
							if (dataRow9 != null)
							{
								row5[num3] = RuntimeHelpers.GetObjectValue(dataRow9["po_qty"]);
								row5[10] = RuntimeHelpers.GetObjectValue(dataRow9["Product_Unit_Price"]);
								row5[7] = RuntimeHelpers.GetObjectValue(dataRow9["SaleTax"]);
								num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, dataRow9["po_qty"]));
							}
						}
						num3++;
					}
					row5["Total"] = num;
				}
				txtPoNo.Text = Environment.NewLine + grdAll.GetRow().Cells[3].Value.ToString();
				txtRefNo.Text = grdAll.GetRow().Cells[4].Value.ToString();
				dtpDeliveryDate.Value = Conversions.ToDate(grdAll.GetRow().Cells[7].Value);
				dtpIssueDate.Value = Conversions.ToDate(grdAll.GetRow().Cells[2].Value);
				DataTable dataTable5 = (DataTable)new PurchaseOrderDAL().GetLineItemCount(text2);
				if (dataTable5.Rows.Count >= 2)
				{
					grdResults.DataSource = null;
					grdResults.ClearStructure();
					return;
				}
				grdResults.DataSource = null;
				grdResults.ClearStructure();
				grdResults.DataSource = dataTable4;
				grdResults.RetrieveStructure();
				ApplyGridSettings(grdResults.Name);
				btnHideShow.Text = "Hide 0";
				btnHideShow_Click(null, null);
				btnHideShow.Text = "Show 0";
				string text3 = Conversions.ToString(Interaction.IIf(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3, "Shop", "HO"));
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.ToUpper(), grdAll.GetRow().Cells[16].Value.ToString().ToUpper(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAll.GetRow().Cells[16].Value.ToString(), string.Empty, TextCompare: false) != 0) ? true : false)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	public byte[] BMPToBytes(Image bmp)
	{
		checked
		{
			byte[] result = default(byte[]);
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				bmp.Save(memoryStream, ImageFormat.Bmp);
				byte[] array = new byte[(int)(memoryStream.Length - 1) + 1];
				memoryStream.Seek(0L, SeekOrigin.Begin);
				memoryStream.Read(array, 0, (int)memoryStream.Length);
				result = array;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private void proPOPrint_NEW(SqlTransaction trans)
	{
		try
		{
			string pOSCode = ModUtlVariables.gObjUserInfo.POSCode;
			string text = "DELETE FROM tblTempPOPic ";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			string txt = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\Images\\products\\") : (Application.StartupPath + "Images\\products\\"));
			txt = funFilterReserveText(txt);
			text = " SELECT DISTINCT  tblDefProducts.Product_number,tbldefProducts.Other_Code,  '" + txt + "'+ tblDefProducts.Product_Thumbnail as Pic ";
			text += " FROM tblProductItem INNER JOIN ";
			text += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ";
			text += " tblPurchaseOrderDetail ON tblProductItem.Product_Item_ID = tblPurchaseOrderDetail.product_item_id ";
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " Where (tblPurchaseOrderDetail.po_id = ", grdAll.GetRow().Cells[0].Value), " )  "));
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and (tblPurchaseOrderDetail.usertype = '", grdAll.GetRow().Cells[16].Value), "' )  "));
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " and (tblPurchaseOrderDetail.shop_id = ", grdAll.GetRow().Cells[14].Value), " )  "));
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			DataTable dataTable = new DataTable();
			DataColumn column = new DataColumn("Pic", typeof(Image));
			DataColumn column2 = new DataColumn("Product");
			DataColumn column3 = new DataColumn("Other_Code");
			dataTable.Columns.Add(column3);
			dataTable.Columns.Add(column);
			dataTable.Columns.Add(column2);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					DataRow dataRow = dataTable.NewRow();
					if (File.Exists(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Pic"])), 0, RuntimeHelpers.GetObjectValue(sqlDataReader["Pic"])))))
					{
						dataRow["Pic"] = Image.FromFile(sqlDataReader["Pic"].ToString());
					}
					dataRow["Product"] = RuntimeHelpers.GetObjectValue(sqlDataReader["Product_number"]);
					dataRow["Other_Code"] = RuntimeHelpers.GetObjectValue(sqlDataReader["Other_Code"]);
					dataTable.Rows.Add(dataRow);
				}
			}
			foreach (DataRow row in dataTable.Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Pic"])))
				{
					SqlParameter[] array = new SqlParameter[4]
					{
						new SqlParameter("@Code", SqlDbType.Text),
						new SqlParameter("@Pic", SqlDbType.Image),
						new SqlParameter("@POSCode", SqlDbType.Text),
						new SqlParameter("@Other_Code", SqlDbType.Text)
					};
					array[0].Value = RuntimeHelpers.GetObjectValue(row["Product"]);
					array[1].Value = BMPToBytes((Image)row["Pic"]);
					array[2].Value = pOSCode;
					array[3].Value = RuntimeHelpers.GetObjectValue(row["Other_Code"]);
					text = "INSERT INTO tblTempPOPic (Product_Code,Product_Pic,Pos_Code,Other_Code) VALUES(@Code,@Pic,@POSCode,@Other_Code)";
					string commandText2 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, array, ref RecrodAffected);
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

	private void btnPrintCR_Click(object sender, EventArgs e)
	{
		checked
		{
			if (grdAll.RowCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
			}
			else
			{
				if (grdAll.RecordCount == 0)
				{
					return;
				}
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				try
				{
					string[] array = new string[16];
					double[] array2 = new double[16];
					string empty = string.Empty;
					string empty2 = string.Empty;
					int num = 0;
					double num2 = 0.0;
					string empty3 = string.Empty;
					string empty4 = string.Empty;
					bool flag = false;
					double num3 = 0.0;
					string text = string.Empty;
					string text2 = string.Empty;
					string text3 = string.Empty;
					string text4 = string.Empty;
					string text5 = string.Empty;
					string text6 = string.Empty;
					string empty5 = string.Empty;
					string empty6 = string.Empty;
					PurchaseOrderDAL purchaseOrderDAL = new PurchaseOrderDAL();
					purchaseOrderDAL.DelteTempTablePOPic(ModUtlVariables.gObjUserInfo.POSCode, sqlTransaction);
					if (chkShowProductPicture.Checked)
					{
						proPOPrint_NEW(sqlTransaction);
					}
					empty4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT   count(DISTINCT tblDefProducts.product_Code) as Design FROM         tblProductItem INNER JOIN                   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                  tblPurchaseOrderDetail ON tblProductItem.Product_Item_ID = tblPurchaseOrderDetail.product_item_id  Where (tblPurchaseOrderDetail.po_id = ", grdAll.GetRow().Cells[0].Value), " )  "), " and (tblPurchaseOrderDetail.Shop_id = "), grdAll.GetRow().Cells[14].Value), " ) "), " and (tblPurchaseOrderDetail.UserType = '"), grdAll.GetRow().Cells[16].Value), "' ) "));
					DataRow dataRow = new DALReports().ReturnDataRow(empty4);
					num = Conversions.ToInteger(dataRow[0]);
					empty4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     field_name, field_code, phone1, mobile, address, Contact_Person, Supplier_NTN  FROM         tblDefSuppliers WHERE     (supplier_id = ", grdAll.GetRow().Cells[5].Value), ")"));
					DataRow dataRow2 = new DALReports().ReturnDataRow(empty4);
					if (dataRow2 != null)
					{
						text = dataRow2["field_code"].ToString();
						text2 = dataRow2["field_name"].ToString();
						text6 = dataRow2["phone1"].ToString() + " - " + dataRow2["mobile"].ToString();
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow2["mobile"].ToString(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow2["phone1"].ToString(), string.Empty, TextCompare: false) == 0))
						{
							text6 = text6.Replace("-", "");
						}
						text3 = dataRow2["address"].ToString();
						text4 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["Supplier_NTN"])), "", RuntimeHelpers.GetObjectValue(dataRow2["Supplier_NTN"])));
						text5 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["Contact_Person"])), "", RuntimeHelpers.GetObjectValue(dataRow2["Contact_Person"])));
					}
					int num4 = 0;
					int num5;
					int num6;
					do
					{
						array[num4] = "Null";
						array2[num4] = 0.0;
						num4++;
						num5 = num4;
						num6 = 14;
					}
					while (num5 <= num6);
					empty4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT DISTINCT tblDefSizes.field_Code, tblDefSizes.field_Name FROM          tblPurchaseOrderDetail INNER JOIN  tblProductItem ON tblPurchaseOrderDetail.product_item_id = tblProductItem.Product_Item_ID INNER JOIN        tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id   WHERE     (tblPurchaseOrderDetail.po_id = ", grdAll.GetRow().Cells[0].Value), " )  "), " and tblPurchaseOrderDetail.usertype = '"), grdAll.GetRow().Cells[16].Value), "'  "), " and (tblPurchaseOrderDetail.Shop_id = "), grdAll.GetRow().Cells[14].Value), " ) "), " ORDER BY tblDefSizes.field_Code"));
					DataTable dataTable = new DALReports().GetDataTable(empty4);
					if (dataTable.Rows.Count != 0)
					{
						if (dataTable.Rows.Count > 12)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidSizesCntShdBeLess"));
							return;
						}
						int num7 = dataTable.Rows.Count - 1;
						int num8 = 0;
						while (true)
						{
							int num9 = num8;
							num6 = num7;
							if (num9 > num6)
							{
								break;
							}
							array[num8] = Conversions.ToString(dataTable.Rows[num8][0]);
							num8++;
						}
					}
					int num10 = (chkShowProductPrice.Checked ? 1 : 0);
					grdResults.Row = 0;
					int length = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")));
					empty = Strings.Left(Conversions.ToString(grdResults.GetRow().Cells[1].Value), length);
					empty2 = Conversions.ToString(grdResults.GetRow().Cells[4].Value);
					num2 = 0.0;
					flag = false;
					string text7 = "yyyy/MM/dd";
					empty4 = "truncate table tblTempPO";
					string commandText = empty4;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					GridEXRow[] rows = grdResults.GetRows();
					double num11 = default(double);
					double num12 = default(double);
					foreach (GridEXRow gridEXRow in rows)
					{
						flag = false;
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(Conversions.ToString(gridEXRow.Cells[1].Value), length), empty, TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow.Cells[4].Value, empty2, TextCompare: false)) ? true : false)
						{
							empty = Strings.Left(Conversions.ToString(gridEXRow.Cells[1].Value), length);
							empty2 = Conversions.ToString(gridEXRow.Cells[4].Value);
							num11 = Conversions.ToDouble(gridEXRow.Cells[10].Value);
							num12 = Conversions.ToDouble(gridEXRow.Cells[9].Value);
							int length2 = Enum.GetValues(typeof(EnumResultsGrid)).Length;
							int num13 = grdResults.RootTable.Columns.Count - 2;
							int num14 = length2;
							while (true)
							{
								int num15 = num14;
								num6 = num13;
								if (num15 > num6)
								{
									break;
								}
								if (Conversion.Val(gridEXRow.Cells[num14].Value.ToString()) != 0.0)
								{
									empty6 = Strings.Trim(grdResults.RootTable.Columns[num14].Caption);
									int num16 = 0;
									int num17;
									do
									{
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(array[num16]), empty6, TextCompare: false) == 0)
										{
											array2[num16] = Conversions.ToDouble(gridEXRow.Cells[num14].Value);
											break;
										}
										num16++;
										num17 = num16;
										num6 = 14;
									}
									while (num17 <= num6);
								}
								num14++;
							}
							num2 = Conversions.ToDouble(gridEXRow.Cells["Total"].Value);
							continue;
						}
						empty = Strings.Left(Conversions.ToString(grdResults.GetRow(gridEXRow.RowIndex - 1).Cells[1].Value), length);
						empty2 = Conversions.ToString(grdResults.GetRow(gridEXRow.RowIndex - 1).Cells[4].Value);
						empty4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblTempPO              (Po_Number, PO_date, Delivery_date, Destination_address,Supplier_Code, Supplier_Name, Supplier_NTN, Contact_Person, Supplier_address,Contact_No, Design, Article_Code,              Color_Name, Article_FP, Article_BP, s1_Name, S1, S2_Name, S2, S3_Name, S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name,             S8, S9_Name, S9, S10_Name, S10, S11_Name, S11, S12_Name, S12, S13_Name, S13, S14_Name, S14, S15_Name ,S15 , QtyTotal, Payment_Terms,Supplier_Article,Product_Retail_Price,IsShowPrice,po_ref_no,Pos_Code) VALUES     (" + txtPoNo.Text, ",'"), dtpIssueDate.Value.ToString("yyyy-MM-dd")), "','"), dtpDeliveryDate.Value.ToString("yyyy/MM/dd")), "' ,'"), txtAddress.Text.Trim().Replace("'", "''")), "'"), " ,'"), text.Trim().Replace("'", "''")), "' , '"), text2.Trim().Replace("'", "''")), "', '"), text4.Trim().Replace("'", "''")), "', '"), text5.Trim().Replace("'", "''")), "', '"), text3.Trim().Replace("'", "''")), "','"), text6.Trim().Replace("'", "''")), "',"), Conversions.ToString(num)), ""), " ,'"), empty), "','"), empty2), "',"), Conversions.ToString(num11)), ","), Conversions.ToString(num12)), ",'"), array[0]), "',"), Conversions.ToString(array2[0])), ",'"), array[1]), "',"), Conversions.ToString(array2[1])), ",'"), array[2]), "'"), " ,"), Conversions.ToString(array2[2])), ",'"), array[3]), "',"), Conversions.ToString(array2[3])), ","), " '"), array[4]), "',"), Conversions.ToString(array2[4])), ",'"), array[5]), "',"), Conversions.ToString(array2[5])), ",'"), array[6]), "',"), Conversions.ToString(array2[6])), ",'"), array[7]), "',"), Conversions.ToString(array2[7])), ",'"), array[8]), "',"), Conversions.ToString(array2[8])), ","), " '"), array[9]), "',"), Conversions.ToString(array2[9])), ",'"), array[10]), "',"), Conversions.ToString(array2[10])), ",'"), array[11]), "',"), Conversions.ToString(array2[11])), ",'"), array[12]), "',"), Conversions.ToString(array2[12])), ",'"), array[13]), "',"), Conversions.ToString(array2[13])), ","), " '"), array[14]), "',"), Conversions.ToString(array2[14])), ","), Conversions.ToString(num2)), " ,'', '"), grdResults.GetRow(gridEXRow.RowIndex - 1).Cells[8].Value.ToString().Trim().Replace("'", "''")), "',"), grdResults.GetRow(gridEXRow.RowIndex - 1).Cells[9].Value), ","), num10), ", '"), txtRefNo.Text), "','"), ModUtlVariables.gObjUserInfo.POSCode), "' )"));
						string commandText2 = empty4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						empty = Strings.Left(Conversions.ToString(gridEXRow.Cells[1].Value), length);
						empty2 = Conversions.ToString(gridEXRow.Cells[4].Value);
						num11 = Conversions.ToDouble(gridEXRow.Cells[10].Value);
						num12 = Conversions.ToDouble(gridEXRow.Cells[9].Value);
						num2 = 0.0;
						int num18 = 0;
						int num19;
						do
						{
							array2[num18] = 0.0;
							num18++;
							num19 = num18;
							num6 = 14;
						}
						while (num19 <= num6);
						int length3 = Enum.GetValues(typeof(EnumResultsGrid)).Length;
						int num20 = grdResults.RootTable.Columns.Count - 2;
						int num21 = length3;
						while (true)
						{
							int num22 = num21;
							num6 = num20;
							if (num22 > num6)
							{
								break;
							}
							if (Conversion.Val(gridEXRow.Cells[num21].Value.ToString()) != 0.0)
							{
								empty6 = Strings.Trim(grdResults.RootTable.Columns[num21].Caption);
								int num23 = 0;
								int num24;
								do
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(array[num23]), empty6, TextCompare: false) == 0)
									{
										array2[num23] = Conversions.ToDouble(gridEXRow.Cells[num21].Value);
										break;
									}
									num23++;
									num24 = num23;
									num6 = 14;
								}
								while (num24 <= num6);
							}
							num21++;
						}
						num2 = Conversions.ToDouble(gridEXRow.Cells["Total"].Value);
					}
					if (!flag)
					{
						empty4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblTempPO              (Po_Number, PO_date, Delivery_date, Destination_address,Supplier_Code, Supplier_Name, Supplier_NTN, Contact_Person, Supplier_address,Contact_No, Design, Article_Code,              Color_Name, Article_FP, Article_BP, s1_Name, S1, S2_Name, S2, S3_Name, S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name,             S8, S9_Name, S9, S10_Name, S10, S11_Name, S11, S12_Name, S12, S13_Name, S13, S14_Name, S14, S15_Name ,S15 , QtyTotal, Payment_Terms,Supplier_Article,Product_Retail_Price,IsShowPrice,po_ref_no,pos_code) VALUES     (" + txtPoNo.Text, ",'"), dtpIssueDate.Value.ToString("yyyy-MM-dd")), "','"), dtpDeliveryDate.Value.ToString("yyyy-MM-dd")), "' ,'"), txtAddress.Text.Trim().Replace("'", "''")), "'"), " ,'"), text.Trim().Replace("'", "''")), "' , '"), text2.Trim().Replace("'", "''")), "', '"), text4.Trim().Replace("'", "''")), "', '"), text5.Trim().Replace("'", "''")), "', '"), text3.Trim().Replace("'", "''")), "','"), text6.Trim().Replace("'", "''")), "',"), Conversions.ToString(num)), ""), " ,'"), empty), "','"), empty2), "',"), Conversions.ToString(num11)), ","), Conversions.ToString(num12)), ",'"), array[0]), "',"), Conversions.ToString(array2[0])), ",'"), array[1]), "',"), Conversions.ToString(array2[1])), ",'"), array[2]), "'"), " ,"), Conversions.ToString(array2[2])), ",'"), array[3]), "',"), Conversions.ToString(array2[3])), ","), " '"), array[4]), "',"), Conversions.ToString(array2[4])), ",'"), array[5]), "',"), Conversions.ToString(array2[5])), ",'"), array[6]), "',"), Conversions.ToString(array2[6])), ",'"), array[7]), "',"), Conversions.ToString(array2[7])), ",'"), array[8]), "',"), Conversions.ToString(array2[8])), ","), " '"), array[9]), "',"), Conversions.ToString(array2[9])), ",'"), array[10]), "',"), Conversions.ToString(array2[10])), ",'"), array[11]), "',"), Conversions.ToString(array2[11])), ",'"), array[12]), "',"), Conversions.ToString(array2[12])), ",'"), array[13]), "',"), Conversions.ToString(array2[13])), ","), " '"), array[14]), "',"), Conversions.ToString(array2[14])), ","), Conversions.ToString(num2)), " ,'', '"), grdResults.GetRow(grdResults.GetRows().Length - 1).Cells[8].Value.ToString().Trim().Replace("'", "''")), "',"), grdResults.GetRow(grdResults.GetRows().Length - 1).Cells[9].Value), ","), num10), ", '"), txtRefNo.Text), "','"), ModUtlVariables.gObjUserInfo.POSCode), "' )"));
						string commandText3 = empty4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					}
					double num25 = 0.0;
					double num26 = 0.0;
					empty4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT SUM(Total_ST_Amount) AS ST, SUM(DiscTotal) AS Disc FROM tblPurchaseOrderDetail WHERE shop_id = ", grdAll.GetRow().Cells[14].Value), " AND po_id = "), grdAll.GetRow().Cells[0].Value));
					SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty4, null);
					if (sqlDataReader.HasRows)
					{
						sqlDataReader.Read();
						num26 = Convert.ToDouble(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(sqlDataReader["ST"])));
						num25 = Convert.ToDouble(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(sqlDataReader["Disc"])));
					}
					sqlDataReader.Close();
					Hashtable hashtable = new Hashtable();
					ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnPrintCRR.Name, TextCompare: false) == 0)
					{
						hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseOrderNew.rpt");
						hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
						hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
						hashtable.Add("TotalDiscount", num25);
						hashtable.Add("TotalTax", num26);
						hashtable.Add("pos_Code", ModUtlVariables.gObjUserInfo.POSCode);
						hashtable.Add("mPos_Code", ModUtlVariables.gObjUserInfo.POSCode);
						hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
						hashtable.Add("blnEnablePointInPrice", global::Utility.Utility.gintAmountRound);
						if (chkShowProductPicture.Checked)
						{
							hashtable.Add("IsEnablePics", true);
						}
						else
						{
							hashtable.Add("IsEnablePics", false);
						}
						if (mobjControlList["btnPrint"] == null)
						{
							hashtable.Add("PrintRights", "False");
						}
						else
						{
							hashtable.Add("PrintRights", "True");
						}
						if (mobjControlList["btnExport"] == null)
						{
							hashtable.Add("ExportRights", "False");
						}
						else
						{
							hashtable.Add("ExportRights", "True");
						}
						global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
					}
					else
					{
						proPOPrint_NEW(sqlTransaction);
						btnPrintPOmatrixFixed_Click();
					}
					sqlTransaction.Commit();
					rptViewer rptViewer2 = new rptViewer();
					rptViewer2.Text = Text;
					rptViewer2.Show();
				}
				catch (SqlException ex)
				{
					ProjectData.SetProjectError(ex);
					SqlException ex2 = ex;
					sqlTransaction.Rollback();
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
					sqlTransaction.Rollback();
					ProjectData.ClearProjectError();
				}
				finally
				{
					sqlConnection.Close();
				}
			}
		}
	}

	private void frmCustomerType_KeyDown(object sender, KeyEventArgs e)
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
					Update1();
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
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAll_SelectionChanged(null, null);
					TabPOMatrix.SelectedTab = TabPgTransactions;
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.H))
			{
				if (grdResults.RecordCount > 0)
				{
					grdDtlRecords_RowDoubleClick(grdResults, null);
				}
			}
			else if (e.Alt & (e.KeyCode == Keys.H))
			{
				if (btnHold.Enabled & grpHolding.Visible)
				{
					btnHold_Click(RuntimeHelpers.GetObjectValue(sender), e);
				}
			}
			else if ((e.Alt & (e.KeyCode == Keys.T)) && (btnHIRetrieve.Enabled & grpHolding.Visible))
			{
				btnHIRetrieve_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void frmCustomerType_Resize(object sender, EventArgs e)
	{
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
			{
				grdAll.MoveFirst();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
			{
				grdAll.MovePrevious();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
			{
				grdAll.MoveNext();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
			{
				grdAll.MoveLast();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlAddSupplier1_SupplierAdded(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.AddSupplierListToHashTable();
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
			cmbVendors.DisplayMember = "Supplier Name";
			cmbVendors.ValueMember = "Supplier ID";
			cmbVendors.DataSource = dataTable;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
				}
			}
			cmbVendors.AutoCompleteCustomSource = autoCompleteStringCollection;
			cmbSupplier.DisplayMember = "Supplier Name";
			cmbSupplier.ValueMember = "Supplier ID";
			cmbSupplier.DataSource = dataTable;
			cmbSupplier.AutoCompleteCustomSource = autoCompleteStringCollection;
			if (cmbVendors.Items.Count > 0)
			{
				cmbVendors.SelectedIndex = 0;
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

	private void grdAll_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			if (e.Row.RowType != RowType.TotalRow)
			{
				ShowRecord();
				if (grdResults.RowCount > 0)
				{
					TabPOMatrix.SelectedTab = TabpgResult;
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOCantOpen"));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.ToString());
			ProjectData.ClearProjectError();
		}
	}

	public void UiCtrlScreenLock1_GetLogIn()
	{
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
		ApplySecurity(LastMode);
	}

	private void grdDtlRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmProductPurchaseHistory.Name);
			if ((formSecurityControls["Purchase"] != null) | (formSecurityControls["Sale"] != null) | (formSecurityControls["ProductInfo"] != null))
			{
				ModUtlGlobalFunctions.ShowProgressBar("Sale and purchase history.");
				frmProductPurchaseHistory frmProductPurchaseHistory2 = new frmProductPurchaseHistory();
				frmProductPurchaseHistory2.ItemID = Conversions.ToInteger(grdResults.GetRow().Cells[0].Text);
				frmProductPurchaseHistory2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				frmProductPurchaseHistory2.SupplierID = Conversions.ToInteger(cmbVendors.SelectedValue);
				ModUtlGlobalFunctions.ApplyStyleSheet(frmProductPurchaseHistory2, frmProductPurchaseHistory2.Name);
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
			ProjectData.ClearProjectError();
		}
	}

	private void grdResults_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		if (grdResults.RowCount > 0)
		{
			grdResults.Delete();
		}
	}

	private void cmbVendors_KeyDown(object sender, KeyEventArgs e)
	{
		if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
		{
			if (e.KeyCode == Keys.F2)
			{
				UiCtrlAddSupplier1.btnAddSupplier_Click(null, null);
			}
		}
		else if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop && e.KeyCode == Keys.F2)
		{
			UiCtrlAddSupplier1.btnAddSupplier_Click(null, null);
		}
	}

	private void cmbVendors_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (cmbVendors.FindStringExact(cmbVendors.Text) < 0)
			{
				cmbVendors.SelectedIndex = 0;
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

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtProduct.AllowHold = chkHoldProduct.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private bool ZeroRate()
	{
		bool result = default(bool);
		try
		{
			if (grdResults.RecordCount > 0)
			{
				grdResults.MoveFirst();
			}
			int recordCount = grdResults.RecordCount;
			int num = 0;
			while (true)
			{
				int num2 = num;
				int num3 = recordCount;
				if (num2 > num3)
				{
					break;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdResults.GetValue(10))) == 0.0)
				{
					result = true;
					return result;
				}
				grdResults.MoveNext();
				num = checked(num + 1);
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckZeroQty()
	{
		bool result = default(bool);
		try
		{
			GridEXRow[] rows = grdResults.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (Conversion.Val(gridEXRow.Cells["Total"].Value.ToString()) == 0.0)
				{
					result = true;
					return result;
				}
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public frmPOMatrix()
	{
		base.KeyDown += frmCustomerType_KeyDown;
		base.Resize += frmCustomerType_Resize;
		base.FormClosed += frmPOMatrix_FormClosed;
		base.Activated += frmPOMatrix_Activated;
		base.Load += frmPOMatrix_Load;
		base.Shown += frmPOMatrix_Shown;
		__ENCAddToList(this);
		DatalogEntery = false;
		CurrentFile = "";
		FilePath = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\SystemXML\\" + global::Utility.Utility.EnumProjectForms.frmPurchaseOrderSpreadSheet.ToString() + "\\"));
		temp = false;
		objdall = new SMSConfigurationDAL();
		InitializeComponent();
		try
		{
			DatalogEntery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void MakeXMLFile(string MasterFile, string DetailFile)
	{
		DataSet dataSet = new DataSet("dataset");
		DataTable dataTable = new DataTable("Datatable");
		dataTable.Columns.Add("column_name");
		dataTable.Columns.Add("column_value");
		DataRow dataRow = dataTable.NewRow();
		dataRow[0] = lstLineItems.Name;
		dataRow[1] = lstLineItems.SelectedIndex;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = lstCodes.Name;
		dataRow[1] = lstCodes.SelectedIDs;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = lstShops.Name;
		dataRow[1] = lstShops.SelectedIDs;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = cmbVendors.Name;
		dataRow[1] = cmbVendors.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtAddress.Name;
		dataRow[1] = txtAddress.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = dtpIssueDate.Name;
		dataRow[1] = dtpIssueDate.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = dtpDeliveryDate.Name;
		dataRow[1] = dtpDeliveryDate.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtRefNo.Name;
		dataRow[1] = txtRefNo.Text;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = txtPoNo.Name;
		dataRow[1] = txtPoNo.Text;
		dataTable.Rows.Add(dataRow);
		dataSet.Tables.Add(dataTable);
		if (Directory.Exists(FilePath))
		{
			dataSet.WriteXml(FilePath + MasterFile);
		}
		else
		{
			Directory.CreateDirectory(FilePath);
			dataSet.WriteXml(FilePath + MasterFile);
		}
		try
		{
			DataTable dataTable2 = (DataTable)grdResults.DataSource;
			if (dataTable2.Rows.Count != 0)
			{
				dataTable2.TableName = "Datatable";
				dataTable2.WriteXml(FilePath + DetailFile, XmlWriteMode.WriteSchema);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnHold_Click(object sender, EventArgs e)
	{
		if (grdResults.RecordCount == 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please load at least one product in the grid.");
			return;
		}
		int maxNoOfXML = ModUtlGlobalFunctions.GetMaxNoOfXML(FilePath, Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0)
		{
			CurrentFile = "M-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-POM-" + Conversions.ToString(checked(maxNoOfXML + 1)) + ".xml";
		}
		string[] array = CurrentFile.Split('-');
		try
		{
			MakeXMLFile(CurrentFile, "D-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-POM-" + array[3]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, TempFileMaster, TextCompare: false) != 0)
			{
				object right = CurrentFile.Replace(".xml", "");
				MessageBox.Show(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Your purchase order Matrix has been saved as ", right), ". ")), "Purchase Order Matrix", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (File.Exists(FilePath + TempFileMaster))
				{
					File.Delete(FilePath + TempFileMaster);
					File.Delete(FilePath + TempFileDetail);
				}
			}
			CurrentFile = "";
			ReSetControls();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Console.WriteLine(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnHIRetrieve_Click(object sender, EventArgs e)
	{
		try
		{
			frmSearchXMLFile frmSearchXMLFile2 = new frmSearchXMLFile();
			frmSearchXMLFile2.enumForms = global::Utility.Utility.EnumProjectForms.frmPurchaseOrderSpreadSheet;
			frmSearchXMLFile2.FormText = Text;
			if (frmSearchXMLFile2.ShowDialog() == DialogResult.OK)
			{
				string[] array = (string[])NewLateBinding.LateGet(frmSearchXMLFile2.Tag, null, "Split", new object[1] { "-" }, null, null, null);
				CurrentFile = Conversions.ToString(frmSearchXMLFile2.Tag);
				loadXMLfiles(Conversions.ToString(frmSearchXMLFile2.Tag), "D-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-POM-" + array[3]);
				timerForHolding.Enabled = false;
				frmSearchXMLFile2.Close();
			}
			else
			{
				frmSearchXMLFile2.Close();
			}
			CheckFileNumberForButtonDisable();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void loadXMLfiles(string MasterFile, string DetailFile)
	{
		DataSet dataSet = new DataSet();
		dataSet.ReadXml(FilePath + MasterFile);
		DataTable dataTable = dataSet.Tables[0];
		lstLineItems.SetSelected(Conversions.ToInteger(dataTable.Rows[0][1].ToString()), value: true);
		lstCodes.SelectItemsByIDs(dataTable.Rows[1][1].ToString());
		lstShops.SelectItemsByIDs(dataTable.Rows[2][1].ToString());
		cmbVendors.Text = dataTable.Rows[3][1].ToString();
		txtAddress.Text = dataTable.Rows[4][1].ToString();
		dtpIssueDate.Text = dataTable.Rows[5][1].ToString();
		dtpDeliveryDate.Text = dataTable.Rows[6][1].ToString();
		txtRefNo.Text = dataTable.Rows[7][1].ToString();
		txtPoNo.Text = dataTable.Rows[8][1].ToString();
		DataSet dataSet2 = new DataSet();
		if (File.Exists(FilePath + DetailFile))
		{
			dataSet2.ReadXml(FilePath + DetailFile);
			try
			{
				DataTable dataSource = dataSet2.Tables[0];
				grdResults.DataSource = dataSource;
				grdResults.RetrieveStructure();
				TabPOMatrix.Selecting -= TabPOMatrix_Selecting;
				TabPOMatrix.SelectedTab = TabpgResult;
				TabPOMatrix.Selecting += TabPOMatrix_Selecting;
				ApplyGridSettings(grdResults.Name);
				grdResults.AllowDelete = InheritableBoolean.True;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void DeleteFiles(string file1 = "")
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(file1, "", TextCompare: false) != 0)
		{
			CurrentFile = file1;
		}
		else
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0) & !temp)
			{
				return;
			}
			if (temp & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) == 0))
			{
				File.Delete(FilePath + TempFileMaster);
				File.Delete(FilePath + TempFileDetail);
			}
			else if (temp)
			{
				File.Delete(FilePath + TempFileMaster);
				File.Delete(FilePath + TempFileDetail);
			}
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CurrentFile, "", TextCompare: false) != 0)
		{
			File.Delete(FilePath + CurrentFile);
			string[] array = CurrentFile.Split('-');
			File.Delete(FilePath + "D-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-POM-" + array[3]);
		}
		CurrentFile = "";
	}

	private void frmPOMatrix_FormClosed(object sender, FormClosedEventArgs e)
	{
		timerForHolding.Stop();
		timerForHolding.Enabled = false;
	}

	private void timerForHolding_Disposed(object sender, EventArgs e)
	{
		timerForHolding.Enabled = false;
	}

	private void timerForHolding_Tick(object sender, EventArgs e)
	{
		if (grdResults.RecordCount == 0)
		{
			timerForHolding.Stop();
			timerForHolding.Enabled = false;
		}
		else if ((grdResults.RowCount != 0) & (LastMode == global::Utility.Utility.EnumDataMode.New))
		{
			if (!Directory.Exists(FilePath))
			{
				Directory.CreateDirectory(FilePath);
			}
			MakeXMLFile(TempFileMaster, TempFileDetail);
			temp = true;
		}
	}

	private void grdResults_RowCountChanged(object sender, EventArgs e)
	{
		try
		{
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) != 0) & (time != 0)) && !timerForHolding.Enabled)
			{
				timerForHolding.Enabled = true;
				timerForHolding.Interval = checked(1000 * time);
				timerForHolding.Start();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmPOMatrix_Shown(object sender, EventArgs e)
	{
		try
		{
			if (((time != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) != 0)) && File.Exists(FilePath + TempFileMaster))
			{
				int num = (int)MessageBox.Show("There is an unsaved record. Do you want to reload it?", "Candela", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (num == 6)
				{
					loadXMLfiles(TempFileMaster, TempFileDetail);
					File.Delete(FilePath + TempFileDetail);
					File.Delete(FilePath + TempFileMaster);
				}
				else
				{
					File.Delete(FilePath + TempFileDetail);
					File.Delete(FilePath + TempFileMaster);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCheckSizes_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				grdResults.Refresh();
				DataTable dataTable = (DataTable)grdResults.DataSource;
				dataTable.AcceptChanges();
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
					int num5 = Conversions.ToInteger(dataRow[0]);
					DataTable comnitionId = GetComnitionId(Conversions.ToInteger(dataRow[0]));
					int combinitionId = Conversions.ToInteger(comnitionId.Rows[0][1]);
					int productID = Conversions.ToInteger(comnitionId.Rows[0][0]);
					DataTable productSKUs = new GRNDAL().GetProductSKUs(productID, combinitionId);
					int num6 = dataTable.Columns.Count - 2;
					int num7 = 13;
					while (true)
					{
						int num8 = num7;
						num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						foreach (DataRow row in productSKUs.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Columns[num7].Caption, row[0], TextCompare: false) && ((dataTable.Rows[num2][num7] == null) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][num7]))))
							{
								dataTable.Rows[num2][num7] = 0;
							}
						}
						num7++;
					}
					dataTable.AcceptChanges();
					num2++;
				}
				dataTable.AcceptChanges();
				grdResults.DataSource = dataTable;
				grdResults.RetrieveStructure();
				ApplyGridSettings(grdResults.Name);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private DataTable GetComnitionId(int productitemid)
	{
		try
		{
			string strSql = "select Product_Id,combinition_id from tblproductitem where product_item_id=" + Conversions.ToString(productitemid) + "";
			return new DAL.DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GroupBox6_Enter(object sender, EventArgs e)
	{
	}

	private void btnPrintPOmatrixFixed_Click()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\crptPOMatrix.rpt");
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInAmount", global::Utility.Utility.gintAmountRound);
			hashtable.Add("CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("@POS_Code", ModUtlVariables.gObjUserInfo.POSCode);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnReports_ButtonClick(object sender, EventArgs e)
	{
		try
		{
			btnPrintCR_Click(btnPrintCRR, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnGRN_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmGRN);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnGroupRights_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.FrmGroupRights);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnGRNMatarix_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmGRNMatrix);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSupplier_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefSupplier);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnPO_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmPurchaseOrder);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnUser_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefSecurityUser);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void chkAllDates_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			dtpFirst.ValueChanged -= dtpFirst_ValueChanged;
			dtpEnd.ValueChanged -= dtpFirst_ValueChanged;
			dtpEnd.Enabled = !chkAllDates.Checked;
			dtpFirst.Enabled = !chkAllDates.Checked;
			dtpFirst.ValueChanged += dtpFirst_ValueChanged;
			dtpEnd.ValueChanged += dtpFirst_ValueChanged;
			GetAllRecords();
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
