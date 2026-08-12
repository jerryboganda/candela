using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmExcessPOReport : Form, IGeneral
{
	private enum EnumGridDetail
	{
		ProductItemId,
		ProductCode,
		ProductName,
		Colour,
		Size,
		PONo,
		PoRef,
		Rate,
		RetailPrice,
		Quantity,
		Amount,
		OrderQty,
		ReceiveQty,
		BillingRetailValue,
		UserType,
		ShopName,
		SupplierId,
		Supplier,
		Status
	}

	private enum EnumGridDetailColor
	{
		Colour,
		PONo,
		PoRef,
		Rate,
		RetailPrice,
		Quantity,
		Amount,
		OrderQty,
		ReceiveQty,
		BillingRetailValue,
		User_Type,
		shop_name,
		SupplierId,
		Supplier,
		Status
	}

	private enum EnumGridDetailSize
	{
		Size,
		PONo,
		PoRef,
		Rate,
		RetailPrice,
		Quantity,
		Amount,
		OrderQty,
		ReceiveQty,
		BillingRetailValue,
		user_type,
		Shop_name,
		SupplierId,
		Supplier,
		Status
	}

	private enum EnumGridDetailProductNo
	{
		ProductCode,
		PONo,
		PoRef,
		Rate,
		RetailPrice,
		Quantity,
		Amount,
		OrderQty,
		ReceiveQty,
		BillingRetailValue,
		userType,
		Shop_name,
		SupplierId,
		Supplier,
		Status
	}

	private enum EnumSummaryOption
	{
		No,
		Color,
		Size,
		ProductNo
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("tabReportCriteria")]
	private TabPage _tabReportCriteria;

	[AccessedThroughProperty("tabResult")]
	private TabPage _tabResult;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("grpBoxReportCriteria")]
	private GroupBox _grpBoxReportCriteria;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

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

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("lblReportName")]
	private Label _lblReportName;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("optLineItemColor")]
	private RadioButton _optLineItemColor;

	[AccessedThroughProperty("optDontSum")]
	private RadioButton _optDontSum;

	[AccessedThroughProperty("optSize")]
	private RadioButton _optSize;

	[AccessedThroughProperty("optProductNo")]
	private RadioButton _optProductNo;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnRefresh")]
	private Button _btnRefresh;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private string strSummaryOption;

	private bool blnDataLoaded;

	private DataTable dt;

	private bool datalogentery;

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage tabReportCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabReportCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabReportCriteria = value;
		}
	}

	internal virtual TabPage tabResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabResult = value;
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
			_lstShopInfo = value;
		}
	}

	internal virtual GroupBox grpBoxReportCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxReportCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxReportCriteria = value;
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
			uiCtrlReportTemplate.SelectIndexChangeEventHandler obj = UiCtrlReportTemplate1_SelectIndexChange;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange -= obj;
			}
			_UiCtrlReportTemplate1 = value;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange += obj;
			}
		}
	}

	internal virtual Label lblReportName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReportName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReportName = value;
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

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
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

	internal virtual RadioButton optLineItemColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _optLineItemColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optLineItemColor = value;
		}
	}

	internal virtual RadioButton optDontSum
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDontSum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optDontSum_CheckedChanged;
			if (_optDontSum != null)
			{
				_optDontSum.CheckedChanged -= value2;
			}
			_optDontSum = value;
			if (_optDontSum != null)
			{
				_optDontSum.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSize = value;
		}
	}

	internal virtual RadioButton optProductNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _optProductNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optProductNo = value;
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

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox1 = value;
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

	internal virtual Button btnRefresh
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefresh_Click;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click -= value2;
			}
			_btnRefresh = value;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click += value2;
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
			_cboSupplier = value;
		}
	}

	public frmExcessPOReport()
	{
		base.KeyDown += frmExcessPOReport_KeyDown;
		base.Load += frmExcessPOReport_Load;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
		blnDataLoaded = false;
		datalogentery = false;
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
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.tabReportCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.optLineItemColor = new System.Windows.Forms.RadioButton();
		this.optDontSum = new System.Windows.Forms.RadioButton();
		this.optSize = new System.Windows.Forms.RadioButton();
		this.optProductNo = new System.Windows.Forms.RadioButton();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpBoxReportCriteria = new System.Windows.Forms.GroupBox();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.tabResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnRefresh = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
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
		this.lblReportName = new System.Windows.Forms.Label();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.TabControl1.SuspendLayout();
		this.tabReportCriteria.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.grpBoxReportCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.tabResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabControl1.Controls.Add(this.tabReportCriteria);
		this.TabControl1.Controls.Add(this.tabResult);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(0, 37);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.TabControl1.Name = "TabControl1";
		System.Windows.Forms.TabControl tabControl3 = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(1028, 520);
		tabControl4.Size = size;
		this.TabControl1.TabIndex = 0;
		this.tabReportCriteria.Controls.Add(this.GroupBox12);
		this.tabReportCriteria.Controls.Add(this.btnGenerateReport);
		this.tabReportCriteria.Controls.Add(this.grpBoxReportCriteria);
		this.tabReportCriteria.Controls.Add(this.grpShopInfo);
		System.Windows.Forms.TabPage tabPage = this.tabReportCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabReportCriteria.Name = "tabReportCriteria";
		System.Windows.Forms.TabPage tabPage2 = this.tabReportCriteria;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tabReportCriteria;
		size = new System.Drawing.Size(1020, 494);
		tabPage3.Size = size;
		this.tabReportCriteria.TabIndex = 0;
		this.tabReportCriteria.Text = "Report Criteria";
		this.tabReportCriteria.UseVisualStyleBackColor = true;
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.chkProductGroup);
		this.GroupBox12.Controls.Add(this.optLineItemColor);
		this.GroupBox12.Controls.Add(this.optDontSum);
		this.GroupBox12.Controls.Add(this.optSize);
		this.GroupBox12.Controls.Add(this.optProductNo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox12;
		location = new System.Drawing.Point(5, 449);
		groupBox.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox12;
		size = new System.Drawing.Size(767, 38);
		groupBox2.Size = size;
		this.GroupBox12.TabIndex = 7;
		this.GroupBox12.TabStop = false;
		this.GroupBox12.Text = "Summary Option";
		this.GroupBox12.Visible = false;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(647, 15);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 12;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton = this.optLineItemColor;
		location = new System.Drawing.Point(399, 11);
		radioButton.Location = location;
		this.optLineItemColor.Name = "optLineItemColor";
		System.Windows.Forms.RadioButton radioButton2 = this.optLineItemColor;
		size = new System.Drawing.Size(112, 24);
		radioButton2.Size = size;
		this.optLineItemColor.TabIndex = 3;
		this.optLineItemColor.Text = "Line Item Color";
		this.optLineItemColor.UseVisualStyleBackColor = true;
		this.optDontSum.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optDontSum;
		location = new System.Drawing.Point(6, 11);
		radioButton3.Location = location;
		this.optDontSum.Name = "optDontSum";
		System.Windows.Forms.RadioButton radioButton4 = this.optDontSum;
		size = new System.Drawing.Size(118, 24);
		radioButton4.Size = size;
		this.optDontSum.TabIndex = 0;
		this.optDontSum.TabStop = true;
		this.optDontSum.Text = "Don't Sum";
		this.optDontSum.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optSize;
		location = new System.Drawing.Point(281, 11);
		radioButton5.Location = location;
		this.optSize.Name = "optSize";
		System.Windows.Forms.RadioButton radioButton6 = this.optSize;
		size = new System.Drawing.Size(112, 24);
		radioButton6.Size = size;
		this.optSize.TabIndex = 2;
		this.optSize.Text = "Size";
		this.optSize.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optProductNo;
		location = new System.Drawing.Point(147, 11);
		radioButton7.Location = location;
		this.optProductNo.Name = "optProductNo";
		System.Windows.Forms.RadioButton radioButton8 = this.optProductNo;
		size = new System.Drawing.Size(112, 24);
		radioButton8.Size = size;
		this.optProductNo.TabIndex = 1;
		this.optProductNo.Text = "Product No";
		this.optProductNo.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 453);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(238, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 6;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpBoxReportCriteria.Controls.Add(this.lblSupplier);
		this.grpBoxReportCriteria.Controls.Add(this.cboSupplier);
		this.grpBoxReportCriteria.Controls.Add(this.dtpToDate);
		this.grpBoxReportCriteria.Controls.Add(this.dtpFromDate);
		this.grpBoxReportCriteria.Controls.Add(this.ctrlProductSelection);
		this.grpBoxReportCriteria.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpBoxReportCriteria;
		location = new System.Drawing.Point(5, 2);
		groupBox3.Location = location;
		this.grpBoxReportCriteria.Name = "grpBoxReportCriteria";
		System.Windows.Forms.GroupBox groupBox4 = this.grpBoxReportCriteria;
		size = new System.Drawing.Size(767, 447);
		groupBox4.Size = size;
		this.grpBoxReportCriteria.TabIndex = 3;
		this.grpBoxReportCriteria.TabStop = false;
		System.Windows.Forms.Label label = this.lblSupplier;
		location = new System.Drawing.Point(6, 20);
		label.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label2 = this.lblSupplier;
		size = new System.Drawing.Size(51, 13);
		label2.Size = size;
		this.lblSupplier.TabIndex = 20;
		this.lblSupplier.Text = "Supplier";
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplier;
		location = new System.Drawing.Point(98, 16);
		comboBox.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplier;
		size = new System.Drawing.Size(356, 21);
		comboBox2.Size = size;
		this.cboSupplier.TabIndex = 9;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(588, 55);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 8;
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(462, 55);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(97, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 7;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 50);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 383);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox5 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 3);
		groupBox5.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox6 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 447);
		groupBox6.Size = size;
		this.grpShopInfo.TabIndex = 2;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj3 = this.lstShopInfo;
		location = new System.Drawing.Point(2, 19);
		obj3.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 414);
		obj4.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.tabResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPage4 = this.tabResult;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabResult.Name = "tabResult";
		System.Windows.Forms.TabPage tabPage5 = this.tabResult;
		margin = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = margin;
		System.Windows.Forms.TabPage tabPage6 = this.tabResult;
		size = new System.Drawing.Size(1020, 494);
		tabPage6.Size = size;
		this.tabResult.TabIndex = 1;
		this.tabResult.Text = "Result";
		this.tabResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnRefresh);
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.Controls.Add(this.ComboBox1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 488);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button3 = this.btnRefresh;
		location = new System.Drawing.Point(272, 23);
		button3.Location = location;
		this.btnRefresh.Name = "btnRefresh";
		System.Windows.Forms.Button button4 = this.btnRefresh;
		size = new System.Drawing.Size(61, 23);
		button4.Size = size;
		this.btnRefresh.TabIndex = 7;
		this.btnRefresh.Text = "Refresh";
		this.btnRefresh.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(110, 25);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(32, 13);
		label4.Size = size;
		this.Label1.TabIndex = 6;
		this.Label1.Text = "Filter:";
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.FormattingEnabled = true;
		this.ComboBox1.Items.AddRange(new object[3] { "Complete Data", "Show Excess", "Show Less" });
		System.Windows.Forms.ComboBox comboBox3 = this.ComboBox1;
		location = new System.Drawing.Point(148, 22);
		comboBox3.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox4 = this.ComboBox1;
		size = new System.Drawing.Size(120, 21);
		comboBox4.Size = size;
		this.ComboBox1.TabIndex = 5;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 53);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 429);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.CheckBox checkBox3 = this.chkProductDetail;
		location = new System.Drawing.Point(6, 22);
		checkBox3.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox4 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 18);
		checkBox4.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(370, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(635, 28);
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
		this.Panel1.TabIndex = 12;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.lblReportName.BackColor = System.Drawing.Color.Transparent;
		this.lblReportName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblReportName.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.lblReportName;
		location = new System.Drawing.Point(5, 4);
		label5.Location = location;
		this.lblReportName.Name = "lblReportName";
		System.Windows.Forms.Label label6 = this.lblReportName;
		size = new System.Drawing.Size(498, 24);
		label6.Size = size;
		this.lblReportName.TabIndex = 17;
		this.lblReportName.Text = "F-12 Excess Purchase [PO] Report";
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = null;
		this.UiCtrlReportTemplate1.Form = null;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(785, 30);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = null;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(239, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = null;
		this.UiCtrlReportTemplate1.TabIndex = 16;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 609);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.lblReportName);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmExcessPOReport";
		this.Text = "Excess Purchase [PO] Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabControl1.ResumeLayout(false);
		this.tabReportCriteria.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.GroupBox12.PerformLayout();
		this.grpBoxReportCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.tabResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				chkProductDetail.Checked = false;
				chkProductDetail.Enabled = false;
				if (Operators.CompareString(strSummaryOption, EnumSummaryOption.No.ToString(), TextCompare: false) == 0)
				{
					chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
					chkProductDetail.Enabled = true;
					chkProductDetail.Enabled = true;
					grdAllRecords.RootTable.Columns[0].Visible = false;
					grdAllRecords.RootTable.Columns[1].Caption = "Product Code";
					grdAllRecords.RootTable.Columns[2].Caption = "Product Name";
					grdAllRecords.RootTable.Columns[4].Caption = "Size";
					grdAllRecords.RootTable.Columns[3].Caption = "Color";
					grdAllRecords.RootTable.Columns[2].Visible = false;
					grdAllRecords.RootTable.Columns[4].Visible = false;
					grdAllRecords.RootTable.Columns[3].Visible = false;
					grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[9].Visible = true;
					grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[9].Position = grdAllRecords.RootTable.Columns[14].Position - 1;
					grdAllRecords.RootTable.Columns[13].Position = grdAllRecords.RootTable.Columns[14].Position - 1;
					grdAllRecords.RootTable.Columns[10].Position = grdAllRecords.RootTable.Columns[13].Position - 1;
					grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						grdAllRecords.RootTable.Columns[7].Visible = true;
						grdAllRecords.RootTable.Columns[10].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[7].Visible = false;
						grdAllRecords.RootTable.Columns[10].Visible = false;
					}
					grdAllRecords.RootTable.Columns[5].FormatString = "";
					grdAllRecords.RootTable.Columns[16].Visible = false;
					if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
					{
						grdAllRecords.RootTable.Groups.Clear();
						string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
						int num = array.Length - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 <= num4)
							{
								GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num2].ToString()]);
								gridEXGroup.GroupPrefix = string.Empty;
								grdAllRecords.RootTable.Groups.Add(gridEXGroup);
								grdAllRecords.RootTable.Columns[array[num2].ToString()].HideWhenGrouped = InheritableBoolean.True;
								num2++;
								continue;
							}
							break;
						}
					}
					else
					{
						grdAllRecords.RootTable.Groups.Clear();
					}
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[4].Visible = false;
						grdAllRecords.RootTable.Columns[3].Visible = false;
						grdAllRecords.RootTable.Columns[2].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[4].Visible = true;
						grdAllRecords.RootTable.Columns[3].Visible = true;
						grdAllRecords.RootTable.Columns[2].Visible = true;
					}
					try
					{
						datalogentery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					if (!datalogentery)
					{
						grdAllRecords.RootTable.Columns[14].Visible = true;
					}
				}
				else if (Operators.CompareString(strSummaryOption, EnumSummaryOption.Color.ToString(), TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[0].Caption = "Color";
					grdAllRecords.RootTable.Columns[0].Key = "field_name";
					grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[1].FormatString = "";
					grdAllRecords.RootTable.Columns[12].Visible = false;
					grdAllRecords.RootTable.Columns[5].Position = grdAllRecords.RootTable.Columns[10].Position - 1;
					grdAllRecords.RootTable.Columns[9].Visible = true;
					grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[9].Position = grdAllRecords.RootTable.Columns[10].Position - 1;
					grdAllRecords.RootTable.Columns[6].Position = grdAllRecords.RootTable.Columns[9].Position - 1;
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						grdAllRecords.RootTable.Columns[3].Visible = true;
						grdAllRecords.RootTable.Columns[6].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[3].Visible = false;
						grdAllRecords.RootTable.Columns[6].Visible = false;
					}
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[0].Visible = false;
					}
					else
					{
						grdAllRecords.RootTable.Columns[0].Visible = true;
					}
				}
				else if (Operators.CompareString(strSummaryOption, EnumSummaryOption.ProductNo.ToString(), TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[0].Caption = "Product Code";
					grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[5].Position = grdAllRecords.RootTable.Columns[10].Position - 1;
					grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[1].FormatString = "";
					grdAllRecords.RootTable.Columns[12].Visible = false;
					grdAllRecords.RootTable.Columns[5].Visible = true;
					grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[9].Position = grdAllRecords.RootTable.Columns[10].Position - 1;
					grdAllRecords.RootTable.Columns[6].Position = grdAllRecords.RootTable.Columns[9].Position - 1;
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						grdAllRecords.RootTable.Columns[3].Visible = true;
						grdAllRecords.RootTable.Columns[6].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[3].Visible = false;
						grdAllRecords.RootTable.Columns[6].Visible = false;
					}
				}
				else if (Operators.CompareString(strSummaryOption, EnumSummaryOption.Size.ToString(), TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[0].Caption = "Size";
					grdAllRecords.RootTable.Columns[0].Key = "field_name1";
					grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[5].Position = grdAllRecords.RootTable.Columns[10].Position - 1;
					grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[1].FormatString = "";
					grdAllRecords.RootTable.Columns[12].Visible = false;
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						grdAllRecords.RootTable.Columns[3].Visible = true;
						grdAllRecords.RootTable.Columns[6].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[3].Visible = false;
						grdAllRecords.RootTable.Columns[6].Visible = false;
					}
					grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[5].Visible = true;
					grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[9].Position = grdAllRecords.RootTable.Columns[10].Position - 1;
					grdAllRecords.RootTable.Columns[6].Position = grdAllRecords.RootTable.Columns[9].Position - 1;
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[0].Visible = false;
					}
					else
					{
						grdAllRecords.RootTable.Columns[0].Visible = true;
					}
				}
				chkProductDetail_CheckedChanged(null, null);
				UiCtrlGridBar1.txtGridTitle.Text = "Purchase Order Quantity Mismatch Report";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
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
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			lstShopInfo.ConfigureControl();
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ConfigureControl();
			DataTable all = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cboSupplier.DisplayMember = "Supplier Name";
			cboSupplier.ValueMember = "Supplier ID";
			cboSupplier.DataSource = all;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in all.Rows)
			{
				if (Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
				}
			}
			cboSupplier.AutoCompleteCustomSource = autoCompleteStringCollection;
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
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			blnDataLoaded = false;
			if (optLineItemColor.Checked)
			{
				strSummaryOption = EnumSummaryOption.Color.ToString();
			}
			else if (optProductNo.Checked)
			{
				strSummaryOption = EnumSummaryOption.ProductNo.ToString();
			}
			else if (optSize.Checked)
			{
				strSummaryOption = EnumSummaryOption.Size.ToString();
			}
			else
			{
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
				strSummaryOption = EnumSummaryOption.No.ToString();
			}
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			string text = ctrlProductSelection.WhereString.ToString();
			if (Operators.ConditionalCompareObjectGreater(cboSupplier.SelectedValue, 0, TextCompare: false))
			{
				text = Conversions.ToString(Operators.ConcatenateObject(text + " And F.supplier_id = ", cboSupplier.SelectedValue));
			}
			DataTable dataTable = GetRecords(strSummaryOption, lstShopInfo.SelectedIDs, text);
			grdAllRecords.DataSource = null;
			if (optDontSum.Checked && Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				Application.DoEvents();
				dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			grdAllRecords.DataSource = dataTable;
			Application.DoEvents();
			grdAllRecords.RetrieveStructure();
			if (grdAllRecords.RecordCount > 0)
			{
				blnDataLoaded = true;
				TabControl1.SelectTab(tabResult);
				Cursor = Cursors.Default;
				Application.DoEvents();
				ApplyGridSettings();
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			else
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
			}
			ReSetControls();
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
			Cursor = Cursors.Default;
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
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemReqValidation"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				return false;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) <= 0)
			{
				return true;
			}
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
			dtpFromDate.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
		ComboBox1.SelectedIndex = 0;
		dt = null;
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
		try
		{
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString(), true.ToString(), TextCompare: false) == 0)
			{
				GroupBox12.Visible = false;
			}
			else
			{
				GroupBox12.Visible = true;
			}
			chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"), "1", TextCompare: false) == 0)
			{
				grpShopInfo.Visible = false;
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
			else
			{
				grpShopInfo.Visible = true;
				lstShopInfo.ListItem.SelectedIndex = 0;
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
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
		finally
		{
			Cursor = Cursors.Default;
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

	private void frmExcessPOReport_KeyDown(object sender, KeyEventArgs e)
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

	private void frmExcessPOReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			ctrlProductSelection.lstLineItems.ListItem.SelectedIndex = 0;
			FillCombos();
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstShopInfo;
			UiCtrlReportTemplate1.Control = ctrlProductSelection;
			UiCtrlReportTemplate1.ConfigureControl();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = dtpToDate.Value.AddMonths(-1);
			}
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

	public DataTable GetRecords(string SummaryOption, string ShopId, string StrCriteria = "Nothing")
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlConnection connection = new SqlConnection(SQLHelper.CON_STR);
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = "Sp_ExcessPOReport";
			sqlCommand.Connection = connection;
			sqlCommand.CommandTimeout = 500;
			sqlCommand.Parameters.Add("@SummaryOption", SqlDbType.VarChar);
			sqlCommand.Parameters.Add("@ShopId", SqlDbType.NVarChar);
			sqlCommand.Parameters.Add("@StrCriteria", SqlDbType.NVarChar, 4000);
			sqlCommand.Parameters.Add("@StartDate", SqlDbType.NVarChar, 20);
			sqlCommand.Parameters.Add("@EndDate", SqlDbType.NVarChar, 20);
			sqlCommand.Parameters["@SummaryOption"].Value = SummaryOption;
			sqlCommand.Parameters["@ShopId"].Value = ShopId;
			sqlCommand.Parameters["@StrCriteria"].Value = StrCriteria;
			sqlCommand.Parameters["@StartDate"].Value = dtpFromDate.Value.ToString("yyyy-MM-dd");
			sqlCommand.Parameters["@EndDate"].Value = dtpToDate.Value.ToString("yyyy-MM-dd");
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			DataTable dataTable = new DataTable("GetRecords");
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(strSummaryOption, EnumSummaryOption.No.ToString(), TextCompare: false) == 0 && chkProductDetail.Enabled)
			{
				grdAllRecords.RootTable.Columns[2].Visible = chkProductDetail.Checked;
				grdAllRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
				grdAllRecords.RootTable.Columns[3].Visible = chkProductDetail.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString(), true.ToString(), TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[4].Visible = false;
					grdAllRecords.RootTable.Columns[3].Visible = false;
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				optDontSum.Checked = true;
				chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail")), true, false));
				return;
			}
			chkProductDetail.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkProductDetail.Name)["Key_Values"]);
			optDontSum.Checked = Conversions.ToBoolean(tbl.Rows.Find(optDontSum.Name)["Key_Values"]);
			optProductNo.Checked = Conversions.ToBoolean(tbl.Rows.Find(optProductNo.Name)["Key_Values"]);
			optSize.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSize.Name)["Key_Values"]);
			optLineItemColor.Checked = Conversions.ToBoolean(tbl.Rows.Find(optLineItemColor.Name)["Key_Values"]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optDontSum_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (optDontSum.Checked)
			{
				chkProductGroup.Visible = true;
			}
			else
			{
				chkProductGroup.Visible = false;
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

	private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
	{
		DataTable dataTable = (DataTable)grdAllRecords.DataSource;
		if (dataTable.Rows.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (ComboBox1.SelectedIndex == 0)
			{
				stringBuilder.AppendLine(" ");
			}
			else if (ComboBox1.SelectedIndex == 1)
			{
				stringBuilder.AppendLine(" [Excess PO Qty] > 0 ");
			}
			else if (ComboBox1.SelectedIndex == 2)
			{
				stringBuilder.AppendLine(" [Excess PO Qty] < 0 ");
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, stringBuilder.ToString());
			DataTable dataSource = filterDataFromDataTable.ToTable();
			grdAllRecords.DataSource = dataSource;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
	}

	private void btnRefresh_Click(object sender, EventArgs e)
	{
		if ((dt == null && grdAllRecords.RowCount > 0) ? true : false)
		{
			dt = (DataTable)grdAllRecords.DataSource;
		}
		if (dt != null && dt.Rows.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (ComboBox1.SelectedIndex == 0)
			{
				stringBuilder.AppendLine(" ");
			}
			else if (ComboBox1.SelectedIndex == 1)
			{
				stringBuilder.AppendLine(" [Excess PO Qty] > 0 ");
			}
			else if (ComboBox1.SelectedIndex == 2)
			{
				stringBuilder.AppendLine(" [Excess PO Qty] < 0 ");
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dt, stringBuilder.ToString());
			DataTable dataSource = filterDataFromDataTable.ToTable();
			grdAllRecords.DataSource = dataSource;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
	}
}
