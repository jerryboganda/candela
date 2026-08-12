using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmsalesByCompanyMonthly : Form, IGeneral, IReportsInterface
{
	public enum EnumGridDetail
	{
		tourcode,
		startdate,
		CompanyName,
		CompanyCode,
		CompanyCommissionAmount,
		LeaderCommissionAmount,
		GuideName,
		GuideCommissionAmount,
		DriverName,
		DriverCommissionAmount,
		VehicleNumber,
		TransportCommissionAmount,
		TransportCommissionClaimby,
		TotalNetSalesInTour,
		TotalTaxInTour,
		shopname
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabFilterReport")]
	private TabControl _TabFilterReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("UIHotelInfo")]
	private uiListControl _UIHotelInfo;

	[AccessedThroughProperty("UIParentCompany")]
	private uiListControl _UIParentCompany;

	[AccessedThroughProperty("UICompInfo")]
	private uiListControl _UICompInfo;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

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

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnHelpFutureStockDays")]
	private Button _btnHelpFutureStockDays;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	private object isfirsttimeloading;

	private NameValueCollection mobjControlList;

	private string strQry;

	private DataTable dtforcompanies;

	private DataTable dtforParentCompany;

	private DataTable dtforHotel;

	internal virtual TabControl TabFilterReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabFilterReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabFilterReport = value;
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

	internal virtual uiListControl UIHotelInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _UIHotelInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UIHotelInfo = value;
		}
	}

	internal virtual uiListControl UIParentCompany
	{
		[DebuggerNonUserCode]
		get
		{
			return _UIParentCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = frmUiParentCompanyChnaged;
			uiListControl.SelectionChange obj2 = frmUiParentCompanyChnaged;
			if (_UIParentCompany != null)
			{
				_UIParentCompany.SelectedIndexChaned -= obj;
				_UIParentCompany.SelectedIndexChaned -= obj2;
			}
			_UIParentCompany = value;
			if (_UIParentCompany != null)
			{
				_UIParentCompany.SelectedIndexChaned += obj;
				_UIParentCompany.SelectedIndexChaned += obj2;
			}
		}
	}

	internal virtual uiListControl UICompInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _UICompInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UICompInfo = value;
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

	internal virtual Button btnHelpFutureStockDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelpFutureStockDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelpFutureStockDays_Click;
			if (_btnHelpFutureStockDays != null)
			{
				_btnHelpFutureStockDays.Click -= value2;
			}
			_btnHelpFutureStockDays = value;
			if (_btnHelpFutureStockDays != null)
			{
				_btnHelpFutureStockDays.Click += value2;
			}
		}
	}

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
		}
	}

	public frmsalesByCompanyMonthly()
	{
		base.KeyDown += frmsalesByCompanyMonthly_KeyDown;
		base.Load += frmsalesByCompanyMonthly_Load;
		__ENCAddToList(this);
		isfirsttimeloading = true;
		strQry = string.Empty;
		dtforParentCompany = new DataTable();
		dtforHotel = new DataTable();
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmsalesByCompanyMonthly));
		this.TabFilterReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.lblTitle = new System.Windows.Forms.Label();
		this.btnSave = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnHelpFutureStockDays = new System.Windows.Forms.Button();
		this.lstShopInfo = new Candela.uiListControl();
		this.UIHotelInfo = new Candela.uiListControl();
		this.UIParentCompany = new Candela.uiListControl();
		this.UICompInfo = new Candela.uiListControl();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.TabFilterReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabFilterReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabFilterReport.Controls.Add(this.TabPgCriteria);
		System.Windows.Forms.TabControl tabFilterReport = this.TabFilterReport;
		System.Drawing.Point location = new System.Drawing.Point(3, 31);
		tabFilterReport.Location = location;
		System.Windows.Forms.TabControl tabFilterReport2 = this.TabFilterReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabFilterReport2.Margin = margin;
		this.TabFilterReport.Name = "TabFilterReport";
		System.Windows.Forms.TabControl tabFilterReport3 = this.TabFilterReport;
		location = new System.Drawing.Point(0, 0);
		tabFilterReport3.Padding = location;
		this.TabFilterReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabFilterReport4 = this.TabFilterReport;
		System.Drawing.Size size = new System.Drawing.Size(1023, 376);
		tabFilterReport4.Size = size;
		this.TabFilterReport.TabIndex = 36;
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1015, 350);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.grpShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		this.grpShopInfo.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(777, 7);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(231, 340);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 6;
		this.grpShopInfo.TabStop = false;
		this.btnGenerateReport.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(3, 298);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(225, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.btnHelpFutureStockDays);
		this.GroupBox3.Controls.Add(this.TabControl1);
		this.GroupBox3.Controls.Add(this.GroupBox1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(767, 341);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.TabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(6, 55);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(755, 280);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 10;
		this.TabPage1.Controls.Add(this.UIHotelInfo);
		this.TabPage1.Controls.Add(this.UIParentCompany);
		this.TabPage1.Controls.Add(this.UICompInfo);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(747, 254);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Criteria";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.dtpToDate);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(6, 12);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(215, 43);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 8;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(116, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(100, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.lblTitle.BackColor = System.Drawing.Color.Transparent;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.lblTitle;
		location = new System.Drawing.Point(5, 1);
		label3.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label4 = this.lblTitle;
		size = new System.Drawing.Size(1017, 24);
		label4.Size = size;
		this.lblTitle.TabIndex = 35;
		this.lblTitle.Text = "R-05 Report by Tour Company";
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button3.Location = location;
		System.Windows.Forms.Button button4 = this.btnSave;
		margin = new System.Windows.Forms.Padding(2);
		button4.Margin = margin;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button5 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button5.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Visible = false;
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
		location = new System.Drawing.Point(0, 405);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 37;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button6 = this.btnExit;
		location = new System.Drawing.Point(973, 4);
		button6.Location = location;
		System.Windows.Forms.Button button7 = this.btnExit;
		margin = new System.Windows.Forms.Padding(2);
		button7.Margin = margin;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button9.Location = location;
		System.Windows.Forms.Button button10 = this.btnFirst;
		margin = new System.Windows.Forms.Padding(2);
		button10.Margin = margin;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button11 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button11.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnFirst.Visible = false;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button12 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button12.Location = location;
		System.Windows.Forms.Button button13 = this.btnCancel;
		margin = new System.Windows.Forms.Padding(2);
		button13.Margin = margin;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button15.Location = location;
		System.Windows.Forms.Button button16 = this.btnPrevious;
		margin = new System.Windows.Forms.Padding(2);
		button16.Margin = margin;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button17 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button17.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnPrevious.Visible = false;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button18 = this.btnDelete;
		location = new System.Drawing.Point(529, 4);
		button18.Location = location;
		System.Windows.Forms.Button button19 = this.btnDelete;
		margin = new System.Windows.Forms.Padding(2);
		button19.Margin = margin;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button20 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnDelete.Visible = false;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button21.Location = location;
		System.Windows.Forms.Button button22 = this.btnNext;
		margin = new System.Windows.Forms.Padding(2);
		button22.Margin = margin;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button23 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button23.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnNext.Visible = false;
		System.Windows.Forms.Button button24 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button24.Location = location;
		System.Windows.Forms.Button button25 = this.btnUpdate;
		margin = new System.Windows.Forms.Padding(2);
		button25.Margin = margin;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button26 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnUpdate.Visible = false;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button27 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button27.Location = location;
		System.Windows.Forms.Button button28 = this.btnLast;
		margin = new System.Windows.Forms.Padding(2);
		button28.Margin = margin;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button29 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button29.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnLast.Visible = false;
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
		this.btnNew.Visible = false;
		this.btnHelpFutureStockDays.ImageKey = "Help.ico";
		this.btnHelpFutureStockDays.ImageList = this.ImageList1;
		System.Windows.Forms.Button button33 = this.btnHelpFutureStockDays;
		location = new System.Drawing.Point(227, 27);
		button33.Location = location;
		this.btnHelpFutureStockDays.Name = "btnHelpFutureStockDays";
		System.Windows.Forms.Button button34 = this.btnHelpFutureStockDays;
		size = new System.Drawing.Size(20, 22);
		button34.Size = size;
		this.btnHelpFutureStockDays.TabIndex = 11;
		this.btnHelpFutureStockDays.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 6);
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
		size = new System.Drawing.Size(218, 286);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UIHotelInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UIHotelInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.UIHotelInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UIHotelInfo.BackColor = System.Drawing.Color.Transparent;
		this.UIHotelInfo.disableWhenChecked = false;
		this.UIHotelInfo.HeadingLabelName = null;
		this.UIHotelInfo.HeadingText = "Hotel Info";
		Candela.uiListControl uIHotelInfo = this.UIHotelInfo;
		location = new System.Drawing.Point(376, 9);
		uIHotelInfo.Location = location;
		this.UIHotelInfo.Name = "UIHotelInfo";
		this.UIHotelInfo.OnlyActiveShops = false;
		this.UIHotelInfo.ShopOwnerID = null;
		this.UIHotelInfo.ShowAddNewButton = false;
		this.UIHotelInfo.ShowFilterButton = true;
		this.UIHotelInfo.ShowInverse = true;
		this.UIHotelInfo.ShowMagnifierButton = false;
		this.UIHotelInfo.ShowNoCheck = false;
		this.UIHotelInfo.ShowResetAllButton = false;
		this.UIHotelInfo.ShowSelectall = true;
		Candela.uiListControl uIHotelInfo2 = this.UIHotelInfo;
		size = new System.Drawing.Size(173, 230);
		uIHotelInfo2.Size = size;
		this.UIHotelInfo.TabIndex = 2;
		this.UIHotelInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UIParentCompany.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UIParentCompany.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.UIParentCompany.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UIParentCompany.BackColor = System.Drawing.Color.Transparent;
		this.UIParentCompany.disableWhenChecked = false;
		this.UIParentCompany.HeadingLabelName = null;
		this.UIParentCompany.HeadingText = "Parent Company Info";
		Candela.uiListControl uIParentCompany = this.UIParentCompany;
		location = new System.Drawing.Point(18, 9);
		uIParentCompany.Location = location;
		this.UIParentCompany.Name = "UIParentCompany";
		this.UIParentCompany.OnlyActiveShops = false;
		this.UIParentCompany.ShopOwnerID = null;
		this.UIParentCompany.ShowAddNewButton = false;
		this.UIParentCompany.ShowFilterButton = true;
		this.UIParentCompany.ShowInverse = true;
		this.UIParentCompany.ShowMagnifierButton = false;
		this.UIParentCompany.ShowNoCheck = false;
		this.UIParentCompany.ShowResetAllButton = false;
		this.UIParentCompany.ShowSelectall = true;
		Candela.uiListControl uIParentCompany2 = this.UIParentCompany;
		size = new System.Drawing.Size(173, 230);
		uIParentCompany2.Size = size;
		this.UIParentCompany.TabIndex = 2;
		this.UIParentCompany.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UICompInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UICompInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.UICompInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UICompInfo.BackColor = System.Drawing.Color.Transparent;
		this.UICompInfo.disableWhenChecked = false;
		this.UICompInfo.HeadingLabelName = null;
		this.UICompInfo.HeadingText = "Company Info";
		Candela.uiListControl uICompInfo = this.UICompInfo;
		location = new System.Drawing.Point(197, 9);
		uICompInfo.Location = location;
		this.UICompInfo.Name = "UICompInfo";
		this.UICompInfo.OnlyActiveShops = false;
		this.UICompInfo.ShopOwnerID = null;
		this.UICompInfo.ShowAddNewButton = false;
		this.UICompInfo.ShowFilterButton = true;
		this.UICompInfo.ShowInverse = true;
		this.UICompInfo.ShowMagnifierButton = false;
		this.UICompInfo.ShowNoCheck = false;
		this.UICompInfo.ShowResetAllButton = false;
		this.UICompInfo.ShowSelectall = true;
		Candela.uiListControl uICompInfo2 = this.UICompInfo;
		size = new System.Drawing.Size(173, 230);
		uICompInfo2.Size = size;
		this.UICompInfo.TabIndex = 2;
		this.UICompInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "Help.ico");
		this.ImageList1.Images.SetKeyName(1, "b_help.ico");
		this.ImageList1.Images.SetKeyName(2, "helpSmall.ico");
		this.ImageList1.Images.SetKeyName(3, "Help.ico");
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 460);
		this.ClientSize = size;
		this.Controls.Add(this.TabFilterReport);
		this.Controls.Add(this.lblTitle);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmsalesByCompanyMonthly";
		this.Text = "R-05 Report by Tour Company";
		this.TabFilterReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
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
			filldtsfotList();
			UICompInfo.ListItem.DisplayMember = "Code";
			UICompInfo.ListItem.ValueMember = "ID";
			UICompInfo.ListItem.DataSource = dtforcompanies;
			UICompInfo.ListItem.SelectedIndex = -1;
			UIParentCompany.ListItem.DisplayMember = "Code";
			UIParentCompany.ListItem.ValueMember = "ID";
			UIParentCompany.ListItem.DataSource = dtforParentCompany;
			UIParentCompany.ListItem.SelectedIndex = -1;
			UIHotelInfo.ListItem.DisplayMember = "Code";
			UIHotelInfo.ListItem.ValueMember = "ID";
			UIHotelInfo.ListItem.DataSource = dtforHotel;
			UIHotelInfo.ListItem.SelectedIndex = -1;
			lstShopInfo.ConfigureControl();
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
		try
		{
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return false;
			}
			if (Operators.CompareString(lstShopInfo.SelectedIDs, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.Focus();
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
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void frmsalesByCompanyMonthly_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				EventArgs e2 = new EventArgs();
				btnExit_Click(btnExit, e2);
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

	private void frmsalesByCompanyMonthly_Load(object sender, EventArgs e)
	{
		try
		{
			ToolTip toolTip = new ToolTip();
			toolTip.InitialDelay = 300;
			toolTip.ReshowDelay = 100;
			toolTip.SetToolTip(btnHelpFutureStockDays, "Click this button to see calculation of Report by Tour Company ");
			Button button = btnHelpFutureStockDays;
			Point location = new Point(227, 27);
			button.Location = location;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			if (mobjControlList["btnPrint"] == null)
			{
				btnGenerateReport.Enabled = false;
			}
			FillCombos();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool filldtsfotList()
	{
		try
		{
			dtforcompanies = new DALReports().GetDataTable("select ID,Code from tblDefTourCompanies where id in (select id from tblDefTourCompanies where parentcompanyid=0 and ishotel=0)");
			dtforParentCompany = new DALReports().GetDataTable("select ID,Code from tblDefTourCompanies where id in (select distinct parentcompanyid from tblDefTourCompanies where parentcompanyid<> 0)");
			dtforHotel = new DALReports().GetDataTable("select ID,Code from tblDefTourCompanies where ishotel=1");
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string BuildQuery()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (Operators.CompareString(UIParentCompany.SelectedIDs, "", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" parentcompanyid in (" + UIParentCompany.SelectedIDs + ") and");
			}
			if (Operators.CompareString(UICompInfo.SelectedIDs, "", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" m.companyid in (" + UICompInfo.SelectedIDs + ") and");
			}
			if (Operators.CompareString(UIHotelInfo.SelectedIDs, "", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" ishotel=1  and m.companyid in (" + UIHotelInfo.SelectedIDs + ") and");
			}
			if (Operators.CompareString(lstShopInfo.SelectedIDs, "", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine("  m.shopid in (" + lstShopInfo.SelectedIDs + ") and");
			}
			stringBuilder.AppendLine(" 1=1 and m.EnteredDate between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
			return "select shop_code,id,tourcode,DateIn,TransportMode,GuideCode,CompanyCode,DriverCode,NoOfPassangers,totalBuyers,totalnetsales,totaltax,TimeIn,STUFF((SELECT distinct ', ' + CAST(case when isnull(nation,'')='' then 'Unknown' else nation end AS VARCHAR(max)) [text()]      FROM tbltourdetail       WHERE tourID = t.ID\t and shopid=t.shopid    FOR XML PATH(''), TYPE)   .value('.','NVARCHAR(MAX)'),1,2,' ') Nationality from (select sho.shop_code,m.shopid, m.id,m.tourcode,CONVERT(VARCHAR(15), m.entereddate, 103) as DateIn,cbo.engl_us as TransportMode,gui.code as GuideCode,comp.code as CompanyCode,drv.code as DriverCode,count(dt.nation)  as NoOfPassangers,isnull(totalBuyers,0) as totalBuyers,isnull(totalnetsales,0) as totalnetsales,isnull(totaltax,0) as totaltax,convert(char(5), m.EnteredDate, 108) as TimeIn from tbltourmaster m Left outer join (select shop,tourid,sum(tax) as totaltax,sum(netsales) as totalnetsales,count(distinct touristid) as totalBuyers from( SELECT Shop,TOURID,tAX,CASE WHEN showtagprice = 'True' THEN (ISNULL([Sales], 0)- (ISNULL([Discount], 0)+ ISNULL([Cust. Discount], 0)+ ISNULL([MKT Discount], 0)- ISNULL([Adj Discount], 0))) - ISNULL(Tax, 0)ELSE ISNULL([Sales], 0) - (ISNULL([Discount], 0) + ISNULL([Cust. Discount], 0) + ISNULL([MKT Discount], 0) - ISNULL([Adj Discount], 0))END AS netsales,touristid FROM (SELECT TBLSALES.SHOP_ID AS Shop, TBLSALES.TOURID AS TOURID,tblsales.touristid, ISNULL((tblsaleslineitems.unit_price * tblsaleslineitems.qty), 0) AS [Sales],ISNULL(tblsaleslineitems.product_discount_amount, 0) * ISNULL(tblsaleslineitems.qty, 0) AS Discount,ISNULL(product_mkt_Discount, 0) AS [Mkt Discount],ISNULL(product_adj_Discount, 0) [Adj Discount],tblSales.Cash_amt AS [Cash Amt], CASE WHEN (ISNULL(tblsaleslineitems.CustomerDiscount, 0) = 0) THEN ISNULL(tblsaleslineitems.mem_discount_amount, 0)ELSE ISNULL(tblsaleslineitems.CustomerDiscount, 0)END * ISNULL(tblsaleslineitems.qty, 0) AS [Cust. Discount],ISNULL(tblsaleslineItems.vatchargedperunit, 0) * (tblSalesLineItems.qty / CASE ISNULL(tblSalesLineItems.pro_weight, 0)  WHEN 0 THEN 1  ELSE tblSalesLineItems.pro_weight END) AS Tax,  (CASE   WHEN (ISNULL(tblsales.OfflineTillSaleID, 0) = 0) THEN 'False'   ELSE 'True' END) AS [Offline Sale], (CASE   WHEN (ISNULL(tblSalesLineItems.product_discount_amount, 0) = 0) THEN 'Non Discounted'   ELSE 'Discounted' END) AS [Is Discounted],  ISNULL(tblSales.ShowTagPrice, 0) AS ShowTagPrice FROM tblDefProducts INNER JOIN tblDefLineItems  ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN tblSales INNER JOIN tblSalesLineItems  ON tblSales.sale_id = tblSalesLineItems.sale_id  AND tblSales.shop_id = tblSalesLineItems.shop_id LEFT OUTER JOIN tblDefDiscounts  ON tblSalesLineItems.discount_ID = tblDefDiscounts.discount_ID INNER JOIN tblDefShops  ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem  ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID  ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes  ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice  ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions  ON tblProductItem.combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN TblDefReturnReasons  ON tblSalesLineItems.ReasonID = TblDefReturnReasons.ReasonID LEFT OUTER JOIN tblmemberinfo  ON tblsales.member_id = tblmemberinfo.member_id AND tblsales.membershopid = tblmemberinfo.shop_id                   WHERE 1 = 1 AND tblDefProductPrice.End_date IS NULL AND tblDefProductPrice.end_date IS NULL AND ISNULL(TOURID,0)<>0 AND tblsales.shop_id IN (" + lstShopInfo.SelectedIDs + ")) d) asd group by shop,tourid) saledetail on saledetail.tourid=m.id and  saledetail.shop =m.shopid inner join tblDefTourCompanies comp on m.companyid=comp.id Inner Join tbltourdetail dt on dt.tourid =m.id and m.shopid=dt.shopid left outer join tblDefTourGuides gui on m.guideid=gui.id   left outer join tblDefTourBusDrivers drv on m.driverid=drv.id and m.companyid=drv.companyid   inner join tbldefshops sho on m.shopid=sho.shop_id   left outer join cbotablecollection cbo on m.transportmode=cbo.cboid and cbotablename='TransportMode'WHERE " + stringBuilder.ToString() + " group by m.id,m.tourcode,m.entereddate,m.TransportMode,gui.code ,comp.code ,drv.code,totalBuyers,totalnetsales,totaltax,sho.shop_code,cbo.engl_us,m.shopid) t";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FunAddA4ReportPramaters(DataTable dt)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Retail Tourism Receipt\\frmSalesByTourArrival.rdlc");
			hashtable.Add("FromDate", dtpFromDate.Value.ToString("dd/MM/yyyy"));
			hashtable.Add("ToDate", dtpToDate.Value.ToString("dd/MM/yyyy"));
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
			reportViewerFor.Print = false;
			reportViewerFor.paramlist = hashtable;
			reportViewerFor.InvoiceType = "rptTourCompanyMonthly";
			reportViewerFor.datatabletoDisplay = dt;
			reportViewerFor.ShowDialog();
			reportViewerFor.HideDetail = false;
			reportViewerFor.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				ModUtlGlobalFunctions.ShowProgressBar("Generating Report, please wait...");
				string strSql = BuildQuery();
				DataTable dataTable = new DataTable();
				dataTable = new DALReports().GetDataTable(strSql);
				ModUtlGlobalFunctions.EndProgressBar();
				if (dataTable.Rows.Count > 0)
				{
					FunAddA4ReportPramaters(dataTable);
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
			ProjectData.ClearProjectError();
		}
	}

	private void frmUiParentCompanyChnaged(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(UIParentCompany.SelectedIDs, "", TextCompare: false) != 0)
			{
				dtforcompanies = new DALReports().GetDataTable("select ID,Code from tblDefTourCompanies where id in (select id from tblDefTourCompanies where parentcompanyid in (" + UIParentCompany.SelectedIDs + ") and ishotel=0)");
				UICompInfo.ListItem.DisplayMember = "Code";
				UICompInfo.ListItem.ValueMember = "ID";
				UICompInfo.ListItem.DataSource = dtforcompanies;
				UICompInfo.ListItem.SelectedIndex = -1;
				dtforHotel = new DALReports().GetDataTable("select ID,Code from tblDefTourCompanies where id in(select ID from tblDefTourCompanies where ishotel=1 and parentcompanyid in (" + UIParentCompany.SelectedIDs + "))");
				UIHotelInfo.ListItem.DisplayMember = "Code";
				UIHotelInfo.ListItem.ValueMember = "ID";
				UIHotelInfo.ListItem.DataSource = dtforHotel;
				UIHotelInfo.ListItem.SelectedIndex = -1;
			}
			else
			{
				dtforcompanies = new DALReports().GetDataTable("select ID,Code from tblDefTourCompanies where id in (select id from tblDefTourCompanies where parentcompanyid=0 and ishotel=0)");
				UICompInfo.ListItem.DisplayMember = "Code";
				UICompInfo.ListItem.ValueMember = "ID";
				UICompInfo.ListItem.DataSource = dtforcompanies;
				UICompInfo.ListItem.SelectedIndex = -1;
				dtforHotel = new DALReports().GetDataTable("select ID,Code from tblDefTourCompanies where ishotel=1 and parentcompanyid=0");
				UIHotelInfo.ListItem.DisplayMember = "Code";
				UIHotelInfo.ListItem.ValueMember = "ID";
				UIHotelInfo.ListItem.DataSource = dtforHotel;
				UIHotelInfo.ListItem.SelectedIndex = -1;
			}
			isfirsttimeloading = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmUiParentCompanyChnaged(object sender, IndexEventArgs e)
	{
	}

	private void btnHelpFutureStockDays_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgForRetailFormulas"));
		Button button = btnHelpFutureStockDays;
		string caption = stringBuilder.ToString();
		Point location = checked(new Point(btnHelpFutureStockDays.Location.X + 230, btnHelpFutureStockDays.Location.Y + 165));
		Help.ShowPopup(button, caption, location);
	}
}
