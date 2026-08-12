using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductSalesPurchaseHistory : Form, IGeneral, IReportsInterface
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabMemeberSalesandReceivable")]
	private TabControl _TabMemeberSalesandReceivable;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("grpLedger")]
	private GroupBox _grpLedger;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[AccessedThroughProperty("lblDateTo")]
	private Label _lblDateTo;

	[AccessedThroughProperty("lblDateFrom")]
	private Label _lblDateFrom;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("lblrptTitle")]
	private Label _lblrptTitle;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtBatchNo")]
	private TextBox _txtBatchNo;

	[AccessedThroughProperty("lblBatchNO")]
	private Label _lblBatchNO;

	[AccessedThroughProperty("chkPic")]
	private CheckBox _chkPic;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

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

	private DataTable dt;

	internal virtual TabControl TabMemeberSalesandReceivable
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabMemeberSalesandReceivable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabMemeberSalesandReceivable = value;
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

	internal virtual GroupBox grpLedger
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLedger;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grpLedger_Enter;
			if (_grpLedger != null)
			{
				_grpLedger.Enter -= value2;
			}
			_grpLedger = value;
			if (_grpLedger != null)
			{
				_grpLedger.Enter += value2;
			}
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

	internal virtual GroupBox grpDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDateRange = value;
		}
	}

	internal virtual Label lblDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateTo = value;
		}
	}

	internal virtual Label lblDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateFrom = value;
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

	internal virtual Label lblrptTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblrptTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblrptTitle_Click;
			if (_lblrptTitle != null)
			{
				_lblrptTitle.Click -= value2;
			}
			_lblrptTitle = value;
			if (_lblrptTitle != null)
			{
				_lblrptTitle.Click += value2;
			}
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

	internal virtual TextBox txtBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBatchNo = value;
		}
	}

	internal virtual Label lblBatchNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBatchNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBatchNO = value;
		}
	}

	internal virtual CheckBox chkPic
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPic = value;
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

	public frmProductSalesPurchaseHistory()
	{
		base.KeyDown += frmProductSalesPurchaseHistory_KeyDown;
		base.Load += frmProductSalesPurchaseHistory_Load;
		__ENCAddToList(this);
		dt = new DataTable();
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
		this.TabMemeberSalesandReceivable = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.grpLedger = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtBatchNo = new System.Windows.Forms.TextBox();
		this.lblBatchNO = new System.Windows.Forms.Label();
		this.chkPic = new System.Windows.Forms.CheckBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.lblDateTo = new System.Windows.Forms.Label();
		this.lblDateFrom = new System.Windows.Forms.Label();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.lblrptTitle = new System.Windows.Forms.Label();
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
		this.TabMemeberSalesandReceivable.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpLedger.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpDateRange.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabMemeberSalesandReceivable.Controls.Add(this.TabPgCriteria);
		System.Windows.Forms.TabControl tabMemeberSalesandReceivable = this.TabMemeberSalesandReceivable;
		System.Drawing.Point location = new System.Drawing.Point(2, 33);
		tabMemeberSalesandReceivable.Location = location;
		System.Windows.Forms.TabControl tabMemeberSalesandReceivable2 = this.TabMemeberSalesandReceivable;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabMemeberSalesandReceivable2.Margin = margin;
		this.TabMemeberSalesandReceivable.Name = "TabMemeberSalesandReceivable";
		System.Windows.Forms.TabControl tabMemeberSalesandReceivable3 = this.TabMemeberSalesandReceivable;
		location = new System.Drawing.Point(0, 0);
		tabMemeberSalesandReceivable3.Padding = location;
		this.TabMemeberSalesandReceivable.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabMemeberSalesandReceivable4 = this.TabMemeberSalesandReceivable;
		System.Drawing.Size size = new System.Drawing.Size(1024, 525);
		tabMemeberSalesandReceivable4.Size = size;
		this.TabMemeberSalesandReceivable.TabIndex = 18;
		this.TabPgCriteria.Controls.Add(this.grpLedger);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1016, 499);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.grpLedger.BackColor = System.Drawing.SystemColors.Control;
		this.grpLedger.Controls.Add(this.lstShopInfo);
		this.grpLedger.Controls.Add(this.GroupBox1);
		this.grpLedger.Controls.Add(this.btnGenerateReport);
		this.grpLedger.Controls.Add(this.grpDateRange);
		System.Windows.Forms.GroupBox groupBox = this.grpLedger;
		location = new System.Drawing.Point(5, 5);
		groupBox.Location = location;
		this.grpLedger.Name = "grpLedger";
		System.Windows.Forms.GroupBox groupBox2 = this.grpLedger;
		size = new System.Drawing.Size(1008, 488);
		groupBox2.Size = size;
		this.grpLedger.TabIndex = 0;
		this.grpLedger.TabStop = false;
		this.grpLedger.Text = "Filter Criteria";
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(770, 37);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 400);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 4;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox1.Controls.Add(this.txtBatchNo);
		this.GroupBox1.Controls.Add(this.lblBatchNO);
		this.GroupBox1.Controls.Add(this.chkPic);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 106);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(767, 337);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtBatchNo;
		location = new System.Drawing.Point(472, 39);
		textBox.Location = location;
		this.txtBatchNo.Name = "txtBatchNo";
		System.Windows.Forms.TextBox textBox2 = this.txtBatchNo;
		size = new System.Drawing.Size(106, 20);
		textBox2.Size = size;
		this.txtBatchNo.TabIndex = 3;
		this.lblBatchNO.AutoSize = true;
		System.Windows.Forms.Label label = this.lblBatchNO;
		location = new System.Drawing.Point(470, 23);
		label.Location = location;
		this.lblBatchNO.Name = "lblBatchNO";
		System.Windows.Forms.Label label2 = this.lblBatchNO;
		size = new System.Drawing.Size(52, 13);
		label2.Size = size;
		this.lblBatchNO.TabIndex = 11;
		this.lblBatchNO.Text = "Batch No";
		System.Windows.Forms.CheckBox checkBox = this.chkPic;
		location = new System.Drawing.Point(584, 39);
		checkBox.Location = location;
		this.chkPic.Name = "chkPic";
		System.Windows.Forms.CheckBox checkBox2 = this.chkPic;
		size = new System.Drawing.Size(177, 18);
		checkBox2.Size = size;
		this.chkPic.TabIndex = 10;
		this.chkPic.Text = "Show Product Picture";
		this.chkPic.UseVisualStyleBackColor = true;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 312);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(763, 445);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(239, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 2;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpDateRange.BackColor = System.Drawing.SystemColors.Control;
		this.grpDateRange.Controls.Add(this.lblDateTo);
		this.grpDateRange.Controls.Add(this.lblDateFrom);
		this.grpDateRange.Controls.Add(this.dtpToDate);
		this.grpDateRange.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.grpDateRange;
		location = new System.Drawing.Point(6, 30);
		groupBox5.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDateRange;
		size = new System.Drawing.Size(200, 70);
		groupBox6.Size = size;
		this.grpDateRange.TabIndex = 0;
		this.grpDateRange.TabStop = false;
		this.grpDateRange.Text = "Date Range";
		this.lblDateTo.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblDateTo;
		location = new System.Drawing.Point(7, 46);
		label3.Location = location;
		this.lblDateTo.Name = "lblDateTo";
		System.Windows.Forms.Label label4 = this.lblDateTo;
		size = new System.Drawing.Size(46, 13);
		label4.Size = size;
		this.lblDateTo.TabIndex = 2;
		this.lblDateTo.Text = "To Date";
		this.lblDateFrom.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblDateFrom;
		location = new System.Drawing.Point(7, 20);
		label5.Location = location;
		this.lblDateFrom.Name = "lblDateFrom";
		System.Windows.Forms.Label label6 = this.lblDateFrom;
		size = new System.Drawing.Size(56, 13);
		label6.Size = size;
		this.lblDateFrom.TabIndex = 0;
		this.lblDateFrom.Text = "From Date";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(90, 42);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 3;
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(90, 16);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 1;
		this.lblrptTitle.BackColor = System.Drawing.Color.Transparent;
		this.lblrptTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblrptTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label7 = this.lblrptTitle;
		location = new System.Drawing.Point(4, 2);
		label7.Location = location;
		this.lblrptTitle.Name = "lblrptTitle";
		System.Windows.Forms.Label label8 = this.lblrptTitle;
		size = new System.Drawing.Size(649, 24);
		label8.Size = size;
		this.lblrptTitle.TabIndex = 19;
		this.lblrptTitle.Text = "J-10 Product Sale Purchase Report";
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
		location = new System.Drawing.Point(2, 558);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 33;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(946, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 7;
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 609);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.lblrptTitle);
		this.Controls.Add(this.TabMemeberSalesandReceivable);
		this.KeyPreview = true;
		this.Name = "frmProductSalesPurchaseHistory";
		this.Text = "J-10 Product Sale Purchase History";
		this.TabMemeberSalesandReceivable.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpLedger.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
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
		try
		{
			lstShopInfo.ConfigureControl();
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
		try
		{
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				return false;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				lstShopInfo.ListItem.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return false;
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

	private void lblrptTitle_Click(object sender, EventArgs e)
	{
	}

	private void grpLedger_Enter(object sender, EventArgs e)
	{
	}

	private void ShowResult()
	{
		DataTable dataTable = new DataTable();
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		try
		{
			if (!IsValidate())
			{
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			string text = "SELECT tblDefLineItems.field_name AS [Line Item Name],tblDefProducts.Product_code, tblDefProducts.item_name AS [ProductName], tblDefSuppliers.field_name AS [SupplierName], tblSales.sale_date AS [Date Of Purchase/Sale], tblSales.adjustment_comments AS [comments], tblSalesLineItems.qty AS [Qty], '0' AS [Batch No],tblDefShops.shop_name,'Sale' AS Recognise, 0 AS CurrentStock, 0 AS Balance,tblProductItem.Product_Item_ID FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblSalesLineItems ON tblProductItem.Product_Item_ID = tblSalesLineItems.Product_Item_ID INNER JOIN tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id LEFT OUTER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id WHERE (tblDefProducts.product_life_type > 0 ) AND (tblSales.sale_date BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59") + "') AND (tblDefShops.shop_id IN (" + lstShopInfo.SelectedIDs + ")) AND " + ctrlProductSelection.WhereString + "";
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			text += "UNION ALL ";
			text += "SELECT     tblDefLineItems.field_name AS [Line Item Name], tblDefProducts.Product_code, tblDefProducts.item_name AS ProductName, tblDefSuppliers.field_name AS SupplierName, ";
			text += " tblSupplierInvoice.invoice_date AS [Date Of Purchase/Sale], tblDefLineItems.comments, tblProductionInventory.Purchase_qty AS Qty, tblSupplierInvoice.batch_no AS [Batch No], tblDefShops.shop_name, ";
			text += " 'Purchase' AS Recognise, 0 AS CurrentStock, 0 AS Balance, tblProductItem.Product_Item_ID ";
			text += " FROM         tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN ";
			text += " tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID INNER JOIN ";
			text += " tblSupplierInvoice ON tblSupplierInvoice.batch_no = tblProductionInventory.Batch_No AND tblSupplierInvoice.shop_id = tblProductionInventory.shop_id INNER JOIN tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id INNER JOIN ";
			text += " tblDefShops ON tblSupplierInvoice.shop_id = tblDefShops.shop_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ";
			text = text + "WHERE (tblDefProducts.product_life_type > 0 ) AND (tblSupplierInvoice.invoice_date BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00") + "' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59") + "') AND (tblDefShops.shop_id IN (" + lstShopInfo.SelectedIDs + ")) AND " + ctrlProductSelection.WhereString + "";
			Application.DoEvents();
			dt = new DALReports().GetDataTable(text.ToString());
			if (dt.Rows.Count > 0)
			{
				Application.DoEvents();
				dataTable = new ProductSalesPurchaseHistoryDAL().GetRecords(Conversions.ToDate(Conversions.ToString(dtpFromDate.Value.Date) + " 11:59:59 PM"), Conversions.ToInteger(lstShopInfo.ListItem.SelectedValue), ctrlProductSelection.WhereString.ToString());
				dataTable.Constraints.Add("ProductItemID", dataTable.Columns["Product_Item_ID"], primaryKey: true);
				foreach (DataRow row in dt.Rows)
				{
					DataRow dataRow2 = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(row["Product_Item_ID"]));
					if (dataRow2 != null && Operators.ConditionalCompareObjectEqual(row["Product_Item_ID"], dataRow2["Product_Item_ID"], TextCompare: false))
					{
						row["CurrentStock"] = RuntimeHelpers.GetObjectValue(dataRow2["closingstock"]);
						if (Operators.ConditionalCompareObjectEqual(row["Recognise"], "Sale", TextCompare: false))
						{
							row["Balance"] = Operators.SubtractObject(row["CurrentStock"], row["Qty"]);
						}
						else
						{
							row["Balance"] = Operators.AddObject(row["CurrentStock"], row["Qty"]);
						}
					}
				}
				Application.DoEvents();
				Application.DoEvents();
				dt.AcceptChanges();
				FunAddReportPramaters();
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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
			ModUtlGlobalFunctions.EndProgressBar(this);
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
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmProductSalesPurchaseHistory_KeyDown(object sender, KeyEventArgs e)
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

	private void frmProductSalesPurchaseHistory_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			FillCombos();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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

	public string FunAddReportCriteria()
	{
		string result = default(string);
		return result;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Stock Reports\\rptProductSalesPurchHistory.rpt");
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header");
			hashtable.Add("ShowHeader", RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(systemConfigurationValue, "", TextCompare: false) == 0, true, systemConfigurationValue)));
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			hashtable.Add("FromDate", dtpFromDate.Value.Date);
			hashtable.Add("ToDate", dtpToDate.Value.Date);
			global::Utility.Utility.gReportDataTable = dt;
			hashtable.Add("DataTable", global::Utility.Utility.gReportDataTable);
			if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList))
			{
				global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
			}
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

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
