using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
public class frmPhysicalAuditSession : Form, IGeneral
{
	public enum EnumGridSession
	{
		ProductItemId,
		ProductCode,
		ProductName,
		Quantity,
		Cost,
		PackQty,
		UnitQty,
		ConvFact,
		Location,
		FileLocation,
		HiddenChanges,
		ModifyLocation
	}

	public enum EnumGridSessionRecords
	{
		ShopID,
		SessionID,
		SessionName,
		SessionDate,
		SessionStatus,
		SessionType,
		Check
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPhysicalAuditSession")]
	private TabControl _TabPhysicalAuditSession;

	[AccessedThroughProperty("TabPgPhyAuditSession")]
	private TabPage _TabPgPhyAuditSession;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpBoxSearchCriteria")]
	private GroupBox _grpBoxSearchCriteria;

	[AccessedThroughProperty("lblProductCode")]
	private Label _lblProductCode;

	[AccessedThroughProperty("txtSystemInventory")]
	private TextBox _txtSystemInventory;

	[AccessedThroughProperty("lblProductQty")]
	private Label _lblProductQty;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("chkEnableProductQty")]
	private CheckBox _chkEnableProductQty;

	[AccessedThroughProperty("chkDistinctProduct")]
	private CheckBox _chkDistinctProduct;

	[AccessedThroughProperty("chkHoldProductHelp")]
	private CheckBox _chkHoldProductHelp;

	[AccessedThroughProperty("btnLoadProducts")]
	private Button _btnLoadProducts;

	[AccessedThroughProperty("btnLoadData")]
	private Button _btnLoadData;

	[AccessedThroughProperty("txtSaveSessionName")]
	private TextBox _txtSaveSessionName;

	[AccessedThroughProperty("lblSavedSessionName")]
	private Label _lblSavedSessionName;

	[AccessedThroughProperty("grpBoxSessionName")]
	private GroupBox _grpBoxSessionName;

	[AccessedThroughProperty("btnCancelSessionName")]
	private Button _btnCancelSessionName;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[AccessedThroughProperty("txtSessionName")]
	private TextBox _txtSessionName;

	[AccessedThroughProperty("lblSessionName")]
	private Label _lblSessionName;

