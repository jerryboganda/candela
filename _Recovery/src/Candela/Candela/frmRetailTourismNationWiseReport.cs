using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRetailTourismNationWiseReport : Form, IGeneral
{
	private enum EnumAllRecords
	{
		TourCode,
		startDate,
		CompanyName,
		shopCode,
		nation,
		city,
		Ethnic,
		Province
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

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

	[AccessedThroughProperty("UIEthnic")]
	private uiListControl _UIEthnic;

	[AccessedThroughProperty("UICity")]
	private uiListControl _UICity;

	[AccessedThroughProperty("UINationality")]
	private uiListControl _UINationality;

	[AccessedThroughProperty("UIProvince")]
	private uiListControl _UIProvince;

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

	private string strSQL;

	private DataTable dtNationality;

	private DataTable dtProvince;

	private DataTable dtCity;

	private DataTable dtEthnic;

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

	internal virtual uiListControl UIEthnic
	{
		[DebuggerNonUserCode]
		get
		{
			return _UIEthnic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UIEthnic = value;
		}
	}

	internal virtual uiListControl UICity
	{
		[DebuggerNonUserCode]
		get
		{
			return _UICity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UICity = value;
		}
	}

	internal virtual uiListControl UINationality
	{
		[DebuggerNonUserCode]
		get
		{
			return _UINationality;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = UINationality_SelectedIndexChaned;
			if (_UINationality != null)
			{
				_UINationality.SelectedIndexChaned -= obj;
			}
			_UINationality = value;
			if (_UINationality != null)
			{
				_UINationality.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl UIProvince
	{
		[DebuggerNonUserCode]
		get
		{
			return _UIProvince;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UIProvince = value;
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

	public frmRetailTourismNationWiseReport()
	{
		base.Load += frmRetailTourismNationWiseReport_Load;
		base.KeyDown += frmRetailTourismNationWiseReport_KeyDown;
		__ENCAddToList(this);
		strSQL = string.Empty;
		dtProvince = new DataTable();
		dtCity = new DataTable();
		dtEthnic = new DataTable();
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
		this.lblTitle = new System.Windows.Forms.Label();
		this.TabFilterReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.UIEthnic = new Candela.uiListControl();
		this.UICity = new Candela.uiListControl();
		this.UINationality = new Candela.uiListControl();
		this.UIProvince = new Candela.uiListControl();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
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
		this.TabFilterReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.lblTitle.BackColor = System.Drawing.Color.Transparent;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblTitle;
		System.Drawing.Point location = new System.Drawing.Point(5, 3);
		label.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label2 = this.lblTitle;
		System.Drawing.Size size = new System.Drawing.Size(1017, 24);
		label2.Size = size;
		this.lblTitle.TabIndex = 28;
		this.lblTitle.Text = "R-02 Nation Wise Tour Report";
		this.TabFilterReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabFilterReport.Controls.Add(this.TabPgCriteria);
		this.TabFilterReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabFilterReport = this.TabFilterReport;
		location = new System.Drawing.Point(3, 33);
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
		size = new System.Drawing.Size(1023, 376);
		tabFilterReport4.Size = size;
		this.TabFilterReport.TabIndex = 30;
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
		location = new System.Drawing.Point(6, 61);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(755, 274);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 9;
		this.TabPage1.Controls.Add(this.UIEthnic);
		this.TabPage1.Controls.Add(this.UICity);
		this.TabPage1.Controls.Add(this.UINationality);
		this.TabPage1.Controls.Add(this.UIProvince);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(747, 248);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Tour Criteria";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.UIEthnic.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UIEthnic.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.UIEthnic.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UIEthnic.BackColor = System.Drawing.Color.Transparent;
		this.UIEthnic.disableWhenChecked = false;
		this.UIEthnic.HeadingLabelName = null;
		this.UIEthnic.HeadingText = "Ethnic";
		Candela.uiListControl uIEthnic = this.UIEthnic;
		location = new System.Drawing.Point(555, 9);
		uIEthnic.Location = location;
		this.UIEthnic.Name = "UIEthnic";
		this.UIEthnic.OnlyActiveShops = false;
		this.UIEthnic.ShopOwnerID = null;
		this.UIEthnic.ShowAddNewButton = false;
		this.UIEthnic.ShowFilterButton = false;
		this.UIEthnic.ShowInverse = true;
		this.UIEthnic.ShowMagnifierButton = false;
		this.UIEthnic.ShowNoCheck = false;
		this.UIEthnic.ShowResetAllButton = false;
		this.UIEthnic.ShowSelectall = true;
		Candela.uiListControl uIEthnic2 = this.UIEthnic;
		size = new System.Drawing.Size(173, 224);
		uIEthnic2.Size = size;
		this.UIEthnic.TabIndex = 2;
		this.UIEthnic.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UICity.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UICity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.UICity.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UICity.BackColor = System.Drawing.Color.Transparent;
		this.UICity.disableWhenChecked = false;
		this.UICity.HeadingLabelName = null;
		this.UICity.HeadingText = "City";
		Candela.uiListControl uICity = this.UICity;
		location = new System.Drawing.Point(376, 9);
		uICity.Location = location;
		this.UICity.Name = "UICity";
		this.UICity.OnlyActiveShops = false;
		this.UICity.ShopOwnerID = null;
		this.UICity.ShowAddNewButton = false;
		this.UICity.ShowFilterButton = false;
		this.UICity.ShowInverse = true;
		this.UICity.ShowMagnifierButton = false;
		this.UICity.ShowNoCheck = false;
		this.UICity.ShowResetAllButton = false;
		this.UICity.ShowSelectall = true;
		Candela.uiListControl uICity2 = this.UICity;
		size = new System.Drawing.Size(173, 224);
		uICity2.Size = size;
		this.UICity.TabIndex = 2;
		this.UICity.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UINationality.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UINationality.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.UINationality.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UINationality.BackColor = System.Drawing.Color.Transparent;
		this.UINationality.disableWhenChecked = false;
		this.UINationality.HeadingLabelName = null;
		this.UINationality.HeadingText = "Nationality";
		Candela.uiListControl uINationality = this.UINationality;
		location = new System.Drawing.Point(18, 9);
		uINationality.Location = location;
		this.UINationality.Name = "UINationality";
		this.UINationality.OnlyActiveShops = false;
		this.UINationality.ShopOwnerID = null;
		this.UINationality.ShowAddNewButton = false;
		this.UINationality.ShowFilterButton = false;
		this.UINationality.ShowInverse = true;
		this.UINationality.ShowMagnifierButton = false;
		this.UINationality.ShowNoCheck = false;
		this.UINationality.ShowResetAllButton = false;
		this.UINationality.ShowSelectall = true;
		Candela.uiListControl uINationality2 = this.UINationality;
		size = new System.Drawing.Size(173, 224);
		uINationality2.Size = size;
		this.UINationality.TabIndex = 2;
		this.UINationality.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UIProvince.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UIProvince.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.UIProvince.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UIProvince.BackColor = System.Drawing.Color.Transparent;
		this.UIProvince.disableWhenChecked = false;
		this.UIProvince.HeadingLabelName = null;
		this.UIProvince.HeadingText = "Province";
		Candela.uiListControl uIProvince = this.UIProvince;
		location = new System.Drawing.Point(197, 9);
		uIProvince.Location = location;
		this.UIProvince.Name = "UIProvince";
		this.UIProvince.OnlyActiveShops = false;
		this.UIProvince.ShopOwnerID = null;
		this.UIProvince.ShowAddNewButton = false;
		this.UIProvince.ShowFilterButton = false;
		this.UIProvince.ShowInverse = true;
		this.UIProvince.ShowMagnifierButton = false;
		this.UIProvince.ShowNoCheck = false;
		this.UIProvince.ShowResetAllButton = false;
		this.UIProvince.ShowSelectall = true;
		Candela.uiListControl uIProvince2 = this.UIProvince;
		size = new System.Drawing.Size(173, 224);
		uIProvince2.Size = size;
		this.UIProvince.TabIndex = 2;
		this.UIProvince.Tag = "";
		this.UIProvince.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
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
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(100, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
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
		size = new System.Drawing.Size(999, 294);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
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
		location = new System.Drawing.Point(0, 410);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1025, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 31;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(968, 4);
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1025, 465);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabFilterReport);
		this.Controls.Add(this.lblTitle);
		this.KeyPreview = true;
		this.Name = "frmRetailTourismNationWiseReport";
		this.Text = "R-02 Nation Wise Tour Report";
		this.TabFilterReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
				return;
			}
			if (Operators.CompareString(UINationality.SelectedItems, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select at least one nationality record to generate the report.");
				lstShopInfo.ListItem.Focus();
				return;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("'From date can't be greater than 'To date'");
				dtpFromDate.Focus();
				return;
			}
			strSQL = "Select TourCode,startDate,Name, shop_code,nation,city,Ethnic,Province  from tbltourDetail  inner join tbltourMaster  on tbltourDetail.TourID = tbltourMaster.ID and tbltourDetail.ShopID = tbltourMaster.ShopID  inner join tblDefTourCompanies on tbltourMaster.CompanyID = tblDefTourCompanies.ID  inner join tblDefShops on tblDefShops.shop_id = tbltourMaster.ShopID where startDate between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' And '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' And  nation in ( " + UINationality.SelectedItems + " )  ";
			if (Operators.CompareString(UIProvince.SelectedItems, "", TextCompare: false) != 0)
			{
				strSQL = strSQL + " and Province in ( " + UIProvince.SelectedItems + " )";
			}
			if (Operators.CompareString(UICity.SelectedItems, "", TextCompare: false) != 0)
			{
				strSQL = strSQL + " and city in ( " + UICity.SelectedItems + " )";
			}
			if (Operators.CompareString(UIEthnic.SelectedItems, "", TextCompare: false) != 0)
			{
				strSQL = strSQL + " and city in ( " + UIEthnic.SelectedItems + " )";
			}
			strSQL = strSQL + " AND tbltourDetail.ShopID IN(" + lstShopInfo.SelectedIDs + ")";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSQL);
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
			}
			else
			{
				UiCtrlGridBar2.lblGridTitle.Text = "Nation Wise Tour Report";
				TabFilterReport.SelectTab(TabPgResult);
			}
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
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[1].Caption = "Tour Date";
			grdAllRecords.RootTable.Columns[2].Caption = "Company Name";
			grdAllRecords.RootTable.Columns[5].Caption = "City";
			grdAllRecords.RootTable.Columns[6].Caption = "Ethnic";
			grdAllRecords.RootTable.Columns[4].Caption = "Nation";
			grdAllRecords.RootTable.Columns[3].Caption = "Shop Code";
			grdAllRecords.RootTable.Columns[5].Caption = "City Name";
			grdAllRecords.RootTable.Columns[1].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].FilterRowComparison = ConditionOperator.Equal;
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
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
			dtNationality = new DALReports().GetDataTable("select Distinct Nation from tbltourDetail where Nation != '' And Nation is not null");
			UINationality.ListItem.DisplayMember = "Nation";
			UINationality.ListItem.ValueMember = "Nation";
			UINationality.ListItem.DataSource = dtNationality;
			UINationality.ListItem.SelectedIndex = -1;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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

	private void frmRetailTourismNationWiseReport_Load(object sender, EventArgs e)
	{
		try
		{
			UiCtrlGridBar2.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			lstShopInfo.ConfigureControl();
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public object fillDataTables()
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		object result = default(object);
		return result;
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

	private void frmRetailTourismNationWiseReport_KeyDown(object sender, KeyEventArgs e)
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

	private void UINationality_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			if (Operators.CompareString(UINationality.SelectedItems, string.Empty, TextCompare: false) != 0)
			{
				strSQL = "select Distinct city from ( SELECT LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(REPLACE(City, CHAR(10), CHAR(32)),CHAR(13), CHAR(32)),CHAR(160), CHAR(32)),CHAR(9),CHAR(32)))) as city,Nation  FROM tbltourDetail ) ab where city <> '' and Nation in (" + UINationality.SelectedItems + ") ";
				dtCity = new DALReports().GetDataTable(strSQL);
				UICity.ListItem.DisplayMember = "city";
				UICity.ListItem.ValueMember = "city";
				UICity.ListItem.DataSource = dtCity;
				UICity.ListItem.SelectedIndex = -1;
				strSQL = "Select Distinct Province from tblTourDetail where Province != '' and Province is not null   and Nation in (" + UINationality.SelectedItems + ") ";
				dtProvince = new DALReports().GetDataTable(strSQL);
				UIProvince.ListItem.DisplayMember = "Province";
				UIProvince.ListItem.ValueMember = "Province";
				UIProvince.ListItem.DataSource = dtProvince;
				UIProvince.ListItem.SelectedIndex = -1;
				strSQL = "Select Distinct Ethnic from tblTourDetail where Province != '' and Province is not null   and Nation in (" + UINationality.SelectedItems + ") ";
				dtEthnic = new DALReports().GetDataTable(strSQL);
				UIEthnic.ListItem.DisplayMember = "Ethnic";
				UIEthnic.ListItem.ValueMember = "Ethnic";
				UIEthnic.ListItem.DataSource = dtEthnic;
				UIEthnic.ListItem.SelectedIndex = -1;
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
