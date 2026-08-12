using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class FrmGroupRights : Form, IGeneral
{
	private enum EnumGrid
	{
		ControlID,
		FormCategory,
		FormLabel,
		ControlCaption,
		IsSelected,
		RightsDirection
	}

	private enum EnumGrdReport
	{
		rptformid,
		rptFormCategory,
		rptFormLabel,
		rptview,
		rptprint,
		rptsave,
		rptdelete,
		rptupdate,
		rptexportCSv
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabGroupRights")]
	private TabControl _TabGroupRights;

	[AccessedThroughProperty("TabPgGroupRights")]
	private TabPage _TabPgGroupRights;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cboFormGroups")]
	private ComboBox _cboFormGroups;

	[AccessedThroughProperty("lblFormGroups")]
	private Label _lblFormGroups;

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

	[AccessedThroughProperty("lstFormCategories")]
	private uiListControl _lstFormCategories;

	[AccessedThroughProperty("btnExpnd1stLevel")]
	private Button _btnExpnd1stLevel;

	[AccessedThroughProperty("btnExpnd2ndLevel")]
	private Button _btnExpnd2ndLevel;

	[AccessedThroughProperty("chkExportAll")]
	private CheckBox _chkExportAll;

	[AccessedThroughProperty("chkPrintAll")]
	private CheckBox _chkPrintAll;

	[AccessedThroughProperty("chkViewAll")]
	private CheckBox _chkViewAll;

	[AccessedThroughProperty("chkDeleteAll")]
	private CheckBox _chkDeleteAll;

	[AccessedThroughProperty("chkUpdateAll")]
	private CheckBox _chkUpdateAll;

	[AccessedThroughProperty("chkSaveAll")]
	private CheckBox _chkSaveAll;

	[AccessedThroughProperty("chkOther")]
	private CheckBox _chkOther;

	[AccessedThroughProperty("tabpgResult")]
	private TabPage _tabpgResult;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("chkallrights")]
	private CheckBox _chkallrights;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("grdReport")]
	private GridEX _grdReport;

	[AccessedThroughProperty("chkwithoutrights")]
	private CheckBox _chkwithoutrights;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("btnDeleteGroupRights")]
	private Button _btnDeleteGroupRights;

	private NameValueCollection mobjControlList;

	private List<SecurityGroupRights> mobjModel;

	private int intPkId;

	private int int1stLvl;

	private int int2ndLvl;

	private int groupnumber;

	private int i;

	private int colcount;

	private bool chkOtherCallFromResetMethod;

	internal virtual TabControl TabGroupRights
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabGroupRights;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabGroupRights_SelectedIndexChanged;
			if (_TabGroupRights != null)
			{
				_TabGroupRights.SelectedIndexChanged -= value2;
			}
			_TabGroupRights = value;
			if (_TabGroupRights != null)
			{
				_TabGroupRights.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgGroupRights
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgGroupRights;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgGroupRights = value;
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

	internal virtual ComboBox cboFormGroups
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboFormGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboFormGroups_SelectedIndexChanged;
			if (_cboFormGroups != null)
			{
				_cboFormGroups.SelectedIndexChanged -= value2;
			}
			_cboFormGroups = value;
			if (_cboFormGroups != null)
			{
				_cboFormGroups.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblFormGroups
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFormGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFormGroups = value;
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

	internal virtual uiListControl lstFormCategories
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstFormCategories;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstFormCategories_SelectedIndexChaned;
			if (_lstFormCategories != null)
			{
				_lstFormCategories.SelectedIndexChaned -= obj;
			}
			_lstFormCategories = value;
			if (_lstFormCategories != null)
			{
				_lstFormCategories.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual Button btnExpnd1stLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExpnd1stLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnExpnd1stLevel != null)
			{
				_btnExpnd1stLevel.Click -= value2;
			}
			_btnExpnd1stLevel = value;
			if (_btnExpnd1stLevel != null)
			{
				_btnExpnd1stLevel.Click += value2;
			}
		}
	}

	internal virtual Button btnExpnd2ndLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExpnd2ndLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnExpnd2ndLevel != null)
			{
				_btnExpnd2ndLevel.Click -= value2;
			}
			_btnExpnd2ndLevel = value;
			if (_btnExpnd2ndLevel != null)
			{
				_btnExpnd2ndLevel.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkExportAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkExportAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSaveAll_CheckedChanged;
			if (_chkExportAll != null)
			{
				_chkExportAll.CheckedChanged -= value2;
			}
			_chkExportAll = value;
			if (_chkExportAll != null)
			{
				_chkExportAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkPrintAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSaveAll_CheckedChanged;
			if (_chkPrintAll != null)
			{
				_chkPrintAll.CheckedChanged -= value2;
			}
			_chkPrintAll = value;
			if (_chkPrintAll != null)
			{
				_chkPrintAll.CheckedChanged += value2;
			}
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
			EventHandler value2 = chkSaveAll_CheckedChanged;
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

	internal virtual CheckBox chkDeleteAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDeleteAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSaveAll_CheckedChanged;
			if (_chkDeleteAll != null)
			{
				_chkDeleteAll.CheckedChanged -= value2;
			}
			_chkDeleteAll = value;
			if (_chkDeleteAll != null)
			{
				_chkDeleteAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkUpdateAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkUpdateAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSaveAll_CheckedChanged;
			if (_chkUpdateAll != null)
			{
				_chkUpdateAll.CheckedChanged -= value2;
			}
			_chkUpdateAll = value;
			if (_chkUpdateAll != null)
			{
				_chkUpdateAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkSaveAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSaveAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSaveAll_CheckedChanged;
			if (_chkSaveAll != null)
			{
				_chkSaveAll.CheckedChanged -= value2;
			}
			_chkSaveAll = value;
			if (_chkSaveAll != null)
			{
				_chkSaveAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkOther
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOther;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSaveAll_CheckedChanged;
			if (_chkOther != null)
			{
				_chkOther.CheckedChanged -= value2;
			}
			_chkOther = value;
			if (_chkOther != null)
			{
				_chkOther.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabPage tabpgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgResult = value;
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

	internal virtual CheckBox chkallrights
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkallrights;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkallrights_CheckedChanged;
			if (_chkallrights != null)
			{
				_chkallrights.CheckedChanged -= value2;
			}
			_chkallrights = value;
			if (_chkallrights != null)
			{
				_chkallrights.CheckedChanged += value2;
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

	internal virtual GridEX grdReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdReport = value;
		}
	}

	internal virtual CheckBox chkwithoutrights
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkwithoutrights;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkallrights_CheckedChanged;
			if (_chkwithoutrights != null)
			{
				_chkwithoutrights.CheckedChanged -= value2;
			}
			_chkwithoutrights = value;
			if (_chkwithoutrights != null)
			{
				_chkwithoutrights.CheckedChanged += value2;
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

	internal virtual Button btnDeleteGroupRights
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeleteGroupRights;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeleteGroupRights_Click;
			if (_btnDeleteGroupRights != null)
			{
				_btnDeleteGroupRights.Click -= value2;
			}
			_btnDeleteGroupRights = value;
			if (_btnDeleteGroupRights != null)
			{
				_btnDeleteGroupRights.Click += value2;
			}
		}
	}

	public FrmGroupRights()
	{
		base.Activated += frmDefArea_Activated;
		base.Resize += frmDefArea_Resize;
		base.KeyDown += frmDefArea_KeyDown;
		base.Load += frmGroupRights_Load;
		base.FormClosed += FrmGroupRights_FormClosed;
		__ENCAddToList(this);
		int1stLvl = 0;
		int2ndLvl = 0;
		groupnumber = 0;
		i = 0;
		colcount = 0;
		chkOtherCallFromResetMethod = false;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.FrmGroupRights));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		this.TabGroupRights = new System.Windows.Forms.TabControl();
		this.TabPgGroupRights = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.btnDeleteGroupRights = new System.Windows.Forms.Button();
		this.chkwithoutrights = new System.Windows.Forms.CheckBox();
		this.chkallrights = new System.Windows.Forms.CheckBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.chkOther = new System.Windows.Forms.CheckBox();
		this.chkExportAll = new System.Windows.Forms.CheckBox();
		this.chkPrintAll = new System.Windows.Forms.CheckBox();
		this.chkViewAll = new System.Windows.Forms.CheckBox();
		this.chkDeleteAll = new System.Windows.Forms.CheckBox();
		this.chkUpdateAll = new System.Windows.Forms.CheckBox();
		this.chkSaveAll = new System.Windows.Forms.CheckBox();
		this.btnExpnd1stLevel = new System.Windows.Forms.Button();
		this.btnExpnd2ndLevel = new System.Windows.Forms.Button();
		this.lstFormCategories = new Candela.uiListControl();
		this.cboFormGroups = new System.Windows.Forms.ComboBox();
		this.lblFormGroups = new System.Windows.Forms.Label();
		this.tabpgResult = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdReport = new Janus.Windows.GridEX.GridEX();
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
		this.TabGroupRights.SuspendLayout();
		this.TabPgGroupRights.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.tabpgResult.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdReport).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabGroupRights.Controls.Add(this.TabPgGroupRights);
		this.TabGroupRights.Controls.Add(this.tabpgResult);
		System.Windows.Forms.TabControl tabGroupRights = this.TabGroupRights;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabGroupRights.Location = location;
		System.Windows.Forms.TabControl tabGroupRights2 = this.TabGroupRights;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabGroupRights2.Margin = margin;
		this.TabGroupRights.Name = "TabGroupRights";
		System.Windows.Forms.TabControl tabGroupRights3 = this.TabGroupRights;
		location = new System.Drawing.Point(0, 0);
		tabGroupRights3.Padding = location;
		this.TabGroupRights.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabGroupRights4 = this.TabGroupRights;
		System.Drawing.Size size = new System.Drawing.Size(1028, 558);
		tabGroupRights4.Size = size;
		this.TabGroupRights.TabIndex = 1;
		this.TabPgGroupRights.Controls.Add(this.GroupBox2);
		this.TabPgGroupRights.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgGroupRights = this.TabPgGroupRights;
		location = new System.Drawing.Point(4, 22);
		tabPgGroupRights.Location = location;
		System.Windows.Forms.TabPage tabPgGroupRights2 = this.TabPgGroupRights;
		margin = new System.Windows.Forms.Padding(0);
		tabPgGroupRights2.Margin = margin;
		this.TabPgGroupRights.Name = "TabPgGroupRights";
		System.Windows.Forms.TabPage tabPgGroupRights3 = this.TabPgGroupRights;
		size = new System.Drawing.Size(1020, 532);
		tabPgGroupRights3.Size = size;
		this.TabPgGroupRights.TabIndex = 0;
		this.TabPgGroupRights.Text = "Group Rights";
		this.TabPgGroupRights.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(324, 6);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(685, 522);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.AutomaticSort = false;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Manual;
		this.grdAllRecords.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(4, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.ScrollBarWidth = 17;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(676, 475);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(763, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.chkwithoutrights);
		this.GroupBox1.Controls.Add(this.chkallrights);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.Controls.Add(this.chkOther);
		this.GroupBox1.Controls.Add(this.chkExportAll);
		this.GroupBox1.Controls.Add(this.chkPrintAll);
		this.GroupBox1.Controls.Add(this.chkViewAll);
		this.GroupBox1.Controls.Add(this.chkDeleteAll);
		this.GroupBox1.Controls.Add(this.chkUpdateAll);
		this.GroupBox1.Controls.Add(this.chkSaveAll);
		this.GroupBox1.Controls.Add(this.btnExpnd1stLevel);
		this.GroupBox1.Controls.Add(this.btnExpnd2ndLevel);
		this.GroupBox1.Controls.Add(this.lstFormCategories);
		this.GroupBox1.Controls.Add(this.cboFormGroups);
		this.GroupBox1.Controls.Add(this.lblFormGroups);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(313, 522);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox4.Controls.Add(this.btnDeleteGroupRights);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(152, 14);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(155, 46);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 15;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Delete Duplicate Categories";
		System.Windows.Forms.Button button = this.btnDeleteGroupRights;
		location = new System.Drawing.Point(22, 18);
		button.Location = location;
		this.btnDeleteGroupRights.Name = "btnDeleteGroupRights";
		System.Windows.Forms.Button button2 = this.btnDeleteGroupRights;
		size = new System.Drawing.Size(112, 21);
		button2.Size = size;
		this.btnDeleteGroupRights.TabIndex = 2;
		this.btnDeleteGroupRights.Text = "Delete";
		this.btnDeleteGroupRights.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox = this.chkwithoutrights;
		location = new System.Drawing.Point(162, 500);
		checkBox.Location = location;
		this.chkwithoutrights.Name = "chkwithoutrights";
		System.Windows.Forms.CheckBox checkBox2 = this.chkwithoutrights;
		size = new System.Drawing.Size(101, 20);
		checkBox2.Size = size;
		this.chkwithoutrights.TabIndex = 14;
		this.chkwithoutrights.Text = "Without Rights";
		this.chkwithoutrights.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
		this.chkwithoutrights.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkallrights;
		location = new System.Drawing.Point(162, 482);
		checkBox3.Location = location;
		this.chkallrights.Name = "chkallrights";
		System.Windows.Forms.CheckBox checkBox4 = this.chkallrights;
		size = new System.Drawing.Size(101, 20);
		checkBox4.Size = size;
		this.chkallrights.TabIndex = 13;
		this.chkallrights.Text = "All Rights";
		this.chkallrights.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
		this.chkallrights.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnGenerateReport;
		location = new System.Drawing.Point(16, 482);
		button3.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button4 = this.btnGenerateReport;
		size = new System.Drawing.Size(143, 36);
		button4.Size = size;
		this.btnGenerateReport.TabIndex = 12;
		this.btnGenerateReport.Text = "Generate Report";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkOther;
		location = new System.Drawing.Point(21, 444);
		checkBox5.Location = location;
		this.chkOther.Name = "chkOther";
		System.Windows.Forms.CheckBox checkBox6 = this.chkOther;
		size = new System.Drawing.Size(130, 17);
		checkBox6.Size = size;
		this.chkOther.TabIndex = 11;
		this.chkOther.Text = "Other All";
		this.chkOther.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkExportAll;
		location = new System.Drawing.Point(21, 421);
		checkBox7.Location = location;
		this.chkExportAll.Name = "chkExportAll";
		System.Windows.Forms.CheckBox checkBox8 = this.chkExportAll;
		size = new System.Drawing.Size(134, 17);
		checkBox8.Size = size;
		this.chkExportAll.TabIndex = 10;
		this.chkExportAll.Text = "Export All";
		this.chkExportAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkPrintAll;
		location = new System.Drawing.Point(21, 398);
		checkBox9.Location = location;
		this.chkPrintAll.Name = "chkPrintAll";
		System.Windows.Forms.CheckBox checkBox10 = this.chkPrintAll;
		size = new System.Drawing.Size(125, 17);
		checkBox10.Size = size;
		this.chkPrintAll.TabIndex = 9;
		this.chkPrintAll.Text = "Print All";
		this.chkPrintAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkViewAll;
		location = new System.Drawing.Point(21, 309);
		checkBox11.Location = location;
		this.chkViewAll.Name = "chkViewAll";
		System.Windows.Forms.CheckBox checkBox12 = this.chkViewAll;
		size = new System.Drawing.Size(127, 17);
		checkBox12.Size = size;
		this.chkViewAll.TabIndex = 5;
		this.chkViewAll.Text = "View All";
		this.chkViewAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkDeleteAll;
		location = new System.Drawing.Point(21, 375);
		checkBox13.Location = location;
		this.chkDeleteAll.Name = "chkDeleteAll";
		System.Windows.Forms.CheckBox checkBox14 = this.chkDeleteAll;
		size = new System.Drawing.Size(135, 17);
		checkBox14.Size = size;
		this.chkDeleteAll.TabIndex = 8;
		this.chkDeleteAll.Text = "Delete All";
		this.chkDeleteAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkUpdateAll;
		location = new System.Drawing.Point(21, 352);
		checkBox15.Location = location;
		this.chkUpdateAll.Name = "chkUpdateAll";
		System.Windows.Forms.CheckBox checkBox16 = this.chkUpdateAll;
		size = new System.Drawing.Size(139, 17);
		checkBox16.Size = size;
		this.chkUpdateAll.TabIndex = 7;
		this.chkUpdateAll.Text = "Update All";
		this.chkUpdateAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkSaveAll;
		location = new System.Drawing.Point(21, 332);
		checkBox17.Location = location;
		this.chkSaveAll.Name = "chkSaveAll";
		System.Windows.Forms.CheckBox checkBox18 = this.chkSaveAll;
		size = new System.Drawing.Size(129, 17);
		checkBox18.Size = size;
		this.chkSaveAll.TabIndex = 6;
		this.chkSaveAll.Text = "Save All";
		this.chkSaveAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnExpnd1stLevel;
		location = new System.Drawing.Point(16, 260);
		button5.Location = location;
		this.btnExpnd1stLevel.Name = "btnExpnd1stLevel";
		System.Windows.Forms.Button button6 = this.btnExpnd1stLevel;
		size = new System.Drawing.Size(127, 41);
		button6.Size = size;
		this.btnExpnd1stLevel.TabIndex = 3;
		this.btnExpnd1stLevel.Tag = "";
		this.btnExpnd1stLevel.Text = " Expand/Collapse to 1st Level";
		this.btnExpnd1stLevel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnExpnd2ndLevel;
		location = new System.Drawing.Point(145, 260);
		button7.Location = location;
		this.btnExpnd2ndLevel.Name = "btnExpnd2ndLevel";
		System.Windows.Forms.Button button8 = this.btnExpnd2ndLevel;
		size = new System.Drawing.Size(129, 41);
		button8.Size = size;
		this.btnExpnd2ndLevel.TabIndex = 4;
		this.btnExpnd2ndLevel.Tag = "";
		this.btnExpnd2ndLevel.Text = " Expand/Collapse to 2nd Level";
		this.btnExpnd2ndLevel.UseVisualStyleBackColor = true;
		this.lstFormCategories.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstFormCategories.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstFormCategories.BackColor = System.Drawing.Color.Transparent;
		this.lstFormCategories.disableWhenChecked = false;
		this.lstFormCategories.HeadingLabelName = "lblFormCategories";
		this.lstFormCategories.HeadingText = "Form Categories";
		Candela.uiListControl obj = this.lstFormCategories;
		location = new System.Drawing.Point(6, 60);
		obj.Location = location;
		this.lstFormCategories.Name = "lstFormCategories";
		this.lstFormCategories.OnlyActiveShops = false;
		this.lstFormCategories.ShopOwnerID = null;
		this.lstFormCategories.ShowAddNewButton = false;
		this.lstFormCategories.ShowFilterButton = true;
		this.lstFormCategories.ShowInverse = true;
		this.lstFormCategories.ShowMagnifierButton = false;
		this.lstFormCategories.ShowNoCheck = false;
		this.lstFormCategories.ShowResetAllButton = false;
		this.lstFormCategories.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstFormCategories;
		size = new System.Drawing.Size(301, 194);
		obj2.Size = size;
		this.lstFormCategories.TabIndex = 2;
		this.lstFormCategories.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.cboFormGroups.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboFormGroups.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboFormGroups;
		location = new System.Drawing.Point(7, 33);
		comboBox.Location = location;
		this.cboFormGroups.Name = "cboFormGroups";
		System.Windows.Forms.ComboBox comboBox2 = this.cboFormGroups;
		size = new System.Drawing.Size(139, 21);
		comboBox2.Size = size;
		this.cboFormGroups.TabIndex = 1;
		System.Windows.Forms.Label label = this.lblFormGroups;
		location = new System.Drawing.Point(8, 14);
		label.Location = location;
		this.lblFormGroups.Name = "lblFormGroups";
		System.Windows.Forms.Label label2 = this.lblFormGroups;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblFormGroups.TabIndex = 0;
		this.lblFormGroups.Text = "Form Groups";
		this.tabpgResult.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage = this.tabpgResult;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgResult.Name = "tabpgResult";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgResult;
		size = new System.Drawing.Size(1020, 532);
		tabPage2.Size = size;
		this.tabpgResult.TabIndex = 1;
		this.tabpgResult.Text = "Result";
		this.tabpgResult.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.Controls.Add(this.grdReport);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(-4, 3);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(1024, 525);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(7, 19);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdReport;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1011, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 2;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdReport.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdReport.AutomaticSort = false;
		gridEXLayout2.LayoutString = resources.GetString("grdReport_DesignTimeLayout.LayoutString");
		this.grdReport.DesignTimeLayout = gridEXLayout2;
		this.grdReport.EmptyRows = true;
		this.grdReport.FilterMode = Janus.Windows.GridEX.FilterMode.Manual;
		this.grdReport.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
		this.grdReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdReport.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdReport;
		location = new System.Drawing.Point(4, 50);
		gridEX3.Location = location;
		this.grdReport.Name = "grdReport";
		this.grdReport.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdReport;
		size = new System.Drawing.Size(1014, 469);
		gridEX4.Size = size;
		this.grdReport.TabIndex = 1;
		this.grdReport.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdReport.Tag = "NotSearchScreen";
		this.grdReport.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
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
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 0;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button17.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button18 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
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
		this.btnSave.TabIndex = 5;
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
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGroupRights);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "FrmGroupRights";
		this.Text = "Group Rights";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabGroupRights.ResumeLayout(false);
		this.TabPgGroupRights.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.tabpgResult.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdReport).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[3].Width = 350;
			grdAllRecords.RootTable.Columns[4].Width = 75;
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.GroupByBoxVisible = false;
			grdAllRecords.HideColumnsWhenGrouped = InheritableBoolean.True;
			GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[1]);
			gridEXGroup.GroupPrefix = string.Empty;
			grdAllRecords.RootTable.Groups.Add(gridEXGroup);
			GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.Columns[2]);
			gridEXGroup2.GroupPrefix = string.Empty;
			grdAllRecords.RootTable.Groups.Add(gridEXGroup2);
			gridEXGroup.Collapse();
			gridEXGroup2.Collapse();
			grdAllRecords.GroupIndent = 50;
			grdAllRecords.TotalRow = InheritableBoolean.False;
			grdAllRecords.EmptyRows = false;
			grdAllRecords.AllowEdit = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			if (grdAllRecords.RowCount > 0)
			{
				grdAllRecords.Row = 0;
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.FilterMode = FilterMode.Automatic;
			grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.CheckBox;
			grdAllRecords.FilterRow.Cells[3].Text = "Search here ......";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			cboFormGroups.Enabled = true;
			lstFormCategories.Enabled = true;
			if ((mobjControlList["btnSave"] == null) & (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1))
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			btnNew.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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

	public void FillCombos(string Condition = "")
	{
		try
		{
			cboFormGroups.DisplayMember = "Group Name";
			cboFormGroups.ValueMember = "Group ID";
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupList.ToString()]).Copy();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["Group Name"].ToString(), ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0)
			{
				dataTable.Rows.RemoveAt(0);
			}
			dataTable.DefaultView.Sort = "Group Name ASC";
			cboFormGroups.DataSource = dataTable;
			lstFormCategories.ListItem.DisplayMember = "FORM_CATEGORY";
			lstFormCategories.ListItem.ValueMember = "FORM_CATEGORY";
			lstFormCategories.ListItem.DataSource = new GroupRightsDAL().GetAllMenuCategories(1);
			lstFormCategories.ListItem.SelectedIndex = -1;
			lstFormCategories.SelectedIndexChaned += lstFormCategories_SelectedIndexChaned;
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
			mobjModel = new List<SecurityGroupRights>();
			DataTable dataTable = ((DataView)grdAllRecords.DataSource).ToTable();
			if (dataTable == null || dataTable.Rows.Count <= 0)
			{
				return;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				SecurityGroupRights securityGroupRights = new SecurityGroupRights();
				securityGroupRights.GroupInfo = new SecurityGroup();
				securityGroupRights.GroupInfo.GroupID = Conversions.ToInteger(cboFormGroups.SelectedValue);
				securityGroupRights.IsSelected = Conversions.ToBoolean(row[4]);
				securityGroupRights.ControlID = Conversions.ToInteger(row[0]);
				mobjModel.Add(securityGroupRights);
			}
			mobjModel[0].ActivityLog = new ActivityLog();
			mobjModel[0].ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			mobjModel[0].ActivityLog.ScreenTitle = TabPgGroupRights.Text;
			mobjModel[0].ActivityLog.LogGroup = "Security";
			mobjModel[0].ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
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

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			grdAllRecords.DataSource = null;
			if (cboFormGroups.SelectedIndex >= 0)
			{
				DataTable all = new GroupRightsDAL().GetAll(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cboFormGroups.SelectedValue)));
				DataView defaultView = all.DefaultView;
				defaultView.RowFilter = Conversions.ToString(Interaction.IIf(lstFormCategories.ListItem.SelectedItems.Count > 0, $"[Form Category] in ({lstFormCategories.SelectedItems})", ""));
				grdAllRecords.DataSource = defaultView;
				grdAllRecords.RetrieveStructure();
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
			FillModel();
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
			intPkId = 0;
			int1stLvl = 0;
			int2ndLvl = 0;
			chkUpdateAll.Checked = false;
			chkSaveAll.Checked = false;
			chkDeleteAll.Checked = false;
			chkViewAll.Checked = false;
			chkPrintAll.Checked = false;
			chkExportAll.Checked = false;
			chkOtherCallFromResetMethod = true;
			chkOther.Checked = false;
			chkOtherCallFromResetMethod = false;
			cboFormGroups.Focus();
			btnExit.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
				if (dialogResult == DialogResult.Yes)
				{
					Cursor = Cursors.WaitCursor;
					btnExit.Enabled = false;
					lstFormCategories.Enabled = false;
					cboFormGroups.Enabled = false;
					if (new GroupRightsDAL().Update(mobjModel))
					{
						GetAllRecords();
						ModUtlGlobalFunctions.AddUserFormListToHashTable();
						ApplyGridSettings();
						ReSetControls();
					}
				}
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
			Cursor = Cursors.Arrow;
			btnExit.Enabled = true;
			lstFormCategories.Enabled = true;
			cboFormGroups.Enabled = true;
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

	private void RestGrid()
	{
		try
		{
			GetAllRecords();
			ApplyGridSettings();
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void showresult()
	{
		checked
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				groupnumber = Convert.ToInt32(RuntimeHelpers.GetObjectValue(cboFormGroups.SelectedValue));
				grdReport.DataSource = null;
				int num = 0;
				int num2 = 3;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				DataColumn column = new DataColumn("FormID", Type.GetType("System.Int32"));
				DataColumn column2 = new DataColumn("Form Category", Type.GetType("System.String"));
				DataColumn column3 = new DataColumn("Form Label", Type.GetType("System.String"));
				DataColumn column4 = new DataColumn("Print", Type.GetType("System.Boolean"));
				DataColumn column5 = new DataColumn("Delete", Type.GetType("System.Boolean"));
				DataColumn column6 = new DataColumn("View", Type.GetType("System.Boolean"));
				DataColumn column7 = new DataColumn("Save", Type.GetType("System.Boolean"));
				DataColumn column8 = new DataColumn("Update", Type.GetType("System.Boolean"));
				DataColumn column9 = new DataColumn("Export To Excel/CSV", Type.GetType("System.Boolean"));
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				stringBuilder.AppendLine("SELECT      tblSecurityFormControl.FormID, tblSecurityForm.FORM_CATEGORY as [Form Category], ");
				stringBuilder.AppendLine(" tblSecurityForm.FORM_LABEL as [Form Label], tblSecurityFormControl.ControlCaption [Control Caption], ");
				stringBuilder.AppendLine(" convert(bit, CASE WHEN tblSecurityControlRight.RightsID IS NULL THEN 0 ELSE 1 END) AS [Is Selected]");
				stringBuilder.AppendLine(" FROM         tblSecurityFormControl INNER JOIN");
				Application.DoEvents();
				Application.DoEvents();
				stringBuilder.AppendLine(" tblSecurityForm ON tblSecurityFormControl.FormID = tblSecurityForm.FORM_ID LEFT OUTER JOIN");
				stringBuilder.AppendLine(" (SELECT     GroupID, ControlID, RightsID");
				stringBuilder.AppendLine(" FROM tblSecurityControlRight");
				stringBuilder.AppendLine(" WHERE      GroupID = " + Conversions.ToString(groupnumber) + " ) tblSecurityControlRight ON tblSecurityControlRight.ControlID = ");
				stringBuilder.AppendLine(" tblSecurityFormControl.ControlID WHERE tblSecurityForm.IsInUse = 1");
				stringBuilder.AppendLine(" ORDER BY tblSecurityForm.SortOrder");
				Application.DoEvents();
				Application.DoEvents();
				dataTable3 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				DataTable dataTable4 = new DataTable();
				dataTable4.Columns.Add(column);
				dataTable4.Columns.Add(column2);
				dataTable4.Columns.Add(column3);
				dataTable4.Columns.Add(column6);
				dataTable4.Columns.Add(column7);
				dataTable4.Columns.Add(column8);
				dataTable4.Columns.Add(column5);
				dataTable4.Columns.Add(column4);
				dataTable4.Columns.Add(column9);
				UniqueConstraint constraint = new UniqueConstraint("FormID", dataTable4.Columns["FormID"], isPrimaryKey: true);
				dataTable4.Constraints.Add(constraint);
				DataView defaultView = dataTable3.DefaultView;
				defaultView.RowFilter = Conversions.ToString(Interaction.IIf(lstFormCategories.ListItem.SelectedItems.Count > 0, $"[Form Category] in ({lstFormCategories.SelectedItems})", ""));
				DataTable dataTable5 = defaultView.ToTable();
				foreach (DataRow row in dataTable5.Rows)
				{
					string text = row["Control Caption"].ToString();
					if (!dataTable4.Columns.Contains(text))
					{
						DataColumn column10 = new DataColumn(text, typeof(bool));
						dataTable4.Columns.Add(column10);
					}
					DataRow dataRow2 = dataTable4.Rows.Find(RuntimeHelpers.GetObjectValue(row["FormID"]));
					if (dataRow2 == null)
					{
						DataRow dataRow3 = dataTable4.NewRow();
						dataRow3["FormID"] = RuntimeHelpers.GetObjectValue(row["FormID"]);
						dataRow3["Form Category"] = RuntimeHelpers.GetObjectValue(row["Form Category"]);
						dataRow3["Form Label"] = RuntimeHelpers.GetObjectValue(row["Form Label"]);
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row["Control Caption"]),
							RuntimeHelpers.GetObjectValue(row["Is Selected"])
						}, null, null);
						dataTable4.Rows.Add(dataRow3);
					}
					else
					{
						NewLateBinding.LateSet(dataRow2, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row["Control Caption"]),
							RuntimeHelpers.GetObjectValue(row["Is Selected"])
						}, null, null);
					}
				}
				dataTable2 = dataTable4.Clone();
				dataTable = dataTable4.Clone();
				if (chkwithoutrights.Checked)
				{
					foreach (DataRow row2 in dataTable4.Rows)
					{
						int num3 = dataTable4.Columns.Count - 1;
						num2 = 3;
						while (true)
						{
							int num4 = num2;
							int num5 = num3;
							if (num4 > num5)
							{
								break;
							}
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2[num2].ToString().ToUpper(), "FALSE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2[num2].ToString(), "", TextCompare: false) == 0))
							{
								num = 0;
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2[num2].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								num = 1;
								break;
							}
							num2++;
						}
						if (num != 1)
						{
							dataTable.ImportRow(row2);
							dataTable.AcceptChanges();
						}
					}
					dataTable4.Clear();
					dataTable4 = dataTable.Copy();
				}
				else if (!chkallrights.Checked)
				{
					foreach (DataRow row3 in dataTable4.Rows)
					{
						int num6 = dataTable4.Columns.Count - 1;
						num2 = 3;
						while (true)
						{
							int num7 = num2;
							int num5 = num6;
							if (num7 > num5)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3[num2].ToString().ToUpper(), "TRUE", TextCompare: false) != 0)
							{
								num++;
							}
							num2++;
						}
						if (num != dataTable4.Columns.Count - 3)
						{
							dataTable2.ImportRow(row3);
							dataTable2.AcceptChanges();
						}
						num = 0;
					}
					dataTable4.Clear();
					dataTable4 = dataTable2.Copy();
				}
				dataTable4.AcceptChanges();
				Application.DoEvents();
				Application.DoEvents();
				if (dataTable4 != null)
				{
					if (dataTable4.Rows.Count > 0)
					{
						grdReport.DataSource = dataTable4;
						grdReport.RetrieveStructure();
						applyreportgridsettings();
						TabGroupRights.SelectTab(tabpgResult);
						UiCtrlGridBar2.txtGridTitle.Text = "Group Rights Report";
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	public void applyreportgridsettings()
	{
		checked
		{
			try
			{
				grdReport.RootTable.Columns[0].Visible = false;
				grdReport.RootTable.Columns[2].EditType = EditType.TextBox;
				grdReport.RootTable.Columns[2].Width = 270;
				int num = 3;
				int num2 = grdReport.RootTable.Columns.Count - 1;
				num = 3;
				while (true)
				{
					int num3 = num;
					int num4 = num2;
					if (num3 > num4)
					{
						break;
					}
					grdReport.RootTable.Columns[num].EditType = EditType.NoEdit;
					grdReport.RootTable.Columns[num].Width = 100;
					num++;
				}
				GridEXGroup gridEXGroup = new GridEXGroup(grdReport.RootTable.Columns[1]);
				gridEXGroup.GroupPrefix = string.Empty;
				grdReport.RootTable.Groups.Add(gridEXGroup);
				gridEXGroup.Expand();
				grdReport.GroupByBoxVisible = false;
				grdReport.HideColumnsWhenGrouped = InheritableBoolean.True;
				grdReport.AutomaticSort = true;
				grdReport.RootTable.Columns[2].AllowSort = true;
				grdReport.TotalRow = InheritableBoolean.False;
				grdReport.EmptyRows = false;
				grdReport.FilterMode = FilterMode.Automatic;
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

	private void frmDefArea_Activated(object sender, EventArgs e)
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

	private void frmDefArea_Resize(object sender, EventArgs e)
	{
	}

	private void frmGroupRights_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			FillCombos();
			ReSetControls();
			UiCtrlGridBar1.txtGridTitle.Text = "Group Rights";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefArea_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				btnSave.PerformClick();
			}
			else
			{
				if ((e.Control & (e.KeyCode == Keys.U)) || (e.Control & (e.KeyCode == Keys.D)) || (e.Control & (e.KeyCode == Keys.N)))
				{
					return;
				}
				if (e.Control & (e.KeyCode == Keys.E))
				{
					if (btnCancel.Enabled)
					{
						RestGrid();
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Group Rights");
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			showresult();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabGroupRights_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (TabGroupRights.SelectedTab == tabpgResult)
		{
			btnSave.Enabled = false;
			btnCancel.Enabled = false;
		}
		else
		{
			btnSave.Enabled = true;
			btnCancel.Enabled = true;
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				RestGrid();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExpnd1stLevel.Name, TextCompare: false) == 0)
			{
				if (int1stLvl == 0)
				{
					grdAllRecords.RootTable.Groups[0].Expand();
					int1stLvl = 1;
				}
				else
				{
					grdAllRecords.RootTable.Groups[0].Collapse();
					int1stLvl = 0;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExpnd2ndLevel.Name, TextCompare: false) == 0)
			{
				if (int2ndLvl == 0)
				{
					grdAllRecords.RootTable.Groups[1].Expand();
					int2ndLvl = 1;
					int1stLvl = 1;
				}
				else
				{
					grdAllRecords.RootTable.Groups[1].Collapse();
					int2ndLvl = 0;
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
		finally
		{
			mobjModel = null;
		}
	}

	private void cboFormGroups_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void lstFormCategories_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			GetAllRecords();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void chkSaveAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			grdAllRecords.RootTable.Groups[0].Expand();
			grdAllRecords.RootTable.Groups[1].Expand();
			int1stLvl = 1;
			int2ndLvl = 1;
			string name = checkBox.Name;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, chkSaveAll.Name, TextCompare: false) == 0)
			{
				IEnumerator enumerator = ((DataView)grdAllRecords.DataSource).GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataRowView dataRowView = (DataRowView)enumerator.Current;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView[3].ToString(), "Save", TextCompare: false) == 0)
					{
						dataRowView[4] = Convert.ToByte(chkSaveAll.Checked);
					}
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, chkUpdateAll.Name, TextCompare: false) == 0)
			{
				IEnumerator enumerator2 = ((DataView)grdAllRecords.DataSource).GetEnumerator();
				while (enumerator2.MoveNext())
				{
					DataRowView dataRowView2 = (DataRowView)enumerator2.Current;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView2[3].ToString(), "Update", TextCompare: false) == 0)
					{
						dataRowView2[4] = Convert.ToByte(chkUpdateAll.Checked);
					}
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, chkDeleteAll.Name, TextCompare: false) == 0)
			{
				IEnumerator enumerator3 = ((DataView)grdAllRecords.DataSource).GetEnumerator();
				while (enumerator3.MoveNext())
				{
					DataRowView dataRowView3 = (DataRowView)enumerator3.Current;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView3[3].ToString(), "Delete", TextCompare: false) == 0)
					{
						dataRowView3[4] = Convert.ToByte(chkDeleteAll.Checked);
					}
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, chkViewAll.Name, TextCompare: false) == 0)
			{
				IEnumerator enumerator4 = ((DataView)grdAllRecords.DataSource).GetEnumerator();
				while (enumerator4.MoveNext())
				{
					DataRowView dataRowView4 = (DataRowView)enumerator4.Current;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView4[3].ToString(), "View", TextCompare: false) == 0)
					{
						dataRowView4[4] = Convert.ToByte(chkViewAll.Checked);
					}
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, chkPrintAll.Name, TextCompare: false) == 0)
			{
				IEnumerator enumerator5 = ((DataView)grdAllRecords.DataSource).GetEnumerator();
				while (enumerator5.MoveNext())
				{
					DataRowView dataRowView5 = (DataRowView)enumerator5.Current;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView5[3].ToString(), "Print", TextCompare: false) == 0)
					{
						dataRowView5[4] = Convert.ToByte(chkPrintAll.Checked);
					}
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, chkExportAll.Name, TextCompare: false) == 0)
			{
				IEnumerator enumerator6 = ((DataView)grdAllRecords.DataSource).GetEnumerator();
				while (enumerator6.MoveNext())
				{
					DataRowView dataRowView6 = (DataRowView)enumerator6.Current;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView6[3].ToString(), "Export To Excel", TextCompare: false) == 0)
					{
						dataRowView6[4] = Convert.ToByte(chkExportAll.Checked);
					}
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, chkOther.Name, TextCompare: false) == 0 && !chkOtherCallFromResetMethod)
			{
				IEnumerator enumerator7 = ((DataView)grdAllRecords.DataSource).GetEnumerator();
				while (enumerator7.MoveNext())
				{
					DataRowView dataRowView7 = (DataRowView)enumerator7.Current;
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView7[3].ToString(), "Save", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView7[3].ToString(), "Update", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView7[3].ToString(), "Delete", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView7[3].ToString(), "View", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView7[3].ToString(), "Print", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView7[3].ToString(), "Export To Excel", TextCompare: false) != 0) ? true : false)
					{
						if (Conversions.ToBoolean(dataRowView7[5].ToString()))
						{
							dataRowView7[4] = Convert.ToByte(chkOther.Checked);
						}
						else
						{
							dataRowView7[4] = checked(Convert.ToByte(chkOther.Checked) - 1);
						}
					}
				}
			}
			grdAllRecords.Refetch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkallrights_CheckedChanged(object sender, EventArgs e)
	{
		if (chkallrights.Checked)
		{
			chkwithoutrights.Enabled = false;
			return;
		}
		if (chkwithoutrights.Checked)
		{
			chkallrights.Enabled = false;
			return;
		}
		chkwithoutrights.Enabled = true;
		chkallrights.Enabled = true;
	}

	private void FrmGroupRights_FormClosed(object sender, FormClosedEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void btnDeleteGroupRights_Click(object sender, EventArgs e)
	{
		try
		{
			DAL.DALReports dALReports = new DAL.DALReports();
			if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateGroups"), MessageBoxDefaultButton.Button2) == DialogResult.Yes)
			{
				Cursor = Cursors.WaitCursor;
				ModUtlGlobalFunctions.ShowProgressBar("Deleting Group Rights", this);
				Application.DoEvents();
				string strSql = " Declare @Temp_Form_Category varchar(50)  Declare @SortOrder varchar(50)  Declare @Form_Category Varchar(50)  declare @MyCursor CURSOR  set @Temp_Form_Category ='Temp'  Set @MyCursor = CURSOR FAST_FORWARD  For  Select Distinct Form_category,SortOrder from tblsecurityForm  Order By Form_category  Open @MyCursor  Fetch Next from @MyCursor  into @Form_Category,@SortOrder  while @@FETCH_STATUS = 0  Begin  If (@Form_Category <> @Temp_Form_Category )  Begin  if (@SortOrder is not NULL)  Begin  Update tblsecurityForm set SortOrder = @SortOrder where Form_category = @Form_Category  set @Temp_Form_Category = @Form_Category  End  else  Begin  set @Temp_Form_Category ='Temp'  End  End  Fetch Next from @MyCursor  into  @Form_Category,@SortOrder  End  Close @MyCursor  DEALLOCATE @MyCursor ";
				dALReports.ExecuteQuery(strSql);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateGroupsDeleted"));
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
			ModUtlGlobalFunctions.EndProgressBar();
			Cursor = Cursors.Default;
		}
	}
}