	[AccessedThroughProperty("dlgOpenSessionsFile")]
	private OpenFileDialog _dlgOpenSessionsFile;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnFastLoad")]
	private Button _btnFastLoad;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("grpSearchLoader")]
	private GroupBox _grpSearchLoader;

	[AccessedThroughProperty("btnCancelSearch")]
	private Button _btnCancelSearch;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("btnExecuteProd")]
	private Button _btnExecuteProd;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("tpSessionRecords")]
	private TabPage _tpSessionRecords;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("grdSessionRecords")]
	private GridEX _grdSessionRecords;

	[AccessedThroughProperty("btnLoadWithRack")]
	private Button _btnLoadWithRack;

	[AccessedThroughProperty("dlgOpenFileWithRack")]
	private OpenFileDialog _dlgOpenFileWithRack;

	private NameValueCollection mobjControlList;

	private bool blnProductAdded;

	private string _UseFor;

	private bool blnLoadedFromFile;

	private int intQtyFromFile;

	private PhysicalInventoryChecks _PhysicalInvChecks;

	private string strSessionPrefix;

	private string strNotInPhyAuditFilePath;

	private DataTable _DispatchProducts;

	private DataTable _SavedPhysicalSessions;

	private DataTable _SavedGRNSessions;

	private string _SessionName;

	private string _SessionPath;

	private string _SessionStatus;

	private SupplierInvoice _SupplierInvoice;

	private bool blnDuplicateSessionExists;

	private bool blnSaved;

	private bool blnUpdate;

	private bool IsReplicated;

	private DataTable DTProduWithConvFact;

	public int shopID;

	public int sessionID;

	private bool BypassRFIDRestriction;

	private bool ShopFlag;

	private bool blnWithRack;

	internal virtual TabControl TabPhysicalAuditSession
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPhysicalAuditSession;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPhysicalAuditSession_SelectedIndexChanged;
			if (_TabPhysicalAuditSession != null)
			{
				_TabPhysicalAuditSession.SelectedIndexChanged -= value2;
			}
			_TabPhysicalAuditSession = value;
			if (_TabPhysicalAuditSession != null)
			{
				_TabPhysicalAuditSession.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgPhyAuditSession
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPhyAuditSession;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgPhyAuditSession = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_CellUpdated;
			ColumnActionEventHandler value3 = grdAllRecords_ColumnButtonClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated -= value2;
				_grdAllRecords.ColumnButtonClick -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated += value2;
				_grdAllRecords.ColumnButtonClick += value3;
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

	internal virtual GroupBox grpBoxSearchCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxSearchCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxSearchCriteria = value;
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

	internal virtual TextBox txtSystemInventory
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSystemInventory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSystemInventory_KeyPress;
			KeyEventHandler value3 = txtSystemInventory_KeyDown;
			CancelEventHandler value4 = txtSystemInventory_Validating;
			if (_txtSystemInventory != null)
			{
				_txtSystemInventory.KeyPress -= value2;
				_txtSystemInventory.KeyDown -= value3;
				_txtSystemInventory.Validating -= value4;
			}
			_txtSystemInventory = value;
			if (_txtSystemInventory != null)
			{
				_txtSystemInventory.KeyPress += value2;
				_txtSystemInventory.KeyDown += value3;
				_txtSystemInventory.Validating += value4;
			}
		}
	}

	internal virtual Label lblProductQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductQty = value;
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

	internal virtual CheckBox chkEnableProductQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnableProductQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkEnableProductQty_CheckedChanged;
			if (_chkEnableProductQty != null)
			{
				_chkEnableProductQty.CheckedChanged -= value2;
			}
			_chkEnableProductQty = value;
			if (_chkEnableProductQty != null)
			{
				_chkEnableProductQty.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkDistinctProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDistinctProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDistinctProduct = value;
		}
	}

	internal virtual CheckBox chkHoldProductHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldProductHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldProductHelp_CheckedChanged;
			if (_chkHoldProductHelp != null)
			{
				_chkHoldProductHelp.CheckedChanged -= value2;
			}
			_chkHoldProductHelp = value;
			if (_chkHoldProductHelp != null)
			{
				_chkHoldProductHelp.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnLoadProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadProducts_Click;
			if (_btnLoadProducts != null)
			{
				_btnLoadProducts.Click -= value2;
			}
			_btnLoadProducts = value;
			if (_btnLoadProducts != null)
			{
				_btnLoadProducts.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadData
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadData_Click;
			if (_btnLoadData != null)
			{
				_btnLoadData.Click -= value2;
			}
			_btnLoadData = value;
			if (_btnLoadData != null)
			{
				_btnLoadData.Click += value2;
			}
		}
	}

	internal virtual TextBox txtSaveSessionName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSaveSessionName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSaveSessionName = value;
		}
	}

	internal virtual Label lblSavedSessionName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSavedSessionName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSavedSessionName = value;
		}
	}

	internal virtual GroupBox grpBoxSessionName
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxSessionName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxSessionName = value;
		}
	}

	internal virtual Button btnCancelSessionName
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelSessionName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelSessionName_Click;
			if (_btnCancelSessionName != null)
			{
				_btnCancelSessionName.Click -= value2;
			}
			_btnCancelSessionName = value;
			if (_btnCancelSessionName != null)
			{
				_btnCancelSessionName.Click += value2;
			}
		}
	}

	internal virtual Button btnOK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOK_Click;
			if (_btnOK != null)
			{
				_btnOK.Click -= value2;
			}
			_btnOK = value;
			if (_btnOK != null)
			{
				_btnOK.Click += value2;
			}
		}
	}

	internal virtual TextBox txtSessionName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSessionName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSessionName_KeyPress;
			if (_txtSessionName != null)
			{
				_txtSessionName.KeyPress -= value2;
			}
			_txtSessionName = value;
			if (_txtSessionName != null)
			{
				_txtSessionName.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblSessionName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSessionName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSessionName = value;
		}
	}

	internal virtual OpenFileDialog dlgOpenSessionsFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _dlgOpenSessionsFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = dlgOpenSessionsFile_FileOk;
			if (_dlgOpenSessionsFile != null)
			{
				_dlgOpenSessionsFile.FileOk -= value2;
			}
			_dlgOpenSessionsFile = value;
			if (_dlgOpenSessionsFile != null)
			{
				_dlgOpenSessionsFile.FileOk += value2;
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

	internal virtual Button btnFastLoad
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFastLoad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFastLoad_Click;
			if (_btnFastLoad != null)
			{
				_btnFastLoad.Click -= value2;
			}
			_btnFastLoad = value;
			if (_btnFastLoad != null)
			{
				_btnFastLoad.Click += value2;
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

	internal virtual Button btnCriteriaLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCriteriaLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCriteriaLoader_Click;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click -= value2;
			}
			_btnCriteriaLoader = value;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpSearchLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearchLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearchLoader = value;
		}
	}

	internal virtual Button btnCancelSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelSearch_Click;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click -= value2;
			}
			_btnCancelSearch = value;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click += value2;
			}
		}
	}

	internal virtual Button btnExecute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExecute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnExecute = value;
		}
	}

	internal virtual uiCtrlReportCriteria UiCtrlReportCriteria1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportCriteria1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportCriteria1 = value;
		}
	}

	internal virtual Button btnExecuteProd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExecuteProd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_btnExecuteProd != null)
			{
				_btnExecuteProd.Click -= value2;
			}
			_btnExecuteProd = value;
			if (_btnExecuteProd != null)
			{
				_btnExecuteProd.Click += value2;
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
			EventHandler value2 = chkProductGroup_CheckedChanged;
			if (_chkProductGroup != null)
			{
				_chkProductGroup.CheckedChanged -= value2;
			}
			_chkProductGroup = value;
			if (_chkProductGroup != null)
			{
				_chkProductGroup.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabPage tpSessionRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _tpSessionRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tpSessionRecords = value;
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

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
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
			EventHandler value2 = Button1_Click;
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

	internal virtual GridEX grdSessionRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSessionRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowActionEventHandler value2 = grdSessionRecords_RowDoubleClick;
			if (_grdSessionRecords != null)
			{
				_grdSessionRecords.RowDoubleClick -= value2;
			}
			_grdSessionRecords = value;
			if (_grdSessionRecords != null)
			{
				_grdSessionRecords.RowDoubleClick += value2;
			}
		}
	}

	internal virtual Button btnLoadWithRack
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadWithRack;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadWithRack_Click;
			if (_btnLoadWithRack != null)
			{
				_btnLoadWithRack.Click -= value2;
			}
			_btnLoadWithRack = value;
			if (_btnLoadWithRack != null)
			{
				_btnLoadWithRack.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog dlgOpenFileWithRack
	{
		[DebuggerNonUserCode]
		get
		{
			return _dlgOpenFileWithRack;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = dlgOpenFileWithRack_FileOk;
			if (_dlgOpenFileWithRack != null)
			{
				_dlgOpenFileWithRack.FileOk -= value2;
			}
			_dlgOpenFileWithRack = value;
			if (_dlgOpenFileWithRack != null)
			{
				_dlgOpenFileWithRack.FileOk += value2;
			}
		}
	}

	public string UseFor
	{
		get
		{
			return _UseFor;
		}
		set
		{
			_UseFor = value;
		}
	}

	public PhysicalInventoryChecks PhysicalInvChecks
	{
		get
		{
			return _PhysicalInvChecks;
		}
		set
		{
			_PhysicalInvChecks = value;
		}
	}

	public DataTable DispatchProducts
	{
		get
		{
			return _DispatchProducts;
		}
		set
		{
			_DispatchProducts = value;
		}
	}

	public DataTable SavedPhyiscalSessions
	{
		get
		{
			return _SavedPhysicalSessions;
		}
		set
		{
			_SavedPhysicalSessions = value;
		}
	}

	public string SessionName
	{
		get
		{
			return _SessionName;
		}
		set
		{
			_SessionName = value;
		}
	}

	public string SessionPath
	{
		get
		{
			return _SessionPath;
		}
		set
		{
			_SessionPath = value;
		}
	}

	public string SessionStatus
	{
		get
		{
			return _SessionStatus;
		}
		set
		{
			_SessionStatus = value;
		}
	}

	public SupplierInvoice SupplierInvoice
	{
		get
		{
			return _SupplierInvoice;
		}
		set
		{
			_SupplierInvoice = value;
		}
	}

	public DataTable SavedGRNSessions
	{
		get
		{
			return _SavedGRNSessions;
		}
		set
		{
			_SavedGRNSessions = value;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmPhysicalAuditSession));
		this.TabPhysicalAuditSession = new System.Windows.Forms.TabControl();
		this.TabPgPhyAuditSession = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.grpBoxSessionName = new System.Windows.Forms.GroupBox();
		this.btnCancelSessionName = new System.Windows.Forms.Button();
		this.btnOK = new System.Windows.Forms.Button();
		this.txtSessionName = new System.Windows.Forms.TextBox();
		this.lblSessionName = new System.Windows.Forms.Label();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpBoxSearchCriteria = new System.Windows.Forms.GroupBox();
		this.btnLoadWithRack = new System.Windows.Forms.Button();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.btnFastLoad = new System.Windows.Forms.Button();
		this.txtSaveSessionName = new System.Windows.Forms.TextBox();
		this.lblSavedSessionName = new System.Windows.Forms.Label();
		this.btnLoadProducts = new System.Windows.Forms.Button();
		this.btnLoadData = new System.Windows.Forms.Button();
		this.chkHoldProductHelp = new System.Windows.Forms.CheckBox();
		this.chkEnableProductQty = new System.Windows.Forms.CheckBox();
		this.chkDistinctProduct = new System.Windows.Forms.CheckBox();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.lblProductCode = new System.Windows.Forms.Label();
		this.txtSystemInventory = new System.Windows.Forms.TextBox();
		this.lblProductQty = new System.Windows.Forms.Label();
		this.tpSessionRecords = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnDelete = new System.Windows.Forms.Button();
		this.grdSessionRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.btnExit = new System.Windows.Forms.Button();
		this.dlgOpenSessionsFile = new System.Windows.Forms.OpenFileDialog();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecuteProd = new System.Windows.Forms.Button();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.btnExecute = new System.Windows.Forms.Button();
		this.dlgOpenFileWithRack = new System.Windows.Forms.OpenFileDialog();
		this.TabPhysicalAuditSession.SuspendLayout();
		this.TabPgPhyAuditSession.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpBoxSessionName.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpBoxSearchCriteria.SuspendLayout();
		this.tpSessionRecords.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSessionRecords).BeginInit();
		this.grpSearchLoader.SuspendLayout();
		this.SuspendLayout();
		this.TabPhysicalAuditSession.Controls.Add(this.TabPgPhyAuditSession);
		this.TabPhysicalAuditSession.Controls.Add(this.tpSessionRecords);
		System.Windows.Forms.TabControl tabPhysicalAuditSession = this.TabPhysicalAuditSession;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabPhysicalAuditSession.Location = location;
		System.Windows.Forms.TabControl tabPhysicalAuditSession2 = this.TabPhysicalAuditSession;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPhysicalAuditSession2.Margin = margin;
		this.TabPhysicalAuditSession.Name = "TabPhysicalAuditSession";
		System.Windows.Forms.TabControl tabPhysicalAuditSession3 = this.TabPhysicalAuditSession;
		location = new System.Drawing.Point(0, 0);
		tabPhysicalAuditSession3.Padding = location;
		this.TabPhysicalAuditSession.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPhysicalAuditSession4 = this.TabPhysicalAuditSession;
		System.Drawing.Size size = new System.Drawing.Size(798, 486);
		tabPhysicalAuditSession4.Size = size;
		this.TabPhysicalAuditSession.TabIndex = 3;
		this.TabPgPhyAuditSession.Controls.Add(this.GroupBox2);
		this.TabPgPhyAuditSession.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgPhyAuditSession = this.TabPgPhyAuditSession;
		location = new System.Drawing.Point(4, 22);
		tabPgPhyAuditSession.Location = location;
		System.Windows.Forms.TabPage tabPgPhyAuditSession2 = this.TabPgPhyAuditSession;
		margin = new System.Windows.Forms.Padding(0);
		tabPgPhyAuditSession2.Margin = margin;
		this.TabPgPhyAuditSession.Name = "TabPgPhyAuditSession";
		System.Windows.Forms.TabPage tabPgPhyAuditSession3 = this.TabPgPhyAuditSession;
		size = new System.Drawing.Size(790, 460);
		tabPgPhyAuditSession3.Size = size;
		this.TabPgPhyAuditSession.TabIndex = 0;
		this.TabPgPhyAuditSession.Text = "Multiple Sessions Screen";
		this.TabPgPhyAuditSession.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnUpdate);
		this.GroupBox2.Controls.Add(this.btnSave);
		this.GroupBox2.Controls.Add(this.grpBoxSessionName);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 124);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(777, 331);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button = this.btnUpdate;
		location = new System.Drawing.Point(60, 280);
		button.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button2 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnUpdate.TabIndex = 12;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(6, 280);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 11;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.grpBoxSessionName.Controls.Add(this.btnCancelSessionName);
		this.grpBoxSessionName.Controls.Add(this.btnOK);
		this.grpBoxSessionName.Controls.Add(this.txtSessionName);
		this.grpBoxSessionName.Controls.Add(this.lblSessionName);
		System.Windows.Forms.GroupBox groupBox3 = this.grpBoxSessionName;
		location = new System.Drawing.Point(119, 129);
		groupBox3.Location = location;
		this.grpBoxSessionName.Name = "grpBoxSessionName";
		System.Windows.Forms.GroupBox groupBox4 = this.grpBoxSessionName;
		size = new System.Drawing.Size(265, 100);
		groupBox4.Size = size;
		this.grpBoxSessionName.TabIndex = 5;
		this.grpBoxSessionName.TabStop = false;
		System.Windows.Forms.Button button5 = this.btnCancelSessionName;
		location = new System.Drawing.Point(182, 68);
		button5.Location = location;
		this.btnCancelSessionName.Name = "btnCancelSessionName";
		System.Windows.Forms.Button button6 = this.btnCancelSessionName;
		size = new System.Drawing.Size(75, 23);
		button6.Size = size;
		this.btnCancelSessionName.TabIndex = 3;
		this.btnCancelSessionName.Text = "Cancel";
		this.btnCancelSessionName.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnOK;
		location = new System.Drawing.Point(102, 68);
		button7.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button8 = this.btnOK;
		size = new System.Drawing.Size(75, 23);
		button8.Size = size;
		this.btnOK.TabIndex = 2;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtSessionName;
		location = new System.Drawing.Point(12, 43);
		textBox.Location = location;
		this.txtSessionName.Name = "txtSessionName";
		System.Windows.Forms.TextBox textBox2 = this.txtSessionName;
		size = new System.Drawing.Size(245, 20);
		textBox2.Size = size;
		this.txtSessionName.TabIndex = 1;
		this.lblSessionName.AutoSize = true;
		System.Windows.Forms.Label label = this.lblSessionName;
		location = new System.Drawing.Point(6, 26);
		label.Location = location;
		this.lblSessionName.Name = "lblSessionName";
		System.Windows.Forms.Label label2 = this.lblSessionName;
		size = new System.Drawing.Size(103, 13);
		label2.Size = size;
		this.lblSessionName.TabIndex = 0;
		this.lblSessionName.Text = "Enter Session Name";
		this.grdAllRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 39);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.ShowEmptyFields = false;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(772, 235);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(474, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.grpBoxSearchCriteria);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(9, 5);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(777, 118);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.grpBoxSearchCriteria.Controls.Add(this.btnLoadWithRack);
		this.grpBoxSearchCriteria.Controls.Add(this.chkProductGroup);
		this.grpBoxSearchCriteria.Controls.Add(this.btnCriteriaLoader);
		this.grpBoxSearchCriteria.Controls.Add(this.btnFastLoad);
		this.grpBoxSearchCriteria.Controls.Add(this.txtSaveSessionName);
		this.grpBoxSearchCriteria.Controls.Add(this.lblSavedSessionName);
		this.grpBoxSearchCriteria.Controls.Add(this.btnLoadProducts);
		this.grpBoxSearchCriteria.Controls.Add(this.btnLoadData);
		this.grpBoxSearchCriteria.Controls.Add(this.chkHoldProductHelp);
		this.grpBoxSearchCriteria.Controls.Add(this.chkEnableProductQty);
		this.grpBoxSearchCriteria.Controls.Add(this.chkDistinctProduct);
		this.grpBoxSearchCriteria.Controls.Add(this.UiCtrlProductCode1);
		this.grpBoxSearchCriteria.Controls.Add(this.lblProductCode);
		this.grpBoxSearchCriteria.Controls.Add(this.txtSystemInventory);
		this.grpBoxSearchCriteria.Controls.Add(this.lblProductQty);
		System.Windows.Forms.GroupBox groupBox7 = this.grpBoxSearchCriteria;
		location = new System.Drawing.Point(6, 8);
		groupBox7.Location = location;
		this.grpBoxSearchCriteria.Name = "grpBoxSearchCriteria";
		System.Windows.Forms.GroupBox groupBox8 = this.grpBoxSearchCriteria;
		size = new System.Drawing.Size(763, 104);
		groupBox8.Size = size;
		this.grpBoxSearchCriteria.TabIndex = 3;
		this.grpBoxSearchCriteria.TabStop = false;
		this.btnLoadWithRack.Image = (System.Drawing.Image)resources.GetObject("btnLoadWithRack.Image");
		System.Windows.Forms.Button button9 = this.btnLoadWithRack;
		location = new System.Drawing.Point(544, 49);
		button9.Location = location;
		this.btnLoadWithRack.Name = "btnLoadWithRack";
		System.Windows.Forms.Button button10 = this.btnLoadWithRack;
		size = new System.Drawing.Size(48, 46);
		button10.Size = size;
		this.btnLoadWithRack.TabIndex = 26;
		this.btnLoadWithRack.Tag = "HideText";
		this.ToolTip1.SetToolTip(this.btnLoadWithRack, "Load data from file with Rack");
		this.btnLoadWithRack.UseVisualStyleBackColor = true;
		this.btnLoadWithRack.Visible = false;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(372, 68);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		this.chkProductGroup.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 25;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button11 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(163, 56);
		button11.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button12 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(38, 29);
		button12.Size = size;
		this.btnCriteriaLoader.TabIndex = 24;
		this.btnCriteriaLoader.Tag = "HideText";
		this.btnCriteriaLoader.UseVisualStyleBackColor = true;
		this.btnFastLoad.Image = (System.Drawing.Image)resources.GetObject("btnFastLoad.Image");
		System.Windows.Forms.Button button13 = this.btnFastLoad;
		location = new System.Drawing.Point(701, 48);
		button13.Location = location;
		this.btnFastLoad.Name = "btnFastLoad";
		System.Windows.Forms.Button button14 = this.btnFastLoad;
		size = new System.Drawing.Size(48, 46);
		button14.Size = size;
		this.btnFastLoad.TabIndex = 23;
		this.ToolTip1.SetToolTip(this.btnFastLoad, "Load Alternate Barcodes");
		this.btnFastLoad.UseVisualStyleBackColor = true;
		this.txtSaveSessionName.Enabled = false;
		this.txtSaveSessionName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtSaveSessionName.ForeColor = System.Drawing.SystemColors.HotTrack;
		System.Windows.Forms.TextBox textBox3 = this.txtSaveSessionName;
		location = new System.Drawing.Point(596, 25);
		textBox3.Location = location;
		this.txtSaveSessionName.MaxLength = 50;
		this.txtSaveSessionName.Name = "txtSaveSessionName";
		System.Windows.Forms.TextBox textBox4 = this.txtSaveSessionName;
		size = new System.Drawing.Size(132, 20);
		textBox4.Size = size;
		this.txtSaveSessionName.TabIndex = 22;
		this.txtSaveSessionName.Tag = "";
		this.txtSaveSessionName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.Label label3 = this.lblSavedSessionName;
		location = new System.Drawing.Point(594, 11);
		label3.Location = location;
		this.lblSavedSessionName.Name = "lblSavedSessionName";
		System.Windows.Forms.Label label4 = this.lblSavedSessionName;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblSavedSessionName.TabIndex = 21;
		this.lblSavedSessionName.Text = "Session Name";
		this.btnLoadProducts.Image = (System.Drawing.Image)resources.GetObject("btnLoadProducts.Image");
		System.Windows.Forms.Button button15 = this.btnLoadProducts;
		location = new System.Drawing.Point(650, 48);
		button15.Location = location;
		this.btnLoadProducts.Name = "btnLoadProducts";
		System.Windows.Forms.Button button16 = this.btnLoadProducts;
		size = new System.Drawing.Size(48, 46);
		button16.Size = size;
		this.btnLoadProducts.TabIndex = 11;
		this.btnLoadProducts.Tag = "HideText";
		this.btnLoadProducts.Text = " ";
		this.ToolTip1.SetToolTip(this.btnLoadProducts, "Load products which do not exist in this physical audit");
		this.btnLoadProducts.UseVisualStyleBackColor = true;
		this.btnLoadData.Image = (System.Drawing.Image)resources.GetObject("btnLoadData.Image");
		System.Windows.Forms.Button button17 = this.btnLoadData;
		location = new System.Drawing.Point(596, 48);
		button17.Location = location;
		this.btnLoadData.Name = "btnLoadData";
		System.Windows.Forms.Button button18 = this.btnLoadData;
		size = new System.Drawing.Size(48, 46);
		button18.Size = size;
		this.btnLoadData.TabIndex = 10;
		this.btnLoadData.Tag = "HideText";
		this.ToolTip1.SetToolTip(this.btnLoadData, "Load data from file");
		this.btnLoadData.UseVisualStyleBackColor = true;
		this.chkHoldProductHelp.AutoSize = true;
		this.chkHoldProductHelp.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkHoldProductHelp;
		location = new System.Drawing.Point(370, 50);
		checkBox3.Location = location;
		this.chkHoldProductHelp.Name = "chkHoldProductHelp";
		System.Windows.Forms.CheckBox checkBox4 = this.chkHoldProductHelp;
		size = new System.Drawing.Size(113, 17);
		checkBox4.Size = size;
		this.chkHoldProductHelp.TabIndex = 20;
		this.chkHoldProductHelp.Text = "Hold Product Help";
		this.chkHoldProductHelp.UseVisualStyleBackColor = true;
		this.chkEnableProductQty.AutoSize = true;
		this.chkEnableProductQty.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkEnableProductQty;
		location = new System.Drawing.Point(365, 33);
		checkBox5.Location = location;
		this.chkEnableProductQty.Name = "chkEnableProductQty";
		System.Windows.Forms.CheckBox checkBox6 = this.chkEnableProductQty;
		size = new System.Drawing.Size(118, 17);
		checkBox6.Size = size;
		this.chkEnableProductQty.TabIndex = 19;
		this.chkEnableProductQty.Text = "Enable Product Qty";
		this.chkEnableProductQty.UseVisualStyleBackColor = true;
		this.chkDistinctProduct.AutoSize = true;
		this.chkDistinctProduct.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkDistinctProduct.Checked = true;
		this.chkDistinctProduct.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox7 = this.chkDistinctProduct;
		location = new System.Drawing.Point(382, 16);
		checkBox7.Location = location;
		this.chkDistinctProduct.Name = "chkDistinctProduct";
		System.Windows.Forms.CheckBox checkBox8 = this.chkDistinctProduct;
		size = new System.Drawing.Size(101, 17);
		checkBox8.Size = size;
		this.chkDistinctProduct.TabIndex = 18;
		this.chkDistinctProduct.Text = "Distinct Product";
		this.chkDistinctProduct.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(10, 64);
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
		size = new System.Drawing.Size(132, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 17;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode1.Unit = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.Label label5 = this.lblProductCode;
		location = new System.Drawing.Point(7, 49);
		label5.Location = location;
		this.lblProductCode.Name = "lblProductCode";
		System.Windows.Forms.Label label6 = this.lblProductCode;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblProductCode.TabIndex = 16;
		this.lblProductCode.Text = "Product Code";
		System.Windows.Forms.TextBox textBox5 = this.txtSystemInventory;
		location = new System.Drawing.Point(10, 27);
		textBox5.Location = location;
		this.txtSystemInventory.MaxLength = 8;
		this.txtSystemInventory.Name = "txtSystemInventory";
		System.Windows.Forms.TextBox textBox6 = this.txtSystemInventory;
		size = new System.Drawing.Size(132, 20);
		textBox6.Size = size;
		this.txtSystemInventory.TabIndex = 14;
		this.txtSystemInventory.Tag = "";
		this.txtSystemInventory.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label7 = this.lblProductQty;
		location = new System.Drawing.Point(7, 11);
		label7.Location = location;
		this.lblProductQty.Name = "lblProductQty";
		System.Windows.Forms.Label label8 = this.lblProductQty;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblProductQty.TabIndex = 13;
		this.lblProductQty.Text = "Product Quantity";
		this.tpSessionRecords.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage = this.tpSessionRecords;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tpSessionRecords.Name = "tpSessionRecords";
		System.Windows.Forms.TabPage tabPage2 = this.tpSessionRecords;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tpSessionRecords;
		size = new System.Drawing.Size(790, 460);
		tabPage3.Size = size;
		this.tpSessionRecords.TabIndex = 1;
		this.tpSessionRecords.Text = "Session Records";
		this.tpSessionRecords.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.btnDelete);
		this.GroupBox3.Controls.Add(this.grdSessionRecords);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(781, 457);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button19 = this.btnDelete;
		location = new System.Drawing.Point(18, 403);
		button19.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button20 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnDelete.TabIndex = 6;
		this.btnDelete.UseVisualStyleBackColor = true;
		this.grdSessionRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdSessionRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSessionRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSessionRecords.GroupByBoxVisible = false;
		this.grdSessionRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdSessionRecords;
		location = new System.Drawing.Point(4, 50);
		gridEX3.Location = location;
		this.grdSessionRecords.Name = "grdSessionRecords";
		this.grdSessionRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdSessionRecords.ShowEmptyFields = false;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdSessionRecords;
		size = new System.Drawing.Size(772, 350);
		gridEX4.Size = size;
		this.grdSessionRecords.TabIndex = 5;
		this.grdSessionRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSessionRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 15);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdSessionRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(768, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 0;
		System.Windows.Forms.Button button21 = this.btnExit;
		location = new System.Drawing.Point(736, 490);
		button21.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button22 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnExit.TabIndex = 13;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.dlgOpenSessionsFile.Filter = "Text Files|*.txt";
		this.dlgOpenSessionsFile.Title = "Open";
		this.grpSearchLoader.Controls.Add(this.btnCancelSearch);
		this.grpSearchLoader.Controls.Add(this.btnExecuteProd);
		this.grpSearchLoader.Controls.Add(this.UiCtrlReportCriteria1);
		this.grpSearchLoader.Controls.Add(this.btnExecute);
		System.Windows.Forms.GroupBox groupBox11 = this.grpSearchLoader;
		location = new System.Drawing.Point(25, 190);
		groupBox11.Location = location;
		this.grpSearchLoader.Name = "grpSearchLoader";
		System.Windows.Forms.GroupBox groupBox12 = this.grpSearchLoader;
		size = new System.Drawing.Size(759, 223);
		groupBox12.Size = size;
		this.grpSearchLoader.TabIndex = 23;
		this.grpSearchLoader.TabStop = false;
		this.grpSearchLoader.Visible = false;
		System.Windows.Forms.Button button23 = this.btnCancelSearch;
		location = new System.Drawing.Point(696, 12);
		button23.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button24 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnExecuteProd;
		location = new System.Drawing.Point(469, 14);
		button25.Location = location;
		this.btnExecuteProd.Name = "btnExecuteProd";
		System.Windows.Forms.Button button26 = this.btnExecuteProd;
		size = new System.Drawing.Size(48, 46);
		button26.Size = size;
		this.btnExecuteProd.TabIndex = 11;
		this.btnExecuteProd.Tag = "HideText";
		this.btnExecuteProd.Text = " ";
		this.btnExecuteProd.UseVisualStyleBackColor = true;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		this.UiCtrlReportCriteria1.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(3, 16);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		this.UiCtrlReportCriteria1.SelectedProduct = "";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(753, 204);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		System.Windows.Forms.Button button27 = this.btnExecute;
		location = new System.Drawing.Point(474, 15);
		button27.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button28 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnExecute.TabIndex = 9;
		this.btnExecute.Tag = "HideText";
		this.btnExecute.Text = " ";
		this.btnExecute.UseVisualStyleBackColor = true;
		this.dlgOpenFileWithRack.Filter = "Text Files|*.txt";
		this.dlgOpenFileWithRack.Title = "Open";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(799, 540);
		this.ClientSize = size;
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.grpSearchLoader);
		this.Controls.Add(this.TabPhysicalAuditSession);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPhysicalAuditSession";
		this.ShowInTaskbar = false;
		this.Text = "New Session";
		this.TabPhysicalAuditSession.ResumeLayout(false);
		this.TabPgPhyAuditSession.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.grpBoxSessionName.ResumeLayout(false);
		this.grpBoxSessionName.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.grpBoxSearchCriteria.ResumeLayout(false);
		this.grpBoxSearchCriteria.PerformLayout();
		this.tpSessionRecords.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSessionRecords).EndInit();
		this.grpSearchLoader.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				if (grdAllRecords.RowCount == 0)
				{
					return;
				}
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[3].EditType = EditType.TextBox;
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[3].MaxLength = 8;
				grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[4].Visible = false;
				if ((Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_in_phy_Audit")) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0) ? true : false)
				{
					grdAllRecords.RootTable.Columns[5].Visible = true;
					grdAllRecords.RootTable.Columns[6].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[5].Visible = false;
					grdAllRecords.RootTable.Columns[6].Visible = false;
				}
				grdAllRecords.RootTable.Columns[3].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[6].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[1].Width = 140;
				grdAllRecords.RootTable.Columns[2].Width = 240;
				grdAllRecords.RootTable.Columns[3].Width = 120;
				grdAllRecords.RootTable.Columns[5].Width = 120;
				grdAllRecords.RootTable.Columns[6].Width = 120;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].MaxLength = 8;
				grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].MaxLength = 8;
				grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) != 0)
				{
					int num = grdAllRecords.RootTable.Columns.Count - 1;
					int num2 = 7;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 <= num4)
						{
							grdAllRecords.RootTable.Columns[num2].Visible = false;
							num2++;
							continue;
						}
						break;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("WHManagement"), "f").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[8].Visible = false;
					grdAllRecords.RootTable.Columns[11].Visible = false;
					grdAllRecords.RootTable.Columns[10].Visible = false;
					grdAllRecords.RootTable.Columns[9].Visible = false;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Old", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[9].Visible = false;
					}
				}
				else
				{
					grdAllRecords.RootTable.Columns[8].Width = 150;
					grdAllRecords.RootTable.Columns[11].ButtonStyle = ButtonStyle.ButtonCell;
					grdAllRecords.RootTable.Columns[11].ButtonText = "Modify";
					grdAllRecords.RootTable.Columns[11].HeaderAlignment = TextAlignment.Center;
					grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Center;
					grdAllRecords.RootTable.Columns[11].Width = 90;
					grdAllRecords.RootTable.Columns[11].Selectable = true;
					grdAllRecords.RootTable.Columns[11].ButtonDisplayMode = CellButtonDisplayMode.Always;
					grdAllRecords.RootTable.Columns[10].Visible = false;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Old", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[9].Visible = false;
					}
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				if ((chkProductGroup.Checked && grdAllRecords.RowCount > 0) ? true : false)
				{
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
				}
				if (btnLoadWithRack.Visible)
				{
					grdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyRecordsGridSettings(string Condition = "")
	{
		try
		{
			grdSessionRecords.RootTable.Columns[1].Visible = false;
			grdSessionRecords.RootTable.Columns[0].Visible = false;
			grdSessionRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdSessionRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdSessionRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdSessionRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdSessionRecords.RootTable.Columns[6].EditType = EditType.CheckBox;
			grdSessionRecords.RootTable.Columns[6].ActAsSelector = true;
			grdSessionRecords.RootTable.Columns[1].FormatString = "";
			grdSessionRecords.RootTable.Columns[0].FormatString = "";
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdSessionRecords.Name, grdSessionRecords);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) & !IsReplicated)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_SessionName, "", TextCompare: false) != 0)
				{
					GetAllRecords();
					btnSave.Enabled = false;
					btnUpdate.Enabled = true;
					txtSessionName.Text = txtSaveSessionName.Text;
				}
				else
				{
					btnSave.Enabled = true;
					btnUpdate.Enabled = false;
				}
			}
			else if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) & IsReplicated)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_SessionName, "", TextCompare: false) != 0)
				{
					GetAllRecords();
					btnSave.Enabled = false;
					btnUpdate.Enabled = true;
					txtSessionName.Text = txtSaveSessionName.Text;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Purchase Order", TextCompare: false) == 0)
				{
					btnSave.Enabled = true;
					btnUpdate.Enabled = false;
				}
				else
				{
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
				}
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_SessionName, "", TextCompare: false) != 0)
				{
					GetAllRecords();
					btnSave.Enabled = false;
					btnUpdate.Enabled = true;
					txtSessionName.Text = txtSaveSessionName.Text;
				}
				else
				{
					btnSave.Enabled = true;
					btnUpdate.Enabled = false;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_SessionStatus, "MERGE", TextCompare: false) == 0)
			{
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
			}
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefSecurityUser");
			if (formSecurityControls["btnDeleteSession"] != null)
			{
				btnDelete.Enabled = true;
			}
			else
			{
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
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				Application.DoEvents();
				if (_SavedPhysicalSessions != null)
				{
					dataTable = _SavedPhysicalSessions;
					DataColumn column = new DataColumn("PackQuantity", typeof(int));
					DataColumn column2 = new DataColumn("UnitQuantity", typeof(decimal));
					DataColumn column3 = new DataColumn("ConvFact", typeof(decimal));
					DataColumn column4 = new DataColumn("Cost", typeof(decimal));
					if (!dataTable.Columns.Contains("Cost"))
					{
						dataTable.Columns.Add(column4);
					}
					if (!dataTable.Columns.Contains("PackQuantity"))
					{
						dataTable.Columns.Add(column);
					}
					if (!dataTable.Columns.Contains("UnitQuantity"))
					{
						dataTable.Columns.Add(column2);
					}
					if (!dataTable.Columns.Contains("ConvFact"))
					{
						dataTable.Columns.Add(column3);
					}
					if (!dataTable.Columns.Contains("Location"))
					{
						DataColumn dataColumn = new DataColumn("Location", typeof(string));
						dataTable.Columns.Add(dataColumn);
						dataTable.Columns[dataColumn.ColumnName].SetOrdinal(dataTable.Columns.Count - 3);
					}
					if (!dataTable.Columns.Contains("FileLocation"))
					{
						DataColumn column5 = new DataColumn("FileLocation", typeof(string));
						dataTable.Columns.Add(column5);
					}
					if (!dataTable.Columns.Contains("HiddenChanges"))
					{
						DataColumn column6 = new DataColumn("HiddenChanges", typeof(string));
						dataTable.Columns.Add(column6);
					}
					if (!dataTable.Columns.Contains("ModifyLocation"))
					{
						DataColumn column7 = new DataColumn("ModifyLocation", typeof(string));
						dataTable.Columns.Add(column7);
					}
				}
				else
				{
					switch (Condition)
					{
					case null:
					case "":
					{
						PhysicalAuditSessionsDAL physicalAuditSessionsDAL = new PhysicalAuditSessionsDAL();
						dataTable = physicalAuditSessionsDAL.LoadItemsFromFile_Fast(dlgOpenSessionsFile.FileName);
						DataColumn column8 = new DataColumn("PackQuantity", typeof(int));
						DataColumn column9 = new DataColumn("Cost", typeof(decimal));
						DataColumn column10 = new DataColumn("UnitQuantity", typeof(decimal));
						DataColumn column11 = new DataColumn("ConvFact", typeof(decimal));
						if (!dataTable.Columns.Contains("Cost"))
						{
							dataTable.Columns.Add(column9);
						}
						if (!dataTable.Columns.Contains("PackQuantity"))
						{
							dataTable.Columns.Add(column8);
						}
						if (!dataTable.Columns.Contains("UnitQuantity"))
						{
							dataTable.Columns.Add(column10);
						}
						if (!dataTable.Columns.Contains("ConvFact"))
						{
							dataTable.Columns.Add(column11);
						}
						if (!dataTable.Columns.Contains("Location"))
						{
							DataColumn dataColumn2 = new DataColumn("Location", typeof(string));
							dataTable.Columns.Add(dataColumn2);
							dataTable.Columns[dataColumn2.ColumnName].SetOrdinal(dataTable.Columns.Count - 3);
						}
						if (!dataTable.Columns.Contains("FileLocation"))
						{
							DataColumn column12 = new DataColumn("FileLocation", typeof(string));
							dataTable.Columns.Add(column12);
						}
						if (!dataTable.Columns.Contains("HiddenChanges"))
						{
							DataColumn column13 = new DataColumn("HiddenChanges", typeof(string));
							dataTable.Columns.Add(column13);
						}
						if (!dataTable.Columns.Contains("ModifyLocation"))
						{
							DataColumn column14 = new DataColumn("ModifyLocation", typeof(string));
							dataTable.Columns.Add(column14);
						}
						if (blnWithRack)
						{
							DataTable objDataTable = new LocationMappingDal().CriteriaBasedData(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "1=1");
							dataTable.AcceptChanges();
							foreach (DataRow row in dataTable.Rows)
							{
								DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[ProductCode]='" + row[1].ToString().Trim() + "'");
								if (filterDataFromDataTable.Count > 0)
								{
									DataTable dataTable2 = filterDataFromDataTable.ToTable();
									row["Location"] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["MappedLocations"]);
								}
							}
						}
						try
						{
							physicalAuditSessionsDAL.WriteLog(Application.StartupPath + "\\Products_Not_Defined.txt");
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
							ProjectData.ClearProjectError();
						}
						break;
					}
					case "Not In Physical Audit":
						dataTable = new PhysicalAuditSessionsDAL().LoadItemsFromFile_Fast(strNotInPhyAuditFilePath);
						break;
					}
				}
				dataTable.Columns["FileLocation"].SetOrdinal(dataTable.Columns["Location"].Ordinal + 1);
				if ((Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isShowSystemInv")) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0) ? true : false)
				{
					foreach (DataRow row2 in dataTable.Rows)
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[6])))
						{
							row2[6] = 0;
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[5])))
						{
							row2[5] = 0;
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[7])))
						{
							row2[7] = 0;
						}
						double num = ReadConversionFactor(Conversions.ToInteger(row2[0]));
						if (num > 0.0)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(row2[3], num, TextCompare: false))
							{
								row2[5] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row2[3], num) }, null, null, null));
								row2[6] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(row2[3], num);
							}
							else
							{
								row2[6] = RuntimeHelpers.GetObjectValue(row2[3]);
								row2[5] = 0;
							}
						}
						else
						{
							row2[6] = RuntimeHelpers.GetObjectValue(row2[3]);
							row2[5] = 0;
						}
					}
				}
				grdAllRecords.ClearStructure();
				dataTable.AcceptChanges();
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings("Old");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_SessionName, "", TextCompare: false) != 0)
				{
					txtSaveSessionName.Text = _SessionName;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
			}
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoValidRecInGridValidation"));
				UiCtrlProductCode1.Focus();
				result = false;
				return result;
			}
			if (Mode == global::Utility.Utility.EnumDataMode.New && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSessionName.Text.Trim(), "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSessionNameRequired"));
				txtSaveSessionName.Focus();
				result = false;
				return result;
			}
			result = true;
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		txtSystemInventory.Text = "1";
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
			if (IsValidate((global::Utility.Utility.EnumDataMode)Conversions.ToInteger(Interaction.IIf(btnSave.Enabled, global::Utility.Utility.EnumDataMode.New, global::Utility.Utility.EnumDataMode.Edit))))
			{
				string startupPath = Application.StartupPath;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0)
				{
					object instance = ((DataTable)grdAllRecords.DataSource).Copy();
					NewLateBinding.LateCall(instance, null, "AcceptChanges", new object[0], null, null, null, IgnoreReturn: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Columns", new object[1] { EnumGridSession.ProductItemId }, null, null, null), null, "ColumnName", new object[1] { "ProductItemId" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateCall(instance, null, "AcceptChanges", new object[0], null, null, null, IgnoreReturn: true);
					if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Columns", new object[0], null, null, null), null, "Contains", new object[1] { "HiddenChanges" }, null, null, null)))
					{
						DataRow[] datarow = (DataRow[])NewLateBinding.LateGet(instance, null, "Select", new object[1] { "NOT HiddenChanges='' And HiddenChanges IS NOT NULL" }, null, null, null);
						LocationMapping locationMapping = new LocationMapping();
						locationMapping.ShopID = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
						locationMapping.EnteredBy = ModUtlVariables.gObjUserInfo.UserID.ToString();
						object obj = new LocationMappingDal().Save(datarow, locationMapping);
					}
				}
				DataTable dataTable = default(DataTable);
				if (sessionID != 0)
				{
					dataTable = (DataTable)grdAllRecords.DataSource;
					dataTable.AcceptChanges();
					blnUpdate = new PhysicalAuditSessionsDAL().UpdateSession(dataTable, sessionID, shopID);
				}
				if (sessionID == 0)
				{
					dataTable = (DataTable)grdAllRecords.DataSource;
					dataTable.AcceptChanges();
					string sTRType = "";
					if (PhysicalInvChecks != null)
					{
						sTRType = Strings.Right(PhysicalInvChecks.SessionSTR, 1);
						if (PhysicalInvChecks.PCheckID > 0)
						{
							txtSessionName.Text = txtSessionName.Text + "~" + Conversions.ToString(PhysicalInvChecks.PCheckID);
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PhysicalInvChecks.SessionSTR, "", TextCompare: false) != 0)
						{
							txtSessionName.Text = txtSessionName.Text + "~" + Strings.Left(PhysicalInvChecks.SessionSTR, checked(Strings.InStr(PhysicalInvChecks.SessionSTR, "_") - 1));
						}
					}
					blnSaved = new PhysicalAuditSessionsDAL().SaveSession(dataTable, txtSessionName.Text, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, _UseFor, sTRType, ModUtlVariables.STRDispatchIDs);
					DataTable sessions = new PhysicalAuditSessionsDAL().GetSessions(_UseFor, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, sTRType);
					grdSessionRecords.DataSource = sessions;
					grdSessionRecords.RetrieveStructure();
					ApplyRecordsGridSettings();
					grdSessionRecords_RowDoubleClick(null, null);
					_SavedPhysicalSessions = dataTable;
					_SessionName = txtSessionName.Text;
					txtSaveSessionName.Enabled = true;
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSessionSaved"));
				}
				else
				{
					_SavedPhysicalSessions = dataTable;
					_SessionName = txtSaveSessionName.Text;
					txtSaveSessionName.Enabled = true;
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSessionUpdate"));
				}
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (ex2.Number == 2601)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateSessionName"));
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
			}
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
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
		try
		{
			txtSystemInventory.Text = Strings.Format(Math.Round(1m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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

	public frmPhysicalAuditSession()
	{
		base.KeyDown += frmPhysicalAuditSession_KeyDown;
		base.Load += frmPhysicalAuditSession_Load;
		__ENCAddToList(this);
		blnProductAdded = false;
		blnLoadedFromFile = false;
		blnDuplicateSessionExists = false;
		blnSaved = false;
		blnUpdate = false;
		IsReplicated = false;
		shopID = 0;
		sessionID = 0;
		BypassRFIDRestriction = false;
		ShopFlag = false;
		blnWithRack = false;
		InitializeComponent();
	}

	private void frmPhysicalAuditSession_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave_Click(btnSave, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					btnSave_Click(btnSave, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if ((e.KeyCode == Keys.Return) & grpBoxSessionName.Visible & (txtSessionName.Text.Trim().Length > 0))
			{
				Save();
				if (blnSaved)
				{
					grpBoxSessionName.Visible = false;
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.D)) && btnDelete.Enabled)
			{
				Button1_Click(null, null);
			}
			if (e.KeyCode == Keys.F1)
			{
				UiCtrlProductCode1.Focus();
				UiCtrlProductCode1.txtProductCode.SelectAll();
			}
			else if (e.KeyCode == Keys.F9 && grdAllRecords.RecordCount > 0)
			{
				grdAllRecords.Focus();
				grdAllRecords.Col = 3;
				grdAllRecords.MoveLast();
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

	private void frmPhysicalAuditSession_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			UiCtrlProductCode1.RFIDScanned = false;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(global::Utility.Utility.EnumProjectForms.frmPhysicalAuditSession.ToString());
			IsReplicated = Conversions.ToBoolean(Interaction.IIf(!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), true, false));
			SetButtonImages();
			grpBoxSessionName.Visible = false;
			ModUtlVariables.gstrSelectedAttribute = "";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0)
			{
				strSessionPrefix = Conversions.ToString(PhysicalInvChecks.PCheckID) + "_" + Conversions.ToString(PhysicalInvChecks.ShopID) + "_001";
				btnLoadProducts.Visible = true;
				btnLoadWithRack.Visible = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Process STR", TextCompare: false) == 0)
			{
				if (PhysicalInvChecks != null)
				{
					strSessionPrefix = PhysicalInvChecks.SessionSTR;
				}
				btnLoadProducts.Visible = false;
				btnLoadWithRack.Visible = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "GRN", TextCompare: false) == 0)
			{
				strSessionPrefix = "";
				btnLoadProducts.Visible = false;
				btnLoadWithRack.Visible = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Purchase Return", TextCompare: false) == 0)
			{
				strSessionPrefix = "";
				btnLoadProducts.Visible = false;
				btnLoadWithRack.Visible = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Purchase Order", TextCompare: false) == 0)
			{
				strSessionPrefix = "";
				btnLoadProducts.Visible = false;
				btnLoadWithRack.Visible = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				chkHoldProductHelp.Checked = true;
			}
			chkEnableProductQty_CheckedChanged(chkEnableProductQty, null);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			UiCtrlProductCode1.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			btnCriteriaLoader.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCriteriaLoader.ImageKey = "OpenPopUP";
			btnExecuteProd.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnExecuteProd.ImageKey = "Eexecute";
			btnCancelSearch.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCancelSearch.ImageKey = "Exit";
			if (((Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isShowSystemInv")) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0) ? true : false) && DTProduWithConvFact == null)
			{
				DTProduWithConvFact = new PhysicalAuditSessionsDAL().LoadProductsWithConFactore();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				string strSql = "Select isnull(RFIDShop,0) RFIDShop from tblDefShops where shop_id =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				if (dataRow != null)
				{
					ShopFlag = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow["RFIDShop"]));
				}
			}
			string strSql2 = "Select isnull(ByPassRFIDRestriction,0) ByPassRFIDRestriction from tblsecurityuser where User_id =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "";
			DataRow dataRow2 = new DALReports().ReturnDataRow(strSql2);
			if (dataRow2 != null)
			{
				BypassRFIDRestriction = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow2["ByPassRFIDRestriction"]));
			}
			UiCtrlProductCode1.RFIDScanned = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("WHManagement"), "f").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
			{
				btnLoadWithRack.Visible = false;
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_SessionName, "", TextCompare: false) == 0)
			{
				grpBoxSessionName.Visible = true;
				txtSessionName.Focus();
			}
			else
			{
				Save();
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

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		int num = 6;
		int num2 = 0;
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UseFor, "Process STR", TextCompare: false) == 0 && !IsProductExist(UiCtrlProductCode1.ProductItemID))
				{
					bool flag = false;
					STRProcessDAL sTRProcessDAL = new STRProcessDAL();
					STRProcess sTRProcess = new STRProcess();
					sTRProcess.DispatchShopId = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					if (!((!Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("shop_misc_config").ToString())) ? sTRProcessDAL.AllowNewItemInDispatch(sTRProcess, Shop_Misc_Config: false) : sTRProcessDAL.AllowNewItemInDispatch(sTRProcess, Shop_Misc_Config: true)))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRNewProdNotAllowed"));
						return;
					}
				}
				if (grdAllRecords.RecordCount > 0)
				{
					grdAllRecords.MoveFirst();
				}
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				dataTable?.AcceptChanges();
				DataTable dataTable2 = new DataTable();
				DataColumn dataColumn = new DataColumn("Product_Item_ID", typeof(decimal));
				if (dataTable != null)
				{
					dataColumn.ColumnName = dataTable.Columns[0].ColumnName.ToString();
				}
				DataColumn column = new DataColumn("ProductCode");
				DataColumn column2 = new DataColumn("ProductName");
				DataColumn dataColumn2 = new DataColumn("Quantity", typeof(decimal));
				DataColumn dataColumn3 = new DataColumn("PackQuantity", typeof(int));
				DataColumn dataColumn4 = new DataColumn("UnitQuantity", typeof(decimal));
				DataColumn dataColumn5 = new DataColumn("ConvFact", typeof(decimal));
				DataColumn dataColumn6 = new DataColumn("Cost", typeof(decimal));
				if (dataTable != null)
				{
					dataColumn.DataType = dataTable.Columns[0].DataType;
					dataColumn2.DataType = dataTable.Columns[3].DataType;
					dataColumn6.DataType = dataTable.Columns[4].DataType;
					dataColumn3.DataType = dataTable.Columns[5].DataType;
					dataColumn4.DataType = dataTable.Columns[6].DataType;
					dataColumn5.DataType = dataTable.Columns[7].DataType;
				}
				dataTable2.Columns.Add(dataColumn);
				dataTable2.Columns.Add(column);
				dataTable2.Columns.Add(column2);
				dataTable2.Columns.Add(dataColumn2);
				dataTable2.Columns.Add(dataColumn6);
				dataTable2.Columns.Add(dataColumn3);
				dataTable2.Columns.Add(dataColumn4);
				dataTable2.Columns.Add(dataColumn5);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UseFor, "Physical Audit", TextCompare: false) == 0)
				{
					DataColumn column3 = new DataColumn("Location", typeof(string));
					DataColumn column4 = new DataColumn("FileLocation", typeof(string));
					DataColumn column5 = new DataColumn("HiddenChanges", typeof(string));
					DataColumn column6 = new DataColumn("ModifyLocation", typeof(string));
					dataTable2.Columns.Add(column3);
					dataTable2.Columns.Add(column4);
					dataTable2.Columns.Add(column5);
					dataTable2.Columns.Add(column6);
				}
				if (dataTable != null && chkDistinctProduct.Checked)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						num2++;
						if (num2 > 231)
						{
							num2 = num2;
						}
						if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[0], UiCtrlProductCode1.ProductItemID, TextCompare: false))
						{
							continue;
						}
						if (sender.Qty == 1.0)
						{
							if (txtSystemInventory.Enabled)
							{
								row["Quantity"] = Conversion.Val(RuntimeHelpers.GetObjectValue(row["Quantity"])) + Conversions.ToDouble(txtSystemInventory.Text);
								row["UnitQuantity"] = RuntimeHelpers.GetObjectValue(row["Quantity"]);
							}
							else
							{
								row["Quantity"] = Conversion.Val(RuntimeHelpers.GetObjectValue(row["Quantity"])) + 1.0;
								row["UnitQuantity"] = RuntimeHelpers.GetObjectValue(row["Quantity"]);
							}
						}
						else if ((UiCtrlProductCode1.WhichKeyPressed == UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty) | (UiCtrlProductCode1.ScanningMode == uiCtrlProductCode.BarCodeStyles.WeightBarCode))
						{
							if (txtSystemInventory.Enabled)
							{
								row["Quantity"] = Conversion.Val(RuntimeHelpers.GetObjectValue(row["Quantity"])) + Conversions.ToDouble(txtSystemInventory.Text);
								row["UnitQuantity"] = RuntimeHelpers.GetObjectValue(row["Quantity"]);
							}
							else
							{
								row["Quantity"] = Conversion.Val(RuntimeHelpers.GetObjectValue(row["Quantity"])) + sender.Qty;
								row["UnitQuantity"] = RuntimeHelpers.GetObjectValue(row["Quantity"]);
							}
						}
						else if (txtSystemInventory.Enabled)
						{
							row["Quantity"] = Conversion.Val(RuntimeHelpers.GetObjectValue(row["Quantity"])) + Conversions.ToDouble(txtSystemInventory.Text);
							row["UnitQuantity"] = RuntimeHelpers.GetObjectValue(row["Quantity"]);
						}
						else
						{
							row["Quantity"] = Conversion.Val(RuntimeHelpers.GetObjectValue(row["Quantity"])) + 1.0;
							row["UnitQuantity"] = RuntimeHelpers.GetObjectValue(row["Quantity"]);
						}
						txtSystemInventory.Text = Conversions.ToString(Conversion.Val(1));
						txtSystemInventory_Validating(txtSystemInventory, null);
						return;
					}
				}
				DataRow dataRow2 = dataTable2.NewRow();
				if (dataTable != null)
				{
					dataRow2[dataTable.Columns[0].ColumnName.ToString()] = UiCtrlProductCode1.ProductItemID;
				}
				else
				{
					dataRow2["Product_Item_ID"] = UiCtrlProductCode1.ProductItemID;
				}
				dataRow2["ProductCode"] = UiCtrlProductCode1.ProductCode;
				dataRow2["ProductName"] = UiCtrlProductCode1.ProductName;
				dataRow2["ConvFact"] = UiCtrlProductCode1.Qty;
				dataRow2["Cost"] = UiCtrlProductCode1.CostPrice;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UseFor, "Physical Audit", TextCompare: false) == 0)
				{
					string text = "";
					DataTable dataTable3 = new LocationMappingDal().ReturnDataRow("Select isnull(tblRackAllocation.Rack_id,'') As LocationID,tblDefRacks.Rack_name  from tblRackAllocation INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = tblRackAllocation.Rack_id where tblRackAllocation.ShopID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and tblRackAllocation.ProductItemID = " + Conversions.ToString(UiCtrlProductCode1.ProductItemID) + "");
					if (dataTable3 != null)
					{
						int num3 = dataTable3.Rows.Count - 1;
						int num4 = 0;
						while (true)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							if (num4 == dataTable3.Rows.Count - 1)
							{
								text += dataTable3.Rows[num4]["Rack_name"].ToString();
							}
							else
							{
								text += dataTable3.Rows[num4]["Rack_name"].ToString();
								text += ",";
							}
							num4++;
						}
						dataRow2["Location"] = text;
					}
					else
					{
						dataRow2["Location"] = "";
					}
				}
				if (txtSystemInventory.Enabled)
				{
					dataRow2["Quantity"] = Conversion.Val(dataRow2["Quantity"].ToString()) + Conversions.ToDouble(txtSystemInventory.Text);
					dataRow2["UnitQuantity"] = RuntimeHelpers.GetObjectValue(dataRow2["Quantity"]);
					txtSystemInventory.Text = Conversions.ToString(Conversion.Val(1));
					txtSystemInventory_Validating(txtSystemInventory, null);
				}
				else if (sender.Qty == 0.0)
				{
					dataRow2["Quantity"] = 1.0;
					dataRow2["UnitQuantity"] = RuntimeHelpers.GetObjectValue(dataRow2["Quantity"]);
				}
				else
				{
					dataRow2["Quantity"] = Conversion.Val(sender.Qty);
					dataRow2["UnitQuantity"] = RuntimeHelpers.GetObjectValue(dataRow2["Quantity"]);
				}
				if (blnLoadedFromFile)
				{
					dataRow2["Quantity"] = Conversion.Val(intQtyFromFile);
				}
				dataTable2.Rows.Add(dataRow2);
				if (dataTable == null)
				{
					dataTable = new DataTable();
				}
				dataTable.Merge(dataTable2);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UseFor, "Physical Audit", TextCompare: false) != 0 && dataTable.Columns.Count > 8)
				{
					dataTable.Columns.RemoveAt(8);
				}
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings("Old");
				if (grdAllRecords.RecordCount > 1)
				{
					grdAllRecords.MoveLast();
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
				if (txtSystemInventory.Enabled)
				{
					txtSystemInventory.Focus();
				}
			}
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		Save();
		if (blnSaved)
		{
			grpBoxSessionName.Visible = false;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadData_Click(object sender, EventArgs e)
	{
		try
		{
			blnWithRack = false;
			dlgOpenSessionsFile.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void dlgOpenSessionsFile_FileOk(object sender, CancelEventArgs e)
	{
		try
		{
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

	private void chkEnableProductQty_CheckedChanged(object sender, EventArgs e)
	{
		txtSystemInventory.Enabled = chkEnableProductQty.Checked;
	}

	private void btnCancelSessionName_Click(object sender, EventArgs e)
	{
		grpBoxSessionName.Visible = false;
	}

	private void txtSystemInventory_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			UiCtrlProductCode1.Focus();
		}
	}

	private void txtSystemInventory_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
		if (e.KeyChar == '\b')
		{
			e.Handled = false;
		}
		TextBox textBox = (TextBox)sender;
		if (global::Utility.Utility.gintQtyRound > 0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & (textBox.Text.IndexOf(".") == -1)))
		{
			e.Handled = false;
		}
	}

	private void btnLoadProducts_Click(object sender, EventArgs e)
	{
		try
		{
			string startupPath = Application.StartupPath;
			if (!Directory.Exists(startupPath + "\\PhysicalSession"))
			{
				Directory.CreateDirectory(startupPath + "\\PhysicalSession");
			}
			startupPath = startupPath + "\\PhysicalSession\\" + strSessionPrefix + "_Not_In_Physical_Audit_O.rtf";
			DataTable dataTable = new DataTable();
			dataTable = new PhysicalAuditSessionsDAL().GetProductsNotIncludedInPhyAudit(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, startupPath);
			if (!dataTable.Columns.Contains("PackQuantity"))
			{
				DataColumn column = new DataColumn("PackQuantity", typeof(int));
				dataTable.Columns.Add(column);
			}
			if (!dataTable.Columns.Contains("UnitQuantity"))
			{
				DataColumn column2 = new DataColumn("UnitQuantity", typeof(int));
				dataTable.Columns.Add(column2);
			}
			if (!dataTable.Columns.Contains("ConvFact"))
			{
				DataColumn column3 = new DataColumn("ConvFact", typeof(decimal));
				dataTable.Columns.Add(column3);
			}
			if (!dataTable.Columns.Contains("FileLocation"))
			{
				DataColumn column4 = new DataColumn("FileLocation", typeof(string));
				dataTable.Columns.Add(column4);
			}
			dataTable.Columns["FileLocation"].SetOrdinal(checked(dataTable.Columns["Location"].Ordinal + 1));
			if (dataTable.Rows.Count > 0)
			{
				strNotInPhyAuditFilePath = startupPath;
				grdAllRecords.ClearStructure();
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings("Old");
				txtSaveSessionName.Text = Path.GetFileNameWithoutExtension(startupPath);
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

	private void chkHoldProductHelp_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			UiCtrlProductCode1.AllowHold = chkHoldProductHelp.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtSystemInventory_Validating(object sender, CancelEventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSystemInventory.Text.Trim(), "", TextCompare: false) == 0)
		{
			txtSystemInventory.Text = Conversions.ToString(Conversion.Val(1));
		}
		txtSystemInventory.Text = Strings.Format(Math.Round(Conversions.ToDouble(txtSystemInventory.Text), global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
	}

	public bool IsProductExist(int ProductItemID)
	{
		bool flag = false;
		checked
		{
			int num = DispatchProducts.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (DispatchProducts.Columns.Contains("product_item_id"))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(DispatchProducts.Rows[num2]["Product_Item_ID"], ProductItemID, TextCompare: false))
					{
						flag = true;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(DispatchProducts.Rows[num2]["ProductItemID"], ProductItemID, TextCompare: false))
				{
					flag = true;
				}
				num2++;
			}
			if (flag)
			{
				return true;
			}
			flag = false;
			bool result = default(bool);
			return result;
		}
	}

	private void btnFastLoad_Click(object sender, EventArgs e)
	{
		try
		{
			dlgOpenSessionsFile.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		double num = 0.0;
		try
		{
			if ((e.Column.Index == 6) | (e.Column.Index == 5) | (e.Column.Index == 3))
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(6))))
				{
					grdAllRecords.SetValue(6, 0);
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(5))))
				{
					grdAllRecords.SetValue(5, 0);
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(7))))
				{
					grdAllRecords.SetValue(7, 0);
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(3))))
				{
					grdAllRecords.SetValue(3, 0);
				}
				num = ReadConversionFactor(Conversions.ToInteger(grdAllRecords.GetValue(0)));
				if ((e.Column.Index == 5) | (e.Column.Index == 6))
				{
					if (num > 0.0)
					{
						grdAllRecords.SetValue(5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(5)) }, null, null, null)));
						int num2 = Conversions.ToInteger(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdAllRecords.GetValue(5), num) }, null, null, null));
						grdAllRecords.SetValue(3, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(6)) }, null, null, null), num2));
					}
					else
					{
						grdAllRecords.SetValue(3, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(5)) }, null, null, null), NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(6)) }, null, null, null)));
						grdAllRecords.SetValue(6, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(3)));
						grdAllRecords.SetValue(5, 0);
					}
				}
				if (e.Column.Index == 3)
				{
					if (num > 0.0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(grdAllRecords.GetValue(3), num, TextCompare: false))
						{
							grdAllRecords.SetValue(5, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdAllRecords.GetValue(3), num) }, null, null, null)));
							grdAllRecords.SetValue(6, Microsoft.VisualBasic.CompilerServices.Operators.ModObject(grdAllRecords.GetValue(3), num));
						}
						else
						{
							grdAllRecords.SetValue(6, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(3)));
							grdAllRecords.SetValue(5, 0);
						}
					}
					else
					{
						grdAllRecords.SetValue(6, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(3)));
						grdAllRecords.SetValue(5, 0);
					}
				}
			}
			grdAllRecords.UpdateData();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCriteriaLoader_Click(object sender, EventArgs e)
	{
		try
		{
			UiCtrlReportCriteria1.ConfigureControl();
			UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			grpSearchLoader.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
			Application.DoEvents();
			if (UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			}
			Application.DoEvents();
			object waitCursor = Cursors.WaitCursor;
			Application.DoEvents();
			string text = "SELECT     tblDefProductPrice.product_item_id AS Product_Item_Id, case when tbldeflineitems.isassortmentenabled=1 then  tblDefProducts.Product_code +'-'+tbldefsizes.field_code +'-'+tbldefcombinitions.field_code else tblDefProducts.Product_code end AS ProductCode,  tblDefProducts.item_name AS ProductName, 0.0 AS Quantity, tblProductItem.avg_cost_price as Cost,   0 AS PackQuantity, 0.0 AS UnitQuantity, tblDefProducts.Pur_Con_factor AS ConvFact,Rack_name As  Location,'' As FileLocation,'' As HiddenChanges, '' As ModifyLocation  FROM   tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN  tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  left outer join ( SELECT productitemid ,STUFF((SELECT ', ' + CAST(Rack_name AS VARCHAR(10)) [text()] FROM tblRackAllocation  INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = tblRackAllocation.Rack_id and tblDefRacks.Shop_ID =tblRackAllocation.ShopID  where ShopID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and productitemid = t.productitemid FOR XML PATH(''), TYPE).value('.','NVARCHAR(MAX)'),1,2,' ') Rack_name FROM  tblRackAllocation t INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = t.Rack_id where ShopID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " GROUP BY productitemid)  Rack ON Rack.ProductItemID = tblProductItem.Product_Item_ID  WHERE " + UiCtrlReportCriteria1.WhereString + " AND (tblDefProducts.status = 1) ";
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && ShopFlag) ? true : false)
			{
				text += " and isnull(tblDefProducts.rfidproduct,0) = 0 ";
			}
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(text);
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No data found");
				return;
			}
			grdAllRecords.DataSource = null;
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
		finally
		{
		}
	}

	private double ReadConversionFactor(int ProdItemId)
	{
		string empty = string.Empty;
		double result = default(double);
		try
		{
			if (DTProduWithConvFact == null)
			{
				DTProduWithConvFact = new PhysicalAuditSessionsDAL().LoadProductsWithConFactore();
			}
			empty = " [ProductItemId]=" + Conversions.ToString(ProdItemId);
			DataRow[] array = DTProduWithConvFact.Select(empty);
			DataRow[] array2 = array;
			int num = 0;
			if (num < array2.Length)
			{
				DataRow dataRow = array2[num];
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ConvFact"])))
				{
					result = 0.0;
					return result;
				}
				result = Conversions.ToDouble(dataRow["ConvFact"]);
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
		return result;
	}

	private void btnCancelSearch_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkProductGroup_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if ((chkProductGroup.Checked && grdAllRecords.RowCount > 0) ? true : false)
			{
				frmAttributeSelection frmAttributeSelection2 = new frmAttributeSelection();
				frmAttributeSelection2.ShowInTaskbar = false;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelection2, Name);
				frmAttributeSelection2.ShowDialog();
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				if (grdAllRecords.RowCount > 0 && Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, dataTable.Columns[0].ColumnName, ModUtlVariables.gstrSelectedAttribute);
				}
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = "";
			}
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

	private void txtSessionName_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsControl(e.KeyChar) & ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "<", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ">", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ":", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "/", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\\", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "?", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "*", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "|", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\"", TextCompare: false) == 0)))
		{
			e.Handled = true;
		}
	}

	private void TabPhysicalAuditSession_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			string sTRType = "";
			if (PhysicalInvChecks != null)
			{
				sTRType = Strings.Right(PhysicalInvChecks.SessionSTR, 1);
			}
			if (TabPhysicalAuditSession.SelectedIndex == 1)
			{
				DataTable sessions = new PhysicalAuditSessionsDAL().GetSessions(_UseFor, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, sTRType);
				grdSessionRecords.DataSource = sessions;
				grdSessionRecords.RetrieveStructure();
				ApplyRecordsGridSettings();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdSessionRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			if (grdSessionRecords.RowCount > 0 && grdSessionRecords.GetRow().RowType != RowType.FilterRow)
			{
				TabPhysicalAuditSession.SelectedIndex = 0;
				ShowDetail();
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

	private void ShowDetail(string Condition = "")
	{
		try
		{
			if (grdSessionRecords.RowCount == 0)
			{
				return;
			}
			if (grdSessionRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdSessionRecords.Row = checked(grdSessionRecords.Row - 1);
			}
			if (grdSessionRecords.GetRow().RowType != RowType.FilterRow)
			{
				shopID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdSessionRecords.GetValue(0).ToString()), 0, grdSessionRecords.GetValue(0).ToString()));
				sessionID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdSessionRecords.GetValue(1).ToString()), 0, grdSessionRecords.GetValue(1).ToString()));
				DataTable detailDataSession = new PhysicalAuditSessionsDAL().GetDetailDataSession(sessionID, shopID);
				_SavedPhysicalSessions = detailDataSession;
				if (!blnWithRack)
				{
					GetAllRecords();
				}
				else
				{
					GetAllRecords_WithRack();
				}
				txtSaveSessionName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdSessionRecords.GetValue(2).ToString()), "", grdSessionRecords.GetValue(2).ToString()));
				_SessionName = txtSaveSessionName.Text;
				btnUpdate.Enabled = true;
				btnSave.Enabled = false;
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

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			object obj = string.Empty;
			GridEXRow[] checkedRows = grdSessionRecords.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				int num = Conversions.ToInteger(gridEXRow.Cells[1].Value);
				obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, ","), num);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(obj, string.Empty, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select at least one record to proceed.");
				return;
			}
			obj = obj.ToString().Remove(0, 1);
			bool flag = false;
			if (new PhysicalAuditSessionsDAL().DeleteSession(Conversions.ToString(obj)))
			{
				TabPhysicalAuditSession_SelectedIndexChanged(null, null);
				ModUtlGlobalFunctions.ShowInformationMessage("Session(s) Deleted Successfully");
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			int num = Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Value);
			string itemName = Conversions.ToString(grdAllRecords.GetRow().Cells[2].Value);
			string productCode = Conversions.ToString(grdAllRecords.GetRow().Cells[1].Value);
			frmLocationMappingPopup frmLocationMappingPopup2 = new frmLocationMappingPopup();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmLocationMappingPopup2, frmLocationMappingPopup2.Name);
			frmLocationMappingPopup2.ShowInTaskbar = false;
			frmLocationMappingPopup2.ShopID = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			frmLocationMappingPopup2.ItemName = itemName;
			frmLocationMappingPopup2.ProductCode = productCode;
			frmLocationMappingPopup2.RackID = "";
			frmLocationMappingPopup2.ProductID = Conversions.ToString(grdAllRecords.GetRow().Cells[0].Value);
			frmLocationMappingPopup2.ShowDialog();
			if (frmLocationMappingPopup2.ChangeFlag != 0)
			{
				GridEXRow row = grdAllRecords.GetRow();
				row.BeginEdit();
				row.Cells[8].Value = frmLocationMappingPopup2.updatedLocations;
				row.Cells[10].Value = frmLocationMappingPopup2.HChanges;
				row.EndEdit();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadWithRack_Click(object sender, EventArgs e)
	{
		try
		{
			blnWithRack = true;
			dlgOpenFileWithRack.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GetAllRecords_WithRack(string Condition = "")
	{
		try
		{
			DataTable dataTable = new DataTable();
			Application.DoEvents();
			if (_SavedPhysicalSessions != null)
			{
				dataTable = _SavedPhysicalSessions;
				DataColumn column = new DataColumn("PackQuantity", typeof(int));
				DataColumn column2 = new DataColumn("UnitQuantity", typeof(decimal));
				DataColumn column3 = new DataColumn("ConvFact", typeof(decimal));
				DataColumn column4 = new DataColumn("Cost", typeof(decimal));
				if (!dataTable.Columns.Contains("Cost"))
				{
					dataTable.Columns.Add(column4);
				}
				if (!dataTable.Columns.Contains("PackQuantity"))
				{
					dataTable.Columns.Add(column);
				}
				if (!dataTable.Columns.Contains("UnitQuantity"))
				{
					dataTable.Columns.Add(column2);
				}
				if (!dataTable.Columns.Contains("ConvFact"))
				{
					dataTable.Columns.Add(column3);
				}
				if (!dataTable.Columns.Contains("Location"))
				{
					DataColumn column5 = new DataColumn("Location", typeof(string));
					dataTable.Columns.Add(column5);
				}
				if (!dataTable.Columns.Contains("HiddenChanges"))
				{
					DataColumn column6 = new DataColumn("HiddenChanges", typeof(string));
					dataTable.Columns.Add(column6);
				}
				if (!dataTable.Columns.Contains("FileLocation"))
				{
					DataColumn column7 = new DataColumn("FileLocation", typeof(string));
					dataTable.Columns.Add(column7);
				}
				if (!dataTable.Columns.Contains("ModifyLocation"))
				{
					DataColumn column8 = new DataColumn("ModifyLocation", typeof(string));
					dataTable.Columns.Add(column8);
				}
			}
			else
			{
				switch (Condition)
				{
				case null:
				case "":
				{
					PhysicalAuditSessionsDAL physicalAuditSessionsDAL = new PhysicalAuditSessionsDAL();
					dataTable = physicalAuditSessionsDAL.LoadItemsFromFile_WithRack(dlgOpenFileWithRack.FileName);
					DataColumn column9 = new DataColumn("PackQuantity", typeof(int));
					DataColumn column10 = new DataColumn("Cost", typeof(decimal));
					DataColumn column11 = new DataColumn("UnitQuantity", typeof(decimal));
					DataColumn column12 = new DataColumn("ConvFact", typeof(decimal));
					if (!dataTable.Columns.Contains("Cost"))
					{
						dataTable.Columns.Add(column10);
					}
					if (!dataTable.Columns.Contains("PackQuantity"))
					{
						dataTable.Columns.Add(column9);
					}
					if (!dataTable.Columns.Contains("UnitQuantity"))
					{
						dataTable.Columns.Add(column11);
					}
					if (!dataTable.Columns.Contains("ConvFact"))
					{
						dataTable.Columns.Add(column12);
					}
					if (!dataTable.Columns.Contains("Location"))
					{
						DataColumn column13 = new DataColumn("Location", typeof(string));
						dataTable.Columns.Add(column13);
					}
					if (!dataTable.Columns.Contains("HiddenChanges"))
					{
						DataColumn column14 = new DataColumn("HiddenChanges", typeof(string));
						dataTable.Columns.Add(column14);
					}
					if (!dataTable.Columns.Contains("ModifyLocation"))
					{
						DataColumn column15 = new DataColumn("ModifyLocation", typeof(string));
						dataTable.Columns.Add(column15);
					}
					DataTable objDataTable = new LocationMappingDal().CriteriaBasedData(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), "1=1");
					dataTable.AcceptChanges();
					foreach (DataRow row in dataTable.Rows)
					{
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[ProductCode]='" + row[1].ToString().Trim() + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							DataTable dataTable2 = filterDataFromDataTable.ToTable();
							row["Location"] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["MappedLocations"]);
						}
					}
					try
					{
						physicalAuditSessionsDAL.WriteLog(Application.StartupPath + "\\Products_Not_Defined.txt");
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
					}
					break;
				}
				case "Not In Physical Audit":
					dataTable = new PhysicalAuditSessionsDAL().LoadItemsFromFile_Fast(strNotInPhyAuditFilePath);
					break;
				}
			}
			dataTable.Columns["FileLocation"].SetOrdinal(checked(dataTable.Columns["HiddenChanges"].Ordinal - 1));
			if ((Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isShowSystemInv")) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0) ? true : false)
			{
				foreach (DataRow row2 in dataTable.Rows)
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[6])))
					{
						row2[6] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[5])))
					{
						row2[5] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[7])))
					{
						row2[7] = 0;
					}
					double num = ReadConversionFactor(Conversions.ToInteger(row2[0]));
					if (num > 0.0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(row2[3], num, TextCompare: false))
						{
							row2[5] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row2[3], num) }, null, null, null));
							row2[6] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(row2[3], num);
						}
						else
						{
							row2[6] = RuntimeHelpers.GetObjectValue(row2[3]);
							row2[5] = 0;
						}
					}
					else
					{
						row2[6] = RuntimeHelpers.GetObjectValue(row2[3]);
						row2[5] = 0;
					}
				}
			}
			grdAllRecords.ClearStructure();
			dataTable.AcceptChanges();
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_SessionName, "", TextCompare: false) != 0)
			{
				txtSaveSessionName.Text = _SessionName;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	private void dlgOpenFileWithRack_FileOk(object sender, CancelEventArgs e)
	{
		try
		{
			GetAllRecords_WithRack();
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
