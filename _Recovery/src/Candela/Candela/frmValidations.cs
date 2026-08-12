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
using System.Xml;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmValidations : Form, IGeneral
{
	public enum EnumTabPages
	{
		DatabaseValidation,
		DataValidation
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabMain")]
	private TabControl _tabMain;

	[AccessedThroughProperty("tabPgDatabaseValidations")]
	private TabPage _tabPgDatabaseValidations;

	[AccessedThroughProperty("grpBoxTables")]
	private GroupBox _grpBoxTables;

	[AccessedThroughProperty("lstMissingTables")]
	private ListBox _lstMissingTables;

	[AccessedThroughProperty("lstAllTables")]
	private ListBox _lstAllTables;

	[AccessedThroughProperty("lblTablesInDB")]
	private Label _lblTablesInDB;

	[AccessedThroughProperty("lstDBTables")]
	private ListBox _lstDBTables;

	[AccessedThroughProperty("grpBoxViews")]
	private GroupBox _grpBoxViews;

	[AccessedThroughProperty("lblMissingViews")]
	private Label _lblMissingViews;

	[AccessedThroughProperty("lblAllViews")]
	private Label _lblAllViews;

	[AccessedThroughProperty("lstMissingViews")]
	private ListBox _lstMissingViews;

	[AccessedThroughProperty("lstAllViews")]
	private ListBox _lstAllViews;

	[AccessedThroughProperty("lblViewsInDB")]
	private Label _lblViewsInDB;

	[AccessedThroughProperty("lstDBViews")]
	private ListBox _lstDBViews;

	[AccessedThroughProperty("lblMissingTables")]
	private Label _lblMissingTables;

	[AccessedThroughProperty("lblAllTables")]
	private Label _lblAllTables;

	[AccessedThroughProperty("grpBoxFunctions")]
	private GroupBox _grpBoxFunctions;

	[AccessedThroughProperty("lblMissingFunctions")]
	private Label _lblMissingFunctions;

	[AccessedThroughProperty("lblAllFunctions")]
	private Label _lblAllFunctions;

	[AccessedThroughProperty("lstMissingFunctions")]
	private ListBox _lstMissingFunctions;

	[AccessedThroughProperty("lstAllFunctions")]
	private ListBox _lstAllFunctions;

	[AccessedThroughProperty("lblFunctionsInDB")]
	private Label _lblFunctionsInDB;

	[AccessedThroughProperty("lstDBFunctions")]
	private ListBox _lstDBFunctions;

	[AccessedThroughProperty("grpBoxSP")]
	private GroupBox _grpBoxSP;

	[AccessedThroughProperty("lblMissingSPs")]
	private Label _lblMissingSPs;

	[AccessedThroughProperty("lblAllSPs")]
	private Label _lblAllSPs;

	[AccessedThroughProperty("lstMissingSPs")]
	private ListBox _lstMissingSPs;

	[AccessedThroughProperty("lstAllSPs")]
	private ListBox _lstAllSPs;

	[AccessedThroughProperty("lblSPInDB")]
	private Label _lblSPInDB;

	[AccessedThroughProperty("lstDBSPs")]
	private ListBox _lstDBSPs;

	[AccessedThroughProperty("statusBar")]
	private StatusStrip _statusBar;

	[AccessedThroughProperty("ToolStripStatusLabel1")]
	private ToolStripStatusLabel _ToolStripStatusLabel1;

	[AccessedThroughProperty("lblAllFunctionsCount")]
	private Label _lblAllFunctionsCount;

	[AccessedThroughProperty("lblAllSPsCount")]
	private Label _lblAllSPsCount;

	[AccessedThroughProperty("lblAllViewsCount")]
	private Label _lblAllViewsCount;

	[AccessedThroughProperty("lblAllTablesCount")]
	private Label _lblAllTablesCount;

	[AccessedThroughProperty("lblDBViewsCount")]
	private Label _lblDBViewsCount;

	[AccessedThroughProperty("lblDBTablesCount")]
	private Label _lblDBTablesCount;

	[AccessedThroughProperty("lblDBFunctionsCount")]
	private Label _lblDBFunctionsCount;

	[AccessedThroughProperty("lblDBSPsCount")]
	private Label _lblDBSPsCount;

	[AccessedThroughProperty("lblMissingFunctionsCount")]
	private Label _lblMissingFunctionsCount;

	[AccessedThroughProperty("lblMissingSPsCount")]
	private Label _lblMissingSPsCount;

	[AccessedThroughProperty("lblMissingViewsCount")]
	private Label _lblMissingViewsCount;

	[AccessedThroughProperty("lblMissingTablesCount")]
	private Label _lblMissingTablesCount;

	[AccessedThroughProperty("tabPgDataValidations")]
	private TabPage _tabPgDataValidations;

	[AccessedThroughProperty("grpBoxRCMSConfig")]
	private GroupBox _grpBoxRCMSConfig;

	[AccessedThroughProperty("lblRCMSConfigMissingValuesCount")]
	private Label _lblRCMSConfigMissingValuesCount;

	[AccessedThroughProperty("lblRCMSConfigDBValuesCount")]
	private Label _lblRCMSConfigDBValuesCount;

	[AccessedThroughProperty("lblRCMSConfigAllValuesCount")]
	private Label _lblRCMSConfigAllValuesCount;

	[AccessedThroughProperty("lblRCMSConfigMissingValues")]
	private Label _lblRCMSConfigMissingValues;

	[AccessedThroughProperty("lblRCMSConfigAllValues")]
	private Label _lblRCMSConfigAllValues;

	[AccessedThroughProperty("lstRCMSConfigMissingValues")]
	private ListBox _lstRCMSConfigMissingValues;

	[AccessedThroughProperty("lstRCMSConfigAllValues")]
	private ListBox _lstRCMSConfigAllValues;

	[AccessedThroughProperty("lblRCMSConfigDBValues")]
	private Label _lblRCMSConfigDBValues;

	[AccessedThroughProperty("lstRCMSConfigDBValues")]
	private ListBox _lstRCMSConfigDBValues;

	[AccessedThroughProperty("grpBoxForms")]
	private GroupBox _grpBoxForms;

	[AccessedThroughProperty("lblMissingFormsCount")]
	private Label _lblMissingFormsCount;

	[AccessedThroughProperty("lblDBFormsCount")]
	private Label _lblDBFormsCount;

	[AccessedThroughProperty("lblAllFormsCount")]
	private Label _lblAllFormsCount;

	[AccessedThroughProperty("lblMissingFormNames")]
	private Label _lblMissingFormNames;

	[AccessedThroughProperty("lblAllFormNames")]
	private Label _lblAllFormNames;

	[AccessedThroughProperty("lstMissingFormNames")]
	private ListBox _lstMissingFormNames;

	[AccessedThroughProperty("lstAllFormNames")]
	private ListBox _lstAllFormNames;

	[AccessedThroughProperty("lblDBFormNames")]
	private Label _lblDBFormNames;

	[AccessedThroughProperty("lstDBFormNames")]
	private ListBox _lstDBFormNames;

	[AccessedThroughProperty("btnValidateData")]
	private Button _btnValidateData;

	[AccessedThroughProperty("btnInsertMissingRCMSKeys")]
	private Button _btnInsertMissingRCMSKeys;

	[AccessedThroughProperty("btnInsertMissingTableNames")]
	private Button _btnInsertMissingTableNames;

	[AccessedThroughProperty("btnFindMissingObjects")]
	private Button _btnFindMissingObjects;

	[AccessedThroughProperty("btnGetData")]
	private Button _btnGetData;

	[AccessedThroughProperty("pnlHeader")]
	private Panel _pnlHeader;

	[AccessedThroughProperty("lblDescription")]
	private Label _lblDescription;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("pbDBBackup")]
	private PictureBox _pbDBBackup;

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

	private NameValueCollection mobjControlList;

	internal virtual TabControl tabMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = tabMain_Selecting;
			if (_tabMain != null)
			{
				_tabMain.Selecting -= value2;
			}
			_tabMain = value;
			if (_tabMain != null)
			{
				_tabMain.Selecting += value2;
			}
		}
	}

	internal virtual TabPage tabPgDatabaseValidations
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabPgDatabaseValidations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabPgDatabaseValidations = value;
		}
	}

	internal virtual GroupBox grpBoxTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxTables = value;
		}
	}

	internal virtual ListBox lstMissingTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstMissingTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstMissingTables = value;
		}
	}

	internal virtual ListBox lstAllTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstAllTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstAllTables = value;
		}
	}

	internal virtual Label lblTablesInDB
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTablesInDB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTablesInDB = value;
		}
	}

	internal virtual ListBox lstDBTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDBTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDBTables = value;
		}
	}

	internal virtual GroupBox grpBoxViews
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxViews;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxViews = value;
		}
	}

	internal virtual Label lblMissingViews
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMissingViews;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMissingViews = value;
		}
	}

	internal virtual Label lblAllViews
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllViews;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllViews = value;
		}
	}

	internal virtual ListBox lstMissingViews
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstMissingViews;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstMissingViews = value;
		}
	}

	internal virtual ListBox lstAllViews
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstAllViews;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstAllViews = value;
		}
	}

	internal virtual Label lblViewsInDB
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblViewsInDB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblViewsInDB = value;
		}
	}

	internal virtual ListBox lstDBViews
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDBViews;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDBViews = value;
		}
	}

	internal virtual Label lblMissingTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMissingTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMissingTables = value;
		}
	}

	internal virtual Label lblAllTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllTables = value;
		}
	}

	internal virtual GroupBox grpBoxFunctions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxFunctions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxFunctions = value;
		}
	}

	internal virtual Label lblMissingFunctions
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMissingFunctions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMissingFunctions = value;
		}
	}

	internal virtual Label lblAllFunctions
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllFunctions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllFunctions = value;
		}
	}

	internal virtual ListBox lstMissingFunctions
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstMissingFunctions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstMissingFunctions = value;
		}
	}

	internal virtual ListBox lstAllFunctions
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstAllFunctions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstAllFunctions = value;
		}
	}

	internal virtual Label lblFunctionsInDB
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFunctionsInDB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFunctionsInDB = value;
		}
	}

	internal virtual ListBox lstDBFunctions
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDBFunctions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDBFunctions = value;
		}
	}

	internal virtual GroupBox grpBoxSP
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxSP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxSP = value;
		}
	}

	internal virtual Label lblMissingSPs
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMissingSPs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMissingSPs = value;
		}
	}

	internal virtual Label lblAllSPs
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllSPs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllSPs = value;
		}
	}

	internal virtual ListBox lstMissingSPs
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstMissingSPs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstMissingSPs = value;
		}
	}

	internal virtual ListBox lstAllSPs
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstAllSPs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstAllSPs = value;
		}
	}

	internal virtual Label lblSPInDB
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSPInDB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSPInDB = value;
		}
	}

	internal virtual ListBox lstDBSPs
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDBSPs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDBSPs = value;
		}
	}

	internal virtual StatusStrip statusBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _statusBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_statusBar = value;
		}
	}

	internal virtual ToolStripStatusLabel ToolStripStatusLabel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripStatusLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripStatusLabel1 = value;
		}
	}

	internal virtual Label lblAllFunctionsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllFunctionsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllFunctionsCount = value;
		}
	}

	internal virtual Label lblAllSPsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllSPsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllSPsCount = value;
		}
	}

	internal virtual Label lblAllViewsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllViewsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllViewsCount = value;
		}
	}

	internal virtual Label lblAllTablesCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllTablesCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllTablesCount = value;
		}
	}

	internal virtual Label lblDBViewsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDBViewsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDBViewsCount = value;
		}
	}

	internal virtual Label lblDBTablesCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDBTablesCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDBTablesCount = value;
		}
	}

	internal virtual Label lblDBFunctionsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDBFunctionsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDBFunctionsCount = value;
		}
	}

	internal virtual Label lblDBSPsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDBSPsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDBSPsCount = value;
		}
	}

	internal virtual Label lblMissingFunctionsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMissingFunctionsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMissingFunctionsCount = value;
		}
	}

	internal virtual Label lblMissingSPsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMissingSPsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMissingSPsCount = value;
		}
	}

	internal virtual Label lblMissingViewsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMissingViewsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMissingViewsCount = value;
		}
	}

	internal virtual Label lblMissingTablesCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMissingTablesCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMissingTablesCount = value;
		}
	}

	internal virtual TabPage tabPgDataValidations
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabPgDataValidations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabPgDataValidations = value;
		}
	}

	internal virtual GroupBox grpBoxRCMSConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxRCMSConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxRCMSConfig = value;
		}
	}

	internal virtual Label lblRCMSConfigMissingValuesCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRCMSConfigMissingValuesCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRCMSConfigMissingValuesCount = value;
		}
	}

	internal virtual Label lblRCMSConfigDBValuesCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRCMSConfigDBValuesCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRCMSConfigDBValuesCount = value;
		}
	}

	internal virtual Label lblRCMSConfigAllValuesCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRCMSConfigAllValuesCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRCMSConfigAllValuesCount = value;
		}
	}

	internal virtual Label lblRCMSConfigMissingValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRCMSConfigMissingValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRCMSConfigMissingValues = value;
		}
	}

	internal virtual Label lblRCMSConfigAllValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRCMSConfigAllValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRCMSConfigAllValues = value;
		}
	}

	internal virtual ListBox lstRCMSConfigMissingValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstRCMSConfigMissingValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstRCMSConfigMissingValues = value;
		}
	}

	internal virtual ListBox lstRCMSConfigAllValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstRCMSConfigAllValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstRCMSConfigAllValues = value;
		}
	}

	internal virtual Label lblRCMSConfigDBValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRCMSConfigDBValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRCMSConfigDBValues = value;
		}
	}

	internal virtual ListBox lstRCMSConfigDBValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstRCMSConfigDBValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstRCMSConfigDBValues = value;
		}
	}

	internal virtual GroupBox grpBoxForms
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxForms;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxForms = value;
		}
	}

	internal virtual Label lblMissingFormsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMissingFormsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMissingFormsCount = value;
		}
	}

	internal virtual Label lblDBFormsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDBFormsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDBFormsCount = value;
		}
	}

	internal virtual Label lblAllFormsCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllFormsCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllFormsCount = value;
		}
	}

	internal virtual Label lblMissingFormNames
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMissingFormNames;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMissingFormNames = value;
		}
	}

	internal virtual Label lblAllFormNames
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAllFormNames;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAllFormNames = value;
		}
	}

	internal virtual ListBox lstMissingFormNames
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstMissingFormNames;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstMissingFormNames = value;
		}
	}

	internal virtual ListBox lstAllFormNames
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstAllFormNames;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstAllFormNames = value;
		}
	}

	internal virtual Label lblDBFormNames
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDBFormNames;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDBFormNames = value;
		}
	}

	internal virtual ListBox lstDBFormNames
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDBFormNames;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDBFormNames = value;
		}
	}

	internal virtual Button btnValidateData
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnValidateData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnValidateData_Click;
			if (_btnValidateData != null)
			{
				_btnValidateData.Click -= value2;
			}
			_btnValidateData = value;
			if (_btnValidateData != null)
			{
				_btnValidateData.Click += value2;
			}
		}
	}

	internal virtual Button btnInsertMissingRCMSKeys
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInsertMissingRCMSKeys;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInsertMissingRCMSKeys_Click;
			if (_btnInsertMissingRCMSKeys != null)
			{
				_btnInsertMissingRCMSKeys.Click -= value2;
			}
			_btnInsertMissingRCMSKeys = value;
			if (_btnInsertMissingRCMSKeys != null)
			{
				_btnInsertMissingRCMSKeys.Click += value2;
			}
		}
	}

	internal virtual Button btnInsertMissingTableNames
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInsertMissingTableNames;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInsertMissingTableNames_Click;
			if (_btnInsertMissingTableNames != null)
			{
				_btnInsertMissingTableNames.Click -= value2;
			}
			_btnInsertMissingTableNames = value;
			if (_btnInsertMissingTableNames != null)
			{
				_btnInsertMissingTableNames.Click += value2;
			}
		}
	}

	internal virtual Button btnFindMissingObjects
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFindMissingObjects;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFindMissingObjects_Click;
			if (_btnFindMissingObjects != null)
			{
				_btnFindMissingObjects.Click -= value2;
			}
			_btnFindMissingObjects = value;
			if (_btnFindMissingObjects != null)
			{
				_btnFindMissingObjects.Click += value2;
			}
		}
	}

	internal virtual Button btnGetData
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGetData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGetData_Click;
			if (_btnGetData != null)
			{
				_btnGetData.Click -= value2;
			}
			_btnGetData = value;
			if (_btnGetData != null)
			{
				_btnGetData.Click += value2;
			}
		}
	}

	internal virtual Panel pnlHeader
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlHeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlHeader = value;
		}
	}

	internal virtual Label lblDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDescription = value;
		}
	}

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
		}
	}

	internal virtual PictureBox pbDBBackup
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbDBBackup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbDBBackup = value;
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

	[DebuggerNonUserCode]
	public frmValidations()
	{
		base.KeyDown += frmValidations_KeyDown;
		base.Load += frmValidations_Load;
		__ENCAddToList(this);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmValidations));
		this.tabMain = new System.Windows.Forms.TabControl();
		this.tabPgDatabaseValidations = new System.Windows.Forms.TabPage();
		this.grpBoxFunctions = new System.Windows.Forms.GroupBox();
		this.lblMissingFunctionsCount = new System.Windows.Forms.Label();
		this.lblDBFunctionsCount = new System.Windows.Forms.Label();
		this.lblAllFunctionsCount = new System.Windows.Forms.Label();
		this.lblMissingFunctions = new System.Windows.Forms.Label();
		this.lblAllFunctions = new System.Windows.Forms.Label();
		this.lstMissingFunctions = new System.Windows.Forms.ListBox();
		this.lstAllFunctions = new System.Windows.Forms.ListBox();
		this.lblFunctionsInDB = new System.Windows.Forms.Label();
		this.lstDBFunctions = new System.Windows.Forms.ListBox();
		this.grpBoxSP = new System.Windows.Forms.GroupBox();
		this.lblMissingSPsCount = new System.Windows.Forms.Label();
		this.lblDBSPsCount = new System.Windows.Forms.Label();
		this.lblAllSPsCount = new System.Windows.Forms.Label();
		this.lblMissingSPs = new System.Windows.Forms.Label();
		this.lblAllSPs = new System.Windows.Forms.Label();
		this.lstMissingSPs = new System.Windows.Forms.ListBox();
		this.lstAllSPs = new System.Windows.Forms.ListBox();
		this.lblSPInDB = new System.Windows.Forms.Label();
		this.lstDBSPs = new System.Windows.Forms.ListBox();
		this.grpBoxViews = new System.Windows.Forms.GroupBox();
		this.lblMissingViewsCount = new System.Windows.Forms.Label();
		this.lblDBViewsCount = new System.Windows.Forms.Label();
		this.lblAllViewsCount = new System.Windows.Forms.Label();
		this.lblMissingViews = new System.Windows.Forms.Label();
		this.lblAllViews = new System.Windows.Forms.Label();
		this.lstMissingViews = new System.Windows.Forms.ListBox();
		this.lstAllViews = new System.Windows.Forms.ListBox();
		this.lblViewsInDB = new System.Windows.Forms.Label();
		this.lstDBViews = new System.Windows.Forms.ListBox();
		this.grpBoxTables = new System.Windows.Forms.GroupBox();
		this.lblMissingTablesCount = new System.Windows.Forms.Label();
		this.lblDBTablesCount = new System.Windows.Forms.Label();
		this.lblAllTablesCount = new System.Windows.Forms.Label();
		this.lblMissingTables = new System.Windows.Forms.Label();
		this.lblAllTables = new System.Windows.Forms.Label();
		this.lstMissingTables = new System.Windows.Forms.ListBox();
		this.lstAllTables = new System.Windows.Forms.ListBox();
		this.lblTablesInDB = new System.Windows.Forms.Label();
		this.lstDBTables = new System.Windows.Forms.ListBox();
		this.tabPgDataValidations = new System.Windows.Forms.TabPage();
		this.btnInsertMissingTableNames = new System.Windows.Forms.Button();
		this.btnInsertMissingRCMSKeys = new System.Windows.Forms.Button();
		this.btnValidateData = new System.Windows.Forms.Button();
		this.grpBoxForms = new System.Windows.Forms.GroupBox();
		this.lblMissingFormsCount = new System.Windows.Forms.Label();
		this.lblDBFormsCount = new System.Windows.Forms.Label();
		this.lblAllFormsCount = new System.Windows.Forms.Label();
		this.lblMissingFormNames = new System.Windows.Forms.Label();
		this.lblAllFormNames = new System.Windows.Forms.Label();
		this.lstMissingFormNames = new System.Windows.Forms.ListBox();
		this.lstAllFormNames = new System.Windows.Forms.ListBox();
		this.lblDBFormNames = new System.Windows.Forms.Label();
		this.lstDBFormNames = new System.Windows.Forms.ListBox();
		this.grpBoxRCMSConfig = new System.Windows.Forms.GroupBox();
		this.lblRCMSConfigMissingValuesCount = new System.Windows.Forms.Label();
		this.lblRCMSConfigDBValuesCount = new System.Windows.Forms.Label();
		this.lblRCMSConfigAllValuesCount = new System.Windows.Forms.Label();
		this.lblRCMSConfigMissingValues = new System.Windows.Forms.Label();
		this.lblRCMSConfigAllValues = new System.Windows.Forms.Label();
		this.lstRCMSConfigMissingValues = new System.Windows.Forms.ListBox();
		this.lstRCMSConfigAllValues = new System.Windows.Forms.ListBox();
		this.lblRCMSConfigDBValues = new System.Windows.Forms.Label();
		this.lstRCMSConfigDBValues = new System.Windows.Forms.ListBox();
		this.statusBar = new System.Windows.Forms.StatusStrip();
		this.ToolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
		this.btnFindMissingObjects = new System.Windows.Forms.Button();
		this.btnGetData = new System.Windows.Forms.Button();
		this.pnlHeader = new System.Windows.Forms.Panel();
		this.lblDescription = new System.Windows.Forms.Label();
		this.lblTitle = new System.Windows.Forms.Label();
		this.pbDBBackup = new System.Windows.Forms.PictureBox();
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
		this.tabMain.SuspendLayout();
		this.tabPgDatabaseValidations.SuspendLayout();
		this.grpBoxFunctions.SuspendLayout();
		this.grpBoxSP.SuspendLayout();
		this.grpBoxViews.SuspendLayout();
		this.grpBoxTables.SuspendLayout();
		this.tabPgDataValidations.SuspendLayout();
		this.grpBoxForms.SuspendLayout();
		this.grpBoxRCMSConfig.SuspendLayout();
		this.statusBar.SuspendLayout();
		this.pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pbDBBackup).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.tabMain.Controls.Add(this.tabPgDatabaseValidations);
		this.tabMain.Controls.Add(this.tabPgDataValidations);
		System.Windows.Forms.TabControl tabControl = this.tabMain;
		System.Drawing.Point location = new System.Drawing.Point(0, 72);
		tabControl.Location = location;
		this.tabMain.Name = "tabMain";
		this.tabMain.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tabMain;
		System.Drawing.Size size = new System.Drawing.Size(1028, 479);
		tabControl2.Size = size;
		this.tabMain.TabIndex = 2;
		this.tabPgDatabaseValidations.Controls.Add(this.grpBoxFunctions);
		this.tabPgDatabaseValidations.Controls.Add(this.grpBoxSP);
		this.tabPgDatabaseValidations.Controls.Add(this.grpBoxViews);
		this.tabPgDatabaseValidations.Controls.Add(this.grpBoxTables);
		System.Windows.Forms.TabPage tabPage = this.tabPgDatabaseValidations;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabPgDatabaseValidations.Name = "tabPgDatabaseValidations";
		System.Windows.Forms.TabPage tabPage2 = this.tabPgDatabaseValidations;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.tabPgDatabaseValidations;
		size = new System.Drawing.Size(1020, 453);
		tabPage3.Size = size;
		this.tabPgDatabaseValidations.TabIndex = 0;
		this.tabPgDatabaseValidations.Text = "Database Validations";
		this.tabPgDatabaseValidations.UseVisualStyleBackColor = true;
		this.grpBoxFunctions.Controls.Add(this.lblMissingFunctionsCount);
		this.grpBoxFunctions.Controls.Add(this.lblDBFunctionsCount);
		this.grpBoxFunctions.Controls.Add(this.lblAllFunctionsCount);
		this.grpBoxFunctions.Controls.Add(this.lblMissingFunctions);
		this.grpBoxFunctions.Controls.Add(this.lblAllFunctions);
		this.grpBoxFunctions.Controls.Add(this.lstMissingFunctions);
		this.grpBoxFunctions.Controls.Add(this.lstAllFunctions);
		this.grpBoxFunctions.Controls.Add(this.lblFunctionsInDB);
		this.grpBoxFunctions.Controls.Add(this.lstDBFunctions);
		System.Windows.Forms.GroupBox groupBox = this.grpBoxFunctions;
		location = new System.Drawing.Point(513, 228);
		groupBox.Location = location;
		this.grpBoxFunctions.Name = "grpBoxFunctions";
		System.Windows.Forms.GroupBox groupBox2 = this.grpBoxFunctions;
		size = new System.Drawing.Size(500, 219);
		groupBox2.Size = size;
		this.grpBoxFunctions.TabIndex = 3;
		this.grpBoxFunctions.TabStop = false;
		this.grpBoxFunctions.Text = "Functions";
		this.lblMissingFunctionsCount.AutoSize = true;
		this.lblMissingFunctionsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMissingFunctionsCount.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label = this.lblMissingFunctionsCount;
		location = new System.Drawing.Point(336, 198);
		label.Location = location;
		this.lblMissingFunctionsCount.Name = "lblMissingFunctionsCount";
		System.Windows.Forms.Label label2 = this.lblMissingFunctionsCount;
		size = new System.Drawing.Size(55, 15);
		label2.Size = size;
		this.lblMissingFunctionsCount.TabIndex = 9;
		this.lblMissingFunctionsCount.Text = "Total: 0";
		this.lblDBFunctionsCount.AutoSize = true;
		this.lblDBFunctionsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDBFunctionsCount.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label3 = this.lblDBFunctionsCount;
		location = new System.Drawing.Point(175, 198);
		label3.Location = location;
		this.lblDBFunctionsCount.Name = "lblDBFunctionsCount";
		System.Windows.Forms.Label label4 = this.lblDBFunctionsCount;
		size = new System.Drawing.Size(55, 15);
		label4.Size = size;
		this.lblDBFunctionsCount.TabIndex = 8;
		this.lblDBFunctionsCount.Text = "Total: 0";
		this.lblAllFunctionsCount.AutoSize = true;
		this.lblAllFunctionsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAllFunctionsCount.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label5 = this.lblAllFunctionsCount;
		location = new System.Drawing.Point(15, 198);
		label5.Location = location;
		this.lblAllFunctionsCount.Name = "lblAllFunctionsCount";
		System.Windows.Forms.Label label6 = this.lblAllFunctionsCount;
		size = new System.Drawing.Size(55, 15);
		label6.Size = size;
		this.lblAllFunctionsCount.TabIndex = 7;
		this.lblAllFunctionsCount.Text = "Total: 0";
		this.lblMissingFunctions.AutoSize = true;
		this.lblMissingFunctions.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label7 = this.lblMissingFunctions;
		location = new System.Drawing.Point(330, 16);
		label7.Location = location;
		this.lblMissingFunctions.Name = "lblMissingFunctions";
		System.Windows.Forms.Label label8 = this.lblMissingFunctions;
		size = new System.Drawing.Size(91, 13);
		label8.Size = size;
		this.lblMissingFunctions.TabIndex = 4;
		this.lblMissingFunctions.Text = "Missing Functions";
		this.lblAllFunctions.AutoSize = true;
		this.lblAllFunctions.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label9 = this.lblAllFunctions;
		location = new System.Drawing.Point(8, 15);
		label9.Location = location;
		this.lblAllFunctions.Name = "lblAllFunctions";
		System.Windows.Forms.Label label10 = this.lblAllFunctions;
		size = new System.Drawing.Size(67, 13);
		label10.Size = size;
		this.lblAllFunctions.TabIndex = 0;
		this.lblAllFunctions.Text = "All Functions";
		this.lstMissingFunctions.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.lstMissingFunctions;
		location = new System.Drawing.Point(333, 33);
		listBox.Location = location;
		this.lstMissingFunctions.Name = "lstMissingFunctions";
		this.lstMissingFunctions.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox2 = this.lstMissingFunctions;
		size = new System.Drawing.Size(152, 160);
		listBox2.Size = size;
		this.lstMissingFunctions.TabIndex = 5;
		this.lstAllFunctions.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox3 = this.lstAllFunctions;
		location = new System.Drawing.Point(9, 32);
		listBox3.Location = location;
		this.lstAllFunctions.Name = "lstAllFunctions";
		this.lstAllFunctions.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox4 = this.lstAllFunctions;
		size = new System.Drawing.Size(152, 160);
		listBox4.Size = size;
		this.lstAllFunctions.TabIndex = 1;
		this.lblFunctionsInDB.AutoSize = true;
		this.lblFunctionsInDB.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label11 = this.lblFunctionsInDB;
		location = new System.Drawing.Point(169, 15);
		label11.Location = location;
		this.lblFunctionsInDB.Name = "lblFunctionsInDB";
		System.Windows.Forms.Label label12 = this.lblFunctionsInDB;
		size = new System.Drawing.Size(65, 13);
		label12.Size = size;
		this.lblFunctionsInDB.TabIndex = 2;
		this.lblFunctionsInDB.Text = "In Database";
		this.lstDBFunctions.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox5 = this.lstDBFunctions;
		location = new System.Drawing.Point(172, 33);
		listBox5.Location = location;
		this.lstDBFunctions.Name = "lstDBFunctions";
		this.lstDBFunctions.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox6 = this.lstDBFunctions;
		size = new System.Drawing.Size(152, 160);
		listBox6.Size = size;
		this.lstDBFunctions.TabIndex = 3;
		this.grpBoxSP.Controls.Add(this.lblMissingSPsCount);
		this.grpBoxSP.Controls.Add(this.lblDBSPsCount);
		this.grpBoxSP.Controls.Add(this.lblAllSPsCount);
		this.grpBoxSP.Controls.Add(this.lblMissingSPs);
		this.grpBoxSP.Controls.Add(this.lblAllSPs);
		this.grpBoxSP.Controls.Add(this.lstMissingSPs);
		this.grpBoxSP.Controls.Add(this.lstAllSPs);
		this.grpBoxSP.Controls.Add(this.lblSPInDB);
		this.grpBoxSP.Controls.Add(this.lstDBSPs);
		System.Windows.Forms.GroupBox groupBox3 = this.grpBoxSP;
		location = new System.Drawing.Point(9, 228);
		groupBox3.Location = location;
		this.grpBoxSP.Name = "grpBoxSP";
		System.Windows.Forms.GroupBox groupBox4 = this.grpBoxSP;
		size = new System.Drawing.Size(498, 219);
		groupBox4.Size = size;
		this.grpBoxSP.TabIndex = 2;
		this.grpBoxSP.TabStop = false;
		this.grpBoxSP.Text = "Stored Procedures";
		this.lblMissingSPsCount.AutoSize = true;
		this.lblMissingSPsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMissingSPsCount.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label13 = this.lblMissingSPsCount;
		location = new System.Drawing.Point(326, 198);
		label13.Location = location;
		this.lblMissingSPsCount.Name = "lblMissingSPsCount";
		System.Windows.Forms.Label label14 = this.lblMissingSPsCount;
		size = new System.Drawing.Size(55, 15);
		label14.Size = size;
		this.lblMissingSPsCount.TabIndex = 9;
		this.lblMissingSPsCount.Text = "Total: 0";
		this.lblDBSPsCount.AutoSize = true;
		this.lblDBSPsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDBSPsCount.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label15 = this.lblDBSPsCount;
		location = new System.Drawing.Point(168, 198);
		label15.Location = location;
		this.lblDBSPsCount.Name = "lblDBSPsCount";
		System.Windows.Forms.Label label16 = this.lblDBSPsCount;
		size = new System.Drawing.Size(55, 15);
		label16.Size = size;
		this.lblDBSPsCount.TabIndex = 8;
		this.lblDBSPsCount.Text = "Total: 0";
		this.lblAllSPsCount.AutoSize = true;
		this.lblAllSPsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAllSPsCount.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label17 = this.lblAllSPsCount;
		location = new System.Drawing.Point(12, 198);
		label17.Location = location;
		this.lblAllSPsCount.Name = "lblAllSPsCount";
		System.Windows.Forms.Label label18 = this.lblAllSPsCount;
		size = new System.Drawing.Size(55, 15);
		label18.Size = size;
		this.lblAllSPsCount.TabIndex = 7;
		this.lblAllSPsCount.Text = "Total: 0";
		this.lblMissingSPs.AutoSize = true;
		this.lblMissingSPs.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label19 = this.lblMissingSPs;
		location = new System.Drawing.Point(325, 15);
		label19.Location = location;
		this.lblMissingSPs.Name = "lblMissingSPs";
		System.Windows.Forms.Label label20 = this.lblMissingSPs;
		size = new System.Drawing.Size(64, 13);
		label20.Size = size;
		this.lblMissingSPs.TabIndex = 4;
		this.lblMissingSPs.Text = "Missing SPs";
		this.lblAllSPs.AutoSize = true;
		this.lblAllSPs.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label21 = this.lblAllSPs;
		location = new System.Drawing.Point(9, 15);
		label21.Location = location;
		this.lblAllSPs.Name = "lblAllSPs";
		System.Windows.Forms.Label label22 = this.lblAllSPs;
		size = new System.Drawing.Size(40, 13);
		label22.Size = size;
		this.lblAllSPs.TabIndex = 0;
		this.lblAllSPs.Text = "All SPs";
		this.lstMissingSPs.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox7 = this.lstMissingSPs;
		location = new System.Drawing.Point(328, 32);
		listBox7.Location = location;
		this.lstMissingSPs.Name = "lstMissingSPs";
		this.lstMissingSPs.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox8 = this.lstMissingSPs;
		size = new System.Drawing.Size(152, 160);
		listBox8.Size = size;
		this.lstMissingSPs.TabIndex = 5;
		this.lstAllSPs.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox9 = this.lstAllSPs;
		location = new System.Drawing.Point(10, 32);
		listBox9.Location = location;
		this.lstAllSPs.Name = "lstAllSPs";
		this.lstAllSPs.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox10 = this.lstAllSPs;
		size = new System.Drawing.Size(152, 160);
		listBox10.Size = size;
		this.lstAllSPs.TabIndex = 1;
		this.lblSPInDB.AutoSize = true;
		this.lblSPInDB.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label23 = this.lblSPInDB;
		location = new System.Drawing.Point(168, 16);
		label23.Location = location;
		this.lblSPInDB.Name = "lblSPInDB";
		System.Windows.Forms.Label label24 = this.lblSPInDB;
		size = new System.Drawing.Size(65, 13);
		label24.Size = size;
		this.lblSPInDB.TabIndex = 2;
		this.lblSPInDB.Text = "In Database";
		this.lstDBSPs.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox11 = this.lstDBSPs;
		location = new System.Drawing.Point(168, 32);
		listBox11.Location = location;
		this.lstDBSPs.Name = "lstDBSPs";
		this.lstDBSPs.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox12 = this.lstDBSPs;
		size = new System.Drawing.Size(152, 160);
		listBox12.Size = size;
		this.lstDBSPs.TabIndex = 3;
		this.grpBoxViews.Controls.Add(this.lblMissingViewsCount);
		this.grpBoxViews.Controls.Add(this.lblDBViewsCount);
		this.grpBoxViews.Controls.Add(this.lblAllViewsCount);
		this.grpBoxViews.Controls.Add(this.lblMissingViews);
		this.grpBoxViews.Controls.Add(this.lblAllViews);
		this.grpBoxViews.Controls.Add(this.lstMissingViews);
		this.grpBoxViews.Controls.Add(this.lstAllViews);
		this.grpBoxViews.Controls.Add(this.lblViewsInDB);
		this.grpBoxViews.Controls.Add(this.lstDBViews);
		System.Windows.Forms.GroupBox groupBox5 = this.grpBoxViews;
		location = new System.Drawing.Point(512, 7);
		groupBox5.Location = location;
		this.grpBoxViews.Name = "grpBoxViews";
		System.Windows.Forms.GroupBox groupBox6 = this.grpBoxViews;
		size = new System.Drawing.Size(500, 216);
		groupBox6.Size = size;
		this.grpBoxViews.TabIndex = 1;
		this.grpBoxViews.TabStop = false;
		this.grpBoxViews.Text = "Views";
		this.lblMissingViewsCount.AutoSize = true;
		this.lblMissingViewsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMissingViewsCount.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label25 = this.lblMissingViewsCount;
		location = new System.Drawing.Point(334, 197);
		label25.Location = location;
		this.lblMissingViewsCount.Name = "lblMissingViewsCount";
		System.Windows.Forms.Label label26 = this.lblMissingViewsCount;
		size = new System.Drawing.Size(55, 15);
		label26.Size = size;
		this.lblMissingViewsCount.TabIndex = 9;
		this.lblMissingViewsCount.Text = "Total: 0";
		this.lblDBViewsCount.AutoSize = true;
		this.lblDBViewsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDBViewsCount.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label27 = this.lblDBViewsCount;
		location = new System.Drawing.Point(176, 197);
		label27.Location = location;
		this.lblDBViewsCount.Name = "lblDBViewsCount";
		System.Windows.Forms.Label label28 = this.lblDBViewsCount;
		size = new System.Drawing.Size(55, 15);
		label28.Size = size;
		this.lblDBViewsCount.TabIndex = 8;
		this.lblDBViewsCount.Text = "Total: 0";
		this.lblAllViewsCount.AutoSize = true;
		this.lblAllViewsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAllViewsCount.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label29 = this.lblAllViewsCount;
		location = new System.Drawing.Point(12, 197);
		label29.Location = location;
		this.lblAllViewsCount.Name = "lblAllViewsCount";
		System.Windows.Forms.Label label30 = this.lblAllViewsCount;
		size = new System.Drawing.Size(55, 15);
		label30.Size = size;
		this.lblAllViewsCount.TabIndex = 7;
		this.lblAllViewsCount.Text = "Total: 0";
		this.lblMissingViews.AutoSize = true;
		this.lblMissingViews.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label31 = this.lblMissingViews;
		location = new System.Drawing.Point(330, 15);
		label31.Location = location;
		this.lblMissingViews.Name = "lblMissingViews";
		System.Windows.Forms.Label label32 = this.lblMissingViews;
		size = new System.Drawing.Size(73, 13);
		label32.Size = size;
		this.lblMissingViews.TabIndex = 4;
		this.lblMissingViews.Text = "Missing Views";
		this.lblAllViews.AutoSize = true;
		this.lblAllViews.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label33 = this.lblAllViews;
		location = new System.Drawing.Point(8, 15);
		label33.Location = location;
		this.lblAllViews.Name = "lblAllViews";
		System.Windows.Forms.Label label34 = this.lblAllViews;
		size = new System.Drawing.Size(49, 13);
		label34.Size = size;
		this.lblAllViews.TabIndex = 0;
		this.lblAllViews.Text = "All Views";
		this.lstMissingViews.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox13 = this.lstMissingViews;
		location = new System.Drawing.Point(333, 32);
		listBox13.Location = location;
		this.lstMissingViews.Name = "lstMissingViews";
		this.lstMissingViews.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox14 = this.lstMissingViews;
		size = new System.Drawing.Size(152, 160);
		listBox14.Size = size;
		this.lstMissingViews.TabIndex = 5;
		this.lstAllViews.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox15 = this.lstAllViews;
		location = new System.Drawing.Point(9, 32);
		listBox15.Location = location;
		this.lstAllViews.Name = "lstAllViews";
		this.lstAllViews.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox16 = this.lstAllViews;
		size = new System.Drawing.Size(152, 160);
		listBox16.Size = size;
		this.lstAllViews.TabIndex = 1;
		this.lblViewsInDB.AutoSize = true;
		this.lblViewsInDB.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label35 = this.lblViewsInDB;
		location = new System.Drawing.Point(172, 16);
		label35.Location = location;
		this.lblViewsInDB.Name = "lblViewsInDB";
		System.Windows.Forms.Label label36 = this.lblViewsInDB;
		size = new System.Drawing.Size(65, 13);
		label36.Size = size;
		this.lblViewsInDB.TabIndex = 2;
		this.lblViewsInDB.Text = "In Database";
		this.lstDBViews.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox17 = this.lstDBViews;
		location = new System.Drawing.Point(172, 32);
		listBox17.Location = location;
		this.lstDBViews.Name = "lstDBViews";
		this.lstDBViews.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox18 = this.lstDBViews;
		size = new System.Drawing.Size(152, 160);
		listBox18.Size = size;
		this.lstDBViews.TabIndex = 3;
		this.grpBoxTables.Controls.Add(this.lblMissingTablesCount);
		this.grpBoxTables.Controls.Add(this.lblDBTablesCount);
		this.grpBoxTables.Controls.Add(this.lblAllTablesCount);
		this.grpBoxTables.Controls.Add(this.lblMissingTables);
		this.grpBoxTables.Controls.Add(this.lblAllTables);
		this.grpBoxTables.Controls.Add(this.lstMissingTables);
		this.grpBoxTables.Controls.Add(this.lstAllTables);
		this.grpBoxTables.Controls.Add(this.lblTablesInDB);
		this.grpBoxTables.Controls.Add(this.lstDBTables);
		System.Windows.Forms.GroupBox groupBox7 = this.grpBoxTables;
		location = new System.Drawing.Point(8, 7);
		groupBox7.Location = location;
		this.grpBoxTables.Name = "grpBoxTables";
		System.Windows.Forms.GroupBox groupBox8 = this.grpBoxTables;
		size = new System.Drawing.Size(498, 216);
		groupBox8.Size = size;
		this.grpBoxTables.TabIndex = 0;
		this.grpBoxTables.TabStop = false;
		this.grpBoxTables.Text = "Tables";
		this.lblMissingTablesCount.AutoSize = true;
		this.lblMissingTablesCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMissingTablesCount.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label37 = this.lblMissingTablesCount;
		location = new System.Drawing.Point(327, 197);
		label37.Location = location;
		this.lblMissingTablesCount.Name = "lblMissingTablesCount";
		System.Windows.Forms.Label label38 = this.lblMissingTablesCount;
		size = new System.Drawing.Size(55, 15);
		label38.Size = size;
		this.lblMissingTablesCount.TabIndex = 8;
		this.lblMissingTablesCount.Text = "Total: 0";
		this.lblDBTablesCount.AutoSize = true;
		this.lblDBTablesCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDBTablesCount.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label39 = this.lblDBTablesCount;
		location = new System.Drawing.Point(166, 197);
		label39.Location = location;
		this.lblDBTablesCount.Name = "lblDBTablesCount";
		System.Windows.Forms.Label label40 = this.lblDBTablesCount;
		size = new System.Drawing.Size(55, 15);
		label40.Size = size;
		this.lblDBTablesCount.TabIndex = 7;
		this.lblDBTablesCount.Text = "Total: 0";
		this.lblAllTablesCount.AutoSize = true;
		this.lblAllTablesCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAllTablesCount.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label41 = this.lblAllTablesCount;
		location = new System.Drawing.Point(9, 197);
		label41.Location = location;
		this.lblAllTablesCount.Name = "lblAllTablesCount";
		System.Windows.Forms.Label label42 = this.lblAllTablesCount;
		size = new System.Drawing.Size(55, 15);
		label42.Size = size;
		this.lblAllTablesCount.TabIndex = 6;
		this.lblAllTablesCount.Text = "Total: 0";
		this.lblMissingTables.AutoSize = true;
		this.lblMissingTables.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label43 = this.lblMissingTables;
		location = new System.Drawing.Point(326, 16);
		label43.Location = location;
		this.lblMissingTables.Name = "lblMissingTables";
		System.Windows.Forms.Label label44 = this.lblMissingTables;
		size = new System.Drawing.Size(77, 13);
		label44.Size = size;
		this.lblMissingTables.TabIndex = 5;
		this.lblMissingTables.Text = "Missing Tables";
		this.lblAllTables.AutoSize = true;
		this.lblAllTables.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label45 = this.lblAllTables;
		location = new System.Drawing.Point(7, 15);
		label45.Location = location;
		this.lblAllTables.Name = "lblAllTables";
		System.Windows.Forms.Label label46 = this.lblAllTables;
		size = new System.Drawing.Size(53, 13);
		label46.Size = size;
		this.lblAllTables.TabIndex = 1;
		this.lblAllTables.Text = "All Tables";
		this.lstMissingTables.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox19 = this.lstMissingTables;
		location = new System.Drawing.Point(329, 33);
		listBox19.Location = location;
		this.lstMissingTables.Name = "lstMissingTables";
		this.lstMissingTables.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox20 = this.lstMissingTables;
		size = new System.Drawing.Size(152, 160);
		listBox20.Size = size;
		this.lstMissingTables.TabIndex = 5;
		this.lstAllTables.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox21 = this.lstAllTables;
		location = new System.Drawing.Point(8, 32);
		listBox21.Location = location;
		this.lstAllTables.Name = "lstAllTables";
		this.lstAllTables.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox22 = this.lstAllTables;
		size = new System.Drawing.Size(152, 160);
		listBox22.Size = size;
		this.lstAllTables.TabIndex = 2;
		this.lblTablesInDB.AutoSize = true;
		this.lblTablesInDB.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label47 = this.lblTablesInDB;
		location = new System.Drawing.Point(166, 16);
		label47.Location = location;
		this.lblTablesInDB.Name = "lblTablesInDB";
		System.Windows.Forms.Label label48 = this.lblTablesInDB;
		size = new System.Drawing.Size(65, 13);
		label48.Size = size;
		this.lblTablesInDB.TabIndex = 3;
		this.lblTablesInDB.Text = "In Database";
		this.lstDBTables.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox23 = this.lstDBTables;
		location = new System.Drawing.Point(166, 32);
		listBox23.Location = location;
		this.lstDBTables.Name = "lstDBTables";
		this.lstDBTables.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox24 = this.lstDBTables;
		size = new System.Drawing.Size(152, 160);
		listBox24.Size = size;
		this.lstDBTables.TabIndex = 4;
		this.tabPgDataValidations.Controls.Add(this.btnInsertMissingTableNames);
		this.tabPgDataValidations.Controls.Add(this.btnInsertMissingRCMSKeys);
		this.tabPgDataValidations.Controls.Add(this.btnValidateData);
		this.tabPgDataValidations.Controls.Add(this.grpBoxForms);
		this.tabPgDataValidations.Controls.Add(this.grpBoxRCMSConfig);
		System.Windows.Forms.TabPage tabPage4 = this.tabPgDataValidations;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabPgDataValidations.Name = "tabPgDataValidations";
		System.Windows.Forms.TabPage tabPage5 = this.tabPgDataValidations;
		size = new System.Drawing.Size(1020, 453);
		tabPage5.Size = size;
		this.tabPgDataValidations.TabIndex = 2;
		this.tabPgDataValidations.Text = "Data Validations";
		this.tabPgDataValidations.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnInsertMissingTableNames;
		location = new System.Drawing.Point(857, 427);
		button.Location = location;
		this.btnInsertMissingTableNames.Name = "btnInsertMissingTableNames";
		System.Windows.Forms.Button button2 = this.btnInsertMissingTableNames;
		size = new System.Drawing.Size(154, 23);
		button2.Size = size;
		this.btnInsertMissingTableNames.TabIndex = 5;
		this.btnInsertMissingTableNames.Text = "Insert Missing Forms";
		this.btnInsertMissingTableNames.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnInsertMissingRCMSKeys;
		location = new System.Drawing.Point(697, 427);
		button3.Location = location;
		this.btnInsertMissingRCMSKeys.Name = "btnInsertMissingRCMSKeys";
		System.Windows.Forms.Button button4 = this.btnInsertMissingRCMSKeys;
		size = new System.Drawing.Size(154, 23);
		button4.Size = size;
		this.btnInsertMissingRCMSKeys.TabIndex = 4;
		this.btnInsertMissingRCMSKeys.Text = "Insert Missing RCMS Keys";
		this.btnInsertMissingRCMSKeys.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnValidateData;
		location = new System.Drawing.Point(597, 427);
		button5.Location = location;
		this.btnValidateData.Name = "btnValidateData";
		System.Windows.Forms.Button button6 = this.btnValidateData;
		size = new System.Drawing.Size(94, 23);
		button6.Size = size;
		this.btnValidateData.TabIndex = 3;
		this.btnValidateData.Text = "Validate Data";
		this.btnValidateData.UseVisualStyleBackColor = true;
		this.grpBoxForms.Controls.Add(this.lblMissingFormsCount);
		this.grpBoxForms.Controls.Add(this.lblDBFormsCount);
		this.grpBoxForms.Controls.Add(this.lblAllFormsCount);
		this.grpBoxForms.Controls.Add(this.lblMissingFormNames);
		this.grpBoxForms.Controls.Add(this.lblAllFormNames);
		this.grpBoxForms.Controls.Add(this.lstMissingFormNames);
		this.grpBoxForms.Controls.Add(this.lstAllFormNames);
		this.grpBoxForms.Controls.Add(this.lblDBFormNames);
		this.grpBoxForms.Controls.Add(this.lstDBFormNames);
		System.Windows.Forms.GroupBox groupBox9 = this.grpBoxForms;
		location = new System.Drawing.Point(513, 2);
		groupBox9.Location = location;
		this.grpBoxForms.Name = "grpBoxForms";
		System.Windows.Forms.GroupBox groupBox10 = this.grpBoxForms;
		size = new System.Drawing.Size(498, 419);
		groupBox10.Size = size;
		this.grpBoxForms.TabIndex = 2;
		this.grpBoxForms.TabStop = false;
		this.grpBoxForms.Text = "Forms Validation";
		this.lblMissingFormsCount.AutoSize = true;
		this.lblMissingFormsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMissingFormsCount.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label49 = this.lblMissingFormsCount;
		location = new System.Drawing.Point(327, 397);
		label49.Location = location;
		this.lblMissingFormsCount.Name = "lblMissingFormsCount";
		System.Windows.Forms.Label label50 = this.lblMissingFormsCount;
		size = new System.Drawing.Size(55, 15);
		label50.Size = size;
		this.lblMissingFormsCount.TabIndex = 8;
		this.lblMissingFormsCount.Text = "Total: 0";
		this.lblDBFormsCount.AutoSize = true;
		this.lblDBFormsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDBFormsCount.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label51 = this.lblDBFormsCount;
		location = new System.Drawing.Point(166, 397);
		label51.Location = location;
		this.lblDBFormsCount.Name = "lblDBFormsCount";
		System.Windows.Forms.Label label52 = this.lblDBFormsCount;
		size = new System.Drawing.Size(55, 15);
		label52.Size = size;
		this.lblDBFormsCount.TabIndex = 7;
		this.lblDBFormsCount.Text = "Total: 0";
		this.lblAllFormsCount.AutoSize = true;
		this.lblAllFormsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAllFormsCount.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label53 = this.lblAllFormsCount;
		location = new System.Drawing.Point(9, 397);
		label53.Location = location;
		this.lblAllFormsCount.Name = "lblAllFormsCount";
		System.Windows.Forms.Label label54 = this.lblAllFormsCount;
		size = new System.Drawing.Size(55, 15);
		label54.Size = size;
		this.lblAllFormsCount.TabIndex = 6;
		this.lblAllFormsCount.Text = "Total: 0";
		this.lblMissingFormNames.AutoSize = true;
		this.lblMissingFormNames.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label55 = this.lblMissingFormNames;
		location = new System.Drawing.Point(326, 16);
		label55.Location = location;
		this.lblMissingFormNames.Name = "lblMissingFormNames";
		System.Windows.Forms.Label label56 = this.lblMissingFormNames;
		size = new System.Drawing.Size(104, 13);
		label56.Size = size;
		this.lblMissingFormNames.TabIndex = 5;
		this.lblMissingFormNames.Text = "Missing Form Names";
		this.lblAllFormNames.AutoSize = true;
		this.lblAllFormNames.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label57 = this.lblAllFormNames;
		location = new System.Drawing.Point(7, 15);
		label57.Location = location;
		this.lblAllFormNames.Name = "lblAllFormNames";
		System.Windows.Forms.Label label58 = this.lblAllFormNames;
		size = new System.Drawing.Size(49, 13);
		label58.Size = size;
		this.lblAllFormNames.TabIndex = 1;
		this.lblAllFormNames.Text = "All Forms";
		this.lstMissingFormNames.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox25 = this.lstMissingFormNames;
		location = new System.Drawing.Point(329, 33);
		listBox25.Location = location;
		this.lstMissingFormNames.Name = "lstMissingFormNames";
		this.lstMissingFormNames.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox26 = this.lstMissingFormNames;
		size = new System.Drawing.Size(152, 355);
		listBox26.Size = size;
		this.lstMissingFormNames.TabIndex = 5;
		this.lstAllFormNames.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox27 = this.lstAllFormNames;
		location = new System.Drawing.Point(8, 32);
		listBox27.Location = location;
		this.lstAllFormNames.Name = "lstAllFormNames";
		this.lstAllFormNames.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox28 = this.lstAllFormNames;
		size = new System.Drawing.Size(152, 355);
		listBox28.Size = size;
		this.lstAllFormNames.TabIndex = 2;
		this.lblDBFormNames.AutoSize = true;
		this.lblDBFormNames.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label59 = this.lblDBFormNames;
		location = new System.Drawing.Point(166, 16);
		label59.Location = location;
		this.lblDBFormNames.Name = "lblDBFormNames";
		System.Windows.Forms.Label label60 = this.lblDBFormNames;
		size = new System.Drawing.Size(96, 13);
		label60.Size = size;
		this.lblDBFormNames.TabIndex = 3;
		this.lblDBFormNames.Text = "Forms In Database";
		this.lstDBFormNames.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox29 = this.lstDBFormNames;
		location = new System.Drawing.Point(166, 32);
		listBox29.Location = location;
		this.lstDBFormNames.Name = "lstDBFormNames";
		this.lstDBFormNames.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox30 = this.lstDBFormNames;
		size = new System.Drawing.Size(152, 355);
		listBox30.Size = size;
		this.lstDBFormNames.TabIndex = 4;
		this.grpBoxRCMSConfig.Controls.Add(this.lblRCMSConfigMissingValuesCount);
		this.grpBoxRCMSConfig.Controls.Add(this.lblRCMSConfigDBValuesCount);
		this.grpBoxRCMSConfig.Controls.Add(this.lblRCMSConfigAllValuesCount);
		this.grpBoxRCMSConfig.Controls.Add(this.lblRCMSConfigMissingValues);
		this.grpBoxRCMSConfig.Controls.Add(this.lblRCMSConfigAllValues);
		this.grpBoxRCMSConfig.Controls.Add(this.lstRCMSConfigMissingValues);
		this.grpBoxRCMSConfig.Controls.Add(this.lstRCMSConfigAllValues);
		this.grpBoxRCMSConfig.Controls.Add(this.lblRCMSConfigDBValues);
		this.grpBoxRCMSConfig.Controls.Add(this.lstRCMSConfigDBValues);
		System.Windows.Forms.GroupBox groupBox11 = this.grpBoxRCMSConfig;
		location = new System.Drawing.Point(8, 3);
		groupBox11.Location = location;
		this.grpBoxRCMSConfig.Name = "grpBoxRCMSConfig";
		System.Windows.Forms.GroupBox groupBox12 = this.grpBoxRCMSConfig;
		size = new System.Drawing.Size(498, 418);
		groupBox12.Size = size;
		this.grpBoxRCMSConfig.TabIndex = 1;
		this.grpBoxRCMSConfig.TabStop = false;
		this.grpBoxRCMSConfig.Text = "RCMS Configuration";
		this.lblRCMSConfigMissingValuesCount.AutoSize = true;
		this.lblRCMSConfigMissingValuesCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblRCMSConfigMissingValuesCount.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label61 = this.lblRCMSConfigMissingValuesCount;
		location = new System.Drawing.Point(327, 397);
		label61.Location = location;
		this.lblRCMSConfigMissingValuesCount.Name = "lblRCMSConfigMissingValuesCount";
		System.Windows.Forms.Label label62 = this.lblRCMSConfigMissingValuesCount;
		size = new System.Drawing.Size(55, 15);
		label62.Size = size;
		this.lblRCMSConfigMissingValuesCount.TabIndex = 8;
		this.lblRCMSConfigMissingValuesCount.Text = "Total: 0";
		this.lblRCMSConfigDBValuesCount.AutoSize = true;
		this.lblRCMSConfigDBValuesCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblRCMSConfigDBValuesCount.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label63 = this.lblRCMSConfigDBValuesCount;
		location = new System.Drawing.Point(166, 397);
		label63.Location = location;
		this.lblRCMSConfigDBValuesCount.Name = "lblRCMSConfigDBValuesCount";
		System.Windows.Forms.Label label64 = this.lblRCMSConfigDBValuesCount;
		size = new System.Drawing.Size(55, 15);
		label64.Size = size;
		this.lblRCMSConfigDBValuesCount.TabIndex = 7;
		this.lblRCMSConfigDBValuesCount.Text = "Total: 0";
		this.lblRCMSConfigAllValuesCount.AutoSize = true;
		this.lblRCMSConfigAllValuesCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblRCMSConfigAllValuesCount.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label65 = this.lblRCMSConfigAllValuesCount;
		location = new System.Drawing.Point(9, 397);
		label65.Location = location;
		this.lblRCMSConfigAllValuesCount.Name = "lblRCMSConfigAllValuesCount";
		System.Windows.Forms.Label label66 = this.lblRCMSConfigAllValuesCount;
		size = new System.Drawing.Size(55, 15);
		label66.Size = size;
		this.lblRCMSConfigAllValuesCount.TabIndex = 6;
		this.lblRCMSConfigAllValuesCount.Text = "Total: 0";
		this.lblRCMSConfigMissingValues.AutoSize = true;
		this.lblRCMSConfigMissingValues.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label67 = this.lblRCMSConfigMissingValues;
		location = new System.Drawing.Point(326, 16);
		label67.Location = location;
		this.lblRCMSConfigMissingValues.Name = "lblRCMSConfigMissingValues";
		System.Windows.Forms.Label label68 = this.lblRCMSConfigMissingValues;
		size = new System.Drawing.Size(77, 13);
		label68.Size = size;
		this.lblRCMSConfigMissingValues.TabIndex = 5;
		this.lblRCMSConfigMissingValues.Text = "Missing Values";
		this.lblRCMSConfigAllValues.AutoSize = true;
		this.lblRCMSConfigAllValues.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label69 = this.lblRCMSConfigAllValues;
		location = new System.Drawing.Point(7, 15);
		label69.Location = location;
		this.lblRCMSConfigAllValues.Name = "lblRCMSConfigAllValues";
		System.Windows.Forms.Label label70 = this.lblRCMSConfigAllValues;
		size = new System.Drawing.Size(53, 13);
		label70.Size = size;
		this.lblRCMSConfigAllValues.TabIndex = 1;
		this.lblRCMSConfigAllValues.Text = "All Values";
		this.lstRCMSConfigMissingValues.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox31 = this.lstRCMSConfigMissingValues;
		location = new System.Drawing.Point(329, 33);
		listBox31.Location = location;
		this.lstRCMSConfigMissingValues.Name = "lstRCMSConfigMissingValues";
		this.lstRCMSConfigMissingValues.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox32 = this.lstRCMSConfigMissingValues;
		size = new System.Drawing.Size(152, 355);
		listBox32.Size = size;
		this.lstRCMSConfigMissingValues.TabIndex = 5;
		this.lstRCMSConfigAllValues.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox33 = this.lstRCMSConfigAllValues;
		location = new System.Drawing.Point(8, 32);
		listBox33.Location = location;
		this.lstRCMSConfigAllValues.Name = "lstRCMSConfigAllValues";
		this.lstRCMSConfigAllValues.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox34 = this.lstRCMSConfigAllValues;
		size = new System.Drawing.Size(152, 355);
		listBox34.Size = size;
		this.lstRCMSConfigAllValues.TabIndex = 2;
		this.lblRCMSConfigDBValues.AutoSize = true;
		this.lblRCMSConfigDBValues.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label71 = this.lblRCMSConfigDBValues;
		location = new System.Drawing.Point(166, 16);
		label71.Location = location;
		this.lblRCMSConfigDBValues.Name = "lblRCMSConfigDBValues";
		System.Windows.Forms.Label label72 = this.lblRCMSConfigDBValues;
		size = new System.Drawing.Size(65, 13);
		label72.Size = size;
		this.lblRCMSConfigDBValues.TabIndex = 3;
		this.lblRCMSConfigDBValues.Text = "In Database";
		this.lstRCMSConfigDBValues.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox35 = this.lstRCMSConfigDBValues;
		location = new System.Drawing.Point(166, 32);
		listBox35.Location = location;
		this.lstRCMSConfigDBValues.Name = "lstRCMSConfigDBValues";
		this.lstRCMSConfigDBValues.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox36 = this.lstRCMSConfigDBValues;
		size = new System.Drawing.Size(152, 355);
		listBox36.Size = size;
		this.lstRCMSConfigDBValues.TabIndex = 4;
		this.statusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripStatusLabel1 });
		System.Windows.Forms.StatusStrip statusStrip = this.statusBar;
		location = new System.Drawing.Point(0, 705);
		statusStrip.Location = location;
		this.statusBar.Name = "statusBar";
		System.Windows.Forms.StatusStrip statusStrip2 = this.statusBar;
		size = new System.Drawing.Size(1028, 22);
		statusStrip2.Size = size;
		this.statusBar.TabIndex = 3;
		this.statusBar.Text = "StatusStrip1";
		this.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1";
		System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel = this.ToolStripStatusLabel1;
		size = new System.Drawing.Size(111, 17);
		toolStripStatusLabel.Size = size;
		this.ToolStripStatusLabel1.Text = "ToolStripStatusLabel1";
		this.btnFindMissingObjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnFindMissingObjects.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Button button7 = this.btnFindMissingObjects;
		location = new System.Drawing.Point(877, 46);
		button7.Location = location;
		this.btnFindMissingObjects.Name = "btnFindMissingObjects";
		System.Windows.Forms.Button button8 = this.btnFindMissingObjects;
		size = new System.Drawing.Size(137, 24);
		button8.Size = size;
		this.btnFindMissingObjects.TabIndex = 12;
		this.btnFindMissingObjects.Text = "Find Missing Objects";
		this.btnFindMissingObjects.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnGetData;
		location = new System.Drawing.Point(755, 69);
		button9.Location = location;
		this.btnGetData.Name = "btnGetData";
		System.Windows.Forms.Button button10 = this.btnGetData;
		size = new System.Drawing.Size(122, 23);
		button10.Size = size;
		this.btnGetData.TabIndex = 11;
		this.btnGetData.Text = "Get Database Objects";
		this.btnGetData.UseVisualStyleBackColor = true;
		this.btnGetData.Visible = false;
		this.pnlHeader.BackColor = System.Drawing.Color.White;
		this.pnlHeader.Controls.Add(this.btnFindMissingObjects);
		this.pnlHeader.Controls.Add(this.lblDescription);
		this.pnlHeader.Controls.Add(this.lblTitle);
		this.pnlHeader.Controls.Add(this.pbDBBackup);
		System.Windows.Forms.Panel panel = this.pnlHeader;
		location = new System.Drawing.Point(-1, -3);
		panel.Location = location;
		this.pnlHeader.Name = "pnlHeader";
		System.Windows.Forms.Panel panel2 = this.pnlHeader;
		size = new System.Drawing.Size(1028, 69);
		panel2.Size = size;
		this.pnlHeader.TabIndex = 13;
		this.lblDescription.AutoSize = true;
		System.Windows.Forms.Label label73 = this.lblDescription;
		location = new System.Drawing.Point(90, 26);
		label73.Location = location;
		this.lblDescription.Name = "lblDescription";
		System.Windows.Forms.Label label74 = this.lblDescription;
		size = new System.Drawing.Size(164, 13);
		label74.Size = size;
		this.lblDescription.TabIndex = 2;
		this.lblDescription.Text = "Utility updated till Candela 6.0.6.3";
		this.lblTitle.AutoSize = true;
		this.lblTitle.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label75 = this.lblTitle;
		location = new System.Drawing.Point(88, 9);
		label75.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label76 = this.lblTitle;
		size = new System.Drawing.Size(206, 16);
		label76.Size = size;
		this.lblTitle.TabIndex = 1;
		this.lblTitle.Text = "Candela Schema Validation";
		this.pbDBBackup.Image = (System.Drawing.Image)resources.GetObject("pbDBBackup.Image");
		System.Windows.Forms.PictureBox pictureBox = this.pbDBBackup;
		location = new System.Drawing.Point(12, 12);
		pictureBox.Location = location;
		this.pbDBBackup.Name = "pbDBBackup";
		System.Windows.Forms.PictureBox pictureBox2 = this.pbDBBackup;
		size = new System.Drawing.Size(49, 50);
		pictureBox2.Size = size;
		this.pbDBBackup.TabIndex = 0;
		this.pbDBBackup.TabStop = false;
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
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(0, 554);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel4.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 14;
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 727);
		this.ClientSize = size;
		this.Controls.Add(this.pnlHeader);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.btnGetData);
		this.Controls.Add(this.statusBar);
		this.Controls.Add(this.tabMain);
		this.KeyPreview = true;
		this.Name = "frmValidations";
		this.Text = "Validate Candela";
		this.tabMain.ResumeLayout(false);
		this.tabPgDatabaseValidations.ResumeLayout(false);
		this.grpBoxFunctions.ResumeLayout(false);
		this.grpBoxFunctions.PerformLayout();
		this.grpBoxSP.ResumeLayout(false);
		this.grpBoxSP.PerformLayout();
		this.grpBoxViews.ResumeLayout(false);
		this.grpBoxViews.PerformLayout();
		this.grpBoxTables.ResumeLayout(false);
		this.grpBoxTables.PerformLayout();
		this.tabPgDataValidations.ResumeLayout(false);
		this.grpBoxForms.ResumeLayout(false);
		this.grpBoxForms.PerformLayout();
		this.grpBoxRCMSConfig.ResumeLayout(false);
		this.grpBoxRCMSConfig.PerformLayout();
		this.statusBar.ResumeLayout(false);
		this.statusBar.PerformLayout();
		this.pnlHeader.ResumeLayout(false);
		this.pnlHeader.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pbDBBackup).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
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
		try
		{
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
		try
		{
			ValidationsDAL validationsDAL = new ValidationsDAL();
			DataTable databaseObjects = validationsDAL.GetDatabaseObjects("Tables");
			lstDBTables.DataSource = databaseObjects;
			lstDBTables.DisplayMember = "name";
			lstDBTables.ValueMember = "name";
			lblDBTablesCount.Text = "Total: " + Conversions.ToString(lstDBTables.Items.Count);
			DataTable databaseObjects2 = validationsDAL.GetDatabaseObjects("Views");
			lstDBViews.DataSource = databaseObjects2;
			lstDBViews.DisplayMember = "name";
			lstDBViews.ValueMember = "name";
			lblDBViewsCount.Text = "Total: " + Conversions.ToString(lstDBViews.Items.Count);
			DataTable databaseObjects3 = validationsDAL.GetDatabaseObjects("Stored Procdures");
			lstDBSPs.DataSource = databaseObjects3;
			lstDBSPs.DisplayMember = "name";
			lstDBSPs.ValueMember = "name";
			lblDBSPsCount.Text = "Total: " + Conversions.ToString(lstDBSPs.Items.Count);
			DataTable databaseObjects4 = validationsDAL.GetDatabaseObjects("Functions");
			lstDBFunctions.DataSource = databaseObjects4;
			lstDBFunctions.DisplayMember = "name";
			lstDBFunctions.ValueMember = "name";
			lblDBFunctionsCount.Text = "Total: " + Conversions.ToString(lstDBFunctions.Items.Count);
			DataTable dataSource = (DataTable)validationsDAL.GetRCMSKeysFromDB();
			lstRCMSConfigDBValues.DataSource = dataSource;
			lstRCMSConfigDBValues.DisplayMember = "Config";
			lstRCMSConfigDBValues.ValueMember = "config_no";
			lblRCMSConfigDBValuesCount.Text = "Total: " + Conversions.ToString(lstRCMSConfigDBValues.Items.Count);
			DataTable dataSource2 = (DataTable)validationsDAL.GetFormNamesFromDB();
			lstDBFormNames.DataSource = dataSource2;
			lstDBFormNames.DisplayMember = "form_Name";
			lstDBFormNames.ValueMember = "form_Name";
			lblDBFormsCount.Text = "Total: " + Conversions.ToString(lstDBFormNames.Items.Count);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Candela Validation Utility", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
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
		return result;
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

	private void frmValidations_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmValidations_Load(object sender, EventArgs e)
	{
		try
		{
			GetDefaultObjects();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			GetAllRecords();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Candela Validation Utility", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	public void GetDefaultObjects()
	{
		checked
		{
			try
			{
				string[] array = File.ReadAllLines(Application.StartupPath + "\\CandelaObjects\\tables.txt");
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
					lstAllTables.Items.Add(array[num2]);
					num2++;
				}
				lblAllTablesCount.Text = "Total: " + Conversions.ToString(lstAllTables.Items.Count);
				string[] array2 = File.ReadAllLines(Application.StartupPath + "\\CandelaObjects\\views.txt");
				int num5 = array2.Length - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					lstAllViews.Items.Add(array2[num6]);
					num6++;
				}
				lblAllViewsCount.Text = "Total: " + Conversions.ToString(lstAllViews.Items.Count);
				string[] array3 = File.ReadAllLines(Application.StartupPath + "\\CandelaObjects\\procedures.txt");
				int num8 = array3.Length - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					int num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					lstAllSPs.Items.Add(array3[num9]);
					num9++;
				}
				lblAllSPsCount.Text = "Total: " + Conversions.ToString(lstAllSPs.Items.Count);
				string[] array4 = File.ReadAllLines(Application.StartupPath + "\\CandelaObjects\\functions.txt");
				int num11 = array4.Length - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					int num4 = num11;
					if (num13 > num4)
					{
						break;
					}
					lstAllFunctions.Items.Add(array4[num12]);
					num12++;
				}
				lblAllFunctionsCount.Text = "Total: " + Conversions.ToString(lstAllFunctions.Items.Count);
				DataTable dataTable = new DataTable("RCMSKeys");
				dataTable.Columns.Add(new DataColumn("no"));
				dataTable.Columns.Add(new DataColumn("name"));
				dataTable.Columns.Add(new DataColumn("value"));
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(Application.StartupPath + "\\CandelaObjects\\RCMSKeys.xml");
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/RCMSKeys/keys/key");
				foreach (XmlNode item in xmlNodeList)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["no"] = item.Attributes["no"].Value;
					dataRow["name"] = "[" + item.Attributes["no"].Value + "] " + item.Attributes["name"].Value;
					dataRow["value"] = item.Attributes["value"].Value;
					dataTable.Rows.Add(dataRow);
				}
				lstRCMSConfigAllValues.DisplayMember = "name";
				lstRCMSConfigAllValues.ValueMember = "no";
				lstRCMSConfigAllValues.DataSource = dataTable;
				lblRCMSConfigAllValuesCount.Text = "Total: " + Conversions.ToString(lstRCMSConfigAllValues.Items.Count);
				DataTable dataTable2 = new DataTable();
				dataTable2.Columns.Add(new DataColumn("formName"));
				dataTable2.Columns.Add(new DataColumn("formCaption"));
				dataTable2.Columns.Add(new DataColumn("formCategory"));
				dataTable2.Columns.Add(new DataColumn("IsInUse"));
				dataTable2.Columns.Add(new DataColumn("SortOrder"));
				dataTable2.Columns.Add(new DataColumn("formNameNew"));
				xmlDocument = new XmlDocument();
				xmlDocument.Load(Application.StartupPath + "\\CandelaObjects\\SecurityForms.xml");
				xmlNodeList = xmlDocument.SelectNodes("/SecurityForms/forms/form");
				foreach (XmlNode item2 in xmlNodeList)
				{
					DataRow dataRow2 = dataTable2.NewRow();
					dataRow2["formName"] = item2.Attributes["formName"].Value;
					dataRow2["formCaption"] = item2.Attributes["formCaption"].Value;
					dataRow2["formCategory"] = item2.Attributes["formCategory"].Value;
					dataRow2["IsInUse"] = item2.Attributes["formCategory"].Value;
					dataRow2["SortOrder"] = item2.Attributes["formCategory"].Value;
					dataRow2["formNameNew"] = item2.Attributes["formNameNew"].Value;
					dataTable2.Rows.Add(dataRow2);
				}
				lstAllFormNames.DisplayMember = "formName";
				lstAllFormNames.ValueMember = "formName";
				lstAllFormNames.DataSource = dataTable2;
				lblAllFormsCount.Text = "Total: " + Conversions.ToString(lstAllFormNames.Items.Count);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Candela Validation Utility", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnGetData_Click(object sender, EventArgs e)
	{
	}

	private void btnConnect_Click(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Candela Validation Utility", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void btnFindMissingObjects_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				lstMissingTables.Items.Clear();
				lstMissingViews.Items.Clear();
				lstMissingSPs.Items.Clear();
				lstMissingFunctions.Items.Clear();
				ModUtlGlobalFunctions.ShowProgressBar("Comparing tables...");
				Application.DoEvents();
				int num = lstAllTables.Items.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					lstAllTables.SelectedIndex = num2;
					if (lstDBTables.FindStringExact(lstAllTables.Items[num2].ToString()) < 0)
					{
						lstMissingTables.Items.Add(lstAllTables.Items[num2].ToString());
					}
					num2++;
				}
				lblMissingTablesCount.Text = "Total: " + Conversions.ToString(lstMissingTables.Items.Count);
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowProgressBar("Comparing views...");
				Application.DoEvents();
				int num5 = lstAllViews.Items.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					lstAllViews.SelectedIndex = num6;
					if (lstDBViews.FindStringExact(lstAllViews.Items[num6].ToString()) < 0)
					{
						lstMissingViews.Items.Add(lstAllViews.Items[num6].ToString());
					}
					num6++;
				}
				lblMissingViewsCount.Text = "Total: " + Conversions.ToString(lstMissingViews.Items.Count);
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowProgressBar("Comparing stored procedures...");
				Application.DoEvents();
				int num8 = lstAllSPs.Items.Count - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					int num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					lstAllSPs.SelectedIndex = num9;
					if (lstDBSPs.FindStringExact(lstAllSPs.Items[num9].ToString()) < 0)
					{
						lstMissingSPs.Items.Add(lstAllSPs.Items[num9].ToString());
					}
					num9++;
				}
				lblMissingSPsCount.Text = "Total: " + Conversions.ToString(lstMissingSPs.Items.Count);
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowProgressBar("Comparing functions...");
				Application.DoEvents();
				int num11 = lstAllFunctions.Items.Count - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					int num4 = num11;
					if (num13 > num4)
					{
						break;
					}
					lstAllFunctions.SelectedIndex = num12;
					if (lstDBFunctions.FindStringExact(lstAllFunctions.Items[num12].ToString()) < 0)
					{
						lstMissingFunctions.Items.Add(lstAllFunctions.Items[num12].ToString());
					}
					num12++;
				}
				lblMissingFunctionsCount.Text = "Total: " + Conversions.ToString(lstMissingFunctions.Items.Count);
				ModUtlGlobalFunctions.EndProgressBar();
				ToolStripStatusLabel1.Text = "Comparison completed successfully";
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Candela Validation Utility", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnValidateData_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (!btnInsertMissingRCMSKeys.Enabled & !btnInsertMissingTableNames.Enabled)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Missing elements are already inserted successfully");
					return;
				}
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add(new DataColumn("config_no"));
				dataTable.Columns.Add(new DataColumn("config_name"));
				ModUtlGlobalFunctions.ShowProgressBar("Comparing RCMS Keys...");
				Application.DoEvents();
				int num = lstRCMSConfigAllValues.Items.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					lstRCMSConfigAllValues.SelectedIndex = num2;
					if (lstRCMSConfigDBValues.FindStringExact(lstRCMSConfigAllValues.Text) < 0)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["config_no"] = RuntimeHelpers.GetObjectValue(lstRCMSConfigAllValues.SelectedValue);
						dataRow["config_name"] = lstRCMSConfigAllValues.Text;
						dataTable.Rows.Add(dataRow);
					}
					num2++;
				}
				lstRCMSConfigMissingValues.DisplayMember = "config_name";
				lstRCMSConfigMissingValues.ValueMember = "config_no";
				lstRCMSConfigMissingValues.DataSource = dataTable;
				lblRCMSConfigMissingValuesCount.Text = "Total: " + Conversions.ToString(lstRCMSConfigMissingValues.Items.Count);
				DataTable dataTable2 = new DataTable();
				dataTable2.Columns.Add(new DataColumn("form_name"));
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowProgressBar("Comparing forms...");
				Application.DoEvents();
				int num5 = lstAllFormNames.Items.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					lstAllFormNames.SelectedIndex = num6;
					if (lstDBFormNames.FindStringExact(lstAllFormNames.Text) < 0)
					{
						DataRow dataRow2 = dataTable2.NewRow();
						dataRow2["form_name"] = lstAllFormNames.Text;
						dataTable2.Rows.Add(dataRow2);
					}
					num6++;
				}
				lstMissingFormNames.DisplayMember = "form_name";
				lstMissingFormNames.ValueMember = "form_name";
				lstMissingFormNames.DataSource = dataTable2;
				lblMissingFormsCount.Text = "Total: " + Conversions.ToString(lstMissingFormNames.Items.Count);
				ModUtlGlobalFunctions.EndProgressBar();
				ToolStripStatusLabel1.Text = "Comparison completed successfully";
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Candela Validation Utility", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
	}

	private void btnInsertMissingRCMSKeys_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(Application.StartupPath + "\\CandelaObjects\\RCMSKeys.xml");
				string[] array = new string[lstRCMSConfigMissingValues.Items.Count - 1 + 1];
				ValidationsDAL validationsDAL = new ValidationsDAL();
				ModUtlGlobalFunctions.ShowProgressBar("Inserting Missing RCMS Keys...");
				int num = lstRCMSConfigMissingValues.Items.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					lstRCMSConfigMissingValues.SelectedIndex = num2;
					XmlNode xmlNode = xmlDocument.SelectSingleNode(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("//RCMSKeys/keys/key[@no='", lstRCMSConfigMissingValues.SelectedValue), "']")));
					if (xmlNode != null)
					{
						validationsDAL.InsertRCMSKeys(xmlNode.Attributes["no"].Value, xmlNode.Attributes["name"].Value, xmlNode.Attributes["value"].Value);
					}
					num2++;
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgMissingRCMSKeySuccess"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Candela Validation Utility", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
				lstRCMSConfigMissingValues.Enabled = false;
				lstRCMSConfigMissingValues.DataSource = null;
				btnInsertMissingRCMSKeys.Enabled = false;
			}
		}
	}

	private void btnInsertMissingTableNames_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(Application.StartupPath + "\\CandelaObjects\\SecurityForms.xml");
				ValidationsDAL validationsDAL = new ValidationsDAL();
				XmlDocument xmlDocument2 = new XmlDocument();
				xmlDocument2.Load(Application.StartupPath + "\\CandelaObjects\\SecurityFormControls.xml");
				int num = lstMissingFormNames.Items.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					lstMissingFormNames.SelectedIndex = num2;
					XmlNode xmlNode = xmlDocument.SelectSingleNode(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("//SecurityForms/forms/form[@formName='", lstMissingFormNames.SelectedValue), "']")));
					if (xmlNode != null)
					{
						XmlNodeList formControls = xmlDocument2.SelectNodes(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("//formControls/Controls/formControl[@FormName='", lstMissingFormNames.SelectedValue), "']")));
						validationsDAL.InsertSecurityForms(xmlNode.Attributes["formName"].Value, xmlNode.Attributes["formCaption"].Value, xmlNode.Attributes["formCategory"].Value, xmlNode.Attributes["IsInUse"].Value, xmlNode.Attributes["SortOrder"].Value, xmlNode.Attributes["formNameNew"].Value, formControls);
					}
					num2++;
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgMissingFormsSuccess"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Candela Validation Utility", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
				lstMissingFormNames.Enabled = false;
				lstMissingFormNames.DataSource = null;
				btnInsertMissingTableNames.Enabled = false;
			}
		}
	}

	private void tabMain_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			if (e.TabPageIndex == 0)
			{
				btnFindMissingObjects.Visible = true;
			}
			else if (e.TabPageIndex == 1)
			{
				btnFindMissingObjects.Visible = false;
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
