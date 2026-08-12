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
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAgeingReceivableReport : Form, IGeneral, IReportsInterface
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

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

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("lstPercent")]
	private uiListControl _lstPercent;

	[AccessedThroughProperty("ddlShop")]
	private ComboBox _ddlShop;

	[AccessedThroughProperty("lblMDIShopSelection")]
	private Label _lblMDIShopSelection;

	[AccessedThroughProperty("lstArea")]
	private uiListControl _lstArea;

	[AccessedThroughProperty("lstCity")]
	private uiListControl _lstCity;

	[AccessedThroughProperty("lstGroups")]
	private uiListControl _lstGroups;

	private NameValueCollection mobjControlList;

	private string strShops;

	private DataTable ObjDataTable;

	private DataTable DtMember;

	private string WhereClause;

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

	internal virtual uiListControl lstPercent
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstPercent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstPercent = value;
		}
	}

	public virtual ComboBox ddlShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShop = value;
		}
	}

	internal virtual Label lblMDIShopSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMDIShopSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMDIShopSelection = value;
		}
	}

	internal virtual uiListControl lstArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstArea = value;
		}
	}

	internal virtual uiListControl lstCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCity_SelectedIndexChaned;
			if (_lstCity != null)
			{
				_lstCity.SelectedIndexChaned -= obj;
			}
			_lstCity = value;
			if (_lstCity != null)
			{
				_lstCity.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstGroups
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstGroups = value;
		}
	}

	public frmAgeingReceivableReport()
	{
		base.Activated += frmAgeingReceivableReport_Activated;
		base.KeyDown += frmAgeingReceivableReport_KeyDown;
		base.Load += frmAgeingReceivableReport_Load;
		base.Resize += frmAgeingReceivableReport_Resize;
		__ENCAddToList(this);
		ObjDataTable = new DataTable();
		DtMember = new DataTable();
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
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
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
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lstPercent = new Candela.uiListControl();
		this.ddlShop = new System.Windows.Forms.ComboBox();
		this.lblMDIShopSelection = new System.Windows.Forms.Label();
		this.lstArea = new Candela.uiListControl();
		this.lstCity = new Candela.uiListControl();
		this.lstGroups = new Candela.uiListControl();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		System.Drawing.Point location = new System.Drawing.Point(9, 39);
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
		System.Drawing.Size size = new System.Drawing.Size(1022, 516);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 15;
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 23);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1014, 489);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(4, 3);
		groupBox.Location = location;
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox2.Margin = margin;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox3.Padding = margin;
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1006, 485);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(811, 435);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		button2.Margin = margin;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button3 = this.btnGenerateReport;
		size = new System.Drawing.Size(188, 42);
		button3.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(13, 21);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(245, 47);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 8;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Aeging Date";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFromDate;
		location = new System.Drawing.Point(6, 19);
		dateTimePicker.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFromDate;
		size = new System.Drawing.Size(233, 22);
		dateTimePicker2.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(4, 4);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(650, 24);
		label2.Size = size;
		this.Label2.TabIndex = 16;
		this.Label2.Text = "A-25 Ageing Receivable Report";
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
		size = new System.Drawing.Size(1027, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 18;
		System.Windows.Forms.Button button4 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button4.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button5 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button5.Size = size;
		this.btnExit.TabIndex = 16;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button6 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button6.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button7 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button7.Size = size;
		this.btnFirst.TabIndex = 7;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button8 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button8.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button9 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button9.Size = size;
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button10 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button10.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button11 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button11.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button12 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button12.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button13 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button13.Size = size;
		this.btnDelete.TabIndex = 14;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button14 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button14.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button15 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button15.Size = size;
		this.btnNext.TabIndex = 9;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button16 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button16.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button17 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button17.Size = size;
		this.btnUpdate.TabIndex = 13;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button18 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button18.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button19 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button19.Size = size;
		this.btnLast.TabIndex = 10;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button20 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button20.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button21 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button21.Size = size;
		this.btnSave.TabIndex = 12;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button22 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button22.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button23 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button23.Size = size;
		this.btnNew.TabIndex = 11;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(799, 41);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(223, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 2;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(2, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1024, 33);
		panel5.Size = size;
		this.Panel2.TabIndex = 19;
		this.GroupBox2.Controls.Add(this.lstPercent);
		this.GroupBox2.Controls.Add(this.ddlShop);
		this.GroupBox2.Controls.Add(this.lblMDIShopSelection);
		this.GroupBox2.Controls.Add(this.lstArea);
		this.GroupBox2.Controls.Add(this.lstCity);
		this.GroupBox2.Controls.Add(this.lstGroups);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(19, 81);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(910, 344);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 34;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Customer Filter Criteria";
		this.lstPercent.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstPercent.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstPercent.BackColor = System.Drawing.Color.Transparent;
		this.lstPercent.disableWhenChecked = false;
		this.lstPercent.HeadingLabelName = null;
		this.lstPercent.HeadingText = "Member Types";
		Candela.uiListControl obj = this.lstPercent;
		location = new System.Drawing.Point(191, 35);
		obj.Location = location;
		this.lstPercent.Name = "lstPercent";
		this.lstPercent.OnlyActiveShops = false;
		this.lstPercent.ShopOwnerID = null;
		this.lstPercent.ShowAddNewButton = false;
		this.lstPercent.ShowFilterButton = true;
		this.lstPercent.ShowInverse = true;
		this.lstPercent.ShowMagnifierButton = false;
		this.lstPercent.ShowNoCheck = false;
		this.lstPercent.ShowResetAllButton = false;
		this.lstPercent.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstPercent;
		size = new System.Drawing.Size(159, 262);
		obj2.Size = size;
		this.lstPercent.TabIndex = 32;
		this.lstPercent.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.ddlShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlShop;
		location = new System.Drawing.Point(10, 51);
		comboBox.Location = location;
		this.ddlShop.Name = "ddlShop";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlShop;
		size = new System.Drawing.Size(154, 22);
		comboBox2.Size = size;
		this.ddlShop.TabIndex = 31;
		System.Windows.Forms.Label label3 = this.lblMDIShopSelection;
		location = new System.Drawing.Point(9, 33);
		label3.Location = location;
		this.lblMDIShopSelection.Name = "lblMDIShopSelection";
		System.Windows.Forms.Label label4 = this.lblMDIShopSelection;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblMDIShopSelection.TabIndex = 30;
		this.lblMDIShopSelection.Text = "Select Shop";
		this.lstArea.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstArea.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstArea.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstArea.BackColor = System.Drawing.Color.Transparent;
		this.lstArea.disableWhenChecked = true;
		this.lstArea.HeadingLabelName = null;
		this.lstArea.HeadingText = "Area";
		Candela.uiListControl obj3 = this.lstArea;
		location = new System.Drawing.Point(706, 35);
		obj3.Location = location;
		this.lstArea.Name = "lstArea";
		this.lstArea.OnlyActiveShops = false;
		this.lstArea.ShopOwnerID = null;
		this.lstArea.ShowAddNewButton = false;
		this.lstArea.ShowFilterButton = true;
		this.lstArea.ShowInverse = true;
		this.lstArea.ShowMagnifierButton = false;
		this.lstArea.ShowNoCheck = false;
		this.lstArea.ShowResetAllButton = false;
		this.lstArea.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstArea;
		size = new System.Drawing.Size(159, 262);
		obj4.Size = size;
		this.lstArea.TabIndex = 2;
		this.lstArea.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCity.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstCity.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCity.BackColor = System.Drawing.Color.Transparent;
		this.lstCity.disableWhenChecked = true;
		this.lstCity.HeadingLabelName = null;
		this.lstCity.HeadingText = "City";
		Candela.uiListControl obj5 = this.lstCity;
		location = new System.Drawing.Point(534, 35);
		obj5.Location = location;
		this.lstCity.Name = "lstCity";
		this.lstCity.OnlyActiveShops = false;
		this.lstCity.ShopOwnerID = null;
		this.lstCity.ShowAddNewButton = false;
		this.lstCity.ShowFilterButton = true;
		this.lstCity.ShowInverse = true;
		this.lstCity.ShowMagnifierButton = false;
		this.lstCity.ShowNoCheck = false;
		this.lstCity.ShowResetAllButton = false;
		this.lstCity.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstCity;
		size = new System.Drawing.Size(159, 262);
		obj6.Size = size;
		this.lstCity.TabIndex = 1;
		this.lstCity.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstGroups.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstGroups.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstGroups.BackColor = System.Drawing.Color.Transparent;
		this.lstGroups.disableWhenChecked = true;
		this.lstGroups.HeadingLabelName = null;
		this.lstGroups.HeadingText = "Group";
		Candela.uiListControl obj7 = this.lstGroups;
		location = new System.Drawing.Point(362, 35);
		obj7.Location = location;
		this.lstGroups.Name = "lstGroups";
		this.lstGroups.OnlyActiveShops = false;
		this.lstGroups.ShopOwnerID = null;
		this.lstGroups.ShowAddNewButton = false;
		this.lstGroups.ShowFilterButton = true;
		this.lstGroups.ShowInverse = true;
		this.lstGroups.ShowMagnifierButton = false;
		this.lstGroups.ShowNoCheck = false;
		this.lstGroups.ShowResetAllButton = false;
		this.lstGroups.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstGroups;
		size = new System.Drawing.Size(159, 262);
		obj8.Size = size;
		this.lstGroups.TabIndex = 0;
		this.lstGroups.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAgeingReceivableReport";
		this.Text = "A-25 Ageing Receivable Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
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
		if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
		{
			DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			ddlShop.DisplayMember = "Shop";
			ddlShop.ValueMember = "Shop ID";
			ddlShop.DataSource = dataSource;
		}
		else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
		{
			DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataSource, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
			ddlShop.DisplayMember = "Shop";
			ddlShop.ValueMember = "Shop ID";
			ddlShop.DataSource = filterDataFromDataTable;
		}
		string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
		if (Operators.CompareString(left, "1", TextCompare: false) == 0)
		{
			if (ddlShop.Items.Count == 2)
			{
				ddlShop.SelectedIndex = 1;
			}
			else
			{
				ddlShop.SelectedIndex = 0;
			}
		}
		else
		{
			ddlShop.SelectedIndex = 0;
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
			if (Operators.ConditionalCompareObjectEqual(ddlShop.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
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
			hashtable.Add("ReportPath", "\\Account Reports\\rptAgeingReceivable.rpt");
			hashtable.Add("@Date", Strings.Format(dtpFromDate.Value, "yyyy/MM/dd") + " 23:59:59");
			hashtable.Add("AgeingDate", Strings.Format(dtpFromDate.Value, "dd/MM/yyyy"));
			hashtable.Add("ShopID", RuntimeHelpers.GetObjectValue(ddlShop.SelectedValue));
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("@Where", WhereClause);
			hashtable.Add("@MemberShopID", RuntimeHelpers.GetObjectValue(ddlShop.SelectedValue));
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
			{
				hashtable.Add("ShowHeader", true);
			}
			else
			{
				hashtable.Add("ShowHeader", false);
			}
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void frmAgeingReceivableReport_Activated(object sender, EventArgs e)
	{
	}

	private void frmAgeingReceivableReport_KeyDown(object sender, KeyEventArgs e)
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

	private void frmAgeingReceivableReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			lstGroups.uichkNot.Checked = false;
			lstCity.uichkNot.Checked = false;
			lstArea.uichkNot.Checked = false;
			lstPercent.uichkNot.Checked = false;
			FillAllLists();
			lstPercent.uichkNot.Checked = true;
			lstPercent.DeSelect();
			lstGroups.DeSelect();
			lstCity.DeSelect();
			UiCtrlReportTemplate1.ConfigureControl();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		strShops = Conversions.ToString(ddlShop.SelectedValue);
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				DtMember = GetMemberIds();
				string whereClause = string.Join(",", from arg in DtMember.AsEnumerable()
					select arg["member_id"].ToString());
				WhereClause = whereClause;
				if (Operators.CompareString(WhereClause, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("No Record found.");
					return;
				}
				FunAddReportPramaters();
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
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

	private void FillAllLists()
	{
		try
		{
			DataTable dataTable = null;
			DataTable dataTable2 = null;
			DataTable dataTable3 = null;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMemberShipGroupList.ToString()], "");
			DataTable dataTable4 = filterDataFromDataTable.Table.Copy();
			dataTable4.Rows.RemoveAt(0);
			lstGroups.ListItem.ValueMember = "Member Ship Group ID";
			lstGroups.ListItem.DisplayMember = "Member Ship Group Name";
			lstGroups.ListItem.DataSource = dataTable4;
			string strSql = "SELECT tblDefcities.field_name, tblDefcities.city_id FROM tblDefcities ORDER BY tblDefcities.sort_order, tblDefcities.field_code";
			dataTable2 = new DALReports().GetDataTable(strSql);
			lstCity.ListItem.ValueMember = dataTable2.Columns[1].ColumnName.ToString();
			lstCity.ListItem.DisplayMember = dataTable2.Columns[0].ColumnName.ToString();
			lstCity.ListItem.DataSource = dataTable2;
			strSql = "SELECT tblDefmembertypes.field_name as discount_percentage, tblDefmembertypes.member_type_id FROM tblDefmembertypes ORDER BY discount_percentage";
			dataTable3 = new DALReports().GetDataTable(strSql);
			lstPercent.ListItem.ValueMember = dataTable3.Columns[1].ColumnName.ToString();
			lstPercent.ListItem.DisplayMember = dataTable3.Columns[0].ColumnName.ToString();
			lstPercent.ListItem.DataSource = dataTable3;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstCity_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			uiListControl uiListControl2 = (uiListControl)sender;
			string name = uiListControl2.Name;
			if (Operators.CompareString(name, lstCity.Name, TextCompare: false) == 0)
			{
				if (uiListControl2.ListItem.SelectedItems.Count > 0)
				{
					string strSql = "SELECT tblDefCityAreas.field_name, tblDefCityAreas.City_Area_ID  FROM tblDefCityAreas INNER JOIN tblDefCities ON tblDefCityAreas.City_ID = tblDefCities.city_id Where (tblDefCityAreas.City_ID in (" + lstCity.SelectedIDs + "))";
					DataTable dataTable = new DALReports().GetDataTable(strSql);
					lstArea.ListItem.DataSource = null;
					lstArea.ListItem.ValueMember = dataTable.Columns[1].ColumnName.ToString();
					lstArea.ListItem.DisplayMember = dataTable.Columns[0].ColumnName.ToString();
					lstArea.ListItem.DataSource = dataTable;
					lstArea.DeSelect();
				}
				else
				{
					lstArea.ListItem.DataSource = null;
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
		Close();
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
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

	private void frmAgeingReceivableReport_Resize(object sender, EventArgs e)
	{
	}

	public DataTable GetMemberIds()
	{
		try
		{
			string text = "";
			text = "select tblMemberInfo.member_id from tblMemberInfo ";
			text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " WHERE (tblMemberInfo.shop_id = ", ddlShop.SelectedValue), ") AND 1=1  "));
			if (lstCity.ListItem.SelectedItems.Count > 0)
			{
				text = text + "    and tblMemberInfo.city_ID in (" + lstCity.SelectedIDs + ")";
			}
			if (lstArea.ListItem.SelectedItems.Count > 0)
			{
				text = text + " and tblMemberInfo.City_Area_ID in (" + lstArea.SelectedIDs + ")";
			}
			if (lstGroups.ListItem.SelectedItems.Count > 0)
			{
				text = text + " and  tblMemberInfo.group_id in (" + lstGroups.SelectedIDs + ")";
			}
			if (lstPercent.ListItem.SelectedItems.Count > 0)
			{
				text = text + "and  tblMemberInfo.member_type_id in (" + lstPercent.SelectedIDs + ")";
			}
			return new DALReports().GetDataTable(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
