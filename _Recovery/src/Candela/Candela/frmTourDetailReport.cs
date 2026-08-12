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
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmTourDetailReport : Form, IGeneral, IReportsInterface
{
	public enum EnumGridDetail
	{
		tourcode,
		startdate,
		CompanyName,
		CompanyCode,
		CompanyCommission,
		CompanyCommissionClaimed,
		CompanyCommissionClaimDate,
		CompanyCommissionAmount,
		CompanyCommissionClaimby,
		LeaderName,
		IsFreeLanceLeader,
		LeaderCommission,
		LeaderCommissionClaimed,
		LeaderCommisionClaimDate,
		LeaderCommissionAmount,
		leaderCommissionClaimby,
		GuideName,
		IsFreeLanceGuide,
		GuideCommission,
		GuideCommissionClaimed,
		GuideCommissionClaimDate,
		GuideCommissionAmount,
		GuideCommissionClaimby,
		DriverName,
		IsFreeLanceDriver,
		DriverCommission,
		DriverCommissionclaimed,
		DriverCommissionClaimDate,
		DriverCommissionAmount,
		DriverCommissionClaimby,
		VehicleNumber,
		TransportCommission,
		Transportcommissionclaimed,
		TransportCommissionClaimDate,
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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("CachedcrptStrCrossTab1")]
	private CachedcrptStrCrossTab _CachedcrptStrCrossTab1;

	[AccessedThroughProperty("UICompInfo")]
	private uiListControl _UICompInfo;

	[AccessedThroughProperty("UIHotelInfo")]
	private uiListControl _UIHotelInfo;

	[AccessedThroughProperty("UIParentCompany")]
	private uiListControl _UIParentCompany;

	[AccessedThroughProperty("UIVisitorType")]
	private uiListControl _UIVisitorType;

	[AccessedThroughProperty("UITransportInfo")]
	private uiListControl _UITransportInfo;

	[AccessedThroughProperty("UIDriverInfo")]
	private uiListControl _UIDriverInfo;

	[AccessedThroughProperty("UIGuideInfo")]
	private uiListControl _UIGuideInfo;

	[AccessedThroughProperty("UILeaderInfo")]
	private uiListControl _UILeaderInfo;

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

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	private object isfirsttimeloading;

	private NameValueCollection mobjControlList;

	private string strQry;

	private DataTable dtforcompanies;

	private DataTable dtforParentCompany;

	private DataTable dtforHotel;

	private DataTable dtforLeaders;

	private DataTable dtforGuide;

	private DataTable dtforDriver;

	private DataTable dtfortransport;

	private DataTable dtforVisitorType;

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

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual CachedcrptStrCrossTab CachedcrptStrCrossTab1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CachedcrptStrCrossTab1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CachedcrptStrCrossTab1 = value;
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
			uiListControl.SelectionChange obj = frmUiCompanyChnaged;
			uiListControl.SelectionChange obj2 = frmUiCompanyChnaged;
			if (_UICompInfo != null)
			{
				_UICompInfo.SelectedIndexChaned -= obj;
				_UICompInfo.SelectedIndexChaned -= obj2;
			}
			_UICompInfo = value;
			if (_UICompInfo != null)
			{
				_UICompInfo.SelectedIndexChaned += obj;
				_UICompInfo.SelectedIndexChaned += obj2;
			}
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

	internal virtual uiListControl UIVisitorType
	{
		[DebuggerNonUserCode]
		get
		{
			return _UIVisitorType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UIVisitorType = value;
		}
	}

	internal virtual uiListControl UITransportInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _UITransportInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UITransportInfo = value;
		}
	}

	internal virtual uiListControl UIDriverInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _UIDriverInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UIDriverInfo = value;
		}
	}

	internal virtual uiListControl UIGuideInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _UIGuideInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UIGuideInfo = value;
		}
	}

	internal virtual uiListControl UILeaderInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _UILeaderInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UILeaderInfo = value;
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
			EventHandler value2 = btnExit_Click_1;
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

	public frmTourDetailReport()
	{
		base.KeyDown += frmTourDetailReport_KeyDown;
		base.Load += frmTourDetailReport_Load;
		__ENCAddToList(this);
		isfirsttimeloading = true;
		strQry = string.Empty;
		dtforParentCompany = new DataTable();
		dtforHotel = new DataTable();
		dtforLeaders = new DataTable();
		dtforGuide = new DataTable();
		dtforDriver = new DataTable();
		dtfortransport = new DataTable();
		dtforVisitorType = new DataTable();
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
		this.TabFilterReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.CachedcrptStrCrossTab1 = new Candela.CachedcrptStrCrossTab();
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
		this.lstShopInfo = new Candela.uiListControl();
		this.UIVisitorType = new Candela.uiListControl();
		this.UIHotelInfo = new Candela.uiListControl();
		this.UIParentCompany = new Candela.uiListControl();
		this.UICompInfo = new Candela.uiListControl();
		this.UITransportInfo = new Candela.uiListControl();
		this.UIDriverInfo = new Candela.uiListControl();
		this.UIGuideInfo = new Candela.uiListControl();
		this.UILeaderInfo = new Candela.uiListControl();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.TabFilterReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.TabFilterReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.TabFilterReport.Controls.Add(this.TabPgCriteria);
		this.TabFilterReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabFilterReport = this.TabFilterReport;
		System.Drawing.Point location = new System.Drawing.Point(3, 33);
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
		this.TabFilterReport.TabIndex = 29;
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
		location = new System.Drawing.Point(779, 6);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(231, 338);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 6;
		this.grpShopInfo.TabStop = false;
		this.btnGenerateReport.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(3, 296);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(225, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.TabControl1);
		this.GroupBox3.Controls.Add(this.GroupBox1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(767, 348);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(6, 62);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(755, 280);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 9;
		this.TabPage1.Controls.Add(this.UIVisitorType);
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
		this.TabPage1.Text = "Basic";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.TabPage2.Controls.Add(this.UITransportInfo);
		this.TabPage2.Controls.Add(this.UIDriverInfo);
		this.TabPage2.Controls.Add(this.UIGuideInfo);
		this.TabPage2.Controls.Add(this.UILeaderInfo);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		margin = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = margin;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(747, 254);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Advance";
		this.TabPage2.UseVisualStyleBackColor = true;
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
		this.TabPgResult.Controls.Add(this.UiCtrlGridBar2);
		this.TabPgResult.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1015, 350);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		this.grdAllRecords.KeepRowSettings = true;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.SettingsKey = "grdAllRecords1";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 303);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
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
		location = new System.Drawing.Point(1, 406);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1021, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 30;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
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
		this.btnFirst.Visible = false;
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
		this.btnCancel.Visible = false;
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
		this.btnPrevious.Visible = false;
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
		this.btnDelete.Visible = false;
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
		this.btnNext.Visible = false;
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
		this.btnUpdate.Visible = false;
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
		this.btnLast.Visible = false;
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
		this.btnSave.Visible = false;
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
		this.btnNew.Visible = false;
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(2, -1);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1027, 31);
		panel5.Size = size;
		this.Panel2.TabIndex = 31;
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
		this.Label3.Text = "R-01 Tour Detail Report";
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
		size = new System.Drawing.Size(218, 242);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UIVisitorType.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UIVisitorType.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.UIVisitorType.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UIVisitorType.BackColor = System.Drawing.Color.Transparent;
		this.UIVisitorType.disableWhenChecked = false;
		this.UIVisitorType.HeadingLabelName = null;
		this.UIVisitorType.HeadingText = "Visitor's Type";
		Candela.uiListControl uIVisitorType = this.UIVisitorType;
		location = new System.Drawing.Point(555, 9);
		uIVisitorType.Location = location;
		this.UIVisitorType.Name = "UIVisitorType";
		this.UIVisitorType.OnlyActiveShops = false;
		this.UIVisitorType.ShopOwnerID = null;
		this.UIVisitorType.ShowAddNewButton = false;
		this.UIVisitorType.ShowFilterButton = true;
		this.UIVisitorType.ShowInverse = true;
		this.UIVisitorType.ShowMagnifierButton = false;
		this.UIVisitorType.ShowNoCheck = false;
		this.UIVisitorType.ShowResetAllButton = false;
		this.UIVisitorType.ShowSelectall = true;
		Candela.uiListControl uIVisitorType2 = this.UIVisitorType;
		size = new System.Drawing.Size(173, 230);
		uIVisitorType2.Size = size;
		this.UIVisitorType.TabIndex = 2;
		this.UIVisitorType.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UIHotelInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UIHotelInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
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
		this.UIParentCompany.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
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
		this.UICompInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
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
		this.UITransportInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UITransportInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.UITransportInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UITransportInfo.BackColor = System.Drawing.Color.Transparent;
		this.UITransportInfo.disableWhenChecked = false;
		this.UITransportInfo.HeadingLabelName = null;
		this.UITransportInfo.HeadingText = "Transport Info";
		Candela.uiListControl uITransportInfo = this.UITransportInfo;
		location = new System.Drawing.Point(555, 9);
		uITransportInfo.Location = location;
		this.UITransportInfo.Name = "UITransportInfo";
		this.UITransportInfo.OnlyActiveShops = false;
		this.UITransportInfo.ShopOwnerID = null;
		this.UITransportInfo.ShowAddNewButton = false;
		this.UITransportInfo.ShowFilterButton = true;
		this.UITransportInfo.ShowInverse = true;
		this.UITransportInfo.ShowMagnifierButton = false;
		this.UITransportInfo.ShowNoCheck = false;
		this.UITransportInfo.ShowResetAllButton = false;
		this.UITransportInfo.ShowSelectall = true;
		Candela.uiListControl uITransportInfo2 = this.UITransportInfo;
		size = new System.Drawing.Size(173, 230);
		uITransportInfo2.Size = size;
		this.UITransportInfo.TabIndex = 3;
		this.UITransportInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UIDriverInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UIDriverInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.UIDriverInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UIDriverInfo.BackColor = System.Drawing.Color.Transparent;
		this.UIDriverInfo.disableWhenChecked = false;
		this.UIDriverInfo.HeadingLabelName = null;
		this.UIDriverInfo.HeadingText = "Driver Info";
		Candela.uiListControl uIDriverInfo = this.UIDriverInfo;
		location = new System.Drawing.Point(376, 9);
		uIDriverInfo.Location = location;
		this.UIDriverInfo.Name = "UIDriverInfo";
		this.UIDriverInfo.OnlyActiveShops = false;
		this.UIDriverInfo.ShopOwnerID = null;
		this.UIDriverInfo.ShowAddNewButton = false;
		this.UIDriverInfo.ShowFilterButton = true;
		this.UIDriverInfo.ShowInverse = true;
		this.UIDriverInfo.ShowMagnifierButton = false;
		this.UIDriverInfo.ShowNoCheck = false;
		this.UIDriverInfo.ShowResetAllButton = false;
		this.UIDriverInfo.ShowSelectall = true;
		Candela.uiListControl uIDriverInfo2 = this.UIDriverInfo;
		size = new System.Drawing.Size(173, 230);
		uIDriverInfo2.Size = size;
		this.UIDriverInfo.TabIndex = 4;
		this.UIDriverInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UIGuideInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UIGuideInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.UIGuideInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UIGuideInfo.BackColor = System.Drawing.Color.Transparent;
		this.UIGuideInfo.disableWhenChecked = false;
		this.UIGuideInfo.HeadingLabelName = null;
		this.UIGuideInfo.HeadingText = "Tour Guide Info";
		Candela.uiListControl uIGuideInfo = this.UIGuideInfo;
		location = new System.Drawing.Point(197, 9);
		uIGuideInfo.Location = location;
		this.UIGuideInfo.Name = "UIGuideInfo";
		this.UIGuideInfo.OnlyActiveShops = false;
		this.UIGuideInfo.ShopOwnerID = null;
		this.UIGuideInfo.ShowAddNewButton = false;
		this.UIGuideInfo.ShowFilterButton = true;
		this.UIGuideInfo.ShowInverse = true;
		this.UIGuideInfo.ShowMagnifierButton = false;
		this.UIGuideInfo.ShowNoCheck = false;
		this.UIGuideInfo.ShowResetAllButton = false;
		this.UIGuideInfo.ShowSelectall = true;
		Candela.uiListControl uIGuideInfo2 = this.UIGuideInfo;
		size = new System.Drawing.Size(173, 230);
		uIGuideInfo2.Size = size;
		this.UIGuideInfo.TabIndex = 5;
		this.UIGuideInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UILeaderInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UILeaderInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.UILeaderInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UILeaderInfo.BackColor = System.Drawing.Color.Transparent;
		this.UILeaderInfo.disableWhenChecked = false;
		this.UILeaderInfo.HeadingLabelName = null;
		this.UILeaderInfo.HeadingText = "Tour Leader Info";
		Candela.uiListControl uILeaderInfo = this.UILeaderInfo;
		location = new System.Drawing.Point(18, 9);
		uILeaderInfo.Location = location;
		this.UILeaderInfo.Name = "UILeaderInfo";
		this.UILeaderInfo.OnlyActiveShops = false;
		this.UILeaderInfo.ShopOwnerID = null;
		this.UILeaderInfo.ShowAddNewButton = false;
		this.UILeaderInfo.ShowFilterButton = true;
		this.UILeaderInfo.ShowInverse = true;
		this.UILeaderInfo.ShowMagnifierButton = false;
		this.UILeaderInfo.ShowNoCheck = false;
		this.UILeaderInfo.ShowResetAllButton = false;
		this.UILeaderInfo.ShowSelectall = true;
		Candela.uiListControl uILeaderInfo2 = this.UILeaderInfo;
		size = new System.Drawing.Size(173, 230);
		uILeaderInfo2.Size = size;
		this.UILeaderInfo.TabIndex = 6;
		this.UILeaderInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(9, 8);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(996, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 5;
		this.UiCtrlGridBar2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 460);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabFilterReport);
		this.KeyPreview = true;
		this.Name = "frmTourDetailReport";
		this.Text = "Tour Detail Report";
		this.TabFilterReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage2.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[37].FormatString = "";
			grdAllRecords.RootTable.Columns[37].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[37].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[37].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[36].FormatString = "";
			grdAllRecords.RootTable.Columns[36].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[36].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[36].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].FormatString = "";
			grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[28].FormatString = "";
			grdAllRecords.RootTable.Columns[28].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[28].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[28].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[21].FormatString = "";
			grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[21].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[34].FormatString = "";
			grdAllRecords.RootTable.Columns[34].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[34].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[34].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[18].FormatString = "";
			grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[18].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[25].FormatString = "";
			grdAllRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[25].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].FormatString = "";
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[31].FormatString = "";
			grdAllRecords.RootTable.Columns[31].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[31].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[31].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[33].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[20].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[27].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[21].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[28].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[34].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[36].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[37].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[33].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[20].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[27].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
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
			UIGuideInfo.ListItem.DisplayMember = "Code";
			UIGuideInfo.ListItem.ValueMember = "ID";
			UIGuideInfo.ListItem.DataSource = dtforGuide;
			UIGuideInfo.ListItem.SelectedIndex = -1;
			UILeaderInfo.ListItem.DisplayMember = "Code";
			UILeaderInfo.ListItem.ValueMember = "ID";
			UILeaderInfo.ListItem.DataSource = dtforLeaders;
			UILeaderInfo.ListItem.SelectedIndex = -1;
			UIDriverInfo.ListItem.DisplayMember = "Code";
			UIDriverInfo.ListItem.ValueMember = "ID";
			UIDriverInfo.ListItem.DataSource = dtforDriver;
			UIDriverInfo.ListItem.SelectedIndex = -1;
			UITransportInfo.ListItem.DisplayMember = "VehicleNumber";
			UITransportInfo.ListItem.ValueMember = "ID";
			UITransportInfo.ListItem.DataSource = dtfortransport;
			UITransportInfo.ListItem.SelectedIndex = -1;
			UIParentCompany.ListItem.DisplayMember = "Code";
			UIParentCompany.ListItem.ValueMember = "ID";
			UIParentCompany.ListItem.DataSource = dtforParentCompany;
			UIParentCompany.ListItem.SelectedIndex = -1;
			UIHotelInfo.ListItem.DisplayMember = "Code";
			UIHotelInfo.ListItem.ValueMember = "ID";
			UIHotelInfo.ListItem.DataSource = dtforHotel;
			UIHotelInfo.ListItem.SelectedIndex = -1;
			UIVisitorType.ListItem.DisplayMember = "Code";
			UIVisitorType.ListItem.ValueMember = "ID";
			UIVisitorType.ListItem.DataSource = dtforVisitorType;
			UIVisitorType.ListItem.SelectedIndex = -1;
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

	private void btnExit_Click(object sender, EventArgs e)
	{
	}

	private void bnExit_Click(object sender, EventArgs e)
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

	private void frmTourDetailReport_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				EventArgs e2 = new EventArgs();
				btnExit_Click_1(btnExit, e2);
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

	private void frmTourDetailReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			UiCtrlGridBar2.lblGridTitle.Font = new Font("Microsoft Sans Serif", 8.25f);
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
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
			dtforLeaders = new DALReports().GetDataTable("select ID,Code from tblDefTourLeaders");
			dtforGuide = new DALReports().GetDataTable("select ID,Code from tblDefTourGuides");
			dtforDriver = new DALReports().GetDataTable("select ID,Code from tblDefTourBusDrivers");
			dtfortransport = new DALReports().GetDataTable("select ID,VehicleNumber from tbldefRegisterTransports");
			dtforVisitorType = new DALReports().GetDataTable("select CBOID as ID, " + global::Utility.Utility.gstrSystemLanguage + " + '   -   ' +  Comments as Code  from  cbotablecollection where cbotableName = 'VisitorType' ");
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

	private void btnExit_Click_1(object sender, EventArgs e)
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
			if ((Operators.CompareString(UIParentCompany.SelectedIDs, "", TextCompare: false) == 0) & (Operators.CompareString(UICompInfo.SelectedIDs, "", TextCompare: false) == 0))
			{
				dtforDriver = new DALReports().GetDataTable("select ID,Code from tblDefTourBusDrivers where companyid=0");
				UIDriverInfo.ListItem.DisplayMember = "Code";
				UIDriverInfo.ListItem.ValueMember = "ID";
				UIDriverInfo.ListItem.DataSource = dtforDriver;
				UIDriverInfo.ListItem.SelectedIndex = -1;
				dtforGuide = new DALReports().GetDataTable("select ID,Code from tblDefTourGuides where companyid=0");
				UIGuideInfo.ListItem.DisplayMember = "Code";
				UIGuideInfo.ListItem.ValueMember = "ID";
				UIGuideInfo.ListItem.DataSource = dtforGuide;
				UIGuideInfo.ListItem.SelectedIndex = -1;
				dtforLeaders = new DALReports().GetDataTable("select ID,Code from tblDefTourLeaders where companyid=0");
				UILeaderInfo.ListItem.DisplayMember = "Code";
				UILeaderInfo.ListItem.ValueMember = "ID";
				UILeaderInfo.ListItem.DataSource = dtforLeaders;
				UILeaderInfo.ListItem.SelectedIndex = -1;
			}
			else if (Operators.CompareString(UICompInfo.SelectedIDs, "", TextCompare: false) != 0)
			{
				dtforDriver = new DALReports().GetDataTable("select ID,Code from tblDefTourBusDrivers where companyid in (" + UICompInfo.SelectedIDs + ")");
				UIDriverInfo.ListItem.DisplayMember = "Code";
				UIDriverInfo.ListItem.ValueMember = "ID";
				UIDriverInfo.ListItem.DataSource = dtforDriver;
				UIDriverInfo.ListItem.SelectedIndex = -1;
				dtforGuide = new DALReports().GetDataTable("select ID,Code from tblDefTourGuides where companyid in (" + UICompInfo.SelectedIDs + ")");
				UIGuideInfo.ListItem.DisplayMember = "Code";
				UIGuideInfo.ListItem.ValueMember = "ID";
				UIGuideInfo.ListItem.DataSource = dtforGuide;
				UIGuideInfo.ListItem.SelectedIndex = -1;
				dtforLeaders = new DALReports().GetDataTable("select ID,Code from tblDefTourLeaders where companyid in (" + UICompInfo.SelectedIDs + ")");
				UILeaderInfo.ListItem.DisplayMember = "Code";
				UILeaderInfo.ListItem.ValueMember = "ID";
				UILeaderInfo.ListItem.DataSource = dtforLeaders;
				UILeaderInfo.ListItem.SelectedIndex = -1;
			}
			else
			{
				dtforDriver = new DALReports().GetDataTable("select ID,Code from tblDefTourBusDrivers where companyid =-5");
				UIDriverInfo.ListItem.DisplayMember = "Code";
				UIDriverInfo.ListItem.ValueMember = "ID";
				UIDriverInfo.ListItem.DataSource = dtforDriver;
				UIDriverInfo.ListItem.SelectedIndex = -1;
				dtforGuide = new DALReports().GetDataTable("select ID,Code from tblDefTourGuides where companyid =-5");
				UIGuideInfo.ListItem.DisplayMember = "Code";
				UIGuideInfo.ListItem.ValueMember = "ID";
				UIGuideInfo.ListItem.DataSource = dtforGuide;
				UIGuideInfo.ListItem.SelectedIndex = -1;
				dtforLeaders = new DALReports().GetDataTable("select ID,Code from tblDefTourLeaders where companyid =-5");
				UILeaderInfo.ListItem.DisplayMember = "Code";
				UILeaderInfo.ListItem.ValueMember = "ID";
				UILeaderInfo.ListItem.DataSource = dtforLeaders;
				UILeaderInfo.ListItem.SelectedIndex = -1;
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

	private void frmUiCompanyChnaged(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(UICompInfo.SelectedIDs, "", TextCompare: false) != 0)
			{
				dtforDriver = new DALReports().GetDataTable("select ID,Code from tblDefTourBusDrivers where companyid in (" + UICompInfo.SelectedIDs + ")");
				UIDriverInfo.ListItem.DisplayMember = "Code";
				UIDriverInfo.ListItem.ValueMember = "ID";
				UIDriverInfo.ListItem.DataSource = dtforDriver;
				UIDriverInfo.ListItem.SelectedIndex = -1;
				dtforGuide = new DALReports().GetDataTable("select ID,Code from tblDefTourGuides where companyid in (" + UICompInfo.SelectedIDs + ")");
				UIGuideInfo.ListItem.DisplayMember = "Code";
				UIGuideInfo.ListItem.ValueMember = "ID";
				UIGuideInfo.ListItem.DataSource = dtforGuide;
				UIGuideInfo.ListItem.SelectedIndex = -1;
				dtforLeaders = new DALReports().GetDataTable("select ID,Code from tblDefTourLeaders where companyid in (" + UICompInfo.SelectedIDs + ")");
				UILeaderInfo.ListItem.DisplayMember = "Code";
				UILeaderInfo.ListItem.ValueMember = "ID";
				UILeaderInfo.ListItem.DataSource = dtforLeaders;
				UILeaderInfo.ListItem.SelectedIndex = -1;
			}
			else
			{
				dtforDriver = new DALReports().GetDataTable("select ID,Code from tblDefTourBusDrivers where companyid=0");
				UIDriverInfo.ListItem.DisplayMember = "Code";
				UIDriverInfo.ListItem.ValueMember = "ID";
				UIDriverInfo.ListItem.DataSource = dtforDriver;
				UIDriverInfo.ListItem.SelectedIndex = -1;
				dtforGuide = new DALReports().GetDataTable("select ID,Code from tblDefTourGuides where companyid=0");
				UIGuideInfo.ListItem.DisplayMember = "Code";
				UIGuideInfo.ListItem.ValueMember = "ID";
				UIGuideInfo.ListItem.DataSource = dtforGuide;
				UIGuideInfo.ListItem.SelectedIndex = -1;
				dtforLeaders = new DALReports().GetDataTable("select ID,Code from tblDefTourLeaders where companyid=0");
				UILeaderInfo.ListItem.DisplayMember = "Code";
				UILeaderInfo.ListItem.ValueMember = "ID";
				UILeaderInfo.ListItem.DataSource = dtforLeaders;
				UILeaderInfo.ListItem.SelectedIndex = -1;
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			showResult();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void showResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (IsValidate())
			{
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				stringBuilder.AppendLine("select tourcode as [Tour Code],startdate as [Tour Start Date],");
				stringBuilder.AppendLine("comp.name as [Company Name],comp.Code as [Company Code],CompanyCommission as [Company Commission],companycommissionclaimed as [Company Commission Claimed],CompanyCommissionClaimDate AS [Company Commission Claim Date],CompanyCommissionAmount AS [Company Commission Amount],sUser1.User_Name AS [Company Commission Claim by],");
				stringBuilder.AppendLine("lea.name as [Leader Name],IsFreeLanceLeader,LeaderCommission as [Leader Commission],Leadercommissionclaimed as [Leader Commission Claimed],LeaderCommisionClaimDate AS [Leader Commision Claim Date],LeaderCommissionAmount AS [Leader Commission Amount],sUser4.User_Name AS [leader Commission Claim by],");
				stringBuilder.AppendLine("gui.name as [Guide Name],IsFreeLanceGuide,GuideCommission as [Guide Commission],Guidecommissionclaimed AS [Guide Commission Claimed],GuideCommissionClaimDate AS [Guide Commission Claim Date],GuideCommissionAmount AS [Guide Commission Amount],sUser5.User_Name AS [Guide Commission Claim by],");
				stringBuilder.AppendLine("drv.name as [Driver Name],IsFreeLanceDriver,DriverCommission as [Driver Commission],Drivercommissionclaimed as [Driver Commission claimed],DriverCommissionClaimDate as [Driver Commission Claim Date],DriverCommissionAmount as [Driver Commission Amount],sUser3.User_Name as [Driver Commission Claim by], VehicleNumber as [Vehicle Number],TransportCommission as [Transport Commission],Vehiclecommissionclaimed as [Transport commission claimed],VehicleCommissionClaimDate as [Transport Commission Claim Date],VehicleCommissionAmount as [Transport Commission Amount],sUser2.User_Name as [Transport Commission Claim by], TotalNetSalesInTour,TotalTaxInTour,shop.Shop_Name from tbltourmaster m ");
				if (Operators.CompareString(UIVisitorType.SelectedIDs, "", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine(" inner join tbltourdetail d on m.id=d.tourid and m.shopid=d.shopid");
				}
				stringBuilder.AppendLine(" inner join tblDefTourCompanies comp on m.companyid=comp.id left outer join tblDefTourBusDrivers drv on m.driverid=drv.id and m.companyid=drv.companyid left outer join tblDefTourGuides gui on m.guideid=gui.id and m.companyid=gui.companyid left outer join tblDefTourLeaders lea on m.leaderid=lea.id and m.companyid=lea.companyid left outer join tblsecurityuser sUser1 on m.CompanyCommissionCalimby=sUser1.user_id left outer join tblsecurityuser sUser2 on m.TransportCommissionCalimby=sUser2.user_id left outer join tblsecurityuser sUser3 on m.DriverCommissionCalimby=sUser3.user_id left outer join tblsecurityuser sUser4 on m.LeaderCommissionCalimby=sUser4.user_id left outer join tblsecurityuser sUser5 on m.GuideCommissionCalimby=sUser5.user_id inner join tblDefshops shop on m.shopid=shop.Shop_Id WHERE ");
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
				if (Operators.CompareString(UIVisitorType.SelectedIDs, "", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine("  d.visitortype in (" + UIVisitorType.SelectedIDs + ") and");
				}
				if (Operators.CompareString(UILeaderInfo.SelectedIDs, "", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine("  m.leaderid in (" + UILeaderInfo.SelectedIDs + ") and");
				}
				if (Operators.CompareString(UIGuideInfo.SelectedIDs, "", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine("  m.Guideid in (" + UIGuideInfo.SelectedIDs + ") and");
				}
				if (Operators.CompareString(UIDriverInfo.SelectedIDs, "", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine("  m.driverid in (" + UIDriverInfo.SelectedIDs + ") and");
				}
				if (Operators.CompareString(UITransportInfo.SelectedIDs, "", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine("  m.vehicleNumber in (" + UITransportInfo.SelectedItems + ") and");
				}
				if (Operators.CompareString(lstShopInfo.SelectedIDs, "", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine("  m.shopid in (" + lstShopInfo.SelectedIDs + ") and");
				}
				stringBuilder.AppendLine(" 1=1 and m.EnteredDate between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
				DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
				grdAllRecords.DataSource = null;
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				ModUtlGlobalFunctions.EndProgressBar();
				if (grdAllRecords.RowCount == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
				else
				{
					TabFilterReport.SelectedIndex = 1;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private static string GetVehicleLish(string selectedIds)
	{
		checked
		{
			try
			{
				string[] array = new string[selectedIds.Split(',').Length + 1];
				array = selectedIds.Split(',');
				int num = selectedIds.Split(',').Length;
				int num2 = 0;
				string text = default(string);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					text = ((num2 == array.Length - 1) ? (text + "'" + array[num2] + "'") : (text + "'" + array[num2] + "',"));
					num2++;
				}
				return text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void frmUiCompanyChnaged(object sender, IndexEventArgs e)
	{
	}

	private void frmUiParentCompanyChnaged(object sender, IndexEventArgs e)
	{
	}
}
