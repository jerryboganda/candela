using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDateWiseSupplierPaymentReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGrid
	{
		ID,
		TransDate,
		Amount,
		InvoiceNo,
		InvoiceAmount,
		PaymentType,
		ChequeNo,
		BankName,
		ChequeBounce,
		InvoiceID,
		Comments,
		ShopID,
		AdjustmentAmount,
		SuppAcID,
		SupplierName,
		shopName
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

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

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbSupplierName")]
	private ComboBox _cmbSupplierName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("btnprint")]
	private Button _btnprint;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private DateTime dtClosing;

	private string strExpense;

	private string strShops;

	private DataTable ObjReportDataTable;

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
			RowActionEventHandler value2 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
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

	internal virtual ComboBox cmbSupplierName
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSupplierName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSupplierName = value;
		}
	}

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
		}
	}

	internal virtual Button btnprint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnprint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnprint_Click;
			if (_btnprint != null)
			{
				_btnprint.Click -= value2;
			}
			_btnprint = value;
			if (_btnprint != null)
			{
				_btnprint.Click += value2;
			}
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

	[DebuggerNonUserCode]
	public frmDateWiseSupplierPaymentReport()
	{
		base.Activated += frmDateWiseSupplierPaymentReport_Activated;
		base.KeyDown += frmDateWiseSupplierPaymentReport_KeyDown;
		base.Load += frmDateWiseSupplierPaymentReport_Load;
		base.Resize += frmDateWiseSupplierPaymentReport_Resize;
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
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.btnCancel = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbSupplierName = new System.Windows.Forms.ComboBox();
		this.lblName = new System.Windows.Forms.Label();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnprint = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		System.Drawing.Point location = new System.Drawing.Point(16, 21);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		System.Drawing.Size size = new System.Drawing.Size(278, 43);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 7;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(152, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(110, 22);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(122, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(15, 14);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(110, 22);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button2 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.cmbSupplierName);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(7, 3);
		groupBox3.Location = location;
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox4.Margin = margin;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox5.Padding = margin;
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(1002, 78);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.cmbSupplierName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbSupplierName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbSupplierName;
		location = new System.Drawing.Point(463, 34);
		comboBox.Location = location;
		this.cmbSupplierName.Name = "cmbSupplierName";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSupplierName;
		size = new System.Drawing.Size(168, 22);
		comboBox2.Size = size;
		this.cmbSupplierName.TabIndex = 9;
		this.cmbSupplierName.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.lblName;
		location = new System.Drawing.Point(356, 37);
		label3.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label4 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblName.TabIndex = 8;
		this.lblName.Text = "Supplier Name";
		System.Windows.Forms.Button button3 = this.btnGenerateReport;
		location = new System.Drawing.Point(770, 2);
		button3.Location = location;
		System.Windows.Forms.Button button4 = this.btnGenerateReport;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		button4.Margin = margin;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button5 = this.btnGenerateReport;
		size = new System.Drawing.Size(188, 42);
		button5.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(7, 87);
		groupBox7.Location = location;
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox8.Margin = margin;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox9.Padding = margin;
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(1002, 399);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 56);
		gridEX.Location = location;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX2.Margin = margin;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		size = new System.Drawing.Size(989, 343);
		gridEX3.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(8, 20);
		uiCtrlGridBar2.Location = location;
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		uiCtrlGridBar3.Margin = margin;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(989, 30);
		uiCtrlGridBar4.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		System.Windows.Forms.Button button6 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button6.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button7 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button7.Size = size;
		this.btnExit.TabIndex = 16;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button8 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button8.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button9 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button9.Size = size;
		this.btnFirst.TabIndex = 7;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(10, 37);
		tabCategoryWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport2 = this.TabCategoryWiseSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabCategoryWiseSalesReport2.Margin = margin;
		this.TabCategoryWiseSalesReport.Name = "TabCategoryWiseSalesReport";
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport3 = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport3.Padding = location;
		this.TabCategoryWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport4 = this.TabCategoryWiseSalesReport;
		size = new System.Drawing.Size(1028, 516);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 21;
		this.TabPgCriteria.Controls.Add(this.GroupBox2);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 23);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 489);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.btnprint);
		this.Panel1.Controls.Add(this.btnGenerateReport);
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
		location = new System.Drawing.Point(10, 554);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 23;
		this.btnprint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button10 = this.btnprint;
		location = new System.Drawing.Point(717, 1);
		button10.Location = location;
		this.btnprint.Name = "btnprint";
		System.Windows.Forms.Button button11 = this.btnprint;
		size = new System.Drawing.Size(48, 48);
		button11.Size = size;
		this.btnprint.TabIndex = 17;
		this.btnprint.Tag = "HideText";
		this.btnprint.Text = " ";
		this.btnprint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button12 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button12.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button13 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button13.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button14 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button14.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button15 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button15.Size = size;
		this.btnDelete.TabIndex = 14;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button16 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button16.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button17 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button17.Size = size;
		this.btnNext.TabIndex = 9;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button18 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button18.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button19 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button19.Size = size;
		this.btnUpdate.TabIndex = 13;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button20 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button20.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button21 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button21.Size = size;
		this.btnLast.TabIndex = 10;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button22 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button22.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button23 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button23.Size = size;
		this.btnSave.TabIndex = 12;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button24 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button24.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button25 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button25.Size = size;
		this.btnNew.TabIndex = 11;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(4, 3);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(662, 24);
		label6.Size = size;
		this.Label2.TabIndex = 22;
		this.Label2.Text = "A-10 Date Wise Supplier Payments Report";
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(746, 35);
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
		size = new System.Drawing.Size(270, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 20;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(5, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1029, 31);
		panel5.Size = size;
		this.Panel2.TabIndex = 24;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 608);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmDateWiseSupplierPaymentReport";
		this.Text = "A-10 Date Wise Supplier Payments Report";
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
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
			SupplierPayments paymentDetail = new SupplierPaymentDAL().GetPaymentDetail(Conversions.ToInteger(cmbSupplierName.SelectedValue), dtClosing);
			string text = Conversions.ToString(paymentDetail.OpeningBalance);
			string text2 = Conversions.ToString(paymentDetail.TotalPurchases);
			string value = Conversions.ToString(paymentDetail.PaidAmount);
			string value2 = Conversions.ToString(paymentDetail.TotalReturns * -1.0);
			string value3 = Conversions.ToString(paymentDetail.NetPayables);
			DateTime dateTime = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[1].Text), "", grdAllRecords.GetRow().Cells[1].Text));
			int num = checked((int)Math.Round(Conversions.ToDouble(text + text2) - Conversions.ToDouble(value2)));
			Hashtable hashtable = new Hashtable();
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			hashtable.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Label2.Text, "A-10 Date Wise Supplier Payments Report", TextCompare: false) == 0)
			{
				hashtable.Add("DataTable", dataTable);
				global::Utility.Utility.gReportDataTable = dataTable;
				hashtable.Add("ReportPath", "\\Purchase\\rptSupplierPayment.rpt");
				hashtable.Add("InvoiceNo", RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[3].Text), "", grdAllRecords.GetRow().Cells[3].Text)));
				hashtable.Add("SupplierName", grdAllRecords.GetRow().Cells[14].Text);
				hashtable.Add("Date", dateTime.ToString("yyyy-MM-dd"));
				hashtable.Add("PaymentAmount", grdAllRecords.GetRow().Cells[2].Text);
				hashtable.Add("PreviuosBalance", num);
				hashtable.Add("NetReceivable", value3);
				hashtable.Add("PaymentMode", grdAllRecords.GetRow().Cells[5].Text);
				hashtable.Add("BankName", grdAllRecords.GetRow().Cells[7].Text);
				hashtable.Add("Number", grdAllRecords.GetRow().Cells[6].Text);
				hashtable.Add("PaidAmount", value);
			}
			else
			{
				hashtable.Add("ReportPath", "\\Purchase\\rptDateWiseSupplierPayment.rpt");
				hashtable.Add("@FromDate", dtpFromDate.Value.ToString("yyyy/MM/dd") + " 00:00:00");
				hashtable.Add("@ToDate", dtpToDate.Value.ToString("yyyy/MM/dd") + " 23:59:59");
				hashtable.Add("@SupplierID", RuntimeHelpers.GetObjectValue(cmbSupplierName.SelectedValue));
				hashtable.Add("@TransactionType", global::Utility.Utility.EnumTransactionType.Payment.ToString());
			}
			hashtable.Add("PrintRights", "True");
			hashtable.Add("ExportRights", "True");
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[7].Caption = "Bank Name";
			grdAllRecords.RootTable.Columns[6].Caption = "Cheque No";
			grdAllRecords.RootTable.Columns[5].Caption = "Payment Mode";
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[15].Visible = false;
			}
			grdAllRecords.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.Refetch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
		DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
		cmbSupplierName.ValueMember = "Supplier ID";
		cmbSupplierName.DisplayMember = "Supplier Name";
		cmbSupplierName.DataSource = dataSource;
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
		dtClosing = (DateTime)new SupplierPaymentDAL().GetPurchaseLastClosingDate(Conversions.ToInteger(cmbSupplierName.SelectedValue));
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
			return false;
		}
		return true;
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

	private void frmDateWiseSupplierPaymentReport_Activated(object sender, EventArgs e)
	{
	}

	private void frmDateWiseSupplierPaymentReport_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls("Save");
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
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

	private void frmDateWiseSupplierPaymentReport_Load(object sender, EventArgs e)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Label2.Text, "A-10 Date Wise Supplier Payments Report(For Receipt Printer)", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Label2.Text, "A-10 Date Wise Supplier Payments Report", TextCompare: false) == 0))
			{
				btnprint.Visible = false;
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			FillCombos();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.ConfigureControl();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 15))
			{
				dtpFromDate.Value = DateAndTime.Now.Date.AddDays(-15.0);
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
			if (IsValidate())
			{
				ShowResult();
				UiCtrlGridBar1.txtGridTitle.Text = "Date Wise Supplier Payments Report, From - " + Strings.FormatDateTime(dtpFromDate.Value, DateFormat.ShortDate) + " To - " + Strings.FormatDateTime(dtpToDate.Value, DateFormat.ShortDate);
				if ((grdAllRecords.RecordCount > 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Label2.Text, "A-10 Date Wise Supplier Payments Report(For Receipt Printer)", TextCompare: false) == 0))
				{
					btnprint.Visible = true;
				}
				else
				{
					btnprint.Visible = false;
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

	private void ShowResult()
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			DataTable allSupplierDetail = new SupplierPaymentDAL().GetAllSupplierDetail(dtpFromDate.Value, dtpToDate.Value, Conversions.ToInteger(cmbSupplierName.SelectedValue), 0, dtClosing);
			grdAllRecords.DataSource = allSupplierDetail;
			grdAllRecords.ClearStructure();
			grdAllRecords.RetrieveStructure();
			if (grdAllRecords.RecordCount > 0)
			{
				Cursor = Cursors.Default;
				ApplyGridSettings();
				grdAllRecords.Row = 0;
				UiCtrlGridBar1.txtGridTitle.Text = "Date Wise Supplier Payments Report";
			}
			else
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
				ApplyGridSettings();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				Cursor = Cursors.Default;
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmDateWiseSupplierPaymentReport_Resize(object sender, EventArgs e)
	{
	}

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
		{
			grdAllRecords.Row = checked(grdAllRecords.Row - 1);
			return;
		}
		FunAddReportPramaters();
		FunAddReportCriteria();
		rptViewer rptViewer2 = new rptViewer();
		rptViewer2.Text = Text;
		rptViewer2.Show();
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			}
			else
			{
				cmbSupplierName.SelectedValue = RuntimeHelpers.GetObjectValue(tbl.Rows.Find(cmbSupplierName.Name)["Key_Values"]);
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

	private void btnprint_Click(object sender, EventArgs e)
	{
		FunAddReportPramaters();
		rptViewer rptViewer2 = new rptViewer();
		rptViewer2.Text = Label2.Text;
		rptViewer2.Show();
	}
}
