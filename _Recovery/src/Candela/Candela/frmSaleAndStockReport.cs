using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSaleAndStockReport : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	private NameValueCollection mobjControlList;

	private string strQry;

	private int intColCount;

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
			_lstShopInfo = value;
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
			_UiCtrlReportTemplate1 = value;
		}
	}

	public frmSaleAndStockReport()
	{
		base.Load += frmSaleAndStockReport_Load;
		base.KeyDown += rptSalesAndStock_Keydown;
		__ENCAddToList(this);
		strQry = string.Empty;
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
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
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
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Label2 = new System.Windows.Forms.Label();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.TabCategoryWiseSalesReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		System.Drawing.Point location = new System.Drawing.Point(6, 40);
		tabCategoryWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport2 = this.TabCategoryWiseSalesReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCategoryWiseSalesReport2.Margin = margin;
		this.TabCategoryWiseSalesReport.Name = "TabCategoryWiseSalesReport";
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport3 = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport3.Padding = location;
		this.TabCategoryWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport4 = this.TabCategoryWiseSalesReport;
		System.Drawing.Size size = new System.Drawing.Size(1028, 529);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 17;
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
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 422);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 29);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.chkProductGroup);
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 410);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(6, 382);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 10;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 8);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = false;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = false;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 358);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(767, 64);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(248, 43);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		System.DateTime value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker3.Value = value;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(105, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker4.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker5.Size = size;
		this.dtpFromDate.TabIndex = 0;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFromDate;
		value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker6.Value = value;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(5, 64);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(767, 436);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.ctrlProductSelection.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = false;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 329);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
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
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 497);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 55);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 438);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 21);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1000, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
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
		location = new System.Drawing.Point(0, 568);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1041, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 18;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(978, 0);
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
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.UiCtrlReportTemplate1);
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(8, 8);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1025, 24);
		panel5.Size = size;
		this.Panel2.TabIndex = 19;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = null;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(783, 29);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = this.lstShopInfo;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(237, 21);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 20;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(3, 0);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(480, 24);
		label4.Size = size;
		this.Label2.TabIndex = 15;
		this.Label2.Text = "C-28 Assembly Sales And Stock Report";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1041, 618);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.Name = "frmSaleAndStockReport";
		this.Text = "C-28 Assembly Sales And Stock Report";
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmSaleAndStockReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			FillCombos();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date.AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstShopInfo;
			UiCtrlReportTemplate1.StartDateTimePicker = dtpFromDate;
			UiCtrlReportTemplate1.EndDateTimePicker = dtpToDate;
			UiCtrlReportTemplate1.Control = ctrlProductSelection;
			UiCtrlReportTemplate1.ConfigureControl();
			KeyPreview = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ShowResult()
	{
		checked
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				string text = "";
				DALReports dALReports = new DALReports();
				if (!IsValidate())
				{
					return;
				}
				Cursor = Cursors.WaitCursor;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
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
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				text = "Select case when isassortmentenabled=1 then Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else Product_number end AS Code, ";
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text + "  tblDefProducts.item_name [Item Name], tblDefCombinitions.field_code Comb,  tblDefSizes.field_code [Size], ", " SUM(ISNULL(SalesQty, 0)) AS Sales,  SUM(ISNULL(SalesAmount, 0) - (ISNULL(Discount,0) + ISNULL(Mem_Discount,0) + ISNULL(mark_discount,0) - ISNULL(adjustment_amount,0))) as SaleValue, tblDefProductPrice.product_price Price, Shop_code as shop_name, Shop_ID, tblProductItem.Product_Item_ID   "), " ,case when tblDefProducts.Basic_designed = 1 then case when isassortmentenabled=1 then Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code + ' (' + tblDefProducts.item_name + ')'  else Product_number + ' (' + tblDefProducts.item_name + ')'  end else Child.item_name  end As childCode,IsNull(AssemQuantity,0) As Pur_Con_factor,tblDefProducts.product_id "), " FROM  dbo.tblDefProducts INNER JOIN   dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN  "), " dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  "), " dbo.tblDefLineItems ON dbo.tblDefProducts.line_item_id = dbo.tblDefLineItems.line_item_id INNER JOIN  "), " dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN "), " dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id "), " left outer JOIN  (SELECT tblDefShops.Shop_ID, '[' + tblDefShops.shop_code + ']   ' + tblDefShops.Shop_Name as Shop_Name,tblDefShops.shop_code, dbo.tblSalesLineItems.Product_Item_ID, ISNULL(dbo.tblSalesLineItems.qty, 0) AS SalesQty,  "), " dbo.tblSalesLineItems.qty * dbo.tblSalesLineItems.Unit_price AS SalesAmount, ISNULL(dbo.tblSalesLineItems.product_discount_amount, 0)  "), " * ISNULL(dbo.tblSalesLineItems.qty, 0) AS Discount,   "), " case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0) AS Mem_Discount, ISNULL(dbo.tblSalesLineItems.product_mkt_Discount, 0) AS mark_discount,  "), " ISNULL(dbo.tblSalesLineItems.product_adj_Discount, 0) AS adjustment_amount "), " FROM          dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND  "), " dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id inner join tbldefshops on tblsales.shop_id = tbldefshops.shop_id "), " WHERE     (dbo.tblSales.sale_date between '"), dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00")), "' AND '"), dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59")), "') "), " "), Interaction.IIf(Operators.CompareString(lstShopInfo.SelectedIDs, "", TextCompare: false) == 0, "", "  AND tblSales.shop_id IN (" + lstShopInfo.SelectedIDs + ") ")), " ) S ON   "), " dbo.tblProductItem.Product_Item_ID = S.Product_Item_ID "));
				Application.DoEvents();
				text += " left outer join (select case when isassortmentenabled=1 then Product_number + '-' + S.field_code + '-' + c.field_code else Product_number end + ' (' + item_name + ')' AS Item_Name, assem.product_item_id_part, assem.product_Item_Id_Assembly as Product_Item_id,assem.Quantity as AssemQuantity from tbldefproducts P inner join tblproductitem pi on p.product_id = pi.product_id inner join tblDefProductAssembly assem on assem.product_item_id_part = pi.product_item_id  INNER JOIN   tblDefSizes S ON pi.Size_ID = s.size_id INNER JOIN   tblDefLineItems l ON P.line_item_id = l.line_item_id INNER JOIN   dbo.tblDefCombinitions c on pi.Combinition_id = c.combinition_id ) Child on Child.Product_Item_id = tblProductItem.Product_Item_Id  ";
				text += $"Where {ctrlProductSelection.WhereString} ";
				text += " and tblDefProductPrice.End_DAte is null ";
				text += " GROUP BY Product_number, tblDefProducts.item_name, tblDefSizes.field_code, tblDefCombinitions.field_code, tblDefProductPrice.product_price, Shop_code, shop_id, tblProductItem.Product_Item_ID ,isassortmentenabled,tblDefProducts.Basic_designed,child.item_name,tblDefProducts.Pur_Con_factor,AssemQuantity,tblDefProducts.product_id";
				Application.DoEvents();
				text += " order by tblProductItem.Product_Item_ID, Shop_ID";
				if (dataTable.Rows.Count > 0)
				{
					dataTable.Rows.Clear();
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				dataTable = dALReports.GetDataTable(text);
				if (chkProductGroup.Checked && Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable = ModUtlGlobalFunctions.MergeProductBasedAttribute(dataTable, "Product_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				MyProject.Forms.MDIParent1.mdiProgressBar.Minimum = 0;
				text = "";
				DataSet dataSet = new DataSet();
				dataSet.Tables.Add(dataTable);
				DataTable dataTable3 = new DataTable();
				if (dataTable.Rows.Count > 0)
				{
					Application.DoEvents();
					string text2 = "";
					text2 = "All";
					text = "Exec SP_Get_ItemClosingBalance_MultipleShops '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59', '" + lstShopInfo.SelectedIDs + "'," + Conversions.ToString(lstShopInfo.ListItem.SelectedItems.Count) + ", '" + text2 + "', 'False' ";
					if (dataTable3.Rows.Count > 0)
					{
						dataTable3.Rows.Clear();
					}
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					dataTable3 = dALReports.GetDataTable(text);
					dataSet.Tables.Add(dataTable3);
					DataRelation relation = new DataRelation("MyRelation", dataTable.Columns["Product_Item_ID"], dataTable3.Columns["Product_Item_ID"], createConstraints: false);
					dataSet.Relations.Add(relation);
					int num = lstShopInfo.ListItem.SelectedItems.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						Application.DoEvents();
						DataColumn dataColumn = new DataColumn();
						dataColumn.DataType = typeof(double);
						DataColumn dataColumn2 = new DataColumn();
						dataColumn2.DataType = typeof(double);
						dataColumn.Caption = "Sale Qty";
						dataColumn2.Caption = "Sale Value";
						Application.DoEvents();
						if (!dataTable.Columns.Contains(((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-Qty"))
						{
							dataColumn.ColumnName = ((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-Qty";
							dataTable.Columns.Add(dataColumn);
						}
						DataColumn dataColumn3 = new DataColumn();
						dataColumn3.DataType = typeof(double);
						dataColumn3.ColumnName = "UnitSaleQty";
						dataTable.Columns.Add(dataColumn3);
						Application.DoEvents();
						if (!dataTable.Columns.Contains(((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-Val"))
						{
							dataColumn2.ColumnName = ((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-Val";
							dataTable.Columns.Add(dataColumn2);
						}
						Application.DoEvents();
						DataColumn dataColumn4 = new DataColumn();
						dataColumn4.DataType = typeof(double);
						DataColumn dataColumn5 = new DataColumn();
						dataColumn5.DataType = typeof(double);
						dataColumn4.Caption = "Stock";
						dataColumn5.Caption = "Stock Value";
						if (!dataTable.Columns.Contains(((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-ST Qty"))
						{
							Application.DoEvents();
							dataColumn4.ColumnName = ((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-ST Qty";
							dataTable.Columns.Add(dataColumn4);
						}
						DataColumn dataColumn6 = new DataColumn();
						dataColumn6.ColumnName = "UnitStock";
						dataColumn6.DataType = typeof(double);
						dataTable.Columns.Add(dataColumn6);
						if (!dataTable.Columns.Contains(((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-ST Val"))
						{
							Application.DoEvents();
							dataColumn5.ColumnName = ((DataRowView)lstShopInfo.ListItem.SelectedItems[num2])[0].ToString() + "-ST Val";
							dataTable.Columns.Add(dataColumn5);
						}
						num2++;
					}
					string value = "";
					string left = "";
					string left2 = "";
					string left3 = "";
					string text3 = "";
					Application.DoEvents();
					DataTable dataTable4 = new DataTable();
					int num5 = 5;
					int num6 = dataTable.Columns.IndexOf("Product_Item_ID") + 1;
					frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable.Rows.Count, "Processing Grid for " + Conversions.ToString(dataTable.Rows.Count) + " Records");
					int num7 = dataTable.Rows.Count - 1;
					num2 = 0;
					while (true)
					{
						int num8 = num2;
						int num4 = num7;
						if (num8 > num4)
						{
							break;
						}
						Application.DoEvents();
						Application.DoEvents();
						frmProgressBar_Dynamic2.PB.Value++;
						frmProgressBar_Dynamic2.lblStatus.Text = "Processing  " + Conversions.ToString(num2 + 1) + " Records of " + Conversions.ToString(dataTable.Rows.Count);
						if (!((Operators.CompareString(left, dataTable.Rows[num2]["Code"].ToString(), TextCompare: false) == 0) & (Operators.CompareString(left2, dataTable.Rows[num2]["Comb"].ToString(), TextCompare: false) == 0) & (Operators.CompareString(left3, dataTable.Rows[num2]["Size"].ToString(), TextCompare: false) == 0)))
						{
							Application.DoEvents();
							value = Conversions.ToString(num2);
							left = dataTable.Rows[num2]["Code"].ToString();
							left2 = dataTable.Rows[num2]["Comb"].ToString();
							left3 = dataTable.Rows[num2]["Size"].ToString();
							text3 = dataTable.Rows[num2]["Shop_Name"].ToString();
						}
						int num9 = dataTable.Columns.Count - 1;
						int num10 = num6;
						while (true)
						{
							int num11 = num10;
							num4 = num9;
							if (num11 > num4)
							{
								break;
							}
							Application.DoEvents();
							if (Operators.CompareString(dataTable.Rows[num2]["Shop_Name"].ToString(), Strings.Mid(dataTable.Columns[num10].ColumnName, 1, Strings.Len(dataTable.Columns[num10].ColumnName) - 4), TextCompare: false) == 0)
							{
								Application.DoEvents();
								if (Operators.CompareString(Strings.Right(dataTable.Columns[num10].ColumnName, 3), "Qty", TextCompare: false) == 0)
								{
									dataTable.Rows[Conversions.ToInteger(value)][num10] = dataTable.Rows[num2]["Sales"].ToString();
									dataTable.Rows[Conversions.ToInteger(value)]["UnitSaleQty"] = Operators.MultiplyObject(dataTable.Rows[num2]["Sales"].ToString(), Interaction.IIf(Conversions.ToDouble(dataTable.Rows[num2]["Pur_Con_factor"].ToString()) == 0.0, 1, dataTable.Rows[num2]["Pur_Con_factor"].ToString()));
								}
								else if (Operators.CompareString(Strings.Right(dataTable.Columns[num10].ColumnName, 3), "Val", TextCompare: false) == 0)
								{
									dataTable.Rows[Conversions.ToInteger(value)][num10] = dataTable.Rows[num2]["SaleValue"].ToString();
								}
							}
							if ((Operators.CompareString(Strings.Right(dataTable.Columns[num10].ColumnName, 6), "ST Qty", TextCompare: false) == 0) | (Operators.CompareString(Strings.Right(dataTable.Columns[num10].ColumnName, 6), "ST Val", TextCompare: false) == 0))
							{
								Application.DoEvents();
								DataRow[] array = dataTable3.Select(Conversions.ToString(Operators.ConcatenateObject("Product_Item_ID =", dataTable.Rows[num2]["Product_Item_ID"])));
								if (array.Length != 0)
								{
									DataRow[] array2 = array;
									foreach (DataRow dataRow in array2)
									{
										Application.DoEvents();
										if (Operators.CompareString(dataRow["Shop_Name"].ToString(), Strings.Mid(dataTable.Columns[num10].ColumnName, 1, Strings.Len(dataTable.Columns[num10].ColumnName) - 7), TextCompare: false) == 0)
										{
											if (Operators.CompareString(Strings.Right(dataTable.Columns[num10].ColumnName, 6), "ST Qty", TextCompare: false) == 0)
											{
												dataTable.Rows[Conversions.ToInteger(value)][num10] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])));
												dataTable.Rows[Conversions.ToInteger(value)]["UnitStock"] = Operators.MultiplyObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])), Interaction.IIf(Conversions.ToDouble(dataTable.Rows[num2]["Pur_Con_factor"].ToString()) == 0.0, 1, dataTable.Rows[num2]["Pur_Con_factor"].ToString()));
											}
											else if (Operators.CompareString(Strings.Right(dataTable.Columns[num10].ColumnName, 6), "ST Val", TextCompare: false) == 0)
											{
												dataTable.Rows[Conversions.ToInteger(value)][num10] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingValue"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingValue"])));
											}
										}
									}
								}
							}
							num10++;
						}
						Application.DoEvents();
						Application.DoEvents();
						num2++;
					}
					frmProgressBar_Dynamic2.lblStatus.Text = "Grid Filing completed";
					frmProgressBar_Dynamic2.Dispose();
					Application.DoEvents();
					Application.DoEvents();
					dataTable.Columns.Remove("Shop_ID");
					dataTable.Columns.Remove("Sales");
					dataTable.Columns.Remove("SaleValue");
					dataTable.Columns.Remove("Shop_Name");
					Application.DoEvents();
					Application.DoEvents();
					DataTable dataTable5 = new DataTable();
					dataTable5 = dataTable.Clone();
					DataTable dataTable6 = new DataTable();
					dataTable6 = dataTable.Copy();
					Application.DoEvents();
					Application.DoEvents();
					grdAllRecords.DataSource = null;
					intColCount = dataTable5.Columns.Count;
					if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
					{
						Application.DoEvents();
						dataTable5 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable5, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
					}
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					grdAllRecords.DataSource = dataTable6;
					grdAllRecords.RetrieveStructure();
					if (dataTable != null)
					{
						if (dataTable.Rows.Count > 0)
						{
							TabCategoryWiseSalesReport.SelectTab(TabPgResult);
							Cursor = Cursors.Default;
							Application.DoEvents();
							Application.DoEvents();
							Application.DoEvents();
							ApplyGridSettings();
							UiCtrlGridBar1.txtGridTitle.Text = string.Format("Sales and stock Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
						}
						else
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
							Cursor = Cursors.Default;
						}
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					Cursor = Cursors.Default;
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			ShowResult();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.HeaderLines = 2;
				grdAllRecords.RootTable.Columns["Item Name"].Width = 210;
				grdAllRecords.RootTable.Columns["Code"].Width = 150;
				int num = 5;
				int num2 = 5;
				grdAllRecords.RootTable.Columns["Price"].FormatString = "n";
				int num3 = num2;
				int num4 = intColCount - 1;
				int num5 = num3;
				while (true)
				{
					int num6 = num5;
					int num7 = num4;
					if (num6 > num7)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num5].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[num5].TextAlignment = TextAlignment.Far;
					num5++;
				}
				grdAllRecords.RootTable.Columns[5].Visible = false;
				int num8 = num2;
				int num9 = intColCount - 1;
				num5 = num8;
				while (true)
				{
					int num10 = num5;
					int num7 = num9;
					if (num10 > num7)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num5].TotalFormatString = "";
					num5++;
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[1].Visible = true;
				}
				int num11 = 4;
				grdAllRecords.AllowDelete = InheritableBoolean.True;
				if (grdAllRecords.RecordCount > 0)
				{
					grdAllRecords.Row = 0;
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[2].Visible = false;
					grdAllRecords.RootTable.Columns[3].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[1].Visible = true;
					grdAllRecords.RootTable.Columns[2].Visible = true;
					grdAllRecords.RootTable.Columns[3].Visible = true;
				}
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num12 = array.Length - 1;
					int num13 = 0;
					while (true)
					{
						int num14 = num13;
						int num7 = num12;
						if (num14 <= num7)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num13].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup);
							grdAllRecords.RootTable.Columns[array[num13].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num13++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.RootTable.Groups.Clear();
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				num2 = 6;
				num2 = grdAllRecords.RootTable.Columns["Product_Item_ID"].Index + 2;
				if (grdAllRecords.RootTable.Columns.Count >= intColCount)
				{
					int num15 = num2 + 1;
					int num16 = intColCount - 1;
					num5 = num15;
					while (true)
					{
						int num17 = num5;
						int num7 = num16;
						if (num17 > num7)
						{
							break;
						}
						if ((num5 == num2 + 3) | (num5 == intColCount - 1))
						{
							grdAllRecords.RootTable.Columns[num5].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
							grdAllRecords.RootTable.Columns[num5].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "-###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
						}
						else
						{
							grdAllRecords.RootTable.Columns[num5].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "-###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
							grdAllRecords.RootTable.Columns[num5].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "-###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
						}
						num5++;
					}
				}
				if (grdAllRecords.RootTable.Columns.Count >= intColCount)
				{
					grdAllRecords.RootTable.Columns["Price"].FormatString = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))), "; "));
				}
				grdAllRecords.RootTable.Columns["Product_item_id"].FormatString = "";
				grdAllRecords.RootTable.Columns["Price"].Caption = "R Price";
				GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.Columns["childCode"]);
				gridEXGroup2.GroupPrefix = string.Empty;
				gridEXGroup2.HeaderCaption = "Child Code";
				grdAllRecords.RootTable.Groups.Add(gridEXGroup2);
				grdAllRecords.RootTable.Columns["childCode"].HideWhenGrouped = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns["Pur_Con_factor"].Visible = false;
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
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			lstShopInfo.ConfigureControl();
			ModUtlGlobalFunctions.proEnableShops(lstShopInfo);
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
		try
		{
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				result = false;
				return result;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
				result = false;
				return result;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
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

	private void rptSalesAndStock_Keydown(object sender, KeyEventArgs e)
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

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			btnFirst.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			btnLast.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
}
