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
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmShopWastage : Form, IGeneral
{
	private enum GridCol
	{
		colShopName,
		colProductCode,
		colFieldName,
		colDated,
		colQuantity,
		ColWastageType,
		ColComments
	}

	private enum GridColSummary
	{
		colShopName,
		colProductCode,
		colFieldName,
		colQuantity,
		ColWastageType
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabGRN")]
	private TabControl _TabGRN;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabpgRecords")]
	private TabPage _TabpgRecords;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("optSummaryReport")]
	private RadioButton _optSummaryReport;

	[AccessedThroughProperty("optDetailReport")]
	private RadioButton _optDetailReport;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("cmbSummaries")]
	private ComboBox _cmbSummaries;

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

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("chkIsDateRangeFilter")]
	private CheckBox _chkIsDateRangeFilter;

	[AccessedThroughProperty("dtpEndDate")]
	private DateTimePicker _dtpEndDate;

	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[AccessedThroughProperty("lblDateSeperation")]
	private Label _lblDateSeperation;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	private NameValueCollection mobjControlList;

	private DataTable ObjResult;

	internal virtual TabControl TabGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabGRN_Selecting;
			EventHandler value3 = TabGRN_SelectedIndexChanged;
			if (_TabGRN != null)
			{
				_TabGRN.Selecting -= value2;
				_TabGRN.SelectedIndexChanged -= value3;
			}
			_TabGRN = value;
			if (_TabGRN != null)
			{
				_TabGRN.Selecting += value2;
				_TabGRN.SelectedIndexChanged += value3;
			}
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

	internal virtual TabPage TabpgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgRecords = value;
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

	internal virtual GroupBox GroupBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox13 = value;
		}
	}

	internal virtual RadioButton optSummaryReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSummaryReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSummaryReport = value;
		}
	}

	internal virtual RadioButton optDetailReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDetailReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optDetailReport = value;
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

	internal virtual ComboBox cmbSummaries
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSummaries;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSummaries = value;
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

	internal virtual uiCtrlReportCriteria UiCtrlReportCriteria1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportCriteria1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportCriteria1 = value;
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

	internal virtual CheckBox chkIsDateRangeFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsDateRangeFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIsDateRangeFilter_CheckedChanged;
			if (_chkIsDateRangeFilter != null)
			{
				_chkIsDateRangeFilter.CheckedChanged -= value2;
			}
			_chkIsDateRangeFilter = value;
			if (_chkIsDateRangeFilter != null)
			{
				_chkIsDateRangeFilter.CheckedChanged += value2;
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

	internal virtual Label lblDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDate = value;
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

	public frmShopWastage()
	{
		base.KeyDown += frmShopWastage_KeyDown;
		base.Load += frmShopWastage_Load;
		base.Resize += frmShopWastage_Resize;
		__ENCAddToList(this);
		ObjResult = new DataTable();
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
		this.TabGRN = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.cmbSummaries = new System.Windows.Forms.ComboBox();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.optSummaryReport = new System.Windows.Forms.RadioButton();
		this.optDetailReport = new System.Windows.Forms.RadioButton();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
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
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.lstShopInfo = new Candela.uiListControl();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkIsDateRangeFilter = new System.Windows.Forms.CheckBox();
		this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
		this.lblDate = new System.Windows.Forms.Label();
		this.lblDateSeperation = new System.Windows.Forms.Label();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.TabGRN.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.TabpgRecords.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.TabGRN.Controls.Add(this.TabPgCriteria);
		this.TabGRN.Controls.Add(this.TabpgRecords);
		System.Windows.Forms.TabControl tabGRN = this.TabGRN;
		System.Drawing.Point location = new System.Drawing.Point(-3, 36);
		tabGRN.Location = location;
		System.Windows.Forms.TabControl tabGRN2 = this.TabGRN;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabGRN2.Margin = margin;
		this.TabGRN.Name = "TabGRN";
		System.Windows.Forms.TabControl tabGRN3 = this.TabGRN;
		location = new System.Drawing.Point(0, 0);
		tabGRN3.Padding = location;
		this.TabGRN.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabGRN4 = this.TabGRN;
		System.Drawing.Size size = new System.Drawing.Size(1028, 518);
		tabGRN4.Size = size;
		this.TabGRN.TabIndex = 13;
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 492);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.UiCtrlReportCriteria1);
		this.GroupBox1.Controls.Add(this.lstShopInfo);
		this.GroupBox1.Controls.Add(this.GroupBox13);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(8, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1007, 486);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.GroupBox2.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox2.Controls.Add(this.cmbSummaries);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(727, 10);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(274, 46);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 15;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Wastage Type";
		this.cmbSummaries.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbSummaries.FormattingEnabled = true;
		this.cmbSummaries.Items.AddRange(new object[2] { "Physical Inventory Wastage", "STR Wastage" });
		System.Windows.Forms.ComboBox comboBox = this.cmbSummaries;
		location = new System.Drawing.Point(65, 15);
		comboBox.Location = location;
		this.cmbSummaries.Name = "cmbSummaries";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSummaries;
		size = new System.Drawing.Size(186, 21);
		comboBox2.Size = size;
		this.cmbSummaries.TabIndex = 2;
		this.GroupBox13.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox13.Controls.Add(this.optSummaryReport);
		this.GroupBox13.Controls.Add(this.optDetailReport);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox13;
		location = new System.Drawing.Point(468, 441);
		groupBox5.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox13;
		size = new System.Drawing.Size(288, 38);
		groupBox6.Size = size;
		this.GroupBox13.TabIndex = 14;
		this.GroupBox13.TabStop = false;
		this.GroupBox13.Text = "View Option";
		System.Windows.Forms.RadioButton radioButton = this.optSummaryReport;
		location = new System.Drawing.Point(175, 12);
		radioButton.Location = location;
		this.optSummaryReport.Name = "optSummaryReport";
		System.Windows.Forms.RadioButton radioButton2 = this.optSummaryReport;
		size = new System.Drawing.Size(90, 18);
		radioButton2.Size = size;
		this.optSummaryReport.TabIndex = 1;
		this.optSummaryReport.Text = "Summary Report";
		this.optSummaryReport.UseVisualStyleBackColor = true;
		this.optDetailReport.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optDetailReport;
		location = new System.Drawing.Point(69, 12);
		radioButton3.Location = location;
		this.optDetailReport.Name = "optDetailReport";
		System.Windows.Forms.RadioButton radioButton4 = this.optDetailReport;
		size = new System.Drawing.Size(90, 18);
		radioButton4.Size = size;
		this.optDetailReport.TabIndex = 0;
		this.optDetailReport.TabStop = true;
		this.optDetailReport.Text = "Detail Report";
		this.optDetailReport.UseVisualStyleBackColor = true;
		this.btnGenerateReport.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(767, 452);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(219, 33);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 13;
		this.btnGenerateReport.Text = "Generate Report >>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabpgRecords.Controls.Add(this.GroupBox7);
		System.Windows.Forms.TabPage tabpgRecords = this.TabpgRecords;
		location = new System.Drawing.Point(4, 22);
		tabpgRecords.Location = location;
		this.TabpgRecords.Name = "TabpgRecords";
		System.Windows.Forms.TabPage tabpgRecords2 = this.TabpgRecords;
		margin = new System.Windows.Forms.Padding(3);
		tabpgRecords2.Padding = margin;
		System.Windows.Forms.TabPage tabpgRecords3 = this.TabpgRecords;
		size = new System.Drawing.Size(1020, 492);
		tabpgRecords3.Size = size;
		this.TabpgRecords.TabIndex = 1;
		this.TabpgRecords.Text = "Result";
		this.TabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox7;
		location = new System.Drawing.Point(3, 6);
		groupBox7.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox7;
		size = new System.Drawing.Size(1011, 523);
		groupBox8.Size = size;
		this.GroupBox7.TabIndex = 13;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1002, 440);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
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
		size = new System.Drawing.Size(1025, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 14;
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
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(3, 4);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(501, 24);
		label2.Size = size;
		this.Label2.TabIndex = 16;
		this.Label2.Text = "B-03 Shop Audit Report";
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(1, 1);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1024, 32);
		panel5.Size = size;
		this.Panel2.TabIndex = 17;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = null;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(783, 35);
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
		size = new System.Drawing.Size(239, 21);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = null;
		this.UiCtrlReportTemplate1.TabIndex = 15;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(774, 66);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(212, 375);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 16;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(6, 14);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(759, 422);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 21;
		this.UiCtrlReportCriteria1.WhereString = "";
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.chkIsDateRangeFilter);
		this.GroupBox3.Controls.Add(this.dtpEndDate);
		this.GroupBox3.Controls.Add(this.lblDate);
		this.GroupBox3.Controls.Add(this.lblDateSeperation);
		this.GroupBox3.Controls.Add(this.dtpStartDate);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(466, 10);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(255, 46);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 22;
		this.GroupBox3.TabStop = false;
		this.chkIsDateRangeFilter.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkIsDateRangeFilter;
		location = new System.Drawing.Point(5, 2);
		checkBox.Location = location;
		this.chkIsDateRangeFilter.Name = "chkIsDateRangeFilter";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIsDateRangeFilter;
		size = new System.Drawing.Size(18, 13);
		checkBox2.Size = size;
		this.chkIsDateRangeFilter.TabIndex = 62;
		this.chkIsDateRangeFilter.UseVisualStyleBackColor = true;
		this.dtpEndDate.Checked = false;
		this.dtpEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpEndDate.Enabled = false;
		this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpEndDate;
		location = new System.Drawing.Point(160, 19);
		dateTimePicker.Location = location;
		this.dtpEndDate.Name = "dtpEndDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpEndDate;
		size = new System.Drawing.Size(85, 20);
		dateTimePicker2.Size = size;
		this.dtpEndDate.TabIndex = 61;
		System.Windows.Forms.Label label3 = this.lblDate;
		location = new System.Drawing.Point(16, 19);
		label3.Location = location;
		this.lblDate.Name = "lblDate";
		System.Windows.Forms.Label label4 = this.lblDate;
		size = new System.Drawing.Size(30, 13);
		label4.Size = size;
		this.lblDate.TabIndex = 58;
		this.lblDate.Text = "Date";
		System.Windows.Forms.Label label5 = this.lblDateSeperation;
		location = new System.Drawing.Point(140, 16);
		label5.Location = location;
		this.lblDateSeperation.Name = "lblDateSeperation";
		System.Windows.Forms.Label label6 = this.lblDateSeperation;
		size = new System.Drawing.Size(16, 16);
		label6.Size = size;
		this.lblDateSeperation.TabIndex = 60;
		this.lblDateSeperation.Text = "_";
		this.dtpStartDate.Checked = false;
		this.dtpStartDate.CustomFormat = "dd/MM/yyyy";
		this.dtpStartDate.Enabled = false;
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpStartDate;
		location = new System.Drawing.Point(52, 19);
		dateTimePicker3.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpStartDate;
		size = new System.Drawing.Size(86, 20);
		dateTimePicker4.Size = size;
		this.dtpStartDate.TabIndex = 59;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 608);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGRN);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmShopWastage";
		this.Text = "B-03 Shop Audit Report";
		this.TabGRN.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		this.TabpgRecords.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		if (optDetailReport.Checked)
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[0].Caption = "Shop Name";
			grdAllRecords.RootTable.Columns[1].Caption = "Product Code";
			grdAllRecords.RootTable.Columns[2].Caption = "Color";
			grdAllRecords.RootTable.Columns[3].Caption = "Dated";
			grdAllRecords.RootTable.Columns[4].Caption = "Quantity";
			grdAllRecords.RootTable.Columns[5].Caption = "Wastage Type";
			grdAllRecords.RootTable.Columns[6].Caption = "Comments";
		}
		if (optSummaryReport.Checked)
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[0].Caption = "Shop Name";
			grdAllRecords.RootTable.Columns[1].Caption = "Product Code";
			grdAllRecords.RootTable.Columns[2].Caption = "Color";
			grdAllRecords.RootTable.Columns[3].Caption = "Quantity";
			grdAllRecords.RootTable.Columns[4].Caption = "Wastage Type";
		}
		if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) == 0)
		{
			grdAllRecords.RootTable.Columns[2].Visible = false;
		}
		else
		{
			grdAllRecords.RootTable.Columns[2].Visible = true;
		}
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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
			if (UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemReqValidation"));
				UiCtrlReportCriteria1.lstLineItems.ListItem.Focus();
				return false;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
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
		try
		{
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"), "1", TextCompare: false) == 0)
			{
				lstShopInfo.Visible = false;
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
			else
			{
				lstShopInfo.Visible = true;
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			if (Mode == global::Utility.Utility.EnumDataMode.Disabled)
			{
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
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

	private void frmShopWastage_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.KeyCode == Keys.F2)
			{
				UiCtrlReportTemplate1.btnManageTemplate_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void frmShopWastage_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			UiCtrlReportCriteria1.ConfigureControl();
			FillCombos();
			cmbSummaries.AccessibleDescription = "Text";
			UiCtrlReportTemplate1.ConfigureControl();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpStartDate, 30))
			{
				dtpStartDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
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

	private void frmShopWastage_Resize(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		string strSql = "";
		if (DateTime.Compare(dtpStartDate.Value, dtpEndDate.Value) > 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
			return;
		}
		string right = Conversions.ToString(Interaction.IIf(chkIsDateRangeFilter.Checked, " and tblShopWastageDetails.Dated between '" + Strings.Format(dtpStartDate.Value.Date, "yyyy-MM-dd") + "' and '" + Strings.Format(dtpEndDate.Value.Date.AddDays(1.0), "yyyy-MM-dd") + "' ", ""));
		if (!IsValidate())
		{
			return;
		}
		ModUtlGlobalFunctions.ShowProgressBar("", this);
		Application.DoEvents();
		if (optDetailReport.Checked)
		{
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				Application.DoEvents();
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" SELECT tblDefShops.shop_name, tblDefProducts.Product_number AS ProductCode, tblDefCombinitions.field_name, tblShopWastageDetails.Dated, ROUND(tblShopWastageDetails.Qty, 0)  AS qty, tblDefWastages.field_name AS wastagetype, tblShopWastageDetails.Comments FROM tblDefCombinitions INNER JOIN  tblShopWastageDetails INNER JOIN tblDefWastages ON tblShopWastageDetails.wastage_id = tblDefWastages.wastage_id INNER JOIN tblDefShops ON tblShopWastageDetails.Shop_ID = tblDefShops.shop_id INNER JOIN tblProductItem ON tblShopWastageDetails.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id AND tblDefLineItems.line_item_id = tblDefSizes.line_item_id ON  tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN tblDefProductPrice ON tblProductItem.product_item_id = tblDefProductPrice.Product_item_id WHERE 1=1 ", Interaction.IIf(Operators.CompareString(lstShopInfo.SelectedIDs.Trim(), "", TextCompare: false) != 0, " AND tblShopWastageDetails.Shop_ID IN (" + lstShopInfo.SelectedIDs + ")", "")), ""), Interaction.IIf(UiCtrlReportCriteria1.WhereString.Length > 0, "AND " + UiCtrlReportCriteria1.WhereString + "", "")), " "), right), " ORDER BY tblDefShops.shop_name, tblShopWastageDetails.Dated, tblDefProducts.sort_order, ProductCode, tblDefSizes.sort_order, tblDefSizes.field_code "));
			}
			else
			{
				Application.DoEvents();
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat("  SELECT tblDefShops.shop_name,case when tbldeflineitems.isassortmentenabled=1 then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' +   tblDefCombinitions.field_code else tblDefProducts.Product_number end AS ProductCode, tblDefCombinitions.field_name, tblShopWastageDetails.Dated,   ROUND(tblShopWastageDetails.Qty, 0) AS qty, tblDefWastages.field_name AS wastagetype, tblShopWastageDetails.Comments   FROM tblDefCombinitions LEFT OUTER JOIN tblShopWastageDetails INNER JOIN tblDefWastages ON tblShopWastageDetails.wastage_id = tblDefWastages.wastage_id INNER JOIN tblDefShops ON tblShopWastageDetails.Shop_ID = tblDefShops.shop_id INNER JOIN tblProductItem ON tblShopWastageDetails.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id AND tblDefLineItems.line_item_id = tblDefSizes.line_item_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_item_id = tblDefProductPrice.Product_item_id  WHERE   (tblShopWastageDetails.Shop_ID IN (" + lstShopInfo.SelectedIDs, " )) AND "), "  (tblDefWastages.field_name = '"), Interaction.IIf(Operators.CompareString(cmbSummaries.Text, "Physical Inventory Wastage", TextCompare: false) == 0, "PhyInv Wastage", "STR Wastage")), "') "), Interaction.IIf(UiCtrlReportCriteria1.WhereString.Length > 0, "AND " + UiCtrlReportCriteria1.WhereString, "")), " "), right), "  ORDER BY tblDefShops.shop_name, tblShopWastageDetails.Dated, tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code "));
			}
		}
		Application.DoEvents();
		if (optSummaryReport.Checked)
		{
			Application.DoEvents();
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				Application.DoEvents();
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" SELECT tblDefShops.shop_name, tblDefProducts.Product_number AS ProductCode, tblDefCombinitions.field_name, SUM(ROUND(tblShopWastageDetails.Qty, 0)) AS qty, tblDefWastages.field_name AS wastagetype  FROM tblDefCombinitions INNER JOIN tblShopWastageDetails INNER JOIN tblDefWastages ON tblShopWastageDetails.wastage_id = tblDefWastages.wastage_id INNER JOIN tblDefShops ON tblShopWastageDetails.Shop_ID = tblDefShops.shop_id INNER JOIN tblProductItem ON tblShopWastageDetails.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id AND tblDefLineItems.line_item_id = tblDefSizes.line_item_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id INNER JOIN tblDefProductPrice ON tblProductItem.product_item_id = tblDefProductPrice.Product_item_id WHERE 1=1 ", Interaction.IIf(Operators.CompareString(lstShopInfo.SelectedIDs.Trim(), "", TextCompare: false) != 0, " AND tblShopWastageDetails.Shop_ID IN (" + lstShopInfo.SelectedIDs + ")", "")), " "), " AND (tblDefWastages.field_name = '"), Interaction.IIf(Operators.CompareString(cmbSummaries.Text, "Physical Inventory Wastage", TextCompare: false) == 0, "PhyInv Wastage", "STR Wastage")), "') "), Interaction.IIf(UiCtrlReportCriteria1.WhereString.Length > 0, " AND " + UiCtrlReportCriteria1.WhereString, "")), " "), right), " GROUP BY tblDefShops.shop_name, tblDefProducts.Product_number, tblDefCombinitions.field_name, tblDefWastages.field_name "), " ORDER BY tblDefShops.shop_name, ProductCode "));
			}
			else
			{
				Application.DoEvents();
				strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(" SELECT tblDefShops.shop_name,Case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS ProductCode,  tblDefCombinitions.field_name, SUM(ROUND(tblShopWastageDetails.Qty, 0)) AS qty, tblDefWastages.field_name AS wastagetype FROM tblDefCombinitions INNER JOIN  tblShopWastageDetails INNER JOIN tblDefWastages ON tblShopWastageDetails.wastage_id = tblDefWastages.wastage_id INNER JOIN tblDefShops ON tblShopWastageDetails.Shop_ID = tblDefShops.shop_id INNER JOIN  tblProductItem ON tblShopWastageDetails.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id AND tblDefLineItems.line_item_id = tblDefSizes.line_item_id ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id INNER JOIN tblDefProductPrice ON tblProductItem.product_item_id = tblDefProductPrice.product_item_id  WHERE (tblShopWastageDetails.Shop_ID IN (" + lstShopInfo.SelectedIDs, ")) AND "), Interaction.IIf(UiCtrlReportCriteria1.WhereString.Length > 0, UiCtrlReportCriteria1.WhereString, "")), " AND (tblDefWastages.field_name = '"), Interaction.IIf(Operators.CompareString(cmbSummaries.Text, "Physical Inventory Wastage", TextCompare: false) == 0, "PhyInv Wastage", "STR Wastage")), "') "), " "), right), "  GROUP BY tblDefShops.shop_name, tblDefProducts.Product_number + N'-' + tblDefSizes.field_code + N'-' + tblDefCombinitions.field_code, tblDefCombinitions.field_name, tblDefWastages.field_name,tbldeflineitems.isassortmentenabled,tbldefproducts.product_number ORDER BY tblDefShops.shop_name, ProductCode "));
			}
		}
		DALReports dALReports = new DALReports();
		UiCtrlGridBar1.txtGridTitle.Text = "Shop Wastage Report";
		Application.DoEvents();
		Application.DoEvents();
		ObjResult = dALReports.GetDataTable(strSql);
		Application.DoEvents();
		Application.DoEvents();
		grdAllRecords.ClearStructure();
		grdAllRecords.DataSource = ObjResult;
		Application.DoEvents();
		Application.DoEvents();
		grdAllRecords.RetrieveStructure();
		Application.DoEvents();
		ApplyGridSettings();
		if (grdAllRecords.RowCount > 0)
		{
			TabGRN.SelectTab(TabpgRecords);
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		else
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataFound"));
		}
	}

	private void TabGRN_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void TabGRN_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if ((Operators.CompareString(TabGRN.SelectedTab.Name, TabpgRecords.Name, TextCompare: false) == 0 && grdAllRecords.RowCount <= 0) ? true : false)
		{
			e.Cancel = true;
		}
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				cmbSummaries.SelectedIndex = 0;
				optDetailReport.Checked = true;
				UiCtrlReportCriteria1.lstLineItems.DeSelect();
				UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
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

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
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
			Cursor = Cursors.Arrow;
		}
	}

	private void chkIsDateRangeFilter_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkIsDateRangeFilter.Checked)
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
}
