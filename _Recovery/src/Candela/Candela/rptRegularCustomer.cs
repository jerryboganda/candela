using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class rptRegularCustomer : Form, IGeneral
{
	public enum EnumGrid
	{
		OrderID,
		ShopID,
		CustomerID,
		CustomerName,
		CallingNo,
		CustomerNo,
		PatientID,
		PatientName,
		DoctorID,
		DoctorName,
		IsRegualr,
		DueDate,
		RegularID,
		IntervalDays,
		PrescriptionExpiry,
		Comments,
		Update,
		Load,
		Pic,
		LoadPic
	}

	public enum EnumGridDetail
	{
		OrderID,
		ShopID,
		CustomerID,
		Product,
		ProductItemID,
		Qunatity,
		Price
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabDayWiseSalesReport")]
	private TabControl _TabDayWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpRpt")]
	private GroupBox _grpRpt;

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

	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("tabpgResult")]
	private TabPage _tabpgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("grpRegularType")]
	private GroupBox _grpRegularType;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("radioAllCustomers")]
	private RadioButton _radioAllCustomers;

	[AccessedThroughProperty("radioIrregular")]
	private RadioButton _radioIrregular;

	[AccessedThroughProperty("radioRegular")]
	private RadioButton _radioRegular;

	[AccessedThroughProperty("LabelRegularCustomerReport")]
	private Label _LabelRegularCustomerReport;

	private NameValueCollection mobjControlList;

	internal virtual TabControl TabDayWiseSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabDayWiseSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabDayWiseSalesReport = value;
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

	internal virtual GroupBox grpRpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpRpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpRpt = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_ColumnButtonClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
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

	internal virtual GroupBox grpRegularType
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpRegularType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpRegularType = value;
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

	internal virtual RadioButton radioAllCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _radioAllCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_radioAllCustomers = value;
		}
	}

	internal virtual RadioButton radioIrregular
	{
		[DebuggerNonUserCode]
		get
		{
			return _radioIrregular;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_radioIrregular = value;
		}
	}

	internal virtual RadioButton radioRegular
	{
		[DebuggerNonUserCode]
		get
		{
			return _radioRegular;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_radioRegular = value;
		}
	}

	internal virtual Label LabelRegularCustomerReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelRegularCustomerReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelRegularCustomerReport = value;
		}
	}

	[DebuggerNonUserCode]
	public rptRegularCustomer()
	{
		base.FormClosing += rptCustomerLedger_FormClosing;
		base.KeyDown += rptShopSalePosition_KeyDown;
		base.Load += rptShopSalePosition_Load;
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.TabDayWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpRpt = new System.Windows.Forms.GroupBox();
		this.grpRegularType = new System.Windows.Forms.GroupBox();
		this.radioAllCustomers = new System.Windows.Forms.RadioButton();
		this.radioIrregular = new System.Windows.Forms.RadioButton();
		this.radioRegular = new System.Windows.Forms.RadioButton();
		this.Label2 = new System.Windows.Forms.Label();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.tabpgResult = new System.Windows.Forms.TabPage();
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
		this.LabelRegularCustomerReport = new System.Windows.Forms.Label();
		this.TabDayWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpRpt.SuspendLayout();
		this.grpRegularType.SuspendLayout();
		this.grpDateRange.SuspendLayout();
		this.tabpgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.TabDayWiseSalesReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabDayWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabDayWiseSalesReport.Controls.Add(this.tabpgResult);
		System.Windows.Forms.TabControl tabDayWiseSalesReport = this.TabDayWiseSalesReport;
		System.Drawing.Point location = new System.Drawing.Point(2, 27);
		tabDayWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabDayWiseSalesReport2 = this.TabDayWiseSalesReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabDayWiseSalesReport2.Margin = margin;
		this.TabDayWiseSalesReport.Name = "TabDayWiseSalesReport";
		System.Windows.Forms.TabControl tabDayWiseSalesReport3 = this.TabDayWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabDayWiseSalesReport3.Padding = location;
		this.TabDayWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabDayWiseSalesReport4 = this.TabDayWiseSalesReport;
		System.Drawing.Size size = new System.Drawing.Size(1024, 526);
		tabDayWiseSalesReport4.Size = size;
		this.TabDayWiseSalesReport.TabIndex = 1;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.grpRpt);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1016, 500);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(864, 448);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(147, 48);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 1;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpRpt.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpRpt.BackColor = System.Drawing.SystemColors.Control;
		this.grpRpt.Controls.Add(this.grpRegularType);
		this.grpRpt.Controls.Add(this.grpDateRange);
		System.Windows.Forms.GroupBox groupBox = this.grpRpt;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.grpRpt.Name = "grpRpt";
		System.Windows.Forms.GroupBox groupBox2 = this.grpRpt;
		size = new System.Drawing.Size(1008, 440);
		groupBox2.Size = size;
		this.grpRpt.TabIndex = 0;
		this.grpRpt.TabStop = false;
		this.grpRegularType.Controls.Add(this.radioAllCustomers);
		this.grpRegularType.Controls.Add(this.radioIrregular);
		this.grpRegularType.Controls.Add(this.radioRegular);
		this.grpRegularType.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox3 = this.grpRegularType;
		location = new System.Drawing.Point(21, 87);
		groupBox3.Location = location;
		this.grpRegularType.Name = "grpRegularType";
		System.Windows.Forms.GroupBox groupBox4 = this.grpRegularType;
		size = new System.Drawing.Size(335, 89);
		groupBox4.Size = size;
		this.grpRegularType.TabIndex = 4;
		this.grpRegularType.TabStop = false;
		this.grpRegularType.Text = "Order Type";
		this.radioAllCustomers.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.radioAllCustomers;
		location = new System.Drawing.Point(186, 66);
		radioButton.Location = location;
		this.radioAllCustomers.Name = "radioAllCustomers";
		System.Windows.Forms.RadioButton radioButton2 = this.radioAllCustomers;
		size = new System.Drawing.Size(70, 17);
		radioButton2.Size = size;
		this.radioAllCustomers.TabIndex = 3;
		this.radioAllCustomers.Text = "All Orders";
		this.radioAllCustomers.UseVisualStyleBackColor = true;
		this.radioIrregular.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.radioIrregular;
		location = new System.Drawing.Point(186, 43);
		radioButton3.Location = location;
		this.radioIrregular.Name = "radioIrregular";
		System.Windows.Forms.RadioButton radioButton4 = this.radioIrregular;
		size = new System.Drawing.Size(92, 17);
		radioButton4.Size = size;
		this.radioIrregular.TabIndex = 2;
		this.radioIrregular.Text = "Irregular Order";
		this.radioIrregular.UseVisualStyleBackColor = true;
		this.radioRegular.AutoSize = true;
		this.radioRegular.Checked = true;
		System.Windows.Forms.RadioButton radioButton5 = this.radioRegular;
		location = new System.Drawing.Point(186, 20);
		radioButton5.Location = location;
		this.radioRegular.Name = "radioRegular";
		System.Windows.Forms.RadioButton radioButton6 = this.radioRegular;
		size = new System.Drawing.Size(91, 17);
		radioButton6.Size = size;
		this.radioRegular.TabIndex = 1;
		this.radioRegular.TabStop = true;
		this.radioRegular.Text = "Regular Order";
		this.radioRegular.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(12, 31);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(96, 13);
		label2.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Select Order Type:";
		this.grpDateRange.BackColor = System.Drawing.SystemColors.Control;
		this.grpDateRange.Controls.Add(this.dtpToDate);
		this.grpDateRange.Controls.Add(this.Label1);
		this.grpDateRange.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.grpDateRange;
		location = new System.Drawing.Point(21, 25);
		groupBox5.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDateRange;
		size = new System.Drawing.Size(335, 43);
		groupBox6.Size = size;
		this.grpDateRange.TabIndex = 3;
		this.grpDateRange.TabStop = false;
		this.grpDateRange.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(186, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(139, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(162, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(12, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(139, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.tabpgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPage = this.tabpgResult;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgResult.Name = "tabpgResult";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgResult;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tabpgResult;
		size = new System.Drawing.Size(1016, 500);
		tabPage3.Size = size;
		this.tabpgResult.TabIndex = 1;
		this.tabpgResult.Text = "Results";
		this.tabpgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(6, 7);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(1001, 483);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 5;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 50);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(978, 427);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 6;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(8, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 5;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		location = new System.Drawing.Point(0, 558);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1022, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 17;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 16;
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
		this.btnFirst.TabIndex = 7;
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
		this.btnCancel.TabIndex = 15;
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
		this.btnPrevious.TabIndex = 8;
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
		this.btnDelete.TabIndex = 14;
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
		this.btnNext.TabIndex = 9;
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
		this.btnUpdate.TabIndex = 13;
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
		this.btnLast.TabIndex = 10;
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
		this.btnSave.TabIndex = 12;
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
		this.btnNew.TabIndex = 11;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel2.Controls.Add(this.LabelRegularCustomerReport);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(3, 2);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1017, 25);
		panel5.Size = size;
		this.Panel2.TabIndex = 18;
		this.LabelRegularCustomerReport.AccessibleDescription = "Title";
		this.LabelRegularCustomerReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LabelRegularCustomerReport.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label labelRegularCustomerReport = this.LabelRegularCustomerReport;
		location = new System.Drawing.Point(-1, 1);
		labelRegularCustomerReport.Location = location;
		this.LabelRegularCustomerReport.Name = "LabelRegularCustomerReport";
		System.Windows.Forms.Label labelRegularCustomerReport2 = this.LabelRegularCustomerReport;
		size = new System.Drawing.Size(659, 24);
		labelRegularCustomerReport2.Size = size;
		this.LabelRegularCustomerReport.TabIndex = 17;
		this.LabelRegularCustomerReport.Text = "Regular Customer Report";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 608);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabDayWiseSalesReport);
		this.KeyPreview = true;
		this.Name = "rptRegularCustomer";
		this.Text = "Regular Customer Report";
		this.TabDayWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpRpt.ResumeLayout(false);
		this.grpRegularType.ResumeLayout(false);
		this.grpRegularType.PerformLayout();
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
		this.tabpgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[0].Visible = true;
			grdAllRecords.RootTable.Columns[0].Caption = "Order No.";
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Width = 40;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[18].Visible = false;
			grdAllRecords.RootTable.Columns[19].Visible = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[11].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[13].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[16].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[16].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[16].ButtonText = "Update";
			grdAllRecords.RootTable.Columns[17].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[17].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[17].ButtonText = "Load";
			grdAllRecords.RootTable.ChildTables[0].Columns[0].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[1].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[2].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[4].Visible = false;
			grdAllRecords.RootTable.ChildTables[0].Columns[3].Width = 250;
			grdAllRecords.RootTable.ChildTables[0].AllowEdit = InheritableBoolean.False;
			grdAllRecords.FilterMode = FilterMode.Automatic;
			grdAllRecords.FilterRowInfoText = "Search here....";
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
			grdAllRecords.RootTable.Columns[13].FormatString = "";
			grdAllRecords.RootTable.Columns[13].MaxLength = 3;
			grdAllRecords.RootTable.Columns[10].MaxLength = 1;
			grdAllRecords.RootTable.ChildTables[0].Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.ChildTables[0].TableHeader = InheritableBoolean.True;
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
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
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
			if (!Information.IsDate(dtpFromDate.Value))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFromDateValidation"));
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
				{
					dtpFromDate.Value = dtpFromDate.Value.AddMonths(-1);
				}
				dtpFromDate.Focus();
				return false;
			}
			if (!Information.IsDate(dtpToDate.Value))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgToDateValidation"));
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime();
				dtpToDate.Focus();
				return false;
			}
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
		try
		{
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = dtpFromDate.Value.AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate())
			{
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			int regularType = (radioRegular.Checked ? 1 : ((!radioIrregular.Checked) ? 2 : 0));
			DataTable regularOrders = new BookOrderDAL().GetRegularOrders(dtpFromDate.Value, dtpToDate.Value, 0, regularType);
			grdAllRecords.DataSource = regularOrders;
			grdAllRecords.RetrieveStructure(retrieveChildTables: true);
			ApplyGridSettings();
			if (regularOrders.Rows.Count > 1)
			{
				TextBox txtGridTitle = UiCtrlGridBar1.txtGridTitle;
				object instance = dtpFromDate.Value.Date;
				object[] array = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
				bool[] array2 = new bool[1] { true };
				object right = NewLateBinding.LateGet(instance, null, "ToString", array, null, null, array2);
				if (array2[0])
				{
					global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array[0]);
				}
				object left = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Home Deliver Orders From ", right), " to ");
				object instance2 = dtpToDate.Value.Date;
				object[] array3 = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
				bool[] array4 = new bool[1] { true };
				object right2 = NewLateBinding.LateGet(instance2, null, "ToString", array3, null, null, array4);
				if (array4[0])
				{
					global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array3[0]);
				}
				txtGridTitle.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left, right2));
			}
			TabDayWiseSalesReport.SelectedTab = tabpgResult;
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

	private void rptCustomerLedger_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rptShopSalePosition_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void rptShopSalePosition_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		checked
		{
			try
			{
				bool flag = default(bool);
				if (e.Column.Index == 16)
				{
					if (!Information.IsDate(grdAllRecords.GetValue(11).ToString()))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Please enter valid due date.");
						return;
					}
					if (Conversion.Val(grdAllRecords.GetValue(13).ToString()) <= 0.0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Please enter valid interval days.");
						return;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(10))))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Please enter valid value in 'Is Regular' column.");
						return;
					}
					RptRegularCustomerModel rptRegularCustomerModel = new RptRegularCustomerModel();
					RptRegularCustomerModel rptRegularCustomerModel2 = rptRegularCustomerModel;
					rptRegularCustomerModel2.RegularID = (int)Math.Round(Conversion.Val(grdAllRecords.GetValue(12).ToString()));
					rptRegularCustomerModel2.OrderID = (int)Math.Round(Conversion.Val(grdAllRecords.GetValue(0).ToString()));
					rptRegularCustomerModel2.ShopID = (int)Math.Round(Conversion.Val(grdAllRecords.GetValue(1).ToString()));
					rptRegularCustomerModel2.CustomerID = (int)Math.Round(Conversion.Val(grdAllRecords.GetValue(2).ToString()));
					rptRegularCustomerModel2.IntervalDays = (int)Math.Round(Conversion.Val(grdAllRecords.GetValue(13).ToString()));
					rptRegularCustomerModel2.IsRegular = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(10)));
					rptRegularCustomerModel2.DueDate = Convert.ToDateTime(grdAllRecords.GetValue(11).ToString());
					rptRegularCustomerModel2.Comments = grdAllRecords.GetValue(15).ToString();
					rptRegularCustomerModel2 = null;
					if (ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to update?", MessageBoxDefaultButton.Button1) == DialogResult.Yes)
					{
						flag = new BookOrderDAL().UpdateOrder(rptRegularCustomerModel);
					}
				}
				else if (e.Column.Index == 17)
				{
					int orderId = (int)Math.Round(Conversion.Val(grdAllRecords.GetValue(0).ToString()));
					string text = grdAllRecords.GetValue(4).ToString();
					if (ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to load?", MessageBoxDefaultButton.Button1) == DialogResult.Yes)
					{
						((MDIParent1)MdiParent).BookOrderToolStripMenuItem.PerformClick();
						MyProject.Forms.frmBookOrder.txtCustomerNo.Text = string.Empty;
						MyProject.Forms.frmBookOrder.FillCombos();
						MyProject.Forms.frmBookOrder.GetAllRecords("LoadFromReport:" + text);
						MyProject.Forms.frmBookOrder.LoadRegularOrder(orderId);
						MyProject.Forms.frmBookOrder.TabBookOrder.SelectedTab = MyProject.Forms.frmBookOrder.TabPgBookOrder;
					}
				}
				if (flag)
				{
					btnGenerateReport_Click(null, null);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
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
			throw ex2;
		}
	}
}
