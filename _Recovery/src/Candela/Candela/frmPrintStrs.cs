using System;
using System.Collections;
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
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPrintStrs : Form, IGeneral
{
	private enum EnumSTRs
	{
		str_id,
		str_master_id,
		str_number,
		Dispatch_Shop,
		Receive_Shop,
		Order_Qty,
		Dispatch_Qty,
		Receive_Qty,
		issue_date,
		str_status,
		str_mode,
		Ref_No,
		Comments
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControlSTR")]
	private TabControl _TabControlSTR;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ddlReceiveShopFilter")]
	private ComboBox _ddlReceiveShopFilter;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ddlDispatchShopFilter")]
	private ComboBox _ddlDispatchShopFilter;

	[AccessedThroughProperty("lblDispatchShopFilter")]
	private Label _lblDispatchShopFilter;

	[AccessedThroughProperty("ddlSTRStatusFilter")]
	private ComboBox _ddlSTRStatusFilter;

	[AccessedThroughProperty("lblSTRStatusFilter")]
	private Label _lblSTRStatusFilter;

	[AccessedThroughProperty("grpFilterDateRange")]
	private GroupBox _grpFilterDateRange;

	[AccessedThroughProperty("chkIsDateRangeForFilter")]
	private CheckBox _chkIsDateRangeForFilter;

	[AccessedThroughProperty("dtpEndDate")]
	private DateTimePicker _dtpEndDate;

	[AccessedThroughProperty("lblDateSeperation")]
	private Label _lblDateSeperation;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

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

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnSTRPortraitPrint")]
	private ToolStripMenuItem _btnSTRPortraitPrint;

	[AccessedThroughProperty("btnSTRLandscapePrint")]
	private ToolStripMenuItem _btnSTRLandscapePrint;

	private NameValueCollection mobjControlList;

	internal virtual TabControl TabControlSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControlSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControlSTR = value;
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

	internal virtual ComboBox ddlReceiveShopFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlReceiveShopFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlReceiveShopFilter = value;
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

	internal virtual ComboBox ddlDispatchShopFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlDispatchShopFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlDispatchShopFilter_DropDownClosed;
			if (_ddlDispatchShopFilter != null)
			{
				_ddlDispatchShopFilter.DropDownClosed -= value2;
			}
			_ddlDispatchShopFilter = value;
			if (_ddlDispatchShopFilter != null)
			{
				_ddlDispatchShopFilter.DropDownClosed += value2;
			}
		}
	}

	internal virtual Label lblDispatchShopFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDispatchShopFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDispatchShopFilter = value;
		}
	}

	internal virtual ComboBox ddlSTRStatusFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlSTRStatusFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlSTRStatusFilter = value;
		}
	}

	internal virtual Label lblSTRStatusFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSTRStatusFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSTRStatusFilter = value;
		}
	}

	internal virtual GroupBox grpFilterDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpFilterDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpFilterDateRange = value;
		}
	}

	internal virtual CheckBox chkIsDateRangeForFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsDateRangeForFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIsDateRangeForFilter_CheckedChanged;
			if (_chkIsDateRangeForFilter != null)
			{
				_chkIsDateRangeForFilter.CheckedChanged -= value2;
			}
			_chkIsDateRangeForFilter = value;
			if (_chkIsDateRangeForFilter != null)
			{
				_chkIsDateRangeForFilter.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEndDate = value;
		}
	}

	internal virtual Label lblDateSeperation
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateSeperation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateSeperation = value;
		}
	}

	internal virtual DateTimePicker dtpStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStartDate = value;
		}
	}

	internal virtual Button btnSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearch_Click;
			if (_btnSearch != null)
			{
				_btnSearch.Click -= value2;
			}
			_btnSearch = value;
			if (_btnSearch != null)
			{
				_btnSearch.Click += value2;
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
			_btnSave = value;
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

	internal virtual ToolStripMenuItem btnSTRPortraitPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRPortraitPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReports_ButtonClick;
			if (_btnSTRPortraitPrint != null)
			{
				_btnSTRPortraitPrint.Click -= value2;
			}
			_btnSTRPortraitPrint = value;
			if (_btnSTRPortraitPrint != null)
			{
				_btnSTRPortraitPrint.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSTRLandscapePrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSTRLandscapePrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReports_ButtonClick;
			if (_btnSTRLandscapePrint != null)
			{
				_btnSTRLandscapePrint.Click -= value2;
			}
			_btnSTRLandscapePrint = value;
			if (_btnSTRLandscapePrint != null)
			{
				_btnSTRLandscapePrint.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmPrintStrs()
	{
		base.KeyDown += frmSTRPopUp_KeyDown;
		base.Load += frmSTRPopUp_Load;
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
		this.TabControlSTR = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnSTRPortraitPrint = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSearch = new System.Windows.Forms.Button();
		this.grpFilterDateRange = new System.Windows.Forms.GroupBox();
		this.chkIsDateRangeForFilter = new System.Windows.Forms.CheckBox();
		this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
		this.lblDateSeperation = new System.Windows.Forms.Label();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.ddlSTRStatusFilter = new System.Windows.Forms.ComboBox();
		this.lblSTRStatusFilter = new System.Windows.Forms.Label();
		this.ddlReceiveShopFilter = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.ddlDispatchShopFilter = new System.Windows.Forms.ComboBox();
		this.lblDispatchShopFilter = new System.Windows.Forms.Label();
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
		this.btnSTRLandscapePrint = new System.Windows.Forms.ToolStripMenuItem();
		this.TabControlSTR.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.grpFilterDateRange.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabControlSTR.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControlSTR.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControlSTR = this.TabControlSTR;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabControlSTR.Location = location;
		this.TabControlSTR.Name = "TabControlSTR";
		this.TabControlSTR.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControlSTR2 = this.TabControlSTR;
		System.Drawing.Size size = new System.Drawing.Size(748, 349);
		tabControlSTR2.Size = size;
		this.TabControlSTR.TabIndex = 24;
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(740, 323);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Print STRs";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 134);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(734, 183);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 34;
		this.GroupBox2.TabStop = false;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(722, 27);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 23;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 52);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(722, 111);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 22;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.ToolStrip1);
		this.GroupBox1.Controls.Add(this.btnSearch);
		this.GroupBox1.Controls.Add(this.grpFilterDateRange);
		this.GroupBox1.Controls.Add(this.ddlSTRStatusFilter);
		this.GroupBox1.Controls.Add(this.lblSTRStatusFilter);
		this.GroupBox1.Controls.Add(this.ddlReceiveShopFilter);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.ddlDispatchShopFilter);
		this.GroupBox1.Controls.Add(this.lblDispatchShopFilter);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(3, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(734, 122);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 33;
		this.GroupBox1.TabStop = false;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(602, 45);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 61;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.btnSTRPortraitPrint, this.btnSTRLandscapePrint });
		this.btnReports.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.ToolTipText = "Print STR Report";
		this.btnSTRPortraitPrint.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRPortraitPrint.Name = "btnSTRPortraitPrint";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnSTRPortraitPrint;
		size = new System.Drawing.Size(191, 22);
		toolStripMenuItem.Size = size;
		this.btnSTRPortraitPrint.Text = "STR Linear Report";
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(468, 61);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(104, 23);
		button2.Size = size;
		this.btnSearch.TabIndex = 60;
		this.btnSearch.Tag = "HideText";
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.grpFilterDateRange.Controls.Add(this.chkIsDateRangeForFilter);
		this.grpFilterDateRange.Controls.Add(this.dtpEndDate);
		this.grpFilterDateRange.Controls.Add(this.lblDateSeperation);
		this.grpFilterDateRange.Controls.Add(this.dtpStartDate);
		System.Windows.Forms.GroupBox groupBox5 = this.grpFilterDateRange;
		location = new System.Drawing.Point(261, 13);
		groupBox5.Location = location;
		this.grpFilterDateRange.Name = "grpFilterDateRange";
		System.Windows.Forms.GroupBox groupBox6 = this.grpFilterDateRange;
		size = new System.Drawing.Size(324, 34);
		groupBox6.Size = size;
		this.grpFilterDateRange.TabIndex = 59;
		this.grpFilterDateRange.TabStop = false;
		this.grpFilterDateRange.Text = "     Date";
		this.chkIsDateRangeForFilter.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkIsDateRangeForFilter;
		location = new System.Drawing.Point(2, 1);
		checkBox.Location = location;
		this.chkIsDateRangeForFilter.Name = "chkIsDateRangeForFilter";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIsDateRangeForFilter;
		size = new System.Drawing.Size(18, 13);
		checkBox2.Size = size;
		this.chkIsDateRangeForFilter.TabIndex = 57;
		this.chkIsDateRangeForFilter.UseVisualStyleBackColor = true;
		this.dtpEndDate.Checked = false;
		this.dtpEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpEndDate;
		location = new System.Drawing.Point(207, 11);
		dateTimePicker.Location = location;
		this.dtpEndDate.Name = "dtpEndDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpEndDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker2.Size = size;
		this.dtpEndDate.TabIndex = 35;
		System.Windows.Forms.Label label = this.lblDateSeperation;
		location = new System.Drawing.Point(185, 12);
		label.Location = location;
		this.lblDateSeperation.Name = "lblDateSeperation";
		System.Windows.Forms.Label label2 = this.lblDateSeperation;
		size = new System.Drawing.Size(16, 16);
		label2.Size = size;
		this.lblDateSeperation.TabIndex = 34;
		this.lblDateSeperation.Text = "_";
		this.dtpStartDate.Checked = false;
		this.dtpStartDate.CustomFormat = "dd/MM/yyyy";
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpStartDate;
		location = new System.Drawing.Point(76, 11);
		dateTimePicker3.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpStartDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker4.Size = size;
		this.dtpStartDate.TabIndex = 33;
		this.ddlSTRStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlSTRStatusFilter.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlSTRStatusFilter;
		location = new System.Drawing.Point(337, 62);
		comboBox.Location = location;
		this.ddlSTRStatusFilter.Name = "ddlSTRStatusFilter";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlSTRStatusFilter;
		size = new System.Drawing.Size(103, 21);
		comboBox2.Size = size;
		this.ddlSTRStatusFilter.TabIndex = 58;
		this.ddlSTRStatusFilter.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.lblSTRStatusFilter;
		location = new System.Drawing.Point(258, 65);
		label3.Location = location;
		this.lblSTRStatusFilter.Name = "lblSTRStatusFilter";
		System.Windows.Forms.Label label4 = this.lblSTRStatusFilter;
		size = new System.Drawing.Size(66, 16);
		label4.Size = size;
		this.lblSTRStatusFilter.TabIndex = 57;
		this.lblSTRStatusFilter.Text = "STR Status";
		this.ddlReceiveShopFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlReceiveShopFilter.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlReceiveShopFilter;
		location = new System.Drawing.Point(91, 63);
		comboBox3.Location = location;
		this.ddlReceiveShopFilter.Name = "ddlReceiveShopFilter";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlReceiveShopFilter;
		size = new System.Drawing.Size(124, 21);
		comboBox4.Size = size;
		this.ddlReceiveShopFilter.TabIndex = 56;
		this.ddlReceiveShopFilter.Tag = "IsRequired";
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(4, 63);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(76, 16);
		label6.Size = size;
		this.Label1.TabIndex = 55;
		this.Label1.Text = "Receive Shop";
		this.ddlDispatchShopFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlDispatchShopFilter.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.ddlDispatchShopFilter;
		location = new System.Drawing.Point(91, 20);
		comboBox5.Location = location;
		this.ddlDispatchShopFilter.Name = "ddlDispatchShopFilter";
		System.Windows.Forms.ComboBox comboBox6 = this.ddlDispatchShopFilter;
		size = new System.Drawing.Size(124, 21);
		comboBox6.Size = size;
		this.ddlDispatchShopFilter.TabIndex = 54;
		this.ddlDispatchShopFilter.Tag = "IsRequired";
		System.Windows.Forms.Label label7 = this.lblDispatchShopFilter;
		location = new System.Drawing.Point(4, 20);
		label7.Location = location;
		this.lblDispatchShopFilter.Name = "lblDispatchShopFilter";
		System.Windows.Forms.Label label8 = this.lblDispatchShopFilter;
		size = new System.Drawing.Size(79, 16);
		label8.Size = size;
		this.lblDispatchShopFilter.TabIndex = 53;
		this.lblDispatchShopFilter.Text = "Dispatch Shop";
		this.Panel1.AllowDrop = true;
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 350);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(746, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 36;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(689, 4);
		button3.Location = location;
		System.Windows.Forms.Button button4 = this.btnExit;
		padding = new System.Windows.Forms.Padding(2);
		button4.Margin = padding;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button5 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button5.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button6 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button6.Location = location;
		System.Windows.Forms.Button button7 = this.btnFirst;
		padding = new System.Windows.Forms.Padding(2);
		button7.Margin = padding;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button9.Location = location;
		System.Windows.Forms.Button button10 = this.btnCancel;
		padding = new System.Windows.Forms.Padding(2);
		button10.Margin = padding;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button11 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button11.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button12 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button12.Location = location;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		padding = new System.Windows.Forms.Padding(2);
		button13.Margin = padding;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(529, 4);
		button15.Location = location;
		System.Windows.Forms.Button button16 = this.btnDelete;
		padding = new System.Windows.Forms.Padding(2);
		button16.Margin = padding;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button17 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button17.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button18 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button18.Location = location;
		System.Windows.Forms.Button button19 = this.btnNext;
		padding = new System.Windows.Forms.Padding(2);
		button19.Margin = padding;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button21.Location = location;
		System.Windows.Forms.Button button22 = this.btnUpdate;
		padding = new System.Windows.Forms.Padding(2);
		button22.Margin = padding;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button23 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button23.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button24 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button24.Location = location;
		System.Windows.Forms.Button button25 = this.btnLast;
		padding = new System.Windows.Forms.Padding(2);
		button25.Margin = padding;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button26 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button27 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button27.Location = location;
		System.Windows.Forms.Button button28 = this.btnSave;
		padding = new System.Windows.Forms.Padding(2);
		button28.Margin = padding;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button29 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button29.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button30 = this.btnNew;
		location = new System.Drawing.Point(360, 4);
		button30.Location = location;
		System.Windows.Forms.Button button31 = this.btnNew;
		padding = new System.Windows.Forms.Padding(2);
		button31.Margin = padding;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button32 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.btnSTRLandscapePrint.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnSTRLandscapePrint.Name = "btnSTRLandscapePrint";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnSTRLandscapePrint;
		size = new System.Drawing.Size(191, 22);
		toolStripMenuItem2.Size = size;
		this.btnSTRLandscapePrint.Text = "STR Landscape Report";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(746, 405);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControlSTR);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPrintStrs";
		this.Text = "Print STRs";
		this.TabControlSTR.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.grpFilterDateRange.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0.", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0.", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0.", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[11].FormatString = "";
			grdAllRecords.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[7].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[8].FilterEditType = FilterEditType.CalendarDropDown;
			grdAllRecords.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[11].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[11].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[12].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].Caption = "STR Status";
			grdAllRecords.RootTable.Columns[1].Caption = "Master STR #";
			grdAllRecords.RootTable.Columns[2].Caption = "STR #";
			grdAllRecords.RootTable.Columns[5].Caption = "Ordered Qty";
			grdAllRecords.RootTable.Columns[6].Caption = "Dispatched Qty";
			grdAllRecords.RootTable.Columns[7].Caption = "Received Qty";
			grdAllRecords.RootTable.Columns[8].Caption = "Issued Date";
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

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnExport.Enabled = true;
				UiCtrlGridBar1.btnCSV.Enabled = true;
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
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()], "");
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()], "");
			ddlDispatchShopFilter.ValueMember = "shop ID";
			ddlDispatchShopFilter.DisplayMember = "Shop Name";
			ddlDispatchShopFilter.DataSource = filterDataFromDataTable;
			ddlReceiveShopFilter.ValueMember = "shop ID";
			ddlReceiveShopFilter.DisplayMember = "Shop Name";
			ddlReceiveShopFilter.DataSource = filterDataFromDataTable2;
			FillStatusList();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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

	private void FillStatusList()
	{
		try
		{
			STRProcessDAL_1 sTRProcessDAL_ = new STRProcessDAL_1();
			string strWhereClause = " WHERE Group_Type = 'Admin' ORDER BY sort_order, field_name ";
			DataTable statusList = sTRProcessDAL_.GetStatusList(strWhereClause);
			DataRow dataRow = statusList.NewRow();
			dataRow["STRStatus_id"] = 0;
			dataRow["field_name"] = ModUtlVariables.gstrComboZeroIndexString;
			statusList.Rows.InsertAt(dataRow, 0);
			ddlSTRStatusFilter.ValueMember = "STRStatus_id";
			ddlSTRStatusFilter.DisplayMember = "field_name";
			ddlSTRStatusFilter.DataSource = statusList;
			ddlSTRStatusFilter.SelectedIndex = 1;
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

	private void frmSTRPopUp_KeyDown(object sender, KeyEventArgs e)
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSTRPopUp_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmMasterSTROneToOne.Name);
			FillCombos();
			chkIsDateRangeForFilter.Checked = true;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			btnSearch.PerformClick();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (chkIsDateRangeForFilter.Checked && DateTime.Compare(dtpStartDate.Value.Date, dtpEndDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpEndDate.Focus();
				return;
			}
			string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" SELECT tblStrs.str_id [STR ID], tblStrs.str_master_id [Master STR ID], tblStrs.str_number [STR Number],tblDefShops.shop_name AS [Dispatched Shop], tblDefShops1.shop_name AS [Received Shop], Qty.Order_Qty [Order Qty], Qty.Dispatch_Qty AS [Dispatch Qty],   Qty.Receive_Qty AS [Receive Qty], convert(datetime ,  left(tblStrs.issue_date , 11)) as [Issue Date],  tblStrs.str_status as [Str Status], tblStrs.str_mode [Str Mode],   tblStrs.Ref_No AS [Ref No], tblStrs.Comments as [Comments]   FROM tblStrs  INNER JOIN tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id INNER JOIN  tblDefShops tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id  INNER JOIN  (SELECT tblStrItems.str_id, SUM(str_quantity) AS Order_Qty, SUM(dispatch_quantity) AS Dispatch_Qty,  SUM(dispatch_quantity * ISNULL(product_price, 0)) AS Dispatch_Value, SUM(dispatch_quantity * ISNULL(cost_price, 0)) AS Dispatch_Cost_Value,  SUM(receive_quantity) AS Receive_Qty, SUM(receive_quantity * ISNULL(product_price, 0)) AS Receive_Value, SUM(receive_quantity * ISNULL(cost_price, 0)) AS Receive_Cost_Value  From tblStrItems inner join tblStrs ON tblStrItems.str_id = tblStrs.str_id  WHERE  (", Interaction.IIf(ddlSTRStatusFilter.SelectedIndex == 0, " tblStrs.str_status <> '' ", " tblStrs.str_status = '" + ddlSTRStatusFilter.Text + "'")), " )"));
			if (chkIsDateRangeForFilter.Checked)
			{
				text = text + " AND tblStrs.issue_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
			}
			text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(text + "  ", " GROUP BY tblStrItems.str_id) Qty ON tblStrs.str_id = Qty.str_id  "), " WHERE ("), Interaction.IIf(ddlSTRStatusFilter.SelectedIndex == 0, " tblStrs.str_status <> '' ", " tblStrs.str_status = '" + ddlSTRStatusFilter.Text + "'")), " )"));
			if (ddlDispatchShopFilter.SelectedIndex > 0)
			{
				text = text + " AND (tblStrs.dispatch_shop_id = " + ddlDispatchShopFilter.SelectedValue.ToString() + ")";
			}
			if (ddlReceiveShopFilter.SelectedIndex > 0)
			{
				text = text + " AND (tblStrs.receive_shop_id = " + ddlReceiveShopFilter.SelectedValue.ToString() + ")";
			}
			if (chkIsDateRangeForFilter.Checked)
			{
				text = text + " AND tblStrs.issue_date BETWEEN '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpEndDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'";
			}
			text += " ORDER BY tblStrs.str_master_id DESC, tblStrs.str_number DESC ";
			DataTable all = new STRProcessDAL_1().GetAll(text);
			grdAllRecords.DataSource = all;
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

	private void chkIsDateRangeForFilter_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkIsDateRangeForFilter.Checked)
			{
				dtpStartDate.Enabled = true;
				dtpEndDate.Enabled = true;
			}
			else
			{
				dtpStartDate.Enabled = false;
				dtpEndDate.Enabled = false;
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

	private void ddlDispatchShopFilter_DropDownClosed(object sender, EventArgs e)
	{
		try
		{
			int num = Conversions.ToInteger(ddlDispatchShopFilter.SelectedValue);
			int num2 = Conversions.ToInteger(ddlReceiveShopFilter.SelectedValue);
			if (num != 0)
			{
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("[Shop ID] not in (", ddlDispatchShopFilter.SelectedValue), ")")));
				ddlReceiveShopFilter.DataSource = filterDataFromDataTable;
				ddlReceiveShopFilter.DisplayMember = "Shop";
				ddlReceiveShopFilter.ValueMember = "Shop ID";
				if ((num == num2) & (ddlReceiveShopFilter.Items.Count > 1))
				{
					ddlReceiveShopFilter.SelectedIndex = 1;
				}
				else
				{
					ddlReceiveShopFilter.SelectedValue = num2;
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

	private void btnReports_ButtonClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record not found.");
				return;
			}
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			if (Operators.CompareString(toolStripMenuItem.Name, btnSTRPortraitPrint.Name, TextCompare: false) == 0)
			{
				Hashtable hashtable = new Hashtable();
				hashtable.Add("ReportPath", "\\Inventory Reports\\rptSTRDetailProduction.rpt");
				if (File.Exists(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(ModUtlVariables.gstrReportPath + "\\Production\\Shop Logos\\", grdAllRecords.CurrentRow.Cells[3].Value), ".JPG"))))
				{
					hashtable.Add("LogoPath", Operators.ConcatenateObject(Operators.ConcatenateObject(ModUtlVariables.gstrReportPath + "\\Production\\Shop Logos\\", grdAllRecords.CurrentRow.Cells[3].Value), ".jpg"));
				}
				else
				{
					hashtable.Add("LogoPath", "");
				}
				hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
				hashtable.Add("pm_CompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
				if (grdAllRecords.RecordCount > 0)
				{
					hashtable.Add("@Str_Id", RuntimeHelpers.GetObjectValue(grdAllRecords.CurrentRow.Cells[0].Value));
				}
				else
				{
					hashtable.Add("@Str_Id", 0);
				}
				hashtable.Add("blnEnablePointInQty", Conversion.Val(global::Utility.Utility.gintQtyRound));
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
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
			}
			else if (Operators.CompareString(toolStripMenuItem.Name, btnSTRLandscapePrint.Name, TextCompare: false) == 0)
			{
				if (grdAllRecords.RowCount <= 0)
				{
					GenerateInvoice(0);
				}
				else
				{
					GenerateInvoice(Conversions.ToInteger(grdAllRecords.CurrentRow.Cells[0].Value));
				}
				Hashtable hashtable2 = new Hashtable();
				hashtable2.Add("ReportPath", "\\Inventory Reports\\rptSTRLandscapeDetailProduction.rpt");
				if (File.Exists(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(ModUtlVariables.gstrReportPath + "\\Production\\Shop Logos\\", grdAllRecords.CurrentRow.Cells[3].Value), ".JPG"))))
				{
					hashtable2.Add("LogoPath", Operators.ConcatenateObject(Operators.ConcatenateObject(ModUtlVariables.gstrReportPath + "\\Production\\Shop Logos\\", grdAllRecords.CurrentRow.Cells[3].Value), ".jpg"));
				}
				else
				{
					hashtable2.Add("LogoPath", "");
				}
				hashtable2.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
				hashtable2.Add("pm_CompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
				hashtable2.Add("blnEnablePointInQty", Conversion.Val(global::Utility.Utility.gintQtyRound));
				if (mobjControlList["btnPrint"] == null)
				{
					hashtable2.Add("PrintRights", "False");
				}
				else
				{
					hashtable2.Add("PrintRights", "True");
				}
				if (mobjControlList["btnExport"] == null)
				{
					hashtable2.Add("ExportRights", "False");
				}
				else
				{
					hashtable2.Add("ExportRights", "True");
				}
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable2);
				rptViewer rptViewer3 = new rptViewer();
				rptViewer3.Text = Text;
				rptViewer3.Show();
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

	public void GenerateInvoice(int strId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction trans = sqlConnection.BeginTransaction();
		string text = "0";
		checked
		{
			try
			{
				string[] array = new string[16];
				double[] array2 = new double[16];
				string text2 = "";
				DALReports dALReports = new DALReports();
				string commandText = "select Count(*) from dbo.sysobjects where id = object_id(N'[dbo].[tblTempStr]') and OBJECTPROPERTY(id, N'IsUserTable') = 1";
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
				if (num != 1)
				{
					commandText = " CREATE TABLE [dbo].[tblTempStr] ( [str_master_id] [numeric](18, 4)   NULL , [str_number] [numeric](18, 4) NULL , [str_master_name] [nvarchar](100)   NULL , [ProductNumber] [nvarchar] (50) NULL , [item_name] [nvarchar] (50)   NULL , [CombName] [nvarchar] (50)   NULL , [SizeCode] [nvarchar] (50)   NULL , [CombCode] [nvarchar] (250)   NULL , [SizeName] [nvarchar] (100)   NULL , [str_quantity] [numeric](18, 4)   NULL , [issue_date] [datetime]   NULL , [SrNo] [nvarchar] (100) NULL , [CategoryName] [nvarchar] (50)   NULL , [CategoryCode] [nvarchar] (50)   NULL , [UOMCode] [nvarchar] (50)   NULL , [UOMName] [nvarchar] (50)   NULL , [s1_Name] [nvarchar] (50)   NULL , [S1] [numeric](18, 4) NULL , [S2_Name] [nvarchar] (50)   NULL , [S2] [numeric](18, 4) NULL , [S3_Name] [nvarchar] (50)   NULL , [S3] [numeric](18, 4) NULL , [S4_Name] [nvarchar] (50)   NULL , [S4] [numeric](18, 4) NULL , [S5_Name] [nvarchar] (50)   NULL , [S5] [numeric](18, 4) NULL , [S6_Name] [nvarchar] (50)   NULL , [S6] [numeric](18, 4) NULL , [S7_Name] [nvarchar] (50)   NULL , [S7] [numeric](18, 4) NULL , [S8_Name] [nvarchar] (50)   NULL , [S8] [numeric](18, 4) NULL , [S9_Name] [nvarchar] (50)   NULL , [S9] [numeric](18, 4) NULL , [S10_Name] [nvarchar] (50)   NULL , [S10] [numeric](18, 4) NULL , [S11_Name] [nvarchar] (50)   NULL , [S11] [numeric](18, 4) NULL , [S12_Name] [nvarchar] (50)   NULL , [S12] [numeric](18, 4) NULL , [S13_Name] [nvarchar] (50)   NULL , [S13] [numeric](18, 4) NULL , [S14_Name] [nvarchar] (50)   NULL , [S14] [numeric](18, 4) NULL , [S15_Name] [nvarchar] (50)   NULL , [S15] [numeric](18, 4) NULL  ) ON [PRIMARY]";
					dALReports.ExecuteQuery(commandText);
				}
				text = "1";
				int num2 = 0;
				int num3;
				int num4;
				do
				{
					array[num2] = "";
					array2[num2] = 0.0;
					num2++;
					num3 = num2;
					num4 = 14;
				}
				while (num3 <= num4);
				text = "2";
				commandText = " SELECT DISTINCT tblDefSizes.field_Code, tblDefSizes.field_Name FROM tblDefSizes INNER JOIN  tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN tblStrItems ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN    tblStrs  ON tblStrItems.str_id = tblStrs.str_id   WHERE      (tblStrs.str_id= '" + Conversions.ToString(strId) + "') ORDER BY tblDefSizes.field_Code";
				DataTable dataTable = new DataTable();
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				sqlDataAdapter = null;
				text = "3";
				if (dataTable.Rows.Count != 0)
				{
					if (dataTable.Rows.Count > 15)
					{
						Interaction.MsgBox("Invalid Sizes Count  ! Sizes count should be less than 15", MsgBoxStyle.Information);
						return;
					}
					int num5 = dataTable.Rows.Count - 1;
					num2 = 0;
					while (true)
					{
						int num6 = num2;
						num4 = num5;
						if (num6 > num4)
						{
							break;
						}
						array[num2] = Conversions.ToString(dataTable.Rows[num2][0]);
						num2++;
					}
				}
				text = "4";
				commandText = "DELETE FROM tblTempStr";
				dALReports.ExecuteQuery(commandText);
				string selectCommandText = "Exec SP_GetSTRDetail '" + Conversions.ToString(strId) + "' ;";
				sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				DataTable dataTable2 = new DataTable();
				sqlDataAdapter.Fill(dataTable2);
				sqlDataAdapter = null;
				text = "5";
				int count = dataTable2.Columns.Count;
				int num7 = dataTable.Rows.Count - 1;
				int num8 = 0;
				int num10 = default(int);
				while (true)
				{
					int num9 = num8;
					num4 = num7;
					if (num9 > num4)
					{
						break;
					}
					DataColumn column = new DataColumn(Conversions.ToString(dataTable.Rows[num8]["field_Code"]), typeof(double));
					dataTable2.Columns.Add(column);
					num10 = num8 + 1;
					num8++;
				}
				text = "6";
				if (dataTable2.Rows.Count == 0)
				{
					return;
				}
				string value = "";
				string left = "";
				string left2 = "";
				string text3 = "";
				double num11 = 0.0;
				double num12 = 0.0;
				int num13 = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")));
				long num14 = 0L;
				long num15 = dataTable2.Rows.Count - 1;
				long num16 = num14;
				while (true)
				{
					long num17 = num16;
					long num18 = num15;
					if (num17 > num18)
					{
						break;
					}
					string[] array3 = dataTable2.Rows[(int)num16]["ProductNumber"].ToString().Split('-');
					if ((Operators.CompareString(left, array3[0], TextCompare: false) != 0 || Operators.CompareString(left2, dataTable2.Rows[(int)num16]["CombName"].ToString(), TextCompare: false) != 0) && 0 == 0)
					{
						value = Conversions.ToString(num16);
						left = array3[0];
						left2 = dataTable2.Rows[(int)num16]["CombName"].ToString();
						num11 = 0.0;
					}
					int num19 = dataTable2.Columns.Count - 1;
					int num20 = 0;
					while (true)
					{
						int num21 = num20;
						num4 = num19;
						if (num21 > num4)
						{
							break;
						}
						if (Operators.CompareString(dataTable2.Rows[(int)num16]["SizeCode"].ToString(), dataTable2.Columns[num20].ColumnName.ToString(), TextCompare: false) == 0)
						{
							dataTable2.Rows[Conversions.ToInteger(value)][num20] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(dataTable2.Rows[(int)num16]["str_quantity"].ToString(), "", TextCompare: false) == 0, 0, dataTable2.Rows[(int)num16]["str_quantity"].ToString()));
						}
						num20++;
					}
					num16++;
				}
				text = "7";
				count--;
				int num22 = dataTable2.Rows.Count - 1;
				int num23 = 0;
				while (true)
				{
					int num24 = num23;
					num4 = num22;
					if (num24 > num4)
					{
						break;
					}
					int num25 = 0;
					int num26 = count + 1;
					int num27 = count + num10;
					int num28 = num26;
					while (true)
					{
						int num29 = num28;
						num4 = num27;
						if (num29 > num4)
						{
							break;
						}
						array[num25] = dataTable2.Columns[num28].Caption;
						array2[num25] = Conversion.Val(dataTable2.Rows[num23][num28].ToString());
						num25++;
						num28++;
					}
					text = "8";
					int num30 = num25 + 1;
					while (true)
					{
						int num31 = num30;
						num4 = 15;
						if (num31 > num4)
						{
							break;
						}
						array[num30] = "";
						array2[num30] = 0.0;
						num30++;
					}
					text = "9";
					num11 = Convert.ToDouble(array2[0]) + Convert.ToDouble(array2[1]) + Convert.ToDouble(array2[2]) + Convert.ToDouble(array2[3]) + Convert.ToDouble(array2[4]) + Convert.ToDouble(array2[5]) + Convert.ToDouble(array2[6]) + Convert.ToDouble(array2[7]) + Convert.ToDouble(array2[8]) + Convert.ToDouble(array2[9]) + Convert.ToDouble(array2[10]) + Convert.ToDouble(array2[11]) + Convert.ToDouble(array2[12]) + Convert.ToDouble(array2[13]) + Convert.ToDouble(array2[14]);
					if (num11 != 0.0)
					{
						commandText = " insert into tblTempStr";
						commandText += "         (str_master_id, str_number,str_master_name, ProductNumber, item_name,CombName, SizeCode, CombCode, SizeName, str_quantity, issue_date, SrNo, CategoryName, CategoryCode, UOMCode, UOMName,s1_Name, s1, s2_name, s2, s3_name, s3, s4_name, s4, s5_name, s5, s6_name, s6, s7_name, s7, s8_name,";
						commandText += "         s8, s9_name, s9, s10_name, s10, s11_name, s11,  s12_name, s12, s13_name, s13, s14_name, s14, s15_name, s15)";
						commandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(commandText + " values     ('", dataTable2.Rows[num23]["str_master_id"]), "','"), dataTable2.Rows[num23]["str_number"]), "','"), dataTable2.Rows[num23]["str_name"].ToString()), "','"), dataTable2.Rows[num23]["ProductNumber"].ToString()), "','"), dataTable2.Rows[num23]["item_name"].ToString()), "','"), dataTable2.Rows[num23]["CombName"].ToString()), "','"), dataTable2.Rows[num23]["SizeCode"].ToString()), "','"), dataTable2.Rows[num23]["CombCode"].ToString()), "','"), dataTable2.Rows[num23]["SizeName"].ToString()), "','"), dataTable2.Rows[num23]["str_quantity"]), "','"), dataTable2.Rows[num23]["issue_date"]), "','"), dataTable2.Rows[num23]["SrNo"].ToString()), "','"), dataTable2.Rows[num23]["CategoryName"].ToString()), "','"), dataTable2.Rows[num23]["CategoryCode"].ToString()), "','"), dataTable2.Rows[num23]["UOMCode"].ToString()), "' "));
						commandText = commandText + " ,'" + dataTable2.Rows[num23]["UOMName"].ToString() + "','" + Strings.Replace(array[0], "'", "''") + "'," + Conversions.ToString(array2[0]) + ",'" + Strings.Replace(array[1], "'", "''") + "'," + Conversions.ToString(array2[1]) + ",'" + Strings.Replace(array[2], "'", "''") + "'";
						commandText = commandText + " ," + Conversions.ToString(array2[2]) + ",'" + Strings.Replace(array[3], "'", "''") + "'," + Conversions.ToString(array2[3]) + ",";
						commandText = commandText + " '" + Strings.Replace(array[4], "'", "''") + "'," + Conversions.ToString(array2[4]) + ",'" + Strings.Replace(array[5], "'", "''") + "'," + Conversions.ToString(array2[5]) + ",'" + Strings.Replace(array[6], "'", "''") + "'," + Conversions.ToString(array2[6]) + ",'" + Strings.Replace(array[7], "'", "''") + "'," + Conversions.ToString(array2[7]) + ",'" + Strings.Replace(array[8], "'", "''") + "'," + Conversions.ToString(array2[8]) + ",";
						commandText = commandText + " '" + Strings.Replace(array[9], "'", "''") + "'," + Conversions.ToString(array2[9]) + ",'" + Strings.Replace(array[10], "'", "''") + "'," + Conversions.ToString(array2[10]) + ",'" + Strings.Replace(array[11], "'", "''") + "'," + Conversions.ToString(array2[11]) + ",'" + Strings.Replace(array[12], "'", "''") + "'," + Conversions.ToString(array2[12]) + ",'" + Strings.Replace(array[13], "'", "''") + "'," + Conversions.ToString(array2[13]) + ",";
						commandText = commandText + " '" + Strings.Replace(array[14], "'", "''") + "'," + Conversions.ToString(array2[14]) + " )";
						dALReports.ExecuteQuery(commandText);
					}
					text = "10";
					num23++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message + "\r\nException at no : " + text);
				ProjectData.ClearProjectError();
			}
		}
	}
}
