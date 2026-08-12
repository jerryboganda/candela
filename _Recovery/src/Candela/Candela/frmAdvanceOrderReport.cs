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
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAdvanceOrderReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridAll
	{
		Shop,
		orderDate,
		OrderNo,
		RefNo,
		MemberName,
		MemberCode,
		ProductCode,
		OrderQty,
		SoldQty,
		BalanceQty,
		OrderAmount,
		SoldAmount,
		BalanceAmount,
		Status,
		Comments
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabAdvanceOrder")]
	private TabControl _tabAdvanceOrder;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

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

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("UiCtrlCustomerCode1")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode1;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("cmbStatus")]
	private ComboBox _cmbStatus;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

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

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("chkShowAmount")]
	private CheckBox _chkShowAmount;

	private NameValueCollection mobjControlList;

	internal virtual TabControl tabAdvanceOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabAdvanceOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabAdvanceOrder = value;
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
			EventHandler value2 = lstShopInfo_Load;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.Load -= value2;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.Load += value2;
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

	internal virtual uiCtrlGridBar UiCtrlGridBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar = value;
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

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlCustomerCode1 = value;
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

	internal virtual ComboBox cmbStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbStatus = value;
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

	internal virtual CheckBox chkShowAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowAmount_CheckedChanged;
			if (_chkShowAmount != null)
			{
				_chkShowAmount.CheckedChanged -= value2;
			}
			_chkShowAmount = value;
			if (_chkShowAmount != null)
			{
				_chkShowAmount.CheckedChanged += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmAdvanceOrderReport()
	{
		base.Load += frmAdvanceOrderReport_Load;
		base.KeyDown += frmAdvanceOrderReport_KeyDown;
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
		this.tabAdvanceOrder = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.UiCtrlCustomerCode1 = new Candela.uiCtrlCustomerCode();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.cmbStatus = new System.Windows.Forms.ComboBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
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
		this.Label3 = new System.Windows.Forms.Label();
		this.chkShowAmount = new System.Windows.Forms.CheckBox();
		this.tabAdvanceOrder.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.tabAdvanceOrder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tabAdvanceOrder.Controls.Add(this.TabPgCriteria);
		this.tabAdvanceOrder.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabControl = this.tabAdvanceOrder;
		System.Drawing.Point location = new System.Drawing.Point(8, 38);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.tabAdvanceOrder;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.tabAdvanceOrder.Name = "tabAdvanceOrder";
		System.Windows.Forms.TabControl tabControl3 = this.tabAdvanceOrder;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.tabAdvanceOrder.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.tabAdvanceOrder;
		System.Drawing.Size size = new System.Drawing.Size(1061, 536);
		tabControl4.Size = size;
		this.tabAdvanceOrder.TabIndex = 40;
		this.TabPgCriteria.Controls.Add(this.GroupBox2);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1053, 510);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(810, 3);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(237, 450);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 38;
		this.GroupBox2.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 11);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 433);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 39;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.Controls.Add(this.GroupBox1);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(801, 504);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 40;
		this.GroupBox3.TabStop = false;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(6, 155);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(789, 343);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 40;
		this.GroupBox1.TabStop = false;
		this.ctrlProductSelection.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 312);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox5.Controls.Add(this.GroupBox6);
		this.GroupBox5.Controls.Add(this.GroupBox7);
		this.GroupBox5.Controls.Add(this.GroupBox8);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(6, 10);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(789, 139);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 39;
		this.GroupBox5.TabStop = false;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.UiCtrlCustomerCode1);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox6;
		location = new System.Drawing.Point(16, 73);
		groupBox9.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox6;
		size = new System.Drawing.Size(218, 52);
		groupBox10.Size = size;
		this.GroupBox6.TabIndex = 41;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Customer No";
		this.UiCtrlCustomerCode1.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode1.Alternate_Card_No = null;
		this.UiCtrlCustomerCode1.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode2 = this.UiCtrlCustomerCode1;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		uiCtrlCustomerCode2.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode1.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode1.Card_Status = false;
		this.UiCtrlCustomerCode1.CustomerAddress = null;
		this.UiCtrlCustomerCode1.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode1.CustomerID = 0;
		this.UiCtrlCustomerCode1.CustomerName = null;
		this.UiCtrlCustomerCode1.CustomerTypeID = 0;
		this.UiCtrlCustomerCode1.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode1.EnableCustomerCardSecurity = false;
		this.UiCtrlCustomerCode1.EnableSecurity = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode3 = this.UiCtrlCustomerCode1;
		System.DateTime expiryDate = new System.DateTime(0L);
		uiCtrlCustomerCode3.ExpiryDate = expiryDate;
		this.UiCtrlCustomerCode1.FilterByShopID = 0;
		this.UiCtrlCustomerCode1.HaveEndDate = false;
		this.UiCtrlCustomerCode1.HelpKeyPressed = false;
		this.UiCtrlCustomerCode1.isCreditAllow = false;
		this.UiCtrlCustomerCode1.IsHomeDelivery = false;
		this.UiCtrlCustomerCode1.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode4 = this.UiCtrlCustomerCode1;
		location = new System.Drawing.Point(7, 21);
		uiCtrlCustomerCode4.Location = location;
		this.UiCtrlCustomerCode1.MAKCustomer_discount = 0.0;
		this.UiCtrlCustomerCode1.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode1.Mobile_Network = 0;
		this.UiCtrlCustomerCode1.MobilePhone = null;
		this.UiCtrlCustomerCode1.Name = "UiCtrlCustomerCode1";
		this.UiCtrlCustomerCode1.NICNO = null;
		this.UiCtrlCustomerCode1.NTNNO = null;
		card_Cash_Discount = (this.UiCtrlCustomerCode1.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode1.Pin_Code = null;
		this.UiCtrlCustomerCode1.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode1.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode1.ShowAddCustomer = false;
		this.UiCtrlCustomerCode1.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode1.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode5 = this.UiCtrlCustomerCode1;
		size = new System.Drawing.Size(205, 20);
		uiCtrlCustomerCode5.Size = size;
		this.UiCtrlCustomerCode1.TabIndex = 0;
		this.UiCtrlCustomerCode1.Tag = null;
		this.UiCtrlCustomerCode1.ValidateByIds = false;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.cmbStatus);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox7;
		location = new System.Drawing.Point(304, 17);
		groupBox11.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox7;
		size = new System.Drawing.Size(190, 45);
		groupBox12.Size = size;
		this.GroupBox7.TabIndex = 40;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Status";
		this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbStatus.FormattingEnabled = true;
		this.cmbStatus.Items.AddRange(new object[3] { "---Select---", "Open", "Close" });
		System.Windows.Forms.ComboBox comboBox = this.cmbStatus;
		location = new System.Drawing.Point(38, 16);
		comboBox.Location = location;
		this.cmbStatus.Name = "cmbStatus";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbStatus;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.cmbStatus.TabIndex = 36;
		this.GroupBox8.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox8.Controls.Add(this.dtpToDate);
		this.GroupBox8.Controls.Add(this.Label1);
		this.GroupBox8.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox8;
		location = new System.Drawing.Point(16, 17);
		groupBox13.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox8;
		size = new System.Drawing.Size(262, 45);
		groupBox14.Size = size;
		this.GroupBox8.TabIndex = 39;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(140, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(121, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(3, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(825, 459);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(225, 42);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 33;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabPgResult.Controls.Add(this.GroupBox10);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1053, 510);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox10.Controls.Add(this.chkShowAmount);
		this.GroupBox10.Controls.Add(this.grdAllRecords);
		this.GroupBox10.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox10;
		location = new System.Drawing.Point(5, 3);
		groupBox15.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox10;
		size = new System.Drawing.Size(1045, 504);
		groupBox16.Size = size;
		this.GroupBox10.TabIndex = 0;
		this.GroupBox10.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 48);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1030, 450);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar obj5 = this.UiCtrlGridBar;
		location = new System.Drawing.Point(119, 14);
		obj5.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj6 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(917, 28);
		obj6.Size = size;
		this.UiCtrlGridBar.TabIndex = 1;
		this.UiCtrlGridBar.TabStop = false;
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
		location = new System.Drawing.Point(0, 574);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1078, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 41;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(1021, 4);
		button3.Location = location;
		System.Windows.Forms.Button button4 = this.btnExit;
		margin = new System.Windows.Forms.Padding(2);
		button4.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button7.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button10.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button13.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button16.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button19.Margin = margin;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button21.Location = location;
		System.Windows.Forms.Button button22 = this.btnUpdate;
		margin = new System.Windows.Forms.Padding(2);
		button22.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button25.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button28.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button31.Margin = margin;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button32 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(11, 4);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1054, 31);
		panel5.Size = size;
		this.Panel2.TabIndex = 42;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(0, 3);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(558, 24);
		label4.Size = size;
		this.Label3.TabIndex = 9;
		this.Label3.Text = " C-02 Advance Order Report";
		System.Windows.Forms.CheckBox checkBox = this.chkShowAmount;
		location = new System.Drawing.Point(6, 19);
		checkBox.Location = location;
		this.chkShowAmount.Name = "chkShowAmount";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShowAmount;
		size = new System.Drawing.Size(107, 23);
		checkBox2.Size = size;
		this.chkShowAmount.TabIndex = 12;
		this.chkShowAmount.Text = "Show Amount";
		this.chkShowAmount.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1078, 629);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.tabAdvanceOrder);
		this.KeyPreview = true;
		this.Name = "frmAdvanceOrderReport";
		this.Text = "C-02 Advance Order Report";
		this.tabAdvanceOrder.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
		throw new NotImplementedException();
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
			lstShopInfo.ConfigureControl();
			ctrlProductSelection.ConfigureControl();
			ctrlProductSelection.lstLineItems.ListItem.SelectedIndex = 0;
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

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			string text = "SELECT  tblDefShops.shop_name As Shop,tblAdvanceOrder.order_date As [Order Date],tblAdvanceOrder.order_no AS [Order No],tblAdvanceOrder.order_ref_no As [Ref No],tblMemberInfo.member_name AS [Member Name],RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], CASE WHEN IsNull(tbldefLineItems.IsAssortmentEnabled, 0) = 0 THEN tblDefProducts.Product_number  else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end AS ProductCode,tblAdvanceOrderDetail.qty AS [Order Qty],isnull(SUM(tblSalesLineItems.qty),0) AS [Sold Qty],isnull(tblAdvanceOrderDetail.qty -  SUM(isnull(tblSalesLineItems.qty,0)),0) As BalanceQty, isnull(tblAdvanceOrderDetail.qty * tblAdvanceOrderDetail.unit_price,0) AS [Order Amount],isnull(SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price), 0) AS [Sold Amount],isnull(tblAdvanceOrderDetail.qty * tblAdvanceOrderDetail.unit_price,0) - isnull(SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price), 0) As [Balance Amount], Case order_Status When 0 Then 'Open' When 1 Then 'Close' End AS [Status],order_comment [Comments]  FROM tblAdvanceOrder Inner JOIN tblMemberInfo ON tblAdvanceOrder.Member_id = tblMemberInfo.member_id and tblAdvanceOrder.membershopID = tblMemberInfo.Shop_ID inner JOIN tblAdvanceOrderDetail ON tblAdvanceOrder.order_id = tblAdvanceOrderDetail.order_id  AND tblAdvanceOrderDetail.shop_id=tblAdvanceOrder.shop_id inner JOIN tblDefShops ON tblAdvanceOrder.shop_id = tblDefShops.shop_id inner join tblProductItem on tblProductItem.Product_Item_ID = tblAdvanceOrderDetail.product_Item_ID inner join tblDefProducts on tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefLineItems on tblDefProducts.Line_item_id = tblDefLineItems.Line_item_id inner join tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id and tblDefSizes.line_item_id = tblDefLineItems.line_item_id  Inner JOIN dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id and tblDefCombinitions.line_item_id = tblDefLineItems.line_item_id   left outer join tblSales on tblSales.AdvanceOrder_Id = tblAdvanceOrder.order_id and tblSales.shop_id = tblAdvanceOrder.shop_id left outer join tblSalesLineItems on tblSalesLineItems.sale_id = tblSales.sale_id and tblSales.shop_id = tblSalesLineItems.shop_id and tblSalesLineItems.Product_Item_ID = tblAdvanceOrderDetail.product_Item_ID  Where tblAdvanceOrder.shop_id IN (" + lstShopInfo.SelectedIDs + ") AND " + ctrlProductSelection.WhereString.Replace("AND tblDefProductPrice.end_date Is Null", "") + " And  tblAdvanceOrder.order_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' ";
			if (cmbStatus.SelectedIndex != 0)
			{
				text = ((cmbStatus.SelectedIndex != 1) ? (text + " and order_status = 1 ") : (text + " and order_status = 0 "));
			}
			if (UiCtrlCustomerCode1.CustomerID != 0)
			{
				text = text + " and tblAdvanceOrder.member_id = " + Conversions.ToString(UiCtrlCustomerCode1.CustomerID) + " and tblAdvanceOrder.memberShopId = " + Conversions.ToString(UiCtrlCustomerCode1.SelectedCustomerShopID) + "  ";
			}
			text += " GROUP BY tblAdvanceOrder.order_id, tblAdvanceOrder.order_date, tblAdvanceOrder.order_no, tblAdvanceOrder.order_ref_no, tblAdvanceOrder.member_id, tblMemberInfo.member_name , tblAdvanceOrder.due_Date,  tblDefLineItems.IsAssortmentEnabled,tblDefProducts.Product_number,tblDefSizes.field_code,tblDefCombinitions.field_code  ,tblAdvanceOrder.order_Status , tblDefShops.shop_name,tblAdvanceOrder.order_comment,tbladvanceorder.membershopID,tblDefShops.ShopMembershipCode,tblMemberInfo.member_no,tblMemberInfo.card_duplicate_no,tblAdvanceOrderDetail.qty,tblAdvanceOrderDetail.unit_price,tblSalesLineItems.Unit_price ORDER BY   tblDefShops.shop_name  , tblAdvanceOrder.order_id , tblAdvanceOrder.order_date";
			DataTable dataTable = new DALReports().GetDataTable(text);
			if (dataTable.Rows.Count > 0)
			{
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				chkShowAmount_CheckedChanged(chkShowAmount, null);
				UiCtrlGridBar.txtGridTitle.Text = string.Format("Advance Order Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
				tabAdvanceOrder.SelectedIndex = 1;
			}
			else
			{
				grdAllRecords.DataSource = dataTable;
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[0].Width = 200;
			grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[1].FilterRowComparison = ConditionOperator.Equal;
			grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[0].Visible = false;
			}
			grdAllRecords.AutoSizeColumns();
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

	private void chkShowAmount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount != 0)
			{
				grdAllRecords.RootTable.Columns[10].Visible = chkShowAmount.Checked;
				grdAllRecords.RootTable.Columns[11].Visible = chkShowAmount.Checked;
				grdAllRecords.RootTable.Columns[12].Visible = chkShowAmount.Checked;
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

	public void SetConfigurationBaseSetting()
	{
		throw new NotImplementedException();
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

	public void ReSetControls(string Condition = "")
	{
		throw new NotImplementedException();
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar.btnExport.Enabled = false;
				UiCtrlGridBar.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar.btnPrint.Enabled = false;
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

	public void FillModel(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void FunAddReportPramaters()
	{
		throw new NotImplementedException();
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void frmAdvanceOrderReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			cmbStatus.SelectedIndex = 0;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select a line item");
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				result = false;
				return result;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select a shop");
				lstShopInfo.ListItem.Focus();
				result = false;
				return result;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value) > 0)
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

	public bool Save(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool Delete(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public string FunAddReportCriteria()
	{
		throw new NotImplementedException();
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				GetAllRecords();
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

	private void frmAdvanceOrderReport_KeyDown(object sender, KeyEventArgs e)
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
			else
			{
				if (e.KeyCode == Keys.F2 || e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "C-11 Shop Sales Report");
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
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

	private void lstShopInfo_Load(object sender, EventArgs e)
	{
	}
}
